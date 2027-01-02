#nullable enable

using MudSharp.Database;
using MudSharp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DatabaseSeeder.Seeders;

public partial class ItemSeeder
{
	// Capture authored stock separately. The target context is used for reads only and never for synthetic IDs.
	internal static bool TryMedicalManifest(string[] args)
	{
		if (args.FirstOrDefault() != "--medical-manifest") return false;
		if (args is [_, var path, "--eras", var selection])
		{
			WriteMedicalManifest(path, selection, null);
			return true;
		}
		if (args is not [_, var destination, "--installed"])
			throw new ArgumentException("Use --medical-manifest <new-file> --eras \"<selection>\" or --medical-manifest <new-file> --installed.");

		var connection = Environment.GetEnvironmentVariable("FUTUREMUD_ITEM_MANIFEST_CONNECTION_STRING");
#if DEBUG
		if (string.IsNullOrWhiteSpace(connection))
		{
			Console.Write("Local Debug database name: ");
			if (!DebugSeederConnection.TryCreateConnectionString(Console.ReadLine(), out connection, out var error))
				throw new ArgumentException(error);
		}
#endif
		if (string.IsNullOrWhiteSpace(connection))
			throw new ArgumentException("Set FUTUREMUD_ITEM_MANIFEST_CONNECTION_STRING to the target world.");
		using var world = SeederConsole.CreateContext(connection);
		var installed = world.SeederManagedRecords.SingleOrDefault(x =>
			x.Seeder == "Items" && x.EntityType == ItemCollection.RecordType);
		var collection = installed is null ? null : ItemCollection.Load(ItemCollection.Prefix + installed.StableKey);
		CheckInstalledCollection(world, collection);
		var answer = collection?.Answer ?? string.Join(" ", new ItemSeeder().ResolveSelectedEras(world, new Dictionary<string, string>()));
		WriteMedicalManifest(destination, answer, world);
		return true;
	}

	private static void WriteMedicalManifest(string path, string selection, FuturemudDatabaseContext? world)
	{
		var validation = ValidateSelectionAnswer(selection, null);
		if (!validation.Success) throw new ArgumentException(validation.Error);
		using var fixture = ItemSeederProgram.CreateItemManifestCaptureContext();
		var capture = new CatalogueDefinitionCapture();
		var source = new ItemSeeder { _definitionCapture = capture };
		source.CaptureManifest(fixture, ItemSeederManifestCatalogue.FindRepositoryRoot(), selection);
		var entries = capture.Finish(selection, "neutral").Definitions;
		var selected = entries.Where(x => x.Identity.EntityType == "craft")
			.ToDictionary(x => x.Identity.StableKey, StringComparer.OrdinalIgnoreCase);
		var eras = source._collection?.Eras ?? ParseEraTokens(selection).ToHashSet(StringComparer.OrdinalIgnoreCase);
		var recipes = CompiledRecipeCatalogue.Select(eras, true)
			.Where(x => selected.ContainsKey(x.Metadata.StableKey)).ToArray();
		var supplies = recipes.Where(x => x.MedicalSupply).ToArray();
		var live = world is null ? null : new ItemSeeder { _context = world };
		live?.InitialiseDependencies();
		if (world is not null) world.ChangeTracker.AutoDetectChangesEnabled = false;

		var toolTags = supplies.SelectMany(recipe => recipe.Tools).OfType<CatalogueTagRecipeTool>()
			.Select(tool => tool.Tag).ToHashSet(StringComparer.OrdinalIgnoreCase);
		var references = supplies.SelectMany(recipe => recipe.Metadata.Dependencies)
			.Where(reference => reference.StartsWith("item:", StringComparison.Ordinal))
			.Select(reference => reference[5..]).ToHashSet(StringComparer.OrdinalIgnoreCase);
		var consumers = recipes.SelectMany(recipe => recipe.Inputs.OfType<CatalogueItemRecipeInput>()
				.Select(input => input.ItemStableReference)
				.Concat(recipe.Tools.OfType<CatalogueItemRecipeTool>().Select(tool => tool.ItemStableReference))
				.Select(reference => (reference, recipe.Metadata.StableKey)))
			.ToLookup(pair => pair.reference, pair => pair.StableKey, StringComparer.OrdinalIgnoreCase);
		var items = entries.Where(x => x.Identity.EntityType == "item")
			.Select(entry => (entry, tags: entry.Definition.GetProperty("tags").EnumerateArray()
				.SelectMany(tag => CaptureTagNames(tag.GetString()!)).Where(toolTags.Contains).Distinct().ToArray()))
			.Where(x => x.tags.Length > 0 || references.Contains(x.entry.Identity.StableKey) || IsMedicalItem(x.entry.Identity.StableKey))
			.ToArray();
		var ids = items.SelectMany(x => new long?[]
			{
				live?._itemsByStableReference.GetValueOrDefault(x.entry.Identity.StableKey)?.Id,
				live?.FindManagedRecord("item", x.entry.Identity.StableKey)?.LogicalId
			}).Distinct()
			.OfType<long>().ToArray();
		var copies = world?.GameItems.Where(x => ids.Contains(x.GameItemProtoId))
			.Select(x => new { x.Id, x.GameItemProtoId, x.GameItemProtoRevision }).ToLookup(x => x.GameItemProtoId);
		var lines = world?.Merchandises.Where(x => ids.Contains(x.ItemProtoId))
			.Select(x => new { x.Id, x.ShopId, x.ItemProtoId }).ToLookup(x => x.ItemProtoId);
		var orders = world?.CommercialContracts.Where(x => !x.Closed).Select(x => new { x.Id, x.Definition })
			.AsEnumerable().ToLookup(x => OrderMerchandise(x.Definition), x => x.Id);
		var components = entries.Where(x => x.Identity.EntityType == "component")
			.ToDictionary(x => x.Identity.StableKey, StringComparer.OrdinalIgnoreCase);
		var programs = entries.Where(x => x.Identity.EntityType == "prog")
			.ToDictionary(x => x.Identity.StableKey, StringComparer.OrdinalIgnoreCase);

		object Ownership(ItemSeederManifestEntry entry, long? id, int? revision, object? old)
		{
			var owner = live?.FindManagedRecord(entry.EntityType, entry.StableKey);
			var fingerprint = old is ItemManifestDefinition item && owner is not null
				? GetCompatibleItemFingerprint(item, owner.AppliedFingerprint, item.Cost)
				: old is null ? null : ItemSeederManifestCatalogue.Fingerprint(old);
			var status = live is null ? "source" : owner?.Retired == true ? "retired" :
				owner is null ? id.HasValue ? "unowned" : "new" :
				id is null || owner.LogicalId != id || owner.RevisionNumber != revision ? "ambiguous" :
				fingerprint is not null && !fingerprint.Equals(owner.AppliedFingerprint, StringComparison.OrdinalIgnoreCase)
					? "customized" : "owned";
			return new { status, id, revision, owner?.AppliedFingerprint, owner?.LogicalId };
		}

		object Item(CapturedCatalogueDefinition entry, string[] tags)
		{
			var key = entry.Identity.StableKey;
			var named = live?._itemsByStableReference.GetValueOrDefault(key);
			var ownedId = live?.FindManagedRecord("item", key)?.LogicalId;
			var current = named ?? (ownedId is null ? null : live!._itemsById.GetValueOrDefault(ownedId.Value));
			var old = current is null ? null : live!.BuildLiveItemManifestDefinition(current, key);
			var shops = current is null ? [] : lines![current.Id].ToArray();
			return new
			{
				entry.Identity, admission = "selected", ownership = Ownership(entry.Identity, current?.Id, current?.RevisionNumber, old),
				previous = old, proposed = entry.Definition, suppliesTags = tags, downstreamCrafts = consumers[key],
				renamed = current is not null && named is null,
				changesComponents = old is not null && !old.Components.SequenceEqual(entry.Definition.GetProperty("components")
					.EnumerateArray().Select(element => element.GetString()), StringComparer.OrdinalIgnoreCase),
				liveCopies = current is null ? null : copies![current.Id], shopLines = shops,
				openContracts = shops.SelectMany(line => orders![line.Id]).Distinct(),
				componentBindings = current?.GameItemProtosGameItemComponentProtos.Select(link =>
					new { link.GameItemComponentProtoId, link.GameItemComponentRevision }),
				components = entry.Definition.GetProperty("components").EnumerateArray().Select(element =>
				{
					var name = element.GetString()!;
					var component = live?._components.GetValueOrDefault(name);
					return new { name, wearLocations = SupportLocations(name), component?.Id, component?.RevisionNumber, component?.Type,
						previous = component?.Definition, proposed = components.GetValueOrDefault(name)?.Definition };
				}),
				reason = tags.Length > 0 ? "Selected tool supplier" : "Carrier, treatment, packaging or intermediate stock"
			};
		}

		var programIds = live?._initialCraftsById.SelectMany(group => group)
			.SelectMany(craft => new[] { craft.AppearInCraftsListProgId, craft.CanUseProgId, craft.WhyCannotUseProgId })
			.OfType<long>().Distinct().ToArray() ?? [];
		var installedProgs = world?.FutureProgs.Where(prog => programIds.Contains(prog.Id))
			.Select(prog => new { prog.Id, prog.FunctionName, prog.FunctionText }).ToDictionary(prog => prog.Id);
		object Recipe(CatalogueRecipeDefinition recipe)
		{
			var key = recipe.Metadata.StableKey;
			var entry = selected[key];
			var candidates = live?.CraftCandidates(key, recipe.Name, recipe.Category)
				.Concat(live.PreviousCraftCandidates(recipe))
				.Where(x => x.EditableItem?.RevisionStatus == 4).ToArray() ?? [];
			var current = candidates.Length == 1 ? candidates[0] : null;
			var old = current is null ? null : BuildLiveCraftManifestDefinition(current);
			var resolvedTrait = live?.ResolveCatalogueRecipeCheckTrait(recipe) ?? live?.LookupLoadedTraitDefinition(recipe.Gate!.Trait);
			return new
			{
				entry.Identity, admission = "selected", ownership = Ownership(entry.Identity, current?.Id, current?.RevisionNumber, old),
				ambiguous = candidates.Length > 1, candidates = candidates.Select(x => new { x.Id, x.RevisionNumber }),
				previous = old, proposed = CatalogueDefinitionCapture.SymbolicDefinition(entry, source.CapturedItemKeys),
				inProgress = candidates.Any(x => live!.InProgress(x)), recipe.Metadata.Dependencies,
				access = new { resolvedTrait?.Id, resolvedTrait?.Name, recipe.Gate!.Trait, recipe.CheckTraitChoices, recipe.Gate.MinimumTraitValue,
					knowledge = (recipe.Gate as CatalogueKnowledgeRecipeGate)?.Knowledge },
				installedPrograms = current is null ? null : new long?[] { current.AppearInCraftsListProgId, current.CanUseProgId, current.WhyCannotUseProgId }
					.Select(id => installedProgs!.GetValueOrDefault(id ?? 0)),
				programs = new[] { "appearProg", "canUseProg", "whyCannotUseProg" }.Select(field =>
					programs.GetValueOrDefault(entry.Definition.GetProperty(field).GetString()!)?.Definition),
				reason = recipe.Products.OfType<CatalogueLiquidRecipeProduct>().Any(x => x.FillExistingVessel)
					? "Fill the original empty vessel" : "Match tools and physical inputs to the finished supply"
			};
		}

		var report = new
		{
			selection, installed = live is not null,
			captureNote = "Proposed values are symbolic. Use installed bindings for world IDs.",
			materials = supplies.SelectMany(recipe => recipe.Inputs).OfType<CatalogueCommodityRecipeInput>()
				.Select(input => input.Material).Distinct().Select(name => new { name, liveId = live?._materials.GetValueOrDefault(name)?.Id }),
			liquids = supplies.SelectMany(recipe => recipe.Inputs).OfType<CatalogueLiquidRecipeInput>().Select(input => input.Liquid)
				.Concat(supplies.SelectMany(recipe => recipe.Products).OfType<CatalogueLiquidRecipeProduct>().Select(product => product.Liquid))
				.Distinct().Select(name => new { name, liveId = live?._liquids.GetValueOrDefault(name)?.Id }),
			items = items.Select(x => Item(x.entry, x.tags)).ToArray(),
			crafts = supplies.Select(Recipe).ToArray(),
			retiredItems = live?._managedRecordsByIdentity.Values
				.Where(x => x.Retired && x.EntityType == "item" && IsMedicalItem(x.StableKey))
				.Select(x => new { x.StableKey, x.LogicalId, x.RevisionNumber }),
			unresolvedOrders = orders?[null]
		};
		using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
		JsonSerializer.Serialize(output, report, new JsonSerializerOptions(CatalogueDefinitionCapture.JsonOptions) { WriteIndented = true });
		Console.WriteLine($"Wrote {report.items.Length} items and {report.crafts.Length} medical crafts to {path}.");
	}

	private static long? OrderMerchandise(string definition)
	{
		using var document = JsonDocument.Parse(definition);
		return document.RootElement.TryGetProperty("Terms", out var terms) &&
		       terms.ValueKind == JsonValueKind.Object && terms.TryGetProperty("MerchandiseId", out var line) &&
		       line.ValueKind == JsonValueKind.Number && line.TryGetInt64(out var id) ? id : null;
	}
}
