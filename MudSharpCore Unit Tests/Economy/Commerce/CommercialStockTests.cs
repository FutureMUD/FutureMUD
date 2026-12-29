using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Economy.Commerce;
using MudSharp.Economy.Shops;

#nullable enable

namespace MudSharp_Unit_Tests;

public partial class ShopTests
{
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
