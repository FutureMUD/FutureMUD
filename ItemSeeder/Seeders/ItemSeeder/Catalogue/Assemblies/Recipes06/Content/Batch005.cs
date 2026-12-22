#nullable enable

using MudSharp.Body;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.RPG.Checks;

namespace DatabaseSeeder.Seeders;

public static partial class Recipes06Stock
{
	public static CatalogueRecipeDefinition PreIndustrialFoodmakingMakeEarlyModernIntermediateIntermediateVegetableCatalogueStock() => new()
	{
		Metadata = new("Pre-Industrial Foodmaking/make EarlyModern Intermediate intermediate vegetable catalogue stock", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.PreIndustrialFoodCatalogue.cs:219", []),
		RequiredAnyEra = ["earlymodern"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "mince market vegetable filling",
		Category = "Market Cookery",
		Blurb = "Mince market vegetable filling from vegetable and salt. The filling or shape depends on the cook’s choice.",
		Action = "mincing market vegetable filling",
		ActiveCraftItemSdesc = "a batch of market vegetable filling in progress",
		Gate = CatalogueRecipeGates.KitchenStaplesCooking20,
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
			new(15, "$0 measure|measures out $i1 and $i2 beside $t1.", "$0 measure|measures out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
			new(30, "$0 chop|chops the ingredients fine and work|works them together with the flat of the blade.", "$0 chop|chops the ingredients fine and work|works them together with the flat of the blade.", ExertionLevel.Stasis, 0),
			new(15, "$0 scrape|scrapes $p1 into a bowl.", "$0 discard|discards a stringy, uneven mixture.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 420.0, Material: "vegetable", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("420 grams of vegetable", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of salt", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Chopping Board", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Chopping Board tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueProgRecipeProduct(Prog: "ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_cassava_detox_press_cake") { Compatibility = new("ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_cassava_detox_press_cake", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition PreIndustrialFoodmakingMakeEarlyModernIntermediateIntermediateFoodCatalogueStock() => new()
	{
		Metadata = new("Pre-Industrial Foodmaking/make EarlyModern Intermediate intermediate food catalogue stock", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.PreIndustrialFoodCatalogue.cs:219", []),
		RequiredAnyEra = ["earlymodern"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "mix market sweet paste",
		Category = "Market Cookery",
		Blurb = "Mix market sweet paste from sugar loaf and water. The filling or shape depends on the cook’s choice.",
		Action = "mixing market sweet paste",
		ActiveCraftItemSdesc = "a batch of market sweet paste in progress",
		Gate = CatalogueRecipeGates.KitchenStaplesCooking20,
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
			new(30, "$0 fold|folds the ingredients together in small portions, scraping the sides of the bowl clean.", "$0 fold|folds the ingredients together in small portions, scraping the sides of the bowl clean.", ExertionLevel.Stasis, 0),
			new(15, "$0 set|sets $p1 aside on the work surface.", "$0 scrape|scrapes the lumpy mixture out of the bowl.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 420.0, Material: "sugar loaf", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("420 grams of sugar loaf", []), QualityWeight = 1 },
			new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.185) { Compatibility = new("185 millilitres of water", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueProgRecipeProduct(Prog: "ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_elastic_starch_delight_mass") { Compatibility = new("ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_elastic_starch_delight_mass", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition PreIndustrialFoodmakingMakeEarlyModernIntermediateIntermediateDoughCatalogueStock() => new()
	{
		Metadata = new("Pre-Industrial Foodmaking/make EarlyModern Intermediate intermediate dough catalogue stock", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.PreIndustrialFoodCatalogue.cs:219", []),
		RequiredAnyEra = ["earlymodern"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "roll market rolled pastry",
		Category = "Market Cookery",
		Blurb = "Roll market rolled pastry from dough and water. The filling or shape depends on the cook’s choice.",
		Action = "rolling market rolled pastry",
		ActiveCraftItemSdesc = "a batch of market rolled pastry in progress",
		Gate = CatalogueRecipeGates.KitchenStaplesCooking20,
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
			new(30, "$0 stretch|stretches the mixture out on a board and roll|rolls it to an even thickness.", "$0 stretch|stretches the mixture out on a board and roll|rolls it to an even thickness.", ExertionLevel.Stasis, 0),
			new(15, "$0 lift|lifts $p1 clear of the board.", "$0 peel|peels the torn fragments off the board.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 420.0, Material: "dough", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("420 grams of dough", []), QualityWeight = 1 },
			new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.185) { Compatibility = new("185 millilitres of water", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Rolling Pin", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Rolling Pin tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueProgRecipeProduct(Prog: "ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_laminated_puff_pastry_block") { Compatibility = new("ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_laminated_puff_pastry_block", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition PreIndustrialFoodmakingMakeEarlyModernIntermediateIntermediateCornCatalogueStock() => new()
	{
		Metadata = new("Pre-Industrial Foodmaking/make EarlyModern Intermediate intermediate corn catalogue stock", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.PreIndustrialFoodCatalogue.cs:219", []),
		RequiredAnyEra = ["earlymodern"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "mix market maize dough",
		Category = "Market Cookery",
		Blurb = "Mix market maize dough from corn and water. The filling or shape depends on the cook’s choice.",
		Action = "mixing market maize dough",
		ActiveCraftItemSdesc = "a batch of market maize dough in progress",
		Gate = CatalogueRecipeGates.KitchenStaplesCooking20,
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
			new(30, "$0 fold|folds the ingredients together in small portions, scraping the sides of the bowl clean.", "$0 fold|folds the ingredients together in small portions, scraping the sides of the bowl clean.", ExertionLevel.Stasis, 0),
			new(15, "$0 set|sets $p1 aside on the work surface.", "$0 scrape|scrapes the lumpy mixture out of the bowl.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 420.0, Material: "corn", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("420 grams of corn", []), QualityWeight = 1 },
			new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.185) { Compatibility = new("185 millilitres of water", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueProgRecipeProduct(Prog: "ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_nixtamal_maize_grinding_mass") { Compatibility = new("ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_nixtamal_maize_grinding_mass", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition PreIndustrialFoodmakingMakeEarlyModernIntermediateIntermediateWheatCatalogueStock() => new()
	{
		Metadata = new("Pre-Industrial Foodmaking/make EarlyModern Intermediate intermediate wheat catalogue stock", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.PreIndustrialFoodCatalogue.cs:219", []),
		RequiredAnyEra = ["earlymodern"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "roll market wheat paste",
		Category = "Market Cookery",
		Blurb = "Roll market wheat paste from wheat and water. The filling or shape depends on the cook’s choice.",
		Action = "rolling market wheat paste",
		ActiveCraftItemSdesc = "a batch of market wheat paste in progress",
		Gate = CatalogueRecipeGates.KitchenStaplesCooking20,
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
			new(15, "$0 measure|measures out $i1 and $i2 beside $t1.", "$0 measure|measures out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
			new(30, "$0 stretch|stretches the mixture out on a board and roll|rolls it to an even thickness.", "$0 stretch|stretches the mixture out on a board and roll|rolls it to an even thickness.", ExertionLevel.Stasis, 0),
			new(15, "$0 lift|lifts $p1 clear of the board.", "$0 peel|peels the torn fragments off the board.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 420.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("420 grams of wheat", []), QualityWeight = 1 },
			new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.185) { Compatibility = new("185 millilitres of water", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Rolling Pin", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Rolling Pin tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueProgRecipeProduct(Prog: "ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_coffee_biscuit_raw_sheet") { Compatibility = new("ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_coffee_biscuit_raw_sheet", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition PreIndustrialFoodmakingMakeEarlyModernIntermediateIntermediateMeatCatalogueStock() => new()
	{
		Metadata = new("Pre-Industrial Foodmaking/make EarlyModern Intermediate intermediate meat catalogue stock", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.PreIndustrialFoodCatalogue.cs:219", []),
		RequiredAnyEra = ["earlymodern"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "mince market meat filling",
		Category = "Market Cookery",
		Blurb = "Mince market meat filling from meat and salt. The filling or shape depends on the cook’s choice.",
		Action = "mincing market meat filling",
		ActiveCraftItemSdesc = "a batch of market meat filling in progress",
		Gate = CatalogueRecipeGates.KitchenStaplesCooking20,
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
			new(30, "$0 chop|chops the ingredients fine and work|works them together with the flat of the blade.", "$0 chop|chops the ingredients fine and work|works them together with the flat of the blade.", ExertionLevel.Stasis, 0),
			new(15, "$0 scrape|scrapes $p1 into a bowl.", "$0 discard|discards a stringy, uneven mixture.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 420.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("420 grams of meat", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of salt", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Chopping Board", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Chopping Board tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueProgRecipeProduct(Prog: "ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_mughal_raw_kebab_marinade") { Compatibility = new("ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_mughal_raw_kebab_marinade", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition PreIndustrialFoodmakingMakeEarlyModernIntermediateIntermediateHoneyCatalogueStock() => new()
	{
		Metadata = new("Pre-Industrial Foodmaking/make EarlyModern Intermediate intermediate honey catalogue stock", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.PreIndustrialFoodCatalogue.cs:219", []),
		RequiredAnyEra = ["earlymodern"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "mix market sugar paste",
		Category = "Market Cookery",
		Blurb = "Mix market sugar paste from sugar loaf and honey. The filling or shape depends on the cook’s choice.",
		Action = "mixing market sugar paste",
		ActiveCraftItemSdesc = "a batch of market sugar paste in progress",
		Gate = CatalogueRecipeGates.KitchenStaplesCooking20,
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
			new(30, "$0 fold|folds the ingredients together in small portions, scraping the sides of the bowl clean.", "$0 fold|folds the ingredients together in small portions, scraping the sides of the bowl clean.", ExertionLevel.Stasis, 0),
			new(15, "$0 set|sets $p1 aside on the work surface.", "$0 scrape|scrapes the lumpy mixture out of the bowl.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 300.0, Material: "sugar loaf", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("300 grams of sugar loaf", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 80.0, Material: "honey", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("80 grams of honey", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueProgRecipeProduct(Prog: "ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_pulled_sugar_decoration_ribbon") { Compatibility = new("ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_pulled_sugar_decoration_ribbon", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition PreIndustrialFoodmakingMakeEarlyModernIntermediateIntermediateFishCatalogueStock() => new()
	{
		Metadata = new("Pre-Industrial Foodmaking/make EarlyModern Intermediate intermediate fish catalogue stock", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.PreIndustrialFoodCatalogue.cs:219", []),
		RequiredAnyEra = ["earlymodern"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "mince market cleaned fish",
		Category = "Market Cookery",
		Blurb = "Mince market cleaned fish from fish and salt. The filling or shape depends on the cook’s choice.",
		Action = "mincing market cleaned fish",
		ActiveCraftItemSdesc = "a batch of market cleaned fish in progress",
		Gate = CatalogueRecipeGates.KitchenStaplesCooking20,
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
			new(15, "$0 measure|measures out $i1 and $i2 beside $t1.", "$0 measure|measures out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
			new(30, "$0 chop|chops the ingredients fine and work|works them together with the flat of the blade.", "$0 chop|chops the ingredients fine and work|works them together with the flat of the blade.", ExertionLevel.Stasis, 0),
			new(15, "$0 scrape|scrapes $p1 into a bowl.", "$0 discard|discards a stringy, uneven mixture.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 420.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("420 grams of fish", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of salt", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Chopping Board", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Chopping Board tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueProgRecipeProduct(Prog: "ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_soaking_salt_cod_bundle") { Compatibility = new("ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_soaking_salt_cod_bundle", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition PreIndustrialFoodmakingMakeEarlyModernIntermediateIntermediateRiceCatalogueStock() => new()
	{
		Metadata = new("Pre-Industrial Foodmaking/make EarlyModern Intermediate intermediate rice catalogue stock", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.PreIndustrialFoodCatalogue.cs:219", []),
		RequiredAnyEra = ["earlymodern"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "mix market rice mixture",
		Category = "Market Cookery",
		Blurb = "Mix market rice mixture from rice and water. The filling or shape depends on the cook’s choice.",
		Action = "mixing market rice mixture",
		ActiveCraftItemSdesc = "a batch of market rice mixture in progress",
		Gate = CatalogueRecipeGates.KitchenStaplesCooking20,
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
			new(30, "$0 fold|folds the ingredients together in small portions, scraping the sides of the bowl clean.", "$0 fold|folds the ingredients together in small portions, scraping the sides of the bowl clean.", ExertionLevel.Stasis, 0),
			new(15, "$0 set|sets $p1 aside on the work surface.", "$0 scrape|scrapes the lumpy mixture out of the bowl.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 420.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("420 grams of rice", []), QualityWeight = 1 },
			new CatalogueLiquidRecipeInput(Liquid: "water", Litres: 0.185) { Compatibility = new("185 millilitres of water", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueProgRecipeProduct(Prog: "ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_sushi_vinegar_rice_cooling") { Compatibility = new("ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_sushi_vinegar_rice_cooling", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition PreIndustrialFoodmakingMakeEarlyModernIntermediateIntermediateEggCatalogueStock() => new()
	{
		Metadata = new("Pre-Industrial Foodmaking/make EarlyModern Intermediate intermediate egg catalogue stock", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.PreIndustrialFoodCatalogue.cs:219", []),
		RequiredAnyEra = ["earlymodern"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "mix market beaten egg mixture",
		Category = "Market Cookery",
		Blurb = "Mix market beaten egg mixture from egg and salt. The filling or shape depends on the cook’s choice.",
		Action = "mixing market beaten egg mixture",
		ActiveCraftItemSdesc = "a batch of market beaten egg mixture in progress",
		Gate = CatalogueRecipeGates.KitchenStaplesCooking20,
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
			new(30, "$0 fold|folds the ingredients together in small portions, scraping the sides of the bowl clean.", "$0 fold|folds the ingredients together in small portions, scraping the sides of the bowl clean.", ExertionLevel.Stasis, 0),
			new(15, "$0 set|sets $p1 aside on the work surface.", "$0 scrape|scrapes the lumpy mixture out of the bowl.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 420.0, Material: "egg", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("420 grams of egg", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "salt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of salt", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueProgRecipeProduct(Prog: "ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_ice_cream_custard_base") { Compatibility = new("ItemSeederPreIndustrialFood_EarlyModern_Intermediate_Intermediate_earlymodern_food_ice_cream_custard_base", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleArmourerSFieldRepairKit() => new()
	{
		Metadata = new("Repair Kits/assemble armourer\u2019s field repair kit", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_armourers_field_kit"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble armourer\u2019s field repair kit",
		Category = "Repair Kits",
		Blurb = "assemble an armourer\u2019s field repair kit",
		Action = "assembleing an armourer\u2019s field repair kit",
		ActiveCraftItemSdesc = "an in-progress armourer\u2019s field repair kit craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1950.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1950 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_armourers_field_kit", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an armourer\u2019s field repair kit (@medieval_repair_armourers_field_kit)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleBlacksmithSMetalRepairKit() => new()
	{
		Metadata = new("Repair Kits/assemble blacksmith\u2019s metal repair kit", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_blacksmith_metal_kit"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble blacksmith\u2019s metal repair kit",
		Category = "Repair Kits",
		Blurb = "assemble a blacksmith\u2019s metal repair kit",
		Action = "assembleing a blacksmith\u2019s metal repair kit",
		ActiveCraftItemSdesc = "an in-progress blacksmith\u2019s metal repair kit craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 2325.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2325 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_blacksmith_metal_kit", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a blacksmith\u2019s metal repair kit (@medieval_repair_blacksmith_metal_kit)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleBoneAndHornMendingRoll() => new()
	{
		Metadata = new("Repair Kits/assemble bone-and-horn mending roll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_bone_horn_mending_roll"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble bone-and-horn mending roll",
		Category = "Repair Kits",
		Blurb = "assemble a bone-and-horn mending roll",
		Action = "assembleing a bone-and-horn mending roll",
		ActiveCraftItemSdesc = "an in-progress bone-and-horn mending roll craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 510.0, Material: "bone", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("510 grams of bone", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_bone_horn_mending_roll", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bone-and-horn mending roll (@medieval_repair_bone_horn_mending_roll)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleClothMendingRoll() => new()
	{
		Metadata = new("Repair Kits/assemble cloth-mending roll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_cloth_mending_roll"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble cloth-mending roll",
		Category = "Repair Kits",
		Blurb = "assemble a cloth-mending roll",
		Action = "assembleing a cloth-mending roll",
		ActiveCraftItemSdesc = "an in-progress cloth-mending roll craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 360.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("360 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_cloth_mending_roll", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a cloth-mending roll (@medieval_repair_cloth_mending_roll)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleCompositeBowRepairRoll() => new()
	{
		Metadata = new("Repair Kits/assemble composite-bow repair roll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_composite_bow_repair_roll"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble composite-bow repair roll",
		Category = "Repair Kits",
		Blurb = "assemble a composite-bow repair roll",
		Action = "assembleing a composite-bow repair roll",
		ActiveCraftItemSdesc = "an in-progress composite-bow repair roll craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 938.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("938 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_composite_bow_repair_roll", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a composite-bow repair roll (@medieval_repair_composite_bow_repair_roll)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleDocumentRepairPouch() => new()
	{
		Metadata = new("Repair Kits/assemble document repair pouch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_document_repair_pouch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble document repair pouch",
		Category = "Repair Kits",
		Blurb = "assemble a document repair pouch",
		Action = "assembleing a document repair pouch",
		ActiveCraftItemSdesc = "an in-progress document repair pouch craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 270.0, Material: "parchment", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("270 grams of parchment", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_document_repair_pouch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a document repair pouch (@medieval_repair_document_repair_pouch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleFineCeramicMendingCase() => new()
	{
		Metadata = new("Repair Kits/assemble fine ceramic mending case", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_fine_ceramic_mending_case"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble fine ceramic mending case",
		Category = "Repair Kits",
		Blurb = "assemble a fine ceramic mending case",
		Action = "assembleing a fine ceramic mending case",
		ActiveCraftItemSdesc = "an in-progress fine ceramic mending case craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 788.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("788 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_fine_ceramic_mending_case", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fine ceramic mending case (@medieval_repair_fine_ceramic_mending_case)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleFineClothMendingCase() => new()
	{
		Metadata = new("Repair Kits/assemble fine cloth-mending case", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_fine_cloth_mending_case"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble fine cloth-mending case",
		Category = "Repair Kits",
		Blurb = "assemble a fine cloth-mending case",
		Action = "assembleing a fine cloth-mending case",
		ActiveCraftItemSdesc = "an in-progress fine cloth-mending case craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 420.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("420 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_fine_cloth_mending_case", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fine cloth-mending case (@medieval_repair_fine_cloth_mending_case)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleFineGlassMenderSCase() => new()
	{
		Metadata = new("Repair Kits/assemble fine glass-mender\u2019s case", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_fine_glass_menders_case"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble fine glass-mender\u2019s case",
		Category = "Repair Kits",
		Blurb = "assemble a fine glass-mender\u2019s case",
		Action = "assembleing a fine glass-mender\u2019s case",
		ActiveCraftItemSdesc = "an in-progress fine glass-mender\u2019s case craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1275.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1275 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_fine_glass_menders_case", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fine glass-mender\u2019s case (@medieval_repair_fine_glass_menders_case)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleFineHardOrganicRepairCase() => new()
	{
		Metadata = new("Repair Kits/assemble fine hard-organic repair case", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_fine_hard_organic_case"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble fine hard-organic repair case",
		Category = "Repair Kits",
		Blurb = "assemble a fine hard-organic repair case",
		Action = "assembleing a fine hard-organic repair case",
		ActiveCraftItemSdesc = "an in-progress fine hard-organic repair case craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 540.0, Material: "horn", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("540 grams of horn", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_fine_hard_organic_case", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fine hard-organic repair case (@medieval_repair_fine_hard_organic_case)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleFineLacquerRepairCase() => new()
	{
		Metadata = new("Repair Kits/assemble fine lacquer repair case", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_fine_lacquer_case"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble fine lacquer repair case",
		Category = "Repair Kits",
		Blurb = "assemble a fine lacquer repair case",
		Action = "assembleing a fine lacquer repair case",
		ActiveCraftItemSdesc = "an in-progress fine lacquer repair case craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 570.0, Material: "lacquer", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("570 grams of lacquer", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_fine_lacquer_case", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fine lacquer repair case (@medieval_repair_fine_lacquer_case)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleFineMetalToolRepairCase() => new()
	{
		Metadata = new("Repair Kits/assemble fine metal tool repair case", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_fine_metal_tool_case"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble fine metal tool repair case",
		Category = "Repair Kits",
		Blurb = "assemble a fine metal tool repair case",
		Action = "assembleing a fine metal tool repair case",
		ActiveCraftItemSdesc = "an in-progress fine metal tool repair case craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1575.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1575 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_fine_metal_tool_case", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fine metal tool repair case (@medieval_repair_fine_metal_tool_case)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleFineWeaponMendingCase() => new()
	{
		Metadata = new("Repair Kits/assemble fine weapon-mending case", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_fine_weapon_mending_case"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble fine weapon-mending case",
		Category = "Repair Kits",
		Blurb = "assemble a fine weapon-mending case",
		Action = "assembleing a fine weapon-mending case",
		ActiveCraftItemSdesc = "an in-progress fine weapon-mending case craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1575.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1575 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_fine_weapon_mending_case", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fine weapon-mending case (@medieval_repair_fine_weapon_mending_case)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleGlassMenderSRepairCase() => new()
	{
		Metadata = new("Repair Kits/assemble glass-mender\u2019s repair case", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_glass_menders_case"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble glass-mender\u2019s repair case",
		Category = "Repair Kits",
		Blurb = "assemble a glass-mender\u2019s repair case",
		Action = "assembleing a glass-mender\u2019s repair case",
		ActiveCraftItemSdesc = "an in-progress glass-mender\u2019s repair case craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1125.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1125 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_glass_menders_case", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a glass-mender\u2019s repair case (@medieval_repair_glass_menders_case)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleRoughGlassPatchingPouch() => new()
	{
		Metadata = new("Repair Kits/assemble rough glass patching pouch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_glass_poor_lead_patch_pouch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble rough glass patching pouch",
		Category = "Repair Kits",
		Blurb = "assemble a rough glass patching pouch",
		Action = "assembleing a rough glass patching pouch",
		ActiveCraftItemSdesc = "an in-progress rough glass patching pouch craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 638.0, Material: "lead", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("638 grams of lead", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_glass_poor_lead_patch_pouch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a rough glass patching pouch (@medieval_repair_glass_poor_lead_patch_pouch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleJoinerSFineRepairChest() => new()
	{
		Metadata = new("Repair Kits/assemble joiner\u2019s fine repair chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_joiner_repair_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble joiner\u2019s fine repair chest",
		Category = "Repair Kits",
		Blurb = "assemble a joiner\u2019s fine repair chest",
		Action = "assembleing a joiner\u2019s fine repair chest",
		ActiveCraftItemSdesc = "an in-progress joiner\u2019s fine repair chest craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 4650.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4650 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_joiner_repair_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a joiner\u2019s fine repair chest (@medieval_repair_joiner_repair_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleLacquerwareRepairBox() => new()
	{
		Metadata = new("Repair Kits/assemble lacquerware repair box", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_lacquer_patch_box"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble lacquerware repair box",
		Category = "Repair Kits",
		Blurb = "assemble a lacquerware repair box",
		Action = "assembleing a lacquerware repair box",
		ActiveCraftItemSdesc = "an in-progress lacquerware repair box craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 510.0, Material: "lacquer", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("510 grams of lacquer", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_lacquer_patch_box", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a lacquerware repair box (@medieval_repair_lacquer_patch_box)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleLeatherRepairRoll() => new()
	{
		Metadata = new("Repair Kits/assemble leather repair roll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_leather_repair_roll"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble leather repair roll",
		Category = "Repair Kits",
		Blurb = "assemble a leather repair roll",
		Action = "assembleing a leather repair roll",
		ActiveCraftItemSdesc = "an in-progress leather repair roll craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 825.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("825 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_leather_repair_roll", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a leather repair roll (@medieval_repair_leather_repair_roll)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleMasterBowyerSRepairCase() => new()
	{
		Metadata = new("Repair Kits/assemble master bowyer\u2019s repair case", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_master_bowyer_repair_case"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble master bowyer\u2019s repair case",
		Category = "Repair Kits",
		Blurb = "assemble a master bowyer\u2019s repair case",
		Action = "assembleing a master bowyer\u2019s repair case",
		ActiveCraftItemSdesc = "an in-progress master bowyer\u2019s repair case craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1125.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1125 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_master_bowyer_repair_case", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a master bowyer\u2019s repair case (@medieval_repair_master_bowyer_repair_case)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleMetalToolRepairRoll() => new()
	{
		Metadata = new("Repair Kits/assemble metal tool repair roll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_metal_tool_repair_roll"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble metal tool repair roll",
		Category = "Repair Kits",
		Blurb = "assemble a metal tool repair roll",
		Action = "assembleing a metal tool repair roll",
		ActiveCraftItemSdesc = "an in-progress metal tool repair roll craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1350.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1350 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_metal_tool_repair_roll", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a metal tool repair roll (@medieval_repair_metal_tool_repair_roll)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssemblePoorPaperPatchPacket() => new()
	{
		Metadata = new("Repair Kits/assemble poor paper patch packet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_poor_paper_patch_packet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble poor paper patch packet",
		Category = "Repair Kits",
		Blurb = "assemble a poor paper patch packet",
		Action = "assembleing a poor paper patch packet",
		ActiveCraftItemSdesc = "an in-progress poor paper patch packet craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 120.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("120 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_poor_paper_patch_packet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a poor paper patch packet (@medieval_repair_poor_paper_patch_packet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssemblePotMenderSCeramicRepairPouch() => new()
	{
		Metadata = new("Repair Kits/assemble pot-mender\u2019s ceramic repair pouch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_pot_menders_pouch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble pot-mender\u2019s ceramic repair pouch",
		Category = "Repair Kits",
		Blurb = "assemble a pot-mender\u2019s ceramic repair pouch",
		Action = "assembleing a pot-mender\u2019s ceramic repair pouch",
		ActiveCraftItemSdesc = "an in-progress pot-mender\u2019s ceramic repair pouch craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 675.0, Material: "ceramic", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("675 grams of ceramic", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_pot_menders_pouch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pot-mender\u2019s ceramic repair pouch (@medieval_repair_pot_menders_pouch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleRopeSplicingRepairPouch() => new()
	{
		Metadata = new("Repair Kits/assemble rope-splicing repair pouch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_rope_splicing_pouch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble rope-splicing repair pouch",
		Category = "Repair Kits",
		Blurb = "assemble a rope-splicing repair pouch",
		Action = "assembleing a rope-splicing repair pouch",
		ActiveCraftItemSdesc = "an in-progress rope-splicing repair pouch craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 540.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("540 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_rope_splicing_pouch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a rope-splicing repair pouch (@medieval_repair_rope_splicing_pouch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleRoughClothMendingPouch() => new()
	{
		Metadata = new("Repair Kits/assemble rough cloth-mending pouch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_rough_cloth_mending_pouch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble rough cloth-mending pouch",
		Category = "Repair Kits",
		Blurb = "assemble a rough cloth-mending pouch",
		Action = "assembleing a rough cloth-mending pouch",
		ActiveCraftItemSdesc = "an in-progress rough cloth-mending pouch craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.VeryEasy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 240.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("240 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_rough_cloth_mending_pouch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a rough cloth-mending pouch (@medieval_repair_rough_cloth_mending_pouch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleRoughCompositeBowRepairPouch() => new()
	{
		Metadata = new("Repair Kits/assemble rough composite-bow repair pouch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_rough_composite_bow_pouch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble rough composite-bow repair pouch",
		Category = "Repair Kits",
		Blurb = "assemble a rough composite-bow repair pouch",
		Action = "assembleing a rough composite-bow repair pouch",
		ActiveCraftItemSdesc = "an in-progress rough composite-bow repair pouch craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.VeryEasy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 390.0, Material: "sinew", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("390 grams of sinew", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_rough_composite_bow_pouch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a rough composite-bow repair pouch (@medieval_repair_rough_composite_bow_pouch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleRoughLeatherRepairPouch() => new()
	{
		Metadata = new("Repair Kits/assemble rough leather repair pouch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_rough_leather_repair_pouch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble rough leather repair pouch",
		Category = "Repair Kits",
		Blurb = "assemble a rough leather repair pouch",
		Action = "assembleing a rough leather repair pouch",
		ActiveCraftItemSdesc = "an in-progress rough leather repair pouch craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.VeryEasy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 465.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("465 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_rough_leather_repair_pouch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a rough leather repair pouch (@medieval_repair_rough_leather_repair_pouch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleSaddlerSLeatherRepairCase() => new()
	{
		Metadata = new("Repair Kits/assemble saddler\u2019s leather repair case", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_saddler_leather_case"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble saddler\u2019s leather repair case",
		Category = "Repair Kits",
		Blurb = "assemble a saddler\u2019s leather repair case",
		Action = "assembleing a saddler\u2019s leather repair case",
		ActiveCraftItemSdesc = "an in-progress saddler\u2019s leather repair case craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1088.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1088 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_saddler_leather_case", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a saddler\u2019s leather repair case (@medieval_repair_saddler_leather_case)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleScriptoriumRepairCase() => new()
	{
		Metadata = new("Repair Kits/assemble scriptorium repair case", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_scriptorium_repair_case"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble scriptorium repair case",
		Category = "Repair Kits",
		Blurb = "assemble a scriptorium repair case",
		Action = "assembleing a scriptorium repair case",
		ActiveCraftItemSdesc = "an in-progress scriptorium repair case craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 390.0, Material: "parchment", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("390 grams of parchment", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_scriptorium_repair_case", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a scriptorium repair case (@medieval_repair_scriptorium_repair_case)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleShipwrightSCordageRepairCase() => new()
	{
		Metadata = new("Repair Kits/assemble shipwright\u2019s cordage repair case", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_shipwright_cordage_case"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble shipwright\u2019s cordage repair case",
		Category = "Repair Kits",
		Blurb = "assemble a shipwright\u2019s cordage repair case",
		Action = "assembleing a shipwright\u2019s cordage repair case",
		ActiveCraftItemSdesc = "an in-progress shipwright\u2019s cordage repair case craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1125.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1125 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_shipwright_cordage_case", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a shipwright\u2019s cordage repair case (@medieval_repair_shipwright_cordage_case)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleSimpleWoodRepairPouch() => new()
	{
		Metadata = new("Repair Kits/assemble simple wood-repair pouch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_simple_wood_repair_pouch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble simple wood-repair pouch",
		Category = "Repair Kits",
		Blurb = "assemble a simple wood-repair pouch",
		Action = "assembleing a simple wood-repair pouch",
		ActiveCraftItemSdesc = "an in-progress simple wood-repair pouch craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.VeryEasy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 525.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("525 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_simple_wood_repair_pouch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a simple wood-repair pouch (@medieval_repair_simple_wood_repair_pouch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleStoneMasonSPatchKit() => new()
	{
		Metadata = new("Repair Kits/assemble stone mason\u2019s patch kit", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_stone_mason_patch_kit"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble stone mason\u2019s patch kit",
		Category = "Repair Kits",
		Blurb = "assemble a stone mason\u2019s patch kit",
		Action = "assembleing a stone mason\u2019s patch kit",
		ActiveCraftItemSdesc = "an in-progress stone mason\u2019s patch kit craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1950.0, Material: "stone", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1950 grams of stone", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_stone_mason_patch_kit", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a stone mason\u2019s patch kit (@medieval_repair_stone_mason_patch_kit)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleWeaponMendingRepairRoll() => new()
	{
		Metadata = new("Repair Kits/assemble weapon-mending repair roll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_weapon_mending_roll"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble weapon-mending repair roll",
		Category = "Repair Kits",
		Blurb = "assemble a weapon-mending repair roll",
		Action = "assembleing a weapon-mending repair roll",
		ActiveCraftItemSdesc = "an in-progress weapon-mending repair roll craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1275.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1275 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_weapon_mending_roll", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a weapon-mending repair roll (@medieval_repair_weapon_mending_roll)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition RepairKitsAssembleWoodworkerSRepairBox() => new()
	{
		Metadata = new("Repair Kits/assemble woodworker\u2019s repair box", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_repair_woodworker_repair_box"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble woodworker\u2019s repair box",
		Category = "Repair Kits",
		Blurb = "assemble a woodworker\u2019s repair box",
		Action = "assembleing a woodworker\u2019s repair box",
		ActiveCraftItemSdesc = "an in-progress woodworker\u2019s repair box craft",
		Gate = CatalogueRecipeGates.MedievalRepairCraftingCarpentry10,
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
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1800.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1800 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_repair_woodworker_repair_box", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a woodworker\u2019s repair box (@medieval_repair_woodworker_repair_box)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareCedarDocumentCabinet() => new()
	{
		Metadata = new("Residual Stock/prepare cedar document cabinet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_abbasid_cedar_document_cabinet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare cedar document cabinet",
		Category = "Household Joinery",
		Blurb = "Prepare a cedar document cabinet.",
		Action = "preparing a cedar document cabinet",
		ActiveCraftItemSdesc = "an in-progress cedar document cabinet craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCarpentry10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 11250.0, Material: "cedar", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("11250 grams of cedar", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_abbasid_cedar_document_cabinet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a cedar document cabinet (@medieval_abbasid_cedar_document_cabinet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBoxwoodPenCase() => new()
	{
		Metadata = new("Residual Stock/prepare boxwood pen case", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_abbasid_reed_pen_case"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare boxwood pen case",
		Category = "Household Joinery",
		Blurb = "Prepare a boxwood pen case.",
		Action = "preparing a boxwood pen case",
		ActiveCraftItemSdesc = "an in-progress boxwood pen case craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCarpentry10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts out the rough shape and pare|pares the edges smooth.", "$0 cut|cuts out the rough shape and pare|pares the edges smooth.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 90.0, Material: "boxwood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("90 grams of boxwood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Fine Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Fine Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_abbasid_reed_pen_case", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a boxwood pen case (@medieval_abbasid_reed_pen_case)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareAmberBeadNecklace() => new()
	{
		Metadata = new("Residual Stock/prepare amber bead necklace", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_amber_bead_necklace"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare amber bead necklace",
		Category = "Household Ornaments",
		Blurb = "Prepare an amber bead necklace.",
		Action = "preparing an amber bead necklace",
		ActiveCraftItemSdesc = "an in-progress amber bead necklace craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingGemcraft10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 drill|drills each bead and string|strings the beads in order.", "$0 drill|drills each bead and string|strings the beads in order.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 53.0, Material: "amber", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("53 grams of amber", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Bow Drill", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Bow Drill tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Pliers", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Pliers tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_amber_bead_necklace", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an amber bead necklace (@medieval_amber_bead_necklace)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareCarvedCedarSpiceCabinet() => new()
	{
		Metadata = new("Residual Stock/prepare carved cedar spice cabinet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_andalusian_carved_cedar_spice_cabinet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare carved cedar spice cabinet",
		Category = "Household Joinery",
		Blurb = "Prepare a carved cedar spice cabinet.",
		Action = "preparing a carved cedar spice cabinet",
		ActiveCraftItemSdesc = "an in-progress carved cedar spice cabinet craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCarpentry10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 5850.0, Material: "cedar", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5850 grams of cedar", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_andalusian_carved_cedar_spice_cabinet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a carved cedar spice cabinet (@medieval_andalusian_carved_cedar_spice_cabinet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareEmbroideredSilkPurse() => new()
	{
		Metadata = new("Residual Stock/prepare embroidered silk purse", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_andalusian_embroidered_silk_purse"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare embroidered silk purse",
		Category = "Household Sewing",
		Blurb = "Prepare an embroidered silk purse.",
		Action = "preparing an embroidered silk purse",
		ActiveCraftItemSdesc = "an in-progress embroidered silk purse craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingTailoring10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 fold|folds the cut cloth over and stitch|stitches the sides and opening.", "$0 fold|folds the cut cloth over and stitch|stitches the sides and opening.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 41.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("41 grams of silk", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_andalusian_embroidered_silk_purse", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an embroidered silk purse (@medieval_andalusian_embroidered_silk_purse)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBronzeFittedHouseholdChest() => new()
	{
		Metadata = new("Residual Stock/prepare bronze-fitted household chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_anglo_danish_bronze_fitted_household_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bronze-fitted household chest",
		Category = "Household Joinery",
		Blurb = "Prepare a bronze-fitted household chest.",
		Action = "preparing a bronze-fitted household chest",
		ActiveCraftItemSdesc = "an in-progress bronze-fitted household chest craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCarpentry10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 17250.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("17250 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_anglo_danish_bronze_fitted_household_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze-fitted household chest (@medieval_anglo_danish_bronze_fitted_household_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBronzeFittedKeyPouch() => new()
	{
		Metadata = new("Residual Stock/prepare bronze-fitted key pouch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_anglo_danish_bronze_fitted_key_pouch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bronze-fitted key pouch",
		Category = "Household Leatherwork",
		Blurb = "Prepare a bronze-fitted key pouch.",
		Action = "preparing a bronze-fitted key pouch",
		ActiveCraftItemSdesc = "an in-progress bronze-fitted key pouch craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingLeathermaking10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 pierce|pierces the edges of the cut hide and stitch|stitches the joins.", "$0 pierce|pierces the edges of the cut hide and stitch|stitches the joins.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 109.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("109 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_anglo_danish_bronze_fitted_key_pouch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze-fitted key pouch (@medieval_anglo_danish_bronze_fitted_key_pouch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePanelledWalnutSideboard() => new()
	{
		Metadata = new("Residual Stock/prepare panelled walnut sideboard", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_anglo_norman_panelled_walnut_sideboard"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare panelled walnut sideboard",
		Category = "Household Joinery",
		Blurb = "Prepare a panelled walnut sideboard.",
		Action = "preparing a panelled walnut sideboard",
		ActiveCraftItemSdesc = "an in-progress panelled walnut sideboard craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCarpentry10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 18000.0, Material: "walnut", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("18000 grams of walnut", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_anglo_norman_panelled_walnut_sideboard", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a panelled walnut sideboard (@medieval_anglo_norman_panelled_walnut_sideboard)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareAnkleLeatherBoots() => new()
	{
		Metadata = new("Residual Stock/prepare ankle leather boots", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_ankle_leather_boots", "item:medieval_industry_stock_sewing_thread"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "stitch a pair of turnshoes with ankle ties",
		Category = "Shoes and Pattens",
		Blurb = "Stitch a pair of turnshoes with ankle ties using leather, a spool of sewing thread and beeswax.",
		Action = "stitching a pair of turnshoes with ankle ties",
		ActiveCraftItemSdesc = "an unfinished pair of turnshoes with ankle ties",
		Gate = CatalogueRecipeGates.ShoesAndPattensLeathermaking20,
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
			new(15, "$0 set|sets out $i1, $i2 and $i3 beside $t1, $t2 and $t3.", "$0 set|sets out $i1, $i2 and $i3 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(55, "$0 close|closes the uppers over a pair of lasts and stitch|stitches on the soles.", "$0 close|closes the uppers over a pair of lasts and stitch|stitches on the soles.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 702.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("702 grams of leather", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "beeswax", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of beeswax", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Leather Creaser", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Leather Creaser tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_ankle_leather_boots", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pair of turnshoes with ankle ties (@medieval_ankle_leather_boots)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBronzeAnnularBrooch() => new()
	{
		Metadata = new("Residual Stock/prepare bronze annular brooch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_annular_bronze_brooch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "form a bronze annular brooch",
		Category = "Household Metalwork",
		Blurb = "Form a bronze annular brooch using bronze.",
		Action = "forming a bronze annular brooch",
		ActiveCraftItemSdesc = "an unfinished bronze annular brooch",
		Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing20,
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
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 mark|marks the metal, work|works it to shape and smooth|smooths each edge with light blows.", "$0 mark|marks the metal, work|works it to shape and smooth|smooths each edge with light blows.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 49.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("49 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_annular_bronze_brooch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze annular brooch (@medieval_annular_bronze_brooch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourApprenticeSCanvasApron() => new()
	{
		Metadata = new("Residual Stock/prepare $colour apprentice's canvas apron", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_apprentice_canvas_apron"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew an apprentice's canvas apron",
		Category = "Dressmaking",
		Blurb = "Sew an apprentice's canvas apron using canvas.",
		Action = "sewing an apprentice's canvas apron",
		ActiveCraftItemSdesc = "an unfinished apprentice's canvas apron",
		Gate = CatalogueRecipeGates.DressmakingTailoring10,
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
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 gather|gathers the top of the cloth into a band and stitch|stitches ties at both ends.", "$0 gather|gathers the top of the cloth into a band and stitch|stitches ties at both ends.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 238.0, Material: "canvas", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("238 grams of canvas", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_apprentice_canvas_apron", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour apprentice's canvas apron (@medieval_apprentice_canvas_apron)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourApprenticeSLinenCap() => new()
	{
		Metadata = new("Residual Stock/prepare $colour apprentice's linen cap", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_apprentice_linen_cap"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew an apprentice's linen cap",
		Category = "Caps and Hoods",
		Blurb = "Sew an apprentice's linen cap using linen.",
		Action = "sewing an apprentice's linen cap",
		ActiveCraftItemSdesc = "an unfinished apprentice's linen cap",
		Gate = CatalogueRecipeGates.CapsAndHoodsTailoring10,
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
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 pin|pins the cut fabric to shape and work|works a narrow hem along the lower edge.", "$0 pin|pins the cut fabric to shape and work|works a narrow hem along the lower edge.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 59.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("59 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_apprentice_linen_cap", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour apprentice's linen cap (@medieval_apprentice_linen_cap)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareShortColourApprenticeSTunic() => new()
	{
		Metadata = new("Residual Stock/prepare short $colour apprentice's tunic", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_apprentice_work_tunic", "item:medieval_industry_stock_sewing_thread"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor a short apprentice's tunic",
		Category = "Dressmaking",
		Blurb = "Tailor a short apprentice's tunic using wool and a spool of sewing thread.",
		Action = "tailoring a short apprentice's tunic",
		ActiveCraftItemSdesc = "an unfinished short apprentice's tunic",
		Gate = CatalogueRecipeGates.DressmakingTailoring10,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 475.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("475 grams of wool", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_apprentice_work_tunic", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a short $colour apprentice's tunic (@medieval_apprentice_work_tunic)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourLinenBarbetteVeil() => new()
	{
		Metadata = new("Residual Stock/prepare $colour linen barbette veil", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_barbette_veil"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare $colour linen barbette veil",
		Category = "Dressmaking",
		Blurb = "Prepare a $colour linen barbette veil.",
		Action = "preparing a $colour linen barbette veil",
		ActiveCraftItemSdesc = "an in-progress $colour linen barbette veil craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingTailoring10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 113.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("113 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_barbette_veil", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour linen barbette veil (@medieval_barbette_veil)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNeatColourBazaarJubba() => new()
	{
		Metadata = new("Residual Stock/prepare neat $colour bazaar jubba", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_bazaar_merchant_jubba"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare neat $colour bazaar jubba",
		Category = "Dressmaking",
		Blurb = "Prepare a neat $colour bazaar jubba.",
		Action = "preparing a neat $colour bazaar jubba",
		ActiveCraftItemSdesc = "an in-progress neat $colour bazaar jubba craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingTailoring10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 615.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("615 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_bazaar_merchant_jubba", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a neat $colour bazaar jubba (@medieval_bazaar_merchant_jubba)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBoneHairpin() => new()
	{
		Metadata = new("Residual Stock/prepare bone hairpin", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_bone_hairpin"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bone hairpin",
		Category = "Carved Smallwares",
		Blurb = "Prepare a bone hairpin.",
		Action = "preparing a bone hairpin",
		ActiveCraftItemSdesc = "an in-progress bone hairpin craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingScrimshawing10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 rough|roughs out the shape and trim|trims the edges before polishing.", "$0 rough|roughs out the shape and trim|trims the edges before polishing.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 9.0, Material: "bone", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("9 grams of bone", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Fine Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Fine Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Bow Drill", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Bow Drill tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_bone_hairpin", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bone hairpin (@medieval_bone_hairpin)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBroadBrimColourFeltTravelHat() => new()
	{
		Metadata = new("Residual Stock/prepare broad-brim $colour felt travel hat", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_broad_brim_felt_hat"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a broad-brim felt travel hat",
		Category = "Caps and Hoods",
		Blurb = "Sew a broad-brim felt travel hat using felt.",
		Action = "sewing a broad-brim felt travel hat",
		ActiveCraftItemSdesc = "an unfinished broad-brim felt travel hat",
		Gate = CatalogueRecipeGates.CapsAndHoodsTailoring10,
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
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 pin|pins the cut fabric to shape and work|works a narrow hem along the lower edge.", "$0 pin|pins the cut fabric to shape and work|works a narrow hem along the lower edge.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 205.0, Material: "felt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("205 grams of felt", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_broad_brim_felt_hat", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a broad-brim $colour felt travel hat (@medieval_broad_brim_felt_hat)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};
}
