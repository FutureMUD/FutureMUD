#nullable enable

using DatabaseSeeder;
using DatabaseSeeder.Seeders;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace MudSharp_Unit_Tests;

[TestClass]
public class ItemCollectionTests
{
	private const string Sample = """
		{
		  "eras": ["medieval", "renaissance"],
		  "items": ["jug", "press"],
		  "crafts": ["squeeze"],
		  "outfits": [],
		  "liquids": ["juice"],
		  "vehicles": []
		}
		""";

	private static ItemCollection Read(string json = Sample, string id = "test")
	{
		using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
		return ItemCollection.Read(id, stream);
	}

	private static ItemSeederManifestEntry Entry(string type, string name, params string[] dependencies) =>
		new(type, name, "sample", ["medieval"], dependencies, ItemSeederOwnershipPolicy.StockAggregate, "initial");

	private static CatalogueRecipeDefinition Recipe() => new()
	{
		Metadata = new("squeeze", "crafts", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate,
			CatalogueReadiness.ProductionReady, "fixture", []),
		RequiredAnyEra = ["medieval"],
		Name = "press juice",
		Category = "Pressing",
		Blurb = "Press fresh juice.",
		Action = "pressing juice",
		ActiveCraftItemSdesc = "a batch of juice",
		Phases = [],
		Inputs = [new CatalogueItemRecipeInput("jug", 1) { RequireEmptyLiquidContainer = true }],
		Tools = [new CatalogueItemRecipeTool("press", DesiredItemState.InRoom)],
		Products = [new CatalogueLiquidRecipeProduct("jug", 1, null, "juice", 0.5)],
		FailProducts = []
	};

	[TestMethod]
	public void CollectionReader_RejectsAmbiguousOrIncompleteDocuments()
	{
		Assert.ThrowsExactly<JsonException>(() => Read(Sample.Replace("\"vehicles\": []", "\"vehicle\": []")));
		Assert.ThrowsExactly<JsonException>(() => Read(Sample.Replace("\"vehicles\": []", "\"vehicles\": [], \"vehicles\": []")));
		Assert.ThrowsExactly<JsonException>(() => Read(Sample.Replace("\"outfits\": [],", "")));
		Assert.ThrowsExactly<JsonException>(() => Read(Sample.Replace("\"vehicles\": []", "\"vehicles\": null")));
		Assert.ThrowsExactly<InvalidDataException>(() => Read(Sample.Replace("\"jug\"", "\"PRESS\"")));
		Assert.ThrowsExactly<InvalidDataException>(() => Read(Sample.Replace("\"jug\"", "null")));
		Assert.ThrowsExactly<InvalidDataException>(() => Read(Sample.Replace("\"jug\"", "\"jug \"")));
		Assert.ThrowsExactly<InvalidDataException>(() => Read(Sample.Replace("\"medieval\"", "\"unknown\"")));
		Assert.ThrowsExactly<InvalidDataException>(() => Read(Sample.Replace("[\"jug\", \"press\"]", "[]")));
	}

	[TestMethod]
	[DataRow("collection:")]
	[DataRow("collection:../stock")]
	[DataRow(@"collection:a\stock")]
	[DataRow("collection:stock.json")]
	[DataRow("collection:stock renaissance")]
	[DataRow("renaissance collection:stock")]
	public void CollectionLoad_RequiresASingleSafeName(string answer)
	{
		Assert.ThrowsExactly<InvalidDataException>(() => ItemCollection.Load(answer));
	}

	[TestMethod]
	public void MatchingCollection_AcceptsOnlyTheOriginalMembershipIgnoringOrder()
	{
		var initial = Read();
		var record = new SeederManagedRecord
		{
			Seeder = "Items", EntityType = ItemCollection.RecordType, StableKey = initial.Id,
			AppliedFingerprint = initial.Fingerprint
		};
		ItemSeeder.RequireMatchingCollection(record, Read(Sample.Replace("\"jug\", \"press\"", "\"press\", \"jug\"")));
		Assert.ThrowsExactly<InvalidDataException>(() => ItemSeeder.RequireMatchingCollection(record, null));
		Assert.ThrowsExactly<InvalidDataException>(() => ItemSeeder.RequireMatchingCollection(record, Read(id: "other")));
		Assert.ThrowsExactly<InvalidDataException>(() => ItemSeeder.RequireMatchingCollection(record, Read(Sample.Replace("jug", "bowl"))));
		record.Retired = true;
		Assert.ThrowsExactly<InvalidDataException>(() => ItemSeeder.RequireMatchingCollection(record, initial));
	}

	[TestMethod]
	public void CollectionSelection_RefusesToNarrowAnEraInstallationOrBroadenAnInstalledCollection()
	{
		using var context = ItemSeederProgram.CreateItemManifestCaptureContext();
		var seeder = new ItemSeeder();
		var selection = seeder.SeederQuestions.Single(x => x.Id == "eras");
		var answer = "collection:mirandola-1511";
		var collection = ItemCollection.Load(answer);
		Assert.IsTrue(selection.Validator(answer, context).Success);
		Assert.IsTrue(selection.Validator("renaissance", context).Success);
		Assert.IsFalse(seeder.SeederQuestions.Single(x => x.Id == "scope")
			.Filter(context, new Dictionary<string, string> { ["eras"] = answer }));

		context.SeederManagedRecords.Add(Managed("item", "existing", "prior"));
		context.SaveChanges();
		Assert.IsFalse(selection.Validator(answer, context).Success);
		Assert.IsTrue(selection.Validator("renaissance", context).Success);
		context.SeederManagedRecords.Add(Managed(ItemCollection.RecordType, collection.Id, collection.Fingerprint));
		context.SaveChanges();
		Assert.IsFalse(selection.Validator("renaissance", context).Success);
		Assert.IsTrue(selection.Validator(answer, context).Success);
		Assert.IsFalse(seeder.SeederQuestions.Single(x => x.Id == "scope")
			.Filter(context, new Dictionary<string, string> { ["eras"] = answer }));
	}

	private static SeederManagedRecord Managed(string type, string key, string fingerprint) => new()
	{
		Seeder = "Items", EntityType = type, StableKey = key, AppliedFingerprint = fingerprint, Module = "sample"
	};

	[TestMethod]
	public void CollectionRecipe_RequiresKnownInputsToolsAndAllOutputs()
	{
		var collection = Read();
		var valid = Recipe();
		collection.ValidateRecipe(valid, _ => false);
		void Reject(CatalogueRecipeDefinition recipe) =>
			Assert.ThrowsExactly<InvalidDataException>(() => collection.ValidateRecipe(recipe, _ => false));
		Reject(valid with { Inputs = [new CatalogueItemRecipeInput("bucket", 1)] });
		Reject(valid with { Tools = [new CatalogueItemRecipeTool("sieve", DesiredItemState.Held)] });
		Reject(valid with { Tools = [new CatalogueTagRecipeTool("Press", DesiredItemState.InRoom)] });
		Reject(valid with { Products = [new CatalogueLiquidRecipeProduct("jug", 1, null, "cider", 0.5)] });
		Reject(valid with { Products = [new CatalogueLiquidRecipeProduct("bottle", 1, null, "juice", 0.5)] });
		Reject(valid with { Products = [new CatalogueProgCookedRecipeProduct("selector", false, [])] });
		Reject(valid with { FailProducts = [new CatalogueItemRecipeProduct("broken-jug", 1, null)] });
	}

	[TestMethod]
	public void CollectionRecipe_ChecksTheTagOnTheIngredientAndDistinguishesAPileTag()
	{
		var collection = Read();
		var recipe = Recipe() with
		{
			Inputs = [
				new CatalogueCommodityTagRecipeInput(500, "Fruit", "Basket", CatalogueCharacteristicMode.Any, []),
				new CatalogueLiquidTagRecipeInput("Drinking Water", 0.1)
			]
		};
		collection.ValidateRecipe(recipe, _ => true, tag => tag == "Fruit", tag => tag == "Drinking Water");
		Assert.ThrowsExactly<InvalidDataException>(() => collection.ValidateRecipe(recipe, _ => true, _ => false, _ => true));
		Assert.ThrowsExactly<InvalidDataException>(() => collection.ValidateRecipe(recipe, _ => true, _ => true, _ => false));

		var liver = CompiledRecipeCatalogue.Select(collection.Eras, true).Single(x => x.Metadata.StableKey == "staples/boiled_liver");
		var offal = (CatalogueCommodityRecipeInput)liver.Inputs[0];
		Assert.AreEqual("meat", offal.Material);
		Assert.AreEqual("Materials / Animal Product / Butchery Output / Offal", offal.PileTag);
	}

	[TestMethod]
	public void SuppliedToolTags_IncludeAncestorsAndDistinguishHomonyms()
	{
		var tags = new Dictionary<long, Tag>
		{
			[1] = new() { Id = 1, Name = "Cookware" },
			[2] = new() { Id = 2, Name = "Pan", ParentId = 1 },
			[3] = new() { Id = 3, Name = "Frypan", ParentId = 2 },
			[4] = new() { Id = 4, Name = "Pan" }
		};
		var tagsOnPan = ItemCollection.AvailableTags([3, 3], tags);
		Assert.IsTrue(tagsOnPan.Contains(2) && tagsOnPan.Contains(1));
		Assert.IsFalse(tagsOnPan.Contains(4));
		var names = ItemSeeder.CaptureTagNames("Cookware / Pan / Frypan").ToHashSet();
		Assert.IsTrue(names.Contains("Cookware / Pan") && names.Contains("Pan"));
		Assert.IsFalse(names.Contains("Mining / Pan"));
	}

	[TestMethod]
	public void CollectionResult_RejectsUnexpectedMissingAndDanglingStock()
	{
		var collection = Read();
		ItemSeederManifestEntry[] entries =
		[
			Entry("item", "jug"), Entry("item", "press"), Entry("craft", "squeeze"), Entry("liquid", "juice")
		];
		collection.ValidateResult(entries);
		Assert.ThrowsExactly<InvalidDataException>(() => collection.ValidateResult(entries.Skip(1)));
		Assert.ThrowsExactly<InvalidDataException>(() => collection.ValidateResult(entries.Append(Entry("item", "extra"))));
		Assert.ThrowsExactly<InvalidDataException>(() => collection.ValidateResult(
			entries.Skip(1).Append(Entry("item", "jug", "item:shards"))));
		var withOutfit = Read(Sample.Replace("\"outfits\": []", "\"outfits\": [\"kit\"]"));
		Assert.ThrowsExactly<InvalidDataException>(() => withOutfit.ValidateResult(
			entries.Append(Entry("outfit", "kit", "item:apron"))));
	}

	[TestMethod]
	public void CollectionBaseline_TracksSelectedAndSupportingDefinitionsWithoutUnrelatedStock()
	{
		var collection = Read();
		var owned = new[] { Managed("prog", "test-gate", "world-local") };
		var jug = Entry("item", "jug");
		var prog = Entry("prog", "test-gate");
		string Baseline(params ItemSeederManifestEntry[] entries) => ItemSeeder.CollectionBaseline(collection,
			new ItemSeederManifestDocument("1", "", DateTime.UnixEpoch, entries), owned);
		var original = Baseline(jug, prog);
		Assert.AreEqual(original, Baseline(prog, jug, Entry("item", "unrelated")));
		Assert.AreNotEqual(original, Baseline(jug with { Fingerprint = "revised" }, prog));
		Assert.AreNotEqual(original, Baseline(jug, prog with { Fingerprint = "revised" }));
		Assert.AreNotEqual(original, Baseline(jug, prog, Entry("liquid", "juice")));
	}

	[TestMethod]
	public void UninstalledItems_CountsOnlyAttemptedPrototypesMissingFromTheWorld()
	{
		var installed = new Dictionary<string, GameItemProto>(StringComparer.OrdinalIgnoreCase)
		{
			["PRESS"] = new() { Id = 1 },
			["unrelated"] = new() { Id = 2 }
		};
		ItemSeederManifestEntry[] attempted = [Entry("item", "jug"), Entry("item", "press"), Entry("liquid", "juice")];
		CollectionAssert.AreEqual(new[] { "jug" }, ItemSeeder.UninstalledItems(attempted, installed));
		installed["jug"] = new() { Id = 3 };
		Assert.IsEmpty(ItemSeeder.UninstalledItems(attempted, installed));
	}

	[TestMethod]
	public void EraBaseline_SeparatesLiveFingerprintsFromCompiledDefinitionsAndTracksScopeChanges()
	{
		var item = Entry("item", "jug");
		var foreign = Entry("item", "another") with { EraAdmissions = ["industrial"] };
		var addition = Entry("outfit", "kit");
		var installed = Managed("item", "jug", "world-specific fingerprint");
		var support = Managed("prog", "local-reference", "world-specific program");
		var retired = Managed("prog", "superseded", "previous");
		retired.Retired = true;
		var marker = Managed("era-selection", "medieval", "metadata");
		string Baseline(SeederManagedRecord[] records, params ItemSeederManifestEntry[] entries) =>
			ItemSeeder.EraBaseline(["medieval"], new ItemSeederManifestDocument("1", "", DateTime.UnixEpoch, entries), records);
		var initial = Baseline([installed, support], item);
		Assert.AreEqual(initial, Baseline([support, retired, installed, marker], foreign, item));
		Assert.AreNotEqual(initial, Baseline([installed, support], item with { Fingerprint = "new stock" }));
		Assert.AreNotEqual(initial, Baseline([installed, support], item, addition));
		Assert.AreNotEqual(initial, Baseline([installed], item));
		installed.AppliedFingerprint = "reconciled version";
		Assert.AreNotEqual(initial, Baseline([installed, support], item));
	}

	[TestMethod]
	[TestCategory("Integration")]
	public void ShippedCollection_CapturesOnlySelectedStockAndResolvesEveryPhysicalDependency()
	{
		var collection = ItemCollection.Load("collection:mirandola-1511");
		using var context = ItemSeederProgram.CreateItemManifestCaptureContext();
		var seeder = new ItemSeeder();
		var manifest = seeder.CaptureManifest(context, ItemSeederManifestCatalogue.FindRepositoryRoot(), collection.Answer);
		collection.ValidateResult(manifest.Entries);
		var items = manifest.Entries.Where(x => x.EntityType == "item").Select(x => x.StableKey).ToHashSet(StringComparer.OrdinalIgnoreCase);
		Assert.IsTrue(items.SetEquals(collection.Items));
		foreach (var entry in manifest.Entries)
		foreach (var requirement in entry.Dependencies.Where(x => x.StartsWith("item:", StringComparison.OrdinalIgnoreCase)))
			Assert.IsTrue(items.Contains(requirement[5..]), $"{entry.StableKey} needs {requirement}.");
		var selected = CompiledRecipeCatalogue.Select(collection.Eras, true)
			.Where(x => collection.Crafts.Contains(x.Metadata.StableKey))
			.ToArray();
		Assert.AreEqual(collection.Crafts.Count, selected.Length);
		foreach (var recipe in selected)
		{
			Assert.AreNotEqual(recipe.Name, recipe.Blurb, recipe.Metadata.StableKey);
			AssertDryItemMass(recipe, seeder);
		}
	}

	// Liquids, cooked dishes and scripts have different yield rules. A fixed dry object must
	// account for its material, including every unit of a multi-item input or product.
	private static void AssertDryItemMass(CatalogueRecipeDefinition recipe, ItemSeeder seeder)
	{
		if (recipe.Products.Any(x => x is not CatalogueItemRecipeProduct) ||
			recipe.Inputs.Any(x => x is not (CatalogueCommodityRecipeInput or CatalogueCommodityTagRecipeInput or CatalogueItemRecipeInput)))
			return;

		var supplied = recipe.Inputs.Sum(input => input switch
		{
			CatalogueCommodityRecipeInput material => material.Grams,
			CatalogueCommodityTagRecipeInput tagged => tagged.Grams,
			CatalogueItemRecipeInput item => item.Quantity * seeder.CapturedItemWeightForTesting(item.ItemStableReference),
			_ => throw new InvalidOperationException()
		});
		var produced = recipe.Products.Cast<CatalogueItemRecipeProduct>()
			.Sum(item => item.Quantity * seeder.CapturedItemWeightForTesting(item.ItemStableReference));
		Assert.IsTrue(supplied >= produced, $"{recipe.Metadata.StableKey} consumes {supplied}g and makes {produced}g.");
	}

	[TestMethod]
	public void RenaissanceAndShippedCollection_PhaseTextReferencesOnlyExistingSlots()
	{
		var collection = ItemCollection.Load("collection:mirandola-1511");
		var recipes = CompiledRecipeCatalogue.Select(new HashSet<string> { "renaissance" }, true)
			.Concat(CompiledRecipeCatalogue.Select(collection.Eras, true).Where(x => collection.Crafts.Contains(x.Metadata.StableKey)))
			.DistinctBy(x => x.Metadata.StableKey);
		var slot = new Regex(@"\$([itpf])(\d+)", RegexOptions.CultureInvariant);
		foreach (var recipe in recipes)
		foreach (var phase in recipe.Phases)
		foreach (var text in new[] { phase.Echo, phase.FailEcho })
		foreach (Match match in slot.Matches(text))
		{
			var count = match.Groups[1].Value switch
			{
				"i" => recipe.Inputs.Count,
				"t" => recipe.Tools.Count,
				"p" => recipe.Products.Count,
				"f" => recipe.FailProducts.Count,
				_ => throw new InvalidOperationException()
			};
			var index = int.Parse(match.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture);
			Assert.IsTrue(index > 0 && index <= count, $"{recipe.Metadata.StableKey} has no {match.Value} in {text}");
		}
	}

	[TestMethod]
	public void FoundationRecipes_UseAppropriateToolsAndLampFuelWhileRetainingTheirStableKeys()
	{
		var stock = CompiledRecipeCatalogue.Select(new HashSet<string> { "renaissance" }, true)
			.ToDictionary(x => x.Metadata.StableKey);
		var lamp = stock["Cooking/light lit clay oil lamp"];
		Assert.IsTrue(lamp.UseExplicitStableReference);
		Assert.AreEqual("light a clay oil lamp", lamp.Name);
		Assert.IsTrue(lamp.Inputs.OfType<CatalogueLiquidRecipeInput>().Any(x => x.Liquid == "olive oil" && x.Litres > 0));
		CollectionAssert.AreEquivalent(new[] { "Hammer", "Stone Chisel" }, stock["Crafting/make rotary hand quern"]
			.Tools.Cast<CatalogueTagRecipeTool>().Select(x => x.Tag).ToArray());
	}
}
