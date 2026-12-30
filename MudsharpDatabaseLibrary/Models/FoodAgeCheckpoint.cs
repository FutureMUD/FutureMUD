using System;

#nullable enable

namespace MudSharp.Models;

public class FoodAgeCheckpoint
{
	public int Id { get; set; }
	public long AgeTicks { get; set; }
	public DateTime SavedUtc { get; set; }
	public long? CalendarId { get; set; }
	public long? GameSeconds { get; set; }
}
