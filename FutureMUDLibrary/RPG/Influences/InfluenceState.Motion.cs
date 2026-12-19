#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp.RPG.Influences;

/// <summary>A snapshot of the actual room and equipment before the next world change.</summary>
public sealed record InfluencePresence(long BodyId, bool Primary, decimal? Ground,
	IReadOnlyCollection<string>? Equipment = null, DateTime? WardExpires = null, decimal? Unwarded = null)
{
	public decimal? At(DateTime now) => WardExpires <= now ? Unwarded : Ground;
}

public readonly record struct InfluencePull(decimal Rate, decimal TargetUnits, decimal Reduction, int Priority)
{
	public decimal Target => TargetUnits / TimeSpan.TicksPerHour;
}

public sealed partial class InfluenceState
{
	public decimal Reduction(InfluenceDefinition definition, InfluencePresence body, string? channel, decimal cap = 1)
	{
		if (channel is null || cap == 0 || (ProtectionUntil.Count == 0 && body.Equipment is not { Count: > 0 })) return 0;
		var families = new Dictionary<string, decimal>();
		foreach (var (key, shield) in definition.Protections)
		{
			if (shield.Channel != channel ||
				!(ProtectionUntil.GetValueOrDefault(key) > Age || body.Equipment?.Contains(key) == true)) continue;
			families[shield.Family] = Math.Max(families.GetValueOrDefault(shield.Family), shield.Reduction);
		}

		var fraction = 1m;
		foreach (var reduction in families.Values) fraction *= 1m - reduction;
		return Math.Min(cap, 1m - fraction);
	}

	private readonly record struct SourceChoice(InfluencePull Pull, decimal Strength, InfluenceDirection Direction,
		bool Primary, long BodyId)
	{
		// A tie cannot depend on which body entered the world first.
		public bool Beats(SourceChoice other) => Strength != other.Strength
			? Strength > other.Strength
			: Primary != other.Primary ? Primary : BodyId < other.BodyId;
	}

	public InfluencePull Pull(InfluenceDefinition definition, IReadOnlyList<InfluencePresence> bodies, DateTime now)
	{
		var view = Read(definition);
		var best = new SourceChoice(new InfluencePull(0, ExposureUnits, 0, int.MinValue), 0, default, false, 0);
		List<SourceChoice>? choices = bodies.Count > 1 && definition.Presence == InfluencePresencePolicy.Priority ? [] : null;
		foreach (var body in bodies)
		{
			var ground = body.At(now);
			if (ground.HasValue && definition.Conflict(view.Present, ground.Value).Value is { PauseMotion: true, RecordOnly: false })
				return new InfluencePull(0, ExposureUnits, 0, int.MaxValue);
			if (definition.Presence == InfluencePresencePolicy.Primary && !body.Primary) continue;

			foreach (var rule in definition.Motion.Values)
			{
				if (rule.Priority < best.Pull.Priority ||
					rule.Source is not null && !(ground is not null && rule.Source.Contains(ground.Value))) continue;

				var target = rule.Target switch
				{
					InfluenceTarget.Standing => 0,
					_ => Math.Clamp(rule.Target switch
					{
						InfluenceTarget.Neutral => definition.Neutral,
						InfluenceTarget.Constant => rule.Constant!.Value,
						_ => ground!.Value
					}, rule.Floor ?? definition.Minimum, rule.Ceiling ?? definition.Maximum) -
						(rule.Reference == InfluenceValue.Earned ? Earned : view.Standing)
				};
				var units = definition.BoundExposure(target) * TimeSpan.TicksPerHour;
				var distance = units - ExposureUnits;
				var reduction = Reduction(definition, body, rule.Protection, rule.MaxReduction);
				var strength = rule.Rate * (rule.Proportional ? Math.Abs(ground!.Value - definition.Neutral) : 1m) * (1m - reduction);
				var rate = Allows(rule.Direction, distance) ? Math.Sign(distance) * strength : 0;
				var choice = new SourceChoice(new InfluencePull(rate, units, reduction, rule.Priority),
					strength, rule.Direction, body.Primary, body.BodyId);
				choices?.Add(choice);
				// A high-priority presence at its limit still excludes lower-priority sources.
				if (rule.Priority > best.Pull.Priority || rate != 0 && (best.Pull.Rate == 0 || choice.Beats(best)))
					best = choice;
			}
		}

		var pull = best.Pull;
		if (pull.Rate == 0 || choices is null) return pull;
		// A stronger source at equilibrium does not currently move. Stop at its target if
		// crossing it would make that source immediately pull back. Otherwise two bodies
		// could oscillate by one heartbeat, or a long update could skip the boundary.
		foreach (var choice in choices)
		{
			if (choice.Pull.Priority != pull.Priority || !choice.Beats(best) ||
				!Allows(choice.Direction, -pull.Rate)) continue;
			var limit = choice.Pull.TargetUnits;
			if (pull.Rate > 0
				? limit >= ExposureUnits && limit < pull.TargetUnits
				: limit <= ExposureUnits && limit > pull.TargetUnits)
				pull = pull with { TargetUnits = limit, Rate = limit == ExposureUnits ? 0 : pull.Rate };
			if (pull.Rate == 0) break;
		}
		return pull;
	}

	public bool Suppressed(InfluenceDefinition definition, InfluencePresence body, InfluenceConflict rule) =>
		Reduction(definition, body, rule.Suppression) >= 1m;

	/// <summary>
	/// Integrate the half-open interval under its original conditions. Advance an identity once, including
	/// simultaneous presences. Materialise at most one outstanding pulse per body. The owner rechecks it
	/// against the live body and permission to cause harm before delivery.
	/// </summary>
	public bool Advance(InfluenceDefinition definition, IReadOnlyList<InfluencePresence> bodies,
		TimeSpan elapsed, DateTime end)
	{
		if (elapsed < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(elapsed));
		if (bodies.Count == 0) return Expire(definition, end);
		var now = end - elapsed;
		var changed = Expire(definition, now);
		changed |= ReconcileDanger(definition, bodies, now);
		while (now < end)
		{
			var pull = Pull(definition, bodies, now);
			var ticks = NextBoundary(definition, bodies, now, (end - now).Ticks, pull);
			changed |= AdvanceDanger(definition, bodies, now, ticks);
			if (pull.Rate != 0)
			{
				var step = Math.Min(Math.Abs(pull.TargetUnits - ExposureUnits), Math.Abs(pull.Rate) * ticks);
				ExposureUnits += Math.Sign(pull.Rate) * step;
				changed = true;
			}

			if (Windows.Count != 0 || ProtectionUntil.Count != 0 || Marks.Values.Any(x => x.Until.HasValue))
			{
				Age += ticks;
				changed = true;
			}

			now = now.AddTicks(ticks);
			changed |= Expire(definition, now);
			changed |= ReconcileDanger(definition, bodies, now);
		}

		return changed;
	}

	/// <summary>Sleep indefinitely at equilibrium. A room, equipment, status or deed change wakes the subject.</summary>
	public TimeSpan? NextWake(InfluenceDefinition definition, IReadOnlyList<InfluencePresence> bodies, DateTime now)
	{
		if (bodies.Count == 0) return null;
		var pull = Pull(definition, bodies, now);
		var ticks = NextBoundary(definition, bodies, now, long.MaxValue, pull);
		foreach (var body in bodies)
		{
			if (!Danger.TryGetValue(body.BodyId, out var clock)) continue;
			var rule = definition.Conflicts[clock.Rule];
			if (body.At(now) is { } site && rule.Ground.Contains(site) && rule.Subject.Contains(Read(definition).Present))
			{
				if (!Suppressed(definition, body, rule)) ticks = Math.Min(ticks, clock.Remaining);
			}
			else ticks = Math.Min(ticks, rule.ResetSeconds * TimeSpan.TicksPerSecond - clock.Safe);
		}

		foreach (var window in Windows.Values)
		{
			foreach (var until in window) ticks = Math.Min(ticks, until - Age);
		}

		return ticks == long.MaxValue ? null : TimeSpan.FromTicks(Math.Max(1, ticks));
	}

	private long NextBoundary(InfluenceDefinition definition, IReadOnlyList<InfluencePresence> bodies, DateTime now,
		long maximum, InfluencePull pull)
	{
		var ticks = maximum;
		foreach (var mark in Marks.Values)
		{
			if (mark.Until.HasValue) ticks = Math.Min(ticks, mark.Until.Value - Age);
			if (mark.Deadline.HasValue) ticks = Math.Min(ticks, (mark.Deadline.Value - now).Ticks);
		}

		foreach (var until in ProtectionUntil.Values) ticks = Math.Min(ticks, until - Age);
		foreach (var body in bodies)
		{
			if (body.WardExpires > now) ticks = Math.Min(ticks, (body.WardExpires.Value - now).Ticks);
		}

		if (pull.Rate == 0) return Math.Max(1, ticks);
		var standing = Read(definition).Standing;
		void StopAt(decimal? value, bool inclusive)
		{
			if (!value.HasValue) return;
			var distance = (value.Value - standing) * TimeSpan.TicksPerHour - ExposureUnits;
			if (distance == 0 && inclusive || distance != 0 && Math.Sign(distance) != Math.Sign(pull.Rate) ||
				Math.Abs(distance) > Math.Abs(pull.TargetUnits - ExposureUnits)) return;
			// Saturate before division for very small nonzero configured rates.
			if (Math.Abs(pull.Rate) < Math.Abs(distance) / long.MaxValue) return;
			var time = distance / pull.Rate;
			var next = inclusive ? decimal.Ceiling(time) : decimal.Floor(time) + 1;
			if (next > 0 && next < ticks) ticks = (long)next;
		}

		void Cross(InfluenceRange range)
		{
			StopAt(range.Min, pull.Rate > 0 == range.IncludeMin);
			StopAt(range.Max, pull.Rate < 0 == range.IncludeMax);
		}

		StopAt(standing + pull.Target, true);
		foreach (var conflict in definition.Conflicts.Values) Cross(conflict.Subject);
		foreach (var band in definition.Bands.Values) Cross(band.Range);
		return Math.Max(1, ticks);
	}

	private bool ReconcileDanger(InfluenceDefinition definition, IReadOnlyList<InfluencePresence> bodies, DateTime now)
	{
		if (definition.Conflicts.Count == 0 && Danger.Count == 0) return false;
		var changed = false;
		var present = Read(definition).Present;
		foreach (var body in bodies)
		{
			Danger.TryGetValue(body.BodyId, out var clock);
			var pair = body.At(now) is { } ground ? definition.Conflict(present, ground) : default;
			if (pair.Value?.RecordOnly == true || clock is not null &&
				definition.Conflicts.TryGetValue(clock.Rule, out var observed) && observed.RecordOnly)
			{
				changed |= Danger.Remove(body.BodyId);
				clock = null;
				if (pair.Value?.RecordOnly == true) continue;
			}
			if (pair.Value is null)
			{
				if (clock is null) continue;
				if (!definition.Conflicts.TryGetValue(clock.Rule, out var old) || clock.Safe >= old.ResetSeconds * TimeSpan.TicksPerSecond)
					changed |= Danger.Remove(body.BodyId);
				else if (clock.Due)
				{
					Danger[body.BodyId] = clock with { Due = false };
					changed = true;
				}

				continue;
			}

			if (clock?.Rule != pair.Key)
			{
				Danger[body.BodyId] = new InfluenceDanger(pair.Key, pair.Value.GraceSeconds * TimeSpan.TicksPerSecond);
				changed = true;
			}
			else if (clock.Safe != 0 || clock.Due && Suppressed(definition, body, pair.Value))
			{
				Danger[body.BodyId] = clock with { Safe = 0, Due = false };
				changed = true;
			}
		}

		return changed;
	}

	private bool AdvanceDanger(InfluenceDefinition definition, IReadOnlyList<InfluencePresence> bodies, DateTime now, long ticks)
	{
		if (Danger.Count == 0) return false;
		var present = Read(definition).Present;
		var changed = false;
		foreach (var body in bodies)
		{
			if (!Danger.TryGetValue(body.BodyId, out var clock)) continue;
			var rule = definition.Conflicts[clock.Rule];
			if (body.At(now) is not { } site || !rule.Ground.Contains(site) || !rule.Subject.Contains(present))
			{
				Danger[body.BodyId] = clock with { Safe = clock.Safe + ticks };
			}
			else if (!Suppressed(definition, body, rule))
			{
				Danger[body.BodyId] = ticks >= clock.Remaining
					? clock with { Remaining = rule.RepeatSeconds * TimeSpan.TicksPerSecond, Due = true }
					: clock with { Remaining = clock.Remaining - ticks };
			}
			else continue;
			changed = true;
		}

		return changed;
	}
}
