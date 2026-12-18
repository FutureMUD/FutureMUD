#nullable enable
using System;

namespace MudSharp.Models;

public class InfluenceScale
{
	public long Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public long Revision { get; set; }
	public bool Enabled { get; set; }
	public bool AllowHarm { get; set; }
	public string Definition { get; set; } = string.Empty;
}

public class CharacterInfluence
{
	public long ScaleId { get; set; }
	public long CharacterId { get; set; }
	public long Revision { get; set; }
	public string State { get; set; } = string.Empty;
}

public class RoomInfluence
{
	public long ScaleId { get; set; }
	public long RoomId { get; set; }
	public long Revision { get; set; }
	public string State { get; set; } = string.Empty;
}

/// <summary>
/// Durable evidence and replay barrier. Keep participant identifiers for review even if the actor
/// or site is subsequently removed. Live values and active timers belong to the sparse state tables.
/// </summary>
public class InfluenceReceipt
{
	public long Id { get; set; }
	public long ScaleId { get; set; }
	public long DefinitionRevision { get; set; }
	public DateTime RecordedUtc { get; set; }
	public long? CharacterId { get; set; }
	public long? RoomId { get; set; }
	public long? ActorId { get; set; }
	public string Operation { get; set; } = string.Empty;
	public string? Incident { get; set; }
	public string Kind { get; set; } = string.Empty;
	public string Details { get; set; } = string.Empty;
}
