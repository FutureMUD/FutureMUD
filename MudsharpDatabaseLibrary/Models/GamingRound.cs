#nullable enable

using System;

namespace MudSharp.Models;

/// <summary>Immutable funding facts. Authorisation and equipment may change after play.</summary>
public class GamingRound
{
	public string? Handling { get; set; }
	public string RoundKey { get; set; } = string.Empty;
	public string SittingKey { get; set; } = string.Empty;
	public long RoomId { get; set; }
	public long SurfaceId { get; set; }
	public string Equipment { get; set; } = string.Empty;
	public long RulesId { get; set; }
	public int Revision { get; set; }
	public string Title { get; set; } = string.Empty;
	public long? LicenceId { get; set; }
	public long? OperationId { get; set; }
	public int? OperationVersion { get; set; }
	public long? KeeperId { get; set; }
	public long? LawId { get; set; }
	public long? AuthorityId { get; set; }
	public string Terms { get; set; } = string.Empty;
	public string GameTime { get; set; } = string.Empty;
	public decimal? HouseEarnings { get; set; }
	public DateTime FundedAt { get; set; }
}

/// <summary>One first-hand account per witness, keeper, authority and sitting. Only reported accounts reach officers.</summary>
public class GamingObservation
{
	public long Id { get; set; }
	public string SittingKey { get; set; } = string.Empty;
	public string RoundKey { get; set; } = string.Empty;
	public long KeeperId { get; set; }
	public long AuthorityId { get; set; }
	public long WitnessId { get; set; }
	public string Account { get; set; } = string.Empty;
	public bool Recognised { get; set; }
	public DateTime ObservedAt { get; set; }
	public DateTime? ReportedAt { get; set; }
	public string? Reporter { get; set; }
}
