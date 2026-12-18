#nullable enable
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp.RPG.Influences;

internal sealed partial class InfluenceService
{
	private static bool Live(ICharacter actor) => Id(actor) > 0 && actor is { IsGuest: false, IsEmbodied: true } &&
		actor.Body is { Id: > 0 } && !actor.State.IsDead() && !actor.State.HasFlag(CharacterState.Stasis);

	public void Enter(ICharacter actor, IRoom site)
	{
		if (!_running || !Live(actor) || !ReferenceEquals(actor.Location, site)) return;
		var id = Id(actor);
		var now = Now;
		Settle(id, now);
		if (!Live(actor) || !ReferenceEquals(actor.Location, site)) return;
		if (!_present.TryGetValue(id, out var links)) _present[id] = links = [];
		var previous = links.Find(x => ReferenceEquals(x.Actor, actor));
		if (previous is not null)
		{
			if (ReferenceEquals(previous.Site, site) && ReferenceEquals(previous.Body, actor.Body))
			{
				Rebind(id, now);
				return;
			}

			RemoveLink(id, previous, links);
		}

		var link = new BodyLink(this, actor, site, actor.Body);
		link.Hook();
		links.Add(link);
		if (!_bySite.TryGetValue(site.Id, out var occupants)) _bySite[site.Id] = occupants = [];
		occupants.Add(id);
		Rebind(id, now);
	}

	private void RemoveLink(long id, BodyLink link, List<BodyLink> links)
	{
		link.Detach();
		links.Remove(link);
		if (links.All(x => x.Site.Id != link.Site.Id) && _bySite.TryGetValue(link.Site.Id, out var occupants))
		{
			occupants.Remove(id);
			if (occupants.Count == 0) _bySite.Remove(link.Site.Id);
		}
	}

	public void Leave(ICharacter actor, IRoom site)
	{
		var id = Id(actor);
		if (!_present.TryGetValue(id, out var links)) return;
		var previous = links.Find(x => ReferenceEquals(x.Actor, actor) && ReferenceEquals(x.Site, site));
		if (previous is null) return;
		var now = Now;
		Settle(id, now);
		if (!links.Contains(previous)) return;
		RemoveLink(id, previous, links);
		if (links.Count == 0) _present.Remove(id);
		Rebind(id, now);
	}

	public void Refresh(ICharacter actor)
	{
		if (!_running) return;
		if (actor.Location is { } site && Live(actor) && site.Characters.Any(x => ReferenceEquals(x, actor)))
		{
			Enter(actor, site);
			return;
		}

		var current = _present.GetValueOrDefault(Id(actor))?.Find(x => ReferenceEquals(x.Actor, actor));
		if (current is not null) Leave(actor, current.Site);
	}

	public void Refresh(IRoom site)
	{
		if (!_bySite.TryGetValue(site.Id, out var occupants)) return;
		var now = Now;
		foreach (var id in occupants.ToArray())
		{
			Settle(id, now);
			Rebind(id, now);
		}
	}

	private static InfluenceGround? Ground(Scale scale, IRoom site, DateTime now, bool includeInactive = false)
	{
		if (!includeInactive && !scale.Active || site.Id <= 0 || site.Temporary) return null;
		var record = scale.Sites.GetValueOrDefault(site.Id);
		var data = record?.Data;
		if (data?.Binding == SiteBinding.Disabled) return null;
		var value = data?.Value;
		var locked = data?.Locked == true;
		var origin = "room";
		if (value is null)
		{
			// A mobile interior never inherits its exterior's agricultural eligibility.
			if (site is Room { HostedVehicleId: not null }) return null;
			if (site.OwningZone is { } zone && scale.Rules.Zones.TryGetValue(zone.Id, out var defaultZone))
			{
				value = defaultZone.Value;
				locked = defaultZone.Locked;
				origin = $"zone #{zone.Id}";
			}
			else if (site.CurrentOverlay?.Terrain is { } terrain && scale.Rules.Terrains.TryGetValue(terrain.Id, out var defaultTerrain))
			{
				value = defaultTerrain.Value;
				locked = defaultTerrain.Locked;
				origin = $"terrain #{terrain.Id}";
			}
			else return null;
		}

		var effective = !locked && data?.Expires > now && data.Ward.HasValue ? data.Ward.Value : value.Value;
		return new InfluenceGround(value.Value, effective, locked, record?.Revision ?? 0, origin);
	}

	public InfluenceGround? Ground(IRoom site, string scale) =>
		Find(scale) is { Active: true } current ? Ground(current, site, Now) : null;

	private static InfluencePresence Source(Scale scale, BodyLink link, DateTime now)
	{
		var site = Ground(scale, link.Site, now);
		var worn = scale.Rules.Protections.Any(x => x.Value.WornPrototypeId.HasValue)
			? link.Body.DirectWornItems.Select(x => x.Prototype.Id).ToHashSet()
			: null;
		var gear = worn is null ? null : scale.Rules.Protections
			.Where(x => x.Value.WornPrototypeId is { } id && worn.Contains(id))
			.Select(x => x.Key).ToArray();
		var end = scale.Sites.GetValueOrDefault(link.Site.Id)?.Data.Expires;
		return new InfluencePresence(link.Body.Id, link.Actor.IsPrimaryInstance, site?.Effective,
			gear, end > now ? end : null, site?.Durable);
	}

	private void Rebind(long id, DateTime now)
	{
		_present.TryGetValue(id, out var links);
		foreach (var scale in _scales.Values)
		{
			if (!scale.Active || links is null || !scale.Applies(links[0].Actor))
			{
				if (!scale.People.TryGetValue(id, out var existing)) continue;
				existing.Sources = [];
				Schedule(scale, existing);
				if (!existing.PendingSave) scale.People.Remove(id);
				continue;
			}

			var person = Get(scale, id);
			var before = Conflicts(scale, person, person.Since);
			person.Sources = links.Select(x => Source(scale, x, now)).DistinctBy(x => x.BodyId).ToArray();
			person.Since = now;
			if (person.State.Advance(scale.Rules, person.Sources, TimeSpan.Zero, now)) Changed(scale, person);
			Feedback(scale, person, before, null, now);
			Schedule(scale, person);
		}
	}

	private void Changed(Scale scale, Participant person)
	{
		person.PendingSave = true;
		_dirty.Add((scale, person));
	}

	private void Settle(long id, DateTime now)
	{
		foreach (var scale in _scales.Values)
		{
			if (scale.Active && scale.People.TryGetValue(id, out var person)) Settle(scale, person, now);
		}
	}

	private void Settle(Scale scale, Participant person, DateTime now)
	{
		if (!scale.Active || now < person.Since || !_settling.Add((scale.Row.Id, person.Id))) return;
		try
		{
			var before = Conflicts(scale, person, person.Since);
			var band = person.State.Read(scale.Rules).Band;
			var changed = person.State.Advance(scale.Rules, person.Sources, now - person.Since, now);
			person.Since = now;
			if (changed) Changed(scale, person);
			Feedback(scale, person, before, band, now);
			Deliver(scale, person, now);
			Schedule(scale, person);
		}
		finally
		{
			_settling.Remove((scale.Row.Id, person.Id));
		}
	}

	private static Dictionary<long, InfluenceConflict>? Conflicts(Scale scale, Participant person, DateTime now)
	{
		if (scale.Rules.Conflicts.Count == 0 || person.Sources.Length == 0) return null;
		var present = person.State.Read(scale.Rules).Present;
		Dictionary<long, InfluenceConflict>? result = null;
		foreach (var source in person.Sources)
		{
			if (source.At(now) is not { } ground || scale.Rules.Conflict(present, ground).Value is not { } rule ||
				person.State.Suppressed(scale.Rules, source, rule)) continue;
			result ??= [];
			result[source.BodyId] = rule;
		}
		return result;
	}

	private void Feedback(Scale scale, Participant person, Dictionary<long, InfluenceConflict>? before,
		string? priorBand, DateTime now)
	{
		if (!_present.TryGetValue(person.Id, out var links)) return;
		var after = Conflicts(scale, person, now);
		var view = person.State.Read(scale.Rules);
		var band = scale.Rules.Band(view.Present);
		var impending = false;
		if (after is null && scale.Rules.Conflicts.Count > 0 &&
			(person.State.Marks.Values.Any(x => x.Until <= person.State.Age + TimeSpan.TicksPerMinute ||
				x.Deadline <= now.AddMinutes(1)) || person.State.ProtectionUntil.Values.Any(x => x <= person.State.Age + TimeSpan.TicksPerMinute)))
		{
			var future = person.State.Copy();
			future.Advance(scale.Rules, person.Sources, TimeSpan.FromMinutes(1), now.AddMinutes(1));
			impending = person.Sources.Any(x => x.At(now.AddMinutes(1)) is { } site &&
				scale.Rules.Conflict(future.Read(scale.Rules).Present, site).Value is { } hazard &&
				!future.Suppressed(scale.Rules, x, hazard));
		}

		foreach (var link in links.ToArray())
		{
			var current = after?.GetValueOrDefault(link.Body.Id);
			var old = before?.GetValueOrDefault(link.Body.Id);
			if (current is not null && current != old) link.Actor.OutputHandler?.Send(current.Warning.ColourError());
			else if (old?.ExitMessage is { } exit && current is null) link.Actor.OutputHandler?.Send(exit);
			else if (priorBand is not null && priorBand != band?.Label && band?.Feeling is { } text)
				link.Actor.OutputHandler?.Send(text);
			if (impending && !person.ExpiryWarning)
				link.Actor.OutputHandler?.Send("Your protection here is about to fail. Move to safety now.".ColourError());
		}

		person.ExpiryWarning = impending;
	}

	private void Deliver(Scale scale, Participant person, DateTime now)
	{
		if (person.State.Danger.Count == 0 || !_present.TryGetValue(person.Id, out var links)) return;
		foreach (var link in links.ToArray())
		{
			if (!person.State.Danger.TryGetValue(link.Body.Id, out var clock) || !clock.Due) continue;
			person.State.Danger[link.Body.Id] = clock with { Due = false };
			if (!scale.Active || !scale.Row.AllowHarm || !Live(link.Actor) ||
				!ReferenceEquals(link.Actor.Body, link.Body) || !ReferenceEquals(link.Actor.Location, link.Site) ||
				!links.Contains(link) || Ground(scale, link.Site, now) is not { } ground) continue;
			var rule = scale.Rules.Conflict(person.State.Read(scale.Rules).Present, ground.Effective);
			if (rule.Key != clock.Rule || rule.Value.RecordOnly ||
				person.State.Suppressed(scale.Rules, Source(scale, link, now), rule.Value)) continue;
			InfluenceDamage.Apply(link.Actor, scale.Row.Id, rule.Key, rule.Value);
		}
	}

	private static InfluenceState Projection(Scale scale, Participant person, DateTime now)
	{
		if (person.Since >= now || !scale.Active) return person.State;
		var copy = person.State.Copy();
		copy.Advance(scale.Rules, person.Sources, now - person.Since, now);
		return copy;
	}

	public InfluenceReading? Inspect(ICharacter actor, string scale) =>
		Find(scale) is { Active: true } current && current.Applies(actor) && Id(actor) > 0
			? Projection(current, Get(current, Id(actor)), Now).Read(current.Rules)
			: null;

	public InfluenceCheck CheckRole(ICharacter actor, string scale, string role) =>
		Find(scale) is { Active: true } current && current.Applies(actor) && Id(actor) > 0
			? Projection(current, Get(current, Id(actor)), Now).Check(current.Rules, role)
			: InfluenceCheck.Refuse("That role is unavailable.");

	public InfluenceCheck CheckEntry(ICharacter actor, IRoom destination)
	{
		if (!Live(actor)) return InfluenceCheck.Pass;
		var now = Now;
		foreach (var scale in _scales.Values)
		{
			if (!scale.Active || !scale.Applies(actor) || scale.Rules.Conflicts.Count == 0 ||
				Ground(scale, destination, now) is not { } ground) continue;
			var person = Get(scale, Id(actor));
			var state = Projection(scale, person, now);
			var risk = scale.Rules.Conflict(state.Read(scale.Rules).Present, ground.Effective);
			if (risk.Value is null || state.Suppressed(scale.Rules,
				Source(scale, new BodyLink(this, actor, destination, actor.Body), now), risk.Value)) continue;
			return InfluenceCheck.Refuse(risk.Value.Warning);
		}

		return InfluenceCheck.Pass;
	}

	private static bool Knows(ICharacter actor, long? knowledgeId) =>
		knowledgeId is null || actor.Knowledges.Any(x => x.Id == knowledgeId);

	public string? Description(ICharacter subject, ICharacter observer) =>
		Describe(observer, scale => Inspect(subject, scale.Row.Name)?.Present, band => band.Appearance);

	public string? Description(IRoom site, ICharacter observer) =>
		Describe(observer, scale => Ground(scale, site, Now)?.Effective, band => band.GroundCue);

	private string? Describe(ICharacter observer, Func<Scale, decimal?> value, Func<InfluenceBand, string?> message)
	{
		List<string>? cues = null;
		foreach (var scale in _scales.Values)
		{
			if (!scale.Active || scale.Rules.Bands.Count == 0 || value(scale) is not { } reading ||
				scale.Rules.Band(reading) is not { } band || !Knows(observer, band.ObserverKnowledgeId) ||
				message(band) is not { Length: > 0 } text) continue;
			(cues ??= []).Add(text);
		}

		return cues is null ? null : string.Join(" ", cues);
	}
}
