#nullable enable

using System.Globalization;
using CultureInfo = System.Globalization.CultureInfo;
using MudSharp.Database;
using MudSharp.Models;

namespace MudSharp.Body.AnatomyPackages;

internal static class AnatomyPackageFields
{
	private static bool Scalar(string field) => field is "wearsize" or "shape" or "description" or "role" or "part-type";

	internal static string Read(FuturemudDatabaseContext db, long owner, long target, string field)
	{
		if (AnatomyNewDefinitions.Handles(field))
		{
			if (target >= 0 || !db.BodyProtos.Any(x => x.Id == owner)) throw new ArgumentException("New definitions use a negative draft ID and an existing prototype.");
			return string.Empty;
		}
		if (!Scalar(field)) return AnatomyDraft.Read(db, owner, target, field);
		if (field == "wearsize")
		{
			if (target != 0 || db.BodyProtos.Find(owner) is not { } prototype) throw new ArgumentException("Choose a valid prototype with target ID 0.");
			return prototype.WearSizeParameterId.ToString(CultureInfo.InvariantCulture);
		}
		var part = db.BodypartProtos.Find(target);
		if (part is null || part.BodyId != owner) throw new ArgumentException("Edit the part on its owning prototype.");
		if (field == "shape") return part.BodypartShapeId.ToString(CultureInfo.InvariantCulture);
		if (field == "part-type") return part.BodypartType.ToString(CultureInfo.InvariantCulture);
		if (field == "description") return part.Description;
		var usages = db.BodyProtosAdditionalBodyparts.Where(x => x.BodyProtoId == owner && x.BodypartId == target).Select(x => x.Usage).ToList();
		if (usages.Count > 1 || usages.Any(s => s is not ("male" or "female"))) throw new ArgumentException("Conflicting role data must be resolved before changing this part.");
		return part.IsCore ? "core" : usages.FirstOrDefault() ?? "extra";
	}

	internal static List<string> Validate(FuturemudDatabaseContext db, IReadOnlyList<AnatomyEdit> edits)
	{
		var graph = edits.Where(e => !Scalar(e.Field) && !AnatomyNewDefinitions.Handles(e.Field)).ToList();
		var errors = AnatomyNewDefinitions.Validate(db, edits);
		if (graph.Any(AnatomyNewDefinitions.TargetsDraftParent) && errors.Count == 0)
			graph = AnatomyNewDefinitions.ResolveDraftParents(db, graph, edits, errors);
		if (graph.Count > 0) errors.AddRange(AnatomyDraft.Validate(db, graph));
		foreach (var e in edits.Where(e => Scalar(e.Field)))
		{
			if (Read(db, e.PrototypeId, e.PartId, e.Field) != e.Before) errors.Add($"The baseline for {e.Field} on #{e.PartId} is stale.");
			switch (e.Field)
			{
				case "part-type" when !AnatomyPartCapabilities.TryNormalize(e.Before, out _) || !AnatomyPartCapabilities.TryNormalize(e.After, out _):
					errors.Add("Choose Wear, Wielding, Grabbing or GrabbingWielding (or its numeric enum ID). No other anatomy type can be converted safely."); break;
				case "role" when e.After is not ("core" or "male" or "female" or "extra"):
					errors.Add("Choose a core, male, female or extra role."); break;
				case "shape" when !long.TryParse(e.After, out var shape) || !db.BodypartShapes.Any(x => x.Id == shape):
					errors.Add("Choose an existing bodypart shape ID."); break;
				case "wearsize":
					if (!long.TryParse(e.After, out var rule) || db.WearableSizeParameterRule.Find(rule) is not { } definition)
						errors.Add("Choose an existing wearable-size rule ID.");
					else if (!MudSharp.GameItems.Inventory.Size.WearableSizeRules.ValidateDefinition(definition, out var reason))
						errors.Add(reason);
					break;
				case "description" when string.IsNullOrWhiteSpace(e.After) || e.After.Length > 4000:
					errors.Add("Enter a part description of 1 to 4000 characters."); break;
			}
		}
		return errors;
	}

	internal static void Apply(FuturemudDatabaseContext db, IReadOnlyList<AnatomyEdit> edits)
	{
		var graph = edits.Where(e => !Scalar(e.Field) && !AnatomyNewDefinitions.Handles(e.Field)).ToList();
		var newParts = AnatomyNewDefinitions.Apply(db, edits);
		if (graph.Any(AnatomyNewDefinitions.TargetsDraftParent))
		{
			// The caller's startup transaction still owns both these generated keys and all later writes.
			db.SaveChanges();
			graph = graph.Select(e => AnatomyNewDefinitions.TargetsDraftParent(e)
				? e with { After = newParts[long.Parse(e.After, CultureInfo.InvariantCulture)].Id.ToString(CultureInfo.InvariantCulture) }
				: e).ToList();
		}
		if (graph.Count > 0) AnatomyDraft.Apply(db, graph);
		foreach (var e in edits.Where(e => Scalar(e.Field)))
		{
			switch (e.Field)
			{
				case "part-type": db.BodypartProtos.Find(e.PartId)!.BodypartType = int.Parse(AnatomyPartCapabilities.Normalize(e.After)!, CultureInfo.InvariantCulture); break;
				case "wearsize": db.BodyProtos.Find(e.PrototypeId)!.WearSizeParameterId = long.Parse(e.After, CultureInfo.InvariantCulture); break;
				case "shape": db.BodypartProtos.Find(e.PartId)!.BodypartShapeId = long.Parse(e.After, CultureInfo.InvariantCulture); break;
				case "description": db.BodypartProtos.Find(e.PartId)!.Description = e.After; break;
				case "role":
					db.BodypartProtos.Find(e.PartId)!.IsCore = e.After == "core";
					var old = db.BodyProtosAdditionalBodyparts.SingleOrDefault(x => x.BodyProtoId == e.PrototypeId && x.BodypartId == e.PartId);
					if (old?.Usage == e.After) break;
					if (old is not null) db.BodyProtosAdditionalBodyparts.Remove(old);
					if (e.After is "male" or "female") db.BodyProtosAdditionalBodyparts.Add(new BodyProtosAdditionalBodyparts { BodyProtoId = e.PrototypeId, BodypartId = e.PartId, Usage = e.After });
					break;
			}
		}
	}
}
