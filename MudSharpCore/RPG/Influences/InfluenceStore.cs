#nullable enable
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp.RPG.Influences;

internal enum SiteBinding { Inherit, Override, Disabled }
internal sealed record SiteClaim(long Project, string Step, decimal From, bool Ready = false);
internal sealed record InfluenceSite(SiteBinding Binding = SiteBinding.Inherit, decimal? Value = null, bool Locked = false,
	decimal? Ward = null, DateTime? Expires = null, SiteClaim? Claim = null);
internal sealed record SiteRecord(long Revision, InfluenceSite Data);
internal sealed record WorkCredit(long Project, string Stage, string Transition, string Next, string[] Incidents);
internal sealed record InfluenceAudit(string Reason, string Result, InfluenceHistory? Finding = null,
	InfluenceReading? Before = null, InfluenceReading? After = null, long? OtherId = null,
	InfluenceReading? OtherBefore = null, InfluenceReading? OtherAfter = null,
	InfluenceSite? OldSite = null, InfluenceSite? NewSite = null, string? Source = null, WorkCredit? Credit = null);

/// <summary>
/// Isolate immediate operations from the deferred engine save session. Snapshots are detached.
/// A commit publishes its in-memory replacements only after the provider accepted the whole write.
/// </summary>
internal sealed class InfluenceStore(Func<FuturemudDatabaseContext>? createContext = null)
{
	public T Read<T>(Func<FuturemudDatabaseContext, T> query) => Run(query, false);

	private T Run<T>(Func<FuturemudDatabaseContext, T> action, bool writing)
	{
		if (createContext is not null)
		{
			using var context = createContext();
			return action(context);
		}

		using (FMDB.BeginIndependentScope(requireWrites: writing))
		using (new FMDB())
		{
			return action(FMDB.Context);
		}
	}

	public InfluenceReceipt? Receipt(long scaleId, string operation) => Read(db =>
		db.InfluenceReceipts.AsNoTracking().SingleOrDefault(x => x.ScaleId == scaleId && x.Operation == operation));

	public InfluenceHistory? Finding(long scaleId, long characterId, string incident)
	{
		var details = Read(db => db.InfluenceReceipts.AsNoTracking()
			.Where(x => x.ScaleId == scaleId && x.CharacterId == characterId && x.Incident == incident &&
				(x.Kind == "finding" || x.Kind == "resolution" || x.Kind == "correction"))
			.OrderByDescending(x => x.Id)
			.Select(x => x.Details)
			.FirstOrDefault());
		return details is null ? null : InfluenceJson.Read<InfluenceAudit>(details).Finding;
	}

	public void SaveDefinition(InfluenceScale row, InfluenceReceipt receipt) => Run(db =>
	{
		using var transaction = db.Database.IsRelational() ? db.Database.BeginTransaction() : null;
		if (row.Id == 0)
		{
			db.InfluenceScales.Add(row);
			db.SaveChanges();
			receipt.ScaleId = row.Id;
		}
		else
		{
			db.InfluenceScales.Update(row).Property(x => x.Revision).OriginalValue = row.Revision - 1;
		}

		db.InfluenceReceipts.Add(receipt);
		db.SaveChanges();
		transaction?.Commit();
		return true;
	}, true);

	public void Commit(IEnumerable<CharacterInfluence> people, IEnumerable<RoomInfluence> sites,
		IEnumerable<InfluenceReceipt> receipts, Action<FuturemudDatabaseContext>? extra = null) => Run(db =>
	{
		foreach (var row in people)
		{
			if (row.Revision == 1) db.CharacterInfluences.Add(row);
			else db.CharacterInfluences.Update(row).Property(x => x.Revision).OriginalValue = row.Revision - 1;
		}

		foreach (var row in sites)
		{
			if (row.Revision == 1) db.RoomInfluences.Add(row);
			else db.RoomInfluences.Update(row).Property(x => x.Revision).OriginalValue = row.Revision - 1;
		}

		db.InfluenceReceipts.AddRange(receipts);
		extra?.Invoke(db);
		db.SaveChanges();
		return true;
	}, true);
}
