#nullable enable

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Commands.Helpers;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	[TestMethod]
	public void FloatSweep_MarketStallOnlyReleasesDirectShopTakingsWhileLinkedAndTrading()
	{
		var money = Mock.Of<ICurrency>(x => x.Id == 1);
		var shop = new Mock<ITransientShop>();
		var stall = new Mock<IShopStall>();
		var counter = new Mock<IGameItem>();
		counter.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		shop.SetupGet(x => x.Currency).Returns(money);
		shop.SetupGet(x => x.IsTrading).Returns(true);
		shop.SetupGet(x => x.CurrentStall).Returns(stall.Object);
		stall.SetupGet(x => x.Parent).Returns(counter.Object);
		stall.SetupGet(x => x.Shop).Returns(shop.Object);
		stall.SetupGet(x => x.IsTrading).Returns(true);

		IGameItem Pile(long id, bool owned, bool held, IGameItem parent)
		{
			var item = new Mock<IGameItem>();
			var pile = new Mock<ICurrencyPile>();
			item.SetupGet(x => x.Id).Returns(id);
			item.SetupGet(x => x.ContainedIn).Returns(parent);
			item.SetupGet(x => x.IsInProtectedCustody).Returns(held);
			item.Setup(x => x.IsOwnedBy(shop.Object)).Returns(owned);
			item.Setup(x => x.GetItemType<ICurrencyPile>()).Returns(pile.Object);
			pile.SetupGet(x => x.Currency).Returns(money);
			pile.SetupGet(x => x.TotalValue).Returns(80M);
			pile.SetupGet(x => x.Parent).Returns(item.Object);
			return item.Object;
		}

		var takings = Pile(1, true, false, counter.Object);
		stall.SetupGet(x => x.Contents).Returns([takings, takings, Pile(2, false, false, counter.Object),
			Pile(3, true, true, counter.Object), Pile(4, true, false, Mock.Of<IGameItem>())]);
		var rule = new ShopFloatSweep(1, 20, 40, 50, null);
		Assert.IsTrue(rule.TryInspect(shop.Object, out var balance, out var amount, out _));
		Assert.AreEqual(80M, balance);
		Assert.AreEqual(50M, amount);
		Assert.IsFalse(EmploymentFinanceService.CanAdjustShopFloat(new EmploymentTaskContext(shop.Object),
			new MoneyAmount(money, 1), true, null, out _));

		stall.SetupGet(x => x.IsTrading).Returns(false);
		Assert.IsFalse(rule.TryInspect(shop.Object, out _, out _, out var waiting));
		Assert.IsFalse(ShopFloatSweep.IsConfigurationBlocker(waiting));
		stall.SetupGet(x => x.IsTrading).Returns(true);
		stall.SetupGet(x => x.Shop).Returns(Mock.Of<ITransientShop>());
		Assert.IsFalse(rule.TryInspect(shop.Object, out _, out amount, out _));
		Assert.AreEqual(0M, amount);
	}

	private sealed class SweepCounter
	{
		internal readonly Mock<ICurrency> Money = Currency();
		internal readonly ICharacter Manager = Character(1, "Owner").Object;
		internal readonly Mock<IPermanentShop> Shop;
		internal readonly Mock<IBankAccount> Bank;
		internal readonly EmploymentTaskDispatcher Dispatcher = new();
		internal decimal Physical = 90M;
		internal bool NoChange;
		internal int Withdrawals;

		internal SweepCounter(bool persist = false, EmploymentAuthority? authority = null)
		{
			VirtualCashLedger.ClearInMemoryForTests();
			var front = Room(300, "Counter").Object;
			var rights = authority ?? EmploymentAuthoritySet.All.Authorities;
			Shop = PermanentShop(405, "Paper Shop", Money.Object, Manager, rights,
				Room(301, "Store").Object, [front], [], [], []).Shop;
			var till = Item(80, "till");
			var pile = new Mock<ICurrencyPile>();
			var coin = Mock.Of<ICoin>(x => x.Value == 1M);
			pile.SetupGet(x => x.Parent).Returns(Item(81, "cash").Object);
			pile.SetupGet(x => x.Currency).Returns(Money.Object);
			pile.SetupGet(x => x.TotalValue).Returns(() => Physical);
			pile.Setup(x => x.RemoveCoins(It.IsAny<IEnumerable<KeyValuePair<ICoin, int>>>()))
				.Returns((IEnumerable<KeyValuePair<ICoin, int>> coins) =>
				{
					Withdrawals++;
					Physical -= coins.Sum(x => x.Key.Value * x.Value);
					return Physical > 0M;
				});
			till.Setup(x => x.IsItemType<ICurrencyPile>()).Returns(true);
			till.Setup(x => x.GetItemType<ICurrencyPile>()).Returns(pile.Object);
			Shop.SetupGet(x => x.TillItems).Returns([till.Object]);
			Shop.SetupProperty(x => x.ExpectedCashBalance, Physical);
			Shop.Setup(x => x.AvailableCashFromAllSources()).Returns(2000M);
			var division = new Mock<ICurrencyDivision>();
			division.SetupGet(x => x.Patterns).Returns([new Regex(@"(\d+(?:\.\d+)?)\s*d$")]);
			division.SetupGet(x => x.BaseUnitConversionRate).Returns(1M);
			Money.SetupGet(x => x.CurrencyDivisions).Returns([division.Object]);
			Money.Setup(x => x.FindCurrency(It.IsAny<IEnumerable<ICurrencyPile>>(), It.IsAny<decimal>()))
				.Returns((IEnumerable<ICurrencyPile> piles, decimal amount) =>
					new Dictionary<ICurrencyPile, Dictionary<ICoin, int>>
					{
						[piles.Single()] = new() { [coin] = (int)amount + (NoChange ? 1 : 0) }
					});
			var exact = false;
			Money.Setup(x => x.FindCoinsForAmount(1M, out exact)).Returns(new Dictionary<ICoin, int>());
			Bank = BankAccount(Money.Object, 10M);
			Shop.SetupProperty(x => x.BankAccount, Bank.Object);
			if (!persist) return;

			var world = Gameworld(Money.Object, new Dictionary<long, ICharacter> { [Manager.Id] = Manager },
				shopsToAdd: [Shop.Object], bankAccountsToAdd: [Bank.Object]);
			Shop.As<IHaveFuturemud>().SetupGet(x => x.Gameworld).Returns(world.Object);
			Mock.Get(Manager).SetupGet(x => x.Gameworld).Returns(world.Object);
			Reload();
			Shop.Object.Employment.Hire(Manager, Offer(Money.Object, EmploymentRole.Manager, rights), null);
		}

		internal void Reload()
		{
			var state = EmploymentPersistenceStore.LoadOrCreate(Shop.Object);
			Shop.SetupGet(x => x.Employment).Returns(state);
			Shop.SetupGet(x => x.EmploymentContracts).Returns(() => state.EmploymentContracts);
			Shop.SetupGet(x => x.EmploymentRegister).Returns(state.EmploymentRegister);
			Shop.SetupGet(x => x.BusinessLedger).Returns(state.BusinessLedger);
			Shop.SetupGet(x => x.ManagerGoalBoard).Returns(state.ManagerGoalBoard);
			Shop.SetupGet(x => x.TaskBoard).Returns(state.TaskBoard);
			Shop.Setup(x => x.HasAuthority(It.IsAny<ICharacter>(), It.IsAny<EmploymentAuthority>()))
				.Returns((ICharacter actor, EmploymentAuthority authority) => state.HasAuthority(actor, authority));
		}

		internal string Run(string text) => ShopFloatCommands.Execute(Manager, Shop.Object, new StringStack(text));

		internal IEmploymentActiveTask Approve(string destination)
		{
			var result = Run($"auto 20d above 40d to {destination}");
			StringAssert.Contains(result, "Created hourly");
			Assert.AreEqual(90M, Physical);
			var context = new EmploymentTaskContext(Shop.Object);
			var now = DateTimeOffset.UtcNow;
			var task = Shop.Object.ManagerGoalBoard.EvaluateGoals(context, now).Single();
			Assert.IsEmpty(Shop.Object.ManagerGoalBoard.EvaluateGoals(context, now.AddHours(2)));
			var worker = Profile(Manager, 0M, PaymentMethodKind.Cash, Caps(EmploymentAICapability.CanHandleCash));
			Assert.IsTrue(Dispatcher.TryAssignTask(task, [worker], context, out var reason), reason);
			var first = Dispatcher.AdvanceTask(task, context);
			Assert.IsTrue(first.Success, first.Message);
			Assert.AreEqual(0, Withdrawals);
			return task;
		}

		internal EmploymentActionStepResult Complete(IEmploymentActiveTask task) =>
			Dispatcher.AdvanceTask(task, new EmploymentTaskContext(Shop.Object));
	}

	[TestMethod]
	[DoNotParallelize]
	public void FloatSweep_InterruptedNativePileSaveUndoesTheCreditAndAllowsOneRetry()
	{
		using var scope = new InMemoryDatabaseTestScope();
		using var handle = new FMDB();
		var db = FMDB.Context;
		var counter = new SweepCounter();
		var saves = new Mock<ISaveManager>();
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.SaveManager).Returns(saves.Object);
		world.SetupGet(x => x.Currencies).Returns(new All<ICurrency> { counter.Money.Object });
		counter.Shop.As<IHaveFuturemud>().SetupGet(x => x.Gameworld).Returns(world.Object);
		var coin = Mock.Of<ICoin>(x => x.Id == 1 && x.Value == 1M);
		counter.Money.SetupGet(x => x.Coins).Returns([coin]);
		var item = new Mock<IGameItem>();
		item.SetupGet(x => x.Gameworld).Returns(world.Object);
		var row = new MudSharp.Models.GameItemComponent
		{
			Id = 31,
			Definition = """<Definition Currency="1"><Coins><Coin Id="1" Count="90"/></Coins></Definition>"""
		};
		db.GameItemComponents.Add(row);
		db.SaveChanges();
		var pile = new CurrencyGameItemComponent(row, null!, item.Object);
		item.Setup(x => x.IsItemType<ICurrencyPile>()).Returns(true);
		item.Setup(x => x.GetItemType<ICurrencyPile>()).Returns(pile);
		counter.Shop.SetupGet(x => x.TillItems).Returns([item.Object]);
		counter.Money.Setup(x => x.FindCurrency(It.IsAny<IEnumerable<ICurrencyPile>>(), 70M))
			.Returns(new Dictionary<ICurrencyPile, Dictionary<ICoin, int>> { [pile] = new() { [coin] = 70 } });
		var reject = true;
		saves.Setup(x => x.Flush()).Callback(() =>
		{
			if (!pile.Changed) return;
			pile.Save();
			if (reject) throw new DbUpdateException("Injected till save failure.");
		});

		decimal ReloadBalance() => new CurrencyGameItemComponent(db.GameItemComponents.AsNoTracking().Single(),
			null!, item.Object).TotalValue;
		StringAssert.Contains(counter.Run("sweep 20d"), "could not be saved");
		Assert.AreEqual(90M, pile.TotalValue);
		Assert.AreEqual(90M, ReloadBalance());
		Assert.AreEqual(90M, counter.Shop.Object.ExpectedCashBalance);
		Assert.AreEqual(0M, VirtualCashLedger.Balance(counter.Shop.Object, counter.Money.Object));

		reject = false;
		StringAssert.Contains(counter.Run("sweep 20d"), "Transferred");
		Assert.AreEqual(20M, pile.TotalValue);
		Assert.AreEqual(20M, ReloadBalance());
		Assert.AreEqual(20M, counter.Shop.Object.ExpectedCashBalance);
		Assert.AreEqual(70M, VirtualCashLedger.Balance(counter.Shop.Object, counter.Money.Object));
	}

	[TestMethod]
	public void FloatSweep_ManualIsLocalToTheTillsCappedAndStrictlyAboveTheTrigger()
	{
		var counter = new SweepCounter();
		StringAssert.Contains(counter.Run("preview \"10d 10d\" above 40d max 50d"), "Would transfer");
		Assert.AreEqual(0, counter.Withdrawals);
		StringAssert.Contains(counter.Run("sweep 20d above 40d max 50d"), "Transferred");
		Assert.AreEqual(40M, counter.Physical);
		Assert.AreEqual(40M, counter.Shop.Object.ExpectedCashBalance);
		Assert.AreEqual(50M, VirtualCashLedger.Balance(counter.Shop.Object, counter.Money.Object));
		Assert.AreEqual(EmploymentLedgerEntryType.TillToWorkingFunds, counter.Shop.Object.BusinessLedger.Entries.Last().EntryType);
		StringAssert.Contains(counter.Run("sweep 20d above 40d"), "No cash was moved");
		Assert.AreEqual(1, counter.Withdrawals);
		Assert.AreEqual(10M, counter.Bank.Object.CurrentBalance);
		counter.Shop.Verify(x => x.TakeCashFromAllSources(It.IsAny<decimal>(), It.IsAny<string>()), Times.Never);
	}

	[TestMethod]
	public void FloatSweep_RefusesInvalidAmountsMissingAuthorityOrUnusableBankBeforeTakingCoins()
	{
		var counter = new SweepCounter();
		foreach (var text in new[] { "sweep", "sweep -1d", "sweep 20d above 10d", "sweep 5d max 0",
			"sweep 2d!", "sweep 0.1d", "sweep \"stray 1d\"", "sweep 999999999999999999999999999999999d",
			"sweep 10d to bank to funds", "sweep 10d to 900", "sweep 20d unexpected" })
		{
			StringAssert.Contains(counter.Run(text), "shop float");
		}
		var outsider = Character(4, "Customer").Object;
		StringAssert.Contains(ShopFloatCommands.Execute(outsider, counter.Shop.Object, new StringStack("sweep 1d")), "permission");
		counter.NoChange = true;
		StringAssert.Contains(counter.Run("sweep 10d"), "exact change");
		counter.NoChange = false;
		counter.Shop.Object.BankAccount = null;
		StringAssert.Contains(counter.Run("sweep 10d to bank"), "no linked");
		counter.Shop.Object.BankAccount = BankAccount(Currency(2).Object, 0M).Object;
		StringAssert.Contains(counter.Run("sweep 10d to bank"), "currency");
		counter.Shop.Object.BankAccount = BankAccount(counter.Money.Object, 0M, status: BankAccountStatus.Suspended).Object;
		StringAssert.Contains(counter.Run("sweep 10d to bank"), "status");
		Assert.AreEqual(0, counter.Withdrawals);
		Assert.AreEqual(90M, counter.Shop.Object.ExpectedCashBalance);
		var clerk = new SweepCounter(authority: EmploymentAuthority.ApprovePurchases | EmploymentAuthority.WithdrawBusinessCash);
		StringAssert.Contains(clerk.Run("sweep 10d to bank"), "deposit business cash");
		StringAssert.Contains(clerk.Run("auto 10d"), "authorised");
		Assert.AreEqual(0, clerk.Withdrawals);
	}

	[TestMethod]
	public void FloatSweep_LinkedBankReceivesCashAndReservesOnlyOnce()
	{
		var counter = new SweepCounter();
		StringAssert.Contains(counter.Run("sweep 25d to bank"), "Transferred");
		Assert.AreEqual(25M, counter.Physical);
		Assert.AreEqual(25M, counter.Shop.Object.ExpectedCashBalance);
		Assert.AreEqual(75M, counter.Bank.Object.CurrentBalance);
		Assert.AreEqual(1065M, counter.Bank.Object.Bank.CurrencyReserves[counter.Money.Object]);
		Assert.IsTrue(counter.Bank.Object.Bank.Changed);
		Assert.AreEqual(0M, VirtualCashLedger.Balance(counter.Shop.Object, counter.Money.Object));
		Assert.AreEqual(EmploymentLedgerEntryType.BankDeposit, counter.Shop.Object.BusinessLedger.Entries.Last().EntryType);
		counter.Bank.Verify(x => x.DepositFromTransaction(65M, It.IsAny<string>()), Times.Once);
	}

	[TestMethod]
	[DataRow(55, 35)]
	[DataRow(100, 70)]
	[DataRow(40, 0)]
	[DataRow(12, 0)]
	public void FloatSweep_WorkerRechecksBalanceAndCannotExceedTheOriginalApproval(int atExecution, int moved)
	{
		var counter = new SweepCounter();
		var task = counter.Approve("funds");
		StringAssert.Contains(counter.Run("auto 30d"), "previous standing");
		counter.Shop.Object.ExpectedCashBalance = counter.Physical = atExecution;
		var result = counter.Complete(task);
		Assert.IsTrue(result.Success, result.Message);
		Assert.AreEqual(EmploymentTaskStatus.Completed, task.Status);
		var expectedBalance = atExecution - moved;
		Assert.AreEqual(expectedBalance, counter.Physical);
		Assert.AreEqual(expectedBalance, counter.Shop.Object.ExpectedCashBalance);
		Assert.AreEqual(moved, VirtualCashLedger.Balance(counter.Shop.Object, counter.Money.Object));
		Assert.IsTrue(counter.Complete(task).Success);
		Assert.AreEqual(moved > 0 ? 1 : 0, counter.Withdrawals);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void FloatSweep_CancelledPolicyOrReplacedLinkCannotSendPendingCash(bool cancel)
	{
		var counter = new SweepCounter();
		var task = counter.Approve("bank");
		if (cancel) StringAssert.Contains(counter.Run("off"), "cancelled");
		else counter.Shop.Object.BankAccount = BankAccount(counter.Money.Object, 0, id: 902).Object;
		var result = counter.Complete(task);
		Assert.AreEqual(cancel, result.Success);
		Assert.AreEqual(90M, counter.Physical);
		Assert.AreEqual(10M, counter.Bank.Object.CurrentBalance);
		Assert.AreEqual(0, counter.Withdrawals);
	}

	[TestMethod]
	public void FloatSweep_InterruptedCappedTransferHoldsForReconciliationEvenWithAmpleCashRemaining()
	{
		using var scope = new InMemoryDatabaseTestScope();
		var counter = new SweepCounter(true);
		var task = (EmploymentActiveTask)counter.Approve("funds max 10d");
		var step = (ShopFloatAdjustmentActionStep)task.ActionPlan.Steps.Last();
		Assert.AreEqual(10M, step.Amount.Amount);
		var context = new EmploymentTaskContext(counter.Shop.Object);
		context.HydrateTaskState(task, 1);
		task.MarkStep(1, EmploymentActionStepStatus.InProgress);
		Assert.IsTrue(EmploymentFinanceService.TryScheduledSweep(context, counter.Manager, step.Amount, step.Sweep!,
			out var reason, out _), reason);
		Assert.AreEqual(80M, counter.Physical);

		// Lose the process after settlement but before the dispatcher can mark the step complete.
		counter.Reload();
		var restored = (EmploymentActiveTask)counter.Shop.Object.TaskBoard.ActiveTasks.Single(x => x.Id == task.Id);
		Assert.IsTrue(restored.HasUncertainFinancialSteps);
		StringAssert.Contains(counter.Complete(restored).Message, "reconciliation");
		Assert.AreEqual(1, counter.Withdrawals);
		Assert.AreEqual(10M, VirtualCashLedger.Balance(counter.Shop.Object, counter.Money.Object));
		Assert.AreEqual(80M, counter.Physical);
	}

	[TestMethod]
	public void FloatSweep_RestoresApprovedLimitAndDestinationBeforeExecutionAndDoesNotReplay()
	{
		using var scope = new InMemoryDatabaseTestScope();
		var counter = new SweepCounter(true);
		var task = counter.Approve("bank");
		counter.Reload();
		var restored = counter.Shop.Object.TaskBoard.ActiveTasks.Single(x => x.Id == task.Id);
		var step = (ShopFloatAdjustmentActionStep)restored.ActionPlan.Steps.Last();
		Assert.AreEqual(70M, step.Amount.Amount);
		Assert.AreEqual(new ShopFloatSweep(1, 20M, 40M, null, 901), step.Sweep);
		counter.Shop.Object.ExpectedCashBalance = counter.Physical = 45M;
		var result = counter.Complete(restored);
		Assert.IsTrue(result.Success, result.Message);
		Assert.AreEqual(20M, counter.Physical);
		Assert.AreEqual(35M, counter.Bank.Object.CurrentBalance);
		counter.Reload();
		Assert.IsFalse(counter.Shop.Object.TaskBoard.ActiveTasks.Any(x =>
			x.Status is not EmploymentTaskStatus.Completed && x.Id == task.Id));
		Assert.AreEqual(1, counter.Withdrawals);
	}
}
