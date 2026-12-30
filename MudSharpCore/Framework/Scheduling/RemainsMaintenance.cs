#nullable enable

using System.Diagnostics;
using System.Xml;
using Microsoft.EntityFrameworkCore;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.Magic;
using MudSharp.Magic.Lifecycle;
using MudSharp.NPC;

namespace MudSharp.Framework.Scheduling;

internal static class RemainsMaintenance
{
	private const int PageSize = 100;
	private const int MaximumCorpseChecks = 5;

	internal static MaintenanceResult Corpses(IFuturemud world, long cursor, bool apply)
	{
		var page = ServerMaintenanceJobs.Read(db =>
			(from component in db.GameItemComponents.AsNoTracking()
			 join prototype in db.GameItemComponentProtos on
				 new { Id = component.GameItemComponentProtoId, Revision = component.GameItemComponentProtoRevision }
				 equals new { prototype.Id, Revision = prototype.RevisionNumber }
			 where component.GameItemId > cursor && prototype.Type == "Corpse"
			 orderby component.GameItemId
			 select component.GameItemId).Take(PageSize + 1).ToArray());
		var eligible = new List<long>();
		var held = new Counter<string>();
		var inspected = 0;
		var checkedCount = 0;
		var watch = Stopwatch.StartNew();
		var drops = 0;
		var last = cursor;
		foreach (var id in page.Take(PageSize))
		{
			// A single check can exceed this soft budget. Finish it and resume at the next ID.
			if (checkedCount == MaximumCorpseChecks || checkedCount > 0 && watch.ElapsedMilliseconds >= 150) break;
			last = id;
			inspected++;
			var item = world.Items.Get(id);
			if (item?.GetItemType<ICorpse>() is not { } corpse)
			{
				held["unloaded"]++;
				continue;
			}

			if (RuntimeHold(world, corpse) is { } reason)
			{
				held[reason]++;
				continue;
			}

			checkedCount++;
			if (apply)
			{
				ServerMaintenanceJobs.FlushPhysicalClaims(world);
				if (RuntimeHold(world, corpse) is { } changed)
				{
					held[changed]++;
					continue;
				}
			}
			// Recheck each item after the preceding native deletion and its callbacks.
			// Never flush or initialise the world as a side effect of a preview.
			var hasEquipment = corpse.OriginalCharacter.State.HasFlag(CharacterState.Dead) && HasEquipment(corpse.OriginalBody);
			if (hasEquipment)
			{
				if (!ExternalReferencesClear(world, id))
				{
					held["external claim"]++;
					continue;
				}
				try
				{
					drops += TransferEquipment(world, corpse, apply);
				}
				catch (InventoryHold)
				{
					held["unresolved equipment"]++;
					continue;
				}
			}
			// After a committed drop, a callback may have changed the owner, body or item.
			// Leave the empty corpse in place if a fresh check cannot prove deletion is safe.
			if ((!hasEquipment || apply) && (RuntimeHold(world, corpse, allowTransfer: false) is not null ||
			    !ServerMaintenanceJobs.Read(db => MatchesPersistence(db, corpse)) || !ExternalReferencesClear(world, id)))
			{
				held["saved custody or identity"]++;
				continue;
			}
			if (apply)
			{
				item.Delete();
				if (!item.Deleted)
				{
					held["native refusal"]++;
					continue;
				}
			}
			eligible.Add(id);
		}

		var next = inspected < page.Length ? last : 0;
		var summary = $"Checked {inspected} remains. {(apply ? "Removed" : "Eligible")} {eligible.Count}" +
			(eligible.Count > 0 ? $" ({string.Join(", ", eligible.Select(x => $"#{x}"))})" : "") + ". " +
			(drops == 0 ? "" : $"{(apply ? "Dropped" : "Would drop")} {drops} equipment {(drops == 1 ? "stack" : "stacks")}. ") +
			string.Join(", ", held.Select(x => $"{x.Value} {x.Key}")) +
			(held.Any() ? ". " : "") + (next == 0 ? "End of scan." : $"Continue after #{next}.");
		return new MaintenanceResult(summary, next);
	}

	private static bool ExternalReferencesClear(IFuturemud world, long id)
	{
		var targets = new PhysicalReferenceTargets([new PhysicalEntityReference(PhysicalEntityKind.GameItem, id, "Corpse")]);
		return PhysicalReferenceGuard.RuntimeReferencesAreClear(world, targets) &&
		       ServerMaintenanceJobs.Read(db => PhysicalReferenceGuard.PersistedReferencesAreClear(db, targets,
			       [], [], [], id, out _));
	}

	private static bool HasEquipment(IBody body) =>
		body.AllItems.Any() || body.ExternalItems.Any() || body.DirectItems.Any() || body.Implants.Any() ||
		body.Prosthetics.Any() || body.Wounds.Any(x => x.Lodged is not null);

	internal static int TransferEquipment(IFuturemud world, ICorpse corpse, bool apply)
	{
		var body = corpse.OriginalBody;
		var equipment = new RemainsEquipment(body);
		var destination = RouteSpatialService.Instance.GetEffectiveLocation(corpse.Parent);
		var count = 0;
		var owner = corpse.OriginalCharacter;
		bool Unchanged(FuturemudDatabaseContext context) =>
			ReferenceEquals(owner, corpse.OriginalCharacter) && ReferenceEquals(owner.Body, body) &&
			ReferenceEquals(body.Actor, owner) && owner.State.HasFlag(CharacterState.Dead) &&
			RuntimeHold(world, corpse) is null && destination == RouteSpatialService.Instance.GetEffectiveLocation(corpse.Parent) &&
			MatchesPersistence(context, corpse, allowEquipment: true);

		new BodyInventoryEvacuation().Move(body, destination, (db, roots, graph) =>
		{
			if (!Unchanged(db))
				throw new InventoryHold("The corpse, owner or destination changed.");
			equipment.Validate(db, roots, graph);
			count = roots.Length;
		}, equipment: equipment, preview: !apply, authorityUnchanged: Unchanged);
		return count;
	}

	internal static string? RuntimeHold(IFuturemud world, ICorpse corpse, bool allowTransfer = true)
	{
		if (!corpse.RepresentsFinalCharacterDeath || corpse.OriginalBodyId <= 0 ||
		    corpse is CorpseGameItemComponent { ReferencesResolved: false } ||
		    corpse.GetOriginalCharacterWithMatchingBody() is not { } owner ||
		    !ReferenceEquals(corpse.OriginalBody, owner.Body) || corpse.OriginalBodyId != owner.Body.Id ||
		    corpse is CorpseGameItemComponent native && native.OriginalCharacterId != owner.Id ||
		    !ReferenceEquals(world.Actors.Get(owner.Id) ?? world.CachedActors.Get(owner.Id), owner))
			return "unresolved or other body";

		var dead = owner.State.HasFlag(CharacterState.Dead);
		if (!(owner is INPC { IsPlayerCharacter: false, Status: CharacterStatus.Deceased } &&
		      dead && corpse.Decay == DecayState.Skeletal && ReferenceEquals(owner.Corpse, corpse)) &&
		    !(owner.Status == CharacterStatus.Active && !dead && owner.State != CharacterState.Irrelevant))
			return "protected owner or decay stage";

		var item = corpse.Parent;
		if (item.Deleted || item.Destroyed || item is GameItem { HasMaintenanceHold: true } ||
		    !ReferenceEquals(item.GetItemType<ICorpse>(), corpse) ||
		    !ReferenceEquals(world.Items.Get(item.Id), item) || item.HasOwner || item.SpellCreationOrigin is not null ||
		    item.ContainedIn is not null || item.InInventoryOf is not null || ComponentItemTransfer.HasDirectBodyCustody(item) ||
		    item.GetItemType<IBeltable>()?.ConnectedTo is not null || item.PositionTarget is not null ||
		    item.TargetedBy.Any() || ComponentItemTransfer.DirectLocationOf(item) is not { } room ||
		    !room.LayerGameItems(item.RoomLayer).Any(x => ReferenceEquals(x, item)))
			return "custody or position";

		// The corpse component's own warning reflects the character's inventory. Check it
		// independently from any additional component that would lose its own contents.
		var warned = corpse is CorpseGameItemComponent
			? item.Components.Any(x => !ReferenceEquals(x, corpse) && x.WarnBeforePurge)
			: item.WarnBeforePurge;
		if (item.Effects.Any() || item.AffectedBy<ICorpsePreservationEffect>() || warned ||
		    item.ShallowItems.Any(x => !ReferenceEquals(x, item)) ||
		    dead && HasEquipment(owner.Body) && (!allowTransfer || owner.Body is not MudSharp.Body.Implementations.Body))
			return "effects or contents";

		return null;
	}

	internal static bool MatchesPersistence(FuturemudDatabaseContext db, ICorpse corpse, bool allowEquipment = false)
	{
		var itemId = corpse.Parent.Id;
		var roomId = ComponentItemTransfer.DirectLocationOf(corpse.Parent)!.Id;
		var ownerId = corpse.OriginalCharacter.Id;
		var bodyId = corpse.OriginalBodyId;
		var dead = corpse.OriginalCharacter.State.HasFlag(CharacterState.Dead);
		var layer = (int)corpse.Parent.RoomLayer;
		var route = (decimal?)RouteSpatialService.Instance.GetEffectiveLocation(corpse.Parent).RoutePositionMetres;
		var savedItem = ItemCustodyReport.WithoutKnownClaims(db)
			.Where(x => x.Id == itemId && x.RoomLayer == layer && x.RoutePosition == route &&
				x.RoomsGameItems.Any(y => y.RoomId == roomId) && !x.RoomsGameItems.Any(y => y.RoomId != roomId))
			.Select(x => new { x.EffectData }).SingleOrDefault();
		if (savedItem is null || !NpcArchiveReferencePolicy.IsEmptyEffects(savedItem.EffectData)) return false;

		if (!db.Characters.Any(x => x.Id == ownerId && x.BodyId == bodyId && !x.IsArchived &&
		        (dead ? x.Status == (int)CharacterStatus.Deceased && (x.State & (int)CharacterState.Dead) != 0 &&
		                x.DeathTime != null && x.AccountId == null && !x.IsAdminAvatar && x.NpcsCharacter.Any()
		              : x.Status == (int)CharacterStatus.Active && (x.State & (int)CharacterState.Dead) == 0 &&
		                x.State != 0 && x.DeathTime == null) && (!dead || allowEquipment ||
		        !db.BodiesGameItems.Any(y => y.BodyId == bodyId) && !db.BodiesImplants.Any(y => y.BodyId == bodyId) &&
		        !db.BodiesProsthetics.Any(y => y.BodyId == bodyId) &&
		        !db.Wounds.Any(y => y.BodyId == bodyId && y.LodgedItemId != null))))
			return false;

		// A saved craft or auction claim can outlive a stale room link. Missing or
		// malformed process evidence is tolerable for a report, never for deletion.
		var claims = ProcessItemClaims.Exclude(db, [itemId]);
		if (claims.Incomplete || claims.Protected > 0) return false;

		var componentId = corpse.Id;
		var prototype = corpse.Prototype;
		var saved = db.GameItemComponents.Where(x => x.GameItemId == itemId && x.Id == componentId &&
				x.GameItemComponentProtoId == prototype.Id && x.GameItemComponentProtoRevision == prototype.RevisionNumber)
			.Select(x => x.Definition).SingleOrDefault();
		if (string.IsNullOrWhiteSpace(saved)) return false;
		try
		{
			var definition = XElement.Parse(saved);
			return (long?)definition.Element("OriginalCharacter") == ownerId &&
			       (long?)definition.Element("OriginalBody") == bodyId &&
			       (int?)definition.Element("RemainsContext") == (int)BodyRemainsContext.FinalCharacterDeath &&
			       (!dead || (int?)definition.Element("DecayState") == (int)DecayState.Skeletal);
		}
		catch (Exception ex) when (ex is XmlException or FormatException or OverflowException)
		{
			return false;
		}
	}

	internal static MaintenanceResult DeadNpcs(IFuturemud world, long cursor, bool apply)
	{
		var page = ServerMaintenanceJobs.Read(db =>
			(from actor in db.Characters.AsNoTracking()
			 join npc in db.Npcs on actor.Id equals npc.CharacterId
			 where actor.Id > cursor && !actor.IsArchived && (actor.State & (int)CharacterState.Dead) != 0
			 orderby actor.Id
			 select new { CharacterId = actor.Id, actor.BodyId })
			.Take(PageSize + 1).ToArray());
		var ids = page.Take(PageSize).Select(x => x.CharacterId).ToArray();
		var claims = ServerMaintenanceJobs.Read(db => db.MagicSpellLifecycles.AsNoTracking().Include(x => x.Entities)
			.Where(x => x.Entities.Any(y => y.Kind == (int)SpellOwnedEntityKind.AutonomousCharacter &&
				ids.Contains(y.EntityId))).ToArray())
			.Select(SpellOwnedLifecycleStore.Read)
			.SelectMany(life => life.Entities.Where(x => x.Kind == SpellOwnedEntityKind.AutonomousCharacter)
				.Select(x => (x.Id, Life: life))).ToLookup(x => x.Id, x => x.Life);
		var inspected = 0;
		var unproven = 0;
		var held = 0;
		var last = cursor;
		string result = "No qualified candidates.";
		HashSet<long>? remains = null;
		foreach (var candidate in page.Take(PageSize))
		{
			last = candidate.CharacterId;
			inspected++;
			var lifecycles = claims[last].ToArray();
			if (!IsArchiveCandidate(last, candidate.BodyId, lifecycles, out _))
			{
				unproven++;
				continue;
			}

			remains ??= LoadedRemainsOwners(world);
			if (remains.Contains(last))
			{
				held++;
				continue;
			}

			// One potentially expensive serializable archive at most. This is never authority
			// to kill a live summon or to archive an ordinary dead NPC.
			if (apply) ServerMaintenanceJobs.FlushPhysicalClaims(world);
			result = !apply ? $"NPC #{last} requires the native archive checks." :
				TryArchiveMaintenanceNpc(world, last, candidate.BodyId, lifecycles, RuntimeClock.UtcNow, out var reason)
					? $"Archived NPC #{last}." : $"Held NPC #{last}. {reason}";
			break;
		}

		var next = inspected < page.Length ? last : 0;
		return new MaintenanceResult($"Checked {inspected} dead {(inspected == 1 ? "NPC" : "NPCs")}. Kept {unproven} without eligible ownership, " +
			$"{held} with remains. {result} " + (next == 0 ? "End of scan." : $"Continue after #{next}."), next);
	}

	internal static HashSet<long> LoadedRemainsOwners(IFuturemud world)
	{
		var owners = new HashSet<long>();
		foreach (var item in world.Items)
		{
			if (item.Deleted) continue;
			if (item.GetItemType<ICorpse>() is CorpseGameItemComponent corpse) owners.Add(corpse.OriginalCharacterId);
			if (item.GetItemType<ISeveredBodypart>() is { } part) owners.Add(part.OriginalCharacterId);
		}
		return owners;
	}

	private static bool IsArchiveCandidate(long characterId, long? bodyId,
		IReadOnlyList<SpellOwnedLifecycle> lifecycles, out string diagnostic)
	{
		if (lifecycles.Count != 1)
		{
			diagnostic = "No unique creation-proven spell lifecycle; retain the canonical identity, body and history.";
			return false;
		}
		var lifecycle = lifecycles[0];
		if (bodyId is not > 0 || !lifecycle.MayRemoveOwnedEntities ||
		    lifecycle.State is not (SpellLifecycleState.Retiring or SpellLifecycleState.RemainsPending) ||
		    lifecycle.DeathObservedUtc is null ||
		    lifecycle.Entities.Count(x => x.Kind == SpellOwnedEntityKind.AutonomousCharacter) != 1 ||
		    !lifecycle.Entities.Any(x => x.Kind == SpellOwnedEntityKind.AutonomousCharacter && x.Id == characterId) ||
		    lifecycle.Entities.Count(x => x.Kind == SpellOwnedEntityKind.Body) != 1 ||
		    !lifecycle.Entities.Any(x => x.Kind == SpellOwnedEntityKind.Body && x.Id == bodyId) ||
		    lifecycle.Entities.Any(x => x.Kind is SpellOwnedEntityKind.CharacterInstance or SpellOwnedEntityKind.Room or SpellOwnedEntityKind.Exit))
		{
			diagnostic = "The lifecycle does not prove eligible retiring NPC ownership and correlated death; retain the physical graph.";
			return false;
		}
		diagnostic = "";
		return true;
	}

	internal static bool TryArchiveMaintenanceNpc(IFuturemud gameworld, long characterId, long? bodyId,
		IReadOnlyList<SpellOwnedLifecycle> lifecycles, DateTime nowUtc, out string diagnostic)
	{
		if (!IsArchiveCandidate(characterId, bodyId, lifecycles, out diagnostic)) return false;
		var lifecycle = lifecycles[0];
		if (gameworld.CharacterArchives is not { } archives)
		{
			diagnostic = "The archive service is unavailable; retain the physical graph.";
			return false;
		}
		var npc = gameworld.TryGetCharacter(characterId, true);
		if (npc is not INPC || npc.Id != characterId || npc.Body?.Id != bodyId)
		{
			diagnostic = "The exact owned native NPC and body could not be resolved; retain the physical graph.";
			return false;
		}
		return archives.TryArchiveNpc(lifecycle.Origin.Id, lifecycle.Version, npc, nowUtc, out diagnostic);
	}
}
