#nullable enable

using MudSharp.Body;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.RPG.Checks;

namespace DatabaseSeeder.Seeders;

public static partial class Recipes07Stock
{
	public static CatalogueRecipeDefinition ResidualStockPrepareJelliedRaisedGamePie() => new()
	{
		Metadata = new("Residual Stock/prepare jellied raised game pie", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_raised_game_pie_with_jelly"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare jellied raised game pie",
		Category = "Baking",
		Blurb = "Prepare a jellied raised game pie.",
		Action = "preparing a jellied raised game pie",
		ActiveCraftItemSdesc = "an in-progress jellied raised game pie craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingBaking10,
		CheckTraitChoices = ["Baking", "Cooking"],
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
			new(45, "$0 seal|seals the pastry around the filling and bake|bakes it until golden.", "$0 seal|seals the pastry around the filling and bake|bakes it until golden.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 675.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("675 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_raised_game_pie_with_jelly", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a jellied raised game pie (@medieval_food_raised_game_pie_with_jelly)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareRaisedMeatCoffin() => new()
	{
		Metadata = new("Residual Stock/prepare raised meat coffin", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_raised_meat_coffin"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare raised meat coffin",
		Category = "Baking",
		Blurb = "Prepare a raised meat coffin.",
		Action = "preparing a raised meat coffin",
		ActiveCraftItemSdesc = "an in-progress raised meat coffin craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingBaking10,
		CheckTraitChoices = ["Baking", "Cooking"],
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
			new(45, "$0 seal|seals the pastry around the filling and bake|bakes it until golden.", "$0 seal|seals the pastry around the filling and bake|bakes it until golden.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 750.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("750 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_raised_meat_coffin", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a raised meat coffin (@medieval_food_raised_meat_coffin)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareUnbakedRaisedPieCoffin() => new()
	{
		Metadata = new("Residual Stock/prepare unbaked raised pie coffin", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_raw_raised_pie_coffin"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare unbaked raised pie coffin",
		Category = "Baking",
		Blurb = "Prepare an unbaked raised pie coffin.",
		Action = "preparing an unbaked raised pie coffin",
		ActiveCraftItemSdesc = "an in-progress unbaked raised pie coffin craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingBaking10,
		CheckTraitChoices = ["Baking", "Cooking"],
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
			new(45, "$0 roll|rolls out the pastry and pinch|pinches the edges into shape.", "$0 roll|rolls out the pastry and pinch|pinches the edges into shape.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 375.0, Material: "dough", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("375 grams of dough", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Rolling Pin", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Rolling Pin tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_raw_raised_pie_coffin", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an unbaked raised pie coffin (@medieval_food_raw_raised_pie_coffin)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareRoseScentedAlmondConfection() => new()
	{
		Metadata = new("Residual Stock/prepare rose-scented almond confection", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_rosewater_almond_launde"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare rose-scented almond confection",
		Category = "Confectionery",
		Blurb = "Prepare a rose-scented almond confection.",
		Action = "preparing a rose-scented almond confection",
		ActiveCraftItemSdesc = "an in-progress rose-scented almond confection craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(45, "$0 stir|stirs the mixture over the heat and shape|shapes it as it cools.", "$0 stir|stirs the mixture over the heat and shape|shapes it as it cools.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 135.0, Material: "food", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("135 grams of food", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_rosewater_almond_launde", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a rose-scented almond confection (@medieval_food_rosewater_almond_launde)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareRoseScentedLauzinajRoll() => new()
	{
		Metadata = new("Residual Stock/prepare rose-scented lauzinaj roll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_rose_lauzinaj_roll"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare rose-scented lauzinaj roll",
		Category = "Confectionery",
		Blurb = "Prepare a rose-scented lauzinaj roll.",
		Action = "preparing a rose-scented lauzinaj roll",
		ActiveCraftItemSdesc = "an in-progress rose-scented lauzinaj roll craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(45, "$0 stir|stirs the mixture over the heat and shape|shapes it as it cools.", "$0 stir|stirs the mixture over the heat and shape|shapes it as it cools.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 165.0, Material: "food", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("165 grams of food", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_rose_lauzinaj_roll", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a rose-scented lauzinaj roll (@medieval_food_rose_lauzinaj_roll)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareRoseSugarPreserveTablet() => new()
	{
		Metadata = new("Residual Stock/prepare rose sugar preserve tablet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_rose_sugar_preserve_tablet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare rose sugar preserve tablet",
		Category = "Confectionery",
		Blurb = "Prepare a rose sugar preserve tablet.",
		Action = "preparing a rose sugar preserve tablet",
		ActiveCraftItemSdesc = "an in-progress rose sugar preserve tablet craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(45, "$0 stir|stirs the mixture over the heat and shape|shapes it as it cools.", "$0 stir|stirs the mixture over the heat and shape|shapes it as it cools.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 90.0, Material: "food", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("90 grams of food", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_rose_sugar_preserve_tablet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a rose sugar preserve tablet (@medieval_food_rose_sugar_preserve_tablet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareRoyalAromaticLeafSweet() => new()
	{
		Metadata = new("Residual Stock/prepare royal aromatic leaf sweet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_royal_betel_spice_sweet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare royal aromatic leaf sweet",
		Category = "Food Preparation",
		Blurb = "Prepare a royal aromatic leaf sweet.",
		Action = "preparing a royal aromatic leaf sweet",
		ActiveCraftItemSdesc = "an in-progress royal aromatic leaf sweet craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 trim|trims the food and arrange|arranges the portions for serving.", "$0 trim|trims the food and arrange|arranges the portions for serving.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 60.0, Material: "vegetable", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("60 grams of vegetable", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Cooking Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Cooking Knife tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Chopping Board", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Chopping Board tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_royal_betel_spice_sweet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a royal aromatic leaf sweet (@medieval_food_royal_betel_spice_sweet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareRoyalChickenTharid() => new()
	{
		Metadata = new("Residual Stock/prepare royal chicken tharid", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_royal_chicken_tharid"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare royal chicken tharid",
		Category = "Cookery",
		Blurb = "Prepare a royal chicken tharid.",
		Action = "preparing a royal chicken tharid",
		ActiveCraftItemSdesc = "an in-progress royal chicken tharid craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 675.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("675 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_royal_chicken_tharid", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a royal chicken tharid (@medieval_food_royal_chicken_tharid)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareRoyalPorcupineMeatball() => new()
	{
		Metadata = new("Residual Stock/prepare royal porcupine meatball", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_royal_filled_porcupine_meatball"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare royal porcupine meatball",
		Category = "Cookery",
		Blurb = "Prepare a royal porcupine meatball.",
		Action = "preparing a royal porcupine meatball",
		ActiveCraftItemSdesc = "an in-progress royal porcupine meatball craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 tend|tends the fire and baste|bastes the roast as it cooks.", "$0 tend|tends the fire and baste|bastes the roast as it cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 375.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("375 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Roasting Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Roasting Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_royal_filled_porcupine_meatball", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a royal porcupine meatball (@medieval_food_royal_filled_porcupine_meatball)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareHeraldicSugarSubtlety() => new()
	{
		Metadata = new("Residual Stock/prepare heraldic sugar subtlety", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_royal_heraldic_subtlety"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare heraldic sugar subtlety",
		Category = "Confectionery",
		Blurb = "Prepare a heraldic sugar subtlety.",
		Action = "preparing a heraldic sugar subtlety",
		ActiveCraftItemSdesc = "an in-progress heraldic sugar subtlety craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(45, "$0 stir|stirs the mixture over the heat and shape|shapes it as it cools.", "$0 stir|stirs the mixture over the heat and shape|shapes it as it cools.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 375.0, Material: "honey", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("375 grams of honey", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_royal_heraldic_subtlety", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a heraldic sugar subtlety (@medieval_food_royal_heraldic_subtlety)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSnowChilledPalaceSweet() => new()
	{
		Metadata = new("Residual Stock/prepare snow-chilled palace sweet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_royal_snow_cooling_sweet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare snow-chilled palace sweet",
		Category = "Food Preparation",
		Blurb = "Prepare a snow-chilled palace sweet.",
		Action = "preparing a snow-chilled palace sweet",
		ActiveCraftItemSdesc = "an in-progress snow-chilled palace sweet craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1.", "$0 prepare|prepares $i1 for work with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 mix|mixes the ingredients and divide|divides the mixture into portions.", "$0 mix|mixes the ingredients and divide|divides the mixture into portions.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 225.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("225 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_royal_snow_cooling_sweet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a snow-chilled palace sweet (@medieval_food_royal_snow_cooling_sweet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareRoyalMedievalKhichri() => new()
	{
		Metadata = new("Residual Stock/prepare royal medieval khichri", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_royal_spiced_khichri"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare royal medieval khichri",
		Category = "Cookery",
		Blurb = "Prepare a royal medieval khichri.",
		Action = "preparing a royal medieval khichri",
		ActiveCraftItemSdesc = "an in-progress royal medieval khichri craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 488.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("488 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_royal_spiced_khichri", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a royal medieval khichri (@medieval_food_royal_spiced_khichri)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSaffronedFrumentyWithMeat() => new()
	{
		Metadata = new("Residual Stock/prepare saffroned frumenty with meat", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_saffroned_frumenty_with_meat"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare saffroned frumenty with meat",
		Category = "Cookery",
		Blurb = "Prepare saffroned frumenty with meat.",
		Action = "preparing saffroned frumenty with meat",
		ActiveCraftItemSdesc = "an in-progress saffroned frumenty with meat craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 413.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("413 grams of wheat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_saffroned_frumenty_with_meat", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x saffroned frumenty with meat (@medieval_food_saffroned_frumenty_with_meat)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSaffronedCheeseTart() => new()
	{
		Metadata = new("Residual Stock/prepare saffroned cheese tart", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_saffron_cheese_tart"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare saffroned cheese tart",
		Category = "Baking",
		Blurb = "Prepare a saffroned cheese tart.",
		Action = "preparing a saffroned cheese tart",
		ActiveCraftItemSdesc = "an in-progress saffroned cheese tart craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingBaking10,
		CheckTraitChoices = ["Baking", "Cooking"],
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
			new(45, "$0 line|lines the dish with pastry and bake|bakes it with its filling.", "$0 line|lines the dish with pastry and bake|bakes it with its filling.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 375.0, Material: "cheese", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("375 grams of cheese", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_saffron_cheese_tart", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a saffroned cheese tart (@medieval_food_saffron_cheese_tart)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSaffronMilkRiceCake() => new()
	{
		Metadata = new("Residual Stock/prepare saffron milk-rice cake", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_saffron_milk_rice_cake"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare saffron milk-rice cake",
		Category = "Cookery",
		Blurb = "Prepare a saffron milk-rice cake.",
		Action = "preparing a saffron milk-rice cake",
		ActiveCraftItemSdesc = "an in-progress saffron milk-rice cake craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 338.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("338 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_saffron_milk_rice_cake", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a saffron milk-rice cake (@medieval_food_saffron_milk_rice_cake)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSahelianArmyMilletMeatCake() => new()
	{
		Metadata = new("Residual Stock/prepare Sahelian army millet-meat cake", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sahelian_army_millet_meat_cake"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Sahelian army millet-meat cake",
		Category = "Cookery",
		Blurb = "Prepare a Sahelian army millet-meat cake.",
		Action = "preparing a Sahelian army millet-meat cake",
		ActiveCraftItemSdesc = "an in-progress Sahelian army millet-meat cake craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 263.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("263 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sahelian_army_millet_meat_cake", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Sahelian army millet-meat cake (@medieval_food_sahelian_army_millet_meat_cake)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSahelCourtMilletCouscous() => new()
	{
		Metadata = new("Residual Stock/prepare Sahel court millet couscous", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sahel_court_millet_couscous"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Sahel court millet couscous",
		Category = "Cookery",
		Blurb = "Prepare a Sahel court millet couscous.",
		Action = "preparing a Sahel court millet couscous",
		ActiveCraftItemSdesc = "an in-progress Sahel court millet couscous craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 600.0, Material: "millet", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("600 grams of millet", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sahel_court_millet_couscous", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Sahel court millet couscous (@medieval_food_sahel_court_millet_couscous)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareHoneyedSahelMilletMound() => new()
	{
		Metadata = new("Residual Stock/prepare honeyed Sahel millet mound", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sahel_honey_millet_feast_mound"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare honeyed Sahel millet mound",
		Category = "Cookery",
		Blurb = "Prepare a honeyed Sahel millet mound.",
		Action = "preparing a honeyed Sahel millet mound",
		ActiveCraftItemSdesc = "an in-progress honeyed Sahel millet mound craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 525.0, Material: "millet", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("525 grams of millet", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sahel_honey_millet_feast_mound", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a honeyed Sahel millet mound (@medieval_food_sahel_honey_millet_feast_mound)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSahelMarketMeatRicePaste() => new()
	{
		Metadata = new("Residual Stock/prepare Sahel market meat-rice paste", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sahel_market_meat_rice_paste"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Sahel market meat-rice paste",
		Category = "Food Preparation",
		Blurb = "Prepare a Sahel market meat-rice paste.",
		Action = "preparing a Sahel market meat-rice paste",
		ActiveCraftItemSdesc = "an in-progress Sahel market meat-rice paste craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1.", "$0 prepare|prepares $i1 for work with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 mix|mixes the ingredients and divide|divides the mixture into portions.", "$0 mix|mixes the ingredients and divide|divides the mixture into portions.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 338.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("338 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sahel_market_meat_rice_paste", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Sahel market meat-rice paste (@medieval_food_sahel_market_meat_rice_paste)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSpicedRoyalMeatPowder() => new()
	{
		Metadata = new("Residual Stock/prepare spiced royal meat powder", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sahel_royal_roasted_meat_powder"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare spiced royal meat powder",
		Category = "Cookery",
		Blurb = "Prepare a spiced royal meat powder.",
		Action = "preparing a spiced royal meat powder",
		ActiveCraftItemSdesc = "an in-progress spiced royal meat powder craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 135.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("135 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sahel_royal_roasted_meat_powder", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a spiced royal meat powder (@medieval_food_sahel_royal_roasted_meat_powder)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSahelSourMilkMilletBowl() => new()
	{
		Metadata = new("Residual Stock/prepare Sahel sour-milk millet bowl", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sahel_sour_milk_millet_bowl"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Sahel sour-milk millet bowl",
		Category = "Food Preparation",
		Blurb = "Prepare a Sahel sour-milk millet bowl.",
		Action = "preparing a Sahel sour-milk millet bowl",
		ActiveCraftItemSdesc = "an in-progress Sahel sour-milk millet bowl craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1.", "$0 prepare|prepares $i1 for work with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 mix|mixes the ingredients and divide|divides the mixture into portions.", "$0 mix|mixes the ingredients and divide|divides the mixture into portions.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 375.0, Material: "millet", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("375 grams of millet", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sahel_sour_milk_millet_bowl", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Sahel sour-milk millet bowl (@medieval_food_sahel_sour_milk_millet_bowl)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSaintedMarchpaneFigure() => new()
	{
		Metadata = new("Residual Stock/prepare sainted marchpane figure", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sainted_figure_marchpane"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare sainted marchpane figure",
		Category = "Confectionery",
		Blurb = "Prepare a sainted marchpane figure.",
		Action = "preparing a sainted marchpane figure",
		ActiveCraftItemSdesc = "an in-progress sainted marchpane figure craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1.", "$0 prepare|prepares $i1 for work with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 work|works the paste smooth and model|models the fine details by hand.", "$0 work|works the paste smooth and model|models the fine details by hand.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 263.0, Material: "food", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("263 grams of food", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sainted_figure_marchpane", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a sainted marchpane figure (@medieval_food_sainted_figure_marchpane)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMisoCoatedWarriorRiceBall() => new()
	{
		Metadata = new("Residual Stock/prepare miso-coated warrior rice ball", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_samurai_miso_rice_ball"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare miso-coated warrior rice ball",
		Category = "Food Preparation",
		Blurb = "Prepare a miso-coated warrior rice ball.",
		Action = "preparing a miso-coated warrior rice ball",
		ActiveCraftItemSdesc = "an in-progress miso-coated warrior rice ball craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1.", "$0 prepare|prepares $i1 for work with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 mix|mixes the ingredients and divide|divides the mixture into portions.", "$0 mix|mixes the ingredients and divide|divides the mixture into portions.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 188.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("188 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_samurai_miso_rice_ball", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a miso-coated warrior rice ball (@medieval_food_samurai_miso_rice_ball)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSweetAlmondSanbusak() => new()
	{
		Metadata = new("Residual Stock/prepare sweet almond sanbusak", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sanbusak_almond_sweet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare sweet almond sanbusak",
		Category = "Cookery",
		Blurb = "Prepare sweet almond sanbusak.",
		Action = "preparing sweet almond sanbusak",
		ActiveCraftItemSdesc = "an in-progress sweet almond sanbusak craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 135.0, Material: "food", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("135 grams of food", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sanbusak_almond_sweet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x sweet almond sanbusak (@medieval_food_sanbusak_almond_sweet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareCheeseFilledSanbusakParcels() => new()
	{
		Metadata = new("Residual Stock/prepare cheese-filled sanbusak parcels", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sanbusak_cheese_parcels"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare cheese-filled sanbusak parcels",
		Category = "Cookery",
		Blurb = "Prepare cheese-filled sanbusak parcels.",
		Action = "preparing cheese-filled sanbusak parcels",
		ActiveCraftItemSdesc = "an in-progress cheese-filled sanbusak parcels craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 180.0, Material: "cheese", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("180 grams of cheese", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sanbusak_cheese_parcels", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x cheese-filled sanbusak parcels (@medieval_food_sanbusak_cheese_parcels)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMeatFilledSanbusakTriangles() => new()
	{
		Metadata = new("Residual Stock/prepare meat-filled sanbusak triangles", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sanbusak_meat_triangles"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare meat-filled sanbusak triangles",
		Category = "Cookery",
		Blurb = "Prepare meat-filled sanbusak triangles.",
		Action = "preparing meat-filled sanbusak triangles",
		ActiveCraftItemSdesc = "an in-progress meat-filled sanbusak triangles craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 188.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("188 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sanbusak_meat_triangles", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x meat-filled sanbusak triangles (@medieval_food_sanbusak_meat_triangles)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareRawFilledSanbusakParcels() => new()
	{
		Metadata = new("Residual Stock/prepare raw filled sanbusak parcels", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sanbusak_raw_parcels"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare raw filled sanbusak parcels",
		Category = "Food Preparation",
		Blurb = "Prepare raw filled sanbusak parcels.",
		Action = "preparing raw filled sanbusak parcels",
		ActiveCraftItemSdesc = "an in-progress raw filled sanbusak parcels craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1.", "$0 prepare|prepares $i1 for work with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 mix|mixes the ingredients and divide|divides the mixture into portions.", "$0 mix|mixes the ingredients and divide|divides the mixture into portions.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 300.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("300 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sanbusak_raw_parcels", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x raw filled sanbusak parcels (@medieval_food_sanbusak_raw_parcels)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSesameHoneyHalvaSlab() => new()
	{
		Metadata = new("Residual Stock/prepare sesame-honey halva slab", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sesame_honey_halva_slab"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare sesame-honey halva slab",
		Category = "Confectionery",
		Blurb = "Prepare a sesame-honey halva slab.",
		Action = "preparing a sesame-honey halva slab",
		ActiveCraftItemSdesc = "an in-progress sesame-honey halva slab craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(45, "$0 stir|stirs the mixture over the heat and shape|shapes it as it cools.", "$0 stir|stirs the mixture over the heat and shape|shapes it as it cools.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 188.0, Material: "food", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("188 grams of food", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sesame_honey_halva_slab", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a sesame-honey halva slab (@medieval_food_sesame_honey_halva_slab)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMeatFilledShishbarakDumplings() => new()
	{
		Metadata = new("Residual Stock/prepare meat-filled shishbarak dumplings", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_shishbarak_meat_dumplings"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare meat-filled shishbarak dumplings",
		Category = "Cookery",
		Blurb = "Prepare meat-filled shishbarak dumplings.",
		Action = "preparing meat-filled shishbarak dumplings",
		ActiveCraftItemSdesc = "an in-progress meat-filled shishbarak dumplings craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 375.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("375 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_shishbarak_meat_dumplings", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x meat-filled shishbarak dumplings (@medieval_food_shishbarak_meat_dumplings)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareUncookedShishbarakDumplings() => new()
	{
		Metadata = new("Residual Stock/prepare uncooked shishbarak dumplings", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_shishbarak_uncooked_dumplings"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare uncooked shishbarak dumplings",
		Category = "Food Preparation",
		Blurb = "Prepare uncooked shishbarak dumplings.",
		Action = "preparing uncooked shishbarak dumplings",
		ActiveCraftItemSdesc = "an in-progress uncooked shishbarak dumplings craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1.", "$0 prepare|prepares $i1 for work with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 mix|mixes the ingredients and divide|divides the mixture into portions.", "$0 mix|mixes the ingredients and divide|divides the mixture into portions.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 300.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("300 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_shishbarak_uncooked_dumplings", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x uncooked shishbarak dumplings (@medieval_food_shishbarak_uncooked_dumplings)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareFishSikbajForAFast() => new()
	{
		Metadata = new("Residual Stock/prepare fish sikbaj for a fast", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sikbaj_fish_fast_variant"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare fish sikbaj for a fast",
		Category = "Cookery",
		Blurb = "Prepare a fish sikbaj for a fast.",
		Action = "preparing a fish sikbaj for a fast",
		ActiveCraftItemSdesc = "an in-progress fish sikbaj for a fast craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 413.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("413 grams of fish", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sikbaj_fish_fast_variant", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fish sikbaj for a fast (@medieval_food_sikbaj_fish_fast_variant)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBowlOfMedievalSikbaj() => new()
	{
		Metadata = new("Residual Stock/prepare bowl of medieval sikbaj", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sikbaj_sweet_sour_meat"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bowl of medieval sikbaj",
		Category = "Cookery",
		Blurb = "Prepare a bowl of medieval sikbaj.",
		Action = "preparing a bowl of medieval sikbaj",
		ActiveCraftItemSdesc = "an in-progress bowl of medieval sikbaj craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 450.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("450 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sikbaj_sweet_sour_meat", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bowl of medieval sikbaj (@medieval_food_sikbaj_sweet_sour_meat)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSmallHandRaisedCoffinPie() => new()
	{
		Metadata = new("Residual Stock/prepare small hand-raised coffin pie", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_small_hand_coffin_pie"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare small hand-raised coffin pie",
		Category = "Baking",
		Blurb = "Prepare a small hand-raised coffin pie.",
		Action = "preparing a small hand-raised coffin pie",
		ActiveCraftItemSdesc = "an in-progress small hand-raised coffin pie craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingBaking10,
		CheckTraitChoices = ["Baking", "Cooking"],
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
			new(45, "$0 seal|seals the pastry around the filling and bake|bakes it until golden.", "$0 seal|seals the pastry around the filling and bake|bakes it until golden.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 263.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("263 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_small_hand_coffin_pie", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a small hand-raised coffin pie (@medieval_food_small_hand_coffin_pie)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBraisedWheatGlutenMockMeat() => new()
	{
		Metadata = new("Residual Stock/prepare braised wheat-gluten mock meat", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_song_braised_gluten_mock_meat"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare braised wheat-gluten mock meat",
		Category = "Cookery",
		Blurb = "Prepare braised wheat-gluten mock meat.",
		Action = "preparing braised wheat-gluten mock meat",
		ActiveCraftItemSdesc = "an in-progress braised wheat-gluten mock meat craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 263.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("263 grams of wheat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_song_braised_gluten_mock_meat", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x braised wheat-gluten mock meat (@medieval_food_song_braised_gluten_mock_meat)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSongMarketCandiedFruitSkewer() => new()
	{
		Metadata = new("Residual Stock/prepare Song-market candied fruit skewer", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_song_candied_fruit_skewer"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Song-market candied fruit skewer",
		Category = "Confectionery",
		Blurb = "Prepare a Song-market candied fruit skewer.",
		Action = "preparing a Song-market candied fruit skewer",
		ActiveCraftItemSdesc = "an in-progress Song-market candied fruit skewer craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(45, "$0 stir|stirs the mixture over the heat and shape|shapes it as it cools.", "$0 stir|stirs the mixture over the heat and shape|shapes it as it cools.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 113.0, Material: "honey", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("113 grams of honey", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_song_candied_fruit_skewer", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Song-market candied fruit skewer (@medieval_food_song_candied_fruit_skewer)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSongStyleClearWontonSoup() => new()
	{
		Metadata = new("Residual Stock/prepare Song-style clear wonton soup", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_song_clear_wonton_soup"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Song-style clear wonton soup",
		Category = "Cookery",
		Blurb = "Prepare a Song-style clear wonton soup.",
		Action = "preparing a Song-style clear wonton soup",
		ActiveCraftItemSdesc = "an in-progress Song-style clear wonton soup craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 375.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("375 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_song_clear_wonton_soup", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Song-style clear wonton soup (@medieval_food_song_clear_wonton_soup)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSongStyleColdSesameNoodles() => new()
	{
		Metadata = new("Residual Stock/prepare Song-style cold sesame noodles", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_song_cold_sesame_noodles"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Song-style cold sesame noodles",
		Category = "Food Preparation",
		Blurb = "Prepare Song-style cold sesame noodles.",
		Action = "preparing Song-style cold sesame noodles",
		ActiveCraftItemSdesc = "an in-progress Song-style cold sesame noodles craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1.", "$0 prepare|prepares $i1 for work with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 mix|mixes the ingredients and divide|divides the mixture into portions.", "$0 mix|mixes the ingredients and divide|divides the mixture into portions.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 338.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("338 grams of wheat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_song_cold_sesame_noodles", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x Song-style cold sesame noodles (@medieval_food_song_cold_sesame_noodles)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSongMarketFilledBaozi() => new()
	{
		Metadata = new("Residual Stock/prepare Song-market filled baozi", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_song_market_filled_baozi"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Song-market filled baozi",
		Category = "Cookery",
		Blurb = "Prepare a Song-market filled baozi.",
		Action = "preparing a Song-market filled baozi",
		ActiveCraftItemSdesc = "an in-progress Song-market filled baozi craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 arrange|arranges the portions over simmering water and cover|covers them to steam.", "$0 arrange|arranges the portions over simmering water and cover|covers them to steam.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 165.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("165 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_song_market_filled_baozi", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Song-market filled baozi (@medieval_food_song_market_filled_baozi)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSongSesameHoneyCake() => new()
	{
		Metadata = new("Residual Stock/prepare Song sesame honey cake", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_song_sesame_honey_cake"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Song sesame honey cake",
		Category = "Baking",
		Blurb = "Prepare a Song sesame honey cake.",
		Action = "preparing a Song sesame honey cake",
		ActiveCraftItemSdesc = "an in-progress Song sesame honey cake craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingBaking10,
		CheckTraitChoices = ["Baking", "Cooking"],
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
			new(45, "$0 shape|shapes the dough and bake|bakes it until the crust is firm.", "$0 shape|shapes the dough and bake|bakes it until the crust is firm.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 150.0, Material: "food", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("150 grams of food", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_song_sesame_honey_cake", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Song sesame honey cake (@medieval_food_song_sesame_honey_cake)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSourTempleRiceOffering() => new()
	{
		Metadata = new("Residual Stock/prepare sour temple rice offering", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sour_tamarind_rice_offering"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare sour temple rice offering",
		Category = "Cookery",
		Blurb = "Prepare a sour temple rice offering.",
		Action = "preparing a sour temple rice offering",
		ActiveCraftItemSdesc = "an in-progress sour temple rice offering craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 338.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("338 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sour_tamarind_rice_offering", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a sour temple rice offering (@medieval_food_sour_tamarind_rice_offering)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMedievalPulseFilledKachori() => new()
	{
		Metadata = new("Residual Stock/prepare medieval pulse-filled kachori", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_south_asian_market_kachori"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare medieval pulse-filled kachori",
		Category = "Cookery",
		Blurb = "Prepare a medieval pulse-filled kachori.",
		Action = "preparing a medieval pulse-filled kachori",
		ActiveCraftItemSdesc = "an in-progress medieval pulse-filled kachori craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 165.0, Material: "food", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("165 grams of food", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_south_asian_market_kachori", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a medieval pulse-filled kachori (@medieval_food_south_asian_market_kachori)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSpicedWineTrencherSops() => new()
	{
		Metadata = new("Residual Stock/prepare spiced wine trencher sops", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_spiced_wine_trencher_sops"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare spiced wine trencher sops",
		Category = "Food Preparation",
		Blurb = "Prepare spiced wine trencher sops.",
		Action = "preparing spiced wine trencher sops",
		ActiveCraftItemSdesc = "an in-progress spiced wine trencher sops craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 trim|trims the food and arrange|arranges the portions for serving.", "$0 trim|trims the food and arrange|arranges the portions for serving.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 225.0, Material: "bread", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("225 grams of bread", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Cooking Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Cooking Knife tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Chopping Board", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Chopping Board tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_spiced_wine_trencher_sops", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x spiced wine trencher sops (@medieval_food_spiced_wine_trencher_sops)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareStampedMedievalGingerbread() => new()
	{
		Metadata = new("Residual Stock/prepare stamped medieval gingerbread", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_stamped_spice_gingerbread"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare stamped medieval gingerbread",
		Category = "Baking",
		Blurb = "Prepare stamped medieval gingerbread.",
		Action = "preparing stamped medieval gingerbread",
		ActiveCraftItemSdesc = "an in-progress stamped medieval gingerbread craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingBaking10,
		CheckTraitChoices = ["Baking", "Cooking"],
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
			new(45, "$0 shape|shapes the dough and bake|bakes it until the crust is firm.", "$0 shape|shapes the dough and bake|bakes it until the crust is firm.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 165.0, Material: "bread", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("165 grams of bread", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_stamped_spice_gingerbread", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x stamped medieval gingerbread (@medieval_food_stamped_spice_gingerbread)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSteamedSweetRiceDumplings() => new()
	{
		Metadata = new("Residual Stock/prepare steamed sweet rice dumplings", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_steamed_jaggery_rice_dumplings"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare steamed sweet rice dumplings",
		Category = "Cookery",
		Blurb = "Prepare steamed sweet rice dumplings.",
		Action = "preparing steamed sweet rice dumplings",
		ActiveCraftItemSdesc = "an in-progress steamed sweet rice dumplings craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 arrange|arranges the portions over simmering water and cover|covers them to steam.", "$0 arrange|arranges the portions over simmering water and cover|covers them to steam.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 180.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("180 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_steamed_jaggery_rice_dumplings", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x steamed sweet rice dumplings (@medieval_food_steamed_jaggery_rice_dumplings)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareStockfishAlmondPie() => new()
	{
		Metadata = new("Residual Stock/prepare stockfish almond pie", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_stockfish_almond_pie"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare stockfish almond pie",
		Category = "Baking",
		Blurb = "Prepare a stockfish almond pie.",
		Action = "preparing a stockfish almond pie",
		ActiveCraftItemSdesc = "an in-progress stockfish almond pie craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingBaking10,
		CheckTraitChoices = ["Baking", "Cooking"],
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
			new(45, "$0 seal|seals the pastry around the filling and bake|bakes it until golden.", "$0 seal|seals the pastry around the filling and bake|bakes it until golden.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 488.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("488 grams of fish", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_stockfish_almond_pie", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a stockfish almond pie (@medieval_food_stockfish_almond_pie)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareUnfinishedBreadSubtletyArmature() => new()
	{
		Metadata = new("Residual Stock/prepare unfinished bread subtlety armature", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_subtlety_bread_armature"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare unfinished bread subtlety armature",
		Category = "Confectionery",
		Blurb = "Prepare an unfinished bread subtlety armature.",
		Action = "preparing an unfinished bread subtlety armature",
		ActiveCraftItemSdesc = "an in-progress unfinished bread subtlety armature craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingBaking10,
		CheckTraitChoices = ["Baking", "Cooking"],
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
			new(45, "$0 form|forms the pieces of dough and fit|fits them together once baked.", "$0 form|forms the pieces of dough and fit|fits them together once baked.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 525.0, Material: "bread", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("525 grams of bread", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_subtlety_bread_armature", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an unfinished bread subtlety armature (@medieval_food_subtlety_bread_armature)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareAlmondChickenCourtRice() => new()
	{
		Metadata = new("Residual Stock/prepare almond chicken court rice", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sultanate_almond_chicken_rice"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare almond chicken court rice",
		Category = "Cookery",
		Blurb = "Prepare almond chicken court rice.",
		Action = "preparing almond chicken court rice",
		ActiveCraftItemSdesc = "an in-progress almond chicken court rice craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 563.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("563 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sultanate_almond_chicken_rice", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x almond chicken court rice (@medieval_food_sultanate_almond_chicken_rice)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareAlmondAndMeatCourtHalwa() => new()
	{
		Metadata = new("Residual Stock/prepare almond-and-meat court halwa", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sultanate_almond_meat_halwa"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare almond-and-meat court halwa",
		Category = "Confectionery",
		Blurb = "Prepare an almond-and-meat court halwa.",
		Action = "preparing an almond-and-meat court halwa",
		ActiveCraftItemSdesc = "an in-progress almond-and-meat court halwa craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(45, "$0 stir|stirs the mixture over the heat and shape|shapes it as it cools.", "$0 stir|stirs the mixture over the heat and shape|shapes it as it cools.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 225.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("225 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sultanate_almond_meat_halwa", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an almond-and-meat court halwa (@medieval_food_sultanate_almond_meat_halwa)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSultanateSpicedMeatSkewer() => new()
	{
		Metadata = new("Residual Stock/prepare Sultanate spiced meat skewer", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sultanate_spiced_meat_skewer"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Sultanate spiced meat skewer",
		Category = "Cookery",
		Blurb = "Prepare a Sultanate spiced meat skewer.",
		Action = "preparing a Sultanate spiced meat skewer",
		ActiveCraftItemSdesc = "an in-progress Sultanate spiced meat skewer craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 tend|tends the fire and baste|bastes the roast as it cooks.", "$0 tend|tends the fire and baste|bastes the roast as it cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 225.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("225 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Roasting Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Roasting Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sultanate_spiced_meat_skewer", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Sultanate spiced meat skewer (@medieval_food_sultanate_spiced_meat_skewer)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSultanateSpicedRicePilaf() => new()
	{
		Metadata = new("Residual Stock/prepare Sultanate spiced rice pilaf", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sultanate_spiced_rice_pilaf"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Sultanate spiced rice pilaf",
		Category = "Cookery",
		Blurb = "Prepare a Sultanate spiced rice pilaf.",
		Action = "preparing a Sultanate spiced rice pilaf",
		ActiveCraftItemSdesc = "an in-progress Sultanate spiced rice pilaf craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 525.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("525 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sultanate_spiced_rice_pilaf", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Sultanate spiced rice pilaf (@medieval_food_sultanate_spiced_rice_pilaf)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSultanateMeatSamosa() => new()
	{
		Metadata = new("Residual Stock/prepare Sultanate meat samosa", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sultanate_stuffed_samosa"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Sultanate meat samosa",
		Category = "Cookery",
		Blurb = "Prepare a Sultanate meat samosa.",
		Action = "preparing a Sultanate meat samosa",
		ActiveCraftItemSdesc = "an in-progress Sultanate meat samosa craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 165.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("165 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sultanate_stuffed_samosa", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Sultanate meat samosa (@medieval_food_sultanate_stuffed_samosa)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSwahiliCoastSpicedFishRice() => new()
	{
		Metadata = new("Residual Stock/prepare Swahili coast spiced fish rice", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_swahili_coast_spiced_fish_rice"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Swahili coast spiced fish rice",
		Category = "Cookery",
		Blurb = "Prepare Swahili coast spiced fish rice.",
		Action = "preparing Swahili coast spiced fish rice",
		ActiveCraftItemSdesc = "an in-progress Swahili coast spiced fish rice craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 525.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("525 grams of fish", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_swahili_coast_spiced_fish_rice", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x Swahili coast spiced fish rice (@medieval_food_swahili_coast_spiced_fish_rice)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSwahiliCoastFishCake() => new()
	{
		Metadata = new("Residual Stock/prepare Swahili coast fish cake", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_swahili_coconut_like_fish_cake"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Swahili coast fish cake",
		Category = "Cookery",
		Blurb = "Prepare a Swahili coast fish cake.",
		Action = "preparing a Swahili coast fish cake",
		ActiveCraftItemSdesc = "an in-progress Swahili coast fish cake craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 225.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("225 grams of fish", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_swahili_coconut_like_fish_cake", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Swahili coast fish cake (@medieval_food_swahili_coconut_like_fish_cake)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSwahiliDateRiceSweet() => new()
	{
		Metadata = new("Residual Stock/prepare Swahili date-rice sweet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_swahili_date_rice_sweet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Swahili date-rice sweet",
		Category = "Cookery",
		Blurb = "Prepare a Swahili date-rice sweet.",
		Action = "preparing a Swahili date-rice sweet",
		ActiveCraftItemSdesc = "an in-progress Swahili date-rice sweet craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", "$0 stir|stirs the contents of the pot and adjust|adjusts the heat as the food cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 225.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("225 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_swahili_date_rice_sweet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Swahili date-rice sweet (@medieval_food_swahili_date_rice_sweet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareGildedSwanService() => new()
	{
		Metadata = new("Residual Stock/prepare gilded swan service", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_swan_gilded_roast_service"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare gilded swan service",
		Category = "Cookery",
		Blurb = "Prepare a gilded swan service.",
		Action = "preparing a gilded swan service",
		ActiveCraftItemSdesc = "an in-progress gilded swan service craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 tend|tends the fire and baste|bastes the roast as it cooks.", "$0 tend|tends the fire and baste|bastes the roast as it cooks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 2625.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2625 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Roasting Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Roasting Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_swan_gilded_roast_service", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a gilded swan service (@medieval_food_swan_gilded_roast_service)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSweetBeanZongzi() => new()
	{
		Metadata = new("Residual Stock/prepare sweet bean zongzi", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sweet_bean_zongzi"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare sweet bean zongzi",
		Category = "Cookery",
		Blurb = "Prepare a sweet bean zongzi.",
		Action = "preparing a sweet bean zongzi",
		ActiveCraftItemSdesc = "an in-progress sweet bean zongzi craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 arrange|arranges the portions over simmering water and cover|covers them to steam.", "$0 arrange|arranges the portions over simmering water and cover|covers them to steam.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 210.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("210 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sweet_bean_zongzi", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a sweet bean zongzi (@medieval_food_sweet_bean_zongzi)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSweetFruitTansy() => new()
	{
		Metadata = new("Residual Stock/prepare sweet fruit tansy", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sweet_fruit_tansy"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare sweet fruit tansy",
		Category = "Cookery",
		Blurb = "Prepare a sweet fruit tansy.",
		Action = "preparing a sweet fruit tansy",
		ActiveCraftItemSdesc = "an in-progress sweet fruit tansy craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 263.0, Material: "egg", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("263 grams of egg", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sweet_fruit_tansy", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a sweet fruit tansy (@medieval_food_sweet_fruit_tansy)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSweetPulseStuffedPoli() => new()
	{
		Metadata = new("Residual Stock/prepare sweet pulse-stuffed poli", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sweet_pulse_stuffed_poli"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare sweet pulse-stuffed poli",
		Category = "Cookery",
		Blurb = "Prepare a sweet pulse-stuffed poli.",
		Action = "preparing a sweet pulse-stuffed poli",
		ActiveCraftItemSdesc = "an in-progress sweet pulse-stuffed poli craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 165.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("165 grams of wheat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sweet_pulse_stuffed_poli", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a sweet pulse-stuffed poli (@medieval_food_sweet_pulse_stuffed_poli)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSweetSpicedEggTart() => new()
	{
		Metadata = new("Residual Stock/prepare sweet spiced egg tart", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_sweet_spiced_egg_tart"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare sweet spiced egg tart",
		Category = "Baking",
		Blurb = "Prepare a sweet spiced egg tart.",
		Action = "preparing a sweet spiced egg tart",
		ActiveCraftItemSdesc = "an in-progress sweet spiced egg tart craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingBaking10,
		CheckTraitChoices = ["Baking", "Cooking"],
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
			new(45, "$0 line|lines the dish with pastry and bake|bakes it with its filling.", "$0 line|lines the dish with pastry and bake|bakes it with its filling.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 263.0, Material: "egg", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("263 grams of egg", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_sweet_spiced_egg_tart", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a sweet spiced egg tart (@medieval_food_sweet_spiced_egg_tart)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareTemplePulseVada() => new()
	{
		Metadata = new("Residual Stock/prepare temple pulse vada", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_temple_black_gram_vada"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare temple pulse vada",
		Category = "Cookery",
		Blurb = "Prepare a temple pulse vada.",
		Action = "preparing a temple pulse vada",
		ActiveCraftItemSdesc = "an in-progress temple pulse vada craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCooking10,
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
			new(45, "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 135.0, Material: "food", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("135 grams of food", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_temple_black_gram_vada", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a temple pulse vada (@medieval_food_temple_black_gram_vada)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};
}
