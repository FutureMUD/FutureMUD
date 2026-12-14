#nullable enable

using System;

namespace MudSharp.Models;

public class NpcAgentRequestReservation
{
	public long Id { get; set; }
	public long ArtificialIntelligenceId { get; set; }
	public long NpcCharacterId { get; set; }
	public bool IsAttentionRequest { get; set; }
	public string? ThinkingLevel { get; set; }
	public long? ReviewThroughUtcTicks { get; set; }
	public DateTime HourWindowUtc { get; set; }
	public DateTime DayWindowUtc { get; set; }
	public long ReservedInputTokens { get; set; }
	public long ReservedOutputTokens { get; set; }
	public long? ActualInputTokens { get; set; }
	public long? ActualOutputTokens { get; set; }
	public bool IsInFlight { get; set; }
	public bool WasSubmitted { get; set; }
	public bool IsSettled { get; set; }
}
