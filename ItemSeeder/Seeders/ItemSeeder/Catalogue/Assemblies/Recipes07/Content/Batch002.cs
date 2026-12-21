#nullable enable

using MudSharp.Body;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.RPG.Checks;

namespace DatabaseSeeder.Seeders;

public static partial class Recipes07Stock
{
	public static CatalogueRecipeDefinition ResidualStockPrepareLargeBeddingArk() => new()
	{
		Metadata = new("Residual Stock/prepare large bedding ark", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_large_bedding_ark"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "frame a large bedding ark",
		Category = "Household Joinery",
		Blurb = "Frame a large bedding ark using oak and hemp.",
		Action = "framing a large bedding ark",
		ActiveCraftItemSdesc = "an unfinished large bedding ark",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 bore|bores the rails at even intervals and lace|laces cord across the frame.", "$0 bore|bores the rails at even intervals and lace|laces cord across the frame.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 24365.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("24365 grams of oak", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 1555.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1555 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_large_bedding_ark", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a large bedding ark (@medieval_domestic_large_bedding_ark)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLargeHouseholdBundle() => new()
	{
		Metadata = new("Residual Stock/prepare large household bundle", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_large_household_bundle"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare large household bundle",
		Category = "Household Sewing",
		Blurb = "Prepare a large household bundle.",
		Action = "preparing a large household bundle",
		ActiveCraftItemSdesc = "an in-progress large household bundle craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingTailoring10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.ExtremelyEasy,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(30, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 cut|cuts a length of cloth and stitch|stitches it into a close wrapping.", "$0 cut|cuts a length of cloth and stitch|stitches it into a close wrapping.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 375.0, Material: "canvas", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("375 grams of canvas", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_large_household_bundle", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a large household bundle (@medieval_domestic_large_household_bundle)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLargeOakCabinet() => new()
	{
		Metadata = new("Residual Stock/prepare large oak cabinet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_large_oak_cabinet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare large oak cabinet",
		Category = "Household Joinery",
		Blurb = "Prepare a large oak cabinet.",
		Action = "preparing a large oak cabinet",
		ActiveCraftItemSdesc = "an in-progress large oak cabinet craft",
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
			new CatalogueCommodityRecipeInput(Grams: 14250.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("14250 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_large_oak_cabinet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a large oak cabinet (@medieval_domestic_large_oak_cabinet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLargePineCabinet() => new()
	{
		Metadata = new("Residual Stock/prepare large pine cabinet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_large_pine_cabinet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare large pine cabinet",
		Category = "Household Joinery",
		Blurb = "Prepare a large pine cabinet.",
		Action = "preparing a large pine cabinet",
		ActiveCraftItemSdesc = "an in-progress large pine cabinet craft",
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
			new CatalogueCommodityRecipeInput(Grams: 11625.0, Material: "pine", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("11625 grams of pine", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_large_pine_cabinet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a large pine cabinet (@medieval_domestic_large_pine_cabinet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLargeHouseholdTable() => new()
	{
		Metadata = new("Residual Stock/prepare large household table", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_large_table_surface"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare large household table",
		Category = "Household Joinery",
		Blurb = "Prepare a large household table.",
		Action = "preparing a large household table",
		ActiveCraftItemSdesc = "an in-progress large household table craft",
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
			new CatalogueCommodityRecipeInput(Grams: 27000.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("27000 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_large_table_surface", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a large household table (@medieval_domestic_large_table_surface)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLargeTravelWaterskin() => new()
	{
		Metadata = new("Residual Stock/prepare large travel waterskin", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_large_travel_waterskin", "item:medieval_industry_stock_sewing_thread"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "stitch a large travel waterskin",
		Category = "Household Leatherwork",
		Blurb = "Stitch a large travel waterskin using leather, a spool of sewing thread and beeswax.",
		Action = "stitching a large travel waterskin",
		ActiveCraftItemSdesc = "an unfinished large travel waterskin",
		Gate = CatalogueRecipeGates.HouseholdLeatherworkLeathermaking10,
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
			new(15, "$0 set|sets out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 set|sets out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 pull|pulls the waxed thread tight through paired holes and seal|seals the seams.", "$0 pull|pulls the waxed thread tight through paired holes and seal|seals the seams.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 734.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("734 grams of leather", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "beeswax", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of beeswax", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_large_travel_waterskin", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a large travel waterskin (@medieval_domestic_large_travel_waterskin)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLargeWalnutCabinet() => new()
	{
		Metadata = new("Residual Stock/prepare large walnut cabinet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_large_walnut_cabinet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare large walnut cabinet",
		Category = "Household Joinery",
		Blurb = "Prepare a large walnut cabinet.",
		Action = "preparing a large walnut cabinet",
		ActiveCraftItemSdesc = "an in-progress large walnut cabinet craft",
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
			new CatalogueCommodityRecipeInput(Grams: 13125.0, Material: "walnut", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("13125 grams of walnut", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_large_walnut_cabinet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a large walnut cabinet (@medieval_domestic_large_walnut_cabinet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLaundryBackPack() => new()
	{
		Metadata = new("Residual Stock/prepare laundry back-pack", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_laundry_back_pack", "item:medieval_industry_stock_sewing_thread"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor a linen laundry pack",
		Category = "Dressmaking",
		Blurb = "Tailor a linen laundry pack using linen and a spool of sewing thread.",
		Action = "tailoring a linen laundry pack",
		ActiveCraftItemSdesc = "an unfinished linen laundry pack",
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
			new CatalogueCommodityRecipeInput(Grams: 670.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("670 grams of linen", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_laundry_back_pack", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a linen laundry pack (@medieval_domestic_laundry_back_pack)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLaundryCarryBag() => new()
	{
		Metadata = new("Residual Stock/prepare laundry carry bag", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_laundry_carry_bag", "item:medieval_industry_stock_sewing_thread"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor a laundry carry bag",
		Category = "Dressmaking",
		Blurb = "Tailor a laundry carry bag using linen and a spool of sewing thread.",
		Action = "tailoring a laundry carry bag",
		ActiveCraftItemSdesc = "an unfinished laundry carry bag",
		Gate = CatalogueRecipeGates.DressmakingTailoring10,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 562.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("562 grams of linen", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_laundry_carry_bag", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a laundry carry bag (@medieval_domestic_laundry_carry_bag)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLaundrySortingHamper() => new()
	{
		Metadata = new("Residual Stock/prepare laundry sorting hamper", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_laundry_sorting_hamper"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "weave a laundry sorting hamper",
		Category = "Rush and Willow Work",
		Blurb = "Weave a laundry sorting hamper using willow and hemp.",
		Action = "weaving a laundry sorting hamper",
		ActiveCraftItemSdesc = "an unfinished laundry sorting hamper",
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
			new CatalogueCommodityRecipeInput(Grams: 1512.0, Material: "willow", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1512 grams of willow", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_laundry_sorting_hamper", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a laundry sorting hamper (@medieval_domestic_laundry_sorting_hamper)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLeatherBeltPouch() => new()
	{
		Metadata = new("Residual Stock/prepare leather belt pouch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_leather_belt_pouch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "stitch a leather belt pouch",
		Category = "Household Leatherwork",
		Blurb = "Stitch a leather belt pouch using leather.",
		Action = "stitching a leather belt pouch",
		ActiveCraftItemSdesc = "an unfinished leather belt pouch",
		Gate = CatalogueRecipeGates.HouseholdLeatherworkLeathermaking10,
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
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 turn|turns the edges in and stitch|stitches two short loops to the back.", "$0 turn|turns the edges in and stitch|stitches two short loops to the back.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 154.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("154 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_leather_belt_pouch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a leather belt pouch (@medieval_domestic_leather_belt_pouch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLeatherCoinPurse() => new()
	{
		Metadata = new("Residual Stock/prepare leather coin purse", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_leather_coin_purse"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "stitch a leather coin purse",
		Category = "Household Leatherwork",
		Blurb = "Stitch a leather coin purse using leather.",
		Action = "stitching a leather coin purse",
		ActiveCraftItemSdesc = "an unfinished leather coin purse",
		Gate = CatalogueRecipeGates.HouseholdLeatherworkLeathermaking10,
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
			new(30, "$0 punch|punches a line of evenly spaced holes and work|works a saddle stitch all the way round.", "$0 punch|punches a line of evenly spaced holes and work|works a saddle stitch all the way round.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 113.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("113 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_leather_coin_purse", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a leather coin purse (@medieval_domestic_leather_coin_purse)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLeatherShoulderSatchel() => new()
	{
		Metadata = new("Residual Stock/prepare leather shoulder satchel", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_leather_shoulder_satchel"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare leather shoulder satchel",
		Category = "Household Leatherwork",
		Blurb = "Prepare a leather shoulder satchel.",
		Action = "preparing a leather shoulder satchel",
		ActiveCraftItemSdesc = "an in-progress leather shoulder satchel craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingLeathermaking10,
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
			new(45, "$0 pierce|pierces the edges of the cut hide and stitch|stitches the joins.", "$0 pierce|pierces the edges of the cut hide and stitch|stitches the joins.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 390.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("390 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_leather_shoulder_satchel", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a leather shoulder satchel (@medieval_domestic_leather_shoulder_satchel)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLeatherToolRoll() => new()
	{
		Metadata = new("Residual Stock/prepare leather tool roll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_leather_tool_roll"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare leather tool roll",
		Category = "Household Leatherwork",
		Blurb = "Prepare a leather tool roll.",
		Action = "preparing a leather tool roll",
		ActiveCraftItemSdesc = "an in-progress leather tool roll craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingLeathermaking10,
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
			new(45, "$0 pierce|pierces the edges of the cut hide and stitch|stitches the joins.", "$0 pierce|pierces the edges of the cut hide and stitch|stitches the joins.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 270.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("270 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_leather_tool_roll", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a leather tool roll (@medieval_domestic_leather_tool_roll)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLeatherTravelPack() => new()
	{
		Metadata = new("Residual Stock/prepare leather travel pack", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_leather_travel_pack", "item:medieval_industry_stock_sewing_thread"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "stitch a leather travel pack",
		Category = "Household Leatherwork",
		Blurb = "Stitch a leather travel pack using leather and a spool of sewing thread.",
		Action = "stitching a leather travel pack",
		ActiveCraftItemSdesc = "an unfinished leather travel pack",
		Gate = CatalogueRecipeGates.HouseholdLeatherworkLeathermaking20,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 punch|punches a line of evenly spaced holes and work|works a saddle stitch all the way round.", "$0 punch|punches a line of evenly spaced holes and work|works a saddle stitch all the way round.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1404.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1404 grams of leather", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_leather_travel_pack", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a leather travel pack (@medieval_domestic_leather_travel_pack)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLeatherWritingWallet() => new()
	{
		Metadata = new("Residual Stock/prepare leather writing wallet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_leather_writing_wallet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare leather writing wallet",
		Category = "Household Leatherwork",
		Blurb = "Prepare a leather writing wallet.",
		Action = "preparing a leather writing wallet",
		ActiveCraftItemSdesc = "an in-progress leather writing wallet craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingLeathermaking10,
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
			new(45, "$0 pierce|pierces the edges of the cut hide and stitch|stitches the joins.", "$0 pierce|pierces the edges of the cut hide and stitch|stitches the joins.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 195.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("195 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_leather_writing_wallet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a leather writing wallet (@medieval_domestic_leather_writing_wallet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLinenArmoire() => new()
	{
		Metadata = new("Residual Stock/prepare linen armoire", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_linen_armoire"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build a linen armoire",
		Category = "Household Joinery",
		Blurb = "Build a linen armoire using oak and wrought iron.",
		Action = "building a linen armoire",
		ActiveCraftItemSdesc = "an unfinished linen armoire",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 29241.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("29241 grams of oak", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 1539.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1539 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_linen_armoire", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a linen armoire (@medieval_domestic_linen_armoire)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLinenBeltPouch() => new()
	{
		Metadata = new("Residual Stock/prepare linen belt pouch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_linen_belt_pouch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "stitch a linen belt pouch",
		Category = "Household Sewing",
		Blurb = "Stitch a linen belt pouch using linen and hemp.",
		Action = "stitching a linen belt pouch",
		ActiveCraftItemSdesc = "an unfinished linen belt pouch",
		Gate = CatalogueRecipeGates.HouseholdSewingTailoring10,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 double|doubles the seams at the corners and thread|threads a tie through the turned upper edge.", "$0 double|doubles the seams at the corners and thread|threads a tie through the turned upper edge.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of linen", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_linen_belt_pouch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a linen belt pouch (@medieval_domestic_linen_belt_pouch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLinenBreadBag() => new()
	{
		Metadata = new("Residual Stock/prepare linen bread bag", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_linen_bread_bag"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor a linen bread bag",
		Category = "Dressmaking",
		Blurb = "Tailor a linen bread bag using linen.",
		Action = "tailoring a linen bread bag",
		ActiveCraftItemSdesc = "an unfinished linen bread bag",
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
			new(30, "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 205.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("205 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_linen_bread_bag", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a linen bread bag (@medieval_domestic_linen_bread_bag)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLinenCoinPurse() => new()
	{
		Metadata = new("Residual Stock/prepare linen coin purse", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_linen_coin_purse"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "stitch a linen coin purse",
		Category = "Household Sewing",
		Blurb = "Stitch a linen coin purse using linen and hemp.",
		Action = "stitching a linen coin purse",
		ActiveCraftItemSdesc = "an unfinished linen coin purse",
		Gate = CatalogueRecipeGates.HouseholdSewingTailoring10,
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
			new(30, "$0 double|doubles the seams at the corners and thread|threads a tie through the turned upper edge.", "$0 double|doubles the seams at the corners and thread|threads a tie through the turned upper edge.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 81.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("81 grams of linen", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_linen_coin_purse", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a linen coin purse (@medieval_domestic_linen_coin_purse)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLinenCupboard() => new()
	{
		Metadata = new("Residual Stock/prepare linen cupboard", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_linen_cupboard"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build a linen cupboard",
		Category = "Household Joinery",
		Blurb = "Build a linen cupboard using oak and wrought iron.",
		Action = "building a linen cupboard",
		ActiveCraftItemSdesc = "an unfinished linen cupboard",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 15390.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("15390 grams of oak", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 810.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("810 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_linen_cupboard", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a linen cupboard (@medieval_domestic_linen_cupboard)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLinenDresser() => new()
	{
		Metadata = new("Residual Stock/prepare linen dresser", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_linen_dresser"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "shape a linen dresser",
		Category = "Household Joinery",
		Blurb = "Shape a linen dresser using beech.",
		Action = "shaping a linen dresser",
		ActiveCraftItemSdesc = "an unfinished linen dresser",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(55, "$0 lay|lays out the cut lines against the grain and pare|pares the sawn edges smooth.", "$0 lay|lays out the cut lines against the grain and pare|pares the sawn edges smooth.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 22680.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("22680 grams of beech", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_linen_dresser", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a linen dresser (@medieval_domestic_linen_dresser)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLinenKerchiefBag() => new()
	{
		Metadata = new("Residual Stock/prepare linen kerchief bag", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_linen_kerchief_bag"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor a linen kerchief bag",
		Category = "Dressmaking",
		Blurb = "Tailor a linen kerchief bag using linen.",
		Action = "tailoring a linen kerchief bag",
		ActiveCraftItemSdesc = "an unfinished linen kerchief bag",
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
			new(30, "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 173.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("173 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_linen_kerchief_bag", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a linen kerchief bag (@medieval_domestic_linen_kerchief_bag)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLinenLaundryHamper() => new()
	{
		Metadata = new("Residual Stock/prepare linen laundry hamper", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_linen_laundry_hamper", "item:medieval_industry_stock_sewing_thread"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "stitch a linen laundry hamper",
		Category = "Household Sewing",
		Blurb = "Stitch a linen laundry hamper using linen, willow and a spool of sewing thread.",
		Action = "stitching a linen laundry hamper",
		ActiveCraftItemSdesc = "an unfinished linen laundry hamper",
		Gate = CatalogueRecipeGates.HouseholdSewingTailoring15,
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
			new(15, "$0 set|sets out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 set|sets out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 bend|bends a light frame and turn|turns the hem over the rods to tie it in place.", "$0 bend|bends a light frame and turn|turns the hem over the rods to tie it in place.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 850.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("850 grams of linen", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 460.0, Material: "willow", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("460 grams of willow", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_linen_laundry_hamper", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a linen laundry hamper (@medieval_domestic_linen_laundry_hamper)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLinenPressCupboard() => new()
	{
		Metadata = new("Residual Stock/prepare linen press cupboard", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_linen_press_cupboard"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build a linen press cupboard",
		Category = "Household Joinery",
		Blurb = "Build a linen press cupboard using oak and wrought iron.",
		Action = "building a linen press cupboard",
		ActiveCraftItemSdesc = "an unfinished linen press cupboard",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 21546.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("21546 grams of oak", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 1134.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1134 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_linen_press_cupboard", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a linen press cupboard (@medieval_domestic_linen_press_cupboard)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLinenShelf() => new()
	{
		Metadata = new("Residual Stock/prepare linen shelf", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_linen_shelf"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble a linen shelf",
		Category = "Household Joinery",
		Blurb = "Assemble a linen shelf using beech and oak.",
		Action = "assembling a linen shelf",
		ActiveCraftItemSdesc = "an unfinished linen shelf",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(55, "$0 cut|cuts shoulders into the rails and draw|draws the joints tight with small hardwood pegs.", "$0 cut|cuts shoulders into the rails and draw|draws the joints tight with small hardwood pegs.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 5482.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5482 grams of beech", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 350.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("350 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_linen_shelf", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a linen shelf (@medieval_domestic_linen_shelf)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLinenShoppingBag() => new()
	{
		Metadata = new("Residual Stock/prepare linen shopping bag", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_linen_shopping_bag"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor a linen market bag",
		Category = "Dressmaking",
		Blurb = "Tailor a linen market bag using linen.",
		Action = "tailoring a linen market bag",
		ActiveCraftItemSdesc = "an unfinished linen market bag",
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
			new(30, "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 259.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("259 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_linen_shopping_bag", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a linen market bag (@medieval_domestic_linen_shopping_bag)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLinenSideboard() => new()
	{
		Metadata = new("Residual Stock/prepare linen sideboard", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_linen_sideboard"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "shape a linen sideboard",
		Category = "Household Joinery",
		Blurb = "Shape a linen sideboard using beech.",
		Action = "shaping a linen sideboard",
		ActiveCraftItemSdesc = "an unfinished linen sideboard",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 mark|marks out the outline, trim|trims the blank and pare|pares back the rough edges.", "$0 mark|marks out the outline, trim|trims the blank and pare|pares back the rough edges.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 21600.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("21600 grams of beech", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Fine Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Fine Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_linen_sideboard", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a linen sideboard (@medieval_domestic_linen_sideboard)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLinenSortingHamper() => new()
	{
		Metadata = new("Residual Stock/prepare linen sorting hamper", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_linen_sorting_hamper"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "weave a linen sorting hamper",
		Category = "Rush and Willow Work",
		Blurb = "Weave a linen sorting hamper using willow and hemp.",
		Action = "weaving a linen sorting hamper",
		ActiveCraftItemSdesc = "an unfinished linen sorting hamper",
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
			new CatalogueCommodityRecipeInput(Grams: 2268.0, Material: "willow", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2268 grams of willow", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_linen_sorting_hamper", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a linen sorting hamper (@medieval_domestic_linen_sorting_hamper)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLinenWallShelf() => new()
	{
		Metadata = new("Residual Stock/prepare linen wall shelf", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_linen_wall_shelf"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble a linen wall shelf",
		Category = "Household Joinery",
		Blurb = "Assemble a linen wall shelf using oak and beech.",
		Action = "assembling a linen wall shelf",
		ActiveCraftItemSdesc = "an unfinished linen wall shelf",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(55, "$0 cut|cuts shoulders into the rails and draw|draws the joints tight with small hardwood pegs.", "$0 cut|cuts shoulders into the rails and draw|draws the joints tight with small hardwood pegs.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 4670.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4670 grams of oak", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 298.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("298 grams of beech", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_linen_wall_shelf", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a linen wall shelf (@medieval_domestic_linen_wall_shelf)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareWeavingChest() => new()
	{
		Metadata = new("Residual Stock/prepare weaving chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_loom_accessory_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare weaving chest",
		Category = "Household Joinery",
		Blurb = "Prepare a weaving chest.",
		Action = "preparing a weaving chest",
		ActiveCraftItemSdesc = "an in-progress weaving chest craft",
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
			new CatalogueCommodityRecipeInput(Grams: 13500.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("13500 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_loom_accessory_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a weaving chest (@medieval_domestic_loom_accessory_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLoomThreadCabinet() => new()
	{
		Metadata = new("Residual Stock/prepare loom-thread cabinet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_loom_thread_cabinet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build a loom-thread cabinet",
		Category = "Household Joinery",
		Blurb = "Build a loom-thread cabinet using beech and wrought iron.",
		Action = "building a loom-thread cabinet",
		ActiveCraftItemSdesc = "an unfinished loom-thread cabinet",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry30,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(100, "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 14877.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("14877 grams of beech", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 783.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("783 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_loom_thread_cabinet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a loom-thread cabinet (@medieval_domestic_loom_thread_cabinet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLowStorageBench() => new()
	{
		Metadata = new("Residual Stock/prepare low storage bench", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_low_bench_surface"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare low storage bench",
		Category = "Household Joinery",
		Blurb = "Prepare a low storage bench.",
		Action = "preparing a low storage bench",
		ActiveCraftItemSdesc = "an in-progress low storage bench craft",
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
			new(45, "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 13500.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("13500 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_low_bench_surface", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a low storage bench (@medieval_domestic_low_bench_surface)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSetOfLowBookShelves() => new()
	{
		Metadata = new("Residual Stock/prepare set of low book shelves", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_low_book_shelves"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare set of low book shelves",
		Category = "Household Joinery",
		Blurb = "Prepare a set of low book shelves.",
		Action = "preparing a set of low book shelves",
		ActiveCraftItemSdesc = "an in-progress set of low book shelves craft",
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
			new(45, "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 4050.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4050 grams of beech", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_low_book_shelves", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a set of low book shelves (@medieval_domestic_low_book_shelves)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLowChamberSideboard() => new()
	{
		Metadata = new("Residual Stock/prepare low chamber sideboard", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_low_chamber_sideboard"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare low chamber sideboard",
		Category = "Household Joinery",
		Blurb = "Prepare a low chamber sideboard.",
		Action = "preparing a low chamber sideboard",
		ActiveCraftItemSdesc = "an in-progress low chamber sideboard craft",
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
			new CatalogueCommodityRecipeInput(Grams: 11250.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("11250 grams of beech", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_low_chamber_sideboard", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a low chamber sideboard (@medieval_domestic_low_chamber_sideboard)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMarketPurse() => new()
	{
		Metadata = new("Residual Stock/prepare market purse", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_market_purse"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "stitch a market purse",
		Category = "Household Sewing",
		Blurb = "Stitch a market purse using canvas and hemp.",
		Action = "stitching a market purse",
		ActiveCraftItemSdesc = "an unfinished market purse",
		Gate = CatalogueRecipeGates.HouseholdSewingTailoring10,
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
			new(30, "$0 double|doubles the seams at the corners and thread|threads a tie through the turned upper edge.", "$0 double|doubles the seams at the corners and thread|threads a tie through the turned upper edge.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 103.0, Material: "canvas", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("103 grams of canvas", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_market_purse", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a market purse (@medieval_domestic_market_purse)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMarketToteBag() => new()
	{
		Metadata = new("Residual Stock/prepare market tote bag", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_market_tote", "item:medieval_industry_stock_sewing_thread"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor a canvas market bag",
		Category = "Dressmaking",
		Blurb = "Tailor a canvas market bag using canvas and a spool of sewing thread.",
		Action = "tailoring a canvas market bag",
		ActiveCraftItemSdesc = "an unfinished canvas market bag",
		Gate = CatalogueRecipeGates.DressmakingTailoring10,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 324.0, Material: "canvas", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("324 grams of canvas", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_market_tote", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a canvas market bag (@medieval_domestic_market_tote)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMedicineCupboard() => new()
	{
		Metadata = new("Residual Stock/prepare medicine cupboard", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_medicine_cupboard"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build a medicine cupboard",
		Category = "Household Joinery",
		Blurb = "Build a medicine cupboard using cedar and wrought iron.",
		Action = "building a medicine cupboard",
		ActiveCraftItemSdesc = "an unfinished medicine cupboard",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 8413.0, Material: "cedar", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8413 grams of cedar", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 443.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("443 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_medicine_cupboard", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a medicine cupboard (@medieval_domestic_medicine_cupboard)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMedicineNightstand() => new()
	{
		Metadata = new("Residual Stock/prepare medicine nightstand", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_medicine_nightstand"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble a medicine nightstand",
		Category = "Household Joinery",
		Blurb = "Assemble a medicine nightstand using cedar and beech.",
		Action = "assembling a medicine nightstand",
		ActiveCraftItemSdesc = "an unfinished medicine nightstand",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 cut|cuts shoulders into the rails and draw|draws the joints tight with small hardwood pegs.", "$0 cut|cuts shoulders into the rails and draw|draws the joints tight with small hardwood pegs.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 5685.0, Material: "cedar", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5685 grams of cedar", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 363.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("363 grams of beech", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_medicine_nightstand", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a medicine nightstand (@medieval_domestic_medicine_nightstand)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMedicinePacket() => new()
	{
		Metadata = new("Residual Stock/prepare medicine packet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_medicine_packet", "item:medieval_industry_stock_rag_paper_sheet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "fold a medicine packet",
		Category = "Clerks' Supplies",
		Blurb = "Fold a medicine packet using a rag-paper sheet.",
		Action = "folding a medicine packet",
		ActiveCraftItemSdesc = "an unfinished medicine packet",
		Gate = CatalogueRecipeGates.ClerksSuppliesScribing10,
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
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 align|aligns the cut edges and press|presses a sharp crease along each fold.", "$0 align|aligns the cut edges and press|presses a sharp crease along each fold.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_rag_paper_sheet", Quantity: 2) { Compatibility = new("2x a rag-paper sheet (@medieval_industry_stock_rag_paper_sheet)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_medicine_packet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a medicine packet (@medieval_domestic_medicine_packet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMedicinePouch() => new()
	{
		Metadata = new("Residual Stock/prepare medicine pouch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_medicine_pouch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "stitch a medicine pouch",
		Category = "Household Sewing",
		Blurb = "Stitch a medicine pouch using linen and hemp.",
		Action = "stitching a medicine pouch",
		ActiveCraftItemSdesc = "an unfinished medicine pouch",
		Gate = CatalogueRecipeGates.HouseholdSewingTailoring10,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 double|doubles the seams at the corners and thread|threads a tie through the turned upper edge.", "$0 double|doubles the seams at the corners and thread|threads a tie through the turned upper edge.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 86.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("86 grams of linen", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_medicine_pouch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a medicine pouch (@medieval_domestic_medicine_pouch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMedicineSatchel() => new()
	{
		Metadata = new("Residual Stock/prepare medicine satchel", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_medicine_satchel", "item:medieval_industry_stock_sewing_thread"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "stitch a medicine satchel",
		Category = "Household Leatherwork",
		Blurb = "Stitch a medicine satchel using leather and a spool of sewing thread.",
		Action = "stitching a medicine satchel",
		ActiveCraftItemSdesc = "an unfinished medicine satchel",
		Gate = CatalogueRecipeGates.HouseholdLeatherworkLeathermaking10,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 punch|punches a line of evenly spaced holes and work|works a saddle stitch all the way round.", "$0 punch|punches a line of evenly spaced holes and work|works a saddle stitch all the way round.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 626.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("626 grams of leather", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_medicine_satchel", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a medicine satchel (@medieval_domestic_medicine_satchel)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMendingSatchel() => new()
	{
		Metadata = new("Residual Stock/prepare mending satchel", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_mending_satchel", "item:medieval_industry_stock_sewing_thread"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor a mending satchel",
		Category = "Dressmaking",
		Blurb = "Tailor a mending satchel using canvas and a spool of sewing thread.",
		Action = "tailoring a mending satchel",
		ActiveCraftItemSdesc = "an unfinished mending satchel",
		Gate = CatalogueRecipeGates.DressmakingTailoring10,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 410.0, Material: "canvas", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("410 grams of canvas", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_mending_satchel", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a mending satchel (@medieval_domestic_mending_satchel)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMiniatureSewingBox() => new()
	{
		Metadata = new("Residual Stock/prepare miniature sewing box", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_miniature_sewing_box"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build a miniature sewing box",
		Category = "Household Joinery",
		Blurb = "Build a miniature sewing box using pine and wrought iron.",
		Action = "building a miniature sewing box",
		ActiveCraftItemSdesc = "an unfinished miniature sewing box",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 369.0, Material: "pine", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("369 grams of pine", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 19.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("19 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_miniature_sewing_box", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a miniature sewing box (@medieval_domestic_miniature_sewing_box)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMothHerbSachet() => new()
	{
		Metadata = new("Residual Stock/prepare moth-herb sachet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_moth_herb_sachet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare moth-herb sachet",
		Category = "Household Sewing",
		Blurb = "Prepare a moth-herb sachet.",
		Action = "preparing a moth-herb sachet",
		ActiveCraftItemSdesc = "an in-progress moth-herb sachet craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingTailoring10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(45, "$0 fold|folds the cut cloth over and stitch|stitches the sides and opening.", "$0 fold|folds the cut cloth over and stitch|stitches the sides and opening.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 23.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("23 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_moth_herb_sachet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a moth-herb sachet (@medieval_domestic_moth_herb_sachet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNarrowBeechCupRack() => new()
	{
		Metadata = new("Residual Stock/prepare narrow beech cup rack", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_narrow_beech_cup_rack"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare narrow beech cup rack",
		Category = "Household Joinery",
		Blurb = "Prepare a narrow beech cup rack.",
		Action = "preparing a narrow beech cup rack",
		ActiveCraftItemSdesc = "an in-progress narrow beech cup rack craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCarpentry10,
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
			new(45, "$0 cut|cuts the parts to length and bore|bores the holes for the pegs.", "$0 cut|cuts the parts to length and bore|bores the holes for the pegs.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 3600.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3600 grams of beech", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Auger", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Auger tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_narrow_beech_cup_rack", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a narrow beech cup rack (@medieval_domestic_narrow_beech_cup_rack)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNarrowCloakCupboard() => new()
	{
		Metadata = new("Residual Stock/prepare narrow cloak cupboard", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_narrow_cloak_cupboard"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare narrow cloak cupboard",
		Category = "Household Joinery",
		Blurb = "Prepare a narrow cloak cupboard.",
		Action = "preparing a narrow cloak cupboard",
		ActiveCraftItemSdesc = "an in-progress narrow cloak cupboard craft",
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
			new CatalogueCommodityRecipeInput(Grams: 13875.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("13875 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_narrow_cloak_cupboard", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a narrow cloak cupboard (@medieval_domestic_narrow_cloak_cupboard)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNarrowHerbShelf() => new()
	{
		Metadata = new("Residual Stock/prepare narrow herb shelf", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_narrow_herb_shelf"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare narrow herb shelf",
		Category = "Household Joinery",
		Blurb = "Prepare a narrow herb shelf.",
		Action = "preparing a narrow herb shelf",
		ActiveCraftItemSdesc = "an in-progress narrow herb shelf craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCarpentry10,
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
			new(45, "$0 cut|cuts out the rough shape and pare|pares the edges smooth.", "$0 cut|cuts out the rough shape and pare|pares the edges smooth.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1875.0, Material: "cedar", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1875 grams of cedar", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Fine Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Fine Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_narrow_herb_shelf", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a narrow herb shelf (@medieval_domestic_narrow_herb_shelf)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNarrowLampRack() => new()
	{
		Metadata = new("Residual Stock/prepare narrow lamp rack", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_narrow_lamp_rack"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble a narrow lamp rack",
		Category = "Household Joinery",
		Blurb = "Assemble a narrow lamp rack using oak and beech.",
		Action = "assembling a narrow lamp rack",
		ActiveCraftItemSdesc = "an unfinished narrow lamp rack",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(55, "$0 cut|cuts shoulders into the rails and draw|draws the joints tight with small hardwood pegs.", "$0 cut|cuts shoulders into the rails and draw|draws the joints tight with small hardwood pegs.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 5482.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5482 grams of oak", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 350.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("350 grams of beech", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_narrow_lamp_rack", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a narrow lamp rack (@medieval_domestic_narrow_lamp_rack)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNarrowOakShelfRack() => new()
	{
		Metadata = new("Residual Stock/prepare narrow oak shelf rack", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_narrow_oak_shelf_rack"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare narrow oak shelf rack",
		Category = "Household Joinery",
		Blurb = "Prepare a narrow oak shelf rack.",
		Action = "preparing a narrow oak shelf rack",
		ActiveCraftItemSdesc = "an in-progress narrow oak shelf rack craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCarpentry10,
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
			new(45, "$0 cut|cuts the parts to length and bore|bores the holes for the pegs.", "$0 cut|cuts the parts to length and bore|bores the holes for the pegs.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 4800.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4800 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Auger", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Auger tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_narrow_oak_shelf_rack", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a narrow oak shelf rack (@medieval_domestic_narrow_oak_shelf_rack)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNarrowPinePantryRack() => new()
	{
		Metadata = new("Residual Stock/prepare narrow pine pantry rack", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_narrow_pine_pantry_rack"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare narrow pine pantry rack",
		Category = "Household Joinery",
		Blurb = "Prepare a narrow pine pantry rack.",
		Action = "preparing a narrow pine pantry rack",
		ActiveCraftItemSdesc = "an in-progress narrow pine pantry rack craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCarpentry10,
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
			new(45, "$0 cut|cuts the parts to length and bore|bores the holes for the pegs.", "$0 cut|cuts the parts to length and bore|bores the holes for the pegs.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 3900.0, Material: "pine", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3900 grams of pine", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Auger", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Auger tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_narrow_pine_pantry_rack", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a narrow pine pantry rack (@medieval_domestic_narrow_pine_pantry_rack)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNarrowScrollRack() => new()
	{
		Metadata = new("Residual Stock/prepare narrow scroll rack", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_narrow_scroll_rack"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare narrow scroll rack",
		Category = "Household Joinery",
		Blurb = "Prepare a narrow scroll rack.",
		Action = "preparing a narrow scroll rack",
		ActiveCraftItemSdesc = "an in-progress narrow scroll rack craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCarpentry10,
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
			new(45, "$0 cut|cuts the parts to length and bore|bores the holes for the pegs.", "$0 cut|cuts the parts to length and bore|bores the holes for the pegs.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 3750.0, Material: "cedar", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3750 grams of cedar", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Auger", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Auger tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_narrow_scroll_rack", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a narrow scroll rack (@medieval_domestic_narrow_scroll_rack)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNarrowShoeRack() => new()
	{
		Metadata = new("Residual Stock/prepare narrow shoe rack", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_narrow_shoe_rack"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare narrow shoe rack",
		Category = "Household Joinery",
		Blurb = "Prepare a narrow shoe rack.",
		Action = "preparing a narrow shoe rack",
		ActiveCraftItemSdesc = "an in-progress narrow shoe rack craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCarpentry10,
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
			new(45, "$0 cut|cuts the parts to length and bore|bores the holes for the pegs.", "$0 cut|cuts the parts to length and bore|bores the holes for the pegs.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 2400.0, Material: "pine", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2400 grams of pine", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Auger", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Auger tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_narrow_shoe_rack", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a narrow shoe rack (@medieval_domestic_narrow_shoe_rack)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNarrowSpiceCupboard() => new()
	{
		Metadata = new("Residual Stock/prepare narrow spice cupboard", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_narrow_spice_cupboard"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build a narrow spice cupboard",
		Category = "Household Joinery",
		Blurb = "Build a narrow spice cupboard using cedar and wrought iron.",
		Action = "building a narrow spice cupboard",
		ActiveCraftItemSdesc = "an unfinished narrow spice cupboard",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 6361.0, Material: "cedar", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("6361 grams of cedar", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 335.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("335 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_narrow_spice_cupboard", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a narrow spice cupboard (@medieval_domestic_narrow_spice_cupboard)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNeedleworkPouch() => new()
	{
		Metadata = new("Residual Stock/prepare needlework pouch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_needlework_pouch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "stitch a needlework pouch",
		Category = "Household Sewing",
		Blurb = "Stitch a needlework pouch using linen and hemp.",
		Action = "stitching a needlework pouch",
		ActiveCraftItemSdesc = "an unfinished needlework pouch",
		Gate = CatalogueRecipeGates.HouseholdSewingTailoring10,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 double|doubles the seams at the corners and thread|threads a tie through the turned upper edge.", "$0 double|doubles the seams at the corners and thread|threads a tie through the turned upper edge.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 76.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("76 grams of linen", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_needlework_pouch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a needlework pouch (@medieval_domestic_needlework_pouch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNeedleworkStandDrawer() => new()
	{
		Metadata = new("Residual Stock/prepare needlework stand drawer", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_needlework_stand_drawer"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build a little beech sewing stand",
		Category = "Household Joinery",
		Blurb = "Build a little beech sewing stand using beech and wrought iron.",
		Action = "building a little beech sewing stand",
		ActiveCraftItemSdesc = "an unfinished little beech sewing stand",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 3694.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3694 grams of beech", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 194.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("194 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_needlework_stand_drawer", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a little beech sewing stand (@medieval_domestic_needlework_stand_drawer)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNeedlePacket() => new()
	{
		Metadata = new("Residual Stock/prepare needle packet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_needle_packet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "hem a needle packet",
		Category = "Household Sewing",
		Blurb = "Hem a needle packet using linen.",
		Action = "hemming a needle packet",
		ActiveCraftItemSdesc = "an unfinished needle packet",
		Gate = CatalogueRecipeGates.HouseholdSewingTailoring10,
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
			new(30, "$0 square|squares the cut piece along the weave and sew|sews down a narrow double hem.", "$0 square|squares the cut piece along the weave and sew|sews down a narrow double hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 19.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("19 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_needle_packet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a needle packet (@medieval_domestic_needle_packet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNeedlePurse() => new()
	{
		Metadata = new("Residual Stock/prepare needle purse", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_needle_purse"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "stitch a needle purse",
		Category = "Household Sewing",
		Blurb = "Stitch a needle purse using linen and hemp.",
		Action = "stitching a needle purse",
		ActiveCraftItemSdesc = "an unfinished needle purse",
		Gate = CatalogueRecipeGates.HouseholdSewingTailoring10,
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
			new(30, "$0 double|doubles the seams at the corners and thread|threads a tie through the turned upper edge.", "$0 double|doubles the seams at the corners and thread|threads a tie through the turned upper edge.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 65.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("65 grams of linen", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_needle_purse", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a needle purse (@medieval_domestic_needle_purse)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNurseryChest() => new()
	{
		Metadata = new("Residual Stock/prepare nursery chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_nursery_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare nursery chest",
		Category = "Household Joinery",
		Blurb = "Prepare a nursery chest.",
		Action = "preparing a nursery chest",
		ActiveCraftItemSdesc = "an in-progress nursery chest craft",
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
			new CatalogueCommodityRecipeInput(Grams: 10500.0, Material: "pine", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("10500 grams of pine", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_nursery_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a nursery chest (@medieval_domestic_nursery_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareOakChestOfDrawers() => new()
	{
		Metadata = new("Residual Stock/prepare oak chest of drawers", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_domestic_oak_chest_of_drawers"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare oak chest of drawers",
		Category = "Household Joinery",
		Blurb = "Prepare an oak chest of drawers.",
		Action = "preparing an oak chest of drawers",
		ActiveCraftItemSdesc = "an in-progress oak chest of drawers craft",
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
			new CatalogueCommodityRecipeInput(Grams: 18000.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("18000 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_domestic_oak_chest_of_drawers", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an oak chest of drawers (@medieval_domestic_oak_chest_of_drawers)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};
}
