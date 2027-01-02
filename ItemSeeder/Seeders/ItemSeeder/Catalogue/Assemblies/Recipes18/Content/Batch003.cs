#nullable enable

using MudSharp.Body;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.RPG.Checks;

namespace DatabaseSeeder.Seeders;

public static partial class Recipes18Stock
{
	public static CatalogueRecipeDefinition MedicalAndRepairPrepareLegBrace() => new()
	{
		Metadata = new("Medical and repair/prepare leg brace", "crafts", ["renaissance"], ["item:renaissance_medical_leg_brace"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "shape a leg brace",
		Category = "Household Joinery",
		Blurb = "Shape a leg brace using oak and linen.",
		Action = "shaping a leg brace",
		ActiveCraftItemSdesc = "an unfinished leg brace",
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
			new(55, "$0 smooth|smooths every edge and wrap|wraps the contact points with folded cloth.", "$0 smooth|smooths every edge and wrap|wraps the contact points with folded cloth.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1148.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1148 grams of oak", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 202.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("202 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_leg_brace", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a leg brace (@renaissance_medical_leg_brace)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareLivestockTruss() => new()
	{
		Metadata = new("Medical and repair/prepare livestock truss", "crafts", ["renaissance"], ["item:renaissance_medical_livestock_truss"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare livestock truss",
		Category = "Medical and repair",
		Blurb = "prepare a livestock truss",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress livestock truss craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 clear|clears the work area before the final steps.", "$0 measure|measures the prepared material and work|works it with $t2. $0 clear|clears the work area before the final steps.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 250.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("250 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_livestock_truss", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a livestock truss (@renaissance_medical_livestock_truss)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareMidwifeHook() => new()
	{
		Metadata = new("Medical and repair/prepare midwife hook", "crafts", ["renaissance"], ["item:renaissance_medical_midwife_hook"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge a midwife's linen-wrapped hook",
		Category = "Toolsmithing",
		Blurb = "Forge a midwife's linen-wrapped hook using wrought iron.",
		Action = "forging a midwife's linen-wrapped hook",
		ActiveCraftItemSdesc = "an unfinished midwife's linen-wrapped hook",
		Gate = CatalogueRecipeGates.ToolsmithingBlacksmithing20,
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
			new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(55, "$0 bring|brings the heated blank to the marked outline and dress|dresses each face to a smooth finish.", "$0 bring|brings the heated blank to the marked outline and dress|dresses each face to a smooth finish.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 270.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("270 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Forge Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Forge Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_midwife_hook", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a midwife's linen-wrapped hook (@renaissance_medical_midwife_hook)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareMummyPowderJar() => new()
	{
		Metadata = new("Medical and repair/prepare mummy powder jar", "crafts", ["renaissance"], ["item:renaissance_medical_mummy_powder_jar"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare mummy powder jar",
		Category = "Medical and repair",
		Blurb = "prepare a mummy powder jar",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress mummy powder jar craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 35.0, Material: "bone", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("35 grams of bone", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_mummy_powder_jar", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a mummy powder jar (@renaissance_medical_mummy_powder_jar)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareMyrrhResinStock() => new()
	{
		Metadata = new("Medical and repair/prepare myrrh resin stock", "crafts", ["renaissance"], ["item:renaissance_medical_brass_balance", "item:renaissance_medical_myrrh_resin_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		MedicalSupply = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "wrap a packet of myrrh resin",
		Category = "Infirmary Stores",
		Blurb = "Wrap a packet of myrrh resin.",
		Action = "preparing a packet of myrrh resin",
		ActiveCraftItemSdesc = "an unfinished packet of myrrh resin",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary15,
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
			new(15, "$0 lay|lays out $i1 and $i2 beside $t1.", "$0 lay|lays out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
			new(55, "$0 weigh|weighs out $i1 on $t1 and fold|folds $i2 around the measure.", "$0 weigh|weighs out $i1 on $t1 and fold|folds $i2 around the measure.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the work and set|sets aside $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "myrrh resin", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of myrrh resin", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueItemRecipeTool(ItemStableReference: "renaissance_medical_brass_balance", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - a brass balance (@renaissance_medical_brass_balance)", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_myrrh_resin_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a packet of myrrh resin (@renaissance_medical_myrrh_resin_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareNeckSupport() => new()
	{
		Metadata = new("Medical and repair/prepare neck support", "crafts", ["renaissance"], ["item:renaissance_medical_neck_support"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "hem a neck support",
		Category = "Household Sewing",
		Blurb = "Hem a neck support using linen.",
		Action = "hemming a neck support",
		ActiveCraftItemSdesc = "an unfinished neck support",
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
			new CatalogueCommodityRecipeInput(Grams: 270.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("270 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_neck_support", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a neck support (@renaissance_medical_neck_support)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareNestedWeightSet() => new()
	{
		Metadata = new("Medical and repair/prepare nested weight set", "crafts", ["renaissance"], ["item:renaissance_medical_nested_weight_set"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cast a nested weight set",
		Category = "Household Metalwork",
		Blurb = "Cast a nested weight set using brass.",
		Action = "casting a nested weight set",
		ActiveCraftItemSdesc = "an unfinished nested weight set",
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
			new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(55, "$0 fill|fills the prepared mould, let|lets the casting cool and trim|trims away the seams.", "$0 fill|fills the prepared mould, let|lets the casting cool and trim|trims away the seams.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 454.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("454 grams of brass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Crucible", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Crucible tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Press Mold", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Press Mold tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_nested_weight_set", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a nested weight set (@renaissance_medical_nested_weight_set)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareOintmentSpatula() => new()
	{
		Metadata = new("Medical and repair/prepare ointment spatula", "crafts", ["renaissance"], ["item:renaissance_medical_ointment_spatula"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build a flat boxwood ointment spatula",
		Category = "Household Joinery",
		Blurb = "Build a flat boxwood ointment spatula using boxwood and wrought iron.",
		Action = "building a flat boxwood ointment spatula",
		ActiveCraftItemSdesc = "an unfinished flat boxwood ointment spatula",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(55, "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "boxwood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of boxwood", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_ointment_spatula", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a flat boxwood ointment spatula (@renaissance_medical_ointment_spatula)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareOpiumGumStock() => new()
	{
		Metadata = new("Medical and repair/prepare opium gum stock", "crafts", ["renaissance"], ["item:renaissance_medical_brass_balance", "item:renaissance_medical_opium_gum_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		MedicalSupply = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "pack a wrapped lump of opium gum",
		Category = "Infirmary Stores",
		Blurb = "Pack a wrapped lump of opium gum.",
		Action = "preparing a wrapped lump of opium gum",
		ActiveCraftItemSdesc = "an unfinished wrapped lump of opium gum",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary15,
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
			new(15, "$0 lay|lays out $i1 and $i2 beside $t1.", "$0 lay|lays out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
			new(55, "$0 weigh|weighs out $i1 on $t1 and fold|folds $i2 around the measure.", "$0 weigh|weighs out $i1 on $t1 and fold|folds $i2 around the measure.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the work and set|sets aside $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "opium gum", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of opium gum", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueItemRecipeTool(ItemStableReference: "renaissance_medical_brass_balance", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - a brass balance (@renaissance_medical_brass_balance)", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_opium_gum_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a wrapped lump of opium gum (@renaissance_medical_opium_gum_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPreparePaddedSplint() => new()
	{
		Metadata = new("Medical and repair/prepare padded splint", "crafts", ["renaissance"], ["item:renaissance_medical_padded_splint"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		MedicalSupply = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cut a padded splint",
		Category = "Infirmary Stores",
		Blurb = "Cut a padded splint.",
		Action = "preparing a padded splint",
		ActiveCraftItemSdesc = "an unfinished padded splint",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary10,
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
			new(15, "$0 lay|lays out $i1 and $i2 beside $t1 and $t2.", "$0 lay|lays out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 saw|saws a straight support with $t1 and cut|cuts a padded sleeve and ties with $t2.", "$0 saw|saws a straight support with $t1 and cut|cuts a padded sleeve and ties with $t2.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the work and set|sets aside $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 300.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("300 grams of wood", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 154.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("154 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_padded_splint", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a padded splint (@renaissance_medical_padded_splint)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareParchmentDosePacket() => new()
	{
		Metadata = new("Medical and repair/prepare parchment dose packet", "crafts", ["renaissance"], ["item:medieval_industry_stock_parchment_sheet", "item:renaissance_medical_parchment_dose_packet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "fold a parchment dose packet",
		Category = "Clerks' Supplies",
		Blurb = "Fold a parchment dose packet using a prepared parchment sheet.",
		Action = "folding a parchment dose packet",
		ActiveCraftItemSdesc = "an unfinished parchment dose packet",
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
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_parchment_sheet", Quantity: 1) { Compatibility = new("1x a prepared parchment sheet (@medieval_industry_stock_parchment_sheet)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_parchment_dose_packet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a parchment dose packet (@renaissance_medical_parchment_dose_packet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPreparePegLeg() => new()
	{
		Metadata = new("Medical and repair/prepare peg leg", "crafts", ["renaissance"], ["item:renaissance_medical_peg_leg"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "shape a peg leg",
		Category = "Household Joinery",
		Blurb = "Shape a peg leg using oak.",
		Action = "shaping a peg leg",
		ActiveCraftItemSdesc = "an unfinished peg leg",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 lay|lays out the cut lines against the grain and pare|pares the sawn edges smooth.", "$0 lay|lays out the cut lines against the grain and pare|pares the sawn edges smooth.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1350.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1350 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_peg_leg", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a peg leg (@renaissance_medical_peg_leg)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPreparePeruvianBalsamStock() => new()
	{
		Metadata = new("Medical and repair/prepare Peruvian balsam stock", "crafts", ["renaissance"], ["item:renaissance_medical_brass_balance", "item:renaissance_medical_peruvian_balsam_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		MedicalSupply = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare Peruvian balsam stock",
		Category = "Medical and repair",
		Blurb = "Prepare Peruvian balsam stock.",
		Action = "preparing a Peruvian balsam stock",
		ActiveCraftItemSdesc = "an in-progress Peruvian balsam stock craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 lay|lays out $i1 and $i2 beside $t1.", "$0 lay|lays out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 weigh|weighs out $i1 on $t1 and fold|folds $i2 around the measure.", "$0 weigh|weighs out $i1 on $t1 and fold|folds $i2 around the measure.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "peruvian balsam", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of peruvian balsam", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueItemRecipeTool(ItemStableReference: "renaissance_medical_brass_balance", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - a brass balance (@renaissance_medical_brass_balance)", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_peruvian_balsam_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a Peruvian balsam stock (@renaissance_medical_peruvian_balsam_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPreparePesthouseBedRoll() => new()
	{
		Metadata = new("Medical and repair/prepare pesthouse bed roll", "crafts", ["renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:renaissance_medical_pesthouse_bed_roll"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "stitch a pesthouse bed roll",
		Category = "Household Leatherwork",
		Blurb = "Stitch a pesthouse bed roll using leather and a spool of sewing thread.",
		Action = "stitching a pesthouse bed roll",
		ActiveCraftItemSdesc = "an unfinished pesthouse bed roll",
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
			new CatalogueCommodityRecipeInput(Grams: 1944.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1944 grams of leather", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_pesthouse_bed_roll", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pesthouse bed roll (@renaissance_medical_pesthouse_bed_roll)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPreparePillTile() => new()
	{
		Metadata = new("Medical and repair/prepare pill tile", "crafts", ["renaissance"], ["item:renaissance_medical_pill_tile"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "mould a pill tile",
		Category = "Kitchen Pottery",
		Blurb = "Mould a pill tile using clay.",
		Action = "moulding a pill tile",
		ActiveCraftItemSdesc = "an unfinished pill tile",
		Gate = CatalogueRecipeGates.KitchenPotteryPottery10,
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
			new(30, "$0 press|presses damp clay into shape and smooth|smooths the edges before firing.", "$0 press|presses damp clay into shape and smooth|smooths the edges before firing.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 283.0, Material: "clay", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("283 grams of clay", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Potter's Rib", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Potter's Rib tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Lit Kiln", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lit Kiln tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_pill_tile", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pill tile (@renaissance_medical_pill_tile)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPreparePlaguePomander() => new()
	{
		Metadata = new("Medical and repair/prepare plague pomander", "crafts", ["renaissance"], ["item:renaissance_medical_plague_pomander"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "chase a plague pomander",
		Category = "Fine Metalwork",
		Blurb = "Chase a plague pomander using silver.",
		Action = "chasing a plague pomander",
		ActiveCraftItemSdesc = "an unfinished plague pomander",
		Gate = CatalogueRecipeGates.FineMetalworkSilversmithing30,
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
			new(100, "$0 work|works a fine border around the piece and burnish|burnishes the high points of the design.", "$0 work|works a fine border around the piece and burnish|burnishes the high points of the design.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "silver", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of silver", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Jeweller's Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Jeweller's Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Planishing Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Planishing Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Jeweller's Burnisher", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Jeweller's Burnisher tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_plague_pomander", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a plague pomander (@renaissance_medical_plague_pomander)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPreparePowderedPearlPacket() => new()
	{
		Metadata = new("Medical and repair/prepare powdered pearl packet", "crafts", ["renaissance"], ["item:renaissance_medical_brass_balance", "item:renaissance_medical_powdered_pearl_packet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		MedicalSupply = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "pack a powdered pearl packet",
		Category = "Infirmary Stores",
		Blurb = "Pack a powdered pearl packet.",
		Action = "preparing a powdered pearl packet",
		ActiveCraftItemSdesc = "an unfinished powdered pearl packet",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary15,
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
			new(15, "$0 lay|lays out $i1 and $i2 beside $t1 and $t2.", "$0 lay|lays out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 grind|grinds $i1 with $t1, weigh|weighs the powder on $t2 and fold|folds $i2 around it.", "$0 grind|grinds $i1 with $t1, weigh|weighs the powder on $t2 and fold|folds $i2 around it.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the work and set|sets aside $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 22.0, Material: "pearl", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("22 grams of pearl", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Mortar and Pestle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mortar and Pestle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueItemRecipeTool(ItemStableReference: "renaissance_medical_brass_balance", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - a brass balance (@renaissance_medical_brass_balance)", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_powdered_pearl_packet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a powdered pearl packet (@renaissance_medical_powdered_pearl_packet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPreparePowderPaper() => new()
	{
		Metadata = new("Medical and repair/prepare powder paper", "crafts", ["renaissance"], ["item:medieval_industry_stock_rag_paper_sheet", "item:renaissance_medical_powder_paper"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "trim a powder paper",
		Category = "Clerks' Supplies",
		Blurb = "Trim a powder paper using a rag-paper sheet.",
		Action = "trimming a powder paper",
		ActiveCraftItemSdesc = "an unfinished powder paper",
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
			new(30, "$0 check|checks both diagonals and trim|trims the margins back to the marked lines.", "$0 check|checks both diagonals and trim|trims the margins back to the marked lines.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_rag_paper_sheet", Quantity: 3) { Compatibility = new("3x a rag-paper sheet (@medieval_industry_stock_rag_paper_sheet)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_powder_paper", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a powder paper (@renaissance_medical_powder_paper)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPreparePublicPumpKey() => new()
	{
		Metadata = new("Medical and repair/prepare public pump key", "crafts", ["renaissance"], ["item:renaissance_medical_public_pump_key"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare public pump key",
		Category = "Medical and repair",
		Blurb = "prepare a public pump key",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress public pump key craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 clear|clears the work area before the final steps.", "$0 measure|measures the prepared material and work|works it with $t2. $0 clear|clears the work area before the final steps.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 180.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("180 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_public_pump_key", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a public pump key (@renaissance_medical_public_pump_key)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareQuarantineFlag() => new()
	{
		Metadata = new("Medical and repair/prepare quarantine flag", "crafts", ["renaissance"], ["item:renaissance_medical_quarantine_flag"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare quarantine flag",
		Category = "Medical and repair",
		Blurb = "prepare a quarantine flag",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress quarantine flag craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 250.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("250 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_quarantine_flag", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a quarantine flag (@renaissance_medical_quarantine_flag)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareRhubarbRootStock() => new()
	{
		Metadata = new("Medical and repair/prepare rhubarb root stock", "crafts", ["renaissance"], ["item:renaissance_medical_brass_balance", "item:renaissance_medical_rhubarb_root_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		MedicalSupply = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "wrap a packet of sliced rhubarb root",
		Category = "Infirmary Stores",
		Blurb = "Wrap a packet of sliced rhubarb root.",
		Action = "preparing a packet of sliced rhubarb root",
		ActiveCraftItemSdesc = "an unfinished packet of sliced rhubarb root",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary15,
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
			new(15, "$0 lay|lays out $i1 and $i2 beside $t1 and $t2.", "$0 lay|lays out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 dry|dries $i1 on $t1, weigh|weighs out a portion on $t2 and wrap|wraps it in $i2.", "$0 dry|dries $i1 on $t1, weigh|weighs out a portion on $t2 and wrap|wraps it in $i2.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the work and set|sets aside $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 145.0, Material: "rhubarb root", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("145 grams of rhubarb root", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Drying Rack", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Drying Rack tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueItemRecipeTool(ItemStableReference: "renaissance_medical_brass_balance", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - a brass balance (@renaissance_medical_brass_balance)", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_rhubarb_root_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a packet of sliced rhubarb root (@renaissance_medical_rhubarb_root_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareRosemaryStock() => new()
	{
		Metadata = new("Medical and repair/prepare rosemary stock", "crafts", ["renaissance"], ["item:renaissance_medical_brass_balance", "item:renaissance_medical_rosemary_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		MedicalSupply = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "pack a bundle of dried rosemary",
		Category = "Infirmary Stores",
		Blurb = "Pack a bundle of dried rosemary.",
		Action = "preparing a bundle of dried rosemary",
		ActiveCraftItemSdesc = "an unfinished bundle of dried rosemary",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary15,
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
			new(15, "$0 lay|lays out $i1 and $i2 beside $t1 and $t2.", "$0 lay|lays out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 dry|dries $i1 on $t1, weigh|weighs out a portion on $t2 and wrap|wraps it in $i2.", "$0 dry|dries $i1 on $t1, weigh|weighs out a portion on $t2 and wrap|wraps it in $i2.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the work and set|sets aside $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 145.0, Material: "rosemary", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("145 grams of rosemary", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Drying Rack", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Drying Rack tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueItemRecipeTool(ItemStableReference: "renaissance_medical_brass_balance", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - a brass balance (@renaissance_medical_brass_balance)", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_rosemary_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bundle of dried rosemary (@renaissance_medical_rosemary_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareRoyalTouchToken() => new()
	{
		Metadata = new("Medical and repair/prepare royal-touch token", "crafts", ["renaissance"], ["item:renaissance_medical_royal_touch_token"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare royal-touch token",
		Category = "Medical and repair",
		Blurb = "prepare a royal-touch token",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress royal-touch token craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 18.0, Material: "silver", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("18 grams of silver", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_royal_touch_token", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a royal-touch token (@renaissance_medical_royal_touch_token)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareSarsaparillaRootStock() => new()
	{
		Metadata = new("Medical and repair/prepare sarsaparilla root stock", "crafts", ["renaissance"], ["item:renaissance_medical_brass_balance", "item:renaissance_medical_sarsaparilla_root_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		MedicalSupply = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare sarsaparilla root stock",
		Category = "Medical and repair",
		Blurb = "Prepare sarsaparilla root stock.",
		Action = "preparing a sarsaparilla root stock",
		ActiveCraftItemSdesc = "an in-progress sarsaparilla root stock craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 lay|lays out $i1 and $i2 beside $t1 and $t2.", "$0 lay|lays out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(35, "$0 dry|dries $i1 on $t1, weigh|weighs out a portion on $t2 and wrap|wraps it in $i2.", "$0 dry|dries $i1 on $t1, weigh|weighs out a portion on $t2 and wrap|wraps it in $i2.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 145.0, Material: "sarsaparilla root", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("145 grams of sarsaparilla root", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Drying Rack", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Drying Rack tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueItemRecipeTool(ItemStableReference: "renaissance_medical_brass_balance", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - a brass balance (@renaissance_medical_brass_balance)", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_sarsaparilla_root_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a sarsaparilla root stock (@renaissance_medical_sarsaparilla_root_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareSassafrasBarkStock() => new()
	{
		Metadata = new("Medical and repair/prepare sassafras bark stock", "crafts", ["renaissance"], ["item:renaissance_medical_brass_balance", "item:renaissance_medical_sassafras_bark_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		MedicalSupply = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare sassafras bark stock",
		Category = "Medical and repair",
		Blurb = "Prepare sassafras bark stock.",
		Action = "preparing a sassafras bark stock",
		ActiveCraftItemSdesc = "an in-progress sassafras bark stock craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 lay|lays out $i1 and $i2 beside $t1.", "$0 lay|lays out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 weigh|weighs out $i1 on $t1 and fold|folds $i2 around the measure.", "$0 weigh|weighs out $i1 on $t1 and fold|folds $i2 around the measure.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "sassafras bark", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of sassafras bark", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueItemRecipeTool(ItemStableReference: "renaissance_medical_brass_balance", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - a brass balance (@renaissance_medical_brass_balance)", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_sassafras_bark_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a sassafras bark stock (@renaissance_medical_sassafras_bark_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareSennaLeafStock() => new()
	{
		Metadata = new("Medical and repair/prepare senna leaf stock", "crafts", ["renaissance"], ["item:renaissance_medical_brass_balance", "item:renaissance_medical_senna_leaf_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		MedicalSupply = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "wrap a packet of senna leaves",
		Category = "Infirmary Stores",
		Blurb = "Wrap a packet of senna leaves.",
		Action = "preparing a packet of senna leaves",
		ActiveCraftItemSdesc = "an unfinished packet of senna leaves",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary15,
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
			new(15, "$0 lay|lays out $i1 and $i2 beside $t1 and $t2.", "$0 lay|lays out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 dry|dries $i1 on $t1, weigh|weighs out a portion on $t2 and wrap|wraps it in $i2.", "$0 dry|dries $i1 on $t1, weigh|weighs out a portion on $t2 and wrap|wraps it in $i2.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the work and set|sets aside $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 145.0, Material: "senna leaf", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("145 grams of senna leaf", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Drying Rack", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Drying Rack tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueItemRecipeTool(ItemStableReference: "renaissance_medical_brass_balance", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - a brass balance (@renaissance_medical_brass_balance)", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_senna_leaf_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a packet of senna leaves (@renaissance_medical_senna_leaf_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareSickroomChamberPot() => new()
	{
		Metadata = new("Medical and repair/prepare sickroom chamber pot", "crafts", ["renaissance"], ["item:renaissance_medical_sickroom_chamber_pot"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "throw a sickroom chamber pot",
		Category = "Kitchen Pottery",
		Blurb = "Throw a sickroom chamber pot using clay.",
		Action = "throwing a sickroom chamber pot",
		ActiveCraftItemSdesc = "an unfinished sickroom chamber pot",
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
			new CatalogueCommodityRecipeInput(Grams: 1298.0, Material: "clay", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1298 grams of clay", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Potter's Wheel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Potter's Wheel tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Lit Kiln", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lit Kiln tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_sickroom_chamber_pot", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a sickroom chamber pot (@renaissance_medical_sickroom_chamber_pot)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareSpeculum() => new()
	{
		Metadata = new("Medical and repair/prepare speculum", "crafts", ["renaissance"], ["item:renaissance_medical_speculum"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge a speculum",
		Category = "Toolsmithing",
		Blurb = "Forge a speculum using wrought iron.",
		Action = "forging a speculum",
		ActiveCraftItemSdesc = "an unfinished speculum",
		Gate = CatalogueRecipeGates.ToolsmithingBlacksmithing20,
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
			new(55, "$0 bring|brings the heated blank to the marked outline and dress|dresses each face to a smooth finish.", "$0 bring|brings the heated blank to the marked outline and dress|dresses each face to a smooth finish.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 194.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("194 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Forge Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Forge Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_speculum", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a speculum (@renaissance_medical_speculum)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareStableEyeWash() => new()
	{
		Metadata = new("Medical and repair/prepare stable eye wash", "crafts", ["renaissance"], ["item:renaissance_medical_stable_eye_wash"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare stable eye wash",
		Category = "Medical and repair",
		Blurb = "prepare a stable eye wash",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress stable eye wash craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 250.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("250 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_stable_eye_wash", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a stable eye wash (@renaissance_medical_stable_eye_wash)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareStopperedCordialBottle() => new()
	{
		Metadata = new("Medical and repair/prepare stoppered cordial bottle", "crafts", ["renaissance"], ["item:renaissance_medical_stoppered_cordial_bottle"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "blow a stoppered cordial bottle",
		Category = "Household Glass",
		Blurb = "Blow a stoppered cordial bottle using glass.",
		Action = "blowing a stoppered cordial bottle",
		ActiveCraftItemSdesc = "an unfinished stoppered cordial bottle",
		Gate = CatalogueRecipeGates.HouseholdGlassGlassblowing20,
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
			new(55, "$0 turn|turns a gather of hot glass, expand|expands it gently and finish|finishes the mouth before cooling.", "$0 turn|turns a gather of hot glass, expand|expands it gently and finish|finishes the mouth before cooling.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 173.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("173 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Blowpipe", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Blowpipe tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Glory Hole", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Glory Hole tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Annealing Lehr", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Annealing Lehr tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_stoppered_cordial_bottle", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a stoppered cordial bottle (@renaissance_medical_stoppered_cordial_bottle)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareSurgeonFieldRoll() => new()
	{
		Metadata = new("Medical and repair/prepare surgeon field roll", "crafts", ["renaissance"], ["item:renaissance_medical_surgeon_field_roll"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		MedicalSupply = true,
		PreviousName = "stitch a surgeon field roll",
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make an empty surgeon field roll",
		Category = "Household Leatherwork",
		Blurb = "Make an empty surgeon field roll.",
		Action = "preparing a surgeon field roll",
		ActiveCraftItemSdesc = "an unfinished surgeon field roll",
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
			new(15, "$0 lay|lays out $i1 and $i2 beside $t1 and $t2.", "$0 lay|lays out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 cut|cuts the pockets with $t1 and stitch|stitches them in place with $t2.", "$0 cut|cuts the pockets with $t1 and stitch|stitches them in place with $t2.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the work and set|sets aside $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1800.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1800 grams of leather", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 25.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("25 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_surgeon_field_roll", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a surgeon field roll (@renaissance_medical_surgeon_field_roll)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareSurgicalScissors() => new()
	{
		Metadata = new("Medical and repair/prepare surgical scissors", "crafts", ["renaissance"], ["item:renaissance_medical_surgical_scissors"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge a surgical scissors",
		Category = "Toolsmithing",
		Blurb = "Forge a surgical scissors using wrought iron.",
		Action = "forging a surgical scissors",
		ActiveCraftItemSdesc = "an unfinished surgical scissors",
		Gate = CatalogueRecipeGates.ToolsmithingBlacksmithing20,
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
			new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(55, "$0 bring|brings the heated blank to the marked outline and dress|dresses each face to a smooth finish.", "$0 bring|brings the heated blank to the marked outline and dress|dresses each face to a smooth finish.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 194.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("194 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Forge Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Forge Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_surgical_scissors", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a surgical scissors (@renaissance_medical_surgical_scissors)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareSutureNeedle() => new()
	{
		Metadata = new("Medical and repair/prepare suture needle", "crafts", ["renaissance"], ["item:renaissance_medical_suture_needle"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge a suture needle",
		Category = "Toolsmithing",
		Blurb = "Forge a suture needle using wrought iron.",
		Action = "forging a suture needle",
		ActiveCraftItemSdesc = "an unfinished suture needle",
		Gate = CatalogueRecipeGates.ToolsmithingBlacksmithing20,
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
			new(55, "$0 bring|brings the heated blank to the marked outline and dress|dresses each face to a smooth finish.", "$0 bring|brings the heated blank to the marked outline and dress|dresses each face to a smooth finish.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 194.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("194 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Forge Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Forge Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_suture_needle", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a suture needle (@renaissance_medical_suture_needle)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareSympatheticPowderVial() => new()
	{
		Metadata = new("Medical and repair/prepare sympathetic powder vial", "crafts", ["renaissance"], ["item:renaissance_medical_sympathetic_powder_vial"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare sympathetic powder vial",
		Category = "Medical and repair",
		Blurb = "prepare a sympathetic powder vial",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress sympathetic powder vial craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 clear|clears the work area before the final steps.", "$0 measure|measures the prepared material and work|works it with $t2. $0 clear|clears the work area before the final steps.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 30.0, Material: "green vitriol", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("30 grams of green vitriol", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_sympathetic_powder_vial", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a sympathetic powder vial (@renaissance_medical_sympathetic_powder_vial)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareSyrupFunnel() => new()
	{
		Metadata = new("Medical and repair/prepare syrup funnel", "crafts", ["renaissance"], ["item:renaissance_medical_syrup_funnel"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "blow a syrup funnel",
		Category = "Household Glass",
		Blurb = "Blow a syrup funnel using glass.",
		Action = "blowing a syrup funnel",
		ActiveCraftItemSdesc = "an unfinished syrup funnel",
		Gate = CatalogueRecipeGates.HouseholdGlassGlassblowing20,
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
			new(55, "$0 turn|turns a gather of hot glass, expand|expands it gently and finish|finishes the mouth before cooling.", "$0 turn|turns a gather of hot glass, expand|expands it gently and finish|finishes the mouth before cooling.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 173.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("173 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Blowpipe", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Blowpipe tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Glory Hole", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Glory Hole tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Annealing Lehr", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Annealing Lehr tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_syrup_funnel", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a syrup funnel (@renaissance_medical_syrup_funnel)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareTinctureFlask() => new()
	{
		Metadata = new("Medical and repair/prepare tincture flask", "crafts", ["renaissance"], ["item:renaissance_medical_tincture_flask"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "blow a tincture flask",
		Category = "Household Glass",
		Blurb = "Blow a tincture flask using glass.",
		Action = "blowing a tincture flask",
		ActiveCraftItemSdesc = "an unfinished tincture flask",
		Gate = CatalogueRecipeGates.HouseholdGlassGlassblowing20,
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
			new(55, "$0 turn|turns a gather of hot glass, expand|expands it gently and finish|finishes the mouth before cooling.", "$0 turn|turns a gather of hot glass, expand|expands it gently and finish|finishes the mouth before cooling.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 173.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("173 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Blowpipe", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Blowpipe tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Glory Hole", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Glory Hole tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Annealing Lehr", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Annealing Lehr tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_tincture_flask", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a tincture flask (@renaissance_medical_tincture_flask)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareTravellingMedicineChest() => new()
	{
		Metadata = new("Medical and repair/prepare travelling medicine chest", "crafts", ["renaissance"], ["item:renaissance_medical_travelling_medicine_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		MedicalSupply = true,
		PreviousName = "build a travelling medicine chest",
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make an empty travelling medicine chest",
		Category = "Household Joinery",
		Blurb = "Make an empty travelling medicine chest.",
		Action = "preparing a travelling medicine chest",
		ActiveCraftItemSdesc = "an unfinished travelling medicine chest",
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
			new(15, "$0 lay|lays out $i1 and $i2 beside $t1 and $t2.", "$0 lay|lays out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 saw|saws the panels with $t1 and trim|trims the joints with $t2.", "$0 saw|saws the panels with $t1 and trim|trims the joints with $t2.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the work and set|sets aside $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1800.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1800 grams of oak", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 40.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("40 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_travelling_medicine_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a travelling medicine chest (@renaissance_medical_travelling_medicine_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareTrephine() => new()
	{
		Metadata = new("Medical and repair/prepare trephine", "crafts", ["renaissance"], ["item:renaissance_medical_trephine"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge a trephine",
		Category = "Toolsmithing",
		Blurb = "Forge a trephine using wrought iron.",
		Action = "forging a trephine",
		ActiveCraftItemSdesc = "an unfinished trephine",
		Gate = CatalogueRecipeGates.ToolsmithingBlacksmithing20,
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
			new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(55, "$0 bring|brings the heated blank to the marked outline and dress|dresses each face to a smooth finish.", "$0 bring|brings the heated blank to the marked outline and dress|dresses each face to a smooth finish.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 194.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("194 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Forge Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Forge Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_trephine", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a trephine (@renaissance_medical_trephine)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareTrussBelt() => new()
	{
		Metadata = new("Medical and repair/prepare truss belt", "crafts", ["renaissance"], ["item:renaissance_medical_truss_belt"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "hem a truss belt",
		Category = "Household Sewing",
		Blurb = "Hem a truss belt using linen.",
		Action = "hemming a truss belt",
		ActiveCraftItemSdesc = "an unfinished truss belt",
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
			new CatalogueCommodityRecipeInput(Grams: 270.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("270 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_truss_belt", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a truss belt (@renaissance_medical_truss_belt)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareTurpentineResinStock() => new()
	{
		Metadata = new("Medical and repair/prepare turpentine resin stock", "crafts", ["renaissance"], ["item:renaissance_medical_brass_balance", "item:renaissance_medical_turpentine_resin_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		MedicalSupply = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "wrap a packet of turpentine resin",
		Category = "Infirmary Stores",
		Blurb = "Wrap a packet of turpentine resin.",
		Action = "preparing a packet of turpentine resin",
		ActiveCraftItemSdesc = "an unfinished packet of turpentine resin",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary15,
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
			new(15, "$0 lay|lays out $i1 and $i2 beside $t1.", "$0 lay|lays out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
			new(55, "$0 weigh|weighs out $i1 on $t1 and fold|folds $i2 around the measure.", "$0 weigh|weighs out $i1 on $t1 and fold|folds $i2 around the measure.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the work and set|sets aside $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "turpentine resin", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of turpentine resin", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueItemRecipeTool(ItemStableReference: "renaissance_medical_brass_balance", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - a brass balance (@renaissance_medical_brass_balance)", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_turpentine_resin_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a packet of turpentine resin (@renaissance_medical_turpentine_resin_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareVeterinaryDrenchBottle() => new()
	{
		Metadata = new("Medical and repair/prepare veterinary drench bottle", "crafts", ["renaissance"], ["item:renaissance_medical_veterinary_drench_bottle"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare veterinary drench bottle",
		Category = "Medical and repair",
		Blurb = "prepare a veterinary drench bottle",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress veterinary drench bottle craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 160.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("160 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_veterinary_drench_bottle", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a veterinary drench bottle (@renaissance_medical_veterinary_drench_bottle)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareWardWashstand() => new()
	{
		Metadata = new("Medical and repair/prepare ward washstand", "crafts", ["renaissance"], ["item:renaissance_medical_ward_washstand"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble a ward washstand",
		Category = "Household Joinery",
		Blurb = "Assemble a ward washstand using oak and beech.",
		Action = "assembling a ward washstand",
		ActiveCraftItemSdesc = "an unfinished ward washstand",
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
			new CatalogueCommodityRecipeInput(Grams: 1827.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1827 grams of oak", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 117.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("117 grams of beech", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_ward_washstand", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a ward washstand (@renaissance_medical_ward_washstand)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareWashableSickbedBlanket() => new()
	{
		Metadata = new("Medical and repair/prepare washable sickbed blanket", "crafts", ["renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:renaissance_medical_washable_sickbed_blanket"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "hem a washable sickbed blanket",
		Category = "Household Sewing",
		Blurb = "Hem a washable sickbed blanket using linen and a spool of sewing thread.",
		Action = "hemming a washable sickbed blanket",
		ActiveCraftItemSdesc = "an unfinished washable sickbed blanket",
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
			new(30, "$0 square|squares the cut piece along the weave and sew|sews down a narrow double hem.", "$0 square|squares the cut piece along the weave and sew|sews down a narrow double hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 454.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("454 grams of linen", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_washable_sickbed_blanket", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a washable sickbed blanket (@renaissance_medical_washable_sickbed_blanket)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareWaxedMedicineVial() => new()
	{
		Metadata = new("Medical and repair/prepare waxed medicine vial", "crafts", ["renaissance"], ["item:renaissance_medical_waxed_medicine_vial"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "blow a waxed medicine vial",
		Category = "Household Glass",
		Blurb = "Blow a waxed medicine vial using glass.",
		Action = "blowing a waxed medicine vial",
		ActiveCraftItemSdesc = "an unfinished waxed medicine vial",
		Gate = CatalogueRecipeGates.HouseholdGlassGlassblowing20,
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
			new(55, "$0 turn|turns a gather of hot glass, expand|expands it gently and finish|finishes the mouth before cooling.", "$0 turn|turns a gather of hot glass, expand|expands it gently and finish|finishes the mouth before cooling.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 173.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("173 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Blowpipe", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Blowpipe tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Glory Hole", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Glory Hole tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Annealing Lehr", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Annealing Lehr tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_waxed_medicine_vial", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a waxed medicine vial (@renaissance_medical_waxed_medicine_vial)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareWeaponSalvePot() => new()
	{
		Metadata = new("Medical and repair/prepare weapon salve pot", "crafts", ["renaissance"], ["item:renaissance_medical_weapon_salve_pot"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare weapon salve pot",
		Category = "Medical and repair",
		Blurb = "prepare a weapon salve pot",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress weapon salve pot craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 clear|clears the work area before the final steps.", "$0 measure|measures the prepared material and work|works it with $t2. $0 clear|clears the work area before the final steps.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 90.0, Material: "beeswax", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("90 grams of beeswax", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_weapon_salve_pot", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a weapon salve pot (@renaissance_medical_weapon_salve_pot)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareWoodenHand() => new()
	{
		Metadata = new("Medical and repair/prepare wooden hand", "crafts", ["renaissance"], ["item:renaissance_medical_wooden_hand"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare wooden hand",
		Category = "Medical and repair",
		Blurb = "prepare a wooden hand",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress wooden hand craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 turn|turns the work over to judge its balance.", "$0 measure|measures the prepared material and work|works it with $t2. $0 turn|turns the work over to judge its balance.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1250.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1250 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_wooden_hand", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a wooden hand (@renaissance_medical_wooden_hand)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareWormingBall() => new()
	{
		Metadata = new("Medical and repair/prepare worming ball", "crafts", ["renaissance"], ["item:renaissance_medical_worming_ball"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare worming ball",
		Category = "Medical and repair",
		Blurb = "prepare a worming ball",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress worming ball craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 35.0, Material: "herb", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("35 grams of herb", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_worming_ball", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a worming ball (@renaissance_medical_worming_ball)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareWoundProbe() => new()
	{
		Metadata = new("Medical and repair/prepare wound probe", "crafts", ["renaissance"], ["item:renaissance_medical_wound_probe"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge a wound probe",
		Category = "Toolsmithing",
		Blurb = "Forge a wound probe using wrought iron.",
		Action = "forging a wound probe",
		ActiveCraftItemSdesc = "an unfinished wound probe",
		Gate = CatalogueRecipeGates.ToolsmithingBlacksmithing20,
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
			new(55, "$0 bring|brings the heated blank to the marked outline and dress|dresses each face to a smooth finish.", "$0 bring|brings the heated blank to the marked outline and dress|dresses each face to a smooth finish.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 194.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("194 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Forge Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Forge Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hot Fire", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hot Fire tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_wound_probe", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a wound probe (@renaissance_medical_wound_probe)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeColourBroadFeatheredHeadbandPattern2() => new()
	{
		Metadata = new("General craftwork/make $colour broad feathered headband pattern 2", "crafts", ["renaissance"], ["item:renaissance_mesoamerican_broad_featherheadband"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make $colour broad feathered headband pattern 2",
		Category = "Decorative Sewing",
		Blurb = "Make a $colour broad feathered headband.",
		Action = "making a $colour broad feathered headband",
		ActiveCraftItemSdesc = "an in-progress $colour broad feathered headband craft",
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
			new(40, "$0 lay|lays out the pattern and sew|sews the decoration in place.", "$0 lay|lays out the pattern and sew|sews the decoration in place.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 190.0, Material: "featherwork", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("190 grams of featherwork", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_mesoamerican_broad_featherheadband", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour broad feathered headband (@renaissance_mesoamerican_broad_featherheadband)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition CarpentryAndJoineryBuildColourCarvedFullFaceMask() => new()
	{
		Metadata = new("Carpentry and joinery/build $colour carved full-face mask", "crafts", ["renaissance"], ["item:renaissance_mesoamerican_carved_fullfacemask"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build $colour carved full-face mask",
		Category = "Carpentry and joinery",
		Blurb = "build a $colour carved full-face mask",
		Action = "building a wooden item",
		ActiveCraftItemSdesc = "an in-progress $colour carved full-face mask craft",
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
			new CatalogueCommodityRecipeInput(Grams: 230.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("230 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Saw", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Saw tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_mesoamerican_carved_fullfacemask", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour carved full-face mask (@renaissance_mesoamerican_carved_fullfacemask)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeColourFeatherEdgedWovenCrown() => new()
	{
		Metadata = new("General craftwork/make $colour feather-edged woven crown", "crafts", ["renaissance"], ["item:renaissance_mesoamerican_featheredge_crown"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make $colour feather-edged woven crown",
		Category = "Decorative Sewing",
		Blurb = "Make a $colour feather-edged woven crown.",
		Action = "making a $colour feather-edged woven crown",
		ActiveCraftItemSdesc = "an in-progress $colour feather-edged woven crown craft",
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
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 lay|lays out the pattern and sew|sews the decoration in place.", "$0 lay|lays out the pattern and sew|sews the decoration in place.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 190.0, Material: "feather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("190 grams of feather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_mesoamerican_featheredge_crown", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour feather-edged woven crown (@renaissance_mesoamerican_featheredge_crown)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeColourMosaicFeatherMantle() => new()
	{
		Metadata = new("General craftwork/make $colour mosaic feather mantle", "crafts", ["renaissance"], ["item:renaissance_mesoamerican_featherwork_mantle"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make $colour mosaic feather mantle",
		Category = "Decorative Sewing",
		Blurb = "Make a $colour mosaic feather mantle.",
		Action = "making a $colour mosaic feather mantle",
		ActiveCraftItemSdesc = "an in-progress $colour mosaic feather mantle craft",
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
			new(40, "$0 lay|lays out the pattern and sew|sews the decoration in place.", "$0 lay|lays out the pattern and sew|sews the decoration in place.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 620.0, Material: "featherwork", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("620 grams of featherwork", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_mesoamerican_featherwork_mantle", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour mosaic feather mantle (@renaissance_mesoamerican_featherwork_mantle)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeColourPanelledFeatherTunic() => new()
	{
		Metadata = new("General craftwork/make $colour panelled feather tunic", "crafts", ["renaissance"], ["item:renaissance_mesoamerican_featherwork_tunic"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make $colour panelled feather tunic",
		Category = "Decorative Sewing",
		Blurb = "Make a $colour panelled feather tunic.",
		Action = "making a $colour panelled feather tunic",
		ActiveCraftItemSdesc = "an in-progress $colour panelled feather tunic craft",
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
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 lay|lays out the pattern and sew|sews the decoration in place.", "$0 lay|lays out the pattern and sew|sews the decoration in place.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 480.0, Material: "featherwork", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("480 grams of featherwork", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_mesoamerican_featherwork_tunic", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour panelled feather tunic (@renaissance_mesoamerican_featherwork_tunic)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorColourLongFullCeremonialTunic() => new()
	{
		Metadata = new("Textile and leather work/tailor $colour long full ceremonial tunic", "crafts", ["renaissance"], ["item:renaissance_mesoamerican_full_ceremonialtunic"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor $colour long full ceremonial tunic",
		Category = "Textile and leather work",
		Blurb = "tailor a $colour long full ceremonial tunic",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress $colour long full ceremonial tunic craft",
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
			new CatalogueCommodityRecipeInput(Grams: 980.0, Material: "cotton", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("980 grams of cotton", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_mesoamerican_full_ceremonialtunic", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour long full ceremonial tunic (@renaissance_mesoamerican_full_ceremonialtunic)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorColourHeelStrappedWovenSandals() => new()
	{
		Metadata = new("Textile and leather work/tailor $colour heel-strapped woven sandals", "crafts", ["renaissance"], ["item:renaissance_mesoamerican_heelstrap_sandals"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor $colour heel-strapped woven sandals",
		Category = "Textile and leather work",
		Blurb = "tailor a pair of $colour heel-strapped woven sandals",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress $colour heel-strapped woven sandals craft",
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
			new(40, "$0 cut|cuts the leather to shape with $t2 and work|works its edges true. $0 clear|clears the work area before the final steps.", "$0 cut|cuts the leather to shape with $t2 and work|works its edges true. $0 clear|clears the work area before the final steps.", ExertionLevel.Stasis, 0),
			new(25, "$0 burnish|burnishes the finished leatherwork and set|sets aside $p1.", "$0 split|splits the leatherwork and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 420.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("420 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_mesoamerican_heelstrap_sandals", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pair of $colour heel-strapped woven sandals (@renaissance_mesoamerican_heelstrap_sandals)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorLongColourCottonWrapSkirt() => new()
	{
		Metadata = new("Textile and leather work/tailor long $colour cotton wrap skirt", "crafts", ["renaissance"], ["item:renaissance_mesoamerican_long_wrapskirt"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor long $colour cotton wrap skirt",
		Category = "Textile and leather work",
		Blurb = "tailor a long $colour cotton wrap skirt",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress long $colour cotton wrap skirt craft",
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
			new(45, "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 pause|pauses to check the proportions before carrying on.", "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the seams and set|sets aside $p1.", "$0 find|finds the seams have failed and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 630.0, Material: "cotton", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("630 grams of cotton", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_mesoamerican_long_wrapskirt", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a long $colour cotton wrap skirt (@renaissance_mesoamerican_long_wrapskirt)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorColourPaintedBarkclothShoulderCape() => new()
	{
		Metadata = new("Textile and leather work/tailor $colour painted barkcloth shoulder cape", "crafts", ["renaissance"], ["item:renaissance_mesoamerican_painted_barkclothcape"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor $colour painted barkcloth shoulder cape",
		Category = "Textile and leather work",
		Blurb = "tailor a $colour painted barkcloth shoulder cape",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress $colour painted barkcloth shoulder cape craft",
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
			new CatalogueCommodityRecipeInput(Grams: 620.0, Material: "barkcloth", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("620 grams of barkcloth", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_mesoamerican_painted_barkclothcape", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour painted barkcloth shoulder cape (@renaissance_mesoamerican_painted_barkclothcape)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorLongPanelledColourCottonLoinGarment() => new()
	{
		Metadata = new("Textile and leather work/tailor long panelled $colour cotton loin garment", "crafts", ["renaissance"], ["item:renaissance_mesoamerican_panelled_loincloth"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor long panelled $colour cotton loin garment",
		Category = "Textile and leather work",
		Blurb = "tailor a long panelled $colour cotton loin garment",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress long panelled $colour cotton loin garment craft",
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
			new(45, "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 pause|pauses to check the proportions before carrying on.", "$0 cut|cuts and join|joins the shaped material with $t1 and $t2. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the seams and set|sets aside $p1.", "$0 find|finds the seams have failed and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 140.0, Material: "cotton", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("140 grams of cotton", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_mesoamerican_panelled_loincloth", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a long panelled $colour cotton loin garment (@renaissance_mesoamerican_panelled_loincloth)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorRectangularSleevelessColourCottonBlouse() => new()
	{
		Metadata = new("Textile and leather work/tailor rectangular sleeveless $colour cotton blouse", "crafts", ["renaissance"], ["item:renaissance_mesoamerican_rectangular_blouse"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor rectangular sleeveless $colour cotton blouse",
		Category = "Textile and leather work",
		Blurb = "tailor a rectangular sleeveless $colour cotton blouse",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress rectangular sleeveless $colour cotton blouse craft",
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
			new CatalogueCommodityRecipeInput(Grams: 380.0, Material: "cotton", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("380 grams of cotton", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_mesoamerican_rectangular_blouse", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a rectangular sleeveless $colour cotton blouse (@renaissance_mesoamerican_rectangular_blouse)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeColourShellAndBeadCeremonialApron() => new()
	{
		Metadata = new("General craftwork/make $colour shell-and-bead ceremonial apron", "crafts", ["renaissance"], ["item:renaissance_mesoamerican_shellbead_apron"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make $colour shell-and-bead ceremonial apron",
		Category = "Decorative Sewing",
		Blurb = "Make a $colour shell-and-bead ceremonial apron.",
		Action = "making a $colour shell-and-bead ceremonial apron",
		ActiveCraftItemSdesc = "an in-progress $colour shell-and-bead ceremonial apron craft",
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
			new(25, "$0 prepare|prepares $i1 for work with $t1 and $t2.", "$0 prepare|prepares $i1 for work with $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(40, "$0 lay|lays out the pattern and sew|sews the decoration in place.", "$0 lay|lays out the pattern and sew|sews the decoration in place.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 examine|examines the spoiled work and set|sets it aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 680.0, Material: "beadwork", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("680 grams of beadwork", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_mesoamerican_shellbead_apron", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour shell-and-bead ceremonial apron (@renaissance_mesoamerican_shellbead_apron)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};
}
