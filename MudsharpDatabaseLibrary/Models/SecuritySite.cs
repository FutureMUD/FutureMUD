#nullable enable

using System;
using System.Collections.Generic;

namespace MudSharp.Models;

/// <summary>Physical jurisdiction and maximum standing orders for a private employer.</summary>
public class SecuritySite
{
	public long Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public int Version { get; set; } = 1;
	public bool Enabled { get; set; }
	public int HostType { get; set; }
	public long? HostId { get; set; }
	public long? PrincipalId { get; set; }
	public long? PropertyId { get; set; }
	public long? CalendarId { get; set; }
	public int Opens { get; set; }
	public int Closes { get; set; }
	public int Orders { get; set; }
	public long? ConsentProgId { get; set; }
	public long? AdmissionProgId { get; set; }
	public long? EntranceId { get; set; }
	public long? StreetId { get; set; }
	public bool InvitationOnly { get; set; }
	public virtual ICollection<SecurityPost> Posts { get; set; } = new List<SecurityPost>();
}

public class SecurityPost
{
	public long Id { get; set; }
	public long SiteId { get; set; }
	public virtual SecuritySite Site { get; set; } = null!;
	public string Name { get; set; } = string.Empty;
	public long? RoomId { get; set; }
	public long? SurfaceId { get; set; }
	public long? WorkerId { get; set; }
	public long? JobListingId { get; set; }
	public int Duty { get; set; }
	public int Orders { get; set; }
	public bool Required { get; set; }
	public bool AcceptWorkers { get; set; }
	public string Route { get; set; } = string.Empty;
}

/// <summary>Local staff accounts, time-limited invitations and exclusions. Never an automatic criminal charge.</summary>
public class SecurityRecord
{
	public long Id { get; set; }
	public long SiteId { get; set; }
	public int SiteVersion { get; set; }
	public long? RoomId { get; set; }
	public long ActorId { get; set; }
	public long? SubjectId { get; set; }
	public string Kind { get; set; } = string.Empty;
	public string Detail { get; set; } = string.Empty;
	public DateTime RecordedAt { get; set; }
	public DateTime? ExpiresAt { get; set; }
	public long? Shift { get; set; }
}
