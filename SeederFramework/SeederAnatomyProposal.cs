#nullable enable

using System;
using System.Data;
using System.Linq;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MudSharp.Body.AnatomyPackages;
using MudSharp.Database;
using MudSharp.Models;

namespace DatabaseSeeder;

internal static class SeederAnatomyProposal
{
	// Called only after the attempted installer transaction has rolled back and been detached.
	internal static string Record(FuturemudDatabaseContext db, string seederName, AnatomyEdit[] changes)
	{
		var name = $"{seederName} anatomy update";
		if (name.Length > 120) name = name[..120];
		using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
		// Rollback can remove IDs allocated earlier in this installer transaction. Never
		// offer a package that could later resolve one of those IDs to a different definition.
		foreach (var edit in changes)
		{
			if (!db.BodyProtos.Any(x => x.Id == edit.PrototypeId) ||
				edit.PartId != 0 && !db.BodypartProtos.Any(x => x.Id == edit.PartId) || !HasPublishedEndpoint(db, edit))
				return $"The installation transaction was rolled back. The edit to {edit.Field} on prototype #{edit.PrototypeId}, target #{edit.PartId}, needs a definition created by that transaction. Build the dependent definitions and references together in an anatomy package.";
		}
		var edits = JsonSerializer.Serialize(changes);
		var baselines = JsonSerializer.Serialize(changes.Select(x => x.PrototypeId).Distinct().Order()
			.ToDictionary(id => id, id => AnatomyBaseline.Capture(db, id)));
		var open = db.AnatomyChangePackages.AsNoTracking().Where(p => p.Name == name &&
			(p.Status == "Proposed" || p.Status == "Draft" || p.Status == "Submitted" || p.Status == "Approved" || p.Status == "Queued") &&
			p.Edits == edits && p.Baselines == baselines).OrderBy(p => p.Id).Select(p => (long?)p.Id).FirstOrDefault();
		if (!open.HasValue)
		{
			var package = new AnatomyChangePackage { Name = name, OwnerAccountId = 0, Status = "Proposed", Policy = "block",
				Edits = edits, Baselines = baselines, UpdatedUtc = DateTime.UtcNow };
			db.AnatomyChangePackages.Add(package);
			db.SaveChanges();
			open = package.Id;
		}
		tx.Commit();
		return $"The installation transaction was rolled back to preserve occupied anatomy. Anatomy package #{open} records the proposed changes. " +
			"A high administrator can select it with bodypackage edit, adopt it and review its impact. Rerun the installer after the reviewed change has applied.";
	}
	private static bool HasPublishedEndpoint(FuturemudDatabaseContext db, AnatomyEdit edit)
	{
		var field = edit.Field.Split(':');
		if (field.Length == 2 && long.TryParse(field[1], out var id))
			return field[0] is "limb-membership" or "limb-spinal-part"
				? db.Limbs.Any(x => x.Id == id) : db.BodypartProtos.Any(x => x.Id == id);
		if (!long.TryParse(edit.After, out var target)) return true;
		return edit.Field switch
		{
			"upstream" when target != 0 => db.BodypartProtos.Any(x => x.Id == target),
			"shape" => db.BodypartShapes.Any(x => x.Id == target),
			"wearsize" => db.WearableSizeParameterRule.Any(x => x.Id == target),
			_ => true
		};
	}

}
