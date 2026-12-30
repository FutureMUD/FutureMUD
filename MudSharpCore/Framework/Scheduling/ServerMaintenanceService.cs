#nullable enable

using MudSharp.Database;
using MudSharp.Models;
using MudSharp.Server;

namespace MudSharp.Framework.Scheduling;

internal sealed record MaintenanceResult(string Summary, long Cursor = 0, Action? Apply = null,
	int? DefaultDelayMinutes = null, bool Retry = false, bool KeepReceipt = true,
	bool MoreWork = false, ItemReportPage? Report = null, long? BacklogCursor = null);

internal sealed record MaintenanceJob(string Key, string Description, int? DefaultMinutes,
	Func<MaintenanceTaskInfo, string> Preview, Func<MaintenanceTaskInfo, Task<MaintenanceResult>> Start,
	bool ReportOnly = false, bool DueOnFirstBoot = false, MaintenanceRetention? DefaultRetention = null);

/// <summary>
/// All transitions and world access run on the game thread. An isolated database worker can
/// return a commit callback for the next tick. No timer, external scheduler or arbitrary command.
/// </summary>
internal sealed partial class ServerMaintenanceService : IServerMaintenance
{
	internal const int MaximumRetentionDays = 36500;
	internal const int MaximumShopperMinimum = 1000;
	internal const int MaximumAccountHolds = 500;
	internal const int MaximumMinutes = 365 * 24 * 60;
	private readonly IFuturemud _world;
	private readonly TimeProvider _clock;
	private readonly Action<MaintenanceTaskInfo> _save;
	private readonly Dictionary<string, MaintenanceJob> _jobs;
	private readonly Dictionary<string, MaintenanceTaskInfo> _states = new(StringComparer.OrdinalIgnoreCase);
	private string? _active;
	private Task<MaintenanceResult>? _pending;
	private bool _stopping;
	private bool _wakeEconomy;

	internal ServerMaintenanceService(IFuturemud world, TimeProvider clock, IEnumerable<MaintenanceJob> jobs,
		IReadOnlyDictionary<string, ServerMaintenanceTask> saved, Action<MaintenanceTaskInfo> save)
	{
		_world = world;
		_clock = clock;
		_save = save;
		_jobs = jobs.ToDictionary(x => x.Key, StringComparer.OrdinalIgnoreCase);
		foreach (var job in _jobs.Values)
		{
			var row = saved.GetValueOrDefault(job.Key);
			var minutes = row is null ? job.DefaultMinutes : row.IntervalMinutes;
			var due = row is null && minutes.HasValue
				? Now.AddMinutes(job.DueOnFirstBoot ? 0 : minutes.Value)
				: Utc(row?.NextRunUtc);
			var outcome = row?.LastOutcome ?? "Never";
			var history = ServerMaintenanceStore.ReadHistory(row?.RecentRuns);
			var invalid = !ServerMaintenanceStore.TryReadRetention(row?.Retention, job.DefaultRetention, out var retention) ||
				row is { Retention: null } && job.DefaultRetention is not null ||
				history is null || outcome is not ("Never" or "Running" or "Reviewed" or "Succeeded" or "Partial" or "Failed") ||
				minutes is < 1 or > MaximumMinutes || minutes.HasValue != due.HasValue ||
				row is { Revision: <= 0 } or { Cursor: < 0 };
			var interrupted = outcome == "Running";
			_states.Add(job.Key, new MaintenanceTaskInfo(job.Key, job.Description, job.ReportOnly,
				job.DefaultMinutes, minutes, due, row?.ConfiguredByAccountId, row?.Revision ?? 0, row?.Cursor ?? 0,
				Utc(row?.LastStartedUtc), Utc(row?.LastFinishedUtc), row?.LastRunByAccountId,
				invalid ? "Invalid" : interrupted ? "Interrupted" : outcome,
				invalid ? "Invalid saved schedule. Inspect the stored task before restarting." :
				interrupted ? "No completion receipt. Inspect the affected records before running or rescheduling." :
				row?.LastResult ?? "", invalid || interrupted || outcome == "Failed")
			{
				DefaultRetention = job.DefaultRetention, Retention = retention, History = history ?? []
			});
		}
	}

	internal static ServerMaintenanceService Start(IFuturemud world)
	{
		var service = new ServerMaintenanceService(world, TimeProvider.System,
			ServerMaintenanceJobs.Create(world), ServerMaintenanceStore.Load(), ServerMaintenanceStore.Save);
		if (FMDB.WritesAreSuppressed) return service;
		foreach (var task in service.Tasks.Where(x => x.Revision == 0 && x.IntervalMinutes.HasValue && !x.Paused))
			service.Persist(task);
		world.HeartbeatManager.SecondHeartbeat += service.Tick;
		return service;
	}

	private DateTime Now => _clock.GetUtcNow().UtcDateTime;
	private static DateTime? Utc(DateTime? value) =>
		value is { } time ? DateTime.SpecifyKind(time, DateTimeKind.Utc) : null;

	public IReadOnlyList<MaintenanceTaskInfo> Tasks => _states.Values.ToArray();

	public MaintenanceReply Preview(string key)
	{
		if (!_states.TryGetValue(key, out var task)) return new(false, "Unknown maintenance task.");
		if (_active == task.Key) return new(false, "That task is running. Check its result when it finishes.");
		try
		{
			if (task.Outcome is "Invalid" or "Uncertain") return StorageFailure;
			return new(true, _jobs[key].Preview(task));
		}
		catch (Exception error)
		{
			LogFailure(task.Key, error);
			return new(false, "Preview failed. See the server log.");
		}
	}

	public MaintenanceReply Configure(string key, long revision, long accountId, int? intervalMinutes, TimeOnly? firstUtc,
		bool useDefault = false)
	{
		if (Validate(key, revision, accountId) is { } refusal) return refusal;
		var task = _states[key];
		if (useDefault)
		{
			intervalMinutes = task.DefaultMinutes;
			firstUtc = null;
		}
		if (intervalMinutes is < 1 or > MaximumMinutes || firstUtc.HasValue && !intervalMinutes.HasValue)
			return new(false, "Use an interval between one minute and 365 days.");

		var now = Now;
		DateTime? next = intervalMinutes.HasValue ? now.AddMinutes(intervalMinutes.Value) : null;
		if (firstUtc is { } first)
		{
			next = now.Date.Add(first.ToTimeSpan());
			if (next <= now) next = next.Value.AddDays(1);
		}

		var updated = task with
		{
			ConfiguredByAccountId = useDefault ? null : accountId,
			IntervalMinutes = intervalMinutes,
			NextRunUtc = next,
			Paused = false,
			Outcome = task.Paused ? "Reviewed" : task.Outcome,
			Result = task.Paused ? $"{task.Outcome} reviewed by account #{accountId}. {task.Result}" : task.Result
		};
		if (!Persist(updated)) return StorageFailure;
		if (task.Key == "economy") _wakeEconomy = false;
		return new(true, next is null ? $"Automatic {task.Key} maintenance is disabled." :
			$"Saved {task.Key} schedule. Next run at {next:u}.");
	}

	public MaintenanceReply SetRetention(string key, long revision, long accountId, int? days, int? minimumPerShopper)
	{
		if (Validate(key, revision, accountId) is { } refusal) return refusal;
		var task = _states[key];
		if (task.Retention is not { } policy || task.DefaultRetention is not { } defaults)
			return new(false, "That task has no adjustable retention window.");
		if (days is < 1 or > MaximumRetentionDays ||
		    minimumPerShopper is < 0 or > MaximumShopperMinimum ||
		    minimumPerShopper.HasValue && (!policy.MinimumPerShopper.HasValue || !days.HasValue))
			return new(false, "Invalid retention window or shopper minimum.");

		var next = policy with
		{
			Days = days ?? defaults.Days,
			MinimumPerShopper = days.HasValue ? minimumPerShopper ?? policy.MinimumPerShopper : defaults.MinimumPerShopper,
			ChangedByAccountId = accountId
		};
		return Persist(task with { Retention = next, Cursor = 0 })
			? new(true, $"Saved {key} retention. The schedule and any account holds are unchanged.")
			: StorageFailure;
	}

	public MaintenanceReply SetAccountHold(string key, long revision, long accountId, long targetAccountId, bool held)
	{
		if (Validate(key, revision, accountId) is { } refusal) return refusal;
		var task = _states[key];
		if (task.Retention is not { HeldAccountIds: { } holds } policy || targetAccountId <= 0)
			return new(false, "Account holds require a command log task and a valid account ID.");
		if (holds.Contains(targetAccountId) == held)
			return new(false, held ? "That account is already on hold." : "That account is not on hold.");
		if (held && holds.Count >= MaximumAccountHolds)
			return new(false, "The account hold list is full. Disable this task to protect all accounts.");

		var ids = held ? holds.Append(targetAccountId).Order() : holds.Where(x => x != targetAccountId);
		var next = policy with { HeldAccountIds = ids.ToList().AsReadOnly(), ChangedByAccountId = accountId };
		return Persist(task with { Retention = next, Cursor = 0 })
			? new(true, $"Saved {key} account holds.")
			: StorageFailure;
	}

	public MaintenanceReply Run(string key, long revision, long accountId)
	{
		if (Validate(key, revision, accountId) is { } refusal) return refusal;
		if (_active is not null) return new(false, $"Maintenance is busy with {_active}. Try again after it finishes.");
		return Begin(_states[key], accountId);
	}

	private MaintenanceReply? Validate(string key, long revision, long accountId)
	{
		if (!_states.TryGetValue(key, out var task)) return new(false, "Unknown maintenance task.");
		if (accountId <= 0 || FMDB.WritesAreSuppressed || _stopping)
			return new(false, "Maintenance requires a writable running world and a staff account.");
		if (task.Revision != revision) return new(false, "The task changed. Review its current settings and try again.");
		if (task.Outcome is "Invalid" or "Uncertain") return StorageFailure;
		if (ActiveBacklog?.Key == task.Key)
			return new(false, $"Cancel the {task.Key} backlog and let its current pass finish first.");
		if (_active == task.Key) return new(false, "That task is already running.");
		return null;
	}

	// Only the stock adaptive schedule wakes early after a retention-policy change.
	internal void WakeEconomy()
	{
		if (_states.TryGetValue("economy", out var task) && task.ConfiguredByAccountId is null)
			_wakeEconomy = true;
	}

	internal void Tick()
	{
		if (_stopping || FMDB.WritesAreSuppressed) return;
		if (_active is not null)
		{
			if (_pending?.IsCompleted == true) Finish();
			return;
		}

		var now = Now;
		if (ActiveBacklog is { } active && BudgetExpired(active)) EndBacklog("Time limit reached.");
		var backlog = ActiveBacklog;
		var due = _states.Values
			.Where(x => !x.Paused && x.Key != backlog?.Key && x.IntervalMinutes.HasValue &&
				(x.NextRunUtc <= now || _wakeEconomy && x.Key == "economy" && x.ConfiguredByAccountId is null))
			.MinBy(x => x.NextRunUtc);
		// Give overdue work the next turn between backlog passes, even when a job stays due.
		if (backlog is not null && (due is null || !_offerScheduledTurn))
		{
			BeginBacklogPass(backlog);
		}
		else if (due is not null)
		{
			_offerScheduledTurn = false;
			Begin(due, null);
		}
	}

	internal void Stop()
	{
		_stopping = true;
		EndBacklog("Server stopping.");
		_world.HeartbeatManager.SecondHeartbeat -= Tick;
		if (_pending is null) return;
		// Do not tear down world services under a committed background batch.
		// An interrupted process instead retains the durable running marker.
		Finish();
	}

	private MaintenanceReply Begin(MaintenanceTaskInfo task, long? accountId, bool backlogPass = false)
	{
		var claim = task with
		{
			LastStartedUtc = Now, LastFinishedUtc = null, LastRunByAccountId = accountId,
			Outcome = "Running", Result = "", Paused = false
		};
		if (!Persist(claim)) return StorageFailure;
		_active = task.Key;
		_backlogPass = backlogPass;
		if (task.Key == "economy") _wakeEconomy = false;
		try
		{
			_pending = _jobs[task.Key].Start(claim);
		}
		catch (Exception error)
		{
			return Fail(error);
		}

		return _pending.IsCompleted ? Finish() :
			new(true, $"Started {task.Key}. Use maintenance show {task.Key} to check the result.");
	}

	private MaintenanceReply Finish()
	{
		var task = _states[_active!];
		try
		{
			var result = _pending!.GetAwaiter().GetResult();
			result.Apply?.Invoke();
			var finished = Now;
			var next = task.NextRunUtc;
			if (task.IntervalMinutes is { } minutes && next.HasValue)
			{
				if (task.ConfiguredByAccountId is null && result.DefaultDelayMinutes is { } delay &&
				    (!_backlogPass || next <= finished))
					next = finished.AddMinutes(delay);
				else if (next <= finished)
					next = Advance(next.Value, minutes, finished);
			}

			// Regular intervals rotate through busy owners. A one-off sweep finishes
			// the current owner before advancing and persists that same resume point.
			if (_backlogPass && result.BacklogCursor is { } resume) result = result with { Cursor = resume };
			var progress = BacklogProgress(result);
			var summary = progress is null ? result.Summary :
				$"Backlog pass {progress.CompletedPasses:N0} of up to {progress.MaximumPasses:N0}. " +
				(progress.StopReason is { } reason ? reason + " " : "") + result.Summary;
			var receipt = Complete(task, finished, result.Retry ? "Partial" : "Succeeded",
				summary, result.KeepReceipt);
			if (!Persist(receipt with { NextRunUtc = next, Cursor = result.Cursor })) return StorageFailure;
			if (progress is not null) Backlog = progress;
			if (result.Report is { } report) PublishReport(task.Cursor, report, result.Cursor == 0);
			return new(!result.Retry, summary);
		}
		catch (Exception error)
		{
			return Fail(error);
		}
		finally
		{
			_active = null;
			_pending = null;
			_backlogPass = false;
		}
	}

	internal static DateTime Advance(DateTime due, int minutes, DateTime now)
	{
		if (due > now) return due;
		var ticks = TimeSpan.FromMinutes(minutes).Ticks;
		return due.AddTicks(((now - due).Ticks / ticks + 1) * ticks);
	}

	private static MaintenanceTaskInfo Complete(MaintenanceTaskInfo task, DateTime finished, string outcome,
		string message, bool keep = true)
	{
		// Bounded even when a third-party diagnostic contains a very long name or XML error.
		if (message.Length > 4096)
		{
			var end = char.IsHighSurrogate(message[4095]) ? 4095 : 4096;
			message = message[..end] + " (truncated)";
		}
		var history = task.History;
		if (keep)
		{
			var entry = new MaintenanceReceipt(task.LastStartedUtc!.Value, finished, task.LastRunByAccountId, outcome, message);
			history = history.Prepend(entry).Take(ServerMaintenanceStore.HistoryLimit).ToArray();
		}

		return task with { LastFinishedUtc = finished, Outcome = outcome, Result = message, History = history };
	}

	private MaintenanceReply Fail(Exception error)
	{
		var task = _states[_active!];
		_pending = null;
		_active = null;
		if (_backlogPass) EndBacklog("Pass failed. Review before retrying.");
		_backlogPass = false;
		LogFailure(task.Key, error);
		const string message = "The pass failed and may have committed changes. Inspect the server log before running or rescheduling.";
		if (!Persist(Complete(task, Now, "Failed", message) with { Paused = true }))
			return StorageFailure;
		_world.SystemMessage($"Automatic {task.Key} maintenance paused. {message}", true);
		return new(false, message);
	}

	private static readonly MaintenanceReply StorageFailure = new(false,
		"Maintenance state is uncertain. Inspect the saved task and server log before restarting. Automatic runs are paused.");

	private bool Persist(MaintenanceTaskInfo task)
	{
		try
		{
			var next = task with { Revision = checked(task.Revision + 1) };
			_save(next);
			_states[next.Key] = next;
			return true;
		}
		catch (Exception error)
		{
			if (ActiveBacklog?.Key == task.Key) EndBacklog("Maintenance state is uncertain.");
			// This may be a lost commit reply. Never retry work under an uncertain claim.
			LogFailure(task.Key, error);
			_states[task.Key] = _states[task.Key] with
			{
				Outcome = "Uncertain", Result = StorageFailure.Message, Paused = true
			};
			_world.SystemMessage($"{task.Key} maintenance paused. {StorageFailure.Message}", true);
			return false;
		}
	}

	private static void LogFailure(string key, Exception error) =>
		ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(error, $"Server maintenance {key}", false));
}
