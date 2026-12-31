using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Payment;
using MudSharp.Economy.Shops;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Magic;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public partial class ShopTests
{
    private Mock<IFuturemud> _gameworld = null!;
    private Mock<IUneditableAll<IEconomicZone>> _zones = null!;
    private Mock<IUneditableAll<ICurrency>> _currencies = null!;
    private Mock<IUneditableAll<IMarket>> _markets = null!;
    private Mock<IUneditableAll<ISolid>> _materials = null!;
    private Mock<IUneditableAll<IFutureProg>> _progs = null!;
    private Mock<IUneditableRevisableAll<IGameItemProto>> _itemProtos = null!;
    private All<ITag> _tags = null!;
    private Mock<ISaveManager> _save = null!;
    private Mock<IEconomicZone> _zone = null!;
    private Mock<ICurrency> _currency = null!;
    private TestShop _shop = null!;
    private Dictionary<long, IGameItem> _items = null!;
    private Dictionary<long, IGameItemProto> _registeredProtos = null!;
    private readonly List<ISalesTax> _salesTaxes = new();
    private long _nextDealId;
    private Mock<IRoom> _currentRoom = null!;

    [TestInitialize]
    public void Setup()
    {
        _gameworld = new Mock<IFuturemud>();
        _save = new Mock<ISaveManager>();
        _gameworld.SetupGet(x => x.SaveManager).Returns(_save.Object);
        _items = new Dictionary<long, IGameItem>();
        _registeredProtos = new Dictionary<long, IGameItemProto>();
        _nextDealId = 1;
        _salesTaxes.Clear();
        _gameworld.Setup(x => x.TryGetItem(It.IsAny<long>(), It.IsAny<bool>()))
                  .Returns<long, bool>((id, add) => _items.TryGetValue(id, out IGameItem item) ? item : null);

        _currency = new Mock<ICurrency>();
        _currency.Setup(x => x.Describe(It.IsAny<decimal>(), It.IsAny<CurrencyDescriptionPatternType>()))
                 .Returns<decimal, CurrencyDescriptionPatternType>((value, type) => value.ToString("F0"));

        _zone = new Mock<IEconomicZone>();
        Mock<IZone> zoneLoc = new();
        zoneLoc.SetupGet(x => x.Calendars).Returns(new List<ICalendar>());
        zoneLoc.Setup(x => x.DateTime(It.IsAny<ICalendar>())).Returns(MudDateTime.Never);
        _zone.SetupGet(x => x.ZoneForTimePurposes).Returns(zoneLoc.Object);
        _zone.SetupGet(x => x.SalesTaxes).Returns(_salesTaxes);
        _zone.SetupGet(x => x.Currency).Returns(_currency.Object);

        _zones = new Mock<IUneditableAll<IEconomicZone>>();
        _zones.Setup(x => x.Get(It.IsAny<long>())).Returns(_zone.Object);
        _gameworld.SetupGet(x => x.EconomicZones).Returns(_zones.Object);

        _currencies = new Mock<IUneditableAll<ICurrency>>();
        _currencies.Setup(x => x.Get(It.IsAny<long>())).Returns(_currency.Object);
        _gameworld.SetupGet(x => x.Currencies).Returns(_currencies.Object);

        _markets = new Mock<IUneditableAll<IMarket>>();
        _markets.Setup(x => x.Get(It.IsAny<long>())).Returns((IMarket)null);
        _gameworld.SetupGet(x => x.Markets).Returns(_markets.Object);

        _materials = new Mock<IUneditableAll<ISolid>>();
        _gameworld.SetupGet(x => x.Materials).Returns(_materials.Object);

        _progs = new Mock<IUneditableAll<IFutureProg>>();
        _progs.Setup(x => x.Get(It.IsAny<long>())).Returns((IFutureProg)null);
        Mock<IUneditableAll<IRoom>> rooms = new();
        rooms.Setup(x => x.Get(It.IsAny<long>())).Returns((IRoom)null);
        _gameworld.SetupGet(x => x.Rooms).Returns(rooms.Object);
        _gameworld.SetupGet(x => x.FutureProgs).Returns(_progs.Object);

        _itemProtos = new Mock<IUneditableRevisableAll<IGameItemProto>>();
        _itemProtos.Setup(x => x.Get(It.IsAny<long>()))
                   .Returns<long>(id => _registeredProtos.TryGetValue(id, out IGameItemProto proto) ? proto : null);
        _gameworld.SetupGet(x => x.ItemProtos).Returns(_itemProtos.Object);
        _tags = new All<ITag>();
        _gameworld.SetupGet(x => x.Tags).Returns(_tags);

        All<ICharacter> actors = new();
        _gameworld.SetupGet(x => x.Actors).Returns(actors);
        _gameworld.SetupGet(x => x.LegalAuthorities).Returns(new All<ILegalAuthority>());
        _currentRoom = new Mock<IRoom>();
        _currentRoom.Setup(x => x.DateTime()).Returns(MudDateTime.Never);
        _currentRoom.Setup(x => x.DateTime(It.IsAny<ICalendar>())).Returns(MudDateTime.Never);
        _currentRoom.SetupGet(x => x.EventHandlers).Returns(new List<IHandleEvents>());

        _shop = LoadTestShop(null);
        _shop.CurrentLocationsOverride = new[] { _currentRoom.Object };
        _shop.EconomicZone = _zone.Object;
        _shop.Currency = _currency.Object;
    }

	private TestShop LoadTestShop(long? marketId, long shopId = 1) =>
		new(TestShopModel(marketId, shopId), _gameworld.Object);

	private static MudSharp.Models.Shop TestShopModel(long? marketId, long shopId = 1)
	{
		return new MudSharp.Models.Shop
        {
            MarketId = marketId,
            Id = shopId,
            Name = "Test Shop",
            CashBalance = 0m,
            ExpectedCashBalance = 0m,
            CurrencyId = 1,
            EconomicZoneId = 1,
            IsTrading = true,
            EmployeeRecords = "<Employees/>",
            AutopayTaxes = false,
            ShopType = "Permanent",
            Merchandises = new List<MudSharp.Models.Merchandise>(),
            ShopDeals = new List<MudSharp.Models.ShopDeal>(),
            ShopTransactionRecords = new List<MudSharp.Models.ShopTransactionRecord>(),
            LineOfCreditAccounts = new List<MudSharp.Models.LineOfCreditAccount>(),
            ShopsStoreroomRooms = new List<MudSharp.Models.ShopsStoreroomRoom>(),
            ShopsTills = new List<MudSharp.Models.ShopsTill>()
        };
    }

	[TestMethod]
	public void MarketPricing_ShopLoadedBeforeMarket_ResolvesCommodityTagsAndRespectsFixedPrices()
	{
		var shop = LoadTestShop(17);
		Assert.IsNull(shop.MarketForPricingPurposes);
		var grain = RegisterTag(1101, "Grain");
		var wheat = RegisterTag(1102, "Wheat");
		wheat.Setup(x => x.IsA(grain.Object)).Returns(true);
		var fish = RegisterTag(1103, "Fish");
		var staple = new MudSharp.Economy.Markets.MarketCategory(_gameworld.Object,
			new MudSharp.Models.MarketCategory { Id = 21, Name = "Staples", Tags = "<Tags><Tag>1101</Tag></Tags>" });
		var categories = new Mock<IUneditableAll<IMarketCategory>>();
		categories.Setup(x => x.Get(staple.Id)).Returns(staple);
		_gameworld.SetupGet(x => x.MarketCategories).Returns(categories.Object);
		var calendar = new Mock<ICalendar>();
		calendar.SetupGet(x => x.CurrentDateTime).Returns(MudDateTime.Never);
		_zone.SetupGet(x => x.FinancialPeriodReferenceCalendar).Returns(calendar.Object);
		var market = new MudSharp.Economy.Markets.Market(_gameworld.Object, new MudSharp.Models.Market
		{
			Id = 17, Name = "Harbour", EconomicZoneId = 1, MarketPriceFormula = "1.5",
			MarketCategories = [new MudSharp.Models.MarketCategory { Id = staple.Id }]
		});
		_markets.Setup(x => x.Get(17)).Returns(market);
		Assert.AreSame(market, shop.MarketForPricingPurposes);

		var pile = RegisterPrototype(721);
		var grainLine = new Merchandise(shop, "wheat", pile.Object, RegisterMaterial(75, "wheat").Object,
			wheat.Object, 10m, 1000, true, null, null);
		var fishLine = new Merchandise(shop, "fish", pile.Object, RegisterMaterial(76, "fish").Object,
			fish.Object, 10m, 1000, true, null, null);
		Assert.AreEqual(15m, grainLine.EffectivePrice);
		Assert.AreEqual(7.5m, grainLine.EffectivePriceForWeight(500));
		Assert.AreEqual(10m, fishLine.EffectivePrice);

		var loaf = RegisterPrototype(722, grain.Object);
		var relief = new Merchandise(new MudSharp.Models.Merchandise
		{
			ItemProtoId = loaf.Object.Id, Name = "relief", BasePrice = 10m, IgnoreMarketPricing = true,
			SalesMarkupMultiplier = 1.2m
		}, shop, _gameworld.Object);
		Assert.AreEqual(1.5m, market.PriceMultiplierForItem(loaf.Object));
		Assert.AreEqual(12m, relief.EffectivePrice);
		Assert.AreEqual(0m, market.FlatPriceAdjustmentForMerchandise(relief));
	}

    [TestMethod]
    public void DisposeFromStock_StackedItem_RecordsStockRemovalCredit()
    {
        Mock<IGameItemProto> proto = RegisterPrototype(20);
        Merchandise fallbackMerch = new(_shop, "fallback-removal", proto.Object, 99m, false, null, null);
        Merchandise merch = new(_shop, "stock-removal", proto.Object, 10m, false, null, null);
        _shop.AddMerchandise(fallbackMerch);
        _shop.AddMerchandise(merch);

        Mock<IGameItem> item = CreateStackedItem(200L, 3, proto.Object);

        _shop.AddToStock(null, item.Object, merch);
        _shop.DisposeFromStock(null, item.Object);

        ITransactionRecord transaction = _shop.TransactionRecords.Last();
        Assert.AreEqual(ShopTransactionType.StockRemoval, transaction.TransactionType);
        Assert.AreEqual(30m, transaction.PretaxValue);
        Assert.AreEqual(30m, transaction.NetValue);
        Assert.AreEqual(0, _shop.StockedItems(merch).Count());
        Assert.AreEqual(0, _shop.StockedItems(fallbackMerch).Count());
    }

    [TestMethod]
    public void LoseFromStock_StackedItem_RecordsStockLoss()
    {
        Mock<IGameItemProto> proto = RegisterPrototype(21);
        Merchandise fallbackMerch = new(_shop, "fallback-loss", proto.Object, 99m, false, null, null);
        Merchandise merch = new(_shop, "stock-loss", proto.Object, 10m, false, null, null);
        _shop.AddMerchandise(fallbackMerch);
        _shop.AddMerchandise(merch);

        Mock<IGameItem> item = CreateStackedItem(201L, 4, proto.Object);

        _shop.AddToStock(null, item.Object, merch);
        _shop.LoseFromStock(null, item.Object);

        ITransactionRecord transaction = _shop.TransactionRecords.Last();
        Assert.AreEqual(ShopTransactionType.StockLoss, transaction.TransactionType);
        Assert.AreEqual(40m, transaction.PretaxValue);
        Assert.AreEqual(-40m, transaction.NetValue);
        Assert.AreEqual(0, _shop.StockedItems(merch).Count());
        Assert.AreEqual(0, _shop.StockedItems(fallbackMerch).Count());
    }

    [TestMethod]
    public void TransactionRecord_TaxPaymentDoesNotChangeTaxableNetValue()
    {
        MudDateTime now = MudDateTime.Never;
        TransactionRecord deposit = new(ShopTransactionType.Deposit, _currency.Object, _shop, now, null, 10m, 0m, null);
        TransactionRecord withdrawal = new(ShopTransactionType.Withdrawal, _currency.Object, _shop, now, null, 10m, 0m, null);
        TransactionRecord taxPayment = new(ShopTransactionType.TaxPayment, _currency.Object, _shop, now, null, 10m, 0m, null);

        Assert.AreEqual(0m, deposit.NetValue);
        Assert.AreEqual(0m, withdrawal.NetValue);
        Assert.AreEqual(0m, taxPayment.NetValue);
    }

	[TestMethod]
	public void ShopFunding_MixedVirtualAndBankFunds_DebitsBothAndBackingOnce()
	{
		var reserves = new DecimalCounter<ICurrency> { [_currency.Object] = 15m };
		var bank = Mock.Of<IBank>(x => x.CurrencyReserves == reserves);
		var account = new Mock<IBankAccount>();
		account.SetupGet(x => x.Bank).Returns(bank);
		account.SetupGet(x => x.Currency).Returns(_currency.Object);
		account.Setup(x => x.MaximumTransactionWithdrawal(false)).Returns(7m);
		account.Setup(x => x.CanWithdraw(7m, false)).Returns((true, ""));
		_shop.BankAccount = account.Object;
		_shop.CashBalance = 3m;
		_shop.ExpectedCashBalance = 3m;
		Assert.AreEqual(10m, _shop.AvailableCashFromAllSources());
		_shop.TakeCashFromAllSources(10m, "duty");
		Assert.AreEqual(0m, _shop.CashBalance);
		Assert.AreEqual(0m, _shop.ExpectedCashBalance);
		Assert.AreEqual(8m, reserves[_currency.Object]);
		account.Verify(x => x.WithdrawFromTransaction(7m, "duty"), Times.Once);
	}

	[TestMethod]
	public void ShopCashPurchase_RejectsTenderWhenCustomerChangeCannotBeMade()
	{
		var coin = Mock.Of<ICoin>(x => x.Value == 12m);
		var pile = new Mock<ICurrencyPile>();
		_currency.Setup(x => x.FindCurrency(It.IsAny<IEnumerable<ICurrencyPile>>(), 10m))
			.Returns(new Dictionary<ICurrencyPile, Dictionary<ICoin, int>> { [pile.Object] = new() { [coin] = 1 } });
		var exact = false;
		_currency.Setup(x => x.FindCoinsForAmount(2m, out exact)).Returns(new Dictionary<ICoin, int>());
		var payment = new ShopCashPayment(_currency.Object, _shop, CreateBankPaymentActor().Actor.Object);

		Assert.IsFalse(payment.TryTakePayment(10m));
		pile.Verify(x => x.RemoveCoins(It.IsAny<IEnumerable<Tuple<ICoin, int>>>()), Times.Never);
		Assert.AreEqual(0m, _shop.ExpectedCashBalance);
	}

	[TestMethod]
	public void ShopFunding_UnmintableTillChangeStaysInTheShop()
	{
		var coin = Mock.Of<ICoin>(x => x.Value == 12m);
		var parent = new Mock<IGameItem>();
		var pile = Mock.Of<ICurrencyPile>(x => x.Currency == _currency.Object &&
			x.TotalValue == 12m && x.Parent == parent.Object);
		_shop.CashPiles = new[] { pile };
		_currency.Setup(x => x.FindCurrency(It.IsAny<IEnumerable<ICurrencyPile>>(), 10m))
			.Returns(new Dictionary<ICurrencyPile, Dictionary<ICoin, int>> { [pile] = new() { [coin] = 1 } });
		var exact = false;
		_currency.Setup(x => x.FindCoinsForAmount(2m, out exact)).Returns(new Dictionary<ICoin, int>());
		_shop.ExpectedCashBalance = 12m;

		_shop.TakeCashFromAllSources(10m, "duty");

		parent.Verify(x => x.Delete(), Times.Once);
		Assert.AreEqual(2m, _shop.CashBalance);
		Assert.AreEqual(2m, _shop.ExpectedCashBalance);
	}

	[TestMethod]
	public void ChangeZone_RemitsAgainstTheDepartingJurisdictionBeforeSwitching()
	{
		var destination = Mock.Of<IEconomicZone>(x => x.Id == 88 && x.Currency == _currency.Object);
		_zone.Setup(x => x.OutstandingTaxesForShop(_shop)).Returns(2m);
		_shop.CashBalance = 10m;
		_zone.Setup(x => x.PayTaxesForShop(_shop, 2m)).Callback(() =>
		{
			Assert.AreSame(_zone.Object, _shop.EconomicZone);
			Assert.AreEqual(8m, _shop.CashBalance);
		});
		_shop.EconomicZone = destination;
		Assert.AreSame(destination, _shop.EconomicZone);
		_zone.Verify(x => x.PayTaxesForShop(_shop, 2m), Times.Once);
	}

	[TestMethod]
	public void AddTransaction_SaleAndTaxPaymentRecordGrossMovementWithoutChangingPretaxNet()
	{
		var analytics = new Mock<IEconomyAnalyticsService>();
		var movements = new List<EconomicActivityEvent>();
		analytics.Setup(x => x.RecordActivity(It.IsAny<EconomicActivityEvent>()))
			.Callback<EconomicActivityEvent>(movements.Add);
		_gameworld.SetupGet(x => x.EconomyAnalytics).Returns(analytics.Object);
		var sale = new TransactionRecord(ShopTransactionType.Sale, _currency.Object, _shop,
			MudDateTime.Never, null, 40m, 2m, null);
		var taxPayment = new TransactionRecord(ShopTransactionType.TaxPayment, _currency.Object, _shop,
			MudDateTime.Never, null, 2m, 0m, null);

		_shop.AddTransaction(sale);
		_shop.AddTransaction(taxPayment);
		var refund = new TransactionRecord(ShopTransactionType.Refund, _currency.Object, _shop,
			MudDateTime.Never, null, -40m, -2m, null);
		_shop.AddTransaction(refund);

		Assert.AreEqual(0m, _shop.TransactionRecords.Sum(x => x.NetValue));
		analytics.Verify(x => x.RecordActivity(It.IsAny<EconomicActivityEvent>()), Times.Exactly(4));
		CollectionAssert.AreEquivalent(new[] { 40m, 2m, 2m, -42m }, movements.Select(x => x.Amount).ToArray());
		Assert.AreEqual(1, movements.Count(x => x.ActivityType == EconomicActivityType.RetailSale &&
			x.Classification == EconomicVolumeClassification.Exchange));
	}

    [TestMethod]
    public void BuyingItemUpdatesStockAndTransactions()
    {
        Mock<IGameItemProto> proto = RegisterPrototype(10);
        proto.SetupGet(x => x.Morphs).Returns(false);
        proto.SetupGet(x => x.MorphTimeSpan).Returns(TimeSpan.Zero);
        Merchandise merch = new(_shop, "item", proto.Object, 10m, false, null, null);
        _shop.AddMerchandise(merch);

        Mock<IGameItem> item = CreateStackedItem(100L, 1, proto.Object);
        item.Setup(x => x.DropsWhole(It.IsAny<int>())).Returns(true);
        item.Setup(x => x.Get(null, It.IsAny<int>())).Returns(item.Object);
        item.SetupGet(x => x.InInventoryOf).Returns((IBody)null);
        item.SetupGet(x => x.ContainedIn).Returns((IGameItem)null);
        item.SetupGet(x => x.Location).Returns((IRoom)null);

        _shop.AddToStock(null, item.Object, merch);
        Assert.AreEqual(1, _shop.StockedItems(merch).Count());

        var bank = Mock.Of<IBank>();
        Mock<IBankAccount> shopAccount = new();
        shopAccount.SetupGet(x => x.Bank).Returns(bank);
        shopAccount.SetupGet(x => x.Currency).Returns(_currency.Object);
        _shop.BankAccount = shopAccount.Object;
        Mock<IBankAccount> playerAccount = new();
        playerAccount.SetupGet(x => x.Bank).Returns(bank);
        playerAccount.Setup(x => x.CanWithdraw(It.IsAny<decimal>(), It.IsAny<bool>())).Returns((true, string.Empty));
        playerAccount.SetupGet(x => x.Currency).Returns(_currency.Object);
        playerAccount.Setup(x => x.IsAuthorisedPaymentItem(It.IsAny<IBankPaymentItem>())).Returns(true);
        playerAccount.Setup(x => x.MaximumTransactionWithdrawal(It.IsAny<bool>())).Returns(100.0M);
        playerAccount.Setup(x => x.WithdrawFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()));
        shopAccount.Setup(x => x.DepositFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()));

        Mock<IBankPaymentItem> paymentItem = new();
        paymentItem.SetupProperty(x => x.CurrentUsesRemaining, 1);
        paymentItem.SetupProperty(x => x.BankAccount, playerAccount.Object);

        Mock<IBody> body = new();
        body.Setup(x => x.CanGet(It.IsAny<IGameItem>(), 0, ItemCanGetIgnore.None)).Returns(true);
        body.Setup(x => x.Get(It.IsAny<IGameItem>(), 0, It.IsAny<IEmote>(), true, ItemCanGetIgnore.None));
        Mock<IRoom> location = new();
        location.SetupGet(x => x.EventHandlers).Returns(new List<IHandleEvents>());
        location.SetupGet(x => x.Calendars).Returns(new List<ICalendar>());
        location.Setup(x => x.DateTime(It.IsAny<ICalendar>())).Returns(MudDateTime.Never);
        Mock<IOutputHandler> output = new();
        output.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
        output.Setup(x => x.Send(It.IsAny<IOutput>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
        Mock<ICharacter> actor = new();
        actor.SetupGet(x => x.Body).Returns(body.Object);
        actor.SetupGet(x => x.Location).Returns(location.Object);
        actor.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
        actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
        actor.Setup(x => x.HandleEvent(It.IsAny<EventType>(), It.IsAny<object[]>()));
        output.SetupGet(x => x.Perceiver).Returns(actor.Object);

        BankPayment payment = new(actor.Object, paymentItem.Object, _shop);
        List<IGameItem> bought = _shop.Buy(actor.Object, merch, 1, payment).ToList();

        Assert.AreEqual(1, bought.Count);
        Assert.AreEqual(0, _shop.StockedItems(merch).Count());
        Assert.AreEqual(2, _shop.TransactionRecords.Count());
        ITransactionRecord sale = _shop.TransactionRecords.Last();
        Assert.AreEqual(ShopTransactionType.Sale, sale.TransactionType);
        Assert.AreEqual(10m, sale.NetValue);
        playerAccount.Verify(x => x.WithdrawFromTransaction(10m, It.IsAny<string>()), Times.Once);
        shopAccount.Verify(x => x.DepositFromTransaction(10m, It.IsAny<string>()), Times.Once);
    }

    [TestMethod]
    public void BuyExact_UsesSelectedStockItemInsteadOfFirstKeywordMatch()
    {
        Mock<IGameItemProto> proto = RegisterPrototype(11);
        proto.SetupGet(x => x.Morphs).Returns(false);
        proto.SetupGet(x => x.MorphTimeSpan).Returns(TimeSpan.Zero);
        Merchandise merch = new(_shop, "item", proto.Object, 10m, false, null, null);
        _shop.AddMerchandise(merch);

        Mock<IGameItem> firstItem = CreateStackedItem(110L, 1, proto.Object);
        firstItem.Setup(x => x.DropsWhole(It.IsAny<int>())).Returns(true);
        firstItem.SetupGet(x => x.InInventoryOf).Returns((IBody)null);
        firstItem.SetupGet(x => x.ContainedIn).Returns((IGameItem)null);
        firstItem.SetupGet(x => x.Location).Returns((IRoom)null);
        Mock<IGameItem> selectedItem = CreateStackedItem(111L, 1, proto.Object);
        selectedItem.Setup(x => x.DropsWhole(It.IsAny<int>())).Returns(true);
        selectedItem.SetupGet(x => x.InInventoryOf).Returns((IBody)null);
        selectedItem.SetupGet(x => x.ContainedIn).Returns((IGameItem)null);
        selectedItem.SetupGet(x => x.Location).Returns((IRoom)null);

        _shop.AddToStock(null, firstItem.Object, merch);
        _shop.AddToStock(null, selectedItem.Object, merch);
        var bankActor = CreateBankPaymentActor();

        var canBuy = _shop.CanBuyExact(bankActor.Actor.Object, merch, 1, bankActor.Payment, new[] { selectedItem.Object });
        List<IGameItem> bought = _shop.BuyExact(bankActor.Actor.Object, merch, 1, bankActor.Payment, new[] { selectedItem.Object }).ToList();

        Assert.IsTrue(canBuy.Truth, canBuy.Reason);
        Assert.AreEqual(1, bought.Count);
        Assert.AreSame(selectedItem.Object, bought.Single());
        CollectionAssert.Contains(_shop.StockedItems(merch).ToList(), firstItem.Object);
        CollectionAssert.DoesNotContain(_shop.StockedItems(merch).ToList(), selectedItem.Object);
        bankActor.Body.Verify(x => x.Get(selectedItem.Object, 0, It.IsAny<IEmote>(), true, ItemCanGetIgnore.None), Times.Once);
        bankActor.Body.Verify(x => x.Get(firstItem.Object, 0, It.IsAny<IEmote>(), true, ItemCanGetIgnore.None), Times.Never);
    }

    [TestMethod]
    public void BuyExact_RevalidatesPaymentBeforeRemovingStock()
    {
        Mock<IGameItemProto> proto = RegisterPrototype(14);
        proto.SetupGet(x => x.Morphs).Returns(false);
        proto.SetupGet(x => x.MorphTimeSpan).Returns(TimeSpan.Zero);
        Merchandise merch = new(_shop, "item", proto.Object, 10m, false, null, null);
        _shop.AddMerchandise(merch);

        Mock<IGameItem> selectedItem = CreateStackedItem(112L, 1, proto.Object);
        selectedItem.Setup(x => x.DropsWhole(It.IsAny<int>())).Returns(true);
        selectedItem.SetupGet(x => x.InInventoryOf).Returns((IBody)null);
        selectedItem.SetupGet(x => x.ContainedIn).Returns((IGameItem)null);
        selectedItem.SetupGet(x => x.Location).Returns((IRoom)null);
        _shop.AddToStock(null, selectedItem.Object, merch);

        var bankActor = CreateBankPaymentActor();
        Assert.IsTrue(_shop.CanBuyExact(bankActor.Actor.Object, merch, 1, bankActor.Payment, new[] { selectedItem.Object }).Truth);
        bankActor.PlayerAccount.Setup(x => x.MaximumTransactionWithdrawal(It.IsAny<bool>())).Returns(0.0M);

        var bought = _shop.BuyExact(bankActor.Actor.Object, merch, 1, bankActor.Payment, new[] { selectedItem.Object }).ToList();

        Assert.IsFalse(bought.Any());
        CollectionAssert.Contains(_shop.StockedItems(merch).ToList(), selectedItem.Object);
        bankActor.PlayerAccount.Verify(x => x.WithdrawFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()), Times.Never);
        bankActor.ShopAccount.Verify(x => x.DepositFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()), Times.Never);
        bankActor.Body.Verify(x => x.Get(It.IsAny<IGameItem>(), 0, It.IsAny<IEmote>(), true, ItemCanGetIgnore.None), Times.Never);
    }

	[TestMethod]
	[DataRow("exact")]
	[DataRow("variant")]
	[DataRow("shared-variant")]
	[DataRow("default")]
	public void Buy_MixedSpellStock_CleanSelectionSucceedsAndPreservesContaminatedHost(string selection)
	{
		var stock = CreateMixedSpellStock();
		var bank = CreateBankPaymentActor();
		var before = _shop.TransactionRecords.Count();
		var variant = selection == "variant" ? "clean" : selection == "shared-variant" ? "bag" : null;
		var quote = selection == "exact"
			? _shop.CanBuyExact(bank.Actor.Object, stock.Merchandise, 1, bank.Payment, [stock.Clean.Object])
			: _shop.CanBuy(bank.Actor.Object, stock.Merchandise, 1, bank.Payment, variant);
		Assert.IsTrue(quote.Truth, quote.Reason);
		bank.PlayerAccount.Verify(x => x.WithdrawFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()), Times.Never);
		stock.Clean.Verify(x => x.SetOwner(It.IsAny<IFrameworkItem>()), Times.Never);

		var bought = (selection == "exact"
			? _shop.BuyExact(bank.Actor.Object, stock.Merchandise, 1, bank.Payment, [stock.Clean.Object])
			: _shop.Buy(bank.Actor.Object, stock.Merchandise, 1, bank.Payment, variant)).ToList();
		CollectionAssert.AreEqual(new[] { stock.Clean.Object }, bought);
		CollectionAssert.AreEqual(new[] { stock.Contaminated.Object }, _shop.StockedItems(stock.Merchandise).ToList());
		Assert.AreEqual(before + 1, _shop.TransactionRecords.Count());
		bank.PlayerAccount.Verify(x => x.WithdrawFromTransaction(10m, It.IsAny<string>()), Times.Once);
		bank.ShopAccount.Verify(x => x.DepositFromTransaction(10m, It.IsAny<string>()), Times.Once);
		bank.Body.Verify(x => x.Get(stock.Clean.Object, 0, It.IsAny<IEmote>(), true, ItemCanGetIgnore.None), Times.Once);
		stock.Contaminated.Verify(x => x.SetOwner(It.IsAny<IFrameworkItem>()), Times.Never);
		stock.Contaminated.Verify(x => x.RemoveAllEffects<ItemOnDisplayInShop>(It.IsAny<Predicate<ItemOnDisplayInShop>>(), true), Times.Never);
		Assert.AreSame(stock.Contaminated.Object, stock.Temporary.Object.ContainedIn);
		stock.Temporary.Verify(x => x.Delete(), Times.Never);
	}

	[TestMethod]
	[DataRow("exact")]
	[DataRow("variant")]
	[DataRow("default")]
	public void Buy_MixedSpellStock_ContaminatedSelectionOrInsufficientCleanQuantityRefusesWithoutSideEffects(string selection)
	{
		var stock = CreateMixedSpellStock();
		var bank = CreateBankPaymentActor();
		var before = _shop.TransactionRecords.Count();
		var quantity = selection == "default" ? 2 : 1;
		var quote = selection == "exact"
			? _shop.CanBuyExact(bank.Actor.Object, stock.Merchandise, quantity, bank.Payment, [stock.Contaminated.Object])
			: _shop.CanBuy(bank.Actor.Object, stock.Merchandise, quantity, bank.Payment, selection == "variant" ? "tainted" : null);
		Assert.IsFalse(quote.Truth);
		if (selection == "exact") Assert.AreEqual(SpellOwnedItemValuePolicy.Refusal, quote.Reason);
		var bought = (selection == "exact"
			? _shop.BuyExact(bank.Actor.Object, stock.Merchandise, quantity, bank.Payment, [stock.Contaminated.Object])
			: _shop.Buy(bank.Actor.Object, stock.Merchandise, quantity, bank.Payment, selection == "variant" ? "tainted" : null)).ToList();
		Assert.AreEqual(0, bought.Count);
		Assert.AreEqual(before, _shop.TransactionRecords.Count());
		CollectionAssert.AreEquivalent(new[] { stock.Contaminated.Object, stock.Clean.Object }, _shop.StockedItems(stock.Merchandise).ToList());
		foreach (var item in new[] { stock.Clean, stock.Contaminated })
		{
			item.Verify(x => x.SetOwner(It.IsAny<IFrameworkItem>()), Times.Never);
			item.Verify(x => x.RemoveAllEffects<ItemOnDisplayInShop>(It.IsAny<Predicate<ItemOnDisplayInShop>>(), true), Times.Never);
		}
		bank.PlayerAccount.Verify(x => x.WithdrawFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()), Times.Never);
		bank.ShopAccount.Verify(x => x.DepositFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()), Times.Never);
		bank.Body.Verify(x => x.Get(It.IsAny<IGameItem>(), 0, It.IsAny<IEmote>(), true, ItemCanGetIgnore.None), Times.Never);
		Assert.AreSame(stock.Contaminated.Object, stock.Temporary.Object.ContainedIn);
		stock.Temporary.Verify(x => x.Delete(), Times.Never);
	}

	[TestMethod]
	public void BuyExact_CleanStockBecomesContaminatedAfterQuote_RevalidatesBeforePaymentOrCustody()
	{
		var stock = CreateMixedSpellStock();
		var bank = CreateBankPaymentActor();
		Assert.IsTrue(_shop.CanBuyExact(bank.Actor.Object, stock.Merchandise, 1, bank.Payment, [stock.Clean.Object]).Truth);
		var newTemporary = new Mock<IGameItem>();
		newTemporary.SetupGet(x => x.SpellCreationOrigin).Returns(new SpellOwnedItemOrigin(Guid.NewGuid(), SpellLifecycleMode.TemporaryCleanup, DateTime.UnixEpoch.AddMinutes(1)));
		newTemporary.SetupGet(x => x.ContainedIn).Returns(stock.Clean.Object);
		stock.Clean.SetupGet(x => x.DeepItems).Returns([stock.Clean.Object, newTemporary.Object]);
		var before = _shop.TransactionRecords.Count();
		Assert.IsFalse(_shop.BuyExact(bank.Actor.Object, stock.Merchandise, 1, bank.Payment, [stock.Clean.Object]).Any());
		Assert.AreEqual(before, _shop.TransactionRecords.Count());
		Assert.AreEqual(2, _shop.StockedItems(stock.Merchandise).Count());
		bank.PlayerAccount.Verify(x => x.WithdrawFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()), Times.Never);
		bank.ShopAccount.Verify(x => x.DepositFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()), Times.Never);
		stock.Clean.Verify(x => x.SetOwner(It.IsAny<IFrameworkItem>()), Times.Never);
		bank.Body.Verify(x => x.Get(It.IsAny<IGameItem>(), 0, It.IsAny<IEmote>(), true, ItemCanGetIgnore.None), Times.Never);
		Assert.AreSame(stock.Clean.Object, newTemporary.Object.ContainedIn);
		newTemporary.Verify(x => x.Delete(), Times.Never);
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow("clean")]
	[DataRow("bag")]
	public void PreviewBuy_MixedSpellStock_PreviewsOnlyTheCleanPurchaseCandidates(string variant)
	{
		var stock = CreateMixedSpellStock();
		var bank = CreateBankPaymentActor();
		Assert.IsTrue(_shop.CanBuy(bank.Actor.Object, stock.Merchandise, 1, bank.Payment, variant).Truth);

		var preview = _shop.PreviewBuy(bank.Actor.Object, stock.Merchandise, 1, bank.Payment, variant);

		CollectionAssert.AreEqual(new[] { stock.Clean.Object }, preview.Items.ToList());
		bank.PlayerAccount.Verify(x => x.WithdrawFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()), Times.Never);
		bank.Body.Verify(x => x.Get(It.IsAny<IGameItem>(), 0, It.IsAny<IEmote>(), true, ItemCanGetIgnore.None), Times.Never);
		CollectionAssert.AreEqual(new[] { stock.Contaminated.Object, stock.Clean.Object }, _shop.StockedItems(stock.Merchandise).ToList());
	}

	[TestMethod]
	[DataRow("Buy", "buy 3 1")]
	[DataRow("Preview", "preview 3 1")]
	public void PurchaseCommand_InsufficientVariantStock_UsesListingInsteadOfPrototype(string method, string command)
	{
		var proto = RegisterPrototype(42);
		proto.SetupGet(x => x.ShortDescription).Returns("&a_an[$colour light aketon]");
		var merchandise = new Merchandise(_shop, "blue", proto.Object, 10m, false, null, "a dark blue light aketon");
		_shop.AddMerchandise(merchandise);
		var item = CreateStackedItem(420, 1, proto.Object);
		_shop.AddToStock(null, item.Object, merchandise);
		var bank = CreateBankPaymentActor();
		bank.Actor.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);
		bank.Actor.SetupGet(x => x.Location).Returns(_currentRoom.Object);
		_currentRoom.SetupGet(x => x.Shop).Returns(_shop);
		var before = _shop.TransactionRecords.Count();

		typeof(EconomyModule)
			.GetMethod(method, System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!
			.Invoke(null, [bank.Actor.Object, command]);

		Mock.Get(bank.Actor.Object.OutputHandler).Verify(x => x.Send(
			It.Is<string>(s => s.Contains("You cannot buy 3x") && s.Contains("a dark blue light aketon") &&
			                   !s.Contains("$colour") && !s.Contains("&a_an") && !s.Contains("..")), It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
		Assert.AreSame(item.Object, _shop.StockedItems(merchandise).Single());
		Assert.AreEqual(before, _shop.TransactionRecords.Count());
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	[DoNotParallelize]
	public void BuyCommand_MixedSpellStock_NearMorphConfirmationUsesAndRevalidatesCleanPreview(bool contaminateAfterPreview)
	{
		var stock = CreateMixedSpellStock();
		var bank = CreateBankPaymentActor();
		var proto = Mock.Get(stock.Clean.Object.Prototype);
		proto.SetupGet(x => x.Morphs).Returns(true);
		proto.SetupGet(x => x.MorphTimeSpan).Returns(TimeSpan.FromSeconds(100));
		stock.Clean.SetupGet(x => x.CachedMorphTime).Returns(TimeSpan.FromSeconds(20));
		stock.Contaminated.SetupGet(x => x.CachedMorphTime).Returns(TimeSpan.FromSeconds(20));
		bank.Actor.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);
		bank.Actor.SetupGet(x => x.Location).Returns(_currentRoom.Object);
		var account = new Mock<IAccount>();
		account.SetupGet(x => x.ActLawfully).Returns(true);
		bank.Actor.SetupGet(x => x.Account).Returns(account.Object);
		_currentRoom.SetupGet(x => x.Shop).Returns(_shop);
		_gameworld.Setup(x => x.GetStaticBool("KeycardPaymentsEnabled")).Returns(true);
		var card = new Mock<IGameItem>();
		card.Setup(x => x.GetItemType<IBankPaymentItem>()).Returns(bank.Payment.Item);
		bank.Actor.Setup(x => x.TargetPersonalItem("card")).Returns(card.Object);
		var authority = new Mock<ILegalAuthority>();
		authority.SetupGet(x => x.Id).Returns(1);
		authority.Setup(x => x.WouldBeACrime(bank.Actor.Object, CrimeTypes.PossessingContraband, null, stock.Contaminated.Object, "")).Returns(true);
		_gameworld.SetupGet(x => x.LegalAuthorities).Returns(new All<ILegalAuthority> { authority.Object });
		Accept confirmation = null;
		bank.Actor.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()))
			.Callback<IEffect, TimeSpan>((effect, _) => confirmation = effect as Accept);
		var phrasing = typeof(Accept).GetField("_standardAcceptPhrasing", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!;
		var originalPhrasing = phrasing.GetValue(null);
		var before = _shop.TransactionRecords.Count();
		try
		{
			phrasing.SetValue(null, "Type accept to buy.");
			typeof(EconomyModule)
				.GetMethod("Buy", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!
				.Invoke(null, [bank.Actor.Object, "buy 1 1 with card"]);
			Assert.IsNotNull(confirmation, "The actual buy command must request confirmation of the clean near-morph item.");
			authority.Verify(x => x.WouldBeACrime(bank.Actor.Object, CrimeTypes.PossessingContraband, null, stock.Clean.Object, ""), Times.Once);
			authority.Verify(x => x.WouldBeACrime(bank.Actor.Object, CrimeTypes.PossessingContraband, null, stock.Contaminated.Object, ""), Times.Never);
			bank.PlayerAccount.Verify(x => x.WithdrawFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()), Times.Never);
			if (contaminateAfterPreview)
			{
				var newTemporary = new Mock<IGameItem>();
				newTemporary.SetupGet(x => x.SpellCreationOrigin).Returns(stock.Temporary.Object.SpellCreationOrigin);
				newTemporary.SetupGet(x => x.ContainedIn).Returns(stock.Clean.Object);
				stock.Clean.SetupGet(x => x.DeepItems).Returns([stock.Clean.Object, newTemporary.Object]);
			}

			confirmation.Proposal.Accept();

			var expectedPaymentCalls = contaminateAfterPreview ? Times.Never() : Times.Once();
			bank.PlayerAccount.Verify(x => x.WithdrawFromTransaction(10m, It.IsAny<string>()), expectedPaymentCalls);
			bank.ShopAccount.Verify(x => x.DepositFromTransaction(10m, It.IsAny<string>()), expectedPaymentCalls);
			bank.Body.Verify(x => x.Get(stock.Clean.Object, 0, It.IsAny<IEmote>(), true, ItemCanGetIgnore.None), expectedPaymentCalls);
			Assert.AreEqual(before + (contaminateAfterPreview ? 0 : 1), _shop.TransactionRecords.Count());
			CollectionAssert.AreEquivalent(contaminateAfterPreview
				? new[] { stock.Contaminated.Object, stock.Clean.Object }
				: new[] { stock.Contaminated.Object }, _shop.StockedItems(stock.Merchandise).ToList());
			stock.Contaminated.Verify(x => x.SetOwner(It.IsAny<IFrameworkItem>()), Times.Never);
			Assert.AreSame(stock.Contaminated.Object, stock.Temporary.Object.ContainedIn);
			stock.Temporary.Verify(x => x.Delete(), Times.Never);
		}
		finally
		{
			phrasing.SetValue(null, originalPhrasing);
		}
	}

    [TestMethod]
    public void BuyCommodityWeight_SplitsSelectedCommodityStockAndChargesProratedPrice()
    {
        Mock<ISolid> material = RegisterMaterial(1, "Iron");
        Mock<IGameItemProto> proto = RegisterPrototype(12);
        Merchandise merch = new(_shop, "iron", proto.Object, material.Object, null, 20m, 0.5, false, null, null);
        _shop.AddMerchandise(merch);

        Mock<IGameItem> stockItem = CreateCommodityItem(120L, proto.Object, material.Object, 10.0);
        Mock<IGameItem> splitItem = CreateCommodityItem(121L, proto.Object, material.Object, 0.25);
        stockItem.Setup(x => x.GetByWeight(null, 0.25)).Returns(splitItem.Object);
        stockItem.SetupGet(x => x.InInventoryOf).Returns((IBody)null);
        stockItem.SetupGet(x => x.ContainedIn).Returns((IGameItem)null);
        stockItem.SetupGet(x => x.Location).Returns((IRoom)null);
        splitItem.SetupGet(x => x.InInventoryOf).Returns((IBody)null);
        splitItem.SetupGet(x => x.ContainedIn).Returns((IGameItem)null);
        splitItem.SetupGet(x => x.Location).Returns((IRoom)null);

        _shop.AddToStock(null, stockItem.Object, merch);
        var bankActor = CreateBankPaymentActor();

        var canBuy = _shop.CanBuyCommodityWeight(bankActor.Actor.Object, merch, 0.25, bankActor.Payment, [stockItem.Object]);
        var bought = _shop.BuyCommodityWeight(bankActor.Actor.Object, merch, 0.25, bankActor.Payment, [stockItem.Object]).ToList();

        Assert.IsTrue(canBuy.Truth, canBuy.Reason);
        Assert.AreEqual(1, bought.Count);
        Assert.AreSame(splitItem.Object, bought.Single());
        Assert.AreEqual(10m, _shop.TransactionRecords.Last().PretaxValue);
        Assert.AreEqual(10m, _shop.TransactionRecords.Last().NetValue);
        bankActor.PlayerAccount.Verify(x => x.WithdrawFromTransaction(10m, It.IsAny<string>()), Times.Once);
        bankActor.ShopAccount.Verify(x => x.DepositFromTransaction(10m, It.IsAny<string>()), Times.Once);
        bankActor.Body.Verify(x => x.Get(splitItem.Object, 0, It.IsAny<IEmote>(), true, ItemCanGetIgnore.None), Times.Once);
    }

    [TestMethod]
    public void LoseFromStock_PartialCommodity_RecordsWeightLossAndKeepsResidualPileCount()
    {
        var material = RegisterMaterial(1, "Iron");
        var proto = RegisterPrototype(12);
        Merchandise merch = new(_shop, "iron", proto.Object, material.Object, null, 20m, 0.5, false, null, null);
        _shop.AddMerchandise(merch);
        var source = CreateCommodityItem(120L, proto.Object, material.Object, 5.0);
        var split = CreateCommodityItem(121L, proto.Object, material.Object, 1.0);
        _shop.AddToStock(null, source.Object, merch);
        source.Object.GetItemType<ICommodity>().Weight = 4.0;
        var display = new ItemOnDisplayInShop(split.Object, _shop, merch);
        split.Setup(x => x.EffectsOfType<ItemOnDisplayInShop>(It.IsAny<Predicate<ItemOnDisplayInShop>>()))
            .Returns([display]);

        _shop.LoseFromStock(null, split.Object);

        Assert.AreEqual(1, _shop.RecordedStockCount(merch));
        Assert.AreSame(source.Object, _shop.StockedItems(merch).Single());
        Assert.AreEqual(4.0, source.Object.GetItemType<ICommodity>().Weight);
        var loss = _shop.TransactionRecords.Last();
        Assert.AreEqual(ShopTransactionType.StockLoss, loss.TransactionType);
        Assert.AreSame(merch, loss.Merchandise);
        Assert.AreEqual(40m, loss.PretaxValue);
        _shop.LoseFromStock(null, source.Object);
        Assert.AreEqual(0, _shop.RecordedStockCount(merch));
    }

    [TestMethod]
    public void BuyCommodityWeight_WithAnotherDisplayedSplit_DoesNotInventStockTransactions()
    {
        var material = RegisterMaterial(1, "Iron");
        var proto = RegisterPrototype(12);
        Merchandise merch = new(_shop, "iron", proto.Object, material.Object, null, 20m, 0.5, false, null, null);
        _shop.AddMerchandise(merch);
        var source = CreateCommodityItem(120L, proto.Object, material.Object, 5.0);
        var heldSplit = CreateCommodityItem(121L, proto.Object, material.Object, 1.0);
        var boughtSplit = CreateCommodityItem(122L, proto.Object, material.Object, 0.5);
        _shop.AddToStock(null, source.Object, merch);
        source.Object.GetItemType<ICommodity>().Weight = 4.0;
        _shop.RegisterStockItemSplit(source.Object, heldSplit.Object);
        _shop.RegisterStockItemSplit(source.Object, heldSplit.Object);
        Assert.AreEqual(2, _shop.RecordedStockCount(merch));
        Assert.AreEqual(1, _shop.TransactionRecords.Count());
        source.Setup(x => x.GetByWeight(null, 0.5)).Returns(() =>
        {
            source.Object.GetItemType<ICommodity>().Weight -= 0.5;
            _shop.RegisterStockItemSplit(source.Object, boughtSplit.Object);
            return boughtSplit.Object;
        });
        var bankActor = CreateBankPaymentActor();

        var bought = _shop.BuyCommodityWeight(bankActor.Actor.Object, merch, 0.5,
            bankActor.Payment, [source.Object]).ToList();

        Assert.AreSame(boughtSplit.Object, bought.Single());
        Assert.AreEqual(2, _shop.RecordedStockCount(merch));
        CollectionAssert.AreEquivalent(new[] { source.Object, heldSplit.Object }, _shop.StockedItems(merch).ToArray());
        CollectionAssert.AreEqual(new[] { ShopTransactionType.Stock, ShopTransactionType.Sale },
            _shop.TransactionRecords.Select(x => x.TransactionType).ToArray());
        Assert.AreEqual(20m, _shop.TransactionRecords.Last().PretaxValue);
        _shop.LoseFromStock(null, heldSplit.Object);
        Assert.AreEqual(1, _shop.RecordedStockCount(merch));
        Assert.AreEqual(40m, _shop.TransactionRecords.Last().PretaxValue);
    }

    [TestMethod]
    public void RegisterStockItemMerge_RepeatedCommodityPickupDoesNotInventStockLoss()
    {
        var material = RegisterMaterial(1, "Iron");
        var proto = RegisterPrototype(12);
        Merchandise merch = new(_shop, "iron", proto.Object, material.Object, null, 20m, 0.5, false, null, null);
        _shop.AddMerchandise(merch);
        var source = CreateCommodityItem(120L, proto.Object, material.Object, 5.0);
        var first = CreateCommodityItem(121L, proto.Object, material.Object, 1.0);
        var second = CreateCommodityItem(122L, proto.Object, material.Object, 1.0);
        _shop.AddToStock(null, source.Object, merch);
        source.Object.GetItemType<ICommodity>().Weight = 3.0;
        _shop.RegisterStockItemSplit(source.Object, first.Object);
        _shop.RegisterStockItemSplit(source.Object, second.Object);
        Assert.AreEqual(3, _shop.RecordedStockCount(merch));

        first.Object.GetItemType<ICommodity>().Weight = 2.0;
        _shop.RegisterStockItemMerge(first.Object, second.Object);
        _shop.RegisterStockItemMerge(first.Object, second.Object);
        _shop.ReconcileStock(merch);

        Assert.AreEqual(2, _shop.RecordedStockCount(merch));
        CollectionAssert.AreEquivalent(new[] { source.Object, first.Object }, _shop.StockedItems(merch).ToArray());
        Assert.AreEqual(1, _shop.TransactionRecords.Count());
        Assert.AreEqual(ShopTransactionType.Stock, _shop.TransactionRecords.Single().TransactionType);
        Assert.AreEqual(5.0, _shop.StockedItems(merch).Sum(x => x.GetItemType<ICommodity>().Weight));
    }

    [TestMethod]
    public void BuyCommand_CommodityMerchandiseRequiresWeightSyntax()
    {
        Mock<ISolid> material = RegisterMaterial(2, "Copper");
        Mock<IGameItemProto> proto = RegisterPrototype(13);
        Merchandise merch = new(_shop, "copper", proto.Object, material.Object, null, 8m, 0.5, false, null, null);
        _shop.AddMerchandise(merch);
        Mock<IGameItem> stockItem = CreateCommodityItem(122L, proto.Object, material.Object, 5.0);
        _shop.AddToStock(null, stockItem.Object, merch);
        Mock<IOutputHandler> output = new();
        output.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
        Mock<ICharacter> actor = new();
        actor.SetupGet(x => x.Location).Returns(_currentRoom.Object);
        actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
        actor.Setup(x => x.IsAdministrator(It.IsAny<PermissionLevel>())).Returns(false);
        _currentRoom.SetupGet(x => x.Shop).Returns(_shop);

        typeof(EconomyModule)
            .GetMethod("Buy", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!
            .Invoke(null, [actor.Object, "buy copper"]);

        output.Verify(x => x.Send(
            It.Is<string>(text => text.Contains("sold by weight", StringComparison.InvariantCultureIgnoreCase)),
            It.IsAny<bool>(),
            It.IsAny<bool>()), Times.Once);
    }

    [TestMethod]
    public void SaleDeal_ChangesDisplayedBilledAndTransactionPretax()
    {
        Mock<IGameItemProto> proto = RegisterPrototype(30);
        Merchandise merch = new(_shop, "sale-item", proto.Object, 10m, false, null, null);
        _shop.AddMerchandise(merch);
        CreateDeal("sale", ShopDealType.Sale, ShopDealTargetType.Merchandise, -0.1m, merchandiseId: merch.Id);

        Assert.AreEqual(9m, _shop.GetDetailedPriceInfo(null, merch).TotalPrice);
        Assert.AreEqual(9m, _shop.PriceForMerchandise(null, merch, 1));

        Mock<IGameItem> item = CreateStackedItem(300L, 1, proto.Object);
        ITransactionRecord transaction = ExecuteBankPurchase(merch, item);

        Assert.AreEqual(ShopTransactionType.Sale, transaction.TransactionType);
        Assert.AreEqual(9m, transaction.PretaxValue);
        Assert.AreEqual(9m, transaction.NetValue);
    }

    [TestMethod]
    public void VolumeDeal_AppliesOnlyAtThreshold()
    {
        Mock<IGameItemProto> proto = RegisterPrototype(31);
        Merchandise merch = new(_shop, "bulk-item", proto.Object, 10m, false, null, null);
        _shop.AddMerchandise(merch);
        CreateDeal("bulk", ShopDealType.Volume, ShopDealTargetType.Merchandise, -0.2m, minimumQuantity: 10,
            merchandiseId: merch.Id);

        Assert.AreEqual(90m, _shop.PriceForMerchandise(null, merch, 9));
        Assert.AreEqual(80m, _shop.PriceForMerchandise(null, merch, 10));
        Assert.IsTrue(_shop.GetDetailedPriceInfo(null, merch).VolumeDealsExist);
    }

    [TestMethod]
    public void MerchandiseReprice_RejectsOverflowingMultiplier()
    {
        Mock<IGameItemProto> proto = RegisterPrototype(38);
        Merchandise merch = new(_shop, "expensive", proto.Object, decimal.MaxValue / 2.0M, false, null, null);

        Assert.IsFalse(merch.CanReprice(3.0M));
        merch.Reprice(3.0M);

        Assert.AreEqual(decimal.MaxValue / 2.0M, merch.BasePrice);
    }

    [TestMethod]
    public void MerchandiseReprice_AcceptsReductionMultiplier()
    {
        Mock<IGameItemProto> proto = RegisterPrototype(39);
        Merchandise merch = new(_shop, "discounted", proto.Object, 10.0M, false, null, null);

        Assert.IsTrue(merch.CanReprice(0.5M));
        merch.Reprice(0.5M);

        Assert.AreEqual(5.0M, merch.BasePrice);
        Assert.AreEqual(5.0M, merch.AutoReorderPrice);
    }

    [TestMethod]
    public void TagTargetedDeal_OnlyAppliesToMatchingMerchandise()
    {
        Mock<ITag> tag = RegisterTag(1, "Discounted");
        Mock<IGameItemProto> matchingProto = RegisterPrototype(32, tag.Object);
        Mock<IGameItemProto> otherProto = RegisterPrototype(33);
        Merchandise matchingMerch = new(_shop, "tagged", matchingProto.Object, 10m, false, null, null);
        Merchandise otherMerch = new(_shop, "plain", otherProto.Object, 10m, false, null, null);
        _shop.AddMerchandise(matchingMerch);
        _shop.AddMerchandise(otherMerch);
        CreateDeal("tagged sale", ShopDealType.Sale, ShopDealTargetType.ItemTag, -0.5m, tagId: tag.Object.Id);

        Assert.AreEqual(5m, _shop.PriceForMerchandise(null, matchingMerch, 1));
        Assert.AreEqual(10m, _shop.PriceForMerchandise(null, otherMerch, 1));
    }

    [TestMethod]
    public void CumulativeAndNonCumulativeDeals_SelectBestCombination()
    {
        Mock<IGameItemProto> proto = RegisterPrototype(34);
        Merchandise merch = new(_shop, "combo", proto.Object, 100m, false, null, null);
        _shop.AddMerchandise(merch);
        CreateDeal("cum down", ShopDealType.Sale, ShopDealTargetType.Merchandise, -0.1m, isCumulative: true,
            merchandiseId: merch.Id);
        CreateDeal("cum up", ShopDealType.Sale, ShopDealTargetType.Merchandise, 0.05m, isCumulative: true,
            merchandiseId: merch.Id);
        CreateDeal("best", ShopDealType.Sale, ShopDealTargetType.Merchandise, -0.3m, isCumulative: false,
            merchandiseId: merch.Id);
        CreateDeal("worse", ShopDealType.Sale, ShopDealTargetType.Merchandise, -0.2m, isCumulative: false,
            merchandiseId: merch.Id);

        IShopPriceCalculation calculation = _shop.GetPriceCalculation(null, merch, 1);
        Assert.AreEqual(-0.35m, calculation.TotalPriceAdjustmentPercentage);
        Assert.AreEqual(65m, calculation.TotalPrice);
    }

    [TestMethod]
    public void ExpiredDeal_IsIgnored()
    {
        Mock<IGameItemProto> proto = RegisterPrototype(35);
        Merchandise merch = new(_shop, "expired", proto.Object, 10m, false, null, null);
        _shop.AddMerchandise(merch);

        Mock<IShopDeal> expiredDeal = new();
        expiredDeal.SetupGet(x => x.Shop).Returns(_shop);
        expiredDeal.SetupGet(x => x.Name).Returns("expired");
        expiredDeal.SetupGet(x => x.Id).Returns(999L);
        expiredDeal.SetupGet(x => x.FrameworkItemType).Returns("ShopDeal");
        expiredDeal.SetupGet(x => x.DealType).Returns(ShopDealType.Sale);
        expiredDeal.SetupGet(x => x.TargetType).Returns(ShopDealTargetType.Merchandise);
        expiredDeal.SetupGet(x => x.PriceAdjustmentPercentage).Returns(-0.5m);
        expiredDeal.SetupGet(x => x.Applicability).Returns(ShopDealApplicability.Sell);
        expiredDeal.SetupGet(x => x.IsCumulative).Returns(true);
        expiredDeal.SetupGet(x => x.IsExpired).Returns(true);
        expiredDeal.Setup(x => x.AppliesToMerchandise(merch)).Returns(true);
        expiredDeal.Setup(x => x.Applies(merch, It.IsAny<ICharacter>(), It.IsAny<int>(), ShopDealApplicability.Sell,
            It.IsAny<MudDateTime>())).Returns(false);
        _shop.AddDeal(expiredDeal.Object);

        Assert.AreEqual(10m, _shop.PriceForMerchandise(null, merch, 1));
    }

    [TestMethod]
    public void BuySideDeal_AffectsSellToShopWithoutChangingSellPrice()
    {
        Mock<IGameItemProto> proto = RegisterPrototype(36);
        Merchandise merch = new(_shop, "buy-side", proto.Object, 20m, false, null, null);
        _shop.AddMerchandise(merch);
        CreateDeal("preferred seller", ShopDealType.Sale, ShopDealTargetType.Merchandise, 0.5m,
            applicability: ShopDealApplicability.Buy, merchandiseId: merch.Id);

        Assert.AreEqual(20m, _shop.PriceForMerchandise(null, merch, 1));
        Assert.AreEqual(9m, _shop.GetPriceCalculation(null, merch, 1, ShopDealApplicability.Buy).TotalPrice);

        Mock<IGameItem> item = CreateStackedItem(301L, 1, proto.Object);
        Mock<ICharacter> actor = new();
        Mock<IOutputHandler> output = new();
        output.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
        output.Setup(x => x.Send(It.IsAny<IOutput>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
        output.SetupGet(x => x.Perceiver).Returns(actor.Object);
        actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
        actor.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);
        actor.SetupGet(x => x.Location).Returns(_currentRoom.Object);
        actor.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
        Mock<IPaymentMethod> payment = new();
        payment.Setup(x => x.GivePayment(It.IsAny<decimal>()));

        EnableBuyback(merch, actor.Object, item);
        _shop.Sell(actor.Object, merch, payment.Object, item.Object);

        Assert.IsTrue(_shop.HasUnloadedEmployment, "A routine buyback must not create an employment board.");
        ITransactionRecord transaction = _shop.TransactionRecords.Last();
        Assert.AreEqual(ShopTransactionType.Purchase, transaction.TransactionType);
        Assert.AreEqual(-9m, transaction.PretaxValue);
        payment.Verify(x => x.GivePayment(9m), Times.Once);
    }

    [TestMethod]
    public void AdjustedTax_UsesDiscountedPretax()
    {
        Mock<ISalesTax> tax = new();
        tax.Setup(x => x.Applies(It.IsAny<IMerchandise>(), It.IsAny<ICharacter>())).Returns(true);
        tax.Setup(x => x.TaxValue(It.IsAny<IMerchandise>(), It.IsAny<ICharacter>(), It.IsAny<decimal>()))
           .Returns<IMerchandise, ICharacter, decimal>((m, c, saleValue) => saleValue * 0.2m);
        tax.Setup(x => x.TaxValue(It.IsAny<IMerchandise>(), It.IsAny<ICharacter>())).Returns(4m);
        _salesTaxes.Add(tax.Object);

        Mock<IGameItemProto> proto = RegisterPrototype(37);
        Merchandise merch = new(_shop, "taxed", proto.Object, 20m, false, null, null);
        _shop.AddMerchandise(merch);
        CreateDeal("half off", ShopDealType.Sale, ShopDealTargetType.Merchandise, -0.5m, merchandiseId: merch.Id);

        IShopPriceCalculation calculation = _shop.GetPriceCalculation(null, merch, 1);
        Assert.AreEqual(10m, calculation.TotalPretaxPrice);
        Assert.AreEqual(2m, calculation.IncludedTax);
        Assert.AreEqual(12m, calculation.TotalPrice);

        Mock<IGameItem> item = CreateStackedItem(302L, 1, proto.Object);
        ITransactionRecord transaction = ExecuteBankPurchase(merch, item);
        Assert.AreEqual(10m, transaction.PretaxValue);
        Assert.AreEqual(2m, transaction.Tax);
    }

	private (Merchandise Merchandise, Mock<IGameItem> Clean, Mock<IGameItem> Contaminated, Mock<IGameItem> Temporary) CreateMixedSpellStock()
	{
		var proto = RegisterPrototype(42);
		proto.SetupGet(x => x.ShortDescription).Returns("a fixture bag");
		var merchandise = new Merchandise(_shop, "bag", proto.Object, 10m, false, null, null);
		_shop.AddMerchandise(merchandise);
		var contaminated = CreateStackedItem(420, 1, proto.Object);
		var clean = CreateStackedItem(421, 1, proto.Object);
		foreach (var pair in new[] { (Item: contaminated, Keyword: "tainted"), (Item: clean, Keyword: "clean") })
		{
			pair.Item.SetupGet(x => x.DeepItems).Returns([pair.Item.Object]);
			pair.Item.Setup(x => x.HasKeywords(It.IsAny<IEnumerable<string>>(), It.IsAny<IPerceiver>(), true, false))
				.Returns<IEnumerable<string>, IPerceiver, bool, bool>((words, _, _, _) => words.SequenceEqual(["bag"]) || words.SequenceEqual([pair.Keyword]));
			_shop.AddToStock(null, pair.Item.Object, merchandise);
			pair.Item.Invocations.Clear();
		}
		var temporary = new Mock<IGameItem>();
		temporary.SetupGet(x => x.SpellCreationOrigin).Returns(new SpellOwnedItemOrigin(Guid.NewGuid(), SpellLifecycleMode.TemporaryCleanup, DateTime.UnixEpoch.AddMinutes(1)));
		temporary.SetupGet(x => x.ContainedIn).Returns(contaminated.Object);
		// Both hosts entered stock as ordinary goods; the temporary child is placed afterwards.
		contaminated.SetupGet(x => x.DeepItems).Returns([contaminated.Object, temporary.Object]);
		return (merchandise, clean, contaminated, temporary);
	}

    private Mock<IGameItemProto> RegisterPrototype(long id, params ITag[] tags)
    {
        Mock<IGameItemProto> proto = new();
        proto.SetupGet(x => x.Id).Returns(id);
        proto.SetupGet(x => x.Tags).Returns(tags.ToList());
        _registeredProtos[id] = proto.Object;
        return proto;
    }

    private Mock<ITag> RegisterTag(long id, string name)
    {
        Mock<ITag> tag = new();
        tag.SetupGet(x => x.Id).Returns(id);
        tag.SetupGet(x => x.Name).Returns(name);
        tag.SetupGet(x => x.FullName).Returns(name);
        tag.Setup(x => x.IsA(It.IsAny<ITag>())).Returns<ITag>(other => other == tag.Object);
        _tags.Add(tag.Object);
        return tag;
    }

    private Mock<ISolid> RegisterMaterial(long id, string name)
    {
        Mock<ISolid> material = new();
        material.SetupGet(x => x.Id).Returns(id);
        material.SetupGet(x => x.Name).Returns(name);
        material.SetupGet(x => x.MaterialDescription).Returns(name);
        _materials.Setup(x => x.Get(id)).Returns(material.Object);
        return material;
    }

    private Mock<IGameItem> CreateCommodityItem(long id, IGameItemProto prototype, ISolid material, double weight)
    {
        Mock<ICommodity> commodity = new();
        commodity.SetupGet(x => x.Material).Returns(material);
        commodity.SetupProperty(x => x.Weight, weight);
        commodity.SetupGet(x => x.Tag).Returns((ITag)null);
        commodity.SetupGet(x => x.CommodityCharacteristics).Returns(new Dictionary<MudSharp.Form.Characteristics.ICharacteristicDefinition, MudSharp.Form.Characteristics.ICharacteristicValue>());

        Mock<IGameItem> item = CreateStackedItem(id, 1, prototype);
        item.Setup(x => x.GetItemType<ICommodity>()).Returns(commodity.Object);
        item.SetupGet(x => x.DeepItems).Returns(new[] { item.Object });
        item.Setup(x => x.SetOwner(It.IsAny<IFrameworkItem>()));
        return item;
    }

    private IShopDeal CreateDeal(string name, ShopDealType dealType, ShopDealTargetType targetType,
        decimal adjustment, int minimumQuantity = 0, ShopDealApplicability applicability = ShopDealApplicability.Sell,
        bool isCumulative = true, long? merchandiseId = null, long? tagId = null)
    {
        ShopDeal deal = new(new MudSharp.Models.ShopDeal
        {
            Id = _nextDealId++,
            ShopId = _shop.Id,
            Name = name,
            DealType = (int)dealType,
            TargetType = (int)targetType,
            MerchandiseId = merchandiseId,
            TagId = tagId,
            PriceAdjustmentPercentage = adjustment,
            MinimumQuantity = dealType == ShopDealType.Volume ? minimumQuantity : null,
            Applicability = (int)applicability,
            IsCumulative = isCumulative
        }, _shop, _gameworld.Object);
        _shop.AddDeal(deal);
        return deal;
    }

    private Mock<IGameItem> CreateStackedItem(long id, int quantity, IGameItemProto prototype)
    {
        Mock<IGameItem> item = new();
        item.SetupGet(x => x.Id).Returns(id);
        item.SetupGet(x => x.Quantity).Returns(quantity);
        item.SetupGet(x => x.Prototype).Returns(prototype);
        item.Setup(x => x.DropsWhole(It.IsAny<int>())).Returns<int>(q => q >= quantity);
        item.Setup(x => x.Delete());
        item.Setup(x => x.AddEffect(It.IsAny<IEffect>()));
        item.Setup(x => x.RemoveAllEffects<ItemOnDisplayInShop>(It.IsAny<Predicate<ItemOnDisplayInShop>>(), true));
        _items[id] = item.Object;
        return item;
    }

    private ITransactionRecord ExecuteBankPurchase(IMerchandise merchandise, Mock<IGameItem> item, int quantity = 1)
    {
        item.Setup(x => x.Get(null, It.IsAny<int>())).Returns(item.Object);
        item.SetupGet(x => x.InInventoryOf).Returns((IBody)null);
        item.SetupGet(x => x.ContainedIn).Returns((IGameItem)null);
        item.SetupGet(x => x.Location).Returns((IRoom)null);
        _shop.AddToStock(null, item.Object, merchandise);

        var bank = Mock.Of<IBank>();
        Mock<IBankAccount> shopAccount = new();
        shopAccount.SetupGet(x => x.Bank).Returns(bank);
        shopAccount.SetupGet(x => x.Currency).Returns(_currency.Object);
        _shop.BankAccount = shopAccount.Object;
        Mock<IBankAccount> playerAccount = new();
        playerAccount.SetupGet(x => x.Bank).Returns(bank);
        playerAccount.Setup(x => x.CanWithdraw(It.IsAny<decimal>(), It.IsAny<bool>())).Returns((true, string.Empty));
        playerAccount.SetupGet(x => x.Currency).Returns(_currency.Object);
        playerAccount.Setup(x => x.IsAuthorisedPaymentItem(It.IsAny<IBankPaymentItem>())).Returns(true);
        playerAccount.Setup(x => x.MaximumTransactionWithdrawal(It.IsAny<bool>())).Returns(100.0M);
        playerAccount.Setup(x => x.WithdrawFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()));
        shopAccount.Setup(x => x.DepositFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()));

        Mock<IBankPaymentItem> paymentItem = new();
        paymentItem.SetupProperty(x => x.CurrentUsesRemaining, 1);
        paymentItem.SetupProperty(x => x.BankAccount, playerAccount.Object);

        Mock<IBody> body = new();
        body.Setup(x => x.CanGet(It.IsAny<IGameItem>(), 0, ItemCanGetIgnore.None)).Returns(true);
        body.Setup(x => x.Get(It.IsAny<IGameItem>(), 0, It.IsAny<IEmote>(), true, ItemCanGetIgnore.None));
        Mock<IRoom> location = new();
        location.SetupGet(x => x.EventHandlers).Returns(new List<IHandleEvents>());
        location.SetupGet(x => x.Calendars).Returns(new List<ICalendar>());
        location.Setup(x => x.DateTime(It.IsAny<ICalendar>())).Returns(MudDateTime.Never);
        Mock<IOutputHandler> output = new();
        output.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
        output.Setup(x => x.Send(It.IsAny<IOutput>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
        Mock<ICharacter> actor = new();
        actor.SetupGet(x => x.Body).Returns(body.Object);
        actor.SetupGet(x => x.Location).Returns(location.Object);
        actor.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
        actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
        actor.Setup(x => x.HandleEvent(It.IsAny<EventType>(), It.IsAny<object[]>()));
        output.SetupGet(x => x.Perceiver).Returns(actor.Object);

        BankPayment payment = new(actor.Object, paymentItem.Object, _shop);
        _shop.Buy(actor.Object, merchandise, quantity, payment).ToList();
        return _shop.TransactionRecords.Last();
    }

    private (Mock<ICharacter> Actor, BankPayment Payment, Mock<IBody> Body, Mock<IBankAccount> PlayerAccount, Mock<IBankAccount> ShopAccount) CreateBankPaymentActor()
    {
        var bank = Mock.Of<IBank>();
        Mock<IBankAccount> shopAccount = new();
        shopAccount.SetupGet(x => x.Bank).Returns(bank);
        shopAccount.SetupGet(x => x.Currency).Returns(_currency.Object);
        shopAccount.Setup(x => x.DepositFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()));
        _shop.BankAccount = shopAccount.Object;
        Mock<IBankAccount> playerAccount = new();
        playerAccount.SetupGet(x => x.Bank).Returns(bank);
        playerAccount.Setup(x => x.CanWithdraw(It.IsAny<decimal>(), It.IsAny<bool>())).Returns((true, string.Empty));
        playerAccount.SetupGet(x => x.Currency).Returns(_currency.Object);
        playerAccount.Setup(x => x.IsAuthorisedPaymentItem(It.IsAny<IBankPaymentItem>())).Returns(true);
        playerAccount.Setup(x => x.MaximumTransactionWithdrawal(It.IsAny<bool>())).Returns(100m);
        playerAccount.Setup(x => x.WithdrawFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()));

        Mock<IBankPaymentItem> paymentItem = new();
        paymentItem.SetupProperty(x => x.CurrentUsesRemaining, 1);
        paymentItem.SetupProperty(x => x.BankAccount, playerAccount.Object);

        Mock<IBody> body = new();
        body.Setup(x => x.CanGet(It.IsAny<IGameItem>(), 0, ItemCanGetIgnore.None)).Returns(true);
        body.Setup(x => x.Get(It.IsAny<IGameItem>(), 0, It.IsAny<IEmote>(), true, ItemCanGetIgnore.None));
        Mock<IRoom> location = new();
        location.SetupGet(x => x.EventHandlers).Returns(new List<IHandleEvents>());
        location.SetupGet(x => x.Calendars).Returns(new List<ICalendar>());
        location.Setup(x => x.DateTime(It.IsAny<ICalendar>())).Returns(MudDateTime.Never);
        Mock<IOutputHandler> output = new();
        output.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
        output.Setup(x => x.Send(It.IsAny<IOutput>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
        Mock<ICharacter> actor = new();
        actor.SetupGet(x => x.Body).Returns(body.Object);
        actor.SetupGet(x => x.Location).Returns(location.Object);
        actor.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
        actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
        actor.Setup(x => x.HandleEvent(It.IsAny<EventType>(), It.IsAny<object[]>()));
        output.SetupGet(x => x.Perceiver).Returns(actor.Object);

        return (actor, new BankPayment(actor.Object, paymentItem.Object, _shop), body, playerAccount, shopAccount);
    }

    private class TestShop : PermanentShop
    {
#nullable enable annotations
        public IEnumerable<ICurrencyPile>? CashPiles { get; set; }
#nullable restore annotations
        public override IEnumerable<ICurrencyPile> GetCurrencyPilesForShop() => CashPiles ?? base.GetCurrencyPilesForShop();
        public int RecordedStockCount(IMerchandise merchandise) => _stockedMerchandiseCounts[merchandise];
        public void ReconcileStock(IMerchandise merchandise) => RecalculateStockedItems(merchandise, 0);
        public IEnumerable<IRoom> CurrentLocationsOverride { get; set; } = Enumerable.Empty<IRoom>();
        public TestShop(MudSharp.Models.Shop model, IFuturemud gameworld) : base(model, gameworld) { }
        protected override void Save(MudSharp.Models.Shop dbitem) { }
        public bool CashCheckoutReady { get; set; } = true;
        public override bool IsReadyToDoBusiness => CashCheckoutReady;
        public override IEnumerable<IRoom> CurrentLocations => CurrentLocationsOverride;
        public override IEnumerable<IGameItem> DoAutoRestockForMerchandise(IMerchandise merchandise, List<(IGameItem Item, IGameItem Container)> purchasedItems = null)
        {
            return Enumerable.Empty<IGameItem>();
        }

        public override IEnumerable<IGameItem> DoAutostockForMerchandise(IMerchandise merchandise)
        {
            return Enumerable.Empty<IGameItem>();
        }

        public override void SortItemToStorePhysicalLocation(IGameItem item, IMerchandise merchandise, IGameItem container) { }
        public override IEnumerable<IGameItem> StockedItems(IMerchandise merchandise)
        {
            return _stockedMerchandise[merchandise].Select(id => Gameworld.TryGetItem(id, true)).Where(x => x != null)!;
        }
        public override IEnumerable<IGameItem> AllStockedItems => _stockedMerchandise.SelectMany(x => x.Value).Select(id => Gameworld.TryGetItem(id, true)).Where(x => x != null)!;
    }
}
