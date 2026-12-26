#nullable enable

using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Economy;
using MudSharp.Economy.Analytics;

namespace MudSharp_Unit_Tests.Economy;

[TestClass]
public class EconomicStatementRetentionTests
{
	[TestMethod]
	public void VirtualCashBatch_RetainsUnsettledDonorDebitUntilItsOwnRequestCompletes()
	{
		using var db = new FuturemudDatabaseContext(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString("N"), options => options.EnableNullChecks(false)).Options);
		var now = new DateTime(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc);
		var policy = new EconomyRetentionPolicy(30, 1, 10);
		var request = new HospitalServiceRequest { Id = 55, HospitalId = 7 };
		db.HospitalServiceRequests.Add(request);
		foreach (var id in new[] { 7L, 8L })
		{
			db.VirtualCashLedgerEntries.Add(new VirtualCashLedgerEntry
			{
				Id = id, OwnerId = id, OwnerType = "Hospital", ReferenceId = request.Id,
				SourceKind = "Hospital", DestinationKind = "BloodDonor", Amount = -5M,
				ReferenceType = "HospitalServiceRequest", RealDateTime = now.AddDays(-100), CurrencyId = 1
			});
		}

		db.SaveChanges();
		EconomicStatementRetention.RunBatch(db, policy, now, 500, 2);
		Assert.AreEqual(7L, db.VirtualCashLedgerEntries.Single().Id);
		request.CompletedAtUtc = now;
		db.SaveChanges();
		EconomicStatementRetention.RunBatch(db, policy, now, 500, 2);
		Assert.AreEqual(0, db.VirtualCashLedgerEntries.Count());
	}

	[TestMethod]
	[DataRow(0, -1, 0)]
	[DataRow(2_965_422, -1, 0)]
	[DataRow(9_999_999, -1, 0)]
	[DataRow(4_999_999, 0, 0)]
	[DataRow(7_000_000, 0, 0)]
	[DataRow(5_000_000, 1, 1)]
	[DataRow(9_999_999, 1, 1)]
	public void LegacyBankPeriod_UsesStableStoredSecondAcrossRestarts(int fractionalTicks, int storedOffset, int expected)
	{
		using var db = LegacyDatabase();
		var whole = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc);
		if (storedOffset >= 0) AddLegacyPeriod(db, whole.AddSeconds(storedOffset));
		var period = EconomicStatementRetention.LegacyBankPeriod(db, whole.AddTicks(fractionalTicks));
		Assert.AreEqual(whole.AddSeconds(expected), period);
		Assert.AreEqual(DateTimeKind.Utc, period.Kind);
	}

	[TestMethod]
	public void LegacyBankPeriod_SplitOrUnrelatedPeriods_StopBeforeRemovingAnyDetail()
	{
		using var db = LegacyDatabase();
		var whole = new DateTime(2026, 12, 26, 10, 39, 24, DateTimeKind.Utc);
		AddLegacyPeriod(db, whole);
		Assert.ThrowsExactly<InvalidOperationException>(() =>
			EconomicStatementRetention.LegacyBankPeriod(db, whole.AddDays(1)));
		Assert.ThrowsExactly<InvalidOperationException>(() =>
			EconomicStatementRetention.LegacyBankPeriod(db, whole.AddSeconds(-1).AddMilliseconds(499)));
		AddLegacyPeriod(db, whole.AddSeconds(1));
		Assert.ThrowsExactly<InvalidOperationException>(() =>
			EconomicStatementRetention.LegacyBankPeriod(db, whole.AddMilliseconds(765)));
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow("bad timestamp")]
	[DataRow("2020-01-01")]
	[DataRow("2020-01-01T05:10:30.1234567")]
	public void LegacyBankAdoption_UnusableClockFailsWithoutDeletingOrResettingHistory(string? marker)
	{
		using var db = LegacyDatabase();
		var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		if (marker is null)
		{
			AddLegacyPeriod(db, now.AddYears(-1));
		}
		else
		{
			db.StaticConfigurations.Add(new StaticConfiguration
			{
				SettingName = "EconomyRetentionBankLegacyAdoptionUtc", Definition = marker
			});
		}

		db.BankAccountTransactions.Add(new BankAccountTransaction { Id = 7, BankAccountId = 1 });
		db.SaveChanges();
		var error = Assert.ThrowsExactly<InvalidOperationException>(() =>
			EconomicStatementRetention.RunBatch(db, new EconomyRetentionPolicy(90, 2, 10), now, 500, 0));
		StringAssert.Contains(error.Message, "EconomyRetentionBankLegacyAdoptionUtc");
		Assert.IsFalse(db.ChangeTracker.HasChanges());
		Assert.AreEqual(7L, db.BankAccountTransactions.Single().Id);
	}

	private static FuturemudDatabaseContext LegacyDatabase() => new(
		new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString("N"), options => options.EnableNullChecks(false)).Options);

	private static void AddLegacyPeriod(FuturemudDatabaseContext db, DateTime instant)
	{
		db.Add(new EconomicStatementRetentionSummary
		{
			SourceType = (int)EconomicStatementSource.Bank,
			PeriodType = (int)EconomicStatementPeriodType.UndatedLegacy,
			PeriodStartUtc = DateTime.SpecifyKind(instant, DateTimeKind.Unspecified),
			OwnerType = "BankAccount", OwnerId = 1, CategoryKey = "__total"
		});
		db.SaveChanges();
	}

	[TestMethod]
	public void BankSummary_UsesTransactionTypeForCreditAndDebitDirection()
	{
		var openingBalance = 0M;
		var depositAmount = 10M;
		var depositBalanceAfter = 10M;
		var withdrawalAmount = 3M;
		var withdrawalBalanceAfter = 7M;

		var deposit = EconomicStatementRetention.BankTransactionFlow(BankTransactionType.Deposit, depositAmount);
		var withdrawal = EconomicStatementRetention.BankTransactionFlow(BankTransactionType.Withdrawal, withdrawalAmount);

		Assert.AreEqual(10M, deposit);
		Assert.AreEqual(-3M, withdrawal);
		Assert.AreEqual(openingBalance, depositBalanceAfter - deposit);
		Assert.AreEqual(depositBalanceAfter, withdrawalBalanceAfter - withdrawal);
		Assert.AreEqual(7M, deposit + withdrawal);
		Assert.AreEqual(7M, openingBalance + deposit + withdrawal);
	}

	[TestMethod]
	public void BankSummary_TreatsFeesAsDebitsAndEarnedInterestAsCredit()
	{
		Assert.AreEqual(-2M, EconomicStatementRetention.BankTransactionFlow(BankTransactionType.ServiceFee, 2M));
		Assert.AreEqual(-1M, EconomicStatementRetention.BankTransactionFlow(BankTransactionType.OverdraftFee, 1M));
		Assert.AreEqual(0.5M, EconomicStatementRetention.BankTransactionFlow(BankTransactionType.InterestEarned, 0.5M));
	}

	[TestMethod]
	public void ShopSummary_UsesExistingNetTreatmentAndRetainsTaxSeparately()
	{
		Assert.AreEqual(12M, EconomicStatementRetention.ShopTransactionFlow(ShopTransactionType.Sale, 12M));
		Assert.AreEqual(-12M, EconomicStatementRetention.ShopTransactionFlow(ShopTransactionType.Restock, 12M));
		Assert.AreEqual(0M, EconomicStatementRetention.ShopTransactionFlow(ShopTransactionType.TaxPayment, 12M));
	}

	[TestMethod]
	public void ShopSummary_OnlyCountsUtcBucketsWhollyInsideTheFinancialPeriod()
	{
		var periodStart = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc);
		var periodEnd = new DateTime(2026, 2, 15, 0, 0, 0, DateTimeKind.Utc);

		Assert.IsTrue(EconomicStatementRetention.IsStatementBucketWithinPeriod(
			EconomicStatementPeriodType.Daily, periodStart, periodStart, periodEnd));
		Assert.IsFalse(EconomicStatementRetention.IsStatementBucketWithinPeriod(
			EconomicStatementPeriodType.Daily, periodEnd, periodStart, periodEnd));
		Assert.IsFalse(EconomicStatementRetention.IsStatementBucketWithinPeriod(
			EconomicStatementPeriodType.Monthly, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), periodStart, periodEnd));
		Assert.IsTrue(EconomicStatementRetention.IsStatementBucketOverlappingPeriod(
			EconomicStatementPeriodType.Monthly, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), periodStart, periodEnd));
	}
}
