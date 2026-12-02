#nullable enable

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Analytics;
using MudSharp.Models;
using System;
using System.Linq;

namespace MudSharp_Unit_Tests.Economy;

[TestClass]
public class EconomicJournalRetentionTests
{
	[TestMethod]
	public void RetentionBatchesPreserveOpenWindowThenMergeAndExpireExactlyOnce()
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString("N"), x => x.EnableNullChecks(false))
			.ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
			.Options;
		var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
		var openWindow = new EconomyRetentionWindow(9, null, 5, 2, 3, 4, null);
		var policy = new EconomyRetentionPolicy(30, 1, 10) { OpenWindows = [openWindow] };
		using (var db = new FuturemudDatabaseContext(options))
		{
			db.EconomicActivityRecords.AddRange(Record(1, 1M), Record(2, 2M));
			db.SaveChanges();
			Assert.IsTrue(EconomicJournalRetention.RunBatch(db, policy, now, 1));
			Assert.AreEqual(1, db.EconomicActivityRecords.Count());
			Assert.AreEqual(1, db.EconomicActivityDailyAggregates.Count());
			Assert.AreEqual(1M, db.EconomicActivityDailyAggregates.Single().Amount);

			// A second bounded call merges a late event into the same open-window bucket.
			Assert.IsTrue(EconomicJournalRetention.RunBatch(db, policy, now, 1));
			Assert.AreEqual(0, db.EconomicActivityRecords.Count());
			Assert.AreEqual(3M, db.EconomicActivityDailyAggregates.Single().Amount);
			Assert.IsFalse(EconomicJournalRetention.RunBatch(db, policy, now, 1),
				"An open Mud window remains in the daily tier and cannot starve later work.");
		}

		// A fresh context models a process restart. Closing the live window rolls the bucket once.
		using (var restarted = new FuturemudDatabaseContext(options))
		{
			Assert.IsTrue(EconomicJournalRetention.RunBatch(restarted,
				policy with { OpenWindows = [] }, now, 1));
			Assert.AreEqual(0, restarted.EconomicActivityDailyAggregates.Count());
			var monthly = restarted.EconomicActivityMonthlyAggregates.Single();
			Assert.AreEqual(new DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Utc), monthly.BucketUtc);
			Assert.AreEqual(3M, monthly.Amount);
			Assert.AreEqual(2L, monthly.EventCount);
			Assert.AreEqual(60M, monthly.GlobalBaseValue);
			Assert.IsFalse(EconomicJournalRetention.RunBatch(restarted,
				policy with { OpenWindows = [] }, now, 1));
		}

		using (var expired = new FuturemudDatabaseContext(options))
		{
			Assert.IsTrue(EconomicJournalRetention.RunBatch(expired,
				policy with { OpenWindows = [], MonthlyYears = 1 }, now, 1));
			Assert.AreEqual(0, expired.EconomicActivityMonthlyAggregates.Count());
		}
	}

	private static EconomicActivityRecord Record(long id, decimal amount) => new()
	{
		Id = id,
		RealDateTime = new DateTime(2024, 3, 8, 12, 0, 0, DateTimeKind.Utc),
		EconomicZoneId = 9,
		CurrencyId = 1,
		MudCalendarId = 5,
		MudYear = 2,
		MudMonth = 3,
		MudWeek = 4,
		MudDay = 8,
		ActivityType = (int)EconomicActivityType.ProgCurrencyGive,
		VolumeClassification = (int)EconomicVolumeClassification.Source,
		Amount = amount,
		GlobalBaseValue = amount * 20M,
		ReferenceType = "FutureProg",
		ReferenceId = 11
	};
}
