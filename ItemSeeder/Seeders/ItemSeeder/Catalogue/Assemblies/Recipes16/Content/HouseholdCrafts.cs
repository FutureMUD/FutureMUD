#nullable enable

using MudSharp.Body;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.RPG.Checks;
using System.Collections.Generic;

namespace DatabaseSeeder.Seeders;

public static partial class Recipes16Stock
{
	public static IReadOnlyList<CatalogueRecipeDefinition> HouseholdAndLiturgicalCrafts() =>
	[
		new()
		{
			Metadata = new("household/medieval_church_bronze_thurible", "crafts", ["medieval", "renaissance"], ["item:medieval_church_bronze_thurible"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "pierce a bronze thurible",
			Category = "Household Metalwork",
			Blurb = "Pierce a bronze thurible using bronze.",
			Action = "piercing a bronze thurible",
			ActiveCraftItemSdesc = "a bronze thurible taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 pierce|pierces a pattern of vents through the cover and suspend|suspends the bowl on three fine chains.", "$0 pierce|pierces a pattern of vents through the cover and suspend|suspends the bowl on three fine chains.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 1233.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1233 grams of bronze", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_church_bronze_thurible", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze thurible (@medieval_church_bronze_thurible)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_bedchamber_ember_pot", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_bedchamber_ember_pot"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "throw a bedchamber ember pot",
			Category = "Kitchen Pottery",
			Blurb = "Throw a bedchamber ember pot using clay.",
			Action = "throwing a bedchamber ember pot",
			ActiveCraftItemSdesc = "a bedchamber ember pot taking shape",
			Gate = CatalogueRecipeGates.KitchenPotteryPottery15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 raise|raises a thick wall from a steady foot and fire|fires the vessel in the kiln.", "$0 raise|raises a thick wall from a steady foot and fire|fires the vessel in the kiln.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 1750.0, Material: "clay", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1750 grams of clay", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Potter's Wheel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Potter's Wheel tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Lit Kiln", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lit Kiln tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_bedchamber_ember_pot", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bedchamber ember pot (@medieval_heat_bedchamber_ember_pot)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_brass_warming_pan", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_brass_warming_pan"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "shape a brass warming pan",
			Category = "Household Metalwork",
			Blurb = "Shape a brass warming pan using brass.",
			Action = "shaping a brass warming pan",
			ActiveCraftItemSdesc = "a brass warming pan taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 2352.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2352 grams of brass", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_brass_warming_pan", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a brass warming pan (@medieval_heat_brass_warming_pan)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_bronze_table_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_bronze_table_brazier"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "cast a bronze table brazier",
			Category = "Household Metalwork",
			Blurb = "Cast a bronze table brazier using bronze.",
			Action = "casting a bronze table brazier",
			ActiveCraftItemSdesc = "a bronze table brazier taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 4368.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4368 grams of bronze", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Crucible", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Crucible tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Press Mold", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Press Mold tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_bronze_table_brazier", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze table brazier (@medieval_heat_bronze_table_brazier)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_cast_iron_room_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_cast_iron_room_brazier"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "cast a cast-iron room brazier",
			Category = "Household Metalwork",
			Blurb = "Cast a cast-iron room brazier using cast iron.",
			Action = "casting a cast-iron room brazier",
			ActiveCraftItemSdesc = "a cast-iron room brazier taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 14001.0, Material: "cast iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("14001 grams of cast iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Crucible", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Crucible tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Press Mold", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Press Mold tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_cast_iron_room_brazier", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a cast-iron room brazier (@medieval_heat_cast_iron_room_brazier)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_charcoal_hand_warmer", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_charcoal_hand_warmer"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "shape a charcoal hand warmer",
			Category = "Household Metalwork",
			Blurb = "Shape a charcoal hand warmer using brass.",
			Action = "shaping a charcoal hand warmer",
			ActiveCraftItemSdesc = "a charcoal hand warmer taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 1009.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1009 grams of brass", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_charcoal_hand_warmer", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a charcoal hand warmer (@medieval_heat_charcoal_hand_warmer)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_clay_charcoal_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_clay_charcoal_brazier"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "throw a clay charcoal brazier",
			Category = "Kitchen Pottery",
			Blurb = "Throw a clay charcoal brazier using clay.",
			Action = "throwing a clay charcoal brazier",
			ActiveCraftItemSdesc = "a clay charcoal brazier taking shape",
			Gate = CatalogueRecipeGates.KitchenPotteryPottery15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 raise|raises a thick wall from a steady foot and fire|fires the vessel in the kiln.", "$0 raise|raises a thick wall from a steady foot and fire|fires the vessel in the kiln.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 4000.0, Material: "clay", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4000 grams of clay", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Potter's Wheel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Potter's Wheel tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Lit Kiln", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lit Kiln tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_clay_charcoal_brazier", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a clay charcoal brazier (@medieval_heat_clay_charcoal_brazier)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_courtyard_fire_basin", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_courtyard_fire_basin"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "shape a courtyard fire basin",
			Category = "Household Metalwork",
			Blurb = "Shape a courtyard fire basin using wrought iron.",
			Action = "shaping a courtyard fire basin",
			ActiveCraftItemSdesc = "a courtyard fire basin taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(55, "$0 work|works the heated metal to shape and smooth|smooths the edges with measured blows.", "$0 work|works the heated metal to shape and smooth|smooths the edges with measured blows.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 10753.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("10753 grams of wrought iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_courtyard_fire_basin", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a courtyard fire basin (@medieval_heat_courtyard_fire_basin)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_east_asian_cast_iron_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_east_asian_cast_iron_brazier"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "cast a cast-iron brazier",
			Category = "Household Metalwork",
			Blurb = "Cast a cast-iron brazier using cast iron.",
			Action = "casting a cast-iron brazier",
			ActiveCraftItemSdesc = "a cast-iron brazier taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 6945.0, Material: "cast iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("6945 grams of cast iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Crucible", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Crucible tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Press Mold", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Press Mold tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_east_asian_cast_iron_brazier", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a cast-iron brazier (@medieval_heat_east_asian_cast_iron_brazier)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_hall_floor_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_hall_floor_brazier"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "cast a hall floor brazier",
			Category = "Household Metalwork",
			Blurb = "Cast a hall floor brazier using cast iron.",
			Action = "casting a hall floor brazier",
			ActiveCraftItemSdesc = "a hall floor brazier taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 15905.0, Material: "cast iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("15905 grams of cast iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Crucible", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Crucible tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Press Mold", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Press Mold tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_hall_floor_brazier", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a hall floor brazier (@medieval_heat_hall_floor_brazier)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_iron_ember_pan", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_iron_ember_pan"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "shape an iron ember pan",
			Category = "Household Metalwork",
			Blurb = "Shape an iron ember pan using wrought iron.",
			Action = "shaping an iron ember pan",
			ActiveCraftItemSdesc = "an iron ember pan taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(55, "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 2017.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2017 grams of wrought iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_iron_ember_pan", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an iron ember pan (@medieval_heat_iron_ember_pan)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_islamicate_charcoal_scent_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_islamicate_charcoal_scent_brazier"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "shape a charcoal scent brazier",
			Category = "Household Metalwork",
			Blurb = "Shape a charcoal scent brazier using brass.",
			Action = "shaping a charcoal scent brazier",
			ActiveCraftItemSdesc = "a charcoal scent brazier taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 2072.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2072 grams of brass", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_islamicate_charcoal_scent_brazier", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a charcoal scent brazier (@medieval_heat_islamicate_charcoal_scent_brazier)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_mediterranean_low_bronze_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_mediterranean_low_bronze_brazier"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "cast a low bronze brazier",
			Category = "Household Metalwork",
			Blurb = "Cast a low bronze brazier using bronze.",
			Action = "casting a low bronze brazier",
			ActiveCraftItemSdesc = "a low bronze brazier taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 4817.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4817 grams of bronze", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Crucible", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Crucible tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Press Mold", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Press Mold tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_mediterranean_low_bronze_brazier", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a low bronze brazier (@medieval_heat_mediterranean_low_bronze_brazier)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_northern_winter_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_northern_winter_brazier"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "shape a winter iron brazier",
			Category = "Household Metalwork",
			Blurb = "Shape a winter iron brazier using wrought iron.",
			Action = "shaping a winter iron brazier",
			ActiveCraftItemSdesc = "a winter iron brazier taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(55, "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 10977.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("10977 grams of wrought iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_northern_winter_brazier", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a winter iron brazier (@medieval_heat_northern_winter_brazier)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_small_charcoal_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_small_charcoal_brazier"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "shape a small charcoal brazier",
			Category = "Household Metalwork",
			Blurb = "Shape a small charcoal brazier using wrought iron.",
			Action = "shaping a small charcoal brazier",
			ActiveCraftItemSdesc = "a small charcoal brazier taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(55, "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 2913.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2913 grams of wrought iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_small_charcoal_brazier", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a small charcoal brazier (@medieval_heat_small_charcoal_brazier)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_south_asian_brass_charcoal_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_south_asian_brass_charcoal_brazier"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "shape a brass charcoal brazier",
			Category = "Household Metalwork",
			Blurb = "Shape a brass charcoal brazier using brass.",
			Action = "shaping a brass charcoal brazier",
			ActiveCraftItemSdesc = "a brass charcoal brazier taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 4033.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4033 grams of brass", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_south_asian_brass_charcoal_brazier", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a brass charcoal brazier (@medieval_heat_south_asian_brass_charcoal_brazier)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_standing_fire_basket", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_standing_fire_basket"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "shape a standing fire basket",
			Category = "Household Metalwork",
			Blurb = "Shape a standing fire basket using wrought iron.",
			Action = "shaping a standing fire basket",
			ActiveCraftItemSdesc = "a standing fire basket taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(55, "$0 work|works the heated metal to shape and smooth|smooths the edges with measured blows.", "$0 work|works the heated metal to shape and smooth|smooths the edges with measured blows.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 5153.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5153 grams of wrought iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_standing_fire_basket", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a standing fire basket (@medieval_heat_standing_fire_basket)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_steppe_portable_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_steppe_portable_brazier"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "shape a portable camp brazier",
			Category = "Household Metalwork",
			Blurb = "Shape a portable camp brazier using wrought iron.",
			Action = "shaping a portable camp brazier",
			ActiveCraftItemSdesc = "a portable camp brazier taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(55, "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 4033.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4033 grams of wrought iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_steppe_portable_brazier", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a portable camp brazier (@medieval_heat_steppe_portable_brazier)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_steppe_willow_fire_basket", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_steppe_willow_fire_basket"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "build a willow fire basket",
			Category = "Household Joinery",
			Blurb = "Build a willow fire basket using willow.",
			Action = "building a willow fire basket",
			ActiveCraftItemSdesc = "a willow fire basket taking shape",
			Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 square|squares the pieces, test|tests each joint and pare|pares away the last rough edges.", "$0 square|squares the pieces, test|tests each joint and pare|pares away the last rough edges.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 2017.0, Material: "willow", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2017 grams of willow", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_steppe_willow_fire_basket", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a willow fire basket (@medieval_heat_steppe_willow_fire_basket)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_terracotta_fire_bowl", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_terracotta_fire_bowl"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "throw a terracotta fire bowl",
			Category = "Kitchen Pottery",
			Blurb = "Throw a terracotta fire bowl using clay.",
			Action = "throwing a terracotta fire bowl",
			ActiveCraftItemSdesc = "a terracotta fire bowl taking shape",
			Gate = CatalogueRecipeGates.KitchenPotteryPottery15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 raise|raises a thick wall from a steady foot and fire|fires the vessel in the kiln.", "$0 raise|raises a thick wall from a steady foot and fire|fires the vessel in the kiln.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 4500.0, Material: "clay", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4500 grams of clay", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Potter's Wheel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Potter's Wheel tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Lit Kiln", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lit Kiln tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_terracotta_fire_bowl", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a terracotta fire bowl (@medieval_heat_terracotta_fire_bowl)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_western_chamber_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_western_chamber_brazier"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "shape a chamber warming brazier",
			Category = "Household Metalwork",
			Blurb = "Shape a chamber warming brazier using brass.",
			Action = "shaping a chamber warming brazier",
			ActiveCraftItemSdesc = "a chamber warming brazier taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 5265.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5265 grams of brass", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_western_chamber_brazier", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a chamber warming brazier (@medieval_heat_western_chamber_brazier)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_workshop_coal_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_workshop_coal_brazier"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "shape a workshop coal brazier",
			Category = "Household Metalwork",
			Blurb = "Shape a workshop coal brazier using wrought iron.",
			Action = "shaping a workshop coal brazier",
			ActiveCraftItemSdesc = "a workshop coal brazier taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(55, "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 9857.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("9857 grams of wrought iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_workshop_coal_brazier", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a workshop coal brazier (@medieval_heat_workshop_coal_brazier)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_heat_wrought_iron_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_wrought_iron_brazier"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "shape a wrought-iron portable brazier",
			Category = "Household Metalwork",
			Blurb = "Shape a wrought-iron portable brazier using wrought iron.",
			Action = "shaping a wrought-iron portable brazier",
			ActiveCraftItemSdesc = "a wrought-iron portable brazier taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(55, "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", "$0 give|gives the bowl a broad foot and open|opens a ring of small draught holes above it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 6049.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("6049 grams of wrought iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_heat_wrought_iron_brazier", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a wrought-iron portable brazier (@medieval_heat_wrought_iron_brazier)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_light_northern_iron_cresset_basket", "crafts", ["medieval", "renaissance"], ["item:medieval_light_northern_iron_cresset_basket"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "shape an iron cresset basket",
			Category = "Household Metalwork",
			Blurb = "Shape an iron cresset basket using wrought iron.",
			Action = "shaping an iron cresset basket",
			ActiveCraftItemSdesc = "an iron cresset basket taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(55, "$0 work|works the heated metal to shape and smooth|smooths the edges with measured blows.", "$0 work|works the heated metal to shape and smooth|smooths the edges with measured blows.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 3809.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3809 grams of wrought iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_light_northern_iron_cresset_basket", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an iron cresset basket (@medieval_light_northern_iron_cresset_basket)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_religious_bronze_incense_burner", "crafts", ["medieval", "renaissance"], ["item:medieval_religious_bronze_incense_burner"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "cast a bronze incense burner",
			Category = "Household Metalwork",
			Blurb = "Cast a bronze incense burner using bronze.",
			Action = "casting a bronze incense burner",
			ActiveCraftItemSdesc = "a bronze incense burner taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(55, "$0 fill|fills the mould, wait|waits for the casting to cool and file|files away the seam.", "$0 fill|fills the mould, wait|waits for the casting to cool and file|files away the seam.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 1793.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1793 grams of bronze", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Crucible", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Crucible tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Press Mold", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Press Mold tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_bronze_incense_burner", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze incense burner (@medieval_religious_bronze_incense_burner)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_religious_hanging_censer", "crafts", ["medieval", "renaissance"], ["item:medieval_religious_hanging_censer"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "pierce a hanging bronze censer",
			Category = "Household Metalwork",
			Blurb = "Pierce a hanging bronze censer using bronze.",
			Action = "piercing a hanging bronze censer",
			ActiveCraftItemSdesc = "a hanging bronze censer taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 pierce|pierces a pattern of vents through the cover and suspend|suspends the bowl on three fine chains.", "$0 pierce|pierces a pattern of vents through the cover and suspend|suspends the bowl on three fine chains.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 1401.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1401 grams of bronze", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_hanging_censer", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a hanging bronze censer (@medieval_religious_hanging_censer)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/medieval_religious_standing_censer", "crafts", ["medieval", "renaissance"], ["item:medieval_religious_standing_censer"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "pierce a standing iron censer",
			Category = "Household Metalwork",
			Blurb = "Pierce a standing iron censer using wrought iron.",
			Action = "piercing a standing iron censer",
			ActiveCraftItemSdesc = "a standing iron censer taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(55, "$0 pierce|pierces a pattern of vents through the cover and suspend|suspends the bowl on three fine chains.", "$0 pierce|pierces a pattern of vents through the cover and suspend|suspends the bowl on three fine chains.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 5825.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5825 grams of wrought iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_standing_censer", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a standing iron censer (@medieval_religious_standing_censer)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_household_alms_box", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_alms_box"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "build an alms box",
			Category = "Household Joinery",
			Blurb = "Build an alms box using oak and wrought iron.",
			Action = "building an alms box",
			ActiveCraftItemSdesc = "an alms box taking shape",
			Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(100, "$0 fit|fits a slotted lid to the box, then bend|bends iron straps round the corners.", "$0 fit|fits a slotted lid to the box, then bend|bends iron straps round the corners.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 2460.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2460 grams of oak", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 525.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("525 grams of wrought iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_household_alms_box", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an iron-bound oak alms box (@preindustrial_household_alms_box)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_household_besom", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_besom"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "bind a birch besom",
			Category = "Rush and Willow Work",
			Blurb = "Bind a birch besom using birch and rush.",
			Action = "binding a birch besom",
			ActiveCraftItemSdesc = "a birch besom taking shape",
			Gate = CatalogueRecipeGates.RushAndWillowWorkBasketry10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1.", "$0 set|sets out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
				new(30, "$0 arrange|arranges the twigs around the shaft and draw|draws the rush bindings tight.", "$0 arrange|arranges the twigs around the shaft and draw|draws the rush bindings tight.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 810.0, Material: "birch", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("810 grams of birch", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 140.0, Material: "rush", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("140 grams of rush", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_household_besom", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a birch-twig besom (@preindustrial_household_besom)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_household_birth_tray", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_birth_tray"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "paint a birth tray",
			Category = "Household Joinery",
			Blurb = "Paint a birth tray using poplar and ochre pigment.",
			Action = "painting a birth tray",
			ActiveCraftItemSdesc = "a birth tray taking shape",
			Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry30,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(100, "$0 carve|carves a low lip around the board and paint|paints a garden scene inside a garland.", "$0 carve|carves a low lip around the board and paint|paints a garden scene inside a garland.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 1420.0, Material: "poplar", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1420 grams of poplar", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 30.0, Material: "ochre pigment", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("30 grams of ochre pigment", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_household_birth_tray", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a painted round birth tray (@preindustrial_household_birth_tray)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_household_charcoal", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_charcoal"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "sort brazier charcoal",
			Category = "Hearth Supplies",
			Blurb = "Sort brazier charcoal using charcoal.",
			Action = "sorting brazier charcoal",
			ActiveCraftItemSdesc = "a handful of lump charcoal taking shape",
			Gate = CatalogueRecipeGates.HearthSuppliesCarpentry10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1.", "$0 set|sets out $i1 beside $t1.", ExertionLevel.Stasis, 0),
				new(30, "$0 sift|sifts out the powder and break|breaks the larger lumps into even pieces.", "$0 sift|sifts out the powder and break|breaks the larger lumps into even pieces.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 375.0, Material: "charcoal", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("375 grams of charcoal", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_household_charcoal", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a handful of lump charcoal (@preindustrial_household_charcoal)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_household_incense", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_incense"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "sort frankincense tears",
			Category = "Household Sundries",
			Blurb = "Sort frankincense tears using frankincense resin.",
			Action = "sorting frankincense tears",
			ActiveCraftItemSdesc = "a measure of frankincense tears taking shape",
			Gate = CatalogueRecipeGates.HouseholdSundriesPerfumery15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1.", "$0 set|sets out $i1 beside $t1.", ExertionLevel.Stasis, 0),
				new(55, "$0 sift|sifts the pieces of resin and pick|picks out the clearest tears.", "$0 sift|sifts the pieces of resin and pick|picks out the clearest tears.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 17.0, Material: "frankincense resin", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("17 grams of frankincense resin", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_household_incense", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a measure of frankincense tears (@preindustrial_household_incense)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_household_kindling", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_kindling"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "bundle pine kindling",
			Category = "Hearth Supplies",
			Blurb = "Bundle pine kindling using pine and rush.",
			Action = "bundling pine kindling",
			ActiveCraftItemSdesc = "a tied bundle of pine kindling taking shape",
			Gate = CatalogueRecipeGates.HearthSuppliesCarpentry10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1.", "$0 set|sets out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
				new(30, "$0 split|splits the pine along the grain and bind|binds the sticks together with rushes.", "$0 split|splits the pine along the grain and bind|binds the sticks together with rushes.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 835.0, Material: "pine", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("835 grams of pine", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 12.0, Material: "rush", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("12 grams of rush", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_household_kindling", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a tied bundle of pine kindling (@preindustrial_household_kindling)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_household_linen_sheet", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_linen_sheet"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "piece a linen sheet",
			Category = "Household Sewing",
			Blurb = "Piece a linen sheet using linen.",
			Action = "piecing a linen sheet",
			ActiveCraftItemSdesc = "a linen sheet taking shape",
			Gate = CatalogueRecipeGates.HouseholdSewingTailoring10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(30, "$0 match|matches two lengths of linen and fell|fells the joining seam flat.", "$0 match|matches two lengths of linen and fell|fells the joining seam flat.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 1050.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1050 grams of linen", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_household_linen_sheet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a broad pieced linen sheet (@preindustrial_household_linen_sheet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_household_linen_towel", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_linen_towel"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "hem a hand towel",
			Category = "Household Sewing",
			Blurb = "Hem a hand towel using linen.",
			Action = "hemming a hand towel",
			ActiveCraftItemSdesc = "a hand towel taking shape",
			Gate = CatalogueRecipeGates.HouseholdSewingTailoring10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(30, "$0 stitch|stitches a narrow hem and fasten|fastens a small hanging loop to one corner.", "$0 stitch|stitches a narrow hem and fasten|fastens a small hanging loop to one corner.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 245.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("245 grams of linen", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_household_linen_towel", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a flaxen hand towel with a blue stripe (@preindustrial_household_linen_towel)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_household_straw_tick", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_straw_tick"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "stuff a canvas mattress",
			Category = "Household Sewing",
			Blurb = "Stuff a canvas mattress using canvas and straw.",
			Action = "stuffing a canvas mattress",
			ActiveCraftItemSdesc = "a canvas mattress taking shape",
			Gate = CatalogueRecipeGates.HouseholdSewingTailoring15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 sew|sews the sides, pack|packs straw into the corners and lace|laces the opening shut.", "$0 sew|sews the sides, pack|packs straw into the corners and lace|laces the opening shut.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 1450.0, Material: "canvas", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1450 grams of canvas", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 5900.0, Material: "straw", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5900 grams of straw", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_household_straw_tick", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a straw-filled canvas mattress (@preindustrial_household_straw_tick)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_household_thread_spool", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_thread_spool"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "wind a spool of linen thread",
			Category = "Cords and Bindings",
			Blurb = "Wind a spool of linen thread using linen and beech.",
			Action = "winding a spool of linen thread",
			ActiveCraftItemSdesc = "a spool of linen thread taking shape",
			Gate = CatalogueRecipeGates.CordsAndBindingsRopemaking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1.", "$0 set|sets out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
				new(30, "$0 wind|winds fine thread tightly onto the core and catch|catches its tail in a notch.", "$0 wind|winds fine thread tightly onto the core and catch|catches its tail in a notch.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 55.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("55 grams of linen", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 22.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("22 grams of beech", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Drop Spindle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Drop Spindle tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_household_thread_spool", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a wooden spool of linen thread (@preindustrial_household_thread_spool)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_household_tinder_box", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_tinder_box"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "fold an iron tinderbox",
			Category = "Household Metalwork",
			Blurb = "Fold an iron tinderbox using wrought iron.",
			Action = "folding an iron tinderbox",
			ActiveCraftItemSdesc = "an iron tinderbox taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing20,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(55, "$0 fold|folds the sides up square and turn|turns the edges over a sliding lid.", "$0 fold|folds the sides up square and turn|turns the edges over a sliding lid.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 315.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("315 grams of wrought iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_household_tinder_box", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a flat iron tinderbox (@preindustrial_household_tinder_box)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_household_ward_basin", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_ward_basin"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "raise a copper wash basin",
			Category = "Household Metalwork",
			Blurb = "Raise a copper wash basin using copper and tin.",
			Action = "raising a copper wash basin",
			ActiveCraftItemSdesc = "a copper wash basin taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing20,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(55, "$0 raise|raises the sides, roll|rolls the rim and tin|tins the inside.", "$0 raise|raises the sides, roll|rolls the rim and tin|tins the inside.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 1440.0, Material: "copper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1440 grams of copper", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 55.0, Material: "tin", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("55 grams of tin", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_household_ward_basin", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a shallow copper washing basin (@preindustrial_household_ward_basin)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_household_ward_cup", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_ward_cup"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "cast a two-handled cup",
			Category = "Household Metalwork",
			Blurb = "Cast a two-handled cup using pewter.",
			Action = "casting a two-handled cup",
			ActiveCraftItemSdesc = "a two-handled cup taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(55, "$0 cast|casts a flared foot and fasten|fastens the two handles level with the rim.", "$0 cast|casts a flared foot and fasten|fastens the two handles level with the rim.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 302.0, Material: "pewter", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("302 grams of pewter", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Crucible", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Crucible tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Press Mold", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Press Mold tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_household_ward_cup", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a two-handled pewter cup (@preindustrial_household_ward_cup)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_household_washing_soap", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_washing_soap"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "cut a cake of washing soap",
			Category = "Household Sundries",
			Blurb = "Cut a cake of washing soap using soap.",
			Action = "cutting a cake of washing soap",
			ActiveCraftItemSdesc = "a cake of washing soap taking shape",
			Gate = CatalogueRecipeGates.HouseholdSundriesPerfumery10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1.", "$0 set|sets out $i1 beside $t1.", ExertionLevel.Stasis, 0),
				new(30, "$0 trim|trims a block to the breadth of a hand and press|presses a shallow mark into its face.", "$0 trim|trims a block to the breadth of a hand and press|presses a shallow mark into its face.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 260.0, Material: "soap", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("260 grams of soap", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Chopping Board", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Chopping Board tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_household_washing_soap", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a yellowish cake of washing soap (@preindustrial_household_washing_soap)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_household_wax_taper", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_wax_taper"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "dip a slender taper",
			Category = "Candles and Wicks",
			Blurb = "Dip a slender taper using beeswax and linen.",
			Action = "dipping a slender taper",
			ActiveCraftItemSdesc = "a slender taper taking shape",
			Gate = CatalogueRecipeGates.CandlesAndWicksCandlemaking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(30, "$0 draw|draws the wick through the molten wax in quick passes, letting each coat set.", "$0 draw|draws the wick through the molten wax in quick passes, letting each coat set.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 55.0, Material: "beeswax", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("55 grams of beeswax", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 2.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2 grams of linen", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_household_wax_taper", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a slender beeswax taper (@preindustrial_household_wax_taper)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_household_winter_blanket", "crafts", ["medieval", "renaissance"], ["item:medieval_industry_stock_yarn_skein", "item:preindustrial_household_winter_blanket"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "weave a winter blanket",
			Category = "Household Weaving",
			Blurb = "Weave a winter blanket using a skein of spun yarn.",
			Action = "weaving a winter blanket",
			ActiveCraftItemSdesc = "a winter blanket taking shape",
			Gate = CatalogueRecipeGates.HouseholdWeavingWeaving20,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 weave|weaves two dark bands across the ends, full|fulls the cloth and bind|binds its edges.", "$0 weave|weaves two dark bands across the ends, full|fulls the cloth and bind|binds its edges.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_yarn_skein", Quantity: 10) { Compatibility = new("10x a skein of spun yarn (@medieval_industry_stock_yarn_skein)", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Loom", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Loom tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Fulling Stocks", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Fulling Stocks tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_household_winter_blanket", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a heavy fulled wool blanket (@preindustrial_household_winter_blanket)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_altar_bell", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_altar_bell"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "cast an altar bell",
			Category = "Household Metalwork",
			Blurb = "Cast an altar bell using bronze and wrought iron.",
			Action = "casting an altar bell",
			ActiveCraftItemSdesc = "an altar bell taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 cast|casts the skirt and handle together and suspend|suspends a small clapper from the crown.", "$0 cast|casts the skirt and handle together and suspend|suspends a small clapper from the crown.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 465.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("465 grams of bronze", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 42.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("42 grams of wrought iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Crucible", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Crucible tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Press Mold", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Press Mold tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_altar_bell", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a little bronze altar bell (@preindustrial_latin_altar_bell)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_altar_cloth", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_altar_cloth"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "hem an altar cloth",
			Category = "Household Sewing",
			Blurb = "Hem an altar cloth using linen.",
			Action = "hemming an altar cloth",
			ActiveCraftItemSdesc = "an altar cloth taking shape",
			Gate = CatalogueRecipeGates.HouseholdSewingTailoring25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(100, "$0 join|joins the panels with a flat seam and draw|draws threads along the short edges to form an open border.", "$0 join|joins the panels with a flat seam and draw|draws threads along the short edges to form an open border.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 720.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("720 grams of linen", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_altar_cloth", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a white altar cloth with drawn-thread borders (@preindustrial_latin_altar_cloth)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_antiphonary", "crafts", ["medieval", "renaissance"], ["item:medieval_industry_stock_book_board_pair", "item:medieval_industry_stock_parchment_sheet", "item:medieval_industry_stock_sewing_thread", "item:preindustrial_latin_antiphonary"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "bind a choir antiphonary",
			Category = "Binding Service Books",
			Blurb = "Bind a choir antiphonary using a prepared parchment sheet, a pair of book boards, a spool of sewing thread, leather and brass.",
			Action = "binding a choir antiphonary",
			ActiveCraftItemSdesc = "a choir antiphonary taking shape",
			Gate = CatalogueRecipeGates.BindingServiceBooksBookbinding40,
			Difficulty = Difficulty.Hard,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1, $i2, $i3, $i4 and $i5 beside $t1 and $t2.", "$0 set|sets out $i1, $i2, $i3, $i4 and $i5 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(150, "$0 rule|rules the staves, sew|sews the broad gatherings onto bands and mount|mounts brass corners on the boards.", "$0 rule|rules the staves, sew|sews the broad gatherings onto bands and mount|mounts brass corners on the boards.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_parchment_sheet", Quantity: 45) { Compatibility = new("45x a prepared parchment sheet (@medieval_industry_stock_parchment_sheet)", []), QualityWeight = 1 },
				new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_book_board_pair", Quantity: 1) { Compatibility = new("1x a pair of book boards (@medieval_industry_stock_book_board_pair)", []), QualityWeight = 1 },
				new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 2100.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2100 grams of leather", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 1170.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1170 grams of brass", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Bookbinder's Sewing Frame", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Bookbinder's Sewing Frame tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Book Press", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Book Press tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_antiphonary", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a brass-cornered choir antiphonary (@preindustrial_latin_antiphonary)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_aspergillum", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_aspergillum"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "make a brass aspergillum",
			Category = "Household Metalwork",
			Blurb = "Make a brass aspergillum using brass and beech.",
			Action = "making a brass aspergillum",
			ActiveCraftItemSdesc = "a brass aspergillum taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing20,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(55, "$0 pierce|pierces the rounded head in rows and seat|seats its ferrule on the turned handle.", "$0 pierce|pierces the rounded head in rows and seat|seats its ferrule on the turned handle.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 200.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("200 grams of brass", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 60.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("60 grams of beech", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_aspergillum", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pierced brass aspergillum (@preindustrial_latin_aspergillum)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_book_of_hours", "crafts", ["medieval", "renaissance"], ["item:medieval_industry_stock_parchment_sheet", "item:medieval_industry_stock_sewing_thread", "item:preindustrial_latin_book_of_hours"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "bind a book of hours",
			Category = "Binding Service Books",
			Blurb = "Bind a book of hours using a prepared parchment sheet, a spool of sewing thread, leather, silk and beech.",
			Action = "binding a book of hours",
			ActiveCraftItemSdesc = "a book of hours taking shape",
			Gate = CatalogueRecipeGates.BindingServiceBooksBookbinding30,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1, $i2, $i3, $i4 and $i5 beside $t1 and $t2.", "$0 set|sets out $i1, $i2, $i3, $i4 and $i5 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(100, "$0 prick|pricks the leaves for ruling, stitch|stitches the gatherings between thin boards and thread|threads the silk ties.", "$0 prick|pricks the leaves for ruling, stitch|stitches the gatherings between thin boards and thread|threads the silk ties.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_parchment_sheet", Quantity: 10) { Compatibility = new("10x a prepared parchment sheet (@medieval_industry_stock_parchment_sheet)", []), QualityWeight = 1 },
				new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 85.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("85 grams of leather", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 20.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("20 grams of silk", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 85.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("85 grams of beech", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Bookbinder's Sewing Frame", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Bookbinder's Sewing Frame tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Book Press", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Book Press tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_book_of_hours", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pocket book of hours with blue silk ties (@preindustrial_latin_book_of_hours)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_boxwood_rosary", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_boxwood_rosary"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "string a boxwood rosary",
			Category = "Devotional Beadwork",
			Blurb = "String a boxwood rosary using boxwood and linen.",
			Action = "stringing a boxwood rosary",
			ActiveCraftItemSdesc = "a boxwood rosary taking shape",
			Gate = CatalogueRecipeGates.DevotionalBeadworkGemcraft20,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 bore|bores the beads, cut|cuts flutes in the larger ones and count|counts out the decades onto a cord.", "$0 bore|bores the beads, cut|cuts flutes in the larger ones and count|counts out the decades onto a cord.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 110.0, Material: "boxwood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("110 grams of boxwood", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 9.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("9 grams of linen", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Bead Drill", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Bead Drill tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Fine Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Fine Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_boxwood_rosary", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a rosary of smooth boxwood beads (@preindustrial_latin_boxwood_rosary)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_breviary", "crafts", ["medieval", "renaissance"], ["item:medieval_industry_stock_parchment_sheet", "item:medieval_industry_stock_sewing_thread", "item:preindustrial_latin_breviary"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "bind a breviary",
			Category = "Binding Service Books",
			Blurb = "Bind a breviary using a prepared parchment sheet, a spool of sewing thread, beech, leather and brass.",
			Action = "binding a breviary",
			ActiveCraftItemSdesc = "a breviary taking shape",
			Gate = CatalogueRecipeGates.BindingServiceBooksBookbinding25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1, $i2, $i3, $i4 and $i5 beside $t1 and $t2.", "$0 set|sets out $i1, $i2, $i3, $i4 and $i5 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(100, "$0 rule|rules paired columns, sew|sews the folded gatherings and set|sets two clasps into the covered boards.", "$0 rule|rules paired columns, sew|sews the folded gatherings and set|sets two clasps into the covered boards.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_parchment_sheet", Quantity: 20) { Compatibility = new("20x a prepared parchment sheet (@medieval_industry_stock_parchment_sheet)", []), QualityWeight = 1 },
				new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 235.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("235 grams of beech", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 200.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("200 grams of leather", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 65.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("65 grams of brass", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Bookbinder's Sewing Frame", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Bookbinder's Sewing Frame tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Book Press", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Book Press tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_breviary", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a clasped leather breviary (@preindustrial_latin_breviary)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_burse", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_burse"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "cover a silk burse",
			Category = "Household Sewing",
			Blurb = "Cover a silk burse using silk, linen and beech.",
			Action = "covering a silk burse",
			ActiveCraftItemSdesc = "a silk burse taking shape",
			Gate = CatalogueRecipeGates.HouseholdSewingTailoring25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 set|sets out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(100, "$0 cover|covers thin boards with silk, sew|sews in the linen pocket and join|joins the edges with gussets.", "$0 cover|covers thin boards with silk, sew|sews in the linen pocket and join|joins the edges with gussets.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 60.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("60 grams of silk", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 65.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("65 grams of linen", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 110.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("110 grams of beech", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_burse", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a stiff crimson silk burse (@preindustrial_latin_burse)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_chalice", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_chalice"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "raise a silver chalice",
			Category = "Ecclesiastical Silverwork",
			Blurb = "Raise a silver chalice using silver, gold and glass.",
			Action = "raising a silver chalice",
			ActiveCraftItemSdesc = "a silver chalice taking shape",
			Gate = CatalogueRecipeGates.EcclesiasticalSilverworkSilversmithing40,
			Difficulty = Difficulty.Hard,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1, $i2 and $i3 beside $t1, $t2 and $t3.", "$0 set|sets out $i1, $i2 and $i3 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(150, "$0 raise|raises the cup, join|joins it to the knopped stem and burnish|burnishes the gilding inside.", "$0 raise|raises the cup, join|joins it to the knopped stem and burnish|burnishes the gilding inside.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 510.0, Material: "silver", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("510 grams of silver", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "gold", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of gold", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 12.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("12 grams of glass", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Jeweller's Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Jeweller's Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Jeweller's Burnisher", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Jeweller's Burnisher tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_chalice", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a silver chalice with a gilt cup (@preindustrial_latin_chalice)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_ciborium", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_ciborium"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "fit a covered ciborium",
			Category = "Ecclesiastical Silverwork",
			Blurb = "Fit a covered ciborium using silver and gold.",
			Action = "fitting a covered ciborium",
			ActiveCraftItemSdesc = "a covered ciborium taking shape",
			Gate = CatalogueRecipeGates.EcclesiasticalSilverworkSilversmithing40,
			Difficulty = Difficulty.Hard,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(150, "$0 chase|chases a wreath on the cover and fit|fits its rim to the bowl before gilding the seam.", "$0 chase|chases a wreath on the cover and fit|fits its rim to the bowl before gilding the seam.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 680.0, Material: "silver", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("680 grams of silver", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 10.0, Material: "gold", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("10 grams of gold", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Jeweller's Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Jeweller's Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Jeweller's Burnisher", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Jeweller's Burnisher tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_ciborium", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a footed silver ciborium (@preindustrial_latin_ciborium)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_coral_rosary", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_coral_rosary"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "string a coral rosary",
			Category = "Devotional Beadwork",
			Blurb = "String a coral rosary using coral, silver and silk.",
			Action = "stringing a coral rosary",
			ActiveCraftItemSdesc = "a coral rosary taking shape",
			Gate = CatalogueRecipeGates.DevotionalBeadworkGemcraft35,
			Difficulty = Difficulty.Hard,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 set|sets out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(150, "$0 polish|polishes the coral and string|strings it in decades between the pierced silver beads.", "$0 polish|polishes the coral and string|strings it in decades between the pierced silver beads.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 98.0, Material: "coral", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("98 grams of coral", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 38.0, Material: "silver", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("38 grams of silver", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of silk", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Bead Drill", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Bead Drill tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Fine Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Fine Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_coral_rosary", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a red coral rosary with silver spacers (@preindustrial_latin_coral_rosary)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_corporal", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_corporal"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "hem a linen corporal",
			Category = "Household Sewing",
			Blurb = "Hem a linen corporal using linen and silk.",
			Action = "hemming a linen corporal",
			ActiveCraftItemSdesc = "a linen corporal taking shape",
			Gate = CatalogueRecipeGates.HouseholdSewingTailoring20,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 square|squares the cloth, turn|turns a narrow hem and work|works a tiny red cross at one edge.", "$0 square|squares the cloth, turn|turns a narrow hem and work|works a tiny red cross at one edge.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 70.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("70 grams of linen", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 2.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2 grams of silk", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_corporal", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a square linen corporal (@preindustrial_latin_corporal)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_cruet", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_cruet"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "blow an altar cruet",
			Category = "Household Glass",
			Blurb = "Blow an altar cruet using glass.",
			Action = "blowing an altar cruet",
			ActiveCraftItemSdesc = "an altar cruet taking shape",
			Gate = CatalogueRecipeGates.HouseholdGlassGlassblowing25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 draw|draws out a fine neck, trail|trails a ring of glass around it and fit|fits a stopper.", "$0 draw|draws out a fine neck, trail|trails a ring of glass around it and fit|fits a stopper.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 220.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("220 grams of glass", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Blowpipe", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Blowpipe tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Glory Hole", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Glory Hole tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Annealing Lehr", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Annealing Lehr tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_cruet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a clear glass altar cruet (@preindustrial_latin_cruet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_friar_girdle", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_friar_girdle"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "knot a friar’s girdle",
			Category = "Cords and Bindings",
			Blurb = "Knot a friar’s girdle using hemp and linen.",
			Action = "knotting a friar’s girdle",
			ActiveCraftItemSdesc = "a friar’s girdle taking shape",
			Gate = CatalogueRecipeGates.CordsAndBindingsRopemaking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1.", "$0 set|sets out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
				new(30, "$0 twist|twists three strands together, whip|whips the ends and tie|ties three heavy knots.", "$0 twist|twists three strands together, whip|whips the ends and tie|ties three heavy knots.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 215.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("215 grams of hemp", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 4.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4 grams of linen", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Drop Spindle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Drop Spindle tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_friar_girdle", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a friar’s three-knotted hemp girdle (@preindustrial_latin_friar_girdle)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_missal", "crafts", ["medieval", "renaissance"], ["item:medieval_industry_stock_book_board_pair", "item:medieval_industry_stock_parchment_sheet", "item:medieval_industry_stock_sewing_thread", "item:preindustrial_latin_missal"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "bind an altar missal",
			Category = "Binding Service Books",
			Blurb = "Bind an altar missal using a prepared parchment sheet, a pair of book boards, a spool of sewing thread, leather and brass.",
			Action = "binding an altar missal",
			ActiveCraftItemSdesc = "an altar missal taking shape",
			Gate = CatalogueRecipeGates.BindingServiceBooksBookbinding35,
			Difficulty = Difficulty.Hard,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1, $i2, $i3, $i4 and $i5 beside $t1 and $t2.", "$0 set|sets out $i1, $i2, $i3, $i4 and $i5 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(150, "$0 rule|rules broad margins before sewing the gatherings, then cover|covers the boards in red leather and fit|fits the corners.", "$0 rule|rules broad margins before sewing the gatherings, then cover|covers the boards in red leather and fit|fits the corners.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_parchment_sheet", Quantity: 45) { Compatibility = new("45x a prepared parchment sheet (@medieval_industry_stock_parchment_sheet)", []), QualityWeight = 1 },
				new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_book_board_pair", Quantity: 1) { Compatibility = new("1x a pair of book boards (@medieval_industry_stock_book_board_pair)", []), QualityWeight = 1 },
				new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 1100.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1100 grams of leather", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 165.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("165 grams of brass", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Bookbinder's Sewing Frame", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Bookbinder's Sewing Frame tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Book Press", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Book Press tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_missal", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a large red-bound altar missal (@preindustrial_latin_missal)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_monstrance", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_monstrance"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "assemble a turreted monstrance",
			Category = "Ecclesiastical Silverwork",
			Blurb = "Assemble a turreted monstrance using silver, glass and gold.",
			Action = "assembling a turreted monstrance",
			ActiveCraftItemSdesc = "a turreted monstrance taking shape",
			Gate = CatalogueRecipeGates.EcclesiasticalSilverworkSilversmithing50,
			Difficulty = Difficulty.Hard,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1, $i2 and $i3 beside $t1, $t2 and $t3.", "$0 set|sets out $i1, $i2 and $i3 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(150, "$0 seat|seats the clear cylinder on the stem and fix|fixes the delicate openwork tower above it.", "$0 seat|seats the clear cylinder on the stem and fix|fixes the delicate openwork tower above it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 1350.0, Material: "silver", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1350 grams of silver", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 250.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("250 grams of glass", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 15.0, Material: "gold", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("15 grams of gold", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Jeweller's Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Jeweller's Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Jeweller's Burnisher", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Jeweller's Burnisher tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_monstrance", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a turreted silver monstrance (@preindustrial_latin_monstrance)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_paten", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_paten"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "raise a silver paten",
			Category = "Ecclesiastical Silverwork",
			Blurb = "Raise a silver paten using silver and gold.",
			Action = "raising a silver paten",
			ActiveCraftItemSdesc = "a silver paten taking shape",
			Gate = CatalogueRecipeGates.EcclesiasticalSilverworkSilversmithing30,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 sink|sinks the shallow well, gild|gilds its centre and cut|cuts a fine cross into the rim.", "$0 sink|sinks the shallow well, gild|gilds its centre and cut|cuts a fine cross into the rim.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 260.0, Material: "silver", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("260 grams of silver", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 4.0, Material: "gold", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4 grams of gold", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Jeweller's Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Jeweller's Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Jeweller's Burnisher", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Jeweller's Burnisher tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_paten", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a silver paten with a gilt well (@preindustrial_latin_paten)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_pax_brede", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_pax_brede"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "chase a brass pax",
			Category = "Household Metalwork",
			Blurb = "Chase a brass pax using brass.",
			Action = "chasing a brass pax",
			ActiveCraftItemSdesc = "a brass pax taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing30,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 work|works the relief up from the back and chase|chases the folds of the figures from the front.", "$0 work|works the relief up from the back and chase|chases the folds of the figures from the front.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 560.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("560 grams of brass", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_pax_brede", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a brass pax with a relief of the Pietà (@preindustrial_latin_pax_brede)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_pilgrim_badge", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_pilgrim_badge"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "cast a shell pilgrim badge",
			Category = "Household Metalwork",
			Blurb = "Cast a shell pilgrim badge using pewter.",
			Action = "casting a shell pilgrim badge",
			ActiveCraftItemSdesc = "a shell pilgrim badge taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(55, "$0 cast|casts the shallow ribbed shell and open|opens a pair of sewing holes at the hinge.", "$0 cast|casts the shallow ribbed shell and open|opens a pair of sewing holes at the hinge.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 35.0, Material: "pewter", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("35 grams of pewter", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Crucible", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Crucible tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Press Mold", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Press Mold tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_pilgrim_badge", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a scallop-shell pilgrim badge (@preindustrial_latin_pilgrim_badge)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_processional_cross", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_processional_cross"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "face a processional cross with brass",
			Category = "Household Joinery",
			Blurb = "Face a processional cross with brass using walnut, brass and copper.",
			Action = "facing a processional cross with brass",
			ActiveCraftItemSdesc = "a processional cross with brass taking shape",
			Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry30,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 set|sets out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(100, "$0 shape|shapes the trefoils and pin|pins brass to the wooden arms before fitting the long staff.", "$0 shape|shapes the trefoils and pin|pins brass to the wooden arms before fitting the long staff.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 2190.0, Material: "walnut", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2190 grams of walnut", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 450.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("450 grams of brass", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 20.0, Material: "copper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("20 grams of copper", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_processional_cross", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a tall processional cross faced with brass (@preindustrial_latin_processional_cross)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_purificator", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_purificator"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "hem a purificator",
			Category = "Household Sewing",
			Blurb = "Hem a purificator using linen.",
			Action = "hemming a purificator",
			ActiveCraftItemSdesc = "a purificator taking shape",
			Gate = CatalogueRecipeGates.HouseholdSewingTailoring10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(30, "$0 fold|folds the long edges inwards and sew|sews a small cross into the centre.", "$0 fold|folds the long edges inwards and sew|sews a small cross into the centre.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 45.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("45 grams of linen", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_purificator", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a narrow linen purificator (@preindustrial_latin_purificator)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_latin_pyx", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_pyx"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance"],
			UseExplicitStableReference = true,
			Name = "make a hinged silver pyx",
			Category = "Ecclesiastical Silverwork",
			Blurb = "Make a hinged silver pyx using silver.",
			Action = "making a hinged silver pyx",
			ActiveCraftItemSdesc = "a hinged silver pyx taking shape",
			Gate = CatalogueRecipeGates.EcclesiasticalSilverworkSilversmithing25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 shape|shapes two shallow halves and file|files the catch until it closes with a click.", "$0 shape|shapes two shallow halves and file|files the catch until it closes with a click.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 132.0, Material: "silver", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("132 grams of silver", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Jeweller's Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Jeweller's Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Jeweller's Burnisher", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Jeweller's Burnisher tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_latin_pyx", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a hinged silver pyx (@preindustrial_latin_pyx)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
	];

	public static IReadOnlyList<CatalogueRecipeDefinition> KitchenUtensils() =>
	[
		new()
		{
			Metadata = new("household/preindustrial_food_catalogue_liquid_amphora", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_catalogue_liquid_amphora"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "throw a broad-shouldered amphora",
			Category = "Kitchen Pottery",
			Blurb = "Throw a broad-shouldered amphora using clay.",
			Action = "throwing a broad-shouldered amphora",
			ActiveCraftItemSdesc = "a broad-shouldered amphora taking shape",
			Gate = CatalogueRecipeGates.KitchenPotteryPottery20,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 join|joins two thrown sections, pull|pulls handles up to the neck and fire|fires the jar.", "$0 join|joins two thrown sections, pull|pulls handles up to the neck and fire|fires the jar.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 10800.0, Material: "clay", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("10800 grams of clay", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Potter's Wheel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Potter's Wheel tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Lit Kiln", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lit Kiln tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_food_catalogue_liquid_amphora", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a broad-shouldered clay amphora (@preindustrial_food_catalogue_liquid_amphora)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_kitchen_alembic", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_kitchen_alembic"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "shape a copper alembic",
			Category = "Household Metalwork",
			Blurb = "Shape a copper alembic using copper and tin.",
			Action = "shaping a copper alembic",
			ActiveCraftItemSdesc = "a copper alembic taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing35,
			Difficulty = Difficulty.Hard,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(150, "$0 raise|raises the vessel and cap separately and dress|dresses the seams smooth with a small hammer.", "$0 raise|raises the vessel and cap separately and dress|dresses the seams smooth with a small hammer.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 4550.0, Material: "copper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4550 grams of copper", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 80.0, Material: "tin", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("80 grams of tin", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_kitchen_alembic", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a domed copper alembic (@preindustrial_kitchen_alembic)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_kitchen_baking_tray", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_kitchen_baking_tray"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "form a clay baking tray",
			Category = "Kitchen Pottery",
			Blurb = "Form a clay baking tray using clay.",
			Action = "forming a clay baking tray",
			ActiveCraftItemSdesc = "a clay baking tray taking shape",
			Gate = CatalogueRecipeGates.KitchenPotteryPottery10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(30, "$0 press|presses out a broad slab, lift|lifts the edges into a low rim and fire|fires it hard.", "$0 press|presses out a broad slab, lift|lifts the edges into a low rim and fire|fires it hard.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 2350.0, Material: "clay", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2350 grams of clay", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Potter's Rib", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Potter's Rib tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Lit Kiln", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lit Kiln tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_kitchen_baking_tray", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a flat red-clay baking tray (@preindustrial_kitchen_baking_tray)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_kitchen_chopping_board", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_kitchen_chopping_board"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "make a chopping board",
			Category = "Household Joinery",
			Blurb = "Make a chopping board using elm.",
			Action = "making a chopping board",
			ActiveCraftItemSdesc = "a chopping board taking shape",
			Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(30, "$0 cut|cuts a shallow gutter along the edges and fasten|fastens two cleats beneath the board.", "$0 cut|cuts a shallow gutter along the edges and fasten|fastens two cleats beneath the board.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 1620.0, Material: "elm", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1620 grams of elm", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_kitchen_chopping_board", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a thick elm chopping board (@preindustrial_kitchen_chopping_board)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_kitchen_drying_rack", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_kitchen_drying_rack"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "lace a drying rack",
			Category = "Household Joinery",
			Blurb = "Lace a drying rack using reed, oak and hemp.",
			Action = "lacing a drying rack",
			ActiveCraftItemSdesc = "a drying rack taking shape",
			Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 set|sets out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 lash|lashes parallel reeds to the light frame and open|opens the jointed feet to test their balance.", "$0 lash|lashes parallel reeds to the light frame and open|opens the jointed feet to test their balance.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 1500.0, Material: "reed", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1500 grams of reed", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 800.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("800 grams of oak", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 115.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("115 grams of hemp", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_kitchen_drying_rack", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a slatted reed drying rack (@preindustrial_kitchen_drying_rack)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_kitchen_ewer", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_kitchen_ewer"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "throw a pouring ewer",
			Category = "Kitchen Pottery",
			Blurb = "Throw a pouring ewer using clay.",
			Action = "throwing a pouring ewer",
			ActiveCraftItemSdesc = "a pouring ewer taking shape",
			Gate = CatalogueRecipeGates.KitchenPotteryPottery20,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 draw|draws out a high handle, brush|brushes leaf shapes under the lip and fire|fires the ewer.", "$0 draw|draws out a high handle, brush|brushes leaf shapes under the lip and fire|fires the ewer.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 1250.0, Material: "clay", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1250 grams of clay", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Potter's Wheel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Potter's Wheel tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Lit Kiln", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lit Kiln tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_kitchen_ewer", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a green-leafed earthenware ewer (@preindustrial_kitchen_ewer)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_kitchen_frying_pan", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_kitchen_frying_pan"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "forge a frying pan",
			Category = "Household Metalwork",
			Blurb = "Forge a frying pan using wrought iron.",
			Action = "forging a frying pan",
			ActiveCraftItemSdesc = "a frying pan taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing20,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(55, "$0 dish|dishes the hot iron, turn|turns the lip and rivet|rivets the handle to the rim.", "$0 dish|dishes the hot iron, turn|turns the lip and rivet|rivets the handle to the rim.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 1600.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1600 grams of wrought iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_kitchen_frying_pan", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a shallow iron frying pan (@preindustrial_kitchen_frying_pan)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_kitchen_mixing_bowl", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_kitchen_mixing_bowl"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "turn a mixing bowl",
			Category = "Household Joinery",
			Blurb = "Turn a mixing bowl using beech.",
			Action = "turning a mixing bowl",
			ActiveCraftItemSdesc = "a mixing bowl taking shape",
			Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 cut|cuts the hollow in a low arc and round|rounds the lip as the wood turns.", "$0 cut|cuts the hollow in a low arc and round|rounds the lip as the wood turns.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 1100.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1100 grams of beech", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Lathe", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lathe tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_kitchen_mixing_bowl", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a deep turned beechwood mixing bowl (@preindustrial_kitchen_mixing_bowl)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_kitchen_mortar", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_kitchen_mortar"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "carve a kitchen mortar and pestle",
			Category = "Household Stonework",
			Blurb = "Carve a kitchen mortar and pestle using marble.",
			Action = "carving a kitchen mortar and pestle",
			ActiveCraftItemSdesc = "a kitchen mortar and pestle taking shape",
			Gate = CatalogueRecipeGates.HouseholdStoneworkMasonry25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(100, "$0 hollow|hollows the block, grind|grinds the bowl and round|rounds the pestle to fit it.", "$0 hollow|hollows the block, grind|grinds the bowl and round|rounds the pestle to fit it.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 4050.0, Material: "marble", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4050 grams of marble", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Stone Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Stone Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_kitchen_mortar", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a veined marble mortar and pestle (@preindustrial_kitchen_mortar)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_kitchen_roasting_pan", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_kitchen_roasting_pan"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "raise a copper roasting pan",
			Category = "Household Metalwork",
			Blurb = "Raise a copper roasting pan using copper and tin.",
			Action = "raising a copper roasting pan",
			ActiveCraftItemSdesc = "a copper roasting pan taking shape",
			Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing25,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
				new(100, "$0 turn|turns up the four edges, tin|tins the inside and fit|fits a pair of bails.", "$0 turn|turns up the four edges, tin|tins the inside and fit|fits a pair of bails.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 2550.0, Material: "copper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2550 grams of copper", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 65.0, Material: "tin", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("65 grams of tin", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_kitchen_roasting_pan", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a deep tinned copper roasting pan (@preindustrial_kitchen_roasting_pan)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_kitchen_rolling_pin", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_kitchen_rolling_pin"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "turn a rolling pin",
			Category = "Household Joinery",
			Blurb = "Turn a rolling pin using beech.",
			Action = "turning a rolling pin",
			ActiveCraftItemSdesc = "a rolling pin taking shape",
			Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(30, "$0 true|trues the cylinder, round|rounds its ends and smooth|smooths the working surface.", "$0 true|trues the cylinder, round|rounds its ends and smooth|smooths the working surface.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 730.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("730 grams of beech", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Lathe", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lathe tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_kitchen_rolling_pin", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a long beechwood rolling pin (@preindustrial_kitchen_rolling_pin)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_kitchen_sauce_jar", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_kitchen_sauce_jar"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "throw a sauce jar",
			Category = "Kitchen Pottery",
			Blurb = "Throw a sauce jar using clay.",
			Action = "throwing a sauce jar",
			ActiveCraftItemSdesc = "a sauce jar taking shape",
			Gate = CatalogueRecipeGates.KitchenPotteryPottery15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 pull|pulls up the narrow neck, pinch|pinches a lip into one side and fire|fires the glazed jar.", "$0 pull|pulls up the narrow neck, pinch|pinches a lip into one side and fire|fires the glazed jar.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 460.0, Material: "clay", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("460 grams of clay", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Potter's Wheel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Potter's Wheel tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Lit Kiln", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lit Kiln tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_kitchen_sauce_jar", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a stoppered glaze-lined sauce jar (@preindustrial_kitchen_sauce_jar)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_kitchen_screw_press", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_kitchen_screw_press"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "build a screw press",
			Category = "Household Joinery",
			Blurb = "Build a screw press using oak and wrought iron.",
			Action = "building a screw press",
			ActiveCraftItemSdesc = "a screw press taking shape",
			Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry35,
			Difficulty = Difficulty.Hard,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(150, "$0 fit|fits the basket between the posts, cut|cuts a matching thread in the crosspiece and test|tests the travel of the board.", "$0 fit|fits the basket between the posts, cut|cuts a matching thread in the crosspiece and test|tests the travel of the board.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 37000.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("37000 grams of oak", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 620.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("620 grams of wrought iron", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_kitchen_screw_press", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a hardwood screw press (@preindustrial_kitchen_screw_press)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("household/preindustrial_kitchen_stew_pot", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_kitchen_stew_pot"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/HouseholdCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "throw a stew pot",
			Category = "Kitchen Pottery",
			Blurb = "Throw a stew pot using clay.",
			Action = "throwing a stew pot",
			ActiveCraftItemSdesc = "a stew pot taking shape",
			Gate = CatalogueRecipeGates.KitchenPotteryPottery15,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 belly|bellies the sides over a flat foot, pull|pulls out two lugs and fire|fires the glazed clay.", "$0 belly|bellies the sides over a flat foot, pull|pulls out two lugs and fire|fires the glazed clay.", ExertionLevel.Stasis, 0),
				new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 2100.0, Material: "clay", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2100 grams of clay", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Potter's Wheel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Potter's Wheel tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Lit Kiln", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lit Kiln tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_kitchen_stew_pot", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a round-bellied earthenware stew pot (@preindustrial_kitchen_stew_pot)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
	];
}
