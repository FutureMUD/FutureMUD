#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using MudSharp.Character;
using MudSharp.Framework.Scheduling;
using MudSharp.Combat.Moves;
using MudSharp.NPC.AI;
using MudSharp.RPG.Influences;
using MudSharp.RPG.Law;

namespace MudSharp.Health;

/// <summary>Occurrence metadata persisted alongside the native wound.</summary>
internal interface IInfluenceInjuryWound : IWound
{
	string? InfluenceOccurrence { get; set; }
}

internal static class InfluenceInjuryFacts
{
	private sealed class Encounter
	{
		internal readonly Dictionary<(long Actor, long Victim), string> Occurrences = new();
		internal readonly HashSet<string> Reported = new();
	}

	private static readonly ConditionalWeakTable<object, Encounter> Encounters = new();
	private static readonly AsyncLocal<(ICharacter Victim, string Occurrence)?> Resolving = new();

	private sealed class ResolutionScope((ICharacter Victim, string Occurrence)? previous) : IDisposable
	{
		public void Dispose() => Resolving.Value = previous;
	}

	internal static IDisposable? EnterResolution(ICharacter victim, IEnumerable<IWound> wounds)
	{
		var service = victim.Gameworld?.Influences;
		if (service is null || !(service.Observes(InfluenceFactKind.Killing) ||
		    service.Observes(InfluenceFactKind.DisputedDeath))) return null;
		var occurrence = ResolveOccurrence(wounds
			.Where(x => ReferenceEquals(x.Parent, victim))
			.Select(x => (x as IInfluenceInjuryWound)?.InfluenceOccurrence));
		var previous = Resolving.Value;
		Resolving.Value = occurrence is null ? null : (victim, occurrence);
		return new ResolutionScope(previous);
	}

	internal static void Wounded(ICharacter victim, IWound wound)
	{
		var service = victim.Gameworld?.Influences;
		if (service is null || !(service.Observes(InfluenceFactKind.Injury) ||
		    service.Observes(InfluenceFactKind.Killing) || service.Observes(InfluenceFactKind.DisputedDeath)) ||
		    wound is not IInfluenceInjuryWound tracked || tracked.InfluenceOccurrence is not null || wound.OriginalDamage <= 0 || wound.IsFriendlyWound ||
		    CommandExecutionScope.CurrentMove is not { } move || move is IDefenseMove ||
		    move.Assailant is not { } actor || wound.ActorOrigin is not { } origin ||
		    !MatchesActor(actor, origin, victim) || !move.CharacterTargets.Any(x => ReferenceEquals(x, victim)) ||
		    actor.Combat?.Friendly == true)
		{
			return;
		}

		// Combat persists across moves. An isolated action uses its move as the encounter.
		var encounter = Encounters.GetValue((object?)actor.Combat ?? move, _ => new Encounter());
		var pair = (CharacterInstanceIdentityComparer.IdentityId(actor), CharacterInstanceIdentityComparer.IdentityId(victim));
		if (!encounter.Occurrences.TryGetValue(pair, out var occurrence))
		{
			occurrence = $"injury:{Guid.NewGuid():N}";
			encounter.Occurrences.Add(pair, occurrence);
		}
		if (tracked.InfluenceOccurrence is null)
		{
			tracked.InfluenceOccurrence = occurrence;
			if (wound is MudSharp.Framework.Save.ISaveable saveable) saveable.Changed = true;
		}
		if (service.Observes(InfluenceFactKind.Injury) && encounter.Reported.Add(occurrence))
		{
			service.Report(new InfluenceFact(InfluenceFactKind.Injury, actor, occurrence, pair.Item2));
		}
	}

	internal static bool MatchesActor(ICharacter assailant, ICharacter origin, ICharacter victim)
	{
		var id = CharacterInstanceIdentityComparer.IdentityId(assailant);
		return id > 0 && id == CharacterInstanceIdentityComparer.IdentityId(origin) &&
			id != CharacterInstanceIdentityComparer.IdentityId(victim);
	}

	internal static void Died(ICharacter victim)
	{
		var service = victim.Gameworld?.Influences;
		if (service is null || !(service.Observes(InfluenceFactKind.Killing) || service.Observes(InfluenceFactKind.DisputedDeath)))
		{
			return;
		}
		var now = RuntimeClock.UtcNow;
		var window = AutomaticCrimeExtensions.MurderWoundAttributionWindow(victim.Gameworld);
		var minimum = AutomaticCrimeExtensions.MinimumMurderWoundSeverity(victim.Gameworld);
		var candidates = victim.Body.Wounds
			.Where(x => x.ActorOrigin is { } actor && !ReferenceEquals(actor, victim) &&
			            !x.IsFriendlyWound && x.Severity >= minimum &&
			            x.RealTimeOfWound is { } time && now >= time && now - time <= window)
			.ToArray();
		var marked = candidates
			.OfType<IInfluenceInjuryWound>()
			.Where(x => x.InfluenceOccurrence is not null && x.ActorOrigin is not null)
			.GroupBy(x => x.InfluenceOccurrence)
			.Select(x => x.First())
			.ToArray();
		var resolved = ResolveOccurrence(candidates.Select(x => (x as IInfluenceInjuryWound)?.InfluenceOccurrence));
		if (resolved is not null && marked.Length == 1 &&
		    Resolving.Value is { } resolution && ReferenceEquals(resolution.Victim, victim) &&
		    resolution.Occurrence == resolved)
		{
			if (service.Observes(InfluenceFactKind.Killing))
			{
				service.Report(new InfluenceFact(InfluenceFactKind.Killing, marked[0].ActorOrigin,
					marked[0].InfluenceOccurrence!, CharacterInstanceIdentityComparer.IdentityId(victim)));
			}
			return;
		}
		if (!service.Observes(InfluenceFactKind.DisputedDeath) || candidates.Length == 0) return;
		var death = $"death:{Guid.NewGuid():N}";
		foreach (var group in candidates.GroupBy(x => CharacterInstanceIdentityComparer.IdentityId(x.ActorOrigin)))
		{
			var candidate = group.First();
			var evidence = group.OfType<IInfluenceInjuryWound>()
				.Select(x => x.InfluenceOccurrence)
				.FirstOrDefault(x => x is not null);
			service.Report(new InfluenceFact(InfluenceFactKind.DisputedDeath, candidate.ActorOrigin,
				death, CharacterInstanceIdentityComparer.IdentityId(victim), evidence));
		}
	}

	internal static string? ResolveOccurrence(IEnumerable<string?> occurrences)
	{
		string? resolved = null;
		foreach (var occurrence in occurrences)
		{
			if (string.IsNullOrEmpty(occurrence)) return null;
			if (resolved is not null && resolved != occurrence) return null;
			resolved = occurrence;
		}
		return resolved;
	}
}
