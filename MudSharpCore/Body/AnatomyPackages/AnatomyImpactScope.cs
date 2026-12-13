#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;

namespace MudSharp.Body.AnatomyPackages;

internal static class AnatomyImpactScope
{
	internal static string Describe(FuturemudDatabaseContext db, IReadOnlyList<AnatomyEdit> edits)
	{
		var prototypes = db.BodyProtos.AsNoTracking().Select(x => new { x.Id, x.Name, x.CountsAsId }).ToList();
		var ids = edits.Select(e => e.PrototypeId).ToHashSet();
		var children = prototypes.Where(x => x.CountsAsId.HasValue).ToLookup(x => x.CountsAsId!.Value, x => x.Id);
		var pending = new Queue<long>(ids);
		while (pending.TryDequeue(out var parent))
			foreach (var child in children[parent].Where(ids.Add)) pending.Enqueue(child);
		var parts = edits.Where(e => e.PartId > 0 && e.Field != "exclude").Select(e => e.PartId).Distinct().ToArray();
		var grants = db.RacesAdditionalBodyparts.AsNoTracking().Where(x => parts.Contains(x.BodypartId)).Select(x => x.RaceId).Distinct().ToArray();
		var races = db.Races.AsNoTracking().Where(x => ids.Contains(x.BaseBodyId) || grants.Contains(x.Id)).Select(x => new { x.Id, x.Name }).OrderBy(x => x.Id).ToList();
		// A race default can differ from an older resident's saved prototype.
		var residents = db.Bodies.AsNoTracking().Where(x => ids.Contains(x.BodyPrototypeId) || grants.Contains(x.RaceId));
		var examples = residents.OrderBy(x => x.Id).Select(x => x.Id).Take(8).ToArray();
		var count = residents.Count();
		return $"Prototype scope ({ids.Count}): {string.Join(", ", prototypes.Where(x => ids.Contains(x.Id)).OrderBy(x => x.Id).Take(10).Select(x => $"#{x.Id} {x.Name}"))}. " +
			$"Race defaults or explicit part grants ({races.Count}): {string.Join(", ", races.Take(10).Select(x => $"#{x.Id} {x.Name}"))}. " +
			$"Saved bodies in scope: {count}" + (examples.Length == 0 ? "." : $" (including {string.Join(", ", examples.Select(id => $"#{id}"))}).");
	}
}
