#nullable enable

using System.Data;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Models;

namespace MudSharp.Economy.Analytics;

public sealed partial class EconomyAnalyticsService
{
	/// <summary>Shows the retained contribution only. Calendar and fiscal dimensions can split one journal day.</summary>
	public EconomicSearchArchiveReport SearchTransactionArchives(EconomicSearchRequest request)
	{
		ValidateSearch(request, true);
		using var scope = new FMDB();
		return SearchTransactionArchives(FMDB.Context, request);
	}

	internal static EconomicSearchArchiveReport SearchTransactionArchives(FuturemudDatabaseContext db,
		EconomicSearchRequest request)
	{
		ValidateSearch(request, true);
		using var snapshot = db.Database.IsRelational() && db.Database.CurrentTransaction is null
			? db.Database.BeginTransaction(IsolationLevel.RepeatableRead) : null;
		var rows = new List<EconomicSearchArchiveRow>();
		var endDay = request.ToUtc.Date;
		var endMonth = new DateTime(endDay.Year, endDay.Month, 1);
		var type = request.Subject.Type;
		var id = request.Subject.Id;
		if (request.Ledger is null or EconomicSearchLedger.Journal)
		{
			const int issued = (int)EconomicVolumeClassification.Source;
			const int retired = (int)EconomicVolumeClassification.Sink;
			var journal = db.EconomicActivityDailyAggregates.AsNoTracking()
				.Where(x => x.AttributionType == type && x.AttributionId == id && (x.VolumeClassification & (issued | retired)) != 0 &&
				            x.BucketUtc >= request.FromUtc && x.BucketUtc < endDay);
			if (request.CurrencyId is { } currency) journal = journal.Where(x => x.CurrencyId == currency);
			rows.AddRange(journal.GroupBy(x => new { x.BucketUtc, x.CurrencyId })
				.OrderByDescending(g => g.Key.BucketUtc).ThenBy(g => g.Key.CurrencyId)
				.Select(g => new EconomicSearchArchiveRow(EconomicSearchLedger.Journal, g.Key.BucketUtc, false, g.Key.CurrencyId,
					g.Sum(x => x.EventCount), g.Sum(x => (x.VolumeClassification & issued) != 0 ? x.Amount : 0M),
					g.Sum(x => (x.VolumeClassification & retired) != 0 ? x.Amount : 0M), 0M))
				.Take(SearchGroupLimit + 1).ToList());
		}

		foreach (var source in Enum.GetValues<EconomicStatementSource>())
		{
			var ledger = source switch
			{
				EconomicStatementSource.Bank => EconomicSearchLedger.Bank,
				EconomicStatementSource.Shop => EconomicSearchLedger.Shop,
				_ => EconomicSearchLedger.Virtual
			};
			if (request.Ledger.HasValue && request.Ledger != ledger) continue;
			var statements = db.Set<EconomicStatementRetentionSummary>().AsNoTracking()
				.Where(x => x.SourceType == (int)source && x.OwnerType == type && x.OwnerId == id &&
				            x.CategoryKey == "__total" && x.PeriodStartUtc >= request.FromUtc &&
				            ((x.PeriodType == (int)EconomicStatementPeriodType.Daily && x.PeriodStartUtc < endDay) ||
				             (x.PeriodType == (int)EconomicStatementPeriodType.Monthly && x.PeriodStartUtc < endMonth)));
			if (request.CurrencyId is { } currency) statements = statements.Where(x => x.CurrencyId == currency);
			rows.AddRange(statements.OrderByDescending(x => x.PeriodStartUtc).ThenBy(x => x.CurrencyId).ThenBy(x => x.PeriodType)
				.Take(SearchGroupLimit + 1)
				.Select(x => new EconomicSearchArchiveRow(ledger, x.PeriodStartUtc, x.PeriodType == (int)EconomicStatementPeriodType.Monthly,
					x.CurrencyId == 0 ? null : x.CurrencyId, x.TransactionCount, x.Credits, x.Debits, x.Tax)).ToList());
		}

		snapshot?.Commit();
		return new EconomicSearchArchiveReport(rows.OrderByDescending(x => x.BucketUtc).ThenBy(x => x.Ledger)
			.ThenBy(x => x.CurrencyId).ThenBy(x => x.Monthly).Take(SearchGroupLimit).ToList(), rows.Count > SearchGroupLimit);
	}
}
