#nullable enable

using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Models;

namespace MudSharp.Economy.Analytics;

public static class EconomicSnapshotRetention
{
	private const int DailyTier = 1;
	private const int MonthlyTier = 2;

	/// <summary>Compacts one bounded batch. The caller owns the transaction and worker serialization.</summary>
	public static bool RunBatch(FuturemudDatabaseContext db, EconomyRetentionPolicy policy, DateTime nowUtc,
		int batchSize)
	{
		ArgumentNullException.ThrowIfNull(db);
		ArgumentNullException.ThrowIfNull(policy);
		if (batchSize < 1) throw new ArgumentOutOfRangeException(nameof(batchSize));

		nowUtc = DateTime.SpecifyKind(nowUtc, DateTimeKind.Utc);
		var detailCutoff = DateTime.SpecifyKind(policy.DetailCutoff(nowUtc), DateTimeKind.Utc);
		var dailyCutoff = DateTime.SpecifyKind(policy.DailyCutoff(nowUtc), DateTimeKind.Utc);
		var monthlyCutoff = policy.MonthlyCutoff(nowUtc) is { } cutoff
			? DateTime.SpecifyKind(cutoff, DateTimeKind.Utc)
			: (DateTime?)null;
		var didWork = false;

		// Startup reads the latest capture and the latest scheduled capture independently.
		var latestCaptureId = db.EconomySnapshots.AsNoTracking()
			.OrderByDescending(x => x.RealDateTime).ThenByDescending(x => x.Id)
			.Select(x => (long?)x.Id).FirstOrDefault();
		var schedulerWatermarkId = db.EconomySnapshots.AsNoTracking()
			.Where(x => x.Reason == (int)EconomySnapshotReason.Baseline || x.Reason == (int)EconomySnapshotReason.Periodic)
			.OrderByDescending(x => x.RealDateTime).ThenByDescending(x => x.Id)
			.Select(x => (long?)x.Id).FirstOrDefault();

		var snapshots = db.EconomySnapshots
			.Where(x => x.RealDateTime < detailCutoff &&
			            (x.Entries.Any() || (x.Id != schedulerWatermarkId && x.Id != latestCaptureId)))
			.OrderBy(x => x.RealDateTime).ThenBy(x => x.Id)
			.Take(batchSize)
			.Include(x => x.Entries)
			.ToList();
		foreach (var snapshot in snapshots)
		{
			if (snapshot.Entries.Count > 0)
			{
				var observedAt = DateTime.SpecifyKind(snapshot.RealDateTime, DateTimeKind.Utc);
				var bucketStart = UtcDayStart(observedAt);
				var isMonthly = bucketStart < dailyCutoff;
				if (isMonthly) bucketStart = UtcMonthStart(observedAt);
				var discardMonthly = isMonthly && monthlyCutoff.HasValue && bucketStart < monthlyCutoff.Value;
				if (!discardMonthly)
				{
					var tier = isMonthly ? MonthlyTier : DailyTier;
					// CurrencyId zero is the all-currency series. Summing each snapshot first keeps
					// extrema tied to one whole observation instead of combining different currency peaks.
					foreach (var series in snapshot.Entries.GroupBy(x => x.Metric))
					{
						var value = series.Sum(x => x.GlobalBaseValue);
						MergeObservation(db, tier, bucketStart, snapshot.EconomicZoneId, 0L,
							series.Key, value, observedAt, snapshot.Id);
					}

					foreach (var series in snapshot.Entries.GroupBy(x => new { x.CurrencyId, x.Metric }))
					{
						var value = series.Sum(x => x.GlobalBaseValue);
						MergeObservation(db, tier, bucketStart, snapshot.EconomicZoneId, series.Key.CurrencyId,
							series.Key.Metric, value, observedAt, snapshot.Id);
					}
				}
			}

			// The two startup timestamps need only their headers.
			if (snapshot.Id == schedulerWatermarkId || snapshot.Id == latestCaptureId)
			{
				db.EconomySnapshotEntries.RemoveRange(snapshot.Entries);
			}
			else
			{
				db.EconomySnapshots.Remove(snapshot);
			}
			didWork = true;
		}

		var dailySamples = db.EconomySnapshotRetentionSamples
			.Where(x => x.Tier == DailyTier && x.BucketStartUtc < dailyCutoff)
			.OrderBy(x => x.BucketStartUtc).ThenBy(x => x.Id)
			.Take(batchSize).ToList();
		foreach (var daily in dailySamples)
		{
			if (!monthlyCutoff.HasValue || daily.BucketStartUtc >= monthlyCutoff.Value)
			{
				MergeDailyIntoMonthly(db, daily);
			}
			db.EconomySnapshotRetentionSamples.Remove(daily);
			didWork = true;
		}

		if (monthlyCutoff.HasValue)
		{
			var expiredSamples = db.EconomySnapshotRetentionSamples
				.Where(x => x.Tier == MonthlyTier && x.BucketStartUtc < monthlyCutoff.Value)
				.OrderBy(x => x.BucketStartUtc).ThenBy(x => x.Id)
				.Take(batchSize).ToList();
			if (expiredSamples.Count > 0)
			{
				db.EconomySnapshotRetentionSamples.RemoveRange(expiredSamples);
				didWork = true;
			}
		}

		return didWork;
	}

	private static void MergeObservation(FuturemudDatabaseContext db, int tier, DateTime bucketStart,
		long? zoneId, long currencyId, int metric, decimal value, DateTime observedAt, long snapshotId)
	{
		var scopeId = zoneId ?? 0L;
		var sample = db.EconomySnapshotRetentionSamples.Local.FirstOrDefault(x => x.Tier == tier &&
			x.BucketStartUtc == bucketStart && x.EconomicZoneId == scopeId &&
			x.CurrencyId == currencyId && x.Metric == metric) ??
			db.EconomySnapshotRetentionSamples.FirstOrDefault(x => x.Tier == tier &&
				x.BucketStartUtc == bucketStart && x.EconomicZoneId == scopeId &&
				x.CurrencyId == currencyId && x.Metric == metric);
		if (sample is null)
		{
			db.EconomySnapshotRetentionSamples.Add(new EconomySnapshotRetentionSample
			{
				Tier = tier,
				BucketStartUtc = bucketStart,
				EconomicZoneId = scopeId,
				CurrencyId = currencyId,
				Metric = metric,
				LowGlobalBaseValue = value,
				LowObservedAtUtc = observedAt,
				LowSnapshotId = snapshotId,
				HighGlobalBaseValue = value,
				HighObservedAtUtc = observedAt,
				HighSnapshotId = snapshotId,
				ClosingGlobalBaseValue = value,
				ClosingObservedAtUtc = observedAt,
				ClosingSnapshotId = snapshotId
			});
			return;
		}

		if (value < sample.LowGlobalBaseValue ||
		    value == sample.LowGlobalBaseValue && IsEarlier(observedAt, snapshotId, sample.LowObservedAtUtc, sample.LowSnapshotId))
		{
			sample.LowGlobalBaseValue = value;
			sample.LowObservedAtUtc = observedAt;
			sample.LowSnapshotId = snapshotId;
		}

		if (value > sample.HighGlobalBaseValue ||
		    value == sample.HighGlobalBaseValue && IsEarlier(observedAt, snapshotId, sample.HighObservedAtUtc, sample.HighSnapshotId))
		{
			sample.HighGlobalBaseValue = value;
			sample.HighObservedAtUtc = observedAt;
			sample.HighSnapshotId = snapshotId;
		}

		if (IsLater(observedAt, snapshotId, sample.ClosingObservedAtUtc, sample.ClosingSnapshotId))
		{
			sample.ClosingGlobalBaseValue = value;
			sample.ClosingObservedAtUtc = observedAt;
			sample.ClosingSnapshotId = snapshotId;
		}
	}

	private static void MergeDailyIntoMonthly(FuturemudDatabaseContext db, EconomySnapshotRetentionSample daily)
	{
		var monthStart = UtcMonthStart(daily.BucketStartUtc);
		var monthly = db.EconomySnapshotRetentionSamples.Local.FirstOrDefault(x => x.Tier == MonthlyTier &&
			x.BucketStartUtc == monthStart && x.EconomicZoneId == daily.EconomicZoneId &&
			x.CurrencyId == daily.CurrencyId && x.Metric == daily.Metric) ??
			db.EconomySnapshotRetentionSamples.FirstOrDefault(x => x.Tier == MonthlyTier &&
				x.BucketStartUtc == monthStart && x.EconomicZoneId == daily.EconomicZoneId &&
				x.CurrencyId == daily.CurrencyId && x.Metric == daily.Metric);
		if (monthly is null)
		{
			db.EconomySnapshotRetentionSamples.Add(new EconomySnapshotRetentionSample
			{
				Tier = MonthlyTier,
				BucketStartUtc = monthStart,
				EconomicZoneId = daily.EconomicZoneId,
				CurrencyId = daily.CurrencyId,
				Metric = daily.Metric,
				LowGlobalBaseValue = daily.LowGlobalBaseValue,
				LowObservedAtUtc = daily.LowObservedAtUtc,
				LowSnapshotId = daily.LowSnapshotId,
				HighGlobalBaseValue = daily.HighGlobalBaseValue,
				HighObservedAtUtc = daily.HighObservedAtUtc,
				HighSnapshotId = daily.HighSnapshotId,
				ClosingGlobalBaseValue = daily.ClosingGlobalBaseValue,
				ClosingObservedAtUtc = daily.ClosingObservedAtUtc,
				ClosingSnapshotId = daily.ClosingSnapshotId
			});
			return;
		}

		if (daily.LowGlobalBaseValue < monthly.LowGlobalBaseValue ||
		    daily.LowGlobalBaseValue == monthly.LowGlobalBaseValue &&
		    IsEarlier(daily.LowObservedAtUtc, daily.LowSnapshotId, monthly.LowObservedAtUtc, monthly.LowSnapshotId))
		{
			monthly.LowGlobalBaseValue = daily.LowGlobalBaseValue;
			monthly.LowObservedAtUtc = daily.LowObservedAtUtc;
			monthly.LowSnapshotId = daily.LowSnapshotId;
		}

		if (daily.HighGlobalBaseValue > monthly.HighGlobalBaseValue ||
		    daily.HighGlobalBaseValue == monthly.HighGlobalBaseValue &&
		    IsEarlier(daily.HighObservedAtUtc, daily.HighSnapshotId, monthly.HighObservedAtUtc, monthly.HighSnapshotId))
		{
			monthly.HighGlobalBaseValue = daily.HighGlobalBaseValue;
			monthly.HighObservedAtUtc = daily.HighObservedAtUtc;
			monthly.HighSnapshotId = daily.HighSnapshotId;
		}

		if (IsLater(daily.ClosingObservedAtUtc, daily.ClosingSnapshotId,
			    monthly.ClosingObservedAtUtc, monthly.ClosingSnapshotId))
		{
			monthly.ClosingGlobalBaseValue = daily.ClosingGlobalBaseValue;
			monthly.ClosingObservedAtUtc = daily.ClosingObservedAtUtc;
			monthly.ClosingSnapshotId = daily.ClosingSnapshotId;
		}
	}

	private static bool IsEarlier(DateTime time, long id, DateTime otherTime, long otherId) =>
		time < otherTime || time == otherTime && id < otherId;

	private static bool IsLater(DateTime time, long id, DateTime otherTime, long otherId) =>
		time > otherTime || time == otherTime && id > otherId;

	private static DateTime UtcDayStart(DateTime value) =>
		new(value.Year, value.Month, value.Day, 0, 0, 0, DateTimeKind.Utc);

	private static DateTime UtcMonthStart(DateTime value) =>
		new(value.Year, value.Month, 1, 0, 0, 0, DateTimeKind.Utc);
}
