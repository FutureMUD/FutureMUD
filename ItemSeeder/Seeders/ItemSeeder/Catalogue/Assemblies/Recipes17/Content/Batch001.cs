#nullable enable

using MudSharp.Body;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.RPG.Checks;

namespace DatabaseSeeder.Seeders;

public static partial class Recipes17Stock
{
	public static CatalogueRecipeDefinition FoodAndDrinkPrepareRolledSheetOfSugarPlate() => new()
	{
		Metadata = new("Food and drink/prepare rolled sheet of sugar plate", "crafts", ["renaissance"], ["item:renaissance_food_pulled_sugar_working_lump", "item:renaissance_food_rolled_sugar_plate_sheet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare rolled sheet of sugar plate",
		Category = "Food and drink",
		Blurb = "Prepare a rolled sheet of sugar plate with a warm pulled-sugar working lump and egg.",
		Action = "rolling a rolled sheet of sugar plate",
		ActiveCraftItemSdesc = "a half-finished rolled sheet of sugar plate",
		Gate = CatalogueRecipeGates.ItalianSweetmeatsCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1 and $i2 beside $t1.", "$0 measure|measures out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
			new(30, "$0 stretch|stretches the mixture out on a board and roll|rolls it to an even thickness.", "$0 stretch|stretches the mixture out on a board and roll|rolls it to an even thickness.", ExertionLevel.Stasis, 0),
			new(15, "$0 set|sets $p1 aside for the next stage.", "$0 peel|peels the torn fragments off the board.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueItemRecipeInput(ItemStableReference: "renaissance_food_pulled_sugar_working_lump", Quantity: 1) { Compatibility = new("1x a warm pulled-sugar working lump (@renaissance_food_pulled_sugar_working_lump)", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 135.0, Material: "egg", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("135 grams of egg", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Rolling Pin", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Rolling Pin tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_food_rolled_sugar_plate_sheet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a rolled sheet of sugar plate (@renaissance_food_rolled_sugar_plate_sheet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareAlmondChickenCourtPaste() => new()
	{
		Metadata = new("Food and drink/prepare almond-chicken court paste", "crafts", ["renaissance"], ["item:renaissance_food_safavid_almond_chicken_paste"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare almond-chicken court paste",
		Category = "Food and drink",
		Blurb = "Prepare an almond-chicken court paste with chicken, almond and spice.",
		Action = "grinding an almond-chicken court paste",
		ActiveCraftItemSdesc = "a batch of almond-chicken court paste in preparation",
		Gate = CatalogueRecipeGates.PersianCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Normal,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", ExertionLevel.Stasis, 0),
			new(30, "$0 grind|grinds the ingredients together in small batches, scraping down the sides.", "$0 grind|grinds the ingredients together in small batches, scraping down the sides.", ExertionLevel.Stasis, 0),
			new(15, "$0 scrape|scrapes $p1 into a clean bowl.", "$0 empty|empties a gritty, uneven mixture into the scraps.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 305.0, Material: "chicken", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("305 grams of chicken", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 200.0, Material: "almond", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("200 grams of almond", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 4.0, Material: "spice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4 grams of spice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mortar and Pestle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mortar and Pestle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_safavid_almond_chicken_paste", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "seasoning")]) { Compatibility = new("1x an almond-chicken court paste (@renaissance_food_safavid_almond_chicken_paste)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareSafavidCrispBottomRice() => new()
	{
		Metadata = new("Food and drink/prepare Safavid crisp-bottom rice", "crafts", ["renaissance"], ["item:renaissance_food_safavid_crisp_bottom_rice"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Safavid crisp-bottom rice",
		Category = "Food and drink",
		Blurb = "Prepare a Safavid crisp-bottom rice with rice, butter and salt.",
		Action = "steaming a Safavid crisp-bottom rice",
		ActiveCraftItemSdesc = "a batch of Safavid crisp-bottom rice in preparation",
		Gate = CatalogueRecipeGates.PersianCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 arrange|arranges the portions above a steaming pot and cover|covers them.", "$0 arrange|arranges the portions above a steaming pot and cover|covers them.", ExertionLevel.Stasis, 0),
			new(15, "$0 lift|lifts the cover through a cloud of steam and take|takes out $p1.", "$0 lift|lifts the cover on a soggy, collapsed mass.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 590.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("590 grams of rice", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 85.0, Material: "butter", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("85 grams of butter", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 3.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3 grams of salt", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_safavid_crisp_bottom_rice", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "seasoning")]) { Compatibility = new("1x a Safavid crisp-bottom rice (@renaissance_food_safavid_crisp_bottom_rice)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareSafavidSourFruitLeatherRolls() => new()
	{
		Metadata = new("Food and drink/prepare Safavid sour-fruit leather rolls", "crafts", ["renaissance"], ["item:renaissance_food_safavid_fruit_leather_rollups"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Safavid sour-fruit leather rolls",
		Category = "Food and drink",
		Blurb = "Prepare Safavid sour-fruit leather rolls with fruit and honey.",
		Action = "drying Safavid sour-fruit leather rolls",
		ActiveCraftItemSdesc = "a batch of Safavid sour-fruit leather rolls in preparation",
		Gate = CatalogueRecipeGates.PersianCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1 and $i2 beside $t1.", "$0 measure|measures out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
			new(55, "$0 spread|spreads the pieces out to dry, turning them from time to time.", "$0 spread|spreads the pieces out to dry, turning them from time to time.", ExertionLevel.Stasis, 0),
			new(15, "$0 gather|gathers up $p1.", "$0 discard|discards the pieces that have begun to turn.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 160.0, Material: "fruit", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("160 grams of fruit", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 45.0, Material: "honey", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("45 grams of honey", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Drying Rack", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Drying Rack tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_safavid_fruit_leather_rollups", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient")]) { Compatibility = new("1x Safavid sour-fruit leather rolls (@renaissance_food_safavid_fruit_leather_rollups)", ["ingredient $i1 = base", "ingredient $i2 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareSafavidHerbRiceWithFish() => new()
	{
		Metadata = new("Food and drink/prepare Safavid herb rice with fish", "crafts", ["renaissance"], ["item:renaissance_food_safavid_herb_rice_fish"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Safavid herb rice with fish",
		Category = "Food and drink",
		Blurb = "Prepare Safavid herb rice with fish with rice, fish and herb.",
		Action = "steaming Safavid herb rice with fish",
		ActiveCraftItemSdesc = "a batch of Safavid herb rice with fish in preparation",
		Gate = CatalogueRecipeGates.PersianCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 arrange|arranges the portions above a steaming pot and cover|covers them.", "$0 arrange|arranges the portions above a steaming pot and cover|covers them.", ExertionLevel.Stasis, 0),
			new(15, "$0 lift|lifts the cover through a cloud of steam and take|takes out $p1.", "$0 lift|lifts the cover on a soggy, collapsed mass.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 510.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("510 grams of rice", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 330.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("330 grams of fish", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "herb", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of herb", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_safavid_herb_rice_fish", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "seasoning")]) { Compatibility = new("1x Safavid herb rice with fish (@renaissance_food_safavid_herb_rice_fish)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareSafavidJeweledRicePlatter() => new()
	{
		Metadata = new("Food and drink/prepare Safavid jeweled rice platter", "crafts", ["renaissance"], ["item:renaissance_food_safavid_jeweled_rice_platter"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Safavid jeweled rice platter",
		Category = "Food and drink",
		Blurb = "Prepare a Safavid jeweled rice platter with rice, pistachio, fruit and saffron.",
		Action = "steaming a Safavid jeweled rice platter",
		ActiveCraftItemSdesc = "a batch of Safavid jeweled rice platter in preparation",
		Gate = CatalogueRecipeGates.PersianCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 arrange|arranges the portions above a steaming pot and cover|covers them.", "$0 arrange|arranges the portions above a steaming pot and cover|covers them.", ExertionLevel.Stasis, 0),
			new(15, "$0 lift|lifts the cover through a cloud of steam and take|takes out $p1.", "$0 lift|lifts the cover on a soggy, collapsed mass.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 445.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("445 grams of rice", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 290.0, Material: "pistachio", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("290 grams of pistachio", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 160.0, Material: "fruit", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("160 grams of fruit", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 1.0, Material: "saffron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1 gram of saffron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_safavid_jeweled_rice_platter", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient"), new(4, "seasoning")]) { Compatibility = new("1x a Safavid jeweled rice platter (@renaissance_food_safavid_jeweled_rice_platter)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient", "ingredient $i4 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareSafavidPomegranateFowl() => new()
	{
		Metadata = new("Food and drink/prepare Safavid pomegranate fowl", "crafts", ["renaissance"], ["item:renaissance_food_safavid_pomegranate_fowl"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Safavid pomegranate fowl",
		Category = "Food and drink",
		Blurb = "Prepare Safavid pomegranate fowl with chicken, pomegranate and walnut nut.",
		Action = "braising Safavid pomegranate fowl",
		ActiveCraftItemSdesc = "a batch of Safavid pomegranate fowl in preparation",
		Gate = CatalogueRecipeGates.PersianCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Normal,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 cover|covers the pan and let|lets the juices cook down over a gentle heat.", "$0 cover|covers the pan and let|lets the juices cook down over a gentle heat.", ExertionLevel.Stasis, 0),
			new(15, "$0 lift|lifts the lid and dish|dishes up $p1.", "$0 find|finds the pan dry and the contents burnt.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 390.0, Material: "chicken", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("390 grams of chicken", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 255.0, Material: "pomegranate", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("255 grams of pomegranate", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 140.0, Material: "walnut nut", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("140 grams of walnut nut", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_safavid_pomegranate_fowl", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient")]) { Compatibility = new("1x Safavid pomegranate fowl (@renaissance_food_safavid_pomegranate_fowl)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareSafavidRoseAlmondPaste() => new()
	{
		Metadata = new("Food and drink/prepare Safavid rose-almond paste", "crafts", ["renaissance"], ["item:renaissance_food_safavid_rose_almond_paste"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Safavid rose-almond paste",
		Category = "Food and drink",
		Blurb = "Prepare a Safavid rose-almond paste with almond, rose and sugar loaf.",
		Action = "grinding a Safavid rose-almond paste",
		ActiveCraftItemSdesc = "a batch of Safavid rose-almond paste in preparation",
		Gate = CatalogueRecipeGates.PersianCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", ExertionLevel.Stasis, 0),
			new(30, "$0 grind|grinds the ingredients together in small batches, scraping down the sides.", "$0 grind|grinds the ingredients together in small batches, scraping down the sides.", ExertionLevel.Stasis, 0),
			new(15, "$0 scrape|scrapes $p1 into a clean bowl.", "$0 empty|empties a gritty, uneven mixture into the scraps.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 210.0, Material: "almond", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("210 grams of almond", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 3.0, Material: "rose", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3 grams of rose", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 70.0, Material: "sugar loaf", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("70 grams of sugar loaf", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mortar and Pestle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mortar and Pestle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_safavid_rose_almond_paste", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient")]) { Compatibility = new("1x a Safavid rose-almond paste (@renaissance_food_safavid_rose_almond_paste)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareSourCherryMeatballs() => new()
	{
		Metadata = new("Food and drink/prepare sour-cherry meatballs", "crafts", ["renaissance"], ["item:renaissance_food_safavid_sour_cherry_meatballs"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare sour-cherry meatballs",
		Category = "Food and drink",
		Blurb = "Prepare sour-cherry meatballs with lamb, cherry fruit and onion.",
		Action = "braising sour-cherry meatballs",
		ActiveCraftItemSdesc = "a batch of sour-cherry meatballs in preparation",
		Gate = CatalogueRecipeGates.PersianCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 cover|covers the pan and let|lets the juices cook down over a gentle heat.", "$0 cover|covers the pan and let|lets the juices cook down over a gentle heat.", ExertionLevel.Stasis, 0),
			new(15, "$0 lift|lifts the lid and dish|dishes up $p1.", "$0 find|finds the pan dry and the contents burnt.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 365.0, Material: "lamb", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("365 grams of lamb", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 235.0, Material: "cherry fruit", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("235 grams of cherry fruit", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 75.0, Material: "onion", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("75 grams of onion", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_safavid_sour_cherry_meatballs", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient")]) { Compatibility = new("1x sour-cherry meatballs (@renaissance_food_safavid_sour_cherry_meatballs)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareSpinachAndPlumCourtStew() => new()
	{
		Metadata = new("Food and drink/prepare spinach-and-plum court stew", "crafts", ["renaissance"], ["item:renaissance_food_safavid_spinach_plum_stew"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare spinach-and-plum court stew",
		Category = "Food and drink",
		Blurb = "Prepare a spinach-and-plum court stew with spinach, plum, meat and water.",
		Action = "cooking a spinach-and-plum court stew",
		ActiveCraftItemSdesc = "a batch of spinach-and-plum court stew in preparation",
		Gate = CatalogueRecipeGates.PersianCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 bring|brings the pot to a simmer and skim|skims the foam as it rises.", "$0 bring|brings the pot to a simmer and skim|skims the foam as it rises.", ExertionLevel.Stasis, 0),
			new(15, "$0 taste|tastes the pot and serve|serves $p1.", "$0 discover|discovers that the bottom has caught and spoiled the pot.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 270.0, Material: "spinach", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("270 grams of spinach", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 175.0, Material: "plum", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("175 grams of plum", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 95.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("95 grams of meat", []), QualityWeight = 1 },
			new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.19) { Compatibility = new("190 millilitres of water", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_safavid_spinach_plum_stew", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient"), new(4, "liquid")]) { Compatibility = new("1x a spinach-and-plum court stew (@renaissance_food_safavid_spinach_plum_stew)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient", "ingredient $i4 = liquid"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareSafavidStuffedQuince() => new()
	{
		Metadata = new("Food and drink/prepare Safavid stuffed quince", "crafts", ["renaissance"], ["item:renaissance_food_safavid_stuffed_quince"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Safavid stuffed quince",
		Category = "Food and drink",
		Blurb = "Prepare Safavid stuffed quince with quince, lamb and herb.",
		Action = "braising Safavid stuffed quince",
		ActiveCraftItemSdesc = "a batch of Safavid stuffed quince in preparation",
		Gate = CatalogueRecipeGates.PersianCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 cover|covers the pan and let|lets the juices cook down over a gentle heat.", "$0 cover|covers the pan and let|lets the juices cook down over a gentle heat.", ExertionLevel.Stasis, 0),
			new(15, "$0 lift|lifts the lid and dish|dishes up $p1.", "$0 find|finds the pan dry and the contents burnt.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 375.0, Material: "quince", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("375 grams of quince", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 245.0, Material: "lamb", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("245 grams of lamb", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "herb", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of herb", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_safavid_stuffed_quince", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "seasoning")]) { Compatibility = new("1x Safavid stuffed quince (@renaissance_food_safavid_stuffed_quince)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareSenegambianFishRicePot() => new()
	{
		Metadata = new("Food and drink/prepare Senegambian fish-rice pot", "crafts", ["renaissance"], ["item:renaissance_food_senegambian_fish_rice_pot"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Senegambian fish-rice pot",
		Category = "Food and drink",
		Blurb = "Prepare a Senegambian fish-rice pot with fish, african rice and water.",
		Action = "cooking a Senegambian fish-rice pot",
		ActiveCraftItemSdesc = "a batch of Senegambian fish-rice pot in preparation",
		Gate = CatalogueRecipeGates.WestAfricanCoastalCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 bring|brings the pot to a simmer and skim|skims the foam as it rises.", "$0 bring|brings the pot to a simmer and skim|skims the foam as it rises.", ExertionLevel.Stasis, 0),
			new(15, "$0 taste|tastes the pot and serve|serves $p1.", "$0 discover|discovers that the bottom has caught and spoiled the pot.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 335.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("335 grams of fish", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 215.0, Material: "african rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("215 grams of african rice", []), QualityWeight = 1 },
			new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.235) { Compatibility = new("0.235 litres of water", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_senegambian_fish_rice_pot", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "liquid")]) { Compatibility = new("1x a Senegambian fish-rice pot (@renaissance_food_senegambian_fish_rice_pot)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = liquid"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareCavalryMeatAndGrainCake() => new()
	{
		Metadata = new("Food and drink/prepare cavalry meat-and-grain cake", "crafts", ["renaissance"], ["item:renaissance_food_songhai_cavalry_meat_grain_cake"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare cavalry meat-and-grain cake",
		Category = "Food and drink",
		Blurb = "Prepare a cavalry meat-and-grain cake with meat, millet and salt.",
		Action = "griddling a cavalry meat-and-grain cake",
		ActiveCraftItemSdesc = "a batch of cavalry meat-and-grain cake in preparation",
		Gate = CatalogueRecipeGates.SahelianCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 flatten|flattens the mixture into thin rounds and turn|turns them on the hot surface.", "$0 flatten|flattens the mixture into thin rounds and turn|turns them on the hot surface.", ExertionLevel.Stasis, 0),
			new(15, "$0 slide|slides $p1 off the heat.", "$0 scrape|scrapes away the charred remains.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 240.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("240 grams of meat", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 155.0, Material: "millet", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("155 grams of millet", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 3.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3 grams of salt", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_songhai_cavalry_meat_grain_cake", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "seasoning")]) { Compatibility = new("1x a cavalry meat-and-grain cake (@renaissance_food_songhai_cavalry_meat_grain_cake)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = seasoning"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareSonghaiMilletCouscousFeast() => new()
	{
		Metadata = new("Food and drink/prepare Songhai millet couscous feast", "crafts", ["renaissance"], ["item:renaissance_food_songhai_millet_couscous_feast"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Songhai millet couscous feast",
		Category = "Food and drink",
		Blurb = "Prepare a Songhai millet couscous feast with millet, lamb and onion.",
		Action = "steaming a Songhai millet couscous feast",
		ActiveCraftItemSdesc = "a batch of Songhai millet couscous feast in preparation",
		Gate = CatalogueRecipeGates.SahelianCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 arrange|arranges the portions above a steaming pot and cover|covers them.", "$0 arrange|arranges the portions above a steaming pot and cover|covers them.", ExertionLevel.Stasis, 0),
			new(15, "$0 lift|lifts the cover through a cloud of steam and take|takes out $p1.", "$0 lift|lifts the cover on a soggy, collapsed mass.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 485.0, Material: "millet", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("485 grams of millet", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 315.0, Material: "lamb", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("315 grams of lamb", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 95.0, Material: "onion", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("95 grams of onion", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_songhai_millet_couscous_feast", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient")]) { Compatibility = new("1x a Songhai millet couscous feast (@renaissance_food_songhai_millet_couscous_feast)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareSonghaiRoyalRiceAndMeatMound() => new()
	{
		Metadata = new("Food and drink/prepare Songhai royal rice-and-meat mound", "crafts", ["renaissance"], ["item:renaissance_food_songhai_royal_rice_meat_mound"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Songhai royal rice-and-meat mound",
		Category = "Food and drink",
		Blurb = "Prepare a Songhai royal rice-and-meat mound with african rice, beef and onion.",
		Action = "steaming a Songhai royal rice-and-meat mound",
		ActiveCraftItemSdesc = "a batch of Songhai royal rice-and-meat mound in preparation",
		Gate = CatalogueRecipeGates.SahelianCookeryCooking35,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.VeryHard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 arrange|arranges the portions above a steaming pot and cover|covers them.", "$0 arrange|arranges the portions above a steaming pot and cover|covers them.", ExertionLevel.Stasis, 0),
			new(15, "$0 lift|lifts the cover through a cloud of steam and take|takes out $p1.", "$0 lift|lifts the cover on a soggy, collapsed mass.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 515.0, Material: "african rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("515 grams of african rice", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 335.0, Material: "beef", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("335 grams of beef", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 105.0, Material: "onion", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("105 grams of onion", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_songhai_royal_rice_meat_mound", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient")]) { Compatibility = new("1x a Songhai royal rice-and-meat mound (@renaissance_food_songhai_royal_rice_meat_mound)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareEarlySpanishCacaoTablet() => new()
	{
		Metadata = new("Food and drink/prepare early Spanish cacao tablet", "crafts", ["renaissance"], ["item:renaissance_food_spanish_cacao_spice_tablet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare spiced cacao tablet",
		Category = "Food and drink",
		Blurb = "Prepare a spiced cacao tablet with cacao nibs, spice and sugar loaf.",
		Action = "moulding a spiced cacao tablet",
		ActiveCraftItemSdesc = "a batch of spiced cacao tablet in preparation",
		Gate = CatalogueRecipeGates.AtlanticExchangeCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Normal,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", ExertionLevel.Stasis, 0),
			new(30, "$0 pack|packs the mixture into a mould and smooth|smooths the exposed surface.", "$0 pack|packs the mixture into a mould and smooth|smooths the exposed surface.", ExertionLevel.Stasis, 0),
			new(15, "$0 ease|eases $p1 out of the mould.", "$0 tip|tips the broken pieces out of the mould.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 155.0, Material: "cacao nibs", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("155 grams of cacao nibs", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 4.0, Material: "spice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4 grams of spice", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 50.0, Material: "sugar loaf", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("50 grams of sugar loaf", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_spanish_cacao_spice_tablet", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "seasoning"), new(3, "ingredient")]) { Compatibility = new("1x a spiced cacao tablet (@renaissance_food_spanish_cacao_spice_tablet)", ["ingredient $i1 = base", "ingredient $i2 = seasoning", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareCandiedNewWorldSweetPotato() => new()
	{
		Metadata = new("Food and drink/prepare candied New World sweet potato", "crafts", ["renaissance"], ["item:renaissance_food_spanish_candied_sweet_potato"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare candied sweet potato",
		Category = "Food and drink",
		Blurb = "Prepare candied sweet potato with sweet potato and sugar loaf.",
		Action = "making candied sweet potato",
		ActiveCraftItemSdesc = "a batch of candied sweet potato in preparation",
		Gate = CatalogueRecipeGates.AtlanticExchangeCookeryCooking20,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1 and $i2 beside $t1 and $t2.", "$0 measure|measures out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 stir|stirs slowly until the syrup coats the back of the spoon.", "$0 stir|stirs slowly until the syrup coats the back of the spoon.", ExertionLevel.Stasis, 0),
			new(15, "$0 leave|leaves $p1 to cool.", "$0 set|sets aside a burnt and bitter mass.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 210.0, Material: "sweet potato", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("210 grams of sweet potato", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 70.0, Material: "sugar loaf", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("70 grams of sugar loaf", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_spanish_candied_sweet_potato", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient")]) { Compatibility = new("1x candied sweet potato (@renaissance_food_spanish_candied_sweet_potato)", ["ingredient $i1 = base", "ingredient $i2 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareSwahiliPortAromaticRice() => new()
	{
		Metadata = new("Food and drink/prepare Swahili port aromatic rice", "crafts", ["renaissance"], ["item:renaissance_food_swahili_port_clove_rice"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Swahili port aromatic rice",
		Category = "Food and drink",
		Blurb = "Prepare Swahili port aromatic rice with rice, cloves and coconut.",
		Action = "steaming Swahili port aromatic rice",
		ActiveCraftItemSdesc = "a batch of Swahili port aromatic rice in preparation",
		Gate = CatalogueRecipeGates.SwahiliCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 arrange|arranges the portions above a steaming pot and cover|covers them.", "$0 arrange|arranges the portions above a steaming pot and cover|covers them.", ExertionLevel.Stasis, 0),
			new(15, "$0 lift|lifts the cover through a cloud of steam and take|takes out $p1.", "$0 lift|lifts the cover on a soggy, collapsed mass.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 620.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("620 grams of rice", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 2.0, Material: "cloves", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2 grams of cloves", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 220.0, Material: "coconut", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("220 grams of coconut", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_swahili_port_clove_rice", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient")]) { Compatibility = new("1x Swahili port aromatic rice (@renaissance_food_swahili_port_clove_rice)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareSwahiliSugarAlmondPastry() => new()
	{
		Metadata = new("Food and drink/prepare Swahili sugar-almond pastry", "crafts", ["renaissance"], ["item:renaissance_food_swahili_sugar_almond_pastry"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Swahili sugar-almond pastry",
		Category = "Food and drink",
		Blurb = "Prepare a Swahili sugar-almond pastry with wheat, almond and sugar loaf.",
		Action = "baking a Swahili sugar-almond pastry",
		ActiveCraftItemSdesc = "a batch of Swahili sugar-almond pastry in preparation",
		Gate = CatalogueRecipeGates.SwahiliCookeryCooking20,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 bring|brings the mixture together and shape|shapes it for the oven.", "$0 bring|brings the mixture together and shape|shapes it for the oven.", ExertionLevel.Stasis, 0),
			new(15, "$0 check|checks the colour of the crust and lift|lifts out $p1.", "$0 pull|pulls out a scorched, broken crust.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 140.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("140 grams of wheat", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 90.0, Material: "almond", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("90 grams of almond", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 45.0, Material: "sugar loaf", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("45 grams of sugar loaf", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_swahili_sugar_almond_pastry", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "ingredient")]) { Compatibility = new("1x a Swahili sugar-almond pastry (@renaissance_food_swahili_sugar_almond_pastry)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareToledoStyleAlmondMarzipan() => new()
	{
		Metadata = new("Food and drink/prepare Toledo-style almond marzipan", "crafts", ["renaissance"], ["item:renaissance_food_toledo_almond_marzipan"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Toledo-style almond marzipan",
		Category = "Food and drink",
		Blurb = "Prepare Toledo-style almond marzipan with almond and sugar loaf.",
		Action = "moulding Toledo-style almond marzipan",
		ActiveCraftItemSdesc = "a batch of Toledo-style almond marzipan in preparation",
		Gate = CatalogueRecipeGates.IberianCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1 and $i2 beside $t1.", "$0 measure|measures out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
			new(30, "$0 pack|packs the mixture into a mould and smooth|smooths the exposed surface.", "$0 pack|packs the mixture into a mould and smooth|smooths the exposed surface.", ExertionLevel.Stasis, 0),
			new(15, "$0 ease|eases $p1 out of the mould.", "$0 tip|tips the broken pieces out of the mould.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 210.0, Material: "almond", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("210 grams of almond", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 70.0, Material: "sugar loaf", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("70 grams of sugar loaf", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_toledo_almond_marzipan", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient")]) { Compatibility = new("1x Toledo-style almond marzipan (@renaissance_food_toledo_almond_marzipan)", ["ingredient $i1 = base", "ingredient $i2 = ingredient"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareUnbakedRenaissanceTortaShell() => new()
	{
		Metadata = new("Food and drink/prepare unbaked Renaissance torta shell", "crafts", ["renaissance"], ["item:renaissance_food_unbaked_torta_shell"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare unbaked torta shell",
		Category = "Food and drink",
		Blurb = "Prepare an unbaked torta shell with wheat, butter and water.",
		Action = "shaping an unbaked torta shell",
		ActiveCraftItemSdesc = "a half-finished unbaked torta shell",
		Gate = CatalogueRecipeGates.ItalianPastaAndTorteCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", ExertionLevel.Stasis, 0),
			new(30, "$0 work|works the ingredients together, shaping and trimming the edges by hand.", "$0 work|works the ingredients together, shaping and trimming the edges by hand.", ExertionLevel.Stasis, 0),
			new(15, "$0 set|sets $p1 aside for the next stage.", "$0 gather|gathers the crumbling pieces into a heap.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 335.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("335 grams of wheat", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 45.0, Material: "butter", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("45 grams of butter", []), QualityWeight = 1 },
			new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.235) { Compatibility = new("0.235 litres of water", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_food_unbaked_torta_shell", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an unbaked torta shell (@renaissance_food_unbaked_torta_shell)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareUncookedCeremonialTamaleBundle() => new()
	{
		Metadata = new("Food and drink/prepare uncooked ceremonial tamale bundle", "crafts", ["renaissance"], ["item:renaissance_food_uncooked_ceremonial_tamale_bundle"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare uncooked ceremonial tamale bundle",
		Category = "Food and drink",
		Blurb = "Prepare an uncooked ceremonial tamale bundle with corn, leaf and water.",
		Action = "shaping an uncooked ceremonial tamale bundle",
		ActiveCraftItemSdesc = "a half-finished uncooked ceremonial tamale bundle",
		Gate = CatalogueRecipeGates.CentralMexicanCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1.", ExertionLevel.Stasis, 0),
			new(30, "$0 work|works the ingredients together, shaping and trimming the edges by hand.", "$0 work|works the ingredients together, shaping and trimming the edges by hand.", ExertionLevel.Stasis, 0),
			new(15, "$0 set|sets $p1 aside for the next stage.", "$0 gather|gathers the crumbling pieces into a heap.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 395.0, Material: "corn", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("395 grams of corn", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 15.0, Material: "leaf", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("15 grams of leaf", []), QualityWeight = 1 },
			new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.275) { Compatibility = new("275 millilitres of water", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_food_uncooked_ceremonial_tamale_bundle", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an uncooked ceremonial tamale bundle (@renaissance_food_uncooked_ceremonial_tamale_bundle)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareTrayOfUncookedRavioli() => new()
	{
		Metadata = new("Food and drink/prepare tray of uncooked ravioli", "crafts", ["renaissance"], ["item:renaissance_food_uncooked_ravioli_tray"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare a tray of uncooked ravioli",
		Category = "Food and drink",
		Blurb = "Prepare a tray of uncooked ravioli with wheat, egg, cottage cheese and herb.",
		Action = "shaping a tray of uncooked ravioli",
		ActiveCraftItemSdesc = "a half-finished tray of uncooked ravioli",
		Gate = CatalogueRecipeGates.ItalianPastaAndTorteCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1.", "$0 measure|measures out $i1, $i2, $i3 and $i4 beside $t1.", ExertionLevel.Stasis, 0),
			new(30, "$0 work|works the ingredients together, shaping and trimming the edges by hand.", "$0 work|works the ingredients together, shaping and trimming the edges by hand.", ExertionLevel.Stasis, 0),
			new(15, "$0 set|sets $p1 aside for the next stage.", "$0 gather|gathers the crumbling pieces into a heap.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 345.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("345 grams of wheat", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 90.0, Material: "egg", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("90 grams of egg", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 125.0, Material: "cottage cheese", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("125 grams of cottage cheese", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "herb", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of herb", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_food_uncooked_ravioli_tray", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a tray of uncooked ravioli (@renaissance_food_uncooked_ravioli_tray)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareUnfinishedAmaranthRitualFigure() => new()
	{
		Metadata = new("Food and drink/prepare unfinished amaranth ritual figure", "crafts", ["renaissance"], ["item:renaissance_food_unfinished_amaranth_ritual_figure"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare unfinished amaranth ritual figure",
		Category = "Food and drink",
		Blurb = "Prepare an unfinished amaranth ritual figure with amaranth and honey.",
		Action = "shaping an unfinished amaranth ritual figure",
		ActiveCraftItemSdesc = "a half-finished unfinished amaranth ritual figure",
		Gate = CatalogueRecipeGates.CentralMexicanCookeryCooking35,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1 and $i2 beside $t1.", "$0 measure|measures out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
			new(30, "$0 work|works the ingredients together, shaping and trimming the edges by hand.", "$0 work|works the ingredients together, shaping and trimming the edges by hand.", ExertionLevel.Stasis, 0),
			new(15, "$0 set|sets $p1 aside for the next stage.", "$0 gather|gathers the crumbling pieces into a heap.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 440.0, Material: "amaranth", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("440 grams of amaranth", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 120.0, Material: "honey", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("120 grams of honey", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_food_unfinished_amaranth_ritual_figure", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an unfinished amaranth ritual figure (@renaissance_food_unfinished_amaranth_ritual_figure)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareUnpaintedSugarSculptureParts() => new()
	{
		Metadata = new("Food and drink/prepare unpainted sugar-sculpture parts", "crafts", ["renaissance"], ["item:renaissance_food_rolled_sugar_plate_sheet", "item:renaissance_food_unpainted_sugar_sculpture_parts"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare unpainted sugar-sculpture parts",
		Category = "Food and drink",
		Blurb = "Prepare unpainted sugar-sculpture parts with a rolled sheet of sugar plate and sugar loaf.",
		Action = "shaping unpainted sugar-sculpture parts",
		ActiveCraftItemSdesc = "a half-finished unpainted sugar-sculpture parts",
		Gate = CatalogueRecipeGates.ItalianSweetmeatsCooking35,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1 and $i2 beside $t1.", "$0 measure|measures out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
			new(30, "$0 work|works the ingredients together, shaping and trimming the edges by hand.", "$0 work|works the ingredients together, shaping and trimming the edges by hand.", ExertionLevel.Stasis, 0),
			new(15, "$0 set|sets $p1 aside for the next stage.", "$0 gather|gathers the crumbling pieces into a heap.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueItemRecipeInput(ItemStableReference: "renaissance_food_rolled_sugar_plate_sheet", Quantity: 1) { Compatibility = new("1x a rolled sheet of sugar plate (@renaissance_food_rolled_sugar_plate_sheet)", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 220.0, Material: "sugar loaf", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("220 grams of sugar loaf", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_food_unpainted_sugar_sculpture_parts", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x unpainted sugar-sculpture parts (@renaissance_food_unpainted_sugar_sculpture_parts)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareEarlyWestAfricanMaizeCake() => new()
	{
		Metadata = new("Food and drink/prepare early West African maize cake", "crafts", ["renaissance"], ["item:renaissance_food_west_african_new_maize_cake"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare maize and millet cake",
		Category = "Food and drink",
		Blurb = "Prepare a maize and millet cake with corn, millet and water.",
		Action = "griddling a maize and millet cake",
		ActiveCraftItemSdesc = "a batch of maize and millet cake in preparation",
		Gate = CatalogueRecipeGates.WestAfricanCoastalCookeryCooking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 measure|measures out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 flatten|flattens the mixture into thin rounds and turn|turns them on the hot surface.", "$0 flatten|flattens the mixture into thin rounds and turn|turns them on the hot surface.", ExertionLevel.Stasis, 0),
			new(15, "$0 slide|slides $p1 off the heat.", "$0 scrape|scrapes away the charred remains.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 145.0, Material: "corn", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("145 grams of corn", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 95.0, Material: "millet", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("95 grams of millet", []), QualityWeight = 1 },
			new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.1) { Compatibility = new("100 millilitres of water", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueCookedRecipeProduct(ItemStableReference: "renaissance_food_west_african_new_maize_cake", Quantity: 1, SkinStableReference: null, RemoveDrugsAndFoodEffects: false, Ingredients: [new(1, "base"), new(2, "ingredient"), new(3, "liquid")]) { Compatibility = new("1x a maize and millet cake (@renaissance_food_west_african_new_maize_cake)", ["ingredient $i1 = base", "ingredient $i2 = ingredient", "ingredient $i3 = liquid"]), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorBeltedColourWoolCaftan() => new()
	{
		Metadata = new("Textile and leather work/tailor belted $colour wool caftan", "crafts", ["renaissance"], ["item:renaissance_frontier_belted_wool_caftan"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor belted $colour wool caftan",
		Category = "Textile and leather work",
		Blurb = "tailor a belted $colour wool caftan",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress belted $colour wool caftan craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingTailoring15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Normal,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 clear|clears the work area before the final steps.", "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 clear|clears the work area before the final steps.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the seams and set|sets aside $p1.", "$0 find|finds the seams have failed and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1230.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1230 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_frontier_belted_wool_caftan", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a belted $colour wool caftan (@renaissance_frontier_belted_wool_caftan)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorCloseButtonedColourLongCoat() => new()
	{
		Metadata = new("Textile and leather work/tailor close-buttoned $colour long coat", "crafts", ["renaissance"], ["item:renaissance_frontier_close_buttoned_longcoat"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor close-buttoned $colour long coat",
		Category = "Textile and leather work",
		Blurb = "tailor a close-buttoned $colour long coat",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress close-buttoned $colour long coat craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingTailoring15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Normal,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 turn|turns the work over to judge its balance.", "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 turn|turns the work over to judge its balance.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the seams and set|sets aside $p1.", "$0 find|finds the seams have failed and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1230.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1230 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_frontier_close_buttoned_longcoat", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a close-buttoned $colour long coat (@renaissance_frontier_close_buttoned_longcoat)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorFeltedWinterBoots() => new()
	{
		Metadata = new("Textile and leather work/tailor felted winter boots", "crafts", ["renaissance"], ["item:renaissance_frontier_felted_winter_boots"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor felted winter boots",
		Category = "Textile and leather work",
		Blurb = "tailor a pair of felted winter boots",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress felted winter boots craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingTailoring15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Normal,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 clear|clears the work area before the final steps.", "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 clear|clears the work area before the final steps.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the seams and set|sets aside $p1.", "$0 find|finds the seams have failed and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 760.0, Material: "felt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("760 grams of felt", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_frontier_felted_winter_boots", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pair of felted winter boots (@renaissance_frontier_felted_winter_boots)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorColourFurLinedRidingCap() => new()
	{
		Metadata = new("Textile and leather work/tailor $colour fur-lined riding cap", "crafts", ["renaissance"], ["item:renaissance_frontier_furlined_ridingcap"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor $colour fur-lined riding cap",
		Category = "Textile and leather work",
		Blurb = "tailor a $colour fur-lined riding cap",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress $colour fur-lined riding cap craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingTailoring15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 pause|pauses to check the proportions before carrying on.", "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the seams and set|sets aside $p1.", "$0 find|finds the seams have failed and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 190.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("190 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_frontier_furlined_ridingcap", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour fur-lined riding cap (@renaissance_frontier_furlined_ridingcap)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorSoftColourFurBrimmedCap() => new()
	{
		Metadata = new("Textile and leather work/tailor soft $colour fur-brimmed cap", "crafts", ["renaissance"], ["item:renaissance_frontier_fur_brimmed_cap"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor soft $colour fur-brimmed cap",
		Category = "Textile and leather work",
		Blurb = "tailor a soft $colour fur-brimmed cap",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress soft $colour fur-brimmed cap craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingTailoring15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 measure|measures the developing form against the intended finish.", "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the seams and set|sets aside $p1.", "$0 find|finds the seams have failed and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 190.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("190 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_frontier_fur_brimmed_cap", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a soft $colour fur-brimmed cap (@renaissance_frontier_fur_brimmed_cap)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorColourFurTrimmedShortCoat() => new()
	{
		Metadata = new("Textile and leather work/tailor $colour fur-trimmed short coat", "crafts", ["renaissance"], ["item:renaissance_frontier_fur_trimmed_short_coat"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor $colour fur-trimmed short coat",
		Category = "Textile and leather work",
		Blurb = "tailor a $colour fur-trimmed short coat",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress $colour fur-trimmed short coat craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingTailoring15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 pause|pauses to check the proportions before carrying on.", "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the seams and set|sets aside $p1.", "$0 find|finds the seams have failed and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 760.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("760 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_frontier_fur_trimmed_short_coat", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour fur-trimmed short coat (@renaissance_frontier_fur_trimmed_short_coat)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorColourHighCrownedFeltCap() => new()
	{
		Metadata = new("Textile and leather work/tailor $colour high-crowned felt cap", "crafts", ["renaissance"], ["item:renaissance_frontier_high_felt_cap"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor $colour high-crowned felt cap",
		Category = "Textile and leather work",
		Blurb = "tailor a $colour high-crowned felt cap",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress $colour high-crowned felt cap craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingTailoring15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 measure|measures the developing form against the intended finish.", "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the seams and set|sets aside $p1.", "$0 find|finds the seams have failed and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 190.0, Material: "felt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("190 grams of felt", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_frontier_high_felt_cap", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour high-crowned felt cap (@renaissance_frontier_high_felt_cap)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorLongColourKnittedWoolCap() => new()
	{
		Metadata = new("Textile and leather work/tailor long $colour knitted wool cap", "crafts", ["renaissance"], ["item:renaissance_frontier_knitted_northern_cap"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor long $colour knitted wool cap",
		Category = "Textile and leather work",
		Blurb = "tailor a long $colour knitted wool cap",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress long $colour knitted wool cap craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingTailoring15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 measure|measures the developing form against the intended finish.", "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the seams and set|sets aside $p1.", "$0 find|finds the seams have failed and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 190.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("190 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_frontier_knitted_northern_cap", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a long $colour knitted wool cap (@renaissance_frontier_knitted_northern_cap)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeColourLongFurredOvercoat() => new()
	{
		Metadata = new("General craftwork/make $colour long furred overcoat", "crafts", ["renaissance"], ["item:renaissance_frontier_long_furred_overcoat"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make $colour long furred overcoat",
		Category = "Dressmaking",
		Blurb = "Make a $colour long furred overcoat.",
		Action = "making a $colour long furred overcoat",
		ActiveCraftItemSdesc = "an in-progress $colour long furred overcoat craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingTailoring15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Normal,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1220.0, Material: "broadcloth", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1220 grams of broadcloth", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_frontier_long_furred_overcoat", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour long furred overcoat (@renaissance_frontier_long_furred_overcoat)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeFullSkirtedColourLongCaftan() => new()
	{
		Metadata = new("General craftwork/make full-skirted $colour long caftan", "crafts", ["renaissance"], ["item:renaissance_frontier_muscovite_long_caftan"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make full-skirted $colour long caftan",
		Category = "Dressmaking",
		Blurb = "Make a full-skirted $colour long caftan.",
		Action = "making a full-skirted $colour long caftan",
		ActiveCraftItemSdesc = "an in-progress full-skirted $colour long caftan craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingTailoring15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Normal,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1340.0, Material: "broadcloth", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1340 grams of broadcloth", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_frontier_muscovite_long_caftan", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a full-skirted $colour long caftan (@renaissance_frontier_muscovite_long_caftan)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorColourShortSplitSkirtRidingCoat() => new()
	{
		Metadata = new("Textile and leather work/tailor $colour short split-skirt riding coat", "crafts", ["renaissance"], ["item:renaissance_frontier_short_riding_coat"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor $colour short split-skirt riding coat",
		Category = "Textile and leather work",
		Blurb = "tailor a $colour short split-skirt riding coat",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress $colour short split-skirt riding coat craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingTailoring15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.VeryHard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 turn|turns the work over to judge its balance.", "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 turn|turns the work over to judge its balance.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the seams and set|sets aside $p1.", "$0 find|finds the seams have failed and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 760.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("760 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_frontier_short_riding_coat", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour short split-skirt riding coat (@renaissance_frontier_short_riding_coat)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeSleevelessColourLongOvergown() => new()
	{
		Metadata = new("General craftwork/make sleeveless $colour long overgown", "crafts", ["renaissance"], ["item:renaissance_frontier_sleeveless_long_gown"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make sleeveless $colour long overgown",
		Category = "Dressmaking",
		Blurb = "Make a sleeveless $colour long overgown.",
		Action = "making a sleeveless $colour long overgown",
		ActiveCraftItemSdesc = "an in-progress sleeveless $colour long overgown craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingTailoring15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Normal,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1020.0, Material: "broadcloth", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1020 grams of broadcloth", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_frontier_sleeveless_long_gown", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a sleeveless $colour long overgown (@renaissance_frontier_sleeveless_long_gown)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorStiffHighColourLeatherBoots() => new()
	{
		Metadata = new("Textile and leather work/tailor stiff high $colour leather boots", "crafts", ["renaissance"], ["item:renaissance_frontier_split_skirt_riding_boots"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor stiff high $colour leather boots",
		Category = "Textile and leather work",
		Blurb = "tailor a pair of stiff high $colour leather boots",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress stiff high $colour leather boots craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingLeathermaking15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 lay|lays out $i1 and open|opens the stitch points with $t1.", "$0 lay|lays out $i1 and open|opens the stitch points with $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 cut|cuts the leather to shape with $t2 and work|works its edges true. $0 turn|turns the work over to judge its balance.", "$0 cut|cuts the leather to shape with $t2 and work|works its edges true. $0 turn|turns the work over to judge its balance.", ExertionLevel.Stasis, 0),
			new(25, "$0 burnish|burnishes the finished leatherwork and set|sets aside $p1.", "$0 split|splits the leatherwork and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1220.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1220 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_frontier_split_skirt_riding_boots", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pair of stiff high $colour leather boots (@renaissance_frontier_split_skirt_riding_boots)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeColourSplitSleevedNobleCoat() => new()
	{
		Metadata = new("General craftwork/make $colour split-sleeved noble coat", "crafts", ["renaissance"], ["item:renaissance_frontier_split_sleeve_noblecoat"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make $colour split-sleeved noble coat",
		Category = "Dressmaking",
		Blurb = "Make a $colour split-sleeved noble coat.",
		Action = "making a $colour split-sleeved noble coat",
		ActiveCraftItemSdesc = "an in-progress $colour split-sleeved noble coat craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingTailoring15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Normal,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1220.0, Material: "broadcloth", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1220 grams of broadcloth", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_frontier_split_sleeve_noblecoat", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour split-sleeved noble coat (@renaissance_frontier_split_sleeve_noblecoat)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeColourTallCylindricalFurHat() => new()
	{
		Metadata = new("General craftwork/make $colour tall cylindrical fur hat", "crafts", ["renaissance"], ["item:renaissance_frontier_tall_fur_hat"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make $colour tall cylindrical fur hat",
		Category = "Household Leatherwork",
		Blurb = "Make a $colour tall cylindrical fur hat.",
		Action = "making a $colour tall cylindrical fur hat",
		ActiveCraftItemSdesc = "an in-progress $colour tall cylindrical fur hat craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingLeathermaking15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 pierce|pierces the edges of the cut hide and stitch|stitches the joins.", "$0 pierce|pierces the edges of the cut hide and stitch|stitches the joins.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 190.0, Material: "fur", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("190 grams of fur", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_frontier_tall_fur_hat", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour tall cylindrical fur hat (@renaissance_frontier_tall_fur_hat)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorWideColourWoolTrousers() => new()
	{
		Metadata = new("Textile and leather work/tailor wide $colour wool trousers", "crafts", ["renaissance"], ["item:renaissance_frontier_wide_hungarian_trousers"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor wide $colour wool trousers",
		Category = "Textile and leather work",
		Blurb = "tailor a pair of wide $colour wool trousers",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress wide $colour wool trousers craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingTailoring15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Normal,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", "$0 lay|lays out $i1 and mark|marks the working lines with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 measure|measures the developing form against the intended finish.", "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the seams and set|sets aside $p1.", "$0 find|finds the seams have failed and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 620.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("620 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_frontier_wide_hungarian_trousers", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pair of wide $colour wool trousers (@renaissance_frontier_wide_hungarian_trousers)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MetalworkForgePedestalBronzeBedsideTable() => new()
	{
		Metadata = new("Metalwork/forge pedestal bronze bedside table", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_bedside_table_03"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge pedestal bronze bedside table",
		Category = "Metalwork",
		Blurb = "forge a pedestal bronze bedside table",
		Action = "forging a metal item",
		ActiveCraftItemSdesc = "an in-progress pedestal bronze bedside table craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingBlacksmithing15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Normal,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(30, "$0 heat|heats $i1 at $t1 and lift|lifts it with $t3.", "$0 heat|heats $i1 at $t1 and lift|lifts it with $t3.", ExertionLevel.Stasis, 0),
			new(45, "$0 strike|strikes the hot material against $t1 with $t2. $0 turn|turns the work over to judge its balance.", "$0 strike|strikes the hot material against $t1 with $t2. $0 turn|turns the work over to judge its balance.", ExertionLevel.Stasis, 0),
			new(30, "$0 cool|cools the finished work and set|sets aside $p1 for inspection.", "$0 find|finds the work twisted and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 25350.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("25350 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Forge Tongs", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Forge Tongs tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_aca_bedside_table_03", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pedestal bronze bedside table (@renaissance_furniture_aca_bedside_table_03)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeSquareIvoryInlaidMahoganyCoinDrawerCabinet() => new()
	{
		Metadata = new("General craftwork/make square ivory-inlaid mahogany coin drawer cabinet", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_coin_drawer_cabinet_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make square ivory-inlaid mahogany coin drawer cabinet",
		Category = "Household Joinery",
		Blurb = "Make a square ivory-inlaid mahogany coin drawer cabinet.",
		Action = "making a square ivory-inlaid mahogany coin drawer cabinet",
		ActiveCraftItemSdesc = "an in-progress square ivory-inlaid mahogany coin drawer cabinet craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingCarpentry15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.VeryHard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 71950.0, Material: "mahogany", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("71950 grams of mahogany", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_aca_coin_drawer_cabinet_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a square ivory-inlaid mahogany coin drawer cabinet (@renaissance_furniture_aca_coin_drawer_cabinet_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeStuddedMahoganyCompactGarmentCabinet() => new()
	{
		Metadata = new("General craftwork/make studded mahogany compact garment cabinet", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_compact_garment_cabinet_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make studded mahogany compact garment cabinet",
		Category = "Household Joinery",
		Blurb = "Make a studded mahogany compact garment cabinet.",
		Action = "making a studded mahogany compact garment cabinet",
		ActiveCraftItemSdesc = "an in-progress studded mahogany compact garment cabinet craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingCarpentry15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 42200.0, Material: "mahogany", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("42200 grams of mahogany", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_aca_compact_garment_cabinet_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a studded mahogany compact garment cabinet (@renaissance_furniture_aca_compact_garment_cabinet_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MetalworkForgeLockFittedLowBronzeCornerTable() => new()
	{
		Metadata = new("Metalwork/forge lock-fitted low bronze corner table", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_corner_table_01_lockable"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge lock-fitted low bronze corner table",
		Category = "Metalwork",
		Blurb = "forge a lock-fitted low bronze corner table",
		Action = "forging a metal item",
		ActiveCraftItemSdesc = "an in-progress lock-fitted low bronze corner table craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingBlacksmithing15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(30, "$0 heat|heats $i1 at $t1 and lift|lifts it with $t3.", "$0 heat|heats $i1 at $t1 and lift|lifts it with $t3.", ExertionLevel.Stasis, 0),
			new(45, "$0 strike|strikes the hot material against $t1 with $t2. $0 measure|measures the developing form against the intended finish.", "$0 strike|strikes the hot material against $t1 with $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(30, "$0 cool|cools the finished work and set|sets aside $p1 for inspection.", "$0 find|finds the work twisted and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 26450.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("26450 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Forge Tongs", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Forge Tongs tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_aca_corner_table_01_lockable", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a lock-fitted low bronze corner table (@renaissance_furniture_aca_corner_table_01_lockable)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeArchedTopStuddedMahoganyCountingDesk() => new()
	{
		Metadata = new("General craftwork/make arched-top studded mahogany counting desk", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_counting_desk_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make arched-top studded mahogany counting desk",
		Category = "Household Joinery",
		Blurb = "Make an arched-top studded mahogany counting desk.",
		Action = "making an arched-top studded mahogany counting desk",
		ActiveCraftItemSdesc = "an in-progress arched-top studded mahogany counting desk craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingCarpentry15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 30150.0, Material: "mahogany", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("30150 grams of mahogany", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_aca_counting_desk_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an arched-top studded mahogany counting desk (@renaissance_furniture_aca_counting_desk_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeOctagonalPedestalAlabasterFoldingDisplayStand() => new()
	{
		Metadata = new("General craftwork/make octagonal pedestal alabaster folding display stand", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_folding_display_stand_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make octagonal pedestal alabaster folding display stand",
		Category = "Household Stonework",
		Blurb = "Make an octagonal pedestal alabaster folding display stand.",
		Action = "making an octagonal pedestal alabaster folding display stand",
		ActiveCraftItemSdesc = "an in-progress octagonal pedestal alabaster folding display stand craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingMasonry15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 dress|dresses the stone with short blows and clean|cleans up the cut edges.", "$0 dress|dresses the stone with short blows and clean|cleans up the cut edges.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 28500.0, Material: "alabaster", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("28500 grams of alabaster", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Stone Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Stone Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_aca_folding_display_stand_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an octagonal pedestal alabaster folding display stand (@renaissance_furniture_aca_folding_display_stand_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakePaintedWickerGlassFrontCabinet() => new()
	{
		Metadata = new("General craftwork/make painted wicker glass-front cabinet", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_glass_front_cabinet_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make painted wicker glass-front cabinet",
		Category = "Rush and Willow Work",
		Blurb = "Make a painted wicker glass-front cabinet.",
		Action = "making a painted wicker glass-front cabinet",
		ActiveCraftItemSdesc = "an in-progress painted wicker glass-front cabinet craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingBasketry15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 bend|bends the stout lengths into a frame and lash|lashes the lighter pieces across it.", "$0 bend|bends the stout lengths into a frame and lash|lashes the lighter pieces across it.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 40700.0, Material: "wicker", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("40700 grams of wicker", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_aca_glass_front_cabinet_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a painted wicker glass-front cabinet (@renaissance_furniture_aca_glass_front_cabinet_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeCompactOpenworkWickerLampTable() => new()
	{
		Metadata = new("General craftwork/make compact openwork wicker lamp table", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_lamp_table_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make compact openwork wicker lamp table",
		Category = "Rush and Willow Work",
		Blurb = "Make a compact openwork wicker lamp table.",
		Action = "making a compact openwork wicker lamp table",
		ActiveCraftItemSdesc = "an in-progress compact openwork wicker lamp table craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingBasketry15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Normal,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 bend|bends the stout lengths into a frame and lash|lashes the lighter pieces across it.", "$0 bend|bends the stout lengths into a frame and lash|lashes the lighter pieces across it.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 2550.0, Material: "wicker", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2550 grams of wicker", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_aca_lamp_table_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a compact openwork wicker lamp table (@renaissance_furniture_aca_lamp_table_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildLowBrassFacedWoodLinenPress() => new()
	{
		Metadata = new("Carpentry and joinery/build low brass-faced wood linen press", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_linen_press_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build low brass-faced wood linen press",
		Category = "Carpentry and joinery",
		Blurb = "build a low brass-faced wood linen press",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress low brass-faced wood linen press craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingCarpentry15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.VeryHard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(30, "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 fit|fits the joins and secure|secures them with $t1. $0 turn|turns the work over to judge its balance.", "$0 fit|fits the joins and secure|secures them with $t1. $0 turn|turns the work over to judge its balance.", ExertionLevel.Stasis, 0),
			new(30, "$0 smooth|smooths the finished piece and set|sets aside $p1.", "$0 find|finds the join has opened and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 35250.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("35250 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_aca_linen_press_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a low brass-faced wood linen press (@renaissance_furniture_aca_linen_press_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeDeepCarvedWickerLockFittedCupboard() => new()
	{
		Metadata = new("General craftwork/make deep-carved wicker lock-fitted cupboard", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_lock_fitted_cupboard_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make deep-carved wicker lock-fitted cupboard",
		Category = "Rush and Willow Work",
		Blurb = "Make a deep-carved wicker lock-fitted cupboard.",
		Action = "making a deep-carved wicker lock-fitted cupboard",
		ActiveCraftItemSdesc = "an in-progress deep-carved wicker lock-fitted cupboard craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingBasketry15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 bend|bends the stout lengths into a frame and lash|lashes the lighter pieces across it.", "$0 bend|bends the stout lengths into a frame and lash|lashes the lighter pieces across it.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 17250.0, Material: "wicker", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("17250 grams of wicker", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_aca_lock_fitted_cupboard_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a deep-carved wicker lock-fitted cupboard (@renaissance_furniture_aca_lock_fitted_cupboard_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeDeepCarvedMahoganyLockFittedDesk() => new()
	{
		Metadata = new("General craftwork/make deep-carved mahogany lock-fitted desk", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_lock_fitted_desk_03"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make deep-carved mahogany lock-fitted desk",
		Category = "Household Joinery",
		Blurb = "Make a deep-carved mahogany lock-fitted desk.",
		Action = "making a deep-carved mahogany lock-fitted desk",
		ActiveCraftItemSdesc = "an in-progress deep-carved mahogany lock-fitted desk craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingCarpentry15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.VeryHard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 30550.0, Material: "mahogany", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("30550 grams of mahogany", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_aca_lock_fitted_desk_03", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a deep-carved mahogany lock-fitted desk (@renaissance_furniture_aca_lock_fitted_desk_03)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeLongBrassFacedMahoganyLowDrawerChest() => new()
	{
		Metadata = new("General craftwork/make long brass-faced mahogany low drawer chest", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_low_drawer_chest_03"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make long brass-faced mahogany low drawer chest",
		Category = "Household Joinery",
		Blurb = "Make a long brass-faced mahogany low drawer chest.",
		Action = "making a long brass-faced mahogany low drawer chest",
		ActiveCraftItemSdesc = "an in-progress long brass-faced mahogany low drawer chest craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingCarpentry15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 72200.0, Material: "mahogany", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("72200 grams of mahogany", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_aca_low_drawer_chest_03", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a long brass-faced mahogany low drawer chest (@renaissance_furniture_aca_low_drawer_chest_03)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildOpenworkWoodStatuePedestal() => new()
	{
		Metadata = new("Carpentry and joinery/build openwork wood statue pedestal", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_statue_pedestal_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build openwork wood statue pedestal",
		Category = "Carpentry and joinery",
		Blurb = "build an openwork wood statue pedestal",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress openwork wood statue pedestal craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingCarpentry15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(30, "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 fit|fits the joins and secure|secures them with $t1. $0 turn|turns the work over to judge its balance.", "$0 fit|fits the joins and secure|secures them with $t1. $0 turn|turns the work over to judge its balance.", ExertionLevel.Stasis, 0),
			new(30, "$0 smooth|smooths the finished piece and set|sets aside $p1.", "$0 find|finds the join has opened and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 56550.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("56550 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_aca_statue_pedestal_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an openwork wood statue pedestal (@renaissance_furniture_aca_statue_pedestal_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakePedestalMahoganySwordRack() => new()
	{
		Metadata = new("General craftwork/make pedestal mahogany sword rack", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_sword_rack_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make pedestal mahogany sword rack",
		Category = "Household Joinery",
		Blurb = "Make a pedestal mahogany sword rack.",
		Action = "making a pedestal mahogany sword rack",
		ActiveCraftItemSdesc = "an in-progress pedestal mahogany sword rack craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingCarpentry15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 cut|cuts the parts to length and bore|bores the holes for the pegs.", "$0 cut|cuts the parts to length and bore|bores the holes for the pegs.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 15713.0, Material: "mahogany", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("15713 grams of mahogany", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Auger", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Auger tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_aca_sword_rack_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pedestal mahogany sword rack (@renaissance_furniture_aca_sword_rack_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildBrassFacedWoodTextileDrawers() => new()
	{
		Metadata = new("Carpentry and joinery/build brass-faced wood textile drawers", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_textile_drawers_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build brass-faced wood textile drawers",
		Category = "Carpentry and joinery",
		Blurb = "build a brass-faced wood textile drawers",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress brass-faced wood textile drawers craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingCarpentry15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(30, "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 fit|fits the joins and secure|secures them with $t1. $0 measure|measures the developing form against the intended finish.", "$0 fit|fits the joins and secure|secures them with $t1. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(30, "$0 smooth|smooths the finished piece and set|sets aside $p1.", "$0 find|finds the join has opened and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 78000.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("78000 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_aca_textile_drawers_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a brass-faced wood textile drawers (@renaissance_furniture_aca_textile_drawers_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition WritingAndAdministrationBindLongDeepCarvedWoodWritingDesk() => new()
	{
		Metadata = new("Writing and administration/bind long deep-carved wood writing desk", "crafts", ["renaissance"], ["item:renaissance_furniture_aca_writing_desk_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "bind long deep-carved wood writing desk",
		Category = "Writing and administration",
		Blurb = "bind a long deep-carved wood writing desk",
		Action = "binding a writing or administrative item",
		ActiveCraftItemSdesc = "an in-progress long deep-carved wood writing desk craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingBookbinding15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Normal,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(25, "$0 arrange|arranges $i1 and pierce|pierces the working points with $t1.", "$0 arrange|arranges $i1 and pierce|pierces the working points with $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 draw|draws $t2 through the prepared work, checking its alignment. $0 clear|clears the work area before the final steps.", "$0 draw|draws $t2 through the prepared work, checking its alignment. $0 clear|clears the work area before the final steps.", ExertionLevel.Stasis, 0),
			new(25, "$0 trim|trims the finished form and set|sets aside $p1.", "$0 find|finds the binding has slipped and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 30000.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("30000 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_aca_writing_desk_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a long deep-carved wood writing desk (@renaissance_furniture_aca_writing_desk_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildBracedAndeanCeramicJarStand() => new()
	{
		Metadata = new("Carpentry and joinery/build braced Andean ceramic-jar stand", "crafts", ["renaissance"], ["item:renaissance_furniture_andean_storehouse_jar_stand"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build braced Andean ceramic-jar stand",
		Category = "Carpentry and joinery",
		Blurb = "build a braced Andean ceramic-jar stand",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress braced Andean ceramic-jar stand craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingCarpentry15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Hard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(30, "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 fit|fits the joins and secure|secures them with $t1. $0 pause|pauses to check the proportions before carrying on.", "$0 fit|fits the joins and secure|secures them with $t1. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
			new(30, "$0 smooth|smooths the finished piece and set|sets aside $p1.", "$0 find|finds the join has opened and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 55000.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("55000 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_andean_storehouse_jar_stand", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a braced Andean ceramic-jar stand (@renaissance_furniture_andean_storehouse_jar_stand)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildFixedStorehouseMeasuringBin() => new()
	{
		Metadata = new("Carpentry and joinery/build fixed storehouse measuring bin", "crafts", ["renaissance"], ["item:renaissance_furniture_andean_storehouse_measuring_bin"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build fixed storehouse measuring bin",
		Category = "Carpentry and joinery",
		Blurb = "build a fixed storehouse measuring bin",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress fixed storehouse measuring bin craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingCarpentry15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Normal,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(30, "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 fit|fits the joins and secure|secures them with $t1. $0 turn|turns the work over to judge its balance.", "$0 fit|fits the joins and secure|secures them with $t1. $0 turn|turns the work over to judge its balance.", ExertionLevel.Stasis, 0),
			new(30, "$0 smooth|smooths the finished piece and set|sets aside $p1.", "$0 find|finds the join has opened and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 38000.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("38000 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_furniture_andean_storehouse_measuring_bin", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fixed storehouse measuring bin (@renaissance_furniture_andean_storehouse_measuring_bin)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};
}
