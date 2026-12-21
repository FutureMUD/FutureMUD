#nullable enable

using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.GameItems;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	[TestMethod]
	public void FloatSkim_OnlyMatchingTillFundsAnAuthorisedTransferWithNoWorkingCapital()
	{
		VirtualCashLedger.ClearInMemoryForTests();
		var currency = Currency();
		var manager = Character(1, "Owner").Object;
		var front = Room(10, "Shop").Object;
		var fixture = PermanentShop(401, "Shop", currency.Object, manager, EmploymentAuthoritySet.All.Authorities,
			Room(11, "Store").Object, [front], [], [], []);
		var shop = fixture.Shop;
		var till = Item(71, "register");
		var otherTill = Item(72, "other register");
		var pile = new Mock<ICurrencyPile>();
		var coin = Mock.Of<ICoin>(x => x.Value == 12M);
		var changeCoin = Mock.Of<ICoin>(x => x.Value == 2M);
		pile.SetupGet(x => x.Currency).Returns(currency.Object);
		pile.SetupGet(x => x.TotalValue).Returns(12M);
		pile.SetupGet(x => x.Parent).Returns(Item(73, "coins").Object);
		till.Setup(x => x.IsItemType<ICurrencyPile>()).Returns(true);
		till.Setup(x => x.GetItemType<ICurrencyPile>()).Returns(pile.Object);
		shop.SetupGet(x => x.TillItems).Returns([till.Object, otherTill.Object]);
		shop.SetupProperty(x => x.ExpectedCashBalance, 12M);
		shop.Setup(x => x.AvailableCashFromAllSources()).Returns(100M);
		var budget = new MoneyAmount(currency.Object, 10M);
		var step = new ShopFloatAdjustmentActionStep(false, budget, EmploymentItemSelector.ForItem(till.Object));
		var authorise = new CataloguedActionShellStep("authorise", "workshop inputs", budget);
		var task = shop.Object.TaskBoard.CreateActiveTask("Move takings",
			new EmploymentActionPlan([authorise, step]), manager);
		var dispatcher = new EmploymentTaskDispatcher();
		var context = new EmploymentTaskContext(shop.Object);
		var worker = Profile(manager, 0M, PaymentMethodKind.Cash, Caps(EmploymentAICapability.CanHandleCash));
		Assert.IsTrue(dispatcher.TryAssignTask(task, [worker], context, out var reason), reason);
		context.HydrateTaskState(task, 1);
		Assert.IsFalse(context.CanAdjustShopFloat(budget, true, null, out _), "Fills still require a reservation.");
		Assert.IsFalse(context.CanAdjustShopFloat(budget, false, EmploymentItemSelector.ForItem(otherTill.Object), out _));
		Assert.IsFalse(context.CanAdjustShopFloat(new MoneyAmount(currency.Object, 13M), false, null, out _));
		currency.Setup(x => x.FindCurrency(It.IsAny<IEnumerable<ICurrencyPile>>(), 10M))
			.Returns(new Dictionary<ICurrencyPile, Dictionary<ICoin, int>> { [pile.Object] = new() { [coin] = 1 } });
		var exact = false;
		currency.Setup(x => x.FindCoinsForAmount(2M, out exact)).Returns(new Dictionary<ICoin, int>());
		Assert.IsFalse(context.CanAdjustShopFloat(budget, false, null, out _));
		pile.Verify(x => x.RemoveCoins(It.IsAny<IEnumerable<KeyValuePair<ICoin, int>>>()), Times.Never);
		Assert.AreEqual(0M, VirtualCashLedger.Balance(shop.Object, currency.Object));
		exact = true;
		currency.Setup(x => x.FindCoinsForAmount(2M, out exact)).Returns(new Dictionary<ICoin, int> { [changeCoin] = 1 });
		var approved = dispatcher.AdvanceTask(task, context);
		Assert.IsTrue(approved.Success, approved.Message);
		var moved = dispatcher.AdvanceTask(task, context);
		Assert.IsTrue(moved.Success, moved.Message);
		Assert.AreEqual(EmploymentTaskStatus.Completed, task.Status);
		Assert.AreEqual(10M, VirtualCashLedger.Balance(shop.Object, currency.Object));
		Assert.AreEqual(2M, shop.Object.ExpectedCashBalance);
		pile.Verify(x => x.RemoveCoins(It.Is<IEnumerable<KeyValuePair<ICoin, int>>>(c => c.Single().Key == coin)), Times.Once);
		pile.Verify(x => x.AddCoins(It.Is<IEnumerable<KeyValuePair<ICoin, int>>>(c => c.Single().Key == changeCoin)), Times.Once);
		shop.Verify(x => x.TakeCashFromAllSources(It.IsAny<decimal>(), It.IsAny<string>()), Times.Never);
		Assert.IsFalse(shop.Object.TaskBoard.RetryActiveTask(task, manager, "Already settled"));
	}
}
