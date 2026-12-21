#nullable enable

using MudSharp.Body;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.RPG.Checks;

namespace DatabaseSeeder.Seeders;

public static partial class Recipes08Stock
{
	public static CatalogueRecipeDefinition ResidualStockPrepareCarvedWoodenMinbar() => new()
	{
		Metadata = new("Residual Stock/prepare carved wooden minbar", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_islamic_wooden_minbar_steps"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare carved wooden minbar",
		Category = "Household Joinery",
		Blurb = "Prepare a carved wooden minbar.",
		Action = "preparing a carved wooden minbar",
		ActiveCraftItemSdesc = "an in-progress carved wooden minbar craft",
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
			new CatalogueCommodityRecipeInput(Grams: 27000.0, Material: "walnut", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("27000 grams of walnut", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_islamic_wooden_minbar_steps", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a carved wooden minbar (@medieval_islamic_wooden_minbar_steps)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePlainColourCottonRobe() => new()
	{
		Metadata = new("Residual Stock/prepare plain $colour cotton robe", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_jain_white_ascetic_robe"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare plain $colour cotton robe",
		Category = "Vestments and Robes",
		Blurb = "Prepare a plain $colour cotton robe.",
		Action = "preparing a plain $colour cotton robe",
		ActiveCraftItemSdesc = "an in-progress plain $colour cotton robe craft",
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
			new(45, "$0 align|aligns the edges of the cloth and sew|sews the long seams.", "$0 align|aligns the edges of the cloth and sew|sews the long seams.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 315.0, Material: "cotton", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("315 grams of cotton", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jain_white_ascetic_robe", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a plain $colour cotton robe (@medieval_jain_white_ascetic_robe)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourCottonShoulderWrap() => new()
	{
		Metadata = new("Residual Stock/prepare $colour cotton shoulder wrap", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_jain_white_shoulder_wrap"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare $colour cotton shoulder wrap",
		Category = "Dressmaking",
		Blurb = "Prepare a $colour cotton shoulder wrap.",
		Action = "preparing a $colour cotton shoulder wrap",
		ActiveCraftItemSdesc = "an in-progress $colour cotton shoulder wrap craft",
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
			new CatalogueCommodityRecipeInput(Grams: 120.0, Material: "cotton", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("120 grams of cotton", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jain_white_shoulder_wrap", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour cotton shoulder wrap (@medieval_jain_white_shoulder_wrap)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBlackEboshiCap() => new()
	{
		Metadata = new("Residual Stock/prepare black eboshi cap", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_japanese_eboshi"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare black eboshi cap",
		Category = "Caps and Hoods",
		Blurb = "Prepare a black eboshi cap.",
		Action = "preparing a black eboshi cap",
		ActiveCraftItemSdesc = "an in-progress black eboshi cap craft",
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
			new(45, "$0 cut|cuts out the pieces and shape|shapes the crown with close stitches.", "$0 cut|cuts out the pieces and shape|shapes the crown with close stitches.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 60.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("60 grams of silk", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_japanese_eboshi", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a black eboshi cap (@medieval_japanese_eboshi)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourHakama() => new()
	{
		Metadata = new("Residual Stock/prepare $colour hakama", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_japanese_hakama"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare $colour hakama",
		Category = "Dressmaking",
		Blurb = "Prepare a pair of $colour hakama.",
		Action = "preparing a pair of $colour hakama",
		ActiveCraftItemSdesc = "an in-progress pair of $colour hakama craft",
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
			new CatalogueCommodityRecipeInput(Grams: 315.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("315 grams of silk", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_japanese_hakama", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pair of $colour hakama (@medieval_japanese_hakama)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourLinenHeadcloth() => new()
	{
		Metadata = new("Residual Stock/prepare $colour linen headcloth", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_japanese_headcloth"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare $colour linen headcloth",
		Category = "Dressmaking",
		Blurb = "Prepare a $colour linen headcloth.",
		Action = "preparing a $colour linen headcloth",
		ActiveCraftItemSdesc = "an in-progress $colour linen headcloth craft",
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
			new CatalogueCommodityRecipeInput(Grams: 68.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("68 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_japanese_headcloth", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour linen headcloth (@medieval_japanese_headcloth)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareHempSandals() => new()
	{
		Metadata = new("Residual Stock/prepare hemp sandals", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_japanese_hemp_sandals"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare hemp sandals",
		Category = "Shoes and Pattens",
		Blurb = "Prepare a pair of hemp sandals.",
		Action = "preparing a pair of hemp sandals",
		ActiveCraftItemSdesc = "an in-progress pair of hemp sandals craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCobbling10,
		CheckTraitChoices = ["Cobbling", "Weaving"],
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
			new(45, "$0 work|works the fibres into the soles and fasten|fastens the uppers.", "$0 work|works the fibres into the soles and fasten|fastens the uppers.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 135.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("135 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_japanese_hemp_sandals", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pair of hemp sandals (@medieval_japanese_hemp_sandals)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareHempWorkApron() => new()
	{
		Metadata = new("Residual Stock/prepare hemp work apron", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_japanese_hemp_work_apron"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare hemp work apron",
		Category = "Dressmaking",
		Blurb = "Prepare a hemp work apron.",
		Action = "preparing a hemp work apron",
		ActiveCraftItemSdesc = "an in-progress hemp work apron craft",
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
			new(45, "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 128.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("128 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_japanese_hemp_work_apron", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a hemp work apron (@medieval_japanese_hemp_work_apron)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourHitatareRobe() => new()
	{
		Metadata = new("Residual Stock/prepare $colour hitatare robe", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_japanese_hitatare"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare $colour hitatare robe",
		Category = "Vestments and Robes",
		Blurb = "Prepare a $colour hitatare robe.",
		Action = "preparing a $colour hitatare robe",
		ActiveCraftItemSdesc = "an in-progress $colour hitatare robe craft",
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
			new(45, "$0 align|aligns the edges of the cloth and sew|sews the long seams.", "$0 align|aligns the edges of the cloth and sew|sews the long seams.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 465.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("465 grams of silk", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_japanese_hitatare", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour hitatare robe (@medieval_japanese_hitatare)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareFineColourKariginuRobe() => new()
	{
		Metadata = new("Residual Stock/prepare fine $colour kariginu robe", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_japanese_kariginu"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare fine $colour kariginu robe",
		Category = "Vestments and Robes",
		Blurb = "Prepare a fine $colour kariginu robe.",
		Action = "preparing a fine $colour kariginu robe",
		ActiveCraftItemSdesc = "an in-progress fine $colour kariginu robe craft",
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
			new(45, "$0 align|aligns the edges of the cloth and sew|sews the long seams.", "$0 align|aligns the edges of the cloth and sew|sews the long seams.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 465.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("465 grams of silk", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_japanese_kariginu", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fine $colour kariginu robe (@medieval_japanese_kariginu)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourKosodeRobe() => new()
	{
		Metadata = new("Residual Stock/prepare $colour kosode robe", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_japanese_kosode"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare $colour kosode robe",
		Category = "Vestments and Robes",
		Blurb = "Prepare a $colour kosode robe.",
		Action = "preparing a $colour kosode robe",
		ActiveCraftItemSdesc = "an in-progress $colour kosode robe craft",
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
			new(45, "$0 align|aligns the edges of the cloth and sew|sews the long seams.", "$0 align|aligns the edges of the cloth and sew|sews the long seams.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 420.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("420 grams of silk", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_japanese_kosode", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour kosode robe (@medieval_japanese_kosode)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourSuikanRobe() => new()
	{
		Metadata = new("Residual Stock/prepare $colour suikan robe", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_japanese_suikan"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare $colour suikan robe",
		Category = "Vestments and Robes",
		Blurb = "Prepare a $colour suikan robe.",
		Action = "preparing a $colour suikan robe",
		ActiveCraftItemSdesc = "an in-progress $colour suikan robe craft",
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
			new(45, "$0 align|aligns the edges of the cloth and sew|sews the long seams.", "$0 align|aligns the edges of the cloth and sew|sews the long seams.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 450.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("450 grams of silk", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_japanese_suikan", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour suikan robe (@medieval_japanese_suikan)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareFineColourUchigiRobe() => new()
	{
		Metadata = new("Residual Stock/prepare fine $colour uchigi robe", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_japanese_uchigi"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare fine $colour uchigi robe",
		Category = "Vestments and Robes",
		Blurb = "Prepare a fine $colour uchigi robe.",
		Action = "preparing a fine $colour uchigi robe",
		ActiveCraftItemSdesc = "an in-progress fine $colour uchigi robe craft",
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
			new(45, "$0 align|aligns the edges of the cloth and sew|sews the long seams.", "$0 align|aligns the edges of the cloth and sew|sews the long seams.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 480.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("480 grams of silk", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_japanese_uchigi", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fine $colour uchigi robe (@medieval_japanese_uchigi)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourWorkHakama() => new()
	{
		Metadata = new("Residual Stock/prepare $colour work hakama", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_japanese_work_hakama"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare $colour work hakama",
		Category = "Dressmaking",
		Blurb = "Prepare a pair of $colour work hakama.",
		Action = "preparing a pair of $colour work hakama",
		ActiveCraftItemSdesc = "an in-progress pair of $colour work hakama craft",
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
			new CatalogueCommodityRecipeInput(Grams: 285.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("285 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_japanese_work_hakama", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pair of $colour work hakama (@medieval_japanese_work_hakama)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePlainColourWorkKosode() => new()
	{
		Metadata = new("Residual Stock/prepare plain $colour work kosode", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_japanese_work_kosode"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare plain $colour work kosode",
		Category = "Dressmaking",
		Blurb = "Prepare a plain $colour work kosode.",
		Action = "preparing a plain $colour work kosode",
		ActiveCraftItemSdesc = "an in-progress plain $colour work kosode craft",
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
			new(45, "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 360.0, Material: "ramie", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("360 grams of ramie", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_japanese_work_kosode", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a plain $colour work kosode (@medieval_japanese_work_kosode)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourYumakiWaistWrap() => new()
	{
		Metadata = new("Residual Stock/prepare $colour yumaki waist wrap", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_japanese_yumaki_wrap"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare $colour yumaki waist wrap",
		Category = "Dressmaking",
		Blurb = "Prepare a $colour yumaki waist wrap.",
		Action = "preparing a $colour yumaki waist wrap",
		ActiveCraftItemSdesc = "an in-progress $colour yumaki waist wrap craft",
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
			new CatalogueCommodityRecipeInput(Grams: 143.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("143 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_japanese_yumaki_wrap", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour yumaki waist wrap (@medieval_japanese_yumaki_wrap)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBimahReadingTable() => new()
	{
		Metadata = new("Residual Stock/prepare bimah reading table", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_jewish_bimah_table"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bimah reading table",
		Category = "Household Joinery",
		Blurb = "Prepare a bimah reading table.",
		Action = "preparing a bimah reading table",
		ActiveCraftItemSdesc = "an in-progress bimah reading table craft",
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
			new CatalogueCommodityRecipeInput(Grams: 19500.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("19500 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jewish_bimah_table", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bimah reading table (@medieval_jewish_bimah_table)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBronzeSevenBranchedLampstand() => new()
	{
		Metadata = new("Residual Stock/prepare bronze seven-branched lampstand", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_jewish_bronze_lampstand"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bronze seven-branched lampstand",
		Category = "Household Metalwork",
		Blurb = "Prepare a bronze seven-branched lampstand.",
		Action = "preparing a bronze seven-branched lampstand",
		ActiveCraftItemSdesc = "an in-progress bronze seven-branched lampstand craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingBlacksmithing10,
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
			new(45, "$0 raise|raises the metal over the stake and smooth|smooths out the hammer marks.", "$0 raise|raises the metal over the stake and smooth|smooths out the hammer marks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 3900.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3900 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Ball Stake", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Ball Stake tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jewish_bronze_lampstand", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze seven-branched lampstand (@medieval_jewish_bronze_lampstand)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareGenizahChest() => new()
	{
		Metadata = new("Residual Stock/prepare genizah chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_jewish_genizah_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare genizah chest",
		Category = "Household Joinery",
		Blurb = "Prepare a genizah chest.",
		Action = "preparing a genizah chest",
		ActiveCraftItemSdesc = "an in-progress genizah chest craft",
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
			new CatalogueCommodityRecipeInput(Grams: 13875.0, Material: "cedar", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("13875 grams of cedar", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jewish_genizah_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a genizah chest (@medieval_jewish_genizah_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareMemorialBeeswaxCandle() => new()
	{
		Metadata = new("Residual Stock/prepare memorial beeswax candle", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_jewish_memorial_candle"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "dip a memorial beeswax candle",
		Category = "Candles and Wicks",
		Blurb = "Dip a memorial beeswax candle using beeswax and linen.",
		Action = "dipping a memorial beeswax candle",
		ActiveCraftItemSdesc = "an unfinished memorial beeswax candle",
		Gate = CatalogueRecipeGates.CandlesAndWicksCandlemaking10,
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
			new(30, "$0 draw|draws a wick repeatedly through the warm wax and straighten|straightens it as it cools.", "$0 draw|draws a wick repeatedly through the warm wax and straighten|straightens it as it cools.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 187.0, Material: "beeswax", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("187 grams of beeswax", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 8.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jewish_memorial_candle", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a memorial beeswax candle (@medieval_jewish_memorial_candle)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNerTamidLamp() => new()
	{
		Metadata = new("Residual Stock/prepare ner tamid lamp", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_jewish_ner_tamid_lamp"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare ner tamid lamp",
		Category = "Household Metalwork",
		Blurb = "Prepare a ner tamid lamp.",
		Action = "preparing a ner tamid lamp",
		ActiveCraftItemSdesc = "an in-progress ner tamid lamp craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingBlacksmithing10,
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
			new(45, "$0 raise|raises the metal over the stake and smooth|smooths out the hammer marks.", "$0 raise|raises the metal over the stake and smooth|smooths out the hammer marks.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 900.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("900 grams of brass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Ball Stake", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Ball Stake tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jewish_ner_tamid_lamp", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a ner tamid lamp (@medieval_jewish_ner_tamid_lamp)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSynagogueReadingLectern() => new()
	{
		Metadata = new("Residual Stock/prepare synagogue reading lectern", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_jewish_reading_lectern"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare synagogue reading lectern",
		Category = "Household Joinery",
		Blurb = "Prepare a synagogue reading lectern.",
		Action = "preparing a synagogue reading lectern",
		ActiveCraftItemSdesc = "an in-progress synagogue reading lectern craft",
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
			new CatalogueCommodityRecipeInput(Grams: 5400.0, Material: "walnut", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5400 grams of walnut", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jewish_reading_lectern", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a synagogue reading lectern (@medieval_jewish_reading_lectern)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareDarkWoolScholarSRobe() => new()
	{
		Metadata = new("Residual Stock/prepare dark wool scholar's robe", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_jewish_scholars_robe"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a dark wool scholar's robe",
		Category = "Vestments and Robes",
		Blurb = "Sew a dark wool scholar's robe using wool and a spool of sewing thread.",
		Action = "sewing a dark wool scholar's robe",
		ActiveCraftItemSdesc = "an unfinished dark wool scholar's robe",
		Gate = CatalogueRecipeGates.VestmentsAndRobesTailoring20,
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
			new(55, "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 886.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("886 grams of wool", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jewish_scholars_robe", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a dark wool scholar's robe (@medieval_jewish_scholars_robe)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareTorahScrollCabinet() => new()
	{
		Metadata = new("Residual Stock/prepare Torah scroll cabinet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_jewish_scroll_cabinet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Torah scroll cabinet",
		Category = "Household Joinery",
		Blurb = "Prepare a Torah scroll cabinet.",
		Action = "preparing a Torah scroll cabinet",
		ActiveCraftItemSdesc = "an in-progress Torah scroll cabinet craft",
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
			new CatalogueCommodityRecipeInput(Grams: 18000.0, Material: "cedar", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("18000 grams of cedar", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jewish_scroll_cabinet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Torah scroll cabinet (@medieval_jewish_scroll_cabinet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareWoodenScrollRest() => new()
	{
		Metadata = new("Residual Stock/prepare wooden scroll rest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_jewish_scroll_rest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "shape a wooden scroll rest",
		Category = "Household Joinery",
		Blurb = "Shape a wooden scroll rest using boxwood.",
		Action = "shaping a wooden scroll rest",
		ActiveCraftItemSdesc = "an unfinished wooden scroll rest",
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
			new CatalogueCommodityRecipeInput(Grams: 972.0, Material: "boxwood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("972 grams of boxwood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jewish_scroll_rest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a wooden scroll rest (@medieval_jewish_scroll_rest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourWoolSkullcap() => new()
	{
		Metadata = new("Residual Stock/prepare $colour wool skullcap", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_jewish_skullcap"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a wool skullcap",
		Category = "Caps and Hoods",
		Blurb = "Sew a wool skullcap using wool.",
		Action = "sewing a wool skullcap",
		ActiveCraftItemSdesc = "an unfinished wool skullcap",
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
			new CatalogueCommodityRecipeInput(Grams: 65.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("65 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jewish_skullcap", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour wool skullcap (@medieval_jewish_skullcap)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSynagogueBench() => new()
	{
		Metadata = new("Residual Stock/prepare synagogue bench", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_jewish_synagogue_bench"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare synagogue bench",
		Category = "Household Joinery",
		Blurb = "Prepare a synagogue bench.",
		Action = "preparing a synagogue bench",
		ActiveCraftItemSdesc = "an in-progress synagogue bench craft",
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
			new CatalogueCommodityRecipeInput(Grams: 16500.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("16500 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jewish_synagogue_bench", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a synagogue bench (@medieval_jewish_synagogue_bench)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColour1WoolTallitGadol() => new()
	{
		Metadata = new("Residual Stock/prepare $colour1 wool tallit gadol", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_jewish_tallit_gadol"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a wool tallit gadol",
		Category = "Vestments and Robes",
		Blurb = "Sew a wool tallit gadol using wool and a spool of sewing thread.",
		Action = "sewing a wool tallit gadol",
		ActiveCraftItemSdesc = "an unfinished wool tallit gadol",
		Gate = CatalogueRecipeGates.VestmentsAndRobesTailoring10,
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
			new(30, "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 454.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("454 grams of wool", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jewish_tallit_gadol", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour1 wool tallit gadol (@medieval_jewish_tallit_gadol)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourWoolTallitKatan() => new()
	{
		Metadata = new("Residual Stock/prepare $colour wool tallit katan", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_jewish_tallit_katan"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a wool tallit katan",
		Category = "Vestments and Robes",
		Blurb = "Sew a wool tallit katan using wool.",
		Action = "sewing a wool tallit katan",
		ActiveCraftItemSdesc = "an unfinished wool tallit katan",
		Gate = CatalogueRecipeGates.VestmentsAndRobesTailoring10,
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
			new(30, "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 248.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("248 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jewish_tallit_katan", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour wool tallit katan (@medieval_jewish_tallit_katan)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareWallTabletPanel() => new()
	{
		Metadata = new("Residual Stock/prepare wall tablet panel", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_jewish_wall_tablet_panel"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare wall tablet panel",
		Category = "Pottery",
		Blurb = "Prepare a wall tablet panel.",
		Action = "preparing a wall tablet panel",
		ActiveCraftItemSdesc = "an in-progress wall tablet panel craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingPottery10,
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
			new(45, "$0 press|presses the clay into shape and smooth|smooths it before firing.", "$0 press|presses the clay into shape and smooth|smooths it before firing.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 2550.0, Material: "stoneware", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2550 grams of stoneware", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Potter's Rib", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Potter's Rib tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Lit Kiln", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lit Kiln tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jewish_wall_tablet_panel", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a wall tablet panel (@medieval_jewish_wall_tablet_panel)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareCeramicWashingBasin() => new()
	{
		Metadata = new("Residual Stock/prepare ceramic washing basin", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_jewish_washing_basin"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "throw a ceramic washing basin",
		Category = "Kitchen Pottery",
		Blurb = "Throw a ceramic washing basin using clay.",
		Action = "throwing a ceramic washing basin",
		ActiveCraftItemSdesc = "an unfinished ceramic washing basin",
		Gate = CatalogueRecipeGates.KitchenPotteryPottery20,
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
			new(55, "$0 centre|centres the clay, open|opens out the form with a steady hand and trim|trims the foot before firing.", "$0 centre|centres the clay, open|opens out the form with a steady hand and trim|trims the foot before firing.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 6608.0, Material: "clay", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("6608 grams of clay", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Potter's Wheel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Potter's Wheel tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Lit Kiln", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lit Kiln tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jewish_washing_basin", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a ceramic washing basin (@medieval_jewish_washing_basin)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBrassWashingEwer() => new()
	{
		Metadata = new("Residual Stock/prepare brass washing ewer", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_jewish_washing_ewer"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "raise a brass washing ewer",
		Category = "Household Metalwork",
		Blurb = "Raise a brass washing ewer using brass.",
		Action = "raising a brass washing ewer",
		ActiveCraftItemSdesc = "an unfinished brass washing ewer",
		Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing20,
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
			new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(55, "$0 sink|sinks the flat blank over a stake in widening circles and turn|turns the edge back on itself.", "$0 sink|sinks the flat blank over a stake in widening circles and turn|turns the edge back on itself.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1512.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1512 grams of brass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Ball Stake", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Ball Stake tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_jewish_washing_ewer", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a brass washing ewer (@medieval_jewish_washing_ewer)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourKitchenSleeveTies() => new()
	{
		Metadata = new("Residual Stock/prepare $colour kitchen sleeve ties", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_kitchen_sleeve_ties"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor a pair of kitchen sleeve ties",
		Category = "Dressmaking",
		Blurb = "Tailor a pair of kitchen sleeve ties using linen.",
		Action = "tailoring a pair of kitchen sleeve ties",
		ActiveCraftItemSdesc = "an unfinished pair of kitchen sleeve ties",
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
			new CatalogueCommodityRecipeInput(Grams: 49.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("49 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_kitchen_sleeve_ties", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pair of $colour kitchen sleeve ties (@medieval_kitchen_sleeve_ties)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLargeColourLinenWorkApron() => new()
	{
		Metadata = new("Residual Stock/prepare large $colour linen work apron", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_large_linen_work_apron"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a large linen work apron",
		Category = "Dressmaking",
		Blurb = "Sew a large linen work apron using linen.",
		Action = "sewing a large linen work apron",
		ActiveCraftItemSdesc = "an unfinished large linen work apron",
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
			new CatalogueCommodityRecipeInput(Grams: 194.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("194 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_large_linen_work_apron", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a large $colour linen work apron (@medieval_large_linen_work_apron)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourLinenAmice() => new()
	{
		Metadata = new("Residual Stock/prepare $colour linen amice", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_latin_amice"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a linen amice",
		Category = "Vestments and Robes",
		Blurb = "Sew a linen amice using linen.",
		Action = "sewing a linen amice",
		ActiveCraftItemSdesc = "an unfinished linen amice",
		Gate = CatalogueRecipeGates.VestmentsAndRobesTailoring10,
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
			new(30, "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 130.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("130 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_amice", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour linen amice (@medieval_latin_amice)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareWhiteWoolPalliumBand() => new()
	{
		Metadata = new("Residual Stock/prepare white wool pallium band", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_latin_archbishop_pallium"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare white wool pallium band",
		Category = "Vestments and Robes",
		Blurb = "Prepare a white wool pallium band.",
		Action = "preparing a white wool pallium band",
		ActiveCraftItemSdesc = "an in-progress white wool pallium band craft",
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
			new(45, "$0 align|aligns the edges of the cloth and sew|sews the long seams.", "$0 align|aligns the edges of the cloth and sew|sews the long seams.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 105.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("105 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_archbishop_pallium", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a white wool pallium band (@medieval_latin_archbishop_pallium)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareFineWhiteLiturgicalGloves() => new()
	{
		Metadata = new("Residual Stock/prepare fine white liturgical gloves", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_latin_bishop_gloves"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare fine white liturgical gloves",
		Category = "Vestments and Robes",
		Blurb = "Prepare a pair of fine white liturgical gloves.",
		Action = "preparing a pair of fine white liturgical gloves",
		ActiveCraftItemSdesc = "an in-progress pair of fine white liturgical gloves craft",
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
			new(45, "$0 align|aligns the edges of the cloth and sew|sews the long seams.", "$0 align|aligns the edges of the cloth and sew|sews the long seams.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 68.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("68 grams of silk", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_bishop_gloves", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pair of fine white liturgical gloves (@medieval_latin_bishop_gloves)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareFineWhiteSilkMitre() => new()
	{
		Metadata = new("Residual Stock/prepare fine white silk mitre", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_latin_bishop_mitre"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare fine white silk mitre",
		Category = "Caps and Hoods",
		Blurb = "Prepare a fine white silk mitre.",
		Action = "preparing a fine white silk mitre",
		ActiveCraftItemSdesc = "an in-progress fine white silk mitre craft",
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
			new(45, "$0 cut|cuts out the pieces and shape|shapes the crown with close stitches.", "$0 cut|cuts out the pieces and shape|shapes the crown with close stitches.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 120.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("120 grams of silk", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_bishop_mitre", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fine white silk mitre (@medieval_latin_bishop_mitre)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBlackWoolClericalGown() => new()
	{
		Metadata = new("Residual Stock/prepare black wool clerical gown", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_latin_black_clerical_gown"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a black wool clerical gown",
		Category = "Dressmaking",
		Blurb = "Sew a black wool clerical gown using wool and a spool of sewing thread.",
		Action = "sewing a black wool clerical gown",
		ActiveCraftItemSdesc = "an unfinished black wool clerical gown",
		Gate = CatalogueRecipeGates.DressmakingTailoring10,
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
			new(30, "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 842.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("842 grams of wool", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_black_clerical_gown", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a black wool clerical gown (@medieval_latin_black_clerical_gown)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBlackWoolCowl() => new()
	{
		Metadata = new("Residual Stock/prepare black wool cowl", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_latin_black_cowl"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor a black wool cowl",
		Category = "Dressmaking",
		Blurb = "Tailor a black wool cowl using wool and a spool of sewing thread.",
		Action = "tailoring a black wool cowl",
		ActiveCraftItemSdesc = "an unfinished black wool cowl",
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
			new CatalogueCommodityRecipeInput(Grams: 702.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("702 grams of wool", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_black_cowl", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a black wool cowl (@medieval_latin_black_cowl)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBlackWoolFriarSCappa() => new()
	{
		Metadata = new("Residual Stock/prepare black wool friar's cappa", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_latin_black_friar_cappa"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor a black wool friar's cappa",
		Category = "Dressmaking",
		Blurb = "Tailor a black wool friar's cappa using wool and a spool of sewing thread.",
		Action = "tailoring a black wool friar's cappa",
		ActiveCraftItemSdesc = "an unfinished black wool friar's cappa",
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
			new CatalogueCommodityRecipeInput(Grams: 778.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("778 grams of wool", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_black_friar_cappa", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a black wool friar's cappa (@medieval_latin_black_friar_cappa)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBlackWoolMonasticHabit() => new()
	{
		Metadata = new("Residual Stock/prepare black wool monastic habit", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_latin_black_monastic_habit"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a black wool monastic habit",
		Category = "Vestments and Robes",
		Blurb = "Sew a black wool monastic habit using wool and a spool of sewing thread.",
		Action = "sewing a black wool monastic habit",
		ActiveCraftItemSdesc = "an unfinished black wool monastic habit",
		Gate = CatalogueRecipeGates.VestmentsAndRobesTailoring20,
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
			new(55, "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 972.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("972 grams of wool", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_black_monastic_habit", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a black wool monastic habit (@medieval_latin_black_monastic_habit)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBlackWoolOverScapular() => new()
	{
		Metadata = new("Residual Stock/prepare black wool over-scapular", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_latin_black_over_scapular"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a black wool over-scapular",
		Category = "Vestments and Robes",
		Blurb = "Sew a black wool over-scapular using wool and a spool of sewing thread.",
		Action = "sewing a black wool over-scapular",
		ActiveCraftItemSdesc = "an unfinished black wool over-scapular",
		Gate = CatalogueRecipeGates.VestmentsAndRobesTailoring10,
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
			new(30, "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 302.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("302 grams of wool", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_black_over_scapular", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a black wool over-scapular (@medieval_latin_black_over_scapular)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBlackWoolScapular() => new()
	{
		Metadata = new("Residual Stock/prepare black wool scapular", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_latin_black_scapular"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a black wool scapular",
		Category = "Vestments and Robes",
		Blurb = "Sew a black wool scapular using wool and a spool of sewing thread.",
		Action = "sewing a black wool scapular",
		ActiveCraftItemSdesc = "an unfinished black wool scapular",
		Gate = CatalogueRecipeGates.VestmentsAndRobesTailoring10,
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
			new(30, "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 281.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("281 grams of wool", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_black_scapular", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a black wool scapular (@medieval_latin_black_scapular)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBrownWoolFriarSHabit() => new()
	{
		Metadata = new("Residual Stock/prepare brown wool friar's habit", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_latin_brown_friar_habit"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a brown wool friar's habit",
		Category = "Vestments and Robes",
		Blurb = "Sew a brown wool friar's habit using wool and a spool of sewing thread.",
		Action = "sewing a brown wool friar's habit",
		ActiveCraftItemSdesc = "an unfinished brown wool friar's habit",
		Gate = CatalogueRecipeGates.VestmentsAndRobesTailoring10,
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
			new(30, "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 864.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("864 grams of wool", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_brown_friar_habit", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a brown wool friar's habit (@medieval_latin_brown_friar_habit)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBlackWoolCanonSHabit() => new()
	{
		Metadata = new("Residual Stock/prepare black wool canon's habit", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_latin_canon_black_habit"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a black wool canon's habit",
		Category = "Vestments and Robes",
		Blurb = "Sew a black wool canon's habit using wool and a spool of sewing thread.",
		Action = "sewing a black wool canon's habit",
		ActiveCraftItemSdesc = "an unfinished black wool canon's habit",
		Gate = CatalogueRecipeGates.VestmentsAndRobesTailoring10,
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
			new(30, "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 918.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("918 grams of wool", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_canon_black_habit", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a black wool canon's habit (@medieval_latin_canon_black_habit)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareFineColourSilkChasuble() => new()
	{
		Metadata = new("Residual Stock/prepare fine $colour silk chasuble", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_latin_chasuble"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a fine silk chasuble",
		Category = "Vestments and Robes",
		Blurb = "Sew a fine silk chasuble using silk and a spool of sewing thread.",
		Action = "sewing a fine silk chasuble",
		ActiveCraftItemSdesc = "an unfinished fine silk chasuble",
		Gate = CatalogueRecipeGates.VestmentsAndRobesTailoring30,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.ExtremelyHard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(100, "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 778.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("778 grams of silk", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_chasuble", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fine $colour silk chasuble (@medieval_latin_chasuble)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareFineColourSilkDalmatic() => new()
	{
		Metadata = new("Residual Stock/prepare fine $colour silk dalmatic", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_latin_dalmatic_vestment"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a fine silk dalmatic",
		Category = "Vestments and Robes",
		Blurb = "Sew a fine silk dalmatic using silk and a spool of sewing thread.",
		Action = "sewing a fine silk dalmatic",
		ActiveCraftItemSdesc = "an unfinished fine silk dalmatic",
		Gate = CatalogueRecipeGates.VestmentsAndRobesTailoring30,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.ExtremelyHard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(100, "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 702.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("702 grams of silk", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_dalmatic_vestment", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fine $colour silk dalmatic (@medieval_latin_dalmatic_vestment)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareGreyWoolFriarSHabit() => new()
	{
		Metadata = new("Residual Stock/prepare grey wool friar's habit", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_latin_friar_grey_habit"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a grey wool friar's habit",
		Category = "Vestments and Robes",
		Blurb = "Sew a grey wool friar's habit using wool and a spool of sewing thread.",
		Action = "sewing a grey wool friar's habit",
		ActiveCraftItemSdesc = "an unfinished grey wool friar's habit",
		Gate = CatalogueRecipeGates.VestmentsAndRobesTailoring10,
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
			new(30, "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 918.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("918 grams of wool", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_friar_grey_habit", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a grey wool friar's habit (@medieval_latin_friar_grey_habit)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourLinenCincture() => new()
	{
		Metadata = new("Residual Stock/prepare $colour linen cincture", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_latin_linen_cincture"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor a linen cincture",
		Category = "Dressmaking",
		Blurb = "Tailor a linen cincture using linen.",
		Action = "tailoring a linen cincture",
		ActiveCraftItemSdesc = "an unfinished linen cincture",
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
			new CatalogueCommodityRecipeInput(Grams: 86.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("86 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_linen_cincture", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour linen cincture (@medieval_latin_linen_cincture)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourSilkManiple() => new()
	{
		Metadata = new("Residual Stock/prepare $colour silk maniple", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_latin_maniple"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor a silk maniple",
		Category = "Dressmaking",
		Blurb = "Tailor a silk maniple using silk.",
		Action = "tailoring a silk maniple",
		ActiveCraftItemSdesc = "an unfinished silk maniple",
		Gate = CatalogueRecipeGates.DressmakingTailoring30,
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
			new(100, "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 65.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("65 grams of silk", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_maniple", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour silk maniple (@medieval_latin_maniple)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareWhiteLinenWimpleAndVeil() => new()
	{
		Metadata = new("Residual Stock/prepare white linen wimple and veil", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_latin_nun_wimple_veil"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a white linen wimple and veil",
		Category = "Caps and Hoods",
		Blurb = "Sew a white linen wimple and veil using linen.",
		Action = "sewing a white linen wimple and veil",
		ActiveCraftItemSdesc = "an unfinished white linen wimple and veil",
		Gate = CatalogueRecipeGates.CapsAndHoodsTailoring10,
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
			new(30, "$0 pin|pins the cut fabric to shape and work|works a narrow hem along the lower edge.", "$0 pin|pins the cut fabric to shape and work|works a narrow hem along the lower edge.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 238.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("238 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_nun_wimple_veil", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a white linen wimple and veil (@medieval_latin_nun_wimple_veil)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareGreyWoolSisterSHabit() => new()
	{
		Metadata = new("Residual Stock/prepare grey wool sister's habit", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_latin_poor_clare_grey_habit"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a grey wool sister's habit",
		Category = "Vestments and Robes",
		Blurb = "Sew a grey wool sister's habit using wool and a spool of sewing thread.",
		Action = "sewing a grey wool sister's habit",
		ActiveCraftItemSdesc = "an unfinished grey wool sister's habit",
		Gate = CatalogueRecipeGates.VestmentsAndRobesTailoring10,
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
			new(30, "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 821.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("821 grams of wool", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_poor_clare_grey_habit", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a grey wool sister's habit (@medieval_latin_poor_clare_grey_habit)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePlainLinenSisterSVeil() => new()
	{
		Metadata = new("Residual Stock/prepare plain linen sister's veil", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_latin_poor_clare_veil"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a plain linen sister's veil",
		Category = "Caps and Hoods",
		Blurb = "Sew a plain linen sister's veil using linen.",
		Action = "sewing a plain linen sister's veil",
		ActiveCraftItemSdesc = "an unfinished plain linen sister's veil",
		Gate = CatalogueRecipeGates.CapsAndHoodsTailoring10,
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
			new(30, "$0 pin|pins the cut fabric to shape and work|works a narrow hem along the lower edge.", "$0 pin|pins the cut fabric to shape and work|works a narrow hem along the lower edge.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 194.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("194 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_poor_clare_veil", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a plain linen sister's veil (@medieval_latin_poor_clare_veil)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareFineColourSilkCope() => new()
	{
		Metadata = new("Residual Stock/prepare fine $colour silk cope", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_latin_processional_cope"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor a fine silk cope",
		Category = "Dressmaking",
		Blurb = "Tailor a fine silk cope using silk and a spool of sewing thread.",
		Action = "tailoring a fine silk cope",
		ActiveCraftItemSdesc = "an unfinished fine silk cope",
		Gate = CatalogueRecipeGates.DressmakingTailoring30,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.ExtremelyHard,
		Threshold = Outcome.Fail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(100, "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", "$0 baste|bastes the cut pieces together, ease|eases the joins and finish|finishes the hems.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 972.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("972 grams of silk", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_processional_cope", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fine $colour silk cope (@medieval_latin_processional_cope)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareKnottedRopeCincture() => new()
	{
		Metadata = new("Residual Stock/prepare knotted rope cincture", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_latin_rope_cincture"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tie a knotted rope cincture",
		Category = "Cords and Bindings",
		Blurb = "Tie a knotted rope cincture using hemp.",
		Action = "tying a knotted rope cincture",
		ActiveCraftItemSdesc = "an unfinished knotted rope cincture",
		Gate = CatalogueRecipeGates.CordsAndBindingsRopemaking15,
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
			new(15, "$0 set|sets out $i1 beside $t1.", "$0 set|sets out $i1 beside $t1.", ExertionLevel.Stasis, 0),
			new(55, "$0 twist|twists even strands together under tension and bind|binds off their ends.", "$0 twist|twists even strands together under tension and bind|binds off their ends.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 173.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("173 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Ropewalk", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Ropewalk tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_rope_cincture", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a knotted rope cincture (@medieval_latin_rope_cincture)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareDarkWoolNunSHabit() => new()
	{
		Metadata = new("Residual Stock/prepare dark wool nun's habit", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_latin_simple_nun_habit"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a dark wool nun's habit",
		Category = "Vestments and Robes",
		Blurb = "Sew a dark wool nun's habit using wool and a spool of sewing thread.",
		Action = "sewing a dark wool nun's habit",
		ActiveCraftItemSdesc = "an unfinished dark wool nun's habit",
		Gate = CatalogueRecipeGates.VestmentsAndRobesTailoring10,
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
			new(30, "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 886.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("886 grams of wool", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_simple_nun_habit", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a dark wool nun's habit (@medieval_latin_simple_nun_habit)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourSilkStole() => new()
	{
		Metadata = new("Residual Stock/prepare $colour silk stole", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_latin_stole"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a silk stole",
		Category = "Vestments and Robes",
		Blurb = "Sew a silk stole using silk.",
		Action = "sewing a silk stole",
		ActiveCraftItemSdesc = "an unfinished silk stole",
		Gate = CatalogueRecipeGates.VestmentsAndRobesTailoring30,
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
			new(100, "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 119.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("119 grams of silk", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_stole", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour silk stole (@medieval_latin_stole)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareWhiteLinenAlb() => new()
	{
		Metadata = new("Residual Stock/prepare white linen alb", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_latin_white_alb"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor a white linen alb",
		Category = "Dressmaking",
		Blurb = "Tailor a white linen alb using linen and a spool of sewing thread.",
		Action = "tailoring a white linen alb",
		ActiveCraftItemSdesc = "an unfinished white linen alb",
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
			new CatalogueCommodityRecipeInput(Grams: 497.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("497 grams of linen", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_white_alb", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a white linen alb (@medieval_latin_white_alb)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareWhiteWoolHermitSHabit() => new()
	{
		Metadata = new("Residual Stock/prepare white wool hermit's habit", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_latin_white_carthusian_habit"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare white wool hermit's habit",
		Category = "Vestments and Robes",
		Blurb = "Prepare a white wool hermit's habit.",
		Action = "preparing a white wool hermit's habit",
		ActiveCraftItemSdesc = "an in-progress white wool hermit's habit craft",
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
			new(45, "$0 align|aligns the edges of the cloth and sew|sews the long seams.", "$0 align|aligns the edges of the cloth and sew|sews the long seams.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 713.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("713 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_latin_white_carthusian_habit", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a white wool hermit's habit (@medieval_latin_white_carthusian_habit)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};
}
