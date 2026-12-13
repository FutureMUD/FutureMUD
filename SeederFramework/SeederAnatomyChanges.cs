using System;
using System.Collections.Generic;
using CultureInfo = System.Globalization.CultureInfo;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MudSharp.Body.AnatomyPackages;
using MudSharp.Database;
using MudSharp.Models;

namespace DatabaseSeeder;

/// <summary>Captures the stock anatomy roots and converts safe EF row changes into anatomy drafts.</summary>
internal sealed class SeederAnatomyChanges
{
	private readonly HashSet<long> _protectedPrototypes;
	private readonly HashSet<long> _protectedParts;
	private readonly HashSet<long> _protectedLimbs;
	private readonly Dictionary<long, long> _raceBodies;

	private SeederAnatomyChanges(HashSet<long> prototypes, HashSet<long> parts, HashSet<long> limbs, Dictionary<long, long> raceBodies)
	{
		_protectedPrototypes = prototypes;
		_protectedParts = parts;
		_protectedLimbs = limbs;
		_raceBodies = raceBodies;
	}

	internal static SeederAnatomyChanges Capture(FuturemudDatabaseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var raceBodies = context.Races.AsNoTracking().Select(x => new { x.Id, x.BaseBodyId }).ToDictionary(x => x.Id, x => x.BaseBodyId);
		var prototypes = context.Bodies.AsNoTracking().Select(x => x.BodyPrototypeId).Distinct().ToHashSet();
		prototypes.UnionWith(raceBodies.Values);
		if (prototypes.Count == 0) return new SeederAnatomyChanges([], [], [], raceBodies);
		// A race or an anatomy merit can borrow a part outside its ordinary prototype family.
		var grantedParts = new HashSet<long>(context.RacesAdditionalBodyparts.AsNoTracking().Select(x => x.BodypartId).Distinct());
		foreach (var definition in context.Merits.AsNoTracking().Where(x => x.Type == "Additional Bodyparts").Select(x => x.Definition))
		{
			try
			{
				var root = XElement.Parse(definition);
				foreach (var attribute in root.Descendants().Attributes("bodypart"))
				{
					if (!long.TryParse(attribute.Value, out var id) || id <= 0) throw new FormatException();
					grantedParts.Add(id);
				}
			}
			catch (Exception error) when (error is XmlException or FormatException or ArgumentException)
			{
				// A malformed grant cannot identify a safe subset of the existing anatomy.
				prototypes.UnionWith(context.BodyProtos.AsNoTracking().Select(x => x.Id));
				break;
			}
		}
		if (grantedParts.Count > 0)
			prototypes.UnionWith(context.BodypartProtos.AsNoTracking().Where(x => grantedParts.Contains(x.Id)).Select(x => x.BodyId).Distinct());
		var parents = context.BodyProtos.AsNoTracking().Select(x => new { x.Id, x.CountsAsId }).ToDictionary(x => x.Id, x => x.CountsAsId);
		var queue = new Queue<long>(prototypes);
		while (queue.Count > 0)
		{
			var id = queue.Dequeue();
			if (parents.TryGetValue(id, out var parent) && parent.HasValue && prototypes.Add(parent.Value)) queue.Enqueue(parent.Value);
		}
		var parts = context.BodypartProtos.AsNoTracking().Where(x => prototypes.Contains(x.BodyId)).Select(x => x.Id).ToHashSet();
		var limbs = context.Limbs.AsNoTracking().Where(x => prototypes.Contains(x.RootBodyId)).Select(x => x.Id).ToHashSet();
		return new SeederAnatomyChanges(prototypes, parts, limbs, raceBodies);
	}

	internal IReadOnlyList<AnatomyEdit> Inspect(FuturemudDatabaseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		if (_protectedPrototypes.Count == 0) return [];
		if (!context.ChangeTracker.AutoDetectChangesEnabled) context.ChangeTracker.DetectChanges();
		var edits = new List<AnatomyEdit>();
		foreach (var entry in context.ChangeTracker.Entries().Where(x => x.State is EntityState.Added or EntityState.Modified or EntityState.Deleted))
		{
			var type = entry.Metadata.ClrType;
			if (type == typeof(BodyProto)) InspectPrototype(entry, edits);
			else if (type == typeof(BodypartProto)) InspectPart(entry, edits);
			else if (type == typeof(Limb)) InspectLimb(entry);
			else if (type == typeof(WearableSizeParameterRule) && entry.State != EntityState.Added)
			{
				var id = Long(entry, "Id");
				var owner = context.BodyProtos.AsNoTracking().Where(b => _protectedPrototypes.Contains(b.Id) && b.WearSizeParameterId == id).Select(b => b.Id).FirstOrDefault();
				if (owner != 0) Block(owner, "wearable size rule", "shared definition");
			}
			else if (type == typeof(Race)) InspectRace(entry);
			else if (type == typeof(RacesAdditionalBodyparts)) InspectRaceGrant(entry);
			else if (type == typeof(BodypartProtoBodypartProtoUpstream)) InspectUpstream(entry, edits);
			else if (type == typeof(BodyProtosAdditionalBodyparts)) InspectAdditional(entry, edits);
			else if (type == typeof(BodyProtosPositions)) InspectPosition(entry);
			else if (type == typeof(BodypartInternalInfos) || type == typeof(BoneOrganCoverage) ||
			         type == typeof(BodypartProtoAlignmentHits) || type == typeof(BodypartProtoOrientationHits) ||
			         type == typeof(LimbBodypartProto) || type == typeof(LimbsSpinalPart))
				InspectRelated(entry, edits);
			else
				InspectUnknownRelated(entry);
		}
		// Reparenting can track the replacement before the removed link. Merge old -> none -> new.
		return edits.Count <= 1 ? edits : edits.OrderBy(e => e.Field == "upstream" && e.After == "0" ? 0 : 1).ToArray();
	}

	private void InspectPrototype(EntityEntry entry, List<AnatomyEdit> edits)
	{
		var id = Long(entry, "Id");
		if (!_protectedPrototypes.Contains(id)) return;
		if (entry.State != EntityState.Modified) Block(id, "prototype", "structural row deletion or insertion");
		Map(entry, id, 0, edits, new Dictionary<string, string> { ["WearSizeParameterId"] = "wearsize", ["MinimumLegsToStand"] = "minimum-legs-to-stand", ["MinimumWingsToFly"] = "minimum-wings-to-fly" });
		foreach (var property in entry.Properties.Where(x => x.IsModified))
			if (property.Metadata.Name is not ("MinimumLegsToStand" or "MinimumWingsToFly" or "WearSizeParameterId")) Block(id, "prototype", property.Metadata.Name);
	}

	private void InspectRace(EntityEntry entry)
	{
		if (!_raceBodies.TryGetValue(Long(entry, "Id"), out var owner)) return;
		if (entry.State == EntityState.Deleted || entry.Property("BaseBodyId").IsModified || entry.Property("ParentRaceId").IsModified)
			Block(owner, "race", "base-body identity or deletion");
	}

	private void InspectRaceGrant(EntityEntry entry)
	{
		var raceId = Long(entry, "RaceId", entry.State == EntityState.Deleted);
		if (_raceBodies.TryGetValue(raceId, out var owner)) Block(owner, "race grant", "additional-bodypart grant source");
	}

	private void InspectPart(EntityEntry entry, List<AnatomyEdit> edits)
	{
		var id = Long(entry, "Id");
		var oldOwner = Long(entry, "BodyId", old: true);
		var newOwner = Long(entry, "BodyId");

		var protectedRow = _protectedParts.Contains(id) || _protectedPrototypes.Contains(oldOwner) || _protectedPrototypes.Contains(newOwner);
		if (!protectedRow) return;
		if (entry.State is EntityState.Added or EntityState.Deleted) Block(_protectedPrototypes.Contains(newOwner) ? newOwner : oldOwner, "bodypart", "structural row insertion or deletion");
		if (oldOwner != newOwner) Block(oldOwner, "bodypart", "owner");
		if (entry.Property("BodypartType").IsModified &&
		    (Convert.ToInt32(entry.Property("BodypartType").OriginalValue, CultureInfo.InvariantCulture) is < 0 or > 3 ||
		     Convert.ToInt32(entry.Property("BodypartType").CurrentValue, CultureInfo.InvariantCulture) is < 0 or > 3))
			Block(_protectedPrototypes.Contains(oldOwner) ? oldOwner : newOwner, "bodypart", "part-type");
		var proto = _protectedPrototypes.Contains(oldOwner) ? oldOwner : newOwner;
		var map = new Dictionary<string, string>
		{
			["BodypartShapeId"] = "shape", ["Description"] = "description", ["BodypartType"] = "part-type"
		};
		if (entry.Property("IsCore").IsModified)
		{
			if (HasRoleLink(entry, id)) Block(proto, "bodypart", "role (IsCore changed with an additional-bodypart role link)");
			edits.Add(new AnatomyEdit(proto, id, "role", entry.Property("IsCore").OriginalValue is true ? "core" : "extra", entry.Property("IsCore").CurrentValue is true ? "core" : "extra"));
		}
		Map(entry, proto, id, edits, map);
	}

	private void InspectLimb(EntityEntry entry)
	{
		var id = Long(entry, "Id");
		var oldOwner = Long(entry, "RootBodyId", true);
		var newOwner = Long(entry, "RootBodyId");
		if (!_protectedLimbs.Contains(id) && !_protectedPrototypes.Contains(oldOwner) && !_protectedPrototypes.Contains(newOwner)) return;
		if (entry.State != EntityState.Modified) Block(_protectedPrototypes.Contains(newOwner) ? newOwner : oldOwner, "limb", "structural row insertion or deletion");
		if (oldOwner != newOwner) Block(oldOwner, "limb", "owner");
		var proto = _protectedPrototypes.Contains(oldOwner) ? oldOwner : newOwner;
		Block(proto, "limb", "limb metadata is not representable as an anatomy edit");
	}

	private void InspectUpstream(EntityEntry entry, List<AnatomyEdit> edits)
	{
		var child = Long(entry, "Child", entry.State == EntityState.Deleted);
		var parent = Long(entry, "Parent", entry.State == EntityState.Deleted);
		if (!_protectedParts.Contains(child)) return;
		if (entry.State == EntityState.Modified) Block(0, "upstream", "key mutation");
		var part = GetPartOwner(entry, child);
		if (part.Owner <= 0 || child <= 0 || parent <= 0) Block(part.Owner, "upstream", "generated endpoint");
		if (entry.State == EntityState.Deleted) edits.Add(new AnatomyEdit(part.Owner, child, "upstream", parent.ToString(CultureInfo.InvariantCulture), "0"));
		else edits.Add(new AnatomyEdit(part.Owner, child, "upstream", "0", parent.ToString(CultureInfo.InvariantCulture)));
	}

	private void InspectAdditional(EntityEntry entry, List<AnatomyEdit> edits)
	{
		var proto = Long(entry, "BodyProtoId", entry.State == EntityState.Deleted);
		var part = Long(entry, "BodypartId", entry.State == EntityState.Deleted);
		if (!_protectedPrototypes.Contains(proto) && !_protectedParts.Contains(part)) return;
		if (!_protectedPrototypes.Contains(proto) && entry.State == EntityState.Added) return;
		if (entry.State == EntityState.Modified) Block(proto, "additional-bodypart", "role link mutation");
		if (entry.Context.ChangeTracker.Entries<BodyProtosAdditionalBodyparts>().Count(x => Long(x, "BodypartId", x.State == EntityState.Deleted) == part && x.State is EntityState.Added or EntityState.Deleted) > 1)
			Block(proto, "bodypart", "multiple role-link changes cannot be encoded as one role edit");
		var usageValue = (entry.State == EntityState.Deleted ? entry.Property("Usage").OriginalValue : entry.Property("Usage").CurrentValue)?.ToString();
		if (usageValue == "remove")
		{
			edits.Add(new AnatomyEdit(proto, part, "exclude", entry.State == EntityState.Added ? "false" : "true", entry.State == EntityState.Added ? "true" : "false"));
			return;
		}
		if (OwnerOf(entry, part) != proto) Block(proto, "bodypart", "inherited role link");
		if (IsCore(entry, part))
			Block(proto, "bodypart", "role link conflicts with core role");
		var usage = usageValue;
		if (usage is not ("male" or "female")) Block(proto, "bodypart", "unsupported additional-bodypart usage");
		var rolePart = entry.Context.Set<BodypartProto>().AsNoTracking().Single(x => x.Id == part);
		var oldRoles = entry.Context.Set<BodyProtosAdditionalBodyparts>().AsNoTracking().Where(x => x.BodyProtoId == proto && x.BodypartId == part).Select(x => x.Usage).ToList();
		if (oldRoles.Count > 1 || oldRoles.Any(x => x is not ("male" or "female"))) Block(proto, "bodypart", "conflicting baseline role links");
		var before = rolePart.IsCore ? "core" : oldRoles.FirstOrDefault() ?? "extra";
		var after = entry.State == EntityState.Deleted ? "extra" : usage!;
		edits.Add(new AnatomyEdit(proto, part, "role", before, after));
	}

	private void InspectPosition(EntityEntry entry)
	{
		var proto = Long(entry, "BodyProtoId", entry.State == EntityState.Deleted);
		if (!_protectedPrototypes.Contains(proto)) return;
		Block(proto, "position", "position membership cannot be safely normalized without runtime position definitions");
	}

	private void InspectRelated(EntityEntry entry, List<AnatomyEdit> edits)
	{
		if (entry.State == EntityState.Modified && entry.Metadata.FindPrimaryKey()!.Properties.Any(p => entry.Property(p.Name).IsModified))
			Block(0, entry.Metadata.ClrType.Name, "structural key mutation");
		if (entry.Metadata.ClrType == typeof(BodypartInternalInfos))
		{
			var host = Long(entry, "BodypartProtoId", entry.State == EntityState.Deleted);
			var inside = Long(entry, "InternalPartId", entry.State == EntityState.Deleted);
			if (!_protectedParts.Contains(host) && !_protectedParts.Contains(inside)) return;
			var owner = OwnerOf(entry, host);
			var before = entry.State == EntityState.Added ? "" : InternalValue(entry, true);
			var after = entry.State == EntityState.Deleted ? "" : InternalValue(entry, false);
			edits.Add(new AnatomyEdit(owner, host, $"internal-location:{inside}", before, after));
			return;
		}
		if (entry.Metadata.ClrType == typeof(BoneOrganCoverage))
		{
			var bone = Long(entry, "BoneId", entry.State == EntityState.Deleted);
			var organ = Long(entry, "OrganId", entry.State == EntityState.Deleted);
			if (!_protectedParts.Contains(bone) && !_protectedParts.Contains(organ)) return;
			var before = entry.State == EntityState.Added ? "" : Normalize(entry.Property("CoverageChance").OriginalValue);
			var after = entry.State == EntityState.Deleted ? "" : Normalize(entry.Property("CoverageChance").CurrentValue);
			edits.Add(new AnatomyEdit(OwnerOf(entry, bone), bone, $"bone-protection:{organ}", before, after));
			return;
		}
		if (entry.Metadata.ClrType == typeof(LimbBodypartProto) || entry.Metadata.ClrType == typeof(LimbsSpinalPart))
		{
			var part = Long(entry, "BodypartProtoId", entry.State == EntityState.Deleted);
			var limbId = Long(entry, "LimbId", entry.State == EntityState.Deleted);
			if (!_protectedLimbs.Contains(limbId)) return;
			var owner = entry.Context.Set<Limb>().AsNoTracking().Where(x => x.Id == limbId).Select(x => x.RootBodyId).SingleOrDefault();
			// Each body intersects a limb's membership with its own effective parts. Horns
			// belonging only to a new subtype can join its inherited head without changing the parent.
			if (entry.State == EntityState.Added && entry.Entity is LimbBodypartProto && !_protectedParts.Contains(part))
			{
				var partOwner = OwnerOf(entry, part);
				if (!_protectedPrototypes.Contains(partOwner) && IsDescendant(entry, partOwner, owner)) return;
			}
			var before = entry.State == EntityState.Added ? "false" : "true";
			var after = entry.State == EntityState.Deleted ? "false" : "true";
			var field = entry.Metadata.ClrType == typeof(LimbBodypartProto) ? "limb-membership" : "limb-spinal-part";
			edits.Add(new AnatomyEdit(owner, part, $"{field}:{limbId}", before, after));
			return;
		}
		if (_protectedParts.Contains(Long(entry, "BodypartProtoId")) || _protectedParts.Contains(Long(entry, "BodypartProtoId", true)))
			Block(0, entry.Metadata.ClrType.Name, "linked structural row changes are not representable");
	}

	private static bool IsDescendant(EntityEntry entry, long candidate, long ancestor)
	{
		var visited = new HashSet<long>();
		while (visited.Add(candidate) && entry.Context.Set<BodyProto>().Find(candidate)?.CountsAsId is long parent)
		{
			if (parent == ancestor) return true;
			candidate = parent;
		}
		return false;
	}

	private static string InternalValue(EntityEntry entry, bool old) => string.Join("|",
		Normalize(old ? entry.Property("HitChance").OriginalValue : entry.Property("HitChance").CurrentValue),
		Normalize(old ? entry.Property("IsPrimaryOrganLocation").OriginalValue : entry.Property("IsPrimaryOrganLocation").CurrentValue),
		Normalize(old ? entry.Property("ProximityGroup").OriginalValue : entry.Property("ProximityGroup").CurrentValue));

	private static bool HasRoleLink(EntityEntry entry, long part) =>
		entry.Context.Set<BodyProtosAdditionalBodyparts>().Local.Any(x => x.BodypartId == part) ||
		entry.Context.Set<BodyProtosAdditionalBodyparts>().AsNoTracking().Any(x => x.BodypartId == part);

	private static bool IsCore(EntityEntry entry, long part) =>
		entry.Context.Set<BodypartProto>().Local.FirstOrDefault(x => x.Id == part)?.IsCore ??
		entry.Context.Set<BodypartProto>().AsNoTracking().Where(x => x.Id == part).Select(x => x.IsCore).SingleOrDefault();

	private void InspectUnknownRelated(EntityEntry entry)
	{
		var name = entry.Metadata.ClrType.Name;
		if (name.StartsWith("BodypartGroupDescriber", StringComparison.Ordinal)) return;
		if (!(name.StartsWith("Bodypart", StringComparison.Ordinal) || name.StartsWith("Limb", StringComparison.Ordinal) ||
		      name.StartsWith("MoveSpeed", StringComparison.Ordinal))) return;
		foreach (var foreignKey in entry.Metadata.GetForeignKeys())
		{
			var principal = foreignKey.PrincipalEntityType.ClrType;
			foreach (var property in foreignKey.Properties)
			{
				var values = new[] { entry.Property(property.Name).CurrentValue, entry.Property(property.Name).OriginalValue }.OfType<long>();
				if (principal == typeof(BodypartProto))
				{
					var part = values.FirstOrDefault(_protectedParts.Contains);
					if (part != 0) Block(OwnerOf(entry, part), entry.Metadata.ClrType.Name, property.Name);
				}
				else if (principal == typeof(BodyProto))
				{
					var prototype = values.FirstOrDefault(_protectedPrototypes.Contains);
					if (prototype != 0) Block(prototype, entry.Metadata.ClrType.Name, property.Name);
				}
				else if (principal == typeof(Limb) && values.Any(_protectedLimbs.Contains))
					Block(0, entry.Metadata.ClrType.Name, property.Name);
			}
		}
	}

	private long OwnerOf(EntityEntry entry, long partId) => entry.Context.Set<BodypartProto>().Local.FirstOrDefault(x => x.Id == partId)?.BodyId
		?? entry.Context.Set<BodypartProto>().AsNoTracking().Where(x => x.Id == partId).Select(x => x.BodyId).SingleOrDefault();

	private static (long Owner, long Id) GetPartOwner(EntityEntry entry, long partId)
	{
		var part = entry.Context.Set<BodypartProto>().Local.FirstOrDefault(x => x.Id == partId);
		if (part is null) part = entry.Context.Set<BodypartProto>().AsNoTracking().SingleOrDefault(x => x.Id == partId);
		return (part?.BodyId ?? 0, partId);
	}

	private static void Map(EntityEntry entry, long proto, long part, List<AnatomyEdit> edits, IReadOnlyDictionary<string, string> fields)
	{
		foreach (var property in entry.Properties.Where(x => x.IsModified))
		{
			if (property.Metadata.Name is "Id" or "BodyId" or "IsCore") continue;
			// This switch only selects the wording of a severance echo. It changes no attachment.
			if (entry.Entity is BodypartProto && property.Metadata.Name == nameof(BodypartProto.UseLimbSeverDescription)) continue;
			if (!fields.TryGetValue(property.Metadata.Name, out var field)) Block(proto, "anatomy", property.Metadata.Name);
			edits.Add(new AnatomyEdit(proto, part, field, Normalize(property.OriginalValue), Normalize(property.CurrentValue)));
		}
	}

	private static string Normalize(object? value) => value switch
	{
		null => "",
		bool b => b ? "true" : "false",
		double d => d.ToString("R", CultureInfo.InvariantCulture),
		IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
		_ => value.ToString() ?? ""
	};
	private static long Long(EntityEntry entry, string property, bool old = false) => Convert.ToInt64(old ? entry.Property(property).OriginalValue : entry.Property(property).CurrentValue, CultureInfo.InvariantCulture);
	[System.Diagnostics.CodeAnalysis.DoesNotReturn]
	private static void Block(long prototype, string type, string field) => throw new InvalidOperationException($"Cannot safely encode anatomy change on prototype #{prototype} ({type}, field '{field}').");
}
