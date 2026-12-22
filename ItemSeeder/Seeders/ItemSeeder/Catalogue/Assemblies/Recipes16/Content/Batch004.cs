#nullable enable

using MudSharp.Body;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.RPG.Checks;

namespace DatabaseSeeder.Seeders;

public static partial class Recipes16Stock
{
	public static CatalogueRecipeDefinition MetalworkForgeBronzePalmWineLargeTransportJar() => new()
	{
		Metadata = new("Metalwork/forge bronze palm-wine large transport jar", "crafts", ["renaissance"], ["item:renaissance_container_msea_trade_large_transport_jar_03"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge bronze palm-wine large transport jar",
		Category = "Metalwork",
		Blurb = "forge a bronze palm-wine large transport jar",
		Action = "forging a metal item",
		ActiveCraftItemSdesc = "an in-progress bronze palm-wine large transport jar craft",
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
			new(45, "$0 strike|strikes the hot material against $t1 with $t2. $0 measure|measures the developing form against the intended finish.", "$0 strike|strikes the hot material against $t1 with $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(30, "$0 cool|cools the finished work and set|sets aside $p1 for inspection.", "$0 find|finds the work twisted and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 54050.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("54050 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Forge Tongs", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Forge Tongs tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_msea_trade_large_transport_jar_03", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze palm-wine large transport jar (@renaissance_container_msea_trade_large_transport_jar_03)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CeramicAndGlassWorkFormGlassWaterSealedTransportJar() => new()
	{
		Metadata = new("Ceramic and glass work/form glass water sealed transport jar", "crafts", ["renaissance"], ["item:renaissance_container_msea_trade_sealed_transport_jar_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "form glass water sealed transport jar",
		Category = "Ceramic and glass work",
		Blurb = "form a glass water sealed transport jar",
		Action = "forming a ceramic or glass item",
		ActiveCraftItemSdesc = "an in-progress glass water sealed transport jar craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingGlassworking15,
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
			new(25, "$0 shape|shapes $i1 and warm|warms it at $t1.", "$0 shape|shapes $i1 and warm|warms it at $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 turn|turns the work carefully, tapping the form true with $t2. $0 turn|turns the work over to judge its balance.", "$0 turn|turns the work carefully, tapping the form true with $t2. $0 turn|turns the work over to judge its balance.", ExertionLevel.Stasis, 0),
			new(25, "$0 anneal|anneals the finished form and set|sets aside $p1.", "$0 find|finds the form has cracked and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 19050.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("19050 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_msea_trade_sealed_transport_jar_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a glass water sealed transport jar (@renaissance_container_msea_trade_sealed_transport_jar_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MetalworkForgeIronBandedBronzeCeramicSampleTransitTrunk() => new()
	{
		Metadata = new("Metalwork/forge iron-banded bronze ceramic-sample transit trunk", "crafts", ["renaissance"], ["item:renaissance_container_msea_trade_transit_trunk_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge iron-banded bronze ceramic-sample transit trunk",
		Category = "Metalwork",
		Blurb = "forge an iron-banded bronze ceramic-sample transit trunk",
		Action = "forging a metal item",
		ActiveCraftItemSdesc = "an in-progress iron-banded bronze ceramic-sample transit trunk craft",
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
			new(45, "$0 strike|strikes the hot material against $t1 with $t2. $0 measure|measures the developing form against the intended finish.", "$0 strike|strikes the hot material against $t1 with $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(30, "$0 cool|cools the finished work and set|sets aside $p1 for inspection.", "$0 find|finds the work twisted and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 37970.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("37970 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Forge Tongs", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Forge Tongs tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_msea_trade_transit_trunk_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an iron-banded bronze ceramic-sample transit trunk (@renaissance_container_msea_trade_transit_trunk_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildCarvedWoodWaterHouseholdPot() => new()
	{
		Metadata = new("Carpentry and joinery/build carved wood water household pot", "crafts", ["renaissance"], ["item:renaissance_container_nac_liquid_household_pot_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build carved wood water household pot",
		Category = "Carpentry and joinery",
		Blurb = "build a carved wood water household pot",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress carved wood water household pot craft",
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
			new CatalogueCommodityRecipeInput(Grams: 9510.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("9510 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_nac_liquid_household_pot_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a carved wood water household pot (@renaissance_container_nac_liquid_household_pot_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildPlainWoodWaterPouringEwer() => new()
	{
		Metadata = new("Carpentry and joinery/build plain wood water pouring ewer", "crafts", ["renaissance"], ["item:renaissance_container_nac_liquid_pouring_ewer_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build plain wood water pouring ewer",
		Category = "Carpentry and joinery",
		Blurb = "build a plain wood water pouring ewer",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress plain wood water pouring ewer craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingCarpentry15,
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
			new(30, "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 fit|fits the joins and secure|secures them with $t1. $0 clear|clears the work area before the final steps.", "$0 fit|fits the joins and secure|secures them with $t1. $0 clear|clears the work area before the final steps.", ExertionLevel.Stasis, 0),
			new(30, "$0 smooth|smooths the finished piece and set|sets aside $p1.", "$0 find|finds the join has opened and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 2210.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2210 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_nac_liquid_pouring_ewer_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a plain wood water pouring ewer (@renaissance_container_nac_liquid_pouring_ewer_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeIncisedGourdShellOilWaterskinSling() => new()
	{
		Metadata = new("General craftwork/make incised gourd-shell oil waterskin sling", "crafts", ["renaissance"], ["item:renaissance_container_nac_personal_waterskin_sling_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make incised gourd-shell oil waterskin sling",
		Category = "Cords and Bindings",
		Blurb = "Make an incised gourd-shell oil waterskin sling.",
		Action = "making an incised gourd-shell oil waterskin sling",
		ActiveCraftItemSdesc = "an in-progress incised gourd-shell oil waterskin sling craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingRopemaking15,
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
			new(25, "$0 prepare|prepares $i1 for work with $t1.", "$0 prepare|prepares $i1 for work with $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 measure|measures the cords against the vessel and knot|knots them into a close-fitting sling.", "$0 measure|measures the cords against the vessel and knot|knots them into a close-fitting sling.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 330.0, Material: "gourd shell", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("330 grams of gourd shell", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_nac_personal_waterskin_sling_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an incised gourd-shell oil waterskin sling (@renaissance_container_nac_personal_waterskin_sling_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeBirchTradeClothFittedSampleCase() => new()
	{
		Metadata = new("General craftwork/make birch trade-cloth fitted sample case", "crafts", ["renaissance"], ["item:renaissance_container_nac_trade_fitted_sample_case_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make birch trade-cloth fitted sample case",
		Category = "Household Joinery",
		Blurb = "Make a birch trade-cloth fitted sample case.",
		Action = "making a birch trade-cloth fitted sample case",
		ActiveCraftItemSdesc = "an in-progress birch trade-cloth fitted sample case craft",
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
			new(40, "$0 cut|cuts out the rough shape and pare|pares the edges smooth.", "$0 cut|cuts out the rough shape and pare|pares the edges smooth.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 790.0, Material: "birch", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("790 grams of birch", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Fine Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Fine Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_nac_trade_fitted_sample_case_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a birch trade-cloth fitted sample case (@renaissance_container_nac_trade_fitted_sample_case_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildWoodShellBeadSegmentedPackingCrate() => new()
	{
		Metadata = new("Carpentry and joinery/build wood shell-bead segmented packing crate", "crafts", ["renaissance"], ["item:renaissance_container_nac_trade_segmented_packing_crate_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build wood shell-bead segmented packing crate",
		Category = "Carpentry and joinery",
		Blurb = "build a wood shell-bead segmented packing crate",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress wood shell-bead segmented packing crate craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingCarpentry15,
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
			new(30, "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 fit|fits the joins and secure|secures them with $t1. $0 measure|measures the developing form against the intended finish.", "$0 fit|fits the joins and secure|secures them with $t1. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(30, "$0 smooth|smooths the finished piece and set|sets aside $p1.", "$0 find|finds the join has opened and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 3460.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3460 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_nac_trade_segmented_packing_crate_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a wood shell-bead segmented packing crate (@renaissance_container_nac_trade_segmented_packing_crate_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakePlaitedWillowHallServiceBreadBasket() => new()
	{
		Metadata = new("General craftwork/make plaited willow hall-service bread basket", "crafts", ["renaissance"], ["item:renaissance_container_nba_domestic_bread_basket_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make plaited willow hall-service bread basket",
		Category = "Rush and Willow Work",
		Blurb = "Make a plaited willow hall-service bread basket.",
		Action = "making a plaited willow hall-service bread basket",
		ActiveCraftItemSdesc = "an in-progress plaited willow hall-service bread basket craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingBasketry15,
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
			new(25, "$0 prepare|prepares $i1 for work with $t1.", "$0 prepare|prepares $i1 for work with $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 interlace|interlaces the strips in even rows and bind|binds the edge.", "$0 interlace|interlaces the strips in even rows and bind|binds the edge.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1110.0, Material: "willow", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1110 grams of willow", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_nba_domestic_bread_basket_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a plaited willow hall-service bread basket (@renaissance_container_nba_domestic_bread_basket_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CeramicAndGlassWorkFormSaltGlazedEarthenwareWaterLargePitcher() => new()
	{
		Metadata = new("Ceramic and glass work/form salt-glazed earthenware water large pitcher", "crafts", ["renaissance"], ["item:renaissance_container_nba_liquid_large_pitcher_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "form salt-glazed earthenware water large pitcher",
		Category = "Ceramic and glass work",
		Blurb = "form a salt-glazed earthenware water large pitcher",
		Action = "forming a ceramic or glass item",
		ActiveCraftItemSdesc = "an in-progress salt-glazed earthenware water large pitcher craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingGlassworking15,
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
			new(25, "$0 shape|shapes $i1 and warm|warms it at $t1.", "$0 shape|shapes $i1 and warm|warms it at $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 turn|turns the work carefully, tapping the form true with $t2. $0 turn|turns the work over to judge its balance.", "$0 turn|turns the work carefully, tapping the form true with $t2. $0 turn|turns the work over to judge its balance.", ExertionLevel.Stasis, 0),
			new(25, "$0 anneal|anneals the finished form and set|sets aside $p1.", "$0 find|finds the form has cracked and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 14570.0, Material: "earthenware", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("14570 grams of earthenware", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_nba_liquid_large_pitcher_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a salt-glazed earthenware water large pitcher (@renaissance_container_nba_liquid_large_pitcher_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorQuiltedLeatherWaxParcelShoulderSatchel() => new()
	{
		Metadata = new("Textile and leather work/tailor quilted leather wax-parcel shoulder satchel", "crafts", ["renaissance"], ["item:renaissance_container_nba_personal_shoulder_satchel_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor quilted leather wax-parcel shoulder satchel",
		Category = "Textile and leather work",
		Blurb = "tailor a quilted leather wax-parcel shoulder satchel",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress quilted leather wax-parcel shoulder satchel craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingLeathermaking15,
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
			new(25, "$0 lay|lays out $i1 and open|opens the stitch points with $t1.", "$0 lay|lays out $i1 and open|opens the stitch points with $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 cut|cuts the leather to shape with $t2 and work|works its edges true. $0 clear|clears the work area before the final steps.", "$0 cut|cuts the leather to shape with $t2 and work|works its edges true. $0 clear|clears the work area before the final steps.", ExertionLevel.Stasis, 0),
			new(25, "$0 burnish|burnishes the finished leatherwork and set|sets aside $p1.", "$0 split|splits the leatherwork and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1870.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1870 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_nba_personal_shoulder_satchel_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a quilted leather wax-parcel shoulder satchel (@renaissance_container_nba_personal_shoulder_satchel_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildOakShipPaperLockingTradeCoffer() => new()
	{
		Metadata = new("Carpentry and joinery/build oak ship-paper locking trade coffer", "crafts", ["renaissance"], ["item:renaissance_container_nba_trade_locking_trade_coffer_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build oak ship-paper locking trade coffer",
		Category = "Carpentry and joinery",
		Blurb = "build an oak ship-paper locking trade coffer",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress oak ship-paper locking trade coffer craft",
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
			new CatalogueCommodityRecipeInput(Grams: 11610.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("11610 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_nba_trade_locking_trade_coffer_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an oak ship-paper locking trade coffer (@renaissance_container_nba_trade_locking_trade_coffer_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeCopperTarSampleStrongTradeChest() => new()
	{
		Metadata = new("General craftwork/make copper tar-sample strong trade chest", "crafts", ["renaissance"], ["item:renaissance_container_nba_trade_strong_trade_chest_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make copper tar-sample strong trade chest",
		Category = "Household Metalwork",
		Blurb = "Make a copper tar-sample strong trade chest.",
		Action = "making a copper tar-sample strong trade chest",
		ActiveCraftItemSdesc = "an in-progress copper tar-sample strong trade chest craft",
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
			new(25, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(40, "$0 heat|heats the metal and hammer|hammers it to shape on the anvil.", "$0 heat|heats the metal and hammer|hammers it to shape on the anvil.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 29630.0, Material: "copper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("29630 grams of copper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_nba_trade_strong_trade_chest_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a copper tar-sample strong trade chest (@renaissance_container_nba_trade_strong_trade_chest_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakePaintedBoxwoodCoffeeServiceServingTray() => new()
	{
		Metadata = new("General craftwork/make painted boxwood coffee-service serving tray", "crafts", ["renaissance"], ["item:renaissance_container_ott_domestic_serving_tray_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make painted boxwood coffee-service serving tray",
		Category = "Household Joinery",
		Blurb = "Make a painted boxwood coffee-service serving tray.",
		Action = "making a painted boxwood coffee-service serving tray",
		ActiveCraftItemSdesc = "an in-progress painted boxwood coffee-service serving tray craft",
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
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 cut|cuts out the rough shape and pare|pares the edges smooth.", "$0 cut|cuts out the rough shape and pare|pares the edges smooth.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 680.0, Material: "boxwood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("680 grams of boxwood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Fine Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Fine Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_ott_domestic_serving_tray_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a painted boxwood coffee-service serving tray (@renaissance_container_ott_domestic_serving_tray_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeCopperRosewaterGreatStorageVat() => new()
	{
		Metadata = new("General craftwork/make copper rosewater great storage vat", "crafts", ["renaissance"], ["item:renaissance_container_ott_liquid_great_storage_vat_03"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make copper rosewater great storage vat",
		Category = "Household Metalwork",
		Blurb = "Make a copper rosewater great storage vat.",
		Action = "making a copper rosewater great storage vat",
		ActiveCraftItemSdesc = "an in-progress copper rosewater great storage vat craft",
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
			new(25, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(40, "$0 raise|raises the metal over the stake and smooth|smooths out the hammer marks.", "$0 raise|raises the metal over the stake and smooth|smooths out the hammer marks.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 381500.0, Material: "copper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("381500 grams of copper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Ball Stake", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Ball Stake tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_ott_liquid_great_storage_vat_03", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a copper rosewater great storage vat (@renaissance_container_ott_liquid_great_storage_vat_03)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CeramicAndGlassWorkFormMouldBlownGlassRosewaterHouseholdPot() => new()
	{
		Metadata = new("Ceramic and glass work/form mould-blown glass rosewater household pot", "crafts", ["renaissance"], ["item:renaissance_container_ott_liquid_household_pot_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "form mould-blown glass rosewater household pot",
		Category = "Ceramic and glass work",
		Blurb = "form a mould-blown glass rosewater household pot",
		Action = "forming a ceramic or glass item",
		ActiveCraftItemSdesc = "an in-progress mould-blown glass rosewater household pot craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingGlassworking15,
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
			new(25, "$0 shape|shapes $i1 and warm|warms it at $t1.", "$0 shape|shapes $i1 and warm|warms it at $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 turn|turns the work carefully, tapping the form true with $t2. $0 clear|clears the work area before the final steps.", "$0 turn|turns the work carefully, tapping the form true with $t2. $0 clear|clears the work area before the final steps.", ExertionLevel.Stasis, 0),
			new(25, "$0 anneal|anneals the finished form and set|sets aside $p1.", "$0 find|finds the form has cracked and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 13340.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("13340 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_ott_liquid_household_pot_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a mould-blown glass rosewater household pot (@renaissance_container_ott_liquid_household_pot_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CeramicAndGlassWorkFormGlassSherbetMediumStorageJar() => new()
	{
		Metadata = new("Ceramic and glass work/form glass sherbet medium storage jar", "crafts", ["renaissance"], ["item:renaissance_container_ott_liquid_medium_storage_jar_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "form glass sherbet medium storage jar",
		Category = "Ceramic and glass work",
		Blurb = "form a glass sherbet medium storage jar",
		Action = "forming a ceramic or glass item",
		ActiveCraftItemSdesc = "an in-progress glass sherbet medium storage jar craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingGlassworking15,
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
			new(25, "$0 shape|shapes $i1 and warm|warms it at $t1.", "$0 shape|shapes $i1 and warm|warms it at $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 turn|turns the work carefully, tapping the form true with $t2. $0 pause|pauses to check the proportions before carrying on.", "$0 turn|turns the work carefully, tapping the form true with $t2. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
			new(25, "$0 anneal|anneals the finished form and set|sets aside $p1.", "$0 find|finds the form has cracked and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 15190.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("15190 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_ott_liquid_medium_storage_jar_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a glass sherbet medium storage jar (@renaissance_container_ott_liquid_medium_storage_jar_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition WritingAndAdministrationBindEmbroideredLeatherPerfumeVialDocumentWallet() => new()
	{
		Metadata = new("Writing and administration/bind embroidered leather perfume-vial document wallet", "crafts", ["renaissance"], ["item:renaissance_container_ott_personal_document_wallet_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "bind embroidered leather perfume-vial document wallet",
		Category = "Writing and administration",
		Blurb = "bind an embroidered leather perfume-vial document wallet",
		Action = "binding a writing or administrative item",
		ActiveCraftItemSdesc = "an in-progress embroidered leather perfume-vial document wallet craft",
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
			new CatalogueCommodityRecipeInput(Grams: 480.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("480 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_ott_personal_document_wallet_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an embroidered leather perfume-vial document wallet (@renaissance_container_ott_personal_document_wallet_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeCypressChanceryPaperFittedBeltCase() => new()
	{
		Metadata = new("General craftwork/make cypress chancery-paper fitted belt case", "crafts", ["renaissance"], ["item:renaissance_container_ott_personal_fitted_belt_case_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make cypress chancery-paper fitted belt case",
		Category = "Household Joinery",
		Blurb = "Make a cypress chancery-paper fitted belt case.",
		Action = "making a cypress chancery-paper fitted belt case",
		ActiveCraftItemSdesc = "an in-progress cypress chancery-paper fitted belt case craft",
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
			new(40, "$0 cut|cuts out the rough shape and pare|pares the edges smooth.", "$0 cut|cuts out the rough shape and pare|pares the edges smooth.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 100.0, Material: "cypress", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("100 grams of cypress", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Fine Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Fine Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_ott_personal_fitted_belt_case_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a cypress chancery-paper fitted belt case (@renaissance_container_ott_personal_fitted_belt_case_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeWalnutCeramicSampleLargeTradeCask() => new()
	{
		Metadata = new("General craftwork/make walnut ceramic-sample large trade cask", "crafts", ["renaissance"], ["item:renaissance_container_ott_trade_large_trade_cask_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make walnut ceramic-sample large trade cask",
		Category = "Cooperage",
		Blurb = "Make a walnut ceramic-sample large trade cask.",
		Action = "making a walnut ceramic-sample large trade cask",
		ActiveCraftItemSdesc = "an in-progress walnut ceramic-sample large trade cask craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingCoopering15,
		CheckTraitChoices = ["Coopering", "Carpentry"],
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
			new(25, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(40, "$0 trim|trims the staves and drive|drives the hoops tight around them.", "$0 trim|trims the staves and drive|drives the hoops tight around them.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 16250.0, Material: "walnut", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("16250 grams of walnut", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Cooper's Adze", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooper's Adze tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Croze", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Croze tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hoop Driver", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hoop Driver tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_ott_trade_large_trade_cask_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a walnut ceramic-sample large trade cask (@renaissance_container_ott_trade_large_trade_cask_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeStonewareOilLargeTransportJar() => new()
	{
		Metadata = new("General craftwork/make stoneware oil large transport jar", "crafts", ["renaissance"], ["item:renaissance_container_ott_trade_large_transport_jar_04"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make stoneware oil large transport jar",
		Category = "Kitchen Pottery",
		Blurb = "Make a stoneware oil large transport jar.",
		Action = "making a stoneware oil large transport jar",
		ActiveCraftItemSdesc = "an in-progress stoneware oil large transport jar craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingPottery15,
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
			new(40, "$0 draw|draws the clay up on the wheel and trim|trims the rim before firing.", "$0 draw|draws the clay up on the wheel and trim|trims the rim before firing.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 43550.0, Material: "stoneware", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("43550 grams of stoneware", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Potter's Wheel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Potter's Wheel tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Lit Kiln", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lit Kiln tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_ott_trade_large_transport_jar_04", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a stoneware oil large transport jar (@renaissance_container_ott_trade_large_transport_jar_04)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeWickerChanceryPaperSegmentedPackingCrate() => new()
	{
		Metadata = new("General craftwork/make wicker chancery-paper segmented packing crate", "crafts", ["renaissance"], ["item:renaissance_container_ott_trade_segmented_packing_crate_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make wicker chancery-paper segmented packing crate",
		Category = "Rush and Willow Work",
		Blurb = "Make a wicker chancery-paper segmented packing crate.",
		Action = "making a wicker chancery-paper segmented packing crate",
		ActiveCraftItemSdesc = "an in-progress wicker chancery-paper segmented packing crate craft",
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
			new CatalogueCommodityRecipeInput(Grams: 1930.0, Material: "wicker", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1930 grams of wicker", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_ott_trade_segmented_packing_crate_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a wicker chancery-paper segmented packing crate (@renaissance_container_ott_trade_segmented_packing_crate_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeReedPerfumeVialSegmentedPackingCrate() => new()
	{
		Metadata = new("General craftwork/make reed perfume-vial segmented packing crate", "crafts", ["renaissance"], ["item:renaissance_container_ott_trade_segmented_packing_crate_03"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make reed perfume-vial segmented packing crate",
		Category = "Rush and Willow Work",
		Blurb = "Make a reed perfume-vial segmented packing crate.",
		Action = "making a reed perfume-vial segmented packing crate",
		ActiveCraftItemSdesc = "an in-progress reed perfume-vial segmented packing crate craft",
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
			new CatalogueCommodityRecipeInput(Grams: 1750.0, Material: "reed", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1750 grams of reed", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_ott_trade_segmented_packing_crate_03", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a reed perfume-vial segmented packing crate (@renaissance_container_ott_trade_segmented_packing_crate_03)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeCopperHouseholdCompartmentedCondimentBox() => new()
	{
		Metadata = new("General craftwork/make copper household compartmented condiment box", "crafts", ["renaissance"], ["item:renaissance_container_pip_domestic_condiment_box_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make copper household compartmented condiment box",
		Category = "Household Metalwork",
		Blurb = "Make a copper household compartmented condiment box.",
		Action = "making a copper household compartmented condiment box",
		ActiveCraftItemSdesc = "an in-progress copper household compartmented condiment box craft",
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
			new(25, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(40, "$0 heat|heats the metal and hammer|hammers it to shape on the anvil.", "$0 heat|heats the metal and hammer|hammers it to shape on the anvil.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1200.0, Material: "copper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1200 grams of copper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_pip_domestic_condiment_box_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a copper household compartmented condiment box (@renaissance_container_pip_domestic_condiment_box_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildCarvedCarvedCedarHouseholdServingTray() => new()
	{
		Metadata = new("Carpentry and joinery/build carved carved cedar household serving tray", "crafts", ["renaissance"], ["item:renaissance_container_pip_domestic_serving_tray_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build carved carved cedar household serving tray",
		Category = "Carpentry and joinery",
		Blurb = "build a carved carved cedar household serving tray",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress carved carved cedar household serving tray craft",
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
			new CatalogueCommodityRecipeInput(Grams: 1580.0, Material: "cedar", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1580 grams of cedar", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_pip_domestic_serving_tray_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a carved carved cedar household serving tray (@renaissance_container_pip_domestic_serving_tray_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorWaxedLeatherSealMatrixBackPack() => new()
	{
		Metadata = new("Textile and leather work/tailor waxed leather seal-matrix back pack", "crafts", ["renaissance"], ["item:renaissance_container_pip_personal_back_pack_03"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor waxed leather seal-matrix back pack",
		Category = "Textile and leather work",
		Blurb = "tailor a waxed leather seal-matrix back pack",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress waxed leather seal-matrix back pack craft",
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
			new CatalogueCommodityRecipeInput(Grams: 1980.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1980 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_pip_personal_back_pack_03", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a waxed leather seal-matrix back pack (@renaissance_container_pip_personal_back_pack_03)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorWaxedLeatherCarpetSampleShoulderSatchel() => new()
	{
		Metadata = new("Textile and leather work/tailor waxed leather carpet-sample shoulder satchel", "crafts", ["renaissance"], ["item:renaissance_container_pip_personal_shoulder_satchel_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor waxed leather carpet-sample shoulder satchel",
		Category = "Textile and leather work",
		Blurb = "tailor a waxed leather carpet-sample shoulder satchel",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress waxed leather carpet-sample shoulder satchel craft",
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
			new(40, "$0 cut|cuts the leather to shape with $t2 and work|works its edges true. $0 measure|measures the developing form against the intended finish.", "$0 cut|cuts the leather to shape with $t2 and work|works its edges true. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(25, "$0 burnish|burnishes the finished leatherwork and set|sets aside $p1.", "$0 split|splits the leatherwork and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 2210.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2210 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_pip_personal_shoulder_satchel_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a waxed leather carpet-sample shoulder satchel (@renaissance_container_pip_personal_shoulder_satchel_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorDoubledLeatherPigmentWaistPurse() => new()
	{
		Metadata = new("Textile and leather work/tailor doubled leather pigment waist purse", "crafts", ["renaissance"], ["item:renaissance_container_pip_personal_waist_purse_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor doubled leather pigment waist purse",
		Category = "Textile and leather work",
		Blurb = "tailor a doubled leather pigment waist purse",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress doubled leather pigment waist purse craft",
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
			new(25, "$0 lay|lays out $i1 and open|opens the stitch points with $t1.", "$0 lay|lays out $i1 and open|opens the stitch points with $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 cut|cuts the leather to shape with $t2 and work|works its edges true. $0 pause|pauses to check the proportions before carrying on.", "$0 cut|cuts the leather to shape with $t2 and work|works its edges true. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
			new(25, "$0 burnish|burnishes the finished leatherwork and set|sets aside $p1.", "$0 split|splits the leatherwork and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 500.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("500 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_pip_personal_waist_purse_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a doubled leather pigment waist purse (@renaissance_container_pip_personal_waist_purse_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeWickerScentVialDeepTradeHamper() => new()
	{
		Metadata = new("General craftwork/make wicker scent-vial deep trade hamper", "crafts", ["renaissance"], ["item:renaissance_container_pip_trade_deep_trade_hamper_03"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make wicker scent-vial deep trade hamper",
		Category = "Rush and Willow Work",
		Blurb = "Make a wicker scent-vial deep trade hamper.",
		Action = "making a wicker scent-vial deep trade hamper",
		ActiveCraftItemSdesc = "an in-progress wicker scent-vial deep trade hamper craft",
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
			new(25, "$0 prepare|prepares $i1 for work with $t1.", "$0 prepare|prepares $i1 for work with $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 interlace|interlaces the strips in even rows and bind|binds the edge.", "$0 interlace|interlaces the strips in even rows and bind|binds the edge.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 6930.0, Material: "wicker", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("6930 grams of wicker", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_pip_trade_deep_trade_hamper_03", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a wicker scent-vial deep trade hamper (@renaissance_container_pip_trade_deep_trade_hamper_03)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeCopperCarpetSampleWaxSealableArchiveCoffer() => new()
	{
		Metadata = new("General craftwork/make copper carpet-sample wax-sealable archive coffer", "crafts", ["renaissance"], ["item:renaissance_container_pip_trade_sealable_archive_coffer_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make copper carpet-sample wax-sealable archive coffer",
		Category = "Household Metalwork",
		Blurb = "Make a copper carpet-sample wax-sealable archive coffer.",
		Action = "making a copper carpet-sample wax-sealable archive coffer",
		ActiveCraftItemSdesc = "an in-progress copper carpet-sample wax-sealable archive coffer craft",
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
			new(25, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(40, "$0 heat|heats the metal and hammer|hammers it to shape on the anvil.", "$0 heat|heats the metal and hammer|hammers it to shape on the anvil.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 8180.0, Material: "copper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8180 grams of copper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_pip_trade_sealable_archive_coffer_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a copper carpet-sample wax-sealable archive coffer (@renaissance_container_pip_trade_sealable_archive_coffer_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildLacqueredTeakPigmentTransitTrunk() => new()
	{
		Metadata = new("Carpentry and joinery/build lacquered teak pigment transit trunk", "crafts", ["renaissance"], ["item:renaissance_container_pip_trade_transit_trunk_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build lacquered teak pigment transit trunk",
		Category = "Carpentry and joinery",
		Blurb = "build a lacquered teak pigment transit trunk",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress lacquered teak pigment transit trunk craft",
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
			new(45, "$0 fit|fits the joins and secure|secures them with $t1. $0 measure|measures the developing form against the intended finish.", "$0 fit|fits the joins and secure|secures them with $t1. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(30, "$0 smooth|smooths the finished piece and set|sets aside $p1.", "$0 find|finds the join has opened and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 19150.0, Material: "teak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("19150 grams of teak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_pip_trade_transit_trunk_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a lacquered teak pigment transit trunk (@renaissance_container_pip_trade_transit_trunk_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeBurnishedCopperWineStopperedFlask() => new()
	{
		Metadata = new("General craftwork/make burnished copper wine stoppered flask", "crafts", ["renaissance"], ["item:renaissance_container_rse_liquid_stoppered_flask_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make burnished copper wine stoppered flask",
		Category = "Household Metalwork",
		Blurb = "Make a burnished copper wine stoppered flask.",
		Action = "making a burnished copper wine stoppered flask",
		ActiveCraftItemSdesc = "an in-progress burnished copper wine stoppered flask craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingBlacksmithing15,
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
			new(25, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(40, "$0 raise|raises the metal over the stake and smooth|smooths out the hammer marks.", "$0 raise|raises the metal over the stake and smooth|smooths out the hammer marks.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1170.0, Material: "copper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1170 grams of copper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Ball Stake", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Ball Stake tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_rse_liquid_stoppered_flask_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a burnished copper wine stoppered flask (@renaissance_container_rse_liquid_stoppered_flask_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeBrassScentVialSampleRollCase() => new()
	{
		Metadata = new("General craftwork/make brass scent-vial sample roll case", "crafts", ["renaissance"], ["item:renaissance_container_rse_personal_sample_roll_case_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make brass scent-vial sample roll case",
		Category = "Household Metalwork",
		Blurb = "Make a brass scent-vial sample roll case.",
		Action = "making a brass scent-vial sample roll case",
		ActiveCraftItemSdesc = "an in-progress brass scent-vial sample roll case craft",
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
			new(25, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(40, "$0 heat|heats the metal and hammer|hammers it to shape on the anvil.", "$0 heat|heats the metal and hammer|hammers it to shape on the anvil.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 940.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("940 grams of brass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_rse_personal_sample_roll_case_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a brass scent-vial sample roll case (@renaissance_container_rse_personal_sample_roll_case_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildCedarSaltSampleLargeTradeCask() => new()
	{
		Metadata = new("Carpentry and joinery/build cedar salt-sample large trade cask", "crafts", ["renaissance"], ["item:renaissance_container_rse_trade_large_trade_cask_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build cedar salt-sample large trade cask",
		Category = "Carpentry and joinery",
		Blurb = "build a cedar salt-sample large trade cask",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress cedar salt-sample large trade cask craft",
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
			new(45, "$0 fit|fits the joins and secure|secures them with $t1. $0 clear|clears the work area before the final steps.", "$0 fit|fits the joins and secure|secures them with $t1. $0 clear|clears the work area before the final steps.", ExertionLevel.Stasis, 0),
			new(30, "$0 smooth|smooths the finished piece and set|sets aside $p1.", "$0 find|finds the join has opened and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 16320.0, Material: "cedar", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("16320 grams of cedar", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_rse_trade_large_trade_cask_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a cedar salt-sample large trade cask (@renaissance_container_rse_trade_large_trade_cask_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeHammeredCopperClothPatternSampleLockbox() => new()
	{
		Metadata = new("General craftwork/make hammered copper cloth-pattern sample lockbox", "crafts", ["renaissance"], ["item:renaissance_container_rse_trade_sample_lockbox_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make hammered copper cloth-pattern sample lockbox",
		Category = "Household Metalwork",
		Blurb = "Make a hammered copper cloth-pattern sample lockbox.",
		Action = "making a hammered copper cloth-pattern sample lockbox",
		ActiveCraftItemSdesc = "an in-progress hammered copper cloth-pattern sample lockbox craft",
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
			new(25, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(40, "$0 heat|heats the metal and hammer|hammers it to shape on the anvil.", "$0 heat|heats the metal and hammer|hammers it to shape on the anvil.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1760.0, Material: "copper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1760 grams of copper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_rse_trade_sample_lockbox_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a hammered copper cloth-pattern sample lockbox (@renaissance_container_rse_trade_sample_lockbox_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildWoodIvoryParcelStrongTradeChest() => new()
	{
		Metadata = new("Carpentry and joinery/build wood ivory-parcel strong trade chest", "crafts", ["renaissance"], ["item:renaissance_container_rse_trade_strong_trade_chest_03"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build wood ivory-parcel strong trade chest",
		Category = "Carpentry and joinery",
		Blurb = "build a wood ivory-parcel strong trade chest",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress wood ivory-parcel strong trade chest craft",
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
			new(45, "$0 fit|fits the joins and secure|secures them with $t1. $0 clear|clears the work area before the final steps.", "$0 fit|fits the joins and secure|secures them with $t1. $0 clear|clears the work area before the final steps.", ExertionLevel.Stasis, 0),
			new(30, "$0 smooth|smooths the finished piece and set|sets aside $p1.", "$0 find|finds the join has opened and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 44650.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("44650 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_rse_trade_strong_trade_chest_03", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a wood ivory-parcel strong trade chest (@renaissance_container_rse_trade_strong_trade_chest_03)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildCedarCaravanCompartmentedCondimentBox() => new()
	{
		Metadata = new("Carpentry and joinery/build cedar caravan compartmented condiment box", "crafts", ["renaissance"], ["item:renaissance_container_sai_domestic_condiment_box_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build cedar caravan compartmented condiment box",
		Category = "Carpentry and joinery",
		Blurb = "build a cedar caravan compartmented condiment box",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress cedar caravan compartmented condiment box craft",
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
			new(45, "$0 fit|fits the joins and secure|secures them with $t1. $0 measure|measures the developing form against the intended finish.", "$0 fit|fits the joins and secure|secures them with $t1. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(30, "$0 smooth|smooths the finished piece and set|sets aside $p1.", "$0 find|finds the join has opened and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 130.0, Material: "cedar", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("130 grams of cedar", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sai_domestic_condiment_box_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a cedar caravan compartmented condiment box (@renaissance_container_sai_domestic_condiment_box_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MetalworkForgeWroughtIronCourtTableServiceBox() => new()
	{
		Metadata = new("Metalwork/forge wrought-iron court table service box", "crafts", ["renaissance"], ["item:renaissance_container_sai_domestic_table_service_box_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge wrought-iron court table service box",
		Category = "Metalwork",
		Blurb = "forge a wrought-iron court table service box",
		Action = "forging a metal item",
		ActiveCraftItemSdesc = "an in-progress wrought-iron court table service box craft",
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
			new(45, "$0 strike|strikes the hot material against $t1 with $t2. $0 measure|measures the developing form against the intended finish.", "$0 strike|strikes the hot material against $t1 with $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(30, "$0 cool|cools the finished work and set|sets aside $p1 for inspection.", "$0 find|finds the work twisted and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1090.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1090 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Forge Tongs", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Forge Tongs tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sai_domestic_table_service_box_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a wrought-iron court table service box (@renaissance_container_sai_domestic_table_service_box_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildWoodMedicineGreatStorageVat() => new()
	{
		Metadata = new("Carpentry and joinery/build wood medicine great storage vat", "crafts", ["renaissance"], ["item:renaissance_container_sai_liquid_great_storage_vat_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build wood medicine great storage vat",
		Category = "Carpentry and joinery",
		Blurb = "build a wood medicine great storage vat",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress wood medicine great storage vat craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingCarpentry15,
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
			new(30, "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 fit|fits the joins and secure|secures them with $t1. $0 turn|turns the work over to judge its balance.", "$0 fit|fits the joins and secure|secures them with $t1. $0 turn|turns the work over to judge its balance.", ExertionLevel.Stasis, 0),
			new(30, "$0 smooth|smooths the finished piece and set|sets aside $p1.", "$0 find|finds the join has opened and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 97150.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97150 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sai_liquid_great_storage_vat_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a wood medicine great storage vat (@renaissance_container_sai_liquid_great_storage_vat_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildCedarSealMatrixSampleRollCase() => new()
	{
		Metadata = new("Carpentry and joinery/build cedar seal-matrix sample roll case", "crafts", ["renaissance"], ["item:renaissance_container_sai_personal_sample_roll_case_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build cedar seal-matrix sample roll case",
		Category = "Carpentry and joinery",
		Blurb = "build a cedar seal-matrix sample roll case",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress cedar seal-matrix sample roll case craft",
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
			new(45, "$0 fit|fits the joins and secure|secures them with $t1. $0 clear|clears the work area before the final steps.", "$0 fit|fits the joins and secure|secures them with $t1. $0 clear|clears the work area before the final steps.", ExertionLevel.Stasis, 0),
			new(30, "$0 smooth|smooths the finished piece and set|sets aside $p1.", "$0 find|finds the join has opened and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 420.0, Material: "cedar", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("420 grams of cedar", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sai_personal_sample_roll_case_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a cedar seal-matrix sample roll case (@renaissance_container_sai_personal_sample_roll_case_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildCedarMilkLiquidTransportRundlet() => new()
	{
		Metadata = new("Carpentry and joinery/build cedar milk liquid transport rundlet", "crafts", ["renaissance"], ["item:renaissance_container_sai_trade_liquid_transport_rundlet_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build cedar milk liquid transport rundlet",
		Category = "Carpentry and joinery",
		Blurb = "build a cedar milk liquid transport rundlet",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress cedar milk liquid transport rundlet craft",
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
			new CatalogueCommodityRecipeInput(Grams: 10020.0, Material: "cedar", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("10020 grams of cedar", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sai_trade_liquid_transport_rundlet_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a cedar milk liquid transport rundlet (@renaissance_container_sai_trade_liquid_transport_rundlet_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CeramicAndGlassWorkFormIncisedEarthenwareHouseholdPlatter() => new()
	{
		Metadata = new("Ceramic and glass work/form incised earthenware household platter", "crafts", ["renaissance"], ["item:renaissance_container_sas_domestic_household_platter_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "form incised earthenware household platter",
		Category = "Ceramic and glass work",
		Blurb = "form an incised earthenware household platter",
		Action = "forming a ceramic or glass item",
		ActiveCraftItemSdesc = "an in-progress incised earthenware household platter craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingGlassworking15,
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
			new(25, "$0 shape|shapes $i1 and warm|warms it at $t1.", "$0 shape|shapes $i1 and warm|warms it at $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 turn|turns the work carefully, tapping the form true with $t2. $0 measure|measures the developing form against the intended finish.", "$0 turn|turns the work carefully, tapping the form true with $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(25, "$0 anneal|anneals the finished form and set|sets aside $p1.", "$0 find|finds the form has cracked and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 990.0, Material: "earthenware", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("990 grams of earthenware", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sas_domestic_household_platter_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an incised earthenware household platter (@renaissance_container_sas_domestic_household_platter_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildTeakOilGreatStorageVat() => new()
	{
		Metadata = new("Carpentry and joinery/build teak oil great storage vat", "crafts", ["renaissance"], ["item:renaissance_container_sas_liquid_great_storage_vat_04"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build teak oil great storage vat",
		Category = "Carpentry and joinery",
		Blurb = "build a teak oil great storage vat",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress teak oil great storage vat craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingCarpentry15,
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
			new(30, "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", "$0 mark|marks $i1 and cut|cuts the fitted pieces with $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 fit|fits the joins and secure|secures them with $t1. $0 measure|measures the developing form against the intended finish.", "$0 fit|fits the joins and secure|secures them with $t1. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(30, "$0 smooth|smooths the finished piece and set|sets aside $p1.", "$0 find|finds the join has opened and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 107600.0, Material: "teak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("107600 grams of teak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sas_liquid_great_storage_vat_04", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a teak oil great storage vat (@renaissance_container_sas_liquid_great_storage_vat_04)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildLacqueredTeakWaterHouseholdRundlet() => new()
	{
		Metadata = new("Carpentry and joinery/build lacquered teak water household rundlet", "crafts", ["renaissance"], ["item:renaissance_container_sas_liquid_household_rundlet_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build lacquered teak water household rundlet",
		Category = "Carpentry and joinery",
		Blurb = "build a lacquered teak water household rundlet",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress lacquered teak water household rundlet craft",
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
			new CatalogueCommodityRecipeInput(Grams: 9140.0, Material: "teak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("9140 grams of teak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sas_liquid_household_rundlet_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a lacquered teak water household rundlet (@renaissance_container_sas_liquid_household_rundlet_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeBrassGheeSmallDrinkingCup() => new()
	{
		Metadata = new("General craftwork/make brass ghee small drinking cup", "crafts", ["renaissance"], ["item:renaissance_container_sas_liquid_small_drinking_cup_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make brass ghee small drinking cup",
		Category = "Household Metalwork",
		Blurb = "Make a brass ghee small drinking cup.",
		Action = "making a brass ghee small drinking cup",
		ActiveCraftItemSdesc = "an in-progress brass ghee small drinking cup craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingBlacksmithing15,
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
			new(25, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(40, "$0 raise|raises the metal over the stake and smooth|smooths out the hammer marks.", "$0 raise|raises the metal over the stake and smooth|smooths out the hammer marks.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 280.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("280 grams of brass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Ball Stake", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Ball Stake tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sas_liquid_small_drinking_cup_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a brass ghee small drinking cup (@renaissance_container_sas_liquid_small_drinking_cup_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CeramicAndGlassWorkFormGlassGheeSmallFootedCup() => new()
	{
		Metadata = new("Ceramic and glass work/form glass ghee small footed cup", "crafts", ["renaissance"], ["item:renaissance_container_sas_liquid_small_footed_cup_03"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "form glass ghee small footed cup",
		Category = "Ceramic and glass work",
		Blurb = "form a glass ghee small footed cup",
		Action = "forming a ceramic or glass item",
		ActiveCraftItemSdesc = "an in-progress glass ghee small footed cup craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingGlassworking15,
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
			new(25, "$0 shape|shapes $i1 and warm|warms it at $t1.", "$0 shape|shapes $i1 and warm|warms it at $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 turn|turns the work carefully, tapping the form true with $t2. $0 pause|pauses to check the proportions before carrying on.", "$0 turn|turns the work carefully, tapping the form true with $t2. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
			new(25, "$0 anneal|anneals the finished form and set|sets aside $p1.", "$0 find|finds the form has cracked and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 80.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("80 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sas_liquid_small_footed_cup_03", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a glass ghee small footed cup (@renaissance_container_sas_liquid_small_footed_cup_03)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorCordedCottonSandalwoodShoulderBag() => new()
	{
		Metadata = new("Textile and leather work/tailor corded cotton sandalwood shoulder bag", "crafts", ["renaissance"], ["item:renaissance_container_sas_personal_shoulder_bag_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor corded cotton sandalwood shoulder bag",
		Category = "Textile and leather work",
		Blurb = "tailor a corded cotton sandalwood shoulder bag",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress corded cotton sandalwood shoulder bag craft",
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
			new CatalogueCommodityRecipeInput(Grams: 960.0, Material: "cotton", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("960 grams of cotton", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sas_personal_shoulder_bag_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a corded cotton sandalwood shoulder bag (@renaissance_container_sas_personal_shoulder_bag_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CeramicAndGlassWorkFormGlassRiceWashLargeTransportJar() => new()
	{
		Metadata = new("Ceramic and glass work/form glass rice-wash large transport jar", "crafts", ["renaissance"], ["item:renaissance_container_sas_trade_large_transport_jar_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "form glass rice-wash large transport jar",
		Category = "Ceramic and glass work",
		Blurb = "form a glass rice-wash large transport jar",
		Action = "forming a ceramic or glass item",
		ActiveCraftItemSdesc = "an in-progress glass rice-wash large transport jar craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingGlassworking15,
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
			new(25, "$0 shape|shapes $i1 and warm|warms it at $t1.", "$0 shape|shapes $i1 and warm|warms it at $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 turn|turns the work carefully, tapping the form true with $t2. $0 pause|pauses to check the proportions before carrying on.", "$0 turn|turns the work carefully, tapping the form true with $t2. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
			new(25, "$0 anneal|anneals the finished form and set|sets aside $p1.", "$0 find|finds the form has cracked and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 47900.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("47900 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sas_trade_large_transport_jar_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a glass rice-wash large transport jar (@renaissance_container_sas_trade_large_transport_jar_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MetalworkForgeRivetedBronzeRiceMeasureTransitTrunk() => new()
	{
		Metadata = new("Metalwork/forge riveted bronze rice-measure transit trunk", "crafts", ["renaissance"], ["item:renaissance_container_sas_trade_transit_trunk_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge riveted bronze rice-measure transit trunk",
		Category = "Metalwork",
		Blurb = "forge a riveted bronze rice-measure transit trunk",
		Action = "forging a metal item",
		ActiveCraftItemSdesc = "an in-progress riveted bronze rice-measure transit trunk craft",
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
			new(45, "$0 strike|strikes the hot material against $t1 with $t2. $0 pause|pauses to check the proportions before carrying on.", "$0 strike|strikes the hot material against $t1 with $t2. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
			new(30, "$0 cool|cools the finished work and set|sets aside $p1 for inspection.", "$0 find|finds the work twisted and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 34770.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("34770 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Forge Tongs", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Forge Tongs tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sas_trade_transit_trunk_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a riveted bronze rice-measure transit trunk (@renaissance_container_sas_trade_transit_trunk_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildTeakHouseholdTableServiceBox() => new()
	{
		Metadata = new("Carpentry and joinery/build teak household table service box", "crafts", ["renaissance"], ["item:renaissance_container_sem_domestic_table_service_box_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build teak household table service box",
		Category = "Carpentry and joinery",
		Blurb = "build a teak household table service box",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress teak household table service box craft",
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
			new(45, "$0 fit|fits the joins and secure|secures them with $t1. $0 measure|measures the developing form against the intended finish.", "$0 fit|fits the joins and secure|secures them with $t1. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(30, "$0 smooth|smooths the finished piece and set|sets aside $p1.", "$0 find|finds the join has opened and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 2350.0, Material: "teak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2350 grams of teak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sem_domestic_table_service_box_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a teak household table service box (@renaissance_container_sem_domestic_table_service_box_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MetalworkForgeRivetedBronzeSyrupStopperedFlask() => new()
	{
		Metadata = new("Metalwork/forge riveted bronze syrup stoppered flask", "crafts", ["renaissance"], ["item:renaissance_container_sem_liquid_stoppered_flask_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge riveted bronze syrup stoppered flask",
		Category = "Metalwork",
		Blurb = "forge a riveted bronze syrup stoppered flask",
		Action = "forging a metal item",
		ActiveCraftItemSdesc = "an in-progress riveted bronze syrup stoppered flask craft",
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
			new(45, "$0 strike|strikes the hot material against $t1 with $t2. $0 measure|measures the developing form against the intended finish.", "$0 strike|strikes the hot material against $t1 with $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(30, "$0 cool|cools the finished work and set|sets aside $p1 for inspection.", "$0 find|finds the work twisted and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1180.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1180 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Forge Tongs", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Forge Tongs tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sem_liquid_stoppered_flask_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a riveted bronze syrup stoppered flask (@renaissance_container_sem_liquid_stoppered_flask_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition WritingAndAdministrationBindRattanSilkPatternPortableWritingBox() => new()
	{
		Metadata = new("Writing and administration/bind rattan silk-pattern portable writing box", "crafts", ["renaissance"], ["item:renaissance_container_sem_personal_portable_writing_box_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "bind rattan silk-pattern portable writing box",
		Category = "Writing and administration",
		Blurb = "bind a rattan silk-pattern portable writing box",
		Action = "binding a writing or administrative item",
		ActiveCraftItemSdesc = "an in-progress rattan silk-pattern portable writing box craft",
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
			new(40, "$0 draw|draws $t2 through the prepared work, checking its alignment. $0 pause|pauses to check the proportions before carrying on.", "$0 draw|draws $t2 through the prepared work, checking its alignment. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
			new(25, "$0 trim|trims the finished form and set|sets aside $p1.", "$0 find|finds the binding has slipped and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1080.0, Material: "rattan", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1080 grams of rattan", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sem_personal_portable_writing_box_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a rattan silk-pattern portable writing box (@renaissance_container_sem_personal_portable_writing_box_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildBambooLacquerwareDeepTradeHamper() => new()
	{
		Metadata = new("Carpentry and joinery/build bamboo lacquerware deep trade hamper", "crafts", ["renaissance"], ["item:renaissance_container_sem_trade_deep_trade_hamper_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build bamboo lacquerware deep trade hamper",
		Category = "Carpentry and joinery",
		Blurb = "build a bamboo lacquerware deep trade hamper",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress bamboo lacquerware deep trade hamper craft",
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
			new(45, "$0 fit|fits the joins and secure|secures them with $t1. $0 clear|clears the work area before the final steps.", "$0 fit|fits the joins and secure|secures them with $t1. $0 clear|clears the work area before the final steps.", ExertionLevel.Stasis, 0),
			new(30, "$0 smooth|smooths the finished piece and set|sets aside $p1.", "$0 find|finds the join has opened and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 6120.0, Material: "bamboo", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("6120 grams of bamboo", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sem_trade_deep_trade_hamper_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bamboo lacquerware deep trade hamper (@renaissance_container_sem_trade_deep_trade_hamper_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeCopperWaterLargeTransportJar() => new()
	{
		Metadata = new("General craftwork/make copper water large transport jar", "crafts", ["renaissance"], ["item:renaissance_container_sem_trade_large_transport_jar_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make copper water large transport jar",
		Category = "Household Metalwork",
		Blurb = "Make a copper water large transport jar.",
		Action = "making a copper water large transport jar",
		ActiveCraftItemSdesc = "an in-progress copper water large transport jar craft",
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
			new(25, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(40, "$0 raise|raises the metal over the stake and smooth|smooths out the hammer marks.", "$0 raise|raises the metal over the stake and smooth|smooths out the hammer marks.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 50440.0, Material: "copper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("50440 grams of copper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Ball Stake", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Ball Stake tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_sem_trade_large_transport_jar_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a copper water large transport jar (@renaissance_container_sem_trade_large_transport_jar_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeBrassFermentedMilkLargeStorageJar() => new()
	{
		Metadata = new("General craftwork/make brass fermented milk large storage jar", "crafts", ["renaissance"], ["item:renaissance_container_stp_liquid_large_storage_jar_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make brass fermented milk large storage jar",
		Category = "Household Metalwork",
		Blurb = "Make a brass fermented milk large storage jar.",
		Action = "making a brass fermented milk large storage jar",
		ActiveCraftItemSdesc = "an in-progress brass fermented milk large storage jar craft",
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
			new(25, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(40, "$0 raise|raises the metal over the stake and smooth|smooths out the hammer marks.", "$0 raise|raises the metal over the stake and smooth|smooths out the hammer marks.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 39270.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("39270 grams of brass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Ball Stake", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Ball Stake tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_stp_liquid_large_storage_jar_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a brass fermented milk large storage jar (@renaissance_container_stp_liquid_large_storage_jar_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeCopperOilSmallDrinkingCup() => new()
	{
		Metadata = new("General craftwork/make copper oil small drinking cup", "crafts", ["renaissance"], ["item:renaissance_container_stp_liquid_small_drinking_cup_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make copper oil small drinking cup",
		Category = "Household Metalwork",
		Blurb = "Make a copper oil small drinking cup.",
		Action = "making a copper oil small drinking cup",
		ActiveCraftItemSdesc = "an in-progress copper oil small drinking cup craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingBlacksmithing15,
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
			new(25, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(40, "$0 raise|raises the metal over the stake and smooth|smooths out the hammer marks.", "$0 raise|raises the metal over the stake and smooth|smooths out the hammer marks.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 280.0, Material: "copper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("280 grams of copper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Ball Stake", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Ball Stake tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_stp_liquid_small_drinking_cup_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a copper oil small drinking cup (@renaissance_container_stp_liquid_small_drinking_cup_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeReedBoundReedArrowFittingShoulderBasket() => new()
	{
		Metadata = new("General craftwork/make reed-bound reed arrow-fitting shoulder basket", "crafts", ["renaissance"], ["item:renaissance_container_stp_personal_shoulder_basket_02"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make reed-bound reed arrow-fitting shoulder basket",
		Category = "Rush and Willow Work",
		Blurb = "Make a reed-bound reed arrow-fitting shoulder basket.",
		Action = "making a reed-bound reed arrow-fitting shoulder basket",
		ActiveCraftItemSdesc = "an in-progress reed-bound reed arrow-fitting shoulder basket craft",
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
			new(25, "$0 prepare|prepares $i1 for work with $t1.", "$0 prepare|prepares $i1 for work with $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 interlace|interlaces the strips in even rows and bind|binds the edge.", "$0 interlace|interlaces the strips in even rows and bind|binds the edge.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1090.0, Material: "reed", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1090 grams of reed", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_stp_personal_shoulder_basket_02", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a reed-bound reed arrow-fitting shoulder basket (@renaissance_container_stp_personal_shoulder_basket_02)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorHideReinforcedFeltMedicinePacketWaistPurse() => new()
	{
		Metadata = new("Textile and leather work/tailor hide-reinforced felt medicine-packet waist purse", "crafts", ["renaissance"], ["item:renaissance_container_stp_personal_waist_purse_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor hide-reinforced felt medicine-packet waist purse",
		Category = "Textile and leather work",
		Blurb = "tailor a hide-reinforced felt medicine-packet waist purse",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress hide-reinforced felt medicine-packet waist purse craft",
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
			new CatalogueCommodityRecipeInput(Grams: 270.0, Material: "felt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("270 grams of felt", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_stp_personal_waist_purse_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a hide-reinforced felt medicine-packet waist purse (@renaissance_container_stp_personal_waist_purse_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeBirchHorseGearLockingTradeCoffer() => new()
	{
		Metadata = new("General craftwork/make birch horse-gear locking trade coffer", "crafts", ["renaissance"], ["item:renaissance_container_stp_trade_locking_trade_coffer_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make birch horse-gear locking trade coffer",
		Category = "Household Joinery",
		Blurb = "Make a birch horse-gear locking trade coffer.",
		Action = "making a birch horse-gear locking trade coffer",
		ActiveCraftItemSdesc = "an in-progress birch horse-gear locking trade coffer craft",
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
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 9750.0, Material: "birch", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("9750 grams of birch", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_stp_trade_locking_trade_coffer_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a birch horse-gear locking trade coffer (@renaissance_container_stp_trade_locking_trade_coffer_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition FoodAndDrinkPrepareWillowBedchamberLiddedFoodBasket() => new()
	{
		Metadata = new("Food and drink/prepare willow bedchamber lidded food basket", "crafts", ["renaissance"], ["item:renaissance_container_wer_domestic_lidded_food_basket_01"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "weave a lidded willow basket for the bedchamber",
		Category = "Rush and Willow Work",
		Blurb = "Weave a lidded willow basket for the bedchamber using willow and hemp.",
		Action = "weaving a lidded willow basket for the bedchamber",
		ActiveCraftItemSdesc = "an unfinished lidded willow basket for the bedchamber",
		Gate = CatalogueRecipeGates.RushAndWillowWorkBasketry20,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1.", "$0 set|sets out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
			new(55, "$0 cross|crosses the first strands, weave|weaves back and forth and tuck|tucks the loose ends under the rim.", "$0 cross|crosses the first strands, weave|weaves back and forth and tuck|tucks the loose ends under the rim.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1307.0, Material: "willow", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1307 grams of willow", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_container_wer_domestic_lidded_food_basket_01", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a lidded willow basket for the bedchamber (@renaissance_container_wer_domestic_lidded_food_basket_01)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};
}
