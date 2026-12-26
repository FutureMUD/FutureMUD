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
