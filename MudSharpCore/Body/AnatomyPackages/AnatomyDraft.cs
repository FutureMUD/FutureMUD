#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Body;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Database;
using MudSharp.Models;
using CultureInfo = System.Globalization.CultureInfo;
using NumberStyles = System.Globalization.NumberStyles;

namespace MudSharp.Body.AnatomyPackages;

/// <summary>
/// Applies validated, persisted anatomy edits. This is deliberately a database-only draft
/// surface; callers own the surrounding transaction and SaveChanges call.
/// </summary>
public static class AnatomyDraft
{
	private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

	public static string Read(FuturemudDatabaseContext db, long prototypeId, long partId, string field)
	{
		ArgumentNullException.ThrowIfNull(db);
		var parsed = ParseField(field);
		return ReadValue(db, prototypeId, partId, parsed);
	}

	public static List<string> Validate(FuturemudDatabaseContext db, IReadOnlyList<AnatomyEdit> edits)
	{
		ArgumentNullException.ThrowIfNull(db);
		ArgumentNullException.ThrowIfNull(edits);
		var errors = new List<string>();
		var duplicateEdits = edits.GroupBy(x => (x.PrototypeId, x.PartId, x.Field), EditKeyComparer.Instance)
			.Where(x => x.Count() > 1);
		foreach (var duplicate in duplicateEdits)
		{
			errors.Add($"Only one edit may target prototype #{duplicate.Key.PrototypeId}, part #{duplicate.Key.PartId}, field '{duplicate.Key.Field}'.");
		}

		var parsedEdits = new List<(AnatomyEdit Edit, DraftField Field)>();
		foreach (var edit in edits)
		{
			if (edit.PrototypeId <= 0 || edit.PartId < 0 || string.IsNullOrWhiteSpace(edit.Field))
			{
				errors.Add("An anatomy edit must name a positive prototype, a non-negative part, and a field.");
				continue;
			}
			try
			{
				var field = ParseField(edit.Field);
				parsedEdits.Add((edit, field));
				var actual = ReadValue(db, edit.PrototypeId, edit.PartId, field);
				if (!StringComparer.Ordinal.Equals(actual, edit.Before))
				{
					errors.Add($"Stale edit for prototype #{edit.PrototypeId}, part #{edit.PartId}, field '{edit.Field}': expected '{edit.Before}', current value is '{actual}'.");
				}
				ValidateValue(edit, field, errors);
				ValidateEndpoints(db, edit, field, errors);
			}
			catch (ArgumentException ex)
			{
				errors.Add(ex.Message);
			}
			catch (InvalidOperationException ex)
			{
				errors.Add(ex.Message);
			}
		}
		if (errors.Count > 0) return errors.Distinct(StringComparer.Ordinal).ToList();

		var candidateUpstream = db.BodypartProtoBodypartProtoUpstream.AsNoTracking()
			.Select(x => new UpstreamLink(x.Child, x.Parent)).ToList();
		foreach (var pair in parsedEdits)
		{
			var (edit, field) = pair;
			if (field.Kind == FieldKind.Upstream)
			{
				candidateUpstream.RemoveAll(x => x.Child == edit.PartId);
				if (ParseLong(edit.After, "upstream") is var parentId && parentId != 0)
				{
					candidateUpstream.Add(new UpstreamLink(edit.PartId, parentId));
				}
			}
		}
		var upstreamPrototypes = GetAffectedPrototypes(db, parsedEdits.Where(x => x.Field.Kind is FieldKind.Upstream or FieldKind.Exclude).Select(x => x.Edit.PrototypeId));
		var affectedPrototypes = GetAffectedPrototypes(db, parsedEdits.Where(x => x.Field.Kind == FieldKind.Exclude).Select(x => x.Edit.PrototypeId));
		ValidateUpstreamGraph(db, candidateUpstream, upstreamPrototypes, errors);
		ValidateStaticDependencies(db, parsedEdits, candidateUpstream, affectedPrototypes, errors);
		ValidatePositionDependencies(db, parsedEdits, errors);
		ValidatePrimaryInternalLocations(db, parsedEdits, errors);
		ValidateLimbAssignments(db, parsedEdits, errors);
		return errors.Distinct(StringComparer.Ordinal).ToList();
	}

	public static void Apply(FuturemudDatabaseContext db, IReadOnlyList<AnatomyEdit> edits)
	{
		var errors = Validate(db, edits);
		if (errors.Count > 0)
		{
			throw new InvalidOperationException("Anatomy draft is invalid: " + string.Join(" ", errors));
		}
		var changes = edits.Where(e => e.Before != e.After).Select(e => (Edit: e, Field: ParseField(e.Field))).ToList();
		foreach (var group in changes.Where(x => x.Field.Kind == FieldKind.Position).GroupBy(x => x.Edit.PrototypeId))
		{
			TryGetCandidatePositions(db, group.Key, group.ToArray(), out var final);
			var prior = db.BodyProtosPositions.Where(x => x.BodyProtoId == group.Key).ToList();
			db.BodyProtosPositions.RemoveRange(prior.Where(x => !final.Contains(x.Position)));
			foreach (var position in final.Except(prior.Select(x => (long)x.Position)))
				db.BodyProtosPositions.Add(new BodyProtosPositions { BodyProtoId = group.Key, Position = checked((int)position) });
		}
		foreach (var (edit, field) in changes.Where(x => x.Field.Kind != FieldKind.Position))
			ApplyOne(db, edit, field);
	}

	private static string ReadValue(FuturemudDatabaseContext db, long prototypeId, long partId, DraftField field)
	{
		var prototype = db.BodyProtos.AsNoTracking().SingleOrDefault(x => x.Id == prototypeId)
			?? throw new InvalidOperationException($"Body prototype #{prototypeId} does not exist.");
		if (field.Kind == FieldKind.PrototypeInt)
		{
			if (partId != 0) throw new ArgumentException($"Prototype field '{field.Name}' requires part ID 0.");
			return GetPrototypeInt(prototype, field.Name).ToString(Invariant);
		}
		if (field.Kind == FieldKind.Position)
		{
			if (partId != 0) throw new ArgumentException("Position membership requires part ID 0.");
			return IsPositionAllowed(db, prototypeId, field.FirstId) ? "true" : "false";
		}
		if (field.Kind == FieldKind.Speed)
		{
			if (partId != 0) throw new ArgumentException("Speed fields require part ID 0.");
			var speed = db.MoveSpeeds.AsNoTracking().SingleOrDefault(x => x.Id == field.FirstId && x.BodyProtoId == prototypeId)
				?? throw new InvalidOperationException($"Move speed #{field.FirstId} is not owned by body prototype #{prototypeId}.");
			return ReadSpeed(speed, field.Name);
		}
		if (field.Kind == FieldKind.Exclude)
		{
			EnsureInheritedPart(db, prototypeId, partId);
			return db.BodyProtosAdditionalBodyparts.AsNoTracking().Any(x => x.BodyProtoId == prototypeId && x.BodypartId == partId && x.Usage == "remove")
				? "true" : "false";
		}

		var part = db.BodypartProtos.AsNoTracking().SingleOrDefault(x => x.Id == partId)
			?? throw new InvalidOperationException($"Body part #{partId} does not exist.");
		if (field.Kind == FieldKind.Upstream)
		{
			if (!IsEffectiveOwner(db, prototypeId, part.BodyId)) throw new InvalidOperationException($"Body part #{partId} is not effective on prototype #{prototypeId}.");
			if (IsInternalPart(part)) throw new InvalidOperationException("Use an internal location to attach an organ or bone.");
			if (part.BodyId != prototypeId) throw new InvalidOperationException($"Inherited part #{partId} must be edited on its owning prototype #{part.BodyId}.");
			var parent = db.BodypartProtoBodypartProtoUpstream.AsNoTracking().Where(x => x.Child == partId).Select(x => (long?)x.Parent).SingleOrDefault();
			return (parent ?? 0).ToString(Invariant);
		}
		if (field.Kind == FieldKind.InternalLocation)
		{
			if (part.BodyId != prototypeId) throw new InvalidOperationException($"Inherited host part #{partId} must be edited on its owning prototype #{part.BodyId}.");
			var internalPart = db.BodypartProtos.AsNoTracking().SingleOrDefault(x => x.Id == field.FirstId)
				?? throw new InvalidOperationException($"Internal body part #{field.FirstId} does not exist.");
			if (!IsInternalPart(internalPart)) throw new InvalidOperationException("The internal-location target must be an organ or bone.");
			if (partId == internalPart.Id) throw new InvalidOperationException("A body part cannot contain itself.");
			if (IsOrganPart(internalPart) && IsInternalPart(part)) throw new InvalidOperationException("An organ location must be hosted by an external body part.");
			if (!IsEffectiveOwner(db, prototypeId, part.BodyId) || !IsEffectiveOwner(db, prototypeId, internalPart.BodyId))
				throw new InvalidOperationException("Internal location endpoints must both be effective parts of the selected prototype.");
			var link = db.BodypartInternalInfos.AsNoTracking().SingleOrDefault(x => x.BodypartProtoId == partId && x.InternalPartId == field.FirstId);
			return link is null ? "" : string.Join("|", link.HitChance.ToString("R", Invariant), link.IsPrimaryOrganLocation.ToString().ToLowerInvariant(), link.ProximityGroup ?? "");
		}
		if (field.Kind == FieldKind.BoneProtection)
		{
			var organ = db.BodypartProtos.AsNoTracking().SingleOrDefault(x => x.Id == field.FirstId)
				?? throw new InvalidOperationException($"Protected organ #{field.FirstId} does not exist.");
			if (!IsBonePart(part) || !IsOrganPart(organ)) throw new InvalidOperationException("Bone-protection endpoints must be a bone and an organ.");
			if (part.BodyId != prototypeId) throw new InvalidOperationException($"Inherited bone #{partId} must be edited on its owning prototype #{part.BodyId}.");
			if (!IsEffectiveOwner(db, prototypeId, organ.BodyId))
				throw new InvalidOperationException("Bone protection endpoints must both be effective parts of the selected prototype.");
			var coverage = db.BoneOrganCoverages.AsNoTracking().SingleOrDefault(x => x.BoneId == partId && x.OrganId == field.FirstId);
			return coverage?.CoverageChance.ToString("R", Invariant) ?? "";
		}
		if (field.Kind == FieldKind.LimbMembership)
		{
			var limb = db.Limbs.AsNoTracking().SingleOrDefault(x => x.Id == field.FirstId && x.RootBodyId == prototypeId)
				?? throw new InvalidOperationException($"Limb #{field.FirstId} is not owned by body prototype #{prototypeId}.");
			if (!IsEffectiveOwner(db, prototypeId, part.BodyId)) throw new InvalidOperationException("Limb membership part is not effective on the selected prototype.");
			return db.LimbsBodypartProto.AsNoTracking().Any(x => x.LimbId == limb.Id && x.BodypartProtoId == partId) ? "true" : "false";
		}
		if (field.Kind == FieldKind.LimbSpinalPart)
		{
			var limb = db.Limbs.AsNoTracking().SingleOrDefault(x => x.Id == field.FirstId && x.RootBodyId == prototypeId)
				?? throw new InvalidOperationException($"Limb #{field.FirstId} is not owned by body prototype #{prototypeId}.");
			if (!IsEffectiveOwner(db, prototypeId, part.BodyId) || (BodypartTypeEnum)part.BodypartType != BodypartTypeEnum.Spine)
				throw new InvalidOperationException("Limb spinal-part links require an effective spine part.");
			return db.LimbsSpinalParts.AsNoTracking().Any(x => x.LimbId == limb.Id && x.BodypartProtoId == partId) ? "true" : "false";
		}
		throw new ArgumentException($"Unsupported anatomy draft field '{field.Name}'.");
	}

	private static DraftField ParseField(string field)
	{
		var parts = field.Split(':');
		if (parts[0] == "upstream" && parts.Length == 1) return new(FieldKind.Upstream, "upstream");
		if (parts[0] == "exclude" && parts.Length == 1) return new(FieldKind.Exclude, "exclude");
		if (parts[0] == "minimum-legs-to-stand" && parts.Length == 1) return new(FieldKind.PrototypeInt, parts[0]);
		if (parts[0] == "minimum-wings-to-fly" && parts.Length == 1) return new(FieldKind.PrototypeInt, parts[0]);
		if (parts[0] == "position" && parts.Length == 2) return new(FieldKind.Position, parts[0], ParsePositiveLong(parts[1], "position"));
		if (parts[0] == "speed" && parts.Length == 3 && SpeedFields.Contains(parts[2])) return new(FieldKind.Speed, parts[2], ParsePositiveLong(parts[1], "speed"));
		if (parts[0] == "internal-location" && parts.Length == 2) return new(FieldKind.InternalLocation, parts[0], ParsePositiveLong(parts[1], "internal-location"));
		if (parts[0] == "bone-protection" && parts.Length == 2) return new(FieldKind.BoneProtection, parts[0], ParsePositiveLong(parts[1], "bone-protection"));
		if (parts[0] == "limb-membership" && parts.Length == 2) return new(FieldKind.LimbMembership, parts[0], ParsePositiveLong(parts[1], "limb-membership"));
		if (parts[0] == "limb-spinal-part" && parts.Length == 2) return new(FieldKind.LimbSpinalPart, parts[0], ParsePositiveLong(parts[1], "limb-spinal-part"));
		throw new ArgumentException($"Unsupported anatomy draft field '{field}'. Supported fields are upstream, exclude, internal-location:<partId>, bone-protection:<organId>, limb-membership:<limbId>, limb-spinal-part:<limbId>, position:<positionId>, speed:<speedId>:<property>, minimum-legs-to-stand, and minimum-wings-to-fly.");
	}

	private static readonly HashSet<string> SpeedFields = new(StringComparer.Ordinal)
	{
		"alias", "first-person-verb", "third-person-verb", "present-participle", "multiplier", "stamina-multiplier", "position-id"
	};

	private static void ValidateValue(AnatomyEdit edit, DraftField field, List<string> errors)
	{
		try
		{
			switch (field.Kind)
			{
				case FieldKind.Upstream:
					if (ParseLong(edit.After, "upstream") < 0) errors.Add("An upstream part ID cannot be negative; use 0 for none.");
					break;
				case FieldKind.Exclude:
				case FieldKind.Position:
				case FieldKind.LimbMembership:
				case FieldKind.LimbSpinalPart:
					_ = ParseBool(edit.After, field.Name);
					break;
				case FieldKind.PrototypeInt:
					if (ParseLong(edit.After, field.Name) is < 0 or > int.MaxValue) errors.Add($"'{field.Name}' must be a non-negative integer.");
					break;
				case FieldKind.InternalLocation:
					if (edit.After.Length > 0)
					{
						var values = edit.After.Split('|');
						if (values.Length != 3 || !double.TryParse(values[0], NumberStyles.Float, Invariant, out var hit) || hit <= 0 || hit > 100 || double.IsNaN(hit) || double.IsInfinity(hit) || !bool.TryParse(values[1], out _))
							errors.Add("Internal locations must be empty or 'hitChance|isPrimary|proximityGroup' with hit chance greater than 0 and at most 100.");
					}
					break;
				case FieldKind.BoneProtection:
					if (edit.After.Length > 0 && (!double.TryParse(edit.After, NumberStyles.Float, Invariant, out var coverage) || coverage <= 0 || coverage > 100 || double.IsNaN(coverage) || double.IsInfinity(coverage))) errors.Add("Bone protection must be empty or a coverage chance greater than 0 and at most 100.");
					break;
				case FieldKind.Speed:
					if (field.Name is "multiplier" or "stamina-multiplier")
					{
						if (!double.TryParse(edit.After, NumberStyles.Float, Invariant, out var number) || number < 0 || double.IsNaN(number) || double.IsInfinity(number)) errors.Add($"Speed field '{field.Name}' must be a finite non-negative number.");
					}
					else if (field.Name == "position-id" && ParseLong(edit.After, field.Name) < 0) errors.Add("A speed position ID cannot be negative.");
					else if ((field.Name is "alias" or "first-person-verb" or "third-person-verb" or "present-participle") && string.IsNullOrWhiteSpace(edit.After)) errors.Add($"Speed field '{field.Name}' cannot be empty.");
					break;
			}
		}
		catch (ArgumentException ex) { errors.Add(ex.Message); }
	}

	private static void ValidateEndpoints(FuturemudDatabaseContext db, AnatomyEdit edit, DraftField field, List<string> errors)
	{
		if (field.Kind == FieldKind.Upstream)
		{
			var parentId = ParseLong(edit.After, "upstream");
			if (parentId != 0 && !IsEffectivePart(db, edit.PrototypeId, parentId)) errors.Add($"Upstream parent #{parentId} is not an effective part of prototype #{edit.PrototypeId}.");
			if (parentId > 0 && db.BodypartProtos.Find(parentId) is { } parent)
			{
				var child = db.BodypartProtos.Find(edit.PartId)!;
				if (IsInternalPart(parent) || parent.CountAsId == child.Id || child.CountAsId == parent.Id)
					errors.Add($"Upstream parent #{parentId} must be an external part distinct from its child's equivalents.");
			}
		}
		if (field.Kind == FieldKind.Position && field.FirstId > int.MaxValue) errors.Add("Position ID must fit the persisted position integer.");
		if (field.Kind == FieldKind.Position)
		{
			PositionState.SetupPositions();
			if (!PositionState.States.Any(x => x.Id == field.FirstId)) errors.Add($"Position #{field.FirstId} is not a known position state.");
		}
		if (field.Kind == FieldKind.Speed && field.Name == "position-id")
		{
			var positionId = ParseLong(edit.After, "speed position-id");
			if (positionId > int.MaxValue || positionId < 0) errors.Add("A speed position ID must fit a non-negative persisted position integer.");
			PositionState.SetupPositions();
			if (!PositionState.States.Any(x => x.Id == positionId)) errors.Add($"Position #{positionId} is not a known position state.");
		}
		if (field.Kind == FieldKind.LimbMembership && ParseBool(edit.After, field.Name))
		{
			var part = db.BodypartProtos.AsNoTracking().Single(x => x.Id == edit.PartId);
			if (IsInternalPart(part)) errors.Add("Only external body parts can be members of a limb.");
		}
		if (field.Kind == FieldKind.LimbMembership && !ParseBool(edit.After, field.Name) && db.Limbs.AsNoTracking().Any(x => x.Id == field.FirstId && x.RootBodypartId == edit.PartId))
		{
			errors.Add($"Part #{edit.PartId} is the root of limb #{field.FirstId} and cannot be removed from its membership.");
		}
		if (field.Kind == FieldKind.LimbSpinalPart)
		{
			var part = db.BodypartProtos.AsNoTracking().Single(x => x.Id == edit.PartId);
			if ((BodypartTypeEnum)part.BodypartType != BodypartTypeEnum.Spine) errors.Add("Only spine parts can be linked as a limb's spinal part.");
		}
	}

	private static bool IsEffectivePart(FuturemudDatabaseContext db, long prototypeId, long partId)
	{
		var ownerId = db.BodypartProtos.AsNoTracking().Where(x => x.Id == partId).Select(x => (long?)x.BodyId).SingleOrDefault();
		return ownerId.HasValue && IsEffectiveOwner(db, prototypeId, ownerId.Value);
	}

	private static void ApplyOne(FuturemudDatabaseContext db, AnatomyEdit edit, DraftField field)
	{
		var after = edit.After;
		switch (field.Kind)
		{
			case FieldKind.Upstream:
				db.BodypartProtoBodypartProtoUpstream.RemoveRange(db.BodypartProtoBodypartProtoUpstream.Where(x => x.Child == edit.PartId));
				var parent = ParseLong(after, "upstream");
				if (parent != 0) db.BodypartProtoBodypartProtoUpstream.Add(new BodypartProtoBodypartProtoUpstream { Child = edit.PartId, Parent = parent });
				return;
			case FieldKind.Exclude:
				db.BodyProtosAdditionalBodyparts.RemoveRange(db.BodyProtosAdditionalBodyparts.Where(x => x.BodyProtoId == edit.PrototypeId && x.BodypartId == edit.PartId && x.Usage == "remove"));
				if (ParseBool(after, "exclude")) db.BodyProtosAdditionalBodyparts.Add(new BodyProtosAdditionalBodyparts { BodyProtoId = edit.PrototypeId, BodypartId = edit.PartId, Usage = "remove" });
				return;
			case FieldKind.PrototypeInt:
				var proto = db.BodyProtos.Single(x => x.Id == edit.PrototypeId);
				SetPrototypeInt(proto, field.Name, checked((int)ParseLong(after, field.Name)));
				return;
			case FieldKind.Speed:
				var speed = db.MoveSpeeds.Single(x => x.Id == field.FirstId && x.BodyProtoId == edit.PrototypeId);
				WriteSpeed(speed, field.Name, after);
				return;
			case FieldKind.InternalLocation:
				var location = db.BodypartInternalInfos.SingleOrDefault(x => x.BodypartProtoId == edit.PartId && x.InternalPartId == field.FirstId);
				if (after.Length == 0) { if (location is not null) db.BodypartInternalInfos.Remove(location); return; }
				var bits = after.Split('|');
				location ??= db.BodypartInternalInfos.Add(new BodypartInternalInfos { BodypartProtoId = edit.PartId, InternalPartId = field.FirstId }).Entity;
				location.HitChance = double.Parse(bits[0], Invariant);
				location.IsPrimaryOrganLocation = bool.Parse(bits[1]);
				location.ProximityGroup = bits[2].Length == 0 ? null : bits[2];
				return;
			case FieldKind.BoneProtection:
				var protection = db.BoneOrganCoverages.SingleOrDefault(x => x.BoneId == edit.PartId && x.OrganId == field.FirstId);
				if (after.Length == 0) { if (protection is not null) db.BoneOrganCoverages.Remove(protection); return; }
				protection ??= db.BoneOrganCoverages.Add(new BoneOrganCoverage { BoneId = edit.PartId, OrganId = field.FirstId }).Entity;
				protection.CoverageChance = double.Parse(after, Invariant);
				return;
			case FieldKind.LimbMembership:
				var membership = db.LimbsBodypartProto.SingleOrDefault(x => x.LimbId == field.FirstId && x.BodypartProtoId == edit.PartId);
				if (ParseBool(after, field.Name) && membership is null) db.LimbsBodypartProto.Add(new LimbBodypartProto { LimbId = field.FirstId, BodypartProtoId = edit.PartId });
				else if (!ParseBool(after, field.Name) && membership is not null) db.LimbsBodypartProto.Remove(membership);
				return;
			case FieldKind.LimbSpinalPart:
				var spinalPart = db.LimbsSpinalParts.SingleOrDefault(x => x.LimbId == field.FirstId && x.BodypartProtoId == edit.PartId);
				if (ParseBool(after, field.Name) && spinalPart is null) db.LimbsSpinalParts.Add(new LimbsSpinalPart { LimbId = field.FirstId, BodypartProtoId = edit.PartId });
				else if (!ParseBool(after, field.Name) && spinalPart is not null) db.LimbsSpinalParts.Remove(spinalPart);
				return;
		}
	}

	private static HashSet<long> GetAffectedPrototypes(FuturemudDatabaseContext db, IEnumerable<long> seeds)
	{
		var affected = seeds.ToHashSet();
		if (affected.Count == 0) return affected;
		var children = db.BodyProtos.AsNoTracking().Where(x => x.CountsAsId.HasValue)
			.Select(x => new { x.Id, x.CountsAsId }).ToList().ToLookup(x => x.CountsAsId!.Value, x => x.Id);
		var pending = new Queue<long>(affected);
		while (pending.TryDequeue(out var id))
		{
			foreach (var child in children[id].Where(affected.Add)) pending.Enqueue(child);
		}
		return affected;
	}

	private static void ValidateUpstreamGraph(FuturemudDatabaseContext db, IReadOnlyCollection<UpstreamLink> links, IReadOnlySet<long> affectedPrototypes, List<string> errors)
	{
		var ownerByPart = db.BodypartProtos.AsNoTracking().Select(x => new PartOwner(x.Id, x.BodyId)).ToDictionary(x => x.Id);
		foreach (var prototypeId in affectedPrototypes)
		{
			var owners = GetPrototypeChain(db, prototypeId).ToHashSet();
			var effectivePartIds = ownerByPart.Values.Where(x => owners.Contains(x.OwnerId)).Select(x => x.Id).ToHashSet();
			var parentByChild = links.Where(x => effectivePartIds.Contains(x.Child)).GroupBy(x => x.Child)
				.ToDictionary(x => x.Key, x => x.Select(y => y.Parent).Distinct().ToList());
			foreach (var pair in parentByChild)
			{
				if (pair.Value.Count > 1) errors.Add($"Body part #{pair.Key} has multiple upstream parents in prototype #{prototypeId}.");
				foreach (var parentId in pair.Value)
				{
					if (!ownerByPart.ContainsKey(pair.Key) || !effectivePartIds.Contains(parentId)) errors.Add($"Upstream link #{pair.Key} -> #{parentId} has an endpoint outside prototype #{prototypeId}'s effective anatomy.");
				}
			}

			var visited = new HashSet<long>();
			var active = new HashSet<long>();
			bool Visit(long id)
			{
				if (active.Contains(id)) return true;
				if (visited.Contains(id)) return false;
				active.Add(id);
				if (parentByChild.TryGetValue(id, out var parents))
				{
					foreach (var parentId in parents) if (Visit(parentId)) return true;
				}
				active.Remove(id);
				visited.Add(id);
				return false;
			}
			foreach (var id in effectivePartIds) if (Visit(id)) { errors.Add($"Candidate upstream links contain a cycle in prototype #{prototypeId} involving body part #{id}."); break; }
		}
	}

	private static void ValidateStaticDependencies(FuturemudDatabaseContext db, IReadOnlyCollection<(AnatomyEdit Edit, DraftField Field)> edits,
		IReadOnlyCollection<UpstreamLink> candidateLinks, IReadOnlySet<long> affectedPrototypes, List<string> errors)
	{
		foreach (var prototypeId in affectedPrototypes)
		{
			var owners = GetPrototypeChain(db, prototypeId).ToArray();
			var applicableExclusions = edits.Where(x => x.Field.Kind == FieldKind.Exclude && owners.Contains(x.Edit.PrototypeId)).ToList();
			if (applicableExclusions.Count == 0) continue;
			var effectivePartRows = db.BodypartProtos.AsNoTracking().Where(x => owners.Contains(x.BodyId)).ToDictionary(x => x.Id);
			var candidateRemovals = db.BodyProtosAdditionalBodyparts.AsNoTracking().Where(x => x.Usage == "remove" && owners.Contains(x.BodyProtoId))
				.ToDictionary(x => (x.BodyProtoId, x.BodypartId), _ => true);
			foreach (var (edit, field) in applicableExclusions)
			{
				candidateRemovals[(edit.PrototypeId, edit.PartId)] = ParseBool(edit.After, "exclude");
			}
			var seeds = candidateRemovals.Where(x => x.Value).Select(x => x.Key.BodypartId).ToHashSet();
			if (seeds.Count == 0) continue;

			var parentByChild = candidateLinks.GroupBy(x => x.Child).ToDictionary(x => x.Key, x => x.Select(y => y.Parent).Distinct().ToArray());
			var removed = effectivePartRows.Values.Where(part => IsRemovedBy(part, seeds, effectivePartRows, parentByChild)).Select(x => x.Id).ToHashSet();
			if (removed.Count == 0) continue;

			var rootLimbs = db.Limbs.AsNoTracking().Where(x => owners.Contains(x.RootBodyId)).ToList();
			foreach (var limb in rootLimbs.Where(x => removed.Contains(x.RootBodypartId)))
			{
				errors.Add($"Excluding anatomy from prototype #{prototypeId} removes the root part #{limb.RootBodypartId} of limb #{limb.Id}.");
			}
			foreach (var proto in db.BodyProtos.AsNoTracking().Where(x => x.Id == prototypeId))
			{
				if (proto.DefaultSmashingBodypartId.HasValue && removed.Contains(proto.DefaultSmashingBodypartId.Value)) errors.Add($"Excluding anatomy from prototype #{prototypeId} removes its default smashing part #{proto.DefaultSmashingBodypartId.Value}.");
			}
			foreach (var relation in db.BodypartInternalInfos.AsNoTracking().ToList())
			{
				if (!effectivePartRows.ContainsKey(relation.BodypartProtoId) || !effectivePartRows.ContainsKey(relation.InternalPartId)) continue;
				if (!removed.Contains(relation.BodypartProtoId) && removed.Contains(relation.InternalPartId))
					errors.Add($"Excluding anatomy from prototype #{prototypeId} leaves host part #{relation.BodypartProtoId} pointing to removed internal part #{relation.InternalPartId}.");
			}
			foreach (var relation in db.BoneOrganCoverages.AsNoTracking().ToList())
			{
				if (!effectivePartRows.ContainsKey(relation.BoneId) || !effectivePartRows.ContainsKey(relation.OrganId)) continue;
				if (!removed.Contains(relation.BoneId) && removed.Contains(relation.OrganId))
					errors.Add($"Excluding anatomy from prototype #{prototypeId} leaves bone #{relation.BoneId} protecting removed organ #{relation.OrganId}.");
			}
		}
	}

	private static bool IsRemovedBy(BodypartProto part, HashSet<long> seeds, IReadOnlyDictionary<long, BodypartProto> effectiveParts,
		IReadOnlyDictionary<long, long[]> parentByChild)
	{
		if (seeds.Contains(part.Id) || part.CountAsId.HasValue && seeds.Contains(part.CountAsId.Value)) return true;
		var current = part.Id;
		var visited = new HashSet<long>();
		while (visited.Add(current) && parentByChild.TryGetValue(current, out var parents) && parents.Length == 1)
		{
			var parentId = parents[0];
			if (seeds.Contains(parentId) || effectiveParts.TryGetValue(parentId, out var parent) && parent.CountAsId.HasValue && seeds.Contains(parent.CountAsId.Value)) return true;
			current = parentId;
		}
		return false;
	}

	private static void ValidatePrimaryInternalLocations(FuturemudDatabaseContext db, IReadOnlyCollection<(AnatomyEdit Edit, DraftField Field)> edits, List<string> errors)
	{
		var affectedPrototypes = GetAffectedPrototypes(db, edits.Where(x => x.Field.Kind == FieldKind.InternalLocation).Select(x => x.Edit.PrototypeId));
		foreach (var prototypeId in affectedPrototypes)
		{
			var owners = GetPrototypeChain(db, prototypeId).ToArray();
			var activePartIds = db.BodypartProtos.AsNoTracking().Where(x => owners.Contains(x.BodyId)).Select(x => x.Id).ToArray();
			var candidate = db.BodypartInternalInfos.AsNoTracking().Where(x => activePartIds.Contains(x.BodypartProtoId) && activePartIds.Contains(x.InternalPartId))
				.Select(x => new InternalLocation(x.BodypartProtoId, x.InternalPartId, x.IsPrimaryOrganLocation)).ToList();
			var changed = edits.Where(x => x.Field.Kind == FieldKind.InternalLocation && owners.Contains(x.Edit.PrototypeId)).ToList();
			foreach (var (edit, field) in changed)
			{
				candidate.RemoveAll(x => x.HostPartId == edit.PartId && x.InternalPartId == field.FirstId);
				if (edit.After.Length == 0) continue;
				var values = edit.After.Split('|');
				if (values.Length == 3 && bool.TryParse(values[1], out var primary)) candidate.Add(new InternalLocation(edit.PartId, field.FirstId, primary));
			}
			foreach (var id in changed.Select(x => x.Field.FirstId).Distinct())
			{
				if (candidate.Count(x => x.InternalPartId == id && x.IsPrimary) != 1)
					errors.Add($"Internal part #{id} needs exactly one primary location in prototype #{prototypeId}.");
			}
		}
	}

	private static void ValidatePositionDependencies(FuturemudDatabaseContext db, IReadOnlyCollection<(AnatomyEdit Edit, DraftField Field)> edits, List<string> errors)
	{
		var positionEdits = edits.Where(x => x.Field.Kind == FieldKind.Position).ToList();
		foreach (var (edit, field) in positionEdits)
		{
			if (!bool.TryParse(edit.After, out var isAllowed) || isAllowed) continue;
			if (!TryGetCandidatePositions(db, edit.PrototypeId, positionEdits, out var candidatePositions) || candidatePositions.Count == 0)
			{
				errors.Add($"Prototype #{edit.PrototypeId} must retain at least one valid position.");
				continue;
			}
			var ancestorIds = GetPrototypeChain(db, edit.PrototypeId);
			var reassignedSpeeds = edits.Where(x => x.Field.Kind == FieldKind.Speed && x.Field.Name == "position-id" &&
				ParseLong(x.Edit.After, "speed position") != field.FirstId).Select(x => x.Field.FirstId).ToArray();
			var usesRemovedPosition = db.MoveSpeeds.AsNoTracking().Any(x => ancestorIds.Contains(x.BodyProtoId) &&
				x.PositionId == field.FirstId && !reassignedSpeeds.Contains(x.Id));
			if (usesRemovedPosition) errors.Add($"Cannot remove position #{field.FirstId} from prototype #{edit.PrototypeId}: an effective move speed still uses it.");
		}
		foreach (var (edit, field) in edits.Where(x => x.Field.Kind == FieldKind.Speed && x.Field.Name == "position-id"))
		{
			var positionId = ParseLong(edit.After, "speed position-id");
			if (!TryGetCandidatePositions(db, edit.PrototypeId, positionEdits, out var positions) || !positions.Contains(positionId))
				errors.Add($"Move speed #{field.FirstId} references position #{positionId}, which is not allowed on prototype #{edit.PrototypeId}.");
		}
		ValidateSpeedAliases(db, edits, errors);
	}

	private static void EnsureEffectivePart(FuturemudDatabaseContext db, long prototypeId, long partId)
	{
		var part = db.BodypartProtos.AsNoTracking().SingleOrDefault(x => x.Id == partId)
			?? throw new InvalidOperationException($"Body part #{partId} does not exist.");
		if (!IsEffectiveOwner(db, prototypeId, part.BodyId)) throw new InvalidOperationException($"Body part #{partId} is not effective on prototype #{prototypeId}.");
	}

	private static bool IsEffectiveOwner(FuturemudDatabaseContext db, long prototypeId, long ownerId)
	{
		var seen = new HashSet<long>();
		var current = prototypeId;
		while (current != 0 && seen.Add(current))
		{
			if (current == ownerId) return true;
			current = db.BodyProtos.AsNoTracking().Where(x => x.Id == current).Select(x => x.CountsAsId ?? 0).SingleOrDefault();
		}
		return false;
	}

	private static void ValidateLimbAssignments(FuturemudDatabaseContext db, IReadOnlyCollection<(AnatomyEdit Edit, DraftField Field)> edits, List<string> errors)
	{
		foreach (var group in edits.Where(x => x.Field.Kind == FieldKind.LimbMembership).GroupBy(x => x.Edit.PartId))
		{
			var memberships = db.LimbsBodypartProto.AsNoTracking().Where(x => x.BodypartProtoId == group.Key)
				.Select(x => new { x.LimbId, x.Limb.RootBodyId }).ToDictionary(x => x.LimbId, x => x.RootBodyId);
			foreach (var (edit, field) in group)
			{
				if (edit.After == "true") memberships[field.FirstId] = edit.PrototypeId;
				else memberships.Remove(field.FirstId);
			}
			var owners = memberships.Values.ToList();
			if (owners.Where((owner, index) => owners.Skip(index + 1).Any(other => IsRelatedPrototype(db, owner, other))).Any())
				errors.Add($"Part #{group.Key} would belong to two limbs on the same inheritance chain.");
		}
	}

	private static bool IsRelatedPrototype(FuturemudDatabaseContext db, long firstId, long secondId) =>
		IsEffectiveOwner(db, firstId, secondId) || IsEffectiveOwner(db, secondId, firstId);

	private static void EnsureInheritedPart(FuturemudDatabaseContext db, long prototypeId, long partId)
	{
		var part = db.BodypartProtos.AsNoTracking().SingleOrDefault(x => x.Id == partId)
			?? throw new InvalidOperationException($"Body part #{partId} does not exist.");
		if (!IsEffectiveOwner(db, prototypeId, part.BodyId)) throw new InvalidOperationException($"Body part #{partId} is not effective on prototype #{prototypeId}.");
		if (part.BodyId == prototypeId) throw new InvalidOperationException("Owned parts cannot be removed through the inherited-part exclusion operation.");
	}

	private static bool IsPositionAllowed(FuturemudDatabaseContext db, long prototypeId, long positionId)
	{
		PositionState.SetupPositions();
		if (!PositionState.States.Any(x => x.Id == positionId)) return false;
		var localPositions = db.BodyProtosPositions.AsNoTracking().Where(x => x.BodyProtoId == prototypeId).Select(x => x.Position).ToList();
		return localPositions.Count == 0 ? DefaultPositions().Contains(positionId) : localPositions.Contains((int)positionId);
	}

	private static bool TryGetCandidatePositions(FuturemudDatabaseContext db, long prototypeId,
		IReadOnlyCollection<(AnatomyEdit Edit, DraftField Field)> edits, out HashSet<long> positions)
	{
		PositionState.SetupPositions();
		positions = db.BodyProtosPositions.AsNoTracking().Where(x => x.BodyProtoId == prototypeId).Select(x => (long)x.Position).ToHashSet();
		if (positions.Count == 0) positions.UnionWith(DefaultPositions());
		foreach (var (edit, field) in edits.Where(x => x.Field.Kind == FieldKind.Position && x.Edit.PrototypeId == prototypeId))
		{
			if (!bool.TryParse(edit.After, out var allowed)) return false;
			if (allowed) positions.Add(field.FirstId);
			else positions.Remove(field.FirstId);
		}
		return true;
	}

	private static HashSet<long> GetPrototypeChain(FuturemudDatabaseContext db, long prototypeId)
	{
		var chain = new HashSet<long>();
		var current = prototypeId;
		while (current != 0 && chain.Add(current))
		{
			current = db.BodyProtos.AsNoTracking().Where(x => x.Id == current).Select(x => x.CountsAsId ?? 0).SingleOrDefault();
		}
		return chain;
	}

	private static void ValidateSpeedAliases(FuturemudDatabaseContext db, IReadOnlyCollection<(AnatomyEdit Edit, DraftField Field)> edits, List<string> errors)
	{
		foreach (var prototypeId in edits.Where(x => x.Field.Kind == FieldKind.Speed).Select(x => x.Edit.PrototypeId).Distinct())
		{
			var chain = GetPrototypeChain(db, prototypeId).ToArray();
			var speeds = db.MoveSpeeds.AsNoTracking().Where(x => chain.Contains(x.BodyProtoId)).ToList();
			var effective = new Dictionary<long, DraftSpeed>();
			var positionsSeen = new HashSet<long>();
			foreach (var ownerId in chain)
			{
				foreach (var speedGroup in speeds.Where(x => x.BodyProtoId == ownerId).GroupBy(x => x.PositionId))
				{
					if (!positionsSeen.Add(speedGroup.Key)) continue;
					foreach (var speed in speedGroup.OrderBy(x => x.Id)) effective[speed.Id] = new DraftSpeed(speed.Id, speed.PositionId, speed.Alias);
				}
			}
			foreach (var (edit, field) in edits.Where(x => x.Field.Kind == FieldKind.Speed && x.Edit.PrototypeId == prototypeId))
			{
				if (!effective.TryGetValue(field.FirstId, out var speed)) continue;
				if (field.Name == "alias") effective[field.FirstId] = speed with { Alias = edit.After };
				if (field.Name == "position-id") effective[field.FirstId] = speed with { PositionId = ParseLong(edit.After, field.Name) };
			}
			foreach (var group in effective.Values.Where(x => !string.IsNullOrWhiteSpace(x.Alias)).GroupBy(x => (x.PositionId, x.Alias), new SpeedAliasComparer()))
			{
				if (group.Count() > 1) errors.Add($"Prototype #{prototypeId} has duplicate movement alias '{group.Key.Alias}' for position #{group.Key.PositionId}.");
			}
		}
	}

	private sealed record DraftSpeed(long Id, long PositionId, string Alias);
	private sealed class SpeedAliasComparer : IEqualityComparer<(long PositionId, string Alias)>
	{
		public bool Equals((long PositionId, string Alias) x, (long PositionId, string Alias) y) => x.PositionId == y.PositionId && StringComparer.OrdinalIgnoreCase.Equals(x.Alias, y.Alias);
		public int GetHashCode((long PositionId, string Alias) obj) => HashCode.Combine(obj.PositionId, StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Alias));
	}

	private static bool IsInternalPart(BodypartProto part) => IsOrganPart(part) || IsBonePart(part);
	private static bool IsOrganPart(BodypartProto part) => part.IsOrgan != 0;
	private static bool IsBonePart(BodypartProto part) => (BodypartTypeEnum)part.BodypartType is BodypartTypeEnum.Bone or BodypartTypeEnum.NonImmobilisingBone or BodypartTypeEnum.MinorBone or BodypartTypeEnum.MinorNonImobilisingBone;
	private static HashSet<long> DefaultPositions() => new()
	{
		PositionStanding.Instance.Id, PositionSitting.Instance.Id, PositionKneeling.Instance.Id, PositionLounging.Instance.Id,
		PositionLyingDown.Instance.Id, PositionProne.Instance.Id, PositionProstrate.Instance.Id, PositionSprawled.Instance.Id,
		PositionStandingAttention.Instance.Id, PositionStandingEasy.Instance.Id, PositionLeaning.Instance.Id,
		PositionSquatting.Instance.Id, PositionFlying.Instance.Id, PositionSwimming.Instance.Id, PositionClimbing.Instance.Id,
		PositionFloatingInZeroGravity.Instance.Id
	};

	private static int GetPrototypeInt(BodyProto proto, string name) => name switch
	{
		"minimum-legs-to-stand" => proto.MinimumLegsToStand,
		"minimum-wings-to-fly" => proto.MinimumWingsToFly,
		_ => throw new ArgumentException($"Unsupported prototype field '{name}'.")
	};
	private static void SetPrototypeInt(BodyProto proto, string name, int value)
	{
		if (name == "minimum-legs-to-stand") proto.MinimumLegsToStand = value;
		else if (name == "minimum-wings-to-fly") proto.MinimumWingsToFly = value;
		else throw new ArgumentException($"Unsupported prototype field '{name}'.");
	}
	private static string ReadSpeed(MoveSpeed speed, string name) => name switch
	{
		"alias" => speed.Alias ?? "",
		"first-person-verb" => speed.FirstPersonVerb ?? "",
		"third-person-verb" => speed.ThirdPersonVerb ?? "",
		"present-participle" => speed.PresentParticiple ?? "",
		"multiplier" => speed.Multiplier.ToString("R", Invariant),
		"stamina-multiplier" => speed.StaminaMultiplier.ToString("R", Invariant),
		"position-id" => speed.PositionId.ToString(Invariant),
		_ => throw new ArgumentException($"Unsupported speed field '{name}'.")
	};
	private static void WriteSpeed(MoveSpeed speed, string name, string value)
	{
		switch (name)
		{
			case "alias": speed.Alias = value; break;
			case "first-person-verb": speed.FirstPersonVerb = value; break;
			case "third-person-verb": speed.ThirdPersonVerb = value; break;
			case "present-participle": speed.PresentParticiple = value; break;
			case "multiplier": speed.Multiplier = double.Parse(value, Invariant); break;
			case "stamina-multiplier": speed.StaminaMultiplier = double.Parse(value, Invariant); break;
			case "position-id": speed.PositionId = ParseLong(value, name); break;
		}
	}

	private static long ParseLong(string value, string field) => long.TryParse(value, NumberStyles.Integer, Invariant, out var result)
		&& result.ToString(Invariant) == value ? result : throw new ArgumentException($"Field '{field}' requires a canonical invariant integer value.");
	private static long ParsePositiveLong(string value, string field)
	{
		var result = ParseLong(value, field);
		if (result <= 0) throw new ArgumentException($"Field '{field}' requires a positive identifier.");
		if (result.ToString(Invariant) != value)
			throw new ArgumentException($"Use {result.ToString(Invariant)} as the identifier in '{field}'.");
		return result;
	}
	private static bool ParseBool(string value, string field) => value switch
	{
		"true" => true,
		"false" => false,
		_ => throw new ArgumentException($"Field '{field}' requires lowercase true or false.")
	};

	private enum FieldKind { Upstream, Exclude, PrototypeInt, Position, Speed, InternalLocation, BoneProtection, LimbMembership, LimbSpinalPart }
	private sealed record DraftField(FieldKind Kind, string Name, long FirstId = 0);
	private sealed record UpstreamLink(long Child, long Parent);
	private sealed record PartOwner(long Id, long OwnerId);
	private sealed record InternalLocation(long HostPartId, long InternalPartId, bool IsPrimary);
	private sealed class EditKeyComparer : IEqualityComparer<(long PrototypeId, long PartId, string Field)>
	{
		public static readonly EditKeyComparer Instance = new();
		public bool Equals((long PrototypeId, long PartId, string Field) x, (long PrototypeId, long PartId, string Field) y) => x.PrototypeId == y.PrototypeId && x.PartId == y.PartId && StringComparer.Ordinal.Equals(x.Field, y.Field);
		public int GetHashCode((long PrototypeId, long PartId, string Field) obj) => HashCode.Combine(obj.PrototypeId, obj.PartId, StringComparer.Ordinal.GetHashCode(obj.Field));
	}
}
