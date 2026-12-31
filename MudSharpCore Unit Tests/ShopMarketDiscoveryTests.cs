#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Appraisal;
using MudSharp.Economy.Commerce;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Shops;
using MudSharp.Economy.Tax;
using MudSharp.Framework;
using MudSharp.Framework.Units;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.PerceptionEngine;

namespace MudSharp_Unit_Tests;

public partial class ShopTests
{
	// Two actual pricing engines, separate inventories, a common currency and no staff boards.
	private (Mock<ICharacter> Actor, TestShop Buyer, IMarket[] Markets, IGameItemProto Proto) TradeCounters()
	{
		var origin = Mock.Of<IMarket>(x => x.Id == 1 && x.Name == "Harbour");
		var destination = Mock.Of<IMarket>(x => x.Id == 2 && x.Name == "Hillford");
		foreach (var market in new[] { origin, destination })
		{
			_markets.Setup(x => x.Get(market.Id)).Returns(market);
			Mock.Get(market).Setup(x => x.PriceMultiplierForMerchandise(It.IsAny<IMerchandise>())).Returns(1.0M);
		}

		var proto = RegisterPrototype(983);
		proto.SetupGet(x => x.ShortDescription).Returns("a parcel of paper");
		_currency.SetupGet(x => x.Id).Returns(1);
		_currency.SetupGet(x => x.Name).Returns("coins");
		_currency.SetupGet(x => x.Coins).Returns([Mock.Of<ICoin>(x => x.Value == 1M && x.UseForChange)]);
		var exact = true;
		_currency.Setup(x => x.FindCoinsForAmount(It.IsAny<decimal>(), out exact)).Returns([]);
		_shop = LoadTestShop(1);
		var buyer = LoadTestShop(2, 2);
		_shop.EconomicZone = buyer.EconomicZone = _zone.Object;
		_shop.Currency = buyer.Currency = _currency.Object;
		_shop.CurrentLocationsOverride = buyer.CurrentLocationsOverride = [_currentRoom.Object];
		_gameworld.SetupGet(x => x.Shops).Returns(new All<IShop> { _shop, buyer });
		var units = new Mock<IUnitManager>();
		units.Setup(x => x.DescribeExact(It.IsAny<double>(), UnitType.Mass, It.IsAny<IPerceiver>()))
			.Returns<double, UnitType, IPerceiver>((amount, _, _) => $"{amount} g");
		_gameworld.SetupGet(x => x.UnitManager).Returns(units.Object);
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Id).Returns(73);
		actor.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);
		actor.SetupGet(x => x.Location).Returns(_currentRoom.Object);
		actor.SetupGet(x => x.Account).Returns(Mock.Of<IAccount>());
		return (actor, buyer, [origin, destination], proto.Object);
	}

	private Merchandise TradingLine(TestShop shop, IGameItemProto proto, bool selling, decimal price,
		int maximum = 0, long? material = null, double weight = 1)
	{
		var line = new Merchandise(new MudSharp.Models.Merchandise
		{
			Id = 1000 + shop.Id,
			Name = "paper",
			ListDescription = "a parcel of paper",
			ItemProtoId = proto.Id,
			BasePrice = price,
			BaseBuyModifier = 1M,
			MaximumStockLevelsToBuy = maximum,
			MinimumConditionToBuy = 0.8,
			WillBuy = !selling,
			WillSell = selling,
			CommodityMaterialId = material,
			MerchandiseType = (int)(material.HasValue ? MerchandiseType.Commodity : MerchandiseType.Item),
			CommodityPricingWeight = weight
		}, shop, _gameworld.Object);
		shop.AddMerchandise(line);
		return line;
	}

	private static string Discover(Mock<ICharacter> actor, IMarket[] markets,
		string verb = "routes", string args = "Harbour Hillford", long? exclude = null)
	{
		var output = new Mock<IOutputHandler>();
		actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
		var message = string.Empty;
		output.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
			.Callback<string, bool, bool>((text, _, _) => message = text);
		var sites = MarketKnowledgeRules.Parse("<MarketKnowledge version='1'>" +
			$"<Market id='1' enabled='true'>{(exclude == 1 ? "" : "<Shop id='1'/>")}</Market>" +
			$"<Market id='2' enabled='true'>{(exclude == 2 ? "" : "<Shop id='2'/>")}</Market></MarketKnowledge>");
		MarketTradeDiscovery.Execute(actor.Object, verb, new StringStack(args), markets,
			_ => true, _ => true, _ => "today", () => new MarketPublicationIndex(actor.Object, sites));
		return message.StripANSIColour();
	}

	[TestMethod]
	[DataRow(9, false)]
	[DataRow(10, true)]
	public void MarketRoutes_SellerVolumeDealUsesActualSupplyAndDemand(int maximum, bool profitable)
	{
		var (actor, buyer, markets, proto) = TradeCounters();
		var line = TradingLine(_shop, proto, true, 12M);
		TradingLine(buyer, proto, false, 10M, maximum);
		var items = CreateStackedItem(501, 10, proto);
		items.SetupGet(x => x.Condition).Returns(1);
		items.SetupGet(x => x.DamageCondition).Returns(1);
		_shop.AddToStock(null, items.Object, line);
		CreateDeal("Ten for less", ShopDealType.Volume, ShopDealTargetType.AllMerchandise, -1M / 3M, 10);
		var stocked = _shop.TransactionRecords.ToArray();
		var result = Discover(actor, markets);
		Assert.AreEqual(profitable, result.Contains("surplus 20"), result);
		if (profitable)
		{
			StringAssert.Contains(result, "spend 80");
			StringAssert.Contains(result, "receive 100");
			StringAssert.Contains(Discover(actor, markets, args: "Hillford Harbour 10 paper"), "surplus 20");
			StringAssert.Contains(Discover(actor, markets, args: "Hillford Harbour 1 paper"), "loss 2");
			StringAssert.Contains(Discover(actor, markets, args: "Hillford Harbour 10 wool"), "No matching");
			StringAssert.Contains(Discover(actor, markets, exclude: _shop.Id), "No matching");
			buyer.ToggleIsTrading();
			StringAssert.Contains(Discover(actor, markets), "No matching");
			buyer.ToggleIsTrading();
			items.SetupGet(x => x.Condition).Returns(0.5);
			StringAssert.Contains(Discover(actor, markets), "No matching");
			items.SetupGet(x => x.Condition).Returns(1);
			items.SetupGet(x => x.Deleted).Returns(true);
			StringAssert.Contains(Discover(actor, markets), "No matching");
		}
		else
		{
			StringAssert.Contains(result, "No matching");
		}

		CollectionAssert.AreEqual(stocked, _shop.TransactionRecords.ToArray());
		Assert.IsEmpty(buyer.TransactionRecords);
		Assert.AreEqual(10, items.Object.Quantity);
		Assert.IsTrue(_shop.HasUnloadedEmployment && buyer.HasUnloadedEmployment);
		items.Verify(x => x.Delete(), Times.Never);
	}

	[TestMethod]
	public void MarketRoutes_RefreshTaxesAndTendersWithoutCollectingMoneyOrInventingExchange()
	{
		var (actor, buyer, markets, proto) = TradeCounters();
		var seller = TradingLine(_shop, proto, true, 8M);
		TradingLine(buyer, proto, false, 10M);
		var item = CreateStackedItem(502, 1, proto);
		item.SetupGet(x => x.Condition).Returns(1);
		item.SetupGet(x => x.DamageCondition).Returns(1);
		_shop.AddToStock(null, item.Object, seller);
		var plain = Discover(actor, markets);
		StringAssert.Contains(plain, "surplus 2");
		Assert.IsFalse(plain.Contains("exact change unavailable"));
		_shop.CashCheckoutReady = false;
		StringAssert.Contains(Discover(actor, markets), "cash checkout unavailable");
		StringAssert.Contains(Discover(actor, markets, "ware", "Harbour paper"), "cash checkout unavailable");
		_shop.CashCheckoutReady = true;
		var tax = new Mock<ISalesTax>();
		tax.Setup(x => x.Applies(seller, actor.Object)).Returns(true);
		tax.Setup(x => x.TaxValue(seller, actor.Object, 8M)).Returns(3M);
		_salesTaxes.Add(tax.Object);
		StringAssert.Contains(Discover(actor, markets), "No matching");
		StringAssert.Contains(Discover(actor, markets, args: "Harbour Hillford 1 paper"), "loss 1");
		_zone.Verify(x => x.ReportSalesTaxCollected(It.IsAny<IShop>(), It.IsAny<decimal>()), Times.Never);
		_salesTaxes.Clear();
		var other = new Mock<ICurrency>();
		other.SetupGet(x => x.Name).Returns("shells");
		other.SetupGet(x => x.Id).Returns(3);
		other.SetupGet(x => x.Coins).Returns(_currency.Object.Coins);
		other.Setup(x => x.Describe(10M, CurrencyDescriptionPatternType.ShortDecimal)).Returns("10");
		buyer.Currency = other.Object;
		var mixed = Discover(actor, markets);
		StringAssert.Contains(mixed, "coins");
		StringAssert.Contains(mixed, "shells");
		StringAssert.Contains(mixed, "different tenders");
		StringAssert.Contains(mixed, "margin unknown");
		StringAssert.Contains(mixed, "exact change unavailable");
		Assert.IsFalse(mixed.Contains("surplus"));
	}

	[TestMethod]
	public void MarketRoutes_BuyerVolumeBonusRequiresASingleSale()
	{
		var (actor, buyer, markets, proto) = TradeCounters();
		var line = TradingLine(_shop, proto, true, 10M);
		TradingLine(buyer, proto, false, 8M, 10);
		var stock = new List<Mock<IGameItem>>();
		for (var i = 0; i < 10; ++i)
		{
			var item = CreateStackedItem(521 + i, 1, proto);
			item.SetupGet(x => x.Condition).Returns(1);
			item.SetupGet(x => x.DamageCondition).Returns(1);
			_shop.AddToStock(null, item.Object, line);
			stock.Add(item);
		}

		var seller = _shop;
		_shop = buyer;
		CreateDeal("Ten together", ShopDealType.Volume, ShopDealTargetType.AllMerchandise, 0.5M, 10,
			ShopDealApplicability.Buy);
		_shop = seller;
		StringAssert.Contains(Discover(actor, markets), "No matching");
		StringAssert.Contains(Discover(actor, markets, args: "1 2 10 paper"), "10 separate sales");
		foreach (var item in stock)
		{
			item.Setup(x => x.CanMerge(It.IsAny<IGameItem>())).Returns(true);
		}

		StringAssert.Contains(Discover(actor, markets), "surplus 20");
	}

	[TestMethod]
	public void MarketRoutes_CommodityPileLimitIsIndependentOfPricingWeight()
	{
		var (actor, buyer, markets, proto) = TradeCounters();
		var material = RegisterMaterial(718, "paper");
		var line = TradingLine(_shop, proto, true, 8M, material: material.Object.Id, weight: 100);
		TradingLine(buyer, proto, false, 10M, 1, material.Object.Id, 100);
		var pile = CreateCommodityItem(911, proto, material.Object, 1000);
		pile.SetupGet(x => x.Condition).Returns(1);
		pile.SetupGet(x => x.DamageCondition).Returns(1);
		_shop.AddToStock(null, pile.Object, line);
		var stocked = _shop.TransactionRecords.ToArray();
		var result = Discover(actor, markets);
		StringAssert.Contains(result, "1000 g");
		StringAssert.Contains(result, "surplus 20");
		Assert.AreEqual(1000.0, pile.Object.GetItemType<ICommodity>().Weight);
		CollectionAssert.AreEqual(stocked, _shop.TransactionRecords.ToArray());
		Assert.IsEmpty(buyer.TransactionRecords);
	}

	[TestMethod]
	public void MarketWare_LargeColdCatalogueFiltersBeforePricingAndRechecksEachPage()
	{
		var (actor, buyer, markets, proto) = TradeCounters();
		for (var i = 0; i < 1050; i++)
		{
			buyer.AddMerchandise(new Merchandise(new MudSharp.Models.Merchandise
			{
				Id = 2000 + i, ItemProtoId = proto.Id, BasePrice = 5M,
				BaseBuyModifier = 1M, WillBuy = true, Name = $"private{i}",
				ListDescription = i == 1049 ? "a single vellum sheet" : $"paper grade {i}"
			}, buyer, _gameworld.Object));
		}

		var first = Discover(actor, markets, "ware", "Hillford paper");
		StringAssert.Contains(first, "More results");
		StringAssert.Contains(first, "Search limit reached");
		Assert.IsFalse(first.Contains("private"));
		var filtered = Discover(actor, markets, "ware", "Hillford vellum");
		StringAssert.Contains(filtered, "a single vellum sheet");
		Assert.IsFalse(filtered.Contains("Search limit reached"));
		StringAssert.Contains(Discover(actor, markets, "ware", "Hillford private1049"), "No matching");
		buyer.ToggleIsTrading();
		StringAssert.Contains(Discover(actor, markets, "ware", "Hillford paper page 2"), "No matching");
		Assert.IsTrue(buyer.HasUnloadedEmployment);
		Assert.IsEmpty(buyer.TransactionRecords);
	}

	[TestMethod]
	public void MarketWare_ColdRoleChecksRespectTheSavedContractAndNeverCreateAStaffBoard()
	{
		var (actor, buyer, _, _) = TradeCounters();
		using var scope = new InMemoryDatabaseTestScope();
		var db = scope.Context;
		db.EmploymentHostStates.Add(new MudSharp.Models.EmploymentHostState
		{
			Id = 401, HostType = nameof(EmploymentHostType.Shop), HostId = buyer.Id
		});
		var contract = new MudSharp.Models.EmploymentContractRecord
		{
			Id = 404, EmploymentHostStateId = 401, Role = (int)EmploymentRole.Manager,
			Status = (int)EmploymentStatus.Active, EmployeeId = actor.Object.Id
		};
		db.EmploymentContracts.Add(contract);
		db.SaveChanges();
		var enquiry = new MarketEnquiry(actor.Object);
		Assert.IsTrue(enquiry.Represents(buyer) == true);
		Assert.IsTrue(enquiry.Employed(buyer) == true);
		Assert.IsTrue(enquiry.Represents(_shop) == false);
		Assert.IsTrue(enquiry.Employed(_shop) == false);
		contract.Status = (int)EmploymentStatus.Suspended;
		db.SaveChanges();
		var refreshed = new MarketEnquiry(actor.Object);
		Assert.IsTrue(refreshed.Employed(buyer) == false);
		Assert.IsTrue(refreshed.Represents(buyer) == false);
		Assert.IsTrue(buyer.HasUnloadedEmployment);
		Assert.IsTrue(_shop.HasUnloadedEmployment);
		Assert.IsFalse(db.Boards.Any());
		Assert.AreEqual(1, db.EmploymentHostStates.Count());
	}

	[TestMethod]
	public void MarketWare_BuyOnlyLineWithStockroomDoesNotCreateAnEmploymentBoard()
	{
		var (actor, buyer, markets, proto) = TradeCounters();
		TradingLine(buyer, proto, false, 10M, 5);
		_currentRoom.SetupGet(x => x.GameItems).Returns([]);
		buyer.StockroomRoom = _currentRoom.Object;
		Assert.IsTrue(buyer.HasUnloadedEmployment);
		StringAssert.Contains(Discover(actor, markets, "ware", "Hillford paper"), "Sell Hillford");
		Assert.IsTrue(buyer.HasUnloadedEmployment);
		Assert.IsEmpty(buyer.TransactionRecords);
	}
}
