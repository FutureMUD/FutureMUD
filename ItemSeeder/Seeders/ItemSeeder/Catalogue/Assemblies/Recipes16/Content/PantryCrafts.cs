#nullable enable

using MudSharp.Body;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.RPG.Checks;
using System.Collections.Generic;

namespace DatabaseSeeder.Seeders;

public static partial class Recipes16Stock
{
	public static IReadOnlyList<CatalogueRecipeDefinition> PantryCrafts() =>
	[
		new()
		{
			Metadata = new("staples/hearth_wheat_loaf", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_hearth_wheat_loaf"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "bake a hearth loaf",
			Category = "Bread and Pastry",
			Blurb = "Bake a hearth loaf using wheat, water and salt.",
			Action = "baking a round hearth-baked wheat loaf",
			ActiveCraftItemSdesc = "a round hearth-baked wheat loaf in preparation",
			Gate = CatalogueRecipeGates.BreadAndPastryBaking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 cup|cups the dough into a round, score|scores the crown and slide|slides it into the hot oven.", "$0 cup|cups the dough into a round, score|scores the crown and slide|slides it into the hot oven.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 400.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("400 grams of wheat", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.27) { Compatibility = new("270 millilitres of water", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 6.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("6 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_hearth_wheat_loaf", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "liquid"), new(3, "seasoning")]) { Compatibility = new("1x a round hearth-baked wheat loaf (@preindustrial_food_hearth_wheat_loaf)", ["ingredient $i1 = base", "ingredient $i2 = liquid", "ingredient $i3 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/coarse_maslin_loaf", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_coarse_maslin_loaf"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "bake a mixed rye and wheat loaf",
			Category = "Bread and Pastry",
			Blurb = "Bake a mixed rye and wheat loaf using rye, wheat, water and salt.",
			Action = "baking a coarse maslin loaf",
			ActiveCraftItemSdesc = "a coarse maslin loaf in preparation",
			Gate = CatalogueRecipeGates.BreadAndPastryBaking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 fold|folds the sticky dough over itself, dust|dusts the top with rye and bake|bakes it to a firm crust.", "$0 fold|folds the sticky dough over itself, dust|dusts the top with rye and bake|bakes it to a firm crust.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 260.0, Material: "rye", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("260 grams of rye", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 240.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("240 grams of wheat", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.31) { Compatibility = new("310 millilitres of water", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_coarse_maslin_loaf", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "liquid"), new(4, "seasoning")]) { Compatibility = new("1x a coarse maslin loaf (@preindustrial_food_coarse_maslin_loaf)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = liquid", "ingredient $i4 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/brown_barley_loaf", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_brown_barley_loaf"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "bake a brown barley loaf",
			Category = "Bread and Pastry",
			Blurb = "Bake a brown barley loaf using barley, wheat, water and salt.",
			Action = "baking a squat brown barley loaf",
			ActiveCraftItemSdesc = "a squat brown barley loaf in preparation",
			Gate = CatalogueRecipeGates.BreadAndPastryBaking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 knead|kneads the two meals together, letting the barley take up the water before shaping the loaf.", "$0 knead|kneads the two meals together, letting the barley take up the water before shaping the loaf.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 310.0, Material: "barley", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("310 grams of barley", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 170.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("170 grams of wheat", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.3) { Compatibility = new("300 millilitres of water", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 6.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("6 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_brown_barley_loaf", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "liquid"), new(4, "seasoning")]) { Compatibility = new("1x a squat brown barley loaf (@preindustrial_food_brown_barley_loaf)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = liquid", "ingredient $i4 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/coarse_barley_flatbread", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_coarse_barley_flatbread"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "griddle a barley flatbread",
			Category = "Bread and Pastry",
			Blurb = "Griddle a barley flatbread using barley, water and salt.",
			Action = "griddling a coarse barley flatbread",
			ActiveCraftItemSdesc = "a coarse barley flatbread in preparation",
			Gate = CatalogueRecipeGates.BreadAndPastryBaking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(30, "$0 pat|pats out a thin round and turn|turns it when blisters rise on the surface.", "$0 pat|pats out a thin round and turn|turns it when blisters rise on the surface.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 205.0, Material: "barley", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("205 grams of barley", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.155) { Compatibility = new("155 millilitres of water", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 4.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_coarse_barley_flatbread", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "liquid"), new(3, "seasoning")]) { Compatibility = new("1x a coarse barley flatbread (@preindustrial_food_coarse_barley_flatbread)", ["ingredient $i1 = base", "ingredient $i2 = liquid", "ingredient $i3 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/caraway_rye_bread", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_caraway_rye_bread"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "bake caraway rye bread",
			Category = "Bread and Pastry",
			Blurb = "Bake caraway rye bread using rye, wheat, caraway, water and salt.",
			Action = "baking a caraway rye bread",
			ActiveCraftItemSdesc = "a caraway rye bread in preparation",
			Gate = CatalogueRecipeGates.BreadAndPastryBaking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2, $i3, $i4 and $i5 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2, $i3, $i4 and $i5 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 work|works the seeds through dark dough and bake|bakes the loaf until fragrant.", "$0 work|works the seeds through dark dough and bake|bakes the loaf until fragrant.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 380.0, Material: "rye", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("380 grams of rye", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 70.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("70 grams of wheat", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 6.0, Material: "caraway", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("6 grams of caraway", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.27) { Compatibility = new("270 millilitres of water", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 6.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("6 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_caraway_rye_bread", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient"), new(4, "liquid"), new(5, "seasoning")]) { Compatibility = new("1x a caraway rye bread (@preindustrial_food_caraway_rye_bread)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient", "ingredient $i4 = liquid", "ingredient $i5 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/braided_bread_dough", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_braided_bread_dough"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "braid bread dough",
			Category = "Bread and Pastry",
			Blurb = "Braid bread dough using wheat, water, egg and salt.",
			Action = "shaping a braid of raw bread dough",
			ActiveCraftItemSdesc = "a braid of raw bread dough in preparation",
			Gate = CatalogueRecipeGates.BreadAndPastryBaking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1.", ExertionLevel.Stasis, 0),
				new(30, "$0 divide|divides the dough in thirds and cross|crosses the long strands into a braid.", "$0 divide|divides the dough in thirds and cross|crosses the long strands into a braid.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 set|sets the failed batch aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 415.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("415 grams of wheat", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.23) { Compatibility = new("230 millilitres of water", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 65.0, Material: "egg", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("65 grams of egg", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 6.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("6 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_food_braided_bread_dough", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a braid of raw bread dough (@preindustrial_food_braided_bread_dough)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/egg_glazed_festival_loaf", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_braided_bread_dough", "item:preindustrial_food_egg_glazed_festival_loaf"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "glaze a festival loaf",
			Category = "Bread and Pastry",
			Blurb = "Glaze a festival loaf using a braid of raw bread dough, egg and honey.",
			Action = "baking an egg-glazed festival loaf",
			ActiveCraftItemSdesc = "an egg-glazed festival loaf in preparation",
			Gate = CatalogueRecipeGates.BreadAndPastryBaking20,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 brush|brushes beaten egg and honey along the ridges of the braid and bake|bakes it until glossy.", "$0 brush|brushes beaten egg and honey along the ridges of the braid and bake|bakes it until glossy.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueItemRecipeInput(ItemStableReference: "preindustrial_food_braided_bread_dough", Quantity: 1) { Compatibility = new("1x a braid of raw bread dough (@preindustrial_food_braided_bread_dough)", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 40.0, Material: "egg", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("40 grams of egg", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 20.0, Material: "honey", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("20 grams of honey", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_egg_glazed_festival_loaf", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient")]) { Compatibility = new("1x an egg-glazed festival loaf (@preindustrial_food_egg_glazed_festival_loaf)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/famine_husk_loaf", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_famine_husk_loaf"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "bake a coarse husk loaf",
			Category = "Bread and Pastry",
			Blurb = "Bake a coarse husk loaf using barley, oat, water and salt.",
			Action = "baking a meagre husk loaf",
			ActiveCraftItemSdesc = "a meagre husk loaf in preparation",
			Gate = CatalogueRecipeGates.BreadAndPastryBaking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 press|presses the rough, poorly sifted meal into a low loaf and bake|bakes it hard.", "$0 press|presses the rough, poorly sifted meal into a low loaf and bake|bakes it hard.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 290.0, Material: "barley", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("290 grams of barley", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 190.0, Material: "oat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("190 grams of oat", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.285) { Compatibility = new("0.285 litres of water", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 4.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_famine_husk_loaf", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "liquid"), new(4, "seasoning")]) { Compatibility = new("1x a meagre husk loaf (@preindustrial_food_famine_husk_loaf)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = liquid", "ingredient $i4 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/pan_fried_bread_scraps", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_pan_fried_bread_scraps"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "crisp bread scraps",
			Category = "Kitchen Staples",
			Blurb = "Crisp bread scraps using bread, olive oil and garlic.",
			Action = "frying a plate of fried bread scraps",
			ActiveCraftItemSdesc = "a plate of fried bread scraps in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(30, "$0 rub|rubs the torn bread with garlic and fry|fries it in a thin film of oil.", "$0 rub|rubs the torn bread with garlic and fry|fries it in a thin film of oil.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 180.0, Material: "bread", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("180 grams of bread", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "olive oil", Litres: 0.035) { Compatibility = new("35 millilitres of olive oil", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "garlic", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of garlic", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Frypan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Frypan tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_pan_fried_bread_scraps", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "seasoning")]) { Compatibility = new("1x a plate of fried bread scraps (@preindustrial_food_pan_fried_bread_scraps)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/barley_porridge", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_barley_porridge"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "boil barley porridge",
			Category = "Kitchen Staples",
			Blurb = "Boil barley porridge using barley, water and salt.",
			Action = "cooking a bowl of barley porridge",
			ActiveCraftItemSdesc = "a bowl of barley porridge in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 scatter|scatters in the grain and stir|stirs from the bottom as the porridge thickens.", "$0 scatter|scatters in the grain and stir|stirs from the bottom as the porridge thickens.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 145.0, Material: "barley", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("145 grams of barley", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.42) { Compatibility = new("420 millilitres of water", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 2.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_barley_porridge", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "liquid"), new(3, "seasoning")]) { Compatibility = new("1x a bowl of barley porridge (@preindustrial_food_barley_porridge)", ["ingredient $i1 = base", "ingredient $i2 = liquid", "ingredient $i3 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/barley_and_leek_soup", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_barley_and_leek_soup"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "make barley and leek soup",
			Category = "Kitchen Staples",
			Blurb = "Make barley and leek soup using barley, leek and green vegetable stock.",
			Action = "cooking a bowl of barley and leek soup",
			ActiveCraftItemSdesc = "a bowl of barley and leek soup in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 slice|slices the leeks across the grain and add|adds them as the barley begins to swell.", "$0 slice|slices the leeks across the grain and add|adds them as the barley begins to swell.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 100.0, Material: "barley", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("100 grams of barley", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 95.0, Material: "leek", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("95 grams of leek", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "green vegetable stock", Litres: 0.36) { Compatibility = new("360 millilitres of green vegetable stock", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_barley_and_leek_soup", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient")]) { Compatibility = new("1x a bowl of barley and leek soup (@preindustrial_food_barley_and_leek_soup)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/barley_and_mushroom_soup", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_barley_and_mushroom_soup"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "make mushroom and barley soup",
			Category = "Kitchen Staples",
			Blurb = "Make mushroom and barley soup using barley, mushroom and fresh herb broth.",
			Action = "cooking a bowl of barley and mushroom soup",
			ActiveCraftItemSdesc = "a bowl of barley and mushroom soup in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 tear|tears the mushrooms into narrow strips and simmer|simmers them with the grain.", "$0 tear|tears the mushrooms into narrow strips and simmer|simmers them with the grain.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 105.0, Material: "barley", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("105 grams of barley", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 105.0, Material: "mushroom", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("105 grams of mushroom", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "fresh herb broth", Litres: 0.35) { Compatibility = new("0.35 litres of fresh herb broth", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_barley_and_mushroom_soup", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient")]) { Compatibility = new("1x a bowl of barley and mushroom soup (@preindustrial_food_barley_and_mushroom_soup)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/cabbage_and_leek_broth", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_cabbage_and_leek_broth"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "cook cabbage and leek broth",
			Category = "Kitchen Staples",
			Blurb = "Cook cabbage and leek broth using cabbage, leek, water and salt.",
			Action = "cooking a bowl of cabbage and leek broth",
			ActiveCraftItemSdesc = "a bowl of cabbage and leek broth in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 shred|shreds the cabbage into the pot and add|adds leek rings as the leaves soften.", "$0 shred|shreds the cabbage into the pot and add|adds leek rings as the leaves soften.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 140.0, Material: "cabbage", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("140 grams of cabbage", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 80.0, Material: "leek", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("80 grams of leek", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.38) { Compatibility = new("380 millilitres of water", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 3.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_cabbage_and_leek_broth", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "liquid"), new(4, "seasoning")]) { Compatibility = new("1x a bowl of cabbage and leek broth (@preindustrial_food_cabbage_and_leek_broth)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = liquid", "ingredient $i4 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/cabbage_and_onion_stew", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_cabbage_and_onion_stew"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "stew cabbage and onions",
			Category = "Kitchen Staples",
			Blurb = "Stew cabbage and onions using cabbage, onion, olive oil and water.",
			Action = "braising a bowl of cabbage and onion stew",
			ActiveCraftItemSdesc = "a bowl of cabbage and onion stew in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(30, "$0 sweat|sweats the onions in oil, then cover|covers them with wedges of cabbage.", "$0 sweat|sweats the onions in oil, then cover|covers them with wedges of cabbage.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 270.0, Material: "cabbage", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("270 grams of cabbage", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 105.0, Material: "onion", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("105 grams of onion", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "olive oil", Litres: 0.025) { Compatibility = new("25 millilitres of olive oil", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.15) { Compatibility = new("150 millilitres of water", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_cabbage_and_onion_stew", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient"), new(4, "liquid")]) { Compatibility = new("1x a bowl of cabbage and onion stew (@preindustrial_food_cabbage_and_onion_stew)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient", "ingredient $i4 = liquid"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/boiled_cabbage_wedges", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_boiled_cabbage_wedges"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "boil wedges of cabbage",
			Category = "Kitchen Staples",
			Blurb = "Boil wedges of cabbage using cabbage, salt and water.",
			Action = "cooking a serving of boiled cabbage wedges",
			ActiveCraftItemSdesc = "a serving of boiled cabbage wedges in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 cut|cuts the head through the stalk and lower|lowers the wedges into salted water.", "$0 cut|cuts the head through the stalk and lower|lowers the wedges into salted water.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 355.0, Material: "cabbage", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("355 grams of cabbage", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 4.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4 grams of salt", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.4) { Compatibility = new("400 millilitres of water", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_boiled_cabbage_wedges", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "seasoning"), new(3, "liquid")]) { Compatibility = new("1x a serving of boiled cabbage wedges (@preindustrial_food_boiled_cabbage_wedges)", ["ingredient $i1 = base", "ingredient $i2 = seasoning", "ingredient $i3 = liquid"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/boiled_chard_with_garlic", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_boiled_chard_with_garlic"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "dress boiled chard with garlic",
			Category = "Kitchen Staples",
			Blurb = "Dress boiled chard with garlic using chard, garlic, olive oil and water.",
			Action = "cooking a serving of boiled chard with garlic",
			ActiveCraftItemSdesc = "a serving of boiled chard with garlic in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 wilt|wilts the leaves in hot water, squeeze|squeezes them dry and dress|dresses them with garlic and oil.", "$0 wilt|wilts the leaves in hot water, squeeze|squeezes them dry and dress|dresses them with garlic and oil.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 430.0, Material: "chard", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("430 grams of chard", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "garlic", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of garlic", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "olive oil", Litres: 0.02) { Compatibility = new("20 millilitres of olive oil", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.34) { Compatibility = new("340 millilitres of water", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_boiled_chard_with_garlic", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "seasoning"), new(3, "ingredient"), new(4, "liquid")]) { Compatibility = new("1x a serving of boiled chard with garlic (@preindustrial_food_boiled_chard_with_garlic)", ["ingredient $i1 = base", "ingredient $i2 = seasoning", "ingredient $i3 = ingredient", "ingredient $i4 = liquid"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/brown_lentil_pottage", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_brown_lentil_pottage"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "simmer brown lentil pottage",
			Category = "Kitchen Staples",
			Blurb = "Simmer brown lentil pottage using lentil, onion, water and salt.",
			Action = "cooking a serving of brown lentil pottage",
			ActiveCraftItemSdesc = "a serving of brown lentil pottage in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 pick|picks over the lentils and crush|crushes a spoonful against the pot to thicken the liquor.", "$0 pick|picks over the lentils and crush|crushes a spoonful against the pot to thicken the liquor.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 165.0, Material: "lentil", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("165 grams of lentil", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 50.0, Material: "onion", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("50 grams of onion", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.39) { Compatibility = new("390 millilitres of water", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 3.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_brown_lentil_pottage", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "liquid"), new(4, "seasoning")]) { Compatibility = new("1x a serving of brown lentil pottage (@preindustrial_food_brown_lentil_pottage)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = liquid", "ingredient $i4 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/lentil_and_mushroom_stew", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_lentil_and_mushroom_stew"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "stew lentils with mushrooms",
			Category = "Kitchen Staples",
			Blurb = "Stew lentils with mushrooms using lentil, mushroom and green vegetable stock.",
			Action = "braising a bowl of lentil and mushroom stew",
			ActiveCraftItemSdesc = "a bowl of lentil and mushroom stew in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(30, "$0 chop|chops the mushrooms coarsely and cover|covers the pot until the lentils soften.", "$0 chop|chops the mushrooms coarsely and cover|covers the pot until the lentils soften.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 145.0, Material: "lentil", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("145 grams of lentil", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 150.0, Material: "mushroom", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("150 grams of mushroom", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "green vegetable stock", Litres: 0.28) { Compatibility = new("280 millilitres of green vegetable stock", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_lentil_and_mushroom_stew", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient")]) { Compatibility = new("1x a bowl of lentil and mushroom stew (@preindustrial_food_lentil_and_mushroom_stew)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/chickpea_and_lentil_stew", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_chickpea_and_lentil_stew"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "stew chickpeas and lentils",
			Category = "Kitchen Staples",
			Blurb = "Stew chickpeas and lentils using chickpea, lentil, onion and water.",
			Action = "cooking a bowl of chickpea and lentil stew",
			ActiveCraftItemSdesc = "a bowl of chickpea and lentil stew in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 start|starts the chickpeas first, then tip|tips in the lentils and chopped onion.", "$0 start|starts the chickpeas first, then tip|tips in the lentils and chopped onion.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 100.0, Material: "chickpea", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("100 grams of chickpea", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 95.0, Material: "lentil", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("95 grams of lentil", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 60.0, Material: "onion", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("60 grams of onion", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.33) { Compatibility = new("330 millilitres of water", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_chickpea_and_lentil_stew", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient"), new(4, "liquid")]) { Compatibility = new("1x a bowl of chickpea and lentil stew (@preindustrial_food_chickpea_and_lentil_stew)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient", "ingredient $i4 = liquid"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/boiled_chickpeas", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_boiled_chickpeas"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "boil chickpeas",
			Category = "Kitchen Staples",
			Blurb = "Boil chickpeas using chickpea, water and salt.",
			Action = "cooking a serving of boiled chickpeas",
			ActiveCraftItemSdesc = "a serving of boiled chickpeas in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 cook|cooks the peas slowly until the skins loosen and drain|drains the pot.", "$0 cook|cooks the peas slowly until the skins loosen and drain|drains the pot.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 175.0, Material: "chickpea", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("175 grams of chickpea", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.44) { Compatibility = new("440 millilitres of water", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 3.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_boiled_chickpeas", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "liquid"), new(3, "seasoning")]) { Compatibility = new("1x a serving of boiled chickpeas (@preindustrial_food_boiled_chickpeas)", ["ingredient $i1 = base", "ingredient $i2 = liquid", "ingredient $i3 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/onion_soup", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_onion_soup"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "cook a pot of onion soup",
			Category = "Kitchen Staples",
			Blurb = "Cook a pot of onion soup using onion, butter and beef cooking stock.",
			Action = "cooking a bowl of onion soup",
			ActiveCraftItemSdesc = "a bowl of onion soup in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 brown|browns thin slices of onion in butter before loosening the browned juices with stock.", "$0 brown|browns thin slices of onion in butter before loosening the browned juices with stock.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 205.0, Material: "onion", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("205 grams of onion", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 20.0, Material: "butter", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("20 grams of butter", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "beef cooking stock", Litres: 0.35) { Compatibility = new("0.35 litres of beef cooking stock", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_onion_soup", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient")]) { Compatibility = new("1x a bowl of onion soup (@preindustrial_food_onion_soup)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/onion_and_bread_soup", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_onion_and_bread_soup"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "thicken onion soup with bread",
			Category = "Kitchen Staples",
			Blurb = "Thicken onion soup with bread using onion, bread and green vegetable stock.",
			Action = "cooking a bowl of onion and bread soup",
			ActiveCraftItemSdesc = "a bowl of onion and bread soup in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 break|breaks stale bread into the onion broth and stir|stirs until the crusts soften.", "$0 break|breaks stale bread into the onion broth and stir|stirs until the crusts soften.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 110.0, Material: "onion", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("110 grams of onion", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 90.0, Material: "bread", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("90 grams of bread", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "green vegetable stock", Litres: 0.35) { Compatibility = new("0.35 litres of green vegetable stock", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_onion_and_bread_soup", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient")]) { Compatibility = new("1x a bowl of onion and bread soup (@preindustrial_food_onion_and_bread_soup)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/rice_porridge", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_rice_porridge"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "cook soft rice porridge",
			Category = "Kitchen Staples",
			Blurb = "Cook soft rice porridge using rice, milk and salt.",
			Action = "cooking a bowl of soft rice porridge",
			ActiveCraftItemSdesc = "a bowl of soft rice porridge in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 stir|stirs rice through the warming milk and scrape|scrapes the sides down as the grains swell.", "$0 stir|stirs rice through the warming milk and scrape|scrapes the sides down as the grains swell.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 135.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("135 grams of rice", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "milk", Litres: 0.41) { Compatibility = new("0.41 litres of milk", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 2.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_rice_porridge", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "liquid"), new(3, "seasoning")]) { Compatibility = new("1x a bowl of soft rice porridge (@preindustrial_food_rice_porridge)", ["ingredient $i1 = base", "ingredient $i2 = liquid", "ingredient $i3 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/saffron_rice", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_saffron_rice"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "cook rice with saffron",
			Category = "Kitchen Staples",
			Blurb = "Cook rice with saffron using rice, saffron, fowl cooking stock and butter.",
			Action = "cooking a dish of saffron rice",
			ActiveCraftItemSdesc = "a dish of saffron rice in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking20,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 steep|steeps the threads in warm stock, then add|adds rice and finish|finishes it with butter.", "$0 steep|steeps the threads in warm stock, then add|adds rice and finish|finishes it with butter.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 155.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("155 grams of rice", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 1.0, Material: "saffron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1 gram of saffron", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "fowl cooking stock", Litres: 0.35) { Compatibility = new("0.35 litres of fowl cooking stock", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 28.0, Material: "butter", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("28 grams of butter", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_saffron_rice", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "seasoning"), new(3, "ingredient"), new(4, "ingredient")]) { Compatibility = new("1x a dish of saffron rice (@preindustrial_food_saffron_rice)", ["ingredient $i1 = base", "ingredient $i2 = seasoning", "ingredient $i3 = ingredient", "ingredient $i4 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/roasted_chestnut_bowl", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_roasted_chestnut_bowl"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "roast chestnuts",
			Category = "Kitchen Staples",
			Blurb = "Roast chestnuts using chestnut and salt.",
			Action = "roasting a bowl of roasted chestnuts",
			ActiveCraftItemSdesc = "a bowl of roasted chestnuts in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1 and $i2 beside $t1 and $t2.", "$0 measure|measures out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 slit|slits the shiny shells and shake|shakes the pan over the coals until the edges curl back.", "$0 slit|slits the shiny shells and shake|shakes the pan over the coals until the edges curl back.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 410.0, Material: "chestnut", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("410 grams of chestnut", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 3.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Roasting Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Roasting Pan tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_roasted_chestnut_bowl", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "seasoning")]) { Compatibility = new("1x a bowl of roasted chestnuts (@preindustrial_food_roasted_chestnut_bowl)", ["ingredient $i1 = base", "ingredient $i2 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/roasted_carrots_with_herbs", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_roasted_carrots_with_herbs"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "roast herbed carrots",
			Category = "Kitchen Staples",
			Blurb = "Roast herbed carrots using carrot, herb and olive oil.",
			Action = "roasting a serving of roasted carrots with herbs",
			ActiveCraftItemSdesc = "a serving of roasted carrots with herbs in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 split|splits the thick roots lengthwise and toss|tosses them with chopped herbs and oil.", "$0 split|splits the thick roots lengthwise and toss|tosses them with chopped herbs and oil.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 405.0, Material: "carrot", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("405 grams of carrot", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "herb", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of herb", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "olive oil", Litres: 0.024) { Compatibility = new("24 millilitres of olive oil", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Roasting Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Roasting Pan tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_roasted_carrots_with_herbs", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "seasoning"), new(3, "ingredient")]) { Compatibility = new("1x a serving of roasted carrots with herbs (@preindustrial_food_roasted_carrots_with_herbs)", ["ingredient $i1 = base", "ingredient $i2 = seasoning", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/soft_boiled_egg", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_soft_boiled_egg"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "soft-boil an egg",
			Category = "Kitchen Staples",
			Blurb = "Soft-boil an egg using egg and water.",
			Action = "cooking a soft-boiled egg",
			ActiveCraftItemSdesc = "a soft-boiled egg in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1 and $i2 beside $t1 and $t2.", "$0 measure|measures out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 turn|turns the egg gently in the hot water and lift|lifts it out while the yolk is still soft.", "$0 turn|turns the egg gently in the hot water and lift|lifts it out while the yolk is still soft.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 70.0, Material: "egg", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("70 grams of egg", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.2) { Compatibility = new("200 millilitres of water", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_soft_boiled_egg", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "liquid")]) { Compatibility = new("1x a soft-boiled egg (@preindustrial_food_soft_boiled_egg)", ["ingredient $i1 = base", "ingredient $i2 = liquid"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/hard_boiled_egg", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_hard_boiled_egg"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "hard-boil an egg",
			Category = "Kitchen Staples",
			Blurb = "Hard-boil an egg using egg and water.",
			Action = "cooking a hard-boiled egg",
			ActiveCraftItemSdesc = "a hard-boiled egg in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1 and $i2 beside $t1 and $t2.", "$0 measure|measures out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 lower|lowers the egg into the pot and leave|leaves it until the yolk has set.", "$0 lower|lowers the egg into the pot and leave|leaves it until the yolk has set.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 70.0, Material: "egg", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("70 grams of egg", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.2) { Compatibility = new("200 millilitres of water", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_hard_boiled_egg", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "liquid")]) { Compatibility = new("1x a hard-boiled egg (@preindustrial_food_hard_boiled_egg)", ["ingredient $i1 = base", "ingredient $i2 = liquid"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/herb_omelette", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_herb_omelette"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "fold a fresh herb omelette",
			Category = "Kitchen Staples",
			Blurb = "Fold a fresh herb omelette using egg, parsley, sage and butter.",
			Action = "frying a fresh-herb omelette",
			ActiveCraftItemSdesc = "a fresh-herb omelette in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(30, "$0 beat|beats the chopped herbs into the eggs and fold|folds the thin edges towards the centre of the pan.", "$0 beat|beats the chopped herbs into the eggs and fold|folds the thin edges towards the centre of the pan.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 235.0, Material: "egg", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("235 grams of egg", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "parsley", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of parsley", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 4.0, Material: "sage", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4 grams of sage", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 18.0, Material: "butter", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("18 grams of butter", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Frypan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Frypan tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_herb_omelette", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "seasoning"), new(4, "ingredient")]) { Compatibility = new("1x a fresh-herb omelette (@preindustrial_food_herb_omelette)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = seasoning", "ingredient $i4 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/cheese_omelette", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_cheese_omelette"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "fold a cheese omelette",
			Category = "Kitchen Staples",
			Blurb = "Fold a cheese omelette using egg, cheese and butter.",
			Action = "frying a cheese-filled omelette",
			ActiveCraftItemSdesc = "a cheese-filled omelette in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(30, "$0 scatter|scatters cheese over the tender curds and fold|folds one edge across the other.", "$0 scatter|scatters cheese over the tender curds and fold|folds one edge across the other.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 195.0, Material: "egg", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("195 grams of egg", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 65.0, Material: "cheese", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("65 grams of cheese", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 16.0, Material: "butter", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("16 grams of butter", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Frypan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Frypan tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_cheese_omelette", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient")]) { Compatibility = new("1x a cheese-filled omelette (@preindustrial_food_cheese_omelette)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/broth_poached_eggs", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_broth_poached_eggs"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "poach eggs in broth",
			Category = "Kitchen Staples",
			Blurb = "Poach eggs in broth using egg and fowl cooking stock.",
			Action = "cooking a bowl of broth-poached eggs",
			ActiveCraftItemSdesc = "a bowl of broth-poached eggs in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1 and $i2 beside $t1 and $t2.", "$0 measure|measures out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 slip|slips the eggs into trembling broth and spoon|spoons hot liquid over the whites until they set.", "$0 slip|slips the eggs into trembling broth and spoon|spoons hot liquid over the whites until they set.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 145.0, Material: "egg", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("145 grams of egg", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "fowl cooking stock", Litres: 0.28) { Compatibility = new("280 millilitres of fowl cooking stock", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_broth_poached_eggs", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient")]) { Compatibility = new("1x a bowl of broth-poached eggs (@preindustrial_food_broth_poached_eggs)", ["ingredient $i1 = base", "ingredient $i2 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/fresh_churned_butter", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_fresh_churned_butter"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "churn fresh butter",
			Category = "Dairy Work",
			Blurb = "Churn fresh butter using milk cream and salt.",
			Action = "churning a pat of fresh butter",
			ActiveCraftItemSdesc = "a pat of fresh butter in preparation",
			Gate = CatalogueRecipeGates.DairyWorkCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1 and $i2 beside $t1.", "$0 measure|measures out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
				new(30, "$0 beat|beats the cream past the frothy stage, drain|drains the liquid and press|presses the curds into a pat.", "$0 beat|beats the cream past the frothy stage, drain|drains the liquid and press|presses the curds into a pat.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 set|sets the failed batch aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 520.0, Material: "milk cream", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("520 grams of milk cream", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 3.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_fresh_churned_butter", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "seasoning")]) { Compatibility = new("1x a pat of fresh butter (@preindustrial_food_fresh_churned_butter)", ["ingredient $i1 = base", "ingredient $i2 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/cheese_curd_portion", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_cheese_curd_portion"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "drain a batch of fresh curds",
			Category = "Dairy Work",
			Blurb = "Drain a batch of fresh curds using milk, white wine vinegar and salt.",
			Action = "draining a wrapped cheese-curd portion",
			ActiveCraftItemSdesc = "a wrapped cheese-curd portion in preparation",
			Gate = CatalogueRecipeGates.DairyWorkCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 warm|warms the milk, stir|stirs in the vinegar and hang|hangs the curds in a cloth to drain.", "$0 warm|warms the milk, stir|stirs in the vinegar and hang|hangs the curds in a cloth to drain.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 set|sets the failed batch aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueLiquidRecipeInput(Liquid: "milk", Litres: 2.95) { Compatibility = new("2950 millilitres of milk", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "white wine vinegar", Litres: 0.075) { Compatibility = new("75 millilitres of white wine vinegar", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 6.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("6 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueItemRecipeProduct(ItemStableReference: "preindustrial_food_cheese_curd_portion", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a wrapped cheese-curd portion (@preindustrial_food_cheese_curd_portion)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/pressed_fresh_cheese", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_cheese_curd_portion", "item:preindustrial_food_pressed_fresh_cheese"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "press a fresh cheese",
			Category = "Dairy Work",
			Blurb = "Press a fresh cheese using a wrapped cheese-curd portion and salt.",
			Action = "moulding a pressed fresh cheese",
			ActiveCraftItemSdesc = "a pressed fresh cheese in preparation",
			Gate = CatalogueRecipeGates.DairyWorkCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1 and $i2 beside $t1.", "$0 measure|measures out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
				new(30, "$0 salt|salts the drained curds lightly and weight|weights the cloth until the wheel is firm.", "$0 salt|salts the drained curds lightly and weight|weights the cloth until the wheel is firm.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 set|sets the failed batch aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueItemRecipeInput(ItemStableReference: "preindustrial_food_cheese_curd_portion", Quantity: 1) { Compatibility = new("1x a wrapped cheese-curd portion (@preindustrial_food_cheese_curd_portion)", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_pressed_fresh_cheese", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "seasoning")]) { Compatibility = new("1x a pressed fresh cheese (@preindustrial_food_pressed_fresh_cheese)", ["ingredient $i1 = base", "ingredient $i2 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/brined_white_cheese", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_brined_white_cheese", "item:preindustrial_food_cheese_curd_portion"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "brine a white cheese",
			Category = "Dairy Work",
			Blurb = "Brine a white cheese using a wrapped cheese-curd portion, salt and water.",
			Action = "pickling a wedge of brined white cheese",
			ActiveCraftItemSdesc = "a wedge of brined white cheese in preparation",
			Gate = CatalogueRecipeGates.DairyWorkCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", ExertionLevel.Stasis, 0),
				new(55, "$0 press|presses the curds into a small mould and lower|lowers the cheese into clear brine.", "$0 press|presses the curds into a small mould and lower|lowers the cheese into clear brine.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 set|sets the failed batch aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueItemRecipeInput(ItemStableReference: "preindustrial_food_cheese_curd_portion", Quantity: 1) { Compatibility = new("1x a wrapped cheese-curd portion (@preindustrial_food_cheese_curd_portion)", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 35.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("35 grams of salt", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.41) { Compatibility = new("0.41 litres of water", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_brined_white_cheese", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "seasoning"), new(3, "liquid")]) { Compatibility = new("1x a wedge of brined white cheese (@preindustrial_food_brined_white_cheese)", ["ingredient $i1 = base", "ingredient $i2 = seasoning", "ingredient $i3 = liquid"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/baked_fresh_cheese", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_baked_fresh_cheese", "item:preindustrial_food_pressed_fresh_cheese"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "bake fresh cheese with honey",
			Category = "Kitchen Staples",
			Blurb = "Bake fresh cheese with honey using a pressed fresh cheese and honey.",
			Action = "baking a dish of baked fresh cheese",
			ActiveCraftItemSdesc = "a dish of baked fresh cheese in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1 and $i2 beside $t1 and $t2.", "$0 measure|measures out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 spoon|spoons honey over the cheese and watch|watches the surface colour in the heat.", "$0 spoon|spoons honey over the cheese and watch|watches the surface colour in the heat.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueItemRecipeInput(ItemStableReference: "preindustrial_food_pressed_fresh_cheese", Quantity: 1) { Compatibility = new("1x a pressed fresh cheese (@preindustrial_food_pressed_fresh_cheese)", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 25.0, Material: "honey", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("25 grams of honey", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_baked_fresh_cheese", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient")]) { Compatibility = new("1x a dish of baked fresh cheese (@preindustrial_food_baked_fresh_cheese)", ["ingredient $i1 = base", "ingredient $i2 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/fruit_and_fresh_cheese", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_cheese_curd_portion", "item:preindustrial_food_fruit_and_fresh_cheese"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "pair fresh curds with pears",
			Category = "Kitchen Staples",
			Blurb = "Pair fresh curds with pears using a wrapped cheese-curd portion and pear.",
			Action = "mixing a bowl of fruit and fresh cheese",
			ActiveCraftItemSdesc = "a bowl of fruit and fresh cheese in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1 and $i2 beside $t1.", "$0 measure|measures out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
				new(30, "$0 slice|slices the fruit thinly and arrange|arranges it across the fresh curds.", "$0 slice|slices the fruit thinly and arrange|arranges it across the fresh curds.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 set|sets the failed batch aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueItemRecipeInput(ItemStableReference: "preindustrial_food_cheese_curd_portion", Quantity: 1) { Compatibility = new("1x a wrapped cheese-curd portion (@preindustrial_food_cheese_curd_portion)", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 115.0, Material: "pear", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("115 grams of pear", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_fruit_and_fresh_cheese", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient")]) { Compatibility = new("1x a bowl of fruit and fresh cheese (@preindustrial_food_fruit_and_fresh_cheese)", ["ingredient $i1 = base", "ingredient $i2 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/fried_fish_fillet", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_fried_fish_fillet"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "fry a fish fillet",
			Category = "Kitchen Staples",
			Blurb = "Fry a fish fillet using fish, wheat, olive oil and salt.",
			Action = "frying a crisp fried fish fillet",
			ActiveCraftItemSdesc = "a crisp fried fish fillet in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(30, "$0 dust|dusts the fillet lightly and fry|fries it skin side down until crisp.", "$0 dust|dusts the fillet lightly and fry|fries it skin side down until crisp.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 360.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("360 grams of fish", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 30.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("30 grams of wheat", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "olive oil", Litres: 0.042) { Compatibility = new("42 millilitres of olive oil", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 3.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Frypan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Frypan tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_fried_fish_fillet", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient"), new(4, "seasoning")]) { Compatibility = new("1x a crisp fried fish fillet (@preindustrial_food_fried_fish_fillet)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient", "ingredient $i4 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/grilled_fish_fillet", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_grilled_fish_fillet"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "grill a fillet with parsley",
			Category = "Kitchen Staples",
			Blurb = "Grill a fillet with parsley using fish, olive oil and parsley.",
			Action = "roasting a grilled fish fillet",
			ActiveCraftItemSdesc = "a grilled fish fillet in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 brush|brushes the fish with oil and turn|turns it carefully over the heat.", "$0 brush|brushes the fish with oil and turn|turns it carefully over the heat.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 380.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("380 grams of fish", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "olive oil", Litres: 0.018) { Compatibility = new("0.018 litres of olive oil", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 7.0, Material: "parsley", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("7 grams of parsley", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Roasting Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Roasting Pan tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_grilled_fish_fillet", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient")]) { Compatibility = new("1x a grilled fish fillet (@preindustrial_food_grilled_fish_fillet)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/pan_fried_whole_fish", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_pan_fried_whole_fish"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "pan-fry a whole fish",
			Category = "Kitchen Staples",
			Blurb = "Pan-fry a whole fish using fish, olive oil and garlic.",
			Action = "frying a pan-fried whole fish",
			ActiveCraftItemSdesc = "a pan-fried whole fish in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(30, "$0 score|scores the sides and baste|bastes the fish with garlic-scented oil.", "$0 score|scores the sides and baste|bastes the fish with garlic-scented oil.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 550.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("550 grams of fish", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "olive oil", Litres: 0.04) { Compatibility = new("40 millilitres of olive oil", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 6.0, Material: "garlic", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("6 grams of garlic", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Frypan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Frypan tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_pan_fried_whole_fish", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "seasoning")]) { Compatibility = new("1x a pan-fried whole fish (@preindustrial_food_pan_fried_whole_fish)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/boiled_eel_coils", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_boiled_eel_coils"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "poach eel in wine",
			Category = "Kitchen Staples",
			Blurb = "Poach eel in wine using fish, white wine, water and bay leaf.",
			Action = "cooking a bowl of boiled eel coils",
			ActiveCraftItemSdesc = "a bowl of boiled eel coils in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 curl|curls lengths of eel into the pot and slip|slips bay leaves between the coils.", "$0 curl|curls lengths of eel into the pot and slip|slips bay leaves between the coils.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 480.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("480 grams of fish", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "white wine", Litres: 0.13) { Compatibility = new("130 millilitres of white wine", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.32) { Compatibility = new("320 millilitres of water", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 2.0, Material: "bay leaf", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2 grams of bay leaf", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_boiled_eel_coils", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "liquid"), new(3, "liquid"), new(4, "ingredient")]) { Compatibility = new("1x a bowl of boiled eel coils (@preindustrial_food_boiled_eel_coils)", ["ingredient $i1 = base", "ingredient $i2 = liquid", "ingredient $i3 = liquid", "ingredient $i4 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/salted_fish_side", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_salted_fish_side"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "salt a side of fish",
			Category = "Harvest Preserves",
			Blurb = "Salt a side of fish using fish and salt.",
			Action = "drying a salted side of fish",
			ActiveCraftItemSdesc = "a salted side of fish in preparation",
			Gate = CatalogueRecipeGates.HarvestPreservesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1 and $i2 beside $t1.", "$0 measure|measures out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
				new(55, "$0 pack|packs the flesh in salt and set|sets it to drain under a light weight.", "$0 pack|packs the flesh in salt and set|sets it to drain under a light weight.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 set|sets the failed batch aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 570.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("570 grams of fish", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 95.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("95 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Drying Rack", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Drying Rack tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_salted_fish_side", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "seasoning")]) { Compatibility = new("1x a salted side of fish (@preindustrial_food_salted_fish_side)", ["ingredient $i1 = base", "ingredient $i2 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/boiled_liver", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_boiled_liver"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "boil liver with onion",
			Category = "Kitchen Staples",
			Blurb = "Simmer fresh liver with a sliced onion, then skim the broth and cut the liver into thin slices.",
			Action = "cooking a plate of boiled liver",
			ActiveCraftItemSdesc = "a plate of boiled liver in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 skim|skims the rising froth and slice|slices the liver once it is firm.", "$0 skim|skims the rising froth and slice|slices the liver once it is firm.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 390.0, Material: "meat", PileTag: "Materials / Animal Product / Butchery Output / Offal", CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("390 grams of meat", ["piletag Materials / Animal Product / Butchery Output / Offal"]), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.44) { Compatibility = new("440 millilitres of water", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 35.0, Material: "onion", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("35 grams of onion", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_boiled_liver", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "liquid"), new(3, "ingredient")]) { Compatibility = new("1x a plate of boiled liver (@preindustrial_food_boiled_liver)", ["ingredient $i1 = base", "ingredient $i2 = liquid", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/roast_pork_joint", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_roast_pork_joint"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "roast a joint of pork",
			Category = "Kitchen Staples",
			Blurb = "Roast a joint of pork using pork, rosemary, garlic and salt.",
			Action = "roasting a carved joint of roast pork",
			ActiveCraftItemSdesc = "a carved joint of roast pork in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 tuck|tucks slivers of garlic under the rind and turn|turns the joint above the coals.", "$0 tuck|tucks slivers of garlic under the rind and turn|turns the joint above the coals.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 1130.0, Material: "pork", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1130 grams of pork", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 10.0, Material: "rosemary", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("10 grams of rosemary", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 12.0, Material: "garlic", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("12 grams of garlic", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 12.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("12 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Roasting Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Roasting Pan tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_roast_pork_joint", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "seasoning"), new(4, "seasoning")]) { Compatibility = new("1x a carved joint of roast pork (@preindustrial_food_roast_pork_joint)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = seasoning", "ingredient $i4 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/roast_goat_joint", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_roast_goat_joint"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "roast a joint of goat",
			Category = "Kitchen Staples",
			Blurb = "Roast a joint of goat using goat, sage and salt.",
			Action = "roasting a carved joint of roast goat",
			ActiveCraftItemSdesc = "a carved joint of roast goat in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(55, "$0 rub|rubs the joint with sage and salt and baste|bastes it in its own dripping.", "$0 rub|rubs the joint with sage and salt and baste|bastes it in its own dripping.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 1040.0, Material: "goat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1040 grams of goat", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "sage", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of sage", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 10.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("10 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Roasting Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Roasting Pan tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_roast_goat_joint", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "seasoning"), new(3, "seasoning")]) { Compatibility = new("1x a carved joint of roast goat (@preindustrial_food_roast_goat_joint)", ["ingredient $i1 = base", "ingredient $i2 = seasoning", "ingredient $i3 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/salted_pork_pot", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_salted_pork_pot"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "put down salt pork",
			Category = "Harvest Preserves",
			Blurb = "Put down salt pork using pork, salt and water.",
			Action = "pickling a pot of salted pork",
			ActiveCraftItemSdesc = "a pot of salted pork in preparation",
			Gate = CatalogueRecipeGates.HarvestPreservesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", ExertionLevel.Stasis, 0),
				new(55, "$0 rub|rubs the pieces with coarse salt and pack|packs them tightly under brine.", "$0 rub|rubs the pieces with coarse salt and pack|packs them tightly under brine.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 set|sets the failed batch aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 510.0, Material: "pork", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("510 grams of pork", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 75.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("75 grams of salt", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.145) { Compatibility = new("145 millilitres of water", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_salted_pork_pot", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "seasoning"), new(3, "liquid")]) { Compatibility = new("1x a pot of salted pork (@preindustrial_food_salted_pork_pot)", ["ingredient $i1 = base", "ingredient $i2 = seasoning", "ingredient $i3 = liquid"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/saffron_chicken", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_saffron_chicken"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "braise chicken with saffron",
			Category = "Kitchen Staples",
			Blurb = "Braise chicken with saffron using chicken, saffron, onion and white wine.",
			Action = "braising a dish of saffron chicken",
			ActiveCraftItemSdesc = "a dish of saffron chicken in preparation",
			Gate = CatalogueRecipeGates.KitchenStaplesCooking20,
			Difficulty = Difficulty.Normal,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
				new(30, "$0 soften|softens the onions, then settle|settles the chicken into the pan with saffron and wine.", "$0 soften|softens the onions, then settle|settles the chicken into the pan with saffron and wine.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 find|finds the food spoiled by uneven heat.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 540.0, Material: "chicken", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("540 grams of chicken", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 1.0, Material: "saffron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1 gram of saffron", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 60.0, Material: "onion", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("60 grams of onion", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "white wine", Litres: 0.155) { Compatibility = new("155 millilitres of white wine", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_saffron_chicken", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "seasoning"), new(3, "ingredient"), new(4, "liquid")]) { Compatibility = new("1x a dish of saffron chicken (@preindustrial_food_saffron_chicken)", ["ingredient $i1 = base", "ingredient $i2 = seasoning", "ingredient $i3 = ingredient", "ingredient $i4 = liquid"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/dried_apple_rings", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_dried_apple_rings"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "dry apple rings",
			Category = "Harvest Preserves",
			Blurb = "Dry apple rings using apple.",
			Action = "drying a string of dried apple rings",
			ActiveCraftItemSdesc = "a string of dried apple rings in preparation",
			Gate = CatalogueRecipeGates.HarvestPreservesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1 beside $t1.", "$0 measure|measures out $i1 beside $t1.", ExertionLevel.Stasis, 0),
				new(55, "$0 core|cores the apples, cut|cuts thin circles and space|spaces them apart to dry.", "$0 core|cores the apples, cut|cuts thin circles and space|spaces them apart to dry.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 set|sets the failed batch aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 920.0, Material: "apple", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("920 grams of apple", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Drying Rack", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Drying Rack tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_dried_apple_rings", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base")]) { Compatibility = new("1x a string of dried apple rings (@preindustrial_food_dried_apple_rings)", ["ingredient $i1 = base"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/dried_pear_slices", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_dried_pear_slices"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "dry pear slices",
			Category = "Harvest Preserves",
			Blurb = "Dry pear slices using pear.",
			Action = "drying a bundle of dried pear slices",
			ActiveCraftItemSdesc = "a bundle of dried pear slices in preparation",
			Gate = CatalogueRecipeGates.HarvestPreservesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1 beside $t1.", "$0 measure|measures out $i1 beside $t1.", ExertionLevel.Stasis, 0),
				new(55, "$0 lay|lays thin slices on a rack and turn|turns each as the edges curl.", "$0 lay|lays thin slices on a rack and turn|turns each as the edges curl.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 set|sets the failed batch aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 880.0, Material: "pear", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("880 grams of pear", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Drying Rack", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Drying Rack tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_dried_pear_slices", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base")]) { Compatibility = new("1x a bundle of dried pear slices (@preindustrial_food_dried_pear_slices)", ["ingredient $i1 = base"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/dried_figs", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_dried_figs"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "string figs to dry",
			Category = "Harvest Preserves",
			Blurb = "String figs to dry using fig.",
			Action = "drying a string of dried figs",
			ActiveCraftItemSdesc = "a string of dried figs in preparation",
			Gate = CatalogueRecipeGates.HarvestPreservesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1 beside $t1.", "$0 measure|measures out $i1 beside $t1.", ExertionLevel.Stasis, 0),
				new(55, "$0 thread|threads the figs by their stalks and hang|hangs them with room between each pair.", "$0 thread|threads the figs by their stalks and hang|hangs them with room between each pair.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 set|sets the failed batch aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 735.0, Material: "fig", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("735 grams of fig", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Drying Rack", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Drying Rack tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_dried_figs", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base")]) { Compatibility = new("1x a string of dried figs (@preindustrial_food_dried_figs)", ["ingredient $i1 = base"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/pickled_cabbage", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_pickled_cabbage"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "pickle cabbage",
			Category = "Harvest Preserves",
			Blurb = "Pickle cabbage using cabbage, salt and white wine vinegar.",
			Action = "pickling a serving of pickled cabbage",
			ActiveCraftItemSdesc = "a serving of pickled cabbage in preparation",
			Gate = CatalogueRecipeGates.HarvestPreservesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", ExertionLevel.Stasis, 0),
				new(55, "$0 shred|shreds the cabbage, salt|salts it and pack|packs it tightly under the sour liquid.", "$0 shred|shreds the cabbage, salt|salts it and pack|packs it tightly under the sour liquid.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 set|sets the failed batch aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 450.0, Material: "cabbage", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("450 grams of cabbage", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 12.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("12 grams of salt", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "white wine vinegar", Litres: 0.11) { Compatibility = new("110 millilitres of white wine vinegar", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_pickled_cabbage", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "seasoning"), new(3, "liquid")]) { Compatibility = new("1x a serving of pickled cabbage (@preindustrial_food_pickled_cabbage)", ["ingredient $i1 = base", "ingredient $i2 = seasoning", "ingredient $i3 = liquid"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
		new()
		{
			Metadata = new("staples/pickled_onions", "crafts", ["medieval", "renaissance", "earlymodern"], ["item:preindustrial_food_pickled_onions"],
				ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady,
				"ItemSeeder/Seeders/ItemSeeder/Catalogue/Assemblies/Recipes16/Content/PantryCrafts.cs", []),
			RequiredAnyEra = ["medieval", "renaissance", "earlymodern"],
			UseExplicitStableReference = true,
			Name = "pickle onions",
			Category = "Harvest Preserves",
			Blurb = "Pickle onions using onion, white wine vinegar and salt.",
			Action = "pickling a serving of pickled onions",
			ActiveCraftItemSdesc = "a serving of pickled onions in preparation",
			Gate = CatalogueRecipeGates.HarvestPreservesCooking10,
			Difficulty = Difficulty.Easy,
			Threshold = Outcome.MinorFail,
			FreeChecks = 5,
			FailPhase = 3,
			Phases = [
				new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", ExertionLevel.Stasis, 0),
				new(55, "$0 peel|peels the small bulbs and cover|covers them with salted vinegar.", "$0 peel|peels the small bulbs and cover|covers them with salted vinegar.", ExertionLevel.Stasis, 0),
				new(15, "$0 set|sets $p1 aside.", "$0 set|sets the failed batch aside.", ExertionLevel.Stasis, 0),
			],
			Inputs = [
				new CatalogueCommodityRecipeInput(Grams: 325.0, Material: "onion", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("325 grams of onion", []), QualityWeight = 1 },
				new CatalogueLiquidRecipeInput(Liquid: "white wine vinegar", Litres: 0.24) { Compatibility = new("240 millilitres of white wine vinegar", []), QualityWeight = 1 },
				new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of salt", []), QualityWeight = 1 },
			],
			Tools = [
				new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			],
			Products = [
				new CatalogueCookedRecipeProduct(ItemStableReference: "preindustrial_food_pickled_onions", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "liquid"), new(3, "seasoning")]) { Compatibility = new("1x a serving of pickled onions (@preindustrial_food_pickled_onions)", ["ingredient $i1 = base", "ingredient $i2 = liquid", "ingredient $i3 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
			],
			FailProducts = []
		},
	];
}
