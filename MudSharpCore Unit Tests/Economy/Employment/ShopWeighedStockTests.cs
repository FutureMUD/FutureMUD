using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Shops;
using MudSharp.Form.Characteristics;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.NPC.AI;

#nullable enable

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	private static StockOrder WeighedOrder(bool inputs, double available = 725.25, int? hands = null)
	{
		var shop = new StockOrder(inputs: inputs, hands: hands, pickups: hands ?? 0,
			weight: new ShopPurchaseWeight(800, 91, 1000, 300));
		var material = Mock.Of<ISolid>(x => x.Id == 800 && x.Name == "linen");
		var tag = Mock.Of<ITag>(x => x.Id == 91 && x.Name == "cloth" && x.FullName == "cloth");
		var characteristics = new Dictionary<ICharacteristicDefinition, ICharacteristicValue>();
		foreach (var line in new[] { shop.Retail, shop.Wholesale })
		{
			line.SetupGet(x => x.MerchandiseType).Returns(MerchandiseType.Commodity);
			line.SetupGet(x => x.CommodityMaterial).Returns(material);
			line.SetupGet(x => x.CommodityTag).Returns(tag);
			line.SetupGet(x => x.CommodityCharacteristicRequirements).Returns(characteristics);
			line.SetupGet(x => x.CommodityPricingWeight).Returns(100.0);
		}

		ICommodity Pile(double weight) => Mock.Of<ICommodity>(x => x.Material == material &&
			x.Tag == tag && x.Weight == weight && x.CommodityCharacteristics == characteristics);
		shop.Pill.Setup(x => x.GetItemType<ICommodity>()).Returns(Pile(500.0));
		shop.Buyer.Setup(x => x.StocktakeMerchandiseWeight(shop.Retail.Object)).Returns((available / 2, available / 2));
		if (inputs)
		{
			shop.WorkshopItems.Clear();
			var partial = shop.AddWorkshopGoods(1);
			partial.Setup(x => x.GetItemType<ICommodity>()).Returns(Pile(available));
			var foreign = shop.AddWorkshopGoods(1);
			foreign.Setup(x => x.GetItemType<ICommodity>()).Returns(Pile(900.0));
			foreign.SetupGet(x => x.HasOwner).Returns(true);
		}

		shop.Supplier.Setup(x => x.PriceForMerchandiseWeight(It.IsAny<ICharacter?>(), shop.Wholesale.Object, It.IsAny<double>()))
			.Returns((ICharacter? actor, IMerchandise _, double _) => actor is null ? shop.Quote : shop.Checkout);
		shop.Supplier.Setup(x => x.CanBuyCommodityWeight(shop.Worker.Object, shop.Wholesale.Object, It.IsAny<double>(),
			It.IsAny<IPaymentMethod>(), It.IsAny<IEnumerable<IGameItem>>())).Returns((true, string.Empty));
		shop.Supplier.Setup(x => x.BuyCommodityWeight(shop.Worker.Object, shop.Wholesale.Object, It.IsAny<double>(),
				It.IsAny<IPaymentMethod>(), It.IsAny<IEnumerable<IGameItem>>()))
			.Returns((ICharacter _, IMerchandise _, double weight, IPaymentMethod payment, IEnumerable<IGameItem> goods) =>
			{
				Assert.AreSame(shop.Pill.Object, goods.Single());
				Assert.IsTrue(((IShopCheckoutPayment)payment).TryTakePayment(shop.Checkout));
				shop.Sold++;
				shop.Available = false;
				shop.Pill.Setup(x => x.GetItemType<ICommodity>()).Returns(Pile(weight));
				if (hands.HasValue)
				{
					Shop.DeliverPurchasedItems(shop.Worker.Object, goods, payment);
				}
				return new[] { shop.Pill.Object };
			});
		return shop;
	}

	[TestMethod]
	[DataRow(true, 725.25, 274.75)]
	[DataRow(false, 725.25, 274.75)]
	[DataRow(true, 10.0, 300.0)]
	public void WeighedOrders_UseTheSmallerOfPhysicalDeficitAndTripLimitAndRetainPaidCustody(
		bool inputs, double available, double expected)
	{
		var shop = WeighedOrder(inputs, available);
		var rule = shop.Goal.Configuration.Conditions!.OfType<ShopStockPurchaseCondition>().Single();
		Assert.AreEqual(rule, ShopStockPurchaseCondition.FromRecord(rule.Key, rule.Target, rule.Maximum));
		var task = shop.Order();
		var purchase = (PurchaseActionStep)task.ActionPlan.Steps[2];
		Assert.AreEqual("800|91", purchase.CommodityDescriptor);
		Assert.AreEqual(expected, purchase.CommodityWeight);
		var result = shop.Dispatcher.AdvanceTask(task, shop.Context);
		Assert.IsTrue(result.Success, result.Message);
		var destination = inputs ? shop.Store : shop.Floor;
		shop.Worker.SetupGet(x => x.Location).Returns(destination);
		var resumed = new EmploymentTaskContext(shop.Buyer.Object);
		var delivery = AdvanceTaskOrAssignmentFailure(shop.Dispatcher, task, resumed, shop.Profile);
		Assert.IsTrue(delivery.Success, delivery.Message);
		Assert.AreEqual(EmploymentTaskStatus.Completed, task.Status);
		Assert.AreSame(shop.Pill.Object, resumed.AvailableItems(destination).Single(x => x.Id == shop.Pill.Object.Id));
		shop.Buyer.Verify(x => x.AddToStock(shop.Worker.Object, shop.Pill.Object, shop.Retail.Object),
			inputs ? Times.Never() : Times.Once());
		Assert.AreEqual(1, shop.Sold);
		Assert.AreEqual(0M, VirtualCashLedger.Balance(shop.Buyer.Object, shop.Money.Object));
		Assert.AreEqual(3M, VirtualCashLedger.Balance(shop.Supplier.Object, shop.Money.Object));
	}

	[TestMethod]
	[DataRow("less needed")]
	[DataRow("new material")]
	[DataRow("wrong tag")]
	[DataRow("incompatible pile")]
	[DataRow("insufficient weight")]
	[DataRow("higher quote")]
	[DataRow("no hands")]
	public void WeighedOrders_RecheckBeforePayment(string change)
	{
		var shop = WeighedOrder(true, hands: change == "no hands" ? 0 : null);
		var task = shop.Order();
		switch (change)
		{
			case "less needed":
				Mock.Get(shop.WorkshopItems[0].GetItemType<ICommodity>()).SetupGet(x => x.Weight).Returns(800);
				break;
			case "new material": shop.Retail.SetupGet(x => x.CommodityMaterial).Returns(Mock.Of<ISolid>(x => x.Id == 799)); break;
			case "wrong tag": shop.Wholesale.SetupGet(x => x.CommodityTag).Returns((ITag)null!); break;
			case "incompatible pile": shop.Compatible = false; break;
			case "insufficient weight":
				Mock.Get(shop.Pill.Object.GetItemType<ICommodity>()).SetupGet(x => x.Weight).Returns(100);
				break;
			case "higher quote": shop.Checkout = 4M; break;
		}

		var checkout = change == "no hands" ? new EmploymentTaskContext(shop.Buyer.Object, true) : shop.Context;
		var result = shop.Dispatcher.AdvanceTask(task, checkout);
		Assert.IsFalse(result.Success, result.Message);
		if (change == "no hands")
		{
			StringAssert.Contains(result.Message, "hands");
		}
		shop.AssertNoSale();
	}

	[TestMethod]
	[DataRow("NaN:200")]
	[DataRow("500:Infinity")]
	[DataRow("500:0")]
	[DataRow("-1:1")]
	[DataRow("500:1:1")]
	public void WeighedOrders_UnreadableMassNeverFallsBackToCountedStock(string weights)
	{
		var invalid = ShopStockPurchaseCondition.FromRecord($"buyweight:v1:601:701:402:10:0:800:91:{weights}", 0, 3M);
		Assert.AreEqual(0L, invalid.MerchandiseId);
	}

	[TestMethod]
	public void WeighedOrders_EnoughStockOrAnExcessiveQuoteNeverSendsAWorker()
	{
		var shop = WeighedOrder(false, 1000);
		Assert.IsEmpty(shop.Evaluate());
		shop.AssertNoSale();
		shop = WeighedOrder(true);
		shop.Quote = 3.5M;
		Assert.IsEmpty(shop.Evaluate());
		shop.AssertNoSale();
	}

	[TestMethod]
	public void WeighedDelivery_ApproachesTheShopfrontOnceForALocalStockroomKeyCheck()
	{
		var shop = WeighedOrder(true);
		var step = (ShopStockTransferActionStep)shop.Order().ActionPlan.Steps[3];
		var worker = shop.Worker.Object;
		Assert.AreSame(shop.Store, EmploymentWorkerAI.StepPathTarget(step, shop.Context, worker, _ => true));
		Assert.AreSame(shop.Floor, EmploymentWorkerAI.StepPathTarget(step, shop.Context, worker, room => room == shop.Floor));
		Assert.IsNull(EmploymentWorkerAI.StepPathTarget(step, shop.Context, worker, _ => false));
		shop.Worker.SetupGet(x => x.Location).Returns(shop.Floor);
		Assert.IsNull(EmploymentWorkerAI.StepPathTarget(step, shop.Context, worker, room => room == shop.Floor));
		Assert.AreSame(shop.Store, EmploymentWorkerAI.StepPathTarget(step, shop.Context, worker, _ => true));
		shop.Worker.SetupGet(x => x.Location).Returns(shop.Store);
		Assert.AreSame(shop.Store, EmploymentWorkerAI.StepPathTarget(step, shop.Context, worker, _ => false));
	}

	[TestMethod]
	public void DeliveryFromSupplier_LockedWorkshopApproachesCounterThenRequiresAccess()
	{
		var shop = WeighedOrder(true);
		var workshop = Room(13, "Smithy").Object;
		shop.Buyer.SetupGet(x => x.WorkshopRoom).Returns(workshop);
		var delivery = new DeliverItemsActionStep(workshop);
		var worker = shop.Worker.Object;
		Assert.AreSame(workshop, EmploymentWorkerAI.StepPathTarget(delivery, shop.Context, worker, _ => true));
		Assert.AreSame(shop.Floor, EmploymentWorkerAI.StepPathTarget(delivery, shop.Context, worker, x => x == shop.Floor));
		Assert.IsNull(EmploymentWorkerAI.StepPathTarget(delivery, shop.Context, worker, _ => false));
		Assert.IsNull(EmploymentWorkerAI.StepPathTarget(new DeliverItemsActionStep(Room(14, "Other").Object),
			shop.Context, worker, x => x == shop.Floor));

		shop.Worker.SetupGet(x => x.Location).Returns(shop.Floor);
		Assert.IsNull(EmploymentWorkerAI.StepPathTarget(delivery, shop.Context, worker, x => x == shop.Floor));
		Assert.AreSame(workshop, EmploymentWorkerAI.StepPathTarget(delivery, shop.Context, worker, x => x == workshop));
	}

	[TestMethod]
	public void DeliveryFromSupplier_RetryRequiresOriginalParcelAfterReservationRelease()
	{
		var shop = new StockOrder(hands: 1, pickups: 1);
		var buyer = shop.Buyer.Object;
		var manager = shop.Manager.Object;
		var worker = shop.Worker.Object;
		var budget = new MoneyAmount(shop.Money.Object, 3M);
		var plan = new EmploymentActionPlan([
			new CataloguedActionShellStep("authorise", "inputs", budget),
			new CataloguedActionShellStep("reserve", "inputs", budget),
			new PurchaseActionStep(1, EmploymentItemSelector.ForPrototype(701), "402", shop.Money.Object, budget),
			new CataloguedActionShellStep("release", "all"),
			new DeliverItemsActionStep(shop.Store)
		]);
		shop.Shelf = 2; // The fixture's retail order is already satisfied.
		buyer.ManagerGoalBoard.CreateGoal(new ManagerGoalDefinition(ManagerGoalType.MaintainCraftMaterialSupply,
			plan.RequiredAuthority, new ManagerGoalConfiguration("Workshop inputs", plan), 1, TimeSpan.Zero), manager);
		var task = shop.Order();
		for (var i = 0; i < 2; i++)
		{
			var result = shop.Dispatcher.AdvanceTask(task, new EmploymentTaskContext(buyer, true));
			Assert.IsTrue(result.Success, result.Message);
		}

		Assert.IsFalse(shop.Dispatcher.AdvanceTask(task, new EmploymentTaskContext(buyer, true)).Success);
		Assert.AreEqual(EmploymentTaskStatus.Blocked, task.Status);
		Assert.IsFalse(buyer.TaskBoard.RequeueActiveTask(task, manager, "Do not lose the parcel"));
		var body = Mock.Get(worker.Body);
		body.SetupGet(x => x.HeldOrWieldedItems).Returns([]);
		Assert.IsFalse(buyer.TaskBoard.RetryActiveTask(task, manager, "Missing paid goods"));
		body.SetupGet(x => x.HeldOrWieldedItems).Returns([shop.Pill.Object]);
		Assert.IsTrue(buyer.TaskBoard.RetryActiveTask(task, manager, "Access restored"), task.BlockedReason);
		Assert.AreSame(worker, task.AssignedEmployee);
		Assert.AreEqual(4, ((EmploymentActiveTask)task).NextStepIndex);
		shop.Worker.SetupGet(x => x.Location).Returns(shop.Store);
		var resumed = new EmploymentTaskContext(buyer, true);
		resumed.SetAvailableItems(shop.Store, []);
		var resultAtStore = shop.Dispatcher.AdvanceTask(task, resumed);
		Assert.IsTrue(resultAtStore.Success, resultAtStore.Message);
		Assert.AreSame(shop.Pill.Object, resumed.AvailableItems(shop.Store).Single());
		Assert.AreEqual(EmploymentTaskStatus.Completed, task.Status);
		Assert.AreEqual(1, shop.Sold);
		Assert.IsFalse(buyer.TaskBoard.RetryActiveTask(task, manager, "Already delivered"));
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void WeighedDelivery_RetryResumesOnlyTheOriginalBuyersPaidParcel(bool inputs)
	{
		var shop = WeighedOrder(inputs, hands: 1);
		var task = shop.Order();
		var paid = shop.Dispatcher.AdvanceTask(task, new EmploymentTaskContext(shop.Buyer.Object, true));
		Assert.IsTrue(paid.Success, paid.Message);
		shop.Compatible = false;
		var blocked = shop.Dispatcher.AdvanceTask(task, new EmploymentTaskContext(shop.Buyer.Object, true));
		Assert.IsFalse(blocked.Success);
		Assert.AreEqual(EmploymentTaskStatus.Blocked, task.Status);
		var board = shop.Buyer.Object.TaskBoard;
		Assert.IsFalse(board.RetryActiveTask(task, shop.Manager.Object, "Still incompatible"));
		shop.Compatible = true;
		Assert.IsFalse(board.RequeueActiveTask(task, shop.Manager.Object, "Cannot detach paid goods"));
		Assert.IsTrue(board.RetryActiveTask(task, shop.Manager.Object, "Restored destination"), task.BlockedReason);
		Assert.AreSame(shop.Worker.Object, task.AssignedEmployee);
		Assert.AreEqual(EmploymentTaskStatus.Assigned, task.Status);
		Assert.AreEqual(3, ((EmploymentActiveTask)task).NextStepIndex);
		Assert.IsEmpty(shop.Evaluate());
		var destination = inputs ? shop.Store : shop.Floor;
		shop.Worker.SetupGet(x => x.Location).Returns(destination);
		var resumed = new EmploymentTaskContext(shop.Buyer.Object, true);
		resumed.SetAvailableItems(destination, []);
		var delivery = shop.Dispatcher.AdvanceTask(task, resumed);
		Assert.IsTrue(delivery.Success, delivery.Message);
		Assert.AreSame(shop.Pill.Object, resumed.AvailableItems(destination).Single());
		Assert.AreEqual(EmploymentTaskStatus.Completed, task.Status);
		Assert.AreEqual(1, shop.Sold);
		Assert.IsFalse(board.RetryActiveTask(task, shop.Manager.Object, "Already delivered"));
	}
}
