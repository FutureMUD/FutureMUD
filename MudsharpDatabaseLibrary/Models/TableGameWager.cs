#nullable enable

using System;

namespace MudSharp.Models;

/// <summary>A funded seat survives its layout, the equipment, the licence and the character's current body.</summary>
public class TableGameWager
{
	public string RoundKey { get; set; } = string.Empty;
	public int Seat { get; set; }
	public long ComponentId { get; set; }
	public long CharacterId { get; set; }
	public long BodyId { get; set; }
	public long? LicenceId { get; set; }
	public long RulesId { get; set; }
	public int Revision { get; set; }
	public long CurrencyId { get; set; }
	public decimal Unit { get; set; }
	public decimal Quantum { get; set; }
	public decimal Reserved { get; set; }
	public decimal Committed { get; set; }
	public decimal? Award { get; set; }
	public string? Result { get; set; }
	public DateTime FundedAt { get; set; }
	public DateTime? SettledAt { get; set; }
	public DateTime? CollectedAt { get; set; }
	public string? CollectionKey { get; set; }
}
