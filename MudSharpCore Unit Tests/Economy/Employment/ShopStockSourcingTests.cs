using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Shops;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Form.Characteristics;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Movement;
using MudSharp.TimeAndDate.Time;
using MudSharp.Work.Crafts;
using MudSharp.Work.Crafts.Inputs;

#nullable enable

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	private sealed class StockOrder
	{
		public readonly Mock<ICurrency> Money = Currency();
		public readonly Mock<ICharacter> Manager = Character(1, "Owner");
		public readonly Mock<ICharacter> Worker = Character(2, "Apothecary");
		public readonly IRoom Floor = Room(10, "Counter").Object;
		public readonly IRoom Store = Room(11, "Back room").Object;
		public readonly IRoom Market = Room(12, "Supplier").Object;
		public readonly Mock<IMerchandise> Retail = Merchandise(601, "remedy");
		public readonly Mock<IMerchandise> Wholesale = Merchandise(602, "pills");
		public readonly Mock<IGameItem> Pill = Item(801, "remedy pill", prototypeId: 701);
		public readonly Mock<IPermanentShop> Buyer;
		public readonly Mock<IShop> Supplier;
		public readonly IManagerGoal Goal;
		public readonly EmploymentTaskContext Context;
		public readonly EmploymentTaskDispatcher Dispatcher = new();
		public readonly EmploymentCandidateProfile Profile;
		public int Shelf = 1;
		public int Reserve = 1;
		public bool Available = true;
		public bool Compatible = true;
		public bool RefusePayment;
		public decimal Quote = 3M;
		public decimal Checkout = 3M;
		public int Sold;
		public readonly List<IGameItem> WorkshopItems = new();

		public StockOrder(int quantity = 1, int? hands = null, int pickups = 0, TimeSpan cadence = default,
			bool inputs = false, ShopPurchaseWeight? weight = null, ManagerGoalPolicy? policy = null)
		{
			VirtualCashLedger.ClearInMemoryForTests();
			var stock = Enumerable.Range(0, quantity)
				.Select(i => i == 0 ? Pill : Item(801 + i, "remedy pill", prototypeId: 701))
				.ToList();
			foreach (var unit in stock) unit.SetupGet(x => x.Quantity).Returns(1);
			var authority = EmploymentAuthority.CreateManagerGoals | EmploymentAuthority.ManageStockRules |
			                EmploymentAuthority.AssignTasks | EmploymentAuthority.ManageCraftRules |
			                EmploymentAuthority.ApprovePurchases | EmploymentAuthority.ManageDeliveryRoutes;
			var fixture = PermanentShop(401, "Cottage", Money.Object, Manager.Object, authority,
				Store, [Floor], [], [Retail.Object], []);
			Buyer = fixture.Shop;
			Supplier = ShopHost(402, "Supplier", Money.Object, null).Shop;
			var gameworld = Gameworld(Money.Object, new Dictionary<long, ICharacter>
			{
				[1] = Manager.Object,
				[2] = Worker.Object
			}, [Floor, Store, Market], stock.ToDictionary(x => x.Object.Id, x => x.Object),
				shopsToAdd: [Buyer.Object, Supplier.Object]);
			Buyer.As<IHaveFuturemud>().SetupGet(x => x.Gameworld).Returns(gameworld.Object);
			Manager.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
			Worker.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
			Worker.SetupGet(x => x.Location).Returns(Market);
			foreach (var line in new[] { Retail, Wholesale })
			{
				line.SetupGet(x => x.Item).Returns(Pill.Object.Prototype);
				line.SetupGet(x => x.WillSell).Returns(true);
				line.SetupGet(x => x.MerchandiseType).Returns(MerchandiseType.Item);
			}

			Buyer.Setup(x => x.StocktakeMerchandise(Retail.Object)).Returns(() => (Shelf, Reserve));
			foreach (var unit in stock)
			{
				Retail.Setup(x => x.IsMerchandiseFor(unit.Object, true)).Returns(() => Compatible);
				Buyer.Setup(x => x.AddToStock(Worker.Object, unit.Object, Retail.Object)).Callback(() => Shelf++);
			}

			if (hands.HasValue)
			{
				var body = new Mock<IBody>();
				var held = new List<IGameItem>();
				body.SetupGet(x => x.FunctioningFreeHands)
					.Returns(() => Enumerable.Range(0, hands.Value - held.Count).Select(_ => Mock.Of<IGrab>()));
				body.SetupGet(x => x.HeldOrWieldedItems).Returns(() => held);
				body.Setup(x => x.GetWithoutMerge(It.IsAny<IGameItem>(), true, true))
					.Returns((IGameItem item, bool _, bool _) =>
					{
						if (held.Count >= pickups) return null;
						held.Add(item);
						return item;
					});
				Worker.SetupGet(x => x.Body).Returns(body.Object);
			}

			Supplier.SetupGet(x => x.IsTrading).Returns(true);
			Supplier.SetupGet(x => x.CurrentLocations).Returns([Market]);
			Supplier.SetupGet(x => x.Merchandises).Returns([Wholesale.Object]);
			Supplier.Setup(x => x.StockedItems(Wholesale.Object)).Returns(() => Available ? stock.Select(x => x.Object).ToList() : []);
			Supplier.Setup(x => x.PriceForMerchandise(It.IsAny<ICharacter?>(), Wholesale.Object, quantity))
				.Returns((ICharacter? buyer, IMerchandise _, int _) => buyer is null ? Quote : Checkout);
			Supplier.Setup(x => x.CanBuyExact(Worker.Object, Wholesale.Object, quantity, It.IsAny<IPaymentMethod>(),
					It.IsAny<IEnumerable<IGameItem>>()))
				.Returns((true, string.Empty));
			Supplier.Setup(x => x.BuyExact(Worker.Object, Wholesale.Object, quantity, It.IsAny<IPaymentMethod>(),
					It.IsAny<IEnumerable<IGameItem>>()))
				.Returns((ICharacter _, IMerchandise _, int _, IPaymentMethod payment, IEnumerable<IGameItem> goods) =>
				{
					CollectionAssert.AreEquivalent(stock.Select(x => x.Object.Id).ToArray(), goods.Select(x => x.Id).ToArray());
					var method = (IShopCheckoutPayment)payment;
					Assert.IsTrue(method.PreservePurchasedItemIdentity);
					if (!method.TryTakePayment(RefusePayment ? Checkout + 1M : Checkout))
					{
						return Array.Empty<IGameItem>();
					}

					Assert.IsFalse(method.TryTakePayment(Checkout));
					Sold++;
					Available = false;
					if (hands.HasValue) Shop.DeliverPurchasedItems(Worker.Object, goods, payment);
					return goods.ToList();
				});
			fixture.State.Hire(Worker.Object, Offer(Money.Object, EmploymentRole.Employee,
				authority & ~(EmploymentAuthority.CreateManagerGoals | EmploymentAuthority.AssignTasks)), null);
			Profile = UnifiedEmploymentDispatchTests.Profile(Worker.Object, 1.0M, PaymentMethodKind.Cash,
				Caps(EmploymentAICapability.CanPurchaseCommodities, EmploymentAICapability.CanDeliverItems));
			VirtualCashLedger.Credit(Buyer.Object, Money.Object, 3M, null, null, "Opening", "Working capital");
			if (inputs)
			{
				Retail.SetupGet(x => x.WillSell).Returns(false);
				Retail.SetupGet(x => x.WillBuy).Returns(true);
				Mock.Get(Store).SetupGet(x => x.GameItems).Returns(() => WorkshopItems);
				Buyer.Setup(x => x.AddToStock(Worker.Object, It.IsAny<IGameItem>(), Retail.Object))
					.Callback((ICharacter _, IGameItem item, IMerchandise _) => WorkshopItems.Add(item));
				AddWorkshopGoods(2);
			}

			var rule = new ShopStockPurchaseCondition(601, 701, 402, Money.Object.Id, weight is null ? 2 + quantity : 0,
				3M, inputs ? Store.Id : null, weight);
			Goal = Buyer.Object.ManagerGoalBoard.CreateGoal(new ManagerGoalDefinition(
				ManagerGoalType.MaintainPurchasedMerchandiseStock, rule.RequiredAuthority,
				new ManagerGoalConfiguration("Stock remedies", null, [rule]), 1, cadence, policy), Manager.Object);
			Context = new EmploymentTaskContext(Buyer.Object);
		}

		public Mock<IGameItem> AddWorkshopGoods(int units)
		{
			var parcel = Item(901 + WorkshopItems.Count, "moonleaf parcel", prototypeId: 701);
			parcel.SetupGet(x => x.Quantity).Returns(units);
			Retail.Setup(x => x.IsMerchandiseFor(parcel.Object, true)).Returns(true);
			WorkshopItems.Add(parcel.Object);
			return parcel;
		}

		public IReadOnlyCollection<IEmploymentActiveTask> Evaluate() =>
			Buyer.Object.ManagerGoalBoard.EvaluateGoals(Context, DateTimeOffset.UtcNow);

		public IEmploymentActiveTask Order()
		{
			var task = Evaluate().Single();
			Assert.IsEmpty(Evaluate(), "A live order already covers this shortage.");
			Assert.IsTrue(Dispatcher.TryAssignTask(task, [Profile], Context, out var reason), reason);
			for (var i = 0; i < 2; i++)
			{
				var result = Dispatcher.AdvanceTask(task, Context);
				Assert.IsTrue(result.Success, result.Message);
			}

			return task;
		}

		public void AssertNoSale()
		{
			Assert.AreEqual(0, Sold);
			Assert.AreEqual(3M, VirtualCashLedger.Balance(Buyer.Object, Money.Object));
			Assert.AreEqual(0M, VirtualCashLedger.Balance(Supplier.Object, Money.Object));
			Buyer.Verify(x => x.AddToStock(It.IsAny<ICharacter>(), It.IsAny<IGameItem>(), It.IsAny<IMerchandise>()),
				Times.Never);
		}
	}

	[TestMethod]
	[DataRow("collect")]
	[DataRow("buy")]
	[DataRow("craft")]
	public void ShopStockWorker_WaitsForTheNextStepAtTheDestinationBeforeReturningToTheCounter(string activity)
	{
		var shop = new StockOrder();
		var employee = shop.Worker.Object;
		IEmploymentActionStep step = activity switch
		{
			"collect" => new GetItemsByIdActionStep(1, [], [shop.Store], [shop.Pill.Object.Id]),
			"buy" => new PurchaseActionStep(1, EmploymentItemSelector.ForPrototype(701), "402", shop.Money.Object,
				new MoneyAmount(shop.Money.Object, 3M)),
			_ => new CraftTriggerActionStep("salve")
		};
		var task = shop.Buyer.Object.TaskBoard.CreateActiveTask(activity, new EmploymentActionPlan([step]),
			shop.Manager.Object);
		((EmploymentActiveTask)task).Assign(employee);
		shop.Worker.SetupGet(x => x.Location).Returns(activity == "buy" ? shop.Market : shop.Store);
		var ai = EmploymentWorkerAiFor(EmploymentHostType.Shop, EmploymentAICapability.CanDeliverItems,
			EmploymentAICapability.CanCraft,
			EmploymentAICapability.CanPurchaseCommodities);
		Assert.IsNull(ai.ResolvePathTarget(employee), "An arrival event must not send the worker away before the next tick.");
		((EmploymentActiveTask)task).MarkStep(0, EmploymentActionStepStatus.Completed);
		Assert.AreSame(shop.Floor, ai.ResolvePathTarget(employee));
	}

	[TestMethod]
	public void ShopStockOrder_SourceRestrictionsApplyToOrdinaryPickupOnly()
	{
		var room = Room(42, "Locked stockroom");
		var item = Item(51, "chisel");
		var buyer = Character(6, "Buyer");
		item.SetupGet(x => x.Location).Returns(room.Object);
		room.Setup(x => x.CanGet(item.Object, buyer.Object)).Returns(false);
		Assert.IsTrue(MudSharp.Body.Implementations.Body.SourceAllowsPickup(buyer.Object, item.Object, true));
		room.Verify(x => x.CanGet(item.Object, buyer.Object), Times.Never);
		Assert.IsFalse(MudSharp.Body.Implementations.Body.SourceAllowsPickup(buyer.Object, item.Object, false));
		room.Verify(x => x.CanGet(item.Object, buyer.Object), Times.Once);
		room.SetupGet(x => x.RouteDefinition).Returns(Mock.Of<IRouteRoomDefinition>());
		room.Setup(x => x.CanGet(item.Object, buyer.Object)).Returns(true);
		buyer.Setup(x => x.GetProximity(item.Object)).Returns(Proximity.Distant);
		Assert.IsFalse(MudSharp.Body.Implementations.Body.SourceAllowsPickup(buyer.Object, item.Object, false));
		Assert.IsTrue(MudSharp.Body.Implementations.Body.SourceAllowsPickup(buyer.Object, item.Object, true));
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void ShopStockOrder_OnlyTheOriginalHolderOrContainerMayReleaseAPurchase(bool inContainer)
	{
		var stock = Item(301, "hatchet");
		var box = Item(311, "toolbox");
		var holder = new Mock<IBody>();
		stock.SetupGet(x => x.InInventoryOf).Returns(holder.Object);
		if (inContainer)
		{
			stock.SetupGet(x => x.ContainedIn).Returns(box.Object);
			box.Setup(x => x.Take(stock.Object)).Callback(() =>
			{
				stock.SetupGet(x => x.ContainedIn).Returns((IGameItem)null!);
				stock.SetupGet(x => x.InInventoryOf).Returns((IBody)null!);
			});
		}
		else
		{
			holder.Setup(x => x.Take(stock.Object)).Callback(() =>
				stock.SetupGet(x => x.InInventoryOf).Returns((IBody)null!));
		}

		Assert.AreSame(stock.Object, new Shop.PurchaseLine(stock.Object).Release());
		box.Verify(x => x.Take(stock.Object), inContainer ? Times.Once() : Times.Never());
		holder.Verify(x => x.Take(stock.Object), inContainer ? Times.Never() : Times.Once());
	}

	[TestMethod]
	[DataRow("payment")]
	[DataRow("move")]
	[DataRow("destroy")]
	[DataRow("owner")]
	[DataRow("container")]
	public void ShopStockOrder_InterruptedHandoverNeverSeizesOrReinsertsDivertedStock(string change)
	{
		var source = Room(42, "Stockroom");
		var destination = Room(43, "New location");
		var item = Item(51, "iron chisel");
		item.SetupGet(x => x.Location).Returns(source.Object);
		item.Setup(x => x.Get(null!)).Returns(() =>
		{
			item.SetupGet(x => x.Location).Returns((IRoom)null!);
			switch (change)
			{
				case "move": item.SetupGet(x => x.Location).Returns(destination.Object); break;
				case "destroy": item.SetupGet(x => x.Destroyed).Returns(true); break;
				case "owner": item.SetupGet(x => x.OwnershipReference).Returns(new ItemOwnershipReference("Character", 2)); break;
				case "container": item.SetupGet(x => x.ContainedIn).Returns(Item(72, "basket").Object); break;
			}

			return item.Object;
		});
		var line = new Shop.PurchaseLine(item.Object);
		if (change == "payment") item.SetupGet(x => x.Location).Returns(destination.Object);
		Assert.IsNull(line.Release());
		item.Verify(x => x.Get(null!), change == "payment" ? Times.Never() : Times.Once());
		item.Verify(x => x.SetOwner(It.IsAny<IFrameworkItem>()), Times.Never);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void ShopStockOrder_OnlyAStillDetachedSplitMayBeHandedOver(bool weighed)
	{
		var source = Item(51, "stock");
		var split = Item(53, "split");
		source.Setup(x => x.Get(null!, 2)).Returns(split.Object);
		source.Setup(x => x.GetByWeight(null!, 25)).Returns(split.Object);
		var line = weighed ? new Shop.PurchaseLine(source.Object, weight: 25) :
			new Shop.PurchaseLine(source.Object, quantity: 2);
		Assert.AreSame(split.Object, line.Release());
		split.SetupGet(x => x.Location).Returns(Room(81, "New location").Object);
		Assert.IsNull(line.Release());
		split.Verify(x => x.Get(null!), Times.Never);
	}

	[TestMethod]
	public void ShopStockOrder_CounterReceiptDetachesTheExactItemFromItsStockroom()
	{
		var source = Room(42, "Stockroom");
		var item = Item(51, "iron chisel");
		IRoom? location = source.Object;
		item.SetupGet(x => x.Location).Returns(() => location!);
		item.Setup(x => x.Get(null!)).Returns(() =>
		{
			source.Object.Extract(item.Object);
			location = null;
			return item.Object;
		});

		Assert.AreSame(item.Object, new Shop.PurchaseLine(item.Object).Release());

		item.Verify(x => x.Get(null!), Times.Once);
		source.Verify(x => x.Extract(item.Object), Times.Once);
		Assert.IsNull(item.Object.Location);
	}

	[TestMethod]
	public void ShopStock_CappedBuyingFindsOnlyShopsWithUnfinishedTasksOnReload()
	{
		using var context = BuildContext();
		void AddTask(long hostId, EmploymentHostType type, EmploymentTaskStatus status)
		{
			var host = new MudSharp.Models.EmploymentHostState { HostType = type.ToString(), HostId = hostId };
			host.ActiveTasks.Add(new MudSharp.Models.EmploymentActiveTaskRecord
			{
				PublicId = Guid.NewGuid().ToString("D"), Status = (int)status
			});
			context.EmploymentHostStates.Add(host);
		}

		AddTask(10, EmploymentHostType.Shop, EmploymentTaskStatus.Pending);
		AddTask(11, EmploymentHostType.Shop, EmploymentTaskStatus.Assigned);
		AddTask(12, EmploymentHostType.Shop, EmploymentTaskStatus.InProgress);
		AddTask(13, EmploymentHostType.Shop, EmploymentTaskStatus.Blocked);
		AddTask(14, EmploymentHostType.Shop, EmploymentTaskStatus.Completed);
		AddTask(15, EmploymentHostType.Shop, EmploymentTaskStatus.Failed);
		AddTask(16, EmploymentHostType.Shop, EmploymentTaskStatus.Cancelled);
		AddTask(17, EmploymentHostType.Bank, EmploymentTaskStatus.Pending);
		context.SaveChanges();
		context.ChangeTracker.Clear();

		Assert.IsTrue(EmploymentPersistenceStore.ShopIdsWithUnfinishedTasks(context).SetEquals([10L, 11L, 12L, 13L]));
	}

	private static IFuturemud SetRetailRecipe(StockOrder order)
	{
		static ICraftProduct Product(long proto, int quantity) =>
			Mock.Of<ICountedItemCraftProduct>(p => p.Quantity == quantity && p.ProductProducedId == proto);
		var world = ((IHaveFuturemud)order.Buyer.Object).Gameworld;
		Mock.Get(world).SetupGet(x => x.Items).Returns(new All<IGameItem> { order.Pill.Object });
		var recipe = new Mock<ICraft>();
		recipe.SetupGet(x => x.Id).Returns(123);
		recipe.SetupGet(x => x.Status).Returns(RevisionStatus.Current);
		recipe.SetupGet(x => x.Name).Returns("Make tablets");
		recipe.SetupGet(x => x.Products).Returns([
			Product(701, 2),
			Product(702, 4)
		]);
		var recipes = new RevisableAll<ICraft> { recipe.Object };
		Mock.Get(world).SetupGet(x => x.Crafts).Returns(recipes);
		return world;
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void ShopStock_CappedPlayerBuyingReservesOnlyThePendingRetailCraftBatch(bool spoiled)
	{
		var order = new StockOrder();
		var shop = order.Buyer.Object;
		var line = order.Retail.Object;
		SetRetailRecipe(order);
		order.Retail.SetupGet(x => x.MaximumStockLevelsToBuy).Returns(3);
		order.Buyer.Setup(x => x.StockedItems(line)).Returns([order.AddWorkshopGoods(1).Object]);
		long? Remaining() => Shop.RemainingPurchaseCapacity(shop, line);
		Assert.AreEqual(2L, Remaining());
		var task = (EmploymentActiveTask)shop.TaskBoard.CreateActiveTask("Make tablets", new EmploymentActionPlan([
			new CraftTriggerActionStep("123"),
			new ShopStockTransferActionStep(shop, shop, line, order.Floor)
		]), order.Manager.Object);
		Assert.AreEqual(0L, Remaining());
		order.Retail.SetupGet(x => x.MaximumStockLevelsToBuy).Returns(0);
		Assert.IsNull(Remaining(), "An unlimited player offer remains unlimited.");
		order.Retail.SetupGet(x => x.MaximumStockLevelsToBuy).Returns(4);
		Assert.AreEqual(1L, Remaining(), "An unrelated by-product cannot occupy this line.");
		var receipt = JsonSerializer.Serialize(new
		{
			Version = "craft-v2", CraftId = 123, Revision = 0, CraftName = "Make tablets",
			OutputItemIds = new[] { order.Pill.Object.Id }, Release = new { RoomId = 11, WorkerId = 2, Failed = spoiled }
		});
		task.MarkStep(0, EmploymentActionStepStatus.Completed, new EmploymentActionStepOperationalState(CraftJobReference: receipt));
		Assert.AreEqual(spoiled ? 3L : 2L, Remaining(), "Only successful outputs in transit reserve space.");
		task.Cancel("The manager redirected the parcel.");
		Assert.AreEqual(3L, Remaining());
	}

	[TestMethod]
	[DataRow(ManagerGoalType.MaintainCraftMaterialSupply)]
	[DataRow(ManagerGoalType.MaintainCraftedMerchandiseStock)]
	public void ShopStock_CappedChainedOrdersCoverReplenishmentWhileTheWorkerIsOffline(ManagerGoalType type)
	{
		var order = new StockOrder { Reserve = 0 };
		var shop = order.Buyer.Object;
		var line = order.Retail.Object;
		var world = SetRetailRecipe(order);
		order.Retail.SetupGet(x => x.MaximumStockLevelsToBuy).Returns(5);
		order.Buyer.Setup(x => x.StockedItems(line)).Returns([order.AddWorkshopGoods(1).Object]);
		var task = (EmploymentActiveTask)shop.TaskBoard.CreateActiveTask("Stock two batches", new EmploymentActionPlan([
			new CraftTriggerActionStep("123"), new CraftTriggerActionStep("123"),
			new ShopStockTransferActionStep(shop, shop, line, order.Floor)
		]), order.Manager.Object);
		Assert.AreEqual(0L, Shop.RemainingPurchaseCapacity(shop, line));

		static EmploymentActionStepOperationalState Released(long output, int quantity, params long[] consumed)
		{
			var receipt = JsonSerializer.Serialize(new
			{
				Version = "craft-v2", CraftId = 123, Revision = 0, CraftName = "Make tablets",
				OutputItemIds = new[] { output },
				Release = new
				{
					RoomId = 11, WorkerId = 2, Failed = false, ConsumedItemIds = consumed,
					RetailQuantities = new Dictionary<long, int> { [output] = quantity }
				}
			});
			return new EmploymentActionStepOperationalState(CraftJobReference: receipt);
		}

		var id = order.Pill.Object.Id;
		order.Pill.SetupGet(x => x.Quantity).Returns(2);
		task.Assign(order.Worker.Object);
		task.MarkStep(0, EmploymentActionStepStatus.Completed, Released(id, 2));
		Assert.AreEqual(0L, Shop.RemainingPurchaseCapacity(shop, line));
		Mock.Get(world).SetupGet(x => x.Items).Returns(new All<IGameItem>());
		Assert.AreEqual(0L, Shop.RemainingPurchaseCapacity(shop, line), "Logging out does not free the first two units.");
		var low = new StockThresholdCondition("merch:601", 5, true);
		Assert.IsTrue(low.IsSatisfied(order.Context, default, out _), "A physical stock check counts only the counter.");
		var plan = new EmploymentActionPlan([new DeliverItemsActionStep(order.Store)]);
		var goal = shop.ManagerGoalBoard.CreateGoal(new ManagerGoalDefinition(type, plan.RequiredAuthority,
			new ManagerGoalConfiguration("Replace sold goods", plan, [low]), 1, TimeSpan.Zero), order.Manager.Object);
		var time = DateTimeOffset.UtcNow;
		Assert.IsEmpty(shop.ManagerGoalBoard.EvaluateGoal(goal, order.Context, time));
		StringAssert.Contains(goal.LastEvaluationResult, "4 in production");
		Assert.IsFalse((low with { BelowThreshold = false }).IsSatisfied(order.Context, time, out _),
			"The worker cannot pick up goods still in production.");

		var workshopItem = Item(9001, "tablets in progress").Object;
		var component = new Mock<IActiveCraftGameItemComponent>();
		component.SetupGet(x => x.Parent).Returns(workshopItem);
		component.SetupGet(x => x.Craft).Returns(world.Crafts.Get(123, 0)!);
		var consumed = new Dictionary<ICraftInput, (IPerceivable, ICraftInputData)>();
		component.SetupGet(x => x.ConsumedInputs).Returns(consumed);
		var effect = Mock.Of<IActiveCraftEffect>(x => x.Component == component.Object);
		order.Worker.Setup(x => x.EffectsOfType<IActiveCraftEffect>(null)).Returns([effect]);
		task.MarkStep(1, EmploymentActionStepStatus.InProgress, new EmploymentActionStepOperationalState(
			CraftJobReference: JsonSerializer.Serialize(new
			{
				Version = "craft-v2", CraftId = 123, Revision = 0, ActiveItemId = workshopItem.Id,
				TaskInputItemIds = new[] { id }
			})));
		Assert.AreEqual(0L, Shop.RemainingPurchaseCapacity(shop, line), "A reservation alone does not consume a batch.");
		var data = new Mock<ICraftInputDataWithItems>();
		data.SetupGet(x => x.ConsumedItems).Returns([order.Pill.Object]);
		consumed[Mock.Of<ICraftInput>()] = (order.Pill.Object, data.Object);
		Assert.AreEqual(2L, Shop.RemainingPurchaseCapacity(shop, line),
			"The active work item consumed the earlier batch. Only its own forecast remains.");

		task.MarkStep(1, EmploymentActionStepStatus.Completed, Released(id + 1, 1, id));
		Assert.AreEqual(3L, Shop.RemainingPurchaseCapacity(shop, line),
			"The first batch was consumed and only one finished unit is on its way.");
		Assert.HasCount(1, shop.ManagerGoalBoard.EvaluateGoal(goal, order.Context, time.AddMinutes(1)));
	}

	[TestMethod]
	public void ShopStockInputs_ShopCountsPlayerStackAndBuysOnlyRemainingUnitForTheWorkshop()
	{
		var shop = new StockOrder(inputs: true);
		shop.Retail.SetupGet(x => x.MaximumStockLevelsToBuy).Returns(4);
		shop.Buyer.Setup(x => x.StockedItems(shop.Retail.Object)).Returns(() => shop.WorkshopItems);
		long? Remaining() => Shop.RemainingPurchaseCapacity(shop.Buyer.Object, shop.Retail.Object);
		Assert.AreEqual(2L, Remaining(), "Stocked workshop units count only once.");
		var rule = shop.Goal.Configuration.Conditions!.OfType<ShopStockPurchaseCondition>().Single();
		Assert.AreEqual(rule, ShopStockPurchaseCondition.FromRecord(rule.Key, rule.Target, rule.Maximum));
		Assert.AreEqual(11L, rule.IngredientRoomId);
		var input = new StockThresholdCondition(ShopIngredientStock.InputKey(shop.Buyer.Object, shop.Retail.Object), 3, false);
		Assert.IsFalse(input.IsSatisfied(shop.Context, default, out var inputReason));
		Assert.AreEqual("Stockroom quantity for remedy is 2. This condition requires at least 3.", inputReason);
		var shelf = new StockThresholdCondition("merch:601", 2, true);
		Assert.IsFalse(shelf.IsSatisfied(shop.Context, default, out var shelfReason));
		Assert.AreEqual("Stock for remedy is 2. This condition requires fewer than 2.", shelfReason);
		var task = shop.Order();
		Assert.AreEqual(1, ((PurchaseActionStep)task.ActionPlan.Steps[2]).Quantity);
		Assert.AreSame(shop.Store, ((ShopStockTransferActionStep)task.ActionPlan.Steps[3]).Destination);
		Assert.AreEqual((1, 3, false), ShopIngredientStock.Orders(shop.Buyer.Object, shop.Retail.Object).Single());
		Assert.AreEqual(0L, Remaining(), "Do not invalidate an approved shortfall while the worker travels.");
		var paid = shop.Dispatcher.AdvanceTask(task, shop.Context);
		Assert.IsTrue(paid.Success, paid.Message);
		Assert.AreEqual((1, 3, true), ShopIngredientStock.Orders(shop.Buyer.Object, shop.Retail.Object).Single());
		Assert.AreEqual(1L, Remaining(), "Reserve space for the paid unit before accepting more from players.");
		Assert.IsFalse(input.IsSatisfied(shop.Context, default, out _), "The ingredient is still travelling.");
		shop.Worker.SetupGet(x => x.Location).Returns(shop.Store);
		var resumed = new EmploymentTaskContext(shop.Buyer.Object);
		var delivery = AdvanceTaskOrAssignmentFailure(shop.Dispatcher, task, resumed, shop.Profile);
		Assert.IsTrue(delivery.Success, delivery.Message);
		Assert.AreEqual(EmploymentTaskStatus.Completed, task.Status);
		Assert.IsTrue(input.IsSatisfied(resumed, default, out var reason), reason);
		Assert.IsEmpty(ShopIngredientStock.Orders(shop.Buyer.Object, shop.Retail.Object));
		Assert.AreEqual(1L, Remaining(), "Delivery must retire the pending quantity.");
		Assert.AreSame(shop.Pill.Object, shop.WorkshopItems.Single(x => x.Id == shop.Pill.Object.Id));
		Assert.IsEmpty(shop.Evaluate());
		Assert.AreEqual("No task created. Stockroom quantity for remedy is 3. The target is 3.", shop.Goal.LastEvaluationResult);
		Assert.AreEqual(1, shop.Sold);
		Assert.AreEqual(0M, VirtualCashLedger.Balance(shop.Buyer.Object, shop.Money.Object));
		Assert.AreEqual(3M, VirtualCashLedger.Balance(shop.Supplier.Object, shop.Money.Object));
	}

	[TestMethod]
	public void ShopStockInputs_CancelledContextDoesNotHideAnotherEmployersCraftMaterials()
	{
		var shop = new StockOrder(inputs: true);
		var worker = shop.Worker.Object;
		var buyer = shop.Buyer.Object;
		var earlier = PermanentShop(408, "Earlier employer", shop.Money.Object, shop.Manager.Object,
			EmploymentAuthority.AssignTasks | EmploymentAuthority.CancelTasks | EmploymentAuthority.ManageCraftRules,
			shop.Store, [shop.Floor], [], [], []).Shop.Object;

		EmploymentWorkerTaskContextEffect AssignCraft(IPermanentShop employer, out EmploymentActiveTask task)
		{
			task = (EmploymentActiveTask)employer.TaskBoard.CreateActiveTask("Use a parcel",
				new EmploymentActionPlan([new CraftTriggerActionStep("4")]), shop.Manager.Object);
			task.Assign(worker);
			var context = new EmploymentTaskContext(employer);
			context.HydrateTaskState(task, 0);
			return new EmploymentWorkerTaskContextEffect(worker, employer, task, context);
		}

		var old = AssignCraft(earlier, out var cancelled);
		Assert.IsTrue(earlier.TaskBoard.CancelActiveTask(cancelled, shop.Manager.Object, "End shift"));
		shop.Worker.Verify(x => x.RemoveAllEffects<EmploymentWorkerTaskContextEffect>(
			It.Is<Predicate<EmploymentWorkerTaskContextEffect>>(predicate => predicate(old)), true), Times.Once);
		var current = AssignCraft(buyer, out _);
		// Even if a stale context is still visible, only the current assignment may select supplies.
		shop.Worker.Setup(x => x.EffectsOfType<EmploymentWorkerTaskContextEffect>()).Returns([old, current]);
		shop.Worker.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
		shop.Worker.SetupGet(x => x.Location).Returns(shop.Store);
		var input = shop.AddWorkshopGoods(1);
		input.SetupGet(x => x.Location).Returns(shop.Store);
		input.SetupGet(x => x.HasOwner).Returns(true);
		input.Setup(x => x.IsOwnedBy(buyer)).Returns(true);
		input.Setup(x => x.EffectsOfType<ItemOnDisplayInShop>()).Returns([new ItemOnDisplayInShop(input.Object, buyer, shop.Retail.Object)]);
		var personal = shop.AddWorkshopGoods(1);
		personal.SetupGet(x => x.HasOwner).Returns(true);
		shop.Worker.SetupGet(x => x.DeepContextualItems).Returns([personal.Object, input.Object]);
		Assert.AreSame(input.Object, ShopIngredientStock.CraftCandidates(worker).Single());
	}

	private sealed class ParcelInput(ICraft craft, IFuturemud world) : SimpleItemInput(
		new MudSharp.Models.CraftInput
		{
			Id = 501,
			Definition = "<Definition><TargetItemId>701</TargetItemId><Quantity>1</Quantity></Definition>"
		}, craft, world)
	{
	}

	[TestMethod]
	[DataRow("blocked")]
	[DataRow("cancelled")]
	[DataRow("reassigned")]
	public void ShopStockInputs_ResumedCraftKeepsItsOwnMaterialPolicyWhenWorkChanges(string change)
	{
		var shop = new StockOrder(inputs: true);
		var (original, _, craft, _, _) = StationCraftFixture("station", 2);
		var component = original.Object.EffectsOfType<IActiveCraftEffect>().Single().Component;
		var workItem = Mock.Get(component.Parent);
		var world = Mock.Get(original.Object.Gameworld);
		var worker = shop.Worker.Object;
		var running = new Mock<IActiveCraftEffect>();
		running.SetupGet(x => x.Component).Returns(component);
		running.SetupProperty(x => x.ItemInputFilter);
		var active = new List<IActiveCraftEffect>();
		workItem.SetupGet(x => x.Location).Returns(shop.Store);
		workItem.Setup(x => x.GetItemType<IActiveCraftGameItemComponent>()).Returns(component);
		world.Setup(x => x.TryGetItem(9001, true)).Returns(component.Parent);
		shop.Worker.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
		shop.Worker.SetupGet(x => x.Gameworld).Returns(world.Object);
		shop.Worker.SetupGet(x => x.Location).Returns(shop.Store);
		shop.Worker.Setup(x => x.EffectsOfType<IActiveCraftEffect>()).Returns(() => active);
		craft.Setup(x => x.AppearInCraftsList(worker)).Returns(true);
		craft.Setup(x => x.CanResumeCraft(worker, component)).Returns((true, string.Empty));
		craft.Setup(x => x.ResumeCraft(worker, component)).Callback(() => active.Add(running.Object));
		craft.Setup(x => x.CreateResourceReservation(worker, component, 2, It.IsAny<int>()))
			.Returns((true, string.Empty, new CraftResourceReservation(42, 3, "test craft", 2, 2, [], [])));

		// Resume from the stored native work item, without a cached worker context.
		var task = new EmploymentActiveTask(shop.Buyer.Object, "Make salve",
			new EmploymentActionPlan([new CraftTriggerActionStep("test craft")]), Guid.NewGuid());
		task.Assign(worker);
		task.MarkStep(0, EmploymentActionStepStatus.InProgress, new EmploymentActionStepOperationalState(
			CraftJobReference: JsonSerializer.Serialize(new
			{
				Version = "craft-v2", CraftId = 42L, Revision = 3, CraftName = "test craft", ActiveItemId = 9001L
			})));
		var restored = new EmploymentTaskContext(shop.Buyer.Object, true);
		restored.HydrateTaskState(task, 0);
		Assert.IsTrue(restored.TryStartCraft(worker, "test craft", out var reason, out var state), reason);
		task.MarkStep(0, EmploymentActionStepStatus.InProgress, state);
		craft.Verify(x => x.ResumeCraft(worker, component), Times.Once);
		Assert.IsNotNull(running.Object.ItemInputFilter);

		var personal = shop.AddWorkshopGoods(1);
		personal.SetupGet(x => x.HasOwner).Returns(true);
		var store = shop.AddWorkshopGoods(1);
		store.SetupGet(x => x.Location).Returns(shop.Store);
		store.SetupGet(x => x.HasOwner).Returns(true);
		store.Setup(x => x.IsOwnedBy(shop.Buyer.Object)).Returns(true);
		store.Setup(x => x.EffectsOfType<ItemOnDisplayInShop>())
			.Returns([new ItemOnDisplayInShop(store.Object, shop.Buyer.Object, shop.Retail.Object)]);
		var candidates = new List<IGameItem> { store.Object };
		shop.Worker.SetupGet(x => x.DeepContextualItems).Returns(() => candidates);
		var parcel = new ParcelInput(craft.Object, world.Object);
		Assert.AreEqual(1, parcel.ScoutInput(worker).Count());

		switch (change)
		{
			case "blocked": task.Block("Station moved"); break;
			case "cancelled": task.Cancel("No longer wanted"); break;
			case "reassigned": task.Assign(shop.Manager.Object); break;
			default: Assert.Fail(change); break;
		}

		candidates[0] = personal.Object;
		Assert.IsEmpty(parcel.ScoutInput(worker), "A later phase must never take the customer's replacement parcel.");
		personal.Verify(x => x.Quit(), Times.Never);
		candidates[0] = store.Object;
		Assert.AreEqual(change == "blocked" ? 1 : 0, parcel.ScoutInput(worker).Count());
	}

	[TestMethod]
	public void ShopStockInputs_OnlyEligibleStockroomGoodsSatisfyBothManagersAndCrafters()
	{
		var shop = new StockOrder(inputs: true);
		var worker = shop.Worker.Object;
		var buyer = shop.Buyer.Object;
		var rule = shop.Goal.Configuration.Conditions!.OfType<ShopStockPurchaseCondition>().Single();
		var incoming = shop.AddWorkshopGoods(1);
		incoming.SetupGet(x => x.HasOwner).Returns(true);
		Assert.IsTrue(rule.IsSatisfied(shop.Context, default, out _), "Customer property must not fill the shortage.");
		Assert.IsFalse(ShopIngredientStock.CanCraftWith(worker, buyer, incoming.Object));
		incoming.Setup(x => x.IsOwnedBy(buyer)).Returns(true);
		incoming.SetupGet(x => x.Location).Returns(shop.Store);
		var stock = new MudSharp.Effects.Concrete.ItemOnDisplayInShop(incoming.Object, buyer, shop.Retail.Object);
		incoming.Setup(x => x.EffectsOfType<MudSharp.Effects.Concrete.ItemOnDisplayInShop>()).Returns([stock]);
		Assert.IsEmpty(shop.Evaluate(), "The player has filled the order at the counter.");
		Assert.IsFalse(ShopIngredientStock.CanCraftWith(worker, buyer, incoming.Object), "Still at the supplier.");
		shop.Worker.SetupGet(x => x.Location).Returns(shop.Store);
		Assert.IsTrue(ShopIngredientStock.CanCraftWith(worker, buyer, incoming.Object));
		Assert.IsFalse(ShopIngredientStock.CanCraftWith(Character(3, "Customer").Object, null, incoming.Object));
		shop.Retail.SetupGet(x => x.WillSell).Returns(true);
		Assert.IsFalse(ShopIngredientStock.CanCraftWith(worker, buyer, incoming.Object));
		Assert.IsFalse(rule.IsSatisfied(shop.Context, default, out var reason));
		Assert.AreEqual(ShopStockPurchaseCondition.InvalidConfiguration, reason);
		shop.AssertNoSale();
	}

	[TestMethod]
	[DataRow("customer")]
	[DataRow("supplier")]
	[DataRow("room")]
	[DataRow("sale")]
	public void ShopStockInputs_CheckoutRefusesStaleApprovalsBeforeSpending(string change)
	{
		var shop = new StockOrder(inputs: true);
		var task = shop.Order();
		switch (change)
		{
			case "customer": shop.AddWorkshopGoods(1); break;
			case "supplier": shop.Wholesale.SetupGet(x => x.WillSell).Returns(false); break;
			case "room": shop.Buyer.SetupGet(x => x.StockroomRoom).Returns(shop.Floor); break;
			case "sale": shop.Retail.SetupGet(x => x.WillSell).Returns(true); break;
		}

		Assert.IsFalse(shop.Dispatcher.AdvanceTask(task, shop.Context).Success);
		shop.AssertNoSale();
	}

	[TestMethod]
	public void ShopStockInputs_ChangingTheProfileAfterPaymentKeepsGoodsInCustodyForReview()
	{
		var shop = new StockOrder(inputs: true);
		var task = shop.Order();
		Assert.IsTrue(shop.Dispatcher.AdvanceTask(task, shop.Context).Success);
		shop.Worker.SetupGet(x => x.Location).Returns(shop.Store);
		shop.Retail.SetupGet(x => x.WillSell).Returns(true);
		var delivery = shop.Dispatcher.AdvanceTask(task, shop.Context);
		Assert.IsFalse(delivery.Success);
		StringAssert.Contains(delivery.Message, "paid order");
		Assert.AreEqual(1, shop.Sold);
		Assert.AreEqual(1, shop.WorkshopItems.Count);
		Assert.IsEmpty(shop.Evaluate());
	}

	[TestMethod]
	public void ShopStockOrder_PaidLotFallsBelowPromisedLifeInTransit_BlocksDeliveryAndDuplicateAuthority()
	{
		var shop = new StockOrder();
		var rule = new FreshnessRequirement(false, TimeSpan.FromHours(24));
		shop.Retail.SetupGet(x => x.FreshnessPolicy).Returns(new MerchandiseFreshnessPolicy(Receipt: rule));
		var remaining = TimeSpan.FromHours(23);
		var food = new Mock<IPerishable>();
		food.Setup(x => x.AssessFreshness(It.IsAny<DateTime>()))
			.Returns(() => new FreshnessAssessment(FoodFreshness.Fresh, remaining, remaining, 1));
		shop.Pill.Setup(x => x.GetItemType<IPerishable>()).Returns(food.Object);
		shop.Pill.SetupGet(x => x.Condition).Returns(1);
		shop.Pill.SetupGet(x => x.DamageCondition).Returns(1);
		var existing = Item(990, "old stock", prototypeId: 701);
		existing.SetupGet(x => x.Quantity).Returns(2);
		existing.SetupGet(x => x.Condition).Returns(1);
		existing.SetupGet(x => x.DamageCondition).Returns(1);
		existing.Setup(x => x.GetItemType<IPerishable>()).Returns(food.Object);
		shop.Buyer.Setup(x => x.StockedItems(shop.Retail.Object)).Returns([existing.Object]);
		Assert.IsEmpty(shop.Evaluate(), "A short-dated offer cannot commit working capital.");
		shop.AssertNoSale();
		remaining = TimeSpan.FromHours(25);
		var task = shop.Order();
		Assert.AreEqual(rule, task.Provenance.PurchaseFreshness);
		var bought = shop.Dispatcher.AdvanceTask(task, shop.Context);
		Assert.IsTrue(bought.Success, bought.Message);
		shop.Retail.SetupGet(x => x.FreshnessPolicy).Returns((MerchandiseFreshnessPolicy)null!);
		shop.Worker.SetupGet(x => x.Location).Returns(shop.Floor);
		remaining = TimeSpan.FromHours(23);
		var resumed = new EmploymentTaskContext(shop.Buyer.Object);
		var delivery = AdvanceTaskOrAssignmentFailure(shop.Dispatcher, task, resumed, shop.Profile);
		Assert.IsFalse(delivery.Success);
		StringAssert.Contains(delivery.Message, "shelf life");
		Assert.AreEqual(EmploymentTaskStatus.Blocked, task.Status);
		Assert.AreEqual(1, shop.Sold);
		Assert.AreEqual(3M, VirtualCashLedger.Balance(shop.Supplier.Object, shop.Money.Object));
		Assert.AreEqual(1, shop.Shelf);
		VirtualCashLedger.Credit(shop.Buyer.Object, shop.Money.Object, 3M, null, null, "Test", "New funds");
		shop.Available = true;
		Assert.IsEmpty(shop.Evaluate(), "The paid, blocked order must still cover its original requirement.");
	}

	[TestMethod]
	public void ShopStockOrder_FillsOnlyTheGapAndRestoresPurchasedCustodyBeforeStocking()
	{
		var shop = new StockOrder();
		var task = shop.Order();
		Assert.AreEqual(1, ((PurchaseActionStep)task.ActionPlan.Steps[2]).Quantity);
		Assert.AreEqual(shop.Goal.Id, task.SourceGoalId);
		Assert.IsInstanceOfType<ShopStockTransferActionStep>(task.ActionPlan.Steps[3]);
		var bought = shop.Dispatcher.AdvanceTask(task, shop.Context);
		Assert.IsTrue(bought.Success, bought.Message);
		Assert.AreEqual(1, shop.Sold);
		Assert.AreEqual(0M, VirtualCashLedger.Balance(shop.Buyer.Object, shop.Money.Object));
		Assert.AreEqual(3M, VirtualCashLedger.Balance(shop.Supplier.Object, shop.Money.Object));
		shop.Worker.SetupGet(x => x.Location).Returns(shop.Floor);
		var resumed = new EmploymentTaskContext(shop.Buyer.Object);
		var stocked = AdvanceTaskOrAssignmentFailure(shop.Dispatcher, task, resumed, shop.Profile);
		Assert.IsTrue(stocked.Success, stocked.Message);
		Assert.AreEqual(EmploymentTaskStatus.Completed, task.Status);
		Assert.AreEqual(2, shop.Shelf);
		shop.Buyer.Verify(x => x.AddToStock(shop.Worker.Object, shop.Pill.Object, shop.Retail.Object), Times.Once);
		Assert.IsEmpty(shop.Evaluate());
		Assert.AreEqual(ManagerGoalStatus.Satisfied, shop.Goal.Status);
		Assert.AreEqual("No task created. Stock for remedy is 3. The target is 3.", shop.Goal.LastEvaluationResult);
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(2)]
	public void ShopStockOrder_RefusesMoreSeparateItemsThanTheWorkerCanCarryBeforeSpending(int hands)
	{
		var shop = new StockOrder(3, hands);
		var task = shop.Order();
		var result = shop.Dispatcher.AdvanceTask(task, new EmploymentTaskContext(shop.Buyer.Object, true));
		Assert.IsFalse(result.Success, result.Message);
		StringAssert.Contains(result.Message, "hands");
		shop.AssertNoSale();
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(1)]
	public void ShopStockOrder_IncompleteHandoffKeepsPaidOrderWithWorkerAndBlocksPartialStocking(int pickups)
	{
		var shop = new StockOrder(2, hands: 2, pickups);
		var task = shop.Order();
		var result = shop.Dispatcher.AdvanceTask(task, new EmploymentTaskContext(shop.Buyer.Object, true));
		Assert.IsTrue(result.Success, result.Message);
		Assert.AreEqual(1, shop.Sold);
		Assert.AreEqual(EmploymentActionStepStatus.Completed, task.StepStates[2]);
		Assert.AreSame(shop.Worker.Object, task.AssignedEmployee);
		shop.Worker.SetupGet(x => x.Location).Returns(shop.Floor);
		var resumed = new EmploymentTaskContext(shop.Buyer.Object, true);
		var transfer = shop.Dispatcher.AdvanceTask(task, resumed);
		Assert.IsFalse(transfer.Success, transfer.Message);
		Assert.AreEqual(EmploymentTaskStatus.Blocked, task.Status);
		StringAssert.Contains(transfer.Message, "custody");
		Assert.IsFalse(shop.Buyer.Object.TaskBoard.RetryActiveTask(task, shop.Manager.Object, "Inspect missing parcel"));
		Assert.AreSame(shop.Worker.Object, task.AssignedEmployee);
		Assert.AreEqual(EmploymentTaskStatus.Blocked, task.Status);
		Assert.AreEqual(1, shop.Shelf);
		Assert.AreEqual(0M, VirtualCashLedger.Balance(shop.Buyer.Object, shop.Money.Object));
		Assert.AreEqual(3M, VirtualCashLedger.Balance(shop.Supplier.Object, shop.Money.Object));
		Assert.IsEmpty(shop.Evaluate());
	}

	[TestMethod]
	[DataRow(1300)]
	[DataRow(2001)]
	public void ShopStockOrder_ManagerRechecksThePriceOnCadenceOnEitherSideOfTheCalendarEpoch(int year)
	{
		var zone = ManagerZone($"1/january/{year}");
		var clock = zone.FinancialPeriodReferenceClock;
		var shop = new StockOrder(cadence: TimeSpan.FromMinutes(2)) { Quote = 4M };
		shop.Buyer.SetupGet(x => x.EconomicZone).Returns(zone);
		var (world, schedules) = OperationsWorld(shop.Buyer.Object);
		var dispatcher = new EmploymentOperationsDispatcher(world.Object, new OperationsClock());

		void RequestWork(int minute)
		{
			clock.SetTime(MudTime.CreatePrimaryTime(0, minute, 9, clock.PrimaryTimezone, clock));
			dispatcher.RequestWork(shop.Buyer.Object, EmploymentClock.CurrentInstant(shop.Buyer.Object), () => true);
			Assert.IsEmpty(schedules);
		}

		RequestWork(0);
		StringAssert.Contains(shop.Goal.LastEvaluationResult, "above the maximum");
		Assert.IsEmpty(shop.Buyer.Object.TaskBoard.ActiveTasks);
		shop.Quote = 3M;
		RequestWork(1);
		Assert.IsEmpty(shop.Buyer.Object.TaskBoard.ActiveTasks, "Only half of the goal interval has elapsed.");
		RequestWork(2);
		var order = shop.Buyer.Object.TaskBoard.ActiveTasks.Single();
		Assert.AreEqual(shop.Goal.Id, order.SourceGoalId);
		RequestWork(4);
		Assert.AreSame(order, shop.Buyer.Object.TaskBoard.ActiveTasks.Single());
		shop.AssertNoSale();
	}

	[TestMethod]
	public void ShopStockOrder_WaitsForWorkingCapitalBeforeSendingTheWorker()
	{
		var shop = new StockOrder();
		Assert.IsTrue(VirtualCashLedger.Debit(shop.Buyer.Object, shop.Money.Object, 1M, null, null,
			"Supplies", "Earlier order", null, null, out var error), error);

		Assert.IsEmpty(shop.Evaluate(), "A worker should not be sent to the supplier with an unfunded order.");
		Assert.AreEqual(ManagerGoalStatus.Active, shop.Goal.Status);
		StringAssert.Contains(shop.Goal.LastEvaluationResult, "available");
		Assert.IsEmpty(shop.Buyer.Object.TaskBoard.ActiveTasks);
		Assert.AreEqual(0, shop.Sold);
		Assert.AreEqual(2M, VirtualCashLedger.Balance(shop.Buyer.Object, shop.Money.Object));
		Assert.AreEqual(0M, VirtualCashLedger.Balance(shop.Supplier.Object, shop.Money.Object));

		VirtualCashLedger.Credit(shop.Buyer.Object, shop.Money.Object, 1M, null, null, "Funding", "Top up");
		var order = shop.Order();
		Assert.IsTrue(shop.Dispatcher.AdvanceTask(order, shop.Context).Success);
		Assert.AreEqual(1, shop.Sold);
		Assert.AreEqual(0M, VirtualCashLedger.Balance(shop.Buyer.Object, shop.Money.Object));
		Assert.AreEqual(3M, VirtualCashLedger.Balance(shop.Supplier.Object, shop.Money.Object));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(3)]
	public void ShopStockOrder_LostFundingAtHandoffReportsTheShortfallAndRemainsClaimable(int spent)
	{
		var shop = new StockOrder();
		var task = shop.Evaluate().Single();
		Assert.IsTrue(shop.Dispatcher.TryAssignTask(task, [shop.Profile], shop.Context, out var reason), reason);
		Assert.IsTrue(VirtualCashLedger.Debit(shop.Buyer.Object, shop.Money.Object, spent, null, null,
			"Supplies", "Earlier order", null, null, out var error), error);

		var approval = shop.Dispatcher.AdvanceTask(task, shop.Context);
		Assert.IsTrue(approval.Success, approval.Message);
		Assert.AreEqual(EmploymentTaskStatus.Pending, task.Status);
		Assert.IsNull(task.AssignedEmployee);
		var required = shop.Money.Object.Describe(3M, CurrencyDescriptionPatternType.ShortDecimal);
		var available = spent == 3 ? "no funds" : shop.Money.Object.Describe(3M - spent, CurrencyDescriptionPatternType.ShortDecimal);
		StringAssert.Contains(task.BlockedReason!, $"needs {required} but has {available} available after other reservations");
		Assert.IsFalse(task.BlockedReason!.Contains("requires another worker"));
		Assert.IsEmpty(shop.Evaluate());
		Assert.AreEqual(0, shop.Sold);

		VirtualCashLedger.Credit(shop.Buyer.Object, shop.Money.Object, spent, null, null, "Funding", "Top up");
		Assert.IsTrue(shop.Dispatcher.TryAssignTask(task, [shop.Profile], shop.Context, out reason), reason);
		Assert.AreSame(shop.Worker.Object, task.AssignedEmployee);
		Assert.IsTrue(shop.Dispatcher.AdvanceTask(task, shop.Context).Success);
		Assert.IsTrue(shop.Dispatcher.AdvanceTask(task, shop.Context).Success);
		Assert.AreEqual(1, shop.Sold);
		Assert.AreEqual(0M, VirtualCashLedger.Balance(shop.Buyer.Object, shop.Money.Object));
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void ShopStockOrder_ClosedSupplierWaitsWithoutTyingUpAWorkerOrRepeatingPayment(bool enRoute)
	{
		var shop = new StockOrder();
		var task = enRoute ? shop.Order() : shop.Evaluate().Single();
		shop.Supplier.SetupGet(x => x.IsTrading).Returns(false);
		if (enRoute)
		{
			var wait = shop.Dispatcher.AdvanceTask(task, shop.Context);
			Assert.IsTrue(wait.Success, wait.Message);
			Assert.IsFalse(wait.Completed);
		}

		Assert.IsFalse(shop.Dispatcher.TryAssignTask(task, [shop.Profile], shop.Context, out var reason));
		StringAssert.Contains(reason, "reopen");
		Assert.IsNull(task.AssignedEmployee);
		Assert.AreEqual(EmploymentTaskStatus.Pending, task.Status);
		Assert.AreEqual(EmploymentActionStepStatus.Pending, task.StepStates[2]);
		Assert.AreEqual(enRoute ? EmploymentActionStepStatus.Completed : EmploymentActionStepStatus.Pending,
			task.StepStates[1]);
		shop.AssertNoSale();
		Assert.IsEmpty(shop.Evaluate());

		shop.Supplier.SetupGet(x => x.IsTrading).Returns(true);
		Assert.IsTrue(shop.Dispatcher.TryAssignTask(task, [shop.Profile], shop.Context, out reason), reason);
		for (var step = enRoute ? 2 : 0; step <= 2; step++)
		{
			var next = shop.Dispatcher.AdvanceTask(task, shop.Context);
			Assert.IsTrue(next.Success, next.Message);
		}
		Assert.AreEqual(1, shop.Sold);
		Assert.AreEqual(0M, VirtualCashLedger.Balance(shop.Buyer.Object, shop.Money.Object));
		Assert.AreEqual(3M, VirtualCashLedger.Balance(shop.Supplier.Object, shop.Money.Object));
	}

	[TestMethod]
	public void ShopStockOrder_TravellingWorkerDropsClosedDestinationBeforeContinuingTheRoute()
	{
		var shop = new StockOrder();
		var task = shop.Order();
		shop.Worker.SetupGet(x => x.State).Returns(CharacterState.Awake);
		shop.Worker.Setup(x => x.CanMove(It.IsAny<CanMoveFlags>())).Returns(CanMoveResponse.True);
		shop.Worker.SetupGet(x => x.Location).Returns(shop.Store);
		var ai = EmploymentWorkerAITests.LoadAI(shop.Worker.Object.Gameworld);
		shop.Supplier.SetupGet(x => x.IsTrading).Returns(false);
		shop.Supplier.Invocations.Clear();

		Assert.IsNull(ai.ResolvePathTarget(shop.Worker.Object));
		Assert.IsTrue(ai.HandleTaskTick(shop.Worker.Object));
		shop.Supplier.VerifyGet(x => x.CurrentLocations, Times.Never);
		Assert.AreEqual(EmploymentTaskStatus.Pending, task.Status);
		Assert.IsNull(task.AssignedEmployee);
		Assert.AreEqual(EmploymentActionStepStatus.Completed, task.StepStates[1]);
		Assert.AreEqual(EmploymentActionStepStatus.Pending, task.StepStates[2]);
		shop.AssertNoSale();

		shop.Supplier.SetupGet(x => x.IsTrading).Returns(true);
		shop.Worker.SetupGet(x => x.Location).Returns(shop.Market);
		Assert.IsTrue(shop.Dispatcher.TryAssignTask(task, [shop.Profile], shop.Context, out var reason), reason);
		var bought = shop.Dispatcher.AdvanceTask(task, shop.Context);
		Assert.IsTrue(bought.Success, bought.Message);
		Assert.AreEqual(1, shop.Sold);
	}

	[TestMethod]
	[DataRow(false, false)]
	[DataRow(true, false)]
	[DataRow(false, true)]
	public void ShopStockOrder_ExpiredQuoteReleasesTheReservationForFreshApproval(bool reassign, bool aboveGoal)
	{
		var shop = new StockOrder { Quote = 2M, Checkout = 2M };
		var original = shop.Order();
		if (reassign)
		{
			shop.Supplier.SetupGet(x => x.IsTrading).Returns(false);
			Assert.IsTrue(shop.Dispatcher.AdvanceTask(original, shop.Context).Success);
			Assert.IsNull(original.AssignedEmployee);
			shop.Supplier.SetupGet(x => x.IsTrading).Returns(true);
		}

		shop.Quote = shop.Checkout = aboveGoal ? 4M : 3M;
		if (reassign)
		{
			Assert.IsFalse(shop.Dispatcher.TryAssignTask(original, [shop.Profile], shop.Context, out _));
		}
		else
		{
			Assert.IsFalse(shop.Dispatcher.AdvanceTask(original, shop.Context).Success);
		}

		Assert.AreEqual(EmploymentTaskStatus.Cancelled, original.Status);
		Assert.AreEqual(EmploymentActionStepStatus.Pending, original.StepStates[2]);
		shop.AssertNoSale();
		if (aboveGoal)
		{
			Assert.IsEmpty(shop.Evaluate(), "A new order must still respect the manager's maximum.");
			shop.Quote = shop.Checkout = 3M;
		}

		var replacement = shop.Order();
		Assert.AreNotEqual(original.Id, replacement.Id);
		var paid = shop.Dispatcher.AdvanceTask(replacement, shop.Context);
		Assert.IsTrue(paid.Success, paid.Message);
		Assert.AreEqual(1, shop.Sold);
		Assert.AreEqual(0M, VirtualCashLedger.Balance(shop.Buyer.Object, shop.Money.Object));
		Assert.AreEqual(3M, VirtualCashLedger.Balance(shop.Supplier.Object, shop.Money.Object));
		Assert.IsFalse(shop.Dispatcher.AdvanceTask(original, shop.Context).Success);
		Assert.AreEqual(1, shop.Sold);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void ShopStockOrder_ExpiredWorkerQuoteOffersFreshTermsToPublicSuppliers(bool releaseClaim)
	{
		var shop = new StockOrder(policy: new ManagerGoalPolicy(riskLimits:
			new ManagerGoalRiskLimits { PublicSupplyFee = 0.5M })) { Quote = 1M, Checkout = 1M };
		var zone = ManagerZone("1/january/1300");
		shop.Buyer.SetupGet(x => x.EconomicZone).Returns(zone);
		shop.Buyer.SetupGet(x => x.IsTrading).Returns(true);
		shop.Wholesale.SetupGet(x => x.CommodityCharacteristicRequirements)
			.Returns(new Dictionary<ICharacteristicDefinition, ICharacteristicValue>());
		var world = Mock.Get(shop.Worker.Object.Gameworld);
		world.Setup(x => x.GetStaticInt("PublicSupplyFirstMinutes")).Returns(1);
		world.Setup(x => x.GetStaticInt("PublicSupplyClaimMinutes")).Returns(2);
		var exact = true;
		var half = Mock.Of<ICoin>(x => x.Value == 0.5M);
		shop.Money.Setup(x => x.FindCoinsForAmount(1.5M, out exact)).Returns(new Dictionary<ICoin, int> { [half] = 3 });
		shop.Money.Setup(x => x.FindCoinsForAmount(2.5M, out exact)).Returns(new Dictionary<ICoin, int> { [half] = 5 });
		var clock = zone.FinancialPeriodReferenceClock;
		void Time(int minute) =>
			clock.SetTime(MudTime.CreatePrimaryTime(0, minute, 9, clock.PrimaryTimezone, clock));
		Time(0);

		var original = (EmploymentActiveTask)shop.Evaluate().Single();
		Assert.IsTrue(PublicSupply.Held(original));
		Assert.AreEqual(1.5M, original.Provenance.PublicSupply!.Payment);
		if (releaseClaim)
		{
			var offer = original.Provenance.PublicSupply;
			original.SetSupply(offer with { ClaimantId = 99, ClaimedUntil = offer.OpenUntil + 60, Released = true });
		}
		else
		{
			Time(1);
		}

		Assert.IsTrue(shop.Dispatcher.TryAssignTask(original, [shop.Profile], shop.Context, out var reason), reason);
		for (var i = 0; i < 2; i++)
		{
			var step = shop.Dispatcher.AdvanceTask(original, shop.Context);
			Assert.IsTrue(step.Success, step.Message);
		}

		Assert.AreEqual(1.5M, EmploymentFinanceService.ReservedForTasks(shop.Buyer.Object, shop.Money.Object));
		shop.Quote = shop.Checkout = 2M;
		Assert.IsFalse(shop.Dispatcher.AdvanceTask(original, shop.Context).Success);
		Assert.AreEqual(EmploymentTaskStatus.Cancelled, original.Status);
		Assert.AreEqual(0M, EmploymentFinanceService.ReservedForTasks(shop.Buyer.Object, shop.Money.Object));

		var replacement = (EmploymentActiveTask)shop.Evaluate().Single();
		Assert.AreNotEqual(original.Id, replacement.Id);
		Assert.IsTrue(PublicSupply.Held(replacement));
		Assert.AreEqual(2.5M, replacement.Provenance.PublicSupply!.Payment);
		Assert.AreEqual(2.5M, EmploymentFinanceService.ReservedForTasks(shop.Buyer.Object, shop.Money.Object));
		Assert.IsFalse(shop.Dispatcher.TryAssignTask(replacement, [shop.Profile], shop.Context, out _));
		Assert.IsEmpty(shop.Evaluate());
		shop.AssertNoSale();
	}

	[TestMethod]
	public void ShopStockOrder_RetriesOnLaterCadenceWithoutSpendingOrCreatingDuplicateOrders()
	{
		var shop = new StockOrder { Available = false };
		Assert.IsEmpty(shop.Evaluate());
		shop.Available = true;
		shop.Quote = 4M;
		Assert.IsEmpty(shop.Evaluate());
		shop.Quote = 3M;
		shop.Compatible = false;
		Assert.IsEmpty(shop.Evaluate());
		shop.Compatible = true;
		shop.Supplier.SetupGet(x => x.IsTrading).Returns(false);
		Assert.IsEmpty(shop.Evaluate());
		shop.AssertNoSale();
		shop.Supplier.SetupGet(x => x.IsTrading).Returns(true);
		Assert.AreEqual(1, shop.Evaluate().Count);
		Assert.IsEmpty(shop.Evaluate());
	}

	[TestMethod]
	[DataRow("refilled")]
	[DataRow("price")]
	[DataRow("zero")]
	[DataRow("payment")]
	[DataRow("missing")]
	[DataRow("wrong skin")]
	[DataRow("wrong currency")]
	public void ShopStockOrder_RechecksCostAndStockBeforeTakingPayment(string change)
	{
		var shop = new StockOrder();
		var task = shop.Order();
		switch (change)
		{
			case "refilled": shop.Reserve++; break;
			case "price": shop.Checkout++; break;
			case "zero": shop.Checkout = 0M; break;
			case "payment": shop.RefusePayment = true; break;
			case "missing": shop.Available = false; break;
			case "wrong skin": shop.Compatible = false; break;
			case "wrong currency": shop.Supplier.SetupGet(x => x.Currency).Returns(Currency(9).Object); break;
			default: Assert.Fail(change); break;
		}

		var result = shop.Dispatcher.AdvanceTask(task, shop.Context);
		Assert.IsFalse(result.Success, result.Message);
		shop.AssertNoSale();
		Assert.IsFalse(task.StepStates[2] == EmploymentActionStepStatus.Completed);
		Assert.AreNotEqual(EmploymentTaskStatus.Cancelled, task.Status,
			"An unavailable item, changed checkout or failed settlement must retain the existing recovery path.");
	}

	[TestMethod]
	[DataRow("consumed")]
	[DataRow("other input")]
	[DataRow("missing product")]
	public void ShopStockTransfer_CraftRetiresOnlyAnInputTakenByItsOwnRun(string scenario)
	{
		var shop = new StockOrder();
		var (worker, _, _, _, _) = StationCraftFixture("input", 1);
		var effect = worker.Object.EffectsOfType<IActiveCraftEffect>().Single();
		Mock.Get(effect).SetupProperty(x => x.OnProductsReleased);
		var input = Item(810, "workshop parcel").Object;
		var consumed = scenario == "other input" ? Item(811, "other parcel").Object : input;
		var data = new Mock<ICraftInputDataWithItems>();
		data.SetupGet(x => x.ConsumedItems).Returns([consumed]);
		Mock.Get(effect.Component).SetupGet(x => x.ConsumedInputs)
			.Returns(new Dictionary<ICraftInput, (IPerceivable, ICraftInputData)>
			{
				[Mock.Of<ICraftInput>()] = (consumed, data.Object)
			});
		var body = new Mock<IBody>();
		var held = new List<IGameItem>();
		body.SetupGet(x => x.HeldOrWieldedItems).Returns(() => held);
		body.Setup(x => x.CanDrop(shop.Pill.Object, 0)).Returns(() => held.Any(x => ReferenceEquals(shop.Pill.Object, x)));
		body.Setup(x => x.Drop(shop.Pill.Object, 0, false, null, false)).Callback(() => held.RemoveAll(x => ReferenceEquals(shop.Pill.Object, x)));
		shop.Worker.SetupGet(x => x.Body).Returns(body.Object);
		shop.Worker.SetupGet(x => x.Gameworld).Returns(worker.Object.Gameworld);
		shop.Worker.SetupGet(x => x.Location).Returns(shop.Floor);
		shop.Worker.Setup(x => x.EffectsOfType<IActiveCraftEffect>(null)).Returns([effect]);
		var world = Mock.Get(worker.Object.Gameworld);
		world.Setup(x => x.TryGetItem(input.Id, true)).Returns(input);
		world.Setup(x => x.TryGetItem(shop.Pill.Object.Id, true)).Returns(shop.Pill.Object);
		var craft = Mock.Get(effect.Component.Craft);
		craft.Setup(x => x.AppearInCraftsList(shop.Worker.Object)).Returns(true);
		craft.Setup(x => x.CreateResourceReservation(shop.Worker.Object, effect.Component, 1, It.IsAny<int>()))
			.Returns((true, string.Empty, new CraftResourceReservation(42, 3, "test craft", 1, 1, [], [])));
		var transfer = new ShopStockTransferActionStep(shop.Buyer.Object, shop.Buyer.Object, shop.Retail.Object, shop.Floor);
		var task = new EmploymentActiveTask(shop.Buyer.Object, "Fill a remedy", new EmploymentActionPlan([
			new GetItemsByIdActionStep(1, [input.Prototype.Id], [shop.Store]),
			new CraftTriggerActionStep("test craft"), transfer]), Guid.NewGuid());
		task.Assign(shop.Worker.Object);
		task.MarkStep(0, EmploymentActionStepStatus.Completed, new EmploymentActionStepOperationalState(
			SelectedResources: EmploymentTaskContext.FormatTaskItemCustody("collect", shop.Worker.Object.Id, [input])));
		task.MarkStep(1, EmploymentActionStepStatus.InProgress, new EmploymentActionStepOperationalState(
			CraftJobReference: JsonSerializer.Serialize(new
			{
				Version = "craft-v2", CraftId = 42L, Revision = 3, CraftName = "test craft", ActiveItemId = 9001L,
				TaskInputItemIds = new[] { input.Id }
			})));

		var physical = new EmploymentTaskContext(shop.Buyer.Object, true);
		physical.HydrateTaskState(task, 1);
		Assert.IsTrue(physical.TryStartCraft(shop.Worker.Object, "test craft", out var reason, out var started), reason);
		task.MarkStep(1, EmploymentActionStepStatus.InProgress, started);
		Assert.AreEqual(scenario == "other input", EmploymentTaskBoard.TryGetResourceCustodyAuditReason(task, out reason), reason);
		effect.OnProductsReleased!([shop.Pill.Object]);
		shop.Worker.Setup(x => x.EffectsOfType<IActiveCraftEffect>(null)).Returns([]);
		physical.SetAvailableItems(shop.Floor, [shop.Pill.Object]);
		Assert.IsTrue(physical.TryStartCraft(shop.Worker.Object, "test craft", out reason, out var done), reason);
		// Replay a physical collect receipt in a fresh context, after the native work item has gone away.
		task.MarkStep(1, EmploymentActionStepStatus.Completed, done with
		{
			SelectedResources = EmploymentTaskContext.FormatTaskItemCustody("collect", shop.Worker.Object.Id, [shop.Pill.Object])
		});
		if (scenario != "missing product") held.Add(shop.Pill.Object);
		var resumed = new EmploymentTaskContext(shop.Buyer.Object, true);
		resumed.HydrateTaskState(task, 2);
		if (scenario == "consumed")
		{
			Assert.IsFalse(EmploymentTaskBoard.TryGetResourceCustodyAuditReason(task, out var audit), $"Completed custody {audit}");
			Assert.AreSame(shop.Pill.Object, resumed.CarriedTaskItems(shop.Worker.Object).Single());
			Assert.IsTrue(transfer.CanExecute(resumed, shop.Worker.Object, out var preparation), $"Preparing transfer {preparation}");
		}

		var result = transfer.Execute(resumed, shop.Worker.Object);
		Assert.AreEqual(scenario == "consumed", result.Success, $"Transfer of completed craft {result.Message}");
		Assert.AreEqual(scenario == "consumed" ? 2 : 1, shop.Shelf);
		if (!result.Success) StringAssert.Contains(result.Message, "custody");
		else Assert.IsEmpty(held);
	}

	[TestMethod]
	public void ShopStockTransfer_MixedBatchStaysInCustodyIfOneItemDoesNotMatch()
	{
		var shop = new StockOrder();
		var parcel = Item(802, "unrelated parcel");
		shop.Context.SetAvailableItems(shop.Store, [shop.Pill.Object, parcel.Object]);
		Assert.IsTrue(shop.Context.TryCollectTaskItems(shop.Worker.Object,
			[(shop.Pill.Object, shop.Store), (parcel.Object, shop.Store)], out var reason), reason);
		var step = new ShopStockTransferActionStep(shop.Buyer.Object, shop.Buyer.Object, shop.Retail.Object, shop.Floor);
		Assert.IsFalse(step.CanExecute(shop.Context, shop.Worker.Object, out reason));
		StringAssert.Contains(reason, "unrelated parcel");
		Assert.IsFalse(step.Execute(shop.Context, shop.Worker.Object).Success);
		Assert.AreEqual(2, shop.Context.CarriedTaskItems(shop.Worker.Object).Count);
		Assert.IsEmpty(shop.Context.AvailableItems(shop.Floor));
		shop.AssertNoSale();
	}
}
