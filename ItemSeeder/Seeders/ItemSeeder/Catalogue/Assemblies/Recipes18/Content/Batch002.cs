#nullable enable

using MudSharp.Body;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.RPG.Checks;

namespace DatabaseSeeder.Seeders;

public static partial class Recipes18Stock
{
	public static CatalogueRecipeDefinition GeneralCraftworkMakeColourSleevelessCanvasDeckSmock() => new()
	{
		Metadata = new("General craftwork/make $colour sleeveless canvas deck smock", "crafts", ["renaissance"], ["item:renaissance_maritime_sleeveless_decksmock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make $colour sleeveless canvas deck smock",
		Category = "General craftwork",
		Blurb = "make a $colour sleeveless canvas deck smock",
		Action = "making a finished item",
		ActiveCraftItemSdesc = "an in-progress $colour sleeveless canvas deck smock craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingLabouring15,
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
			new(25, "$0 examine|examines $i1 and set|sets up the work with $t1.", "$0 examine|examines $i1 and set|sets up the work with $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 shape|shapes the prepared material, checking the form as it develops. $0 pause|pauses to check the proportions before carrying on.", "$0 shape|shapes the prepared material, checking the form as it develops. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 find|finds the work unsound and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 480.0, Material: "canvas", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("480 grams of canvas", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_maritime_sleeveless_decksmock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour sleeveless canvas deck smock (@renaissance_maritime_sleeveless_decksmock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeColourTarredCanvasBrimmedSeamanHat() => new()
	{
		Metadata = new("General craftwork/make $colour tarred canvas brimmed seaman hat", "crafts", ["renaissance"], ["item:renaissance_maritime_tarred_brimhat"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make $colour tarred canvas brimmed seaman hat",
		Category = "General craftwork",
		Blurb = "make a $colour tarred canvas brimmed seaman hat",
		Action = "making a finished item",
		ActiveCraftItemSdesc = "an in-progress $colour tarred canvas brimmed seaman hat craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingLabouring15,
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
			new(25, "$0 examine|examines $i1 and set|sets up the work with $t1.", "$0 examine|examines $i1 and set|sets up the work with $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 shape|shapes the prepared material, checking the form as it develops. $0 measure|measures the developing form against the intended finish.", "$0 shape|shapes the prepared material, checking the form as it develops. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 find|finds the work unsound and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 190.0, Material: "canvas", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("190 grams of canvas", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_maritime_tarred_brimhat", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour tarred canvas brimmed seaman hat (@renaissance_maritime_tarred_brimhat)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition TextileAndLeatherWorkTailorColourTarredHighDeckShoes() => new()
	{
		Metadata = new("Textile and leather work/tailor $colour tarred high deck shoes", "crafts", ["renaissance"], ["item:renaissance_maritime_tarred_highshoes"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "tailor $colour tarred high deck shoes",
		Category = "Textile and leather work",
		Blurb = "tailor a pair of $colour tarred high deck shoes",
		Action = "tailoring a textile or leather item",
		ActiveCraftItemSdesc = "an in-progress $colour tarred high deck shoes craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingLeathermaking15,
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
			new(25, "$0 lay|lays out $i1 and open|opens the stitch points with $t1.", "$0 lay|lays out $i1 and open|opens the stitch points with $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 cut|cuts the leather to shape with $t2 and work|works its edges true. $0 turn|turns the work over to judge its balance.", "$0 cut|cuts the leather to shape with $t2 and work|works its edges true. $0 turn|turns the work over to judge its balance.", ExertionLevel.Stasis, 0),
			new(25, "$0 burnish|burnishes the finished leatherwork and set|sets aside $p1.", "$0 split|splits the leatherwork and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 690.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("690 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_maritime_tarred_highshoes", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a pair of $colour tarred high deck shoes (@renaissance_maritime_tarred_highshoes)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition GeneralCraftworkMakeColourShortTreatedCanvasDeckCape() => new()
	{
		Metadata = new("General craftwork/make $colour short treated-canvas deck cape", "crafts", ["renaissance"], ["item:renaissance_maritime_treated_canvas_cape"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "make $colour short treated-canvas deck cape",
		Category = "General craftwork",
		Blurb = "make a $colour short treated-canvas deck cape",
		Action = "making a finished item",
		ActiveCraftItemSdesc = "an in-progress $colour short treated-canvas deck cape craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingLabouring15,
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
			new(25, "$0 examine|examines $i1 and set|sets up the work with $t1.", "$0 examine|examines $i1 and set|sets up the work with $t1.", ExertionLevel.Stasis, 0),
			new(40, "$0 shape|shapes the prepared material, checking the form as it develops. $0 measure|measures the developing form against the intended finish.", "$0 shape|shapes the prepared material, checking the form as it develops. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(25, "$0 finish|finishes the work and set|sets aside $p1.", "$0 find|finds the work unsound and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1050.0, Material: "canvas", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1050 grams of canvas", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_maritime_treated_canvas_cape", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a $colour short treated-canvas deck cape (@renaissance_maritime_treated_canvas_cape)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareAdjustableCrutch() => new()
	{
		Metadata = new("Medical and repair/prepare adjustable crutch", "crafts", ["renaissance"], ["item:renaissance_medical_adjustable_crutch"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "shape an adjustable crutch",
		Category = "Household Joinery",
		Blurb = "Shape an adjustable crutch using oak and linen.",
		Action = "shaping an adjustable crutch",
		ActiveCraftItemSdesc = "an unfinished adjustable crutch",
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_adjustable_crutch", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an adjustable crutch (@renaissance_medical_adjustable_crutch)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareAlbarelloDrugJar() => new()
	{
		Metadata = new("Medical and repair/prepare albarello drug jar", "crafts", ["renaissance"], ["item:renaissance_medical_albarello_drug_jar"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "throw a blue-banded albarello",
		Category = "Kitchen Pottery",
		Blurb = "Throw a blue-banded albarello using clay and sand.",
		Action = "throwing a blue-banded albarello",
		ActiveCraftItemSdesc = "an unfinished blue-banded albarello",
		Gate = CatalogueRecipeGates.KitchenPotteryPottery25,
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
			new(100, "$0 draw|draws the sides of the jar inward and turn|turns out a short rim to take a tied cover.", "$0 draw|draws the sides of the jar inward and turn|turns out a short rim to take a tied cover.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 173.0, Material: "clay", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("173 grams of clay", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 15.0, Material: "sand", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("15 grams of sand", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Potter's Wheel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Potter's Wheel tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Lit Kiln", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Lit Kiln tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_albarello_drug_jar", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a blue-banded albarello (@renaissance_medical_albarello_drug_jar)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareAlumStock() => new()
	{
		Metadata = new("Medical and repair/prepare alum stock", "crafts", ["renaissance"], ["item:renaissance_medical_alum_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "pack a paper twist of alum",
		Category = "Infirmary Stores",
		Blurb = "Pack a paper twist of alum using alum and paper.",
		Action = "packing a paper twist of alum",
		ActiveCraftItemSdesc = "an unfinished paper twist of alum",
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
			new(55, "$0 sort|sorts $i1 and fold|folds $i2 around each small portion.", "$0 sort|sorts $i1 and fold|folds $i2 around each small portion.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "alum", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of alum", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_alum_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a paper twist of alum (@renaissance_medical_alum_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareAmputationKnife() => new()
	{
		Metadata = new("Medical and repair/prepare amputation knife", "crafts", ["renaissance"], ["item:renaissance_medical_amputation_knife"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge an amputation knife",
		Category = "Toolsmithing",
		Blurb = "Forge an amputation knife using wrought iron.",
		Action = "forging an amputation knife",
		ActiveCraftItemSdesc = "an unfinished amputation knife",
		Gate = CatalogueRecipeGates.ToolsmithingBlacksmithing20,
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_amputation_knife", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an amputation knife (@renaissance_medical_amputation_knife)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareAnimalBandage() => new()
	{
		Metadata = new("Medical and repair/prepare animal bandage", "crafts", ["renaissance"], ["item:renaissance_medical_animal_bandage"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare animal bandage",
		Category = "Medical and repair",
		Blurb = "prepare an animal bandage",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress animal bandage craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 420.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("420 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_animal_bandage", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an animal bandage (@renaissance_medical_animal_bandage)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareAnimalDosingHorn() => new()
	{
		Metadata = new("Medical and repair/prepare animal dosing horn", "crafts", ["renaissance"], ["item:renaissance_medical_animal_dosing_horn"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare animal dosing horn",
		Category = "Medical and repair",
		Blurb = "prepare an animal dosing horn",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress animal dosing horn craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 pause|pauses to check the proportions before carrying on.", "$0 measure|measures the prepared material and work|works it with $t2. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 180.0, Material: "horn", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("180 grams of horn", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_animal_dosing_horn", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an animal dosing horn (@renaissance_medical_animal_dosing_horn)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareAnimalSplint() => new()
	{
		Metadata = new("Medical and repair/prepare animal splint", "crafts", ["renaissance"], ["item:renaissance_medical_animal_splint"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare animal splint",
		Category = "Medical and repair",
		Blurb = "prepare an animal splint",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress animal splint craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 pause|pauses to check the proportions before carrying on.", "$0 measure|measures the prepared material and work|works it with $t2. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 420.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("420 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_animal_splint", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an animal splint (@renaissance_medical_animal_splint)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareApothecaryMortar() => new()
	{
		Metadata = new("Medical and repair/prepare apothecary mortar", "crafts", ["renaissance"], ["item:renaissance_medical_apothecary_mortar"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "dress an apothecary mortar",
		Category = "Household Stonework",
		Blurb = "Dress an apothecary mortar using granite.",
		Action = "dressing an apothecary mortar",
		ActiveCraftItemSdesc = "an unfinished apothecary mortar",
		Gate = CatalogueRecipeGates.HouseholdStoneworkMasonry20,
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
			new(55, "$0 strike|strikes along the marked outline and smooth|smooths away the last high spots.", "$0 strike|strikes along the marked outline and smooth|smooths away the last high spots.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1350.0, Material: "granite", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1350 grams of granite", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Stone Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Stone Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_apothecary_mortar", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an apothecary mortar (@renaissance_medical_apothecary_mortar)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareArmSling() => new()
	{
		Metadata = new("Medical and repair/prepare arm sling", "crafts", ["renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:renaissance_medical_arm_sling"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "hem an arm sling",
		Category = "Household Sewing",
		Blurb = "Hem an arm sling using linen and a spool of sewing thread.",
		Action = "hemming an arm sling",
		ActiveCraftItemSdesc = "an unfinished arm sling",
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_arm_sling", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an arm sling (@renaissance_medical_arm_sling)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareAromaticVinegarCloth() => new()
	{
		Metadata = new("Medical and repair/prepare aromatic vinegar cloth", "crafts", ["renaissance"], ["item:renaissance_medical_aromatic_vinegar_cloth"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "fold an aromatic vinegar cloth",
		Category = "Infirmary Stores",
		Blurb = "Fold an aromatic vinegar cloth using linen and white wine vinegar.",
		Action = "folding an aromatic vinegar cloth",
		ActiveCraftItemSdesc = "an unfinished aromatic vinegar cloth",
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
			new CatalogueCommodityRecipeInput(Grams: 454.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("454 grams of linen", []), QualityWeight = 1 },
			new CatalogueLiquidRecipeInput(Liquid: "white wine vinegar", Litres: 0.01) { Compatibility = new("10 millilitres of white wine vinegar", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Mixing Bowl", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Mixing Bowl tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_aromatic_vinegar_cloth", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an aromatic vinegar cloth (@renaissance_medical_aromatic_vinegar_cloth)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareArteryForceps() => new()
	{
		Metadata = new("Medical and repair/prepare artery forceps", "crafts", ["renaissance"], ["item:renaissance_medical_artery_forceps"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge an artery forceps",
		Category = "Toolsmithing",
		Blurb = "Forge an artery forceps using wrought iron.",
		Action = "forging an artery forceps",
		ActiveCraftItemSdesc = "an unfinished artery forceps",
		Gate = CatalogueRecipeGates.ToolsmithingBlacksmithing20,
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_artery_forceps", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an artery forceps (@renaissance_medical_artery_forceps)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareAstrologicalDiagnosticGlass() => new()
	{
		Metadata = new("Medical and repair/prepare astrological diagnostic glass", "crafts", ["renaissance"], ["item:renaissance_medical_astrological_diagnostic_glass"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "blow an astrological diagnostic glass",
		Category = "Household Glass",
		Blurb = "Blow an astrological diagnostic glass using glass.",
		Action = "blowing an astrological diagnostic glass",
		ActiveCraftItemSdesc = "an unfinished astrological diagnostic glass",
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
			new CatalogueCommodityRecipeInput(Grams: 227.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("227 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Blowpipe", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Blowpipe tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Glory Hole", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Glory Hole tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Annealing Lehr", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Annealing Lehr tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_astrological_diagnostic_glass", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an astrological diagnostic glass (@renaissance_medical_astrological_diagnostic_glass)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareBarberSurgeonCase() => new()
	{
		Metadata = new("Medical and repair/prepare barber surgeon case", "crafts", ["renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:renaissance_medical_barber_surgeon_case"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "stitch a barber surgeon case",
		Category = "Household Leatherwork",
		Blurb = "Stitch a barber surgeon case using leather and a spool of sewing thread.",
		Action = "stitching a barber surgeon case",
		ActiveCraftItemSdesc = "an unfinished barber surgeon case",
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
			new CatalogueCommodityRecipeInput(Grams: 1944.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1944 grams of leather", []), QualityWeight = 1 },
			new CatalogueItemRecipeInput(ItemStableReference: "medieval_industry_stock_sewing_thread", Quantity: 1) { Compatibility = new("1x a spool of sewing thread (@medieval_industry_stock_sewing_thread)", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_barber_surgeon_case", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a barber surgeon case (@renaissance_medical_barber_surgeon_case)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareBenzoinResinStock() => new()
	{
		Metadata = new("Medical and repair/prepare benzoin resin stock", "crafts", ["renaissance"], ["item:renaissance_medical_benzoin_resin_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "wrap a packet of benzoin resin",
		Category = "Infirmary Stores",
		Blurb = "Wrap a packet of benzoin resin using benzoin resin and paper.",
		Action = "wrapping a packet of benzoin resin",
		ActiveCraftItemSdesc = "an unfinished packet of benzoin resin",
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
			new(55, "$0 sort|sorts $i1 and fold|folds $i2 around each small portion.", "$0 sort|sorts $i1 and fold|folds $i2 around each small portion.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "benzoin resin", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of benzoin resin", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_benzoin_resin_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a packet of benzoin resin (@renaissance_medical_benzoin_resin_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareBirthingStool() => new()
	{
		Metadata = new("Medical and repair/prepare birthing stool", "crafts", ["renaissance"], ["item:renaissance_medical_birthing_stool"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build a birthing stool",
		Category = "Household Joinery",
		Blurb = "Build a birthing stool using oak and beech.",
		Action = "building a birthing stool",
		ActiveCraftItemSdesc = "an unfinished birthing stool",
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
			new(55, "$0 mark|marks the seat, cut|cuts the joints and drive|drives pegs into the supporting frame.", "$0 mark|marks the seat, cut|cuts the joints and drive|drives pegs into the supporting frame.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1847.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1847 grams of oak", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of beech", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_birthing_stool", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a birthing stool (@renaissance_medical_birthing_stool)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareBoneSaw() => new()
	{
		Metadata = new("Medical and repair/prepare bone saw", "crafts", ["renaissance"], ["item:renaissance_medical_bone_saw"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge a bone saw",
		Category = "Toolsmithing",
		Blurb = "Forge a bone saw using wrought iron.",
		Action = "forging a bone saw",
		ActiveCraftItemSdesc = "an unfinished bone saw",
		Gate = CatalogueRecipeGates.ToolsmithingBlacksmithing20,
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_bone_saw", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bone saw (@renaissance_medical_bone_saw)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareBrassBalance() => new()
	{
		Metadata = new("Medical and repair/prepare brass balance", "crafts", ["renaissance"], ["item:renaissance_medical_brass_balance"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "form a brass balance",
		Category = "Household Metalwork",
		Blurb = "Form a brass balance using brass.",
		Action = "forming a brass balance",
		ActiveCraftItemSdesc = "an unfinished brass balance",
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
			new CatalogueCommodityRecipeInput(Grams: 454.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("454 grams of brass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_brass_balance", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a brass balance (@renaissance_medical_brass_balance)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareBulletExtractor() => new()
	{
		Metadata = new("Medical and repair/prepare bullet extractor", "crafts", ["renaissance"], ["item:renaissance_medical_bullet_extractor"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare bullet extractor",
		Category = "Medical and repair",
		Blurb = "prepare a bullet extractor",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress bullet extractor craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_bullet_extractor", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bullet extractor (@renaissance_medical_bullet_extractor)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareCampaignMedicineChest() => new()
	{
		Metadata = new("Medical and repair/prepare campaign medicine chest", "crafts", ["renaissance"], ["item:renaissance_medical_campaign_medicine_chest"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build a campaign medicine chest",
		Category = "Household Joinery",
		Blurb = "Build a campaign medicine chest using oak and wrought iron.",
		Action = "building a campaign medicine chest",
		ActiveCraftItemSdesc = "an unfinished campaign medicine chest",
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
			new CatalogueCommodityRecipeInput(Grams: 1847.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1847 grams of oak", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "wrought iron", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of wrought iron", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_campaign_medicine_chest", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a campaign medicine chest (@renaissance_medical_campaign_medicine_chest)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareCamphorStock() => new()
	{
		Metadata = new("Medical and repair/prepare camphor stock", "crafts", ["renaissance"], ["item:renaissance_medical_camphor_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "wrap a packet of camphor",
		Category = "Infirmary Stores",
		Blurb = "Wrap a packet of camphor using camphor and paper.",
		Action = "wrapping a packet of camphor",
		ActiveCraftItemSdesc = "an unfinished packet of camphor",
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
			new(55, "$0 sort|sorts $i1 and fold|folds $i2 around each small portion.", "$0 sort|sorts $i1 and fold|folds $i2 around each small portion.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "camphor", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of camphor", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_camphor_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a packet of camphor (@renaissance_medical_camphor_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareCasualtyLitter() => new()
	{
		Metadata = new("Medical and repair/prepare casualty litter", "crafts", ["renaissance"], ["item:renaissance_medical_casualty_litter"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "frame a casualty litter",
		Category = "Household Joinery",
		Blurb = "Frame a casualty litter using oak and hemp.",
		Action = "framing a casualty litter",
		ActiveCraftItemSdesc = "an unfinished casualty litter",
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
			new(55, "$0 bore|bores the rails at even intervals and lace|laces cord across the frame.", "$0 bore|bores the rails at even intervals and lace|laces cord across the frame.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1827.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1827 grams of oak", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 117.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("117 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_casualty_litter", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a casualty litter (@renaissance_medical_casualty_litter)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareCatheter() => new()
	{
		Metadata = new("Medical and repair/prepare catheter", "crafts", ["renaissance"], ["item:renaissance_medical_catheter"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge a catheter",
		Category = "Toolsmithing",
		Blurb = "Forge a catheter using wrought iron.",
		Action = "forging a catheter",
		ActiveCraftItemSdesc = "an unfinished catheter",
		Gate = CatalogueRecipeGates.ToolsmithingBlacksmithing20,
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_catheter", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a catheter (@renaissance_medical_catheter)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareCattleLancet() => new()
	{
		Metadata = new("Medical and repair/prepare cattle lancet", "crafts", ["renaissance"], ["item:renaissance_medical_cattle_lancet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare cattle lancet",
		Category = "Medical and repair",
		Blurb = "prepare a cattle lancet",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress cattle lancet craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_cattle_lancet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a cattle lancet (@renaissance_medical_cattle_lancet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareCauteryIron() => new()
	{
		Metadata = new("Medical and repair/prepare cautery iron", "crafts", ["renaissance"], ["item:renaissance_medical_cautery_iron"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge a cautery iron",
		Category = "Toolsmithing",
		Blurb = "Forge a cautery iron using wrought iron.",
		Action = "forging a cautery iron",
		ActiveCraftItemSdesc = "an unfinished cautery iron",
		Gate = CatalogueRecipeGates.ToolsmithingBlacksmithing20,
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_cautery_iron", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a cautery iron (@renaissance_medical_cautery_iron)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareChamomileStock() => new()
	{
		Metadata = new("Medical and repair/prepare chamomile stock", "crafts", ["renaissance"], ["item:renaissance_medical_chamomile_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "wrap a packet of dried chamomile",
		Category = "Infirmary Stores",
		Blurb = "Wrap a packet of dried chamomile using chamomile and paper.",
		Action = "wrapping a packet of dried chamomile",
		ActiveCraftItemSdesc = "an unfinished packet of dried chamomile",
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
			new(55, "$0 sort|sorts $i1 and fold|folds $i2 around each small portion.", "$0 sort|sorts $i1 and fold|folds $i2 around each small portion.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "chamomile", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of chamomile", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_chamomile_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a packet of dried chamomile (@renaissance_medical_chamomile_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareCinnamonStock() => new()
	{
		Metadata = new("Medical and repair/prepare cinnamon stock", "crafts", ["renaissance"], ["item:renaissance_medical_cinnamon_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "pack a bundle of cinnamon bark",
		Category = "Infirmary Stores",
		Blurb = "Pack a bundle of cinnamon bark using cinnamon and paper.",
		Action = "packing a bundle of cinnamon bark",
		ActiveCraftItemSdesc = "an unfinished bundle of cinnamon bark",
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
			new(55, "$0 sort|sorts $i1 and fold|folds $i2 around each small portion.", "$0 sort|sorts $i1 and fold|folds $i2 around each small portion.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "cinnamon", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of cinnamon", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_cinnamon_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a bundle of cinnamon bark (@renaissance_medical_cinnamon_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareClovesStock() => new()
	{
		Metadata = new("Medical and repair/prepare cloves stock", "crafts", ["renaissance"], ["item:renaissance_medical_cloves_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "pack a twist of dried cloves",
		Category = "Infirmary Stores",
		Blurb = "Pack a twist of dried cloves using cloves and paper.",
		Action = "packing a twist of dried cloves",
		ActiveCraftItemSdesc = "an unfinished twist of dried cloves",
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
			new(55, "$0 sort|sorts $i1 and fold|folds $i2 around each small portion.", "$0 sort|sorts $i1 and fold|folds $i2 around each small portion.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "cloves", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of cloves", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_cloves_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a twist of dried cloves (@renaissance_medical_cloves_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareCorpseShroud() => new()
	{
		Metadata = new("Medical and repair/prepare corpse shroud", "crafts", ["renaissance"], ["item:medieval_industry_stock_sewing_thread", "item:renaissance_medical_corpse_shroud"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "hem a corpse shroud",
		Category = "Household Sewing",
		Blurb = "Hem a corpse shroud using linen and a spool of sewing thread.",
		Action = "hemming a corpse shroud",
		ActiveCraftItemSdesc = "an unfinished corpse shroud",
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_corpse_shroud", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a corpse shroud (@renaissance_medical_corpse_shroud)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareCuppingGlass() => new()
	{
		Metadata = new("Medical and repair/prepare cupping glass", "crafts", ["renaissance"], ["item:renaissance_medical_cupping_glass"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "blow a cupping glass",
		Category = "Household Glass",
		Blurb = "Blow a cupping glass using glass.",
		Action = "blowing a cupping glass",
		ActiveCraftItemSdesc = "an unfinished cupping glass",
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
			new CatalogueCommodityRecipeInput(Grams: 173.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("173 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Blowpipe", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Blowpipe tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Glory Hole", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Glory Hole tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Annealing Lehr", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Annealing Lehr tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_cupping_glass", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a cupping glass (@renaissance_medical_cupping_glass)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareDentalForceps() => new()
	{
		Metadata = new("Medical and repair/prepare dental forceps", "crafts", ["renaissance"], ["item:renaissance_medical_dental_forceps"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge a dental forceps",
		Category = "Toolsmithing",
		Blurb = "Forge a dental forceps using wrought iron.",
		Action = "forging a dental forceps",
		ActiveCraftItemSdesc = "an unfinished dental forceps",
		Gate = CatalogueRecipeGates.ToolsmithingBlacksmithing20,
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_dental_forceps", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a dental forceps (@renaissance_medical_dental_forceps)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareDentalPelican() => new()
	{
		Metadata = new("Medical and repair/prepare dental pelican", "crafts", ["renaissance"], ["item:renaissance_medical_dental_pelican"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge a dental pelican",
		Category = "Toolsmithing",
		Blurb = "Forge a dental pelican using wrought iron.",
		Action = "forging a dental pelican",
		ActiveCraftItemSdesc = "an unfinished dental pelican",
		Gate = CatalogueRecipeGates.ToolsmithingBlacksmithing20,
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_dental_pelican", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a dental pelican (@renaissance_medical_dental_pelican)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareDissectionSheet() => new()
	{
		Metadata = new("Medical and repair/prepare dissection sheet", "crafts", ["renaissance"], ["item:renaissance_medical_dissection_sheet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "hem a dissection sheet",
		Category = "Household Sewing",
		Blurb = "Hem a dissection sheet using linen.",
		Action = "hemming a dissection sheet",
		ActiveCraftItemSdesc = "an unfinished dissection sheet",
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
			new CatalogueCommodityRecipeInput(Grams: 270.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("270 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Sewing Needle", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Sewing Needle tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_dissection_sheet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a dissection sheet (@renaissance_medical_dissection_sheet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareDistillationAlembic() => new()
	{
		Metadata = new("Medical and repair/prepare distillation alembic", "crafts", ["renaissance"], ["item:renaissance_medical_distillation_alembic"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "blow a distillation alembic",
		Category = "Household Glass",
		Blurb = "Blow a distillation alembic using glass.",
		Action = "blowing a distillation alembic",
		ActiveCraftItemSdesc = "an unfinished distillation alembic",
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
			new CatalogueCommodityRecipeInput(Grams: 173.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("173 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Blowpipe", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Blowpipe tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Glory Hole", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Glory Hole tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Annealing Lehr", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Annealing Lehr tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_distillation_alembic", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a distillation alembic (@renaissance_medical_distillation_alembic)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareDragHarness() => new()
	{
		Metadata = new("Medical and repair/prepare drag harness", "crafts", ["renaissance"], ["item:renaissance_medical_drag_harness"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare drag harness",
		Category = "Medical and repair",
		Blurb = "prepare a drag harness",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress drag harness craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 pause|pauses to check the proportions before carrying on.", "$0 measure|measures the prepared material and work|works it with $t2. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_drag_harness", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a drag harness (@renaissance_medical_drag_harness)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareDrugSieve() => new()
	{
		Metadata = new("Medical and repair/prepare drug sieve", "crafts", ["renaissance"], ["item:renaissance_medical_drug_sieve"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "form a drug sieve",
		Category = "Household Metalwork",
		Blurb = "Form a drug sieve using brass.",
		Action = "forming a drug sieve",
		ActiveCraftItemSdesc = "an unfinished drug sieve",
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
			new CatalogueCommodityRecipeInput(Grams: 454.0, Material: "brass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("454 grams of brass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_drug_sieve", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a drug sieve (@renaissance_medical_drug_sieve)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareEnemaSyringe() => new()
	{
		Metadata = new("Medical and repair/prepare enema syringe", "crafts", ["renaissance"], ["item:renaissance_medical_enema_syringe"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge an enema syringe",
		Category = "Toolsmithing",
		Blurb = "Forge an enema syringe using wrought iron.",
		Action = "forging an enema syringe",
		ActiveCraftItemSdesc = "an unfinished enema syringe",
		Gate = CatalogueRecipeGates.ToolsmithingBlacksmithing20,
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_enema_syringe", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an enema syringe (@renaissance_medical_enema_syringe)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareFarrierMedicineRoll() => new()
	{
		Metadata = new("Medical and repair/prepare farrier medicine roll", "crafts", ["renaissance"], ["item:renaissance_medical_farrier_medicine_roll"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare farrier medicine roll",
		Category = "Medical and repair",
		Blurb = "prepare a farrier medicine roll",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress farrier medicine roll craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 clear|clears the work area before the final steps.", "$0 measure|measures the prepared material and work|works it with $t2. $0 clear|clears the work area before the final steps.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1800.0, Material: "leather", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1800 grams of leather", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_farrier_medicine_roll", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a farrier medicine roll (@renaissance_medical_farrier_medicine_roll)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareFeverCompress() => new()
	{
		Metadata = new("Medical and repair/prepare fever compress", "crafts", ["renaissance"], ["item:renaissance_medical_fever_compress"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "cut a fever compress",
		Category = "Infirmary Stores",
		Blurb = "Cut a fever compress using linen.",
		Action = "cutting a fever compress",
		ActiveCraftItemSdesc = "an unfinished fever compress",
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
			new CatalogueCommodityRecipeInput(Grams: 454.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("454 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_fever_compress", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fever compress (@renaissance_medical_fever_compress)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareFieldStretcher() => new()
	{
		Metadata = new("Medical and repair/prepare field stretcher", "crafts", ["renaissance"], ["item:renaissance_medical_field_stretcher"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "frame a field stretcher",
		Category = "Household Joinery",
		Blurb = "Frame a field stretcher using oak and hemp.",
		Action = "framing a field stretcher",
		ActiveCraftItemSdesc = "an unfinished field stretcher",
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
			new(55, "$0 bore|bores the rails at even intervals and lace|laces cord across the frame.", "$0 bore|bores the rails at even intervals and lace|laces cord across the frame.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1827.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1827 grams of oak", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 117.0, Material: "hemp", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("117 grams of hemp", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_field_stretcher", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a field stretcher (@renaissance_medical_field_stretcher)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareFoldingLancet() => new()
	{
		Metadata = new("Medical and repair/prepare folding lancet", "crafts", ["renaissance"], ["item:renaissance_medical_folding_lancet"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "forge a folding lancet",
		Category = "Toolsmithing",
		Blurb = "Forge a folding lancet using wrought iron.",
		Action = "forging a folding lancet",
		ActiveCraftItemSdesc = "an unfinished folding lancet",
		Gate = CatalogueRecipeGates.ToolsmithingBlacksmithing20,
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_folding_lancet", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a folding lancet (@renaissance_medical_folding_lancet)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareFractureFrame() => new()
	{
		Metadata = new("Medical and repair/prepare fracture frame", "crafts", ["renaissance"], ["item:renaissance_medical_fracture_frame"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble a fracture frame",
		Category = "Household Joinery",
		Blurb = "Assemble a fracture frame using oak and beech.",
		Action = "assembling a fracture frame",
		ActiveCraftItemSdesc = "an unfinished fracture frame",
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_fracture_frame", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fracture frame (@renaissance_medical_fracture_frame)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareFumigationBrazier() => new()
	{
		Metadata = new("Medical and repair/prepare fumigation brazier", "crafts", ["renaissance"], ["item:renaissance_medical_fumigation_brazier"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "form a fumigation brazier",
		Category = "Household Metalwork",
		Blurb = "Form a fumigation brazier using bronze.",
		Action = "forming a fumigation brazier",
		ActiveCraftItemSdesc = "an unfinished fumigation brazier",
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
			new CatalogueCommodityRecipeInput(Grams: 2808.0, Material: "bronze", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("2808 grams of bronze", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hammer", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hammer tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Anvil", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Anvil tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_fumigation_brazier", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a fumigation brazier (@renaissance_medical_fumigation_brazier)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareGingerStock() => new()
	{
		Metadata = new("Medical and repair/prepare ginger stock", "crafts", ["renaissance"], ["item:renaissance_medical_ginger_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "pack a twist of dried ginger",
		Category = "Infirmary Stores",
		Blurb = "Pack a twist of dried ginger using ginger and paper.",
		Action = "packing a twist of dried ginger",
		ActiveCraftItemSdesc = "an unfinished twist of dried ginger",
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
			new(55, "$0 sort|sorts $i1 and fold|folds $i2 around each small portion.", "$0 sort|sorts $i1 and fold|folds $i2 around each small portion.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "ginger", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of ginger", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 5.0, Material: "paper", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("5 grams of paper", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Construction Ruler", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Construction Ruler tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_ginger_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a twist of dried ginger (@renaissance_medical_ginger_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareGlassEye() => new()
	{
		Metadata = new("Medical and repair/prepare glass eye", "crafts", ["renaissance"], ["item:renaissance_medical_glass_eye"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare glass eye",
		Category = "Medical and repair",
		Blurb = "prepare a glass eye",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress glass eye craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 clear|clears the work area before the final steps.", "$0 measure|measures the prepared material and work|works it with $t2. $0 clear|clears the work area before the final steps.", ExertionLevel.Stasis, 0),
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_glass_eye", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a glass eye (@renaissance_medical_glass_eye)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareGlassRetort() => new()
	{
		Metadata = new("Medical and repair/prepare glass retort", "crafts", ["renaissance"], ["item:renaissance_medical_glass_retort"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "blow a glass retort",
		Category = "Household Glass",
		Blurb = "Blow a glass retort using glass.",
		Action = "blowing a glass retort",
		ActiveCraftItemSdesc = "an unfinished glass retort",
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
			new CatalogueCommodityRecipeInput(Grams: 173.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("173 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Blowpipe", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Blowpipe tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Glory Hole", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Glory Hole tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Annealing Lehr", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Annealing Lehr tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_glass_retort", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a glass retort (@renaissance_medical_glass_retort)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareGuaiacumWoodStock() => new()
	{
		Metadata = new("Medical and repair/prepare guaiacum wood stock", "crafts", ["renaissance"], ["item:renaissance_medical_guaiacum_wood_stock"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare guaiacum wood stock",
		Category = "Medical and repair",
		Blurb = "prepare a guaiacum wood stock",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress guaiacum wood stock craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 pause|pauses to check the proportions before carrying on.", "$0 measure|measures the prepared material and work|works it with $t2. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 90.0, Material: "guaiacum wood", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("90 grams of guaiacum wood", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_guaiacum_wood_stock", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a guaiacum wood stock (@renaissance_medical_guaiacum_wood_stock)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareHerbDryingRack() => new()
	{
		Metadata = new("Medical and repair/prepare herb drying rack", "crafts", ["renaissance"], ["item:renaissance_medical_herb_drying_rack"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble a herb drying rack",
		Category = "Household Joinery",
		Blurb = "Assemble a herb drying rack using oak and beech.",
		Action = "assembling a herb drying rack",
		ActiveCraftItemSdesc = "an unfinished herb drying rack",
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_herb_drying_rack", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a herb drying rack (@renaissance_medical_herb_drying_rack)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareHoofPoultice() => new()
	{
		Metadata = new("Medical and repair/prepare hoof poultice", "crafts", ["renaissance"], ["item:renaissance_medical_hoof_poultice"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare hoof poultice",
		Category = "Medical and repair",
		Blurb = "prepare a hoof poultice",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress hoof poultice craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_hoof_poultice", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a hoof poultice (@renaissance_medical_hoof_poultice)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareHookHand() => new()
	{
		Metadata = new("Medical and repair/prepare hook hand", "crafts", ["renaissance"], ["item:renaissance_medical_hook_hand"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare hook hand",
		Category = "Medical and repair",
		Blurb = "prepare a hook hand",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress hook hand craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 pause|pauses to check the proportions before carrying on.", "$0 measure|measures the prepared material and work|works it with $t2. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_hook_hand", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a hook hand (@renaissance_medical_hook_hand)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareHorseFleam() => new()
	{
		Metadata = new("Medical and repair/prepare horse fleam", "crafts", ["renaissance"], ["item:renaissance_medical_horse_fleam"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare horse fleam",
		Category = "Medical and repair",
		Blurb = "prepare a horse fleam",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress horse fleam craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", "$0 measure|measures the prepared material and work|works it with $t2. $0 measure|measures the developing form against the intended finish.", ExertionLevel.Stasis, 0),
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_horse_fleam", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a horse fleam (@renaissance_medical_horse_fleam)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareHorseSling() => new()
	{
		Metadata = new("Medical and repair/prepare horse sling", "crafts", ["renaissance"], ["item:renaissance_medical_horse_sling"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare horse sling",
		Category = "Medical and repair",
		Blurb = "prepare a horse sling",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress horse sling craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 pause|pauses to check the proportions before carrying on.", "$0 measure|measures the prepared material and work|works it with $t2. $0 pause|pauses to check the proportions before carrying on.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 420.0, Material: "linen", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("420 grams of linen", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_horse_sling", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a horse sling (@renaissance_medical_horse_sling)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareHospitalScreen() => new()
	{
		Metadata = new("Medical and repair/prepare hospital screen", "crafts", ["renaissance"], ["item:renaissance_medical_hospital_screen"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "assemble a hospital screen",
		Category = "Household Joinery",
		Blurb = "Assemble a hospital screen using oak and beech.",
		Action = "assembling a hospital screen",
		ActiveCraftItemSdesc = "an unfinished hospital screen",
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
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_hospital_screen", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a hospital screen (@renaissance_medical_hospital_screen)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareInvalidChair() => new()
	{
		Metadata = new("Medical and repair/prepare invalid chair", "crafts", ["renaissance"], ["item:renaissance_medical_invalid_chair"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "build an invalid chair",
		Category = "Household Joinery",
		Blurb = "Build an invalid chair using oak and beech.",
		Action = "building an invalid chair",
		ActiveCraftItemSdesc = "an unfinished invalid chair",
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
			new(55, "$0 mark|marks the seat, cut|cuts the joints and drive|drives pegs into the supporting frame.", "$0 mark|marks the seat, cut|cuts the joints and drive|drives pegs into the supporting frame.", ExertionLevel.Stasis, 0),
			new(15, "$0 finish|finishes the last details of $p1.", "$0 set|sets the spoiled work aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 1847.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("1847 grams of oak", []), QualityWeight = 1 },
			new CatalogueCommodityRecipeInput(Grams: 97.0, Material: "beech", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("97 grams of beech", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Hand Saw", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Hand Saw tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Wood Chisel", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Wood Chisel tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_invalid_chair", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an invalid chair (@renaissance_medical_invalid_chair)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareIsolationPlacard() => new()
	{
		Metadata = new("Medical and repair/prepare isolation placard", "crafts", ["renaissance"], ["item:renaissance_medical_isolation_placard"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = false,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "prepare isolation placard",
		Category = "Medical and repair",
		Blurb = "prepare an isolation placard",
		Action = "preparing a medical or repair item",
		ActiveCraftItemSdesc = "an in-progress isolation placard craft",
		Gate = CatalogueRecipeGates.RenaissanceFinishedItemCraftingApothecary15,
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
			new(25, "$0 inspect|inspects $i1 and trim|trims it with $t1.", "$0 inspect|inspects $i1 and trim|trims it with $t1.", ExertionLevel.Stasis, 0),
			new(35, "$0 measure|measures the prepared material and work|works it with $t2. $0 turn|turns the work over to judge its balance.", "$0 measure|measures the prepared material and work|works it with $t2. $0 turn|turns the work over to judge its balance.", ExertionLevel.Stasis, 0),
			new(25, "$0 pack|packs the finished preparation and set|sets aside $p1.", "$0 discard|discards the spoiled preparation and set|sets the material aside.", ExertionLevel.Stasis, 0),
		],
		Inputs = [
			new CatalogueCommodityRecipeInput(Grams: 600.0, Material: "oak", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("600 grams of oak", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Shears", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Shears tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Awl Punch", State: DesiredItemState.Held) { Compatibility = new("Held - an item with the Awl Punch tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_isolation_placard", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x an isolation placard (@renaissance_medical_isolation_placard)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareLabelledGallipot() => new()
	{
		Metadata = new("Medical and repair/prepare labelled gallipot", "crafts", ["renaissance"], ["item:renaissance_medical_labelled_gallipot"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "blow a labelled gallipot",
		Category = "Household Glass",
		Blurb = "Blow a labelled gallipot using glass.",
		Action = "blowing a labelled gallipot",
		ActiveCraftItemSdesc = "an unfinished labelled gallipot",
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
			new CatalogueCommodityRecipeInput(Grams: 173.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("173 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Blowpipe", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Blowpipe tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Glory Hole", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Glory Hole tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Annealing Lehr", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Annealing Lehr tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_labelled_gallipot", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a labelled gallipot (@renaissance_medical_labelled_gallipot)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};

	public static CatalogueRecipeDefinition MedicalAndRepairPrepareLeechJar() => new()
	{
		Metadata = new("Medical and repair/prepare leech jar", "crafts", ["renaissance"], ["item:renaissance_medical_leech_jar"], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.Crafting.Renaissance.cs:80", []),
		RequiredAnyEra = ["renaissance"],
		IndustrialCaptureOnly = false,
		UseExplicitStableReference = true,
		PreserveAuthoredText = false,
		QualityPolicyVersion = 1,
		Name = "blow a leech jar",
		Category = "Household Glass",
		Blurb = "Blow a leech jar using glass.",
		Action = "blowing a leech jar",
		ActiveCraftItemSdesc = "an unfinished leech jar",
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
			new CatalogueCommodityRecipeInput(Grams: 173.0, Material: "glass", PileTag: null, CharacteristicMode: CatalogueCharacteristicMode.Any, Characteristics: []) { Compatibility = new("173 grams of glass", []), QualityWeight = 1 },
		],
		Tools = [
			new CatalogueTagRecipeTool(Tag: "Blowpipe", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Blowpipe tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Glory Hole", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Glory Hole tag", []), QualityWeight = 1, UseToolDuration = true },
			new CatalogueTagRecipeTool(Tag: "Annealing Lehr", State: DesiredItemState.InRoom) { Compatibility = new("InRoom - an item with the Annealing Lehr tag", []), QualityWeight = 1, UseToolDuration = true },
		],
		Products = [
			new CatalogueItemRecipeProduct(ItemStableReference: "renaissance_medical_leech_jar", Quantity: 1, SkinStableReference: null) { Compatibility = new("1x a leech jar (@renaissance_medical_leech_jar)", []), IsFailProduct = false, MaterialDefiningInputIndex = null },
		],
		FailProducts = [
		],
	};
}
