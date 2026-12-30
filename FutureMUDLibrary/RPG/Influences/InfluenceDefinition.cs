#nullable enable
using MudSharp.Health;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp.RPG.Influences;

public enum InfluenceDirection { Either, Increase, Decrease }
public enum InfluenceTarget { Ground, Standing, Neutral, Constant }
public enum InfluenceValue { Earned, Standing, Present }
public enum InfluenceRoute { Earned, Exposure, Consequence }
public enum InfluenceClock { Embodied, Deadline }
public enum InfluenceRiteKind { Examine, Cleanse, Protect, Surety, Resolve, Ward, CharacterMinistry, ItemMinistry }
public enum InfluencePresencePolicy { Priority, Primary }

public sealed record InfluenceRange(decimal? Min = null, decimal? Max = null, bool IncludeMin = true, bool IncludeMax = true)
{
	public bool Contains(decimal value) =>
		(Min is null || value > Min || IncludeMin && value == Min) &&
		(Max is null || value < Max || IncludeMax && value == Max);

	public bool Overlaps(InfluenceRange other) =>
		!(Max < other.Min || other.Max < Min ||
			Max.HasValue && Max == other.Min && !(IncludeMax && other.IncludeMin) ||
			Min.HasValue && Min == other.Max && !(IncludeMin && other.IncludeMax));

	public decimal Bound(decimal value) => Math.Clamp(value, Min ?? decimal.MinValue, Max ?? decimal.MaxValue);
}

public sealed record InfluenceProfile(decimal Initial, decimal? Min = null, decimal? Max = null);
public sealed record InfluenceNpcDefault(string Profile);

public sealed record InfluenceBand(InfluenceRange Range, string Label, string? Feeling = null,
	string? Appearance = null, string? GroundCue = null, long? ObserverKnowledgeId = null);

/// <summary>A null source interval selects a clock rule. Rate units are points per real hour of presence.</summary>
public sealed record InfluenceMotion(InfluenceTarget Target, decimal Rate, InfluenceRange? Source = null,
	InfluenceDirection Direction = InfluenceDirection.Either, bool Proportional = false,
	InfluenceValue Reference = InfluenceValue.Standing, decimal? Constant = null,
	decimal? Floor = null, decimal? Ceiling = null, int Priority = 0,
	string? Protection = null, decimal MaxReduction = 1m);

public sealed record InfluenceConflict(InfluenceRange Subject, InfluenceRange Ground, string Warning,
	int GraceSeconds = 20, int RepeatSeconds = 15, int ResetSeconds = 60,
	bool PauseMotion = true, DamageType DamageType = DamageType.Eldritch,
	double Damage = 0, double Pain = 0, double Stun = 0, string? Suppression = null,
	bool RecordOnly = true, string? ExitMessage = null, int MaxParts = 1);

public sealed record InfluenceStage(decimal Amount, string? Group = null, string? Flag = null,
	int? Seconds = null, InfluenceClock Clock = InfluenceClock.Embodied, string? OnExpiry = null,
	Dictionary<string, string>? Transitions = null, string? Guidance = null);

/// <summary>Only consequences in the same classification family can supersede one another.</summary>
public sealed record InfluenceCause(InfluenceRoute Route, decimal Amount = 0, decimal? Limit = null,
	string? Stage = null, string? Family = null, int Rank = 0, InfluenceFactKind? Fact = null,
	bool RecordOnly = false, int WindowSeconds = 0, int MaxPerWindow = 0, string? Feedback = null);

public sealed record InfluenceRole(InfluenceRange Range, string Refusal, InfluenceValue Value = InfluenceValue.Present,
	string[]? Exclude = null, string[]? Require = null);

/// <summary>Timed effects live on the identity. Equipment applies only to the body actually wearing it.</summary>
public sealed record InfluenceProtection(string Channel, string Family, decimal Reduction,
	int? Seconds = null, long? WornPrototypeId = null);

public sealed record InfluenceRite(InfluenceRiteKind Kind, string Description, decimal Amount = 0,
	InfluenceDirection Direction = InfluenceDirection.Either, string? Role = null, long? KnowledgeId = null,
	long? InstrumentId = null, long? LiquidId = null, double Volume = 0, int CooldownSeconds = 0,
	InfluenceRange? Ground = null, string? Protection = null, string? Transition = null,
	decimal Cost = 0, int DurationSeconds = 0, bool Attended = false, decimal? TestGround = null,
	bool Available = true, long? AccessProgId = null, long? SchoolId = null);

public sealed record InfluenceWorkRule(InfluenceWorkKind Kind, long DefinitionId, InfluenceRange Ground,
	string Refusal, bool Effective = false, bool Maintained = true, string? Role = null);

/// <summary>Eligible workers can present a completed local project for one existing obligation.</summary>
public sealed record InfluenceServiceWork(long ProjectId, string Stage, string Transition, double MinimumHours);

/// <summary>One completed local project funds one site operation, committed separately at a fixed focus.</summary>
public sealed record InfluenceSettlement(long ProjectId, InfluenceRange From, decimal Target, long FocusId,
	long LiquidId, double Volume, string? Role = null, long? KnowledgeId = null, string? Message = null);

public sealed record InfluenceSiteDefault(decimal Value, bool Locked = false);

/// <summary>Authoring data only. Keys are stable lower-case identifiers. An empty definition has no simulation.</summary>
public sealed partial record InfluenceDefinition
{
	public decimal Minimum { get; init; } = -100;
	public decimal Maximum { get; init; } = 100;
	public decimal Neutral { get; init; }
	public decimal? Initial { get; init; }
	public bool Players { get; init; } = true;
	public bool Npcs { get; init; } = true;
	public InfluencePresencePolicy Presence { get; init; }
	public Dictionary<string, InfluenceProfile> Profiles { get; init; } = [];
	public Dictionary<long, InfluenceNpcDefault> NpcTemplates { get; init; } = [];
	public Dictionary<string, InfluenceBand> Bands { get; init; } = [];
	public Dictionary<string, InfluenceMotion> Motion { get; init; } = [];
	public Dictionary<string, InfluenceConflict> Conflicts { get; init; } = [];
	public Dictionary<string, InfluenceRange> Groups { get; init; } = [];
	public Dictionary<string, InfluenceStage> Stages { get; init; } = [];
	public Dictionary<string, InfluenceCause> Causes { get; init; } = [];
	public Dictionary<string, InfluenceRole> Roles { get; init; } = [];
	public Dictionary<string, InfluenceProtection> Protections { get; init; } = [];
	public Dictionary<string, InfluenceRite> Rites { get; init; } = [];
	public InfluenceDevotion? Devotion { get; init; }

	public InfluenceDefinition WithContactInjury(bool enabled) =>
		Devotion is { Contact: { } reaction } service && reaction.Enabled != enabled
			? this with { Devotion = service with { Contact = reaction with { Enabled = enabled } } }
			: this;
	public Dictionary<string, InfluenceWorkRule> Work { get; init; } = [];
	public Dictionary<string, InfluenceServiceWork> Service { get; init; } = [];
	public Dictionary<string, InfluenceSettlement> Settlements { get; init; } = [];
	public Dictionary<long, InfluenceSiteDefault> Zones { get; init; } = [];
	public Dictionary<long, InfluenceSiteDefault> Terrains { get; init; } = [];

	public InfluenceBand? Band(decimal value) => Bands.Values.FirstOrDefault(x => x.Range.Contains(value));

	public KeyValuePair<string, InfluenceConflict> Conflict(decimal value, decimal ground) =>
		Conflicts.FirstOrDefault(x => x.Value.Subject.Contains(value) && x.Value.Ground.Contains(ground));

	public InfluenceProfile Profile(string? key) => key is null
		? new InfluenceProfile(Initial ?? Neutral, Minimum, Maximum)
		: Profiles[key];

	public decimal Bound(decimal value, string? key = null)
	{
		var profile = key is null ? null : Profiles[key];
		return Math.Clamp(value, profile?.Min ?? Minimum, profile?.Max ?? Maximum);
	}

	public decimal BoundExposure(decimal value) => Math.Clamp(value, Minimum - Maximum, Maximum - Minimum);
}
