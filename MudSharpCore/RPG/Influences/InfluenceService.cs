#nullable enable
using Microsoft.EntityFrameworkCore;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.NPC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace MudSharp.RPG.Influences;

/// <summary>Owned by the game loop. No global singleton, offline ticks, per-room subscription or script polling.</summary>
internal sealed partial class InfluenceService : IInfluenceService, IDisposable
{
	internal sealed class Scale(InfluenceScale row, InfluenceDefinition rules)
	{
		internal InfluenceScale Row = row;
		internal InfluenceDefinition Rules = rules;
		internal readonly Dictionary<long, SiteRecord> Sites = [];
		internal readonly Dictionary<long, Participant> People = [];
		internal readonly HashSet<long> Known = [];
		internal string? Problem;
		internal bool NeedsRepair;
		internal bool Active => Row.Enabled && Problem is null;
		internal bool Applies(ICharacter actor) => actor.IsPlayerCharacter ? Rules.Players : Rules.Npcs;
	}

	internal sealed class Participant(long id, InfluenceState state, long revision, DateTime now)
	{
		internal readonly long Id = id;
		internal InfluenceState State = state;
		internal long Revision = revision;
		internal long Changes;
		internal DateTime Since = now;
		internal DateTime? Wake;
		internal InfluencePresence[] Sources = [];
		internal bool PendingSave;
		internal bool ExpiryWarning;
		internal Dictionary<long, InfluenceConflict>? LastConflicts;
	}

	private sealed class BodyLink(InfluenceService owner, ICharacter actor, IRoom site, IBody body)
	{
		internal readonly ICharacter Actor = actor;
		internal readonly IRoom Site = site;
		internal readonly IBody Body = body;
		internal void Hook()
		{
			Body.OnInventoryChange += Equipment;
			Actor.CurrentBodyChanged += Changed;
			Actor.OnQuit += Removed;
			Actor.OnDeath += Removed;
		}

		internal void Detach()
		{
			Body.OnInventoryChange -= Equipment;
			Actor.CurrentBodyChanged -= Changed;
			Actor.OnQuit -= Removed;
			Actor.OnDeath -= Removed;
		}

		private void Removed(IPerceivable _) => owner.Leave(Actor, Site);
		private void Changed(ICharacter who, IBody oldBody, IBody newBody) => owner.Refresh(who);
		private void Equipment(InventoryState from, InventoryState to, IGameItem item)
		{
			if (from == InventoryState.Worn || to == InventoryState.Worn) owner.Refresh(Actor);
		}
	}

	private readonly IFuturemud _world;
	private readonly InfluenceStore _store;
	private readonly Dictionary<long, Scale> _scales = [];
	private readonly Dictionary<long, List<BodyLink>> _present = [];
	// Room.Leave and Room.Enter are separate synchronous calls. Hold departure cues only
	// for that transfer so a logout cannot manufacture relief on a later login.
	private readonly Dictionary<ICharacter, List<(Scale Scale, long Body, string Text)>> _departures =
		new(ReferenceEqualityComparer.Instance);
	private readonly HashSet<long> _vacated = [];
	private readonly Dictionary<long, HashSet<long>> _bySite = [];
	private readonly SortedSet<(DateTime At, long Scale, long Person)> _queue = [];
	private readonly HashSet<(Scale Scale, Participant Person)> _dirty = [];
	private readonly HashSet<(long Scale, long Id)> _settling = [];
	private bool _running;
	private bool _disposed;
	private DateTime _nextSave;
	internal int Scheduled => _queue.Count;
	internal int Unsaved => _dirty.Count;
	internal int Occupied => _bySite.Count;
	internal IEnumerable<Scale> Scales => _scales.Values;
	internal bool Configured => _scales.Count != 0;
	internal static long Id(ICharacter actor) => CharacterInstanceIdentityComparer.IdentityId(actor);
	private static DateTime Now => RuntimeClock.UtcNow;

	internal InfluenceService(IFuturemud world, InfluenceStore? store = null)
	{
		_world = world;
		_store = store ?? new InfluenceStore();
		_store.Uncertain += UnconfirmedWrite;
	}

	private void UnconfirmedWrite(long scaleId)
	{
		if (_scales.TryGetValue(scaleId, out var scale))
			Quarantine(scale, "A write could not be reconciled. Check the receipts and reload before resuming.", true);
		else
			_world.SystemMessage("An influence scale may have been created. Check storage before retrying.", true);
	}

	internal void Initialise()
	{
		_store.Read(db =>
		{
			foreach (var row in db.InfluenceScales.AsNoTracking().ToList())
			{
				var scale = new Scale(row, new InfluenceDefinition());
				_scales.Add(row.Id, scale);
				try
				{
					scale.Rules = InfluenceJson.Read<InfluenceDefinition>(row.Definition);
					scale.Rules.Validate();
				}
				catch (Exception ex) when (ex is ArgumentException or JsonException or OverflowException)
				{
					// Keep identifiable work on hold. Never expose a null rule from malformed
					// authoring data to the work or offering paths of an otherwise healthy world.
					scale.Rules = new InfluenceDefinition
					{
						Work = scale.Rules.Work.Where(x => x.Value is not null).ToDictionary(),
						Service = scale.Rules.Service.Where(x => x.Value is not null).ToDictionary(),
						Settlements = scale.Rules.Settlements.Where(x => x.Value is not null).ToDictionary()
					};
					Quarantine(scale, ex.Message, true);
				}
			}

			if (!Configured) return true;
			foreach (var row in db.RoomInfluences.AsNoTracking())
			{
				var scale = _scales[row.ScaleId];
				try
				{
					var site = InfluenceJson.Read<InfluenceSite>(row.State);
					ValidateSite(scale.Rules, site);
					scale.Sites.Add(row.RoomId, new SiteRecord(row.Revision, site));
				}
				catch (Exception ex) when (ex is ArgumentException or JsonException)
				{
					Quarantine(scale, $"Invalid room #{row.RoomId}. {ex.Message}", true);
				}
			}

			foreach (var key in db.CharacterInfluences.AsNoTracking().Select(x => new { x.ScaleId, x.CharacterId }))
				_scales[key.ScaleId].Known.Add(key.CharacterId);
			return true;
		});
		foreach (var scale in _scales.Values.Where(x => x.Problem is null))
		{
			try { References(scale.Rules, scale); }
			catch (ArgumentException ex) { Quarantine(scale, ex.Message); }
		}
		Rebuild();
	}

	private void Quarantine(Scale scale, string problem, bool needsRepair = false)
	{
		scale.Problem = problem;
		scale.NeedsRepair |= needsRepair;
		scale.Row.AllowHarm = false;
		foreach (var person in scale.People.Values)
		{
			if (person.Wake is { } wake) _queue.Remove((wake, scale.Row.Id, person.Id));
			person.Wake = null;
		}
		_world.SystemMessage($"Influence scale {scale.Row.Name} suspended. {problem}", true);
	}

	internal Scale? Find(string name) => _scales.Values.FirstOrDefault(x =>
		x.Row.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

	private Participant Get(Scale scale, long id, ICharacter? actor = null) =>
		TryGet(scale, id, actor) ?? throw new InvalidOperationException("This participant requires a staff review.");

	private static string? InitialProfile(Scale scale, ICharacter? actor)
	{
		if (scale.Rules.NpcTemplates.Count == 0) return null;
		var npc = actor?.Identity as INPC ?? actor as INPC;
		return npc?.Template is { } template ? scale.Rules.NpcTemplates.GetValueOrDefault(template.Id)?.Profile : null;
	}

	private Participant? TryGet(Scale scale, long id, ICharacter? actor = null)
	{
		if (scale.Problem is not null) return null;
		if (scale.People.TryGetValue(id, out var person)) return person;
		if (!_present.ContainsKey(id)) _vacated.Add(id);
		if (!scale.Known.Contains(id))
			return scale.People[id] = new Participant(id, InfluenceState.Start(scale.Rules, InitialProfile(scale, actor)), 0, Now);
		try
		{
			var row = _store.Read(db => db.CharacterInfluences.AsNoTracking()
				.SingleOrDefault(x => x.ScaleId == scale.Row.Id && x.CharacterId == id));
			if (row is null) throw new ArgumentException("Missing stored state.");
			var state = InfluenceJson.Read<InfluenceState>(row.State);
			ValidateState(scale.Rules, state);
			return scale.People[id] = new Participant(id, state, row.Revision, Now);
		}
		catch (Exception ex) when (ex is ArgumentException or JsonException or OverflowException or System.Data.Common.DbException)
		{
			Quarantine(scale, $"Cannot load participant #{id} ({ex.GetType().Name}).", true);
			return null;
		}
	}

	private static void ValidateState(InfluenceDefinition rules, InfluenceState state)
	{
		if (state.Service is { } record && (rules.Devotion is not { } devotion ||
		    record.AwaitingPractice.Overlaps(record.Lessons) ||
		    record.Lessons.Any(id => !devotion.Lessons.ContainsKey(id)) ||
		    record.AwaitingPractice.Any(id => devotion.Lessons.GetValueOrDefault(id)?.RehearsalSpellId is null) ||
		    record.ShiftHours.Any(x => x.Key <= 0 || !double.IsFinite(x.Value) || x.Value < 0) ||
		    record.RecentUtcTicks.Any(x => x <= 0 || x > DateTime.MaxValue.Ticks)))
			throw new ArgumentException("An existing service record or personal lesson is incompatible.");
		if (state.Age < 0 || state.Age > DateTime.MaxValue.Ticks ||
			state.Profile is not null && !rules.Profiles.ContainsKey(state.Profile) ||
			state.Earned != rules.Bound(state.Earned, state.Profile) ||
			state.Exposure != rules.BoundExposure(state.Exposure) ||
			state.Marks.Any(x => !Key(x.Key) || x.Value is null || !rules.Stages.ContainsKey(x.Value.Stage) ||
				!rules.Causes.ContainsKey(x.Value.Cause) || x.Value.Until.HasValue && x.Value.Deadline.HasValue) ||
			state.ProtectionUntil.Any(x => !rules.Protections.ContainsKey(x.Key) || x.Value < 0) ||
			state.Windows.Values.Any(x => x is null || x.Any(y => y < 0)) ||
			state.Danger.Values.Any(x => x is null || x.Safe < 0 || x.Remaining <= 0 || !rules.Conflicts.ContainsKey(x.Rule)))
			throw new ArgumentException("An existing profile, contribution, reaction or protection is incompatible.");
	}

	private static void ValidateSite(InfluenceDefinition rules, InfluenceSite site)
	{
		if (site.Binding == SiteBinding.Override != site.Value.HasValue ||
			site.Value is { } value && value != rules.Bound(value) ||
			site.Ward is { } ward && ward != rules.Bound(ward) ||
			site.Claim is { } claim && !rules.Settlements.ContainsKey(claim.Step))
			throw new ArgumentException("Existing ground or site work is incompatible.");
	}

	private void Rebuild()
	{
		if (!_running && _scales.Values.Any(x => x.Active))
		{
			_running = true;
			_world.HeartbeatManager.SecondHeartbeat += Tick;
			_nextSave = Now.AddSeconds(30);
			// Secondary bodies live only under their identity and in their physical room.
			var actors = _world.Actors.SelectMany(actor => (actor.Identity?.Instances ?? [])
					.Cast<ICharacter>().Prepend(actor))
				.Distinct<ICharacter>(ReferenceEqualityComparer.Instance)
				.ToArray();
			foreach (var actor in actors)
			{
				if (actor.Location is { } room && room.Characters.Any(x => ReferenceEquals(x, actor))) Enter(actor, room);
			}
			return;
		}

		foreach (var id in _present.Keys.ToArray()) Rebind(id, Now);
		if (_running && !_scales.Values.Any(x => x.Active)) Stop();
	}

	private void Stop()
	{
		if (_running) _world.HeartbeatManager.SecondHeartbeat -= Tick;
		_running = false;
		foreach (var link in _present.Values.SelectMany(x => x)) link.Detach();
		_present.Clear();
		_attendance.Clear();
		_departures.Clear();
		ReleaseVacated();
		_bySite.Clear();
		_queue.Clear();
	}

	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;
		_store.Uncertain -= UnconfirmedWrite;
		Stop();
	}

	public void Checkpoint()
	{
		var now = Now;
		foreach (var id in _present.Keys.ToArray()) Settle(id, now);
		Flush(int.MaxValue);
	}

	// A normal transfer leaves one room and enters the next before the next heartbeat.
	// Retain the participant across that pair instead of querying storage on every exit.
	private void ReleaseVacated()
	{
		foreach (var id in _vacated)
		{
			foreach (var scale in _scales.Values)
			{
				if (scale.People.TryGetValue(id, out var person) && !person.PendingSave)
					scale.People.Remove(id);
			}
		}
		_vacated.Clear();
	}

	private void Tick()
	{
		_departures.Clear();
		ReleaseVacated();
		var now = Now;
		TrackAttendance(now);
		var budget = 256;
		while (_queue.Count != 0 && _queue.Min.At <= now && budget-- > 0)
		{
			var due = _queue.Min;
			_queue.Remove(due);
			var scale = _scales[due.Scale];
			if (!scale.People.TryGetValue(due.Person, out var person)) continue;
			person.Wake = null;
			if (scale.Active) Settle(scale, person, now);
		}

		if (_nextSave > now) return;
		try
		{
			Flush(128);
			_nextSave = now.AddSeconds(_dirty.Count == 0 ? 30 : 1);
		}
		catch (Exception ex)
		{
			_nextSave = now.AddSeconds(30);
			_world.SystemMessage($"Saving influence state failed ({ex.GetType().Name}). The changes remain queued.", true);
		}
	}

	private void Schedule(Scale scale, Participant person)
	{
		if (person.Wake.HasValue) _queue.Remove((person.Wake.Value, scale.Row.Id, person.Id));
		person.Wake = null;
		if (!scale.Active || person.Sources.Length == 0) return;
		var delay = person.State.NextWake(scale.Rules, person.Sources, person.Since);
		if (!delay.HasValue) return;
		var next = delay.Value > TimeSpan.FromSeconds(30) ? TimeSpan.FromSeconds(30) : delay.Value;
		person.Wake = person.Since + next;
		_queue.Add((person.Wake.Value, scale.Row.Id, person.Id));
	}

	private static CharacterInfluence Row(Scale scale, Participant person, InfluenceState state) =>
		new() { ScaleId = scale.Row.Id, CharacterId = person.Id, Revision = person.Revision + 1, State = InfluenceJson.Write(state) };

	private void Saved(Scale scale, Participant person)
	{
		person.Revision++;
		person.PendingSave = false;
		scale.Known.Add(person.Id);
		_dirty.Remove((scale, person));
	}

	private void Flush(int limit)
	{
		if (_dirty.Count == 0) return;
		var batch = _dirty.Where(x => !x.Scale.NeedsRepair).Take(limit).ToArray();
		if (batch.Length == 0) return;
		_store.Commit(batch.Select(x => Row(x.Scale, x.Person, x.Person.State)), [], []);
		foreach (var (scale, person) in batch)
		{
			Saved(scale, person);
			if (!_present.ContainsKey(person.Id)) scale.People.Remove(person.Id);
		}
	}
}
