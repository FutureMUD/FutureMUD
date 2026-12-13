#nullable enable

using System;

namespace MudSharp.Models;

public class EconomyRetentionRun
{
	public int QueueId { get; set; }
	public DateTime? LastSuccessUtc { get; set; }
	public bool FoundWork { get; set; }
}
