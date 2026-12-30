#nullable enable

using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

/// <summary>Opt-in per office. Only new deaths receive a clock. Suspending arrivals does
/// not suspend ministry, the game calendar, or recovery of bodies already in use.</summary>
internal sealed record DeathReturnPolicy(long HollowTemplateId, long HollowRaceId,
	long ReturnedTemplateId, long ReturnedRaceId, long HoldingRoomId, long ClergyClanId, long[] ClergyRankIds)
{
	public int Days { get; init; } = 12;
	public int WarningSeconds { get; init; } = 180;
	public int MaximumHollows { get; init; } = 2;
	public int IntervalSeconds { get; init; } = 1800;
	public Dictionary<long, double> HollowSkills { get; init; } = [];
	public Dictionary<long, double> ReturnedSkills { get; init; } = [];
	public bool Paused { get; init; }
}

/// <summary>The primary key is the enclosing final-death receipt. The ID of a materialised
/// actor is a permanent issue receipt, including after its death. Never use a name as a key.</summary>
internal sealed record DeathReturn(long BodyId, string Due, DeathRiteRegistry.Receipt? Rites)
{
	public long NpcId { get; init; }
	public DateTime? CreatedUtc { get; init; }
	public bool Spent { get; init; }
	public bool ActivationPending { get; init; }
	public long OriginId { get; init; }
	public bool IsDue(IEconomicZone zone) => FuneralCase.Now(zone) >= new MudDateTime(Due, zone.Gameworld);

	// Closed earth confines flesh. A likeness is created offstage and cannot move the body.
	internal ReturnOutcome Outcome(bool due, bool closed, bool consecrated)
	{
		if (Spent) return ReturnOutcome.Spent;
		if (NpcId != 0) return Rites is null ? ReturnOutcome.Offstage : ReturnOutcome.Walking;
		if (!due) return ReturnOutcome.Waiting;
		if (Rites is null) return ReturnOutcome.Returned;
		if (!closed) return ReturnOutcome.Hollow;
		return consecrated ? ReturnOutcome.Quiet : ReturnOutcome.Confined;
	}
}

internal enum ReturnOutcome
{
	Waiting, Quiet, Confined, Hollow, Returned, Walking, Offstage, Spent
}
