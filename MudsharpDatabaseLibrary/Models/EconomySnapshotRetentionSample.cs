#nullable enable

using System;

namespace MudSharp.Models;

public class EconomySnapshotRetentionSample
{
	public long Id { get; set; }
	public int Tier { get; set; }
	public DateTime BucketStartUtc { get; set; }
	/// <summary>Economic zone ID, or zero for world scope.</summary>
	public long EconomicZoneId { get; set; }
	public long CurrencyId { get; set; }
	public int Metric { get; set; }
	public decimal LowGlobalBaseValue { get; set; }
	public DateTime LowObservedAtUtc { get; set; }
	public long LowSnapshotId { get; set; }
	public decimal HighGlobalBaseValue { get; set; }
	public DateTime HighObservedAtUtc { get; set; }
	public long HighSnapshotId { get; set; }
	public decimal ClosingGlobalBaseValue { get; set; }
	public DateTime ClosingObservedAtUtc { get; set; }
	public long ClosingSnapshotId { get; set; }
}
