#nullable enable

using MudSharp.Form.Material;
using MudSharp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace DatabaseSeeder.Seeders;

public partial class ItemSeeder
{
	private static bool IsMedicalItem(string key) =>
		key.StartsWith("medieval_medical_", StringComparison.OrdinalIgnoreCase) ||
		key.StartsWith("medieval_drug_", StringComparison.OrdinalIgnoreCase) ||
		key.StartsWith("renaissance_medical_", StringComparison.OrdinalIgnoreCase) ||
		key.StartsWith("renaissance_drug_", StringComparison.OrdinalIgnoreCase) ||
		key.StartsWith("earlymodern_medical_", StringComparison.OrdinalIgnoreCase) ||
		key.StartsWith("earlymodern_drug_", StringComparison.OrdinalIgnoreCase) ||
		key is "antiquity_willow_bark_packets" or "antiquity_poppy_latex_draught" or "antiquity_mandrake_draught_vial"
			or "antiquity_ephedra_brew_packets" or "antiquity_foxglove_tincture_vial" or "antiquity_mint_infusion_bundle"
			or "antiquity_wooden_splint_pair" or "antiquity_linen_arm_sling" or "antiquity_linen_tending_kit" or "antiquity_wound_cleaning_kit" or "antiquity_honey_antiseptic_kit"
			or "antiquity_suturing_kit" or "antiquity_surgical_tool_roll" or "antiquity_honeyed_linen_dressing"
			or "antiquity_yarrow_styptic_pad" or "antiquity_vinegar_wound_cloth" or "antiquity_honey_poultice_pot"
			or "antiquity_garlic_salve_pot" or "antiquity_aloe_burn_salve_pot";

	private IEnumerable<Craft> PreviousCraftCandidates(CatalogueRecipeDefinition recipe)
	{
		if (recipe.PreviousName is null) return [];
		var ownedId = FindManagedRecord("craft", recipe.Metadata.StableKey)?.LogicalId;
		return _initialCraftsByName[CraftLookupKey(recipe.PreviousName, recipe.PreviousCategory ?? recipe.Category)]
			.Where(craft => craft.Id != ownedId);
	}

	private void ValidateMedicalSupplies(IEnumerable<CatalogueRecipeDefinition> recipes)
	{
		var medical = recipes.Where(recipe => recipe.MedicalSupply).ToArray();
		if (medical.Length == 0) return;
		var selected = _manifestEntries.Values
			.Where(entry => entry.EntityType == "item")
			.Select(entry => entry.StableKey)
			.ToHashSet(StringComparer.OrdinalIgnoreCase);
		var supplied = _manifestCaptureOnly ? null : ItemCollection.AvailableTags(
			selected.Where(_itemsByStableReference.ContainsKey)
				.SelectMany(key => _itemsByStableReference[key].GameItemProtosTags)
				.Select(link => link.TagId),
			_tagsByFullPath.Values.DistinctBy(tag => tag.Id).ToDictionary(tag => tag.Id));

		foreach (var recipe in medical)
		{
			CatalogueValidator.Validate(recipe);
			var key = recipe.Metadata.StableKey;
			void Require(bool valid, string dependency)
			{
				if (!valid) throw new InvalidDataException($"Medical craft '{key}' requires {dependency}.");
			}

			foreach (var tool in recipe.Tools.OfType<CatalogueTagRecipeTool>())
				Require(supplied is null ? _capturedToolTags.Contains(tool.Tag) : supplied.Contains(LookupTag(tool.Tag).Id),
					$"a selected tool supplying '{tool.Tag}'");
			foreach (var reference in recipe.Metadata.Dependencies.Where(value => value.StartsWith("item:", StringComparison.Ordinal)))
				Require(selected.Contains(reference[5..]) && _itemsByStableReference.ContainsKey(reference[5..]), reference);
			if (_manifestCaptureOnly) continue;

			foreach (var solid in recipe.Inputs.OfType<CatalogueCommodityRecipeInput>())
				Require(_materials.TryGetValue(solid.Material, out var material) && material.Type == (int)MaterialType.Solid,
					$"Database Seeder Core solid '{solid.Material}'");
			foreach (var liquid in recipe.Inputs.OfType<CatalogueLiquidRecipeInput>())
				Require(_liquids.ContainsKey(liquid.Liquid), $"Database Seeder liquid '{liquid.Liquid}'");
			foreach (var input in recipe.Inputs.OfType<CatalogueItemRecipeInput>().Where(x => x.RequireEmptyLiquidContainer))
			{
				var item = LookupReworkItem(input.ItemStableReference);
				var parts = item.GameItemProtosGameItemComponentProtos
					.Select(link => link.GameItemComponent ?? _context!.GameItemComponentProtos.Find(
						link.GameItemComponentProtoId, link.GameItemComponentRevision)!)
					.ToArray();
				var fill = recipe.Products.OfType<CatalogueLiquidRecipeProduct>()
					.SingleOrDefault(product => product.FillExistingVessel && product.ItemStableReference == input.ItemStableReference);
				if (fill is not null)
					Require(_liquids.ContainsKey(fill.Liquid), $"Health Seeder liquid '{fill.Liquid}'");
				Require(CompatibleVessel(parts, fill?.Litres ?? 0, fill is null ? 0 : _liquids[fill.Liquid].Density),
					$"an empty portable liquid vessel '{input.ItemStableReference}' of sufficient capacity");
			}
		}
	}

	internal static bool CompatibleVessel(IReadOnlyList<GameItemComponentProto> parts, double litres, double density)
	{
		if (parts.Any(part => part is null || part.Type is "Stackable" or "Container") ||
		    !parts.Any(part => part.Type == "Holdable") ||
		    parts.Where(part => part.Type == "Liquid Container").ToArray() is not [var vessel]) return false;
		var xml = XElement.Parse(vessel.Definition);
		var limit = (double?)xml.Attribute("WeightLimit") ?? 0;
		return ((long?)xml.Attribute("DefaultLiquid") ?? 0) == 0 &&
		       (double?)xml.Attribute("LiquidCapacity") is > 0 and var capacity && capacity >= litres &&
		       (limit <= 0 || limit >= litres * density);
	}

	private void ProtectMedicalStock(GameItemProto item, string key)
	{
		if (_context!.GameItems.Any(copy => copy.GameItemProtoId == item.Id && copy.GameItemProtoRevision == item.RevisionNumber) ||
		    _context.Merchandises.Any(line => line.ItemProtoId == item.Id))
			throw new InvalidOperationException($"Medical supply '{key}' changes components. Preserve existing copies and settle or migrate shop lines before reconciling this revision. Run --medical-manifest for details.");
	}

	private HashSet<(long Id, int Revision)>? _activeCrafts;

	private HashSet<(long Id, int Revision)> ActiveCrafts()
	{
		if (_activeCrafts is not null) return _activeCrafts;
		var rows = from instance in _context!.GameItemComponents
			join proto in _context.GameItemComponentProtos
				on new { Id = instance.GameItemComponentProtoId, Revision = instance.GameItemComponentProtoRevision }
				equals new { proto.Id, Revision = proto.RevisionNumber }
			where proto.Type == "ActiveCraft"
			select instance.Definition;
		_activeCrafts = rows.AsEnumerable().Select(definition =>
		{
			var xml = XElement.Parse(definition);
			return ((long)xml.Element("Craft")!, (int?)xml.Element("CraftRevision") ?? -1);
		}).ToHashSet();
		return _activeCrafts;
	}

	private bool InProgress(Craft craft) => ActiveCrafts().Contains((craft.Id, craft.RevisionNumber)) ||
	                                        ActiveCrafts().Contains((craft.Id, -1));

	private void ProtectActiveCraft(Craft craft)
	{
		if (InProgress(craft))
			throw new InvalidOperationException($"Craft '{craft.Name}' ({craft.Id}r{craft.RevisionNumber}) is in progress. Finish the old work before replacing its inputs or products.");
	}
}
