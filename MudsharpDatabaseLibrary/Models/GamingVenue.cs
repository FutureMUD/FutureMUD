#nullable enable

using System.Collections.Generic;

namespace MudSharp.Models;

public class GamingVenue
{
	public long Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public bool Enabled { get; set; }
	public long? KeeperId { get; set; }
	public long? CalendarId { get; set; }
	public int Opens { get; set; }
	public int Closes { get; set; }
	public long? ShopId { get; set; }
	public long? JobListingId { get; set; }
	public long? HostProgId { get; set; }
	public string? LessonPrompt { get; set; }
	public decimal Fee { get; set; }
	public virtual ICollection<GamingTable> Tables { get; set; } = new List<GamingTable>();
}

public class GamingTable
{
	public string? Handling { get; set; }
	public long SurfaceId { get; set; }
	public long RoomId { get; set; }
	public long VenueId { get; set; }
	public string Label { get; set; } = string.Empty;
	public string Service { get; set; } = string.Empty;
	public long? RegularId { get; set; }
	public bool ScheduledRegular { get; set; }
	public long? SponsorClanId { get; set; }
	public bool RegularSponsors { get; set; }
	public decimal MinimumUnit { get; set; }
	public virtual GamingVenue Venue { get; set; } = null!;
	public virtual ICollection<GamingTableGame> Games { get; set; } = new List<GamingTableGame>();
}

public class GamingTableGame
{
	public long SurfaceId { get; set; }
	public long RulesId { get; set; }
	public virtual GamingTable Table { get; set; } = null!;
}
