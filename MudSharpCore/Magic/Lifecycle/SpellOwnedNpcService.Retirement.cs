#nullable enable

using System.Data;
using Microsoft.EntityFrameworkCore;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Framework.Scheduling;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using RuntimeNpc = MudSharp.NPC.NPC;

namespace MudSharp.Magic.Lifecycle;

public sealed partial class SpellOwnedNpcService
{
	private const string RemovalPending = "Native remains removal pending: ";
	private readonly BodyInventoryEvacuation _evacuation = new();
	private long _lastInspectedRetirementNpcId;
	public bool HasPendingRetirement(ICharacter character, long creatorId)
	{
		var life = FindNpc(character.Id);
		return life is { State: SpellLifecycleState.Retiring or SpellLifecycleState.RemainsPending } &&
			life.Origin.CreatorId == creatorId && life.Entities.Count(x => x.Kind == SpellOwnedEntityKind.AutonomousCharacter) == 1 &&
			life.Entities.Count(x => x.Kind == SpellOwnedEntityKind.Body) == 1 &&
			life.Entities.Any(x => x.Kind == SpellOwnedEntityKind.Body && x.Id == character.Body.Id);
	}

	public bool SuppressNativeRemains(ICharacter character)
	{
		var life = FindNpc(character.Id);
		return life is { Origin.Mode: SpellLifecycleMode.TemporaryCleanup } &&
			life.Entities.Count(x => x.Kind == SpellOwnedEntityKind.Body && x.Id == character.Body.Id) == 1;
	}

	public int ReconcileRetirements(DateTime nowUtc, int limit = 100)
	{
		if (nowUtc.Kind != DateTimeKind.Utc || limit is < 1 or > 1000)
			throw new ArgumentException("A bounded UTC retirement pass is required.");
		// Even an already-durable retirement intent must not enter native callbacks in a
		// read-only caller. Establish writable authority before loading or changing runtime state.
		using var authorization = FMDB.BeginIndependentScope(requireWrites: true);
		ReconcilePersistedDeaths(nowUtc, limit);
		(SpellOwnedLifecycle Life, long ActorId)[] ReadPending()
		{
			using var isolated = FMDB.BeginIndependentScope(); using var db = new FMDB();
			return (from claim in FMDB.Context.MagicSpellOwnedEntities.AsNoTracking()
				join life in FMDB.Context.MagicSpellLifecycles.AsNoTracking().Include(x => x.Entities) on claim.LifecycleId equals life.Id
				where claim.Kind == (int)SpellOwnedEntityKind.AutonomousCharacter && claim.EntityId > _lastInspectedRetirementNpcId &&
					(life.State == (int)SpellLifecycleState.Retiring || life.State == (int)SpellLifecycleState.RemainsPending ||
					 life.State == (int)SpellLifecycleState.Active && life.DeadlineUtc <= nowUtc)
				orderby claim.EntityId
				select new { Life = life, ActorId = claim.EntityId }).Take(limit).ToArray()
				.Select(x => (SpellOwnedLifecycleStore.Read(x.Life), x.ActorId)).ToArray();
		}
		var pending = ReadPending();
		if (pending.Length == 0 && _lastInspectedRetirementNpcId != 0) { _lastInspectedRetirementNpcId = 0; pending = ReadPending(); }
		foreach (var entry in pending)
		{
			_lastInspectedRetirementNpcId = entry.ActorId;
			var initial = entry.Life;
			var life = initial;
			try
			{
				if (life.Diagnostic.StartsWith(ActivationPendingDiagnostic, StringComparison.Ordinal)) continue;
				if (!HasSimpleRetirementClaims(life)) throw new InvalidOperationException("Retirement holds unsupported or ambiguous native ownership claims.");
				var actorId = life.Entities.Single(x => x.Kind == SpellOwnedEntityKind.AutonomousCharacter).Id;
				var bodyId = life.Entities.Single(x => x.Kind == SpellOwnedEntityKind.Body).Id;
				if (world.CharacterArchives?.Find(actorId) is { } archive)
				{
					if (archive.OriginalBodyId != bodyId || archive.LifecycleId != life.Origin.Id)
						throw new InvalidOperationException("The archive does not match this owned physical body.");
					if (world.Actors.Concat(world.CachedActors).Concat(world.NPCs).FirstOrDefault(x => x.Id == actorId) is RuntimeNpc cached &&
						!world.CharacterArchives.TryArchiveNpc(life.Origin.Id, life.Version, cached, TransitionTime(life, nowUtc), out var retryError))
						throw new InvalidOperationException(retryError);
					_store.Complete(life.Origin.Id, life.Version, TransitionTime(life, nowUtc));
					_evacuation.Forget(bodyId);
					continue;
				}
				if (world.TryGetCharacter(actorId, true) is not RuntimeNpc npc || !ReferenceEquals(npc.Gameworld, world) ||
					npc.IsPlayerCharacter || npc.Body.Id != bodyId)
					throw new InvalidOperationException("The exact native NPC/body cannot be loaded safely; retain its graph.");
				if (life.State == SpellLifecycleState.Active)
					life = _store.BeginRetirement(life.Origin.Id, life.Version, SpellRetirementReason.Expiry, TransitionTime(life, nowUtc));
				// This exact creation's outgoing bond must also release on persisted-dead reloads.
				// External effects and relationships retain their ordinary custody guards.
				foreach (var bond in npc.EffectsOfType<SpellNpcControlEffect>().ToArray()) bond.PrepareRetirement(life.Origin.Id);
				foreach (var bond in npc.EffectsOfType<SpellNpcGuardian>().ToArray()) bond.PrepareRetirement(life.Origin.CreatorId);
				if (!npc.State.HasFlag(CharacterState.Dead))
				{
					if (CharacterArchiveService.HasRuntimeDependants(npc))
						throw new InvalidOperationException("Connected controllers, runtime relationships or dependent instances must release before native death or evacuation.");
					if (life.Origin.Mode == SpellLifecycleMode.TemporaryCleanup)
						EvacuateBody(npc.Body, life, RouteSpatialService.Instance.GetEffectiveLocation(npc));
					// Intent is durable before native death. Native Die itself refuses a second death and
					// the post-persistence observer records its one optional remains item.
					npc.Die();
					life = _store.Find(life.Origin.Id)!;
				}
				if (!npc.State.HasFlag(CharacterState.Dead) || life.DeathObservedUtc is null)
					throw new InvalidOperationException("Native death is not durably correlated; terminal work must wait.");
				if ((life.RemainsRemovalRequestedUtc is not null || life.Diagnostic.StartsWith(RemovalPending, StringComparison.Ordinal)) && life.RemainsItemId is { } retryRemains)
					world.TryGetItem(retryRemains, true)?.Delete();
				life = _store.Find(life.Origin.Id)!;
				using (var isolated = FMDB.BeginIndependentScope())
				using (var db = new FMDB())
					if (life.RemainsItemId is { } remains && FMDB.Context.GameItems.Any(x => x.Id == remains))
						throw new InvalidOperationException(life.Diagnostic.StartsWith(RemovalPending, StringComparison.Ordinal)
							? life.Diagnostic : "Native remains retain the exact body until ordinary decay or removal releases them.");
				EvacuateBody(npc.Body, life, RouteSpatialService.Instance.GetEffectiveLocation(npc));
				if (CharacterArchiveService.HasRuntimeDependants(npc) || npc.Effects.Any() || !RetirementBodyEffects.TryCapture(npc.Body, out _))
					throw new InvalidOperationException("Runtime relationships or unadapted effects still retain this native NPC.");
				npc.Quit(silent: true);
				life = _store.Find(life.Origin.Id)!;
				var archives = world.CharacterArchives ?? throw new InvalidOperationException("Native archival is unavailable.");
				if (!archives.TryArchiveNpc(life.Origin.Id, life.Version, npc, TransitionTime(life, nowUtc), out var diagnostic))
					throw new InvalidOperationException(diagnostic);
				life = _store.Find(life.Origin.Id)!;
				_store.Complete(life.Origin.Id, life.Version, TransitionTime(life, nowUtc));
				_evacuation.Forget(bodyId);
			}
			catch (Exception ex)
			{
				life = _store.Find(initial.Origin.Id) ?? life;
				RecordRetirementHold(life, ex.Message.StartsWith(RemovalPending, StringComparison.Ordinal)
					? ex.Message : "Native retirement held: " + ex.Message, nowUtc);
			}
		}
		return pending.Length;
	}

	public bool TryPrepareRemainsRemoval(IGameItem remains, out string diagnostic, bool morphing = false)
	{
		diagnostic = string.Empty;
		if (remains.GetItemType<ICorpse>() is not { OriginalBodyId: > 0 } corpse) return true;
		SpellOwnedLifecycle? life;
		using (var isolated = FMDB.BeginIndependentScope())
		using (var db = new FMDB())
			life = FMDB.Context.MagicSpellLifecycles.AsNoTracking().Include(x => x.Entities)
				.SingleOrDefault(x => x.Entities.Any(e => e.Kind == (int)SpellOwnedEntityKind.Body && e.EntityId == corpse.OriginalBodyId))
				is { } row ? SpellOwnedLifecycleStore.Read(row) : null;
		if (life is null || !life.MayRemoveOwnedEntities) return true;
		try
		{
			if (morphing && remains.Prototype.MorphTargetId is not null)
				throw new InvalidOperationException("Native remains morph held: replacement items require a verified transfer adapter before morph side effects.");
			if (remains is ILateInitialisingItem { IdHasBeenRegistered: false } ||
				!HasSimpleRetirementClaims(life) || life.DeathObservedUtc is null || life.RemainsItemId != remains.Id ||
				corpse.OriginalBody is not { } body || body.Id != corpse.OriginalBodyId ||
				!body.Actor.State.HasFlag(CharacterState.Dead))
				throw new InvalidOperationException("Owned remains require exact persisted native death/body correlation before removal.");
			EvacuateBody(body, life, RouteSpatialService.Instance.GetEffectiveLocation(remains.LocationLevelPerceivable));
			_store.RequestRemainsRemoval(life.Origin.Id, life.Version, remains.Id, TransitionTime(life, RuntimeClock.UtcNow));
			return true;
		}
		catch (Exception ex)
		{
			diagnostic = ex.Message.StartsWith("Native remains morph held:", StringComparison.Ordinal) ? ex.Message : RemovalPending + ex.Message;
			RecordRetirementHold(_store.Find(life.Origin.Id) ?? life, diagnostic, RuntimeClock.UtcNow);
			return false;
		}
	}

	public bool TryNotifyRemainsDeletion(IGameItem remains, Action notify)
	{
		using var authorization = FMDB.BeginIndependentScope(requireWrites: true);
		SpellOwnedLifecycle? life;
		using (var db = new FMDB())
			life = FMDB.Context.MagicSpellLifecycles.AsNoTracking().Include(x => x.Entities)
				.SingleOrDefault(x => x.RemainsItemId == remains.Id) is { } row ? SpellOwnedLifecycleStore.Read(row) : null;
		if (life is null || !life.MayRemoveOwnedEntities) { notify(); return true; }
		if (life.RemainsNotificationCompletedUtc is not null) return true;
		if (life.RemainsRemovalRequestedUtc is null || life.RemainsNotificationAttemptedUtc is not null)
		{
			RecordRetirementHold(life, RemovalPending + "Deletion observers have an incomplete durable attempt; retain remains for review.", RuntimeClock.UtcNow);
			return false;
		}
		life = _store.AttemptRemainsNotification(life.Origin.Id, life.Version, TransitionTime(life, RuntimeClock.UtcNow));
		try
		{
			notify();
			_store.CompleteRemainsNotification(life.Origin.Id, life.Version, TransitionTime(life, RuntimeClock.UtcNow));
			return true;
		}
		catch
		{
			RecordRetirementHold(_store.Find(life.Origin.Id)!, RemovalPending + "Deletion observer attempt did not complete; retain remains without replay.", RuntimeClock.UtcNow);
			throw;
		}
	}

	private static bool HasSimpleRetirementClaims(SpellOwnedLifecycle life) => life.MayRemoveOwnedEntities &&
		life.Entities.Count == 2 && life.Entities.Count(x => x.Kind == SpellOwnedEntityKind.AutonomousCharacter) == 1 &&
		life.Entities.Count(x => x.Kind == SpellOwnedEntityKind.Body) == 1;

	private void RecordRetirementHold(SpellOwnedLifecycle life, string diagnostic, DateTime nowUtc)
	{
		var current = _store.Find(life.Origin.Id)!;
		if (current.State == SpellLifecycleState.Completed || current.Diagnostic == diagnostic) return;
		_store.Hold(current.Origin.Id, current.Version, diagnostic[..Math.Min(diagnostic.Length, 2048)], TransitionTime(current, nowUtc));
	}

	internal void EvacuateBody(IBody body, SpellOwnedLifecycle life, SpatialLocation destination,
		IReadOnlyCollection<MudSharp.Effects.IEffect>? ownedEffects = null)
	{
		_evacuation.Move(body, destination, (context, _, _) =>
		{
			var current = context.MagicSpellLifecycles.AsNoTracking().Include(x => x.Entities).Single(x => x.Id == life.Origin.Id);
			var authority = SpellOwnedLifecycleStore.Read(current);
			if (current.Version != life.Version || !(HasSimpleRetirementClaims(authority) || SpellOwnedProjectionService.HasClaims(authority)) ||
				!authority.Entities.Any(x => x.Kind == SpellOwnedEntityKind.Body && x.Id == body.Id))
				throw new InvalidOperationException("The exact evacuation authority changed; reload before transferring custody.");
		}, ownedEffects);
	}

	internal static bool TryCaptureForeignCustody(IBody body, out IGameItem[] roots, out IGameItem[] graph, out string error,
		IEnumerable<IGameItem>? additionalRoots = null) =>
		BodyInventoryEvacuation.TryCaptureForeignCustody(body, out roots, out graph, out error, additionalRoots);
}
