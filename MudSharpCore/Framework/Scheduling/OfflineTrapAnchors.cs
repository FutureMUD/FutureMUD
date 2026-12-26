#nullable enable

using System.Xml;
using Microsoft.EntityFrameworkCore;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.PerceptionEngine.Handlers;

namespace MudSharp.Framework.Scheduling;

/// <summary>Find offline player trap anchors without materialising the entire player population.</summary>
internal static class OfflineTrapAnchors
{
	internal sealed record Scan(HashSet<long> Characters, HashSet<long> Items, HashSet<long> Owners, int Malformed);

	internal static int Prepare(IFuturemud world)
	{
		bool Loaded(long id) => world.Characters.Has(id) || world.Actors.Has(id) || world.CachedActors.Has(id);
		var scan = ServerMaintenanceJobs.Read(db => Discover(db, Loaded, id => world.Items.Has(id)));
		foreach (var id in scan.Owners.Order())
		{
			if (Loaded(id)) continue;
			world.TryGetCharacter(id, true)?.Register(new NonPlayerOutputHandler());
		}

		// Custom components can store custody outside the relational graph. Never load an
		// item in isolation or rewrite its saved effects behind the native owner's back.
		return scan.Malformed + scan.Characters.Count(id => !Loaded(id)) + scan.Items.Count(id => !world.Items.Has(id));
	}

	internal static bool HasTrap(string data) => XElement.Parse(data).Elements("Effect")
		.Any(effect => effect.Element("Type")?.Value is "Trap" or "TrapReset" or "TrapPayloadSchedule" or "TrapSpentCleanup");

	internal static Scan Discover(FuturemudDatabaseContext db, Func<long, bool> characterLoaded, Func<long, bool> itemLoaded)
	{
		var malformed = 0;
		bool Matches(string data)
		{
			try { return HasTrap(data); }
			catch (XmlException) { malformed++; return false; }
		}

		var players = db.Characters.AsNoTracking().Where(x => !x.IsArchived && !x.NpcsCharacter.Any() && x.Guest == null);
		var characters = players.Where(x => x.EffectData.Contains("Trap"))
			.Select(x => new { x.Id, x.EffectData }).AsEnumerable()
			.Where(x => !characterLoaded(x.Id) && Matches(x.EffectData)).Select(x => x.Id).ToHashSet();
		var items = db.GameItems.AsNoTracking().Where(x => x.EffectData.Contains("Trap"))
			.Select(x => new { x.Id, x.EffectData }).AsEnumerable()
			.Where(x => !itemLoaded(x.Id) && Matches(x.EffectData)).Select(x => x.Id).ToHashSet();
		var owners = new HashSet<long>(characters);
		if (items.Count == 0) return new Scan(characters, items, owners, malformed);

		var inspected = new HashSet<long>(items);
		var frontier = items.ToArray();
		for (var depth = 0; frontier.Length != 0 && depth < 64; depth++)
		{
			var parents = new HashSet<long>();
			foreach (var ids in frontier.Chunk(500))
			{
				parents.UnionWith(db.GameItems.Where(x => ids.Contains(x.Id) && x.ContainerId != null)
					.Select(x => x.ContainerId!.Value));
				parents.UnionWith(db.Wounds.Where(x => x.LodgedItemId != null && ids.Contains(x.LodgedItemId.Value) &&
					x.GameItemId != null).Select(x => x.GameItemId!.Value));
			}
			frontier = parents.Where(inspected.Add).ToArray();
		}

		foreach (var ids in inspected.Chunk(500))
		{
			var bodies = db.BodiesGameItems.Where(x => ids.Contains(x.GameItemId)).Select(x => x.BodyId)
				.Concat(db.BodiesImplants.Where(x => ids.Contains(x.ImplantId)).Select(x => x.BodyId))
				.Concat(db.BodiesProsthetics.Where(x => ids.Contains(x.ProstheticId)).Select(x => x.BodyId))
				.Concat(db.Wounds.Where(x => x.LodgedItemId != null && ids.Contains(x.LodgedItemId.Value) &&
					x.BodyId != null).Select(x => x.BodyId!.Value)).Distinct().ToArray();
			if (bodies.Length == 0) continue;
			// Loading a player also materialises embodied, persistent secondary inventories.
			owners.UnionWith(players.Where(x =>
				x.BodyId != null && bodies.Contains(x.BodyId.Value) ||
				x.CharacterInstances.Any(y => !y.IsPrimary && y.IsEmbodied &&
					y.PersistencePolicy != (int)CharacterInstancePersistencePolicy.DespawnOnReboot &&
					bodies.Contains(y.BodyId))).Select(x => x.Id));
		}

		return new Scan(characters, items, owners, malformed);
	}
}
