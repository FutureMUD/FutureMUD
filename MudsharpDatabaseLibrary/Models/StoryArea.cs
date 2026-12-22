#nullable enable

using System;

namespace MudSharp.Models;

public class StoryArea
{
	public long Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public bool Enabled { get; set; }
	public string? PauseReason { get; set; }
}

public class StoryArc
{
	public long Id { get; set; }
	public long StoryAreaId { get; set; }
	public string Definition { get; set; } = string.Empty;
	public string Phase { get; set; } = string.Empty;
	public DateTime? OpenedUtc { get; set; }
	public DateTime? ClosesUtc { get; set; }
	public DateTime? StartedUtc { get; set; }
	public DateTime? EndsUtc { get; set; }
	public DateTime? FinishedUtc { get; set; }
	public string? Tally { get; set; }
	public string? Winner { get; set; }
	public string? Outcome { get; set; }
	public int NextStep { get; set; }
	public string? RecoveryLog { get; set; }
}
