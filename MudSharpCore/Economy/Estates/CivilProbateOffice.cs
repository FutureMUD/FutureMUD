#nullable enable
using System;
using System.Collections.Generic;

namespace MudSharp.Economy.Estates;

/// <summary>Optional local policy for human probate and its fallback jurisdiction.</summary>
public sealed class CivilProbateOffice
{
	public long ZoneId { get; set; }
	public long RoomId { get; set; }
	public long HumanRaceId { get; set; }
	public List<long> FallbackZoneIds { get; set; } = new();
	public long? FallbackClanId { get; set; }
}

/// <summary>Links an estate to a particular final death and records a revival hold.</summary>
public sealed class CivilDeathCase
{
	public long ZoneId { get; set; }
	public long CharacterId { get; set; }
	public long CorpseId { get; set; }
	public long EstateId { get; set; }
	public bool Initialised { get; set; }
	public bool HeldForRevival { get; set; }
	public bool RevivalRecorded { get; set; }
	public bool RevivalReconciled { get; set; }
	public bool AllowShortfall { get; set; }
	public string? TransactionReceipt { get; set; }
	public string? LastRuling { get; set; }
	public long? LastRulingBy { get; set; }
	public DateTime? LastRulingUtc { get; set; }
	public Dictionary<long, decimal> AssetValuations { get; set; } = new();
	public List<long> EvidenceClaimIds { get; set; } = new();
	public Dictionary<long, long> EvidenceClaimLinks { get; set; } = new();
	public List<CivilEstateRuling> Rulings { get; set; } = new();
}

public sealed class CivilEstateRuling
{
	public DateTime Utc { get; set; }
	public long? ActorId { get; set; }
	public string Action { get; set; } = "";
	public string Reason { get; set; } = "";
}
