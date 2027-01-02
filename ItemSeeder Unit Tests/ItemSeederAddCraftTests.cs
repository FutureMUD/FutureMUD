#nullable enable

using DatabaseSeeder;
using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Body;
using MudSharp.Database;
using MudSharp.FutureProg;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Models;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Knowledge;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class ItemSeederAddCraftTests
{
	private static FuturemudDatabaseContext BuildContext()
	{
		DbContextOptions<FuturemudDatabaseContext> options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString())
			.ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
			.Options;
		return new FuturemudDatabaseContext(options);
	}

	private static void SeedPrerequisites(FuturemudDatabaseContext context)
	{
		context.Accounts.Add(new Account
		{
			Id = 1,
			Name = "SeederTest",
			Password = "password",
			Salt = 1,
			AccessStatus = 0,
			Email = "seeder@example.com",
			LastLoginIp = "127.0.0.1",
			FormatLength = 80,
			InnerFormatLength = 78,
			UseMxp = false,
			UseMsp = false,
			UseMccp = false,
			ActiveCharactersAllowed = 1,
			UseUnicode = true,
			TimeZoneId = "UTC",
			CultureName = "en-AU",
			RegistrationCode = string.Empty,
			IsRegistered = true,
			RecoveryCode = string.Empty,
			UnitPreference = "metric",
			CreationDate = DateTime.UtcNow,
			PageLength = 22,
			PromptType = 0,
			TabRoomDescriptions = false,
			CodedRoomDescriptionAdditionsOnNewLine = false,
			CharacterNameOverlaySetting = 0,
			AppendNewlinesBetweenMultipleEchoesPerPrompt = false,
			ActLawfully = false,
			HasBeenActiveInWeek = true,
			HintsEnabled = true,
			AutoReacquireTargets = false
		});

		context.TraitDefinitions.Add(new TraitDefinition
		{
			Id = 1,
			Name = "Crafting",
			Type = 0,
			OwnerScope = 0,
			TraitGroup = "Crafting",
			ChargenBlurb = string.Empty,
			ValueExpression = string.Empty
		});

		context.Tags.AddRange(
			Tag(1, "Ingredient"),
			Tag(2, "Variable Ingredient"),
			Tag(3, "Repairable"),
			Tag(4, "Flexible Material"),
			Tag(5, "Fabric"),
			Tag(6, "Metal Pile"),
			Tag(7, "Water Source"),
			Tag(8, "Tool Tag"),
			Tag(9, "Scrap Metal")
		);

		context.Materials.AddRange(
			Material(1, "iron"),
			Material(2, "clay"),
			Material(3, "oak")
		);

		context.Liquids.Add(Liquid(1, "Water"));
		context.Currencies.Add(new Currency { Id = 1, Name = "test coins", BaseCurrencyToGlobalBaseCurrencyConversion = 1.0M });
		context.NpcTemplates.Add(new NpcTemplate
		{
			Id = 1,
			Name = "test assistant",
			Type = "Test",
			Definition = "<Definition />",
			RevisionNumber = 0,
			EditableItem = Editable()
		});
		context.BloodModels.Add(new BloodModel { Id = 1, Name = "ABO" });

		context.CharacteristicDefinitions.AddRange(
			CharacteristicDefinition(1, "Colour"),
			CharacteristicDefinition(2, "Origin"),
			CharacteristicDefinition(3, "Fine Colour", parentId: 1)
		);
		context.CharacteristicValues.AddRange(
			CharacteristicValue(1, 1, "red"),
			CharacteristicValue(2, 1, "blue"),
			CharacteristicValue(3, 2, "mine"),
			CharacteristicValue(4, 1, "bone white")
		);

		var alwaysTrue = Prog(1, "AlwaysTrue", ProgVariableTypes.Boolean, "return true");
		alwaysTrue.Category = "Utility";
		alwaysTrue.Subcategory = "General";
		context.FutureProgs.AddRange(
			alwaysTrue,
			Prog(2, "AlwaysText", ProgVariableTypes.Text, @"return ""No."""),
			Prog(3, "OnFinish", ProgVariableTypes.Void, string.Empty),
			Prog(4, "OnStart", ProgVariableTypes.Void, string.Empty),
			Prog(5, "OnCancel", ProgVariableTypes.Void, string.Empty),
			Prog(6, "SelectColour", ProgVariableTypes.Text, @"return ""red"""),
			Prog(7, "SetupNpc", ProgVariableTypes.Void, string.Empty),
			Prog(8, "LoadCraftProducts", ProgVariableTypes.Void, string.Empty)
		);

		context.GameItemProtos.AddRange(
			Item(100, "plain input item", "a plain input item", "iron"),
			Item(101, "simple product", "a simple test product", "iron"),
			Item(102, "cooked product", "a cooked test product", "iron"),
			Item(103, "variable product", "a variable test product", "iron"),
			Item(104, "input variable product", "an input-variable test product", "iron"),
			Item(105, "prog variable product", "a prog-variable test product", "iron"),
			Item(106, "failed product", "a failed test product", "clay"),
			Item(107, "test hammer", "a test hammer", "iron")
		);

		context.SaveChanges();
	}

	private static void AddSkillTrait(FuturemudDatabaseContext context, long id, string name)
	{
		context.TraitDefinitions.Add(new TraitDefinition
		{
			Id = id,
			Name = name,
			Type = 0,
			OwnerScope = 0,
			TraitGroup = "Crafting",
			ChargenBlurb = string.Empty,
			ValueExpression = string.Empty
		});
		context.SaveChanges();
	}

	private static Tag Tag(long id, string name)
	{
		return new Tag { Id = id, Name = name };
	}

	private static Material Material(long id, string name)
	{
		return new Material
		{
			Id = id,
			Name = name,
			MaterialDescription = name,
			Type = 0,
			BehaviourType = 0,
			Density = 1.0,
			Organic = true,
			ResidueSdesc = string.Empty,
			ResidueDesc = string.Empty,
			ResidueColour = "grey"
		};
	}

	private static Liquid Liquid(long id, string name)
	{
		return new Liquid
		{
			Id = id,
			Name = name,
			Description = name,
			LongDescription = name,
			TasteText = string.Empty,
			VagueTasteText = string.Empty,
			SmellText = string.Empty,
			VagueSmellText = string.Empty,
			Density = 1.0,
			Organic = false,
			DisplayColour = "blue",
			DampDescription = string.Empty,
			WetDescription = string.Empty,
			DrenchedDescription = string.Empty,
			DampShortDescription = string.Empty,
			WetShortDescription = string.Empty,
			DrenchedShortDescription = string.Empty,
			SurfaceReactionInfo = string.Empty
		};
	}

	private static CharacteristicDefinition CharacteristicDefinition(long id, string name, long? parentId = null)
	{
		return new CharacteristicDefinition
		{
			Id = id,
			Name = name,
			ParentId = parentId,
			Type = 0,
			Pattern = string.Empty,
			Description = name,
			Model = string.Empty,
			Definition = string.Empty
		};
	}

	private static CharacteristicValue CharacteristicValue(long id, long definitionId, string name)
	{
		return new CharacteristicValue
		{
			Id = id,
			Name = name,
			DefinitionId = definitionId,
			Value = name,
			AdditionalValue = string.Empty,
			Pluralisation = 0
		};
	}

	private static MudSharp.Models.FutureProg Prog(long id, string name, ProgVariableTypes returnType, string text)
	{
		return new MudSharp.Models.FutureProg
		{
			Id = id,
			FunctionName = name,
			Category = "Test",
			Subcategory = "Test",
			FunctionComment = string.Empty,
			FunctionText = text,
			ReturnType = (long)returnType,
			StaticType = (int)FutureProgStaticType.NotStatic,
			AcceptsAnyParameters = false,
			Public = true
		};
	}

	private static MudSharp.Models.GameItemProto Item(long id, string name, string shortDescription, string material)
	{
		return new GameItemProto
		{
			Id = id,
			Name = name,
			Keywords = name,
			MaterialId = material == "clay" ? 2 : 1,
			EditableItem = Editable(),
			RevisionNumber = 0,
			Size = 0,
			Weight = 1.0,
			ReadOnly = false,
			LongDescription = string.Empty,
			BaseItemQuality = 0,
			CustomColour = string.Empty,
			MorphTimeSeconds = 0,
			MorphEmote = string.Empty,
			ShortDescription = shortDescription,
			FullDescription = string.Empty,
			PermitPlayerSkins = false,
			CostInBaseCurrency = 0.0M,
			IsHiddenFromPlayers = false,
			PlanarData = string.Empty
		};
	}

	private static EditableItem Editable()
	{
		return new EditableItem
		{
			RevisionNumber = 0,
			RevisionStatus = 4,
			BuilderAccountId = 1,
			BuilderDate = DateTime.UtcNow,
			BuilderComment = "test",
			ReviewerAccountId = 1,
			ReviewerComment = "test",
			ReviewerDate = DateTime.UtcNow
		};
	}

	private static (int Seconds, string Echo, string FailEcho)[] BasicPhases()
	{
		return [(5, "$0 work|works.", "$0 fail|fails.")];
	}

	private static string[] BasicInputs()
	{
		return ["Tag - 1x an item with the Ingredient tag"];
	}

	private static string[] BasicTools()
	{
		return ["TagTool - Held - an item with the Tool Tag tag"];
	}

	private static string[] BasicProducts()
	{
		return ["SimpleProduct - 1x a simple test product (#101)"];
	}

	[TestMethod]
	public void MedicalStock_UsesSpecificIngredientsToolsAndIndependentSupplies()
	{
		var recipes = CompiledRecipeCatalogue.Select(new HashSet<string> { "antiquity", "medieval", "renaissance", "earlymodern" }, true)
			.Where(recipe => recipe.MedicalSupply).ToArray();
		var infirmary = recipes.Where(recipe => recipe.Category == "Infirmary Stores").ToArray();
		Assert.AreEqual(45, infirmary.Select(recipe => recipe.Metadata.StableKey).Distinct().Count());
		Assert.IsFalse(infirmary.SelectMany(recipe => recipe.Tools).OfType<CatalogueTagRecipeTool>()
			.Any(tool => tool.Tag.Contains("Ruler") || tool.Tag.Contains("Quill")));
		CatalogueRecipeDefinition Producing(string key) => recipes.Single(recipe =>
			recipe.Products.OfType<CatalogueItemRecipeProduct>().Any(product => product.ItemStableReference == key));

		var compress = Producing("medieval_medical_wool_pressure_compress");
		Assert.AreEqual("Shears", ((CatalogueTagRecipeTool)compress.Tools.Single()).Tag);
		Assert.AreEqual("wool", ((CatalogueCommodityRecipeInput)compress.Inputs.Single()).Material);
		CollectionAssert.Contains(Historical05Stock.MedievalMedicalWoolPressureCompress().Components.ToArray(), "Tend_Single");
		foreach (var (item, component) in new[]
		         {
			         (Historical05Stock.MedievalMedicalFieldBandagePacket(), "Dressing_Bandage_Tend"),
			         (Historical05Stock.MedievalMedicalMonasticDressingPacket(), "Dressing_Bandage_Clean")
		         })
		{
			CollectionAssert.AreEquivalent(new[] { "Holdable", "Destroyable_Misc", component }, item.Components.ToArray());
		}
		Assert.AreEqual("medieval_medical_clean_linen_dressing_stock",
			((CatalogueItemRecipeInput)Producing("medieval_medical_field_bandage_packet").Inputs.Single()).ItemStableReference);
		var bolus = Producing("antiquity_willow_bark_packets");
		Assert.AreEqual("Medicine/prepare some willow bark tea packets", bolus.Metadata.StableKey);
		Assert.AreEqual("prepare some willow bark tea packets", bolus.PreviousName);
		CollectionAssert.AreEquivalent(new[] { "willow", "linen" },
			bolus.Inputs.Cast<CatalogueCommodityRecipeInput>().Select(input => input.Material).ToArray());
		var roll = MedicalStock.Batch002().Single(item => item.Metadata.StableKey == "renaissance_medical_farrier_medicine_roll");
		CollectionAssert.AreEquivalent(new[] { "Holdable", "Destroyable_Misc", "Container_Pouch" }, roll.Components.ToArray());
		foreach (var (key, material) in new[]
		         {
			         ("medieval_medical_aloe_burn_dressing", "aloe vera"),
			         ("medieval_medical_honeyed_linen_dressing", "honey"),
			         ("renaissance_drug_rosewater_compress", "rose"),
			         ("renaissance_medical_padded_splint", "wood"),
			         ("renaissance_medical_chamomile_stock", "paper")
		         })
		{
			Assert.IsTrue(Producing(key).Inputs.OfType<CatalogueCommodityRecipeInput>().Any(input => input.Material == material), key);
		}
		var splint = MedicalStock.Batch002().Single(item => item.Metadata.StableKey == "renaissance_medical_padded_splint");
		CollectionAssert.AreEquivalent(new[] { "lforearm", "rforearm", "lshin", "rshin" },
			splint.Components.SelectMany(ItemSeeder.SupportLocations).ToArray());
		foreach (var item in new[]
		         {
			         Historical05Stock.MedievalMedicalCuppingKit(), Historical05Stock.MedievalMedicalCauteryKit(),
			         Historical05Stock.MedievalMedicalFineSuturingCase(), roll
		         })
		{
			Assert.IsTrue(item.Components.Any(component => component.StartsWith("Container_")));
			Assert.IsFalse(item.Tags.Any(tag => tag.StartsWith("Functions / Tools")));
			// The same description is shown by "look in" after stocking the case.
			Assert.IsFalse(item.FullDescription.Contains("empty", StringComparison.OrdinalIgnoreCase));
		}
	}

	[TestMethod]
	public void MedicalFill_RejectsAmbiguousVesselsAndBrokenPhasesBeforeBinding()
	{
		var input = new CatalogueItemRecipeInput("bottle", 1) { RequireEmptyLiquidContainer = true };
		var product = new CatalogueLiquidRecipeProduct("bottle", 1, null, "Water", 0.1) { FillExistingVessel = true };
		var recipe = Recipes01Stock.PotteryMakeUnlitWorkshopHearth() with
		{
			MedicalSupply = true,
			Inputs = [input],
			Products = [product],
			FailProducts = [],
			FailPhase = 1,
			Phases = [new(10, "$0 fill|fills $i1.", "$0 stop|stops.", ExertionLevel.Stasis, 0)]
		};
		CatalogueValidator.Validate(recipe);
		foreach (var invalid in new[]
		         {
			         recipe with { Inputs = [input with { RequireEmptyLiquidContainer = false }] },
			         recipe with { Inputs = [input, input] },
			         recipe with { Inputs = [input with { ItemStableReference = "jar" }] },
			         recipe with { Products = [product with { Quantity = 2 }] },
			         recipe with { FailProducts = [product] },
			         recipe with { Phases = [recipe.Phases[0] with { FailEcho = "$0 discard|discards $p1." }] },
			         recipe with { Phases = [recipe.Phases[0] with { FailEcho = "$0 salvage|salvages $f1." }] },
			         recipe with { Tools = [], Phases = [recipe.Phases[0] with { Echo = "$0 use|uses $t1." }] }
		         })
			Assert.ThrowsExactly<System.IO.InvalidDataException>(() => CatalogueValidator.Validate(invalid));
	}

	[TestMethod]
	public void MedicalVessels_RequirePortableUnfilledCapacityIncludingWeight()
	{
		var bottle = new GameItemComponentProto
		{
			Type = "Liquid Container",
			Definition = """<Definition LiquidCapacity="0.1" WeightLimit="110" DefaultLiquid="0" />"""
		};
		var hold = new GameItemComponentProto { Type = "Holdable" };
		Assert.IsTrue(ItemSeeder.CompatibleVessel([hold, bottle], 0.1, 1000));
		Assert.IsFalse(ItemSeeder.CompatibleVessel([hold, bottle], 0.11, 1000));
		Assert.IsFalse(ItemSeeder.CompatibleVessel([hold, bottle], 0.1, 1200));
		Assert.IsFalse(ItemSeeder.CompatibleVessel([hold, bottle, new() { Type = "Stackable" }], 0.1, 1000));
		Assert.IsFalse(ItemSeeder.CompatibleVessel([bottle], 0.1, 1000));
		bottle.Definition = """<Definition LiquidCapacity="0.1" DefaultLiquid="1" />""";
		Assert.IsFalse(ItemSeeder.CompatibleVessel([hold, bottle], 0.1, 1000));
	}

	[TestMethod]
	public void MedicalFill_RerunPreservesBindingsAndActiveWorkBlocksReplacement()
	{
		using var context = BuildContext();
		SeedPrerequisites(context);
		context.GameItemProtos.Single(x => x.Id == 100).UniqueName = "bottle";
		context.GameItemComponentProtos.Add(new GameItemComponentProto
		{
			Id = 50, Type = "ActiveCraft", Name = "ActiveCraft", Definition = "<Definition />",
			Description = "In progress", EditableItem = Editable()
		});
		context.SaveChanges();
		var recipe = Recipes01Stock.PotteryMakeUnlitWorkshopHearth() with
		{
			MedicalSupply = true, UseExplicitStableReference = true,
			Gate = new CatalogueTraitRecipeGate("Crafting", 10),
			Inputs = [new CatalogueItemRecipeInput("bottle", 1)
			{
				RequireEmptyLiquidContainer = true, Compatibility = new("1x a bottle (@bottle)", ["emptyliquid"])
			}],
			Tools = [],
			Products = [new CatalogueLiquidRecipeProduct("bottle", 1, null, "Water", 0.1)
			{
				FillExistingVessel = true, Compatibility = new("1x a bottle (@bottle) filled with 100 millilitres of Water", [])
			}],
			FailProducts = [], FailPhase = 1,
			Phases = [new(10, "$0 fill|fills $i1.", "$0 stop|stops.", ExertionLevel.Stasis, 0)]
		};
		Craft Install(CatalogueRecipeDefinition definition)
		{
			context.ChangeTracker.Clear();
			var craft = new ItemSeeder().InstallCatalogueRecipeForTesting(context, definition);
			context.SaveChanges();
			return craft;
		}

		var first = Install(recipe);
		var product = first.CraftProducts.Single();
		Assert.AreEqual("FillVessel", product.ProductType);
		Assert.AreEqual(100L, (long)XElement.Parse(product.Definition).Element("ProductProducedId")!);
		Assert.IsTrue((bool)XElement.Parse(first.CraftInputs.Single().Definition).Element("RequireEmptyLiquidContainer")!);
		context.GameItemComponents.Add(new GameItemComponent
		{
			GameItemComponentProtoId = 50, GameItemId = 700,
			Definition = $"<Definition><Craft>{first.Id}</Craft><CraftRevision>{first.RevisionNumber}</CraftRevision></Definition>"
		});
		context.SaveChanges();
		var second = Install(recipe);
		Assert.AreEqual(first.Id, second.Id);
		Assert.AreEqual(first.CraftInputs.Single().Id, second.CraftInputs.Single().Id);
		Assert.AreEqual(product.Id, second.CraftProducts.Single().Id);
		Assert.AreEqual(first.AppearInCraftsListProgId, second.AppearInCraftsListProgId);
		Assert.AreEqual(first.CanUseProgId, second.CanUseProgId);
		Assert.AreEqual(first.WhyCannotUseProgId, second.WhyCannotUseProgId);
		var error = Assert.ThrowsExactly<InvalidOperationException>(() => Install(recipe with { Blurb = "New instructions." }));
		StringAssert.Contains(error.Message, "in progress");
		context.ChangeTracker.Clear();
		Assert.AreEqual(product.Id, context.CraftProducts.Single().Id);
		Assert.AreEqual(first.Blurb, context.Crafts.Single().Blurb);
	}

	[TestMethod]
	public void SimpleItemInput_EmptyVesselIsExplicitAndLeavesLegacyInputsUnchanged()
	{
		using var context = BuildContext();
		SeedPrerequisites(context);
		var craft = new ItemSeeder().AddCraftFromImportsForTesting(context, "fill a vessel", "Testing",
			BasicPhases(), ["SimpleItem - 1x a plain input item (#100)", "SimpleItem - 1x a plain input item (#100); emptyliquid"],
			BasicTools(), BasicProducts(), []);
		var inputs = craft.CraftInputs.OrderBy(x => x.OriginalAdditionTime).Select(x => XElement.Parse(x.Definition)).ToArray();
		Assert.IsNull(inputs[0].Element("RequireEmptyLiquidContainer"));
		Assert.IsTrue((bool)inputs[1].Element("RequireEmptyLiquidContainer")!);
	}

	[TestMethod]
	public void ItemSeeder_AddCraft_ParsesInputToolAndProductImportGrammar()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);

		var craft = new ItemSeeder().AddCraftFromImportsForTesting(
			context,
			"test comprehensive craft",
			"Testing",
			BasicPhases(),
			[
				"Tag - 2x an item with the Ingredient tag; quality 2.5",
				"TagVariable - 1x an item with the Variable Ingredient tag with variable Colour",
				"ConditionRepair - 25% repair of an item with the Repairable tag",
				"SimpleItem - 1x a plain input item (#100)",
				"SimpleMaterial - 1x an item made of iron",
				"SimpleMaterial - 1x an item with material tagged as Flexible Material",
				"Commodity - 1 kilogram 250 grams of iron; piletag Metal Pile; characteristic Colour red; characteristic Origin any",
				"CommodityTag - 500 grams of a material tagged as Fabric; characteristic none",
				"LiquidUse - 1 litre 250 millilitres of Water",
				"LiquidTagUse - 500 millilitres of a liquid tagged Water Source"
			],
			[
				"TagTool - Held - an item with the Tool Tag tag; quality 3.25; usetool off",
				"SimpleTool - InRoom - a test hammer (#107); quality 0.75; usetool on"
			],
			[
				"SimpleProduct - 1x a simple test product (#101)",
				"CookedFoodProduct - 1x a cooked test product (#102); ingredient $i1=vegetable; purify off",
				"LiquidProduct - 1x a simple test product (#101) filled with 750 millilitres of Water",
				"SimpleVariableProduct - 1x a variable test product (#103); variable Colour=$i2",
				"InputVariableProduct - 1x an input-variable test product (#104); variable Colour=$i2; specific Colour: a plain input item (#100)=red",
				"ProgVariableProduct - 1x a prog-variable test product (#105); variable Colour=SelectColour",
				"CommodityProduct - 250 grams of iron commodity; tag Scrap Metal; characteristic Colour=red; characteristic Origin from $i7",
				"MoneyProduct - 12.50 of test coins",
				"NPCProduct - 1x test assistant (#1); prog SetupNpc",
				"Prog - LoadCraftProducts",
				"DNATest - compare $i9 and $i10",
				"BloodTyping - test $i9 against ABO blood model",
				"ScrapInput - 35% by weight of 1x a plain input item (#100) ($i4); tag Scrap Metal",
				"UnusedInput - 45% of 2x an item with the Ingredient tag ($i1)"
			],
			["SimpleProduct - 1x a failed test product (#106)"],
			failProductMaterialInputIndexes: [(1, 5)]
		);

		Assert.AreEqual(10, craft.CraftInputs.Count);
		Assert.AreEqual(2, craft.CraftTools.Count);
		Assert.AreEqual(15, craft.CraftProducts.Count);
		Assert.AreEqual(2.5, craft.CraftInputs.OrderBy(x => x.OriginalAdditionTime).First().InputQualityWeight);

		var exactMaterial = XElement.Parse(craft.CraftInputs.Single(x =>
			x.InputType == "SimpleMaterial" && XElement.Parse(x.Definition).Element("TargetMaterial")!.Value == "1").Definition);
		Assert.AreEqual("0", exactMaterial.Element("TargetMaterialTag")!.Value);

		var taggedMaterial = XElement.Parse(craft.CraftInputs.Single(x =>
			x.InputType == "SimpleMaterial" && XElement.Parse(x.Definition).Element("TargetMaterialTag")!.Value == "4").Definition);
		Assert.AreEqual("0", taggedMaterial.Element("TargetMaterial")!.Value);

		var commodity = XElement.Parse(craft.CraftInputs.Single(x => x.InputType == "Commodity").Definition);
		Assert.AreEqual("6", commodity.Element("CommodityPileTag")!.Value);
		Assert.AreEqual("specific", commodity.Element("Characteristics")!.Attribute("mode")!.Value);
		Assert.AreEqual(2, commodity.Element("Characteristics")!.Elements("Characteristic").Count());

		var commodityTag = XElement.Parse(craft.CraftInputs.Single(x => x.InputType == "CommodityTag").Definition);
		Assert.AreEqual("none", commodityTag.Element("Characteristics")!.Attribute("mode")!.Value);

		var tagTool = craft.CraftTools.Single(x => x.ToolType == "TagTool");
		Assert.AreEqual(3.25, tagTool.ToolQualityWeight);
		Assert.IsFalse(tagTool.UseToolDuration);
		var simpleTool = craft.CraftTools.Single(x => x.ToolType == "SimpleTool");
		Assert.AreEqual(0.75, simpleTool.ToolQualityWeight);
		Assert.IsTrue(simpleTool.UseToolDuration);

		CollectionAssert.IsSubsetOf(
			new[]
			{
				"SimpleProduct", "CookedFoodProduct", "LiquidProduct", "SimpleVariableProduct", "InputVariable", "ProgVariableProduct",
				"CommodityProduct", "MoneyProduct", "NPCProduct", "Prog", "DNATest", "BloodTyping", "ScrapInput",
				"UnusedInput"
			},
			craft.CraftProducts.Select(x => x.ProductType).Distinct().ToArray()
		);

		var commodityProduct = XElement.Parse(craft.CraftProducts.Single(x => x.ProductType == "CommodityProduct").Definition);
		Assert.AreEqual("9", commodityProduct.Element("Tag")!.Value);
		Assert.AreEqual("6", commodityProduct.Element("Characteristics")!.Elements("Characteristic").Single(x => x.Attribute("definition")!.Value == "2").Attribute("input")!.Value);
		var liquidProduct = XElement.Parse(craft.CraftProducts.Single(x => x.ProductType == "LiquidProduct").Definition);
		Assert.AreEqual("101", liquidProduct.Element("ProductProducedId")!.Value);
		Assert.AreEqual("1", liquidProduct.Element("Liquid")!.Value);
		Assert.AreEqual("0.75", liquidProduct.Element("LiquidVolume")!.Value);
		Assert.AreEqual(4, craft.CraftProducts.Single(x => x.IsFailProduct).MaterialDefiningInputIndex);
	}

	[TestMethod]
	public void ItemSeeder_AddCraft_AllowsChildCharacteristicDefinitionsToUseParentValues()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);

		Assert.IsFalse(context.CharacteristicValues.Any(x => x.DefinitionId == 3 && x.Name == "bone white"));

		var craft = new ItemSeeder().AddCraftFromImportsForTesting(
			context,
			"test inherited characteristic craft",
			"Testing",
			BasicPhases(),
			["Commodity - 250 grams of iron; characteristic Fine Colour bone white"],
			BasicTools(),
			["CommodityProduct - 200 grams of iron commodity; tag Scrap Metal; characteristic Fine Colour=bone white"],
			[]
		);

		var commodityInput = XElement.Parse(craft.CraftInputs.Single(x => x.InputType == "Commodity").Definition);
		var inputCharacteristic = commodityInput.Element("Characteristics")!.Elements("Characteristic").Single();
		Assert.AreEqual("3", inputCharacteristic.Attribute("definition")!.Value);
		Assert.AreEqual("4", inputCharacteristic.Attribute("value")!.Value);

		var commodityProduct = XElement.Parse(craft.CraftProducts.Single(x => x.ProductType == "CommodityProduct").Definition);
		var productCharacteristic = commodityProduct.Element("Characteristics")!.Elements("Characteristic").Single();
		Assert.AreEqual("3", productCharacteristic.Attribute("definition")!.Value);
		Assert.AreEqual("4", productCharacteristic.Attribute("value")!.Value);
		Assert.AreEqual("-1", productCharacteristic.Attribute("input")!.Value);
	}

	[TestMethod]
	public void ItemSeeder_AddCraft_MixedVariableProducts_UseExactSelectedValuesAndInputIndexes()
	{
		using var context = BuildContext();
		SeedPrerequisites(context);
		var craft = new ItemSeeder().AddCraftFromImportsForTesting(context,
			"test mixed colour craft", "Testing", BasicPhases(),
			["TagVariable - 1x an item with the Variable Ingredient tag with variable Colour"], BasicTools(),
			["SimpleVariableProduct - 1x a variable test product (#103); variable Colour=$i1; fixedvariable Origin=mine"],
			["SimpleVariableProduct - 1x a failed test product (#106); fixedvariable Fine Colour=bone white"]);
		var success = XElement.Parse(craft.CraftProducts.Single(x => !x.IsFailProduct).Definition);
		Assert.AreEqual("1", success.Element("Variable")!.Value);
		Assert.AreEqual("0", success.Element("Variable")!.Attribute("inputindex")!.Value);
		Assert.AreEqual("2", success.Element("FixedVariable")!.Value);
		Assert.AreEqual("3", success.Element("FixedVariable")!.Attribute("value")!.Value);
		var failure = XElement.Parse(craft.CraftProducts.Single(x => x.IsFailProduct).Definition);
		Assert.AreEqual("3", failure.Element("FixedVariable")!.Value);
		Assert.AreEqual("4", failure.Element("FixedVariable")!.Attribute("value")!.Value);
		Assert.AreEqual(0, failure.Elements("Variable").Count());
	}

	[TestMethod]
	public void CatalogueRecipe_ReassigningATradeKeepsOwnershipAndBindsAccessToTheInstalledSkill()
	{
		using var context = BuildContext();
		SeedPrerequisites(context);
		AddSkillTrait(context, 17, "Cookery");
		context.GameItemProtos.Single(x => x.Id == 101).UniqueName = "sample";
		context.Tags.Add(Tag(10, "Baking Tool"));
		context.SaveChanges();

		const string key = "Workshop/make sample";
		var gate = new CatalogueKnowledgeRecipeGate("Crafting", 12, "Workshop Practice", "Crafting", "Workshop",
			"Practice", "Practice in the workshop.", 1, Difficulty.Normal, Difficulty.Normal, LearnableType.LearnableFromTeacher);
		var original = new CatalogueRecipeDefinition
		{
			Metadata = new(key, "crafts", ["medieval"], ["item:sample"], ItemSeederOwnershipPolicy.StockAggregate,
				CatalogueReadiness.ProductionReady, "test", []),
			RequiredAnyEra = ["medieval"],
			Name = "make sample",
			Category = "Workshop",
			Blurb = "Make a sample.",
			Action = "making a sample",
			ActiveCraftItemSdesc = "an unfinished sample",
			Gate = gate,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.Fail,
			FailPhase = 2,
			Phases = [
				new(10, "$0 prepare|prepares $i1 with $t1.", "$0 prepare|prepares $i1 with $t1.", ExertionLevel.Stasis, 0),
				new(10, "$0 finish|finishes $p1.", "$0 stop|stops work.", ExertionLevel.Stasis, 0)
			],
			Inputs = [new CatalogueTagRecipeInput("Ingredient", 1) { Compatibility = new("1x an item with the Ingredient tag", []) }],
			Tools = [Tool("Tool Tag")],
			Products = [new CatalogueItemRecipeProduct("sample", 1, null) { Compatibility = new("1x a simple test product (@sample)", []) }],
			FailProducts = []
		};

		static CatalogueTagRecipeTool Tool(string tag) => new(tag, DesiredItemState.InRoom)
		{
			Compatibility = new($"InRoom - an item with the {tag} tag", [])
		};

		Craft Install(CatalogueRecipeDefinition recipe)
		{
			context.ChangeTracker.Clear();
			var craft = new ItemSeeder().InstallCatalogueRecipeForTesting(context, recipe);
			context.SaveChanges();
			return craft;
		}

		var before = Install(original);
		var knowledgeId = context.Knowledges.Single().Id;
		var revised = original with
		{
			UseExplicitStableReference = true,
			Category = "Baking",
			Gate = gate with { Trait = "Baking" },
			CheckTraitChoices = ["Baking", "Cooking"],
			Tools = [Tool("Baking Tool")]
		};

		void VerifyTrade(Craft craft, long traitId, string name)
		{
			Assert.AreEqual(before.Id, craft.Id);
			Assert.AreEqual("Baking", craft.Category);
			Assert.AreEqual(traitId, craft.CheckTraitId);
			Assert.AreEqual(knowledgeId, context.Knowledges.Single().Id);
			Assert.AreEqual(key, context.SeederManagedRecords.Single(x => x.EntityType == "craft").StableKey);
			Assert.AreEqual("10", XElement.Parse(craft.CraftTools.Single().Definition).Element("TargetItemTag")!.Value);
			foreach (var id in new[] { craft.AppearInCraftsListProgId, craft.CanUseProgId })
			{
				var text = context.FutureProgs.Single(x => x.Id == id).FunctionText;
				StringAssert.Contains(text, $"@x.Id == {knowledgeId}");
				StringAssert.Contains(text, $"GetTrait(@ch, ToTrait({traitId})) >= 12");
			}

			var why = context.FutureProgs.Single(x => x.Id == craft.WhyCannotUseProgId).FunctionText;
			StringAssert.Contains(why, "at least 12");
			StringAssert.Contains(why, name);
		}

		// Both trades use package aliases. The installed specialist must take precedence
		// even after the related trade has already been recorded for this same recipe.
		VerifyTrade(Install(revised), 17, "Cookery");
		AddSkillTrait(context, 18, "Baker");
		var specialist = Install(revised);
		VerifyTrade(specialist, 18, "Baker");
		Assert.AreNotEqual(before.CanUseProgId, specialist.CanUseProgId);
		var count = context.FutureProgs.Count();
		VerifyTrade(Install(revised), 18, "Baker");
		Assert.AreEqual(count, context.FutureProgs.Count());

		context.Crafts.Single().Blurb = "Our own workshop instructions.";
		context.SaveChanges();
		var preserved = Install(revised with { Category = "Changed again", CheckTraitChoices = ["Cooking"] });
		VerifyTrade(preserved, 18, "Baker");
		Assert.AreEqual("Our own workshop instructions.", preserved.Blurb);
		Assert.AreEqual(1, context.Crafts.Count());
	}

	[TestMethod]
	public void UpdraftKiln_CooksAndPottersRetainIndependentSkillsAndTheSameMaterialsOnRerun()
	{
		using var context = BuildContext();
		SeedPrerequisites(context);
		AddSkillTrait(context, 17, "Cookery");
		AddSkillTrait(context, 18, "Pottery");
		context.GameItemProtos.Single(x => x.Id == 100).UniqueName = "historic_updraft_kiln";
		context.GameItemProtos.Single(x => x.Id == 101).UniqueName = "historic_lit_updraft_kiln";
		context.SaveChanges();

		Craft Install(CatalogueRecipeDefinition recipe, long traitId, int minimum)
		{
			context.ChangeTracker.Clear();
			var craft = new ItemSeeder().InstallCatalogueRecipeForTesting(context, recipe);
			context.SaveChanges();
			Assert.AreEqual(traitId, craft.CheckTraitId);
			var kiln = craft.CraftInputs.Single(x => x.InputType == "SimpleItem");
			Assert.AreEqual("100", XElement.Parse(kiln.Definition).Element("TargetItemId")!.Value);
			var failure = craft.CraftProducts.Single(x => x.IsFailProduct);
			Assert.AreEqual("UnusedInput", failure.ProductType);
			var recovery = XElement.Parse(failure.Definition);
			Assert.AreEqual(kiln.Id, (long)recovery.Element("WhichInputId")!);
			Assert.AreEqual(1.0, (double)recovery.Element("PercentageRecovered")!);
			var success = craft.CraftProducts.Single(x => !x.IsFailProduct);
			Assert.AreEqual("101", XElement.Parse(success.Definition).Element("ProductProducedId")!.Value);

			var knowledge = context.Knowledges.Single();
			Assert.AreEqual("Historic Workshop Foundations", knowledge.Name);
			foreach (var id in new[] { craft.AppearInCraftsListProgId, craft.CanUseProgId })
			{
				var text = context.FutureProgs.Single(x => x.Id == id).FunctionText;
				StringAssert.Contains(text, $"@x.Id == {knowledge.Id}");
				StringAssert.Contains(text, $"GetTrait(@ch, ToTrait({traitId})) >= {minimum}");
			}

			return craft;
		}

		var cooking = Recipes01Stock.CookingLightLitUpdraftKiln();
		var pottery = Recipes01Stock.PotteryFireUpdraftKiln();
		var cook = Install(cooking, 17, 10);
		var potter = Install(pottery, 18, 15);
		Assert.AreNotEqual(cook.Id, potter.Id);
		Assert.AreEqual(2, potter.CraftInputs.Count);
		CollectionAssert.AreEquivalent(cook.CraftInputs.Select(x => x.Definition).ToList(),
			potter.CraftInputs.Select(x => x.Definition).ToList());
		Assert.AreEqual(potter.Id, Install(pottery, 18, 15).Id);
		Assert.AreEqual(cook.Id, Install(cooking, 17, 10).Id);
		Assert.AreEqual(2, context.Crafts.Count());
	}

	[TestMethod]
	public void ItemSeeder_CompiledClothingRecipe_PersistsUnskinnedProductAndExactAuthoredPhases()
	{
		using var context = BuildContext();
		SeedPrerequisites(context);
		context.GameItemProtos.Single(x => x.Id == 103).UniqueName = "coat";
		context.SaveChanges();
		var d = IndustrialisedClothingCraftPlanTests.Document();
		d = d with
		{
			Colours = d.Colours.Select(x => x with { Definition = "Colour", AllowedValues = new[] { "red", "blue" }, DefaultValue = "blue" }).ToArray(),
			CraftInputs = d.CraftInputs.Select(x => x with { Reference = "iron" }).ToArray(),
			CraftTools = d.CraftTools.Select(x => x with { Tag = "Tool Tag" }).ToArray(),
			CraftProducts = d.CraftProducts.Select(x => x with { Reference = x.FailureProduct ? "iron" : "coat", SkinReference = "" }).ToArray()
		};
		var spec = IndustrialisedClothingCraftPlan.Compile(d, d.Crafts.Single()) with
		{
			AppearProg = context.FutureProgs.Single(x => x.FunctionName == "AlwaysTrue"),
			Trait = context.TraitDefinitions.Single(x => x.Name == "Crafting")
		};
		var seeder = new ItemSeeder();
		var first = seeder.AddCraftForTesting(context, spec);
		context.SaveChanges();
		var product = XElement.Parse(first.CraftProducts.Single(x => !x.IsFailProduct).Definition);
		Assert.AreEqual("103", product.Element("ProductProducedId")!.Value);
		Assert.AreEqual("0", product.Element("Skin")!.Value);
		Assert.AreEqual("1", product.Element("Variable")!.Value);
		Assert.AreEqual("0", product.Element("Variable")!.Attribute("inputindex")!.Value);
		Assert.AreEqual("500", XElement.Parse(first.CraftInputs.Single().Definition).Element("Weight")!.Value);
		Assert.AreEqual("125", XElement.Parse(first.CraftProducts.Single(x => x.IsFailProduct).Definition).Element("Weight")!.Value);
		CollectionAssert.AreEqual(spec.Phases.Select(x => x.Echo).ToArray(), first.CraftPhases.OrderBy(x => x.PhaseNumber).Select(x => x.Echo).ToArray());
		CollectionAssert.AreEqual(spec.Phases.Select(x => x.FailEcho).ToArray(), first.CraftPhases.OrderBy(x => x.PhaseNumber).Select(x => x.FailEcho).ToArray());
		Assert.AreEqual(spec.ActiveCraftItemSdesc, first.ActiveCraftItemSdesc);
		var second = new ItemSeeder().AddCraftForTesting(context, spec);
		Assert.AreEqual(first.Id, second.Id);
		Assert.AreEqual(1, context.Crafts.Count());
		Assert.AreEqual(2, context.CraftProducts.Count());
		var manifest = seeder.GetCapturedManifestEntriesForTesting().Single(x => x.EntityType == "craft");
		Assert.AreEqual("sew_coat", manifest.StableKey);
		CollectionAssert.Contains(manifest.Dependencies.ToArray(), "item:coat");
		var retuned = spec with { Difficulty = Difficulty.VeryHard, Threshold = Outcome.Fail };
		var updated = new ItemSeeder().AddCraftForTesting(context, retuned);
		context.SaveChanges();
		Assert.AreEqual(first.Id, updated.Id);
		Assert.AreEqual((int)Difficulty.VeryHard, updated.CheckDifficulty);
		Assert.AreEqual((int)Outcome.Fail, updated.FailThreshold);
		var renamed = new ItemSeeder().AddCraftForTesting(context, retuned with { Name = "sew fitted coat" });
		context.SaveChanges();
		Assert.AreEqual(first.Id, renamed.Id);
		Assert.AreEqual("sew fitted coat", renamed.Name);
		renamed.Blurb = "A builder's custom recipe description.";
		renamed.CheckDifficulty = (int)Difficulty.Easy;
		renamed.FailThreshold = (int)Outcome.MajorFail;
		context.SaveChanges();
		var preserved = new ItemSeeder().AddCraftForTesting(context, retuned with { Name = "sew revised coat" });
		Assert.AreEqual(first.Id, preserved.Id);
		Assert.AreEqual("sew fitted coat", preserved.Name);
		Assert.AreEqual("A builder's custom recipe description.", preserved.Blurb);
		Assert.AreEqual((int)Difficulty.Easy, preserved.CheckDifficulty);
		Assert.AreEqual((int)Outcome.MajorFail, preserved.FailThreshold);
		Assert.AreEqual(1, context.Crafts.Count());
	}

	[TestMethod]
	public void ItemSeeder_StableSkinReference_CannotSilentlyBecomeAnUnskinnedProduct()
	{
		using var context = BuildContext();
		SeedPrerequisites(context);
		context.GameItemProtos.Single(x => x.Id == 103).UniqueName = "coat";
		context.GameItemSkins.Add(new GameItemSkin { Id = 501, Name = "trimmed_coat", ItemProtoId = 103, EditableItem = Editable() });
		context.SaveChanges();
		var craft = new ItemSeeder().AddCraftFromImportsForTesting(context, "stable skinned coat", "Tailoring", BasicPhases(), BasicInputs(), BasicTools(),
			["SimpleVariableProduct - 1x @coat; skin @trimmed_coat; fixedvariable Colour=red"], []);
		Assert.AreEqual("501", XElement.Parse(craft.CraftProducts.Single().Definition).Element("Skin")!.Value);
		Assert.IsNull(context.GameItemSkins.Single().Quality);
		var before = context.Crafts.Count();
		Assert.ThrowsExactly<ApplicationException>(() => new ItemSeeder().AddCraftFromImportsForTesting(context, "missing skin", "Tailoring", BasicPhases(), BasicInputs(), BasicTools(),
			["SimpleVariableProduct - 1x @coat; skin @absent; fixedvariable Colour=red"], []));
		Assert.AreEqual(before, context.Crafts.Count());
	}

	[TestMethod]
	[DataRow("variable Colour=$i1; fixedvariable Colour=red")]
	[DataRow("fixedvariable Colour=red; fixedvariable Colour=blue")]
	[DataRow("fixedvariable Colour=mine")]
	[DataRow("fixedvariable Missing=red")]
	[DataRow("variable Colour=$i0")]
	public void ItemSeeder_AddCraft_InvalidSelectedVariableRules_RejectBeforeCraftInsertion(string options)
	{
		using var context = BuildContext();
		SeedPrerequisites(context);
		Assert.ThrowsExactly<ApplicationException>(() => new ItemSeeder().AddCraftFromImportsForTesting(context,
			"test invalid mixed colour craft", "Testing", BasicPhases(), BasicInputs(), BasicTools(),
			[$"SimpleVariableProduct - 1x a variable test product (#103); {options}"], []));
		Assert.AreEqual(0, context.Crafts.Local.Count);
		Assert.AreEqual(0, context.CraftProducts.Local.Count);
	}

	[TestMethod]
	public void ItemSeeder_AddCraft_TypedSpecPersistsPhaseMetadataAndLifecycleProgs()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);

		var appear = context.FutureProgs.Single(x => x.FunctionName == "AlwaysTrue");
		var start = context.FutureProgs.Single(x => x.FunctionName == "OnStart");
		var finish = context.FutureProgs.Single(x => x.FunctionName == "OnFinish");
		var cancel = context.FutureProgs.Single(x => x.FunctionName == "OnCancel");
		var trait = context.TraitDefinitions.Single(x => x.Name == "Crafting");

		var craft = new ItemSeeder().AddCraftForTesting(context, new ItemSeeder.CraftDefinitionSpec
		{
			Name = "test typed craft",
			Category = "Testing",
			Blurb = "typed test",
			Action = "testing typed",
			ActiveCraftItemSdesc = "a typed craft event",
			AppearProg = appear,
			OnStartProg = start,
			OnFinishProg = finish,
			OnCancelProg = cancel,
			Trait = trait,
			FailPhase = 1,
			Phases =
			[
				new ItemSeeder.CraftPhaseSpec
				{
					Seconds = 12,
					Echo = "$0 carefully work|works.",
					Exertion = ExertionLevel.Heavy,
					Stamina = 4.5
				}
			],
			Inputs = [new ItemSeeder.CraftInputSpec("Tag - 1x an item with the Ingredient tag", "Tag", "1x an item with the Ingredient tag", [], 1.0)],
			Tools = [new ItemSeeder.CraftToolSpec("TagTool - Held - an item with the Tool Tag tag", "TagTool", "Held - an item with the Tool Tag tag", [], 1.0, true)],
			Products = [new ItemSeeder.CraftProductSpec("SimpleProduct - 1x a simple test product (#101)", "SimpleProduct", "1x a simple test product (#101)", [], false, null)]
		});

		Assert.AreEqual(start.Id, craft.OnUseProgStartId);
		Assert.AreEqual(finish.Id, craft.OnUseProgCompleteId);
		Assert.AreEqual(cancel.Id, craft.OnUseProgCancelId);
		var phase = craft.CraftPhases.Single();
		Assert.AreEqual((int)ExertionLevel.Heavy, phase.ExertionLevel);
		Assert.AreEqual(4.5, phase.StaminaUsage);
		Assert.AreEqual(phase.Echo, phase.FailEcho);
	}

	[TestMethod]
	public void ItemSeeder_AddCraft_DeferredPersistenceRetainsInputReferences()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);

		var craft = new ItemSeeder().AddCraftWithDeferredPersistenceForTesting(context,
			new ItemSeeder.CraftDefinitionSpec
			{
				Name = "test deferred craft",
				Category = "Testing",
				Blurb = "deferred test",
				Action = "testing deferred persistence",
				ActiveCraftItemSdesc = "a deferred craft event",
				AppearProg = context.FutureProgs.Single(x => x.FunctionName == "AlwaysTrue"),
				Trait = context.TraitDefinitions.Single(x => x.Name == "Crafting"),
				FailPhase = 1,
				Phases = [new ItemSeeder.CraftPhaseSpec { Seconds = 12, Echo = "$0 work|works." }],
				Inputs =
				[
					new ItemSeeder.CraftInputSpec("Tag - 1x an item with the Ingredient tag", "Tag",
						"1x an item with the Ingredient tag", [], 1.0)
				],
				Products =
				[
					new ItemSeeder.CraftProductSpec(
						"UnusedInput - 25% of 1x an item with the Ingredient tag ($i1)",
						"UnusedInput",
						"25% of 1x an item with the Ingredient tag ($i1)",
						[],
						false,
						null)
				]
			});

		var input = craft.CraftInputs.Single();
		var product = craft.CraftProducts.Single();
		Assert.IsTrue(input.Id > 0);
		Assert.AreEqual(input.Id,
			long.Parse(XElement.Parse(product.Definition).Element("WhichInputId")!.Value));
	}

	[TestMethod]
	public void ItemSeeder_AddCraft_NormalisesActiveSdescAndPhaseToolAndFailureEchoes()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);

		var craft = new ItemSeeder().AddCraftForTesting(context, new ItemSeeder.CraftDefinitionSpec
		{
			Name = "test normalised craft",
			Category = "Testing",
			Blurb = "normalised test",
			Action = "cut bronze into armour lamella stock",
			ActiveCraftItemSdesc = "cut bronze into armour lamella stock in progress",
			AppearProg = context.FutureProgs.Single(x => x.FunctionName == "AlwaysTrue"),
			Trait = context.TraitDefinitions.Single(x => x.Name == "Crafting"),
			FailPhase = 3,
			Phases =
			[
				new ItemSeeder.CraftPhaseSpec { Seconds = 12, Echo = "$0 inspect|inspects $i1.", FailEcho = "$0 spoil|spoils $i1." },
				new ItemSeeder.CraftPhaseSpec { Seconds = 12, Echo = "$0 work|works $i1.", FailEcho = "$0 ruin|ruins $i1." },
				new ItemSeeder.CraftPhaseSpec { Seconds = 12, Echo = "$0 finish|finishes $i1 and set|sets aside $p1.", FailEcho = "$0 botch|botches $i1 and recover|recovers $f1." }
			],
			Inputs = [new ItemSeeder.CraftInputSpec("Tag - 1x an item with the Ingredient tag", "Tag", "1x an item with the Ingredient tag", [], 1.0)],
			Tools = [new ItemSeeder.CraftToolSpec("TagTool - Held - an item with the Tool Tag tag", "TagTool", "Held - an item with the Tool Tag tag", [], 1.0, true)],
			Products = [new ItemSeeder.CraftProductSpec("SimpleProduct - 1x a simple test product (#101)", "SimpleProduct", "1x a simple test product (#101)", [], false, null)],
			FailProducts = [new ItemSeeder.CraftProductSpec("SimpleProduct - 1x a failed test product (#106)", "SimpleProduct", "1x a failed test product (#106)", [], true, null)]
		});

		Assert.AreEqual("an in-progress bronze armour lamella stock craft", craft.ActiveCraftItemSdesc);
		var phases = craft.CraftPhases.OrderBy(x => x.PhaseNumber).ToList();
		Assert.AreEqual(phases[0].Echo, phases[0].FailEcho);
		Assert.IsFalse(phases[0].Echo.Contains("$t1", StringComparison.Ordinal));
		Assert.AreEqual(phases[1].Echo, phases[1].FailEcho);
		Assert.IsTrue(phases[1].Echo.Contains("using $t1", StringComparison.Ordinal));
		Assert.AreEqual("$0 botch|botches $i1 and recover|recovers $f1.", phases[2].FailEcho);
	}

	[TestMethod]
	public void ItemSeeder_AddCraft_TraitGateCreatesDeterministicProgsAndUsesThem()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);

		var craft = new ItemSeeder().AddTraitGatedCraftFromImportsForTesting(
			context,
			"test trait gated craft",
			"Testing",
			"Crafting",
			40,
			BasicPhases(),
			BasicInputs(),
			BasicTools(),
			BasicProducts(),
			[]
		);

		var appear = context.FutureProgs.Single(x => x.FunctionName == "CrApTCra140");
		var canUse = context.FutureProgs.Single(x => x.FunctionName == "CrUseTCra140");
		var whyCannot = context.FutureProgs.Single(x => x.FunctionName == "CrWhyTCra140");
		Assert.AreEqual(appear.Id, craft.AppearInCraftsListProgId);
		Assert.AreEqual(canUse.Id, craft.CanUseProgId);
		Assert.AreEqual(whyCannot.Id, craft.WhyCannotUseProgId);
		Assert.IsFalse(appear.FunctionName.StartsWith("ItemSeeder", StringComparison.Ordinal));
		Assert.IsTrue(appear.FunctionText.StartsWith("// Trait 1 = \"Crafting\"", StringComparison.Ordinal));
		Assert.IsTrue(appear.FunctionText.Contains(">= 40"));
		Assert.IsTrue(whyCannot.FunctionText.Contains("You need at least 40"));
	}

	[TestMethod]
	public void ItemSeeder_AddCraft_TraitGateResolvesStockPackageAliasTraitName()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);
		AddSkillTrait(context, 9, "Woodcraft");

		var craft = new ItemSeeder().AddTraitGatedCraftFromImportsForTesting(
			context,
			"test stock alias craft",
			"Testing",
			"Carpentry",
			40,
			BasicPhases(),
			BasicInputs(),
			BasicTools(),
			BasicProducts(),
			[]
		);

		Assert.AreEqual(9, craft.CheckTraitId);
		Assert.AreEqual("Woodcraft", craft.CheckTrait.Name);
		var appear = context.FutureProgs.Single(x => x.Id == craft.AppearInCraftsListProgId);
		Assert.IsTrue(appear.FunctionText.Contains("ToTrait(9)"));
	}

	[TestMethod]
	public void ItemSeeder_AddCraft_TraitGateResolvesNoGerundParchmentmakingSkillPackageName()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);
		AddSkillTrait(context, 9, "Parchmenter");

		var craft = new ItemSeeder().AddTraitGatedCraftFromImportsForTesting(
			context,
			"test parchmentmaking alias craft",
			"Testing",
			"Parchmentmaking",
			40,
			BasicPhases(),
			BasicInputs(),
			BasicTools(),
			BasicProducts(),
			[]
		);

		Assert.AreEqual(9, craft.CheckTraitId);
		Assert.AreEqual("Parchmenter", craft.CheckTrait.Name);
	}

	[TestMethod]
	public void ItemSeeder_AddCraft_TraitGateResolvesApothecaryToComplexSkillPackagePharmacology()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);
		AddSkillTrait(context, 9, "Pharmacology");

		var craft = new ItemSeeder().AddTraitGatedCraftFromImportsForTesting(
			context,
			"test apothecary alias craft",
			"Testing",
			"Apothecary",
			40,
			BasicPhases(),
			BasicInputs(),
			BasicTools(),
			BasicProducts(),
			[]
		);

		Assert.AreEqual(9, craft.CheckTraitId);
		Assert.AreEqual("Pharmacology", craft.CheckTrait.Name);
	}

	[TestMethod]
	public void ItemSeeder_AddCraft_KnowledgeGateResolvesMedicineFromSplitMedicalSkills()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);
		AddSkillTrait(context, 9, "First Aid");

		var craft = new ItemSeeder().AddKnowledgeGatedCraftFromImportsForTesting(
			context,
			"test medical knowledge alias craft",
			"Testing",
			"Ancient Medical Treatment Supplies",
			"Medicine",
			20,
			BasicPhases(),
			BasicInputs(),
			BasicTools(),
			BasicProducts(),
			[],
			knowledgeSubtype: "Treatment Supplies"
		);

		Assert.AreEqual(9, craft.CheckTraitId);
		Assert.AreEqual("First Aid", craft.CheckTrait.Name);
		var knowledge = context.Knowledges.Single(x => x.Name == "Ancient Medical Treatment Supplies");
		var appear = context.FutureProgs.Single(x => x.Id == craft.AppearInCraftsListProgId);
		Assert.IsTrue(appear.FunctionText.Contains("ToTrait(9)"));
		StringAssert.Contains(appear.FunctionText, $"@x.Id == {knowledge.Id}");
	}

	[TestMethod]
	public void GeneratedIdentity_KnowledgeAndItsAccessProgsAreOwnedOnFirstInstallation()
	{
		using var context = BuildContext();
		SeedPrerequisites(context);
		new ItemSeeder().AddKnowledgeGatedCraftFromImportsForTesting(context, "owned knowledge craft", "Testing",
			"Advanced Stitching", "Crafting", null, BasicPhases(), BasicInputs(), BasicTools(), BasicProducts(), []);
		context.SaveChanges();
		context.ChangeTracker.Clear();
		var knowledge = context.Knowledges.Single(x => x.Name == "Advanced Stitching");
		Assert.AreEqual(knowledge.Id, context.SeederManagedRecords.Single(x => x.EntityType == "knowledge" && x.StableKey == knowledge.Name).LogicalId);
		var progRecords = context.SeederManagedRecords.Where(x => x.EntityType == "prog").ToArray();
		var accessIds = context.Crafts.AsEnumerable()
			.SelectMany(x => new[] { x.AppearInCraftsListProgId, x.CanUseProgId, x.WhyCannotUseProgId })
			.Distinct().ToArray();
		Assert.IsTrue(accessIds.Length > 0 && accessIds.All(x => x > 0));
		CollectionAssert.AreEquivalent(accessIds, progRecords.Select(x => x.LogicalId).ToArray());
		foreach (var record in progRecords)
			Assert.AreEqual(context.FutureProgs.Single(x => x.FunctionName == record.StableKey).Id, record.LogicalId);
	}

	[TestMethod]
	public void ItemSeeder_AddCraft_KnowledgeGateUpsertsKnowledgeAndChecksKnowledgeOnly()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);

		var craft = new ItemSeeder().AddKnowledgeGatedCraftFromImportsForTesting(
			context,
			"test knowledge gated craft",
			"Testing",
			"Advanced Stitching",
			"Crafting",
			null,
			BasicPhases(),
			BasicInputs(),
			BasicTools(),
			BasicProducts(),
			[],
			knowledgeType: "Crafting",
			knowledgeSubtype: "Tailoring",
			knowledgeDescription: "advanced stitching techniques",
			knowledgeLongDescription: "Specialist knowledge for stronger seams and finishing stitches."
		);

		var knowledge = context.Knowledges.Single(x => x.Name == "Advanced Stitching");
		Assert.AreEqual("Crafting", knowledge.Type);
		Assert.AreEqual("Tailoring", knowledge.Subtype);
		Assert.AreEqual("advanced stitching techniques", knowledge.Description);
		Assert.AreEqual((int)(LearnableType.LearnableAtSkillUp | LearnableType.LearnableFromTeacher), knowledge.LearnableType);

		var appear = context.FutureProgs.Single(x => x.Id == craft.AppearInCraftsListProgId);
		var canUse = context.FutureProgs.Single(x => x.Id == craft.CanUseProgId);
		var whyCannot = context.FutureProgs.Single(x => x.Id == craft.WhyCannotUseProgId);
		CollectionAssert.AllItemsAreUnique(new[] { appear.Id, canUse.Id, whyCannot.Id });
		StringAssert.Contains(canUse.FunctionText, $"@x.Id == {knowledge.Id}");
		Assert.IsTrue(appear.FunctionText.Contains($"@x.Id == {knowledge.Id}"));
		Assert.IsFalse(appear.FunctionText.Contains("GetTrait"));
		Assert.IsTrue(whyCannot.FunctionText.Contains("Advanced Stitching"));
	}

	[TestMethod]
	public void ItemSeeder_AddCraft_KnowledgeGateCanRequireMinimumSkillToo()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);

		var craft = new ItemSeeder().AddKnowledgeGatedCraftFromImportsForTesting(
			context,
			"test knowledge and skill gated craft",
			"Testing",
			"Master Pattern Cutting",
			"Crafting",
			55,
			BasicPhases(),
			BasicInputs(),
			BasicTools(),
			BasicProducts(),
			[],
			knowledgeType: "Crafting",
			knowledgeSubtype: "Tailoring"
		);

		var knowledge = context.Knowledges.Single(x => x.Name == "Master Pattern Cutting");
		var appear = context.FutureProgs.Single(x => x.Id == craft.AppearInCraftsListProgId);
		var canUse = context.FutureProgs.Single(x => x.Id == craft.CanUseProgId);
		var whyCannot = context.FutureProgs.Single(x => x.Id == craft.WhyCannotUseProgId);
		CollectionAssert.AllItemsAreUnique(new[] { appear.Id, canUse.Id, whyCannot.Id });
		StringAssert.Contains(canUse.FunctionText, $"@x.Id == {knowledge.Id}");
		Assert.IsTrue(appear.FunctionText.Contains($"@x.Id == {knowledge.Id}"));
		Assert.IsTrue(appear.FunctionText.Contains("GetTrait"));
		Assert.IsTrue(appear.FunctionText.Contains(">= 55"));
		Assert.IsTrue(whyCannot.FunctionText.Contains("Master Pattern Cutting"));
		Assert.IsTrue(whyCannot.FunctionText.Contains("at least 55"));
	}

	[TestMethod]
	public void ItemSeeder_AddCraft_KnowledgeGateResolvesSpacedStockPackageAliasTraitName()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);
		AddSkillTrait(context, 9, "Wood Work");

		var craft = new ItemSeeder().AddKnowledgeGatedCraftFromImportsForTesting(
			context,
			"test knowledge alias craft",
			"Testing",
			"Ancient Toolmaking",
			"Carpentry",
			35,
			BasicPhases(),
			BasicInputs(),
			BasicTools(),
			BasicProducts(),
			[],
			knowledgeSubtype: "Repair Kits"
		);

		Assert.AreEqual(9, craft.CheckTraitId);
		Assert.AreEqual("Wood Work", craft.CheckTrait.Name);
		var knowledge = context.Knowledges.Single(x => x.Name == "Ancient Toolmaking");
		var appear = context.FutureProgs.Single(x => x.Id == craft.AppearInCraftsListProgId);
		var whyCannot = context.FutureProgs.Single(x => x.Id == craft.WhyCannotUseProgId);
		Assert.IsTrue(appear.FunctionText.Contains("ToTrait(9)"));
		StringAssert.Contains(appear.FunctionText, $"@x.Id == {knowledge.Id}");
		Assert.IsTrue(whyCannot.FunctionText.Contains("Wood Work"));
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void ManagedCookedRecipe_ExpandsIngredientSlotsOnlyWhenStockIsUntouched(bool builderEdited)
	{
		using var context = BuildContext();
		SeedPrerequisites(context);
		const string name = "cook a seasonal dish";
		const string source = "SimpleItem - 1x a plain input item (#100)";
		const string firstProduct = "CookedFoodProduct - 1x a cooked test product (#102); ingredient $i1=vegetable";
		var original = new ItemSeeder().AddCraftFromImportsForTesting(context, name, "Testing",
			BasicPhases(), [source], BasicTools(), [firstProduct], []);
		context.SaveChanges();
		var originalInput = original.CraftInputs.Single().Id;
		if (builderEdited)
		{
			original.Blurb = "A local variation.";
			context.SaveChanges();
		}
		context.ChangeTracker.Clear();

		var updated = new ItemSeeder().AddCraftFromImportsForTesting(context, name, "Testing",
			BasicPhases(), [source, "Tag - 1x an item with the Ingredient tag"], BasicTools(),
			[firstProduct + "; ingredient $i2=seasoning"], []);
		context.SaveChanges();
		context.ChangeTracker.Clear();

		Assert.AreEqual(original.Id, updated.Id);
		var saved = context.Crafts.Include(x => x.CraftInputs).Include(x => x.CraftProducts).Single();
		var slots = XElement.Parse(saved.CraftProducts.Single().Definition).Descendants("Slot").ToArray();
		var inputIds = saved.CraftInputs.OrderBy(x => x.OriginalAdditionTime).ThenBy(x => x.Id).Select(x => x.Id).ToArray();
		CollectionAssert.AreEqual(inputIds, slots.Select(slot => (long)slot.Attribute("input")!).ToArray());
		if (builderEdited)
		{
			Assert.AreEqual("A local variation.", saved.Blurb);
			Assert.AreEqual(originalInput, inputIds.Single());
			return;
		}

		CollectionAssert.AreEqual(new[] { "vegetable", "seasoning" },
			slots.Select(slot => (string)slot.Attribute("role")!).ToArray());
	}

	[TestMethod]
	public void ItemSeeder_AddCraft_RerunSameNameAndCategorySkipsExistingCraft()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);
		ItemSeeder seeder = new();

		var first = seeder.AddCraftFromImportsForTesting(
			context,
			"test idempotent craft",
			"Testing",
			BasicPhases(),
			BasicInputs(),
			BasicTools(),
			BasicProducts(),
			[]
		);
		var second = seeder.AddCraftFromImportsForTesting(
			context,
			"test idempotent craft",
			"Testing",
			BasicPhases(),
			["Tag - 2x an item with the Ingredient tag"],
			BasicTools(),
			["SimpleProduct - 1x a failed test product (#106)"],
			[]
		);

		Assert.AreEqual(first.Id, second.Id);
		Assert.AreEqual(1, context.Crafts.Count(x => x.Name == "test idempotent craft" && x.Category == "Testing"));
		Assert.AreEqual(1, first.CraftInputs.Count);
		Assert.AreEqual(1, first.CraftProducts.Count);
	}

	[TestMethod]
	public void ItemSeeder_AddCraft_InvalidImportsThrowAggregateValidationErrors()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedPrerequisites(context);

		var exception = Assert.ThrowsExactly<ApplicationException>(() => new ItemSeeder().AddCraftFromImportsForTesting(
			context,
			"test invalid craft",
			"Testing",
			BasicPhases(),
			["Tag - 1x an item with the Missing tag"],
			["TagTool - Nowhere - an item with the Tool Tag tag"],
			["SimpleProduct - 1x a missing product (#999)"],
			[]
		));

		StringAssert.Contains(exception.Message, "Craft 'test invalid craft' has 3 validation error");
		StringAssert.Contains(exception.Message, "input 'Tag - 1x an item with the Missing tag'");
		StringAssert.Contains(exception.Message, "tool 'TagTool - Nowhere - an item with the Tool Tag tag'");
		StringAssert.Contains(exception.Message, "product 'SimpleProduct - 1x a missing product (#999)'");
	}
}
