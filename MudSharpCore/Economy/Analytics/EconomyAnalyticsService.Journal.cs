#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Models;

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
			var query = FMDB.Context.EconomicActivityRecords.AsNoTracking()
				.Where(x => x.RealDateTime >= sinceUtc && (x.VolumeClassification & (SourceFlag | SinkFlag)) != 0);
			if (zoneId.HasValue) query = query.Where(x => x.EconomicZoneId == zoneId);
			if (referenceType is not null) query = query.Where(x => x.ReferenceType == referenceType && x.ReferenceId == referenceId);
			if (details)
			{
				var page = JournalPage(query, before);
				return new IssuanceReport(_issuanceCoverageStartUtc, [], page.Take(JournalPageSize).ToList(),
					page.Count > JournalPageSize ? page[JournalPageSize - 1].Id : null);
			}

			var totals = query.GroupBy(x => x.CurrencyId)
				.Select(g => new IssuanceTotal(g.Key,
					g.Sum(x => (x.VolumeClassification & SourceFlag) != 0 ? x.Amount : 0M),
					g.Sum(x => (x.VolumeClassification & SinkFlag) != 0 ? x.Amount : 0M), g.LongCount()))
				.ToList();
			return new IssuanceReport(_issuanceCoverageStartUtc, totals, [], null);
		}
	}

	public IReadOnlyList<EconomicJournalLine> BrowseJournal(DateTime sinceUtc, long? zoneId = null, long? before = null)
	{
		using (new FMDB())
		{
			var query = FMDB.Context.EconomicActivityRecords.AsNoTracking().Where(x => x.RealDateTime >= sinceUtc);
			if (zoneId.HasValue) query = query.Where(x => x.EconomicZoneId == zoneId);
			return JournalPage(query, before);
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
