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

	public event Action<long>? Uncertain;

	public void SaveDefinition(InfluenceScale row, InfluenceReceipt receipt) =>
		Write(row, [], [], [receipt], null);

	public void Commit(IEnumerable<CharacterInfluence> people, IEnumerable<RoomInfluence> sites,
		IEnumerable<InfluenceReceipt> receipts, Action<FuturemudDatabaseContext>? extra = null) =>
		Write(null, people.ToArray(), sites.ToArray(), receipts.ToArray(), extra);

	private void Write(InfluenceScale? definition, CharacterInfluence[] people, RoomInfluence[] sites,
		InfluenceReceipt[] receipts, Action<FuturemudDatabaseContext>? extra)
	{
		var saving = false;
		try
		{
			Run(db =>
			{
				// Creation needs the database-assigned ID before inserting the first receipt. All
				// other operations, including the vessel, are one transactional SaveChanges.
				using var transaction = definition is { Id: 0 } && db.Database.IsRelational()
					? db.Database.BeginTransaction() : null;
				if (definition is { Id: 0 })
				{
					db.InfluenceScales.Add(definition);
					saving = true;
					db.SaveChanges();
					receipts.Single().ScaleId = definition.Id;
				}
				else if (definition is not null)
					db.InfluenceScales.Update(definition).Property(x => x.Revision).OriginalValue = definition.Revision - 1;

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
				saving = true;
				db.SaveChanges();
				transaction?.Commit();
				return true;
			}, true);
		}
		catch (Exception error) when (saving)
		{
			// A disconnected client cannot infer rollback. Read through a fresh session. Only
			// publish the candidate if every affected row and its evidence agree with this write.
			bool? committed;
			try { committed = Read(db => Outcome(db, definition, people, sites, receipts)); }
			catch (Exception) { committed = null; }
			if (committed == true) return;
			if (committed is null)
			{
				foreach (var id in people.Select(x => x.ScaleId).Concat(sites.Select(x => x.ScaleId))
					.Concat(receipts.Select(x => x.ScaleId)).Distinct())
					Uncertain?.Invoke(id);
			}
			throw new InvalidOperationException(committed == false
				? "The influence operation was not saved."
				: "The influence operation requires reconciliation.", error);
		}
	}

	// True means confirmed, false means the old versions are intact, null requires operator review.
	private static bool? Outcome(FuturemudDatabaseContext db, InfluenceScale? definition,
		CharacterInfluence[] people, RoomInfluence[] sites, InfluenceReceipt[] receipts)
	{
		var after = true;
		var before = true;
		void Compare(long actual, long expected, bool matches)
		{
			after &= actual == expected && matches;
			before &= actual == expected - 1;
		}
		if (definition is not null)
		{
			var stored = db.InfluenceScales.AsNoTracking().SingleOrDefault(x => x.Name == definition.Name);
			Compare(stored?.Revision ?? 0, definition.Revision, stored is not null && stored.Id == definition.Id &&
				stored.Definition == definition.Definition && stored.Enabled == definition.Enabled && stored.AllowHarm == definition.AllowHarm);
		}
		foreach (var row in people)
		{
			var stored = db.CharacterInfluences.AsNoTracking().SingleOrDefault(x =>
				x.ScaleId == row.ScaleId && x.CharacterId == row.CharacterId);
			Compare(stored?.Revision ?? 0, row.Revision, stored?.State == row.State);
		}
		foreach (var row in sites)
		{
			var stored = db.RoomInfluences.AsNoTracking().SingleOrDefault(x =>
				x.ScaleId == row.ScaleId && x.RoomId == row.RoomId);
			Compare(stored?.Revision ?? 0, row.Revision, stored?.State == row.State);
		}
		foreach (var row in receipts)
		{
			var stored = db.InfluenceReceipts.AsNoTracking().SingleOrDefault(x =>
				x.ScaleId == row.ScaleId && x.Operation == row.Operation);
			after &= stored is not null && stored.Kind == row.Kind && stored.CharacterId == row.CharacterId &&
				stored.RoomId == row.RoomId && stored.ActorId == row.ActorId && stored.Incident == row.Incident &&
				stored.DefinitionRevision == row.DefinitionRevision && stored.Details == row.Details;
			before &= stored is null;
		}
		return after ? true : before ? false : null;
	}
}
