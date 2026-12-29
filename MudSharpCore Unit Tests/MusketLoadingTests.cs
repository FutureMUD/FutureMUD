#nullable enable

using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.GameItems.Prototypes;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class MusketLoadingTests
{
	[TestMethod]
	public void ShotProjectileOutcome_SingleCharge_PreservesFirstShotAndAppliesPelletSpread()
	{
		Assert.AreEqual(Outcome.Pass, MusketGameItemComponent.ShotProjectileOutcome(Outcome.Pass, 0, 1.0));
		Assert.AreEqual(Outcome.MinorPass, MusketGameItemComponent.ShotProjectileOutcome(Outcome.Pass, 2, 0.5));
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void TakeOne_FromHeldStack_DetachesOneCopyAndHonoursCallbackCustody(bool claimed)
	{
		var actor = new Mock<ICharacter>();
		var body = Mock.Of<IBody>();
		actor.SetupGet(x => x.Body).Returns(body);
		var stack = new Mock<IGameItem>();
		stack.SetupGet(x => x.InInventoryOf).Returns(body);
		stack.Setup(x => x.GetItemType<IStackable>()).Returns(Mock.Of<IStackable>(x => x.Quantity == 4));
		var split = new Mock<IGameItem>();
		var other = Mock.Of<IGameItem>();
		split.SetupProperty(x => x.ContainedIn);
		stack.Setup(x => x.Get(null, 1)).Returns(split.Object);
		if (claimed)
		{
			split.Setup(x => x.Login()).Callback(() => split.Object.ContainedIn = other);
		}

		var unit = ComponentItemTransfer.TakeOne(actor.Object, stack.Object);

		Assert.AreSame(claimed ? null : split.Object, unit);
		Assert.AreSame(claimed ? other : null, split.Object.ContainedIn);
		Assert.AreSame(body, stack.Object.InInventoryOf);
		stack.Verify(x => x.Get(null, 1), Times.Once);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void InstallMatchCord_LockInvalidatedBySplit_RecoversOnlyUnclaimedCord(bool claimed)
	{
		var actor = new Mock<ICharacter>();
		var body = Mock.Of<IBody>();
		var room = Mock.Of<IRoom>();
		actor.SetupGet(x => x.Body).Returns(body);
		actor.SetupGet(x => x.Location).Returns(room);
		var parent = new Mock<IGameItem>();
		var musket = new MusketGameItemComponent(TestObjectFactory.CreateUninitialized<MusketGameItemComponentProto>(),
			parent.Object, temporary: true);
		var stack = new Mock<IGameItem>();
		stack.SetupGet(x => x.InInventoryOf).Returns(body);
		stack.Setup(x => x.GetItemType<IStackable>()).Returns(Mock.Of<IStackable>(x => x.Quantity == 2));
		var cord = new Mock<IGameItem>();
		var other = claimed ? Mock.Of<IGameItem>() : null;
		cord.SetupProperty(x => x.ContainedIn);
		stack.Setup(x => x.Get(null, 1)).Returns(cord.Object);
		cord.Setup(x => x.HandleEvent(EventType.ItemFinishedLoading, cord.Object)).Callback(() =>
		{
			parent.SetupGet(x => x.Destroyed).Returns(true);
			cord.Object.ContainedIn = other;
		});
		cord.Setup(x => x.Drop(room)).Callback(() => cord.SetupGet(x => x.Location).Returns(room)).Returns(cord.Object);
		var plan = new Mock<IInventoryPlan>();
		plan.Setup(x => x.PlanIsFeasible()).Returns(InventoryPlanFeasibility.Feasible);
		plan.Setup(x => x.ExecuteWholePlan()).Returns([new InventoryPlanActionResult
		{
			OriginalReference = "matchcord", ActionState = DesiredItemState.Held, PrimaryTarget = stack.Object
		}]);

		musket.InstallMatchCord(actor.Object, plan.Object);

		stack.Verify(x => x.Get(null, 1), Times.Once);
		cord.Verify(x => x.Drop(room), claimed ? Times.Never() : Times.Once());
		Assert.AreSame(other, cord.Object.ContainedIn);
		Assert.AreSame(claimed ? null : room, cord.Object.Location);
		Assert.AreSame(body, stack.Object.InInventoryOf);
		Assert.IsFalse(musket.AllContainedItems.Any());
	}

	[TestMethod]
	[DataRow(true, false)]
	[DataRow(false, false)]
	[DataRow(false, true)]
	public void UnpackLoadingBundle_UsesOneHandAndPreservesEveryParticipant(bool blank, bool refuse)
	{
		var actor = new Mock<ICharacter>();
		var body = new Mock<IBody>();
		actor.SetupGet(x => x.Body).Returns(body.Object);
		var carrier = new Mock<IGameItem>();
		var pile = new PileGameItemComponent((PileGameItemComponentProto)null!, carrier.Object, temporary: true);
		carrier.Setup(x => x.GetItemType<PileGameItemComponent>()).Returns(pile);
		var wad = new Mock<IGameItem>();
		var ball = new Mock<IGameItem>();
		foreach (var item in new[] { wad, ball })
		{
			item.Setup(x => x.Equals(It.IsAny<IGameItem>()))
				.Returns((IGameItem other) => ReferenceEquals(other, item.Object));
		}

		wad.SetupProperty(x => x.ContainedIn);
		ball.SetupProperty(x => x.ContainedIn);
		pile.SetContents(blank ? [wad.Object] : [ball.Object, wad.Object]);
		body.SetupGet(x => x.HeldOrWieldedItems).Returns([carrier.Object]);
		carrier.SetupGet(x => x.InInventoryOf).Returns(body.Object);
		body.Setup(x => x.Take(carrier.Object)).Callback(() =>
		{
			if (!refuse) carrier.SetupGet(x => x.InInventoryOf).Returns((IBody)null!);
		});

		Assert.AreEqual(!refuse, MusketGameItemComponent.UnpackLoadingBundle(
			actor.Object, carrier.Object, wad.Object, blank ? null! : ball.Object));

		Assert.AreSame(refuse ? carrier.Object : null, wad.Object.ContainedIn);
		Assert.AreSame(refuse ? carrier.Object : null, ball.Object.ContainedIn);
		Assert.AreEqual(refuse ? 2 : 0, pile.Contents.Count());
		carrier.Verify(x => x.Delete(), refuse ? Times.Never() : Times.Once());
		ball.Verify(x => x.Delete(), Times.Never());
		wad.Verify(x => x.Delete(), Times.Never());
		body.Verify(x => x.SwapInPlace(It.IsAny<IGameItem>(), It.IsAny<IGameItem>()), Times.Never());
	}

	[TestMethod]
	[DataRow("Item", false)]
	[DataRow("Item", true)]
	[DataRow("MatchCord", false)]
	[DataRow("MatchCord", true)]
	[DataRow("IgnitionStone", false)]
	public void Load_SavedBarrelOrLock_RestoresOnlyUnclaimedPhysicalItems(string slot, bool claimed)
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var parent = new Mock<IGameItem>();
		parent.SetupGet(x => x.Gameworld).Returns(world.Object);
		var owner = claimed ? Mock.Of<IGameItem>() : null;
		var child = new Mock<IGameItem>();
		child.SetupProperty(x => x.ContainedIn, owner);
		child.Setup(x => x.LoadTimeSetContainedIn(parent.Object)).Callback(() => child.Object.ContainedIn = parent.Object);
		world.Setup(x => x.TryGetItem(It.IsAny<long>(), true))
			.Returns<long, bool>((id, _) => id == 11 ? child.Object : null!);
		var reference = new XElement(slot, 11);
		var xml = new XElement("Definition", slot == "Item" ? new XElement("Magazine", reference) : reference,
			new XElement("MatchLit", true));
		var prototype = TestObjectFactory.CreateUninitialized<MusketGameItemComponentProto>();
		prototype.Id = 72;
		var musket = new MusketGameItemComponent(
			new MudSharp.Models.GameItemComponent { Id = 1, Definition = xml.ToString() },
			prototype, parent.Object);

		Assert.AreEqual(!claimed, musket.AllContainedItems.Any(x => ReferenceEquals(x, child.Object)));
		Assert.AreEqual(slot == "MatchCord" && !claimed, musket.MatchLit);
		Assert.AreSame(claimed ? owner : parent.Object, child.Object.ContainedIn);
		child.Verify(x => x.LoadTimeSetContainedIn(parent.Object), claimed ? Times.Never() : Times.Once());
		child.VerifySet(x => x.Changed = It.IsAny<bool>(), Times.Never);
	}

	[TestMethod]
	public void Unjam_Removal_RestoresStoredPickOnceAfterUnsubscribingInventoryHandlers()
	{
		var actor = new Mock<ICharacter>();
		var body = new Mock<IBody>();
		actor.SetupGet(x => x.Body).Returns(body.Object);
		var weapon = new Mock<IJammableWeapon>();
		weapon.SetupGet(x => x.Parent).Returns(Mock.Of<IGameItem>());
		var pick = Mock.Of<IGameItem>();
		var restores = 0;
		var effect = new UnjammingGun(actor.Object, weapon.Object, pick, DesiredItemState.InContainer)
		{
			OnStopAction = _ =>
			{
				restores++;
				body.Raise(x => x.OnInventoryChange += null, InventoryState.Held, InventoryState.InContainer, pick);
			}
		};

		effect.RemovalEffect();
		effect.RemovalEffect();

		Assert.AreEqual(1, restores);
		Assert.IsFalse(actor.Invocations.Any(x => x.Method.Name == "RemoveEffect"));
	}
}
