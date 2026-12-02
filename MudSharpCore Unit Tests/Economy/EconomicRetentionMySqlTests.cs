#nullable enable

using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Analytics;
using MudSharp.Models;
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
		var now = new DateTime(2036, 8, 20, 0, 0, 0, DateTimeKind.Utc);
		var when = now.AddDays(-150);
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		long coinId, zoneId, periodId, bankId, shopId;
		using (var scope = new FMDB())
		{
			var db = FMDB.Context;
			var coin = new Currency { Name = "Retention Crown", BaseCurrencyToGlobalBaseCurrencyConversion = 2M };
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
			db.AddRange(period, bank, shop);
			db.SaveChanges();
			zone.CurrentFinancialPeriodId = period.Id;
			var type = new BankAccountType { Name = "Savings", CustomerDescription = "Savings", BankId = bank.Id };
			db.Add(type);
			db.SaveChanges();
			var account = new BankAccount { Name = "Operating", BankAccountTypeId = type.Id, BankId = bank.Id,
				AccountNumber = 1, AccountCreationDate = "Opening", AuthorisedBankPaymentItems = "", CurrentBalance = 7 };
			db.Add(account);
			db.SaveChanges();
			(coinId, zoneId, periodId, bankId, shopId) = (coin.Id, zone.Id, period.Id, account.Id, shop.Id);
			foreach (var (offset, amount, balance) in new[] { (0, 10M, 10M), (1, -3M, 7M) })
			{
				db.Add(new BankAccountTransaction { BankAccountId = account.Id, RealDateTime = when.AddHours(offset),
					Amount = amount, AccountBalanceAfter = balance, TransactionDescription = "Payment", TransactionTime = "Port time" });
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
			db.Add(new ShopTransactionRecord { CurrencyId = coin.Id, ShopId = shop.Id, RealDateTime = when,
				TransactionType = (int)ShopTransactionType.Sale, Tax = 2, PretaxValue = 10, MudDateTime = "Port time" });
			db.Add(new VirtualCashBalance { OwnerId = shop.Id, OwnerType = "Shop", CurrencyId = coin.Id, Balance = 7 });
			db.SaveChanges();
		}

		var policy = new EconomyRetentionPolicy(90, 2, 10) { OpenWindows = [new(zoneId, periodId, null, null, null, null, now.AddYears(-4))] };
		bool Batch(int queue, DateTime at, bool commit = true)
		{
			using var fresh = FMDB.BeginIndependentScope(requireWrites: true);
			using var scope = new FMDB();
			var db = FMDB.Context;
			using var tx = db.Database.BeginTransaction();
			var result = EconomyAnalyticsService.ProcessRetentionQueue(db, policy, at, queue, 64);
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

		Drain(now);
		using (new FMDB())
		{
			var db = FMDB.Context;
			Assert.AreEqual(0, db.BankAccountTransactions.Count(x => x.BankAccountId == bankId));
			Assert.AreEqual(7M, db.BankAccounts.Find(bankId)!.CurrentBalance);
			Assert.AreEqual(7M, db.VirtualCashBalances.Single(x => x.CurrencyId == coinId).Balance);
			Assert.AreEqual(20M, db.EconomicActivityDailyAggregates.Where(x => x.CurrencyId == coinId && x.AttributionId == 49).Sum(x => x.Amount));
			Assert.AreEqual(2M, db.ShopTransactionRecords.Where(x => x.ShopId == shopId).Sum(x => x.Tax));
			var close = db.ShopTransactionRecords.Where(x => x.ShopId == shopId).Sum(x => x.PretaxValue);
			Assert.AreEqual(10M, close);
		}

		// Advance beyond daily retention with the original period still open. Its input must survive.
		var later = now.AddYears(3);
		Drain(later);
		using (new FMDB())
		{
			Assert.AreEqual(2M, FMDB.Context.ShopTransactionRecords.Where(x => x.ShopId == shopId).Sum(x => x.Tax));
			var zone = FMDB.Context.EconomicZones.Find(zoneId)!;
			zone.CurrentFinancialPeriodId = null;
			FMDB.Context.SaveChanges();
		}
		policy = policy with { OpenWindows = [] };
		Drain(later);
		using (new FMDB())
		{
			var db = FMDB.Context;
			Assert.AreEqual(0, db.ShopTransactionRecords.Count(x => x.ShopId == shopId));
			Assert.AreEqual(20M, db.EconomicActivityMonthlyAggregates.Where(x => x.CurrencyId == coinId).Sum(x => x.Amount));
			Assert.AreEqual(40M, db.EconomicActivityMonthlyAggregates.Where(x => x.CurrencyId == coinId).Sum(x => x.GlobalBaseValue));
		}

		var expired = now.AddYears(12);
		Drain(expired);
		using (new FMDB())
		{
			Assert.AreEqual(0, FMDB.Context.EconomicActivityMonthlyAggregates.Count(x => x.CurrencyId == coinId));
			Assert.AreEqual(7M, FMDB.Context.BankAccounts.Find(bankId)!.CurrentBalance);
		}
	}
}
