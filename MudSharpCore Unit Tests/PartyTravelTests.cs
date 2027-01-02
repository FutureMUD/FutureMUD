#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.Movement;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Merits;
using MudSharp.RPG.Merits.Interfaces;
using MudSharp.Traps;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PartyTravelTests
{
	internal static Mock<IPartyTravelMerit> Guide(long id = 1, double walking = 0.85, double climb = 10,
		double footing = 10, double warning = 0.2)
	{
		var merit = new Mock<IPartyTravelMerit>();
		merit.SetupGet(x => x.Id).Returns(id);
		merit.SetupGet(x => x.WalkingMultiplier).Returns(walking);
		merit.SetupGet(x => x.ClimbBonus).Returns(climb);
		merit.SetupGet(x => x.FootingBonus).Returns(footing);
		merit.SetupGet(x => x.WarningChance).Returns(warning);
		merit.Setup(x => x.Applies(It.IsAny<IHaveMerits>())).Returns(true);
		return merit;
	}

	internal static Party Join(Mock<ICharacter> leader, Mock<ICharacter> companion)
	{
		var party = new Party(leader.Object);
		party.Join(companion.Object);
		foreach (var member in new[] { leader, companion })
		{
			member.SetupGet(x => x.Party).Returns(party);
			member.SetupGet(x => x.State).Returns(CharacterState.Awake);
			member.Setup(x => x.CanSee(It.IsAny<IPerceivable>(), It.IsAny<PerceiveIgnoreFlags>())).Returns(true);
			member.Setup(x => x.GetProximity(It.IsAny<IPerceivable>())).Returns(Proximity.Immediate);
			member.SetupGet(x => x.PositionState).Returns(PositionStanding.Instance);
		}
		leader.SetupGet(x => x.Merits).Returns([Guide().Object]);
		return party;
	}

	internal sealed class Trip
	{
		internal readonly Mock<IFuturemud> World = new();
		internal readonly Mock<IRoom> Origin = new();
		internal readonly Mock<IRoom> Destination = new();
		internal readonly Mock<IRoomExit> Exit = new();
		internal readonly Mock<ICharacter> Leader = new();
		internal readonly Mock<ICharacter> Companion = new();
		internal readonly Party Party;

		internal Trip()
		{
			World.Setup(x => x.GetStaticDouble("MaximumMoveTimeMilliseconds")).Returns(5000);
			Origin.Setup(x => x.Terrain(It.IsAny<IPerceiver>())).Returns(Mock.Of<ITerrain>());
			Origin.SetupGet(x => x.Gameworld).Returns(World.Object);
			Destination.SetupGet(x => x.Gameworld).Returns(World.Object);
			Exit.SetupGet(x => x.Origin).Returns(Origin.Object);
			Exit.SetupGet(x => x.Destination).Returns(Destination.Object);
			Exit.Setup(x => x.MovementTransition(It.IsAny<ICharacter>()))
				.Returns((RoomMovementTransition.GroundToGround, RoomLayer.GroundLevel));
			var id = 0L;
			foreach (var member in new[] { Leader, Companion })
			{
				member.SetupGet(x => x.Id).Returns(++id);
				member.SetupGet(x => x.InstanceId).Returns(id);
				member.SetupGet(x => x.Gameworld).Returns(World.Object);
				member.SetupGet(x => x.Location).Returns(Origin.Object);
				member.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
				member.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
				member.Setup(x => x.ColocatedWith(It.IsAny<IPerceivable>())).Returns(true);
				member.Setup(x => x.CanMove(Exit.Object, It.IsAny<CanMoveFlags>())).Returns(CanMoveResponse.True);
				member.Setup(x => x.MoveSpeed(Exit.Object)).Returns(id * 1000);
				member.SetupGet(x => x.CurrentSpeed).Returns(Mock.Of<IMoveSpeed>(x => x.Position == PositionStanding.Instance));
			}
			Party = Join(Leader, Companion);
		}

		internal Movement Start() => (Movement)Movement.CreateMovement(Leader.Object, Exit.Object);
	}

	[TestMethod]
	public void Step_UsesOuterPhysicalLeaderAndBestApplicableFieldsOnce()
	{
		var f = new Trip();
		var first = Guide();
		var stronger = Guide(2, 0.9, 14, 6, 0.3);
		var disabled = Guide(3, 0.1, 50);
		disabled.Setup(x => x.Applies(It.IsAny<IHaveMerits>())).Returns(false);
		f.Leader.SetupGet(x => x.Merits).Returns([first.Object, first.Object, stronger.Object, disabled.Object]);
		f.Companion.SetupGet(x => x.Merits).Returns([Guide(4, 0.2, 50).Object]);
		var child = new Party(f.Companion.Object);
		f.Party.Leave(f.Companion.Object);
		child.JoinParty(f.Party);
		f.Companion.SetupGet(x => x.Party).Returns(child);
		var step = f.Start();
		Assert.AreEqual(TimeSpan.FromSeconds(2), step.Duration);
		Assert.AreEqual(0.85, step.WalkingMultiplier(f.Leader.Object));
		Assert.AreEqual(0.85, step.WalkingMultiplier(f.Companion.Object));
		first.Verify(x => x.Applies(f.Leader.Object), Times.Once);
		Assert.AreEqual(new PartyTravel(0.85, 14, 10, 0.3), PartyTravel.Support(f.Companion.Object));
		f.Companion.SetupGet(x => x.Location).Returns(f.Destination.Object);
		Assert.AreEqual(0.85, step.WalkingMultiplier(f.Companion.Object));
		Assert.AreEqual(0.0, PartyTravel.Support(f.Companion.Object).Climb);
		step.Cancel();
		Assert.AreEqual(1.0, step.WalkingMultiplier(f.Leader.Object));
	}

	[TestMethod]
	public void Step_RechecksLeadershipCapabilityAndActualParticipants()
	{
		var f = new Trip();
		f.Party.SetLeader(f.Companion.Object);
		Assert.AreEqual(1.0, f.Start().WalkingMultiplier(f.Leader.Object));
		f.Party.SetLeader(f.Leader.Object);
		f.Leader.SetupGet(x => x.State).Returns(CharacterState.Unconscious);
		Assert.AreEqual(1.0, f.Start().WalkingMultiplier(f.Companion.Object));
		f.Leader.SetupGet(x => x.State).Returns(CharacterState.Awake);
		f.Companion.SetupGet(x => x.Movement).Returns(Mock.Of<IMovement>());
		Assert.AreEqual(1.0, f.Start().WalkingMultiplier(f.Leader.Object));
		f.Party.LeaveNoneBehind = true;
		Assert.IsFalse(Movement.CanStartMovement(f.Leader.Object, f.Exit.Object));
		f.Companion.SetupGet(x => x.Movement).Returns((IMovement)null!);
		var step = f.Start();
		var otherBody = Mock.Of<ICharacter>(x => x.Id == 1 && x.InstanceId == 99);
		Assert.AreEqual(1.0, step.WalkingMultiplier(otherBody));
		step.CancelForMoverOnly(f.Companion.Object);
		Assert.AreEqual(1.0, step.WalkingMultiplier(f.Leader.Object));
	}

	[TestMethod]
	public void Support_RequiresImmediateDistanceSightAndSameLayerOnEveryCheck()
	{
		var f = new Trip();
		Assert.AreEqual(10, PartyTravel.Support(f.Leader.Object).Climb);
		f.Leader.Setup(x => x.GetProximity(f.Companion.Object)).Returns(Proximity.Proximate);
		Assert.AreEqual(0, PartyTravel.Support(f.Companion.Object).Climb);
		f.Leader.Setup(x => x.InVicinity(f.Companion.Object)).Returns(true);
		Assert.AreEqual(10, PartyTravel.Support(f.Companion.Object).Climb);
		f.Companion.SetupGet(x => x.RoomLayer).Returns(RoomLayer.InTrees);
		Assert.AreEqual(0, PartyTravel.Support(f.Leader.Object).Footing);
		f.Companion.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		f.Companion.Setup(x => x.CanSee(f.Leader.Object, It.IsAny<PerceiveIgnoreFlags>())).Returns(false);
		Assert.AreEqual(0, PartyTravel.Support(f.Companion.Object).Climb);
	}

	[TestMethod]
	public void Walking_ExcludesNonWalkingAndIndependentParticipants()
	{
		var f = new Trip();
		f.Leader.SetupGet(x => x.Merits).Returns([]);
		Assert.AreEqual(1, f.Start().WalkingMultiplier(f.Leader.Object));
		f.Leader.SetupGet(x => x.Merits).Returns([Guide().Object]);
		foreach (var transition in new[] { RoomMovementTransition.SwimOnly, RoomMovementTransition.FlyOnly,
			         RoomMovementTransition.TreesToTrees, RoomMovementTransition.FallExit })
		{
			f.Exit.Setup(x => x.MovementTransition(f.Companion.Object)).Returns((transition, RoomLayer.GroundLevel));
			Assert.AreEqual(1, f.Start().WalkingMultiplier(f.Leader.Object));
		}
		f.Exit.Setup(x => x.MovementTransition(f.Companion.Object))
			.Returns((RoomMovementTransition.GroundToGround, RoomLayer.GroundLevel));
		Assert.AreEqual(0.85, f.Start().WalkingMultiplier(f.Companion.Object));
		Assert.AreEqual(1, ((Movement)Movement.CreateMovement(f.Companion.Object, f.Exit.Object))
			.WalkingMultiplier(f.Companion.Object));
		f.Companion.SetupGet(x => x.Combat).Returns(Mock.Of<MudSharp.Combat.ICombat>());
		Assert.IsNull(PartyTravel.Preview(f.Leader.Object, f.Exit.Object));
		f.Companion.SetupGet(x => x.Combat).Returns((MudSharp.Combat.ICombat)null!);
		f.Companion.SetupGet(x => x.Riders).Returns([Mock.Of<ICharacter>()]);
		Assert.IsNull(PartyTravel.Preview(f.Leader.Object, f.Exit.Object));
		f.Companion.SetupGet(x => x.Riders).Returns([]);
		f.Companion.SetupGet(x => x.RidingMount).Returns(Mock.Of<ICharacter>());
		Assert.IsNull(PartyTravel.Preview(f.Leader.Object, f.Exit.Object));
		f.Companion.SetupGet(x => x.RidingMount).Returns((ICharacter)null!);
		f.Companion.SetupGet(x => x.PositionState).Returns(PositionProne.Instance);
		Assert.IsNull(PartyTravel.Preview(f.Leader.Object, f.Exit.Object));
		f.Companion.SetupGet(x => x.PositionState).Returns(PositionStanding.Instance);
		f.Origin.Setup(x => x.Terrain(It.IsAny<IPerceiver>())).Returns(Mock.Of<ITerrain>(x => x.GravityModel == GravityModel.ZeroGravity));
		Assert.IsNull(PartyTravel.Preview(f.Leader.Object, null));
	}

	[TestMethod]
	public void Inspection_OnlyDisclosesVisibleSupportAndNeverNamesTheMerit()
	{
		var f = new Trip();
		var guide = Guide();
		guide.SetupGet(x => x.Name).Returns("Secret training");
		f.Leader.SetupGet(x => x.Merits).Returns([guide.Object]);
		var status = PartyTravel.Describe(f.Leader.Object);
		StringAssert.Contains(status, "85");
		Assert.IsFalse(status.Contains("Secret training"));
		f.Leader.Setup(x => x.CanSee(f.Companion.Object, It.IsAny<PerceiveIgnoreFlags>())).Returns(false);
		Assert.IsFalse(PartyTravel.Describe(f.Leader.Object).Contains("85"));
		f.Companion.Setup(x => x.CanSee(f.Leader.Object, It.IsAny<PerceiveIgnoreFlags>())).Returns(false);
		Assert.IsFalse(PartyTravel.Describe(f.Companion.Object).Contains("85"));
	}

	private static TrapEffect Trap(Trip trip, TrapTriggerType type, TimeSpan cooldown = default,
		bool filtered = false)
	{
		var template = new Mock<ITrapTemplate>();
		template.SetupGet(x => x.Id).Returns(81);
		template.SetupGet(x => x.RevisionNumber).Returns(1);
		template.SetupGet(x => x.Charges).Returns(4);
		template.SetupGet(x => x.Cooldown).Returns(cooldown);
		var trigger = new TrapTriggerDefinition(type);
		Assert.IsTrue(trigger.SetParameter("triggerEcho", "A wire snaps."));
		if (filtered) Assert.IsTrue(trigger.SetParameter("filterprog", "42"));
		var payload = new TrapPayloadDefinition(TrapPayloadType.DirectDamage);
		Assert.IsTrue(payload.SetParameter("damage", "1"));
		payload.SetDelay(TimeSpan.FromSeconds(2));
		payload.SetTargetSelector(TrapTargetSelector.Triggerer);
		template.SetupGet(x => x.Triggers).Returns([trigger]);
		template.SetupGet(x => x.Payloads).Returns([payload]);
		var templates = new RevisableAll<ITrapTemplate> { template.Object };
		trip.World.SetupGet(x => x.TrapTemplates).Returns(templates);
		trip.World.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		var spot = new Mock<ICheck>();
		spot.Setup(x => x.Check(It.IsAny<IPerceivableHaveTraits>(), It.IsAny<Difficulty>(), It.IsAny<IPerceivable>(),
			It.IsAny<IUseTrait>(), It.IsAny<double>(), It.IsAny<TraitUseType>(), It.IsAny<(string, object)[]>()))
			.Returns(new CheckOutcome { Outcome = Outcome.Fail });
		trip.World.Setup(x => x.GetCheck(CheckType.SpotTrapCheck)).Returns(spot.Object);
		return new TrapEffect(type == TrapTriggerType.RoomEntry ? trip.Exit.Object.Destination : trip.Origin.Object, template.Object);
	}

	[TestMethod]
	[DataRow(true, true)]
	[DataRow(true, false)]
	[DataRow(false, true)]
	[DataRow(false, false)]
	public void Entry_OneDecisionPerTrapAndPassageAcrossWitnessOrder(bool success, bool reverse)
	{
		var f = new Trip();
		var trap = Trap(f, TrapTriggerType.RoomEntry);
		Assert.IsTrue(Movement.CanStartMovement(f.Leader.Object, f.Exit.Object));
		var step = f.Start();
		var rolls = 0;
		step.WarningRoll = () => { rolls++; return success ? 0.1 : 0.2; };
		var members = step.CharacterMovers.ToArray();
		Assert.AreEqual(2, members.Length);
		if (reverse) Array.Reverse(members);
		foreach (var member in members)
		{
			Assert.AreEqual(!success, trap.HandleEvent(EventType.CharacterEnterRoomWitness,
				member, f.Destination.Object, f.Exit.Object, f.Destination.Object, step));
			Assert.IsFalse(trap.IsKnownBy(member));
		}
		Assert.AreEqual(1, rolls);
		Assert.AreEqual(success ? 4 : 2, trap.ChargesRemaining);
		Assert.AreEqual(TrapState.Armed, trap.State);
		foreach (var member in members)
			Mock.Get(member.OutputHandler).Verify(x => x.Send(It.Is<string>(s => s.Contains("warn")), true, false),
				Times.Exactly(success ? 1 : 0));
		Assert.AreEqual(success ? 0 : 2, f.Destination.Invocations.Count(x =>
			x.Method.Name == "AddEffect" && x.Arguments[0] is TrapPayloadScheduleEffect));
		Assert.AreEqual(success ? 0 : 2, f.Origin.Invocations.Count(x => x.Method.Name == "HandleRoomEcho"));
		var second = Trap(f, TrapTriggerType.RoomEntry);
		second.HandleEvent(EventType.CharacterEnterRoomWitness, members[0], f.Destination.Object, f.Exit.Object, f.Destination.Object, step);
		Assert.AreEqual(2, rolls);
		step.Cancel();
		Assert.IsTrue(trap.HandleEvent(EventType.CharacterEnterRoomWitness, members[0], f.Destination.Object, f.Exit.Object, f.Destination.Object, step));
		Assert.AreEqual(2, rolls);
	}

	[TestMethod]
	public void Exit_FiltersAndKnownAvoidancePrecedeWarningAndFailureKeepsCooldown()
	{
		var f = new Trip();
		var step = f.Start();
		var rolls = 0;
		step.WarningRoll = () => { rolls++; return 0.8; };
		bool Trigger(TrapEffect trap, ICharacter actor) => trap.HandleEvent(EventType.CharacterBeginMovementWitness,
			actor, f.Origin.Object, f.Exit.Object, f.Origin.Object, step);
		Assert.IsFalse(Trigger(Trap(f, TrapTriggerType.ExitTraversal, filtered: true), f.Leader.Object));
		var trap = Trap(f, TrapTriggerType.ExitTraversal, TimeSpan.FromSeconds(3));
		var known = new TrapKnowledgeEffect(f.Leader.Object, trap.InstanceId, trap.TemplateId, trap.TemplateRevision);
		f.Leader.Setup(x => x.EffectsOfType<TrapKnowledgeEffect>(It.IsAny<Predicate<TrapKnowledgeEffect>>())).Returns([known]);
		var avoid = new Mock<ICheck>();
		avoid.Setup(x => x.Check(f.Leader.Object, It.IsAny<Difficulty>(), f.Leader.Object, It.IsAny<IUseTrait>(),
			It.IsAny<double>(), It.IsAny<TraitUseType>(), It.IsAny<(string, object)[]>()))
			.Returns(new CheckOutcome { Outcome = Outcome.Pass });
		f.World.Setup(x => x.GetCheck(CheckType.AvoidTrapCheck)).Returns(avoid.Object);
		Assert.IsFalse(Trigger(trap, f.Leader.Object));
		Assert.AreEqual(0, rolls);
		Assert.IsTrue(Trigger(trap, f.Companion.Object));
		Assert.AreEqual(1, rolls);
		Assert.AreEqual(3, trap.ChargesRemaining);
		Assert.AreEqual(TrapState.CoolingDown, trap.State);
		Assert.AreEqual(1, f.Origin.Invocations.Count(x => x.Method.Name == "AddEffect" && x.Arguments[0] is TrapResetEffect));
	}

	[TestMethod]
	public void Entry_WithoutAttributionAndForcedActivationBypassSuccessfulWarning()
	{
		var f = new Trip();
		var trap = Trap(f, TrapTriggerType.RoomEntry);
		var step = f.Start();
		step.WarningRoll = () => 0;
		Assert.IsFalse(trap.HandleEvent(EventType.CharacterEnterRoomWitness, f.Leader.Object,
			f.Destination.Object, f.Exit.Object, f.Destination.Object, step));
		Assert.IsTrue(trap.HandleEvent(EventType.CharacterEnterRoomWitness, f.Leader.Object,
			f.Destination.Object, f.Exit.Object, f.Destination.Object));
		Assert.IsTrue(trap.ForceTrigger(f.Leader.Object));
		Assert.AreEqual(2, trap.ChargesRemaining);
	}

	[TestMethod]
	public void Exit_NewPartyMakesANewDecisionAndUnrelatedTravellerIsUnprotected()
	{
		var f = new Trip();
		var trap = Trap(f, TrapTriggerType.ExitTraversal);
		var first = f.Start();
		first.WarningRoll = () => 0;
		bool Cross(ICharacter actor, Movement movement) => trap.HandleEvent(EventType.CharacterBeginMovementWitness,
			actor, f.Origin.Object, f.Exit.Object, f.Origin.Object, movement);
		Assert.IsFalse(Cross(f.Leader.Object, first));
		var other = new Trip();
		other.Leader.SetupGet(x => x.Id).Returns(301);
		other.Companion.SetupGet(x => x.Id).Returns(302);
		other.Leader.SetupGet(x => x.InstanceId).Returns(301);
		other.Companion.SetupGet(x => x.InstanceId).Returns(302);
		foreach (var member in new[] { other.Leader, other.Companion })
		{
			member.SetupGet(x => x.Location).Returns(f.Origin.Object);
			member.Setup(x => x.CanMove(f.Exit.Object, It.IsAny<CanMoveFlags>())).Returns(CanMoveResponse.True);
		}
		Assert.IsTrue(Cross(other.Companion.Object, first));
		var second = (Movement)Movement.CreateMovement(other.Leader.Object, f.Exit.Object);
		var rolls = 0;
		second.WarningRoll = () => { rolls++; return 0.98; };
		Assert.IsTrue(Cross(other.Leader.Object, second));
		Assert.AreEqual(1, rolls);
		Assert.AreEqual(2, trap.ChargesRemaining);
	}

	[TestMethod]
	public void RoomRegistration_AttributesEveryArrivalWitnessToOneSharedPassage()
	{
		var f = new Trip();
		var room = new Room(f.Destination.Object, -12);
		f.Exit.SetupGet(x => x.Destination).Returns(room);
		var trap = Trap(f, TrapTriggerType.RoomEntry);
		var witness = new Mock<ICharacter>();
		room.SetNativeCharacterMembership(witness.Object, true);
		witness.Setup(x => x.HandleEvent(EventType.CharacterEnterRoomWitness, It.IsAny<object[]>()))
			.Returns<EventType, object[]>((type, args) => trap.HandleEvent(type, args));
		var step = f.Start();
		var rolls = 0;
		step.WarningRoll = () => { rolls++; return 0; };
		room.RegisterMovement(step);
		witness.Verify(x => x.HandleEvent(EventType.CharacterEnterRoomWitness, It.IsAny<object[]>()), Times.Exactly(2));
		Assert.AreEqual(1, rolls);
		Assert.AreEqual(4, trap.ChargesRemaining);
	}
}
