#nullable enable

using MudSharp.GameItems;

namespace DatabaseSeeder.Seeders;

public static partial class Historical03Stock
{
	public static CatalogueItemDefinition MedievalSteppeRitualFurCap() => new()
	{
		Metadata = new("medieval_steppe_ritual_fur_cap", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9209", []),
		Noun = "cap",
		ShortDescription = "a fur-trimmed ritual cap",
		LongDescription = null,
		FullDescription = "This fur-trimmed ritual cap is a warm headpiece with a soft crown and a thick band around the brow. The fur gives the cap a rough, animal-textured edge, contrasting with the simpler cloth or felt of the crown. It is visually suited to cold open country and to a specialist set apart by distinctive winter headwear.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 220.0,
		Cost = 24.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "fur",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Headwear"
			],
		Components = [
				"Holdable",
				"Wear_Hat",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalSteppeRitualSash() => new()
	{
		Metadata = new("medieval_steppe_ritual_sash", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9239", []),
		Noun = "sash",
		ShortDescription = "a braided wool ritual sash",
		LongDescription = null,
		FullDescription = "This braided wool ritual sash is a sturdy belt-like length of woven cloth with a visibly twisted structure. Its surface is rough and practical, with ends that hang plainly once tied. It adds a marked band across a robe or coat without claiming pockets, tools, or other unsupported functions.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 190.0,
		Cost = 12.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Belts"
			],
		Components = [
				"Holdable",
				"Wear_Sash",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalAnnularBronzeBrooch() => new()
	{
		Metadata = new("medieval_annular_bronze_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9269", []),
		Noun = "brooch",
		ShortDescription = "a bronze annular brooch",
		LongDescription = null,
		FullDescription = "A slim bronze pin spans the open centre of a round brooch. Where it loops over the rim it has rubbed a bright track through the brown surface of the metal.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 45.0,
		Cost = 18.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = [
				"Functions / Worn Items / Fashion Accessories",
				"Functions / Worn Items / Jewellery",
				"Market / Household Goods / Simple Wares"
			],
		Components = [
				"Holdable",
				"Wear_Shoulder",
				"Destroyable_HeavyMetal"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalPenannularBronzeBrooch() => new()
	{
		Metadata = new("medieval_penannular_bronze_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9298", []),
		Noun = "brooch",
		ShortDescription = "a bronze penannular brooch",
		LongDescription = null,
		FullDescription = "This bronze penannular brooch forms an open ring with two slightly thickened terminals and a long movable pin. Fine filing marks show around the ends, while the broader front catches light when worn over wool. Its shape gives a clear cloak-fastening appearance without relying on any hidden mechanism.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 55.0,
		Cost = 32.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = [
				"Functions / Worn Items / Fashion Accessories",
				"Functions / Worn Items / Jewellery",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Wear_Shoulder",
				"Destroyable_HeavyMetal"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalPairOvalBrooches() => new()
	{
		Metadata = new("medieval_pair_oval_brooches", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9327", []),
		Noun = "brooches",
		ShortDescription = "a pair of bronze oval brooches",
		LongDescription = null,
		FullDescription = "These bronze oval brooches are made as a matched pair, each with a domed face and a narrow back pin. The surfaces carry shallow raised lines that break up the polished metal without making them overly ornate. They are visually suited to being worn symmetrically over a strap dress or front-hanging garment layer.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 110.0,
		Cost = 70.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = [
				"Functions / Worn Items / Fashion Accessories",
				"Functions / Worn Items / Jewellery",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Wear_Shoulders",
				"Destroyable_HeavyMetal"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalPlainBronzeCloakPin() => new()
	{
		Metadata = new("medieval_plain_bronze_cloak_pin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9356", []),
		Noun = "pin",
		ShortDescription = "a plain bronze cloak pin",
		LongDescription = null,
		FullDescription = "This plain bronze cloak pin is a straight, practical fastening piece with a narrow shaft and slightly broader head. Its metal has a muted brown-gold sheen, with no decoration beyond the worked tip and smoothed edges. It reads as a humble outerwear fitting rather than a jewel or badge.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 35.0,
		Cost = 12.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = [
				"Functions / Worn Items / Fashion Accessories",
				"Functions / Worn Items / Jewellery",
				"Market / Household Goods / Simple Wares"
			],
		Components = [
				"Holdable",
				"Wear_Shoulder",
				"Destroyable_HeavyMetal"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalIronCloakPin() => new()
	{
		Metadata = new("medieval_iron_cloak_pin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9385", []),
		Noun = "pin",
		ShortDescription = "an iron cloak pin",
		LongDescription = null,
		FullDescription = "The head of the iron pin has been hammered into a broad, shallow dome. Fine facets catch the light in a ring round its edge, with a little dark scale left in the hollows.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 45.0,
		Cost = 8.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Worn Items / Fashion Accessories",
				"Functions / Worn Items / Jewellery",
				"Market / Household Goods / Simple Wares"
			],
		Components = [
				"Holdable",
				"Wear_Shoulder",
				"Destroyable_HeavyMetal"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalBronzeMountedLeatherBelt() => new()
	{
		Metadata = new("medieval_bronze_mounted_leather_belt", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9414", []),
		Noun = "belt",
		ShortDescription = "a leather belt with bronze mounts",
		LongDescription = null,
		FullDescription = "This leather belt is fitted with small bronze mounts set at intervals along the strap. The leather is broad enough to show its grain, while the metal pieces give it a stronger and more prosperous look. It is decorative waistwear and does not imply pockets, hooks, or storage beyond its visible belt form.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 300.0,
		Cost = 46.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "leather",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Belts"
			],
		Components = [
				"Holdable",
				"Wear_Waist",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalSilverMountedLeatherBelt() => new()
	{
		Metadata = new("medieval_silver_mounted_leather_belt", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9444", []),
		Noun = "belt",
		ShortDescription = "a fine silver-mounted belt",
		LongDescription = null,
		FullDescription = "This fine leather belt is set with small silver mounts and a neatly finished buckle. The strap is smooth and carefully edged, with the pale metal standing out against the darker leather. It presents wealth and care in dress without suggesting any hidden attachments or carried goods.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 280.0,
		Cost = 150.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "leather",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Belts"
			],
		Components = [
				"Holdable",
				"Wear_Waist",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWoolLegTies() => new()
	{
		Metadata = new("medieval_wool_leg_ties", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9476", []),
		Noun = "leg ties",
		ShortDescription = "a pair of $colour wool leg ties",
		LongDescription = null,
		FullDescription = "These two narrow lengths of $colour wool are woven in a flat braid. Each widens a little at the middle, where the fibres lie pressed close together. A few loose threads curl from either end.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 50.0,
		Cost = 5.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Legwear"
			],
		Components = [
				"Holdable",
				"Wear_Leggings",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLinenHeadband() => new()
	{
		Metadata = new("medieval_linen_headband", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9507", []),
		Noun = "headband",
		ShortDescription = "&a_an[$colour linen headband]",
		LongDescription = null,
		FullDescription = "This $colour linen headband is a narrow strip of folded cloth with lightly hemmed edges. It is simple enough for work wear, keeping its shape through neat creases rather than stiffness. The $colour dye is plain and even across the band.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 35.0,
		Cost = 4.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "linen",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Headwear"
			],
		Components = [
				"Holdable",
				"Wear_Headband",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalSilkHairRibbon() => new()
	{
		Metadata = new("medieval_silk_hair_ribbon", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9538", []),
		Noun = "ribbon",
		ShortDescription = "a fine $colour silk hair ribbon",
		LongDescription = null,
		FullDescription = "A narrow length of $colour silk catches the light in a bright line along each woven edge. Near the middle, a cluster of small creases marks the folds of a bow.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 20.0,
		Cost = 30.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "silk",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Headwear"
			],
		Components = [
				"Holdable",
				"Wear_Headband",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing",
				"Variable_FineColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalSilkRobeSash() => new()
	{
		Metadata = new("medieval_silk_robe_sash", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9569", []),
		Noun = "sash",
		ShortDescription = "a fine $colour silk robe sash",
		LongDescription = null,
		FullDescription = "This fine $colour silk robe sash is long, smooth, and lightly weighted so it can lie in clean folds at the waist. The edges are carefully turned, and the fabric has enough sheen to mark it as a dressier layer. Its $colour surface is meant for visible contrast over robes, caftans, or formal gowns.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 130.0,
		Cost = 78.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "silk",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Belts"
			],
		Components = [
				"Holdable",
				"Wear_Sash",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing",
				"Variable_FineColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWovenKosodeSash() => new()
	{
		Metadata = new("medieval_woven_kosode_sash", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9600", []),
		Noun = "sash",
		ShortDescription = "&a_an[$colour woven kosode sash]",
		LongDescription = null,
		FullDescription = "This $colour woven kosode sash is a narrow, straight length of fabric with a firm hand and flat selvages. It is simpler and less formal than later elaborate waist sashes, with its effect coming from tidy wrapping rather than ornament. The $colour dye gives a clear band of contrast against a robe.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 120.0,
		Cost = 34.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "silk",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Belts"
			],
		Components = [
				"Holdable",
				"Wear_Sash",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHempWaistCord() => new()
	{
		Metadata = new("medieval_hemp_waist_cord", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9631", []),
		Noun = "cord",
		ShortDescription = "a plaited hemp waist cord",
		LongDescription = null,
		FullDescription = "Three thick strands of hemp make up this flat plait. A hard knot closes each end, below which the short, stiff fibres spread into a brush.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 70.0,
		Cost = 3.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "hemp",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Belts"
			],
		Components = [
				"Holdable",
				"Wear_Waist",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalCottonWaistCord() => new()
	{
		Metadata = new("medieval_cotton_waist_cord", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9661", []),
		Noun = "cord",
		ShortDescription = "a white cotton waist cord",
		LongDescription = null,
		FullDescription = "This white cotton waist cord is a soft, narrow length of twisted cotton with plain finished ends. It is lighter and cleaner-looking than hemp cord, suited to warm-climate linen or cotton layers. The cord reads as a modest binding rather than a display belt.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 55.0,
		Cost = 4.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "cotton",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Belts"
			],
		Components = [
				"Holdable",
				"Wear_Waist",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalGlassBeadNecklace() => new()
	{
		Metadata = new("medieval_glass_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9691", []),
		Noun = "necklace",
		ShortDescription = "a glass bead necklace",
		LongDescription = null,
		FullDescription = "This necklace is strung with small glass beads of mixed muted tones, each bead catching light along its rounded edge. The strand is simple and close enough to sit at the base of the throat. It gives colour and trade-good texture without becoming a formal jewel.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 85.0,
		Cost = 20.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "glass",
		Tags = [
				"Functions / Worn Items / Fashion Accessories",
				"Functions / Worn Items / Jewellery",
				"Functions / Worn Items / Jewellery / Necklaces",
				"Market / Household Goods / Simple Wares"
			],
		Components = [
				"Holdable",
				"Wear_Necklace",
				"Destroyable_Glassware"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalAmberBeadNecklace() => new()
	{
		Metadata = new("medieval_amber_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9721", []),
		Noun = "necklace",
		ShortDescription = "an amber bead necklace",
		LongDescription = null,
		FullDescription = "This amber bead necklace is made from warm translucent beads, each polished into a rounded or slightly irregular shape. The colour varies from honey to darker resinous brown, giving the strand a natural depth. It is a conspicuous but still wearable sign of northern trade and household wealth.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 70.0,
		Cost = 82.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "amber",
		Tags = [
				"Functions / Worn Items / Fashion Accessories",
				"Functions / Worn Items / Jewellery",
				"Functions / Worn Items / Jewellery / Necklaces",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Wear_Necklace",
				"Destroyable_Misc"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalShellBeadNecklace() => new()
	{
		Metadata = new("medieval_shell_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9751", []),
		Noun = "necklace",
		ShortDescription = "a shell bead necklace",
		LongDescription = null,
		FullDescription = "This shell bead necklace is strung from pale, smoothed shell pieces with a faint natural lustre. The beads are irregular enough to show their organic origin, but they have been worked into a comfortable line. It suits coastal and trade-linked dress without suggesting any ritual or magical purpose.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 65.0,
		Cost = 18.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "shell",
		Tags = [
				"Functions / Worn Items / Fashion Accessories",
				"Functions / Worn Items / Jewellery",
				"Functions / Worn Items / Jewellery / Necklaces",
				"Market / Household Goods / Simple Wares"
			],
		Components = [
				"Holdable",
				"Wear_Necklace",
				"Destroyable_Misc"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalBronzeArmlet() => new()
	{
		Metadata = new("medieval_bronze_armlet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9781", []),
		Noun = "armlet",
		ShortDescription = "a bronze armlet",
		LongDescription = null,
		FullDescription = "This bronze armlet is a curved band of metal with slightly rounded edges and a plain polished face. It is sturdy enough to hold its shape, with no sharp projections or hanging elements. The warm bronze colour makes it visible against sleeves or bare skin.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 95.0,
		Cost = 24.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = [
				"Functions / Worn Items / Fashion Accessories",
				"Functions / Worn Items / Jewellery",
				"Functions / Worn Items / Jewellery / Bracelets",
				"Market / Household Goods / Simple Wares"
			],
		Components = [
				"Holdable",
				"Wear_Armlet",
				"Destroyable_HeavyMetal"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalBronzeBracelets() => new()
	{
		Metadata = new("medieval_bronze_bracelets", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9811", []),
		Noun = "bracelets",
		ShortDescription = "a pair of bronze bracelets",
		LongDescription = null,
		FullDescription = "These bronze bracelets are a matched pair of simple rounded bands with smoothed inner faces. The metal is polished but not precious, giving them a warm muted shine. They are decorative wristwear suited to everyday prosperity rather than formal court display.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 90.0,
		Cost = 22.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = [
				"Functions / Worn Items / Fashion Accessories",
				"Functions / Worn Items / Jewellery",
				"Functions / Worn Items / Jewellery / Bracelets",
				"Market / Household Goods / Simple Wares"
			],
		Components = [
				"Holdable",
				"Wear_Bracelets",
				"Destroyable_HeavyMetal"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalBronzeBangles() => new()
	{
		Metadata = new("medieval_bronze_bangles", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9841", []),
		Noun = "bangles",
		ShortDescription = "a pair of bronze bangles",
		LongDescription = null,
		FullDescription = "These bronze bangles are circular, smooth, and slightly heavier than narrow bracelets. Their plain rounded surfaces make the metal itself the main ornament. They are suited to layered jewellery looks without relying on gems or written markings.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 110.0,
		Cost = 24.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = [
				"Functions / Worn Items / Fashion Accessories",
				"Functions / Worn Items / Jewellery",
				"Functions / Worn Items / Jewellery / Bracelets",
				"Market / Household Goods / Simple Wares"
			],
		Components = [
				"Holdable",
				"Wear_Bracelets",
				"Destroyable_HeavyMetal"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalBronzeAnklets() => new()
	{
		Metadata = new("medieval_bronze_anklets", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9871", []),
		Noun = "anklets",
		ShortDescription = "a pair of bronze anklets",
		LongDescription = null,
		FullDescription = "These bronze anklets are made as a pair of smooth metal rings sized for the lower leg. The bronze is plainly finished, with enough weight to look substantial without being ostentatious. They are decorative worn ornaments and do not include bells, charms, or other carried fittings.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 115.0,
		Cost = 26.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = [
				"Functions / Worn Items / Fashion Accessories",
				"Functions / Worn Items / Jewellery",
				"Functions / Worn Items / Jewellery / Anklets",
				"Market / Household Goods / Simple Wares"
			],
		Components = [
				"Holdable",
				"Wear_Anklets",
				"Destroyable_HeavyMetal"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalSilverEarrings() => new()
	{
		Metadata = new("medieval_silver_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9901", []),
		Noun = "earrings",
		ShortDescription = "a pair of silver earrings",
		LongDescription = null,
		FullDescription = "These silver earrings are a matched pair of small curved ornaments with bright polished surfaces. Their form is restrained, relying on the clean metal and neat symmetry rather than large stones. They add a clear note of wealth while remaining general enough for many local styles.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 18.0,
		Cost = 90.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "silver",
		Tags = [
				"Functions / Worn Items / Fashion Accessories",
				"Functions / Worn Items / Jewellery",
				"Functions / Worn Items / Jewellery / Earrings",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Wear_Earrings",
				"Destroyable_HeavyMetal"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalSimpleBronzeRing() => new()
	{
		Metadata = new("medieval_simple_bronze_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9931", []),
		Noun = "ring",
		ShortDescription = "a simple bronze finger ring",
		LongDescription = null,
		FullDescription = "A smooth bronze band narrows a little at the back. The inner curve has taken a bright yellow polish, while small patches of dull green sit in the tool marks outside.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 10.0,
		Cost = 10.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = [
				"Functions / Worn Items / Fashion Accessories",
				"Functions / Worn Items / Jewellery",
				"Functions / Worn Items / Jewellery / Rings",
				"Market / Household Goods / Simple Wares"
			],
		Components = [
				"Holdable",
				"Wear_Ring",
				"Destroyable_HeavyMetal"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFineSilverRing() => new()
	{
		Metadata = new("medieval_fine_silver_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9961", []),
		Noun = "ring",
		ShortDescription = "a fine silver finger ring",
		LongDescription = null,
		FullDescription = "A ridge runs round the outer face of this narrow silver band. On either side of it the metal slopes down to a finely rounded edge. The inside is polished almost to a mirror.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 12.0,
		Cost = 80.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "silver",
		Tags = [
				"Functions / Worn Items / Fashion Accessories",
				"Functions / Worn Items / Jewellery",
				"Functions / Worn Items / Jewellery / Rings",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Wear_Ring",
				"Destroyable_HeavyMetal"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalBoneHairpin() => new()
	{
		Metadata = new("medieval_bone_hairpin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:9991", []),
		Noun = "hairpin",
		ShortDescription = "a bone hairpin",
		LongDescription = null,
		FullDescription = "This bone hairpin is slender, pale, and smoothly polished, with a simple rounded head. The shaft is narrow enough to disappear partly into hair, while the worked top remains visible. It is a practical ornament and fastening piece without carving or precious decoration.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 12.0,
		Cost = 5.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bone",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Headwear"
			],
		Components = [
				"Holdable",
				"Wear_Headband",
				"Destroyable_Misc",
				"Insulation_Minor",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalBronzeHairpin() => new()
	{
		Metadata = new("medieval_bronze_hairpin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10021", []),
		Noun = "hairpin",
		ShortDescription = "a bronze hairpin",
		LongDescription = null,
		FullDescription = "This bronze hairpin has a slim shaft and a small shaped head with a muted metallic sheen. The surface is smooth, with only minor filing marks near the tip. It gives a modest decorative accent to dressed hair without becoming elaborate jewellery.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 18.0,
		Cost = 16.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Headwear"
			],
		Components = [
				"Holdable",
				"Wear_Headband",
				"Destroyable_HeavyMetal",
				"Insulation_Minor",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalSilverHairpins() => new()
	{
		Metadata = new("medieval_silver_hairpins", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10051", []),
		Noun = "hairpins",
		ShortDescription = "a pair of silver hairpins",
		LongDescription = null,
		FullDescription = "These silver hairpins are a matched pair of slender pins with bright polished heads. Their long shafts are plain and neat, leaving the silver tips as the visible ornament. They are refined hair adornments suited to formal dress, not hidden tools or weapons.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 28.0,
		Cost = 110.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "silver",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Headwear"
			],
		Components = [
				"Holdable",
				"Wear_Headband",
				"Destroyable_HeavyMetal",
				"Insulation_Minor",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalTabletWovenBelt() => new()
	{
		Metadata = new("medieval_tablet_woven_belt", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10081", []),
		Noun = "belt",
		ShortDescription = "&a_an[$colour tablet-woven belt]",
		LongDescription = null,
		FullDescription = "This $colour tablet-woven belt is a firm narrow band with a tight patterned structure and neat edges. The wool is compact rather than bulky, giving the belt enough body to lie flat around the waist. The $colour dye and visible weave make it a small but noticeable textile display.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 95.0,
		Cost = 22.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Belts"
			],
		Components = [
				"Holdable",
				"Wear_Waist",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing",
				"Variable_FineColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalDecoratedLeatherGirdle() => new()
	{
		Metadata = new("medieval_decorated_leather_girdle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10112", []),
		Noun = "girdle",
		ShortDescription = "a decorated leather girdle",
		LongDescription = null,
		FullDescription = "This decorated leather girdle is a narrow waist strap with careful edging and small tooled details along its length. The leather is supple and smooth, intended to hang cleanly over a gown or kirtle. It is ornamental waistwear and does not promise storage, attachments, or mechanical support.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 170.0,
		Cost = 48.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "leather",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Belts"
			],
		Components = [
				"Holdable",
				"Wear_Waist",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalTravelWoolCloak() => new()
	{
		Metadata = new("medieval_travel_wool_cloak", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10142", []),
		Noun = "cloak",
		ShortDescription = "a weather-stained $colour wool travel cloak",
		LongDescription = null,
		FullDescription = "A tide mark runs all round the bottom of this $colour wool cloak. The cloth is faded across the shoulders, but the deep folds at the neck still show the darker shade of the original dye.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 1150.0,
		Cost = 24.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Cloak_(Closed)",
				"Destroyable_Clothing",
				"Insulation_Strong",
				"Armour_HeavyClothing",
				"Variable_DrabColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalBroadBrimFeltHat() => new()
	{
		Metadata = new("medieval_broad_brim_felt_hat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10173", []),
		Noun = "hat",
		ShortDescription = "a broad-brim $colour felt travel hat",
		LongDescription = null,
		FullDescription = "The crown of this $colour felt hat is low and rounded. A wide brim slopes away from it on all sides, dipping a little at the front and curling up at the back.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 190.0,
		Cost = 12.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "felt",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Headwear"
			],
		Components = [
				"Holdable",
				"Wear_Hat",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalTravelWoolGaiters() => new()
	{
		Metadata = new("medieval_travel_wool_gaiters", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10204", []),
		Noun = "gaiters",
		ShortDescription = "a pair of $colour wool travel gaiters",
		LongDescription = null,
		FullDescription = "A strip of thick $colour wool curves down over the instep of each gaiter. The outer edges overlap from ankle to knee, held together by short laces threaded through paired eyelets.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 210.0,
		Cost = 8.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Legwear"
			],
		Components = [
				"Holdable",
				"Wear_Leggings",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalOiledLinenRainCape() => new()
	{
		Metadata = new("medieval_oiled_linen_rain_cape", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10235", []),
		Noun = "cape",
		ShortDescription = "an oiled linen rain cape",
		LongDescription = null,
		FullDescription = "A dark, oily sheen follows the creases in this linen cape. The stiff cloth stands out in broad folds below the shoulders. At the neck a short flap covers the place where the two fronts meet.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 520.0,
		Cost = 24.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "linen",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Cape",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_HeavyClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalShepherdsHoodedCloak() => new()
	{
		Metadata = new("medieval_shepherds_hooded_cloak", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10265", []),
		Noun = "cloak",
		ShortDescription = "a rough $colour shepherd's cloak",
		LongDescription = null,
		FullDescription = "A deep hood folds back over the shoulders of this heavy $colour cloak. The outer face of the wool has a long shaggy nap. Inside, the shorter fibres have been rubbed smooth along the line of the back.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 1320.0,
		Cost = 22.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Cloak_(Closed)",
				"Destroyable_Clothing",
				"Insulation_Strong",
				"Armour_HeavyClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalRoughFeltHerderHat() => new()
	{
		Metadata = new("medieval_rough_felt_herder_hat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10296", []),
		Noun = "hat",
		ShortDescription = "a rough felt herder's hat",
		LongDescription = null,
		FullDescription = "This thick felt hat has a high, rather lopsided crown. One side of its broad brim turns sharply upwards, holding a deep crease. Tufts of coarse hair still stand out from the felt.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 160.0,
		Cost = 8.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "felt",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Headwear"
			],
		Components = [
				"Holdable",
				"Wear_Hat",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFisherHeadcloth() => new()
	{
		Metadata = new("medieval_fisher_headcloth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10326", []),
		Noun = "headcloth",
		ShortDescription = "&a_an[$colour fisher's headcloth]",
		LongDescription = null,
		FullDescription = "Two corners of a square of $colour linen have been drawn out into tight twists. A diagonal crease runs between the other two, with the cloth worn almost white along its fold.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 75.0,
		Cost = 5.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "linen",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Headwear"
			],
		Components = [
				"Holdable",
				"Wear_Kerchief",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalShortBoatmansTunic() => new()
	{
		Metadata = new("medieval_short_boatmans_tunic", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10357", []),
		Noun = "tunic",
		ShortDescription = "a short $colour boatman's tunic",
		LongDescription = null,
		FullDescription = "The sleeves of this $colour wool tunic end a hand's breadth short of the wrists. The hem falls just above the knees, with a short opening at each side edged in stout cord.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 470.0,
		Cost = 14.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Tunic",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalRopeSoledHempSandals() => new()
	{
		Metadata = new("medieval_rope_soled_hemp_sandals", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10388", []),
		Noun = "sandals",
		ShortDescription = "a pair of rope-soled hemp sandals",
		LongDescription = null,
		FullDescription = "Flat coils of hemp rope lie side by side beneath the foot, bound together with stout thread. Two broad straps of plaited fibre cross over the instep on each sandal.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 260.0,
		Cost = 5.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "hemp",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Footwear"
			],
		Components = [
				"Holdable",
				"Wear_Sandals",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLeatherHawkingGlove() => new()
	{
		Metadata = new("medieval_leather_hawking_glove", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10418", []),
		Noun = "glove",
		ShortDescription = "a single leather hawking glove",
		LongDescription = null,
		FullDescription = "This single leather hawking glove is long through the wrist, with a heavier palm and a smooth outer back. The leather is supple but thick, showing careful stitching around the fingers and cuff. It is visibly specialised outdoor clothing, not a weapon or animal-handling tool by itself.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 170.0,
		Cost = 36.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "leather",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Gloves"
			],
		Components = [
				"Holdable",
				"Wear_Gloves",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalRoughWoolGaiters() => new()
	{
		Metadata = new("medieval_rough_wool_gaiters", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10448", []),
		Noun = "gaiters",
		ShortDescription = "a pair of rough $colour wool gaiters",
		LongDescription = null,
		FullDescription = "Each gaiter is cut from coarse $colour wool, wider at the calf than at the ankle. Pairs of short ties project from the edges. The bottom hem has been doubled over and sewn with thick thread.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 230.0,
		Cost = 6.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Legwear"
			],
		Components = [
				"Holdable",
				"Wear_Leggings",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_DrabColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalPatchedWoolCloak() => new()
	{
		Metadata = new("medieval_patched_wool_cloak", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10479", []),
		Noun = "cloak",
		ShortDescription = "a patched $colour wool cloak",
		LongDescription = null,
		FullDescription = "Three patches of different sizes overlap along one side of the cloak. The $colour wool beneath them is rubbed thin, and one patch still bears the old hem of the garment it came from.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 1040.0,
		Cost = 14.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Cloak_(Open)",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_HeavyClothing",
				"Variable_DrabColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalStablehandWoolCap() => new()
	{
		Metadata = new("medieval_stablehand_wool_cap", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10510", []),
		Noun = "cap",
		ShortDescription = "&a_an[$colour stablehand's wool cap]",
		LongDescription = null,
		FullDescription = "Small tufts of wool stand up along the two seams that cross the crown of this $colour cap. The lower edge rolls back on itself to form a thick band above the ears.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 95.0,
		Cost = 5.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Headwear"
			],
		Components = [
				"Holdable",
				"Wear_Hat",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalCartDriverWoolCoat() => new()
	{
		Metadata = new("medieval_cart_driver_wool_coat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10541", []),
		Noun = "coat",
		ShortDescription = "a belted $colour cart driver's coat",
		LongDescription = null,
		FullDescription = "A narrow belt draws the $colour wool into folds over the hips. The two fronts overlap well below the belt, with a deep vent at the back where the coat spreads over a seat.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 820.0,
		Cost = 26.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Long_Coat",
				"Destroyable_Clothing",
				"Insulation_Strong",
				"Armour_HeavyClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalPlainServiceGown() => new()
	{
		Metadata = new("medieval_plain_service_gown", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10572", []),
		Noun = "gown",
		ShortDescription = "a plain $colour service gown",
		LongDescription = null,
		FullDescription = "This plain $colour service gown is cut from straight wool panels with a modest neck and simple sleeves. The hem is practical rather than trailing, and the seams are made for wear rather than display. Its $colour cloth is clean enough for household service but not fine enough for court dress.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 700.0,
		Cost = 18.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Gown",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalTuckedWorkKirtle() => new()
	{
		Metadata = new("medieval_tucked_work_kirtle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10603", []),
		Noun = "kirtle",
		ShortDescription = "a tucked $colour work kirtle",
		LongDescription = null,
		FullDescription = "A deep horizontal tuck takes up the fullness of this $colour wool skirt just below the waist. One edge of the tuck is secured with a row of stout stitches. Above it the bodice fits close, with narrow sleeves.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 620.0,
		Cost = 18.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Gown",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLargeLinenWorkApron() => new()
	{
		Metadata = new("medieval_large_linen_work_apron", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10634", []),
		Noun = "apron",
		ShortDescription = "a large $colour linen work apron",
		LongDescription = null,
		FullDescription = "A doubled strip of linen runs along the top of a broad $colour apron and extends well past either side to make the ties. Wide folds open out below the band. The lower corners are turned in and stitched flat.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 180.0,
		Cost = 6.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "linen",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Apron",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLinenLaundryHeadcloth() => new()
	{
		Metadata = new("medieval_linen_laundry_headcloth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10665", []),
		Noun = "headcloth",
		ShortDescription = "&a_an[$colour laundry headcloth]",
		LongDescription = null,
		FullDescription = "This triangle of $colour linen has a broad fold along its longest side. The corners at either end have been twisted into narrow tails, each creased where it has passed through a knot.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 80.0,
		Cost = 5.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "linen",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Headwear"
			],
		Components = [
				"Holdable",
				"Wear_Kerchief",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalShortServiceTunic() => new()
	{
		Metadata = new("medieval_short_service_tunic", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10696", []),
		Noun = "tunic",
		ShortDescription = "a short $colour service tunic",
		LongDescription = null,
		FullDescription = "A round neck and straight shoulders give this short $colour tunic a square cut. Two folds of stout wool reinforce each elbow. Below the waist the skirt opens out a little over the hips.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 470.0,
		Cost = 14.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Tunic",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHouseholdWorkSash() => new()
	{
		Metadata = new("medieval_household_work_sash", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10727", []),
		Noun = "sash",
		ShortDescription = "&a_an[$colour household work sash]",
		LongDescription = null,
		FullDescription = "A narrow band of $colour wool is worn smooth for a hand's breadth at the middle. Its two ends taper a little, the last few threads of the weave drawn together in pairs.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 110.0,
		Cost = 5.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Belts"
			],
		Components = [
				"Holdable",
				"Wear_Sash",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalKitchenSleeveTies() => new()
	{
		Metadata = new("medieval_kitchen_sleeve_ties", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10758", []),
		Noun = "sleeve ties",
		ShortDescription = "a pair of $colour kitchen sleeve ties",
		LongDescription = null,
		FullDescription = "These two narrow tapes of $colour linen are creased at regular intervals. Each has one end folded square and the other cut on the slant, with a few threads loose at the tip.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 45.0,
		Cost = 3.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "linen",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Gloves"
			],
		Components = [
				"Holdable",
				"Wear_Bracers",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalScullionLinenCoif() => new()
	{
		Metadata = new("medieval_scullion_linen_coif", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10789", []),
		Noun = "coif",
		ShortDescription = "&a_an[$colour scullion's linen coif]",
		LongDescription = null,
		FullDescription = "The $colour linen of this coif lies flat over the ears and gathers into a small pouch at the nape. A pair of narrow ties hangs from the front corners, their ends curled from washing.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 85.0,
		Cost = 4.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "linen",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Headwear"
			],
		Components = [
				"Holdable",
				"Wear_Coif",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLeatherStableApron() => new()
	{
		Metadata = new("medieval_leather_stable_apron", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10820", []),
		Noun = "apron",
		ShortDescription = "a leather stable apron",
		LongDescription = null,
		FullDescription = "The broad hide of this apron is thickest in the middle. Long creases fan out from the two waist ties, and a patch of fine scratches dulls the leather just above the lower edge.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 420.0,
		Cost = 18.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "leather",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Apron",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalInnWorkersWoolHood() => new()
	{
		Metadata = new("medieval_inn_workers_wool_hood", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10850", []),
		Noun = "hood",
		ShortDescription = "&a_an[$colour inn worker's wool hood]",
		LongDescription = null,
		FullDescription = "The rim of this $colour wool hood turns back in a narrow roll round the face. A short cape, cut higher at the front than at the back, covers the points of the shoulders.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 230.0,
		Cost = 10.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Headwear"
			],
		Components = [
				"Holdable",
				"Wear_Hoodie",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalStudentWoolGown() => new()
	{
		Metadata = new("medieval_student_wool_gown", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10881", []),
		Noun = "gown",
		ShortDescription = "a plain $colour student gown",
		LongDescription = null,
		FullDescription = "The long, straight sleeves of this $colour gown are pieced at the elbows. A broad fold of wool lies flat between the shoulders and opens below them to give the back of the gown its fullness.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 760.0,
		Cost = 28.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Gown",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalMasterScholarGown() => new()
	{
		Metadata = new("medieval_master_scholar_gown", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10912", []),
		Noun = "gown",
		ShortDescription = "a sober $colour scholar's gown",
		LongDescription = null,
		FullDescription = "The heavy $colour wool of this gown has been cut into deep, regular folds below a fitted strip across the back. Broad sleeves hang in long points, lined at the openings with a finer grade of the same cloth.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 820.0,
		Cost = 60.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Gown",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_FineColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalPhysicianWoolGown() => new()
	{
		Metadata = new("medieval_physician_wool_gown", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10943", []),
		Noun = "gown",
		ShortDescription = "a long $colour physician's gown",
		LongDescription = null,
		FullDescription = "The sleeves of this long $colour gown hang full from the shoulders and draw in just above the hands. A narrow line of piping follows the front edges of the closely shorn wool from neck to hem.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 840.0,
		Cost = 70.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Gown",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_FineColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalNotaryWoolGown() => new()
	{
		Metadata = new("medieval_notary_wool_gown", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:10974", []),
		Noun = "gown",
		ShortDescription = "a neat $colour notary's gown",
		LongDescription = null,
		FullDescription = "A flat collar of $colour wool follows the back of the neck and turns into two narrow facings down the front. The sleeves end in close cuffs, each kept shut by a single cloth button.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 760.0,
		Cost = 54.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Gown",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_FineColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLinedScholarsHood() => new()
	{
		Metadata = new("medieval_lined_scholars_hood", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11005", []),
		Noun = "hood",
		ShortDescription = "a lined $colour scholar's hood",
		LongDescription = null,
		FullDescription = "A smooth lining peeps out along the opening of this $colour wool hood. It gives the edge a rounded roll and holds the short shoulder cape out in a gentle curve.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 300.0,
		Cost = 30.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Headwear"
			],
		Components = [
				"Holdable",
				"Wear_Hoodie",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_FineColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalPlainBlackSkullcap() => new()
	{
		Metadata = new("medieval_plain_black_skullcap", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11036", []),
		Noun = "skullcap",
		ShortDescription = "a plain black skullcap",
		LongDescription = null,
		FullDescription = "A small dome of soft black wool fits close round the crown of the head. The weave is fine enough to show the short, evenly spaced stitches that bind the edge.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 45.0,
		Cost = 8.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Headwear"
			],
		Components = [
				"Holdable",
				"Wear_Skullcap",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalSoberLectureMantle() => new()
	{
		Metadata = new("medieval_sober_lecture_mantle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11066", []),
		Noun = "mantle",
		ShortDescription = "a sober $colour lecture mantle",
		LongDescription = null,
		FullDescription = "Broad folds of $colour wool spread out below a narrow shoulder piece. A doubled border runs round the mantle, heavy enough to pull the front edges into two straight lines.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 720.0,
		Cost = 52.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Mantle",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_HeavyClothing",
				"Variable_FineColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFineScholarsCap() => new()
	{
		Metadata = new("medieval_fine_scholars_cap", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11097", []),
		Noun = "cap",
		ShortDescription = "a fine $colour scholar's cap",
		LongDescription = null,
		FullDescription = "Several pieces of fine $colour wool meet in a low crown. The seams lie so flat that only a slight change in the direction of the nap gives away the join between them.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 80.0,
		Cost = 28.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Headwear"
			],
		Components = [
				"Holdable",
				"Wear_Hat",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_FineColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalChildWoolTunic() => new()
	{
		Metadata = new("medieval_child_wool_tunic", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11128", []),
		Noun = "tunic",
		ShortDescription = "a small $colour child's wool tunic",
		LongDescription = null,
		FullDescription = "This little tunic has straight sleeves and a short slit at the throat. A substantial fold of $colour wool lies tucked inside the hem, with a second line of stitches a finger's width above it.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 300.0,
		Cost = 8.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Tunic",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalChildLinenShift() => new()
	{
		Metadata = new("medieval_child_linen_shift", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11159", []),
		Noun = "shift",
		ShortDescription = "a small $colour child's linen shift",
		LongDescription = null,
		FullDescription = "Small gathers at the neck give this child's shift its breadth. The $colour linen is soft, with flat seams on the inside and a line of tiny stitches along the lower edge.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 150.0,
		Cost = 5.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "linen",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Shirt",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalChildLeatherShoes() => new()
	{
		Metadata = new("medieval_child_leather_shoes", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11190", []),
		Noun = "shoes",
		ShortDescription = "a pair of small leather child's shoes",
		LongDescription = null,
		FullDescription = "Each little shoe is cut from soft leather with a rounded toe and a low heel piece. A narrow tab crosses the instep, ending in a slit just large enough for the knotted lace opposite.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 230.0,
		Cost = 10.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "leather",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Footwear"
			],
		Components = [
				"Holdable",
				"Wear_Shoes",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalChildWoolCloak() => new()
	{
		Metadata = new("medieval_child_wool_cloak", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11220", []),
		Noun = "cloak",
		ShortDescription = "a small $colour child's wool cloak",
		LongDescription = null,
		FullDescription = "A child's span of $colour wool spreads out from a small curved neck. A pair of short tapes meet at the throat, and a row of close stitches catches the loose fibres along the edge.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 480.0,
		Cost = 12.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Cloak_(Closed)",
				"Destroyable_Clothing",
				"Insulation_Strong",
				"Armour_HeavyClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalApprenticeWorkTunic() => new()
	{
		Metadata = new("medieval_apprentice_work_tunic", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11251", []),
		Noun = "tunic",
		ShortDescription = "a short $colour apprentice's tunic",
		LongDescription = null,
		FullDescription = "Four square patches of $colour wool strengthen the ends of the short slits at the sides of this tunic. The sleeves taper from a roomy seam under each arm to a narrow opening at the wrist.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 440.0,
		Cost = 12.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Tunic",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalApprenticeLinenCap() => new()
	{
		Metadata = new("medieval_apprentice_linen_cap", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11282", []),
		Noun = "cap",
		ShortDescription = "&a_an[$colour apprentice's linen cap]",
		LongDescription = null,
		FullDescription = "A single seam runs from brow to nape over the crown of this close $colour cap. The linen is thin enough for the turned edge to show as a darker strip round the head.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 55.0,
		Cost = 4.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "linen",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Headwear"
			],
		Components = [
				"Holdable",
				"Wear_Hat",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalChildSilkCourtRobe() => new()
	{
		Metadata = new("medieval_child_silk_court_robe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11313", []),
		Noun = "robe",
		ShortDescription = "a small fine $colour silk court robe",
		LongDescription = null,
		FullDescription = "The cuffs of this child's robe turn back to show a second layer of $colour silk. The same fine cloth covers a row of little round buttons down the front, each just the size of a pea.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 360.0,
		Cost = 110.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "silk",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Robe",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_FineColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalApprenticeCanvasApron() => new()
	{
		Metadata = new("medieval_apprentice_canvas_apron", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11344", []),
		Noun = "apron",
		ShortDescription = "&a_an[$colour apprentice's canvas apron]",
		LongDescription = null,
		FullDescription = "A broad panel of $colour canvas hangs from a short loop at the neck. At the waist the cloth folds back on itself to take two long ties, each fixed with a square of close stitching.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 220.0,
		Cost = 6.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "canvas",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Apron",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing",
				"Variable_BasicColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalSoftLeatherShoes() => new()
	{
		Metadata = new("medieval_soft_leather_shoes", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11377", []),
		Noun = "shoes",
		ShortDescription = "a pair of soft leather shoes",
		LongDescription = null,
		FullDescription = "The soft uppers of these shoes curl inwards a little at the heel. A seam runs close to the edge of each thin sole, disappearing under the rounded toe.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 420.0,
		Cost = 18.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "leather",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Footwear"
			],
		Components = [
				"Holdable",
				"Wear_Shoes",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLatinWhiteAlb() => new()
	{
		Metadata = new("medieval_latin_white_alb", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11407", []),
		Noun = "alb",
		ShortDescription = "a white linen alb",
		LongDescription = null,
		FullDescription = "A long sweep of white linen opens out below the narrow shoulders of this alb. The sleeves fit close at the wrist. Small square gussets under the arms stand out against the light as a double layer of cloth.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 460.0,
		Cost = 36.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "linen",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Robe_Layer_0_5_NonBulky",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLatinChasuble() => new()
	{
		Metadata = new("medieval_latin_chasuble", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11445", []),
		Noun = "chasuble",
		ShortDescription = "a fine $colour silk chasuble",
		LongDescription = null,
		FullDescription = "This fine $colour silk chasuble is cut as a broad outer vestment with a head opening and a sweeping fall over the torso. The silk lies in rounded folds, its $colour surface broken by the shadow of the shoulders and the heavy lower edge. It is visibly more formal than ordinary clothing, relying on rich cloth, breadth, and clean ceremonial shape.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 720.0,
		Cost = 160.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "silk",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Poncho",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing",
				"Variable_FineColour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalBuddhistFormalKesa() => new()
	{
		Metadata = new("medieval_buddhist_formal_kesa", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11478", []),
		Noun = "kesa",
		ShortDescription = "a fine silk kesa mantle",
		LongDescription = null,
		FullDescription = "This fine silk kesa mantle is a rectangular patchwork garment made from smooth, carefully joined panels. The silk has a muted ceremonial sheen, and the panel layout gives the cloth a measured, gridded order. It is worn as an outer mantle, more formal than a common kasaya but still defined by patchwork construction.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 360.0,
		Cost = 110.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "silk",
		Tags = [
				"Market / Clothing / Luxury Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Mantle",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_HeavyClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalBuddhistPlainUnderrobe() => new()
	{
		Metadata = new("medieval_buddhist_plain_underrobe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11508", []),
		Noun = "underrobe",
		ShortDescription = "a plain hemp monastic underrobe",
		LongDescription = null,
		FullDescription = "This plain hemp monastic underrobe is a straight, cross-wrapped robe with close sleeves and a practical hem. The hemp is sturdy, dull, and lightly textured, giving the garment a subdued working surface. It is meant to sit beneath a kasaya or mantle, with no decoration competing with the outer cloth.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 520.0,
		Cost = 16.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "hemp",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Robe",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalBuddhistTravellingMantle() => new()
	{
		Metadata = new("medieval_buddhist_travelling_mantle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11538", []),
		Noun = "mantle",
		ShortDescription = "a dark wool monastic travelling mantle",
		LongDescription = null,
		FullDescription = "This dark wool monastic travelling mantle is a broad outer cloth for sheltering a robe on the road. The wool is plain and serviceable, falling in wide folds over the shoulders and down the back. Its shape is practical and unornamented, closer to a traveller’s wrap than a formal temple mantle.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 760.0,
		Cost = 24.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wool",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Bodywear"
			],
		Components = [
				"Holdable",
				"Wear_Cloak_(Open)",
				"Destroyable_Clothing",
				"Insulation_Moderate",
				"Armour_HeavyClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHempSandals() => new()
	{
		Metadata = new("medieval_hemp_sandals", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalClothing.cs:11568", []),
		Noun = "sandals",
		ShortDescription = "a pair of woven hemp sandals",
		LongDescription = null,
		FullDescription = "These woven hemp sandals are light, open footwear made from braided plant-fibre straps and simple flat soles. The weave is coarse but regular, leaving the toes and much of the foot exposed. The natural hemp surface is plainly visible, with small slubs and a practical, unpolished finish.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 220.0,
		Cost = 6.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "hemp",
		Tags = [
				"Market / Clothing / Standard Clothing",
				"Functions / Worn Items / Footwear"
			],
		Components = [
				"Holdable",
				"Wear_Sandals",
				"Destroyable_Clothing",
				"Insulation_Minor",
				"Armour_LightClothing"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLockingTradeClerkCoinLockbox() => new()
	{
		Metadata = new("medieval_locking_trade_clerk_coin_lockbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:11", []),
		Noun = "lockbox",
		ShortDescription = "a clerk's coin lockbox",
		LongDescription = null,
		FullDescription = "A narrow iron clasp crosses the joint between the lid and base of this long ash box. Inside, three shallow bays show the outlines of coins.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 2600.0,
		Cost = 52.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "ash",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"LockingContainer_Lockbox"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Small built-in-lock box for coin, tallies, seals, or market takings.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLockingTradeClothMerchantCoffer() => new()
	{
		Metadata = new("medieval_locking_trade_cloth_merchant_coffer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:41", []),
		Noun = "coffer",
		ShortDescription = "a cloth merchant's coffer",
		LongDescription = null,
		FullDescription = "Broad, figured walnut panels fill a frame bound in iron at the corners. A strip of bright ribbon is fastened beneath the handle of this coffer.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 17000.0,
		Cost = 230.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "walnut",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"LockingContainer_Footlocker"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Locking coffer for bolts of fine cloth, sample books, and trade accounts.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLockingTradeCustomsChest() => new()
	{
		Metadata = new("medieval_locking_trade_customs_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:71", []),
		Noun = "chest",
		ShortDescription = "a customs strong chest",
		LongDescription = null,
		FullDescription = "Two iron bands cross the heavy lid of this oak chest and meet in a broad plate. A ring at either end hangs from a square of blackened iron.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 20000.0,
		Cost = 250.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "oak",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"LockingContainer_Footlocker"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Locking chest for customs duties, sealed permits, and cargo records.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLockingTradeFairTakingsLockbox() => new()
	{
		Metadata = new("medieval_locking_trade_fair_takings_lockbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:101", []),
		Noun = "lockbox",
		ShortDescription = "a fair-takings lockbox",
		LongDescription = null,
		FullDescription = "Thick ash sides and a clasp of dark iron enclose this compact box. The handle is wrapped in a strip of leather worn soft at the middle.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 2800.0,
		Cost = 62.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "ash",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"LockingContainer_Lockbox"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Portable lockbox for fair, booth, or stall takings.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLockingTradeGuildStrongChest() => new()
	{
		Metadata = new("medieval_locking_trade_guild_strong_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:131", []),
		Noun = "chest",
		ShortDescription = "a guild strong chest",
		LongDescription = null,
		FullDescription = "A metal badge with a relief of joined hands lies between the straps of this heavy oak chest. The two drop handles have a polish missing from the dark bands.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Good,
		WeightInGrams = 42000.0,
		Cost = 460.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "oak",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"LockingContainer_SafeChest"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Heavy institutional chest for guild funds, charters, and records.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLockingTradeJewellerParcelLockbox() => new()
	{
		Metadata = new("medieval_locking_trade_jeweller_parcel_lockbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:161", []),
		Noun = "lockbox",
		ShortDescription = "a jeweller's parcel lockbox",
		LongDescription = null,
		FullDescription = "Dark velvet lines the little divisions inside this flat brass box. A fine engraved line runs around the lid and breaks off just short of the clasp.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 3600.0,
		Cost = 150.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "brass",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"LockingContainer_Lockbox"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Compact lockbox for small high-value parcels and wrapped valuables.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLockingTradeMarketRentChest() => new()
	{
		Metadata = new("medieval_locking_trade_market_rent_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:191", []),
		Noun = "chest",
		ShortDescription = "a market-rent chest",
		LongDescription = null,
		FullDescription = "A ring of iron bands runs round the waist of this oak chest and crosses a deep front plate. A little carving of a market arch stands above the plate.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 18500.0,
		Cost = 230.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "oak",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"LockingContainer_Footlocker"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Chest for market dues, rent rolls, and payments.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLockingTradeMerchantStrongbox() => new()
	{
		Metadata = new("medieval_locking_trade_merchant_strongbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:221", []),
		Noun = "strongbox",
		ShortDescription = "a merchant strongbox",
		LongDescription = null,
		FullDescription = "Wide iron straps enclose this stout oak box in a dark grid. A folded handle rests in a hollow on either side and a heavy clasp crosses the front.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 15000.0,
		Cost = 210.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "oak",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"LockingContainer_Footlocker"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Stout trade strongbox for valuables, accounts, and compact cargo.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLockingTradeMoneyChangerCashBox() => new()
	{
		Metadata = new("medieval_locking_trade_money_changer_cash_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:251", []),
		Noun = "lockbox",
		ShortDescription = "a money-changer's cash box",
		LongDescription = null,
		FullDescription = "A broad clasp covers the front of this squat brass box. The lid overhangs a row of compartments just wide enough to admit a coin on edge.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 4200.0,
		Cost = 120.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "brass",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"LockingContainer_Lockbox"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Metal cash box for money-changing counters and trade booths.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLockingTradeNotaryDocumentLockbox() => new()
	{
		Metadata = new("medieval_locking_trade_notary_document_lockbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:281", []),
		Noun = "lockbox",
		ShortDescription = "a notary's document lockbox",
		LongDescription = null,
		FullDescription = "A flat walnut box has a lining of green cloth with a pair of tapes across it. A brass clasp reaches well down the front beneath a carved knot.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 3400.0,
		Cost = 110.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "walnut",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"LockingContainer_Lockbox"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Small lockbox for deeds, writs, contracts, and sealed papers.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLockingTradeSpiceChest() => new()
	{
		Metadata = new("medieval_locking_trade_spice_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:311", []),
		Noun = "chest",
		ShortDescription = "a locked spice chest",
		LongDescription = null,
		FullDescription = "Thin iron straps cross the reddish boards of this cedar chest and turn down over the front. A warm scent of spice lingers round the broad clasp.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 14500.0,
		Cost = 240.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "cedar",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"LockingContainer_Footlocker"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Built-in-lock chest for spices, dyestuffs, or small high-value goods.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLockingTradeSpiceSampleLockbox() => new()
	{
		Metadata = new("medieval_locking_trade_spice_sample_lockbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:341", []),
		Noun = "lockbox",
		ShortDescription = "a spice-sample lockbox",
		LongDescription = null,
		FullDescription = "A long brass clasp lies down the front of this little cedar box. Inside, a fine powder of several colours collects at the corners of the small divisions.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 2600.0,
		Cost = 95.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "cedar",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"LockingContainer_Lockbox"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Built-in-lock box for valuable spice samples or small packets.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLockingTradeTallySealLockbox() => new()
	{
		Metadata = new("medieval_locking_trade_tally_seal_lockbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:371", []),
		Noun = "lockbox",
		ShortDescription = "a tally-seal lockbox",
		LongDescription = null,
		FullDescription = "A broad iron band runs from the back of this oak box across the lid to the clasp. The long recess within bears several little spots of red wax.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 3000.0,
		Cost = 58.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "oak",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"LockingContainer_Lockbox"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Lockbox for marked tallies, wax seals, and small account packets.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLockingTradeTaxStrongChest() => new()
	{
		Metadata = new("medieval_locking_trade_tax_strong_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:401", []),
		Noun = "chest",
		ShortDescription = "a tax strong chest",
		LongDescription = null,
		FullDescription = "Broad iron plates overlap at the corners of this weighty chest. A line of large rivet heads runs around the lid, broken by the heavy front plate.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Good,
		WeightInGrams = 62000.0,
		Cost = 680.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"LockingContainer_SafeChest"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Heavy metal-reinforced chest for taxes, fees, or administrative funds.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLockingTradeTollChest() => new()
	{
		Metadata = new("medieval_locking_trade_toll_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:431", []),
		Noun = "chest",
		ShortDescription = "a toll-keeper's chest",
		LongDescription = null,
		FullDescription = "A pair of low feet lifts this oak chest off the ground. A broad plate spans the front beneath a little carving of a bridge with three arches.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 18000.0,
		Cost = 225.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "oak",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"LockingContainer_Footlocker"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Built-in-lock chest for tolls, fees, or gatehouse takings.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLockingTradeWarehouseStrongChest() => new()
	{
		Metadata = new("medieval_locking_trade_warehouse_strong_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:461", []),
		Noun = "chest",
		ShortDescription = "a warehouse strong chest",
		LongDescription = null,
		FullDescription = "Broad iron straps reinforce the corners of this deep oak chest. Two large square handles fold into metal sockets on the end boards.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Good,
		WeightInGrams = 36000.0,
		Cost = 360.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "oak",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"LockingContainer_SafeChest"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Heavy built-in-lock chest for warehouse keys, bonds, and high-value stored goods.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLockingTradeWeightsLockbox() => new()
	{
		Metadata = new("medieval_locking_trade_weights_lockbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:491", []),
		Noun = "lockbox",
		ShortDescription = "a weights lockbox",
		LongDescription = null,
		FullDescription = "A heavy clasp covers most of the front of this little oak box. Inside, a succession of round, flat-bottomed holes grows smaller towards one end.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 3200.0,
		Cost = 64.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "oak",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"LockingContainer_Lockbox"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Lockbox for keeping small scales weights, seals, and trade tokens together.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalTradeApothecaryIngredientBox() => new()
	{
		Metadata = new("medieval_trade_apothecary_ingredient_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:521", []),
		Noun = "box",
		ShortDescription = "an apothecary ingredient box",
		LongDescription = null,
		FullDescription = "A grid of thin cedar boards divides the box into little square compartments. Slips of yellowed paper peer out from slots in the front of each one.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 3200.0,
		Cost = 54.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "cedar",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_PreIndustrial_CompartmentBox"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Lidded box for labelled packets, dried roots, gum resins, minerals, and other apothecary stock.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalTradeArmorerRivetBox() => new()
	{
		Metadata = new("medieval_trade_armorer_rivet_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:551", []),
		Noun = "box",
		ShortDescription = "an armourer's rivet box",
		LongDescription = null,
		FullDescription = "This armourer's rivet box is a small, workmanlike box built from oak boards. A hinged lid sits over a boxed interior, with plain front boards and reinforced corners. The opening line is visible along the upper edge. The grain is visible beneath rubbed edges, small tool marks, and a practical plain finish.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 2100.0,
		Cost = 20.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "oak",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_PreIndustrial_CompartmentBox"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Small dense box for rivets, buckles, rings, plates, and armour-work fittings.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalTradeAshFruitCrate() => new()
	{
		Metadata = new("medieval_trade_ash_fruit_crate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:581", []),
		Noun = "crate",
		ShortDescription = "an ash fruit crate",
		LongDescription = null,
		FullDescription = "Gaps between the ash slats of this shallow crate are just wide enough to admit a finger. A few curls of straw cling to the joints.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 2200.0,
		Cost = 18.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "ash",
		Tags = [
				"Functions / Container",
				"Functions / Container / Open Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Open_Bin"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Light rigid crate for orchard fruit, delicate vegetables, or packed table produce.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalTradeAshLimeBin() => new()
	{
		Metadata = new("medieval_trade_ash_lime_bin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:612", []),
		Noun = "bin",
		ShortDescription = "an ash lime bin",
		LongDescription = null,
		FullDescription = "A coating of chalky white dust fills the joins of this ash bin. The wide front edge slopes down towards a low board at the middle.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Standard,
		WeightInGrams = 7800.0,
		Cost = 26.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "ash",
		Tags = [
				"Functions / Container",
				"Functions / Container / Open Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Simple Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Open_Bin"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Dry workshop bin for lime, chalk, ash, sand, or powdered construction material.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalTradeAshToolBox() => new()
	{
		Metadata = new("medieval_trade_ash_tool_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalContainers.cs:643", []),
		Noun = "box",
		ShortDescription = "an ash tool box",
		LongDescription = null,
		FullDescription = "The long handle of this ash box arches above a divided tray. The grain of the wood is dark with oil at either end of the handle.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 3800.0,
		Cost = 26.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "ash",
		Tags = [
				"Functions / Container",
				"Functions / Household Items / Household Wares",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Nightstand"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Sturdy box for trade tools, fittings, measures, and workshop pieces.",
		AllowLegacyShortDescriptionMatch = true,
	};
}
