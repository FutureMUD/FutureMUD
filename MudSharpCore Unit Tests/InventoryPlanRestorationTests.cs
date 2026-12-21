#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;

namespace MudSharp_Unit_Tests;

[TestClass]
public class InventoryPlanRestorationTests
{
	[TestMethod]
	public void FinalisePlan_WornKeyringHeldToUnlockDoor_WearsOnceWithoutAnExplicitWearAction()
	{
		var actor = new Mock<ICharacter>();
		var body = new Mock<IBody>();
		var keyring = new Mock<IGameItem>();
		actor.SetupGet(x => x.Body).Returns(body.Object);
		keyring.Setup(x => x.ColocatedWith(actor.Object)).Returns(true);
		keyring.Setup(x => x.Equals(keyring.Object)).Returns(true);
		keyring.SetupGet(x => x.InInventoryOf).Returns(body.Object);
		body.SetupGet(x => x.HeldItems).Returns([keyring.Object]);
		body.SetupGet(x => x.WornItems).Returns([]);

		var world = Mock.Of<IFuturemud>();
		var hold = new InventoryPlanActionHold(world, 0, 0, item => item == keyring.Object, null);
		var plan = new InventoryPlanTemplate(world, hold).CreatePlan(actor.Object);
		_ = new InventoryPlanItemEffect(actor.Object, plan)
		{
			TargetItem = keyring.Object,
			DesiredState = DesiredItemState.Worn
		};

		plan.FinalisePlan();
		plan.FinalisePlan();

		body.Verify(x => x.Wear(keyring.Object, null, false), Times.Once);
	}
}
