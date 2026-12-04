#nullable enable

using System.Text.Json;
using MudSharp.Body.Implementations;
using MudSharp.Body.PartProtos;
using MudSharp.Body.Position;
using MudSharp.Database;
using MudSharp.Models;

namespace MudSharp.Body.AnatomyPackages;

internal static class AnatomyNewDefinitions
{
	internal sealed record NewPart(long Template, string Name, long Parent);
	internal sealed record NewSpeed(string Name, long Position, double Rate, double Stamina, string First, string Third, string Participle);
	internal sealed record NewLimb(string Name, LimbType Type, long Root, long[] Members, long[] Spine, double Damage, double Pain);
	internal static bool Handles(string field) => field is "create-part" or "create-speed" or "create-limb";

	private static T Spec<T>(AnatomyEdit e) => JsonSerializer.Deserialize<T>(e.After) ?? throw new ArgumentException($"Missing {e.Field} definition.");
	internal static long[] Dependencies(FuturemudDatabaseContext db, List<AnatomyEdit> edits)
	{
		var templates = edits.Where(e => e.Field == "create-part").Select(e => Spec<NewPart>(e).Template).Distinct().ToArray();
		return edits.Select(x => x.PrototypeId).Concat(db.BodypartProtos.Where(x => templates.Contains(x.Id)).Select(x => x.BodyId)).Distinct().ToArray();
	}
	internal static bool TargetsDraftParent(AnatomyEdit edit) =>
		edit.Field == "upstream" && long.TryParse(edit.After, out var key) && key < 0;

	// Collapse new-to-new links when validating cycles in the published-ID portion of the graph.
	// At apply time the actual new parents have durable IDs and the complete graph is validated again.
	internal static List<AnatomyEdit> ResolveDraftParents(FuturemudDatabaseContext db, List<AnatomyEdit> graph,
		IReadOnlyList<AnatomyEdit> all, List<string> errors)
	{
		var definitions = all.Where(e => e.Field == "create-part").ToDictionary(e => e.PartId);
		return graph.Select(edit =>
		{
			if (!TargetsDraftParent(edit)) return edit;
			var parent = long.Parse(edit.After, System.Globalization.CultureInfo.InvariantCulture);
			var seen = new HashSet<long>();
			while (parent < 0)
			{
				if (!seen.Add(parent) || !definitions.TryGetValue(parent, out var entry) || entry.PrototypeId != edit.PrototypeId)
				{
					errors.Add($"Part #{edit.PartId} needs a valid draft attachment on prototype #{edit.PrototypeId}.");
					break;
				}
				var spec = Spec<NewPart>(entry);
				var template = db.BodypartProtos.Find(spec.Template);
				if (template is null || template.IsOrgan != 0 || ((BodypartTypeEnum)template.BodypartType).IsBone())
				{
					errors.Add($"Draft attachment #{parent} must be an external part.");
					break;
				}
				parent = spec.Parent;
			}
			return edit with { After = Math.Max(0, parent).ToString(System.Globalization.CultureInfo.InvariantCulture) };
		}).ToList();
	}

	internal static List<string> Validate(FuturemudDatabaseContext db, IReadOnlyList<AnatomyEdit> all)
	{
		var fresh = all.Where(e => Handles(e.Field)).ToList();
		var errors = new List<string>();
		if (fresh.Count == 0) return errors;
		PositionState.SetupPositions();
		if (fresh.Any(e => e.PartId >= 0 || e.Before.Length != 0) || fresh.GroupBy(e => e.PartId).Any(g => g.Count() > 1))
			return ["Each new definition needs a distinct negative package-local ID."];
		var parents = db.BodyProtos.ToDictionary(x => x.Id, x => x.CountsAsId);
		HashSet<long> Lineage(long id)
		{
			var result = new HashSet<long>();
			while (result.Add(id) && parents.TryGetValue(id, out var parent) && parent.HasValue) id = parent.Value;
			return result;
		}
		var parts = db.BodypartProtos.Select(x => new { x.Id, x.BodyId, x.Name, x.BodypartType, x.CountAsId }).ToDictionary(x => x.Id);
		var newParts = fresh.Where(x => x.Field == "create-part").ToDictionary(x => x.PartId, x => (Edit: x, Spec: Spec<NewPart>(x)));
		foreach (var group in fresh.GroupBy(e => e.PrototypeId))
		{
			if (!parents.ContainsKey(group.Key)) { errors.Add($"Prototype #{group.Key} no longer exists."); continue; }
			var lineage = Lineage(group.Key);
			var family = parents.Keys.Where(id => Lineage(id).Contains(group.Key) || lineage.Contains(id)).ToArray();
			if (fresh.Any(e => e.PrototypeId != group.Key && family.Contains(e.PrototypeId)))
				errors.Add("Create new definitions on one generation of an inheritance chain at a time.");
			var removals = db.BodyProtosAdditionalBodyparts.Where(x => lineage.Contains(x.BodyProtoId) && x.Usage == "remove")
				.Select(x => new { x.BodyProtoId, x.BodypartId }).AsEnumerable().Select(x => (x.BodyProtoId, x.BodypartId)).ToHashSet();
			foreach (var edit in all.Where(e => e.Field == "exclude" && lineage.Contains(e.PrototypeId)))
			{
				if (edit.After == "true") removals.Add((edit.PrototypeId, edit.PartId));
				else removals.Remove((edit.PrototypeId, edit.PartId));
			}
			var excluded = removals.Select(x => x.BodypartId).ToHashSet();
			excluded.UnionWith(parts.Values.Where(p => p.CountAsId.HasValue && excluded.Contains(p.CountAsId.Value)).Select(p => p.Id).ToArray());
			var upstream = db.BodypartProtoBodypartProtoUpstream.Select(x => new { x.Child, x.Parent }).AsEnumerable()
				.Select(x => (x.Child, x.Parent)).ToList();
			foreach (var edit in all.Where(e => e.Field == "upstream"))
			{
				upstream.RemoveAll(x => x.Child == edit.PartId);
				if (long.TryParse(edit.After, out var parent) && parent > 0) upstream.Add((edit.PartId, parent));
			}
			var children = upstream.ToLookup(x => x.Parent, x => x.Child);
			var queue = new Queue<long>(excluded);
			while (queue.TryDequeue(out var root))
				foreach (var child in children[root].Where(excluded.Add)) queue.Enqueue(child);

			bool Available(long id) => id < 0 ? newParts.TryGetValue(id, out var p) && p.Edit.PrototypeId == group.Key :
				parts.TryGetValue(id, out var part) && lineage.Contains(part.BodyId) && !excluded.Contains(id);
			BodypartTypeEnum Type(long id) => (BodypartTypeEnum)parts[id < 0 ? newParts[id].Spec.Template : id].BodypartType;
			bool HasType(long id) => Available(id) && (id > 0 || parts.ContainsKey(newParts[id].Spec.Template));
			var partNames = parts.Values.Where(x => family.Contains(x.BodyId)).Select(x => x.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
			var limbNames = db.Limbs.Where(x => family.Contains(x.RootBodyId)).Select(x => x.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
			var memberIds = new HashSet<long>();
			var speedNames = new HashSet<(long, string)>();
			foreach (var speed in db.MoveSpeeds.Where(x => family.Contains(x.BodyProtoId)).Select(x => new { x.Id, x.PositionId, x.Alias }))
			{
				var alias = all.FirstOrDefault(e => e.Field == $"speed:{speed.Id}:alias")?.After ?? speed.Alias;
				var positionEdit = all.FirstOrDefault(e => e.Field == $"speed:{speed.Id}:position-id");
				var position = positionEdit is not null && long.TryParse(positionEdit.After, out var proposed) ? proposed : speed.PositionId;
				speedNames.Add((position, alias.ToLowerInvariant()));
			}
			foreach (var edit in group)
			{
				switch (edit.Field)
				{
					case "create-part":
						var spec = newParts[edit.PartId].Spec;
						if (!parts.ContainsKey(spec.Template) || !GoodName(spec.Name) || !partNames.Add(spec.Name))
							errors.Add($"Part {edit.PartId} needs an existing template and a unique name in the affected inheritance tree.");
						if (spec.Parent != 0 && (!HasType(spec.Parent) || Type(spec.Parent).IsOrgan() || Type(spec.Parent).IsBone()))
							errors.Add($"Part {edit.PartId} needs an available external attachment or host.");
						if (parts.ContainsKey(spec.Template) && (Type(edit.PartId).IsOrgan() || Type(edit.PartId).IsBone()) && spec.Parent == 0)
							errors.Add($"Supply an external host for the new internal part {edit.PartId}.");
						if (parts.ContainsKey(spec.Template) && (Type(edit.PartId).IsOrgan() || Type(edit.PartId).IsBone()) &&
						    spec.Parent > 0 && parts.TryGetValue(spec.Parent, out var host) && host.BodyId != group.Key)
							errors.Add("A new internal part requires a host on its owning prototype.");
						var seen = new HashSet<long> { edit.PartId };
						var next = spec.Parent;
						while (newParts.TryGetValue(next, out var parent))
						{
							if (!seen.Add(next)) { errors.Add($"The new parts form an attachment cycle at {next}."); break; }
							next = parent.Spec.Parent;
						}
						break;
					case "create-limb":
						var limb = Spec<NewLimb>(edit);
						if (!GoodName(limb.Name) || !limbNames.Add(limb.Name) || !Enum.IsDefined(limb.Type) ||
						    !double.IsFinite(limb.Damage) || !double.IsFinite(limb.Pain) || limb.Damage <= 0 || limb.Pain <= 0 ||
						    limb.Members is null || limb.Spine is null || !limb.Members.Contains(limb.Root))
						{ errors.Add($"Limb {edit.PartId} needs a unique name, a root in its member list and positive damage and pain multipliers."); break; }
						foreach (var member in limb.Members)
						{
							if (!HasType(member) || Type(member).IsOrgan() || Type(member).IsBone() || !memberIds.Add(member))
								errors.Add($"Invalid or duplicate limb member {member}.");
							if (member > 0 && db.LimbsBodypartProto.Any(x => x.BodypartProtoId == member && family.Contains(x.Limb.RootBodyId)))
								errors.Add($"Part #{member} already has an explicit limb assignment.");
							if (member > 0 && db.Bodies.Any(x => family.Contains(x.BodyPrototypeId)))
								errors.Add($"Use a new part for limb member {member} on occupied anatomy. Moving an existing part to another limb needs a separate membership impact check.");
						}
						if (limb.Spine.Any(id => !HasType(id) || Type(id) != BodypartTypeEnum.Spine)) errors.Add("Choose spinal parts available to this prototype.");
						break;
					case "create-speed":
						var speed = Spec<NewSpeed>(edit);
						var pos = PositionState.GetState(speed.Position);
						bool allowed = speed.Position > 0 && AnatomyDraft.Read(db, group.Key, 0, $"position:{speed.Position}") == "true";
						var staged = all.SingleOrDefault(e => e.PrototypeId == group.Key && e.Field == $"position:{speed.Position}");
						if (staged is not null) allowed = staged.After == "true";
						if (!allowed || pos.Id != speed.Position || !GoodName(speed.Name) || !speedNames.Add((speed.Position, speed.Name.ToLowerInvariant())) ||
						    !double.IsFinite(speed.Rate) || !double.IsFinite(speed.Stamina) || speed.Rate < 0 || speed.Stamina < 0 ||
						    new[] { speed.First, speed.Third, speed.Participle }.Any(x => !GoodName(x)))
							errors.Add($"Speed {edit.PartId} needs a unique alias, allowed position, movement wording and non-negative finite rates.");
						break;
				}
			}
		}
		return errors;
	}

	private static bool GoodName(string? text) => !string.IsNullOrWhiteSpace(text) && text.Length <= 100;

	internal static Dictionary<long, BodypartProto> Apply(FuturemudDatabaseContext db, IReadOnlyList<AnatomyEdit> edits)
	{
		var newParts = new Dictionary<long, BodypartProto>();
		foreach (var edit in edits.Where(e => e.Field == "create-part"))
		{
			var spec = Spec<NewPart>(edit);
			var row = BodyPrototype.CopyPartDefinition(db, db.BodypartProtos.Find(spec.Template)!, edit.PrototypeId, spec.Name);
			db.BodypartProtos.Add(row);
			newParts.Add(edit.PartId, row);
		}
		BodypartProto Part(long id) => id < 0 ? newParts[id] : db.BodypartProtos.Find(id)!;
		foreach (var edit in edits.Where(e => Handles(e.Field)))
		{
			switch (edit.Field)
			{
				case "create-part":
					var part = newParts[edit.PartId];
					var parent = Spec<NewPart>(edit).Parent;
					if (parent == 0) break;
					var type = (BodypartTypeEnum)part.BodypartType;
					if (type.IsOrgan() || type.IsBone())
						db.BodypartInternalInfos.Add(new BodypartInternalInfos { BodypartProto = Part(parent), InternalPart = part, IsPrimaryOrganLocation = true, HitChance = 100 });
					else db.BodypartProtoBodypartProtoUpstream.Add(new BodypartProtoBodypartProtoUpstream { ChildNavigation = part, ParentNavigation = Part(parent) });
					break;
				case "create-limb":
					var spec = Spec<NewLimb>(edit);
					var limb = new MudSharp.Models.Limb { RootBodyId = edit.PrototypeId, RootBodypart = Part(spec.Root), Name = spec.Name,
						LimbType = (int)spec.Type, LimbDamageThresholdMultiplier = spec.Damage, LimbPainThresholdMultiplier = spec.Pain };
					foreach (var member in spec.Members) limb.LimbsBodypartProto.Add(new LimbBodypartProto { BodypartProto = Part(member) });
					foreach (var spine in spec.Spine.Distinct()) limb.LimbsSpinalParts.Add(new LimbsSpinalPart { BodypartProto = Part(spine) });
					db.Limbs.Add(limb);
					break;
				case "create-speed":
					var speed = Spec<NewSpeed>(edit);
					db.MoveSpeeds.Add(new MudSharp.Models.MoveSpeed { BodyProtoId = edit.PrototypeId, PositionId = speed.Position, Alias = speed.Name,
						FirstPersonVerb = speed.First, ThirdPersonVerb = speed.Third, PresentParticiple = speed.Participle, Multiplier = speed.Rate, StaminaMultiplier = speed.Stamina });
					break;
			}
		}
		return newParts;
	}
}
