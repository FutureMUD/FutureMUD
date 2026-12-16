#nullable enable

using MudSharp.Body;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.RPG.Checks;

namespace DatabaseSeeder.Seeders;

public static partial class Recipes04Stock
{
	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareBronzeArterialClamp() => new()
	{
		Metadata = new("Medical and Apothecary/prepare bronze arterial clamp", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_bronze_arterial_clamp"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bronze arterial clamp",
		Category = "Medical and Apothecary",
		Blurb = "prepare a bronze arterial clamp",
		Action = "prepareing a bronze arterial clamp",
		ActiveCraftItemSdesc = "an in-progress bronze arterial clamp craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 94.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("94 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_bronze_arterial_clamp", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze arterial clamp (@medieval_medical_bronze_arterial_clamp)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareBronzeCauteryIron() => new()
	{
		Metadata = new("Medical and Apothecary/prepare bronze cautery iron", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_bronze_cautery_iron"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bronze cautery iron",
		Category = "Medical and Apothecary",
		Blurb = "prepare a bronze cautery iron",
		Action = "prepareing a bronze cautery iron",
		ActiveCraftItemSdesc = "an in-progress bronze cautery iron craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 315.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("315 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_bronze_cautery_iron", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze cautery iron (@medieval_medical_bronze_cautery_iron)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareBronzeForceps() => new()
	{
		Metadata = new("Medical and Apothecary/prepare bronze forceps", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_bronze_forceps"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bronze forceps",
		Category = "Medical and Apothecary",
		Blurb = "prepare a pair of bronze forceps",
		Action = "prepareing a pair of bronze forceps",
		ActiveCraftItemSdesc = "an in-progress pair of bronze forceps craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 68.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("68 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_bronze_forceps", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pair of bronze forceps (@medieval_medical_bronze_forceps)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareBronzeOintmentSpatula() => new()
	{
		Metadata = new("Medical and Apothecary/prepare bronze ointment spatula", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_bronze_ointment_spatula"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "form a bronze ointment spatula",
		Category = "Household Metalwork",
		Blurb = "Form a bronze ointment spatula using bronze.",
		Action = "forming a bronze ointment spatula",
		ActiveCraftItemSdesc = "an unfinished bronze ointment spatula",
		Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing20,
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
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 mark|marks the metal, work|works it to shape and smooth|smooths each edge with light blows.", "$0 mark|marks the metal, work|works it to shape and smooth|smooths each edge with light blows.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 38.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("38 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_bronze_ointment_spatula", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze ointment spatula (@medieval_medical_bronze_ointment_spatula)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareBronzeSurgicalScalpel() => new()
	{
		Metadata = new("Medical and Apothecary/prepare bronze surgical scalpel", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_bronze_scalpel"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bronze surgical scalpel",
		Category = "Medical and Apothecary",
		Blurb = "prepare a bronze surgical scalpel",
		Action = "prepareing a bronze surgical scalpel",
		ActiveCraftItemSdesc = "an in-progress bronze surgical scalpel craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 49.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("49 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_bronze_scalpel", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze surgical scalpel (@medieval_medical_bronze_scalpel)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareBronzeSurgicalProbe() => new()
	{
		Metadata = new("Medical and Apothecary/prepare bronze surgical probe", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_bronze_surgical_probe"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bronze surgical probe",
		Category = "Medical and Apothecary",
		Blurb = "prepare a bronze surgical probe",
		Action = "prepareing a bronze surgical probe",
		ActiveCraftItemSdesc = "an in-progress bronze surgical probe craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 26.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("26 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_bronze_surgical_probe", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bronze surgical probe (@medieval_medical_bronze_surgical_probe)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareCurvedBronzeSutureNeedle() => new()
	{
		Metadata = new("Medical and Apothecary/prepare curved bronze suture needle", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_bronze_suture_needle"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "form a curved bronze suture needle",
		Category = "Household Metalwork",
		Blurb = "Form a curved bronze suture needle using bronze.",
		Action = "forming a curved bronze suture needle",
		ActiveCraftItemSdesc = "an unfinished curved bronze suture needle",
		Gate = CatalogueRecipeGates.HouseholdMetalworkBlacksmithing20,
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
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 mark|marks the metal, work|works it to shape and smooth|smooths each edge with light blows.", "$0 mark|marks the metal, work|works it to shape and smooth|smooths each edge with light blows.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 13.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("13 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_bronze_suture_needle", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a curved bronze suture needle (@medieval_medical_bronze_suture_needle)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareBurnCareDressingBox() => new()
	{
		Metadata = new("Medical and Apothecary/prepare burn-care dressing box", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_burn_care_box"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare burn-care dressing box",
		Category = "Medical and Apothecary",
		Blurb = "prepare a burn-care dressing box",
		Action = "prepareing a burn-care dressing box",
		ActiveCraftItemSdesc = "an in-progress burn-care dressing box craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 1163.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1163 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_burn_care_box", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a burn-care dressing box (@medieval_medical_burn_care_box)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareCanvasFieldStretcher() => new()
	{
		Metadata = new("Medical and Apothecary/prepare canvas field stretcher", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_canvas_field_stretcher"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare canvas field stretcher",
		Category = "Medical and Apothecary",
		Blurb = "prepare a canvas field stretcher",
		Action = "prepareing a canvas field stretcher",
		ActiveCraftItemSdesc = "an in-progress canvas field stretcher craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 3900.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("3900 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_canvas_field_stretcher", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a canvas field stretcher (@medieval_medical_canvas_field_stretcher)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareCaravanMedicineRoll() => new()
	{
		Metadata = new("Medical and Apothecary/prepare caravan medicine roll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_caravan_medicine_roll"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare caravan medicine roll",
		Category = "Medical and Apothecary",
		Blurb = "prepare a caravan medicine roll",
		Action = "prepareing a caravan medicine roll",
		ActiveCraftItemSdesc = "an in-progress caravan medicine roll craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 938.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("938 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_caravan_medicine_roll", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a caravan medicine roll (@medieval_medical_caravan_medicine_roll)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareThickCauteryDressingPad() => new()
	{
		Metadata = new("Medical and Apothecary/prepare thick cautery dressing pad", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_cautery_dressing_pad"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cut a thick cautery dressing pad",
		Category = "Infirmary Stores",
		Blurb = "Cut a thick cautery dressing pad using wool.",
		Action = "cutting a thick cautery dressing pad",
		ActiveCraftItemSdesc = "an unfinished thick cautery dressing pad",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 162.0, Material: "wool", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("162 grams of wool", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_cautery_dressing_pad", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a thick cautery dressing pad (@medieval_medical_cautery_dressing_pad)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareWrappedCauteryKit() => new()
	{
		Metadata = new("Medical and Apothecary/prepare wrapped cautery kit", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_cautery_kit"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare wrapped cautery kit",
		Category = "Medical and Apothecary",
		Blurb = "prepare a wrapped cautery kit",
		Action = "prepareing a wrapped cautery kit",
		ActiveCraftItemSdesc = "an in-progress wrapped cautery kit craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 1125.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1125 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_cautery_kit", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a wrapped cautery kit (@medieval_medical_cautery_kit)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareGlazedCeramicApothecaryMortar() => new()
	{
		Metadata = new("Medical and Apothecary/prepare glazed ceramic apothecary mortar", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_ceramic_apothecary_mortar"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare glazed ceramic apothecary mortar",
		Category = "Medical and Apothecary",
		Blurb = "prepare a glazed ceramic apothecary mortar",
		Action = "prepareing a glazed ceramic apothecary mortar",
		ActiveCraftItemSdesc = "an in-progress glazed ceramic apothecary mortar craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 675.0, Material: "glazed ceramic", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("675 grams of glazed ceramic", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_ceramic_apothecary_mortar", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a glazed ceramic apothecary mortar (@medieval_medical_ceramic_apothecary_mortar)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareClayCuppingCup() => new()
	{
		Metadata = new("Medical and Apothecary/prepare clay cupping cup", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_clay_cupping_cup"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "throw a clay cupping cup",
		Category = "Kitchen Pottery",
		Blurb = "Throw a clay cupping cup using clay.",
		Action = "throwing a clay cupping cup",
		ActiveCraftItemSdesc = "an unfinished clay cupping cup",
		Gate = CatalogueRecipeGates.KitchenPotteryPottery10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 centre|centres the clay, open|opens out the form with a steady hand and trim|trims the foot before firing.", "$0 centre|centres the clay, open|opens out the form with a steady hand and trim|trims the foot before firing.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 189.0, Material: "clay", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("189 grams of clay", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Potter's Wheel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Potter's Wheel tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Lit Kiln", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lit Kiln tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_clay_cupping_cup", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a clay cupping cup (@medieval_medical_clay_cupping_cup)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareCleanLinenBandage() => new()
	{
		Metadata = new("Medical and Apothecary/prepare clean linen bandage", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_clean_linen_bandage"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cut a clean linen bandage",
		Category = "Infirmary Stores",
		Blurb = "Cut a clean linen bandage using linen.",
		Action = "cutting a clean linen bandage",
		ActiveCraftItemSdesc = "an unfinished clean linen bandage",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 86.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("86 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_clean_linen_bandage", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a clean linen bandage (@medieval_medical_clean_linen_bandage)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareBundleOfCleanLinenStrips() => new()
	{
		Metadata = new("Medical and Apothecary/prepare bundle of clean linen strips", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_clean_linen_dressing_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cut a bundle of clean linen strips",
		Category = "Infirmary Stores",
		Blurb = "Cut a bundle of clean linen strips using linen.",
		Action = "cutting a bundle of clean linen strips",
		ActiveCraftItemSdesc = "an unfinished bundle of clean linen strips",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 238.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("238 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_clean_linen_dressing_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bundle of clean linen strips (@medieval_medical_clean_linen_dressing_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareStackOfCottonDressingSquares() => new()
	{
		Metadata = new("Medical and Apothecary/prepare stack of cotton dressing squares", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_cotton_dressing_stack"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cut a stack of cotton dressing squares",
		Category = "Infirmary Stores",
		Blurb = "Cut a stack of cotton dressing squares using cotton.",
		Action = "cutting a stack of cotton dressing squares",
		ActiveCraftItemSdesc = "an unfinished stack of cotton dressing squares",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 151.0, Material: "cotton", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("151 grams of cotton", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_cotton_dressing_stack", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a stack of cotton dressing squares (@medieval_medical_cotton_dressing_stack)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareSoftCottonWoundCompress() => new()
	{
		Metadata = new("Medical and Apothecary/prepare soft cotton wound compress", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_cotton_wound_compress"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cut a soft cotton wound compress",
		Category = "Infirmary Stores",
		Blurb = "Cut a soft cotton wound compress using cotton.",
		Action = "cutting a soft cotton wound compress",
		ActiveCraftItemSdesc = "an unfinished soft cotton wound compress",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 103.0, Material: "cotton", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("103 grams of cotton", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_cotton_wound_compress", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a soft cotton wound compress (@medieval_medical_cotton_wound_compress)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareSmallCuppingKit() => new()
	{
		Metadata = new("Medical and Apothecary/prepare small cupping kit", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_cupping_kit"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "blow a small cupping kit",
		Category = "Household Glass",
		Blurb = "Blow a small cupping kit using glass.",
		Action = "blowing a small cupping kit",
		ActiveCraftItemSdesc = "an unfinished small cupping kit",
		Gate = CatalogueRecipeGates.HouseholdGlassGlassblowing20,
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
			new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(55, "$0 turn|turns a gather of hot glass, expand|expands it gently and finish|finishes the mouth before cooling.", "$0 turn|turns a gather of hot glass, expand|expands it gently and finish|finishes the mouth before cooling.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 756.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("756 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Blowpipe", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Blowpipe tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Glory Hole", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Glory Hole tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Annealing Lehr", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Annealing Lehr tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_cupping_kit", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a small cupping kit (@medieval_medical_cupping_kit)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareCasualtyDragSling() => new()
	{
		Metadata = new("Medical and Apothecary/prepare casualty drag sling", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_medical_drag_sling"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cut a casualty drag sling",
		Category = "Household Leatherwork",
		Blurb = "Cut a casualty drag sling using leather, a spool of sewing thread and brass.",
		Action = "cutting a casualty drag sling",
		ActiveCraftItemSdesc = "an unfinished casualty drag sling",
		Gate = CatalogueRecipeGates.HouseholdLeatherworkLeathermaking20,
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
			new(15, "$0 set|sets out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 set|sets out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 cut|cuts the straps with the grain, crease|creases the edges and secure|secures the ends.", "$0 cut|cuts the straps with the grain, crease|creases the edges and secure|secures the ends.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 2268.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2268 grams of leather", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 20.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("20 grams of brass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_drag_sling", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a casualty drag sling (@medieval_medical_drag_sling)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareFieldBandagePacket() => new()
	{
		Metadata = new("Medical and Apothecary/prepare field bandage packet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_field_bandage_packet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cut a field bandage packet",
		Category = "Infirmary Stores",
		Blurb = "Cut a field bandage packet using linen.",
		Action = "cutting a field bandage packet",
		ActiveCraftItemSdesc = "an unfinished field bandage packet",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 194.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("194 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_field_bandage_packet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a field bandage packet (@medieval_medical_field_bandage_packet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareFieldSurgeonSLeatherRoll() => new()
	{
		Metadata = new("Medical and Apothecary/prepare field surgeon\u2019s leather roll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_field_surgeon_roll"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare field surgeon\u2019s leather roll",
		Category = "Medical and Apothecary",
		Blurb = "prepare a field surgeon\u2019s leather roll",
		Action = "prepareing a field surgeon\u2019s leather roll",
		ActiveCraftItemSdesc = "an in-progress field surgeon\u2019s leather roll craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 1200.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1200 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_field_surgeon_roll", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a field surgeon\u2019s leather roll (@medieval_medical_field_surgeon_roll)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareFineSuturingCase() => new()
	{
		Metadata = new("Medical and Apothecary/prepare fine suturing case", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_fine_suturing_case"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare fine suturing case",
		Category = "Medical and Apothecary",
		Blurb = "prepare a fine suturing case",
		Action = "prepareing a fine suturing case",
		ActiveCraftItemSdesc = "an in-progress fine suturing case craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 315.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("315 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_fine_suturing_case", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fine suturing case (@medieval_medical_fine_suturing_case)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareForkedOakWalkingCrutch() => new()
	{
		Metadata = new("Medical and Apothecary/prepare forked oak walking crutch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_forked_oak_crutch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "shape a forked oak walking crutch",
		Category = "Household Joinery",
		Blurb = "Shape a forked oak walking crutch using oak and linen.",
		Action = "shaping a forked oak walking crutch",
		ActiveCraftItemSdesc = "an unfinished forked oak walking crutch",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_forked_oak_crutch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a forked oak walking crutch (@medieval_medical_forked_oak_crutch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareFractureCareSplintBundle() => new()
	{
		Metadata = new("Medical and Apothecary/prepare fracture-care splint bundle", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_fracture_care_bundle"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare fracture-care splint bundle",
		Category = "Medical and Apothecary",
		Blurb = "prepare a fracture-care splint bundle",
		Action = "prepareing a fracture-care splint bundle",
		ActiveCraftItemSdesc = "an in-progress fracture-care splint bundle craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 675.0, Material: "willow", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("675 grams of willow", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_fracture_care_bundle", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fracture-care splint bundle (@medieval_medical_fracture_care_bundle)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareGarlicSalveWoundCloth() => new()
	{
		Metadata = new("Medical and Apothecary/prepare garlic-salve wound cloth", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_garlic_salve_cloth"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare garlic-salve wound cloth",
		Category = "Medical and Apothecary",
		Blurb = "prepare a garlic-salve wound cloth",
		Action = "prepareing a garlic-salve wound cloth",
		ActiveCraftItemSdesc = "an in-progress garlic-salve wound cloth craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 34.0, Material: "garlic", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("34 grams of garlic", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_garlic_salve_cloth", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a garlic-salve wound cloth (@medieval_medical_garlic_salve_cloth)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareSmallGlassCuppingVessel() => new()
	{
		Metadata = new("Medical and Apothecary/prepare small glass cupping vessel", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_glass_cupping_vessel"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "blow a small glass cupping vessel",
		Category = "Household Glass",
		Blurb = "Blow a small glass cupping vessel using glass.",
		Action = "blowing a small glass cupping vessel",
		ActiveCraftItemSdesc = "an unfinished small glass cupping vessel",
		Gate = CatalogueRecipeGates.HouseholdGlassGlassblowing30,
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
			new(15, "$0 set|sets out $i1 beside $t1, $t2 and $t3.", "$0 set|sets out $i1 beside $t1, $t2 and $t3.", ExertionLevel.Stasis, 0),
			new(100, "$0 turn|turns a gather of hot glass, expand|expands it gently and finish|finishes the mouth before cooling.", "$0 turn|turns a gather of hot glass, expand|expands it gently and finish|finishes the mouth before cooling.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 130.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("130 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Blowpipe", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Blowpipe tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Glory Hole", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Glory Hole tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Annealing Lehr", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Annealing Lehr tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_glass_cupping_vessel", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a small glass cupping vessel (@medieval_medical_glass_cupping_vessel)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareHankOfCleanedGutSuture() => new()
	{
		Metadata = new("Medical and Apothecary/prepare hank of cleaned gut suture", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_gut_suture_hank"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "wind a hank of cleaned gut suture",
		Category = "Infirmary Stores",
		Blurb = "Wind a hank of cleaned gut suture using gut and wood.",
		Action = "winding a hank of cleaned gut suture",
		ActiveCraftItemSdesc = "an unfinished hank of cleaned gut suture",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 and $i2 beside $t1.", "$0 set|sets out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
			new(55, "$0 wind|winds $i1 evenly round a smooth core and secure|secures the end.", "$0 wind|winds $i1 evenly round a smooth core and secure|secures the end.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 34.0, Material: "gut", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("34 grams of gut", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 4.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_gut_suture_hank", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a hank of cleaned gut suture (@medieval_medical_gut_suture_hank)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareSmallGutSutureSpool() => new()
	{
		Metadata = new("Medical and Apothecary/prepare small gut suture spool", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_gut_suture_spool"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "wind a small gut suture spool",
		Category = "Infirmary Stores",
		Blurb = "Wind a small gut suture spool using gut and wood.",
		Action = "winding a small gut suture spool",
		ActiveCraftItemSdesc = "an unfinished small gut suture spool",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 and $i2 beside $t1.", "$0 set|sets out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
			new(55, "$0 wind|winds $i1 evenly round a smooth core and secure|secures the end.", "$0 wind|winds $i1 evenly round a smooth core and secure|secures the end.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 39.0, Material: "gut", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("39 grams of gut", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 4.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("4 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_gut_suture_spool", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a small gut suture spool (@medieval_medical_gut_suture_spool)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareGreenHerbalBurnDressing() => new()
	{
		Metadata = new("Medical and Apothecary/prepare green herbal burn dressing", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_herbal_burn_dressing"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "fold a green herbal burn dressing",
		Category = "Infirmary Stores",
		Blurb = "Fold a green herbal burn dressing using herb and linen.",
		Action = "folding a green herbal burn dressing",
		ActiveCraftItemSdesc = "an unfinished green herbal burn dressing",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 portion|portions $i1 and $i2 and fold|folds the dressing into a packet.", "$0 portion|portions $i1 and $i2 and fold|folds the dressing into a packet.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 33.0, Material: "herb", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("33 grams of herb", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 64.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("64 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_herbal_burn_dressing", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a green herbal burn dressing (@medieval_medical_herbal_burn_dressing)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareHoneyedLinenWoundDressing() => new()
	{
		Metadata = new("Medical and Apothecary/prepare honeyed linen wound dressing", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_honeyed_linen_dressing"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "fold a honeyed linen wound dressing",
		Category = "Infirmary Stores",
		Blurb = "Fold a honeyed linen wound dressing using linen and honey.",
		Action = "folding a honeyed linen wound dressing",
		ActiveCraftItemSdesc = "an unfinished honeyed linen wound dressing",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 portion|portions $i1 and $i2 and fold|folds the dressing into a packet.", "$0 portion|portions $i1 and $i2 and fold|folds the dressing into a packet.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 87.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("87 grams of linen", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 10.0, Material: "honey", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("10 grams of honey", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_honeyed_linen_dressing", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a honeyed linen wound dressing (@medieval_medical_honeyed_linen_dressing)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareStickyPacketOfHoneyedCloths() => new()
	{
		Metadata = new("Medical and Apothecary/prepare sticky packet of honeyed cloths", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_honeyed_poultice_cloth_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "fold a sticky packet of honeyed cloths",
		Category = "Infirmary Stores",
		Blurb = "Fold a sticky packet of honeyed cloths using honey and linen.",
		Action = "folding a sticky packet of honeyed cloths",
		ActiveCraftItemSdesc = "an unfinished sticky packet of honeyed cloths",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 portion|portions $i1 and $i2 and fold|folds the dressing into a packet.", "$0 portion|portions $i1 and $i2 and fold|folds the dressing into a packet.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 59.0, Material: "honey", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("59 grams of honey", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 114.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("114 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_honeyed_poultice_cloth_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a sticky packet of honeyed cloths (@medieval_medical_honeyed_poultice_cloth_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareHoneyAndVinegarDressingKit() => new()
	{
		Metadata = new("Medical and Apothecary/prepare honey-and-vinegar dressing kit", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_medical_honey_vinegar_antiseptic_kit"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "stitch a honey-and-vinegar dressing kit",
		Category = "Household Leatherwork",
		Blurb = "Stitch a honey-and-vinegar dressing kit using leather and a spool of sewing thread.",
		Action = "stitching a honey-and-vinegar dressing kit",
		ActiveCraftItemSdesc = "an unfinished honey-and-vinegar dressing kit",
		Gate = CatalogueRecipeGates.HouseholdLeatherworkLeathermaking20,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 punch|punches a line of evenly spaced holes and work|works a saddle stitch all the way round.", "$0 punch|punches a line of evenly spaced holes and work|works a saddle stitch all the way round.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 918.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("918 grams of leather", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_honey_vinegar_antiseptic_kit", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a honey-and-vinegar dressing kit (@medieval_medical_honey_vinegar_antiseptic_kit)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareSmallHornDosingSpoon() => new()
	{
		Metadata = new("Medical and Apothecary/prepare small horn dosing spoon", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_horn_dosing_spoon"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare small horn dosing spoon",
		Category = "Medical and Apothecary",
		Blurb = "prepare a small horn dosing spoon",
		Action = "prepareing a small horn dosing spoon",
		ActiveCraftItemSdesc = "an in-progress small horn dosing spoon craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 15.0, Material: "horn", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("15 grams of horn", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_horn_dosing_spoon", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a small horn dosing spoon (@medieval_medical_horn_dosing_spoon)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareHorsePhysickKit() => new()
	{
		Metadata = new("Medical and Apothecary/prepare horse physick kit", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_horse_physick_kit"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare horse physick kit",
		Category = "Medical and Apothecary",
		Blurb = "prepare a horse physick kit",
		Action = "prepareing a horse physick kit",
		ActiveCraftItemSdesc = "an in-progress horse physick kit craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 1350.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1350 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_horse_physick_kit", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a horse physick kit (@medieval_medical_horse_physick_kit)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareBroadHorseWoundBandage() => new()
	{
		Metadata = new("Medical and Apothecary/prepare broad horse wound bandage", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_horse_wound_bandage"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cut a broad horse wound bandage",
		Category = "Infirmary Stores",
		Blurb = "Cut a broad horse wound bandage using linen.",
		Action = "cutting a broad horse wound bandage",
		ActiveCraftItemSdesc = "an unfinished broad horse wound bandage",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 281.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("281 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_horse_wound_bandage", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a broad horse wound bandage (@medieval_medical_horse_wound_bandage)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareStockedInfirmaryMedicineChest() => new()
	{
		Metadata = new("Medical and Apothecary/prepare stocked infirmary medicine chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_infirmary_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare stocked infirmary medicine chest",
		Category = "Medical and Apothecary",
		Blurb = "prepare a stocked infirmary medicine chest",
		Action = "prepareing a stocked infirmary medicine chest",
		ActiveCraftItemSdesc = "an in-progress stocked infirmary medicine chest craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 7125.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("7125 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_infirmary_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a stocked infirmary medicine chest (@medieval_medical_infirmary_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareLeatherShoulderSupportSling() => new()
	{
		Metadata = new("Medical and Apothecary/prepare leather shoulder support sling", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:medieval_medical_leather_shoulder_sling"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cut a leather shoulder support sling",
		Category = "Household Leatherwork",
		Blurb = "Cut a leather shoulder support sling using leather, a spool of sewing thread and brass.",
		Action = "cutting a leather shoulder support sling",
		ActiveCraftItemSdesc = "an unfinished leather shoulder support sling",
		Gate = CatalogueRecipeGates.HouseholdLeatherworkLeathermaking10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1, $i2 and $i3 beside $t1 and $t2.", "$0 set|sets out $i1, $i2 and $i3 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 cut|cuts the straps with the grain, crease|creases the edges and secure|secures the ends.", "$0 cut|cuts the straps with the grain, crease|creases the edges and secure|secures the ends.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 281.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("281 grams of leather", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 20.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("20 grams of brass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_leather_shoulder_sling", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a leather shoulder support sling (@medieval_medical_leather_shoulder_sling)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareSmallLeechJar() => new()
	{
		Metadata = new("Medical and Apothecary/prepare small leech jar", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_leech_jar"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "throw a small leech jar",
		Category = "Kitchen Pottery",
		Blurb = "Throw a small leech jar using clay and sand.",
		Action = "throwing a small leech jar",
		ActiveCraftItemSdesc = "an unfinished small leech jar",
		Gate = CatalogueRecipeGates.KitchenPotteryPottery20,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 draw|draws the clay up from the foot, narrow|narrows the neck and finish|finishes the lip before firing.", "$0 draw|draws the clay up from the foot, narrow|narrows the neck and finish|finishes the lip before firing.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 885.0, Material: "clay", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("885 grams of clay", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 24.0, Material: "sand", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("24 grams of sand", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Potter's Wheel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Potter's Wheel tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Lit Kiln", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lit Kiln tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_leech_jar", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a small leech jar (@medieval_medical_leech_jar)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareSmallLeftGlassEye() => new()
	{
		Metadata = new("Medical and Apothecary/prepare small left glass eye", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_left_glass_eye"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare small left glass eye",
		Category = "Medical and Apothecary",
		Blurb = "prepare a small left glass eye",
		Action = "prepareing a small left glass eye",
		ActiveCraftItemSdesc = "an in-progress small left glass eye craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 14.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("14 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_left_glass_eye", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a small left glass eye (@medieval_medical_left_glass_eye)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareLeftWoodenLowerLegProsthesis() => new()
	{
		Metadata = new("Medical and Apothecary/prepare left wooden lower-leg prosthesis", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_left_lower_leg_prosthesis"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare left wooden lower-leg prosthesis",
		Category = "Medical and Apothecary",
		Blurb = "prepare a left wooden lower-leg prosthesis",
		Action = "prepareing a left wooden lower-leg prosthesis",
		ActiveCraftItemSdesc = "an in-progress left wooden lower-leg prosthesis craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 1350.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1350 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_left_lower_leg_prosthesis", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a left wooden lower-leg prosthesis (@medieval_medical_left_lower_leg_prosthesis)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPreparePlainLeftWoodenHand() => new()
	{
		Metadata = new("Medical and Apothecary/prepare plain left wooden hand", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_left_plain_hand_prosthesis"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare plain left wooden hand",
		Category = "Medical and Apothecary",
		Blurb = "prepare a plain left wooden hand",
		Action = "prepareing a plain left wooden hand",
		ActiveCraftItemSdesc = "an in-progress plain left wooden hand craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 315.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("315 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_left_plain_hand_prosthesis", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a plain left wooden hand (@medieval_medical_left_plain_hand_prosthesis)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPreparePlainLinenArmSling() => new()
	{
		Metadata = new("Medical and Apothecary/prepare plain linen arm sling", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_linen_arm_sling"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "hem a plain linen arm sling",
		Category = "Household Sewing",
		Blurb = "Hem a plain linen arm sling using linen.",
		Action = "hemming a plain linen arm sling",
		ActiveCraftItemSdesc = "an unfinished plain linen arm sling",
		Gate = CatalogueRecipeGates.HouseholdSewingTailoring10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 square|squares the cut piece along the weave and sew|sews down a narrow double hem.", "$0 square|squares the cut piece along the weave and sew|sews down a narrow double hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 151.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("151 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_linen_arm_sling", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a plain linen arm sling (@medieval_medical_linen_arm_sling)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareLinenMedicineStrainer() => new()
	{
		Metadata = new("Medical and Apothecary/prepare linen medicine strainer", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_linen_medicine_strainer"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "hem a linen medicine strainer",
		Category = "Household Sewing",
		Blurb = "Hem a linen medicine strainer using linen.",
		Action = "hemming a linen medicine strainer",
		ActiveCraftItemSdesc = "an unfinished linen medicine strainer",
		Gate = CatalogueRecipeGates.HouseholdSewingTailoring10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 square|squares the cut piece along the weave and sew|sews down a narrow double hem.", "$0 square|squares the cut piece along the weave and sew|sews down a narrow double hem.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 86.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("86 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_linen_medicine_strainer", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a linen medicine strainer (@medieval_medical_linen_medicine_strainer)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPreparePacketOfLinenSutures() => new()
	{
		Metadata = new("Medical and Apothecary/prepare packet of linen sutures", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_linen_suture_packet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cut a packet of linen sutures",
		Category = "Infirmary Stores",
		Blurb = "Cut a packet of linen sutures using linen.",
		Action = "cutting a packet of linen sutures",
		ActiveCraftItemSdesc = "an unfinished packet of linen sutures",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 27.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("27 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_linen_suture_packet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a packet of linen sutures (@medieval_medical_linen_suture_packet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareMonasticDressingPacket() => new()
	{
		Metadata = new("Medical and Apothecary/prepare monastic dressing packet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_monastic_dressing_packet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cut a monastic dressing packet",
		Category = "Infirmary Stores",
		Blurb = "Cut a monastic dressing packet using linen.",
		Action = "cutting a monastic dressing packet",
		ActiveCraftItemSdesc = "an unfinished monastic dressing packet",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 184.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("184 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_monastic_dressing_packet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a monastic dressing packet (@medieval_medical_monastic_dressing_packet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareMonasticInfirmaryChest() => new()
	{
		Metadata = new("Medical and Apothecary/prepare monastic infirmary chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_monastic_infirmary_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build a monastic infirmary chest",
		Category = "Household Joinery",
		Blurb = "Build a monastic infirmary chest using oak and wrought iron.",
		Action = "building a monastic infirmary chest",
		ActiveCraftItemSdesc = "an unfinished monastic infirmary chest",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", "$0 fit|fits the side panels to the base and check|checks the fittings against the squared frame.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 11286.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("11286 grams of oak", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 594.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("594 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_monastic_infirmary_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a monastic infirmary chest (@medieval_medical_monastic_infirmary_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareNarrowLinenBandageRoll() => new()
	{
		Metadata = new("Medical and Apothecary/prepare narrow linen bandage roll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_narrow_linen_bandage_roll"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cut a narrow linen bandage roll",
		Category = "Infirmary Stores",
		Blurb = "Cut a narrow linen bandage roll using linen.",
		Action = "cutting a narrow linen bandage roll",
		ActiveCraftItemSdesc = "an unfinished narrow linen bandage roll",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 151.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("151 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_narrow_linen_bandage_roll", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a narrow linen bandage roll (@medieval_medical_narrow_linen_bandage_roll)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPreparePaddedLegSplints() => new()
	{
		Metadata = new("Medical and Apothecary/prepare padded leg splints", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_padded_leg_splints"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "shape a pair of padded leg splints",
		Category = "Household Joinery",
		Blurb = "Shape a pair of padded leg splints using wood and linen.",
		Action = "shaping a pair of padded leg splints",
		ActiveCraftItemSdesc = "an unfinished pair of padded leg splints",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 smooth|smooths every edge and wrap|wraps the contact points with folded cloth.", "$0 smooth|smooths every edge and wrap|wraps the contact points with folded cloth.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 872.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("872 grams of wood", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 154.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("154 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_padded_leg_splints", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pair of padded leg splints (@medieval_medical_padded_leg_splints)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPreparePaddedWillowCrutch() => new()
	{
		Metadata = new("Medical and Apothecary/prepare padded willow crutch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_padded_willow_crutch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "shape a padded willow crutch",
		Category = "Household Joinery",
		Blurb = "Shape a padded willow crutch using willow and linen.",
		Action = "shaping a padded willow crutch",
		ActiveCraftItemSdesc = "an unfinished padded willow crutch",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 smooth|smooths every edge and wrap|wraps the contact points with folded cloth.", "$0 smooth|smooths every edge and wrap|wraps the contact points with folded cloth.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 753.0, Material: "willow", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("753 grams of willow", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 133.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("133 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_padded_willow_crutch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a padded willow crutch (@medieval_medical_padded_willow_crutch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPreparePaddedWillowSplints() => new()
	{
		Metadata = new("Medical and Apothecary/prepare padded willow splints", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_padded_willow_splints"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "shape a pair of padded willow splints",
		Category = "Household Joinery",
		Blurb = "Shape a pair of padded willow splints using willow and linen.",
		Action = "shaping a pair of padded willow splints",
		ActiveCraftItemSdesc = "an unfinished pair of padded willow splints",
		Gate = CatalogueRecipeGates.HouseholdJoineryCarpentry20,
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
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 smooth|smooths every edge and wrap|wraps the contact points with folded cloth.", "$0 smooth|smooths every edge and wrap|wraps the contact points with folded cloth.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 386.0, Material: "willow", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("386 grams of willow", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 68.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("68 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_padded_willow_splints", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pair of padded willow splints (@medieval_medical_padded_willow_splints)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPreparePlainWoundTendingRoll() => new()
	{
		Metadata = new("Medical and Apothecary/prepare plain wound-tending roll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_plain_tending_roll"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare plain wound-tending roll",
		Category = "Medical and Apothecary",
		Blurb = "prepare a plain wound-tending roll",
		Action = "prepareing a plain wound-tending roll",
		ActiveCraftItemSdesc = "an in-progress plain wound-tending roll craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 405.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("405 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_plain_tending_roll", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a plain wound-tending roll (@medieval_medical_plain_tending_roll)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPreparePlasteredHerbalPoulticePad() => new()
	{
		Metadata = new("Medical and Apothecary/prepare plastered herbal poultice pad", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_plastered_poultice_pad"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "fold a plastered herbal poultice pad",
		Category = "Infirmary Stores",
		Blurb = "Fold a plastered herbal poultice pad using herb and linen.",
		Action = "folding a plastered herbal poultice pad",
		ActiveCraftItemSdesc = "an unfinished plastered herbal poultice pad",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary15,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", "$0 set|sets out $i1 and $i2 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(55, "$0 portion|portions $i1 and $i2 and fold|folds the dressing into a packet.", "$0 portion|portions $i1 and $i2 and fold|folds the dressing into a packet.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 51.0, Material: "herb", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("51 grams of herb", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 100.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("100 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_plastered_poultice_pad", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a plastered herbal poultice pad (@medieval_medical_plastered_poultice_pad)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareBundleOfReedFingerSplints() => new()
	{
		Metadata = new("Medical and Apothecary/prepare bundle of reed finger splints", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_reed_finger_splints"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "bind a bundle of reed finger splints",
		Category = "Rush and Willow Work",
		Blurb = "Bind a bundle of reed finger splints using reed and linen.",
		Action = "binding a bundle of reed finger splints",
		ActiveCraftItemSdesc = "an unfinished bundle of reed finger splints",
		Gate = CatalogueRecipeGates.RushAndWillowWorkBasketry10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 and $i2 beside $t1.", "$0 set|sets out $i1 and $i2 beside $t1.", ExertionLevel.Stasis, 0),
			new(30, "$0 sort|sorts the reeds by length and bind|binds them into a flat bundle.", "$0 sort|sorts the reeds by length and bind|binds them into a flat bundle.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 69.0, Material: "reed", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("69 grams of reed", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 17.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("17 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_reed_finger_splints", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bundle of reed finger splints (@medieval_medical_reed_finger_splints)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareRightBronzeHookHand() => new()
	{
		Metadata = new("Medical and Apothecary/prepare right bronze hook hand", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_right_hook_hand"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare right bronze hook hand",
		Category = "Medical and Apothecary",
		Blurb = "prepare a right bronze hook hand",
		Action = "prepareing a right bronze hook hand",
		ActiveCraftItemSdesc = "an in-progress right bronze hook hand craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 390.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("390 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_right_hook_hand", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a right bronze hook hand (@medieval_medical_right_hook_hand)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareRightWoodenLowerLegProsthesis() => new()
	{
		Metadata = new("Medical and Apothecary/prepare right wooden lower-leg prosthesis", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_right_lower_leg_prosthesis"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare right wooden lower-leg prosthesis",
		Category = "Medical and Apothecary",
		Blurb = "prepare a right wooden lower-leg prosthesis",
		Action = "prepareing a right wooden lower-leg prosthesis",
		ActiveCraftItemSdesc = "an in-progress right wooden lower-leg prosthesis craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 1350.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1350 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_right_lower_leg_prosthesis", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a right wooden lower-leg prosthesis (@medieval_medical_right_lower_leg_prosthesis)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareOrnamentalRightProstheticFoot() => new()
	{
		Metadata = new("Medical and Apothecary/prepare ornamental right prosthetic foot", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_right_ornamental_foot"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare ornamental right prosthetic foot",
		Category = "Medical and Apothecary",
		Blurb = "prepare an ornamental right prosthetic foot",
		Action = "prepareing an ornamental right prosthetic foot",
		ActiveCraftItemSdesc = "an in-progress ornamental right prosthetic foot craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 420.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("420 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_right_ornamental_foot", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an ornamental right prosthetic foot (@medieval_medical_right_ornamental_foot)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareRoughLinenBandage() => new()
	{
		Metadata = new("Medical and Apothecary/prepare rough linen bandage", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_rough_linen_bandage"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cut a rough linen bandage",
		Category = "Infirmary Stores",
		Blurb = "Cut a rough linen bandage using linen.",
		Action = "cutting a rough linen bandage",
		ActiveCraftItemSdesc = "an unfinished rough linen bandage",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 59.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("59 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_rough_linen_bandage", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a rough linen bandage (@medieval_medical_rough_linen_bandage)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareShipboardWoundChest() => new()
	{
		Metadata = new("Medical and Apothecary/prepare shipboard wound chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_shipboard_wound_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare shipboard wound chest",
		Category = "Medical and Apothecary",
		Blurb = "prepare a shipboard wound chest",
		Action = "prepareing a shipboard wound chest",
		ActiveCraftItemSdesc = "an in-progress shipboard wound chest craft",
		Gate = CatalogueRecipeGates.MedievalMedicalAndApothecaryCraftingApothecary10,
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
			new CatalogueCommodityRecipeInput(Grams: 5400.0, Material: "wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5400 grams of wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Knife", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Knife tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_shipboard_wound_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a shipboard wound chest (@medieval_medical_shipboard_wound_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndApothecaryPrepareCardOfFineSilkSutures() => new()
	{
		Metadata = new("Medical and Apothecary/prepare card of fine silk sutures", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_medical_silk_suture_card"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Medieval.cs:893", []),
		RequiredAnyEra = ["medieval"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cut a card of fine silk sutures",
		Category = "Infirmary Stores",
		Blurb = "Cut a card of fine silk sutures using silk.",
		Action = "cutting a card of fine silk sutures",
		ActiveCraftItemSdesc = "an unfinished card of fine silk sutures",
		Gate = CatalogueRecipeGates.InfirmaryStoresApothecary10,
		Trait = null,
		AppearProg = null,
		CanUseProg = null,
		WhyCannotUseProg = null,
		OnStartProg = null,
		OnFinishProg = null,
		OnCancelProg = null,
		Difficulty = Difficulty.Easy,
		Threshold = Outcome.MinorFail,
		FreeChecks = 5,
		FailPhase = 3,
		Interruptable = false,
		Phases = [
			new(15, "$0 set|sets out $i1 beside $t1 and $t2.", "$0 set|sets out $i1 beside $t1 and $t2.", ExertionLevel.Stasis, 0),
			new(30, "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", "$0 lay|lays the fibres square, trim|trims stray ends and fold|folds the edges inward.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 19.0, Material: "silk", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("19 grams of silk", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "medieval_medical_silk_suture_card", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a card of fine silk sutures (@medieval_medical_silk_suture_card)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};
}
