#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Models;
using System.Linq.Expressions;

namespace MudSharp.Economy.Analytics;

/// <summary>Moves committed journal rows through daily and monthly retention tiers.</summary>
public static class EconomicJournalRetention
{
	private sealed record DailyKey(DateTime BucketUtc, long ZoneId, long FinancialPeriodKey, long MudCalendarKey,
		int MudYearKey, int MudMonthKey, int MudWeekKey, int MudDayKey, long CurrencyId, int ActivityType,
		int Classification, string AttributionType, long AttributionId, bool PcInvolved);
	private sealed record MonthlyKey(DateTime BucketUtc, long ZoneId, long CurrencyId, int ActivityType,
		int Classification, bool PcInvolved);
	private sealed record Totals(decimal Amount, decimal Global, long Count, decimal PcIncome, decimal PcIncomeGlobal);

	/// <summary>
	/// Performs at most one bounded tier transition. The caller owns a transaction and serializes workers;
	/// upserts and source deletion therefore commit or roll back together, including after a restart.
	/// </summary>
	public static bool RunBatch(FuturemudDatabaseContext db, EconomyRetentionPolicy policy, DateTime nowUtc,
		int batchSize)
	{
		ArgumentNullException.ThrowIfNull(db);
		ArgumentNullException.ThrowIfNull(policy);
		if (batchSize < 1) throw new ArgumentOutOfRangeException(nameof(batchSize));
		nowUtc = DateTime.SpecifyKind(nowUtc, DateTimeKind.Utc);
		var worked = false;

		var details = db.EconomicActivityRecords
			.Where(x => x.RealDateTime < policy.DetailCutoff(nowUtc))
			.OrderBy(x => x.RealDateTime).ThenBy(x => x.Id)
			.Take(batchSize).ToList();
		if (details.Count > 0)
		{
			RollDetailsToDaily(db, details);
			db.EconomicActivityRecords.RemoveRange(details);
			db.SaveChanges();
			worked = true;
		}

		var dailyCutoff = policy.DailyCutoff(nowUtc);
		var dailyQuery = db.EconomicActivityDailyAggregates.Where(x => x.BucketUtc < dailyCutoff);
		foreach (var window in policy.OpenWindows)
		{
			var captured = window;
			dailyQuery = dailyQuery.Where(x => x.ZoneId != captured.ZoneId ||
				!((captured.FinancialPeriodId.HasValue && x.FinancialPeriodKey == captured.FinancialPeriodId.Value) ||
				  (captured.CalendarId.HasValue && x.MudCalendarKey == captured.CalendarId.Value &&
				   (!captured.MudYear.HasValue || x.MudYearKey == captured.MudYear.Value) &&
				   ((!captured.MudMonth.HasValue && !captured.MudWeek.HasValue) ||
				    (captured.MudMonth.HasValue && x.MudMonthKey == captured.MudMonth.Value) ||
				    (captured.MudWeek.HasValue && x.MudWeekKey == captured.MudWeek.Value)))));
		}
		var daily = dailyQuery
			.OrderBy(x => x.BucketUtc).ThenBy(x => x.Id)
			.Take(batchSize).ToList();
		if (daily.Count > 0)
		{
			RollDailyToMonthly(db, daily);
			db.EconomicActivityDailyAggregates.RemoveRange(daily);
			db.SaveChanges();
			worked = true;
		}

		if (policy.MonthlyCutoff(nowUtc) is { } monthlyCutoff)
		{
			var monthly = db.EconomicActivityMonthlyAggregates
				.Where(x => x.BucketUtc < monthlyCutoff)
				.OrderBy(x => x.BucketUtc).ThenBy(x => x.Id)
				.Take(batchSize).ToList();
			if (monthly.Count > 0)
			{
				db.EconomicActivityMonthlyAggregates.RemoveRange(monthly);
				db.SaveChanges();
				worked = true;
			}
		}

		return worked;
	}

	private static void RollDetailsToDaily(FuturemudDatabaseContext db, IReadOnlyCollection<EconomicActivityRecord> rows)
	{
		var grouped = rows.GroupBy(x => new DailyKey(UtcDay(x.RealDateTime), x.EconomicZoneId ?? 0L,
			x.FinancialPeriodId ?? 0L, x.MudCalendarId ?? 0L, x.MudYear ?? -1, x.MudMonth ?? -1,
			x.MudWeek ?? -1, x.MudDay ?? -1, x.CurrencyId, x.ActivityType, x.VolumeClassification,
			AttributionType(x), AttributionId(x), IsPcInvolved(x)))
			.ToDictionary(x => x.Key, x => new Totals(x.Sum(y => y.Amount), x.Sum(y => y.GlobalBaseValue), x.LongCount(),
				x.Sum(y => PcIncomeAmount(y)), x.Sum(y => PcIncomeGlobal(y))));
		var match = Expression.Lambda<Func<EconomicActivityDailyAggregate, bool>>(Expression.Constant(false),
			Expression.Parameter(typeof(EconomicActivityDailyAggregate), "x"));
		foreach (var key in grouped.Keys)
		{
			Expression<Func<EconomicActivityDailyAggregate, bool>> keyMatch = x => x.BucketUtc == key.BucketUtc &&
				x.ZoneId == key.ZoneId && x.FinancialPeriodKey == key.FinancialPeriodKey &&
				x.MudCalendarKey == key.MudCalendarKey && x.MudYearKey == key.MudYearKey &&
				x.MudMonthKey == key.MudMonthKey && x.MudWeekKey == key.MudWeekKey &&
				x.MudDayKey == key.MudDayKey && x.CurrencyId == key.CurrencyId &&
				x.ActivityType == key.ActivityType && x.VolumeClassification == key.Classification &&
				x.AttributionType == key.AttributionType && x.AttributionId == key.AttributionId &&
				x.PcInvolved == key.PcInvolved;
			match = Or(match, keyMatch);
		}
		var existing = db.EconomicActivityDailyAggregates.Where(match).ToList()
			.ToDictionary(x => new DailyKey(x.BucketUtc, x.ZoneId, x.FinancialPeriodKey, x.MudCalendarKey,
				x.MudYearKey, x.MudMonthKey, x.MudWeekKey, x.MudDayKey, x.CurrencyId, x.ActivityType,
				x.VolumeClassification, x.AttributionType, x.AttributionId, x.PcInvolved));
		foreach (var (key, total) in grouped)
		{
			if (!existing.TryGetValue(key, out var row))
			{
				row = new EconomicActivityDailyAggregate
				{
					BucketUtc = key.BucketUtc, ZoneId = key.ZoneId, FinancialPeriodKey = key.FinancialPeriodKey,
					MudCalendarKey = key.MudCalendarKey, MudYearKey = key.MudYearKey, MudMonthKey = key.MudMonthKey,
					MudWeekKey = key.MudWeekKey, MudDayKey = key.MudDayKey, CurrencyId = key.CurrencyId,
					ActivityType = key.ActivityType, VolumeClassification = key.Classification,
					AttributionType = key.AttributionType, AttributionId = key.AttributionId, PcInvolved = key.PcInvolved
				};
				db.EconomicActivityDailyAggregates.Add(row);
			}
			Add(row, total);
		}
	}

	private static void RollDailyToMonthly(FuturemudDatabaseContext db, IReadOnlyCollection<EconomicActivityDailyAggregate> rows)
	{
		var grouped = rows.GroupBy(x => new MonthlyKey(UtcMonth(x.BucketUtc), x.ZoneId, x.CurrencyId,
			x.ActivityType, x.VolumeClassification, x.PcInvolved))
			.ToDictionary(x => x.Key, x => new Totals(x.Sum(y => y.Amount), x.Sum(y => y.GlobalBaseValue),
				x.Sum(y => y.EventCount), x.Sum(y => y.PcIncomeAmount), x.Sum(y => y.PcIncomeGlobalBaseValue)));
		var match = Expression.Lambda<Func<EconomicActivityMonthlyAggregate, bool>>(Expression.Constant(false),
			Expression.Parameter(typeof(EconomicActivityMonthlyAggregate), "x"));
		foreach (var key in grouped.Keys)
		{
			Expression<Func<EconomicActivityMonthlyAggregate, bool>> keyMatch = x => x.BucketUtc == key.BucketUtc &&
				x.ZoneId == key.ZoneId && x.CurrencyId == key.CurrencyId && x.ActivityType == key.ActivityType &&
				x.VolumeClassification == key.Classification && x.PcInvolved == key.PcInvolved;
			match = Or(match, keyMatch);
		}
		var existing = db.EconomicActivityMonthlyAggregates.Where(match).ToList()
			.ToDictionary(x => new MonthlyKey(x.BucketUtc, x.ZoneId, x.CurrencyId, x.ActivityType,
				x.VolumeClassification, x.PcInvolved));
		foreach (var (key, total) in grouped)
		{
			if (!existing.TryGetValue(key, out var row))
			{
				row = new EconomicActivityMonthlyAggregate
				{
					BucketUtc = key.BucketUtc, ZoneId = key.ZoneId, CurrencyId = key.CurrencyId,
					ActivityType = key.ActivityType, VolumeClassification = key.Classification, PcInvolved = key.PcInvolved
				};
				db.EconomicActivityMonthlyAggregates.Add(row);
			}
			Add(row, total);
		}
	}

	private static Expression<Func<T, bool>> Or<T>(Expression<Func<T, bool>> left,
		Expression<Func<T, bool>> right)
	{
		var parameter = left.Parameters[0];
		var rightBody = new ReplaceParameterVisitor(right.Parameters[0], parameter).Visit(right.Body)!;
		return Expression.Lambda<Func<T, bool>>(Expression.OrElse(left.Body, rightBody), parameter);
	}

	private sealed class ReplaceParameterVisitor(ParameterExpression source, ParameterExpression destination)
		: ExpressionVisitor
	{
		protected override Expression VisitParameter(ParameterExpression node) =>
			node == source ? destination : base.VisitParameter(node);
	}

	private static void Add(EconomicActivityDailyAggregate row, Totals totals)
	{
		row.Amount += totals.Amount;
		row.GlobalBaseValue += totals.Global;
		row.EventCount += totals.Count;
		row.PcIncomeAmount += totals.PcIncome;
		row.PcIncomeGlobalBaseValue += totals.PcIncomeGlobal;
	}

	private static void Add(EconomicActivityMonthlyAggregate row, Totals totals)
	{
		row.Amount += totals.Amount;
		row.GlobalBaseValue += totals.Global;
		row.EventCount += totals.Count;
		row.PcIncomeAmount += totals.PcIncome;
		row.PcIncomeGlobalBaseValue += totals.PcIncomeGlobal;
	}

	private static DateTime UtcDay(DateTime value) => DateTime.SpecifyKind(value.Date, DateTimeKind.Utc);
	private static DateTime UtcMonth(DateTime value) => new(value.Year, value.Month, 1, 0, 0, 0, DateTimeKind.Utc);
	private static string AttributionType(EconomicActivityRecord row)
	{
		if ((row.VolumeClassification & (8 | 16)) == 0) return string.Empty;
		return row.ReferenceType ?? row.SourceType ?? row.DestinationType ?? string.Empty;
	}
	private static long AttributionId(EconomicActivityRecord row)
	{
		if ((row.VolumeClassification & (8 | 16)) == 0) return 0L;
		return row.ReferenceId ?? row.SourceId ?? row.DestinationId ?? 0L;
	}
	private static bool IsPcInvolved(EconomicActivityRecord row) =>
		row.SourceControlBucket is 0 or 1 || row.DestinationControlBucket is 0 or 1;
	private static bool IsPcIncome(EconomicActivityRecord row) => row.DestinationControlBucket == 0 &&
		row.DestinationType == "Character" && (row.VolumeClassification & (1 | 2 | 8 | 16)) != 0;
	private static decimal PcIncomeAmount(EconomicActivityRecord row) => IsPcIncome(row) ? row.Amount : 0M;
	private static decimal PcIncomeGlobal(EconomicActivityRecord row) => IsPcIncome(row) ? row.GlobalBaseValue : 0M;
}
