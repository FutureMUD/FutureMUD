#nullable enable

using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Economy.Currency;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Analytics;
using MudSharp.Models;
using MudSharp.Framework;
using MySqlConnector;

namespace MudSharp_Unit_Tests.Economy;

[TestClass, DoNotParallelize]
public class EconomicRetentionMySqlTests
{
	// Runs against a private, upgraded world. Each invocation reopens the connection between
	// batches to exercise the same recovery boundary as stopping and starting the engine.
	[TestMethod, TestCategory("Integration")]
	public void Compaction_RollbackRestartAndLongFiscalPeriodPreserveMoneyAndClaims()
	{
		var connection = Environment.GetEnvironmentVariable("FUTUREMUD_RETENTION_TEST_CONNECTION");
		if (string.IsNullOrEmpty(connection)) Assert.Inconclusive("Requires a disposable retention database.");
		Assert.IsTrue(new MySqlConnectionStringBuilder(connection).Database.StartsWith("recordsqa_retention", StringComparison.Ordinal));
		var previous = FMDB.ConnectionString;
		FMDB.ConnectionString = connection;
		try { Exercise(); }
		finally { FMDB.ConnectionString = previous; }
	}

	private static void Exercise()
	{
		var now = new DateTime(DateTime.UtcNow.Year + 12, 8, 20, 0, 0, 0, DateTimeKind.Utc).AddTicks(7_654_321);
		var when = now.AddDays(-150);
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		long coinId, zoneId, periodId, bankId, shopId, innId;
		using (var scope = new FMDB())
		{
			var db = FMDB.Context;
			var coin = new MudSharp.Models.Currency { Name = "Retention Crown", BaseCurrencyToGlobalBaseCurrencyConversion = 2M };
			var clock = new Clock { Definition = "<Clock/>" };
			var sky = new SkyDescriptionTemplate { Name = "Retention" };
			db.AddRange(coin, clock, sky);
			db.SaveChanges();
			var tz = new Timezone { Id = clock.Id, ClockId = clock.Id, Name = "Port", Description = "Port time" };
			var land = new Shard { Name = "Port", SkyDescriptionTemplateId = sky.Id };
			db.AddRange(tz, land);
			db.SaveChanges();
			var place = new Zone { Name = "Harbour", ShardId = land.Id };
			db.Add(place);
			db.SaveChanges();
			var zone = new MudSharp.Models.EconomicZone { Name = "Harbour", CurrencyId = coin.Id,
				ZoneForTimePurposesId = place.Id, ReferenceClockId = clock.Id, ReferenceTime = "0:0:0",
				EstateDefaultDiscoverTime = "0", EstateClaimPeriodLength = "0" };
			db.Add(zone);
			db.SaveChanges();
			var period = new MudSharp.Models.FinancialPeriod { EconomicZoneId = zone.Id, PeriodStart = now.AddYears(-4),
				PeriodEnd = now.AddDays(1), MudPeriodStart = "start", MudPeriodEnd = "end" };
			var bank = new MudSharp.Models.Bank { Name = "Harbour Mutual", Code = "HM", EconomicZoneId = zone.Id,
				PrimaryCurrencyId = coin.Id, MaximumBankAccountsPerCustomer = 1 };
			var shop = new Shop { Name = "Harbour Market", ShopType = "Permanent", EconomicZoneId = zone.Id,
				CurrencyId = coin.Id, EmployeeRecords = "<Employees/>" };
			var inn = new Property { Name = "Harbour Inn", EconomicZoneId = zone.Id,
				DetailedDescription = "Inn", LastChangeOfOwnership = "Port time" };
			db.AddRange(period, bank, shop, inn);
			db.SaveChanges();
			zone.CurrentFinancialPeriodId = period.Id;
			var type = new BankAccountType { Name = "Savings", CustomerDescription = "Savings", BankId = bank.Id };
			db.Add(type);
			db.SaveChanges();
			var account = new BankAccount { Name = "Operating", BankAccountTypeId = type.Id, BankId = bank.Id,
				AccountNumber = 1, AccountCreationDate = "Opening", AuthorisedBankPaymentItems = "", CurrentBalance = 7 };
			db.Add(account);
			db.SaveChanges();
			(coinId, zoneId, periodId, bankId, shopId, innId) = (coin.Id, zone.Id, period.Id, account.Id, shop.Id, inn.Id);
			// One account straddles the real 500-row boundary. The queue must merge into
			// the existing summary when it reopens its context for the next pass.
			for (var i = 1; i <= 501; i++)
			{
				db.Add(new BankAccountTransaction
				{
					BankAccountId = account.Id, TransactionType = (int)BankTransactionType.Deposit,
					Amount = 1M, AccountBalanceAfter = i,
					TransactionDescription = "Historical deposit", TransactionTime = "Port time"
				});
			}
			foreach (var (offset, amount, balance) in new[] { (0, 10M, 10M), (1, -3M, 7M) })
			{
				db.Add(new BankAccountTransaction { BankAccountId = account.Id, RealDateTime = when.AddHours(offset), CurrencyIdAtBooking = coin.Id,
					TransactionType = (int)(amount > 0 ? BankTransactionType.Deposit : BankTransactionType.Withdrawal),
					Amount = Math.Abs(amount), AccountBalanceAfter = balance, TransactionDescription = "Payment", TransactionTime = "Port time" });
				db.Add(new VirtualCashLedgerEntry { OwnerId = shop.Id, OwnerType = "Shop", CurrencyId = coin.Id,
					RealDateTime = when.AddHours(offset), Amount = amount, BalanceAfter = balance, SourceKind = "Payment",
					DestinationKind = "Payment", Reason = "Settlement", MudDateTime = "Port time" });
				db.Add(new EconomicActivityRecord { RealDateTime = when.AddHours(offset), EconomicZoneId = zone.Id,
					FinancialPeriodId = period.Id, CurrencyId = coin.Id, Amount = 10, GlobalBaseValue = 20,
					ActivityType = (int)EconomicActivityType.ProgCurrencyGive, VolumeClassification = (int)EconomicVolumeClassification.Source,
					ReferenceType = "FutureProg", ReferenceId = 49 });
				var sample = new EconomySnapshot { RealDateTime = when.AddHours(offset), EconomicZoneId = zone.Id,
					Reason = (int)EconomySnapshotReason.Manual };
				sample.Entries.Add(new EconomySnapshotEntry { CurrencyId = coin.Id,
					Metric = (int)EconomyHoldingMetric.GrossMovement, Amount = balance, GlobalBaseValue = balance * 2 });
				db.Add(sample);
			}
			db.Add(new VirtualCashLedgerEntry { OwnerId = inn.Id, OwnerType = "Property", CurrencyId = coin.Id,
				RealDateTime = when, Amount = -4M, BalanceAfter = 6M, SourceKind = "VirtualCash",
				DestinationKind = "HotelOperatingExpense", Reason = "Laundry", MudDateTime = "Port time" });
			db.Add(new VirtualCashLedgerEntry { OwnerId = zone.Id, OwnerType = "EconomicZone", CurrencyId = coin.Id,
				RealDateTime = when, Amount = 3M, BalanceAfter = 3M, SourceKind = "SalaryWithholding",
				DestinationKind = "VirtualCash", Reason = "Salary tax", MudDateTime = "Port time" });
			db.Add(new ShopTransactionRecord { CurrencyId = coin.Id, ShopId = shop.Id, RealDateTime = when,
				TransactionType = (int)ShopTransactionType.Sale, Tax = 2, PretaxValue = 10, MudDateTime = "Port time" });
			db.Add(new VirtualCashBalance { OwnerId = shop.Id, OwnerType = "Shop", CurrencyId = coin.Id, Balance = 7 });
			db.SaveChanges();
		}

		var policy = new EconomyRetentionPolicy(90, 2, 10) { OpenWindows = [new(zoneId, periodId, null, null, null, null, now.AddYears(-4))] };
		var coinObject = Mock.Of<ICurrency>(x => x.Id == coinId);
		var runtimeZone = Mock.Of<IEconomicZone>(x => x.Id == zoneId && x.FrameworkItemType == "EconomicZone" && x.Currency == coinObject);
		(decimal Gross, decimal SalesTax, decimal PaidExpenses, decimal Withheld) ClosingFigures()
		{
			using var scope = new FMDB();
			var rows = FMDB.Context.ShopTransactionRecords.Where(x => x.ShopId == shopId);
			return (rows.Sum(x => x.PretaxValue), rows.Sum(x => x.Tax),
				VirtualCashLedger.HotelOperatingExpenses([innId], coinId, now.AddYears(-4), now).GetValueOrDefault(innId),
				VirtualCashLedger.SalaryWithheld(runtimeZone, now.AddYears(-4), now));
		}

		var baseline = ClosingFigures();
		Assert.AreEqual((10M, 2M, 4M, 3M), baseline);
		bool Batch(int queue, DateTime at, bool commit = true, int size = 64)
		{
			using var fresh = FMDB.BeginIndependentScope(requireWrites: true);
			using var scope = new FMDB();
			var db = FMDB.Context;
			using var tx = db.Database.BeginTransaction();
			var result = EconomyAnalyticsService.ProcessRetentionQueue(db, policy, at, queue, size);
			db.SaveChanges();
			if (commit) tx.Commit();
			return result.Worked;
		}
		void Drain(DateTime at)
		{
			for (var q = 0; q < 5; q++)
			{
				var i = 0;
				while (Batch(q, at)) Assert.IsTrue(++i < 100, $"Queue {q} has not drained.");
			}
		}

		Batch(0, now, commit: false);
		using (new FMDB())
		{
			Assert.AreEqual(2, FMDB.Context.EconomicActivityRecords.Count(x => x.CurrencyId == coinId));
			Assert.AreEqual(0, FMDB.Context.EconomicActivityDailyAggregates.Count(x => x.CurrencyId == coinId));
		}

		var analytics = new EconomyAnalyticsService(Mock.Of<IFuturemud>());
		void AssertMoneyReports()
		{
			var attributed = analytics.GetIssuance(when.Date, zoneId, "FutureProg", 49).Totals.Single(x => x.CurrencyId == coinId);
			Assert.AreEqual((20M, 2L), (attributed.Issued, attributed.Entries));
			Assert.AreEqual(2L, analytics.GetVolume(EconomyQueryWindowKind.FinancialPeriod, zoneId, coinId, periodId).EventCount);
			var history = analytics.BrowseJournalHistory(when.Date, when.Date.AddDays(1), zoneId, coinId);
			Assert.AreEqual(20M, history.Rows.Sum(x => x.Amount));
		}
		AssertMoneyReports();
		// The synthetic journal dates are in the future. This exercises the SQL path for a real-time window.
		Assert.AreEqual(0L, analytics.GetVolume(EconomyQueryWindowKind.RealMonth, zoneId, coinId).EventCount);
		Assert.IsTrue(Batch(0, now, size: 1));
		AssertMoneyReports();
		Drain(now);
		AssertMoneyReports();
		using (new FMDB())
		{
			var db = FMDB.Context;
			Assert.AreEqual(501, db.BankAccountTransactions.Count(x => x.BankAccountId == bankId && x.RealDateTime == null));
			Assert.AreEqual(7M, db.BankAccounts.Find(bankId)!.CurrentBalance);
			Assert.AreEqual(7M, db.VirtualCashBalances.Single(x => x.CurrencyId == coinId).Balance);
			Assert.AreEqual(20M, db.EconomicActivityDailyAggregates.Where(x => x.CurrencyId == coinId && x.AttributionId == 49).Sum(x => x.Amount));
			Assert.AreEqual(2M, db.ShopTransactionRecords.Where(x => x.ShopId == shopId).Sum(x => x.Tax));
			var bankSummary = db.Set<EconomicStatementRetentionSummary>().Single(x => x.CurrencyId == coinId && x.OwnerId == bankId && x.OwnerType == "BankAccount" && x.CategoryKey == "__total");
			Assert.AreEqual((0M, 10M, 3M, 7M), (bankSummary.OpeningBalance, bankSummary.Credits, bankSummary.Debits, bankSummary.ClosingBalance));
			var close = db.ShopTransactionRecords.Where(x => x.ShopId == shopId).Sum(x => x.PretaxValue);
			Assert.AreEqual(10M, close);
		}

		VerifyLowerHalfSecond(policy, now.Date.AddTicks(4_999_999), bankId);
		var due = now.AddDays(policy.DetailDays);
		Assert.IsFalse(Batch(2, due.AddTicks(-1), size: 500));
		Assert.IsTrue(Batch(2, due, size: 500));
		using (new FMDB())
		{
			var db = FMDB.Context;
			Assert.AreEqual(1, db.BankAccountTransactions.Count(x => x.BankAccountId == bankId));
			var committed = db.Set<EconomicStatementRetentionSummary>()
				.Where(x => x.SourceType == (int)EconomicStatementSource.Bank &&
				            x.PeriodType == (int)EconomicStatementPeriodType.UndatedLegacy).ToArray();
			Assert.AreEqual(2, committed.Length);
			Assert.IsTrue(committed.All(x => x.PeriodStartUtc == now.Date && x.TransactionCount == 500));
			// Recreate a previously committed DATETIME(0) summary on a rounding server.
			foreach (var row in committed) row.PeriodStartUtc = now.Date.AddSeconds(1);
			db.SaveChanges();
		}

		Assert.IsTrue(Batch(2, due, commit: false, size: 500));
		// A nested FMDB handle in the test's outer scope would reuse the 500-row entity.
		// Read the rollback and the subsequent commit in fresh sessions.
		using (FMDB.BeginIndependentScope())
		using (new FMDB())
		{
			Assert.AreEqual(1, FMDB.Context.BankAccountTransactions.Count(x => x.BankAccountId == bankId));
			Assert.AreEqual(500L, FMDB.Context.Set<EconomicStatementRetentionSummary>().Single(x =>
				x.OwnerId == bankId && x.OwnerType == "BankAccount" && x.CurrencyId == 0 && x.CategoryKey == "__total").TransactionCount);
		}

		Assert.IsTrue(Batch(2, due, size: 500));
		Assert.IsFalse(Batch(2, due, size: 500));
		// Advance beyond daily retention with the original period still open. Its input must survive.
		var later = now.AddYears(3);
		Drain(later);
		Assert.AreEqual(baseline, ClosingFigures());
		using (FMDB.BeginIndependentScope())
		using (new FMDB())
		{
			var legacy = FMDB.Context.Set<EconomicStatementRetentionSummary>().Single(x =>
				x.OwnerType == "BankAccount" && x.OwnerId == bankId && x.CurrencyId == 0 && x.CategoryKey == "__total");
			Assert.AreEqual((int)EconomicStatementPeriodType.UndatedLegacy, legacy.PeriodType);
			Assert.AreEqual(now.Date.AddSeconds(1), legacy.PeriodStartUtc);
			Assert.AreEqual(501L, legacy.TransactionCount);
			Assert.AreEqual((0M, 501M, 501M), (legacy.OpeningBalance, legacy.Credits, legacy.ClosingBalance));
			var category = FMDB.Context.Set<EconomicStatementRetentionSummary>().Single(x =>
				x.OwnerType == "BankAccount" && x.OwnerId == bankId && x.CurrencyId == 0 && x.CategoryKey != "__total");
			Assert.AreEqual((legacy.PeriodStartUtc, 501L, 501M), (category.PeriodStartUtc, category.TransactionCount, category.Credits));
			Assert.IsFalse(FMDB.Context.BankAccountTransactions.Any(x => x.BankAccountId == bankId));
		}
		using (new FMDB())
		{
			Assert.AreEqual(2M, FMDB.Context.ShopTransactionRecords.Where(x => x.ShopId == shopId).Sum(x => x.Tax));
			var zone = FMDB.Context.EconomicZones.Find(zoneId)!;
			zone.CurrentFinancialPeriodId = null;
			FMDB.Context.SaveChanges();
		}
		AssertMoneyReports();
		policy = policy with { OpenWindows = [] };
		Drain(later);
		using (new FMDB())
		{
			var db = FMDB.Context;
			Assert.AreEqual(0, db.ShopTransactionRecords.Count(x => x.ShopId == shopId));
			var statements = db.Set<EconomicStatementRetentionSummary>().Where(x =>
				x.PeriodType == (int)EconomicStatementPeriodType.Monthly && x.CurrencyId == coinId && x.CategoryKey == "__total");
			var shopStatement = statements.Single(x => x.SourceType == (int)EconomicStatementSource.Shop && x.OwnerId == shopId);
			Assert.AreEqual((10M, 2M, 1L), (shopStatement.Credits, shopStatement.Tax, shopStatement.TransactionCount));
			var wallet = statements.Single(x => x.SourceType == (int)EconomicStatementSource.VirtualCash && x.OwnerType == "Shop" && x.OwnerId == shopId);
			Assert.AreEqual((0M, 10M, 3M, 7M), (wallet.OpeningBalance, wallet.Credits, wallet.Debits, wallet.ClosingBalance));
			Assert.AreEqual(20M, db.EconomicActivityMonthlyAggregates.Where(x => x.CurrencyId == coinId).Sum(x => x.Amount));
			Assert.AreEqual(40M, db.EconomicActivityMonthlyAggregates.Where(x => x.CurrencyId == coinId).Sum(x => x.GlobalBaseValue));
		}

		var month = new DateTime(when.Year, when.Month, 1, 0, 0, 0, DateTimeKind.Utc);
		Assert.AreEqual(20M, analytics.BrowseJournalHistory(month, month.AddMonths(1), zoneId, coinId).Rows.Sum(x => x.Amount));
		Assert.AreEqual(20M, analytics.GetIssuance(month, zoneId).Totals.Single(x => x.CurrencyId == coinId).Issued);
		Assert.IsTrue(analytics.GetIssuance(month, zoneId, "FutureProg", 49).AttributionUnavailable);
		var observation = analytics.GetTrends(EconomyHoldingMetric.GrossMovement, null, zoneId).Single();
		Assert.AreEqual((14M, 14M, 20M), (observation.GlobalBaseValue, observation.LowGlobalBaseValue!.Value, observation.HighGlobalBaseValue!.Value));
		var expired = now.AddYears(12);
		Drain(expired);
		using (new FMDB())
		{
			Assert.AreEqual(0, FMDB.Context.EconomicActivityMonthlyAggregates.Count(x => x.CurrencyId == coinId));
			Assert.IsFalse(FMDB.Context.Set<EconomicStatementRetentionSummary>().Any(x => x.CurrencyId == coinId));
			Assert.AreEqual(7M, FMDB.Context.BankAccounts.Find(bankId)!.CurrentBalance);
		}
	}

	// Exercise the other side of the DATETIME rounding boundary without installing a
	// second world. Roll back the marker and both batches before the restart scenario.
	private static void VerifyLowerHalfSecond(EconomyRetentionPolicy policy, DateTime adoption, long bankId)
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new FMDB();
		var db = FMDB.Context;
		using var tx = db.Database.BeginTransaction();
		db.StaticConfigurations.Single(x => x.SettingName == "EconomyRetentionBankLegacyAdoptionUtc")
			.Definition = adoption.ToString("O", System.Globalization.CultureInfo.InvariantCulture);
		db.SaveChanges();
		var due = adoption.AddDays(policy.DetailDays);
		Assert.IsFalse(EconomicStatementRetention.RunBatch(db, policy, due.AddTicks(-1), 500, 0).WorkPerformed);
		foreach (var expected in new[] { 500, 1 })
		{
			var result = EconomicStatementRetention.RunBatch(db, policy, due, 500, 0);
			Assert.AreEqual(expected, result.BankTransactionIds.Count);
			db.ChangeTracker.Clear();
		}

		var summary = db.Set<EconomicStatementRetentionSummary>().Single(x =>
			x.OwnerType == "BankAccount" && x.OwnerId == bankId && x.CurrencyId == 0 && x.CategoryKey == "__total");
		Assert.AreEqual((adoption.Date, 501L, 501M), (summary.PeriodStartUtc, summary.TransactionCount, summary.Credits));
		tx.Rollback();
	}
}
