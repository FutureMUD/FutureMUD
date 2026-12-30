#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Auctions;
using MudSharp.Economy.Hospitals;
using MudSharp.Economy.Shops;
using MudSharp.Logging;

namespace MudSharp.Framework.Scheduling;

internal static partial class ServerMaintenanceJobs
{
	private static IEnumerable<MaintenanceJob> RetentionJobs(IFuturemud world)
	{
		yield return new("shopperlogs",
			"Trim up to 500 old diagnostics across ten shoppers. Keep the configured minimum and the latest no-shop and skipped-purchase entries for each shopper. Sales and ledgers stay.",
			null, task => Read(db => ShopperLogs(db, task, DateTime.UtcNow, false).Summary),
			task => RunRetention(db => ShopperLogs(db, task, task.LastStartedUtc!.Value, true)),
			DefaultRetention: new(90, 50, null, null));

		yield return CommandLogsJob(true);
		yield return CommandLogsJob(false);

		RegisteredLogFile.PrepareIndex(Environment.CurrentDirectory);
		yield return new("logfiles",
			"Remove expired, registered, closed console, exception, skill and healing files. Older unregistered files, active writers, links and changed files stay.",
			null, task => RegisteredLogFile.Inspect(Environment.CurrentDirectory, task.Cursor, Cutoff(task, false), false).Summary,
			task => Task.Run(() => RegisteredLogFile.Inspect(Environment.CurrentDirectory, task.Cursor, Cutoff(task, true), true)),
			DefaultRetention: new(90, null, null, null));

		yield return WorldHistory("auctions", 365,
			"Remove settled auction results from one house. Preserve active lots, claims, payments, estate relisting evidence and attribution. Legacy results age from the upgrade.",
			AuctionHouse.PruneResults);
		yield return WorldHistory("restaurants", 180,
			"Remove settled orders and closed table sessions. This permanently ends refunds for removed served orders. Keep open bills, payments owed and outstanding serviceware.",
			Restaurant.PruneHistory);
		yield return WorldHistory("hospitals", 365,
			"Remove settled service requests and their completed private booking tasks. Detailed inspection ends. Keep shared work, medical and payment claims, staff registers and ledgers.",
			Hospital.PruneHistory);

		MaintenanceJob WorldHistory(string key, int days, string description,
			Func<IFuturemud, long, DateTime, bool, MaintenanceResult> inspect) =>
			new(key, description, null, task => inspect(world, task.Cursor, Cutoff(task, false), false).Summary,
				task =>
				{
					FlushPhysicalClaims(world);
					return Task.FromResult(inspect(world, task.Cursor, Cutoff(task, true), true));
				}, DefaultRetention: new(days, null, null, null));
	}

	// Preserve identity without retaining per-transaction detail. Expired command logs deliberately
	// bypass this marker. A rollback of the history deletion must also roll back the marker.
	internal static void PreserveAttribution(FuturemudDatabaseContext db, IEnumerable<long> characterIds)
	{
		if (db.Database.CurrentTransaction is null)
			throw new InvalidOperationException("Attribution must be recorded in the history transaction.");
		var ids = characterIds.Where(x => x > 0).Distinct().ToArray();
		if (ids.Length == 0) return;
		db.Characters.Where(x => ids.Contains(x.Id) && !x.HasRetainedAttribution)
			.ExecuteUpdate(s => s.SetProperty(x => x.HasRetainedAttribution, true));
	}

	private static DateTime Cutoff(MaintenanceTaskInfo task, bool apply) =>
		(apply ? task.LastStartedUtc!.Value : DateTime.UtcNow).AddDays(-task.Retention!.Days);

	private static Task<MaintenanceResult> RunRetention(Func<FuturemudDatabaseContext, MaintenanceResult> run) =>
		Task.Run(() =>
		{
			using var session = FMDB.BeginIndependentScope(requireWrites: true);
			using var handle = new FMDB();
			return run(FMDB.Context);
		});

	private static MaintenanceJob CommandLogsJob(bool players) =>
		new(players ? "playerlogs" : "npclogs",
			$"Permanently delete up to 500 expired {(players ? "player" : "NPC")} commands, oldest first. Holds cover the recorded account and current owner in this log only. " +
			"Deleted commands no longer appear in staff searches or protect an NPC from deletion.",
			null, task => Read(db => CommandLogs(db, task.Retention!, players, DateTime.UtcNow, false, task.Cursor).Summary),
			task => RunRetention(db => CommandLogs(db, task.Retention!, players, task.LastStartedUtc!.Value, true, task.Cursor)),
			DefaultRetention: new(players ? 365 : 90, null, [], null));

	internal static MaintenanceResult CommandLogs(FuturemudDatabaseContext db, MaintenanceRetention policy,
		bool players, DateTime now, bool apply, long cursor = 0)
	{
		var cutoff = now.AddDays(-policy.Days);
		var holds = policy.HeldAccountIds!.ToArray();
		var expired = db.CharacterLogs.Where(x => x.IsPlayerCharacter == players && x.Time < cutoff);
		var eligible = expired;
		if (holds.Length != 0)
		{
			eligible = eligible.Where(x => (!x.AccountId.HasValue || !holds.Contains(x.AccountId.Value)) &&
				!db.Characters.Any(owner => owner.Id == x.CharacterId && owner.AccountId.HasValue &&
				                           holds.Contains(owner.AccountId.Value)));
		}

		// Apply holds to a bounded page. A busy held account can occupy millions of old rows.
		// The cursor names the first row still to be examined, so it survives deletion of the
		// preceding batch and disambiguates identical timestamps. A lost anchor restarts safely.
		var scan = expired;
		var scanLimit = holds.Length == 0 ? BatchSize : 2 * BatchSize;
		if (holds.Length != 0 && cursor > 0 &&
		    expired.Where(x => x.Id == cursor).Select(x => (DateTime?)x.Time).SingleOrDefault() is { } start)
		{
			scan = expired.Where(x => x.Time > start || x.Time == start && x.Id >= cursor);
		}
		var window = scan.OrderBy(x => x.Time).ThenBy(x => x.Id)
			.Select(x => new { x.Id, x.Time }).Take(scanLimit + 1).ToArray();
		var candidates = window.Take(scanLimit);
		if (holds.Length != 0 && window.Length != 0)
		{
			var inspected = candidates.Select(x => x.Id).ToArray();
			var allowed = eligible.Where(x => inspected.Contains(x.Id)).Select(x => x.Id).ToHashSet();
			candidates = candidates.Where(x => allowed.Contains(x.Id));
		}
		var page = candidates.Take(BatchSize + 1).ToArray();
		var ids = page.Take(BatchSize).Select(x => x.Id).ToArray();
		var next = page.Length > BatchSize ? page[BatchSize].Id : window.Length > scanLimit ? window[^1].Id : 0;
		// Recheck the age, log type and both hold sources in the actual DELETE.
		var count = apply && ids.Length != 0 ? eligible.Where(x => ids.Contains(x.Id)).ExecuteDelete() : ids.Length;
		var oldest = page.Length == 0 ? "" : $" Oldest at {page[0].Time:u}.";
		return new($"Before {cutoff:u}, {count:N0} {"command".Pluralise(count != 1)} {(apply ? "removed" : "eligible")} " +
			$"with {holds.Length:N0} account {"hold".Pluralise(holds.Length != 1)}.{oldest}" +
			(next > 0 ? " More remain." : "") +
			(holds.Length > 0 && next > 0 ? $" Resume at command #{next:N0}." : ""), holds.Length == 0 ? 0 : next, MoreWork: next > 0);
	}

	internal static MaintenanceResult ShopperLogs(FuturemudDatabaseContext db, MaintenanceTaskInfo task,
		DateTime now, bool apply)
	{
		const int shoppersPerPage = 10;
		var cutoff = now.AddDays(-task.Retention!.Days);
		var minimum = task.Retention.MinimumPerShopper!.Value;
		var page = db.Shoppers.Where(x => x.Id > task.Cursor)
			.OrderBy(x => x.Id).Select(x => x.Id).Take(shoppersPerPage + 1).ToArray();
		var total = 0;
		var details = new List<string>();
		var last = task.Cursor;
		long? resume = null;
		foreach (var shopper in page.Take(shoppersPerPage))
		{
			using var transaction = apply ? db.Database.BeginTransaction() : null;
			var logs = db.ShopperLogs.Where(x => x.ShopperId == shopper);
			var newest = logs.OrderByDescending(x => x.DateTime).ThenByDescending(x => x.Id);
			var eligible = logs.Where(x => x.DateTime < cutoff);
			if (minimum > 0)
			{
				var floor = newest.Skip(minimum - 1).Select(x => new { x.DateTime, x.Id }).FirstOrDefault();
				if (floor is null)
				{
					last = shopper;
					transaction?.Commit();
					continue;
				}
				if (floor.DateTime < cutoff)
				{
					eligible = eligible.Where(x => x.DateTime < floor.DateTime ||
					                              x.DateTime == floor.DateTime && x.Id < floor.Id);
				}
			}

			// A whole shopping run can share one timestamp. ID breaks ties for every boundary.
			var noShop = newest.Where(x => x.LogType == "noshop").Select(x => x.Id).FirstOrDefault();
			var skipped = newest.Where(x => x.LogType == "skipped").Select(x => x.Id).FirstOrDefault();
			eligible = eligible.Where(x => x.Id != noShop && x.Id != skipped);
			// Get the oldest keys from the covering index first. Mixing a floor, exclusions
			// and ORDER BY in one query can force MySQL to sort an entire shopper history.
			// Only the two pinned entries can be ineligible before the time/floor boundary.
			var remaining = BatchSize - total;
			var oldest = logs.OrderBy(x => x.DateTime).ThenBy(x => x.Id)
				.Select(x => x.Id).Take(remaining + 2).ToArray();
			var ids = eligible.Where(x => oldest.Contains(x.Id))
				.OrderBy(x => x.DateTime).ThenBy(x => x.Id)
				.Select(x => x.Id).Take(remaining).ToArray();
			var count = apply && ids.Length != 0 ? eligible.Where(x => ids.Contains(x.Id)).ExecuteDelete() : ids.Length;
			transaction?.Commit();
			if (count > 0) details.Add($"#{shopper} ({count:N0})");
			total += count;
			if (total >= BatchSize) resume = last;
			last = shopper;
			if (resume.HasValue) break;
		}

		var more = page.Length > 0 && page[^1] > last;
		var next = more ? last : 0;
		return new($"Before {cutoff:u}, {total:N0} shopper {"entry".Pluralise(total != 1)} {(apply ? "removed" : "eligible")}." +
			(details.Count > 0 ? $" Shoppers {string.Join(", ", details)}." : "") +
			(resume.HasValue ? " Full batch. More may remain for this shopper." :
				more ? $" Continue after shopper #{next}." : " End of scan."),
			next, MoreWork: resume.HasValue, BacklogCursor: resume);
	}
}
