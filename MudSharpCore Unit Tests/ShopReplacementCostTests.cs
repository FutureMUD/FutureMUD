#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Commands.Helpers;
using MudSharp.Community.Boards;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Shops;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.TimeAndDate.Date;

namespace MudSharp_Unit_Tests;

public partial class ShopTests
{
	private (ICharacter Manager, TestShop Supplier) PriceGoalWorld()
	{
		_currency.SetupGet(x => x.Id).Returns(1);
		_gameworld.SetupGet(x => x.Boards).Returns(new All<IBoard>());
		_gameworld.SetupGet(x => x.Calendars).Returns(new All<ICalendar>());
		var supplier = LoadTestShop(null, 2);
		supplier.CurrentLocationsOverride = [_currentRoom.Object];
		_gameworld.SetupGet(x => x.Shops).Returns(new All<IShop> { _shop, supplier });
		var manager = new Mock<ICharacter>();
		manager.SetupGet(x => x.Id).Returns(7);
		manager.SetupGet(x => x.Name).Returns("Merchant");
		manager.SetupGet(x => x.Gameworld).Returns(_gameworld.Object);
		manager.SetupGet(x => x.Account).Returns(Mock.Of<IAccount>(x => x.Culture == CultureInfo.InvariantCulture));
		manager.Setup(x => x.IsAdministrator(It.IsAny<PermissionLevel>())).Returns(true);
		return (manager.Object, supplier);
	}

	private Merchandise SaleProfile(IShop shop, long id, decimal price, double weight = 0)
	{
		var proto = RegisterPrototype(1000 + id).Object;
		var line = new Merchandise(new MudSharp.Models.Merchandise
		{
			Id = id, ItemProtoId = proto.Id, ShopId = shop.Id, Name = $"line{id}", WillSell = true,
			BasePrice = price, BaseBuyModifier = 0.3M,
			MerchandiseType = (int)(weight == 0 ? MerchandiseType.Item : MerchandiseType.Commodity),
			CommodityMaterialId = weight == 0 ? null : RegisterMaterial(100 + id, $"alloy{id}").Object.Id,
			CommodityPricingWeight = weight
		}, shop, _gameworld.Object);
		shop.AddMerchandise(line);
		return line;
	}

	private static ShopReplacementMargin Margin(IMerchandise line, decimal markup, decimal cost = 0,
		int batch = 1, decimal yieldRate = 1M) =>
		new(ShopCostLine.For(line), 1, markup, cost, batch, yieldRate,
			line.MerchandiseType == MerchandiseType.Commodity ? line.CommodityPricingWeight : 0);

	private static IManagerGoal Protect(IShop shop, ICharacter manager, params IEmploymentTaskCondition[] conditions) =>
		shop.ManagerGoalBoard.CreateGoal(new ManagerGoalDefinition(ManagerGoalType.EnsureProfitability,
			EmploymentAuthoritySet.Empty, new ManagerGoalConfiguration("Cover materials", Conditions: conditions),
			1, TimeSpan.FromMinutes(1)), manager);

	[TestMethod]
	public void ReplacementCost_CheckoutProtectsNetAfterHagglingAndDealsWithoutRaisingBuyback()
	{
		using var scope = new InMemoryDatabaseTestScope();
		var (manager, _) = PriceGoalWorld();
		var line = SaleProfile(_shop, 501, 100M);
		EnableHaggle();
		CreateDeal("bulk", ShopDealType.Volume, ShopDealTargetType.Merchandise, -.2M, 2, merchandiseId: line.Id);
		var bank = CreateBankPaymentActor();
		Terms(bank.Actor);
		bank.PlayerAccount.Setup(x => x.MaximumTransactionWithdrawal(It.IsAny<bool>())).Returns(1000M);
		var tax = new Mock<ISalesTax>();
		tax.Setup(x => x.Applies(It.IsAny<IMerchandise>(), It.IsAny<ICharacter>())).Returns(true);
		tax.Setup(x => x.TaxValue(It.IsAny<IMerchandise>(), It.IsAny<ICharacter>(), It.IsAny<decimal>()))
			.Returns<IMerchandise, ICharacter, decimal>((_, _, price) => price * .2M);
		_salesTaxes.Add(tax.Object);
		var item = CreateStackedItem(601, 2, line.Item);
		_shop.AddToStock(null, item.Object, line);
		var before = _shop.GetPriceCalculation(bank.Actor.Object, line, 1, ShopDealApplicability.Buy).TotalPrice;
		Assert.AreEqual(144M, _shop.GetPriceCalculation(bank.Actor.Object, line, 2).TotalPretaxPrice);
		Assert.IsTrue(_shop.HasUnloadedEmployment);
		// 81 / (3 * 50%) * 150% = 81 each. Two at 81 plus 16 tax apiece.
		var goal = Protect(_shop, manager, Margin(line, .5M, 81M, 3, .5M));
		Assert.IsTrue(goal.RequiredAuthority.Contains(EmploymentAuthority.AdjustPrices));
		var quote = _shop.GetPriceCalculation(bank.Actor.Object, line, 2);
		Assert.AreEqual(81M, quote.MinimumUnitPrice);
		Assert.AreEqual(162M, quote.TotalPretaxPrice);
		Assert.AreEqual(32M, quote.IncludedTax);
		Assert.AreEqual(90M, _shop.GetPriceCalculation(bank.Actor.Object, line, 1).TotalPretaxPrice);
		Assert.AreEqual(before, _shop.GetPriceCalculation(bank.Actor.Object, line, 1, ShopDealApplicability.Buy).TotalPrice);
		Assert.AreEqual(194M, _shop.PreviewBuy(bank.Actor.Object, line, 2, bank.Payment).Price);
		Assert.IsNotEmpty(_shop.Buy(bank.Actor.Object, line, 2, bank.Payment));
		Assert.AreEqual(162M, _shop.TransactionRecords.Last().PretaxValue);
		bank.PlayerAccount.Verify(x => x.WithdrawFromTransaction(194M, It.IsAny<string>()), Times.Once);
		Assert.AreEqual(100M, line.EffectivePrice);
	}

	[TestMethod]
	public void ReplacementCost_CountAndWeightUseCurrentTaxInclusiveSupplyAndSurviveReload()
	{
		using var scope = new InMemoryDatabaseTestScope();
		var (manager, supplier) = PriceGoalWorld();
		var output = SaleProfile(_shop, 511, 5M);
		var weighed = SaleProfile(_shop, 512, 2M, 50);
		var thread = SaleProfile(supplier, 513, 5M);
		var cloth = SaleProfile(supplier, 514, 20M, 100);
		var tax = new Mock<ISalesTax>();
		tax.Setup(x => x.Applies(It.IsAny<IMerchandise>(), It.IsAny<ICharacter>())).Returns(true);
		tax.Setup(x => x.TaxValue(It.IsAny<IMerchandise>(), It.IsAny<ICharacter>(), It.IsAny<decimal>()))
			.Returns<IMerchandise, ICharacter, decimal>((_, _, price) => price * .2M);
		_salesTaxes.Add(tax.Object);
		var goal = Protect(_shop, manager,
			Margin(output, .25M, 1M, 2, .5M),
			new ShopReplacementInput(output.Id, supplier.Id, ShopCostLine.For(thread), 2),
			new ShopReplacementInput(output.Id, supplier.Id, ShopCostLine.For(cloth), 50),
			Margin(weighed, .5M, 8M));
		// Whole items round up. Fixed 1 + 2 * 6 + half of 24 = 25. Markup gives 31.25.
		Assert.AreEqual(32M, _shop.GetPriceCalculation(null!, output, 1).MinimumUnitPrice);
		Assert.AreEqual(7M, _shop.PriceForMerchandiseWeight(null!, weighed, 25));
		Assert.IsEmpty(_shop.Employment.ManagerGoalBoard.EvaluateGoal(goal, new EmploymentTaskContext(_shop), DateTimeOffset.UtcNow));
		Assert.AreEqual(ManagerGoalStatus.Satisfied, goal.Status);
		Protect(supplier, manager, Margin(thread, 0M, 10M));
		Assert.AreEqual(47M, _shop.GetPriceCalculation(null!, output, 1).MinimumUnitPrice);
		using (new FMDB())
		{
			Assert.IsTrue(EmploymentPersistenceStore.ShopIdsWithPriceGoals(FMDB.Context).SetEquals([1L, 2L]));
		}

		var reloaded = (Shop)Shop.LoadShop(TestShopModel(null), _gameworld.Object, hasPriceGoals: true);
		var same = SaleProfile(reloaded, 511, 5M);
		SaleProfile(reloaded, 512, 2M, 50);
		Assert.IsTrue(reloaded.HasUnloadedEmployment);
		Assert.AreEqual(47M, reloaded.GetPriceCalculation(null!, same, 1).MinimumUnitPrice);
		var saved = reloaded.Employment.ManagerGoalBoard.Goals.Single();
		Assert.AreEqual(4, saved.Configuration.Conditions!.Count);
		reloaded.Employment.ManagerGoalBoard.CancelGoal(saved, manager, "End protection");
		Assert.IsNull(reloaded.GetPriceCalculation(null!, same, 1).MinimumUnitPrice);
		using var verify = new FMDB();
		Assert.IsTrue(EmploymentPersistenceStore.ShopIdsWithPriceGoals(FMDB.Context).SetEquals([2L]));
	}

	[TestMethod]
	public void ReplacementCost_BrokenSupplierClosesTheAffectedSaleAndRefusesCycles()
	{
		using var scope = new InMemoryDatabaseTestScope();
		var (manager, supplier) = PriceGoalWorld();
		var output = SaleProfile(_shop, 521, 10M);
		var input = SaleProfile(supplier, 522, 20M);
		var other = SaleProfile(_shop, 523, 5M);
		var source = new ShopReplacementInput(output.Id, supplier.Id, ShopCostLine.For(input), 1);
		Assert.ThrowsExactly<InvalidOperationException>(() => Protect(_shop, manager, Margin(output, .2M)));
		Assert.ThrowsExactly<InvalidOperationException>(() => Protect(_shop, manager, Margin(output, .2M, 10, 1, 0)));
		Assert.ThrowsExactly<InvalidOperationException>(() => Protect(_shop, manager, Margin(output, .2M), source, source));
		Protect(_shop, manager, Margin(output, .2M), source);
		Protect(_shop, manager, Margin(output, .1M, 25M));
		Assert.AreEqual(28M, _shop.GetPriceCalculation(null!, output, 1).MinimumUnitPrice);
		Assert.ThrowsExactly<InvalidOperationException>(() => Protect(supplier, manager, Margin(input, .2M),
			new ShopReplacementInput(input.Id, _shop.Id, ShopCostLine.For(output), 1)));
		var item = CreateStackedItem(611, 2, output.Item);
		_shop.AddToStock(null, item.Object, output);
		var bank = CreateBankPaymentActor();
		supplier.Currency = Mock.Of<ICurrency>(x => x.Id == 99);
		Assert.IsNotNull(_shop.GetPriceCalculation(null!, output, 1).UnavailableReason);
		Assert.IsNull(_shop.GetPriceCalculation(null!, other, 1).UnavailableReason);
		Assert.IsFalse(_shop.CanBuy(bank.Actor.Object, output, 1, bank.Payment).Truth);
		var before = _shop.TransactionRecords.Count();
		_shop.BuyVirtualShopper(output, item.Object, 1);
		Assert.IsFalse(_shop.TryBuyVirtualShopper(output, item.Object, 1, 500M, 0, Mock.Of<IShopper>(), out _));
		Assert.AreEqual(before, _shop.TransactionRecords.Count());
		supplier.Currency = _currency.Object;
		Assert.IsTrue(_shop.CanBuy(bank.Actor.Object, output, 1, bank.Payment).Truth);
	}

	[TestMethod]
	public void ReplacementCost_SimpleShopperPaysForTheMassOfTheEntirePile()
	{
		using var scope = new InMemoryDatabaseTestScope();
		var (manager, _) = PriceGoalWorld();
		var grain = SaleProfile(_shop, 562, 1M, 100);
		var sack = CreateCommodityItem(632, grain.Item, grain.CommodityMaterial, 1000);
		var display = new ItemOnDisplayInShop(sack.Object, _shop, grain);
		sack.Setup(x => x.EffectsOfType<ItemOnDisplayInShop>()).Returns([display]);
		_shop.AddToStock(null, sack.Object, grain);
		Protect(_shop, manager, Margin(grain, .25M, 8M));
		Assert.AreEqual(100M, _shop.AllMerchandiseForVirtualShoppers.Single().Price);
		var exact = true;
		_currency.Setup(x => x.FindCoinsForAmount(100M, out exact)).Returns(new Dictionary<ICoin, int>());
		Assert.IsFalse(_shop.TryBuyVirtualShopper(grain, sack.Object, 1, 99M, 0, null, out _));
		Assert.IsFalse(_shop.TryBuyVirtualShopper(grain, sack.Object, 1, 100M, 1, null, out _));
		Assert.IsTrue(_shop.TryBuyVirtualShopper(grain, sack.Object, 1, 100M, 0, null, out var paid));
		Assert.AreEqual(100M, paid);
		Assert.AreEqual(100M, _shop.TransactionRecords.Last().PretaxValue);
		Assert.AreEqual(100M, _shop.ExpectedCashBalance);
		sack.Verify(x => x.Delete(), Times.Once);
	}

	[TestMethod]
	public void ReplacementCost_SmallCatalogueBaseDoesNotOverflowThePercentage()
	{
		using var scope = new InMemoryDatabaseTestScope();
		var (manager, _) = PriceGoalWorld();
		var tiny = SaleProfile(_shop, 561, 0.0000000000000000000000000001M);
		Protect(_shop, manager, Margin(tiny, .25M, 8M));
		Assert.AreEqual(10M, _shop.GetPriceCalculation(null!, tiny, 1).TotalPrice);
	}

	[TestMethod]
	public void ReplacementCost_DraftCombinesOnlyExplicitTargetsAndInputs()
	{
		using var scope = new InMemoryDatabaseTestScope();
		var (manager, supplier) = PriceGoalWorld();
		var output = SaleProfile(_shop, 531, 2M);
		SaleProfile(supplier, 532, 6M);
		var draft = new EmploymentManagerGoalDraft(_shop,
			EmploymentManagerGoalCatalog.ForGoalType(ManagerGoalType.EnsureProfitability)!, "Paper");
		bool Add(string text)
		{
			if (!ShopReplacementCommands.TryParse(manager, _shop, draft, new StringStack(text), out var rule, out _))
				return false;
			draft.AddCondition(rule);
			return true;
		}

		Assert.IsFalse(Add("input 531 2 532 1"));
		Assert.IsFalse(Add("margin 531 -1%"));
		Assert.IsFalse(Add("margin 531 4%0%"));
		Assert.IsFalse(Add("margin 531 1,2%"));
		Assert.IsFalse(Add("margin 531 30% cost -100d"));
		Assert.IsFalse(Add("margin 531 25% yield 0%"));
		Assert.IsFalse(Add("margin 531 25% batch 0"));
		Assert.IsTrue(Add("margin 531 25% batch 2 yield 50%"));
		Assert.IsFalse(Add("margin 531 25% batch 2"));
		Assert.IsFalse(Add("input 531 2 532 0"));
		Assert.IsTrue(Add("input 531 2 532 1"));
		Assert.IsFalse(Add("input 531 2 532 1"));
		_shop.Employment.ManagerGoalBoard.CreateGoal(draft.ToDefinition(), manager);
		Assert.AreEqual(8M, _shop.GetPriceCalculation(null!, output, 1).MinimumUnitPrice);
	}
}
