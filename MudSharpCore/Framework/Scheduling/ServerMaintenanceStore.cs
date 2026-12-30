#nullable enable

using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Models;

namespace MudSharp.Framework.Scheduling;

internal static class ServerMaintenanceStore
{
	internal const int HistoryLimit = 10;

	private static readonly JsonSerializerOptions RetentionOptions = new()
	{
		RespectRequiredConstructorParameters = true,
		AllowDuplicateProperties = false,
		UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow
	};

	internal static bool TryReadRetention(string? data, MaintenanceRetention? defaults, out MaintenanceRetention? policy)
	{
		policy = null;
		if (data is null)
		{
			policy = defaults;
			return true;
		}

		if (defaults is null || data.Length > 20000) return false;
		try
		{
			var saved = JsonSerializer.Deserialize<MaintenanceRetention>(data, RetentionOptions);
			if (saved is null || saved.Days is < 1 or > ServerMaintenanceService.MaximumRetentionDays ||
			    saved.ChangedByAccountId is <= 0 ||
			    saved.MinimumPerShopper.HasValue != defaults.MinimumPerShopper.HasValue ||
			    saved.MinimumPerShopper is < 0 or > ServerMaintenanceService.MaximumShopperMinimum ||
			    (saved.HeldAccountIds is null) != (defaults.HeldAccountIds is null)) return false;
			if (saved.HeldAccountIds is { } ids && (ids.Count > ServerMaintenanceService.MaximumAccountHolds ||
			    ids.Any(x => x <= 0) || ids.Distinct().Count() != ids.Count)) return false;
			policy = saved with { HeldAccountIds = saved.HeldAccountIds?.ToList().AsReadOnly() };
			return true;
		}
		catch (JsonException)
		{
			return false;
		}
	}

	internal static IReadOnlyList<MaintenanceReceipt>? ReadHistory(string? data)
	{
		if (data is null) return [];
		try
		{
			if (data.Length > 300000) return null;
			var entries = JsonSerializer.Deserialize<MaintenanceReceipt[]>(data);
			if (entries is null || entries.Length > HistoryLimit ||
			    entries.Any(x => x is null || x.StartedUtc.Kind != DateTimeKind.Utc ||
			        x.FinishedUtc.Kind != DateTimeKind.Utc || x.Result is null ||
			        x.Outcome is not ("Succeeded" or "Partial" or "Failed"))) return null;
			return entries;
		}
		catch (JsonException)
		{
			return null;
		}
	}

	internal static IReadOnlyDictionary<string, ServerMaintenanceTask> Load()
	{
		using var session = FMDB.BeginIndependentScope();
		using var handle = new FMDB();
		return FMDB.Context.ServerMaintenanceTasks.AsNoTracking().ToDictionary(x => x.TaskKey,
			StringComparer.OrdinalIgnoreCase);
	}

	internal static void Save(MaintenanceTaskInfo next)
	{
		using var session = FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new FMDB();
		Stage(FMDB.Context, next);
		FMDB.Context.SaveChanges();
	}

	internal static void Stage(FuturemudDatabaseContext db, MaintenanceTaskInfo next)
	{
		var row = new ServerMaintenanceTask
		{
			TaskKey = next.Key,
			Revision = next.Revision,
			IntervalMinutes = next.IntervalMinutes,
			NextRunUtc = next.NextRunUtc,
			ConfiguredByAccountId = next.ConfiguredByAccountId,
			Retention = next.Retention is null ? null : JsonSerializer.Serialize(next.Retention),
			Cursor = next.Cursor,
			LastStartedUtc = next.LastStartedUtc,
			LastFinishedUtc = next.LastFinishedUtc,
			LastRunByAccountId = next.LastRunByAccountId,
			// Editing holds or retention never acknowledges an interrupted operation.
			LastOutcome = next.Outcome == "Interrupted" ? "Running" : next.Outcome,
			LastResult = next.Result,
			RecentRuns = next.History.Count == 0 ? null : JsonSerializer.Serialize(next.History)
		};

		// The primary key arbitrates simultaneous first writes. Later claims are conditional
		// on the exact durable version, including when a second server has an old schedule.
		if (next.Revision == 1)
		{
			db.ServerMaintenanceTasks.Add(row);
			return;
		}

		db.ServerMaintenanceTasks.Update(row).Property(x => x.Revision).OriginalValue = next.Revision - 1;
	}
}
