#nullable enable

using System;

namespace MudSharp.Models;

/// <summary>
/// A shift and its reserved fee outlive the physical game, the original employment and the host's body.
/// SlotKey survives completion. Cancellation releases it. ActiveHostId is cleared on either transition.
/// </summary>
public class GamingBooking
{
	public string Id { get; set; } = string.Empty;
	public long VenueId { get; set; }
	public long SurfaceId { get; set; }
	public long HostId { get; set; }
	public long? ActiveHostId { get; set; }
	public long? JobId { get; set; }
	public long? ContractId { get; set; }
	public long ShopId { get; set; }
	public long CurrencyId { get; set; }
	public decimal Fee { get; set; }
	public long Window { get; set; }
	public bool Lesson { get; set; }
	public string? SlotKey { get; set; }
	public string? LessonKey { get; set; }
	public long? GuestId { get; set; }
	public string? RoundKey { get; set; }
	public DateTime StartedAt { get; set; }
	public DateTime? CheckedAt { get; set; }
	public DateTime? PlayedAt { get; set; }
	public DateTime? WitnessedAt { get; set; }
	public DateTime? ReleasedAt { get; set; }
	public DateTime? EarnedAt { get; set; }
	public DateTime? CollectedAt { get; set; }
	public string? CollectionKey { get; set; }
}
