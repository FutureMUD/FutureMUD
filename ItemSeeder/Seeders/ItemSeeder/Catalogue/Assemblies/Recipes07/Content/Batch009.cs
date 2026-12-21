#nullable enable

using MudSharp.Body;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.RPG.Checks;

namespace DatabaseSeeder.Seeders;

public static partial class Recipes07Stock
{
	public static CatalogueRecipeDefinition ResidualStockPrepareItriyyaNoodlesInMeatBroth() => new()
	{
		Metadata = new("Residual Stock/prepare itriyya noodles in meat broth", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_itriyya_meat_broth_noodles"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare itriyya noodles in meat broth",
		Category = "Cookery",
		Blurb = "Prepare itriyya noodles in meat broth.",
		Action = "preparing itriyya noodles in meat broth",
		ActiveCraftItemSdesc = "an in-progress itriyya noodles in meat broth craft",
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
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_itriyya_meat_broth_noodles", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x itriyya noodles in meat broth (@medieval_food_itriyya_meat_broth_noodles)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareUncookedItriyyaNoodleBundle() => new()
	{
		Metadata = new("Residual Stock/prepare uncooked itriyya noodle bundle", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_itriyya_uncooked_noodle_bundle"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare uncooked itriyya noodle bundle",
		Category = "Food Preparation",
		Blurb = "Prepare an uncooked itriyya noodle bundle.",
		Action = "preparing an uncooked itriyya noodle bundle",
		ActiveCraftItemSdesc = "an in-progress uncooked itriyya noodle bundle craft",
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
			new(45, "$0 work|works the dough and roll|rolls it out to an even thickness.", "$0 work|works the dough and roll|rolls it out to an even thickness.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 225.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("225 grams of wheat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Rolling Pin", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Rolling Pin tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_itriyya_uncooked_noodle_bundle", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an uncooked itriyya noodle bundle (@medieval_food_itriyya_uncooked_noodle_bundle)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareDarkSweetenedMilletPayasa() => new()
	{
		Metadata = new("Residual Stock/prepare dark-sweetened millet payasa", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_jaggery_like_millet_payasa"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare dark-sweetened millet payasa",
		Category = "Cookery",
		Blurb = "Prepare a dark-sweetened millet payasa.",
		Action = "preparing a dark-sweetened millet payasa",
		ActiveCraftItemSdesc = "an in-progress dark-sweetened millet payasa craft",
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
			new CatalogueCommodityRecipeInput(Grams: 315.0, Material: "millet", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("315 grams of millet", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_jaggery_like_millet_payasa", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a dark-sweetened millet payasa (@medieval_food_jaggery_like_millet_payasa)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMedievalBeanYokanBlock() => new()
	{
		Metadata = new("Residual Stock/prepare medieval bean yokan block", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_japanese_bean_yokan_block"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare medieval bean yokan block",
		Category = "Confectionery",
		Blurb = "Prepare a medieval bean yokan block.",
		Action = "preparing a medieval bean yokan block",
		ActiveCraftItemSdesc = "an in-progress medieval bean yokan block craft",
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
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_japanese_bean_yokan_block", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a medieval bean yokan block (@medieval_food_japanese_bean_yokan_block)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMisoGlazedMedievalTofu() => new()
	{
		Metadata = new("Residual Stock/prepare miso-glazed medieval tofu", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_japanese_miso_glazed_tofu"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare miso-glazed medieval tofu",
		Category = "Cookery",
		Blurb = "Prepare miso-glazed medieval tofu.",
		Action = "preparing miso-glazed medieval tofu",
		ActiveCraftItemSdesc = "an in-progress miso-glazed medieval tofu craft",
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
			new CatalogueCommodityRecipeInput(Grams: 195.0, Material: "vegetable", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("195 grams of vegetable", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_japanese_miso_glazed_tofu", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x miso-glazed medieval tofu (@medieval_food_japanese_miso_glazed_tofu)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareCeremonialMochiOffering() => new()
	{
		Metadata = new("Residual Stock/prepare ceremonial mochi offering", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_japanese_mochi_offering"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare ceremonial mochi offering",
		Category = "Cookery",
		Blurb = "Prepare a ceremonial mochi offering.",
		Action = "preparing a ceremonial mochi offering",
		ActiveCraftItemSdesc = "an in-progress ceremonial mochi offering craft",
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
			new(45, "$0 steam|steams the rice and pound|pounds it into a smooth mass before shaping the offering.", "$0 steam|steams the rice and pound|pounds it into a smooth mass before shaping the offering.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 300.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("300 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Mortar and Pestle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mortar and Pestle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_japanese_mochi_offering", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a ceremonial mochi offering (@medieval_food_japanese_mochi_offering)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareShojinMockEelCake() => new()
	{
		Metadata = new("Residual Stock/prepare shojin mock-eel cake", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_japanese_shojin_mock_eel"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare shojin mock-eel cake",
		Category = "Cookery",
		Blurb = "Prepare a shojin mock-eel cake.",
		Action = "preparing a shojin mock-eel cake",
		ActiveCraftItemSdesc = "an in-progress shojin mock-eel cake craft",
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
			new CatalogueCommodityRecipeInput(Grams: 225.0, Material: "vegetable", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("225 grams of vegetable", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_japanese_shojin_mock_eel", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a shojin mock-eel cake (@medieval_food_japanese_shojin_mock_eel)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMedievalSweetBeanManju() => new()
	{
		Metadata = new("Residual Stock/prepare medieval sweet bean manju", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_japanese_sweet_bean_manju"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare medieval sweet bean manju",
		Category = "Cookery",
		Blurb = "Prepare a medieval sweet bean manju.",
		Action = "preparing a medieval sweet bean manju",
		ActiveCraftItemSdesc = "an in-progress medieval sweet bean manju craft",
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
			new CatalogueCommodityRecipeInput(Grams: 135.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("135 grams of wheat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_japanese_sweet_bean_manju", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a medieval sweet bean manju (@medieval_food_japanese_sweet_bean_manju)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareZenSesameTofu() => new()
	{
		Metadata = new("Residual Stock/prepare Zen sesame tofu", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_japanese_zen_sesame_tofu"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Zen sesame tofu",
		Category = "Cookery",
		Blurb = "Prepare Zen sesame tofu.",
		Action = "preparing Zen sesame tofu",
		ActiveCraftItemSdesc = "an in-progress Zen sesame tofu craft",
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
			new CatalogueCommodityRecipeInput(Grams: 188.0, Material: "food", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("188 grams of food", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_japanese_zen_sesame_tofu", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x Zen sesame tofu (@medieval_food_japanese_zen_sesame_tofu)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareChickenJudhab() => new()
	{
		Metadata = new("Residual Stock/prepare chicken judhab", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_judhab_layered_chicken_bread"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare chicken judhab",
		Category = "Cookery",
		Blurb = "Prepare a chicken judhab.",
		Action = "preparing a chicken judhab",
		ActiveCraftItemSdesc = "an in-progress chicken judhab craft",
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
			new CatalogueCommodityRecipeInput(Grams: 563.0, Material: "bread", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("563 grams of bread", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Roasting Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Roasting Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_judhab_layered_chicken_bread", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a chicken judhab (@medieval_food_judhab_layered_chicken_bread)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareKanemCourtSorghumMeatPudding() => new()
	{
		Metadata = new("Residual Stock/prepare Kanem court sorghum-meat pudding", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_kanem_court_sorghum_meat_pudding"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Kanem court sorghum-meat pudding",
		Category = "Cookery",
		Blurb = "Prepare a Kanem court sorghum-meat pudding.",
		Action = "preparing a Kanem court sorghum-meat pudding",
		ActiveCraftItemSdesc = "an in-progress Kanem court sorghum-meat pudding craft",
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
			new CatalogueCommodityRecipeInput(Grams: 488.0, Material: "sorghum", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("488 grams of sorghum", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_kanem_court_sorghum_meat_pudding", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Kanem court sorghum-meat pudding (@medieval_food_kanem_court_sorghum_meat_pudding)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareDateFilledKhushkananaj() => new()
	{
		Metadata = new("Residual Stock/prepare date-filled khushkananaj", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_khushkananaj_date_filling"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare date-filled khushkananaj",
		Category = "Baking",
		Blurb = "Prepare a date-filled khushkananaj.",
		Action = "preparing a date-filled khushkananaj",
		ActiveCraftItemSdesc = "an in-progress date-filled khushkananaj craft",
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
			new CatalogueCommodityRecipeInput(Grams: 98.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("98 grams of wheat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_khushkananaj_date_filling", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a date-filled khushkananaj (@medieval_food_khushkananaj_date_filling)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareFilledKhushkananajBiscuit() => new()
	{
		Metadata = new("Residual Stock/prepare filled khushkananaj biscuit", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_khushkananaj_filled_biscuit"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare filled khushkananaj biscuit",
		Category = "Baking",
		Blurb = "Prepare a filled khushkananaj biscuit.",
		Action = "preparing a filled khushkananaj biscuit",
		ActiveCraftItemSdesc = "an in-progress filled khushkananaj biscuit craft",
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
			new CatalogueCommodityRecipeInput(Grams: 90.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("90 grams of wheat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_khushkananaj_filled_biscuit", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a filled khushkananaj biscuit (@medieval_food_khushkananaj_filled_biscuit)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareKoreanHoneyYakgwa() => new()
	{
		Metadata = new("Residual Stock/prepare Korean honey yakgwa", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_korean_honey_yakgwa"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Korean honey yakgwa",
		Category = "Cookery",
		Blurb = "Prepare Korean honey yakgwa.",
		Action = "preparing Korean honey yakgwa",
		ActiveCraftItemSdesc = "an in-progress Korean honey yakgwa craft",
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
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_korean_honey_yakgwa", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x Korean honey yakgwa (@medieval_food_korean_honey_yakgwa)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareKoreanManduBroth() => new()
	{
		Metadata = new("Residual Stock/prepare Korean mandu broth", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_korean_mandu_broth"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Korean mandu broth",
		Category = "Cookery",
		Blurb = "Prepare a Korean mandu broth.",
		Action = "preparing a Korean mandu broth",
		ActiveCraftItemSdesc = "an in-progress Korean mandu broth craft",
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
			new CatalogueCommodityRecipeInput(Grams: 413.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("413 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_korean_mandu_broth", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Korean mandu broth (@medieval_food_korean_mandu_broth)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLayeredKoreanCourtRiceCake() => new()
	{
		Metadata = new("Residual Stock/prepare layered Korean court rice cake", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_korean_royal_rice_cake_layers"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare layered Korean court rice cake",
		Category = "Cookery",
		Blurb = "Prepare layered Korean court rice cake.",
		Action = "preparing layered Korean court rice cake",
		ActiveCraftItemSdesc = "an in-progress layered Korean court rice cake craft",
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
			new CatalogueCommodityRecipeInput(Grams: 375.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("375 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_korean_royal_rice_cake_layers", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x layered Korean court rice cake (@medieval_food_korean_royal_rice_cake_layers)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareKoreanFestivalSongpyeonCakes() => new()
	{
		Metadata = new("Residual Stock/prepare Korean festival songpyeon cakes", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_korean_songpyeon_festival_cakes"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Korean festival songpyeon cakes",
		Category = "Cookery",
		Blurb = "Prepare Korean festival songpyeon cakes.",
		Action = "preparing Korean festival songpyeon cakes",
		ActiveCraftItemSdesc = "an in-progress Korean festival songpyeon cakes craft",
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
			new CatalogueCommodityRecipeInput(Grams: 225.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("225 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_korean_songpyeon_festival_cakes", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x Korean festival songpyeon cakes (@medieval_food_korean_songpyeon_festival_cakes)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSpicedLampreyPie() => new()
	{
		Metadata = new("Residual Stock/prepare spiced lamprey pie", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_lamprey_spice_pie"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare spiced lamprey pie",
		Category = "Baking",
		Blurb = "Prepare a spiced lamprey pie.",
		Action = "preparing a spiced lamprey pie",
		ActiveCraftItemSdesc = "an in-progress spiced lamprey pie craft",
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
			new CatalogueCommodityRecipeInput(Grams: 525.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("525 grams of fish", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_lamprey_spice_pie", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a spiced lamprey pie (@medieval_food_lamprey_spice_pie)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareUnfinishedLauzinajFillingRoll() => new()
	{
		Metadata = new("Residual Stock/prepare unfinished lauzinaj filling roll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_lauzinaj_almond_filling_roll"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare unfinished lauzinaj filling roll",
		Category = "Confectionery",
		Blurb = "Prepare an unfinished lauzinaj filling roll.",
		Action = "preparing an unfinished lauzinaj filling roll",
		ActiveCraftItemSdesc = "an in-progress unfinished lauzinaj filling roll craft",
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
			new(45, "$0 work|works the paste smooth and model|models the fine details by hand.", "$0 work|works the paste smooth and model|models the fine details by hand.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 225.0, Material: "food", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("225 grams of food", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_lauzinaj_almond_filling_roll", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an unfinished lauzinaj filling roll (@medieval_food_lauzinaj_almond_filling_roll)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareAlmondLauzinajLozenges() => new()
	{
		Metadata = new("Residual Stock/prepare almond lauzinaj lozenges", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_lauzinaj_almond_lozenges"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare almond lauzinaj lozenges",
		Category = "Confectionery",
		Blurb = "Prepare almond lauzinaj lozenges.",
		Action = "preparing almond lauzinaj lozenges",
		ActiveCraftItemSdesc = "an in-progress almond lauzinaj lozenges craft",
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
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_lauzinaj_almond_lozenges", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x almond lauzinaj lozenges (@medieval_food_lauzinaj_almond_lozenges)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLeafSteamedSpicedFishCake() => new()
	{
		Metadata = new("Residual Stock/prepare leaf-steamed spiced fish cake", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_leaf_steamed_spiced_fish_cake"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare leaf-steamed spiced fish cake",
		Category = "Cookery",
		Blurb = "Prepare a leaf-steamed spiced fish cake.",
		Action = "preparing a leaf-steamed spiced fish cake",
		ActiveCraftItemSdesc = "an in-progress leaf-steamed spiced fish cake craft",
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
			new CatalogueCommodityRecipeInput(Grams: 225.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("225 grams of fish", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_leaf_steamed_spiced_fish_cake", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a leaf-steamed spiced fish cake (@medieval_food_leaf_steamed_spiced_fish_cake)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLentenAlmondAndFishPottage() => new()
	{
		Metadata = new("Residual Stock/prepare Lenten almond-and-fish pottage", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_lenten_almond_fish_pottage"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Lenten almond-and-fish pottage",
		Category = "Cookery",
		Blurb = "Prepare a Lenten almond-and-fish pottage.",
		Action = "preparing a Lenten almond-and-fish pottage",
		ActiveCraftItemSdesc = "an in-progress Lenten almond-and-fish pottage craft",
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
			new CatalogueCommodityRecipeInput(Grams: 375.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("375 grams of fish", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_lenten_almond_fish_pottage", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Lenten almond-and-fish pottage (@medieval_food_lenten_almond_fish_pottage)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLentenAlmondWafer() => new()
	{
		Metadata = new("Residual Stock/prepare Lenten almond wafer", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_lenten_almond_wafer"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Lenten almond wafer",
		Category = "Baking",
		Blurb = "Prepare a Lenten almond wafer.",
		Action = "preparing a Lenten almond wafer",
		ActiveCraftItemSdesc = "an in-progress Lenten almond wafer craft",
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
			new CatalogueCommodityRecipeInput(Grams: 53.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("53 grams of wheat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_lenten_almond_wafer", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Lenten almond wafer (@medieval_food_lenten_almond_wafer)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLentenFishCoffin() => new()
	{
		Metadata = new("Residual Stock/prepare Lenten fish coffin", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_lenten_fish_coffin"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Lenten fish coffin",
		Category = "Baking",
		Blurb = "Prepare a Lenten fish coffin.",
		Action = "preparing a Lenten fish coffin",
		ActiveCraftItemSdesc = "an in-progress Lenten fish coffin craft",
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
			new CatalogueCommodityRecipeInput(Grams: 638.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("638 grams of fish", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_lenten_fish_coffin", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Lenten fish coffin (@medieval_food_lenten_fish_coffin)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLentenFishRissoles() => new()
	{
		Metadata = new("Residual Stock/prepare Lenten fish rissoles", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_lenten_fish_rissoles"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Lenten fish rissoles",
		Category = "Cookery",
		Blurb = "Prepare Lenten fish rissoles.",
		Action = "preparing Lenten fish rissoles",
		ActiveCraftItemSdesc = "an in-progress Lenten fish rissoles craft",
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
			new CatalogueCommodityRecipeInput(Grams: 188.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("188 grams of fish", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_lenten_fish_rissoles", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x Lenten fish rissoles (@medieval_food_lenten_fish_rissoles)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLongUncutLongevityNoodles() => new()
	{
		Metadata = new("Residual Stock/prepare long uncut longevity noodles", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_longevity_noodle_feast"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare long uncut longevity noodles",
		Category = "Food Preparation",
		Blurb = "Prepare long uncut longevity noodles.",
		Action = "preparing long uncut longevity noodles",
		ActiveCraftItemSdesc = "an in-progress long uncut longevity noodles craft",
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
			new(45, "$0 work|works the dough and roll|rolls it out to an even thickness.", "$0 work|works the dough and roll|rolls it out to an even thickness.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 450.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("450 grams of wheat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Rolling Pin", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Rolling Pin tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_longevity_noodle_feast", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x long uncut longevity noodles (@medieval_food_longevity_noodle_feast)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePaleSeedPasteMoonCake() => new()
	{
		Metadata = new("Residual Stock/prepare pale seed-paste moon cake", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_lotus_like_seed_moon_cake"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare pale seed-paste moon cake",
		Category = "Baking",
		Blurb = "Prepare a pale seed-paste moon cake.",
		Action = "preparing a pale seed-paste moon cake",
		ActiveCraftItemSdesc = "an in-progress pale seed-paste moon cake craft",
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
			new CatalogueCommodityRecipeInput(Grams: 180.0, Material: "food", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("180 grams of food", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_lotus_like_seed_moon_cake", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pale seed-paste moon cake (@medieval_food_lotus_like_seed_moon_cake)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMeatInMedievalMadiraSauce() => new()
	{
		Metadata = new("Residual Stock/prepare meat in medieval madira sauce", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_madira_fermented_milk_meat"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare meat in medieval madira sauce",
		Category = "Cookery",
		Blurb = "Prepare meat in medieval madira sauce.",
		Action = "preparing meat in medieval madira sauce",
		ActiveCraftItemSdesc = "an in-progress meat in medieval madira sauce craft",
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
			new CatalogueCommodityRecipeInput(Grams: 413.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("413 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_madira_fermented_milk_meat", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x meat in medieval madira sauce (@medieval_food_madira_fermented_milk_meat)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMaliCourtRiceAndMeatPlatter() => new()
	{
		Metadata = new("Residual Stock/prepare Mali court rice-and-meat platter", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_mali_court_rice_meat_platter"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Mali court rice-and-meat platter",
		Category = "Cookery",
		Blurb = "Prepare a Mali court rice-and-meat platter.",
		Action = "preparing a Mali court rice-and-meat platter",
		ActiveCraftItemSdesc = "an in-progress Mali court rice-and-meat platter craft",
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
			new CatalogueCommodityRecipeInput(Grams: 638.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("638 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_mali_court_rice_meat_platter", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Mali court rice-and-meat platter (@medieval_food_mali_court_rice_meat_platter)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMaltSugarAnimalFigure() => new()
	{
		Metadata = new("Residual Stock/prepare malt-sugar animal figure", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_malt_sugar_animal_figure"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare malt-sugar animal figure",
		Category = "Confectionery",
		Blurb = "Prepare a malt-sugar animal figure.",
		Action = "preparing a malt-sugar animal figure",
		ActiveCraftItemSdesc = "an in-progress malt-sugar animal figure craft",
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
			new CatalogueCommodityRecipeInput(Grams: 75.0, Material: "honey", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("75 grams of honey", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_malt_sugar_animal_figure", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a malt-sugar animal figure (@medieval_food_malt_sugar_animal_figure)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareRiceWithMandeLeafSauce() => new()
	{
		Metadata = new("Residual Stock/prepare rice with Mande leaf sauce", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_mande_leaf_sauce_rice"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare rice with Mande leaf sauce",
		Category = "Cookery",
		Blurb = "Prepare rice with Mande leaf sauce.",
		Action = "preparing rice with Mande leaf sauce",
		ActiveCraftItemSdesc = "an in-progress rice with Mande leaf sauce craft",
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
			new CatalogueCommodityRecipeInput(Grams: 450.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("450 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_mande_leaf_sauce_rice", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x rice with Mande leaf sauce (@medieval_food_mande_leaf_sauce_rice)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMandeSmokedFishGrainBalls() => new()
	{
		Metadata = new("Residual Stock/prepare Mande smoked-fish grain balls", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_mande_smoked_fish_grain_balls"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Mande smoked-fish grain balls",
		Category = "Food Preparation",
		Blurb = "Prepare Mande smoked-fish grain balls.",
		Action = "preparing Mande smoked-fish grain balls",
		ActiveCraftItemSdesc = "an in-progress Mande smoked-fish grain balls craft",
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
			new(30, "$0 prepare|prepares $i1 for work with $t1.", "$0 prepare|prepares $i1 for work with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 mix|mixes the ingredients and divide|divides the mixture into portions.", "$0 mix|mixes the ingredients and divide|divides the mixture into portions.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 263.0, Material: "fish", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("263 grams of fish", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_mande_smoked_fish_grain_balls", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x Mande smoked-fish grain balls (@medieval_food_mande_smoked_fish_grain_balls)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMantiDumplingPlatter() => new()
	{
		Metadata = new("Residual Stock/prepare manti dumpling platter", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_manti_yogurt_dumpling_platter"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare manti dumpling platter",
		Category = "Food Preparation",
		Blurb = "Prepare a manti dumpling platter.",
		Action = "preparing a manti dumpling platter",
		ActiveCraftItemSdesc = "an in-progress manti dumpling platter craft",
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
			new CatalogueCommodityRecipeInput(Grams: 488.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("488 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_manti_yogurt_dumpling_platter", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a manti dumpling platter (@medieval_food_manti_yogurt_dumpling_platter)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSweetMaMuniyyaMeatDish() => new()
	{
		Metadata = new("Residual Stock/prepare sweet ma'muniyya meat dish", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_ma_muniyya_sweet_meat_dish"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare sweet ma'muniyya meat dish",
		Category = "Cookery",
		Blurb = "Prepare a sweet ma'muniyya meat dish.",
		Action = "preparing a sweet ma'muniyya meat dish",
		ActiveCraftItemSdesc = "an in-progress sweet ma'muniyya meat dish craft",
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
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_ma_muniyya_sweet_meat_dish", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a sweet ma'muniyya meat dish (@medieval_food_ma_muniyya_sweet_meat_dish)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMeatFilledMedievalRissoles() => new()
	{
		Metadata = new("Residual Stock/prepare meat-filled medieval rissoles", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_meat_filled_rissoles"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare meat-filled medieval rissoles",
		Category = "Cookery",
		Blurb = "Prepare meat-filled medieval rissoles.",
		Action = "preparing meat-filled medieval rissoles",
		ActiveCraftItemSdesc = "an in-progress meat-filled medieval rissoles craft",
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
			new CatalogueCommodityRecipeInput(Grams: 195.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("195 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_meat_filled_rissoles", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x meat-filled medieval rissoles (@medieval_food_meat_filled_rissoles)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSavouryMeatMuhallabiya() => new()
	{
		Metadata = new("Residual Stock/prepare savoury meat muhallabiya", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_meat_rice_muhallabiya"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare savoury meat muhallabiya",
		Category = "Cookery",
		Blurb = "Prepare a savoury meat muhallabiya.",
		Action = "preparing a savoury meat muhallabiya",
		ActiveCraftItemSdesc = "an in-progress savoury meat muhallabiya craft",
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
			new CatalogueCommodityRecipeInput(Grams: 315.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("315 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_meat_rice_muhallabiya", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a savoury meat muhallabiya (@medieval_food_meat_rice_muhallabiya)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMedievalFermentedDosaScroll() => new()
	{
		Metadata = new("Residual Stock/prepare medieval fermented dosa scroll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_medieval_fermented_dosa_scroll"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare medieval fermented dosa scroll",
		Category = "Cookery",
		Blurb = "Prepare a medieval fermented dosa scroll.",
		Action = "preparing a medieval fermented dosa scroll",
		ActiveCraftItemSdesc = "an in-progress medieval fermented dosa scroll craft",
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
			new(45, "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", "$0 turn|turns the food in the pan and check|checks that it cooks evenly.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 165.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("165 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_medieval_fermented_dosa_scroll", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a medieval fermented dosa scroll (@medieval_food_medieval_fermented_dosa_scroll)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePulseFlourNoodleBowl() => new()
	{
		Metadata = new("Residual Stock/prepare pulse-flour noodle bowl", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_medieval_pulse_flour_noodle_bowl"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare pulse-flour noodle bowl",
		Category = "Cookery",
		Blurb = "Prepare a pulse-flour noodle bowl.",
		Action = "preparing a pulse-flour noodle bowl",
		ActiveCraftItemSdesc = "an in-progress pulse-flour noodle bowl craft",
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
			new CatalogueCommodityRecipeInput(Grams: 375.0, Material: "food", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("375 grams of food", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_medieval_pulse_flour_noodle_bowl", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pulse-flour noodle bowl (@medieval_food_medieval_pulse_flour_noodle_bowl)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMedievalMidAutumnMoonCake() => new()
	{
		Metadata = new("Residual Stock/prepare medieval Mid-Autumn moon cake", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_mid_autumn_moon_cake"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare medieval Mid-Autumn moon cake",
		Category = "Baking",
		Blurb = "Prepare a medieval Mid-Autumn moon cake.",
		Action = "preparing a medieval Mid-Autumn moon cake",
		ActiveCraftItemSdesc = "an in-progress medieval Mid-Autumn moon cake craft",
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
			new CatalogueCommodityRecipeInput(Grams: 165.0, Material: "food", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("165 grams of food", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_mid_autumn_moon_cake", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a medieval Mid-Autumn moon cake (@medieval_food_mid_autumn_moon_cake)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareReducedMilkPedaTablets() => new()
	{
		Metadata = new("Residual Stock/prepare reduced-milk peda tablets", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_milk_reduced_peda_tablets"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare reduced-milk peda tablets",
		Category = "Confectionery",
		Blurb = "Prepare reduced-milk peda tablets.",
		Action = "preparing reduced-milk peda tablets",
		ActiveCraftItemSdesc = "an in-progress reduced-milk peda tablets craft",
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
			new CatalogueCommodityRecipeInput(Grams: 135.0, Material: "cheese", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("135 grams of cheese", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_milk_reduced_peda_tablets", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x reduced-milk peda tablets (@medieval_food_milk_reduced_peda_tablets)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMonasteryHoneyWafer() => new()
	{
		Metadata = new("Residual Stock/prepare monastery honey wafer", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_monastery_honey_wafer"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare monastery honey wafer",
		Category = "Baking",
		Blurb = "Prepare a monastery honey wafer.",
		Action = "preparing a monastery honey wafer",
		ActiveCraftItemSdesc = "an in-progress monastery honey wafer craft",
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
			new(45, "$0 shape|shapes the dough and bake|bakes it until the crust is firm.", "$0 shape|shapes the dough and bake|bakes it until the crust is firm.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 60.0, Material: "wheat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("60 grams of wheat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_monastery_honey_wafer", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a monastery honey wafer (@medieval_food_monastery_honey_wafer)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMonasteryCurdSkinParcel() => new()
	{
		Metadata = new("Residual Stock/prepare monastery curd-skin parcel", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_monastery_tofu_skin_parcel"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare monastery curd-skin parcel",
		Category = "Food Preparation",
		Blurb = "Prepare a monastery curd-skin parcel.",
		Action = "preparing a monastery curd-skin parcel",
		ActiveCraftItemSdesc = "an in-progress monastery curd-skin parcel craft",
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
			new CatalogueCommodityRecipeInput(Grams: 225.0, Material: "vegetable", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("225 grams of vegetable", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_monastery_tofu_skin_parcel", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a monastery curd-skin parcel (@medieval_food_monastery_tofu_skin_parcel)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMonasticAlmondPottage() => new()
	{
		Metadata = new("Residual Stock/prepare monastic almond pottage", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_monastic_almond_pottage"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare monastic almond pottage",
		Category = "Cookery",
		Blurb = "Prepare a monastic almond pottage.",
		Action = "preparing a monastic almond pottage",
		ActiveCraftItemSdesc = "an in-progress monastic almond pottage craft",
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
			new CatalogueCommodityRecipeInput(Grams: 413.0, Material: "vegetable", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("413 grams of vegetable", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_monastic_almond_pottage", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a monastic almond pottage (@medieval_food_monastic_almond_pottage)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMonasticFastingPeasePudding() => new()
	{
		Metadata = new("Residual Stock/prepare monastic fasting pease pudding", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_monastic_fasting_pease_pudding"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare monastic fasting pease pudding",
		Category = "Cookery",
		Blurb = "Prepare a monastic fasting pease pudding.",
		Action = "preparing a monastic fasting pease pudding",
		ActiveCraftItemSdesc = "an in-progress monastic fasting pease pudding craft",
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
			new CatalogueCommodityRecipeInput(Grams: 375.0, Material: "food", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("375 grams of food", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_monastic_fasting_pease_pudding", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a monastic fasting pease pudding (@medieval_food_monastic_fasting_pease_pudding)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareRegulatedMonasticKhichri() => new()
	{
		Metadata = new("Residual Stock/prepare regulated monastic khichri", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_monastic_plain_khichri"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare regulated monastic khichri",
		Category = "Cookery",
		Blurb = "Prepare a regulated monastic khichri.",
		Action = "preparing a regulated monastic khichri",
		ActiveCraftItemSdesc = "an in-progress regulated monastic khichri craft",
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
			new CatalogueCommodityRecipeInput(Grams: 413.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("413 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_monastic_plain_khichri", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a regulated monastic khichri (@medieval_food_monastic_plain_khichri)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareUnbakedMoonCakeRounds() => new()
	{
		Metadata = new("Residual Stock/prepare unbaked moon-cake rounds", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_moon_cake_unbaked_rounds"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare unbaked moon-cake rounds",
		Category = "Baking",
		Blurb = "Prepare unbaked moon-cake rounds.",
		Action = "preparing unbaked moon-cake rounds",
		ActiveCraftItemSdesc = "an in-progress unbaked moon-cake rounds craft",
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
			new CatalogueCommodityRecipeInput(Grams: 375.0, Material: "food", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("375 grams of food", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Rolling Pin", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Rolling Pin tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_moon_cake_unbaked_rounds", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x unbaked moon-cake rounds (@medieval_food_moon_cake_unbaked_rounds)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePomegranateDarkenedNarbaj() => new()
	{
		Metadata = new("Residual Stock/prepare pomegranate-darkened narbaj", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_narbaj_pomegranate_meat"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare pomegranate-darkened narbaj",
		Category = "Cookery",
		Blurb = "Prepare pomegranate-darkened narbaj.",
		Action = "preparing pomegranate-darkened narbaj",
		ActiveCraftItemSdesc = "an in-progress pomegranate-darkened narbaj craft",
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
			new CatalogueCommodityRecipeInput(Grams: 435.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("435 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_narbaj_pomegranate_meat", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x pomegranate-darkened narbaj (@medieval_food_narbaj_pomegranate_meat)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNewYearCrescentDumplings() => new()
	{
		Metadata = new("Residual Stock/prepare New Year crescent dumplings", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_new_year_crescent_jiaozi"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare New Year crescent dumplings",
		Category = "Food Preparation",
		Blurb = "Prepare New Year crescent dumplings.",
		Action = "preparing New Year crescent dumplings",
		ActiveCraftItemSdesc = "an in-progress New Year crescent dumplings craft",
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
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_new_year_crescent_jiaozi", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x New Year crescent dumplings (@medieval_food_new_year_crescent_jiaozi)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMedievalHerbStuffedPiglet() => new()
	{
		Metadata = new("Residual Stock/prepare medieval herb-stuffed piglet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_norman_herb_stuffed_piglet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare medieval herb-stuffed piglet",
		Category = "Cookery",
		Blurb = "Prepare a medieval herb-stuffed piglet.",
		Action = "preparing a medieval herb-stuffed piglet",
		ActiveCraftItemSdesc = "an in-progress medieval herb-stuffed piglet craft",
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
			new CatalogueCommodityRecipeInput(Grams: 1875.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1875 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Roasting Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Roasting Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_norman_herb_stuffed_piglet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a medieval herb-stuffed piglet (@medieval_food_norman_herb_stuffed_piglet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareRevestedPeacockFeastDish() => new()
	{
		Metadata = new("Residual Stock/prepare revested peacock feast dish", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_peacock_revested_feast"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare revested peacock feast dish",
		Category = "Cookery",
		Blurb = "Prepare a revested peacock feast dish.",
		Action = "preparing a revested peacock feast dish",
		ActiveCraftItemSdesc = "an in-progress revested peacock feast dish craft",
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
			new CatalogueCommodityRecipeInput(Grams: 1350.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1350 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Roasting Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Roasting Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_peacock_revested_feast", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a revested peacock feast dish (@medieval_food_peacock_revested_feast)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePersianateFruitFilledMeatballs() => new()
	{
		Metadata = new("Residual Stock/prepare Persianate fruit-filled meatballs", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_persianate_fruit_meatballs"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Persianate fruit-filled meatballs",
		Category = "Food Preparation",
		Blurb = "Prepare Persianate fruit-filled meatballs.",
		Action = "preparing Persianate fruit-filled meatballs",
		ActiveCraftItemSdesc = "an in-progress Persianate fruit-filled meatballs craft",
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
			new CatalogueCommodityRecipeInput(Grams: 375.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("375 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_persianate_fruit_meatballs", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x Persianate fruit-filled meatballs (@medieval_food_persianate_fruit_meatballs)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePersianateHerbKuku() => new()
	{
		Metadata = new("Residual Stock/prepare Persianate herb kuku", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_persianate_herb_kuku"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Persianate herb kuku",
		Category = "Cookery",
		Blurb = "Prepare a Persianate herb kuku.",
		Action = "preparing a Persianate herb kuku",
		ActiveCraftItemSdesc = "an in-progress Persianate herb kuku craft",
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
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_persianate_herb_kuku", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Persianate herb kuku (@medieval_food_persianate_herb_kuku)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePersianateCrispRicePlatter() => new()
	{
		Metadata = new("Residual Stock/prepare Persianate crisp-rice platter", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_persianate_rice_crust_platter"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Persianate crisp-rice platter",
		Category = "Cookery",
		Blurb = "Prepare a Persianate crisp-rice platter.",
		Action = "preparing a Persianate crisp-rice platter",
		ActiveCraftItemSdesc = "an in-progress Persianate crisp-rice platter craft",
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
			new CatalogueCommodityRecipeInput(Grams: 600.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("600 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_persianate_rice_crust_platter", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Persianate crisp-rice platter (@medieval_food_persianate_rice_crust_platter)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSourCherryCourtRice() => new()
	{
		Metadata = new("Residual Stock/prepare sour-cherry court rice", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_persianate_sour_cherry_rice"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare sour-cherry court rice",
		Category = "Cookery",
		Blurb = "Prepare sour-cherry court rice.",
		Action = "preparing sour-cherry court rice",
		ActiveCraftItemSdesc = "an in-progress sour-cherry court rice craft",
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
			new CatalogueCommodityRecipeInput(Grams: 525.0, Material: "rice", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("525 grams of rice", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_persianate_sour_cherry_rice", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x sour-cherry court rice (@medieval_food_persianate_sour_cherry_rice)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareGreenNutCourtHalwa() => new()
	{
		Metadata = new("Residual Stock/prepare green nut court halwa", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_pistachio_like_nut_halwa"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare green nut court halwa",
		Category = "Confectionery",
		Blurb = "Prepare a green nut court halwa.",
		Action = "preparing a green nut court halwa",
		ActiveCraftItemSdesc = "an in-progress green nut court halwa craft",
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
			new CatalogueCommodityRecipeInput(Grams: 165.0, Material: "food", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("165 grams of food", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_pistachio_like_nut_halwa", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a green nut court halwa (@medieval_food_pistachio_like_nut_halwa)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePowderedMeatAndFruitPie() => new()
	{
		Metadata = new("Residual Stock/prepare powdered meat-and-fruit pie", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_pork_fruit_powdered_pie"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare powdered meat-and-fruit pie",
		Category = "Baking",
		Blurb = "Prepare a powdered meat-and-fruit pie.",
		Action = "preparing a powdered meat-and-fruit pie",
		ActiveCraftItemSdesc = "an in-progress powdered meat-and-fruit pie craft",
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
			new CatalogueCommodityRecipeInput(Grams: 600.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("600 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Baking Tray", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Baking Tray tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_pork_fruit_powdered_pie", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a powdered meat-and-fruit pie (@medieval_food_pork_fruit_powdered_pie)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePottageFilledBreadTrencher() => new()
	{
		Metadata = new("Residual Stock/prepare pottage-filled bread trencher", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_pottage_filled_trencher"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare pottage-filled bread trencher",
		Category = "Food Preparation",
		Blurb = "Prepare a pottage-filled bread trencher.",
		Action = "preparing a pottage-filled bread trencher",
		ActiveCraftItemSdesc = "an in-progress pottage-filled bread trencher craft",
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
			new(45, "$0 trim|trims the food and arrange|arranges the portions for serving.", "$0 trim|trims the food and arrange|arranges the portions for serving.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 488.0, Material: "bread", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("488 grams of bread", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Cooking Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Cooking Knife tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Chopping Board", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Chopping Board tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_pottage_filled_trencher", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pottage-filled bread trencher (@medieval_food_pottage_filled_trencher)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBowlOfUnfinishedMortrewsBase() => new()
	{
		Metadata = new("Residual Stock/prepare bowl of unfinished mortrews base", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_pounded_mortrews_base"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bowl of unfinished mortrews base",
		Category = "Food Preparation",
		Blurb = "Prepare a bowl of unfinished mortrews base.",
		Action = "preparing a bowl of unfinished mortrews base",
		ActiveCraftItemSdesc = "an in-progress bowl of unfinished mortrews base craft",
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
			new CatalogueCommodityRecipeInput(Grams: 450.0, Material: "meat", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("450 grams of meat", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_pounded_mortrews_base", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bowl of unfinished mortrews base (@medieval_food_pounded_mortrews_base)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareAlmondFilledQatayifPockets() => new()
	{
		Metadata = new("Residual Stock/prepare almond-filled qatayif pockets", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_qatayif_almond_pockets"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare almond-filled qatayif pockets",
		Category = "Cookery",
		Blurb = "Prepare almond-filled qatayif pockets.",
		Action = "preparing almond-filled qatayif pockets",
		ActiveCraftItemSdesc = "an in-progress almond-filled qatayif pockets craft",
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
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_qatayif_almond_pockets", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x almond-filled qatayif pockets (@medieval_food_qatayif_almond_pockets)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareCheeseFilledQatayifPockets() => new()
	{
		Metadata = new("Residual Stock/prepare cheese-filled qatayif pockets", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_food_qatayif_cheese_pockets"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare cheese-filled qatayif pockets",
		Category = "Cookery",
		Blurb = "Prepare cheese-filled qatayif pockets.",
		Action = "preparing cheese-filled qatayif pockets",
		ActiveCraftItemSdesc = "an in-progress cheese-filled qatayif pockets craft",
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
			new CatalogueCommodityRecipeInput(Grams: 165.0, Material: "cheese", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("165 grams of cheese", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pan", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pan tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_food_qatayif_cheese_pockets", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x cheese-filled qatayif pockets (@medieval_food_qatayif_cheese_pockets)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};
}
