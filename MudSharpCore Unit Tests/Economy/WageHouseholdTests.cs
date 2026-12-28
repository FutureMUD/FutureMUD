#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Economy;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Wages;
using MudSharp.Framework;

namespace MudSharp_Unit_Tests;

[TestClass]
public sealed class WageHouseholdTests
{
	private static readonly WageGroup Plan = new(1, 2, 3, "Monthly wages");
	private static WageAccount NewAccount() => new(7, 2);

	[TestMethod]
	public void RemaindersFavourLargestFractionsAndRotateOnlyTiedClaims()
	{
		WageShare[] claims = [new(12, 18), new(44, 6), new(50, 6)];
		var first = WagePolicy.Divide(claims, 6.9M, 2, 0);
		var second = WagePolicy.Divide(claims, 6, 2, 2);
		// Three coins. The largest fraction belongs to the first claim, then a tie.
		Assert.AreEqual(4M, first[12]);
		Assert.AreEqual(2M, first[44]);
		Assert.AreEqual(0M, first[50]);
		Assert.AreEqual(4M, second[12]);
		Assert.AreEqual(0M, second[44]);
		Assert.AreEqual(2M, second[50]);
		Assert.AreEqual(0M, WagePolicy.Divide(claims, -1, 2, 0).Values.Sum());
		Assert.AreEqual(30M, WagePolicy.Divide(claims, 2000, 2, 0).Values.Sum());
		Assert.IsEmpty(WagePolicy.Divide([], 100, 2, 0));
	}

	[TestMethod]
	public void PartialAwardDoesNotManufactureOrLoseSpendableCoins()
	{
		for (var available = 0; available < 110; available++)
		{
			WageShare[] claims = [new(1, 71), new(2, 21), new(3, 7), new(4, 1)];
			var result = WagePolicy.Divide(claims, available, 1, available);
			Assert.AreEqual((decimal)Math.Min(available, 100), result.Values.Sum());
			foreach (var claim in claims)
			{
				Assert.IsTrue(result[claim.Key] >= 0 && result[claim.Key] <= claim.Amount);
				Assert.AreEqual(0M, result[claim.Key] % 1M);
			}
		}
	}

	[TestMethod]
	[DataRow(0, 0, 0, 4, 0)]
	[DataRow(4, 0, 0, 4, 4)]
	[DataRow(4, 1, 0, 4, 3)]
	[DataRow(4, 1, 2, 4, 1)]
	[DataRow(4, 5, 0, 4, 0)]
	[DataRow(1, 0, 0, 4, 1)]
	public void BackgroundIncomeIsLimitedByActualReceiptsAndCurrentNeed(int due, int received, int used,
		int cap, int expected) =>
		Assert.AreEqual((decimal)expected, WagePolicy.Supplement(due, cap, received, used));

	[TestMethod]
	[DataRow(10, 10, 1)]
	[DataRow(50, 50, 1)]
	[DataRow(23, 7, 5)]
	[DataRow(0, 40, 2)]
	public void SplittingOnePaymentIntoIndividualCoinsRespectsBothAllowances(int local, int saving, int coin)
	{
		var plan = Plan with { LocalPercent = local, SavePercent = saving, SavingTargetPercent = 60 };
		var account = NewAccount();
		var cash = 0M;
		var rate = 100 * coin;
		for (var i = 1; i <= 100; i++)
		{
			var allocation = WagePolicy.Allocate(plan, account, cash, coin, rate, coin);
			Assert.IsTrue(allocation.Expenses >= 0);
			cash += coin - allocation.Expenses;
			account = allocation.Account;
			Assert.AreEqual(0M, cash % coin);
			Assert.AreEqual(coin * Math.Floor(local * i / 100M), account.Available(cash));
			Assert.AreEqual(coin * Math.Floor(saving * i / 100M), account.Savings);
			Assert.IsTrue(account.RoundingReserve < 2 * coin);
		}
		Assert.AreEqual(0M, account.RoundingReserve);
		Assert.AreEqual((decimal)(local + saving) * coin, cash);
	}

	[TestMethod]
	public void BacklogAndLowerFutureRatesCannotConfiscateExistingMoney()
	{
		var split = WagePolicy.Allocate(Plan, NewAccount(), 0, 3000, 1000, 1);
		Assert.AreEqual(800M, split.Expenses);
		Assert.AreEqual(2000M, split.Account.Held);
		Assert.AreEqual(100M, split.Account.Savings);
		Assert.AreEqual(100M, split.Account.Available(2200));
		var smaller = WagePolicy.Allocate(Plan, split.Account.NewPeriod("next"), 2200, 100, 100, 1);
		Assert.AreEqual(100M, smaller.Expenses);
		Assert.AreEqual(2200M, smaller.Account.Held + smaller.Account.Savings + smaller.Account.Available(2200));
		Assert.AreEqual(100M, smaller.Account.Savings);
		Assert.AreEqual(100M, smaller.Account.Available(2200));
	}

	[TestMethod]
	public void RepeatedInstalmentsCannotRefillAnAlreadySpentMonthlyAllowance()
	{
		var initial = NewAccount() with { Savings = 490 };
		var first = WagePolicy.Allocate(Plan, initial, 490, 800, 1000, 1);
		Assert.AreEqual(10M, first.Saved);
		var buyer = WagePolicy.Buy(first.Account, 580, 80, 100, false, false);
		Assert.IsNotNull(buyer);
		var last = WagePolicy.Allocate(Plan, buyer, 500, 400, 1000, 1);
		Assert.AreEqual(20M, last.Local);
		Assert.AreEqual(200M, last.Account.Held);
		Assert.AreEqual(500M, last.Account.Savings);
		Assert.AreEqual(100M, last.Account.LocalAdded);
	}

	[TestMethod]
	public void OverdueHouseholdPaysEssentialsFromPurseThenOneAllowanceOfSavings()
	{
		var a = NewAccount() with { Savings = 300, Held = 500 };
		Assert.IsNull(WagePolicy.Buy(a, 810, 5, 100, true, false));
		Assert.IsNull(WagePolicy.Buy(a, 810, 11, 100, false, true));
		Assert.IsNull(WagePolicy.Buy(a, 810, 111, 100, true, true));
		Assert.IsNull(WagePolicy.Buy(a, 810, 0, 100, true, true));
		var b = WagePolicy.Buy(a, 810, 110, 100, true, true);
		Assert.IsNotNull(b);
		Assert.AreEqual(200M, b.Savings);
		Assert.AreEqual(100M, b.ReliefSpent);
		Assert.AreEqual(0M, b.Available(700));
		Assert.IsNull(WagePolicy.Buy(b, 700, 1, 100, true, true));
		Assert.IsNotNull(WagePolicy.Buy(b.NewPeriod("next"), 700, 100, 100, true, true));
	}

	[TestMethod]
	public void FrozenOrInconsistentAccountCannotSpendOrAccumulateDomesticCharges()
	{
		var frozen = NewAccount() with { Frozen = true, EstateId = 55 };
		Assert.IsNull(WagePolicy.Buy(frozen, 1000, 1, 10, true, true));
		Assert.ThrowsExactly<InvalidOperationException>(() => WagePolicy.Allocate(Plan, frozen, 100, 100, 100, 1));
		Assert.ThrowsExactly<InvalidOperationException>(() => WagePolicy.Allocate(Plan, NewAccount(), 0, 0.5M, 100, 1));
		Assert.ThrowsExactly<InvalidOperationException>(() => WagePolicy.Allocate(Plan with { SavePercent = 92 }, NewAccount(), 0, 100, 100, 1));
		Assert.IsNull(WagePolicy.Buy(NewAccount() with { Held = 12 }, 4, 1, 12, false, true));
	}

	[TestMethod]
	public void PersonalAndZoneKeysSurviveChangesToTheEditableMandate()
	{
		var world = Mock.Of<IFuturemud>();
		var a = NewAccount() with { Savings = 12, Period = "old", LastByLine = new Dictionary<long, string> { [16] = "day" } };
		WageService.Save(world, a);
		WageService.Save(world, Plan);
		WageService.Save(world, Plan with { Name = "New office" });
		Assert.AreSame(a, WageService.Account(world, 2, 7));
		Assert.AreEqual(0M, WageService.Account(world, 2, 8).Savings);
		Assert.AreNotEqual(a.FrameworkItemType, WageService.Account(world, 3, 7).FrameworkItemType);
		var copy = JsonSerializer.Deserialize<WageAccount>(JsonSerializer.Serialize(a));
		Assert.IsNotNull(copy);
		Assert.AreEqual("day", copy.NewPeriod("new").LastByLine[16]);
		Assert.AreEqual(12M, copy.Savings);
		Assert.AreEqual("old", copy.Period);
	}

	[TestMethod]
	public void OnlyTheMatchingSourceDebtIsReservedWhileStoppedAndAfterLeaving()
	{
		var world = Mock.Of<IFuturemud>();
		var group = Plan with
		{
			Status = WageStatus.Stopped,
			Desks = [new WageDesk(44, 10, 11, 0, 100, 0, "", [])],
			Sources = [new WageSource(7, 44, 8, 90, 12, "first", true)]
		};
		WageService.Save(world, group);
		Assert.IsFalse(WageService.OwnsClaim(world, 44, 7, 3));
		WageService.Save(world, group, new WageBook(44) { Claims = [new(7, 8, 33, "old", "later", 90, 80, 90)] });
		Assert.IsTrue(WageService.OwnsClaim(world, 44, 7, 3));
		Assert.IsFalse(WageService.OwnsClaim(world, 45, 7, 3));
		Assert.IsFalse(WageService.OwnsClaim(world, 44, 8, 3));
		Assert.IsFalse(WageService.OwnsClaim(world, 44, 7, 4));
		Assert.IsFalse(group.Collecting);
		Assert.IsTrue((group with { Status = WageStatus.PurchasesPaused }).Collecting);
		Assert.AreEqual(0M, group.Rate(7));
	}

	[TestMethod]
	[DataRow(100, 40, 10, 70, 120, 80)]
	[DataRow(100, 0, 0, 140, 100, 100)]
	[DataRow(100, 0, 140, 140, 140, 100)]
	[DataRow(0, 45, 0, 50, 45, 0)]
	[DataRow(100, 40, 0, 0, 40, 0)]
	public void PayrollProtectsDrawsOnTheSharedFloatOnce(int cash, int payrollBank, int cashOnly,
		int externalBank, int total, int protectedCash)
	{
		var reserved = WageService.ProtectBudgets(cash, payrollBank, cashOnly, externalBank);
		Assert.AreEqual((decimal)total, reserved.Total);
		Assert.AreEqual((decimal)protectedCash, reserved.Float);
	}

	[TestMethod]
	public void OnlyTheExactSurplusOnAHeldClaimCanBeSeparated()
	{
		var book = new WageBook(44)
		{
			Review = true,
			Claims = [new(7, 8, 33, "old", "later", 90, 80, 90), new(7, 9, 39, "new", "later", 20, 20, 90)]
		};
		Assert.IsNull(WageService.Separate(book, 7, 99, 1));
		Assert.IsNull(WageService.Separate(book, 7, 120, 19));
		Assert.IsNull(WageService.Separate(book, 8, 120, 120));
		Assert.IsNull(WageService.Separate(book with { Review = false }, 7, 120, 20));
		var held = WageService.Separate(book, 7, 120, 20)!;
		Assert.AreEqual(120M, held.TrackedDebt(7));
		Assert.AreEqual(100M, book.TrackedDebt(7));
		Assert.IsTrue(held.Review);
		Assert.AreEqual(100M, held.Claims.Sum(x => x.Owed));
		Assert.IsNull(WageService.Separate(held, 7, 120, 20));
	}

	[TestMethod]
	public void RetryCannotOverwriteTheReceiptOrEnrolAPlayer()
	{
		var world = Mock.Of<IFuturemud>();
		var receipt = new WageReceipt(1, 12, "day", "Purchase", 2, 30, Reference: 2);
		WageService.Receipt(world, 2, "visit:21:day", receipt);
		Assert.ThrowsExactly<InvalidOperationException>(() =>
			WageService.Receipt(world, 2, "visit:21:day", receipt with { Gross = 120 }));
		Assert.AreSame(receipt, CivilRegistry.For(world).Get<WageReceipt>(2, "WageReceipt", "visit:21:day"));
		Assert.IsFalse(WageService.Autonomous(Mock.Of<ICharacter>()));
		Assert.IsFalse(WageService.Autonomous(null));
	}
}
