#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MudSharp.RPG.Influences;

/// <summary>One strict format for editor, templates, saved definitions and runtime checkpoints.</summary>
public static class InfluenceJson
{
	private static readonly JsonSerializerOptions Compact = new()
	{
		PropertyNameCaseInsensitive = true,
		AllowDuplicateProperties = false,
		UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
		RespectNullableAnnotations = true,
		RespectRequiredConstructorParameters = true,
		Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
	};
	private static readonly JsonSerializerOptions Formatted = new(Compact) { WriteIndented = true };

	public static string Write<T>(T instance, bool format = false) =>
		JsonSerializer.Serialize(instance, format ? Formatted : Compact);

	public static T Read<T>(string json) =>
		JsonSerializer.Deserialize<T>(json, Compact) ?? throw new JsonException("A value is required.");
}

public sealed partial record InfluenceDefinition
{
	public const string Released = "released";

	public static bool IsKey(string? value) => value is { Length: > 0 and <= 48 } &&
		value.All(c => c is >= 'a' and <= 'z' or >= '0' and <= '9' or '-' or '_');

	public void Validate()
	{
		void Check(bool valid, string message)
		{
			if (!valid) throw new ArgumentException(message);
		}

		bool InRange(decimal value) => value >= Minimum && value <= Maximum;
		void Interval(InfluenceRange range, string key, bool within = true)
		{
			if (range is null || range.Min > range.Max ||
				range.Min.HasValue && range.Min == range.Max && !(range.IncludeMin && range.IncludeMax) ||
				within && ((range.Min is { } low && !InRange(low)) || (range.Max is { } high && !InRange(high)) ||
					range.Min == Maximum && !range.IncludeMin || range.Max == Minimum && !range.IncludeMax))
			{
				throw new ArgumentException($"Empty or out of range interval in {key}.");
			}
		}

		void Keys<T>(Dictionary<string, T> values)
		{
			foreach (var (key, value) in values)
			{
				Check(IsKey(key) && value is not null, $"Invalid key or missing value for '{key}'. Use lower-case letters, digits, - or _.");
			}
		}

		Check(Minimum >= -1000000 && Maximum <= 1000000 && Minimum < Maximum &&
			InRange(Neutral) && InRange(Initial ?? Neutral), "Check the scale limits, neutral and starting value.");
		Keys(Profiles);
		Keys(Bands);
		Keys(Motion);
		Keys(Conflicts);
		Keys(Groups);
		Keys(Stages);
		Keys(Causes);
		Keys(Roles);
		Keys(Protections);
		Keys(Rites);
		Devotion?.Validate(this);
		Keys(Work);
		Keys(Service);
		Keys(Settlements);
		foreach (var (id, binding) in NpcTemplates)
			Check(Npcs && id > 0 && binding is not null && IsKey(binding.Profile) && Profiles.ContainsKey(binding.Profile),
				$"Invalid NPC template or initial profile for #{id}.");
		foreach (var (key, profile) in Profiles)
		{
			Check((profile.Min ?? Minimum) >= Minimum && (profile.Max ?? Maximum) <= Maximum &&
				(profile.Min ?? Minimum) <= profile.Initial && profile.Initial <= (profile.Max ?? Maximum),
				$"Invalid bounds or starting value in profile {key}.");
		}

		foreach (var (id, site) in Zones.Concat(Terrains))
		{
			Check(id > 0 && site is not null && InRange(site.Value), $"Invalid site default for #{id}.");
		}

		foreach (var (key, band) in Bands)
		{
			Interval(band.Range, key);
			Check(!string.IsNullOrWhiteSpace(band.Label) && band.ObserverKnowledgeId is null or > 0,
				$"Invalid label or observer knowledge for {key}.");
			Check(!Bands.Any(x => x.Key != key && band.Range.Overlaps(x.Value.Range)), $"Band {key} overlaps another band.");
		}

		foreach (var (key, rule) in Motion)
		{
			if (rule.Source is not null) Interval(rule.Source, key);
			Check(rule.Rate is > 0 and <= 1000000 && rule.MaxReduction is >= 0 and <= 1 &&
				(rule.Protection is null || IsKey(rule.Protection)) &&
				rule.Reference != InfluenceValue.Present && (rule.Target == InfluenceTarget.Constant) == rule.Constant.HasValue &&
				(!rule.Constant.HasValue || InRange(rule.Constant.Value)) &&
				(rule.Source is not null || rule.Target != InfluenceTarget.Ground && !rule.Proportional) &&
				(rule.Floor is null || InRange(rule.Floor.Value)) && (rule.Ceiling is null || InRange(rule.Ceiling.Value)) &&
				(rule.Floor ?? Minimum) <= (rule.Ceiling ?? Maximum), $"Invalid target, rate or protection in motion {key}.");
			Check(!Motion.Any(x => x.Key != key && x.Value.Priority == rule.Priority &&
				(rule.Source is null || x.Value.Source is null || x.Value.Source.Overlaps(rule.Source))),
				$"Ambiguous motion at priority {rule.Priority} in {key}.");
		}

		foreach (var (key, hazard) in Conflicts)
		{
			Interval(hazard.Subject, key);
			Interval(hazard.Ground, key);
			Check(!string.IsNullOrWhiteSpace(hazard.Warning) && hazard.MaxParts is >= 1 and <= 32 &&
				hazard.GraceSeconds > 0 && hazard.RepeatSeconds > 0 &&
				hazard.ResetSeconds >= 0 && (hazard.Suppression is null || IsKey(hazard.Suppression)) &&
				new[] { hazard.Damage, hazard.Pain, hazard.Stun }.All(x => double.IsFinite(x) && x >= 0),
				$"Invalid conflict timing, warning, suppression or damage in {key}.");
			Check(!Conflicts.Any(x => x.Key != key && hazard.Subject.Overlaps(x.Value.Subject) &&
				hazard.Ground.Overlaps(x.Value.Ground)), $"Ambiguous conflict pair in {key}.");
		}

		foreach (var (key, limit) in Groups)
		{
			Interval(limit, key, false);
			Check(limit.IncludeMin && limit.IncludeMax && limit.Contains(0), $"Group {key} must include zero and use inclusive limits.");
		}

		bool Next(string stage) => stage == Released || Stages.ContainsKey(stage);
		foreach (var (key, stage) in Stages)
		{
			Check(key != Released && (stage.Group is null || Groups.ContainsKey(stage.Group)) &&
				(stage.Flag is null || IsKey(stage.Flag)) && stage.Amount is >= -2000000 and <= 2000000 &&
				(stage.Seconds is null or > 0) && (stage.OnExpiry is null || stage.Seconds.HasValue && Next(stage.OnExpiry)) &&
				(stage.Transitions?.All(x => IsKey(x.Key) && x.Value is not null && Next(x.Value)) ?? true),
				$"Invalid amount, group, flag, lifetime or transition in {key}.");
			var chain = new HashSet<string> { key };
			for (var next = stage.OnExpiry; next is not null && next != Released; next = Stages[next].OnExpiry)
			{
				Check(Stages.ContainsKey(next) && chain.Add(next), $"Unknown or cyclic automatic stage after {key}.");
			}
		}

		var releasable = new HashSet<string> { Released };
		while (true)
		{
			var count = releasable.Count;
			foreach (var (key, stage) in Stages)
			{
				if (stage.Seconds.HasValue && releasable.Contains(stage.OnExpiry ?? Released) ||
					stage.Transitions?.Values.Any(releasable.Contains) == true) releasable.Add(key);
			}
			if (releasable.Count == count) break;
		}

		foreach (var (key, cause) in Causes)
		{
			Check(cause.Route == InfluenceRoute.Consequence
				? cause.Stage is not null && Stages.ContainsKey(cause.Stage) && cause.Amount == 0 && cause.Limit is null
				: cause.Stage is null && cause.Family is null && cause.Rank == 0 && cause.Amount is >= -2000000 and <= 2000000 &&
				  cause.Amount != 0 && (cause.Limit is null || cause.Route == InfluenceRoute.Earned && InRange(cause.Limit.Value)),
				$"Choose one numeric route and a valid amount or stage for {key}.");
			Check((cause.Family is null ? cause.Rank == 0 : IsKey(cause.Family) && cause.Rank > 0) &&
				cause.WindowSeconds >= 0 && cause.MaxPerWindow >= 0 && (cause.WindowSeconds == 0) == (cause.MaxPerWindow == 0) &&
				cause.Fact is not (InfluenceFactKind.Sober or InfluenceFactKind.DisputedDeath) &&
				!Causes.Any(x => x.Key != key && (cause.Fact.HasValue && x.Value.Fact == cause.Fact ||
					cause.Family is not null && x.Value.Family == cause.Family && x.Value.Rank == cause.Rank)),
				$"Check the repeat window, fact or classification priority for {key}.");
		}

		var flags = Stages.Values.Select(x => x.Flag).OfType<string>().ToHashSet();
		bool KnownRole(string? key) => key is null || Roles.ContainsKey(key);
		foreach (var (key, role) in Roles)
		{
			Interval(role.Range, key);
			Check(!string.IsNullOrWhiteSpace(role.Refusal) && (role.Require ?? []).Concat(role.Exclude ?? []).All(flags.Contains) &&
				!(role.Require ?? []).Intersect(role.Exclude ?? []).Any(), $"Unknown or contradictory condition in role {key}.");
			Check(Stages.All(x => x.Value.Flag is null || role.Exclude?.Contains(x.Value.Flag) != true || releasable.Contains(x.Key)),
				$"Role {key} excludes a stage with no path to release.");
		}

		foreach (var (key, p) in Protections)
		{
			Check(IsKey(p.Family) && IsKey(p.Channel) && p.Reduction is > 0 and <= 1 &&
				(p.Seconds.HasValue != p.WornPrototypeId.HasValue) && p.Seconds is null or > 0 && p.WornPrototypeId is null or > 0 &&
				(Motion.Values.Any(x => x.Protection == p.Channel) || Conflicts.Values.Any(x => x.Suppression == p.Channel)),
				$"Check the channel, strength and duration or worn item for {key}.");
		}

		foreach (var (key, rite) in Rites)
		{
			if (rite.Ground is not null) Interval(rite.Ground, key);
			Check(!string.IsNullOrWhiteSpace(rite.Description) && KnownRole(rite.Role) && rite.KnowledgeId is null or > 0 &&
				rite.InstrumentId is null or > 0 && rite.LiquidId is null or > 0 && rite.AccessProgId is null or > 0 &&
				rite.SchoolId is null or > 0 && rite.CooldownSeconds >= 0 &&
				double.IsFinite(rite.Volume) && (rite.LiquidId.HasValue ? rite.Volume > 0 : rite.Volume == 0) &&
				(!rite.TestGround.HasValue || InRange(rite.TestGround.Value)) && rite.Amount is >= 0 and <= 2000000 &&
				rite.Cost is >= -2000000 and <= 2000000 && (rite.Kind switch
				{
					InfluenceRiteKind.Cleanse => rite.Amount > 0,
					InfluenceRiteKind.Surety => rite.Amount > 0 && rite.Cost != 0 && rite.Attended && rite.Role is not null,
					InfluenceRiteKind.Protect => rite.Protection is not null && Protections.TryGetValue(rite.Protection, out var p) && p.Seconds.HasValue,
					InfluenceRiteKind.Resolve => rite.Transition is not null && rite.Attended && (!rite.Available || rite.KnowledgeId.HasValue) &&
						Stages.Values.Any(x => x.Transitions?.ContainsKey(rite.Transition) == true),
					InfluenceRiteKind.Ward => rite.Amount > 0 && rite.DurationSeconds > 0 && (!rite.Available || rite.LiquidId.HasValue),
					InfluenceRiteKind.CharacterMinistry or InfluenceRiteKind.ItemMinistry =>
						rite is { DurationSeconds: > 0, SchoolId: not null, AccessProgId: not null,
							Amount: 0, Cost: 0, LiquidId: null, InstrumentId: null, CooldownSeconds: 0, Role: null,
							Ground: null, Protection: null, Transition: null, TestGround: null, Attended: false,
							Direction: InfluenceDirection.Either },
					InfluenceRiteKind.Examine => true,
					_ => false
				}), $"Invalid supplies, permission, target or effect in rite {key}.");
		}

		foreach (var (key, rule) in Work)
		{
			Interval(rule.Ground, key);
			Check(rule.DefinitionId >= (rule.Kind == InfluenceWorkKind.Agriculture ? 0 : 1) && KnownRole(rule.Role) &&
				!string.IsNullOrWhiteSpace(rule.Refusal) &&
				(rule.Role is null || rule.Kind == InfluenceWorkKind.Craft || !rule.Maintained),
				$"Invalid work rule {key}. Maintained project work must use the site independently of worker presence.");
		}

		foreach (var (key, service) in Service)
		{
			Check(service.ProjectId > 0 && double.IsFinite(service.MinimumHours) && service.MinimumHours > 0 &&
				IsKey(service.Stage) && IsKey(service.Transition) && Stages.TryGetValue(service.Stage, out var stage) &&
				stage.Transitions?.ContainsKey(service.Transition) == true &&
				Service.All(x => x.Key == key || x.Value.ProjectId != service.ProjectId) &&
				Settlements.Values.All(x => x.ProjectId != service.ProjectId),
				$"Check the unique project, required hours, stage and transition for service {key}.");
		}

		foreach (var (key, step) in Settlements)
		{
			Interval(step.From, key);
			Check(step.ProjectId > 0 && InRange(step.Target) && !step.From.Contains(step.Target) &&
				step.FocusId > 0 && step.LiquidId > 0 && double.IsFinite(step.Volume) && step.Volume > 0 &&
				KnownRole(step.Role) && step.KnowledgeId is null or > 0 &&
				!Settlements.Any(x => x.Key != key && x.Value.ProjectId == step.ProjectId && step.From.Overlaps(x.Value.From)),
				$"Invalid or ambiguous site operation {key}.");
		}
	}
}
