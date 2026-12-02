#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Models;
using System.Data;

namespace MudSharp.Economy.Analytics;

public sealed partial class EconomyAnalyticsService
{
	internal const int JournalPageSize = 50;
	private const int SourceFlag = (int)EconomicVolumeClassification.Source;
	private const int SinkFlag = (int)EconomicVolumeClassification.Sink;

	// Use committed rows throughout. Only those have durable cursor IDs and survive a restart.
	public IssuanceReport GetIssuance(DateTime sinceUtc, long? zoneId = null, string? referenceType = null,
		long? referenceId = null, bool details = false, long? before = null)
	{
		using (new FMDB())
		{
			using var transaction = FMDB.Context.Database.IsRelational() && FMDB.Context.Database.CurrentTransaction is null
				? FMDB.Context.Database.BeginTransaction(IsolationLevel.RepeatableRead)
				: null;
			sinceUtc = DateTime.SpecifyKind(sinceUtc, DateTimeKind.Utc);
			var query = FMDB.Context.EconomicActivityRecords.AsNoTracking()
				.Where(x => x.RealDateTime >= sinceUtc && (x.VolumeClassification & (SourceFlag | SinkFlag)) != 0);
			if (zoneId.HasValue) query = query.Where(x => x.EconomicZoneId == zoneId);
			if (referenceType is not null) query = query.Where(x => x.ReferenceType == referenceType && x.ReferenceId == referenceId);
			if (details)
			{
				var page = JournalPage(query, before);
				transaction?.Commit();
				return new IssuanceReport(_issuanceCoverageStartUtc, [], page.Take(JournalPageSize).ToList(),
					page.Count > JournalPageSize ? page[JournalPageSize - 1].Id : null);
			}

			var totals = query.GroupBy(x => x.CurrencyId)
				.Select(g => new IssuanceTotal(g.Key,
					g.Sum(x => (x.VolumeClassification & SourceFlag) != 0 ? x.Amount : 0M),
					g.Sum(x => (x.VolumeClassification & SinkFlag) != 0 ? x.Amount : 0M), g.LongCount()))
				.ToList().ToDictionary(x => x.CurrencyId);
			var dailySource = FMDB.Context.EconomicActivityDailyAggregates.AsNoTracking()
				.Where(x =>
				            ((x.VolumeClassification & (SourceFlag | SinkFlag)) != 0));
			if (zoneId.HasValue) dailySource = dailySource.Where(x => x.ZoneId == zoneId.Value);
			var incompleteBucketCoverage = sinceUtc != UtcDay(sinceUtc) &&
			                              dailySource.Any(x => x.BucketUtc == UtcDay(sinceUtc));
			var firstFullDay = sinceUtc == UtcDay(sinceUtc) ? sinceUtc : UtcDay(sinceUtc).AddDays(1);
			var daily = dailySource.Where(x => x.BucketUtc >= firstFullDay);
			if (referenceType is not null)
				daily = daily.Where(x => x.AttributionType == referenceType && x.AttributionId == referenceId);
			foreach (var row in daily.GroupBy(x => x.CurrencyId).Select(g => new IssuanceTotal(g.Key,
			             g.Sum(x => (x.VolumeClassification & SourceFlag) != 0 ? x.Amount : 0M),
			             g.Sum(x => (x.VolumeClassification & SinkFlag) != 0 ? x.Amount : 0M), g.Sum(x => x.EventCount))))
			{
				AddIssuanceTotal(totals, row);
			}

			var monthlySource = FMDB.Context.EconomicActivityMonthlyAggregates.AsNoTracking()
				.Where(x => (x.VolumeClassification & (SourceFlag | SinkFlag)) != 0);
			if (zoneId.HasValue) monthlySource = monthlySource.Where(x => x.ZoneId == zoneId.Value);
			var monthStart = UtcMonth(sinceUtc);
			var partialMonthExists = sinceUtc != monthStart && monthlySource.Any(x => x.BucketUtc == monthStart);
			incompleteBucketCoverage |= partialMonthExists;
			var firstFullMonth = sinceUtc == monthStart ? monthStart : monthStart.AddMonths(1);
			var monthly = monthlySource.Where(x => x.BucketUtc >= firstFullMonth);
			// Monthly summaries intentionally drop attribution. Filtered reports cannot claim rows they cannot identify.
			var attributionUnavailable = referenceType is not null && monthly.Any();
			if (referenceType is null)
			{
				foreach (var row in monthly.GroupBy(x => x.CurrencyId).Select(g => new IssuanceTotal(g.Key,
				             g.Sum(x => (x.VolumeClassification & SourceFlag) != 0 ? x.Amount : 0M),
				             g.Sum(x => (x.VolumeClassification & SinkFlag) != 0 ? x.Amount : 0M), g.Sum(x => x.EventCount))))
				{
					AddIssuanceTotal(totals, row);
				}
			}
			transaction?.Commit();
			return new IssuanceReport(_issuanceCoverageStartUtc, totals.Values.ToList(), [], null)
			{
				IncompleteBucketCoverage = incompleteBucketCoverage,
				AttributionUnavailable = attributionUnavailable
			};
		}
	}

	private static void AddIssuanceTotal(IDictionary<long, IssuanceTotal> totals, IssuanceTotal row)
	{
		if (totals.TryGetValue(row.CurrencyId, out var existing))
		{
			totals[row.CurrencyId] = new IssuanceTotal(row.CurrencyId, existing.Issued + row.Issued,
				existing.Retired + row.Retired, existing.Entries + row.Entries);
		}
		else
		{
			totals[row.CurrencyId] = row;
		}
	}

	private static DateTime UtcDay(DateTime value) => DateTime.SpecifyKind(value.Date, DateTimeKind.Utc);
	private static DateTime UtcMonth(DateTime value) => new(value.Year, value.Month, 1, 0, 0, 0, DateTimeKind.Utc);

	public IReadOnlyList<EconomicJournalLine> BrowseJournal(DateTime sinceUtc, long? zoneId = null, long? before = null)
	{
		using (new FMDB())
		{
			var query = FMDB.Context.EconomicActivityRecords.AsNoTracking().Where(x => x.RealDateTime >= sinceUtc);
			if (zoneId.HasValue) query = query.Where(x => x.EconomicZoneId == zoneId);
			return JournalPage(query, before);
		}
	}

	/// <summary>Returns bounded daily/monthly aggregate history across all retained journal tiers.</summary>
	public EconomicJournalHistory BrowseJournalHistory(DateTime sinceUtc, DateTime untilUtc, long? zoneId = null,
		long? currencyId = null, int maximumRows = 1000)
	{
		if (maximumRows is < 1 or > 5000) throw new ArgumentOutOfRangeException(nameof(maximumRows));
		sinceUtc = DateTime.SpecifyKind(sinceUtc, DateTimeKind.Utc);
		untilUtc = DateTime.SpecifyKind(untilUtc, DateTimeKind.Utc);
		if (sinceUtc >= untilUtc) throw new ArgumentException("The journal history start must precede its end.", nameof(sinceUtc));
		using (new FMDB())
		{
			using var transaction = FMDB.Context.Database.IsRelational() && FMDB.Context.Database.CurrentTransaction is null
				? FMDB.Context.Database.BeginTransaction(IsolationLevel.RepeatableRead)
				: null;
			var rawQuery = FMDB.Context.EconomicActivityRecords.AsNoTracking()
				.Where(x => x.RealDateTime >= sinceUtc && x.RealDateTime < untilUtc);
			if (zoneId.HasValue) rawQuery = rawQuery.Where(x => x.EconomicZoneId == zoneId.Value);
			if (currencyId.HasValue) rawQuery = rawQuery.Where(x => x.CurrencyId == currencyId.Value);
			var raw = rawQuery.GroupBy(x => new
				{
					Bucket = x.RealDateTime.Date, x.EconomicZoneId, x.CurrencyId, x.ActivityType,
					x.VolumeClassification,
					PcInvolved = x.SourceControlBucket == 0 || x.SourceControlBucket == 1 ||
					            x.DestinationControlBucket == 0 || x.DestinationControlBucket == 1,
					AttributionType = (x.VolumeClassification & (SourceFlag | SinkFlag)) == 0
						? null : x.ReferenceType ?? x.SourceType ?? x.DestinationType,
					AttributionId = (x.VolumeClassification & (SourceFlag | SinkFlag)) == 0
						? null : x.ReferenceId ?? x.SourceId ?? x.DestinationId
				})
				.Select(g => new EconomicJournalAggregate(g.Key.Bucket, EconomicJournalBucketGranularity.Detail,
					g.Key.EconomicZoneId, g.Key.CurrencyId, (EconomicActivityType)g.Key.ActivityType,
					(EconomicVolumeClassification)g.Key.VolumeClassification, g.LongCount(), g.Sum(x => x.Amount),
					g.Sum(x => x.GlobalBaseValue), g.Key.PcInvolved,
					g.Sum(x => x.DestinationControlBucket == 0 && x.DestinationType == "Character" &&
					          (x.VolumeClassification & (1 | 2 | 8 | 16)) != 0 ? x.Amount : 0M),
					g.Sum(x => x.DestinationControlBucket == 0 && x.DestinationType == "Character" &&
					          (x.VolumeClassification & (1 | 2 | 8 | 16)) != 0 ? x.GlobalBaseValue : 0M),
					g.Key.AttributionType, g.Key.AttributionId))
				.OrderByDescending(x => x.BucketUtc).ThenBy(x => x.CurrencyId).ThenBy(x => x.Activity)
				.Take(maximumRows + 1).ToList();

			var firstFullDay = sinceUtc == UtcDay(sinceUtc) ? sinceUtc : UtcDay(sinceUtc).AddDays(1);
			var lastFullDayExclusive = UtcDay(untilUtc);
			var dailyQuery = FMDB.Context.EconomicActivityDailyAggregates.AsNoTracking()
				.Where(x => x.BucketUtc >= firstFullDay && x.BucketUtc < lastFullDayExclusive);
			if (zoneId.HasValue) dailyQuery = dailyQuery.Where(x => x.ZoneId == zoneId.Value);
			if (currencyId.HasValue) dailyQuery = dailyQuery.Where(x => x.CurrencyId == currencyId.Value);
			var daily = dailyQuery.OrderByDescending(x => x.BucketUtc).ThenBy(x => x.CurrencyId)
				.ThenBy(x => x.ActivityType).Take(maximumRows + 1).ToList()
				.Select(x => new EconomicJournalAggregate(x.BucketUtc, EconomicJournalBucketGranularity.Day,
					x.ZoneId == 0 ? null : x.ZoneId, x.CurrencyId, (EconomicActivityType)x.ActivityType,
					(EconomicVolumeClassification)x.VolumeClassification, x.EventCount, x.Amount, x.GlobalBaseValue,
					x.PcInvolved, x.PcIncomeAmount, x.PcIncomeGlobalBaseValue,
					string.IsNullOrEmpty(x.AttributionType) ? null : x.AttributionType,
					x.AttributionId == 0 ? null : x.AttributionId)).ToList();

			var firstFullMonth = sinceUtc == UtcMonth(sinceUtc) ? sinceUtc : UtcMonth(sinceUtc).AddMonths(1);
			var lastFullMonthExclusive = UtcMonth(untilUtc);
			var monthlyQuery = FMDB.Context.EconomicActivityMonthlyAggregates.AsNoTracking()
				.Where(x => x.BucketUtc >= firstFullMonth && x.BucketUtc < lastFullMonthExclusive);
			if (zoneId.HasValue) monthlyQuery = monthlyQuery.Where(x => x.ZoneId == zoneId.Value);
			if (currencyId.HasValue) monthlyQuery = monthlyQuery.Where(x => x.CurrencyId == currencyId.Value);
			var monthly = monthlyQuery.OrderByDescending(x => x.BucketUtc).ThenBy(x => x.CurrencyId)
				.ThenBy(x => x.ActivityType).Take(maximumRows + 1).ToList()
				.Select(x => new EconomicJournalAggregate(x.BucketUtc, EconomicJournalBucketGranularity.Month,
					x.ZoneId == 0 ? null : x.ZoneId, x.CurrencyId, (EconomicActivityType)x.ActivityType,
					(EconomicVolumeClassification)x.VolumeClassification, x.EventCount, x.Amount, x.GlobalBaseValue,
					x.PcInvolved, x.PcIncomeAmount, x.PcIncomeGlobalBaseValue, null, null)).ToList();

			var merged = raw.Concat(daily.Take(maximumRows + 1)).Concat(monthly.Take(maximumRows + 1))
				.OrderByDescending(x => x.BucketUtc).ThenBy(x => x.CurrencyId).ThenBy(x => x.Activity)
				.Take(maximumRows + 1).ToList();
			transaction?.Commit();
			return new EconomicJournalHistory(merged.Take(maximumRows).ToList(),
				raw.Count > maximumRows || daily.Count > maximumRows || monthly.Count > maximumRows || merged.Count > maximumRows);
		}
	}

	public IReadOnlyList<EconomicJournalLine> GetSettlement(string referenceType, long referenceId, long? before = null)
	{
		using (new FMDB())
		{
			return JournalPage(FMDB.Context.EconomicActivityRecords.AsNoTracking()
				.Where(x => x.ReferenceType == referenceType && x.ReferenceId == referenceId), before);
		}
	}

	private static List<EconomicJournalLine> JournalPage(IQueryable<EconomicActivityRecord> query, long? before)
	{
		if (before.HasValue)
		{
			var cursor = query.Where(x => x.Id == before.Value).Select(x => (DateTime?)x.RealDateTime).FirstOrDefault();
			if (!cursor.HasValue) return [];
			query = query.Where(x => x.RealDateTime < cursor.Value || (x.RealDateTime == cursor.Value && x.Id < before.Value));
		}
		return query.OrderByDescending(x => x.RealDateTime).ThenByDescending(x => x.Id)
			.Take(JournalPageSize + 1)
			.Select(x => new EconomicJournalLine(x.Id, x.RealDateTime, x.CurrencyId, x.Amount, (EconomicActivityType)x.ActivityType,
				(EconomicVolumeClassification)x.VolumeClassification, x.EconomicZoneId, x.SourceType, x.SourceId,
				x.DestinationType, x.DestinationId, x.ReferenceType, x.ReferenceId, x.ReferenceText)).ToList();
	}
}
