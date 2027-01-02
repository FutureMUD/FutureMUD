#nullable enable

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Body.Position;
using MudSharp.Body.Traits;
using MudSharp.RPG.Checks;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Vehicles;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.Movement;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Merits;
using MudSharp.RPG.Merits.CharacterMerits;
using RuntimeCharacter = MudSharp.Character.Character;

namespace MudSharp_Unit_Tests;

[TestClass]
public class MovementStaminaMeritTests
{
	private sealed class Fixture
	{
		internal readonly Mock<IFuturemud> World = new();
		internal readonly Mock<ICharacter> Actor = new();
		internal readonly List<IMerit> Merits = new();

		internal Fixture()
		{
			var progs = new All<IFutureProg>();
			foreach (var applies in new[] { false, true })
			{
				var prog = new Mock<IFutureProg>();
				prog.SetupGet(x => x.Id).Returns(applies ? 1 : 2);
				prog.Setup(x => x.ExecuteBool(It.IsAny<object[]>())).Returns(applies);
				progs.Add(prog.Object);
			}
			World.SetupGet(x => x.FutureProgs).Returns(progs);
			World.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
			Actor.SetupGet(x => x.Merits).Returns(Merits);
			MovementStaminaMerit.RegisterMeritInitialiser();
			SwimmingStaminaMerit.RegisterMeritInitialiser();
			FlyingStaminaMerit.RegisterMeritInitialiser();
		}

		internal IMerit Merit(long id, string type, double? multiplier, bool applies = true,
			MovementType modes = MovementType.All)
		{
			var definition = new XElement("Merit", new XAttribute("movetypes", (int)modes), new XElement("ApplicabilityProg", applies ? 1 : 2),
				new XElement("ChargenAvailableProg", 2), new XElement("DescriptionText", "@ move|moves efficiently"),
				new XElement("ChargenBlurb", "Movement physiology"));
			if (multiplier.HasValue) definition.SetAttributeValue("multiplier", multiplier.Value);
			return MeritFactory.LoadMerit(new MudSharp.Models.Merit
			{
				Id = id, Name = "Movement test " + id, Type = type, MeritScope = (int)MeritScope.Body,
				Definition = definition.ToString()
			}, World.Object);
		}
	}

	[TestMethod]
	public void Multiplier_UsesActualPostureAndRespectsApplicabilityAndFloatingMode()
	{
		var fixture = new Fixture();
		fixture.Merits.Add(fixture.Merit(10, "Movement Stamina Multiplier", 0.5, modes: MovementType.Upright));
		fixture.Merits.Add(fixture.Merit(11, "Movement Stamina Multiplier", 0.1, applies: false));
		Assert.AreEqual(0.5, RuntimeCharacter.MovementStaminaMeritMultiplier(fixture.Actor.Object, PositionStanding.Instance));
		Assert.AreEqual(1.0, RuntimeCharacter.MovementStaminaMeritMultiplier(fixture.Actor.Object, PositionProne.Instance));
		fixture.Merits.Add(fixture.Merit(12, "Movement Stamina Multiplier", 0.25, modes: MovementType.Floating));
		Assert.AreEqual(0.25, RuntimeCharacter.MovementStaminaMeritMultiplier(fixture.Actor.Object, PositionFloatingInZeroGravity.Instance));
		var misleadingSpeed = Mock.Of<IMoveSpeed>(x => x.Position == PositionStanding.Instance);
		Assert.AreEqual(1.0, RuntimeCharacter.MovementStaminaMeritMultiplier(fixture.Actor.Object, PositionProne.Instance, misleadingSpeed),
			"The charged posture takes precedence over a speed belonging to a different posture.");
	}

	[TestMethod]
	public void Multiplier_StacksDistinctApplicableGenericAndSpecificMeritsExactlyOnce()
	{
		var fixture = new Fixture();
		var general = fixture.Merit(10, "Movement Stamina Multiplier", 0.5);
		var swimming = fixture.Merit(11, "Swimming Stamina Multiplier", 0.8);
		var flying = fixture.Merit(12, "Flying Stamina Multiplier", 0.25);
		fixture.Merits.AddRange(new[] { general, general, swimming, swimming, flying,
			fixture.Merit(13, "Swimming Stamina Multiplier", 0.1, applies: false),
			fixture.Merit(14, "Flying Stamina Multiplier", 0.1, applies: false) });
		Assert.AreEqual(0.4, RuntimeCharacter.MovementStaminaMeritMultiplier(fixture.Actor.Object, PositionSwimming.Instance), 0.000001);
		Assert.AreEqual(0.125, RuntimeCharacter.MovementStaminaMeritMultiplier(fixture.Actor.Object, PositionFlying.Instance), 0.000001);
		Assert.AreEqual(0.5, RuntimeCharacter.MovementStaminaMeritMultiplier(fixture.Actor.Object, PositionClimbing.Instance), 0.000001);
	}

	[TestMethod]
	public void GenericMerit_LoadDefaultsAndInvalidValuesAreNeutralButDeliberateZeroSurvives()
	{
		var fixture = new Fixture();
		foreach (var multiplier in new double?[] { null, -1, double.NaN, double.PositiveInfinity })
		{
			fixture.Merits.Clear();
			fixture.Merits.Add(fixture.Merit(10, "Movement Stamina Multiplier", multiplier));
			Assert.AreEqual(1.0, RuntimeCharacter.MovementStaminaMeritMultiplier(fixture.Actor.Object, PositionStanding.Instance));
		}
		fixture.Merits.Clear();
		fixture.Merits.Add(fixture.Merit(10, "Movement Stamina Multiplier", 0));
		Assert.AreEqual(0.0, RuntimeCharacter.MovementStaminaMeritMultiplier(fixture.Actor.Object, PositionStanding.Instance));
	}

	[TestMethod]
	public void NativeGroundCost_AppliesConfiguredMeritAndLeavesOrdinaryCalculationUnchanged()
	{
		var fixture = new Fixture();
		var body = new Mock<IBody>();
		body.SetupGet(x => x.Merits).Returns(fixture.Merits);
		body.SetupGet(x => x.EncumbrancePercentage).Returns(0.4);
		body.SetupGet(x => x.CurrentSpeeds).Returns(new Dictionary<IPositionState, IMoveSpeed>());
		fixture.World.Setup(x => x.GetStaticDouble("StaminaMultiplierPerEncumbrancePercentage")).Returns(0.5);
		var terrain = Mock.Of<ITerrain>(x => x.StaminaCost == 2.0);
		var room = new Mock<IRoom>();
		room.Setup(x => x.Terrain(It.IsAny<IPerceiver>())).Returns(terrain);
		var mover = NativeMover.Create(fixture.World.Object, body.Object, room.Object);
		var speed = Mock.Of<IMoveSpeed>(x => x.Position == PositionStanding.Instance && x.StaminaMultiplier == 3.0);
		Assert.AreEqual(10.8, mover.GroundCost(speed), 0.000001);
		fixture.Merits.Add(fixture.Merit(10, "Movement Stamina Multiplier", 0.5, modes: MovementType.Upright));
		Assert.AreEqual(5.4, mover.GroundCost(speed), 0.000001);
	}

	[TestMethod]
	[DataRow(10.0, 0.85, 8.5)]
	[DataRow(20.0, 0.85, 17.0)]
	[DataRow(10.0, 1.0, 10.0)]
	public void JointStep_AdmitsOnlyAffordableWalkersAndChargesPreviewOnce(double terrainCost, double multiplier, double expected)
	{
		var trip = new PartyTravelTests.Trip();
		trip.World.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		trip.World.SetupGet(x => x.Vehicles).Returns(new All<IVehicle>());
		trip.Origin.Setup(x => x.Terrain(It.IsAny<IPerceiver>())).Returns(Mock.Of<ITerrain>(x => x.StaminaCost == terrainCost));
		trip.Exit.SetupGet(x => x.Exit).Returns(Mock.Of<IExit>());
		trip.Leader.SetupGet(x => x.Merits).Returns([PartyTravelTests.Guide(walking: multiplier, warning: 0).Object]);
		trip.Party.Leave(trip.Companion.Object);
		var body = new Mock<IBody>();
		body.SetupGet(x => x.Race.RaceUsesStamina).Returns(true);
		body.SetupGet(x => x.PositionState).Returns(PositionStanding.Instance);
		body.Setup(x => x.GetNoSave()).Returns(true);
		var speed = Mock.Of<IMoveSpeed>(x => x.Position == PositionStanding.Instance && x.StaminaMultiplier == 1.0);
		body.SetupGet(x => x.CurrentSpeeds).Returns(new Dictionary<IPositionState, IMoveSpeed> { [PositionStanding.Instance] = speed });
		var available = expected - 0.01;
		body.Setup(x => x.CanSpendStamina(It.IsAny<double>())).Returns<double>(cost => cost <= available);
		var actor = NativeMover.Create(trip.World.Object, body.Object, trip.Origin.Object);
		actor.Attach(trip.Party);
		trip.Party.LeaveNoneBehind = true;
		Assert.IsFalse(Movement.CanStartMovement(trip.Leader.Object, trip.Exit.Object));
		available = expected;
		Assert.IsTrue(Movement.CanStartMovement(trip.Leader.Object, trip.Exit.Object));
		var step = trip.Start();
		body.Verify(x => x.SpendStamina(It.IsAny<double>()), Times.Never);
		trip.Leader.SetupGet(x => x.Location).Returns(trip.Destination.Object);
		actor.ExecuteMove(step);
		body.Verify(x => x.SpendStamina(expected), Times.Once);
		body.Verify(x => x.SpendStamina(It.IsAny<double>()), Times.Once);
	}

	[TestMethod]
	public void LeaderSpeedPreview_UsesDiscountOnlyForASharedWalk()
	{
		var trip = new PartyTravelTests.Trip();
		trip.World.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		trip.World.SetupGet(x => x.Vehicles).Returns(new All<IVehicle>());
		trip.Origin.Setup(x => x.Terrain(It.IsAny<IPerceiver>())).Returns(Mock.Of<ITerrain>(x => x.StaminaCost == 10));
		var body = new Mock<IBody>();
		body.SetupGet(x => x.Race.RaceUsesStamina).Returns(true);
		body.SetupGet(x => x.PositionState).Returns(PositionStanding.Instance);
		body.SetupGet(x => x.Merits).Returns([PartyTravelTests.Guide().Object]);
		var fast = Mock.Of<IMoveSpeed>(x => x.Position == PositionStanding.Instance && x.StaminaMultiplier == 1 && x.Multiplier == 1);
		var slow = Mock.Of<IMoveSpeed>(x => x.Position == PositionStanding.Instance && x.StaminaMultiplier == 0.5 && x.Multiplier == 2);
		body.SetupGet(x => x.Speeds).Returns([fast, slow]);
		body.SetupGet(x => x.CurrentSpeeds).Returns(new Dictionary<IPositionState, IMoveSpeed> { [PositionStanding.Instance] = slow });
		body.Setup(x => x.CanSpendStamina(It.IsAny<double>())).Returns<double>(cost => cost <= 8.5);
		var actor = NativeMover.Create(trip.World.Object, body.Object, trip.Origin.Object);
		actor.Attach(trip.Party);
		trip.Party.SetLeader(actor);
		Assert.AreSame(fast, trip.Party.CouldMove(false, PositionStanding.Instance).Speed);
		trip.Party.Leave(trip.Leader.Object);
		trip.Party.Leave(trip.Companion.Object);
		Assert.AreSame(slow, actor.CouldMove(false, PositionStanding.Instance).Speed);
		body.Verify(x => x.SpendStamina(It.IsAny<double>()), Times.Never);
	}

	[TestMethod]
	public void Climb_AssistanceDoesNotBypassExhaustionOrChargeTwice()
	{
		var trip = new PartyTravelTests.Trip();
		trip.World.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		trip.World.Setup(x => x.GetStaticDouble("ClimbingTickStaminaUsage")).Returns(7);
		var body = new Mock<IBody>();
		body.Setup(x => x.CanSee(trip.Leader.Object, It.IsAny<PerceiveIgnoreFlags>())).Returns(true);
		var actor = NativeMover.Create(trip.World.Object, body.Object, trip.Origin.Object);
		actor.Attach(trip.Party);
		var check = new Mock<ICheck>();
		trip.World.Setup(x => x.GetCheck(CheckType.ClimbCheck)).Returns(check.Object);
		check.Setup(x => x.CheckAgainstAllDifficulties(actor, Difficulty.Normal, null, null, 0,
			TraitUseType.Practical, It.IsAny<(string, object)[]>())).Returns(new Dictionary<Difficulty, CheckOutcome>
			{ [Difficulty.Normal] = new() { Outcome = Outcome.Pass } });
		Assert.IsFalse(actor.DoClimbMovementCheck(Difficulty.Normal));
		Assert.AreEqual(0, check.Invocations.Count);
		body.Verify(x => x.SpendStamina(It.IsAny<double>()), Times.Never);
		body.Setup(x => x.CanSpendStamina(7)).Returns(true);
		Assert.IsTrue(actor.DoClimbMovementCheck(Difficulty.Normal));
		body.Verify(x => x.SpendStamina(7), Times.Once);
		Assert.AreEqual(1, check.Invocations.Count);
		var parameters = ((string, object)[])check.Invocations[0].Arguments[6]!;
		Assert.AreEqual((CheckEvaluationContext.FlatBonusParameterName, (object)10.0), parameters[0]);
	}

	private sealed class NativeMover : RuntimeCharacter, IMove
	{
		private NativeMover() : base(null!, null!, true) { }

		internal static NativeMover Create(IFuturemud world, IBody body, IRoom room)
		{
			var mover = (NativeMover)RuntimeHelpers.GetUninitializedObject(typeof(NativeMover));
			typeof(LateKeywordedInitialisingItem).GetField("<Gameworld>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(mover, world);
			typeof(RuntimeCharacter).GetField("_merits", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(mover, new List<IMerit>());
			mover.Body = body;
			mover.Location = room;
			return mover;
		}

		object? IFormatProvider.GetFormat(Type? formatType) => formatType is null ? null : GetFormat(formatType);
		double IMove.MoveSpeed(IRoomExit exit) => 1000;

		internal void Attach(Party party)
		{
			SetNoSave(true);
			OutputHandler = Mock.Of<IOutputHandler>();
			typeof(RuntimeCharacter).GetField("_riders", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(this, new List<ICharacter>());
			typeof(RuntimeCharacter).GetField("_state", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(this, CharacterState.Awake);
			typeof(PerceivedItem).GetProperty(nameof(EffectHandler))!.SetValue(this, new EffectHandler(this));
			Party = party;
			party.Join(this);
		}

		internal double GroundCost(IMoveSpeed speed) => StaminaForMovement(PositionStanding.Instance, speed, 1.5, false);
	}
}
