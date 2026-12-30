#nullable enable

using System;
using System.Collections.Generic;

namespace MudSharp.Framework.Scheduling;

/// <summary>World-thread controls for the engine's fixed catalogue of maintenance tasks.</summary>
public interface IServerMaintenance
{
	IReadOnlyList<MaintenanceTaskInfo> Tasks { get; }
	MaintenanceBacklog? Backlog { get; }
	MaintenanceItemReport? OrphanReport { get; }
	MaintenanceReply Preview(string key);
	MaintenanceReply StartBacklog(string key, long revision, long accountId, int maximumPasses);
	MaintenanceReply CancelBacklog(string key, long accountId);
	MaintenanceReply Run(string key, long revision, long accountId);
	MaintenanceReply Configure(string key, long revision, long accountId, int? intervalMinutes, TimeOnly? firstUtc,
		bool useDefault = false);
	MaintenanceReply SetRetention(string key, long revision, long accountId, int? days, int? minimumPerShopper);
	MaintenanceReply SetAccountHold(string key, long revision, long accountId, long targetAccountId, bool held);
}

/// <summary>Revision binds a confirmation to the exact schedule and receipt the operator saw.</summary>
public sealed record MaintenanceTaskInfo(
	string Key, string Description, bool ReportOnly, int? DefaultMinutes, int? IntervalMinutes,
	DateTime? NextRunUtc, long? ConfiguredByAccountId, long Revision, long Cursor,
	DateTime? LastStartedUtc, DateTime? LastFinishedUtc, long? LastRunByAccountId,
	string Outcome, string Result, bool Paused)
{
	public MaintenanceRetention? DefaultRetention { get; init; }
	public MaintenanceRetention? Retention { get; init; }
	public IReadOnlyList<MaintenanceReceipt> History { get; init; } = [];
}

/// <summary>Real days. A null minimum or hold list means this job does not support that control.</summary>
public sealed record MaintenanceRetention(int Days, int? MinimumPerShopper, IReadOnlyList<long>? HeldAccountIds,
	long? ChangedByAccountId);

public sealed record MaintenanceReceipt(DateTime StartedUtc, DateTime FinishedUtc, long? AccountId,
	string Outcome, string Result);

/// <summary>The current or most recent one-off run. A restart never resumes staff authorisation.</summary>
public sealed record MaintenanceBacklog(string Key, long AccountId, DateTime StartedUtc, DateTime DeadlineUtc,
	int MaximumPasses, int CompletedPasses, string? StopReason = null);

/// <summary>World-thread view of the latest bounded range. Item IDs are leads for manual review only.</summary>
public sealed record MaintenanceItemReport(long AfterId, long ThroughId, IReadOnlyList<long> Candidates,
	bool Incomplete, bool ReachedEnd);

public sealed record MaintenanceReply(bool Success, string Message);
