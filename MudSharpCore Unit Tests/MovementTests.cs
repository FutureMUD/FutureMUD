#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Commands;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Events;
using MudSharp.Form.Shape;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.Movement;
using MudSharp.PerceptionEngine;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class MovementTests
{
	[TestMethod]
	[DataRow(true, true, EventType.CharacterBeginMovementWitness)]
	[DataRow(true, false, EventType.CharacterEnterRoomWitness)]
	[DataRow(false, true, EventType.CharacterEnterRoomWitness)]
	[DataRow(false, false, EventType.CharacterEnterRoomFinishWitness)]
	public void MovementWitnesses_RemovingThemselvesDuringDispatch_OtherWitnessesStillReceiveTheEvent(
		bool registering, bool origin, EventType expected)
	{
		var template = new Mock<IRoom>();
		template.SetupGet(x => x.Gameworld).Returns(Mock.Of<IFuturemud>());
		var room = new Room(template.Object, -11);
		var exit = new Mock<IRoomExit>();
		exit.SetupGet(x => x.Origin).Returns(origin ? room : Mock.Of<IRoom>());
		exit.SetupGet(x => x.Destination).Returns(origin ? Mock.Of<IRoom>() : room);
		var mover = CreateMoverMock(new Queue<string>());
		var body = new Mock<IBody>();
		mover.SetupGet(x => x.Body).Returns(body.Object);
		var movement = new Mock<IMovement>();
		movement.SetupGet(x => x.Exit).Returns(exit.Object);
		movement.SetupGet(x => x.CharacterMovers).Returns([mover.Object]);

		var departing = new Mock<ICharacter>();
		var remaining = new Mock<ICharacter>();
		var newcomer = new Mock<ICharacter>();
		room.SetNativeCharacterMembership(departing.Object, true);
		room.SetNativeCharacterMembership(remaining.Object, true);
		departing.Setup(x => x.HandleEvent(expected, It.IsAny<object[]>())).Callback(() =>
		{
			room.SetNativeCharacterMembership(departing.Object, false);
			room.SetNativeCharacterMembership(newcomer.Object, true);
		});
		var removed = new Mock<IGameItem>();
		var retained = new Mock<IGameItem>();
		var equipment = new List<IGameItem> { removed.Object, retained.Object };
		body.SetupGet(x => x.ExternalItems).Returns(equipment);
		removed.Setup(x => x.HandleEvent(expected, It.IsAny<object[]>())).Callback(() => equipment.Remove(removed.Object));

		if (registering)
		{
			room.RegisterMovement(movement.Object);
		}
		else
		{
			room.ResolveMovement(movement.Object);
		}

		departing.Verify(x => x.HandleEvent(expected, It.IsAny<object[]>()), Times.Once);
		remaining.Verify(x => x.HandleEvent(expected, It.IsAny<object[]>()), Times.Once);
		newcomer.Verify(x => x.HandleEvent(expected, It.IsAny<object[]>()), Times.Never);
		removed.Verify(x => x.HandleEvent(expected, It.IsAny<object[]>()), Times.Once);
		retained.Verify(x => x.HandleEvent(expected, It.IsAny<object[]>()), Times.Once);
	}

	[TestMethod]
	public void CharacterCommandManager_AttachedForceSuffix_NormalisesMovementCommand()
	{
		var manager = new CharacterCommandManager();
		var command = new Command<ICharacter>((_, _) => { }, name: "Move");
		manager.Add("east", command);
		var actor = new Mock<ICharacter>();
		var input = "east! (carefully)";

		var result = manager.LocateCommand(actor.Object, ref input);

		Assert.AreSame(command, result);
		Assert.AreEqual("east ! (carefully)", input);
	}

	[TestMethod]
	public void CreateMovement_ForcedSafeMovement_UsesIgnoreSafeMovementFlag()
	{
		var exit = new Mock<IRoomExit>();
		var destination = new Mock<IRoom>();
		exit.SetupGet(x => x.Destination).Returns(destination.Object);
		var mover = CreateMoverMock(new Queue<string>());
		mover.Setup(x => x.CanMove(exit.Object, CanMoveFlags.None))
			.Returns(new CanMoveResponse { Result = false, ErrorMessage = "Safe movement warning." });
		mover.Setup(x => x.CanMove(exit.Object, CanMoveFlags.IgnoreSafeMovement))
			.Returns(CanMoveResponse.True);

		var movement = Movement.CreateMovement(mover.Object, exit.Object, ignoreSafeMovement: true);

		Assert.IsNotNull(movement);
		mover.Verify(x => x.CanMove(exit.Object, CanMoveFlags.IgnoreSafeMovement), Times.Once);
		mover.Verify(x => x.CanMove(exit.Object, CanMoveFlags.None), Times.Never);
	}

	[TestMethod]
	public void IntermediateStep_ForcedSafeMovement_PreservesConfirmationDuringRevalidation()
	{
		var origin = new Mock<IRoom>();
		var destination = new Mock<IRoom>();
		destination.SetupGet(x => x.Characters).Returns([]);
		var exit = new Mock<IRoomExit>();
		exit.SetupGet(x => x.Origin).Returns(origin.Object);
		exit.SetupGet(x => x.Destination).Returns(destination.Object);
		var mover = CreateMoverMock(new Queue<string>());
		var body = new Mock<IBody>();
		mover.SetupGet(x => x.Body).Returns(body.Object);
		mover.Setup(x => x.CanMove(exit.Object, CanMoveFlags.None))
			.Returns(new CanMoveResponse { Result = false, ErrorMessage = "Safe movement warning." });
		mover.Setup(x => x.CanMove(exit.Object, CanMoveFlags.IgnoreSafeMovement))
			.Returns(CanMoveResponse.True);
		mover.Setup(x => x.CanCross(exit.Object)).Returns((true, null!));

		var movement = new Movement(
			mover.Object,
			null!,
			Enumerable.Empty<ICharacter>(),
			Enumerable.Empty<ICharacter>(),
			[mover.Object],
			Enumerable.Empty<ICharacter>(),
			Enumerable.Empty<IPerceivable>(),
			Enumerable.Empty<Dragging>(),
			exit.Object,
			ignoreSafeMovement: true);

		movement.IntermediateStep();

		Assert.IsFalse(movement.Cancelled);
		mover.Verify(x => x.CanMove(exit.Object, CanMoveFlags.IgnoreSafeMovement), Times.Once);
		mover.Verify(x => x.CanMove(exit.Object, CanMoveFlags.None), Times.Never);
		mover.Verify(x => x.ExecuteMove(movement, It.IsAny<IMoveSpeed>()), Times.Once);
	}

	[TestMethod]
	public void ExecuteMove_SwimToLand_ChoosesLandMovementPosition()
	{
		var movementSource = File.ReadAllText(GetCoreSourcePath("Character", "CharacterMovement.cs"));
		var executeMoveStart = movementSource.IndexOf("public void ExecuteMove(IMovement movement",
			StringComparison.Ordinal);
		Assert.IsTrue(executeMoveStart >= 0, "Character.ExecuteMove should exist.");
		var transitionStart = movementSource.IndexOf("case RoomMovementTransition.SwimToLand:",
			executeMoveStart, StringComparison.Ordinal);
		Assert.IsTrue(transitionStart >= 0, "ExecuteMove should handle SwimToLand transitions.");
		var transitionEnd = movementSource.IndexOf("break;", transitionStart, StringComparison.Ordinal);

		Assert.IsTrue(transitionEnd > transitionStart, "The SwimToLand transition should terminate with break.");
		var transitionBlock = movementSource[transitionStart..transitionEnd];
		StringAssert.Contains(transitionBlock, "MostUprightLandMovementPosition()");
		StringAssert.Contains(transitionBlock, "PositionSprawled.Instance");
		Assert.IsFalse(transitionBlock.Contains("SetPosition(PositionSwimming.Instance", StringComparison.Ordinal),
			"Reaching dry land must not preserve the swimming position.");
	}

	[TestMethod]
	public void Immwalk_UsesOnlyTopologyValidationAndPreservesNonSwimmingPosture()
	{
		var movementSource = File.ReadAllText(GetCoreSourcePath("Character", "CharacterMovement.cs"));
		int canMoveStart = movementSource.IndexOf("public CanMoveResponse CanMove(IRoomExit exit",
			StringComparison.Ordinal);
		int couldMoveStart = movementSource.IndexOf("public (bool Success, IPositionState MovingState, IMoveSpeed Speed) CouldMove",
			StringComparison.Ordinal);
		int startMoveStart = movementSource.IndexOf("public void StartMove(IMovement movement)",
			StringComparison.Ordinal);
		int executeMoveStart = movementSource.IndexOf("public void ExecuteMove(IMovement movement",
			StringComparison.Ordinal);

		Assert.IsTrue(canMoveStart >= 0 && couldMoveStart > canMoveStart && startMoveStart >= 0 &&
			executeMoveStart > startMoveStart);
		string canMove = movementSource[canMoveStart..couldMoveStart];
		string startMove = movementSource[startMoveStart..canMoveStart];
		string executeMove = movementSource[executeMoveStart..];

		int topologyGuard = canMove.IndexOf("RoomMovementTransition.NoViableTransition", StringComparison.Ordinal);
		int immwalkBypass = canMove.IndexOf("EffectsOfType<IImmwalkEffect>().Any()", StringComparison.Ordinal);
		Assert.IsTrue(topologyGuard >= 0 && immwalkBypass > topologyGuard,
			"Immwalk must retain exit and layer topology validation before bypassing physical movement checks.");
		StringAssert.Contains(startMove,
			"requiredPosition == PositionSwimming.Instance && EffectsOfType<IImmwalkEffect>().Any()");
		StringAssert.Contains(executeMove,
			"PositionState != PositionSwimming.Instance && !EffectsOfType<IImmwalkEffect>().Any()");
	}

	[TestMethod]
	public void CanMoveInternal_SprawledTransitioningToProne_RequiresUsableCrawlingLimb()
	{
		var movementSource = File.ReadAllText(GetCoreSourcePath("Character", "CharacterMovement.cs"));
		var canMoveInternalStart = movementSource.IndexOf("private CanMoveResponse CanMoveInternal(",
			StringComparison.Ordinal);
		var canMoveStart = movementSource.IndexOf("public CanMoveResponse CanMove(CanMoveFlags flags)",
			canMoveInternalStart, StringComparison.Ordinal);

		Assert.IsTrue(canMoveInternalStart >= 0, "Character.CanMoveInternal should exist.");
		Assert.IsTrue(canMoveStart > canMoveInternalStart,
			"The public CanMove wrapper should follow CanMoveInternal.");
		var canMoveInternal = movementSource[canMoveInternalStart..canMoveStart];
		StringAssert.Contains(canMoveInternal, "movingPosition == PositionProne.Instance");
		StringAssert.Contains(canMoveInternal, "You need at least one working arm, leg, limb or other appendage to crawl.");
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void EndMovement_SlowerFollowerStopsOnlyWhenLeaderCancels(bool leaderArrives)
	{
		var (movement, leader, _, destination, queue) = CreateMovementWithMover();
		queue.Clear();
		leader.Setup(x => x.Equals(It.IsAny<ICharacter>())).Returns<ICharacter>(other => ReferenceEquals(other, leader.Object));
		var followerMovement = new Mock<IMovement>();
		leader.Setup(x => x.StopMovement(movement)).Callback(() => followerMovement.Object.StopMovement());

		// Character.Movement detaches the actor from its old movement when it is cleared.
		IMovement? active = movement;
		leader.SetupGet(x => x.Movement).Returns(() => active);
		leader.SetupSet(x => x.Movement = null!).Callback(() =>
		{
			var previous = active;
			active = null;
			previous?.CancelForMoverOnly(leader.Object, false);
		});

		if (leaderArrives)
		{
			movement.FinalStep();
			movement.FinalStep();
			destination.Verify(x => x.ResolveMovement(movement), Times.Once);
			CollectionAssert.Contains(movement.CharacterMovers.ToList(), leader.Object);
			followerMovement.Verify(x => x.StopMovement(), Times.Never);
		}
		else
		{
			Assert.IsTrue(movement.CancelForMoverOnly(leader.Object));
			followerMovement.Verify(x => x.StopMovement(), Times.Once);
		}

		Assert.IsNull(active);
	}

    [TestMethod]
    public void FinalStep_SoloMoverWithQueuedCommand_ExecutesQueuedMove()
    {
        (Movement? movement, Mock<ICharacter>? mover, Mock<IRoomExit> _, Mock<IRoom>? destination, Queue<string>? queuedCommands) = CreateMovementWithMover();

        movement.FinalStep();

        Assert.AreEqual(0, queuedCommands.Count);
        Assert.IsNull(mover.Object.Movement);
        mover.Verify(x => x.Move("north"), Times.Once);
        destination.Verify(x => x.ResolveMovement(movement), Times.Once);
    }

    [TestMethod]
    public void FinalStep_PartyMemberMoverUsesOriginalMoverQueue()
    {
        Queue<string> leaderQueuedCommands = new(["east"]);
        Mock<ICharacter> leader = CreateMoverMock(leaderQueuedCommands);
        leader.Setup(x => x.Move(It.IsAny<string>())).Returns(true);

        Mock<IParty> party = new();
        party.SetupGet(x => x.Leader).Returns(leader.Object);
        party.SetupProperty(x => x.Movement);

        (Movement? movement, Mock<ICharacter>? mover, Mock<IRoomExit> _, Mock<IRoom> _, Queue<string>? queuedCommands) = CreateMovementWithMover(party.Object);
        party.Object.Movement = movement;

        movement.FinalStep();

        Assert.AreEqual(0, queuedCommands.Count);
        Assert.AreEqual(1, leaderQueuedCommands.Count);
        Assert.IsNull(party.Object.Movement);
        mover.Verify(x => x.Move("north"), Times.Once);
        leader.Verify(x => x.Move(It.IsAny<string>()), Times.Never);
    }

    [TestMethod]
    public void CharacterMove_MountedRiderDelegatesToMountAuthorizationBeforeCreatingMovement()
    {
        string movementSource = File.ReadAllText(GetCoreSourcePath("Character", "CharacterMovement.cs"));
        int moveStart = movementSource.IndexOf("public bool Move(IRoomExit exit", StringComparison.Ordinal);
        int staminaStart = movementSource.IndexOf("protected double StaminaForMovement", StringComparison.Ordinal);

        Assert.IsTrue(moveStart >= 0, "Character.Move(IRoomExit) should exist.");
        Assert.IsTrue(staminaStart > moveStart, "Character.Move(IRoomExit) should appear before StaminaForMovement.");

        string moveMethod = movementSource[moveStart..staminaStart];
        int mountedGuard = moveMethod.IndexOf("if (RidingMount is not null)", StringComparison.Ordinal);
        int riderMove = moveMethod.IndexOf("return RidingMount.RiderMove(exit, this, emote, ignoreSafeMovement);", StringComparison.Ordinal);
        int createMovement = moveMethod.IndexOf("Movement.CreateMovement(this, exit, emote, ignoreSafeMovement, silent)", StringComparison.Ordinal);

        Assert.IsTrue(mountedGuard >= 0, "Mounted riders must be handled before generic movement creation.");
        Assert.IsTrue(riderMove > mountedGuard, "Mounted rider movement must delegate through RiderMove.");
        Assert.IsTrue(createMovement > riderMove, "RiderMove authorization must happen before creating a movement group.");
    }

    [TestMethod]
    public void EvaluateCharacterForAdditionToMovement_MountedRiderKeepsRiderInMovementSet()
    {
        var exit = new Mock<IRoomExit>();
        var rider = CreateMountedCharacterMock("rider");
        var mount = CreateMountedCharacterMock("mount");
        rider.SetupGet(x => x.RidingMount).Returns(mount.Object);
        rider.SetupGet(x => x.Riders).Returns([]);
        mount.SetupGet(x => x.RidingMount).Returns((ICharacter?)null);
        mount.SetupGet(x => x.Riders).Returns([rider.Object]);
        mount.Setup(x => x.IsPrimaryRider(rider.Object)).Returns(true);
        mount.Setup(x => x.PermitControl(rider.Object)).Returns(true);
        mount.Setup(x => x.ControlMountDifficulty(rider.Object)).Returns(MudSharp.RPG.Checks.Difficulty.Automatic);
        mount.Setup(x => x.CanMove(exit.Object, CanMoveFlags.None)).Returns(CanMoveResponse.True);

        var considered = new List<ICharacter>();
        var nonDraggers = new List<ICharacter>();
        var mounts = new List<ICharacter>();
        var draggers = new List<ICharacter>();
        var helpers = new List<ICharacter>();
        var nonConsensual = new List<ICharacter>();
        var targets = new List<IPerceivable>();
        var dragEffects = new List<Dragging>();

        var result = Movement.EvaluateCharacterForAdditionToMovement(null!, rider.Object, exit.Object, considered,
            nonDraggers, mounts, draggers, helpers, nonConsensual, targets, dragEffects, false, false);

        Assert.IsTrue(result);
        CollectionAssert.Contains(nonDraggers, rider.Object);
        CollectionAssert.Contains(nonDraggers, mount.Object);
        CollectionAssert.Contains(mounts, mount.Object);
        CollectionAssert.Contains(nonConsensual, rider.Object);
    }

    [TestMethod]
    public void DescribeBeginMove_DraggedCharacter_DoesNotAlsoShowWalking()
    {
        Mock<IFuturemud> gameworld = new();
        gameworld.Setup(x => x.GetStaticDouble("MaximumMoveTimeMilliseconds")).Returns(1000.0);

        Mock<ICharacter> voyeur = CreateVisibleCharacter("Voyeur", gameworld.Object);
        Mock<ICharacter> dragger = CreateVisibleCharacter("Enforcer", gameworld.Object);
        Mock<ICharacter> target = CreateVisibleCharacter("Prisoner", gameworld.Object);
        Mock<IMoveSpeed> walking = new();
        walking.SetupGet(x => x.PresentParticiple).Returns("walking");
        walking.SetupGet(x => x.FirstPersonVerb).Returns("walk");
        walking.SetupGet(x => x.ThirdPersonVerb).Returns("walks");
        dragger.SetupGet(x => x.CurrentSpeed).Returns(walking.Object);
        target.SetupGet(x => x.CurrentSpeed).Returns(walking.Object);
        voyeur.Setup(x => x.CanSee(dragger.Object, It.IsAny<PerceiveIgnoreFlags>())).Returns(true);
        voyeur.Setup(x => x.CanSee(target.Object, It.IsAny<PerceiveIgnoreFlags>())).Returns(true);
        dragger.Setup(x => x.HowSeen(voyeur.Object, false, DescriptionType.Short, true, PerceiveIgnoreFlags.None))
               .Returns("the enforcer");
        target.Setup(x => x.HowSeen(voyeur.Object, false, DescriptionType.Short, true, PerceiveIgnoreFlags.None))
              .Returns("the prisoner");

        Mock<IRoomExit> exit = new();
        exit.SetupGet(x => x.OutboundMovementSuffix).Returns("towards the north");
        Dragging dragging = new(dragger.Object, null!, target.Object);
        Movement movement = new(
            dragger.Object,
            null!,
            [dragger.Object],
            Enumerable.Empty<ICharacter>(),
            Enumerable.Empty<ICharacter>(),
            Enumerable.Empty<ICharacter>(),
            [target.Object],
            [dragging],
            exit.Object);

        string description = movement.DescribeBeginMove(voyeur.Object);

        StringAssert.Contains(description, "The enforcer begins dragging the prisoner towards the north.");
        Assert.IsFalse(description.Contains("the prisoner begins walking"),
            "Dragged characters should not be echoed as voluntary walkers.");
    }

	[TestMethod]
	public void MisdirectedMovement_OnlyInitiatorSeesIntendedDeparture()
	{
		var (movement, mover, exit, _, _) = CreateMovementWithMover();
		var intended = new Mock<IRoomExit>();
		intended.SetupGet(x => x.OutboundMovementSuffix).Returns("towards the east");
		exit.SetupGet(x => x.OutboundMovementSuffix).Returns("towards the south");
		var observer = new Mock<IPerceiver>();
		mover.Setup(x => x.CanSee(mover.Object, It.IsAny<PerceiveIgnoreFlags>())).Returns(true);
		observer.Setup(x => x.CanSee(mover.Object, It.IsAny<PerceiveIgnoreFlags>())).Returns(true);
		movement.SetPerceivedExit(mover.Object, intended.Object);
		Assert.AreSame(exit.Object, movement.Exit);
		Assert.AreSame(intended.Object, movement.ExitFor(mover.Object));
		Assert.AreSame(exit.Object, movement.ExitFor(observer.Object));
		StringAssert.Contains(movement.DescribeBeginMove(mover.Object), "towards the east");
		StringAssert.Contains(movement.DescribeBeginMove(observer.Object), "towards the south");
		StringAssert.Contains(movement.Describe(mover.Object), "towards the east");
	}

    [TestMethod]
    public void FinalStep_ZeroGravityMoverStartsDrift()
    {
        (Movement? movement, Mock<ICharacter>? mover, Mock<IRoomExit>? exit, Mock<IRoom>? destination, Queue<string>? queuedCommands) = CreateMovementWithMover();
        queuedCommands.Clear();

        Mock<ITerrain> terrain = new();
        terrain.SetupGet(x => x.GravityModel).Returns(GravityModel.ZeroGravity);
        destination.Setup(x => x.Terrain(It.IsAny<IPerceiver>())).Returns(terrain.Object);
        destination.Setup(x => x.EffectsOfType<IGravityOverrideEffect>(It.IsAny<Predicate<IGravityOverrideEffect>>()))
            .Returns(Enumerable.Empty<IGravityOverrideEffect>());
        destination.Setup(x => x.IsSwimmingLayer(RoomLayer.GroundLevel)).Returns(false);
        exit.SetupGet(x => x.OutboundDirection).Returns(CardinalDirection.North);
        mover.SetupGet(x => x.Location).Returns(destination.Object);
        mover.SetupGet(x => x.PositionState).Returns(PositionStanding.Instance);
        mover.Setup(x => x.EffectsOfType<ZeroGravityDrift>(It.IsAny<Predicate<ZeroGravityDrift>>()))
            .Returns(Enumerable.Empty<ZeroGravityDrift>());

        movement.FinalStep();

        mover.Verify(x => x.AddEffect(It.IsAny<ZeroGravityDrift>(), It.IsAny<TimeSpan>()), Times.Once);
    }

    private static (Movement Movement, Mock<ICharacter> Mover, Mock<IRoomExit> Exit, Mock<IRoom> Destination, Queue<string> QueuedCommands) CreateMovementWithMover(IParty? party = null)
    {
        Mock<IRoom> destination = new();
        destination.Setup(x => x.ResolveMovement(It.IsAny<IMovement>()));

        Mock<IRoomExit> exit = new();
        exit.SetupGet(x => x.Destination).Returns(destination.Object);

        Queue<string> queuedCommands = new(["north"]);
        Mock<ICharacter> mover = CreateMoverMock(queuedCommands);

        Movement movement = new(
            mover.Object,
            party!,
            Enumerable.Empty<ICharacter>(),
            Enumerable.Empty<ICharacter>(),
            [mover.Object],
            Enumerable.Empty<ICharacter>(),
            Enumerable.Empty<IPerceivable>(),
            Enumerable.Empty<Dragging>(),
            exit.Object);

        mover.Object.Movement = movement;
        return (movement, mover, exit, destination, queuedCommands);
    }

    private static string GetCoreSourcePath(params string[] segments)
    {
        return Path.GetFullPath(Path.Combine(
            new[]
            {
                AppContext.BaseDirectory,
                "..",
                "..",
                "..",
                "..",
                "MudSharpCore"
            }.Concat(segments).ToArray()));
    }

    private static Mock<ICharacter> CreateMoverMock(Queue<string> queuedCommands)
    {
        Mock<IFuturemud> gameworld = new();
        gameworld.Setup(x => x.GetStaticDouble("MaximumMoveTimeMilliseconds")).Returns(1000.0);

        Mock<ICharacter> mover = new();
        mover.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
        mover.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
        mover.Setup(x => x.EffectsOfType<ISneakEffect>(It.IsAny<Predicate<ISneakEffect>>()))
            .Returns(Enumerable.Empty<ISneakEffect>());
        mover.Setup(x => x.AffectedBy<Immwalk>()).Returns(false);
        mover.Setup(x => x.MoveSpeed(It.IsAny<IRoomExit>())).Returns(0.0);
        mover.SetupGet(x => x.RidingMount).Returns((ICharacter?)null);
        mover.SetupGet(x => x.QueuedMoveCommands).Returns(queuedCommands);
        mover.SetupProperty(x => x.Movement);
        mover.Setup(x => x.Move(It.IsAny<string>())).Returns(true);
        return mover;
    }

    private static Mock<ICharacter> CreateMountedCharacterMock(string name)
    {
        var body = new Mock<IBody>();
        body.SetupGet(x => x.ExternalItems).Returns([]);
        body.SetupGet(x => x.ExternalItemsForOtherActors).Returns([]);

        var character = new Mock<ICharacter>();
        character.SetupGet(x => x.Name).Returns(name);
        character.SetupGet(x => x.Body).Returns(body.Object);
        character.SetupGet(x => x.IsEngagedInMelee).Returns(false);
        character.Setup(x => x.EffectsOfType<Dragging>()).Returns([]);
        character.Setup(x => x.Equals(It.IsAny<ICharacter>()))
            .Returns<ICharacter>(other => ReferenceEquals(other, character.Object));
        return character;
    }

    private static Mock<ICharacter> CreateVisibleCharacter(string name, IFuturemud gameworld)
    {
        var character = new Mock<ICharacter>();
        character.SetupGet(x => x.Name).Returns(name);
        character.SetupGet(x => x.FrameworkItemType).Returns("Character");
        character.SetupGet(x => x.Gameworld).Returns(gameworld);
        character.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
        character.SetupGet(x => x.RidingMount).Returns((ICharacter?)null);
        character.SetupGet(x => x.Riders).Returns([]);
        character.Setup(x => x.EffectsOfType<ISneakEffect>(It.IsAny<Predicate<ISneakEffect>>()))
            .Returns(Enumerable.Empty<ISneakEffect>());
        character.Setup(x => x.AffectedBy<ISneakMoveEffect>(It.IsAny<Predicate<ISneakMoveEffect>>()))
            .Returns(false);
        character.Setup(x => x.IsSelf(It.IsAny<IPerceivable>())).Returns<IPerceivable>(other => ReferenceEquals(other, character.Object));
        return character;
    }
}
