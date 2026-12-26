#nullable enable

using System.Xml;
using MudSharp.Database;
using MudSharp.Magic.Lifecycle;

namespace MudSharp.Framework.Scheduling;

/// <summary>Read the same custody records that native craft and auction loaders consume.</summary>
internal static class ProcessItemClaims
{
	private const int OwnerLimit = 4096;
	private const int DocumentLimit = 1_048_576;
	private const int PageTextLimit = 4_194_304;

	internal static (long[] Candidates, int Protected, bool Incomplete) Exclude(
		FuturemudDatabaseContext db, long[] candidates)
	{
		if (candidates.Length == 0) return ([], 0, false);
		var pending = candidates.ToHashSet();
		var documents = 0;
		var characters = 0;
		var incomplete = false;
		var components = from prototype in db.GameItemComponentProtos
			join component in db.GameItemComponents
				on new { prototype.Id, prototype.RevisionNumber }
				equals new { Id = component.GameItemComponentProtoId, RevisionNumber = component.GameItemComponentProtoRevision }
			select new { prototype.Type, component.GameItemId, component.Definition };
		Scan(components.Where(x => x.Type == "ActiveCraft").Select(x => x.Definition), Craft);
		if (pending.Count > 0)
			Scan(db.AuctionHouses.Select(x => x.Definition), Auction);
		if (pending.Count > 0 && components.Any(x => x.Type == "Corpse" && candidates.Contains(x.GameItemId)))
		{
			// An animation borrows the original item while only its secondary character
			// is registered in the ordinary owned-entities table.
			Scan(SpellOwnedCorpseAnimationService.UnfinishedBorrows(db).Select(x => x.Provenance),
				BorrowedRemains, "CorpseAnimation");
		}
		return (candidates.Where(pending.Contains).ToArray(), candidates.Length - pending.Count, incomplete);

		void Scan(IQueryable<string> definitions, Func<XElement, IEnumerable<long>> claims, string root = "Definition")
		{
			foreach (var xml in definitions.Select(x => x.Length <= DocumentLimit ? x : null).Take(OwnerLimit + 1))
			{
				if (++documents > OwnerLimit || (characters += xml?.Length ?? 0) > PageTextLimit)
				{
					incomplete = true;
					break;
				}
				if (string.IsNullOrWhiteSpace(xml))
				{
					incomplete = true;
					continue;
				}
				try
				{
					var definition = XElement.Parse(xml);
					if (definition.Name != root) incomplete = true;
					else pending.ExceptWith(claims(definition));
				}
				catch (Exception ex) when (ex is XmlException or FormatException or OverflowException)
				{
					incomplete = true;
				}
				if (pending.Count == 0) break;
			}
		}
	}

	internal static IEnumerable<long> Craft(XElement definition)
	{
		foreach (var data in definition.Elements("Consumed").Elements("Input").Elements("Data"))
		{
			// A commodity's Original and a repair target are references, not detached goods.
			foreach (var id in data.Elements("Consumed").Concat(data.Elements("ConsumedItems").Elements("ConsumedItem")))
				yield return (long)id;
		}
		foreach (var id in definition.Elements("Produced").Elements("Data").Elements("Item"))
			yield return (long)id;
	}

	internal static IEnumerable<long> BorrowedRemains(XElement definition)
	{
		if ((int?)definition.Attribute("version") != 1 || (long?)definition.Attribute("corpse") is not > 0)
			throw new FormatException("Unrecognised corpse animation claim.");
		yield return (long)definition.Attribute("corpse")!;
	}

	internal static IEnumerable<long> Auction(XElement definition)
	{
		foreach (var lot in definition.Elements("ActiveItem").Concat(definition.Elements("Unclaimed").Elements("ActiveItem")))
		{
			if (string.Equals((string?)lot.Attribute("assettype"), "Property", StringComparison.OrdinalIgnoreCase))
				continue;
			yield return (long?)(lot.Attribute("assetid") ?? lot.Attribute("item")) ??
				throw new FormatException("Missing auction asset ID.");
		}
	}
}
