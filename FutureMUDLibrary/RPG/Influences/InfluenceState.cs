#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace MudSharp.RPG.Influences;

public sealed record InfluenceMark(string Cause, string Stage, long DefinitionRevision, long? Until,
	DateTime? Deadline, long? ActorId, string Reason);

/// <summary>The last committed classification is consulted even after the active record has expired.</summary>
public sealed record InfluenceHistory(string Cause, string? Family, int Rank, bool Closed = false,
	decimal Credited = 0, InfluenceRoute Route = InfluenceRoute.Consequence);

public sealed record InfluenceDanger(string Rule, long Remaining, long Safe = 0, bool Due = false);

/// <summary>
/// Store only active obligations, repeat windows and physical clocks. Receipts preserve closed history.
/// Exposure is measured in point-ticks per hour so subdivision never rounds a tick's contribution.
/// </summary>
public sealed partial class InfluenceState
{
	public string? Profile { get; set; }
	public decimal Earned { get; set; }
	public decimal ExposureUnits { get; set; }
	public long Age { get; set; }
	public bool Intoxicated { get; set; }
	public Dictionary<string, InfluenceMark> Marks { get; set; } = [];
	public Dictionary<string, List<long>> Windows { get; set; } = [];
	public Dictionary<string, long> ProtectionUntil { get; set; } = [];
	public ServiceRecord? Service { get; set; }
	public Dictionary<long, InfluenceDanger> Danger { get; set; } = [];

	[JsonIgnore]
	// Keep the remainder in ExposureUnits. Reserve identical fractional precision for both
	// readings regardless of the number of digits to the left of the decimal point.
	public decimal Exposure => decimal.Round(ExposureUnits / TimeSpan.TicksPerHour, 18);

	public static InfluenceState Start(InfluenceDefinition definition, string? profile = null) =>
		new() { Profile = profile, Earned = definition.Profile(profile).Initial };

	public InfluenceState Copy() => new()
	{
		Profile = Profile, Earned = Earned, ExposureUnits = ExposureUnits, Age = Age, Intoxicated = Intoxicated,
		Marks = new(Marks), Windows = Windows.ToDictionary(x => x.Key, x => x.Value.ToList()),
		ProtectionUntil = new(ProtectionUntil), Danger = new(Danger), Service = Service?.Copy()
	};

	public InfluenceReading Read(InfluenceDefinition definition)
	{
		decimal marks = 0;
		Dictionary<string, decimal>? groups = null;
		foreach (var mark in Marks.Values)
		{
			var stage = definition.Stages[mark.Stage];
			if (stage.Group is null)
			{
				marks += stage.Amount;
				continue;
			}

			groups ??= [];
			groups[stage.Group] = groups.GetValueOrDefault(stage.Group) + stage.Amount;
		}

		if (groups is not null)
		{
			foreach (var (key, amount) in groups) marks += definition.Groups[key].Bound(amount);
		}

		var standing = definition.Bound(Earned + marks, Profile);
		var exposure = Exposure;
		var present = definition.Bound(standing + exposure, Profile);
		return new InfluenceReading(Earned, marks, standing, exposure, present, definition.Band(present)?.Label);
	}

	public InfluenceCheck Check(InfluenceDefinition definition, string role)
	{
		if (!definition.Roles.TryGetValue(role, out var rule))
			return InfluenceCheck.Refuse("That role is unavailable.");

		var reading = Read(definition);
		var value = rule.Value switch
		{
			InfluenceValue.Earned => reading.Earned,
			InfluenceValue.Standing => reading.Standing,
			_ => reading.Present
		};
		bool Active(string flag) => Marks.Values.Any(x => definition.Stages[x.Stage].Flag == flag);
		return rule.Range.Contains(value) && rule.Exclude?.Any(Active) != true && rule.Require?.All(Active) != false
			? InfluenceCheck.Pass
			: InfluenceCheck.Refuse(rule.Refusal);
	}

	public bool Ready(string key, int maximum = 1) =>
		!Windows.TryGetValue(key, out var spent) || spent.Count(x => x > Age) < maximum;

	public void Spend(string key, int seconds)
	{
		if (seconds <= 0) return;
		if (!Windows.TryGetValue(key, out var spent)) Windows[key] = spent = [];
		spent.Add(Age + seconds * TimeSpan.TicksPerSecond);
	}

	public decimal ChangeEarned(InfluenceDefinition definition, decimal delta, decimal? limit = null)
	{
		var start = Earned;
		var target = definition.Bound(start + delta, Profile);
		if (limit is not null)
		{
			target = delta > 0
				? Math.Max(start, Math.Min(target, limit.Value))
				: Math.Min(start, Math.Max(target, limit.Value));
		}

		Earned = target;
		return target - start;
	}

	public void Displace(InfluenceDefinition definition, decimal delta)
	{
		var width = (definition.Maximum - definition.Minimum) * TimeSpan.TicksPerHour;
		ExposureUnits = Math.Clamp(ExposureUnits + delta * TimeSpan.TicksPerHour, -width, width);
	}

	public decimal Cleanse(decimal amount, InfluenceDirection direction)
	{
		if (amount <= 0 || !Allows(direction, -ExposureUnits)) return 0;
		var removed = Math.Min(Math.Abs(ExposureUnits), amount * TimeSpan.TicksPerHour);
		ExposureUnits -= Math.Sign(ExposureUnits) * removed;
		return removed / TimeSpan.TicksPerHour;
	}

	public static bool Allows(InfluenceDirection direction, decimal delta) => delta != 0 &&
		(direction == InfluenceDirection.Either || direction == InfluenceDirection.Increase == (delta > 0));

	/// <summary>Called on a candidate copy. The owner commits the resulting state and receipt together.</summary>
	public InfluenceCheck Apply(InfluenceDefinition definition, string causeKey, string incident,
		InfluenceHistory? prior, long revision, DateTime now, long? actorId, string reason)
	{
		if (!definition.Causes.TryGetValue(causeKey, out var cause)) return InfluenceCheck.Refuse("Unknown cause.");
		if (prior is not null && (prior.Closed || cause.Family is null || prior.Family != cause.Family ||
			cause.Rank <= prior.Rank) || prior is null && Marks.ContainsKey(incident))
			return InfluenceCheck.Refuse("This incident already has an equal, higher or final finding.");

		if (cause.MaxPerWindow > 0 && !Ready("cause/" + causeKey, cause.MaxPerWindow))
			return InfluenceCheck.Refuse("The repeat limit is already reached.");

		switch (cause.Route)
		{
			case InfluenceRoute.Earned:
				ChangeEarned(definition, cause.Amount, cause.Limit);
				break;
			case InfluenceRoute.Exposure:
				Displace(definition, cause.Amount);
				break;
			case InfluenceRoute.Consequence:
				SetStage(definition, incident, causeKey, cause.Stage!, revision, now, actorId, reason);
				break;
		}

		Spend("cause/" + causeKey, cause.WindowSeconds);
		return InfluenceCheck.Pass;
	}

	public InfluenceCheck Resolve(InfluenceDefinition definition, string incident, string expected, string transition,
		long revision, DateTime now, long? actorId, string reason)
	{
		if (!Marks.TryGetValue(incident, out var mark) || mark.Stage != expected)
			return InfluenceCheck.Refuse("That obligation is no longer at the expected stage.");
		if (definition.Stages[expected].Transitions is not { } transitions || !transitions.TryGetValue(transition, out var next))
			return InfluenceCheck.Refuse("That action cannot settle this obligation.");
		SetStage(definition, incident, mark.Cause, next, revision, now, actorId, reason);
		return InfluenceCheck.Pass;
	}

	private void SetStage(InfluenceDefinition definition, string incident, string cause, string key, long revision,
		DateTime now, long? actorId, string reason)
	{
		if (key == InfluenceDefinition.Released)
		{
			Marks.Remove(incident);
			return;
		}

		var stage = definition.Stages[key];
		long? until = null;
		DateTime? deadline = null;
		if (stage.Seconds is { } seconds)
		{
			if (stage.Clock == InfluenceClock.Embodied) until = Age + seconds * TimeSpan.TicksPerSecond;
			else deadline = now.AddSeconds(seconds);
		}

		Marks[incident] = new InfluenceMark(cause, key, revision, until, deadline, actorId, reason);
	}

	public bool Expire(InfluenceDefinition definition, DateTime now)
	{
		var changed = false;
		if (Marks.Count != 0)
		{
			foreach (var incident in Marks.Keys.ToArray())
			{
				while (Marks.TryGetValue(incident, out var mark) && (mark.Until <= Age || mark.Deadline <= now))
				{
					var next = definition.Stages[mark.Stage].OnExpiry ?? InfluenceDefinition.Released;
					SetStage(definition, incident, mark.Cause, next, mark.DefinitionRevision,
						mark.Deadline ?? now, mark.ActorId, mark.Reason);
					changed = true;
				}
			}
		}

		foreach (var (key, value) in ProtectionUntil)
		{
			if (value <= Age) changed |= ProtectionUntil.Remove(key);
		}

		foreach (var (key, spent) in Windows)
		{
			changed |= spent.RemoveAll(x => x <= Age) != 0;
			if (spent.Count == 0) Windows.Remove(key);
		}

		return changed;
	}
}
