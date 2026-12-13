#nullable enable

using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Economy;
using MudSharp.Economy.Analytics;
using MudSharp.Framework;
using MudSharp.Models;

namespace MudSharp_Unit_Tests.Economy;

[TestClass]
public class EconomySnapshotRetentionTests
{
	[TestMethod]
	public void RunBatch_CompactsDailyAndMonthlySeriesWithoutAddingFlowObservations()
	{
		using var database = new InMemoryDatabaseTestScope();
		var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
		var policy = new EconomyRetentionPolicy(10, 1, 3);
		var first = AddSnapshot(database, 1, new DateTime(2026, 11, 1, 8, 0, 0, DateTimeKind.Utc), 5m, 2m);
		first.Entries.Add(new EconomySnapshotEntry { Id = 12, CurrencyId = 2,
			Metric = (int)EconomyHoldingMetric.CurrencyExchange, ControlBucket = 0, GlobalBaseValue = 30m });
		var second = AddSnapshot(database, 2, new DateTime(2026, 11, 1, 18, 0, 0, DateTimeKind.Utc), 7m, 3m);
		second.Entries.Add(new EconomySnapshotEntry { Id = 22, CurrencyId = 2,
			Metric = (int)EconomyHoldingMetric.CurrencyExchange, ControlBucket = 0, GlobalBaseValue = 2m });
		AddSnapshot(database, 3, new DateTime(2024, 6, 19, 12, 0, 0, DateTimeKind.Utc), 11m, 0m,
			zoneId: 42, currencyId: 2);
		database.Context.SaveChanges();

		Assert.IsTrue(EconomicSnapshotRetention.RunBatch(database.Context, policy, now, 10));
		database.Context.SaveChanges();

		var daily = database.Context.EconomySnapshotRetentionSamples.Single(x => x.Tier == 1 && x.CurrencyId == 0);
		Assert.AreEqual(new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc), daily.BucketStartUtc);
		Assert.AreEqual(12m, daily.LowGlobalBaseValue);
		Assert.AreEqual(37m, daily.HighGlobalBaseValue);
		Assert.AreEqual(12m, daily.ClosingGlobalBaseValue);
		Assert.AreEqual(2L, daily.ClosingSnapshotId);
		Assert.AreEqual(7m, database.Context.EconomySnapshotRetentionSamples.Single(x =>
			x.Tier == 1 && x.CurrencyId == 1).LowGlobalBaseValue);
		var monthly = database.Context.EconomySnapshotRetentionSamples.Single(x => x.Tier == 2 && x.CurrencyId == 0);
		Assert.AreEqual(new DateTime(2024, 6, 1), monthly.BucketStartUtc);
		Assert.AreEqual(42L, monthly.EconomicZoneId);
		Assert.AreEqual(11m, monthly.ClosingGlobalBaseValue);
		Assert.AreEqual(1, database.Context.EconomySnapshots.Count());
		Assert.AreEqual(2L, database.Context.EconomySnapshots.Single().Id);
		Assert.AreEqual(0, database.Context.EconomySnapshots.Single().Entries.Count);

		Assert.IsFalse(EconomicSnapshotRetention.RunBatch(database.Context, policy, now, 10));
	}

	[TestMethod]
	public void RunBatch_LateSnapshotUpdatesDailyRangeAndClosingObservation()
	{
		using var database = new InMemoryDatabaseTestScope();
		var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
		var policy = new EconomyRetentionPolicy(10, 1, 3);
		AddSnapshot(database, 20, new DateTime(2026, 11, 2, 14, 0, 0, DateTimeKind.Utc), 12m, 0m);
		database.Context.SaveChanges();
		EconomicSnapshotRetention.RunBatch(database.Context, policy, now, 10);
		database.Context.SaveChanges();

		AddSnapshot(database, 21, new DateTime(2026, 11, 2, 16, 0, 0, DateTimeKind.Utc), 4m, 0m);
		database.Context.SaveChanges();
		Assert.IsTrue(EconomicSnapshotRetention.RunBatch(database.Context, policy, now, 10));
		database.Context.SaveChanges();

		var sample = database.Context.EconomySnapshotRetentionSamples.Single(x => x.CurrencyId == 0);
		Assert.AreEqual(4m, sample.LowGlobalBaseValue);
		Assert.AreEqual(12m, sample.HighGlobalBaseValue);
		Assert.AreEqual(4m, sample.ClosingGlobalBaseValue);
		Assert.AreEqual(21L, sample.ClosingSnapshotId);
	}

	[TestMethod]
	public void RunBatch_PreservesLatestManualAndScheduledCaptureTimes()
	{
		using var database = new InMemoryDatabaseTestScope();
		var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
		var policy = new EconomyRetentionPolicy(10, 1, 3);
		AddSnapshot(database, 30, new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc), 1m, 0m,
			reason: EconomySnapshotReason.Baseline);
		AddSnapshot(database, 31, new DateTime(2026, 10, 2, 0, 0, 0, DateTimeKind.Utc), 2m, 0m,
			reason: EconomySnapshotReason.Periodic);
		AddSnapshot(database, 32, new DateTime(2026, 10, 3, 0, 0, 0, DateTimeKind.Utc), 3m, 0m,
			reason: EconomySnapshotReason.Periodic);
		AddSnapshot(database, 33, new DateTime(2026, 10, 4, 0, 0, 0, DateTimeKind.Utc), 4m, 0m,
			reason: EconomySnapshotReason.Manual);
		database.Context.SaveChanges();

		Assert.IsTrue(EconomicSnapshotRetention.RunBatch(database.Context, policy, now, 10));
		database.Context.SaveChanges();

		CollectionAssert.AreEqual(new long[] { 32, 33 }, database.Context.EconomySnapshots.OrderBy(x => x.Id).Select(x => x.Id).ToList());
		Assert.IsFalse(database.Context.EconomySnapshotEntries.Any());
		Assert.AreEqual(8, database.Context.EconomySnapshotRetentionSamples.Count());
	}

	[TestMethod]
	public void GetTrends_UsesWholeObservationExtremaAndCurrencySpecificSeries()
	{
		using var database = new InMemoryDatabaseTestScope();
		var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
		var policy = new EconomyRetentionPolicy(10, 1, 3);
		var first = AddSnapshot(database, 40, new DateTime(2026, 10, 1, 8, 0, 0, DateTimeKind.Utc),
			10m, 0m, currencyId: 1, metric: EconomyHoldingMetric.BankReserves);
		first.Entries.Add(new EconomySnapshotEntry { Id = 402, CurrencyId = 2,
			Metric = (int)EconomyHoldingMetric.BankReserves, GlobalBaseValue = 2m });
		var second = AddSnapshot(database, 41, new DateTime(2026, 10, 1, 18, 0, 0, DateTimeKind.Utc),
			1m, 0m, currencyId: 1, metric: EconomyHoldingMetric.BankReserves);
		second.Entries.Add(new EconomySnapshotEntry { Id = 412, CurrencyId = 2,
			Metric = (int)EconomyHoldingMetric.BankReserves, GlobalBaseValue = 20m });
		database.Context.SaveChanges();
		EconomicSnapshotRetention.RunBatch(database.Context, policy, now, 10);
		database.Context.SaveChanges();

		var service = new EconomyAnalyticsService(Mock.Of<IFuturemud>());
		var world = service.GetTrends(EconomyHoldingMetric.BankReserves, null).Single();
		Assert.AreEqual(21m, world.GlobalBaseValue);
		Assert.AreEqual(12m, world.LowGlobalBaseValue);
		Assert.AreEqual(21m, world.HighGlobalBaseValue);
		var firstCurrency = service.GetTrends(EconomyHoldingMetric.BankReserves, null, currencyId: 1).Single();
		Assert.AreEqual(1m, firstCurrency.GlobalBaseValue);
		Assert.AreEqual(1m, firstCurrency.LowGlobalBaseValue);
		Assert.AreEqual(10m, firstCurrency.HighGlobalBaseValue);
	}

	private static EconomySnapshot AddSnapshot(InMemoryDatabaseTestScope database, long id, DateTime at,
		decimal firstBucket, decimal secondBucket, long? zoneId = null, long currencyId = 1,
		EconomySnapshotReason reason = EconomySnapshotReason.Periodic,
		EconomyHoldingMetric metric = EconomyHoldingMetric.CurrencyExchange)
	{
		var snapshot = new EconomySnapshot
		{
			Id = id,
			RealDateTime = at,
			EconomicZoneId = zoneId,
			Reason = (int)reason
		};
		snapshot.Entries.Add(new EconomySnapshotEntry
		{
			Id = id * 10,
			CurrencyId = currencyId,
			Metric = (int)metric,
			ControlBucket = 0,
			GlobalBaseValue = firstBucket
		});
		if (secondBucket != 0m)
		{
			snapshot.Entries.Add(new EconomySnapshotEntry
			{
				Id = id * 10 + 1,
				CurrencyId = currencyId,
				Metric = (int)metric,
				ControlBucket = 1,
				GlobalBaseValue = secondBucket
			});
		}
		database.Context.EconomySnapshots.Add(snapshot);
		return snapshot;
	}
}
