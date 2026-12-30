#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Movement;
using MudSharp.NPC.AI;
using MudSharp.Form.Characteristics;
using MudSharp.Framework;
using MudSharp.RPG.Law;
using MudSharp.RPG.Law.PatrolStrategies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace MudSharp_Unit_Tests;

[TestClass]
public class LegalPatrolStrategyTests
{
	[TestMethod]
	public void IsViolentCrime_ShouldIncludeSeriousPersonalViolence()
	{
		Assert.IsTrue(CrimeTypes.AssaultWithADeadlyWeapon.IsViolentCrime());
		Assert.IsTrue(CrimeTypes.Mayhem.IsViolentCrime());
		Assert.IsTrue(CrimeTypes.Kidnapping.IsViolentCrime());
		Assert.IsFalse(CrimeTypes.TaxEvasion.IsViolentCrime());
	}

	[TestMethod]
	public void ReactiveEligibility_ShouldRequireRecentKnownUnenforcedViolentCrime()
	{
		var violent = CreateCrime(CrimeTypes.AssaultWithADeadlyWeapon, DateTime.UtcNow.AddMinutes(-2), known: true);
		var oldViolent = CreateCrime(CrimeTypes.AssaultWithADeadlyWeapon, DateTime.UtcNow.AddHours(-2), known: true);
		var nonViolent = CreateCrime(CrimeTypes.TaxEvasion, DateTime.UtcNow.AddMinutes(-2), known: true);

		Assert.IsTrue(ReactivePatrolStrategy.IsEligibleResponseCrime(violent.Object, TimeSpan.FromMinutes(30)));
		Assert.IsFalse(ReactivePatrolStrategy.IsEligibleResponseCrime(oldViolent.Object, TimeSpan.FromMinutes(30)));
		Assert.IsFalse(ReactivePatrolStrategy.IsEligibleResponseCrime(nonViolent.Object, TimeSpan.FromMinutes(30)));

		violent.SetupGet(x => x.HasBeenEnforced).Returns(true);
		Assert.IsFalse(ReactivePatrolStrategy.IsEligibleResponseCrime(violent.Object, TimeSpan.FromMinutes(30)));
	}

	[TestMethod]
	public void InvestigationEligibility_ShouldRequireMissingCharacteristicEvidence()
	{
		var character = new Mock<ICharacter>();
		var definition = new Mock<ICharacteristicDefinition>();
		character.SetupGet(x => x.CharacteristicDefinitions).Returns(new[] { definition.Object });

		var crime = CreateCrime(CrimeTypes.Fraud, DateTime.UtcNow, known: true);
		crime.SetupGet(x => x.Criminal).Returns(character.Object);
		crime.SetupGet(x => x.CriminalIdentityIsKnown).Returns(false);
		crime.SetupGet(x => x.CriminalCharacteristics).Returns(new Dictionary<ICharacteristicDefinition, ICharacteristicValue>());

		Assert.IsTrue(InvestigationPatrolStrategy.NeedsInvestigation(crime.Object));

		crime.SetupGet(x => x.CriminalIdentityIsKnown).Returns(true);
		Assert.IsTrue(InvestigationPatrolStrategy.NeedsInvestigation(crime.Object));

		var value = new Mock<ICharacteristicValue>();
		crime.SetupGet(x => x.CriminalCharacteristics)
		     .Returns(new Dictionary<ICharacteristicDefinition, ICharacteristicValue> { [definition.Object] = value.Object });
		Assert.IsFalse(InvestigationPatrolStrategy.NeedsInvestigation(crime.Object));

		crime.SetupGet(x => x.CriminalIdentityIsKnown).Returns(false);
		Assert.IsFalse(InvestigationPatrolStrategy.NeedsInvestigation(crime.Object));
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void LawyerAI_OnlyRoutesToTheEngagedDefendantOnTrial(bool onTrial)
	{
		var f = new SpatialFixture();
		var authority = new Mock<ILegalAuthority>();
		var defendant = f.CharacterAt(7100);
		defendant.Setup(x => x.AffectedBy<OnTrial>(authority.Object)).Returns(onTrial);
		var lawyering = new Lawyering(f.Leader.Object, authority.Object)
		{
			EngagedByCharacter = defendant.Object
		};
		f.Leader.Setup(x => x.EffectsOfType<Lawyering>(It.IsAny<Predicate<Lawyering>>()))
			.Returns([lawyering]);
		var ai = new FixtureLawyer(f.World.Object);

		var (room, path) = ai.Route(f.Leader.Object);

		if (!onTrial)
		{
			Assert.IsNull(room);
			Assert.IsNull(path);
			return;
		}
		Assert.AreSame(f.Room.Object, room);
		Assert.IsNotNull(path);
		Assert.AreEqual(7100.0, path.Destination.RoutePositionMetres);
		Assert.AreEqual(100.0, path.Origin.RoutePositionMetres);
		Assert.IsInstanceOfType<ILinearRoutePathStep>(path.Steps.Single());
	}

	[TestMethod]
	public void CrimeTargetedPatrol_DoesNotArriveAtTheWrongRouteCoordinate()
	{
		var f = new SpatialFixture();
		var patrol = new Mock<IPatrol>();
		patrol.SetupGet(x => x.PatrolLeader).Returns(f.Leader.Object);
		patrol.SetupProperty(x => x.PatrolPhase, PatrolPhase.Deployment);
		patrol.SetupProperty(x => x.LastMajorNode);
		var strategy = f.Strategy<FixtureCrimePatrol>();

		strategy.MoveTo(patrol.Object, f.Room.Object);
		Assert.AreEqual(PatrolPhase.Deployment, patrol.Object.PatrolPhase);
		var path = f.CapturedPath;
		Assert.IsNotNull(path);
		Assert.AreEqual(0.0, path.SpatialSteps.Single().Destination.RoutePositionMetres);

		f.SetLeaderPosition(0);
		strategy.MoveTo(patrol.Object, f.Room.Object);
		Assert.AreEqual(PatrolPhase.Patrol, patrol.Object.PatrolPhase);
		Assert.AreSame(f.Room.Object, patrol.Object.LastMajorNode);
	}

	[TestMethod]
	public void CorpseRecovery_DeploysToTheCorpsesCoordinateBeforeBeginningRecovery()
	{
		var f = new SpatialFixture();
		var corpse = new Mock<IGameItem>();
		corpse.SetupGet(x => x.Location).Returns(f.Room.Object);
		corpse.SetupGet(x => x.SpatialLocation).Returns(new SpatialLocation(f.Room.Object, RoomLayer.GroundLevel, 7100));
		corpse.Setup(x => x.GetItemType<ICorpse>()).Returns(Mock.Of<ICorpse>());
		f.Leader.Setup(x => x.ColocatedWith(corpse.Object)).Returns(() => f.LeaderPosition == 7100);
		var report = new Mock<ICorpseRecoveryReport>();
		report.SetupGet(x => x.Corpse).Returns(corpse.Object);
		report.SetupGet(x => x.SourceRoom).Returns(f.Room.Object);
		var patrol = new Mock<IPatrol>();
		patrol.SetupGet(x => x.PatrolLeader).Returns(f.Leader.Object);
		patrol.SetupGet(x => x.ActiveCorpseRecoveryReport).Returns(report.Object);
		patrol.SetupProperty(x => x.PatrolPhase, PatrolPhase.Deployment);
		var strategy = f.Strategy<CorpseRecoveryPatrolStrategy>();

		strategy.HandlePatrolTick(patrol.Object);
		Assert.AreEqual(PatrolPhase.Deployment, patrol.Object.PatrolPhase);
		Assert.IsNotNull(f.CapturedPath);
		Assert.AreEqual(7100.0, f.CapturedPath.SpatialSteps.Single().Destination.RoutePositionMetres);

		f.SetLeaderPosition(7100);
		strategy.HandlePatrolTick(patrol.Object);
		Assert.AreEqual(PatrolPhase.Patrol, patrol.Object.PatrolPhase);
		report.Verify(x => x.MarkFailed(), Times.Never);
	}

	[TestMethod]
	public void ExecutionPatrol_RequiresTheCondemnedCoordinateAndTheExecutionRoomDefault()
	{
		var f = new SpatialFixture();
		var strategy = f.Strategy<ExecutionPatrolStrategy>();
		var patrol = Mock.Of<IPatrol>(x => x.PatrolLeader == f.Leader.Object);
		var condemned = f.CharacterAt(7100);
		f.Leader.Setup(x => x.ColocatedWith(condemned.Object)).Returns(() => f.LeaderPosition == 7100);
		var flags = BindingFlags.NonPublic | BindingFlags.Instance;
		bool AtPrisoner() => (bool)typeof(ExecutionPatrolStrategy).GetMethod("MoveLeaderToCharacter", flags)!
			.Invoke(strategy, [patrol, condemned.Object])!;
		bool AtSite() => (bool)typeof(ExecutionPatrolStrategy).GetMethod("MoveCharacterTo", flags)!
			.Invoke(strategy, [f.Leader.Object, f.Room.Object, 50])!;

		Assert.IsFalse(AtPrisoner());
		Assert.IsNotNull(f.CapturedPath);
		Assert.AreEqual(7100.0, f.CapturedPath.SpatialSteps.Single().Destination.RoutePositionMetres);
		f.SetLeaderPosition(7100);
		Assert.IsTrue(AtPrisoner());
		Assert.IsFalse(AtSite());
		Assert.AreEqual(0.0, f.CapturedPath.SpatialSteps.Single().Destination.RoutePositionMetres);
		f.SetLeaderPosition(0);
		Assert.IsTrue(AtSite());
	}

	private sealed class FixtureLawyer(IFuturemud world) : LawyerAI(new MudSharp.Models.ArtificialIntelligence
	{
		Name = "Counsel",
		Definition = """
			<Definition>
			  <OpenDoors>false</OpenDoors><UseKeys>false</UseKeys><SmashLockedDoors>false</SmashLockedDoors>
			  <MoveEvenIfObstructionInWay>false</MoveEvenIfObstructionInWay><UseDoorguards>false</UseDoorguards>
			  <CanBeEngagedAsCourtAppointedLawyer>true</CanBeEngagedAsCourtAppointedLawyer>
			  <CanBeHiredProg>1</CanBeHiredProg><FeeProg>0</FeeProg><HomeBaseProg>0</HomeBaseProg><BankAccountProg>0</BankAccountProg>
			</Definition>
			"""
	}, world)
	{
		public (IRoom? Target, ISpatialPath? Path) Route(ICharacter character) => GetSpatialPath(character);
	}

	private sealed class FixtureCrimePatrol(IFuturemud world) : CrimeTargetedPatrolStrategyBase(world, "", "fixture")
	{
		public override string HelpText => "";
		public override IEnumerable<ICrime> SelectDispatchCrimes(ILegalAuthority authority) => [];
		public void MoveTo(IPatrol patrol, IRoom room) => MoveLeaderToTargetNode(patrol, room);
	}

	private sealed class SpatialFixture
	{
		public Mock<IFuturemud> World { get; } = new();
		public Mock<IRoom> Room { get; } = new();
		public Mock<ICharacter> Leader { get; }
		public FollowingPath? CapturedPath { get; private set; }
		public double LeaderPosition { get; private set; } = 100;

		public SpatialFixture()
		{
			var route = new Mock<IRouteRoomDefinition>();
			route.SetupGet(x => x.Room).Returns(Room.Object);
			route.SetupGet(x => x.LengthMetres).Returns(10000);
			route.SetupGet(x => x.DefaultPositionMetres).Returns(0);
			route.SetupGet(x => x.MetresPerRoomEquivalent).Returns(1000);
			route.SetupGet(x => x.TopologyVersion).Returns(1);
			route.SetupGet(x => x.Landmarks).Returns([]);
			route.SetupGet(x => x.ExitAnchors).Returns([]);
			Room.SetupGet(x => x.Id).Returns(1);
			Room.SetupGet(x => x.RouteDefinition).Returns(route.Object);
			Room.SetupGet(x => x.SpatialType).Returns(RoomSpatialType.LinearRoute);
			var exits = new Mock<IExitManager>();
			exits.SetupGet(x => x.SpatialPathfinder).Returns(new SpatialPathfinder());
			World.SetupGet(x => x.ExitManager).Returns(exits.Object);
			World.SetupGet(x => x.FutureProgs).Returns(new All<MudSharp.FutureProg.IFutureProg>());
			Leader = CharacterAt(100);
			// Keep the created path pending without starting a timed movement.
			Leader.SetupGet(x => x.Movement).Returns(Mock.Of<IMovement>());
			Leader.Setup(x => x.AddEffect(It.IsAny<IEffect>()))
				.Callback<IEffect>(effect => CapturedPath = effect as FollowingPath);
		}

		public T Strategy<T>() where T : PatrolStrategyBase
		{
			// These movement paths use no equipment plans. Avoid their dependency on the global game list.
			var strategy = TestObjectFactory.CreateUninitialized<T>();
			typeof(PatrolStrategyBase).GetField("<Gameworld>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!
				.SetValue(strategy, World.Object);
			return strategy;
		}

		public Mock<ICharacter> CharacterAt(double position)
		{
			var character = new Mock<ICharacter>();
			character.SetupGet(x => x.Gameworld).Returns(World.Object);
			character.SetupGet(x => x.Location).Returns(Room.Object);
			character.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
			character.SetupGet(x => x.SpatialLocation).Returns(new SpatialLocation(Room.Object, RoomLayer.GroundLevel, position));
			character.SetupGet(x => x.State).Returns(CharacterState.Awake);
			return character;
		}

		public void SetLeaderPosition(double position)
		{
			LeaderPosition = position;
			Leader.SetupGet(x => x.SpatialLocation).Returns(new SpatialLocation(Room.Object, RoomLayer.GroundLevel, position));
		}
	}

	private static Mock<ICrime> CreateCrime(CrimeTypes crimeType, DateTime realTime, bool known)
	{
		var law = new Mock<ILaw>();
		law.SetupGet(x => x.CrimeType).Returns(crimeType);
		law.SetupGet(x => x.EnforcementStrategy).Returns(EnforcementStrategy.ArrestAndDetain);
		law.SetupGet(x => x.EnforcementPriority).Returns(10);
		law.SetupGet(x => x.CanBeArrested).Returns(true);

		var room = new Mock<MudSharp.Construction.IRoom>();
		var crime = new Mock<ICrime>();
		crime.SetupGet(x => x.IsKnownCrime).Returns(known);
		crime.SetupGet(x => x.HasBeenFinalised).Returns(false);
		crime.SetupGet(x => x.HasBeenEnforced).Returns(false);
		crime.SetupGet(x => x.CrimeLocation).Returns(room.Object);
		crime.SetupGet(x => x.RealTimeOfCrime).Returns(realTime);
		crime.SetupGet(x => x.Law).Returns(law.Object);
		return crime;
	}

}
