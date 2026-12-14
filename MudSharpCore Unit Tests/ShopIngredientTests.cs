using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Economy;
using MudSharp.Framework;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Payment;
using MudSharp.Economy.Shops;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.Work.Crafts.Inputs;

#nullable enable

namespace MudSharp_Unit_Tests;

public partial class ShopTests
{
	private static void EnableBuyback(Merchandise line, ICharacter seller, Mock<IGameItem> goods)
	{
		Assert.IsTrue(line.BuildingCommand(seller, new StringStack("willbuy")));
		goods.SetupGet(x => x.Condition).Returns(1.0);
		goods.SetupGet(x => x.DamageCondition).Returns(1.0);
	}

	private Merchandise BuyingLine(IGameItemProto proto, int maximum = 3, bool willBuy = true, decimal buyModifier = 0.5M)
	{
		var line = new Merchandise(new MudSharp.Models.Merchandise
		{
			Id = 771,
			Name = "moonleaf",
			ListDescription = "a decorative moonleaf preparation parcel",
			ItemProtoId = proto.Id,
			BasePrice = 4M,
			BaseBuyModifier = buyModifier,
			MaximumStockLevelsToBuy = maximum,
			MinimumConditionToBuy = 0.8,
			WillBuy = willBuy,
			WillSell = false
		}, _shop, _gameworld.Object);
		_shop.AddMerchandise(line);
		return line;
	}

	[TestMethod]
	public void ShopIngredients_PurchasedMaterialsAreNotOfferedToCustomersOrVirtualShoppers()
	{
		var proto = RegisterPrototype(770);
		var input = BuyingLine(proto.Object);
		var item = CreateStackedItem(772, 2, proto.Object);
		var bank = CreateBankPaymentActor();
		var display = new ItemOnDisplayInShop(item.Object, _shop, input);
		item.Setup(x => x.EffectsOfType<ItemOnDisplayInShop>()).Returns([display]);
		_shop.AddToStock(null, item.Object, input);

		Assert.AreEqual(2, _shop.RecordedStockCount(input));
		Assert.IsEmpty(_shop.StockedMerchandise);
		Assert.IsEmpty(_shop.AllMerchandiseForVirtualShoppers);
		Assert.IsFalse(_shop.CanBuy(bank.Actor.Object, input, 1, bank.Payment).Truth);
		Assert.IsFalse(_shop.CanBuyExact(bank.Actor.Object, input, 1, bank.Payment, [item.Object]).Truth);
		Assert.IsEmpty(_shop.PreviewBuy(bank.Actor.Object, input, 1, bank.Payment).Items);
		Assert.IsEmpty(_shop.BuyExact(bank.Actor.Object, input, 1, bank.Payment, [item.Object]));
		_shop.BuyVirtualShopper(input, item.Object, 2);
		item.Verify(x => x.Delete(), Times.Never);
		Assert.AreEqual(2, _shop.RecordedStockCount(input));
		Assert.AreEqual(1, _shop.TransactionRecords.Count());
	}

	[TestMethod]
	public void ShopIngredients_PlayerSaleUsesTheBuyingProfileAndRefillsCapacityAfterConsumption()
	{
		var proto = RegisterPrototype(770);
		var retail = new Merchandise(_shop, "decorative", proto.Object, 10M, true, null, null);
		_shop.AddMerchandise(retail);
		var line = BuyingLine(proto.Object);
		var first = CreateStackedItem(772, 2, proto.Object);
		var next = CreateStackedItem(773, 2, proto.Object);
		foreach (var goods in new[] { first, next })
		{
			goods.SetupGet(x => x.Condition).Returns(0.8);
			goods.SetupGet(x => x.DamageCondition).Returns(1.0);
		}

		var actor = CreateBankPaymentActor().Actor;
		actor.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);
		Assert.AreSame(line, EconomyModule.FindBuyingProfile(_shop, first.Object, actor.Object, null!));
		Assert.AreSame(line, EconomyModule.FindBuyingProfile(_shop, first.Object, actor.Object, "moonleaf"));
		Assert.AreSame(line, EconomyModule.FindBuyingProfile(_shop, first.Object, actor.Object, "parcel"));
		Assert.IsNull(EconomyModule.FindBuyingProfile(_shop, first.Object, actor.Object, "decorative"),
			"An explicitly named sale-only profile must not fall back to another offer.");
		var payment = new Mock<IPaymentMethod>();
		Assert.IsTrue(_shop.CanSell(actor.Object, line, payment.Object, first.Object).Truth);
		_shop.Sell(actor.Object, line, payment.Object, first.Object);
		payment.Verify(x => x.GivePayment(4M), Times.Once);
		Assert.AreEqual(ShopTransactionType.Purchase, _shop.TransactionRecords.Single().TransactionType);
		Assert.AreEqual(-4M, _shop.TransactionRecords.Single().PretaxValue);
		Assert.AreEqual(1L, Shop.RemainingPurchaseCapacity(_shop, line));
		Assert.IsEmpty(_shop.StockedMerchandise);
		Assert.IsFalse(_shop.CanSell(actor.Object, line, payment.Object, next.Object).Truth);
		_shop.Sell(actor.Object, line, payment.Object, next.Object);
		payment.Verify(x => x.GivePayment(It.IsAny<decimal>()), Times.Once);
		var display = new ItemOnDisplayInShop(first.Object, _shop, line);
		first.Setup(x => x.EffectsOfType<ItemOnDisplayInShop>()).Returns([display]);
		ShopIngredientStock.WithdrawForCraft(first.Object);
		Assert.AreEqual(0, _shop.RecordedStockCount(line));
		Assert.AreEqual(3L, Shop.RemainingPurchaseCapacity(_shop, line));
		Assert.AreEqual(ShopTransactionType.StockRemoval, _shop.TransactionRecords.Last().TransactionType);
		Assert.IsTrue(_shop.CanSell(actor.Object, line, payment.Object, next.Object).Truth);
	}

	[TestMethod]
	public void ShopIngredients_CraftReservationWithdrawsOnlyTheSplitAndKeepsTheOtherUnitsInStock()
	{
		var proto = RegisterPrototype(770);
		var line = BuyingLine(proto.Object);
		var stack = CreateStackedItem(772, 3, proto.Object);
		var piece = CreateStackedItem(773, 1, proto.Object);
		_shop.AddToStock(null, stack.Object, line);
		stack.Setup(x => x.EffectsOfType<ItemOnDisplayInShop>()).Returns([new ItemOnDisplayInShop(stack.Object, _shop, line)]);
		piece.Setup(x => x.EffectsOfType<ItemOnDisplayInShop>()).Returns([new ItemOnDisplayInShop(piece.Object, _shop, line)]);
		stack.Setup(x => x.Get(null, 1)).Returns(() =>
		{
			stack.SetupGet(x => x.Quantity).Returns(2);
			_shop.RegisterStockItemSplit(stack.Object, piece.Object);
			return piece.Object;
		});

		var reservation = new BaseInput.SimpleItemInputData([stack.Object], 1);
		Assert.AreSame(piece.Object, reservation.ConsumedItems.Single());
		Assert.AreSame(stack.Object, _shop.StockedItems(line).Single());
		Assert.AreEqual(2, _shop.RecordedStockCount(line));
		Assert.AreEqual(1L, Shop.RemainingPurchaseCapacity(_shop, line));
		_shop.ReconcileStock(line);
		Assert.AreEqual(2, _shop.TransactionRecords.Count());
		Assert.AreEqual(ShopTransactionType.StockRemoval, _shop.TransactionRecords.Last().TransactionType);
		piece.Verify(x => x.Quit(), Times.Once);
		stack.Verify(x => x.Quit(), Times.Never);
	}

	[TestMethod]
	public void ShopIngredients_EmptyTillCannotTakeAPlayersParcelEvenWithUnlimitedDemand()
	{
		var actor = CreateBankPaymentActor().Actor.Object;
		var model = new MudSharp.Models.Currency { Id = 1, Name = "shop cash" };
		model.Coins.Add(new MudSharp.Models.Coin { Id = 1, Name = "penny", Value = 1M, UseForChange = true });
		_shop.Currency = new Currency(model, _gameworld.Object);
		_shop.BankAccount = null;
		_shop.CashPiles = [];
		var proto = RegisterPrototype(770);
		var line = BuyingLine(proto.Object, maximum: 0);
		var parcel = CreateStackedItem(772, 1, proto.Object);
		parcel.SetupGet(x => x.Condition).Returns(1.0);
		parcel.SetupGet(x => x.DamageCondition).Returns(1.0);
		var cash = new ShopCashPayment(_shop.Currency, _shop, actor);
		Assert.IsNull(Shop.RemainingPurchaseCapacity(_shop, line));
		var check = _shop.CanSell(actor, line, cash, parcel.Object);
		Assert.IsFalse(check.Truth);
		StringAssert.Contains(check.Reason, "does not have enough cash");
		_shop.Sell(actor, line, cash, parcel.Object);
		parcel.Verify(x => x.SetOwner(It.IsAny<IFrameworkItem>()), Times.Never);
		parcel.Verify(x => x.AddEffect(It.IsAny<IEffect>()), Times.Never);
		Assert.IsEmpty(_shop.StockedItems(line));
		Assert.IsEmpty(_shop.TransactionRecords);
	}

	[TestMethod]
	[DataRow("disabled")]
	[DataRow("no offer")]
	[DataRow("nested stock")]
	[DataRow("already owned")]
	[DataRow("condition")]
	[DataRow("stock")]
	[DataRow("wrong prototype")]
	public void ShopIngredients_RefusesIneligibleSalesBeforeReleasingFunds(string scenario)
	{
		var proto = RegisterPrototype(770);
		var input = BuyingLine(proto.Object, willBuy: scenario != "disabled",
			buyModifier: scenario == "no offer" ? 0M : 0.5M);
		var item = CreateStackedItem(772, 1, scenario == "wrong prototype" ? RegisterPrototype(773).Object : proto.Object);
		item.SetupGet(x => x.Condition).Returns(scenario == "condition" ? 0.79 : 1.0);
		item.SetupGet(x => x.DamageCondition).Returns(1.0);
		item.Setup(x => x.AffectedBy<ItemOnDisplayInShop>()).Returns(scenario == "stock");
		item.Setup(x => x.IsOwnedBy(_shop)).Returns(scenario == "already owned");
		if (scenario == "nested stock")
		{
			var child = CreateStackedItem(775, 1, proto.Object);
			child.Setup(x => x.AffectedBy<ItemOnDisplayInShop>()).Returns(true);
			item.SetupGet(x => x.DeepItems).Returns([item.Object, child.Object]);
		}
		var actor = CreateBankPaymentActor().Actor.Object;
		var payment = new Mock<IPaymentMethod>();

		Assert.IsFalse(_shop.CanSell(actor, input, payment.Object, item.Object).Truth);
		_shop.Sell(actor, input, payment.Object, item.Object);
		payment.Verify(x => x.GivePayment(It.IsAny<decimal>()), Times.Never);
		Assert.IsEmpty(_shop.TransactionRecords);
		Assert.IsEmpty(_shop.StockedItems(input));
	}
}
