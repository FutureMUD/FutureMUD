#nullable enable

using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Payment;
using MudSharp.Economy.Shops;
using MudSharp.Economy.Tax;
using MudSharp.Framework;
using MudSharp.Framework.Units;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.TimeAndDate;

namespace MudSharp_Unit_Tests;

public partial class ShopTests
{
	[TestMethod]
	[DataRow(500)]
	[DataRow(1000)]
	[DataRow(1500)]
	public void MarketLotPreview_UsesNativePricesWithoutSellingOrCollectingTax(int weight)
	{
		_currency.SetupGet(x => x.Coins).Returns([Mock.Of<ICoin>(x => x.Value == 1M && x.UseForChange)]);
		var line = CreateTaxedCommodity(12M);
		var stock = CreateCommodityItem(683, line.Item, line.CommodityMaterial, 2000.0);
		_shop.AddToStock(null, stock.Object, line);
		var actor = CreateBankPaymentActor().Actor.Object;
		var expected = _shop.PriceForMerchandiseWeight(actor, line, weight);
		var transactions = _shop.TransactionRecords.Count();
		var quote = _shop.PreviewMarketLot(actor, line, weight, ShopDealApplicability.Sell, [stock.Object]);
		Assert.AreEqual(expected, quote.TotalPrice);
		Assert.AreEqual(2000.0, stock.Object.GetItemType<ICommodity>().Weight);
		Assert.AreEqual(transactions, _shop.TransactionRecords.Count());
		_zone.Verify(x => x.ReportSalesTaxCollected(_shop, It.IsAny<decimal>()), Times.Never);
	}

	[TestMethod]
	public void MarketLotPreview_BuybackUsesBuyDirectionWithoutPosting()
	{
		var line = CreateTaxedCommodity(12M);
		var actor = CreateBankPaymentActor().Actor.Object;
		var stock = CreateCommodityItem(683, line.Item, line.CommodityMaterial, 1000.0);
		var method = typeof(Shop).GetMethod("BuybackPriceForItem",
			System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
		var expected = ((decimal Price, decimal Tax, decimal Pretax))method.Invoke(_shop,
			[actor, line, stock.Object, 1M])!;
		var transactions = _shop.TransactionRecords.Count();
		var quote = _shop.PreviewMarketLot(actor, line, 1000, ShopDealApplicability.Buy);
		Assert.AreEqual(expected.Price, quote.TotalPrice);
		Assert.AreEqual(transactions, _shop.TransactionRecords.Count());
		_zone.Verify(x => x.ReportSalesTaxCollected(_shop, It.IsAny<decimal>()), Times.Never);
	}

	[TestMethod]
	public void Preview_WeighedSale_QuotesPayableTotalWithoutTakingStock()
	{
		_currency.SetupGet(x => x.Coins).Returns([Mock.Of<ICoin>(x => x.Value == 1M && x.UseForChange)]);
		var line = CreateTaxedCommodity(12M);
		var stock = CreateCommodityItem(683, line.Item, line.CommodityMaterial, 1000.0);
		_shop.AddToStock(null, stock.Object, line);
		var actor = CreateBankPaymentActor().Actor;
		actor.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);
		actor.SetupGet(x => x.Location).Returns(_currentRoom.Object);
		_currentRoom.SetupGet(x => x.Shop).Returns(_shop);
		var units = new Mock<IUnitManager>();
		var valid = true;
		units.Setup(x => x.GetBaseUnits("500g", UnitType.Mass, out valid)).Returns(500.0);
		units.Setup(x => x.DescribeExact(500.0, UnitType.Mass, actor.Object)).Returns("500 g");
		_gameworld.SetupGet(x => x.UnitManager).Returns(units.Object);
		typeof(EconomyModule).GetMethod("Preview", System.Reflection.BindingFlags.Static |
			System.Reflection.BindingFlags.NonPublic)!.Invoke(null, [actor.Object, "preview 500g grain"]);
		Mock.Get(actor.Object.OutputHandler).Verify(x => x.Send(It.Is<string>(text =>
			text.StripANSIColour().Contains("would be 7.")), It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
		Assert.AreEqual(1000.0, stock.Object.GetItemType<ICommodity>().Weight);
		_zone.Verify(x => x.ReportSalesTaxCollected(_shop, It.IsAny<decimal>()), Times.Never);
	}

	[TestMethod]
	[DataRow(310, 4, 0)]
	[DataRow(500, 6, 1)]
	[DataRow(1500, 18, 2)]
	public void BuyCommodityWeight_ChangeCoins_QuotePaymentAndTaxAgree(int weight, int pretax, int tax)
	{
		_currency.SetupGet(x => x.Coins).Returns([
			Mock.Of<ICoin>(x => x.Value == 1M && x.UseForChange),
			Mock.Of<ICoin>(x => x.Value == 0.1M && !x.UseForChange)
		]);
		var line = CreateTaxedCommodity(12M);
		var bank = CreateBankPaymentActor();
		var stock = CreateCommodityItem(683, line.Item, line.CommodityMaterial, weight);
		_shop.AddToStock(null, stock.Object, line);
		var price = _shop.PriceForMerchandiseWeight(bank.Actor.Object, line, weight);
		Assert.AreEqual((decimal)(pretax + tax), price);
		Assert.AreSame(stock.Object, _shop.BuyCommodityWeight(bank.Actor.Object, line, weight, bank.Payment,
			[stock.Object]).Single());
		var sale = _shop.TransactionRecords.Last();
		Assert.AreEqual((decimal)pretax, sale.PretaxValue);
		Assert.AreEqual((decimal)tax, sale.Tax);
		bank.PlayerAccount.Verify(x => x.WithdrawFromTransaction(price, It.IsAny<string>()), Times.Once);
		bank.ShopAccount.Verify(x => x.DepositFromTransaction(price, It.IsAny<string>()), Times.Once);
		_zone.Verify(x => x.ReportSalesTaxCollected(_shop, sale.Tax), Times.Once);
	}

	[TestMethod]
	[DataRow("vat")]
	[DataRow("flat")]
	public void SalesTax_LineLimits_RoundTripAndApplyAfterWeighing(string type)
	{
		using var scope = new InMemoryDatabaseTestScope();
		_zone.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);
		_currency.SetupGet(x => x.Coins).Returns([Mock.Of<ICoin>(x => x.Value == 1M && x.UseForChange)]);
		var valid = true;
		_currency.Setup(x => x.GetBaseCurrency("1c", out valid)).Returns(1M);
		_currency.Setup(x => x.GetBaseCurrency("2c", out valid)).Returns(2M);
		_currency.Setup(x => x.GetBaseCurrency("5c", out valid)).Returns(5M);
		_currency.Setup(x => x.GetBaseCurrency("half", out valid)).Returns(0.5M);
		var row = new MudSharp.Models.EconomicZoneTax
		{
			Id = 45, TaxType = type, Name = "Duty", MerchantDescription = "Retail duty",
			Definition = "<Tax><Rate>0.05</Rate><ExemptTags /></Tax>"
		};
		var rule = TaxFactory.LoadSalesTax(row, _zone.Object);
		Assert.AreEqual(0M, rule.MinimumTax);
		var actor = CreateBankPaymentActor().Actor.Object;
		Assert.IsFalse(rule.BuildingCommand(actor, new StringStack("minimum half")));
		Assert.IsTrue(rule.BuildingCommand(actor, new StringStack("minimum 1c")));
		Assert.IsTrue(rule.BuildingCommand(actor, new StringStack("increment 2c")));
		Assert.IsTrue(rule.BuildingCommand(actor, new StringStack("threshold 5c")));
		using (new FMDB())
		{
			FMDB.Context.EconomicZoneTaxes.Add(row);
			rule.Save();
			FMDB.Context.SaveChanges();
		}
		var reloaded = TaxFactory.LoadSalesTax(row, _zone.Object);
		Assert.AreEqual(1M, reloaded.MinimumTax);
		Assert.AreEqual(2M, reloaded.TaxIncrement);
		Assert.AreEqual(5M, reloaded.MinimumPrice);
		var line = CreateTaxedCommodity(10M);
		_salesTaxes.Clear();
		_salesTaxes.Add(reloaded);
		Assert.AreEqual(4M, _shop.PriceForMerchandiseWeight(actor, line, 400));
		Assert.AreEqual(7M, _shop.PriceForMerchandiseWeight(actor, line, 500));
		Assert.AreEqual(type == "vat" ? 64M : 62M, _shop.PriceForMerchandiseWeight(actor, line, 6000));
		Assert.IsTrue(reloaded.BuildingCommand(actor, new StringStack("minimum off")));
		Assert.AreEqual(5M, _shop.PriceForMerchandiseWeight(actor, line, 500));
	}

	private Merchandise CreateTaxedCommodity(decimal price)
	{
		var material = RegisterMaterial(681, "milled grain");
		var proto = RegisterPrototype(682);
		var line = new Merchandise(_shop, "grain", proto.Object, material.Object, null, price, 1000.0, false, null, null);
		_shop.AddMerchandise(line);
		var tax = new Mock<ISalesTax>();
		tax.Setup(x => x.Applies(line, It.IsAny<ICharacter>())).Returns(true);
		tax.Setup(x => x.TaxValue(line, It.IsAny<ICharacter>(), It.IsAny<decimal>()))
			.Returns<IMerchandise, ICharacter, decimal>((_, _, amount) => amount * 0.05M);
		_salesTaxes.Add(tax.Object);
		return line;
	}

	[TestMethod]
	[DataRow(8, 0)]
	[DataRow(10, 1)]
	[DataRow(12, 1)]
	[DataRow(20, 1)]
	public void PriceForMerchandiseWeight_TaxOnPricingUnit_MatchesListingAndProratesFractions(int price, int tax)
	{
		var line = CreateTaxedCommodity(price);
		var actor = CreateBankPaymentActor().Actor.Object;
		var listing = _shop.GetPriceCalculation(actor, line, 1);

		Assert.AreEqual((decimal)tax, listing.UnitTax);
		Assert.AreEqual(listing.TotalPrice, _shop.PriceForMerchandiseWeight(actor, line, 1000.0));
		Assert.AreEqual(listing.TotalPrice / 2M, _shop.PriceForMerchandiseWeight(actor, line, 500.0));
		Assert.AreEqual(listing.TotalPrice * 3M, _shop.PriceForMerchandiseWeight(actor, line, 3000.0));
	}

	[TestMethod]
	public void PriceForMerchandiseWeight_FractionalUnitQuote_UsesListedRateWithoutRoundingWeight()
	{
		var line = CreateTaxedCommodity(12.75M);
		var actor = CreateBankPaymentActor().Actor.Object;
		var listing = _shop.GetPriceCalculation(actor, line, 1);

		Assert.AreEqual(14M, listing.TotalPrice);
		Assert.AreEqual(0M, listing.TotalPriceAdjustmentPercentage, "Currency rounding is not a shop deal.");
		Assert.AreEqual(listing.TotalPrice, _shop.PriceForMerchandiseWeight(actor, line, 1000.0));
		Assert.AreEqual(7M, _shop.PriceForMerchandiseWeight(actor, line, 500.0));
	}

	[TestMethod]
	[DataRow(0, false)]
	[DataRow(500, false)]
	[DataRow(1000, false)]
	[DataRow(500, true)]
	public void BuyCommodityWeight_DeferredCreditOnlyChargesForReleasedStock(int released, bool useCoins)
	{
		if (useCoins)
			_currency.SetupGet(x => x.Coins).Returns([Mock.Of<ICoin>(x => x.Value == 1M && x.UseForChange)]);
		var partial = released > 0;
		var line = CreateTaxedCommodity(20M);
		var buyer = CreateBankPaymentActor().Actor.Object;
		var credit = new Mock<ILineOfCreditAccount>();
		credit.Setup(x => x.IsAccountOwner(buyer)).Returns(true);
		var payment = new LineOfCreditPayment(buyer, credit.Object);
		var stock = CreateCommodityItem(683, line.Item, line.CommodityMaterial, 1000.0);
		var bin = Mock.Of<IGameItem>();
		stock.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		stock.Setup(x => x.Get(null!)).Returns(() =>
		{
			stock.SetupGet(x => x.Location).Returns((IRoom)null!);
			stock.SetupGet(x => x.ContainedIn).Returns(bin);
			return stock.Object;
		});
		_shop.AddToStock(null, stock.Object, line);
		var available = CreateCommodityItem(684, line.Item, line.CommodityMaterial, released);
		if (partial) _shop.AddToStock(null, available.Object, line);
		var bought = _shop.BuyCommodityWeight(buyer, line, 1000.0 + released, payment,
			partial ? [stock.Object, available.Object] : [stock.Object]).ToList();
		Assert.AreSame(bin, stock.Object.ContainedIn);
		stock.Verify(x => x.Get(null!), Times.Once);
		stock.Verify(x => x.SetOwner(buyer), Times.Never);
		credit.Verify(x => x.ChargeAccount(It.IsAny<decimal>()), partial ? Times.Once() : Times.Never());
		if (partial)
		{
			Assert.AreSame(available.Object, bought.Single());
			var tax = useCoins ? 1M : released / 1000M;
			credit.Verify(x => x.ChargeAccount(20M * released / 1000M + tax), Times.Once);
			_zone.Verify(x => x.ReportSalesTaxCollected(_shop, tax), Times.Once);
			Assert.AreEqual(20M * released / 1000M, _shop.TransactionRecords.Last().PretaxValue);
		}
		else
		{
			Assert.IsEmpty(bought);
			_zone.Verify(x => x.ReportSalesTaxCollected(_shop, It.IsAny<decimal>()), Times.Never);
			Assert.IsFalse(_shop.TransactionRecords.Any(x => x.TransactionType == ShopTransactionType.Sale));
		}
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void BuyCommodityWeight_RemovalCallbackKeepsItsContainerAndForcesReconciliation(bool exact)
	{
		var line = CreateTaxedCommodity(2M);
		var bank = CreateBankPaymentActor();
		var stock = CreateCommodityItem(683, line.Item, line.CommodityMaterial, 1000.0);
		var destination = Mock.Of<IGameItem>();
		stock.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		stock.Setup(x => x.Get(null!)).Returns(() =>
		{
			stock.SetupGet(x => x.Location).Returns((IRoom)null!);
			stock.SetupGet(x => x.ContainedIn).Returns(destination);
			return stock.Object;
		});
		_shop.AddToStock(null, stock.Object, line);
		var payment = new Mock<IShopCheckoutPayment>();
		payment.SetupGet(x => x.PreservePurchasedItemIdentity).Returns(exact);
		payment.SetupGet(x => x.Currency).Returns(_currency.Object);
		payment.Setup(x => x.AccessibleMoneyForPayment()).Returns(50M);
		payment.Setup(x => x.TryTakePayment(2M)).Returns(true);
		var goods = _shop.BuyCommodityWeight(bank.Actor.Object, line, 1000.0, payment.Object, [stock.Object]);
		Assert.IsFalse(goods.Any());
		Assert.AreSame(destination, stock.Object.ContainedIn);
		payment.Verify(x => x.TryTakePayment(2M), Times.Once);
		stock.Verify(x => x.Get(null!), Times.Once);
		stock.Verify(x => x.SetOwner(bank.Actor.Object), Times.Never);
		bank.Body.Verify(x => x.GetWithoutMerge(stock.Object, true, true), Times.Never);
		_gameworld.Verify(x => x.DebugMessage(It.Is<string>(s => s.Contains("Interrupted paid sale"))), Times.Once);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void BuyCommodityWeight_FractionalRate_BankRoundTripPreservesTheBuybackSpread(bool premium)
	{
		var line = CreateTaxedCommodity(premium ? 0.5M : 1.9M);
		_salesTaxes.Clear();
		var bank = CreateBankPaymentActor();
		var actor = bank.Actor.Object;
		bank.Actor.SetupGet(x => x.Account.Culture).Returns(System.Globalization.CultureInfo.InvariantCulture);
		bank.Actor.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);
		bank.ShopAccount.Setup(x => x.MaximumTransactionWithdrawal(It.IsAny<bool>())).Returns(100M);
		bank.ShopAccount.Setup(x => x.CanWithdraw(It.IsAny<decimal>(), It.IsAny<bool>())).Returns((true, string.Empty));
		var parcel = CreateCommodityItem(684, line.Item, line.CommodityMaterial, 10000.0);
		parcel.Setup(x => x.GetByWeight(null, 10000.0)).Returns(parcel.Object);
		if (premium)
		{
			_gameworld.Setup(x => x.GetStaticBool("AppraisalEnabled")).Returns(true);
			_gameworld.Setup(x => x.GetStaticBool("HagglingEnabled")).Returns(false);
			_gameworld.Setup(x => x.GetStaticDecimal("HaggleMinimumSpread")).Returns(0.1M);
			_gameworld.Setup(x => x.GetStaticConfiguration("AppraisalRules"))
				.Returns($"<Appraisal><Shop id='{_shop.Id}'/></Appraisal>");
			parcel.SetupGet(x => x.Quality).Returns(ItemQuality.VeryGood);
		}
		EnableBuyback(line, actor, parcel);
		Assert.IsTrue(line.BuildingCommand(actor, new StringStack("buymarkdown 90%")));
		_shop.AddToStock(null, parcel.Object, line);

		var bought = _shop.BuyCommodityWeight(actor, line, 10000.0, bank.Payment, [parcel.Object]).Single();
		Assert.AreSame(parcel.Object, bought);
		var paid = _shop.TransactionRecords.Last().PretaxValue;
		var buyback = premium ? 4.5M : 17.1M;
		Assert.AreEqual(premium ? 5M : 20M, paid);
		_shop.Sell(actor, line, bank.Payment, bought);
		Assert.AreEqual(-buyback, _shop.TransactionRecords.Last().PretaxValue);
		bank.PlayerAccount.Verify(x => x.WithdrawFromTransaction(paid, It.IsAny<string>()), Times.Once);
		bank.PlayerAccount.Verify(x => x.DepositFromTransaction(buyback, It.IsAny<string>()), Times.Once);
	}

	[TestMethod]
	public void PriceForMerchandiseWeight_SubunitRate_DoesNotGiveAwayBulkGoods()
	{
		var line = CreateTaxedCommodity(0.25M);
		var actor = CreateBankPaymentActor().Actor.Object;
		Assert.AreEqual(1M, _shop.PriceForMerchandiseWeight(actor, line, 4000.0));
	}

	[TestMethod]
	public void PriceForMerchandiseWeight_VolumeDeal_OnlyChecksTheRequestedQuantity()
	{
		var line = CreateTaxedCommodity(12M);
		var actor = CreateBankPaymentActor().Actor.Object;
		var deal = new Mock<IShopDeal>();
		deal.SetupGet(x => x.DealType).Returns(ShopDealType.Volume);
		deal.SetupGet(x => x.MinimumQuantity).Returns(5);
		_shop.AddDeal(deal.Object);

		Assert.AreEqual(19.5M, _shop.PriceForMerchandiseWeight(actor, line, 1500.0));

		deal.Verify(x => x.Applies(line, actor, 2, ShopDealApplicability.Sell, It.IsAny<MudDateTime>()), Times.Once);
		deal.Verify(x => x.Applies(line, actor, 5, ShopDealApplicability.Sell, It.IsAny<MudDateTime>()), Times.Never);
	}

	[TestMethod]
	public void BuyCommodityWeight_DiscountedPartialUnits_ChargesAndRecordsProratedPriceAndTax()
	{
		var line = CreateTaxedCommodity(24M);
		CreateDeal("bulk", ShopDealType.Volume, ShopDealTargetType.Merchandise, -0.5M, minimumQuantity: 2,
			merchandiseId: line.Id);
		var stock = CreateCommodityItem(683, line.Item, line.CommodityMaterial, 3000.0);
		var split = CreateCommodityItem(684, line.Item, line.CommodityMaterial, 1500.0);
		stock.Setup(x => x.GetByWeight(null, 1500.0)).Returns(split.Object);
		_shop.AddToStock(null, stock.Object, line);
		var bank = CreateBankPaymentActor();

		var bought = _shop.BuyCommodityWeight(bank.Actor.Object, line, 1500.0, bank.Payment, [stock.Object]).Single();

		Assert.AreSame(split.Object, bought);
		var sale = _shop.TransactionRecords.Last();
		Assert.AreEqual(18M, sale.PretaxValue);
		Assert.AreEqual(1.5M, sale.Tax);
		bank.PlayerAccount.Verify(x => x.WithdrawFromTransaction(19.5M, It.IsAny<string>()), Times.Once);
		bank.ShopAccount.Verify(x => x.DepositFromTransaction(19.5M, It.IsAny<string>()), Times.Once);
	}
}
