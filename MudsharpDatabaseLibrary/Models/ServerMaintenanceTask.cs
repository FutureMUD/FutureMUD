#nullable enable

using System;

namespace MudSharp.Models;

/// <summary>One durable schedule, latest status and bounded history per registered engine task.</summary>
public class ServerMaintenanceTask
{
	public string TaskKey { get; set; } = string.Empty;
	public long Revision { get; set; }
	public int? IntervalMinutes { get; set; }
	public DateTime? NextRunUtc { get; set; }
	public long? ConfiguredByAccountId { get; set; }
	public string? Retention { get; set; }
	public long Cursor { get; set; }
	public DateTime? LastStartedUtc { get; set; }
	public DateTime? LastFinishedUtc { get; set; }
	public long? LastRunByAccountId { get; set; }
	public string LastOutcome { get; set; } = string.Empty;
	public string LastResult { get; set; } = string.Empty;
	public string? RecentRuns { get; set; }
}
