#nullable enable

using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Discord;
using MudSharp.Economy;
using MudSharp.Economy.Analytics;
using MudSharp.Framework.Save;
using MudSharp.Movement;

namespace MudSharp.Framework.Scheduling;

/// <summary>The only tasks available to both the heartbeat and the implementor command.</summary>
internal static partial class ServerMaintenanceJobs
{
	internal const int BatchSize = 500;
	private const int Day = 24 * 60;

	internal static IEnumerable<MaintenanceJob> Create(IFuturemud world)
	{
		yield return new("economy",
			"Compact one batch each of journal, snapshots, bank, shop and virtual cash using economy config retention. The stock minute schedule rests for an hour when caught up.",
			1, _ => $"Detail days, daily years and monthly years: {world.EconomyAnalytics.RetentionConfiguration}. " +
			        $"Up to 500 rows per queue or eight snapshots. Previous checks: {world.EconomyAnalytics.RetentionStatus}",
			_ => ((EconomyAnalyticsService)world.EconomyAnalytics).StartRetentionPass(), DueOnFirstBoot: true);

		yield return new("periods",
			"Trim up to 100 excess closed periods across zones using their existing retention counts. Period close still trims atomically. This never closes a period, collects tax or changes a calendar.",
			null, _ => Periods(world, false).Summary, _ => Task.FromResult(Periods(world, true)));

		yield return new("tracks",
			"Trim up to 500 tracks above MaximumTrackCount, oldest persisted IDs first. The stock schedule takes another batch next heartbeat while over the cap. Local weather decay runs independently.",
			60, _ => $"{world.Tracks.Count:N0} registered tracks, {Track.ExcessCount(world):N0} over the cap.",
			_ =>
			{
				var count = Track.TrimExcess(world, BatchSize);
				var remaining = Track.ExcessCount(world);
				return Task.FromResult(new MaintenanceResult($"Removed {count:N0} tracks. {remaining:N0} still above the cap.",
					DefaultDelayMinutes: TrackBacklogDelay(count, remaining), MoreWork: count > 0 && remaining > 0));
			});

		yield return new("visits",
			"Remove up to 500 closed character room visits ending at least 30 real days ago. Open and overlapping visits stay.",
			Day, _ => Read(db => PreviewCount(CharacterRoomPresenceRecorder.ExpiredVisits(db, VisitCutoff()), "closed visits")),
			_ => RunBatch(db => CharacterRoomPresenceRecorder.Prune(db, VisitCutoff(), BatchSize), "Removed closed visits"),
			DueOnFirstBoot: true);

		yield return new("discord",
			"Expire arguments, results and confirmations older than 30 real days for up to 500 Discord requests. Keep the request IDs, fingerprints and outcomes to prevent replay.",
			Day, _ => Read(db => PreviewCount(DiscordRemoteStore.ExpiredDetails(db, DateTime.UtcNow), "Discord receipts")),
			_ => RunBatch(db => DiscordRemoteStore.ExpireDetails(db, DateTime.UtcNow, BatchSize), "Redacted Discord receipts"),
			DueOnFirstBoot: true);

		yield return new("corpses",
			"Inspect a page of loose final-death remains. Drop verified equipment and remove unpreserved NPC skeletons. Keep unresolved gear. Remove obsolete remains of a confirmed living owner without touching their equipment. Never load offline players.",
			null, task => RemainsMaintenance.Corpses(world, task.Cursor, false).Summary,
			task => Task.FromResult(RemainsMaintenance.Corpses(world, task.Cursor, true)));

		yield return new("deadnpcs",
			"Check dead NPCs. Only proven retiring spell creations can reach native archival, which retains identity and history. Other dead NPCs are kept.",
			null, task => RemainsMaintenance.DeadNpcs(world, task.Cursor, false).Summary,
			task => Task.FromResult(RemainsMaintenance.DeadNpcs(world, task.Cursor, true)));

		var documents = new PhysicalReferenceDocuments();
		yield return new("ordinarynpcs",
			"Inspect up to 100 ordinary dead NPCs past DeadNpcMaintenanceGraceDays. Check one physical graph per pass. Use the more protective of its original and currently published template policies. History forces archival. Both removal paths permanently prevent resurrection.",
			null, task => OrdinaryNpcMaintenance.Inspect(world, task.Cursor, false, documents).Summary,
			task => Task.FromResult(OrdinaryNpcMaintenance.Inspect(world, task.Cursor, true, documents)));

		var itemDocuments = new PhysicalReferenceDocuments();
		yield return new("orphans",
			"Report unplaced, unloaded items after checking known links, components, craft inputs, pending products and auction escrow. Other serialized references may exist. This task never deletes items.",
			null, task => ItemCustodyReport.Inspect(world, task.Cursor).Summary,
			task => ItemCustodyReport.Start(world, task.Cursor, itemDocuments), ReportOnly: true);

		foreach (var job in RetentionJobs(world)) yield return job;
	}

	// Zero means eligible on the next heartbeat. An empty batch waits for pending track
	// registrations instead of continuously scanning an unchanged collection.
	internal static int? TrackBacklogDelay(int removed, int remaining) =>
		remaining <= 0 ? null : removed > 0 ? 0 : 1;

	private static DateTime VisitCutoff() => DateTime.UtcNow.AddDays(-30);

	// Physical removal uses an independent transaction. Publish queued ownership,
	// history and process changes before deciding which relationships still exist.
	// A read-only preview never writes or drains the world's queue.
	internal static void FlushPhysicalClaims(IFuturemud world)
	{
		var saves = world.SaveManager;
		if (saves.Flushing || saves.MudBootingMode || FMDB.WritesAreSuppressed)
			throw new InvalidOperationException("Physical maintenance requires a writable world outside a save pass.");
		if (FMDB.Connection is not null)
		{
			using var current = new FMDB();
			if (FMDB.Context.Database.CurrentTransaction is not null || FMDB.Context.ChangeTracker.HasChanges())
				throw new InvalidOperationException("Uncommitted work prevents an independent physical maintenance pass.");
		}

		saves.Flush();
		if (saves is SaveManager { HasPendingWrites: true })
			throw new InvalidOperationException("The save queue still has pending changes. Inspect it before physical cleanup.");
	}

	internal static T Read<T>(Func<FuturemudDatabaseContext, T> read)
	{
		using var session = FMDB.BeginIndependentScope();
		using var handle = new FMDB();
		return read(FMDB.Context);
	}

	private static string PreviewCount<T>(IQueryable<T> eligible, string name)
	{
		var count = eligible.Take(BatchSize + 1).Count();
		return $"{(count > BatchSize ? "More than " : "")}{Math.Min(count, BatchSize):N0} eligible {name}.";
	}

	private static Task<MaintenanceResult> RunBatch(Func<FuturemudDatabaseContext, int> run, string label) =>
		Task.Run(() =>
		{
			using var session = FMDB.BeginIndependentScope(requireWrites: true);
			using var handle = new FMDB();
			var count = run(FMDB.Context);
			return new MaintenanceResult($"{label}: {count:N0}." + (count == BatchSize ? " More may remain." : ""),
				DefaultDelayMinutes: count == BatchSize ? 0 : null, MoreWork: count == BatchSize);
		});

	private static MaintenanceResult Periods(IFuturemud world, bool apply)
	{
		var total = 0;
		var removed = 0;
		var zones = new List<string>();
		foreach (var zone in world.EconomicZones.OfType<EconomicZone>().OrderBy(x => x.Id))
		{
			var count = zone.ExpiredPeriods().Count;
			if (count == 0) continue;
			total += count;
			if (zones.Count < 10) zones.Add($"#{zone.Id} has {count:N0} excess and keeps {zone.PreviousFinancialPeriodsToKeep:N0}");
			if (apply && removed < 100) removed += zone.TrimClosedPeriods(100 - removed);
		}

		return new MaintenanceResult($"{total:N0} excess closed periods. " + (apply ? $"Removed {removed:N0}. " : "") +
			string.Join(", ", zones), MoreWork: removed > 0 && total > removed);
	}
}
