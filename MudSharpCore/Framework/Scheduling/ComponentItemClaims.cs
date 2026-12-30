#nullable enable

using System.Globalization;
using System.Xml;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.GameItems;

namespace MudSharp.Framework.Scheduling;

/// <summary>Report-only custody hints from fields that native components use as child item IDs.</summary>
internal static class ComponentItemClaims
{
	private const int RowLimit = 25000;
	private const int DefinitionLimit = 1048576;
	private const int TextLimit = 8388608;

	// Restrict the join before transferring XML. Do not treat arbitrary numbers in
	// components (quantities, uses, timers, prototype IDs, etc.) as item claims.
	private static readonly string[] Types =
	[
		"AmmoClip", "Bodypart", "Gun", "BoltAction", "InternalMagazineGun", "Sheath", "Belt", "Table",
		"Container", "LockingContainer", "Automation Housing", "BatteryPowered", "BatteryCharger",
		"ImplantContainer", "ImplantRefrigerator", "Refrigerator", "Dryer", "FoldedPocket", "CashRegister",
		"LockingCashRegister", "WashingMachine", "FaxMachine", "Photocopier", "ShopStall", "Fuel Generator",
		"Pile", "Laser", "Bow", "Crossbow"
	];

	internal static (long[] Candidates, int Protected, bool Incomplete) Exclude(
		FuturemudDatabaseContext db, long[] candidates, PhysicalReferenceDocuments? documents = null)
	{
		if (candidates.Length == 0) return ([], 0, false);
		var pending = candidates.ToHashSet();
		var rows = from component in db.GameItemComponents
			join prototype in db.GameItemComponentProtos
				on new { Id = component.GameItemComponentProtoId, RevisionNumber = component.GameItemComponentProtoRevision }
				equals new { prototype.Id, prototype.RevisionNumber }
			where Types.Contains(prototype.Type)
			select new
			{
				component.GameItemId, prototype.Type,
				Definition = component.Definition.Length <= DefinitionLimit ? component.Definition : null
			};
		var incomplete = false;
		var count = 0;
		var characters = 0;
		foreach (var row in rows.Take(RowLimit + 1))
		{
			if (++count > RowLimit || (characters += row.Definition?.Length ?? 0) > TextLimit)
			{
				incomplete = true;
				break;
			}
			if (string.IsNullOrWhiteSpace(row.Definition))
			{
				incomplete = true;
				continue;
			}

			try
			{
				var definition = documents?.Parse(row.Definition) ?? XElement.Parse(row.Definition);
				var fields = row.Type switch
				{
					"Laser" => definition.Elements("PowerPack"),
					"Bow" => definition.Elements("Loaded"),
					"Crossbow" => definition.Elements("Loaded").Concat(definition.Elements("Magazine").Elements("Item")),
					_ => LegacyItemCustody.ChildReferences(row.Type, definition)
				};
				foreach (var field in fields)
				{
					// The legacy singleton sheath writes an empty Content element for a free slot.
					if (row.Type == "Sheath" && field.Value.Length == 0) continue;
					if (!long.TryParse(field.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
						incomplete = true;
					else if (id > 0 && id != row.GameItemId) pending.Remove(id);
				}
			}
			catch (XmlException)
			{
				incomplete = true;
			}
			if (pending.Count == 0) break;
		}

		return (candidates.Where(pending.Contains).ToArray(), candidates.Length - pending.Count, incomplete);
	}
}
