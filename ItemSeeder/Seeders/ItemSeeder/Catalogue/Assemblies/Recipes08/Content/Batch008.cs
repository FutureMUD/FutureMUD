#nullable enable

using MudSharp.Body;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.RPG.Checks;

namespace DatabaseSeeder.Seeders;

public static partial class Recipes08Stock
{
	public static CatalogueRecipeDefinition ResidualStockPrepareIronShipChestLock() => new()
	{
		Metadata = new("Residual Stock/prepare iron ship-chest lock", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_northern_ship_chest_lock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare iron ship-chest lock",
		Category = "Locksmithing",
		Blurb = "Prepare an iron ship-chest lock.",
		Action = "preparing an iron ship-chest lock",
		ActiveCraftItemSdesc = "an in-progress iron ship-chest lock craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingLocksmithing10,
		CheckTraitChoices = ["Locksmithing", "Blacksmithing"],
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
			new(45, "$0 fit|fits the moving parts together and test|tests their travel.", "$0 fit|fits the moving parts together and test|tests their travel.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 900.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("900 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Locksmithing Tools", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Locksmithing Tools tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Pliers", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Pliers tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_northern_ship_chest_lock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an iron ship-chest lock (@medieval_northern_ship_chest_lock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareShrineHallBench() => new()
	{
		Metadata = new("Residual Stock/prepare shrine-hall bench", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_northern_shrine_bench"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare shrine-hall bench",
		Category = "Household Joinery",
		Blurb = "Prepare a shrine-hall bench.",
		Action = "preparing a shrine-hall bench",
		ActiveCraftItemSdesc = "an in-progress shrine-hall bench craft",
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
			new CatalogueCommodityRecipeInput(Grams: 14250.0, Material: "pine", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("14250 grams of pine", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_northern_shrine_bench", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a shrine-hall bench (@medieval_northern_shrine_bench)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareStaveDoorIronLatch() => new()
	{
		Metadata = new("Residual Stock/prepare stave-door iron latch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_northern_stave_door_latch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare stave-door iron latch",
		Category = "Door and Chest Fittings",
		Blurb = "Prepare a stave-door iron latch.",
		Action = "preparing a stave-door iron latch",
		ActiveCraftItemSdesc = "an in-progress stave-door iron latch craft",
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
			new(45, "$0 draw|draws out the metal and bend|bends the fitting to its final shape.", "$0 draw|draws out the metal and bend|bends the fitting to its final shape.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 900.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("900 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_northern_stave_door_latch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a stave-door iron latch (@medieval_northern_stave_door_latch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareCottonShoulderBag() => new()
	{
		Metadata = new("Residual Stock/prepare cotton shoulder bag", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_north_indian_rajput_cotton_shoulder_bag"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare cotton shoulder bag",
		Category = "Household Sewing",
		Blurb = "Prepare a cotton shoulder bag.",
		Action = "preparing a cotton shoulder bag",
		ActiveCraftItemSdesc = "an in-progress cotton shoulder bag craft",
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
			new CatalogueCommodityRecipeInput(Grams: 180.0, Material: "cotton", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("180 grams of cotton", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_north_indian_rajput_cotton_shoulder_bag", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a cotton shoulder bag (@medieval_north_indian_rajput_cotton_shoulder_bag)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareTeakClothesChest() => new()
	{
		Metadata = new("Residual Stock/prepare teak clothes chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_north_indian_rajput_teak_clothes_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare teak clothes chest",
		Category = "Household Joinery",
		Blurb = "Prepare a teak clothes chest.",
		Action = "preparing a teak clothes chest",
		ActiveCraftItemSdesc = "an in-progress teak clothes chest craft",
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
			new CatalogueCommodityRecipeInput(Grams: 14250.0, Material: "teak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("14250 grams of teak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_north_indian_rajput_teak_clothes_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a teak clothes chest (@medieval_north_indian_rajput_teak_clothes_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNeatColourNotarySGown() => new()
	{
		Metadata = new("Residual Stock/prepare neat $colour notary's gown", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_notary_wool_gown"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a neat notary's gown",
		Category = "Dressmaking",
		Blurb = "Sew a neat notary's gown using wool and a spool of sewing thread.",
		Action = "sewing a neat notary's gown",
		ActiveCraftItemSdesc = "an unfinished neat notary's gown",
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
			new CatalogueCommodityRecipeInput(Grams: 821.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("821 grams of wool", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_notary_wool_gown", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a neat $colour notary's gown (@medieval_notary_wool_gown)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareOiledLinenRainCape() => new()
	{
		Metadata = new("Residual Stock/prepare oiled linen rain cape", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_oiled_linen_rain_cape"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor an oiled linen rain cape",
		Category = "Dressmaking",
		Blurb = "Tailor an oiled linen rain cape using linen and a spool of sewing thread.",
		Action = "tailoring an oiled linen rain cape",
		ActiveCraftItemSdesc = "an unfinished oiled linen rain cape",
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
			new CatalogueCommodityRecipeInput(Grams: 562.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("562 grams of linen", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_oiled_linen_rain_cape", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an oiled linen rain cape (@medieval_oiled_linen_rain_cape)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePaddedColourPoRobe() => new()
	{
		Metadata = new("Residual Stock/prepare padded $colour po robe", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_padded_po_robe"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare padded $colour po robe",
		Category = "Vestments and Robes",
		Blurb = "Prepare a padded $colour po robe.",
		Action = "preparing a padded $colour po robe",
		ActiveCraftItemSdesc = "an in-progress padded $colour po robe craft",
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
			new CatalogueCommodityRecipeInput(Grams: 615.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("615 grams of silk", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_padded_po_robe", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a padded $colour po robe (@medieval_padded_po_robe)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePaddedColourSilkOverRobe() => new()
	{
		Metadata = new("Residual Stock/prepare padded $colour silk over-robe", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_padded_silk_overrobe"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare padded $colour silk over-robe",
		Category = "Vestments and Robes",
		Blurb = "Prepare a padded $colour silk over-robe.",
		Action = "preparing a padded $colour silk over-robe",
		ActiveCraftItemSdesc = "an in-progress padded $colour silk over-robe craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingTailoring10,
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
			new(45, "$0 align|aligns the edges of the cloth and sew|sews the long seams.", "$0 align|aligns the edges of the cloth and sew|sews the long seams.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 615.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("615 grams of silk", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_padded_silk_overrobe", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a padded $colour silk over-robe (@medieval_padded_silk_overrobe)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePaddedColourWoolJubba() => new()
	{
		Metadata = new("Residual Stock/prepare padded $colour wool jubba", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_padded_wool_jubba"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare padded $colour wool jubba",
		Category = "Dressmaking",
		Blurb = "Prepare a padded $colour wool jubba.",
		Action = "preparing a padded $colour wool jubba",
		ActiveCraftItemSdesc = "an in-progress padded $colour wool jubba craft",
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
			new(45, "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 938.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("938 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_padded_wool_jubba", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a padded $colour wool jubba (@medieval_padded_wool_jubba)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBronzeOvalBrooches() => new()
	{
		Metadata = new("Residual Stock/prepare bronze oval brooches", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_pair_oval_brooches"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bronze oval brooches",
		Category = "Household Ornaments",
		Blurb = "Prepare a pair of bronze oval brooches.",
		Action = "preparing a pair of bronze oval brooches",
		ActiveCraftItemSdesc = "an in-progress pair of bronze oval brooches craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingBlacksmithing10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(45, "$0 bend|bends the metal to shape and smooth|smooths the worked edges.", "$0 bend|bends the metal to shape and smooth|smooths the worked edges.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 83.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("83 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Pliers", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Pliers tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_pair_oval_brooches", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pair of bronze oval brooches (@medieval_pair_oval_brooches)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePatchedColourWoolCloak() => new()
	{
		Metadata = new("Residual Stock/prepare patched $colour wool cloak", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_patched_wool_cloak"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a patched wool cloak",
		Category = "Dressmaking",
		Blurb = "Sew a patched wool cloak using wool and a spool of sewing thread.",
		Action = "sewing a patched wool cloak",
		ActiveCraftItemSdesc = "an unfinished patched wool cloak",
		Gate = CatalogueRecipeGates.DressmakingTailoring20,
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
			new(55, "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", "$0 join|joins the lengths along the grain and turn|turns back the border in a deep even hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1123.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1123 grams of wool", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_patched_wool_cloak", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a patched $colour wool cloak (@medieval_patched_wool_cloak)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBronzePenannularBrooch() => new()
	{
		Metadata = new("Residual Stock/prepare bronze penannular brooch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_penannular_bronze_brooch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bronze penannular brooch",
		Category = "Household Ornaments",
		Blurb = "Prepare a bronze penannular brooch.",
		Action = "preparing a bronze penannular brooch",
		ActiveCraftItemSdesc = "an in-progress bronze penannular brooch craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingBlacksmithing10,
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
			new(30, "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", "$0 prepare|prepares $i1 for work with $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(45, "$0 bend|bends the metal to shape and smooth|smooths the worked edges.", "$0 bend|bends the metal to shape and smooth|smooths the worked edges.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 41.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("41 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Pliers", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Pliers tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_penannular_bronze_brooch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze penannular brooch (@medieval_penannular_bronze_brooch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLongColourPhysicianSGown() => new()
	{
		Metadata = new("Residual Stock/prepare long $colour physician's gown", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_physician_wool_gown"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a long physician's gown",
		Category = "Dressmaking",
		Blurb = "Sew a long physician's gown using wool and a spool of sewing thread.",
		Action = "sewing a long physician's gown",
		ActiveCraftItemSdesc = "an unfinished long physician's gown",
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
			new CatalogueCommodityRecipeInput(Grams: 907.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("907 grams of wool", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_physician_wool_gown", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a long $colour physician's gown (@medieval_physician_wool_gown)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePinnedColourWoolGown() => new()
	{
		Metadata = new("Residual Stock/prepare pinned $colour wool gown", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_pinned_wool_gown"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare pinned $colour wool gown",
		Category = "Dressmaking",
		Blurb = "Prepare a pinned $colour wool gown.",
		Action = "preparing a pinned $colour wool gown",
		ActiveCraftItemSdesc = "an in-progress pinned $colour wool gown craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingTailoring10,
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
			new(45, "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 585.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("585 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_pinned_wool_gown", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pinned $colour wool gown (@medieval_pinned_wool_gown)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePlainBlackSkullcap() => new()
	{
		Metadata = new("Residual Stock/prepare plain black skullcap", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_plain_black_skullcap"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "sew a plain black skullcap",
		Category = "Caps and Hoods",
		Blurb = "Sew a plain black skullcap using wool.",
		Action = "sewing a plain black skullcap",
		ActiveCraftItemSdesc = "an unfinished plain black skullcap",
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
			new CatalogueCommodityRecipeInput(Grams: 49.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("49 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_plain_black_skullcap", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a plain black skullcap (@medieval_plain_black_skullcap)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePlainBronzeCloakPin() => new()
	{
		Metadata = new("Residual Stock/prepare plain bronze cloak pin", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_plain_bronze_cloak_pin"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare plain bronze cloak pin",
		Category = "Household Ornaments",
		Blurb = "Prepare a plain bronze cloak pin.",
		Action = "preparing a plain bronze cloak pin",
		ActiveCraftItemSdesc = "an in-progress plain bronze cloak pin craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingBlacksmithing10,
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
			new(45, "$0 bend|bends the metal to shape and smooth|smooths the worked edges.", "$0 bend|bends the metal to shape and smooth|smooths the worked edges.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 26.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("26 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Pliers", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Pliers tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_plain_bronze_cloak_pin", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a plain bronze cloak pin (@medieval_plain_bronze_cloak_pin)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePlainLeatherBelt() => new()
	{
		Metadata = new("Residual Stock/prepare plain leather belt", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_plain_leather_belt"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare plain leather belt",
		Category = "Household Leatherwork",
		Blurb = "Prepare a plain leather belt.",
		Action = "preparing a plain leather belt",
		ActiveCraftItemSdesc = "an in-progress plain leather belt craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingLeathermaking10,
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
			new(45, "$0 pierce|pierces the edges of the cut hide and stitch|stitches the joins.", "$0 pierce|pierces the edges of the cut hide and stitch|stitches the joins.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 135.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("135 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_plain_leather_belt", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a plain leather belt (@medieval_plain_leather_belt)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePlainLeatherSandals() => new()
	{
		Metadata = new("Residual Stock/prepare plain leather sandals", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_plain_leather_sandals"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "stitch a pair of plain leather sandals",
		Category = "Shoes and Pattens",
		Blurb = "Stitch a pair of plain leather sandals using leather, a spool of sewing thread and beeswax.",
		Action = "stitching a pair of plain leather sandals",
		ActiveCraftItemSdesc = "an unfinished pair of plain leather sandals",
		Gate = CatalogueRecipeGates.ShoesAndPattensLeathermaking20,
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
			new(15, "$0 set|sets out $i1, $i2 and $i3 beside $t1, $t2 and $t3.", "$0 set|sets out $i1, $i2 and $i3 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(55, "$0 close|closes the uppers over a pair of lasts and stitch|stitches on the soles.", "$0 close|closes the uppers over a pair of lasts and stitch|stitches on the soles.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 346.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("346 grams of leather", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "beeswax", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of beeswax", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Leather Creaser", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Leather Creaser tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_plain_leather_sandals", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pair of plain leather sandals (@medieval_plain_leather_sandals)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePlainColourServiceGown() => new()
	{
		Metadata = new("Residual Stock/prepare plain $colour service gown", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_plain_service_gown"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare plain $colour service gown",
		Category = "Dressmaking",
		Blurb = "Prepare a plain $colour service gown.",
		Action = "preparing a plain $colour service gown",
		ActiveCraftItemSdesc = "an in-progress plain $colour service gown craft",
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
			new(45, "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 525.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("525 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_plain_service_gown", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a plain $colour service gown (@medieval_plain_service_gown)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareNeatColourWoolShopGown() => new()
	{
		Metadata = new("Residual Stock/prepare neat $colour wool shop gown", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_plain_wool_shop_gown"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare neat $colour wool shop gown",
		Category = "Dressmaking",
		Blurb = "Prepare a neat $colour wool shop gown.",
		Action = "preparing a neat $colour wool shop gown",
		ActiveCraftItemSdesc = "an in-progress neat $colour wool shop gown craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingTailoring10,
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
			new(45, "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", "$0 cut|cuts the cloth to the pattern and stitch|stitches the pieces together.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 570.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("570 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_plain_wool_shop_gown", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a neat $colour wool shop gown (@medieval_plain_wool_shop_gown)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePlainColourWorkDalmatic() => new()
	{
		Metadata = new("Residual Stock/prepare plain $colour work dalmatic", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_plain_work_dalmatic"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare plain $colour work dalmatic",
		Category = "Dressmaking",
		Blurb = "Prepare a plain $colour work dalmatic.",
		Action = "preparing a plain $colour work dalmatic",
		ActiveCraftItemSdesc = "an in-progress plain $colour work dalmatic craft",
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
			new CatalogueCommodityRecipeInput(Grams: 555.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("555 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_plain_work_dalmatic", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a plain $colour work dalmatic (@medieval_plain_work_dalmatic)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareQuiltedColourWinterTrousers() => new()
	{
		Metadata = new("Residual Stock/prepare quilted $colour winter trousers", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_quilted_winter_trousers"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare quilted $colour winter trousers",
		Category = "Dressmaking",
		Blurb = "Prepare a pair of quilted $colour winter trousers.",
		Action = "preparing a pair of quilted $colour winter trousers",
		ActiveCraftItemSdesc = "an in-progress pair of quilted $colour winter trousers craft",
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
			new CatalogueCommodityRecipeInput(Grams: 488.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("488 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_quilted_winter_trousers", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pair of quilted $colour winter trousers (@medieval_quilted_winter_trousers)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareColourRectangularWoolCloak() => new()
	{
		Metadata = new("Residual Stock/prepare $colour rectangular wool cloak", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_rectangular_wool_cloak"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare $colour rectangular wool cloak",
		Category = "Dressmaking",
		Blurb = "Prepare a $colour rectangular wool cloak.",
		Action = "preparing a $colour rectangular wool cloak",
		ActiveCraftItemSdesc = "an in-progress $colour rectangular wool cloak craft",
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
			new CatalogueCommodityRecipeInput(Grams: 713.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("713 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_rectangular_wool_cloak", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour rectangular wool cloak (@medieval_rectangular_wool_cloak)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBronzePinnedTradeCoffer() => new()
	{
		Metadata = new("Residual Stock/prepare bronze-pinned trade coffer", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_anglo_danish_bronze_pinned_trade_coffer"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bronze-pinned trade coffer",
		Category = "Household Joinery",
		Blurb = "Prepare a bronze-pinned trade coffer.",
		Action = "preparing a bronze-pinned trade coffer",
		ActiveCraftItemSdesc = "an in-progress bronze-pinned trade coffer craft",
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
			new(45, "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 8850.0, Material: "birch", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8850 grams of birch", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_anglo_danish_bronze_pinned_trade_coffer", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze-pinned trade coffer (@medieval_regional_anglo_danish_bronze_pinned_trade_coffer)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePanelledLedgerChest() => new()
	{
		Metadata = new("Residual Stock/prepare panelled ledger chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_anglo_norman_panelled_ledger_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare panelled ledger chest",
		Category = "Household Joinery",
		Blurb = "Prepare a panelled ledger chest.",
		Action = "preparing a panelled ledger chest",
		ActiveCraftItemSdesc = "an in-progress panelled ledger chest craft",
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
			new CatalogueCommodityRecipeInput(Grams: 9150.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("9150 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_anglo_norman_panelled_ledger_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a panelled ledger chest (@medieval_regional_anglo_norman_panelled_ledger_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBandedBeechGoodsChest() => new()
	{
		Metadata = new("Residual Stock/prepare banded beech goods chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_carolingian_banded_beech_goods_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare banded beech goods chest",
		Category = "Household Joinery",
		Blurb = "Prepare a banded beech goods chest.",
		Action = "preparing a banded beech goods chest",
		ActiveCraftItemSdesc = "an in-progress banded beech goods chest craft",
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
			new CatalogueCommodityRecipeInput(Grams: 8700.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8700 grams of beech", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_carolingian_banded_beech_goods_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a banded beech goods chest (@medieval_regional_carolingian_banded_beech_goods_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareOliveWoodSaffronBox() => new()
	{
		Metadata = new("Residual Stock/prepare olive-wood saffron box", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_christian_iberian_olivewood_saffron_box"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare olive-wood saffron box",
		Category = "Household Joinery",
		Blurb = "Prepare an olive-wood saffron box.",
		Action = "preparing an olive-wood saffron box",
		ActiveCraftItemSdesc = "an in-progress olive-wood saffron box craft",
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
			new CatalogueCommodityRecipeInput(Grams: 900.0, Material: "olive wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("900 grams of olive wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Fine Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Fine Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_christian_iberian_olivewood_saffron_box", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an olive-wood saffron box (@medieval_regional_christian_iberian_olivewood_saffron_box)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareAshTallyChest() => new()
	{
		Metadata = new("Residual Stock/prepare ash tally chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_early_anglo_saxon_ash_tally_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare ash tally chest",
		Category = "Household Joinery",
		Blurb = "Prepare an ash tally chest.",
		Action = "preparing an ash tally chest",
		ActiveCraftItemSdesc = "an in-progress ash tally chest craft",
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
			new CatalogueCommodityRecipeInput(Grams: 7650.0, Material: "ash", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("7650 grams of ash", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_early_anglo_saxon_ash_tally_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an ash tally chest (@medieval_regional_early_anglo_saxon_ash_tally_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLinenCaravanBale() => new()
	{
		Metadata = new("Residual Stock/prepare linen caravan bale", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_fatimid_linen_caravan_bale"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare linen caravan bale",
		Category = "Household Sewing",
		Blurb = "Prepare a linen caravan bale.",
		Action = "preparing a linen caravan bale",
		ActiveCraftItemSdesc = "an in-progress linen caravan bale craft",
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
			new(45, "$0 cut|cuts a length of cloth and stitch|stitches it into a close wrapping.", "$0 cut|cuts a length of cloth and stitch|stitches it into a close wrapping.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1125.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1125 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_fatimid_linen_caravan_bale", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a linen caravan bale (@medieval_regional_fatimid_linen_caravan_bale)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareStonewareMerchantJar() => new()
	{
		Metadata = new("Residual Stock/prepare stoneware merchant jar", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_german_stoneware_merchant_jar"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare stoneware merchant jar",
		Category = "Kitchen Pottery",
		Blurb = "Prepare a stoneware merchant jar.",
		Action = "preparing a stoneware merchant jar",
		ActiveCraftItemSdesc = "an in-progress stoneware merchant jar craft",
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
			new(45, "$0 draw|draws the clay up on the wheel and trim|trims the rim before firing.", "$0 draw|draws the clay up on the wheel and trim|trims the rim before firing.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 2700.0, Material: "stoneware", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2700 grams of stoneware", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Potter's Wheel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Potter's Wheel tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Lit Kiln", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lit Kiln tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_german_stoneware_merchant_jar", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a stoneware merchant jar (@medieval_regional_german_stoneware_merchant_jar)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePineMerchantChest() => new()
	{
		Metadata = new("Residual Stock/prepare pine merchant chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_goryeo_pine_merchant_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare pine merchant chest",
		Category = "Household Joinery",
		Blurb = "Prepare a pine merchant chest.",
		Action = "preparing a pine merchant chest",
		ActiveCraftItemSdesc = "an in-progress pine merchant chest craft",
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
			new CatalogueCommodityRecipeInput(Grams: 7350.0, Material: "pine", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("7350 grams of pine", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_goryeo_pine_merchant_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pine merchant chest (@medieval_regional_goryeo_pine_merchant_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareCypressDocumentBoxPattern2() => new()
	{
		Metadata = new("Residual Stock/prepare cypress document box pattern 2", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_heian_cypress_document_box"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare cypress document box pattern 2",
		Category = "Household Joinery",
		Blurb = "Prepare a cypress document box.",
		Action = "preparing a cypress document box",
		ActiveCraftItemSdesc = "an in-progress cypress document box craft",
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
			new CatalogueCommodityRecipeInput(Grams: 1650.0, Material: "cypress", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1650 grams of cypress", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Fine Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Fine Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_heian_cypress_document_box", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a cypress document box (@medieval_regional_heian_cypress_document_box)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareWoolStapleTradeChest() => new()
	{
		Metadata = new("Residual Stock/prepare wool-staple trade chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_high_english_wool_staple_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare wool-staple trade chest",
		Category = "Household Joinery",
		Blurb = "Prepare a wool-staple trade chest.",
		Action = "preparing a wool-staple trade chest",
		ActiveCraftItemSdesc = "an in-progress wool-staple trade chest craft",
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
			new CatalogueCommodityRecipeInput(Grams: 11100.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("11100 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_high_english_wool_staple_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a wool-staple trade chest (@medieval_regional_high_english_wool_staple_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareHideBoundProvisionChest() => new()
	{
		Metadata = new("Residual Stock/prepare hide-bound provision chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_irish_hide_bound_provision_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare hide-bound provision chest",
		Category = "Household Joinery",
		Blurb = "Prepare a hide-bound provision chest.",
		Action = "preparing a hide-bound provision chest",
		ActiveCraftItemSdesc = "an in-progress hide-bound provision chest craft",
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
			new CatalogueCommodityRecipeInput(Grams: 9375.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("9375 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_irish_hide_bound_provision_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a hide-bound provision chest (@medieval_regional_irish_hide_bound_provision_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBronzeMountedSaddleCrate() => new()
	{
		Metadata = new("Residual Stock/prepare bronze-mounted saddle crate", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_magyar_bronze_mounted_saddle_crate"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bronze-mounted saddle crate",
		Category = "Household Joinery",
		Blurb = "Prepare a bronze-mounted saddle crate.",
		Action = "preparing a bronze-mounted saddle crate",
		ActiveCraftItemSdesc = "an in-progress bronze-mounted saddle crate craft",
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
			new CatalogueCommodityRecipeInput(Grams: 2700.0, Material: "ash", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2700 grams of ash", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_magyar_bronze_mounted_saddle_crate", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze-mounted saddle crate (@medieval_regional_magyar_bronze_mounted_saddle_crate)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareShipboardSeaChest() => new()
	{
		Metadata = new("Residual Stock/prepare shipboard sea chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_norse_shipboard_sea_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare shipboard sea chest",
		Category = "Household Joinery",
		Blurb = "Prepare a shipboard sea chest.",
		Action = "preparing a shipboard sea chest",
		ActiveCraftItemSdesc = "an in-progress shipboard sea chest craft",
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
			new CatalogueCommodityRecipeInput(Grams: 9600.0, Material: "pine", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("9600 grams of pine", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_norse_shipboard_sea_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a shipboard sea chest (@medieval_regional_norse_shipboard_sea_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBirchMerchantBox() => new()
	{
		Metadata = new("Residual Stock/prepare birch merchant box", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_rus_birch_merchant_box"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare birch merchant box",
		Category = "Household Joinery",
		Blurb = "Prepare a birch merchant box.",
		Action = "preparing a birch merchant box",
		ActiveCraftItemSdesc = "an in-progress birch merchant box craft",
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
			new CatalogueCommodityRecipeInput(Grams: 1950.0, Material: "birch", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1950 grams of birch", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Fine Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Fine Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_rus_birch_merchant_box", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a birch merchant box (@medieval_regional_rus_birch_merchant_box)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareIronBoundWoolChest() => new()
	{
		Metadata = new("Residual Stock/prepare iron-bound wool chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_scottish_wool_staple_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare iron-bound wool chest",
		Category = "Household Joinery",
		Blurb = "Prepare an iron-bound wool chest.",
		Action = "preparing an iron-bound wool chest",
		ActiveCraftItemSdesc = "an in-progress iron-bound wool chest craft",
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
			new CatalogueCommodityRecipeInput(Grams: 11250.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("11250 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_scottish_wool_staple_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an iron-bound wool chest (@medieval_regional_scottish_wool_staple_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareWalnutCaravanChest() => new()
	{
		Metadata = new("Residual Stock/prepare walnut caravan chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_seljuk_walnut_caravan_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare walnut caravan chest",
		Category = "Household Joinery",
		Blurb = "Prepare a walnut caravan chest.",
		Action = "preparing a walnut caravan chest",
		ActiveCraftItemSdesc = "an in-progress walnut caravan chest craft",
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
			new CatalogueCommodityRecipeInput(Grams: 8850.0, Material: "walnut", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8850 grams of walnut", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_seljuk_walnut_caravan_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a walnut caravan chest (@medieval_regional_seljuk_walnut_caravan_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBambooTeaCrate() => new()
	{
		Metadata = new("Residual Stock/prepare bamboo tea crate", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_song_bamboo_tea_crate"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bamboo tea crate",
		Category = "Household Joinery",
		Blurb = "Prepare a bamboo tea crate.",
		Action = "preparing a bamboo tea crate",
		ActiveCraftItemSdesc = "an in-progress bamboo tea crate craft",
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
			new(45, "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", "$0 cut|cuts the pieces to size and trim|trims each joint to fit.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1200.0, Material: "bamboo", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1200 grams of bamboo", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_song_bamboo_tea_crate", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bamboo tea crate (@medieval_regional_song_bamboo_tea_crate)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareFeltWrappedCargoBundle() => new()
	{
		Metadata = new("Residual Stock/prepare felt-wrapped cargo bundle", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_regional_steppe_felt_wrapped_cargo_bundle"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare felt-wrapped cargo bundle",
		Category = "Household Sewing",
		Blurb = "Prepare a felt-wrapped cargo bundle.",
		Action = "preparing a felt-wrapped cargo bundle",
		ActiveCraftItemSdesc = "an in-progress felt-wrapped cargo bundle craft",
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
			new(45, "$0 cut|cuts a length of cloth and stitch|stitches it into a close wrapping.", "$0 cut|cuts a length of cloth and stitch|stitches it into a close wrapping.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 975.0, Material: "felt", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("975 grams of felt", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_regional_steppe_felt_wrapped_cargo_bundle", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a felt-wrapped cargo bundle (@medieval_regional_steppe_felt_wrapped_cargo_bundle)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareAngledScriptureLectern() => new()
	{
		Metadata = new("Residual Stock/prepare angled scripture lectern", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_angled_scripture_lectern"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval", "renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "carve an angled scripture lectern",
		Category = "Household Joinery",
		Blurb = "Carve an angled scripture lectern using walnut.",
		Action = "carving an angled scripture lectern",
		ActiveCraftItemSdesc = "an angled scripture lectern taking shape",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry25,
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
			new(100, "$0 mark|marks a shallow outline, then deepen|deepens the relief in the direction of the grain.", "$0 mark|marks a shallow outline, then deepen|deepens the relief in the direction of the grain.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 9857.0, Material: "walnut", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("9857 grams of walnut", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_angled_scripture_lectern", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an angled scripture lectern (@medieval_religious_angled_scripture_lectern)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBronzeIncenseBurnerPattern2() => new()
	{
		Metadata = new("Residual Stock/prepare bronze incense burner pattern 2", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_bronze_incense_burner"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.DependencyReviewed, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bronze incense burner pattern 2",
		Category = "Residual Stock",
		Blurb = "prepare a bronze incense burner",
		Action = "prepareing a bronze incense burner",
		ActiveCraftItemSdesc = "an in-progress bronze incense burner craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCarpentry10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Normal,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1200.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1200 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_bronze_incense_burner", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze incense burner (@medieval_religious_bronze_incense_burner)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBronzeOfferingTray() => new()
	{
		Metadata = new("Residual Stock/prepare bronze offering tray", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_bronze_offering_tray"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval", "renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cast a bronze offering tray",
		Category = "Household Metalwork",
		Blurb = "Cast a bronze offering tray using bronze.",
		Action = "casting a bronze offering tray",
		ActiveCraftItemSdesc = "a bronze offering tray taking shape",
		Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing15,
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
			new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(55, "$0 fill|fills the mould, wait|waits for the casting to cool and file|files away the seam.", "$0 fill|fills the mould, wait|waits for the casting to cool and file|files away the seam.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1905.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1905 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Crucible", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Crucible tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Press Mold", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Press Mold tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_bronze_offering_tray", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze offering tray (@medieval_religious_bronze_offering_tray)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareGlassRelicCase() => new()
	{
		Metadata = new("Residual Stock/prepare glass relic case", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_glass_relic_case"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval", "renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "form a glass relic case",
		Category = "Household Glass",
		Blurb = "Form a glass relic case using glass.",
		Action = "forming a glass relic case",
		ActiveCraftItemSdesc = "a glass relic case taking shape",
		Gate = CatalogueRecipeGates.HouseholdGlassGlassblowing25,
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
			new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(100, "$0 turn|turns the gather until the walls run evenly, then cool|cools the glass in stages.", "$0 turn|turns the gather until the walls run evenly, then cool|cools the glass in stages.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 4033.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4033 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Blowpipe", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Blowpipe tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Glory Hole", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Glory Hole tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Annealing Lehr", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Annealing Lehr tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_glass_relic_case", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a glass relic case (@medieval_religious_glass_relic_case)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareHangingBronzeCenser() => new()
	{
		Metadata = new("Residual Stock/prepare hanging bronze censer", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_hanging_censer"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.DependencyReviewed, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare hanging bronze censer",
		Category = "Residual Stock",
		Blurb = "prepare a hanging bronze censer",
		Action = "prepareing a hanging bronze censer",
		ActiveCraftItemSdesc = "an in-progress hanging bronze censer craft",
		Gate = CatalogueRecipeGates.MedievalResidualStockCraftingCarpentry10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Normal,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(30, "$0 inspect|inspects the stock and lay|lays out the work.", "$0 inspect|inspects the stock and lay|lays out the work.", ExertionLevel.Stasis, 0),
			new(45, "$0 shape|shapes and fit|fits the prepared pieces with $t1.", "$0 shape|shapes and fit|fits the prepared pieces with $t1.", ExertionLevel.Stasis, 0),
			new(45, "$0 finish|finishes the assembly and set|sets aside $p1.", "$0 botch|botches the finishing work and spoil|spoils the assembly.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 938.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("938 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_hanging_censer", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a hanging bronze censer (@medieval_religious_hanging_censer)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareHangingOilLamp() => new()
	{
		Metadata = new("Residual Stock/prepare hanging oil lamp", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_hanging_oil_lamp"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval", "renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "shape a hanging oil lamp",
		Category = "Household Metalwork",
		Blurb = "Shape a hanging oil lamp using brass and linen.",
		Action = "shaping a hanging oil lamp",
		ActiveCraftItemSdesc = "a hanging oil lamp taking shape",
		Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing25,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(100, "$0 form|forms a small oil reservoir and draw|draws a strip of linen through the wick hole.", "$0 form|forms a small oil reservoir and draw|draws a strip of linen through the wick hole.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1289.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1289 grams of brass", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 10.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("10 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_hanging_oil_lamp", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a hanging oil lamp (@medieval_religious_hanging_oil_lamp)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareCedarIncenseBox() => new()
	{
		Metadata = new("Residual Stock/prepare cedar incense box", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_incense_box"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval", "renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build a cedar incense box",
		Category = "Household Joinery",
		Blurb = "Build a cedar incense box using cedar and wrought iron.",
		Action = "building a cedar incense box",
		ActiveCraftItemSdesc = "a cedar incense box taking shape",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry15,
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
			new(55, "$0 fit|fits the panels into their grooves and hang|hangs the front on small hinges.", "$0 fit|fits the panels into their grooves and hang|hangs the front on small hinges.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1345.0, Material: "cedar", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1345 grams of cedar", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 190.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("190 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_incense_box", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a cedar incense box (@medieval_religious_incense_box)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareIncenseStoreCabinet() => new()
	{
		Metadata = new("Residual Stock/prepare incense-store cabinet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_incense_cabinet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval", "renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build an incense-store cabinet",
		Category = "Household Joinery",
		Blurb = "Build an incense-store cabinet using cedar and wrought iron.",
		Action = "building an incense-store cabinet",
		ActiveCraftItemSdesc = "an incense-store cabinet taking shape",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry25,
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
			new(100, "$0 fit|fits the panels into their grooves and hang|hangs the front on small hinges.", "$0 fit|fits the panels into their grooves and hang|hangs the front on small hinges.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 8512.0, Material: "cedar", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("8512 grams of cedar", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 190.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("190 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_incense_cabinet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an incense-store cabinet (@medieval_religious_incense_cabinet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBronzeLampTrayPattern2() => new()
	{
		Metadata = new("Residual Stock/prepare bronze lamp tray pattern 2", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_lamp_tray"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval", "renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cast a bronze altar lamp tray",
		Category = "Household Metalwork",
		Blurb = "Cast a bronze altar lamp tray using bronze and linen.",
		Action = "casting a bronze altar lamp tray",
		ActiveCraftItemSdesc = "a bronze altar lamp tray taking shape",
		Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing15,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 and $i2 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(55, "$0 form|forms a small oil reservoir and draw|draws a strip of linen through the wick hole.", "$0 form|forms a small oil reservoir and draw|draws a strip of linen through the wick hole.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 2352.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2352 grams of bronze", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 10.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("10 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Crucible", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Crucible tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Press Mold", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Press Mold tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_lamp_tray", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze altar lamp tray (@medieval_religious_lamp_tray)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLongAltarCandle() => new()
	{
		Metadata = new("Residual Stock/prepare long altar candle", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_long_altar_candle"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval", "renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "dip a long altar candle",
		Category = "Candles and Wicks",
		Blurb = "Dip a long altar candle using beeswax and linen.",
		Action = "dipping a long altar candle",
		ActiveCraftItemSdesc = "a long altar candle taking shape",
		Gate = CatalogueRecipeGates.CandlesAndWicksCandlemaking25,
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
			new(100, "$0 straighten|straightens the wick and dip|dips it in wax, pausing for each coat to cool.", "$0 straighten|straightens the wick and dip|dips it in wax, pausing for each coat to cool.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 260.0, Material: "beeswax", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("260 grams of beeswax", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 13.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("13 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Cooking Pot", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Cooking Pot tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_long_altar_candle", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a long altar candle (@medieval_religious_long_altar_candle)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLongCongregationBench() => new()
	{
		Metadata = new("Residual Stock/prepare long congregation bench", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_long_congregation_bench"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval", "renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build a long congregation bench",
		Category = "Household Joinery",
		Blurb = "Build a long congregation bench using oak.",
		Action = "building a long congregation bench",
		ActiveCraftItemSdesc = "a long congregation bench taking shape",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry15,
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
			new(55, "$0 test|tests the fit of each joint, drive|drives the pegs home and level|levels the feet.", "$0 test|tests the fit of each joint, drive|drives the pegs home and level|levels the feet.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 26881.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("26881 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_long_congregation_bench", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a long congregation bench (@medieval_religious_long_congregation_bench)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLowOfferingStand() => new()
	{
		Metadata = new("Residual Stock/prepare low offering stand", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_low_offering_stand"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval", "renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build a low offering stand",
		Category = "Household Joinery",
		Blurb = "Build a low offering stand using beech.",
		Action = "building a low offering stand",
		ActiveCraftItemSdesc = "a low offering stand taking shape",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry15,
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
			new(55, "$0 test|tests the fit of each joint, drive|drives the pegs home and level|levels the feet.", "$0 test|tests the fit of each joint, drive|drives the pegs home and level|levels the feet.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 6945.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("6945 grams of beech", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_low_offering_stand", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a low offering stand (@medieval_religious_low_offering_stand)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareLustralWaterBucket() => new()
	{
		Metadata = new("Residual Stock/prepare lustral water bucket", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_lustral_water_bucket"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval", "renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cast a lustral water bucket",
		Category = "Household Metalwork",
		Blurb = "Cast a lustral water bucket using bronze.",
		Action = "casting a lustral water bucket",
		ActiveCraftItemSdesc = "a lustral water bucket taking shape",
		Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing25,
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
			new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(100, "$0 fill|fills the mould, wait|waits for the casting to cool and file|files away the seam.", "$0 fill|fills the mould, wait|waits for the casting to cool and file|files away the seam.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 3137.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3137 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Crucible", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Crucible tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Press Mold", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Press Mold tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_lustral_water_bucket", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a lustral water bucket (@medieval_religious_lustral_water_bucket)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareOakOfferingTable() => new()
	{
		Metadata = new("Residual Stock/prepare oak offering table", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_oak_offering_table"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval", "renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build an oak offering table",
		Category = "Household Joinery",
		Blurb = "Build an oak offering table using oak.",
		Action = "building an oak offering table",
		ActiveCraftItemSdesc = "an oak offering table taking shape",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry15,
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
			new(55, "$0 test|tests the fit of each joint, drive|drives the pegs home and level|levels the feet.", "$0 test|tests the fit of each joint, drive|drives the pegs home and level|levels the feet.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 20161.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("20161 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_oak_offering_table", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an oak offering table (@medieval_religious_oak_offering_table)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareBronzeOfferingBowlPattern2() => new()
	{
		Metadata = new("Residual Stock/prepare bronze offering bowl pattern 2", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_offering_bowl"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval", "renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cast a bronze offering bowl",
		Category = "Household Metalwork",
		Blurb = "Cast a bronze offering bowl using bronze.",
		Action = "casting a bronze offering bowl",
		ActiveCraftItemSdesc = "a bronze offering bowl taking shape",
		Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing15,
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
			new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(55, "$0 fill|fills the mould, wait|waits for the casting to cool and file|files away the seam.", "$0 fill|fills the mould, wait|waits for the casting to cool and file|files away the seam.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1064.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1064 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Crucible", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Crucible tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Press Mold", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Press Mold tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_offering_bowl", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze offering bowl (@medieval_religious_offering_bowl)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareSmallRitualOilCruet() => new()
	{
		Metadata = new("Residual Stock/prepare small ritual oil cruet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_oil_cruet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval", "renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "form a small ritual oil cruet",
		Category = "Household Glass",
		Blurb = "Form a small ritual oil cruet using glass.",
		Action = "forming a small ritual oil cruet",
		ActiveCraftItemSdesc = "a small ritual oil cruet taking shape",
		Gate = CatalogueRecipeGates.HouseholdGlassGlassblowing25,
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
			new(100, "$0 turn|turns the gather until the walls run evenly, then cool|cools the glass in stages.", "$0 turn|turns the gather until the walls run evenly, then cool|cools the glass in stages.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 247.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("247 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Blowpipe", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Blowpipe tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Glory Hole", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Glory Hole tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Annealing Lehr", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Annealing Lehr tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_oil_cruet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a small ritual oil cruet (@medieval_religious_oil_cruet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPrepareOpenDevotionalShelves() => new()
	{
		Metadata = new("Residual Stock/prepare open devotional shelves", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_open_devotional_shelves"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval", "renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build open devotional shelves",
		Category = "Household Joinery",
		Blurb = "Build open devotional shelves using oak.",
		Action = "building open devotional shelves",
		ActiveCraftItemSdesc = "open devotional shelves taking shape",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry15,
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
			new(55, "$0 square|squares the pieces, test|tests each joint and pare|pares away the last rough edges.", "$0 square|squares the pieces, test|tests each joint and pare|pares away the last rough edges.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 16241.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("16241 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_open_devotional_shelves", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x open devotional shelves (@medieval_religious_open_devotional_shelves)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition ResidualStockPreparePaintedShrineScreen() => new()
	{
		Metadata = new("Residual Stock/prepare painted shrine screen", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_religious_painted_screen_panel"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval", "renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "carve a painted shrine screen",
		Category = "Household Joinery",
		Blurb = "Carve a painted shrine screen using pine.",
		Action = "carving a painted shrine screen",
		ActiveCraftItemSdesc = "a painted shrine screen taking shape",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry15,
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
			new(55, "$0 mark|marks a shallow outline, then deepen|deepens the relief in the direction of the grain.", "$0 mark|marks a shallow outline, then deepen|deepens the relief in the direction of the grain.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 13441.0, Material: "pine", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("13441 grams of pine", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_religious_painted_screen_panel", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a painted shrine screen (@medieval_religious_painted_screen_panel)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};
}
