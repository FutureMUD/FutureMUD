#nullable enable

using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Payment;
using MudSharp.Economy.Shops;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.TimeAndDate;

namespace MudSharp_Unit_Tests;

public partial class ShopTests
{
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
	[DataRow(0)]
	[DataRow(500)]
	[DataRow(1000)]
	public void BuyCommodityWeight_DeferredCreditOnlyChargesForReleasedStock(int released)
	{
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
			credit.Verify(x => x.ChargeAccount(21M * released / 1000M), Times.Once);
			_zone.Verify(x => x.ReportSalesTaxCollected(_shop, released / 1000M), Times.Once);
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
	public void BuyCommodityWeight_FractionalRate_BankRoundTripPreservesTheBuybackSpread()
	{
		var line = CreateTaxedCommodity(1.9M);
		_salesTaxes.Clear();
		var bank = CreateBankPaymentActor();
		var actor = bank.Actor.Object;
		bank.Actor.SetupGet(x => x.Account.Culture).Returns(System.Globalization.CultureInfo.InvariantCulture);
		bank.Actor.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);
		bank.ShopAccount.Setup(x => x.MaximumTransactionWithdrawal(It.IsAny<bool>())).Returns(100M);
		bank.ShopAccount.Setup(x => x.CanWithdraw(It.IsAny<decimal>(), It.IsAny<bool>())).Returns((true, string.Empty));
		var parcel = CreateCommodityItem(684, line.Item, line.CommodityMaterial, 10000.0);
		parcel.Setup(x => x.GetByWeight(null, 10000.0)).Returns(parcel.Object);
		EnableBuyback(line, actor, parcel);
		Assert.IsTrue(line.BuildingCommand(actor, new StringStack("buymarkdown 90%")));
		_shop.AddToStock(null, parcel.Object, line);

		var bought = _shop.BuyCommodityWeight(actor, line, 10000.0, bank.Payment, [parcel.Object]).Single();
		Assert.AreSame(parcel.Object, bought);
		var paid = _shop.TransactionRecords.Last().PretaxValue;
		Assert.AreEqual(20M, paid);
		_shop.Sell(actor, line, bank.Payment, bought);
		Assert.AreEqual(-17.1M, _shop.TransactionRecords.Last().PretaxValue);
		bank.PlayerAccount.Verify(x => x.WithdrawFromTransaction(20M, It.IsAny<string>()), Times.Once);
		bank.PlayerAccount.Verify(x => x.DepositFromTransaction(17.1M, It.IsAny<string>()), Times.Once);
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
