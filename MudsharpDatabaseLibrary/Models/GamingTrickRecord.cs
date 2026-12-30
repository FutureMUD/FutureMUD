#nullable enable

using System;

namespace MudSharp.Models;

/// <summary>Private audit of an executed attempt. Neither the seat ledger nor an eyewitness account.</summary>
public class GamingTrickRecord
{
	public string RoundKey { get; set; } = string.Empty;
	public long SubjectId { get; set; }
	public long BodyId { get; set; }
	public long RoomId { get; set; }
	public long EquipmentId { get; set; }
	public int Seat { get; set; }
	public string Act { get; set; } = string.Empty;
	public string Result { get; set; } = string.Empty;
	public string? Transfer { get; set; }
	public DateTime ResolvedAt { get; set; }
}

/// <summary>One person's direct observation. Never copy concealed cards, calls or audit details into this record.</summary>
public class GamingWitness
{
	public long Id { get; set; }
	public string RoundKey { get; set; } = string.Empty;
	public long SubjectId { get; set; }
	public long WitnessId { get; set; }
	public long? LawId { get; set; }
	public long? AuthorityId { get; set; }
	public long RoomId { get; set; }
	public string GameTime { get; set; } = string.Empty;
	public string Account { get; set; } = string.Empty;
	public bool Recognised { get; set; }
	public bool Completed { get; set; }
	public DateTime ObservedAt { get; set; }
	public DateTime? ReportedAt { get; set; }
	public string? Reporter { get; set; }
}
