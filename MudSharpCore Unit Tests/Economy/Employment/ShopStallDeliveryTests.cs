using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Commands.Helpers;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

#nullable enable

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	private sealed class StallDelivery
	{
		public readonly Mock<ITransientShop> Host;
		public readonly Mock<IShopStall> Stall = new();
		public readonly Mock<IGameItem> Table = Item(443, "stall");
		public readonly IRoom Square = Room(442, "market").Object;
		public readonly Mock<IMerchandise> Line = Merchandise(440, "baskets");
		public readonly EmploymentTaskContext Context;
		public readonly ICharacter Worker = Character(439, "Basket maker").Object;
		public readonly ShopStockTransferActionStep Transfer;
		public readonly List<long> Registered = new();

		public StallDelivery()
		{
			Host = ShopHost<ITransientShop>(441, "Basket stall", Currency().Object, null).Shop;
			Host.Object.Employment.Hire(Worker, Offer(Host.Object.Currency, EmploymentRole.Proprietor,
				EmploymentAuthority.ManageDeliveryRoutes), null);
			Host.SetupGet(x => x.Merchandises).Returns([Line.Object]);
			Host.SetupGet(x => x.CurrentLocations).Returns([Square]);
			Stall.As<IOpenable>().SetupGet(x => x.IsOpen).Returns(true);
			Stall.SetupGet(x => x.Parent).Returns(Table.Object);
			Stall.SetupGet(x => x.Shop).Returns(Host.Object);
			Stall.Setup(x => x.CanPut(It.IsAny<IGameItem>())).Returns(true);
			Stall.SetupGet(x => x.RemainingContentsWeight).Returns(20);
			Table.SetupGet(x => x.Location).Returns(Square);
			Table.Setup(x => x.GetItemType<IContainer>()).Returns(Stall.Object);
			Host.SetupGet(x => x.CurrentStall).Returns(Stall.Object);
			Line.SetupGet(x => x.WillSell).Returns(true);
			Line.Setup(x => x.IsMerchandiseFor(It.IsAny<IGameItem>(), true)).Returns(true);
			Context = new EmploymentTaskContext(Host.Object);
			var baskets = new[] { Item(451, "large basket"), Item(452, "small basket") };
			foreach (var basket in baskets)
			{
				basket.SetupGet(x => x.Weight).Returns(10);
			}

			Context.SetAvailableItems(Square, baskets.Select(x => x.Object));
			Assert.IsTrue(Context.TryCollectTaskItems(Worker,
				baskets.Select(x => (x.Object, Square)).ToList(), out var reason), reason);
			Host.Setup(x => x.AddToStock(Worker, It.IsAny<IGameItem>(), Line.Object))
				.Callback((ICharacter _, IGameItem item, IMerchandise _) =>
				{
					Assert.AreSame(item, Context.ContainedItems(Table.Object).Single(x => x.Id == item.Id));
					Registered.Add(item.Id);
				});
			Transfer = new ShopStockTransferActionStep(Host.Object, Host.Object, Line.Object, Square);
		}
	}

	[TestMethod]
	public void StallDelivery_LocalEmploymentShortcutFindsTheNearbyStallWithoutGrantingAccess()
	{
		var stall = new StallDelivery();
		var bystander = Character(4421, "Passer-by");
		bystander.SetupGet(x => x.Location).Returns(stall.Square);
		Mock.Get(stall.Worker).SetupGet(x => x.Location).Returns(stall.Square);
		Mock.Get(stall.Square).SetupGet(x => x.Perceivables).Returns([stall.Table.Object]);
		stall.Table.SetupGet(x => x.Location).Returns(stall.Square);
		stall.Table.Setup(x => x.GetItemType<IShopStall>()).Returns(stall.Stall.Object);
		Assert.AreSame(stall.Host.Object, EconomyModule.LocalShop(stall.Worker));
		var host = EconomyModule.LocalShop(bystander.Object);
		Assert.AreSame(stall.Host.Object, host);
		Assert.IsFalse(new EmploymentCommandService().CanViewOperational(bystander.Object, host!));
		Assert.IsFalse(EmploymentCommandService.CanViewManagerAliasHelp(bystander.Object, host));
		stall.Table.SetupGet(x => x.RoomLayer).Returns(RoomLayer.InTrees);
		Assert.IsNull(EconomyModule.LocalShop(bystander.Object));
		var premises = new Mock<IPermanentShop>();
		Mock.Get(stall.Square).SetupGet(x => x.Shop).Returns(premises.Object);
		stall.Table.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		Assert.AreSame(premises.Object, EconomyModule.LocalShop(stall.Worker));
	}

	[TestMethod]
	public void StallDelivery_CheckoutPreviewsPhysicalWeightsOfWholeAndSplitPiles()
	{
		var stall = new Mock<IShopStall>();
		stall.SetupGet(x => x.RemainingContentsWeight).Returns(1000);
		stall.Setup(x => x.CanPut(It.IsAny<IGameItem>())).Returns(true);
		var pile = Item(453, "coated pile");
		pile.Setup(x => x.GetItemType<ICommodity>()).Returns(Mock.Of<ICommodity>(x => x.Weight == 900));
		pile.SetupGet(x => x.Weight).Returns(1100);
		var split = Item(454, "part of the pile");
		split.SetupGet(x => x.Weight).Returns(600);
		pile.Setup(x => x.PeekSplitByWeight(500)).Returns(split.Object);
		Assert.IsFalse(EmploymentFinanceService.OrderFitsStall(stall.Object, [pile.Object], 1, 900));
		Assert.IsTrue(EmploymentFinanceService.OrderFitsStall(stall.Object, [pile.Object], 1, 500));
		stall.Setup(x => x.CanPut(split.Object)).Returns(false);
		Assert.IsFalse(EmploymentFinanceService.OrderFitsStall(stall.Object, [pile.Object], 1, 500));
	}

	[TestMethod]
	public void StallDelivery_StocksTheActualContainerBeforeRegisteringGoods()
	{
		var shop = new StallDelivery();
		var delivered = shop.Transfer.Execute(shop.Context, shop.Worker);
		Assert.IsTrue(delivered.Success, delivered.Message);
		Assert.AreEqual(443L, shop.Transfer.StallId);
		CollectionAssert.AreEquivalent(new long[] { 451, 452 }, shop.Registered);
		Assert.IsEmpty(shop.Context.AvailableItems(shop.Square));
		Assert.IsEmpty(shop.Context.CarriedTaskItems(shop.Worker));
		Assert.IsFalse(shop.Transfer.Execute(shop.Context, shop.Worker).Success);
		Assert.HasCount(2, shop.Registered);
	}

	[TestMethod]
	[DataRow("closed")]
	[DataRow("unlinked")]
	[DataRow("moved")]
	[DataRow("packed")]
	[DataRow("replaced")]
	[DataRow("too heavy together")]
	[DataRow("too large")]
	[DataRow("private line")]
	public void StallDelivery_LeavesTheWholeBatchWithTheWorkerIfTheDestinationChanges(string problem)
	{
		var shop = new StallDelivery();
		Assert.IsTrue(shop.Transfer.CanExecute(shop.Context, shop.Worker, out var ready), ready);
		switch (problem)
		{
			case "closed": shop.Stall.As<IOpenable>().SetupGet(x => x.IsOpen).Returns(false); break;
			case "unlinked": shop.Stall.SetupGet(x => x.Shop).Returns((ITransientShop?)null); break;
			case "moved": shop.Table.SetupGet(x => x.Location).Returns(Room(998, "away").Object); break;
			case "packed": shop.Table.SetupGet(x => x.Location).Returns((IRoom)null!); break;
			case "replaced": shop.Table.SetupGet(x => x.Id).Returns(991); break;
			case "too heavy together": shop.Stall.SetupGet(x => x.RemainingContentsWeight).Returns(19); break;
			case "too large": shop.Stall.Setup(x => x.CanPut(It.Is<IGameItem>(i => i.Id == 452))).Returns(false); break;
			case "private line": shop.Line.SetupGet(x => x.WillSell).Returns(false); break;
		}

		Assert.IsFalse(shop.Transfer.CanExecute(shop.Context, shop.Worker, out _));
		Assert.IsFalse(shop.Transfer.Execute(shop.Context, shop.Worker).Success);
		Assert.IsEmpty(shop.Registered);
		Assert.IsEmpty(shop.Context.ContainedItems(shop.Table.Object));
		Assert.HasCount(2, shop.Context.CarriedTaskItems(shop.Worker));
	}

	[TestMethod]
	public void StallDelivery_RestartKeepsTheApprovedStallEvenIfItHasBeenReplaced()
	{
		var fmdbState = CaptureFMDBState();
		using var context = BuildContext();
		try
		{
			PrimeFMDB(context);
			var shop = new StallDelivery();
			var currency = shop.Host.Object.Currency;
			var owner = shop.Worker;
			var world = Gameworld(currency, new Dictionary<long, ICharacter> { [owner.Id] = owner },
				[shop.Square], shopsToAdd: [shop.Host.Object]);
			IEmploymentHost host = new PersistedEmploymentHost(2410, "Stall operator", world.Object, currency);
			host.Hire(owner, Offer(currency, EmploymentRole.Proprietor, EmploymentAuthoritySet.All.Authorities), null);
			host.TaskBoard.CreateActiveTask("Baskets", new EmploymentActionPlan([shop.Transfer]), owner);
			shop.Table.SetupGet(x => x.Id).Returns(991);
			IEmploymentHost reloaded = new PersistedEmploymentHost(2410, "Stall operator", world.Object, currency);
			var transfer = (ShopStockTransferActionStep)reloaded.TaskBoard.ActiveTasks.Single().ActionPlan.Steps.Single();
			Assert.AreEqual(443L, transfer.StallId);
			Assert.IsFalse(transfer.CheckDestination(out _, out _));
		}
		finally
		{
			RestoreFMDBState(fmdbState);
		}
	}
}
