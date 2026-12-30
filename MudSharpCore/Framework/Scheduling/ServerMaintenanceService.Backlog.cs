#nullable enable

namespace MudSharp.Framework.Scheduling;

internal sealed record ItemReportPage(long ThroughId, long[] Candidates, bool Incomplete);

internal sealed partial class ServerMaintenanceService
{
	internal const int MaximumBacklogPasses = 10000;
	internal static readonly TimeSpan BacklogBudget = TimeSpan.FromHours(2);
	internal const int ReportCapacity = 100000;
	private long _backlogTimestamp;
	private bool _offerScheduledTurn;
	private bool _backlogPass;
	private List<long> _reportedItems = [];

	public MaintenanceBacklog? Backlog { get; private set; }
	public MaintenanceItemReport? OrphanReport { get; private set; }
	private MaintenanceBacklog? ActiveBacklog => Backlog is { StopReason: null } running ? running : null;

	public MaintenanceReply StartBacklog(string key, long revision, long accountId, int maximumPasses)
	{
		if (Validate(key, revision, accountId) is { } refusal) return refusal;
		var task = _states[key];
		if (task.Paused) return new(false, "Review the paused task and run one pass or reset its schedule first.");
		if (maximumPasses is < 1 or > MaximumBacklogPasses)
			return new(false, $"Choose between 1 and {MaximumBacklogPasses:N0} passes.");
		if (_active is not null) return new(false, $"Maintenance is busy with {_active}. Try again after it finishes.");
		if (ActiveBacklog is { } busy) return new(false, $"A {busy.Key} backlog is already running.");

		var now = Now;
		_backlogTimestamp = _clock.GetTimestamp();
		Backlog = new MaintenanceBacklog(task.Key, accountId, now, now + BacklogBudget, maximumPasses, 0);
		return BeginBacklogPass(Backlog);
	}

	public MaintenanceReply CancelBacklog(string key, long accountId)
	{
		if (accountId <= 0 || ActiveBacklog is not { } current ||
		    !current.Key.Equals(key, StringComparison.OrdinalIgnoreCase))
			return new(false, "There is no active backlog for that task.");
		EndBacklog($"Cancelled by account #{accountId}.");
		return new(true, $"Cancelled the {current.Key} backlog. Any started pass will finish. The schedule is unchanged.");
	}

	private MaintenanceReply BeginBacklogPass(MaintenanceBacklog current)
	{
		_offerScheduledTurn = true;
		return Begin(_states[current.Key], current.AccountId, backlogPass: true);
	}

	private bool BudgetExpired(MaintenanceBacklog current) =>
		Now >= current.DeadlineUtc || _clock.GetElapsedTime(_backlogTimestamp) >= BacklogBudget;

	private void EndBacklog(string reason)
	{
		if (ActiveBacklog is { } active) Backlog = active with { StopReason = reason };
	}

	// Only the game thread advances this in-memory grant, after persisting the normal receipt.
	// A page can contain only protected records, or delete rows without needing a cursor.
	private MaintenanceBacklog? BacklogProgress(MaintenanceResult result)
	{
		if (!_backlogPass || Backlog is not { } current) return null;
		var passes = current.CompletedPasses + 1;
		var reason = current.StopReason;
		if (reason is null)
		{
			if (result.Retry) reason = "Partial pass. Inspect before continuing.";
			else if (result.Cursor == 0 && !result.MoreWork) reason = "Reached the end of this sweep.";
			else if (passes >= current.MaximumPasses) reason = "Pass limit reached.";
			else if (BudgetExpired(current)) reason = "Time limit reached.";
			else if (result.Report is { } page && ReportCountAfter(_states[current.Key].Cursor, page) >
			         ReportCapacity - ServerMaintenanceJobs.BatchSize)
				reason = "Report full. Review it before starting the next range.";
		}

		return current with { CompletedPasses = passes, StopReason = reason };
	}

	// Rotate only between whole pages. A restart, a new sweep, or a full buffer begins a
	// fresh range. Always expose the lower bound so a suffix is never presented as a full scan.
	private bool NewReport(long after) => after == 0 || OrphanReport?.ThroughId != after ||
	                                     _reportedItems.Count > ReportCapacity - ServerMaintenanceJobs.BatchSize;

	private int ReportCountAfter(long after, ItemReportPage page) =>
		(NewReport(after) ? 0 : _reportedItems.Count) + page.Candidates.Length;

	private void PublishReport(long after, ItemReportPage page, bool reachedEnd)
	{
		var previous = NewReport(after) ? null : OrphanReport;
		if (previous is null) _reportedItems = [];
		_reportedItems.AddRange(page.Candidates);
		OrphanReport = new MaintenanceItemReport(previous?.AfterId ?? after, page.ThroughId,
			_reportedItems.AsReadOnly(), page.Incomplete || previous?.Incomplete == true, reachedEnd);
	}
}
