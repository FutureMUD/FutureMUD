#nullable enable
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Economy.Currency;
using MudSharp.Economy;
using MudSharp.Economy.Shops;
using MudSharp.Economy.Shoppers;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Database;

namespace MudSharp_Unit_Tests;

public partial class ShopTests
{
	[TestMethod]
	public void VirtualSales_ProtectedDisplayStockCannotBeSoldOrCountTowardsTheReserve()
	{
		var proto = RegisterPrototype(792);
		var line = new Merchandise(_shop, "test goods", proto.Object, 10M, true, null, null);
		_shop.AddMerchandise(line);
		var held = CreateStackedItem(793, 2, proto.Object);
		var ordinary = CreateStackedItem(794, 1, proto.Object);
		foreach (var item in new[] { held, ordinary })
		{
			var display = new ItemOnDisplayInShop(item.Object, _shop, line);
			item.Setup(x => x.EffectsOfType<ItemOnDisplayInShop>()).Returns([display]);
			_shop.AddToStock(null, item.Object, line);
		}

		held.SetupGet(x => x.IsInProtectedCustody).Returns(true);
		var request = new PopulationShopperLine(_shop.Id, line.Id, 1, true);
		Assert.AreSame(ordinary.Object, Shop.AvailableVirtualStock(_shop, line).Single());
		Assert.IsNull(_shop.HouseholdQuote(request, 10M, out var reason));
		Assert.AreEqual("Stock protected.", reason);
		Assert.IsFalse(_shop.TryBuyVirtualShopper(line, held.Object, 1, 10M, 0, null, out _));
		Assert.IsFalse(_shop.TryBuyVirtualShopper(line, ordinary.Object, 1, 10M, 1, null, out _));
		_shop.BuyVirtualShopper(line, held.Object, 2);
		held.Verify(x => x.Delete(), Times.Never);
		Assert.AreEqual(2, held.Object.Quantity);
		Assert.AreEqual(0M, _shop.ExpectedCashBalance);
	}

	[TestMethod]
	public void PopulationVirtualSale_UsesDealAndEnforcesPriceAndReserve()
	{
		var proto = RegisterPrototype(790);
		var line = new Merchandise(_shop, "test goods", proto.Object, 10M, true, null, null);
		_shop.AddMerchandise(line);
		var item = CreateStackedItem(791, 1, proto.Object);
		var display = new ItemOnDisplayInShop(item.Object, _shop, line);
		item.Setup(x => x.EffectsOfType<ItemOnDisplayInShop>()).Returns([display]);
		_shop.AddToStock(null, item.Object, line);
		CreateDeal("Ten percent sale", ShopDealType.Sale, ShopDealTargetType.Merchandise, -0.1M,
			merchandiseId: line.Id);
		Assert.AreEqual(9M, _shop.GetPriceCalculation(null!, line, 1).TotalPrice);
		Assert.AreSame(line, _shop.AllMerchandiseForVirtualShoppers.Single().Merchandise);

		item.SetupGet(x => x.InInventoryOf).Returns(Mock.Of<IBody>());
		Assert.IsFalse(_shop.TryBuyVirtualShopper(line, item.Object, 1, 9M, 0, null, out _));
		item.SetupGet(x => x.InInventoryOf).Returns((IBody)null!);
		Assert.IsFalse(_shop.TryBuyVirtualShopper(line, item.Object, 1, 8M, 0, null, out _));
		Assert.IsFalse(_shop.TryBuyVirtualShopper(line, item.Object, 1, 9M, 1, null, out _));
		item.Verify(x => x.Delete(), Times.Never);

		var exact = true;
		_currency.Setup(x => x.FindCoinsForAmount(It.IsAny<decimal>(), out exact))
			.Returns(new Dictionary<ICoin, int>());
		Assert.IsTrue(_shop.TryBuyVirtualShopper(line, item.Object, 1, 9M, 0, null, out var paid));
		Assert.AreEqual(9M, paid);
		item.Verify(x => x.Delete(), Times.Once);
		Assert.AreEqual(9M, _shop.ExpectedCashBalance);
	}

	[TestMethod]
	public void PopulationVirtualSale_BuysOnePricedPortionWithAReserveAndCountsOnlyTheSale()
	{
		using var scope = new InMemoryDatabaseTestScope();
		var (manager, _) = PriceGoalWorld();
		var grain = SaleProfile(_shop, 562, 1M, 100);
		var sack = CreateCommodityItem(632, grain.Item, grain.CommodityMaterial, 280);
		var display = new ItemOnDisplayInShop(sack.Object, _shop, grain);
		sack.Setup(x => x.EffectsOfType<ItemOnDisplayInShop>()).Returns([display]);
		_shop.AddToStock(null, sack.Object, grain);
		Protect(_shop, manager, Margin(grain, .25M, 8M));
		var exact = true;
		_currency.Setup(x => x.FindCoinsForAmount(10M, out exact)).Returns(new Dictionary<ICoin, int>());
		var pile = sack.Object.GetItemType<ICommodity>();
		sack.SetupGet(x => x.IsInProtectedCustody).Returns(true);
		Assert.IsFalse(_shop.TryBuyVirtualCommodityUnit(grain, sack.Object, 100, 10M, 0, null, out _));
		Assert.AreEqual(280.0, pile.Weight);
		sack.SetupGet(x => x.IsInProtectedCustody).Returns(false);
		Assert.AreEqual(2, Shop.VirtualUnits(grain, sack.Object));
		Assert.IsFalse(_shop.TryBuyVirtualCommodityUnit(grain, sack.Object, 100, 9M, 1, null, out _));
		Assert.IsFalse(_shop.TryBuyVirtualCommodityUnit(grain, sack.Object, 200, 20M, 0, null, out _));
		Assert.IsFalse(_shop.TryBuyVirtualCommodityUnit(grain, sack.Object, 100, 10M, 2, null, out _));
		Assert.AreEqual(280.0, pile.Weight);
		var before = _shop.TransactionRecords.Count();
		Assert.IsTrue(_shop.TryBuyVirtualCommodityUnit(grain, sack.Object, 100, 10M, 1, null, out var paid));
		Assert.AreEqual(10M, paid);
		Assert.AreEqual(180.0, pile.Weight);
		Assert.IsFalse(_shop.TryBuyVirtualCommodityUnit(grain, sack.Object, 100, 10M, 1, null, out _));
		Assert.AreEqual(before + 1, _shop.TransactionRecords.Count());
		Assert.AreEqual(10M, _shop.ExpectedCashBalance);
		sack.Verify(x => x.Delete(), Times.Never);
	}
}
