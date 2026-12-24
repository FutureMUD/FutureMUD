using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Events;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Movement;
using MudSharp.NPC.AI;
using System.Linq;

#nullable enable

namespace MudSharp_Unit_Tests;

[TestClass]
public class FollowingPathDoorTests
{
	[TestMethod]
	public void HasOtherWalkers_OtherCharacterUsingSameExit_ReturnsTrue()
	{
		var fixture = CreateFixture(otherUsesSameExit: true);

		Assert.IsTrue(FollowingPath.HasOtherWalkers(fixture.Actor.Object, fixture.RoomExit.Object));
	}

	[TestMethod]
	public void HasOtherWalkers_OtherCharacterUsingDifferentExit_ReturnsFalse()
	{
		var fixture = CreateFixture(otherUsesSameExit: false);

		Assert.IsFalse(FollowingPath.HasOtherWalkers(fixture.Actor.Object, fixture.RoomExit.Object));
	}

	[TestMethod]
	public void HasOtherWalkers_NoOtherMovement_ReturnsFalse()
	{
		var fixture = CreateFixture(otherUsesSameExit: null);

		Assert.IsFalse(FollowingPath.HasOtherWalkers(fixture.Actor.Object, fixture.RoomExit.Object));
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void Doorguard_OtherSideApproach_RetriesCloseOnlyWhileSomeoneIsCrossing(bool cancelled)
	{
		var fixture = CreateFixture(otherUsesSameExit: null, includeOpenDoor: true);
		var side = fixture.RoomExit.Object;
		var guard = fixture.Actor;
		guard.SetupGet(x => x.State).Returns(CharacterState.Awake);
		guard.SetupGet(x => x.Location).Returns(side.Origin);
		guard.Setup(x => x.AffectedBy<IDoorguardModeEffect>(side)).Returns(true);
		var incoming = Mock.Of<IRoomExit>(x => x.Exit == side.Exit && x.Origin == side.Destination &&
		                                     x.Destination == side.Origin);
		var movement = Mock.Of<IMovement>(x => x.Exit == incoming && x.Cancelled == cancelled);
		var visitor = Mock.Of<ICharacter>(x => x.Movement == movement);
		Mock.Get(side.Destination).Setup(x => x.Characters).Returns([visitor]);
		var ai = TestObjectFactory.CreateUninitialized<DoorguardAI>();

		// A local walker stops while a visitor is still approaching through the same door.
		Assert.IsTrue(ai.HandleEvent(EventType.CharacterStopMovementWitness, side.Origin.Characters.Last(),
			side.Origin, side, guard.Object));
		guard.Verify(x => x.AddEffect(It.Is<IEffect>(e => e is DoorguardCloseDoor),
			TimeSpan.FromSeconds(3)), cancelled ? Times.Never() : Times.Once());
	}

	[TestMethod]
	public void CloseDoorBehind_OtherWalkerUsingExit_DoesNotClose()
	{
		var fixture = CreateFixture(otherUsesSameExit: true, includeOpenDoor: true);

		FollowingPath.CloseDoorBehind(fixture.Actor.Object, fixture.RoomExit.Object, useKeys: false);

		fixture.Body.Verify(x => x.Close(fixture.Door!.Object, default!, default!), Times.Never);
	}

	[TestMethod]
	public void CloseDoorBehind_MustSecureWithOtherWalker_Closes()
	{
		var fixture = CreateFixture(otherUsesSameExit: true, includeOpenDoor: true);

		FollowingPath.CloseDoorBehind(fixture.Actor.Object, fixture.RoomExit.Object, useKeys: false,
			mustSecure: true);

		fixture.Body.Verify(x => x.Close(fixture.Door!.Object, default!, default!), Times.Once);
	}

	[TestMethod]
	public void Pathing_RequiresAUsableKeyForBothTheDoorAndAnyInstalledLock()
	{
		var actor = Mock.Of<ICharacter>();
		var door = new Mock<IDoor>();
		var builtIn = door.As<ILock>();
		var padlock = new Mock<ILock>();
		var ring = Mock.Of<IKeyring>();
		var key = Mock.Of<IKey>();
		door.Setup(x => x.Locks).Returns([]);
		builtIn.Setup(x => x.IsLocked).Returns(true);
		builtIn.Setup(x => x.CanUnlock(actor, ring)).Returns(true);
		Assert.IsFalse(PathingAIBase.CanUnlockDoor(actor, door.Object, []));
		Assert.IsFalse(PathingAIBase.CanUnlockDoor(actor, door.Object, [key]));
		Assert.IsTrue(PathingAIBase.CanUnlockDoor(actor, door.Object, [ring]));

		door.Setup(x => x.Locks).Returns([padlock.Object]);
		padlock.Setup(x => x.IsLocked).Returns(true);
		padlock.Setup(x => x.CanUnlock(actor, key)).Returns(true);
		Assert.IsFalse(PathingAIBase.CanUnlockDoor(actor, door.Object, [ring]));
		Assert.IsFalse(PathingAIBase.CanUnlockDoor(actor, door.Object, [key]));
		Assert.IsTrue(PathingAIBase.CanUnlockDoor(actor, door.Object, [key, ring]));
		builtIn.Setup(x => x.IsLocked).Returns(false);
		Assert.IsTrue(PathingAIBase.CanUnlockDoor(actor, door.Object, [key]));
	}

	[TestMethod]
	public void CloseDoorBehind_OnlySecuresTheBuiltInLockTheWorkerUnlocked()
	{
		var door = new Mock<IDoor>();
		var builtIn = door.As<ILock>();
		var padlock = Mock.Of<ILock>();
		door.Setup(x => x.Locks).Returns([padlock]);
		Assert.AreSame(padlock, FollowingPath.LocksToSecure(door.Object, null).Single());
		Assert.AreSame(padlock, FollowingPath.LocksToSecure(door.Object, Mock.Of<ILock>()).Single());
		CollectionAssert.AreEquivalent(new[] { builtIn.Object, padlock },
			FollowingPath.LocksToSecure(door.Object, builtIn.Object).ToArray());
	}

	[TestMethod]
	public void AccessibleKeys_TreatsHeldKeyringAsOneKey()
	{
		var fixture = CreateFixture(null);
		var item = new Mock<MudSharp.GameItems.IGameItem>();
		var ring = Mock.Of<IKeyring>();
		item.Setup(x => x.GetItemType<IKeyring>()).Returns(ring);
		fixture.Body.Setup(x => x.ExternalItems).Returns([item.Object]);
		Assert.AreSame(ring, FollowingPath.AccessibleKeys(fixture.Actor.Object).Single());
		item.Verify(x => x.ShallowAccessibleItems(fixture.Actor.Object), Times.Never);
	}

	[TestMethod]
	[DataRow("$0 is locked from the other side.", "$1 is locked from the other side.")]
	[DataRow("$0 is unlocked from the other side.", "$1 is unlocked from the other side.")]
	[DataRow("$0 turns $2 in $1.", "$0 turns $2 in $1.")]
	public void OtherSideEmote_ReplacesOnlyLegacyDoorDefaults(string saved, string expected)
	{
		Assert.AreEqual(expected, LockingDoorGameItemComponentProto.OtherSideEmote(saved));
	}

	private static DoorMovementFixture CreateFixture(bool? otherUsesSameExit, bool includeOpenDoor = false)
	{
		var actor = new Mock<ICharacter>();
		var other = new Mock<ICharacter>();
		actor.Setup(x => x.SamePhysicalInstance(other.Object)).Returns(false);
		var body = new Mock<IBody>();
		actor.Setup(x => x.Body).Returns(body.Object);

		var origin = new Mock<IRoom>();
		var destination = new Mock<IRoom>();
		origin.Setup(x => x.Characters).Returns(new[] { actor.Object, other.Object });
		destination.Setup(x => x.Characters).Returns([]);

		var exit = new Mock<IExit>();
		Mock<IDoor>? door = null;
		if (includeOpenDoor)
		{
			door = new Mock<IDoor>();
			door.Setup(x => x.IsOpen).Returns(true);
			exit.Setup(x => x.Door).Returns(door.Object);
		}

		var cellExit = new Mock<IRoomExit>();
		cellExit.Setup(x => x.Exit).Returns(exit.Object);
		cellExit.Setup(x => x.Origin).Returns(origin.Object);
		cellExit.Setup(x => x.Destination).Returns(destination.Object);

		if (otherUsesSameExit.HasValue)
		{
			var movementExit = otherUsesSameExit.Value ? exit : new Mock<IExit>();
			var movementRoomExit = new Mock<IRoomExit>();
			movementRoomExit.Setup(x => x.Exit).Returns(movementExit.Object);
			var movement = new Mock<IMovement>();
			movement.Setup(x => x.Exit).Returns(movementRoomExit.Object);
			movement.Setup(x => x.Cancelled).Returns(false);
			other.Setup(x => x.Movement).Returns(movement.Object);
		}

		return new DoorMovementFixture(actor, body, cellExit, door);
	}

	private sealed record DoorMovementFixture(Mock<ICharacter> Actor, Mock<IBody> Body,
		Mock<IRoomExit> RoomExit, Mock<IDoor>? Door);
}
