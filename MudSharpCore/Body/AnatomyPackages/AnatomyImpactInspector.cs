#nullable enable
using Microsoft.EntityFrameworkCore;
using MudSharp.Body.PartProtos;
using MudSharp.Database;
using MudSharp.Models;
using System.Xml.Linq;
using DatabaseBody = MudSharp.Models.Body;

namespace MudSharp.Body.AnatomyPackages;

/// <summary>Inspects durable anatomy references. Calls that apply a disposition must run inside the caller's transaction.</summary>
public static class AnatomyImpactInspector
{
	private sealed record Displacement(long BodyId, long CharacterId, long RoomId, int RoomLayer, long ItemId, string? OwnerType, long? OwnerId);

	public static AnatomyImpactReport Inspect(FuturemudDatabaseContext db, IReadOnlyList<AnatomyEdit> edits, string policy, bool apply, int page = 1)
	{
		ArgumentNullException.ThrowIfNull(db);
		ArgumentNullException.ThrowIfNull(edits);
		policy = (policy ?? string.Empty).Trim().ToLowerInvariant();
		var findings = new List<AnatomyImpactFinding>();
		page = Math.Max(1, page);
		const int findingPageSize = 10;
		var findingCount = 0;
		var hasBlockers = false;
		void AddFinding(AnatomyImpactFinding finding)
		{
			if (finding.Code == "blocked") hasBlockers = true;
			var index = findingCount++;
			if (index >= (page - 1) * findingPageSize && index < page * findingPageSize) findings.Add(finding);
		}
		if (policy is not ("block" or "drop" or "inventory" or "delete"))
		{
			AddFinding(new("blocked", $"Unknown anatomy disposition policy '{policy}'. Use block, drop, inventory or delete."));
			return new(findings, 0, 0, page);
		}

		var excluded = edits.Where(IsPartRemoval).Select(x => x.PartId).Where(x => x > 0).Distinct().ToHashSet();
		var changedParts = edits.Where(IsImpactfulPartEdit).SelectMany(ImpactedPartIds).Where(x => x > 0).Distinct().ToHashSet();
		var removedPositions = edits.Where(IsPositionRemoval).Select(x => ParseFieldId(x.Field, "position:")).Where(x => x > 0).ToHashSet();
		var changedSpeeds = edits.Where(x => x.Field.StartsWith("speed:", StringComparison.OrdinalIgnoreCase))
			.Select(x => ParseFieldId(x.Field, "speed:")).Where(x => x > 0).ToHashSet();
		var changedWearSize = edits.Any(x => x.Field.Equals("wearsize", StringComparison.OrdinalIgnoreCase));
		var changedMovementThreshold = edits.Any(x => x.Field.Equals("minimum-legs-to-stand", StringComparison.OrdinalIgnoreCase) ||
			x.Field.Equals("minimum-wings-to-fly", StringComparison.OrdinalIgnoreCase));
		if (excluded.Count == 0 && changedParts.Count == 0 && removedPositions.Count == 0 && changedSpeeds.Count == 0 && !changedWearSize && !changedMovementThreshold)
		{
			return new(findings, 0, 0, page);
		}

		var originalEdges = db.BodypartProtoBodypartProtoUpstream.AsNoTracking().Select(x => new { x.Child, x.Parent })
			.AsEnumerable().Select(x => (x.Child, x.Parent)).ToList();
		var candidateEdges = new List<(long Child, long Parent)>(originalEdges);
		foreach (var edit in edits.Where(IsTopologyChange))
		{
			candidateEdges.RemoveAll(x => x.Child == edit.PartId);
			if (long.TryParse(edit.After, out var parentId) && parentId != 0)
				candidateEdges.Add((edit.PartId, parentId));
		}
		var impactPartsByEdit = edits.Select(edit => (Edit: edit, Parts: edit.PartId > 0 && (IsImpactfulPartEdit(edit) || IsPartRemoval(edit))
			? Descendants(candidateEdges, ImpactedPartIds(edit).Where(x => x > 0).ToHashSet())
			: new HashSet<long>())).ToList();
		var allAffectedParts = impactPartsByEdit.SelectMany(x => x.Parts).ToHashSet();
		var prototypes = db.BodyProtos.AsNoTracking().Select(x => new { x.Id, x.CountsAsId })
			.AsEnumerable().Select(x => (x.Id, x.CountsAsId)).ToList();
		var affectedPrototypeIds = DescendantPrototypes(prototypes, edits.Select(x => x.PrototypeId).ToHashSet());
		var raceDefinitions = db.Races.AsNoTracking().Select(x => new { x.Id, x.ParentRaceId }).ToList();
		var affectedRaceRoots = db.RacesAdditionalBodyparts.AsNoTracking().Where(x => allAffectedParts.Contains(x.BodypartId))
			.Select(x => x.RaceId).Distinct().ToHashSet();
		var affectedRaceIds = DescendantPrototypes(raceDefinitions.Select(x => (x.Id, x.ParentRaceId)).ToList(), affectedRaceRoots);
		var countsAsByPrototype = prototypes.ToDictionary(x => x.Id, x => x.CountsAsId);
		var raceParents = raceDefinitions.ToDictionary(x => x.Id, x => x.ParentRaceId);
		var internalHosts = new AnatomyInternalHostProjection(db, edits);
		var publishedParts = db.BodypartProtos.AsNoTracking().ToDictionary(x => x.Id);
		var partRowsById = new Dictionary<long, BodypartProto>(publishedParts);
		foreach (var edit in edits.Where(e => e.Field == "create-part"))
		{
			var spec = System.Text.Json.JsonSerializer.Deserialize<AnatomyNewDefinitions.NewPart>(edit.After)!;
			var template = publishedParts[spec.Template];
			var part = new BodypartProto { Id = edit.PartId, BodyId = edit.PrototypeId, Name = spec.Name, BodypartType = template.BodypartType,
				BodypartShapeId = template.BodypartShapeId, IsOrgan = template.IsOrgan,
				IsCore = template.IsCore && template.IsOrgan == 0 && !((BodypartTypeEnum)template.BodypartType).IsBone() };
			partRowsById.Add(part.Id, part);
			if (spec.Parent != 0 && template.IsOrgan == 0 && !((BodypartTypeEnum)template.BodypartType).IsBone())
				candidateEdges.Add((part.Id, spec.Parent));
		}
		var prototypeRoleRows = db.BodyProtosAdditionalBodyparts.AsNoTracking().ToList();
		var prototypeRolesByPart = prototypeRoleRows.GroupBy(x => x.BodypartId).ToDictionary(x => x.Key, x => x.ToList());
		var prototypeRemovalsByProto = prototypeRoleRows.Where(x => x.Usage == "remove").ToLookup(x => x.BodyProtoId, x => x.BodypartId);
		var raceRowsByRace = db.RacesAdditionalBodyparts.AsNoTracking().ToList().ToLookup(x => x.RaceId);
		var pendingDisplacements = new List<Displacement>();
		// A merit can grant a part to a body outside its prototype or race family.
		var meritIds = db.Merits.AsNoTracking().Where(x => x.Type == "Additional Bodyparts").Select(x => x.Id).ToArray();
		var assignedMerits = db.PerceiverMerits.AsNoTracking().Where(x => meritIds.Contains(x.MeritId));
		var meritCharacters = assignedMerits.Where(x => x.CharacterId.HasValue).Select(x => x.CharacterId!.Value);
		var meritBodies = assignedMerits.Where(x => x.BodyId.HasValue).Select(x => x.BodyId!.Value)
			.Concat(db.Characters.Where(x => x.BodyId.HasValue && meritCharacters.Contains(x.Id)).Select(x => x.BodyId!.Value))
			.Concat(db.CharacterBodies.Where(x => meritCharacters.Contains(x.CharacterId)).Select(x => x.BodyId))
			.Concat(db.CharacterInstances.Where(x => meritCharacters.Contains(x.CharacterId)).Select(x => x.BodyId));
		var candidates = db.Bodies.AsNoTracking().Where(x => affectedPrototypeIds.Contains(x.BodyPrototypeId) || affectedRaceIds.Contains(x.RaceId));
		if (meritIds.Length > 0 && changedParts.Count > 0)
			candidates = db.Bodies.AsNoTracking().Where(x => affectedPrototypeIds.Contains(x.BodyPrototypeId) ||
				affectedRaceIds.Contains(x.RaceId) || meritBodies.Contains(x.Id));

		var projectionCache = new Dictionary<(long Prototype, long Race, short Gender), (HashSet<long> Before, HashSet<long> After)>();
		int affectedBodyCount = 0;
		long lastBodyId = 0;
		while (true)
		{
			var candidateBodies = candidates.Where(x => x.Id > lastBodyId)
				.OrderBy(x => x.Id).Take(128).ToList();
			if (candidateBodies.Count == 0) break;
			lastBodyId = candidateBodies[^1].Id;
			InspectBatch(candidateBodies);
		}

		void InspectBatch(List<DatabaseBody> candidateBodies)
		{
			var blockedBodies = new HashSet<long>();
			void BlockBody(AnatomyImpactFinding finding)
			{
				blockedBodies.Add(finding.BodyId!.Value);
				AddFinding(finding);
			}
			var candidateBodyIds = candidateBodies.Select(x => x.Id).ToArray();
			var bodyLineages = candidateBodies.ToDictionary(body => body.Id, body => PrototypeLineage(body.BodyPrototypeId, countsAsByPrototype));
			var raceLineagesByBody = candidateBodies.ToDictionary(body => body.Id, body => PrototypeLineage(body.RaceId, raceParents));
			var severedByCandidateBody = db.BodiesSeveredParts.AsNoTracking().Where(x => candidateBodyIds.Contains(x.BodiesId))
				.ToList().ToLookup(x => x.BodiesId);
			var currentPartsByBody = new Dictionary<long, HashSet<long>>();
			var availablePartsByBody = new Dictionary<long, HashSet<long>>();
			foreach (var body in candidateBodies)
			{
				var key = (body.BodyPrototypeId, body.RaceId, body.Gender);
				if (!projectionCache.TryGetValue(key, out var projection))
				{
					var raceGrants = raceLineagesByBody[body.Id].SelectMany(id => raceRowsByRace[id]).ToList();
					var before = BuildAvailableParts(body, bodyLineages[body.Id], publishedParts, prototypeRolesByPart,
						prototypeRemovalsByProto, raceGrants, originalEdges, Array.Empty<AnatomyEdit>());
					var after = BuildAvailableParts(body, bodyLineages[body.Id], partRowsById, prototypeRolesByPart,
						prototypeRemovalsByProto, raceGrants, candidateEdges, edits);
					projectionCache[key] = projection = (before, after);
				}
				currentPartsByBody[body.Id] = new HashSet<long>(projection.Before);
				availablePartsByBody[body.Id] = new HashSet<long>(projection.After);
			}
			foreach (var body in candidateBodies)
			{
				var savedSeveredRoots = severedByCandidateBody[body.Id].Select(x => x.BodypartProtoId).ToHashSet();
				if (savedSeveredRoots.Count == 0) continue;
				foreach (var root in savedSeveredRoots.Where(id => currentPartsByBody[body.Id].Contains(id) && !availablePartsByBody[body.Id].Contains(id)))
					BlockBody(new("blocked", $"Body #{body.Id} has a saved amputation of part #{root}, which the package removes.", body.Id, PartId: root));
				if (db.BodiesProsthetics.Any(x => x.BodyId == body.Id) &&
				    impactPartsByEdit.Any(x => x.Parts.Overlaps(currentPartsByBody[body.Id])))
					BlockBody(new("blocked", $"Body #{body.Id} has prosthetic compensation for saved amputations. Its effective anatomy needs individual review.", body.Id));
				currentPartsByBody[body.Id].ExceptWith(Descendants(originalEdges, savedSeveredRoots));
				availablePartsByBody[body.Id].ExceptWith(Descendants(candidateEdges, savedSeveredRoots));
			}
			foreach (var body in candidateBodies)
				internalHosts.Prune(currentPartsByBody[body.Id], availablePartsByBody[body.Id]);
			var relevantEditsByBody = candidateBodies.ToDictionary(body => body.Id, body => impactPartsByEdit.Where(impact =>
				impact.Edit.PartId > 0
					? impact.Parts.Overlaps(currentPartsByBody[body.Id]) || impact.Parts.Overlaps(availablePartsByBody[body.Id])
					: bodyLineages[body.Id].Contains(impact.Edit.PrototypeId) && GlobalEditAffectsBody(impact.Edit, body)).ToList());
			var characterOwnersByBody = candidateBodies.ToDictionary(x => x.Id, _ => new HashSet<long>());
			foreach (var owner in db.Characters.AsNoTracking().Where(x => x.BodyId != null && candidateBodyIds.Contains(x.BodyId.Value)).Select(x => new { BodyId = x.BodyId!.Value, x.Id }))
				characterOwnersByBody[owner.BodyId].Add(owner.Id);
			foreach (var owner in db.CharacterBodies.AsNoTracking().Where(x => candidateBodyIds.Contains(x.BodyId)).Select(x => new { x.BodyId, x.CharacterId }))
				characterOwnersByBody[owner.BodyId].Add(owner.CharacterId);
			foreach (var owner in db.CharacterInstances.AsNoTracking().Where(x => candidateBodyIds.Contains(x.BodyId)).Select(x => new { x.BodyId, x.CharacterId }))
				characterOwnersByBody[owner.BodyId].Add(owner.CharacterId);
			var relevantOwnerIds = characterOwnersByBody.Values.SelectMany(x => x).Distinct().ToArray();
			var meritRows = assignedMerits
				.Where(x => x.BodyId != null && candidateBodyIds.Contains(x.BodyId.Value) ||
				            x.CharacterId != null && relevantOwnerIds.Contains(x.CharacterId.Value))
				.Include(x => x.Merit).ToList();
			var bodyMerits = meritRows.Where(x => x.BodyId != null).ToLookup(x => x.BodyId!.Value);
			var characterMerits = meritRows.Where(x => x.CharacterId != null).ToLookup(x => x.CharacterId!.Value);

			foreach (var body in candidateBodies)
			{
				var active = bodyMerits[body.Id].Concat(characterOwnersByBody[body.Id].SelectMany(id => characterMerits[id]));
				if (HasApplicableAnatomyMerit(active, body, allAffectedParts, raceLineagesByBody[body.Id]))
					BlockBody(new("blocked", $"Body #{body.Id} or its owner has a conditional merit referencing changed anatomy.", body.Id));
			}
			var relevantBodies = candidateBodies.Where(body => relevantEditsByBody[body.Id].Count > 0).ToList();
			affectedBodyCount += relevantBodies.Select(body => body.Id).Union(blockedBodies).Count();
			if (relevantBodies.Count == 0) return;
			var relevantBodyIds = relevantBodies.Select(x => x.Id).ToArray();
			var woundsByBody = db.Wounds.AsNoTracking().Where(x => x.BodyId != null && relevantBodyIds.Contains(x.BodyId.Value)).ToList().ToLookup(x => x.BodyId!.Value);
			var severedByBody = severedByCandidateBody;
			var implantsByBody = db.BodiesImplants.AsNoTracking().Where(x => relevantBodyIds.Contains(x.BodyId)).ToList().ToLookup(x => x.BodyId);
			var prostheticsByBody = db.BodiesProsthetics.AsNoTracking().Where(x => relevantBodyIds.Contains(x.BodyId)).ToList().ToLookup(x => x.BodyId);
			var itemLinksByBody = db.BodiesGameItems.AsNoTracking().Where(x => relevantBodyIds.Contains(x.BodyId)).Include(x => x.GameItem).ToList().ToLookup(x => x.BodyId);
			var wearProfileIds = itemLinksByBody.SelectMany(x => x).Where(x => x.WearProfile != null).Select(x => x.WearProfile!.Value).Distinct().ToArray();
			var wearProfilesById = db.WearProfiles.AsNoTracking().Where(x => wearProfileIds.Contains(x.Id)).ToDictionary(x => x.Id);
			var infectionsByBody = db.Infections.AsNoTracking().Where(x => relevantBodyIds.Contains(x.OwnerId)).ToList().ToLookup(x => x.OwnerId);

			foreach (var body in relevantBodies)
			{
				var availableParts = availablePartsByBody[body.Id];
				var bodyEdits = relevantEditsByBody[body.Id].Select(x => x.Edit).ToList();
				var bodyExcludedRoots = bodyEdits.Where(IsPartRemoval).Select(x => x.PartId).ToHashSet();
				var bodyRemovedParts = Descendants(candidateEdges, bodyExcludedRoots);
				var roleChangedRoots = bodyEdits.Where(x => x.Field.Equals("role", StringComparison.OrdinalIgnoreCase)).Select(x => x.PartId).ToHashSet();
				var roleRemovedParts = currentPartsByBody[body.Id].Except(availableParts)
					.Where(Descendants(candidateEdges, roleChangedRoots).Contains).ToHashSet();
				bodyRemovedParts.UnionWith(roleRemovedParts);
				var bodyChangesWearSize = bodyEdits.Any(x => x.Field.Equals("wearsize", StringComparison.OrdinalIgnoreCase));
				foreach (var edit in bodyEdits.Where(IsPositionRemoval).Where(x => ParseFieldId(x.Field, "position:") == body.Position))
					AddFinding(new("blocked", $"Body #{body.Id} currently uses position #{body.Position}, which this package removes.", body.Id));
				foreach (var edit in bodyEdits.Where(x => x.Field.StartsWith("speed:", StringComparison.OrdinalIgnoreCase))
					         .Where(x => body.CurrentSpeed == ParseFieldId(x.Field, "speed:")))
					AddFinding(new("impact", $"Body #{body.Id} currently uses speed #{body.CurrentSpeed}; its movement behavior will change with this package.", body.Id));
				if (bodyEdits.Any(x => x.Field.Equals("minimum-legs-to-stand", StringComparison.OrdinalIgnoreCase) || x.Field.Equals("minimum-wings-to-fly", StringComparison.OrdinalIgnoreCase)))
					AddFinding(new("impact", $"Body #{body.Id} uses movement thresholds changed by this package.", body.Id));

				var severedRootsForBody = severedByBody[body.Id].Select(x => x.BodypartProtoId).ToHashSet();
				var removedPartIdsForBody = currentPartsByBody[body.Id].Except(availableParts).ToHashSet();
				var limbMembershipChanged = bodyEdits.Any(x => x.Field.StartsWith("limb-membership:", StringComparison.OrdinalIgnoreCase) ||
					x.Field.Contains("spinal", StringComparison.OrdinalIgnoreCase));
				if (limbMembershipChanged && severedRootsForBody.Count > 0)
					AddFinding(new("blocked", $"Body #{body.Id} has a saved amputation and a limb or spinal membership edit; limb severing effects cannot be reconciled offline.", body.Id));
				var internalLocationEdits = bodyEdits.Where(x => x.Field.StartsWith("internal-location:", StringComparison.OrdinalIgnoreCase)).ToList();
				if (internalLocationEdits.Count > 0 && (severedRootsForBody.Count > 0 ||
					woundsByBody[body.Id].Any(x => x.BodypartProtoId != null && internalLocationEdits.Any(edit => ParseFieldId(edit.Field, "internal-location:") == x.BodypartProtoId))))
					AddFinding(new("blocked", $"Body #{body.Id} has an amputation or wound affected by an internal-location edit; organ accessibility cannot be proven.", body.Id));
				var wounds = woundsByBody[body.Id].Where(x => x.BodypartProtoId != null && removedPartIdsForBody.Contains(x.BodypartProtoId.Value)).ToList();
				foreach (var wound in wounds)
				{
					AddFinding(new("blocked", $"Body #{body.Id} has wound #{wound.Id} on changed part #{wound.BodypartProtoId}; wounds cannot be migrated by anatomy apply.", body.Id, PartId: wound.BodypartProtoId));
				}

				var severed = severedByBody[body.Id].Where(x => removedPartIdsForBody.Contains(x.BodypartProtoId)).ToList();
				foreach (var row in severed)
				{
					AddFinding(new("blocked", $"Body #{body.Id} has severed part #{row.BodypartProtoId}; severed-part state cannot be migrated by anatomy apply.", body.Id, PartId: row.BodypartProtoId));
				}
				foreach (var infection in infectionsByBody[body.Id].Where(x => x.BodypartId != null && removedPartIdsForBody.Contains(x.BodypartId.Value)))
					AddFinding(new("blocked", $"Body #{body.Id} has infection #{infection.Id} on removed or severed-access part #{infection.BodypartId}.", body.Id, PartId: infection.BodypartId));
				if (removedPartIdsForBody.Count > 0 && HasAffectedDisfigurements(body.Tattoos, body.Scars, body.EffectData, removedPartIdsForBody))
					AddFinding(new("blocked", $"Body #{body.Id} has tattoos, scars or effects bound to removed anatomy.", body.Id));

				var implants = implantsByBody[body.Id].ToList();
				var prosthetics = prostheticsByBody[body.Id].ToList();
				if (removedPartIdsForBody.Count > 0 && (implants.Count > 0 || prosthetics.Count > 0))
				{
					AddFinding(new("blocked", $"Body #{body.Id} has {implants.Count} implant(s) and {prosthetics.Count} prosthetic(s); their part attachment is not represented in the saved rows and cannot be proven compatible.", body.Id));
				}

				var itemLinks = itemLinksByBody[body.Id].ToList();
				if (itemLinks.Count == 0) continue;
				var affectedItemLinks = new List<BodiesGameItems>();
				var layeredInventory = itemLinks.Count(x => x.WearProfile.HasValue) > 1;
				foreach (var link in itemLinks)
				{
					var lostGrabbingPart = removedPartIdsForBody.Any(partId => partRowsById.TryGetValue(partId, out var part) && IsGrabbingPart(part.BodypartType));
					var lostSavedItemCapability = bodyEdits.Any(edit => edit.Field.Equals("part-type", StringComparison.OrdinalIgnoreCase) &&
						currentPartsByBody[body.Id].Contains(edit.PartId) && IsCapabilityLoss(edit, link.Wielded == 1));
					var limbAffectsGrabbing = bodyEdits.Any(edit => edit.Field.StartsWith("limb-membership:", StringComparison.OrdinalIgnoreCase) &&
						bodyRemovedParts.Contains(edit.PartId) && partRowsById.TryGetValue(edit.PartId, out var limbPart) && IsGrabbingPart(limbPart.BodypartType));
					if (link.WearProfile is null && link.Wielded != 1)
					{
						if (lostGrabbingPart || limbAffectsGrabbing || lostSavedItemCapability)
						{
							if (policy == "inventory") affectedItemLinks.Add(link);
							else AddFinding(new("blocked", $"Body #{body.Id} holds item #{link.GameItemId}, but the saved row does not identify its hand; choose inventory to retry it safely.", body.Id, ItemId: link.GameItemId));
						}
						continue;
					}
					if (bodyChangesWearSize && link.WearProfile.HasValue)
					{
						if (policy == "inventory") affectedItemLinks.Add(link);
						else AddFinding(new("blocked", $"Body #{body.Id} wears item #{link.GameItemId}. Choose inventory to retry garments affected by the size rule, or remove this garment before review.", body.Id, ItemId: link.GameItemId));
						continue;
					}
					if (link.WearProfile is null && link.Wielded == 1 && (lostGrabbingPart || limbAffectsGrabbing || lostSavedItemCapability))
					{
						if (policy == "inventory") affectedItemLinks.Add(link);
						else AddFinding(new("blocked", $"Body #{body.Id} wields item #{link.GameItemId}; choose inventory to retry it safely because the saved row does not identify its hand.", body.Id, ItemId: link.GameItemId));
						continue;
					}
					if (link.WearProfile is not { } profileId) continue;
					if (!wearProfilesById.TryGetValue(profileId, out var profile))
					{
						AddFinding(new("blocked", $"Item #{link.GameItemId} references missing wear profile #{profileId}; fit cannot be assessed.", body.Id, ItemId: link.GameItemId));
						continue;
					}

					if (!TryIdentifyDisplacedWornItem(layeredInventory, profile, bodyEdits, currentPartsByBody[body.Id], availableParts,
						removedPartIdsForBody, partRowsById, out var displaced, out var reason))
					{
						if (reason is not null) AddFinding(new("blocked", $"Item #{link.GameItemId} on body #{body.Id}: {reason}", body.Id, ItemId: link.GameItemId));
						continue;
					}
					if (displaced) affectedItemLinks.Add(link);
				}

				if (affectedItemLinks.Count == 0) continue;
				if (bodyMerits[body.Id].Any() || characterOwnersByBody[body.Id].Any(id => characterMerits[id].Any()))
				{
					AddFinding(new("blocked", $"Body #{body.Id} has a conditional anatomy merit. Its effective equipment slots must be resolved before displacing an item.", body.Id));
					continue;
				}
				var protectedDeletionItems = policy == "delete"
					? AnatomyItemDeletion.ProtectedItems(db, affectedItemLinks.Select(x => x.GameItemId).Distinct().ToArray())
					: new HashSet<long>();
				if (policy == "block")
				{
					foreach (var link in affectedItemLinks)
						AddFinding(new("blocked", $"Body #{body.Id} wears item #{link.GameItemId} on a location that the candidate anatomy no longer provides.", body.Id, ItemId: link.GameItemId));
					continue;
				}

				var ownerIds = characterOwnersByBody[body.Id].ToList();
				var instanceOwners = db.CharacterInstances.AsNoTracking().Where(x => x.BodyId == body.Id && x.LocationId != null)
					.Select(x => new { x.CharacterId, Location = x.LocationId!.Value, x.RoomLayer }).ToList();
				var characterOwners = ownerIds.Count == 1
					? db.Characters.AsNoTracking().Where(x => x.Id == ownerIds[0]).Select(x => new { x.Id, Location = x.Location, x.RoomLayer }).ToList()
					: [];
				var destination = instanceOwners.Count == 1
					? instanceOwners.Select(x => new { Id = x.CharacterId, x.Location, x.RoomLayer }).Single()
					: instanceOwners.Count > 1 || characterOwners.Count != 1 ? null : characterOwners[0];
				if (policy == "drop" && (destination is null || destination.Location <= 0 || !db.Rooms.Any(x => x.Id == destination.Location)))
				{
					AddFinding(new("blocked", $"Body #{body.Id} has {affectedItemLinks.Count} specifically affected item(s), but a unique character and valid room cannot be resolved for safe displacement.", body.Id));
					continue;
				}

				foreach (var link in affectedItemLinks)
				{
					var owner = destination;
					if ((policy is "drop" or "inventory") && (link.GameItem.ContainerId is not null ||
						db.RoomsGameItems.Any(x => x.GameItemId == link.GameItemId) ||
						db.BodiesGameItems.Any(x => x.GameItemId == link.GameItemId && x.BodyId != body.Id)))
					{
						AddFinding(new("blocked", $"Item #{link.GameItemId} on body #{body.Id} has conflicting container, room or duplicate body custody and cannot be moved safely.", body.Id, owner?.Id, link.GameItemId));
						continue;
					}
					if (policy == "delete" && (protectedDeletionItems.Contains(link.GameItemId) || HasDeletionDependencies(db, link.GameItemId)))
					{
						AddFinding(new("blocked", $"Item #{link.GameItemId} on body #{body.Id} has dependent contents, wounds, components or external references and cannot be deleted safely.", body.Id, owner?.Id, link.GameItemId));
						continue;
					}
					pendingDisplacements.Add(new(body.Id, owner?.Id ?? 0, owner?.Location ?? 0, owner?.RoomLayer ?? 0, link.GameItemId, link.GameItem.OwnerType, link.GameItem.OwnerId));
				}
			}
		}

		if (!hasBlockers)
		{
			foreach (var item in pendingDisplacements)
			{
				var action = policy switch
				{
					"inventory" => "clear its worn/wielded slot and return it to the saved body inventory",
					"drop" => $"place it in room #{item.RoomId} layer {item.RoomLayer}",
					"delete" => "delete the item after dependency checks",
					_ => "preserve it"
				};
				AddFinding(new("disposition", $"Item #{item.ItemId} on body #{item.BodyId}: {action}.", item.BodyId, item.CharacterId, item.ItemId));
			}
		}

		if (!hasBlockers && apply)
		{
			var nextInventoryOrders = policy == "inventory"
				? pendingDisplacements.Select(x => x.BodyId).Distinct().ToDictionary(bodyId => bodyId,
					bodyId => (db.BodiesGameItems.Where(x => x.BodyId == bodyId).Select(x => (int?)x.EquippedOrder).Max() ?? -1) + 1)
				: new Dictionary<long, int>();
			foreach (var disposition in pendingDisplacements)
			{
				var link = db.BodiesGameItems.Find(disposition.BodyId, disposition.ItemId)!;
				if (policy == "delete")
				{
					db.BodiesGameItems.Remove(link);
					db.GameItemComponents.RemoveRange(db.GameItemComponents.Where(x => x.GameItemId == disposition.ItemId));
					db.GameItems.Remove(db.GameItems.Find(disposition.ItemId)!);
					continue;
				}

				if (policy == "inventory")
				{
					link.WearProfile = null;
					link.Wielded = null;
					link.EquippedOrder = nextInventoryOrders[disposition.BodyId]++;
					continue;
				}

				// Drop changes physical custody while preserving legal ownership.
				var item = db.GameItems.Find(disposition.ItemId)!;
				db.BodiesGameItems.Remove(link);
				item.PositionTargetId = null;
				item.PositionTargetType = null;
				item.PositionEmote = null;
				item.PositionId = 0;
				item.PositionModifier = 0;
				item.RoomLayer = disposition.RoomLayer;
				if (!db.RoomsGameItems.Any(x => x.GameItemId == disposition.ItemId && x.RoomId == disposition.RoomId))
					db.RoomsGameItems.Add(new RoomsGameItems { GameItemId = disposition.ItemId, RoomId = disposition.RoomId });
			}
		}

		var successfulCount = hasBlockers ? 0 : pendingDisplacements.Count;
		var scope = string.Join("\n", edits.OrderBy(x => x.PrototypeId).ThenBy(x => x.PartId).ThenBy(x => x.Field, StringComparer.Ordinal)
			.Select(x => $"{x.PrototypeId}\t{x.PartId}\t{x.Field}\t{x.Before}\t{x.After}"));
		var dispositions = hasBlockers
			? string.Empty
			: string.Join("\n", pendingDisplacements.OrderBy(x => x.BodyId).ThenBy(x => x.ItemId)
				.Select(x => policy switch
				{
					"drop" => $"{x.BodyId}\t{x.ItemId}\tdrop\t{x.CharacterId}\t{x.RoomId}\t{x.RoomLayer}",
					"delete" => $"{x.BodyId}\t{x.ItemId}\tdelete\t{x.OwnerType}\t{x.OwnerId}",
					_ => $"{x.BodyId}\t{x.ItemId}\t{policy}"
				}));
		var fingerprint = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes($"{scope}\n--dispositions--\n{dispositions}")));
		return new AnatomyImpactReport(findings, affectedBodyCount, successfulCount, page, findingPageSize,
			canApply: !hasBlockers, totalFindingCount: findingCount, findingsAlreadyPaged: true)
		{
			DispositionFingerprint = fingerprint,
			Dispositions = hasBlockers ? Array.Empty<AnatomyImpactDisposition>() : pendingDisplacements
				.OrderBy(x => x.BodyId).ThenBy(x => x.ItemId)
				.Select(x => new AnatomyImpactDisposition(x.BodyId, x.ItemId, policy, x.CharacterId > 0 ? x.CharacterId : null,
					policy == "drop" ? x.RoomId : null, policy == "drop" ? x.RoomLayer : null)).ToArray()
		};
	}

	private static bool IsPartRemoval(AnatomyEdit edit) =>
		(edit.Field.Equals("exclude", StringComparison.OrdinalIgnoreCase) || edit.Field.Equals("part.exclude", StringComparison.OrdinalIgnoreCase)) &&
		bool.TryParse(edit.After, out var excluded) && excluded && !(bool.TryParse(edit.Before, out var wasExcluded) && wasExcluded);

	private static bool IsTopologyChange(AnatomyEdit edit) =>
		(edit.Field.Equals("upstream", StringComparison.OrdinalIgnoreCase) || edit.Field.Equals("part.upstream", StringComparison.OrdinalIgnoreCase)) &&
		!string.Equals(edit.Before?.Trim(), edit.After?.Trim(), StringComparison.Ordinal);

	private static bool IsImpactfulPartEdit(AnatomyEdit edit) =>
		edit.PartId > 0 &&
		!edit.Field.Equals("name", StringComparison.OrdinalIgnoreCase) &&
		!edit.Field.Equals("description", StringComparison.OrdinalIgnoreCase) &&
		!edit.Field.Equals("display-order", StringComparison.OrdinalIgnoreCase) &&
		!IsPartRemoval(edit);

	private static IEnumerable<long> ImpactedPartIds(AnatomyEdit edit)
	{
		yield return edit.PartId;
		if (edit.Field.StartsWith("internal-location:", StringComparison.OrdinalIgnoreCase) && ParseFieldId(edit.Field, "internal-location:") is var internalPartId && internalPartId > 0)
			yield return internalPartId;
		if (edit.Field.StartsWith("bone-protection:", StringComparison.OrdinalIgnoreCase) && ParseFieldId(edit.Field, "bone-protection:") is var organId && organId > 0)
			yield return organId;
	}

	private static bool IsPositionRemoval(AnatomyEdit edit) =>
		edit.Field.StartsWith("position:", StringComparison.OrdinalIgnoreCase) &&
		bool.TryParse(edit.After, out var included) && !included;

	private static long ParseFieldId(string field, string prefix)
	{
		var suffix = field[prefix.Length..].Split(':', 2)[0];
		return long.TryParse(suffix, out var id) ? id : 0;
	}

	private static bool GlobalEditAffectsBody(AnatomyEdit edit, DatabaseBody body)
	{
		if (edit.Field.Equals("wearsize", StringComparison.OrdinalIgnoreCase) ||
		    edit.Field.Equals("minimum-legs-to-stand", StringComparison.OrdinalIgnoreCase) ||
		    edit.Field.Equals("minimum-wings-to-fly", StringComparison.OrdinalIgnoreCase)) return true;
		if (IsPositionRemoval(edit)) return body.Position == ParseFieldId(edit.Field, "position:");
		return edit.Field.StartsWith("speed:", StringComparison.OrdinalIgnoreCase) &&
		       body.CurrentSpeed == ParseFieldId(edit.Field, "speed:");
	}

	private static List<long> PrototypeLineage(long prototypeId, IReadOnlyDictionary<long, long?> countsAsByPrototype)
	{
		var result = new List<long>();
		var seen = new HashSet<long>();
		var current = (long?)prototypeId;
		while (current is { } id && seen.Add(id))
		{
			result.Add(id);
			current = countsAsByPrototype.GetValueOrDefault(id);
		}
		return result;
	}

	private static HashSet<long> BuildAvailableParts(DatabaseBody body, IReadOnlyList<long> lineage,
		IReadOnlyDictionary<long, BodypartProto> partRowsById,
		IReadOnlyDictionary<long, List<BodyProtosAdditionalBodyparts>> roleRowsByPart,
		ILookup<long, long> prototypeRemovalsByProto,
		IEnumerable<RacesAdditionalBodyparts> raceRows,
		IEnumerable<(long Child, long Parent)> edges,
		IReadOnlyList<AnatomyEdit> roleEdits)
	{
		var available = new HashSet<long>();
		string genderRole = (MudSharp.Form.Shape.Gender)body.Gender switch
		{
			MudSharp.Form.Shape.Gender.Male => "male",
			MudSharp.Form.Shape.Gender.Female => "female",
			_ => ""
		};
		void AddPart(long id)
		{
			if (!partRowsById.TryGetValue(id, out var part)) return;
			available.RemoveWhere(other => other != id && (part.CountAsId == other ||
				string.Equals(partRowsById[other].Name, part.Name, StringComparison.OrdinalIgnoreCase)));
			available.Add(id);
		}
		foreach (var prototypeId in lineage.Reverse())
		{
			var localRoles = partRowsById.Values.Where(x => x.BodyId == prototypeId).Select(part =>
			{
				var staged = roleEdits.FirstOrDefault(x => x.Field == "role" && x.PartId == part.Id && x.PrototypeId == prototypeId);
				var published = roleRowsByPart.GetValueOrDefault(part.Id)?.FirstOrDefault(x => x.BodyProtoId == prototypeId)?.Usage;
				return (part.Id, Role: staged?.After ?? (part.IsCore ? "core" : published ?? "extra"));
			}).ToList();
			foreach (var part in localRoles.Where(x => x.Role == "core")) AddPart(part.Id);
			foreach (var grant in raceRows.Where(x => x.Usage == "general")) AddPart(grant.BodypartId);
			if (genderRole.Length > 0)
			{
				foreach (var part in localRoles.Where(x => x.Role == genderRole)) AddPart(part.Id);
				foreach (var grant in raceRows.Where(x => x.Usage == genderRole)) AddPart(grant.BodypartId);
			}
			var removals = prototypeRemovalsByProto[prototypeId].ToHashSet();
			foreach (var edit in roleEdits.Where(x => x.PrototypeId == prototypeId && x.Field == "exclude"))
			{
				if (edit.After == "true") removals.Add(edit.PartId);
				else removals.Remove(edit.PartId);
			}
			if (removals.Count > 0)
			{
				var roots = removals.Concat(available.Where(id => partRowsById[id].CountAsId is {} other && removals.Contains(other))).ToHashSet();
				available.ExceptWith(Descendants(edges, roots));
			}
			foreach (var removed in raceRows.Where(x => x.Usage == "remove")) available.Remove(removed.BodypartId);
		}
		return available;
	}

	private static bool IsGrabbingPart(int bodypartType) => bodypartType is
		(int)MudSharp.Body.BodypartTypeEnum.GrabbingWielding or
		(int)MudSharp.Body.BodypartTypeEnum.Grabbing or
		(int)MudSharp.Body.BodypartTypeEnum.Wielding or
		(int)MudSharp.Body.BodypartTypeEnum.BonyGrabbingWielding;

	private static bool IsCapabilityLoss(AnatomyEdit edit, bool isWielded)
	{
		if (!AnatomyPartCapabilities.TryNormalize(edit.Before, out var before) ||
		    !AnatomyPartCapabilities.TryNormalize(edit.After, out var after)) return true;
		var previouslyHadCapability = isWielded ? before is "1" or "3" : before is "1" or "2";
		var retainsCapability = isWielded ? after is "1" or "3" : after is "1" or "2";
		return previouslyHadCapability && !retainsCapability;
	}

	private static bool HasAffectedDisfigurements(string? tattoos, string? scars, string? effects, HashSet<long> removedParts) =>
		HasDisfigurementPart(tattoos, "Tattoo", removedParts) ||
		HasDisfigurementPart(scars, "Scar", removedParts) ||
		HasEffectPartReference(effects, removedParts);

	private static bool HasDisfigurementPart(string? data, string elementName, HashSet<long> removedParts)
	{
		if (string.IsNullOrWhiteSpace(data)) return false;
		try
		{
			var root = XElement.Parse(data);
			foreach (var record in root.Elements(elementName))
			{
				if (!long.TryParse(record.Element("Bodypart")?.Value, out var partId)) return true;
				if (removedParts.Contains(partId)) return true;
			}
			return false;
		}
		catch (System.Xml.XmlException)
		{
			return true;
		}
	}

	private static bool HasEffectPartReference(string? data, HashSet<long> removedParts)
	{
		if (string.IsNullOrWhiteSpace(data)) return false;
		try
		{
			var root = XElement.Parse(data);
			foreach (var element in root.DescendantsAndSelf())
			{
				if (element.Name.LocalName.Contains("bodypart", StringComparison.OrdinalIgnoreCase) ||
				    element.Name.LocalName.Equals("partid", StringComparison.OrdinalIgnoreCase) ||
				    element.Name.LocalName.Equals("part", StringComparison.OrdinalIgnoreCase))
				{
					if (long.TryParse(element.Value, out var partId) && removedParts.Contains(partId)) return true;
				}
				foreach (var attribute in element.Attributes().Where(x =>
					         x.Name.LocalName.Contains("bodypart", StringComparison.OrdinalIgnoreCase) ||
					         x.Name.LocalName.Equals("partid", StringComparison.OrdinalIgnoreCase) ||
					         x.Name.LocalName.Equals("part", StringComparison.OrdinalIgnoreCase)))
					if (long.TryParse(attribute.Value, out var partId) && removedParts.Contains(partId)) return true;
			}
			return false;
		}
		catch (System.Xml.XmlException)
		{
			return true;
		}
	}

	private static bool HasApplicableAnatomyMerit(IEnumerable<PerceiverMerit> merits, DatabaseBody body,
		HashSet<long> changedParts, IReadOnlyCollection<long> raceLineage)
	{
		var gender = (MudSharp.Form.Shape.Gender)body.Gender;
		foreach (var merit in merits.Where(x => x.Merit.Type == "Additional Bodyparts"))
		{
			try
			{
				var root = XElement.Parse(merit.Merit.Definition);
				foreach (var sectionName in new[] { "AddedBodyparts", "RemovedBodyparts" })
				foreach (var element in root.Element(sectionName)!.Elements())
				{
					if (!long.TryParse((string?)element.Attribute("bodypart"), out var partId)) return true;
					var genderValue = (string?)element.Attribute("gender");
					if (!string.IsNullOrWhiteSpace(genderValue) &&
						(!Enum.TryParse<MudSharp.Form.Shape.Gender>(genderValue, true, out var meritGender) || meritGender != gender)) continue;
					var raceValue = (string?)element.Attribute("race");
					if (!string.IsNullOrWhiteSpace(raceValue) &&
						(!long.TryParse(raceValue, out var raceId) || !raceLineage.Contains(raceId))) continue;
					if (changedParts.Contains(partId)) return true;
				}
			}
			catch (Exception)
			{
				return true;
			}
		}
		return false;
	}

	private static bool TryIdentifyDisplacedWornItem(bool layeredInventory, WearProfile profile,
		IReadOnlyList<AnatomyEdit> edits, HashSet<long> currentParts, HashSet<long> availableParts,
		HashSet<long> excludedParts, IReadOnlyDictionary<long, BodypartProto> partRowsById, out bool displaced, out string? reason)
	{
		displaced = false;
		reason = null;
		try
		{
			var xml = XElement.Parse(profile.WearlocProfiles);
			if (profile.Type.Equals("Direct", StringComparison.OrdinalIgnoreCase))
			{
				var currentPartRows = currentParts.Where(partRowsById.ContainsKey).Select(x => partRowsById[x]).ToList();
				var candidatePartRows = availableParts.Where(x => !excludedParts.Contains(x) && partRowsById.ContainsKey(x))
					.Select(x => partRowsById[x]).ToList();
				var currentFits = true;
				var candidateFits = true;
				var locationsChanged = false;
				foreach (var row in xml.Elements("Profile"))
				{
					if (!long.TryParse((string?)row.Attribute("Bodypart"), out var partId))
					{
						reason = $"wear profile #{profile.Id} uses a name-based location that cannot be matched safely to changed anatomy.";
						return false;
					}
					var currentLocations = currentPartRows.Where(x => IsWearablePart(x) && (x.Id == partId || x.CountAsId == partId)).Select(x => x.Id).ToHashSet();
					var candidateLocations = candidatePartRows.Where(x => IsWearablePart(x) && (x.Id == partId || x.CountAsId == partId)).Select(x => x.Id).ToHashSet();
					locationsChanged |= !currentLocations.SetEquals(candidateLocations);
					if (!((bool?)row.Attribute("Mandatory") ?? true)) continue;
					currentFits &= currentLocations.Count > 0;
					candidateFits &= candidateLocations.Count > 0;
				}
				if (layeredInventory && locationsChanged && candidateFits)
				{
					reason = $"wear profile #{profile.Id} changes usable locations under layered clothing. Remove the garment before review so its load order cannot displace another item.";
					return false;
				}
				if (!currentFits && !candidateFits)
				{
					reason = $"wear profile #{profile.Id} does not fit the saved or candidate anatomy; the existing item cannot be attributed safely to this edit.";
					return false;
				}
				displaced = currentFits && !candidateFits;
				return true;
			}

			if (profile.Type.Equals("Shape", StringComparison.OrdinalIgnoreCase))
			{
				var shapeEdits = edits.Where(x => x.Field.Equals("shape", StringComparison.OrdinalIgnoreCase) && x.PartId > 0)
					.ToDictionary(x => x.PartId, x => long.TryParse(x.After, out var shape) ? shape : 0);
				var currentLocations = currentParts.Where(x => partRowsById.ContainsKey(x) && IsWearablePart(partRowsById[x]))
					.ToLookup(x => partRowsById[x].BodypartShapeId);
				var candidateLocations = availableParts.Where(x => !excludedParts.Contains(x) && partRowsById.ContainsKey(x) && IsWearablePart(partRowsById[x]))
					.ToLookup(x => shapeEdits.GetValueOrDefault(x, partRowsById[x].BodypartShapeId));
				var currentFits = true;
				var candidateFits = true;
				var locationsChanged = false;
				foreach (var row in xml.Elements("Shape"))
				{
					if (!long.TryParse((string?)row.Attribute("ShapeId"), out var shapeId) ||
						!int.TryParse((string?)row.Attribute("Count"), out var count))
					{
						reason = $"wear profile #{profile.Id} has a non-numeric shape requirement that cannot be matched safely.";
						return false;
					}
					var before = currentLocations[shapeId].ToHashSet();
					var after = candidateLocations[shapeId].ToHashSet();
					locationsChanged |= !before.SetEquals(after);
					if (!((bool?)row.Attribute("Mandatory") ?? true)) continue;
					currentFits &= before.Count >= count;
					candidateFits &= after.Count >= count;
				}
				if (layeredInventory && locationsChanged && candidateFits)
				{
					reason = $"wear profile #{profile.Id} changes usable locations under layered clothing. Remove the garment before review so its load order cannot displace another item.";
					return false;
				}
				if (!currentFits && !candidateFits)
				{
					reason = $"wear profile #{profile.Id} does not fit the saved or candidate anatomy; the existing item cannot be attributed safely to this edit.";
					return false;
				}
				displaced = currentFits && !candidateFits;
				return true;
			}

			reason = $"wear profile #{profile.Id} has unsupported type '{profile.Type}'; fit cannot be proven.";
			return false;
		}
		catch (Exception)
		{
			reason = $"wear profile #{profile.Id} contains malformed data; fit cannot be proven.";
			return false;
		}
	}

	private static bool IsWearablePart(BodypartProto part)
	{
		var type = (BodypartTypeEnum)part.BodypartType;
		return Enum.IsDefined(type) && !type.IsBone() && !type.IsOrgan() && type != BodypartTypeEnum.Tongue;
	}

	private static HashSet<long> Descendants(IEnumerable<(long Child, long Parent)> edges, HashSet<long> roots)
	{
		var result = new HashSet<long>(roots);
		var pending = new Queue<long>(roots);
		while (pending.TryDequeue(out var parent))
		{
			foreach (var child in edges.Where(x => x.Parent == parent).Select(x => x.Child))
				if (result.Add(child)) pending.Enqueue(child);
		}
		return result;
	}

	private static HashSet<long> DescendantPrototypes(IReadOnlyList<(long Id, long? CountsAsId)> values, HashSet<long> roots)
	{
		var result = new HashSet<long>(roots);
		bool changed;
		do
		{
			changed = false;
			foreach (var prototype in values)
				if (prototype.CountsAsId is { } parent && result.Contains(parent) && result.Add(prototype.Id)) changed = true;
		} while (changed);
		return result;
	}

	private static bool HasDeletionDependencies(FuturemudDatabaseContext db, long itemId) =>
		db.GameItems.Any(x => x.Id == itemId && x.NativeDeletionStage != null) ||
		db.GameItems.Any(x => x.ContainerId == itemId) ||
		db.Wounds.Any(x => x.LodgedItemId == itemId || x.GameItemId == itemId || x.ToolOriginId == itemId) ||
		db.BodiesImplants.Any(x => x.ImplantId == itemId) || db.BodiesProsthetics.Any(x => x.ProstheticId == itemId) ||
		db.RoomsGameItems.Any(x => x.GameItemId == itemId) || db.GameItemsMagicResources.Any(x => x.GameItemId == itemId) ||
		db.ShopsTills.Any(x => x.GameItemId == itemId) ||
		db.ShopDisplayContainers.Any(x => x.GameItemId == itemId) ||
		db.HooksPerceivables.Any(x => x.GameItemId == itemId);
}
