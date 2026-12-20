#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Economy;
using MudSharp.Economy.Shops;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems.Interfaces;
using System.Linq;

namespace MudSharp_Unit_Tests;

public partial class ShopTests
{
	private TransientShop CreateStallShop()
	{
		return new TransientShop(new MudSharp.Models.Shop
		{
			Id = 2,
			Name = "Market stall",
			ShopType = "Transient",
			IsTrading = true,
			CurrencyId = 1,
			EconomicZoneId = 1,
			EmployeeRecords = "<Employees/>"
		}, _gameworld.Object);
	}

	[TestMethod]
	public void PostLoadInitialisation_PermanentShop_RepeatedLoadCountsSavedStockOnlyOnce()
	{
		var shop = new PermanentShop(new MudSharp.Models.Shop
		{
			Id = 3,
			Name = "Town shop",
			ShopType = "Permanent",
			IsTrading = true,
			CurrencyId = 1,
			EconomicZoneId = 1,
			EmployeeRecords = "<Employees/>"
		}, _gameworld.Object);
		shop.AddShopfrontRoom(_currentRoom.Object);
		var proto = RegisterPrototype(110);
		var line = new Merchandise(shop, "paper", proto.Object, 5m, false, null, null);
		shop.AddMerchandise(line);
		var stack = CreateStackedItem(111, 3, proto.Object);
		stack.SetupGet(x => x.ShallowItems).Returns([stack.Object]);
		stack.Setup(x => x.AffectedBy<ItemOnDisplayInShop>(line)).Returns(true);
		_currentRoom.SetupGet(x => x.GameItems).Returns([stack.Object]);

		shop.PostLoadInitialisation();
		shop.PostLoadInitialisation();

		Assert.AreEqual((0, 3), shop.StocktakeMerchandise(line));
		Assert.AreEqual(0, shop.TransactionRecords.Count());
	}

	[TestMethod]
	public void PostLoadInitialisation_StockedStall_FirstStocktakeDoesNotBookAnotherDelivery()
	{
		var shop = CreateStallShop();
		var proto = RegisterPrototype(100);
		var line = new Merchandise(shop, "thread", proto.Object, 10m, false, null, null);
		shop.AddMerchandise(line);
		var stack = CreateStackedItem(101, 4, proto.Object);
		stack.SetupGet(x => x.DeepItems).Returns([stack.Object]);
		stack.Setup(x => x.AffectedBy<ItemOnDisplayInShop>(line)).Returns(true);
		var other = CreateStackedItem(102, 2, proto.Object);
		other.SetupGet(x => x.DeepItems).Returns([other.Object]);
		var stall = new Mock<IShopStall>();
		stall.SetupGet(x => x.Contents).Returns([stack.Object, other.Object]);
		shop.CurrentStall = stall.Object;

		shop.PostLoadInitialisation();

		Assert.AreEqual((0, 4), shop.StocktakeMerchandise(line));
		Assert.AreEqual(0, shop.TransactionRecords.Count());
		stack.SetupGet(x => x.Quantity).Returns(3);
		Assert.AreEqual((0, 3), shop.StocktakeMerchandise(line));
		var loss = shop.TransactionRecords.Single();
		Assert.AreEqual(ShopTransactionType.StockLoss, loss.TransactionType);
		Assert.AreEqual(10m, loss.PretaxValue);
	}

	[TestMethod]
	public void PostLoadInitialisation_StallNotSetUp_SubsequentStockIsRecordedOnce()
	{
		var shop = CreateStallShop();
		var proto = RegisterPrototype(101);
		var line = new Merchandise(shop, "thread", proto.Object, 10m, false, null, null);
		shop.AddMerchandise(line);

		shop.PostLoadInitialisation();

		Assert.AreEqual((0, 0), shop.StocktakeMerchandise(line));
		Assert.AreEqual(0, shop.TransactionRecords.Count());
		var stack = CreateStackedItem(103, 2, proto.Object);
		stack.SetupGet(x => x.DeepItems).Returns([stack.Object]);
		stack.Setup(x => x.AffectedBy<ItemOnDisplayInShop>(line)).Returns(true);
		var stall = new Mock<IShopStall>();
		stall.SetupGet(x => x.Contents).Returns([stack.Object]);
		shop.CurrentStall = stall.Object;
		Assert.AreEqual((0, 2), shop.StocktakeMerchandise(line));
		Assert.AreEqual((0, 2), shop.StocktakeMerchandise(line));
		var delivery = shop.TransactionRecords.Single();
		Assert.AreEqual(ShopTransactionType.Stock, delivery.TransactionType);
		Assert.AreEqual(-20m, delivery.PretaxValue);
	}
}
