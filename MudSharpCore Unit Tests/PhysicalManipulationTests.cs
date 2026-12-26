using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Body.Implementations;
using MudSharp.Body.PartProtos;
using MudSharp.Character;
using MudSharp.Character.Heritage;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Hospitals;
using MudSharp.Form.Material;
using MudSharp.Form.Shape;
using MudSharp.Framework.Scheduling;
using MudSharp.Framework.Units;
using MudSharp.Health;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Magic;
using MudSharp.NPC.AI;
using MudSharp.PerceptionEngine;
using MudSharp.Planes;

#nullable enable

namespace MudSharp_Unit_Tests;

[TestClass]
public class PhysicalManipulationTests
{
	[TestMethod]
	public void ManualAction_NoManipulators_IsRejected()
	{
		var body = new Mock<IBody>();
		Assert.IsFalse(body.Object.CanPerformManualAction(out var reason));
		StringAssert.Contains(reason, "functioning");
	}

	[TestMethod]
	[DataRow(CanUseBodypartResult.CantUseLimbDamage)]
	[DataRow(CanUseBodypartResult.CantUseLimbPain)]
	[DataRow(CanUseBodypartResult.CantUseSevered)]
	[DataRow(CanUseBodypartResult.CantUseLimbGrappled)]
	[DataRow(CanUseBodypartResult.CantUseLimbRestrained)]
	[DataRow(CanUseBodypartResult.CantUseMissingBone)]
	[DataRow(CanUseBodypartResult.CantUseSpinalDamage)]
	[DataRow(CanUseBodypartResult.CantUsePartDamage)]
	[DataRow(CanUseBodypartResult.CantUseNonFunctionalProsthetic)]
	public void ManualAction_UnusableManipulator_IsRejected(CanUseBodypartResult failure)
	{
		var (_, body, _, _) = ActorWithHand();
		body.Setup(x => x.CanUseBodypart(It.IsAny<IBodypart>())).Returns(failure);
		Assert.IsFalse(body.Object.CanPerformManualAction(out _));
	}

	[TestMethod]
	public void ManualAction_OneWorkingNonhumanManipulator_IsEnoughEvenWhenOccupied()
	{
		var (_, body, _, _) = ActorWithHand();
		body.SetupGet(x => x.WielderDescriptionPlural).Returns("tentacles");
		body.Setup(x => x.HeldItemsFor(It.IsAny<IBodypart>())).Returns([Mock.Of<IGameItem>()]);
		Assert.IsTrue(body.Object.CanPerformManualAction(out _));
	}

	[TestMethod]
	public void Body_CanUseBodypart_RejectsASeveredPartEvenWithoutALimbEffect()
	{
		var body = EmptyBody();
		Assert.AreEqual(CanUseBodypartResult.CantUseSevered, body.CanUseBodypart(Mock.Of<IGrab>()));
	}

	[TestMethod]
	public void Body_CanUseBodypart_PropagatesLimbRestraints()
	{
		var body = EmptyBody();
		var hand = Mock.Of<IGrab>();
		var limb = new Mock<ILimb>();
		SetField(body, "_bodyparts", new HashSet<IBodypart> { hand });
		SetField(body, "_limbs", new List<ILimb> { limb.Object });
		var prototype = new Mock<IBodyPrototype>();
		prototype.SetupGet(x => x.Limbs).Returns([limb.Object]);
		prototype.Setup(x => x.PartsForLimb(limb.Object)).Returns(new HashSet<IBodypart> { hand });
		typeof(Body).GetProperty(nameof(Body.Prototype))!.SetValue(body, prototype.Object);
		var restraint = new Mock<ILimbIneffectiveEffect>();
		restraint.Setup(x => x.Applies(limb.Object)).Returns(true);
		restraint.Setup(x => x.AppliesToLimb(limb.Object)).Returns(true);
		restraint.SetupGet(x => x.Reason).Returns(LimbIneffectiveReason.Restrained);
		var effects = new Mock<IEffectHandler>();
		effects.Setup(x => x.EffectsOfType<ILimbIneffectiveEffect>(It.IsAny<Predicate<ILimbIneffectiveEffect>>()))
			.Returns([restraint.Object]);
		typeof(Body).GetProperty(nameof(Body.EffectHandler))!.SetValue(body, effects.Object);
		Assert.AreEqual(CanUseBodypartResult.CantUseLimbRestrained, body.CanUseBodypart(hand));
	}

	[TestMethod]
	public void Reach_NestedClosedContainer_IsRejectedBeforeRoomAccess()
	{
		var (actor, _, room, world) = ActorWithHand();
		var outer = Item(world, room);
		var inner = Item(world);
		var item = Item(world);
		inner.SetupGet(x => x.ContainedIn).Returns(outer.Object);
		item.SetupGet(x => x.ContainedIn).Returns(inner.Object);
		var contents = new Mock<IContainer>();
		contents.SetupGet(x => x.Contents).Returns([inner.Object]);
		outer.Setup(x => x.GetItemType<IContainer>()).Returns(contents.Object);
		outer.Setup(x => x.GetItemType<IOpenable>()).Returns(Mock.Of<IOpenable>(x => !x.IsOpen));
		outer.Setup(x => x.GetItemType<IDoor>()).Returns((IDoor)null!);
		outer.Setup(x => x.GetItemType<IContainer>()).Returns(contents.Object);
		var result = actor.Object.CanReachItem(item.Object);
		Assert.IsFalse(result.Truth);
		StringAssert.Contains(result.Message, "open");
	}

	[TestMethod]
	public void Reach_GuardedAncestor_IsRejected()
	{
		var (actor, _, room, world) = ActorWithHand();
		var outer = Item(world, room);
		var item = Item(world);
		item.SetupGet(x => x.ContainedIn).Returns(outer.Object);
		room.Setup(x => x.CanGetAccess(outer.Object, actor.Object)).Returns(false);
		room.Setup(x => x.WhyCannotGetAccess(outer.Object, actor.Object)).Returns("The guard prevents access.");
		Assert.AreEqual((false, "The guard prevents access."), actor.Object.CanReachItem(item.Object));
	}

	[TestMethod]
	public void PatrolPath_LaterDoor_PreviewsTheCorrectSideWithoutMovingOrOpening()
	{
		var f = DoorBeyondFirstRoom();
		f.Door.Setup(x => x.CanOpen(f.Body.Object)).Returns(true);

		Assert.IsFalse(f.Actor.Object.CanReachItem(f.Door.Object.Parent).Truth);
		Assert.IsTrue(PathSearch.PathIncludeUnlockableDoors(f.Actor.Object)(f.Side.Object));
		Assert.AreSame(f.Start, f.Actor.Object.Location);
		f.Door.Verify(x => x.Open(), Times.Never);
		f.Body.Verify(x => x.CouldOpen(It.IsAny<IOpenable>()), Times.Never);
		f.Origin.Setup(x => x.CanGetAccess(f.Door.Object.Parent, f.Actor.Object)).Returns(false);
		Assert.IsFalse(PathSearch.PathIncludeUnlockableDoors(f.Actor.Object)(f.Side.Object));
	}

	[TestMethod]
	public void PathingAI_LaterDoor_RespectsKeySettingAccessAndActualReach()
	{
		var f = DoorBeyondFirstRoom();
		var ring = Mock.Of<IKeyring>();
		var bunch = new Mock<IGameItem>();
		bunch.Setup(x => x.GetItemType<IKeyring>()).Returns(ring);
		f.Body.SetupGet(x => x.ExternalItems).Returns([bunch.Object]);
		f.BuiltIn.Setup(x => x.CouldUnlockOnArrival(f.Actor.Object, ring)).Returns(true);
		Assert.IsFalse(PathingAIBase.CanPlanDoor(f.Actor.Object, f.Side.Object, false));
		Assert.IsTrue(PathingAIBase.CanPlanDoor(f.Actor.Object, f.Side.Object, true));
		f.BuiltIn.Verify(x => x.CanUnlock(It.IsAny<ICharacter>(), It.IsAny<IKey>()), Times.Never);
		f.Origin.Setup(x => x.CanGetAccess(f.Door.Object.Parent, f.Actor.Object)).Returns(false);
		Assert.IsFalse(PathingAIBase.CanPlanDoor(f.Actor.Object, f.Side.Object, true));
		f.Origin.Setup(x => x.CanGetAccess(f.Door.Object.Parent, f.Actor.Object)).Returns(true);
		f.Body.SetupGet(x => x.ExternalItems).Returns([]);
		Assert.IsFalse(PathingAIBase.CanPlanDoor(f.Actor.Object, f.Side.Object, true));
		f.Body.SetupGet(x => x.ExternalItems).Returns([bunch.Object]);
		f.Actor.SetupGet(x => x.Location).Returns(f.Origin.Object);
		Assert.IsFalse(PathingAIBase.CanPlanDoor(f.Actor.Object, f.Side.Object, true));
		f.BuiltIn.Setup(x => x.CanUnlock(f.Actor.Object, ring)).Returns(true);
		Assert.IsTrue(PathingAIBase.CanPlanDoor(f.Actor.Object, f.Side.Object, true));
		f.Door.Verify(x => x.Open(), Times.Never);
	}

	[TestMethod]
	public void PatrolPath_LaterDoor_RequiresKeysForBuiltInAndAttachedLocks()
	{
		var f = DoorBeyondFirstRoom();
		var extra = new Mock<ILock>();
		extra.SetupGet(x => x.IsLocked).Returns(true);
		f.Door.SetupGet(x => x.Locks).Returns([extra.Object]);
		var canPlan = PathSearch.PathIncludeUnlockableDoors(f.Actor.Object);
		Assert.IsFalse(canPlan(f.Side.Object));

		var bunch = new Mock<IGameItem>();
		var ring = Mock.Of<IKeyring>();
		bunch.Setup(x => x.GetItemType<IKeyring>()).Returns(ring);
		f.Body.SetupGet(x => x.ExternalItems).Returns([bunch.Object]);
		extra.Setup(x => x.CouldUnlockOnArrival(f.Actor.Object, ring)).Returns(true);
		Assert.IsFalse(canPlan(f.Side.Object));
		f.BuiltIn.Setup(x => x.CouldUnlockOnArrival(f.Actor.Object, ring)).Returns(true);
		Assert.IsTrue(canPlan(f.Side.Object));
		f.Body.SetupGet(x => x.ExternalItems).Returns([]);
		Assert.IsFalse(canPlan(f.Side.Object));
		f.BuiltIn.Verify(x => x.CanUnlock(It.IsAny<ICharacter>(), It.IsAny<IKey>()), Times.Never);
		f.Door.Verify(x => x.Open(), Times.Never);
	}

	[TestMethod]
	public void PatrolPath_InstalledDoor_RequiresTheSameRingKeysNowAndOnArrival()
	{
		var (actor, body, start, world) = ActorWithHand();
		var (physicalBody, landing) = ArrivalPreviewBody(actor);
		actor.Setup(x => x.CanManipulateItem(It.IsAny<IGameItem>()))
			.Returns<IGameItem>(target => actor.Object.CanReachItem(target));
		var inventory = new List<IGameItem>();
		SetField(physicalBody, "_externalItems", inventory);
		body.SetupGet(x => x.ExternalItems).Returns(inventory);
		body.Setup(x => x.CouldOpen(It.IsAny<IOpenable>())).Returns<IOpenable>(physicalBody.CouldOpen);
		var exit = new Mock<IExit>();
		var farSide = Mock.Of<IRoom>();
		var side = Mock.Of<IRoomExit>(x => x.Origin == landing.Object && x.Exit == exit.Object &&
		                                x.Destination == farSide);
		exit.SetupGet(x => x.Rooms).Returns([landing.Object, farSide]);
		exit.Setup(x => x.RoomExitFor(landing.Object)).Returns(side);
		var item = Item(world);
		var proto = TestObjectFactory.CreateUninitialized<LockingDoorGameItemComponentProto>();
		typeof(DoorGameItemComponentProtoBase).GetProperty(nameof(proto.CanBeOpenedByPlayers))!.SetValue(proto, true);
		var door = new LockingDoorGameItemComponent(proto, item.Object, true)
		{
			State = DoorState.Closed, InstalledExit = exit.Object, Pattern = 101, IsLocked = true
		};
		exit.SetupGet(x => x.Door).Returns(door);
		item.Setup(x => x.GetItemType<IDoor>()).Returns(door);
		item.Setup(x => x.GetItemType<IOpenable>()).Returns(door);
		item.Setup(x => x.GetItemType<ILockable>()).Returns(door);

		var canPlan = PathSearch.PathIncludeUnlockableDoors(actor.Object);
		void CheckBoth(bool expected)
		{
			actor.SetupGet(x => x.Location).Returns(landing.Object);
			Assert.AreEqual(expected, canPlan(side), "Standing beside the door");
			actor.SetupGet(x => x.Location).Returns(start.Object);
			Assert.AreEqual(expected, canPlan(side), "Approaching from another room");
			Assert.IsTrue(door.IsLocked);
			Assert.IsFalse(door.IsOpen);
		}

		CheckBoth(false);
		var bunch = Item(world);
		var ring = new KeyringGameItemComponent(TestObjectFactory.CreateUninitialized<KeyringGameItemComponentProto>(),
			bunch.Object, true);
		bunch.Setup(x => x.GetItemType<IKeyring>()).Returns(ring);
		bunch.Setup(x => x.GetItemType<IKey>()).Returns(ring);
		bunch.Setup(x => x.ShallowAccessibleItems(actor.Object)).Returns([bunch.Object]);
		inventory.Add(bunch.Object);
		void AddKey(int pattern)
		{
			var key = Item(world);
			key.Setup(x => x.GetItemType<IKey>()).Returns(Mock.Of<IKey>(x => x.Unlocks(It.IsAny<string>(), pattern)));
			ring.Put(null, key.Object, false);
		}

		AddKey(404);
		CheckBoth(false);
		AddKey(101);
		actor.SetupGet(x => x.Location).Returns(landing.Object);
		Assert.IsTrue(ring.Unlocks(door.LockType, door.Pattern));
		Assert.IsTrue(actor.Object.CanManipulateItem(item.Object).Truth);
		Assert.IsTrue(door.CanUnlock(actor.Object, ring));
		Assert.AreEqual(WhyCannotOpenReason.Locked, door.WhyCannotOpen(physicalBody));
		Assert.IsTrue(physicalBody.CouldOpen(door));
		CheckBoth(true);
		Assert.IsFalse(door.CanUnlock(actor.Object, ring));
		Assert.IsFalse(door.Unlock(actor.Object, ring, item.Object, null!));

		var attached = Item(world);
		attached.SetupGet(x => x.ContainedIn).Returns(item.Object);
		var extra = new SimpleLockGameItemComponent(TestObjectFactory.CreateUninitialized<SimpleLockGameItemComponentProto>(),
			attached.Object, true) { Pattern = 202, IsLocked = true };
		Assert.IsTrue(door.InstallLock(extra, null));
		CheckBoth(false);
		AddKey(202);
		actor.SetupGet(x => x.Location).Returns(landing.Object);
		Assert.IsTrue(extra.CanUnlock(actor.Object, ring));
		CheckBoth(true);
		Assert.IsFalse(extra.CanUnlock(actor.Object, ring));
		Assert.IsFalse(extra.Unlock(actor.Object, ring, item.Object, null!));

		var blocker = new Mock<IOverrideLockEffect>();
		blocker.Setup(x => x.Applies(actor.Object)).Returns(true);
		item.Setup(x => x.EffectsOfType<IOverrideLockEffect>(It.IsAny<Predicate<IOverrideLockEffect>>()))
			.Returns([blocker.Object]);
		CheckBoth(false);
	}

	[TestMethod]
	public void PatrolPath_LaterDoor_DeniesRestrictedSideAndUnusableHands()
	{
		var f = DoorBeyondFirstRoom();
		var canPlan = PathSearch.PathIncludeUnlockableDoors(f.Actor.Object);
		f.Door.Setup(x => x.CanOpen(f.Body.Object)).Returns(true);
		var policy = new Mock<IRoomExitPolicyEffect>();
		policy.SetupGet(x => x.ControlsOpening).Returns(true);
		policy.Setup(x => x.DenialReason(f.Actor.Object, f.Side.Object)).Returns("Restricted.");
		f.Origin.Setup(x => x.EffectsOfType<IRoomExitPolicyEffect>(It.IsAny<Predicate<IRoomExitPolicyEffect>>()))
			.Returns([policy.Object]);
		Assert.IsFalse(canPlan(f.Side.Object));
		policy.Verify(x => x.OnDeniedAttempt(It.IsAny<ICharacter>(), It.IsAny<IRoomExit>()), Times.Never);
		policy.SetupGet(x => x.ControlsOpening).Returns(false);
		Assert.IsTrue(canPlan(f.Side.Object));
		f.Body.SetupGet(x => x.HoldLocs).Returns([]);
		Assert.IsFalse(canPlan(f.Side.Object));
	}

	[TestMethod]
	public void PatrolPath_AtDoor_UsesTheCurrentPhysicalChecks()
	{
		var f = DoorBeyondFirstRoom();
		f.Door.Setup(x => x.CanOpen(f.Body.Object)).Returns(true);
		f.Actor.SetupGet(x => x.Location).Returns(f.Origin.Object);
		var canPlan = PathSearch.PathIncludeUnlockableDoors(f.Actor.Object);
		Assert.IsFalse(canPlan(f.Side.Object));
		f.Body.Setup(x => x.CouldOpen(f.Door.Object)).Returns(true);
		Assert.IsTrue(canPlan(f.Side.Object));
	}

	private static (Mock<ICharacter> Actor, Mock<IBody> Body, IRoom Start, Mock<IRoom> Origin,
		Mock<IRoomExit> Side, Mock<IDoor> Door, Mock<ILock> BuiltIn) DoorBeyondFirstRoom()
	{
		var (actor, body, start, world) = ActorWithHand();
		var origin = new Mock<IRoom>();
		var end = new Mock<IRoom>();
		var side = new Mock<IRoomExit>();
		var exit = new Mock<IExit>();
		var door = new Mock<IDoor>();
		var builtIn = door.As<ILock>();
		var item = Item(world);
		origin.Setup(x => x.CanGetAccess(item.Object, actor.Object)).Returns(true);
		side.SetupGet(x => x.Origin).Returns(origin.Object);
		side.SetupGet(x => x.Destination).Returns(end.Object);
		side.SetupGet(x => x.Exit).Returns(exit.Object);
		exit.SetupGet(x => x.Rooms).Returns([origin.Object, end.Object]);
		exit.SetupGet(x => x.Door).Returns(door.Object);
		door.SetupGet(x => x.InstalledExit).Returns(exit.Object);
		door.SetupGet(x => x.Parent).Returns(item.Object);
		door.Setup(x => x.WhyCannotOpen(body.Object)).Returns(WhyCannotOpenReason.Locked);
		item.Setup(x => x.GetItemType<IDoor>()).Returns(door.Object);
		builtIn.SetupGet(x => x.IsLocked).Returns(true);
		return (actor, body, start.Object, origin, side, door, builtIn);
	}

	[TestMethod]
	public void Reach_ClosedDoorExternalLock_RemainsReachableFromEitherSide()
	{
		var (actor, _, room, world) = ActorWithHand();
		var farSide = new Mock<IRoom>();
		farSide.Setup(x => x.CanGetAccess(It.IsAny<IGameItem>(), actor.Object)).Returns(true);
		var door = Item(world, room);
		var lockItem = Item(world);
		lockItem.SetupGet(x => x.ContainedIn).Returns(door.Object);
		var exit = new Mock<IExit>();
		exit.SetupGet(x => x.Rooms).Returns([room.Object, farSide.Object]);
		var doorComponent = new Mock<IDoor>();
		doorComponent.SetupGet(x => x.InstalledExit).Returns(exit.Object);
		doorComponent.SetupGet(x => x.IsOpen).Returns(false);
		door.Setup(x => x.GetItemType<IDoor>()).Returns(doorComponent.Object);
		door.Setup(x => x.GetItemType<IOpenable>()).Returns(doorComponent.Object);
		Assert.IsTrue(actor.Object.CanReachItem(lockItem.Object).Truth);
		actor.SetupGet(x => x.Location).Returns(farSide.Object);
		Assert.IsTrue(actor.Object.CanReachItem(lockItem.Object).Truth);
	}

	[TestMethod]
	public void Reach_OtherInventory_RequiresPermissionAndProximity()
	{
		var (actor, _, room, world) = ActorWithHand();
		var (owner, ownerBody, _, _) = ActorWithHand();
		owner.SetupGet(x => x.Location).Returns(room.Object);
		var item = Item(world);
		item.SetupGet(x => x.InInventoryOf).Returns(ownerBody.Object);
		Assert.IsFalse(actor.Object.CanReachItem(item.Object).Truth);
		Assert.IsTrue(actor.Object.CanReachItem(item.Object, requireInventoryPermission: false).Truth);
		owner.Setup(x => x.WillingToPermitInventoryManipulation(actor.Object)).Returns(true);
		Assert.IsTrue(actor.Object.CanReachItem(item.Object).Truth);
		owner.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		Assert.IsFalse(actor.Object.CanReachItem(item.Object, requireInventoryPermission: false).Truth);
	}

	private sealed class MeasuredBag(IVBagGameItemComponentProto prototype, IGameItem parent)
		: IVBagGameItemComponent(prototype, parent, true)
	{
		public string Definition => SaveToXml();
	}

	private sealed class MeasuredDrip(DripGameItemComponentProto prototype, IGameItem parent)
		: DripGameItemComponent(prototype, parent, true)
	{
		public string Definition => SaveToXml();
	}

	[TestMethod]
	public void HospitalBlood_NativeDripSetsFractionalRateAfterDonationAndStillRequiresAccess()
	{
		var (actor, _, room, world) = ActorWithHand();
		var units = new Mock<IUnitManager>();
		units.SetupGet(x => x.BaseFluidToLitres).Returns(0.001);
		// This world displays whole millilitres. A half millilitre rounds to zero.
		units.Setup(x => x.DescribeExact(0.5, UnitType.FluidVolume, actor.Object)).Returns("0 mL");
		var parsed = true;
		units.Setup(x => x.GetBaseUnits("0 mL", UnitType.FluidVolume, out parsed)).Returns(0.0);
		units.Setup(x => x.GetBaseUnits("10 mL", UnitType.FluidVolume, out parsed)).Returns(10.0);
		world.SetupGet(x => x.UnitManager).Returns(units.Object);
		var parent = Item(world, room);
		actor.Setup(x => x.CanManipulateItem(parent.Object)).Returns(() => actor.Object.CanReachItem(parent.Object));
		var prototype = (DripGameItemComponentProto)new GameItemComponentManager().GetProto(
			new MudSharp.Models.GameItemComponentProto
			{
				Type = "Drip", Name = "drip", EditableItem = new MudSharp.Models.EditableItem(),
				Definition = "<Definition><Connectors /></Definition>"
			}, world.Object)!;
		var drip = new MeasuredDrip(prototype, parent.Object);
		Assert.IsTrue(drip.Select(actor.Object, "10 mL", null!, true));
		Assert.AreEqual(10.0, drip.RatePerMinute, 1e-12);

		Assert.IsTrue(HospitalMedicalServiceRunner.SetDripRate(actor.Object, drip, 4.0, out var reason), reason);
		Assert.AreEqual(0.5, drip.RatePerMinute, 1e-12);
		var saved = new MudSharp.Models.GameItemComponent { Id = 1, Definition = drip.Definition };
		var restored = new DripGameItemComponent(saved, prototype, parent.Object);
		Assert.AreEqual(0.5, restored.RatePerMinute, 1e-12);
		units.Setup(x => x.DescribeMostSignificantExact(0.5, UnitType.FluidVolume, actor.Object)).Returns("0.5 mL");
		StringAssert.Contains(restored.Decorate(actor.Object, "", "", DescriptionType.Full, false, PerceiveIgnoreFlags.None),
			"0.5 mL per minute");

		Assert.IsTrue(HospitalMedicalServiceRunner.SetDripRate(actor.Object, drip, 101.0, out reason), reason);
		Assert.AreEqual(101.0 / 30.0, drip.RatePerMinute, 1e-12);
		Assert.IsTrue(HospitalMedicalServiceRunner.SetDripRate(actor.Object, drip, 500.0, out reason), reason);
		Assert.AreEqual(10.0, drip.RatePerMinute, 1e-12);

		parent.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		Assert.IsFalse(HospitalMedicalServiceRunner.SetDripRate(actor.Object, drip, 4.0, out reason));
		Assert.AreEqual(10.0, drip.RatePerMinute, 1e-12);
	}

	[TestMethod]
	public void HospitalBlood_NativePortsMustCarryFlowAfterConnectingBothLegs()
	{
		var (_, _, room, world) = ActorWithHand();
		world.SetupGet(x => x.UnitManager).Returns(Mock.Of<IUnitManager>(x => x.BaseFluidToLitres == 0.001));
		var manager = new GameItemComponentManager();
		var bagProto = (IVBagGameItemComponentProto)manager.GetProto(
			new MudSharp.Models.GameItemComponentProto
			{
				Type = "IVBag", Name = "bag", EditableItem = new MudSharp.Models.EditableItem(),
				Definition = "<Definition LiquidCapacity='50'><Connectors /></Definition>"
			}, world.Object)!;
		var dripProto = (DripGameItemComponentProto)manager.GetProto(
			new MudSharp.Models.GameItemComponentProto
			{
				Type = "Drip", Name = "drip", EditableItem = new MudSharp.Models.EditableItem(),
				Definition = "<Definition><Connectors /></Definition>"
			}, world.Object)!;
		bagProto.Connections.Add(new ConnectorType(Gender.Male, "cannula"));
		var bag = new MeasuredBag(bagProto, Item(world, room).Object);
		var drip = new DripGameItemComponent(dripProto, Item(world, room).Object, true);
		var cannula = new Mock<ICannula>();
		cannula.SetupGet(x => x.FreeConnections).Returns([new ConnectorType(Gender.Female, "cannula")]);
		dripProto.Connections.Add(new ConnectorType(Gender.Female, "cannula"));
		Assert.IsFalse(bag.SupportsFlowThrough(drip, cannula.Object));
		dripProto.Connections.Add(new ConnectorType(Gender.Male, "cannula"));
		Assert.IsTrue(bag.SupportsFlowThrough(drip, cannula.Object));
		// Both cables can still connect, but the bag would use its wrong outlet.
		bagProto.Connections.Insert(0, new ConnectorType(Gender.Male, "other"));
		dripProto.Connections.Insert(0, new ConnectorType(Gender.Female, "other"));
		Assert.IsTrue(bag.CanConnect(null, drip));
		Assert.IsFalse(bag.SupportsFlowThrough(drip, cannula.Object));
		Assert.IsEmpty(bag.ConnectedItems);
		Assert.IsEmpty(drip.ConnectedItems);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void HospitalBlood_NativeBagRecordsActualLastTickAndReleasesDisconnectedMeter(bool disconnectHere)
	{
		var (actor, body, room, world) = ActorWithHand();
		actor.SetupGet(x => x.Id).Returns(75);
		actor.SetupGet(x => x.Race).Returns(Mock.Of<IRace>(x => x.Id == 1));
		var heartbeat = new Mock<IHeartbeatManager>();
		world.SetupGet(x => x.HeartbeatManager).Returns(heartbeat.Object);
		world.SetupGet(x => x.UnitManager).Returns(Mock.Of<IUnitManager>(x => x.BaseFluidToLitres == 0.001));
		var blood = new Mock<ILiquid>();
		blood.SetupGet(x => x.Id).Returns(2);
		blood.SetupGet(x => x.Density).Returns(1.0);
		blood.SetupGet(x => x.MaterialDescription).Returns("blood");
		blood.SetupGet(x => x.DisplayColour).Returns(Telnet.Red);
		var type = Mock.Of<IBloodtype>(x => x.Id == 3);
		body.SetupGet(x => x.BloodLiquid).Returns(blood.Object);
		body.SetupGet(x => x.Bloodtype).Returns(type);
		body.SetupGet(x => x.TotalBloodVolumeLitres).Returns(5.0);
		body.SetupProperty(x => x.CurrentBloodVolumeLitres, 5.0);
		world.Setup(x => x.Races.Get(1)).Returns(actor.Object.Race);
		world.Setup(x => x.Liquids.Get(2)).Returns(blood.Object);
		world.Setup(x => x.Bloodtypes.Get(3)).Returns(type);
		var device = Item(world).Object;
		var cannula = Mock.Of<ICannula>(x => x.InstalledBody == body.Object && x.Parent == device);
		var port = new ConnectorType(Gender.Male, "cannula");
		var drip = new Mock<IDrip>();
		drip.SetupGet(x => x.Parent).Returns(Item(world, room).Object);
		drip.SetupGet(x => x.RatePerMinute).Returns(60.0);
		drip.SetupGet(x => x.ConnectedItems).Returns([Tuple.Create(port, (IConnectable)cannula)]);
		var item = Item(world, room);
		actor.Setup(x => x.CanManipulateItem(item.Object)).Returns(() => actor.Object.CanReachItem(item.Object));
		var prototype = (IVBagGameItemComponentProto)new GameItemComponentManager().GetProto(
			new MudSharp.Models.GameItemComponentProto
			{
				Type = "IVBag", Name = "test bag", EditableItem = new MudSharp.Models.EditableItem(),
				Definition = $"<Definition LiquidCapacity='50'><Connectors><Connection gender='{(short)Gender.Male}' type='cannula'/></Connectors></Definition>"
			}, world.Object)!;
		port = prototype.Connections.Single();
		var bag = new MeasuredBag(prototype, item.Object);
		bag.Login();
		bag.RawConnect(drip.Object, port);
		Assert.IsTrue(bag.Switch(actor.Object, "drain"));
		string DescribeBag() => bag.Decorate(actor.Object, "", "", DescriptionType.Full, false, PerceiveIgnoreFlags.None);
		StringAssert.Contains(DescribeBag(), "Drain");
		var id = Guid.NewGuid();
		Assert.IsTrue(bag.TryMeter(new IVTransferMeter(id, IVBagGameItemComponent.IVMode.Drain, actor.Object,
			drip.Object, cannula, 0, 7.5, () => 20)));
		void Tick() => heartbeat.Raise(x => x.FuzzyFiveSecondHeartbeat += null);
		Tick();
		Assert.AreEqual(5.0, bag.LiquidVolume, 1e-9);
		Assert.IsFalse(bag.CanSwitch(actor.Object, "drip"));
		if (disconnectHere)
		{
			Tick();
			Tick();
			Assert.AreEqual(7.5, bag.LiquidVolume, 1e-9);
			Assert.AreEqual(IVBagGameItemComponent.IVMode.Neutral, bag.Mode);
		}

		bag.RawDisconnect(drip.Object, disconnectHere);
		var expectedVolume = disconnectHere ? 7.5 : 5.0;
		Tick();
		Assert.AreEqual(5.0 - expectedVolume * 0.001, body.Object.CurrentBloodVolumeLitres, 1e-9);
		body.Verify(x => x.StartHealthTick(false), Times.Once);
		Assert.AreEqual((id, expectedVolume), bag.TransferReceipt);
		var saved = new MudSharp.Models.GameItemComponent { Id = 1, Definition = bag.Definition };
		var restored = new IVBagGameItemComponent(saved, prototype, item.Object);
		Assert.AreEqual((id, expectedVolume), restored.TransferReceipt);
		Assert.AreEqual(expectedVolume, restored.LiquidVolume, 1e-9);
		Assert.AreEqual(75L, restored.LiquidMixture.Instances.OfType<BloodLiquidInstance>().Single().SourceId);
		Assert.AreEqual(IVBagGameItemComponent.IVMode.Neutral, restored.Mode);
		Assert.IsFalse(restored.IsMetering(id));

		// The old doctor may no longer have access to this bag.
		bag.RawConnect(drip.Object, port);
		Assert.IsTrue(bag.Switch(actor.Object, "drip"));
		Assert.IsNull(bag.TransferReceipt);
		var next = Guid.NewGuid();
		Assert.IsTrue(bag.TryMeter(new IVTransferMeter(next, IVBagGameItemComponent.IVMode.Drip, actor.Object,
			drip.Object, cannula, expectedVolume, 2, () => 10)));
		bag.EndMetering(id);
		Assert.IsTrue(bag.IsMetering(next));
		bag.EndMetering(next);
		StringAssert.Contains(DescribeBag(), "Neutral");
		bag.Quit();
	}

	[TestMethod]
	public void HospitalBlood_DripConsentOnlyCoversInstalledPortDuringAssignedTreatment()
	{
		var (doctor, doctorBody, room, world) = ActorWithHand();
		var (patient, body, _, _) = ActorWithHand();
		doctor.SetupGet(x => x.Id).Returns(45);
		patient.SetupGet(x => x.Location).Returns(room.Object);
		var port = Item(world);
		var other = Item(world);
		port.SetupGet(x => x.InInventoryOf).Returns(body.Object);
		other.SetupGet(x => x.InInventoryOf).Returns(body.Object);
		var cannula = new Mock<ICannula>();
		cannula.SetupGet(x => x.Parent).Returns(port.Object);
		cannula.SetupGet(x => x.InstalledBody).Returns(body.Object);
		var drip = new Mock<IDrip>();
		var dripItem = Item(world, room);
		drip.SetupGet(x => x.Parent).Returns(dripItem.Object);
		doctor.Setup(x => x.CanManipulateItem(dripItem.Object)).Returns(() => doctor.Object.CanReachItem(dripItem.Object));
		drip.Setup(x => x.CanConnect(null, cannula.Object)).Returns(true);
		drip.Setup(x => x.Connect(null, cannula.Object)).Callback(() =>
			drip.SetupGet(x => x.ConnectedItems).Returns([Tuple.Create(new ConnectorType(Gender.Male, "cannula"),
				(IConnectable)cannula.Object)]));
		var request = new Mock<IHospitalServiceRequest>();
		request.SetupGet(x => x.Service).Returns(Mock.Of<IHospitalService>(x => x.ServiceType == HospitalServiceType.BloodDonation));
		request.SetupGet(x => x.Patient).Returns(patient.Object);
		request.SetupGet(x => x.AssignedEmployeeId).Returns(45);
		request.SetupGet(x => x.Status).Returns(HospitalServiceRequestStatus.InProgress);
		bool Connect() => HospitalMedicalServiceRunner.ConnectTreatmentDrip(doctor.Object, patient.Object, request.Object,
			drip.Object, cannula.Object, out _);

		Assert.IsFalse(Connect(), "A loose item in the patient's inventory is not an installed port.");
		body.SetupGet(x => x.Implants).Returns([cannula.Object]);
		request.SetupGet(x => x.Status).Returns(HospitalServiceRequestStatus.Cancelled);
		Assert.IsFalse(Connect());
		request.SetupGet(x => x.Status).Returns(HospitalServiceRequestStatus.InProgress);
		request.SetupGet(x => x.AssignedEmployeeId).Returns(46);
		Assert.IsFalse(Connect());
		request.SetupGet(x => x.AssignedEmployeeId).Returns(45);
		patient.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		Assert.IsFalse(Connect());
		patient.SetupGet(x => x.Location).Returns(room.Object);
		doctorBody.SetupGet(x => x.HoldLocs).Returns([]);
		Assert.IsFalse(Connect());
		doctorBody.SetupGet(x => x.HoldLocs).Returns([Mock.Of<IGrab>()]);
		Assert.IsTrue(Connect());
		drip.Verify(x => x.Connect(null, cannula.Object), Times.Once);
		Assert.IsFalse(doctor.Object.CanReachItem(port.Object).Truth);
		Assert.IsFalse(doctor.Object.CanReachItem(other.Object).Truth);
		Assert.IsFalse(patient.Object.WillingToPermitInventoryManipulation(doctor.Object));
	}

	[TestMethod]
	[DataRow(false, true)]
	[DataRow(true, false)]
	public void SheathEmpty_OtherInventoryWithoutConsentOrProximity_PreservesContents(bool consent, bool colocated)
	{
		var (actor, _, room, world) = ActorWithHand();
		var (owner, ownerBody, _, _) = ActorWithHand();
		owner.SetupGet(x => x.Location).Returns(colocated ? room.Object : Mock.Of<IRoom>());
		owner.Setup(x => x.WillingToPermitInventoryManipulation(actor.Object)).Returns(consent);
		var sheathItem = Item(world);
		sheathItem.SetupGet(x => x.InInventoryOf).Returns(ownerBody.Object);
		actor.Setup(x => x.CanManipulateItem(It.IsAny<IGameItem>()))
			.Returns<IGameItem>(item => actor.Object.CanReachItem(item));
		var weapon = Item(world);
		weapon.SetupGet(x => x.ContainedIn).Returns(sheathItem.Object);
		var wieldable = new Mock<IWieldable>();
		wieldable.SetupGet(x => x.Parent).Returns(weapon.Object);
		var sheath = TestObjectFactory.CreateUninitialized<SheathGameItemComponent>();
		typeof(GameItemComponent).GetProperty(nameof(GameItemComponent.Parent))!.SetValue(sheath, sheathItem.Object);
		typeof(SheathGameItemComponent).GetField("_contents", BindingFlags.Instance | BindingFlags.NonPublic)!
			.SetValue(sheath, new List<IWieldable> { wieldable.Object });

		sheath.Empty(actor.Object, null!);

		Assert.AreSame(weapon.Object, sheath.Contents.Single());
		Assert.AreSame(sheathItem.Object, weapon.Object.ContainedIn);
		weapon.VerifySet(x => x.ContainedIn = It.IsAny<IGameItem>(), Times.Never);
		weapon.Verify(x => x.Delete(), Times.Never);
		room.Verify(x => x.Insert(It.IsAny<IGameItem>(), It.IsAny<bool>()), Times.Never);
		if (colocated)
		{
			owner.Verify(x => x.WillingToPermitInventoryManipulation(actor.Object), Times.Once);
		}
	}

	[TestMethod]
	[Timeout(3000)]
	public void Reach_DifferentLayerOrRoom_AndContainmentCycle_AreRejected()
	{
		var (actor, _, room, world) = ActorWithHand();
		var item = Item(world, room);
		Assert.IsTrue(actor.Object.CanReachItem(item.Object).Truth);
		item.SetupGet(x => x.RoomLayer).Returns(RoomLayer.InAir);
		Assert.IsFalse(actor.Object.CanReachItem(item.Object).Truth);
		item.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		item.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		Assert.IsFalse(actor.Object.CanReachItem(item.Object).Truth);
		item.SetupGet(x => x.ContainedIn).Returns(item.Object);
		Assert.IsFalse(actor.Object.CanReachItem(item.Object).Truth);
	}

	[TestMethod]
	public void Guard_NullActor_IsReservedForSystemOperations()
	{
		Assert.IsTrue(ItemManipulationGuard.CanManipulate(null, out _, Mock.Of<IGameItem>()));
	}

	[TestMethod]
	public void Guard_NeuralControl_OnlyExemptsInternalImplantsInstalledInTheActor()
	{
		var (actor, body, _, world) = ActorWithHand();
		body.SetupGet(x => x.HoldLocs).Returns([]);
		var item = Item(world);
		var implant = new Mock<IImplantRespondToCommands>();
		implant.SetupGet(x => x.InstalledBody).Returns(body.Object);
		item.Setup(x => x.GetItemType<IImplantRespondToCommands>()).Returns(implant.Object);
		item.Setup(x => x.GetItemType<IImplant>()).Returns(implant.Object);
		Assert.IsTrue(ItemManipulationGuard.CanManipulate(actor.Object, out _, item.Object));
		implant.SetupGet(x => x.External).Returns(true);
		Assert.IsFalse(ItemManipulationGuard.CanManipulate(actor.Object, out _, item.Object));
		implant.SetupGet(x => x.External).Returns(false);
		implant.SetupGet(x => x.InstalledBody).Returns(Mock.Of<IBody>());
		Assert.IsFalse(ItemManipulationGuard.CanManipulate(actor.Object, out _, item.Object));
	}

	[TestMethod]
	public void Inventory_ArrivalPreviewKeepsOrdinaryReachAndAccessRestrictions()
	{
		var (actor, _, reception, world) = ActorWithHand();
		var (body, theatre) = ArrivalPreviewBody(actor);
		var tool = Item(world, theatre);
		tool.Setup(x => x.CanGet(It.IsAny<int>(), It.IsAny<ItemCanGetIgnore>())).Returns(ItemGetResponse.CanGet);
		const ItemCanGetIgnore flags = ItemCanGetIgnore.IgnoreWeight;
		bool Preview() => body.CanGetAfterTravel(tool.Object, null!, 0, flags);

		Assert.IsFalse(body.CanGet(tool.Object, 0, flags));
		Assert.IsTrue(Preview());
		Assert.AreSame(reception.Object, actor.Object.Location);
		Assert.IsFalse(body.CanGet(tool.Object, 0, flags));

		tool.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(2));
		Assert.IsFalse(Preview());
		tool.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1));
		var hostItem = Item(world, theatre);
		var housing = new Mock<IAutomationMountHost>();
		housing.SetupGet(x => x.Parent).Returns(hostItem.Object);
		tool.Setup(x => x.GetItemType<IAutomationMountable>())
			.Returns(Mock.Of<IAutomationMountable>(x => x.MountHost == housing.Object));
		var error = "The housing is closed.";
		housing.Setup(x => x.CanAccessMounts(actor.Object, out error)).Returns(false);
		Assert.IsFalse(Preview());
		housing.Setup(x => x.CanAccessMounts(actor.Object, out error)).Returns(true);
		Assert.IsTrue(Preview());
		theatre.Setup(x => x.CanGetAccess(hostItem.Object, actor.Object)).Returns(false);
		Assert.IsFalse(Preview());
		Assert.IsFalse(body.CanGet(tool.Object, 0, flags));
	}

	[TestMethod]
	public void Inventory_ArrivalPreviewChecksAccessToStoredInstrumentsWithoutAllowingRemoteDraw()
	{
		var (actor, _, _, world) = ActorWithHand();
		var (body, theatre) = ArrivalPreviewBody(actor);
		var holder = Item(world, theatre);
		var stored = Item(world);
		stored.SetupGet(x => x.ContainedIn).Returns(holder.Object);
		var instrument = new Mock<IWieldable>();
		instrument.Setup(x => x.CanWield(actor.Object)).Returns(true);
		instrument.SetupGet(x => x.Parent).Returns(stored.Object);
		stored.Setup(x => x.GetItemType<IWieldable>()).Returns(instrument.Object);
		stored.Setup(x => x.CanGet(0, ItemCanGetIgnore.None)).Returns(ItemGetResponse.CanGet);
		holder.Setup(x => x.GetItemType<ISheath>()).Returns(Mock.Of<ISheath>(x => x.Content == instrument.Object));
		var manipulator = new Mock<IWield>();
		manipulator.Setup(x => x.CanWield(stored.Object, body)).Returns(IWieldItemWieldResult.Success);
		manipulator.Setup(x => x.Hands(stored.Object)).Returns(1);
		SetField(body, "_bodyparts", new HashSet<IBodypart>(body.HoldLocs) { manipulator.Object });
		SetField(body, "_wieldLocs", new List<IWield> { manipulator.Object });
		var worn = typeof(Body).GetField("_wornItems", BindingFlags.Instance | BindingFlags.NonPublic)!;
		worn.SetValue(body, Activator.CreateInstance(worn.FieldType));
		Assert.IsFalse(body.CanDraw(stored.Object, null!));
		Assert.IsTrue(body.CanDraw(stored.Object, null!, ItemCanWieldFlags.IgnoreFreeHands, previewArrival: true));
		Assert.IsFalse(body.CanDraw(stored.Object, null!));
		theatre.Setup(x => x.CanGetAccess(holder.Object, actor.Object)).Returns(false);
		Assert.IsFalse(body.CanDraw(stored.Object, null!, ItemCanWieldFlags.IgnoreFreeHands, previewArrival: true));
	}

	[TestMethod]
	public void Reach_MountedModule_RequiresAccessibleHousingAndHostLocation()
	{
		var (actor, _, room, world) = ActorWithHand();
		var hostItem = Item(world, room);
		var moduleItem = Item(world);
		var host = new Mock<IAutomationMountHost>();
		host.SetupGet(x => x.Parent).Returns(hostItem.Object);
		var mountable = new Mock<IAutomationMountable>();
		mountable.SetupGet(x => x.MountHost).Returns(host.Object);
		moduleItem.Setup(x => x.GetItemType<IAutomationMountable>()).Returns(mountable.Object);
		var error = "The housing is closed.";
		host.Setup(x => x.CanAccessMounts(actor.Object, out error)).Returns(false);
		Assert.AreEqual((false, error), actor.Object.CanReachItem(moduleItem.Object));
		host.Setup(x => x.CanAccessMounts(actor.Object, out error)).Returns(true);
		Assert.IsTrue(actor.Object.CanReachItem(moduleItem.Object).Truth);
		hostItem.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		Assert.IsFalse(actor.Object.CanReachItem(moduleItem.Object).Truth);
	}

	[TestMethod]
	public void Inventory_GetWithNoHands_RejectsBeforeConsideringStackMerging()
	{
		var body = EmptyBody();
		SetField(body, "_holdlocs", new List<IGrab>());
		var item = new Mock<IGameItem>();
		Assert.IsFalse(body.CanGet(item.Object, 0));
		item.Verify(x => x.CanMerge(It.IsAny<IGameItem>()), Times.Never);
	}

	[TestMethod]
	public void Inventory_WeightRetrieval_DeniedSourceNeverSplitsOrTakes()
	{
		var (actor, _, room, world) = ActorWithHand();
		var body = EmptyBody();
		body.Actor = actor.Object;
		var source = Item(world, room);
		var item = Item(world);
		var container = new Mock<IContainer>();
		container.SetupGet(x => x.Contents).Returns([item.Object]);
		container.Setup(x => x.CanTake(actor.Object, item.Object, 0)).Returns(false);
		source.Setup(x => x.GetItemType<IContainer>()).Returns(container.Object);
		Assert.IsFalse(body.CanGetByWeight(item.Object, source.Object, 1.0));
		body.GetByWeight(item.Object, source.Object, 1.0, silent: true);
		item.Verify(x => x.PeekSplitByWeight(It.IsAny<double>()), Times.Never);
		item.Verify(x => x.GetByWeight(It.IsAny<IBody>(), It.IsAny<double>()), Times.Never);
		container.Verify(x => x.Take(It.IsAny<ICharacter>(), It.IsAny<IGameItem>(), It.IsAny<int>()), Times.Never);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void Inventory_ContainerRetrieval_RejectsMissingComponentOrUnrelatedSource(bool suppliedContainer)
	{
		var (actor, _, room, world) = ActorWithHand();
		var body = EmptyBody();
		body.Actor = actor.Object;
		var actualSource = Item(world, room);
		var unrelated = Item(world, room);
		var item = Item(world);
		item.SetupGet(x => x.ContainedIn).Returns(actualSource.Object);
		item.SetupGet(x => x.Quantity).Returns(1);
		var container = new Mock<IContainer>();
		container.SetupGet(x => x.Parent).Returns(unrelated.Object);
		container.SetupGet(x => x.Contents).Returns([]);
		if (suppliedContainer)
		{
			unrelated.Setup(x => x.GetItemType<IContainer>()).Returns(container.Object);
		}

		Assert.IsFalse(body.CanGet(item.Object, unrelated.Object, 0));
		body.Get(item.Object, unrelated.Object, 0, silent: true);

		Assert.AreSame(actualSource.Object, item.Object.ContainedIn);
		container.Verify(x => x.Take(It.IsAny<ICharacter>(), It.IsAny<IGameItem>(), It.IsAny<int>()), Times.Never);
		item.Verify(x => x.Get(It.IsAny<IBody>()), Times.Never);
		item.VerifySet(x => x.ContainedIn = It.IsAny<IGameItem>(), Times.Never);
	}

	[TestMethod]
	public void Inventory_RoomWeightRetrieval_GuardedSourceNeverSplits()
	{
		var (actor, _, room, world) = ActorWithHand();
		var body = EmptyBody();
		body.Actor = actor.Object;
		var item = Item(world, room);
		room.Setup(x => x.CanGetAccess(item.Object, actor.Object)).Returns(false);
		Assert.IsFalse(body.CanGetByWeight(item.Object, 1.0));
		body.GetByWeight(item.Object, 1.0, silent: true);
		item.Verify(x => x.PeekSplitByWeight(It.IsAny<double>()), Times.Never);
		item.Verify(x => x.GetByWeight(It.IsAny<IBody>(), It.IsAny<double>()), Times.Never);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void CurrencyRetrieval_OriginalPilePickupRestriction_PreventsConsumption(bool fromContainer)
	{
		var (actor, _, room, world) = ActorWithHand();
		var body = EmptyBody();
		body.Actor = actor.Object;
		var hand = Mock.Of<IGrab>();
		SetField(body, "_holdlocs", new List<IGrab> { hand });
		SetField(body, "_bodyparts", new HashSet<IBodypart> { hand });
		typeof(Body).GetProperty(nameof(Body.EffectHandler))!.SetValue(body, Mock.Of<IEffectHandler>());
		var item = Item(world, fromContainer ? null : room);
		item.Setup(x => x.CanGet(0, It.IsAny<ItemCanGetIgnore>())).Returns(ItemGetResponse.NoGetEffect);
		var pile = new Mock<ICurrencyPile>();
		pile.SetupGet(x => x.Parent).Returns(item.Object);
		item.Setup(x => x.GetItemType<ICurrencyPile>()).Returns(pile.Object);
		item.Setup(x => x.IsItemType<ICurrencyPile>()).Returns(true);
		room.Setup(x => x.LayerGameItems(It.IsAny<RoomLayer>())).Returns([item.Object]);
		room.Setup(x => x.CanGet(item.Object, actor.Object)).Returns(true);
		var containerItem = Item(world, room);
		var container = new Mock<IContainer>();
		container.SetupGet(x => x.Parent).Returns(containerItem.Object);
		container.SetupGet(x => x.Contents).Returns([item.Object]);
		container.Setup(x => x.CanTake(actor.Object, item.Object, 0)).Returns(true);
		containerItem.Setup(x => x.GetItemType<IContainer>()).Returns(container.Object);
		if (fromContainer) item.SetupGet(x => x.ContainedIn).Returns(containerItem.Object);
		var coin = Mock.Of<ICoin>(x => x.Value == 1.0M);
		var currency = new Mock<ICurrency>();
		currency.Setup(x => x.FindCurrency(It.IsAny<IEnumerable<ICurrencyPile>>(), 1.0M))
			.Returns<IEnumerable<ICurrencyPile>, decimal>((piles, _) =>
				piles.ToDictionary(x => x, _ => new Dictionary<ICoin, int> { [coin] = 1 }));

		if (fromContainer)
		{
			Assert.IsFalse(body.CanGet(currency.Object, containerItem.Object, 1.0M, true));
			Assert.IsNull(body.Get(currency.Object, containerItem.Object, 1.0M, true, null, true, null!));
		}
		else
		{
			Assert.IsFalse(body.CanGet(currency.Object, 1.0M, true));
			Assert.IsNull(body.Get(currency.Object, 1.0M, true, null, true, null!));
		}

		item.Verify(x => x.CanGet(0, ItemCanGetIgnore.IgnoreWeight), Times.AtLeastOnce);
		pile.Verify(x => x.RemoveCoins(It.IsAny<IEnumerable<Tuple<ICoin, int>>>()), Times.Never);
		item.Verify(x => x.Delete(), Times.Never);
		container.Verify(x => x.Take(It.IsAny<ICharacter>(), item.Object, 0), Times.Never);
	}

	[TestMethod]
	public void Inventory_QuantityRetrieval_PreviewCannotBypassOriginalPickupRestriction()
	{
		var (actor, _, room, world) = ActorWithHand();
		var body = EmptyBody();
		body.Actor = actor.Object;
		var hand = Mock.Of<IGrab>();
		SetField(body, "_holdlocs", new List<IGrab> { hand });
		SetField(body, "_bodyparts", new HashSet<IBodypart> { hand });
		typeof(Body).GetProperty(nameof(Body.EffectHandler))!.SetValue(body, Mock.Of<IEffectHandler>());
		var item = Item(world, room);
		var preview = Item(world);
		item.Setup(x => x.CanGet(1, It.IsAny<ItemCanGetIgnore>())).Returns(ItemGetResponse.NoGetEffect);
		item.Setup(x => x.PeekSplit(1)).Returns(preview.Object);
		preview.Setup(x => x.CanGet(It.IsAny<int>(), It.IsAny<ItemCanGetIgnore>())).Returns(ItemGetResponse.CanGet);
		room.Setup(x => x.CanGet(item.Object, actor.Object)).Returns(true);

		Assert.IsFalse(body.CanGet(item.Object, 1));
		body.Get(item.Object, 1, null, true);

		item.Verify(x => x.CanGet(1, ItemCanGetIgnore.None), Times.AtLeastOnce);
		item.Verify(x => x.Get(It.IsAny<IBody>(), It.IsAny<int>()), Times.Never);
	}

	[TestMethod]
	public void Blowgun_HandlessActorCanFireButAnUnusableMouthCannot()
	{
		var (actor, body, room, world) = ActorWithHand();
		body.SetupGet(x => x.HoldLocs).Returns([]);
		var mouth = TestObjectFactory.CreateUninitialized<MouthProto>();
		body.SetupGet(x => x.Bodyparts).Returns([mouth]);
		body.SetupGet(x => x.IsBreathing).Returns(true);
		var item = Item(world, room);
		var weapon = new BlowgunGameItemComponent(
			TestObjectFactory.CreateUninitialized<BlowgunGameItemComponentProto>(), item.Object, true)
		{
			LoadedAmmo = Mock.Of<IAmmo>(),
			IsReadied = true
		};
		Assert.IsTrue(weapon.CanFire(actor.Object, Mock.Of<IPerceivable>()));
		body.Setup(x => x.CanUseBodypart(mouth)).Returns(CanUseBodypartResult.CantUsePartDamage);
		Assert.IsFalse(weapon.CanFire(actor.Object, Mock.Of<IPerceivable>()));
		StringAssert.Contains(weapon.WhyCannotFire(actor.Object, Mock.Of<IPerceivable>()), "functioning mouth");
	}

	[TestMethod]
	public void Switch_DirectRuntimeCall_RejectsHandLossAndLostAccessWithoutMutation()
	{
		var (actor, body, room, world) = ActorWithHand();
		var item = Item(world, room);
		actor.Setup(x => x.CanManipulateItem(item.Object)).Returns(() => actor.Object.CanReachItem(item.Object));
		var component = new ToggleSwitchGameItemComponent(
			TestObjectFactory.CreateUninitialized<ToggleSwitchGameItemComponentProto>(), item.Object, true);
		Assert.IsTrue(component.CanSwitch(actor.Object, "on"));
		body.SetupGet(x => x.HoldLocs).Returns([]);
		Assert.IsFalse(component.Switch(actor.Object, "on"));
		Assert.IsFalse(component.SwitchedOn);
		body.SetupGet(x => x.HoldLocs).Returns([Mock.Of<IGrab>()]);
		item.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		Assert.IsFalse(component.Switch(actor.Object, "on"));
		Assert.IsFalse(component.SwitchedOn);
		item.SetupGet(x => x.Location).Returns(room.Object);
		Assert.IsTrue(component.Switch(actor.Object, "on"));
		Assert.IsTrue(component.SwitchedOn);
	}

	[TestMethod]
	public void Telekinesis_BypassesHandsOnlyInsideEligibleOperation_AndRechecksBeforeExecution()
	{
		var (actor, body, room, world) = ActorWithHand();
		body.SetupGet(x => x.HoldLocs).Returns([]);
		var item = Item(world, room);
		var component = new ToggleSwitchGameItemComponent(
			TestObjectFactory.CreateUninitialized<ToggleSwitchGameItemComponentProto>(), item.Object, true);
		item.Setup(x => x.GetItemTypes<ISwitchable>()).Returns([component]);
		var eligible = true;
		Assert.IsTrue(TelekineticManipulation.TryPrepare(actor.Object, item.Object, "switch", new("on"),
			_ => eligible, out var execute, out _));
		Assert.IsFalse(component.CanSwitch(actor.Object, "on"));
		eligible = false;
		Assert.IsFalse(execute());
		Assert.IsFalse(component.SwitchedOn);
		eligible = true;
		Assert.IsTrue(execute());
		Assert.IsTrue(component.SwitchedOn);
		Assert.IsFalse(component.CanSwitch(actor.Object, "off"));
	}

	[TestMethod]
	public void MedicalContinuation_HandLossStopsBeforeTreatment()
	{
		var (actor, body, _, _) = ActorWithHand();
		body.SetupGet(x => x.HoldLocs).Returns([]);
		var effect = TestObjectFactory.CreateUninitialized<PerformingCPR>();
		typeof(Effect).GetProperty(nameof(Effect.Owner))!.SetValue(effect, actor.Object);
		typeof(CharacterAction).GetProperty(nameof(CharacterAction.CharacterOwner))!.SetValue(effect, actor.Object);
		effect.ExpireEffect();
		actor.Verify(x => x.RemoveEffect(effect, true), Times.Once);
	}

	private static (Mock<ICharacter> Actor, Mock<IBody> Body, Mock<IRoom> Room, Mock<IFuturemud> World) ActorWithHand()
	{
		var actor = new Mock<ICharacter>();
		var body = new Mock<IBody>();
		var room = new Mock<IRoom>();
		var world = new Mock<IFuturemud>();
		body.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1));
		body.SetupGet(x => x.HoldLocs).Returns([Mock.Of<IGrab>()]);
		body.Setup(x => x.CanUseBodypart(It.IsAny<IBodypart>())).Returns(CanUseBodypartResult.CanUse);
		body.SetupGet(x => x.Actor).Returns(actor.Object);
		actor.SetupGet(x => x.Body).Returns(body.Object);
		actor.SetupGet(x => x.Location).Returns(room.Object);
		actor.SetupGet(x => x.Gameworld).Returns(world.Object);
		actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		actor.Setup(x => x.ColocatedWith(It.IsAny<IPerceivable>()))
			.Returns<IPerceivable>(other => actor.Object.Location == other.Location && actor.Object.RoomLayer == other.RoomLayer);
		room.Setup(x => x.CanGetAccess(It.IsAny<IGameItem>(), actor.Object)).Returns(true);
		return (actor, body, room, world);
	}

	private static Mock<IGameItem> Item(Mock<IFuturemud> world, Mock<IRoom>? room = null)
	{
		var item = new Mock<IGameItem>();
		item.Setup(x => x.Equals(It.IsAny<IGameItem>())).Returns<IGameItem>(other => ReferenceEquals(item.Object, other));
		item.SetupGet(x => x.Gameworld).Returns(world.Object);
		item.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1));
		item.SetupGet(x => x.Location).Returns(room?.Object!);
		return item;
	}

	private static (Body Body, Mock<IRoom> Theatre) ArrivalPreviewBody(Mock<ICharacter> actor)
	{
		var theatre = new Mock<IRoom>();
		theatre.Setup(x => x.CanGetAccess(It.IsAny<IGameItem>(), actor.Object)).Returns(true);
		theatre.Setup(x => x.CanGet(It.IsAny<IGameItem>(), actor.Object)).Returns(true);
		var body = EmptyBody();
		body.Actor = actor.Object;
		var hand = new Mock<IGrab>();
		hand.Setup(x => x.CanGrab(It.IsAny<IGameItem>(), body)).Returns(WearlocGrabResult.Success);
		SetField(body, "_holdlocs", new List<IGrab> { hand.Object });
		SetField(body, "_bodyparts", new HashSet<IBodypart> { hand.Object });
		SetField(body, "_heldItems", new List<Tuple<IGameItem, IGrab>>());
		SetField(body, "_wieldedItems", new List<Tuple<IGameItem, IWield>>());
		typeof(Body).GetProperty(nameof(Body.EffectHandler))!.SetValue(body, Mock.Of<IEffectHandler>());
		SetField(body, "_carriedItems", new List<IGameItem>());
		typeof(Body).GetProperty(nameof(Body.Race))!.SetValue(body, Mock.Of<IRace>());
		return (body, theatre);
	}

	private static Body EmptyBody()
	{
		var body = TestObjectFactory.CreateUninitialized<Body>();
		typeof(Body).GetProperty(nameof(Body.Prototype))!.SetValue(body, Mock.Of<IBodyPrototype>());
		foreach (var field in new[] { "_bodyparts", "_organs", "_bones", "_limbs", "_prosthetics" })
		{
			var info = typeof(Body).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)!;
			info.SetValue(body, Activator.CreateInstance(info.FieldType));
		}
		return body;
	}

	private static void SetField(Body body, string name, object value)
	{
		typeof(Body).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(body, value);
	}
}
