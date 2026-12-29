using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Economy.Appraisal;
using MudSharp.Economy.Commerce;
using MudSharp.Economy.Shops;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.RPG.Checks;

#nullable enable

namespace MudSharp_Unit_Tests;

public partial class ShopTests
{
	[TestMethod]
	public void CommissionSale_DisclosedFinishSettlesAtActualGradeAndCannotBeReported()
	{
		var proto = RegisterPrototype(795);
		var line = new Merchandise(_shop, "sample cloth", proto.Object, 100M, false, null, null);
		_shop.AddMerchandise(line);
		var item = CreateStackedItem(796, 1, proto.Object);
		var bank = CreateBankPaymentActor();
		bank.Actor.SetupGet(x => x.Id).Returns(121);
		bank.Actor.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);
		bank.Body.SetupGet(x => x.HeldItems).Returns([item.Object]);
		var seller = bank.Actor.Object;
		EnableBuyback(line, seller, item);
		item.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);
		item.SetupGet(x => x.Quality).Returns(ItemQuality.Standard);
		var claim = new FalseQuality(item.Object, 121, ItemQuality.VeryGood, Difficulty.Normal, null, null);
		item.Setup(x => x.EffectsOfType<FalseQuality>(null)).Returns([claim]);

		Assert.Throws<CommercialRefusal>(() => CommercialDesk.ReadConsignmentSale(seller, new StringStack("#796 disclosed")));
		_gameworld.Setup(x => x.GetStaticBool("AppraisalEnabled")).Returns(true);
		_gameworld.Setup(x => x.GetStaticConfiguration("AppraisalRules"))
			.Returns($"<Appraisal><Shop id='{_shop.Id}' inspection='100' refuse='true'/></Appraisal>");
		Assert.Throws<CommercialRefusal>(() => CommercialDesk.ReadConsignmentSale(seller, new StringStack("#796 undisclosed")));
		var plain = CommercialDesk.ReadConsignmentSale(seller, new StringStack("#796"));
		var refused = _shop.CheckConsignment(seller, plain.Item, line, plain.Disclosed, out _, out _);
		Assert.IsFalse(refused.Truth);
		StringAssert.Contains(refused.Reason, "inspection");
		Assert.IsNull(claim.Sale);

		var sale = CommercialDesk.ReadConsignmentSale(seller, new StringStack("#796 disclosed"));
		var result = _shop.CheckConsignment(seller, sale.Item, line, sale.Disclosed, out var quote, out var informed);
		Assert.IsTrue(result.Truth, result.Reason);
		Assert.AreEqual(30M, quote.Price);
		Assert.IsTrue(informed);
		Assert.IsNull(claim.Sale);
		_shop.RecordConsignment(seller, sale.Item, line, quote, informed);
		Assert.AreEqual(-30M, _shop.TransactionRecords.Last().PretaxValue);
		var evidence = claim.Sale!;
		Assert.IsTrue(evidence.Disclosed);
		Assert.IsTrue(evidence.Knew);
		Assert.IsFalse(CommercialDiscovery.Eligible(evidence, 122, _shop.Id));
	}

	[TestMethod]
	public void CommissionPurchase_SkipsWoundedStockBeforePaymentAndRejectsSealedGoods()
	{
		var proto = RegisterPrototype(791);
		var line = new Merchandise(_shop, "test goods", proto.Object, 10M, true, null, null);
		_shop.AddMerchandise(line);
		var wounded = CreateStackedItem(792, 1, proto.Object);
		var intact = CreateStackedItem(793, 1, proto.Object);
		foreach (var item in new[] { wounded, intact })
		{
			item.SetupGet(x => x.Condition).Returns(1.0);
			item.SetupGet(x => x.DamageCondition).Returns(1.0);
			_shop.AddToStock(null, item.Object, line);
		}

		wounded.SetupGet(x => x.DamageCondition).Returns(0.5);
		Assert.AreSame(intact.Object, CommercialBoard.PurchaseStock(line).Single());
		intact.SetupGet(x => x.IsInProtectedCustody).Returns(true);
		Assert.IsEmpty(CommercialBoard.PurchaseStock(line));
		var buyer = CreateBankPaymentActor();
		var check = _shop.CanBuyExact(buyer.Actor.Object, line, 1, buyer.Payment, [intact.Object]);
		Assert.IsFalse(check.Truth);
		StringAssert.Contains(check.Reason, "custody");
		Assert.AreEqual(2, _shop.StockedItems(line).Count());
	}

	[TestMethod]
	public void CommissionPurchase_SealedCommodityCannotBeSoldByExactWeight()
	{
		var line = CreateTaxedCommodity(12M);
		var stock = CreateCommodityItem(683, line.Item, line.CommodityMaterial, 1000.0);
		_shop.AddToStock(null, stock.Object, line);
		var buyer = CreateBankPaymentActor();
		stock.SetupGet(x => x.IsInProtectedCustody).Returns(true);
		var check = _shop.CanBuyCommodityWeight(buyer.Actor.Object, line, 500.0, buyer.Payment, [stock.Object]);
		Assert.IsFalse(check.Truth);
		StringAssert.Contains(check.Reason, "custody");
		Assert.IsEmpty(CommercialBoard.PurchaseStock(line));
		Assert.AreSame(stock.Object, _shop.StockedItems(line).Single());
	}
}
