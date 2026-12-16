#nullable enable

using MudSharp.GameItems;

namespace DatabaseSeeder.Seeders;

public static partial class Historical04Stock
{
	public static CatalogueItemDefinition MedievalFurnitureEastAsianReedLikeMat() => new()
	{
		Metadata = new("medieval_furniture_east_asian_reed_like_mat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:7626", []),
		Noun = "mat",
		ShortDescription = "a woven bamboo sitting mat",
		LongDescription = null,
		FullDescription = "This woven bamboo sitting mat is a large, workmanlike mat built from split bamboo. The padded surface is low and broad, with stitched edges keeping the filling in place. The centre is slightly compressed from use. The grain is visible beneath rubbed edges, small tool marks, and a practical plain finish.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Standard,
		WeightInGrams = 3800.0,
		Cost = 28.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bamboo",
		Tags = [
				"Functions / Household Items / Household Furniture",
				"Market / Household Goods / Standard Furniture"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Chair_Quad"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Large four-person floor seating mat represented by chair behaviour.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFurnitureEastAsianRoundStool() => new()
	{
		Metadata = new("medieval_furniture_east_asian_round_stool", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:7655", []),
		Noun = "stool",
		ShortDescription = "a round drum stool",
		LongDescription = null,
		FullDescription = "This round drum stool is a medium-sized, well-made stool formed from ceramic. A compact seat stands on short legs, with cross braces near the base. The top is slightly dished from repeated sitting. The surface is slightly uneven at the rim and base, with kiln marks visible in the finish.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 8500.0,
		Cost = 65.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "ceramic",
		Tags = [
				"Functions / Household Items / Household Furniture",
				"Market / Household Goods / Luxury Furniture"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Chair_Single"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Round ceramic single seat for refined rooms, courtyards, or garden chambers.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFurnitureEastAsianScholarDesk() => new()
	{
		Metadata = new("medieval_furniture_east_asian_scholar_desk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:7684", []),
		Noun = "desk",
		ShortDescription = "a low scholar's desk",
		LongDescription = null,
		FullDescription = "This low scholar's desk is a large, well-made desk built from walnut boards. A flat working top sits over a braced frame, with the front edge worn smooth by forearms. The surface is broad enough for papers, tablets, and small tools. The grain is visible beneath rubbed edges, small tool marks, and a practical plain finish.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Good,
		WeightInGrams = 15000.0,
		Cost = 130.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "walnut",
		Tags = [
				"Functions / Household Items / Household Furniture",
				"Market / Household Goods / Luxury Furniture"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Table_Four",
				"Container_Desk_Surface"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Low desk for writing, brush work, books, and formal study.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFurnitureEastAsianSilkCushion() => new()
	{
		Metadata = new("medieval_furniture_east_asian_silk_cushion", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:7714", []),
		Noun = "cushion",
		ShortDescription = "a silk floor cushion",
		LongDescription = null,
		FullDescription = "This silk floor cushion is a medium-sized, well-made cushion made from woven silk. The padded surface is low and broad, with stitched edges keeping the filling in place. The centre is slightly compressed from use. The weave shows at the hems, seams, and folded edges, giving it a used household character.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 900.0,
		Cost = 65.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "silk",
		Tags = [
				"Functions / Household Items / Household Furniture",
				"Market / Household Goods / Luxury Furniture"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Chair_Single"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Fine single cushion for reception rooms, study spaces, and low tables.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFurnitureEastAsianTeaTable() => new()
	{
		Metadata = new("medieval_furniture_east_asian_tea_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:7743", []),
		Noun = "table",
		ShortDescription = "a small tea table",
		LongDescription = null,
		FullDescription = "This small tea table is a medium-sized, well-made table built from split bamboo. A broad top rests on sturdy legs, with braces beneath to stop the frame from twisting. The upper surface is rubbed smooth from dishes, tools, and hands. The grain is visible beneath rubbed edges, small tool marks, and a practical plain finish.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 5200.0,
		Cost = 52.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bamboo",
		Tags = [
				"Functions / Household Items / Household Furniture",
				"Market / Household Goods / Luxury Furniture"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Table_Four",
				"Container_Small_Table"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Small low table for cups, bowls, writing tools, or domestic tea service.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFurnitureEastAsianWritingStand() => new()
	{
		Metadata = new("medieval_furniture_east_asian_writing_stand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:7773", []),
		Noun = "stand",
		ShortDescription = "a low writing stand",
		LongDescription = null,
		FullDescription = "This low writing stand is a small, well-made stand built from cedar boards. A sloped top is fixed to a steady support, with a narrow lip along the lower edge. The reading face is polished where books and tablets have rested. The grain is visible beneath rubbed edges, small tool marks, and a practical plain finish.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 2400.0,
		Cost = 40.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "cedar",
		Tags = [
				"Functions / Household Items / Household Furniture",
				"Market / Household Goods / Standard Furniture"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Desk_Surface"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Small low stand for a book, writing board, or brush work.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFurnitureSteppeCollapsibleStool() => new()
	{
		Metadata = new("medieval_furniture_steppe_collapsible_stool", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:7802", []),
		Noun = "stool",
		ShortDescription = "a collapsible camp stool",
		LongDescription = null,
		FullDescription = "This collapsible camp stool is a small, workmanlike stool made from worked leather. A compact seat stands on short legs, with cross braces near the base. The top is slightly dished from repeated sitting. Creases, darkened edges, and firm stitching show where hands have flexed the material.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 1600.0,
		Cost = 24.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "leather",
		Tags = [
				"Functions / Household Items / Household Furniture",
				"Market / Household Goods / Standard Furniture"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Chair_Single"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Compact folding stool for riding camps, wagons, and caravan stops.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFurnitureSteppeFeltSittingMat() => new()
	{
		Metadata = new("medieval_furniture_steppe_felt_sitting_mat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:7831", []),
		Noun = "mat",
		ShortDescription = "a felt sitting mat",
		LongDescription = null,
		FullDescription = "This felt sitting mat is a large, workmanlike mat made from pressed felt. The padded surface is low and broad, with stitched edges keeping the filling in place. The centre is slightly compressed from use. The weave shows at the hems, seams, and folded edges, giving it a used household character.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Standard,
		WeightInGrams = 4200.0,
		Cost = 24.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "felt",
		Tags = [
				"Functions / Household Items / Household Furniture",
				"Market / Household Goods / Simple Furniture"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Chair_Double"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Two-person felt floor-seating mat for tents, camps, and cold ground.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFurnitureSteppeFeltSleepingMat() => new()
	{
		Metadata = new("medieval_furniture_steppe_felt_sleeping_mat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:7860", []),
		Noun = "mat",
		ShortDescription = "a felt sleeping mat",
		LongDescription = null,
		FullDescription = "This felt sleeping mat is a large, workmanlike mat made from pressed felt. A broad sleeping surface rests on a stable frame, with low edges and room for bedding. The side rails are rubbed smooth where people climb in. The weave shows at the hems, seams, and folded edges, giving it a used household character.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Standard,
		WeightInGrams = 4800.0,
		Cost = 28.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "felt",
		Tags = [
				"Functions / Household Items / Household Furniture",
				"Market / Household Goods / Simple Furniture"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Container_Cot_Surface"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Portable felt sleeping surface for tent, wagon, or camp use.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFurnitureSteppeFineCushionSeat() => new()
	{
		Metadata = new("medieval_furniture_steppe_fine_cushion_seat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:7889", []),
		Noun = "cushion",
		ShortDescription = "a patterned felt cushion",
		LongDescription = null,
		FullDescription = "This patterned felt cushion is a medium-sized, well-made cushion made from pressed felt. The padded surface is low and broad, with stitched edges keeping the filling in place. The centre is slightly compressed from use. The weave shows at the hems, seams, and folded edges, giving it a used household character.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 1700.0,
		Cost = 42.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "felt",
		Tags = [
				"Functions / Household Items / Household Furniture",
				"Market / Household Goods / Luxury Furniture"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Chair_Single"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Fine single cushion for a tent interior, wagon, or elite travelling household.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFurnitureSteppeFoldingCampTable() => new()
	{
		Metadata = new("medieval_furniture_steppe_folding_camp_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:7918", []),
		Noun = "table",
		ShortDescription = "a folding camp table",
		LongDescription = null,
		FullDescription = "This folding camp table is a medium-sized, workmanlike table built from ash boards. A rectangular top rests on hinged legs that fold beneath it. The joints are pinned and rubbed bright where the frame moves. The grain is visible beneath rubbed edges, small tool marks, and a practical plain finish.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 6500.0,
		Cost = 42.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "ash",
		Tags = [
				"Functions / Household Items / Household Furniture",
				"Market / Household Goods / Standard Furniture"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Table_Four",
				"Container_Small_Table"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Portable table for camps, caravans, and temporary encampments.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFurnitureSteppeLeatherBedroll() => new()
	{
		Metadata = new("medieval_furniture_steppe_leather_bedroll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:7948", []),
		Noun = "bedroll",
		ShortDescription = "a leather-bound bedroll",
		LongDescription = null,
		FullDescription = "This leather-bound bedroll is a medium-sized, workmanlike bedroll made from worked leather. Rolled bedding is tied with straps, with the outer layer wrapped tight around the softer middle. The ends show folded cloth and compressed padding. Creases, darkened edges, and firm stitching show where hands have flexed the material.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 5200.0,
		Cost = 42.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "leather",
		Tags = [
				"Functions / Household Items / Household Furniture",
				"Market / Household Goods / Standard Furniture"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Container_Cot_Surface"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Travel bedroll with leather as the primary visible material.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFurnitureSteppeLowTravelTable() => new()
	{
		Metadata = new("medieval_furniture_steppe_low_travel_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:7977", []),
		Noun = "table",
		ShortDescription = "a low travel table",
		LongDescription = null,
		FullDescription = "This low travel table is a medium-sized, workmanlike table built from birch boards. A broad top rests on sturdy legs, with braces beneath to stop the frame from twisting. The upper surface is rubbed smooth from dishes, tools, and hands. The grain is visible beneath rubbed edges, small tool marks, and a practical plain finish.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 5200.0,
		Cost = 34.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "birch",
		Tags = [
				"Functions / Household Items / Household Furniture",
				"Market / Household Goods / Standard Furniture"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Table_Four",
				"Container_Small_Table"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Low table for portable meals, account work, and tent interiors.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFurnitureSteppePackCot() => new()
	{
		Metadata = new("medieval_furniture_steppe_pack_cot", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8007", []),
		Noun = "cot",
		ShortDescription = "a folding pack cot",
		LongDescription = null,
		FullDescription = "This folding pack cot is a large, workmanlike cot built from birch boards. A low sleeping surface stretches across a simple frame, with the fabric cover pulled tight. The corners are reinforced where weight bears down. The grain is visible beneath rubbed edges, small tool marks, and a practical plain finish.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Standard,
		WeightInGrams = 8500.0,
		Cost = 50.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "birch",
		Tags = [
				"Functions / Household Items / Household Furniture",
				"Market / Household Goods / Standard Furniture"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Cot_Surface"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Light folding cot designed for portability and camp use.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFurnitureSteppeTentChestTable() => new()
	{
		Metadata = new("medieval_furniture_steppe_tent_chest_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8036", []),
		Noun = "table",
		ShortDescription = "a low tent table",
		LongDescription = null,
		FullDescription = "This low tent table is a medium-sized, workmanlike table built from birch boards. A broad top rests on sturdy legs, with braces beneath to stop the frame from twisting. The upper surface is rubbed smooth from dishes, tools, and hands. The grain is visible beneath rubbed edges, small tool marks, and a practical plain finish.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 7000.0,
		Cost = 38.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "birch",
		Tags = [
				"Functions / Household Items / Household Furniture",
				"Market / Household Goods / Standard Furniture"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Table_Four",
				"Container_Small_Table"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Low tent table for bowls, cups, lamps, and travel goods; not a storage chest.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalFurnitureSteppeWagonBench() => new()
	{
		Metadata = new("medieval_furniture_steppe_wagon_bench", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8066", []),
		Noun = "bench",
		ShortDescription = "a narrow wagon bench",
		LongDescription = null,
		FullDescription = "This narrow wagon bench is a large, workmanlike bench built from birch boards. A long plank seat rests on simple supports, with enough length for several people. The front edge is worn smooth where legs have passed over it. The grain is visible beneath rubbed edges, small tool marks, and a practical plain finish.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Standard,
		WeightInGrams = 9000.0,
		Cost = 30.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "birch",
		Tags = [
				"Functions / Household Items / Household Furniture",
				"Market / Household Goods / Simple Furniture"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Chair_Double",
				"Container_Bench_Surface"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Narrow two-seat bench for wagons, camps, or portable interiors.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHeatBedchamberEmberPot() => new()
	{
		Metadata = new("medieval_heat_bedchamber_ember_pot", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8096", []),
		Noun = "pot",
		ShortDescription = "a bedchamber ember pot",
		LongDescription = null,
		FullDescription = "A pierced earthenware lid rests on the broad lip of this squat pot. Thick lugs on either side stand far enough from the rounded body to leave room for the fingers. Inside, the clay shades from red at the rim to grey at the bottom.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 1400.0,
		Cost = 10.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "earthenware",
		Tags = [
				"Functions / Household Items / Household Heating",
				"Market / Domestic Heating / Combustion Heating"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"PreIndustrial_Warmer"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Small covered pot for safely carrying or holding a modest ember charge.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHeatBrassWarmingPan() => new()
	{
		Metadata = new("medieval_heat_brass_warming_pan", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8125", []),
		Noun = "pan",
		ShortDescription = "a brass warming pan",
		LongDescription = null,
		FullDescription = "A long wooden handle joins a shallow brass pan to a stout iron collar. The hinged cover bulges slightly and bears a spray of flowers worked in punched holes. The underside is remarkably smooth.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 2100.0,
		Cost = 38.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "brass",
		Tags = [
				"Functions / Household Items / Household Heating",
				"Market / Domestic Heating / Combustion Heating"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"PreIndustrial_Warmer"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Covered warming pan with a shallow fuel chamber and a long practical handle.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHeatBronzeTableBrazier() => new()
	{
		Metadata = new("medieval_heat_bronze_table_brazier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8154", []),
		Noun = "brazier",
		ShortDescription = "a bronze table brazier",
		LongDescription = null,
		FullDescription = "Three little claw feet lift the bronze bowl clear of the tabletop. Short slots encircle the base of the bowl above a narrow ledge. A pair of loose rings hang from cast masks on the sides.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 3900.0,
		Cost = 70.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = [
				"Functions / Household Items / Household Heating",
				"Market / Domestic Heating / Combustion Heating"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"PreIndustrial_Warmer"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Fine small brazier for a table, counter, or chamber where controlled heat is useful.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHeatCastIronRoomBrazier() => new()
	{
		Metadata = new("medieval_heat_cast_iron_room_brazier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8183", []),
		Noun = "brazier",
		ShortDescription = "a cast-iron room brazier",
		LongDescription = null,
		FullDescription = "Broad cast-iron ribs join the deep fire bowl of this brazier to a low, splayed base. The open spaces between them expose a shallow ash pan below the grate. A line of raised lozenges runs round the rim.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Good,
		WeightInGrams = 12500.0,
		Cost = 84.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "cast iron",
		Tags = [
				"Functions / Household Items / Household Heating",
				"Market / Domestic Heating / Combustion Heating"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"PreIndustrial_Brazier"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Heavy room brazier with a deep bowl and stout feet for sustained heat.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHeatCharcoalHandWarmer() => new()
	{
		Metadata = new("medieval_heat_charcoal_hand_warmer", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8212", []),
		Noun = "warmer",
		ShortDescription = "a charcoal hand warmer",
		LongDescription = null,
		FullDescription = "Two pierced shells of brass meet along the middle of this round hand warmer. A little catch sits flush with the join. Through the pattern of tiny flowers a smaller, darkened cup is visible inside.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 900.0,
		Cost = 24.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "brass",
		Tags = [
				"Functions / Household Items / Household Heating",
				"Market / Domestic Heating / Combustion Heating"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"PreIndustrial_Warmer"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Small vented warming vessel intended for a limited charcoal charge.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHeatClayCharcoalBrazier() => new()
	{
		Metadata = new("medieval_heat_clay_charcoal_brazier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8241", []),
		Noun = "brazier",
		ShortDescription = "a clay charcoal brazier",
		LongDescription = null,
		FullDescription = "A thick-walled clay bowl rests on a hollow pedestal with a low arched opening. Small holes through the floor of the bowl lead down into the pedestal. Pale traces of ash cling to the coarse inner surface.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 3200.0,
		Cost = 16.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "clay",
		Tags = [
				"Functions / Household Items / Household Heating",
				"Market / Domestic Heating / Combustion Heating"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"PreIndustrial_Brazier"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Low clay brazier blackened by charcoal use around the bowl and rim.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHeatCourtyardFireBasin() => new()
	{
		Metadata = new("medieval_heat_courtyard_fire_basin", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8270", []),
		Noun = "basin",
		ShortDescription = "a courtyard fire basin",
		LongDescription = null,
		FullDescription = "A wide, open basin of hammered iron sits in a frame of crossed bars. Three broad feet spread out well beyond the lower curve of the bowl. The outer surface is mottled with dark grey patches and rusty red freckles.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Standard,
		WeightInGrams = 9600.0,
		Cost = 54.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Heating",
				"Market / Domestic Heating / Combustion Heating"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"PreIndustrial_Brazier"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Broad metal basin for outdoor warmth and gathering light in a courtyard or yard.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHeatHallFloorBrazier() => new()
	{
		Metadata = new("medieval_heat_hall_floor_brazier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8299", []),
		Noun = "brazier",
		ShortDescription = "a hall floor brazier",
		LongDescription = null,
		FullDescription = "The high sides of this cast-iron brazier are pierced with long openings between upright ribs. A wide lip projects over the top and a heavy tray lies under the grate. Two large handles are cast into the end plates.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Good,
		WeightInGrams = 14200.0,
		Cost = 96.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "cast iron",
		Tags = [
				"Functions / Household Items / Household Heating",
				"Market / Domestic Heating / Combustion Heating"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"PreIndustrial_Brazier"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Large floor brazier for a hall, common room, watch chamber, or feasting space.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHeatIronEmberPan() => new()
	{
		Metadata = new("medieval_heat_iron_ember_pan", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8328", []),
		Noun = "pan",
		ShortDescription = "an iron ember pan",
		LongDescription = null,
		FullDescription = "A short iron handle extends straight out from one end of this oblong pan. Low sides curl over into a smooth rim. A dusting of grey ash has collected where the sides meet the flat bottom.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 1800.0,
		Cost = 24.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Heating",
				"Market / Domestic Heating / Combustion Heating"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"PreIndustrial_Warmer"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Handled metal pan for carrying embers or warming a small place.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHeatSmallCharcoalBrazier() => new()
	{
		Metadata = new("medieval_heat_small_charcoal_brazier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8357", []),
		Noun = "brazier",
		ShortDescription = "a small charcoal brazier",
		LongDescription = null,
		FullDescription = "Two narrow bands hold the upright bars of this little iron basket together. The ends of three bars bend outwards into feet below a shallow tray. A hinged bail folds down against the rim.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 2600.0,
		Cost = 28.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Heating",
				"Market / Domestic Heating / Combustion Heating"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"PreIndustrial_Warmer"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Compact brazier for personal warmth, small chambers, or workshop tasks.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHeatStandingFireBasket() => new()
	{
		Metadata = new("medieval_heat_standing_fire_basket", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8386", []),
		Noun = "basket",
		ShortDescription = "a standing fire basket",
		LongDescription = null,
		FullDescription = "This standing fire basket is a medium-sized, workmanlike basket worked from wrought iron. A vented fuel bowl holds the fuel bed, with heat-darkened marks around the rim. The base is raised slightly to keep heat off the floor beneath. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 4600.0,
		Cost = 34.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Heating",
				"Market / Domestic Heating / Combustion Heating"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"PreIndustrial_Brazier"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Open iron basket raised on legs, intended for glowing fuel rather than storage.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHeatTerracottaFireBowl() => new()
	{
		Metadata = new("medieval_heat_terracotta_fire_bowl", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8415", []),
		Noun = "bowl",
		ShortDescription = "a terracotta fire bowl",
		LongDescription = null,
		FullDescription = "This terracotta fire bowl is a medium-sized, workmanlike bowl formed from terracotta. A vented fuel bowl holds the fuel bed, with heat-darkened marks around the rim. The base is raised slightly to keep heat off the floor beneath. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 3600.0,
		Cost = 18.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "terracotta",
		Tags = [
				"Functions / Household Items / Household Heating",
				"Market / Domestic Heating / Combustion Heating"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"PreIndustrial_Brazier"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Reddish fire bowl meant to cradle embers or charcoal for light warmth.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHeatWorkshopCoalBrazier() => new()
	{
		Metadata = new("medieval_heat_workshop_coal_brazier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8444", []),
		Noun = "brazier",
		ShortDescription = "a workshop coal brazier",
		LongDescription = null,
		FullDescription = "Thick iron strips form a deep rectangular basket over a separate ash tray. The bars nearest the bottom are set close together and have bowed a little between the crosspieces. A heavy rim joins the uprights at the top.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Standard,
		WeightInGrams = 8800.0,
		Cost = 58.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Heating",
				"Market / Domestic Heating / Combustion Heating"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"PreIndustrial_Brazier"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Sturdy workshop brazier with broad feet and blackened sides.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHeatWroughtIronBrazier() => new()
	{
		Metadata = new("medieval_heat_wrought_iron_brazier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8473", []),
		Noun = "brazier",
		ShortDescription = "a wrought-iron portable brazier",
		LongDescription = null,
		FullDescription = "A pair of hinged handles lie flat against the sides of this iron brazier. Its openwork bowl sits in a frame with four short legs and a solid bottom shelf. Small hammer facets remain visible on the outer bands.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 5400.0,
		Cost = 42.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Heating",
				"Market / Domestic Heating / Combustion Heating"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"PreIndustrial_Brazier"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Portable metal brazier for charcoal or other solid fuel, suited to warming a small room or work area.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightAshWatchTorch() => new()
	{
		Metadata = new("medieval_light_ash_watch_torch", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8502", []),
		Noun = "torch",
		ShortDescription = "an ash watch torch",
		LongDescription = null,
		FullDescription = "The straight shaft of this ash torch has a slight spring to it. At one end a thick wrapping of pitch-dark tow nearly doubles its width. A tight spiral of twine holds the ragged lower edge in place.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 760.0,
		Cost = 5.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "ash",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Torches"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Torch_3Hour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Heavier torch for watchmen, night patrols, and road or wall service.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightBeechWallTorch() => new()
	{
		Metadata = new("medieval_light_beech_wall_torch", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8531", []),
		Noun = "torch",
		ShortDescription = "a beech wall torch",
		LongDescription = null,
		FullDescription = "This beech wall torch is a small, workmanlike torch built from beech boards. A straight handle is wrapped near the head with fuel-soaked binding. The burning end is darker and bulkier than the hand grip. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 690.0,
		Cost = 4.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "beech",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Torches"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Torch_2Hour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Plain torch sized for a wall bracket or carried use in a hall, yard, or gatehouse.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightBirchBarkTorch() => new()
	{
		Metadata = new("medieval_light_birch_bark_torch", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8560", []),
		Noun = "torch",
		ShortDescription = "a birch-bark torch",
		LongDescription = null,
		FullDescription = "This birch-bark torch is a small, workmanlike torch built from birch boards. A straight handle is wrapped near the head with fuel-soaked binding. The burning end is darker and bulkier than the hand grip. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 430.0,
		Cost = 3.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "birch",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Torches"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Torch_1Hour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Light torch wrapped with curled bark for quick fire and short outdoor use.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightBrassHangingLamp() => new()
	{
		Metadata = new("medieval_light_brass_hanging_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8589", []),
		Noun = "lamp",
		ShortDescription = "a brass hanging lamp",
		LongDescription = null,
		FullDescription = "Three lengths of brass chain meet at a flattened hanging ring above this lamp. A little covered reservoir nestles in a wide catching dish, its spout poking out between two of the chains. A fringe of leaf-shaped pendants hangs below the rim.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 1100.0,
		Cost = 32.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "brass",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Metal lamp with loops and a suspended body for hanging from a chain, beam, or bracket.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightBrassWallSconce() => new()
	{
		Metadata = new("medieval_light_brass_wall_sconce", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8618", []),
		Noun = "sconce",
		ShortDescription = "a brass wall sconce",
		LongDescription = null,
		FullDescription = "A curved brass arm projects from a polished wall plate. The arm carries a broad wax pan with a deep socket at its centre. Shallow flutes in the plate spread out behind it like the ribs of a shell.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 760.0,
		Cost = 34.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "brass",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Container_Wall_Shelf"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Polished brass wall support for chamber lighting, made as a decorative holder rather than a light source.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightBrightWorkCandle() => new()
	{
		Metadata = new("medieval_light_bright_work_candle", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8647", []),
		Noun = "candle",
		ShortDescription = "a bright work candle",
		LongDescription = null,
		FullDescription = "Several strands of cotton form a single stout wick in this short beeswax candle. The wax has a deep honey colour and a faint sweet smell. A few small air pockets dimple the surface near the base.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Standard,
		WeightInGrams = 130.0,
		Cost = 4.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "beeswax",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Candles"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Candle_Bright"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Brighter candle for close work, accounts, sewing, cutting, or inspections after dark.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightBronzeLampTray() => new()
	{
		Metadata = new("medieval_light_bronze_lamp_tray", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8676", []),
		Noun = "tray",
		ShortDescription = "a small bronze lamp tray",
		LongDescription = null,
		FullDescription = "The low rim on this little bronze tray rises in a rounded lip at one end. A faint dark ring marks the flat centre and a line of old oil clings to the inner edge.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 950.0,
		Cost = 34.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Container_Tray"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Fine tray sized for small lamps, wick tools, or oil spills; it provides surface storage only.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightBronzeTableLamp() => new()
	{
		Metadata = new("medieval_light_bronze_table_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8705", []),
		Noun = "lamp",
		ShortDescription = "a bronze table oil lamp",
		LongDescription = null,
		FullDescription = "A round reservoir balances on a short, turned bronze stem above a broad foot. The wick projects from a long channel ending well clear of the stem. A crescent of black marks the upper lip of the channel.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 900.0,
		Cost = 28.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Durable bronze lamp for a table, counter, desk, or high-status chamber.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightBundleOfBrands() => new()
	{
		Metadata = new("medieval_light_bundle_of_brands", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8734", []),
		Noun = "brand",
		ShortDescription = "a bundle of pine brands",
		LongDescription = null,
		FullDescription = "This bundle of pine brands is a small, workmanlike brand built from pine boards. A straight handle is wrapped near the head with fuel-soaked binding. The burning end is darker and bulkier than the hand grip. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 480.0,
		Cost = 3.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "pine",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Torches"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Torch_1Hour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Several thin firebrands bound together for short-lived carried light.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightCandleStorageRack() => new()
	{
		Metadata = new("medieval_light_candle_storage_rack", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8763", []),
		Noun = "rack",
		ShortDescription = "a candle storage rack",
		LongDescription = null,
		FullDescription = "Pale pine laths divide this rack into tall narrow compartments. Each has a ledge at the bottom and a retaining rail set a little over halfway up. Tiny scales of wax cling to the lower rails.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 2400.0,
		Cost = 18.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "pine",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Wide_Shelves"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Open rack for spare candles, tapers, spills, and small lighting goods.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightCedarResinTorch() => new()
	{
		Metadata = new("medieval_light_cedar_resin_torch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8792", []),
		Noun = "torch",
		ShortDescription = "a cedar resin torch",
		LongDescription = null,
		FullDescription = "This cedar resin torch is a small, workmanlike torch built from cedar boards. A straight handle is wrapped near the head with fuel-soaked binding. The burning end is darker and bulkier than the hand grip. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 600.0,
		Cost = 5.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "cedar",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Torches"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Torch_2Hour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Resin-scented torch suited to gates, yards, docks, and dark approaches.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightClaySaucerLamp() => new()
	{
		Metadata = new("medieval_light_clay_saucer_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8821", []),
		Noun = "lamp",
		ShortDescription = "a clay saucer oil lamp",
		LongDescription = null,
		FullDescription = "A potter has drawn up the sides of a shallow clay dish and pinched them together at one point. A short wick lies in the resulting groove. The underside still bears the concentric ridges of the wheel.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Standard,
		WeightInGrams = 280.0,
		Cost = 3.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "clay",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Open saucer-like lamp body with a pinched place for a wick and liquid fuel.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightCoveredBoatLantern() => new()
	{
		Metadata = new("medieval_light_covered_boat_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8850", []),
		Noun = "lantern",
		ShortDescription = "a covered boat lantern",
		LongDescription = null,
		FullDescription = "This covered boat lantern is a small, well-made lantern worked from brass. A small fuel chamber sits below the light opening, with a carrying loop fixed above. The sides shield the flame while still letting light spill through. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 1350.0,
		Cost = 42.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "brass",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Shielded brass lantern with a covered flame suitable for damp air and night travel.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightCupWaxCandle() => new()
	{
		Metadata = new("medieval_light_cup_wax_candle", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8879", []),
		Noun = "candle",
		ShortDescription = "a small cup candle",
		LongDescription = null,
		FullDescription = "This small cup candle is a very small, workmanlike candle made from pale beeswax. A visible wick runs through the centre, and the body is smooth from moulding and hand dipping. The base is flattened so it can stand in a holder. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Standard,
		WeightInGrams = 160.0,
		Cost = 5.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "beeswax",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Candles"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Candle"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Low candle set into a shallow cup-like body for stable table or shelf use.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightDeskLantern() => new()
	{
		Metadata = new("medieval_light_desk_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8908", []),
		Noun = "lantern",
		ShortDescription = "a small desk lantern",
		LongDescription = null,
		FullDescription = "A low brass lantern sits on a heavy square foot. Three sides have small translucent panes, while the fourth is a sheet of polished metal curved round the wick. A little knob projects from the vented top.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 980.0,
		Cost = 36.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "brass",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Stable lantern for reading, accounts, copying, or close table work.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightDoubleWickedCandle() => new()
	{
		Metadata = new("medieval_light_double_wicked_candle", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8937", []),
		Noun = "candle",
		ShortDescription = "a double-wicked candle",
		LongDescription = null,
		FullDescription = "This double-wicked candle is a very small, well-made candle made from pale beeswax. A visible wick runs through the centre, and the body is smooth from moulding and hand dipping. The base is flattened so it can stand in a holder. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Good,
		WeightInGrams = 150.0,
		Cost = 6.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "beeswax",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Candles"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Candle_Bright"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Better-made candle with two visible wicks, intended to cast stronger light for work or display.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightEarthenwareWickLamp() => new()
	{
		Metadata = new("medieval_light_earthenware_wick_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8966", []),
		Noun = "lamp",
		ShortDescription = "an earthenware wick lamp",
		LongDescription = null,
		FullDescription = "A narrow spout joins the rounded body of the lamp at a slight upward angle. A shallow channel leads from its charred tip back to the filling hole. The bare earthenware has darkened where oil has soaked into it.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Standard,
		WeightInGrams = 360.0,
		Cost = 4.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "earthenware",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Small fired earthenware oil lamp with a rounded reservoir and wick mouth.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightFiredClayPinchedLamp() => new()
	{
		Metadata = new("medieval_light_fired_clay_pinched_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:8995", []),
		Noun = "lamp",
		ShortDescription = "a pinched fired-clay lamp",
		LongDescription = null,
		FullDescription = "This pinched fired-clay lamp is a very small, workmanlike lamp formed from fired clay. A small fuel chamber sits below the light opening, with a carrying loop fixed above. The sides shield the flame while still letting light spill through. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Standard,
		WeightInGrams = 260.0,
		Cost = 3.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "fired clay",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Plain hand-pinched lamp with an open oil bowl and narrowed wick point.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightGatehouseCressetTorch() => new()
	{
		Metadata = new("medieval_light_gatehouse_cresset_torch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9024", []),
		Noun = "cresset",
		ShortDescription = "a gatehouse cresset torch",
		LongDescription = null,
		FullDescription = "This gatehouse cresset torch is a medium-sized, workmanlike cresset worked from wrought iron. A straight handle is wrapped near the head with fuel-soaked binding. The burning end is darker and bulkier than the hand grip. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 3100.0,
		Cost = 24.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Torches"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Torch_3Hour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Iron cresset-style torch made for strong open flame near a gate or watch post.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightGlassWindowLantern() => new()
	{
		Metadata = new("medieval_light_glass_window_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9053", []),
		Noun = "lantern",
		ShortDescription = "a glass-window lantern",
		LongDescription = null,
		FullDescription = "Four small glass panes stand in a frame with a high, vented cap. The glass is uneven, with a pale green cast and a scattering of long bubbles. A wire handle folds flat against one side of the cap.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 1200.0,
		Cost = 48.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "glass",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_Glassware",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Lantern with glass panes set into a metal frame, suitable for brighter indoor display.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightGlazedCeramicLamp() => new()
	{
		Metadata = new("medieval_light_glazed_ceramic_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9082", []),
		Noun = "lamp",
		ShortDescription = "a glazed ceramic lamp",
		LongDescription = null,
		FullDescription = "A deep green glaze pools in the grooves of this broad ceramic lamp. A low collar surrounds the filling hole and a thumb loop rises from the other side. The glaze gives way to bare clay at the tip of the spout.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Good,
		WeightInGrams = 380.0,
		Cost = 9.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "glazed ceramic",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Small glazed lamp with a smoother finish and enclosed reservoir.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightHallHangingLantern() => new()
	{
		Metadata = new("medieval_light_hall_hanging_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9111", []),
		Noun = "lantern",
		ShortDescription = "a hall hanging lantern",
		LongDescription = null,
		FullDescription = "A broad bronze hoop encircles the body of this lantern just below its high crown. Tall panes between narrow uprights leave much of the interior visible. Above them a long chain ends in a heavy swivel.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 2400.0,
		Cost = 64.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Larger hanging lantern intended to light a hall, refectory, or shared chamber.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightHangingLampFrame() => new()
	{
		Metadata = new("medieval_light_hanging_lamp_frame", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9140", []),
		Noun = "frame",
		ShortDescription = "a hanging lamp frame",
		LongDescription = null,
		FullDescription = "This hanging lamp frame is a medium-sized, workmanlike frame worked from wrought iron. Heat marks, soot-darkened edges, and a steady base make its use around flame immediately visible. Soot-darkened points and heat marks show the places most exposed to flame. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 1900.0,
		Cost = 24.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Container_Tray"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Iron frame meant to cradle a small lamp or candle dish while suspended.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightHempRushlight() => new()
	{
		Metadata = new("medieval_light_hemp_rushlight", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9169", []),
		Noun = "rushlight",
		ShortDescription = "a hemp-wick rushlight",
		LongDescription = null,
		FullDescription = "A slender twist of hemp runs along a strip of pale rush pith. The fibres are stiff with a translucent coating of fat, thicker at one end than the other. A short length of bare wick curls away from the tip.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 28.0,
		Cost = 1.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "hemp",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Candles"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Candle"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Cheap small light made around a fibrous wick, useful where only weak illumination is needed.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightHornWindowLantern() => new()
	{
		Metadata = new("medieval_light_horn_window_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9198", []),
		Noun = "lantern",
		ShortDescription = "a horn-window lantern",
		LongDescription = null,
		FullDescription = "Thin sheets of horn fit into narrow channels in the frame of this lantern. They are yellow at the edges and almost clear in patches towards the centre. A little sliding catch holds one panel against the frame.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 950.0,
		Cost = 34.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "horn",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Lantern with translucent horn panels protecting the flame from draughts.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightIronCandleTray() => new()
	{
		Metadata = new("medieval_light_iron_candle_tray", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9227", []),
		Noun = "tray",
		ShortDescription = "an iron candle tray",
		LongDescription = null,
		FullDescription = "The sides of this iron tray rise quite sharply from a flat, blackened base. An open curl at each end forms a grip. Flecks of yellow and white wax fill the corners.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 700.0,
		Cost = 14.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Container_Tray"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Shallow metal tray for carrying or grouping candles; it is a support surface, not a light source on its own.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightIronTorchBracket() => new()
	{
		Metadata = new("medieval_light_iron_torch_bracket", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9256", []),
		Noun = "bracket",
		ShortDescription = "an iron torch bracket",
		LongDescription = null,
		FullDescription = "Two iron bands project from a narrow backplate, one above the other. The upper band is broad enough to take a thick shaft and the lower one ends in a cup. A square nail hole pierces each end of the plate.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 980.0,
		Cost = 16.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Container_Wall_Shelf"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Stout bracket shaped to support a torch or brand against a wall.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightLampMendingTray() => new()
	{
		Metadata = new("medieval_light_lamp_mending_tray", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9285", []),
		Noun = "tray",
		ShortDescription = "a lamp-mending tray",
		LongDescription = null,
		FullDescription = "This lamp-mending tray is a small, workmanlike tray built from beech boards. Heat marks, soot-darkened edges, and a steady base make its use around flame immediately visible. Soot-darkened points and heat marks show the places most exposed to flame. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 620.0,
		Cost = 10.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "beech",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Tray"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Shallow tray for wicks, snuffers, lamp pins, and small lighting repairs.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightLanternCarryingHook() => new()
	{
		Metadata = new("medieval_light_lantern_carrying_hook", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9314", []),
		Noun = "hook",
		ShortDescription = "a lantern carrying hook",
		LongDescription = null,
		FullDescription = "A twisted length of iron ends in a deep hook with a blunt, turned-back tip. At the other end the metal loops round into a long oval grip. The inside bend has worn bright in a narrow arc.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 420.0,
		Cost = 8.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Household Goods / Simple Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Curved iron hook for carrying or hanging a lantern; it has no container or light behaviour.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightLiddedOilLamp() => new()
	{
		Metadata = new("medieval_light_lidded_oil_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9342", []),
		Noun = "lamp",
		ShortDescription = "a lidded oil lamp",
		LongDescription = null,
		FullDescription = "This lidded oil lamp is a small, well-made lamp worked from bronze. A small fuel chamber sits below the light opening, with a carrying loop fixed above. The sides shield the flame while still letting light spill through. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 850.0,
		Cost = 30.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Metal oil lamp with a fitted lid, handle, and narrowed wick opening.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightLinenWickNightLight() => new()
	{
		Metadata = new("medieval_light_linen_wick_night_light", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9371", []),
		Noun = "night-light",
		ShortDescription = "a linen-wick night-light",
		LongDescription = null,
		FullDescription = "Pale linen threads emerge from the centre of a short, broad cake of wax. A low ridge around the top forms a shallow well about the wick. The underside is perfectly flat.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 40.0,
		Cost = 1.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "linen",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Candles"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Candle_Long"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Very small dim light for marking a chamber or passage through the night.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightLongBeeswaxTaper() => new()
	{
		Metadata = new("medieval_light_long_beeswax_taper", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9400", []),
		Noun = "taper",
		ShortDescription = "a long beeswax taper",
		LongDescription = null,
		FullDescription = "The wax on this slender taper shades from cream near the tip to a deep yellow at the foot. Close layers are visible where the top has been pared away. A fine wick runs true to the centre.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 55.0,
		Cost = 2.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "beeswax",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Candles"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Candle"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Slender household taper intended to give modest light over a longer interval.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightLongWatchCandle() => new()
	{
		Metadata = new("medieval_light_long_watch_candle", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9429", []),
		Noun = "candle",
		ShortDescription = "a long-burning watch candle",
		LongDescription = null,
		FullDescription = "Small notches run down one side of a tall beeswax candle at regular intervals. Every fourth mark extends a little farther across the yellow surface. The wick is thin for so stout a body of wax.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 220.0,
		Cost = 6.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "beeswax",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Candles"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Candle_Long"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Thick slow-burning candle for night watches, sickrooms, and long household vigils.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightOakHandTorch() => new()
	{
		Metadata = new("medieval_light_oak_hand_torch", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9458", []),
		Noun = "torch",
		ShortDescription = "an oak hand torch",
		LongDescription = null,
		FullDescription = "A bundle of coarse fibres encloses the head of this short oak torch. Two turns of cord bite into the dark wrapping, one close to each end. Below them the shaft tapers to a smooth, rounded grip.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 650.0,
		Cost = 4.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "oak",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Torches"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Torch_2Hour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Stout hand torch made from an oak shaft with a wrapped burning head.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightOakLampStand() => new()
	{
		Metadata = new("medieval_light_oak_lamp_stand", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9487", []),
		Noun = "stand",
		ShortDescription = "an oak lamp stand",
		LongDescription = null,
		FullDescription = "Three splayed legs carry a slender oak pillar, its middle turned into a series of rings. A circular platform tops the stand at about shoulder height. A raised rim runs right round its edge.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 4200.0,
		Cost = 26.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "oak",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Small_Table"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Small stand with a flat top for a lamp, lantern, or candle dish.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightOakTorchStand() => new()
	{
		Metadata = new("medieval_light_oak_torch_stand", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9516", []),
		Noun = "stand",
		ShortDescription = "an oak torch stand",
		LongDescription = null,
		FullDescription = "This oak torch stand is a medium-sized, workmanlike stand built from oak boards. A straight support rises from a steady base to a shallow socket at the top. Soot marks gather around the upper cup. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 5200.0,
		Cost = 28.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "oak",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Small_Table"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Freestanding wooden stand with a metal cup or socket for a torch or lantern.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightPineLanternPole() => new()
	{
		Metadata = new("medieval_light_pine_lantern_pole", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9545", []),
		Noun = "pole",
		ShortDescription = "a pine lantern pole",
		LongDescription = null,
		FullDescription = "This pine lantern pole is a large, workmanlike pole built from pine boards. Heat marks, soot-darkened edges, and a steady base make its use around flame immediately visible. Soot-darkened points and heat marks show the places most exposed to flame. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Standard,
		WeightInGrams = 2600.0,
		Cost = 14.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "pine",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Household Goods / Simple Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Plain pole with notches and an iron hook for suspending a lantern.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightPinePitchTorch() => new()
	{
		Metadata = new("medieval_light_pine_pitch_torch", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9573", []),
		Noun = "torch",
		ShortDescription = "a pine pitch torch",
		LongDescription = null,
		FullDescription = "The top of this pine torch is thick with resin and dark strips of cloth. Hardened beads of pitch have run along the grain towards the grip. The exposed end smells sharply of pine.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 720.0,
		Cost = 5.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "pine",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Torches"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Torch_3Hour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pitch-rich pine torch intended for stronger outdoor light and longer burning.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightPineSpillTaper() => new()
	{
		Metadata = new("medieval_light_pine_spill_taper", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9602", []),
		Noun = "taper",
		ShortDescription = "a pine spill taper",
		LongDescription = null,
		FullDescription = "Several long curls of resinous pine are twisted together into a slender spill. A thread binds them tightly at the lower end. At the other end the shavings part in a little fan.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 22.0,
		Cost = 1.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "pine",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Torches"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Torch_1Hour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Thin resinous spill used to transfer fire from hearth to candle, lamp, or torch.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightPlainDippedCandle() => new()
	{
		Metadata = new("medieval_light_plain_dipped_candle", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9631", []),
		Noun = "candle",
		ShortDescription = "a plain dipped candle",
		LongDescription = null,
		FullDescription = "Lopsided ridges of beeswax run down this candle, each ending in a rounded drop. The top narrows almost to the thickness of the wick. A clean cut across the base exposes the rings left by successive dips.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Standard,
		WeightInGrams = 90.0,
		Cost = 2.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "beeswax",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Candles"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Candle"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Simple repeatedly dipped candle with a slightly uneven body and ordinary wick.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightPricketCandlestick() => new()
	{
		Metadata = new("medieval_light_pricket_candlestick", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9660", []),
		Noun = "candlestick",
		ShortDescription = "a pricket candlestick",
		LongDescription = null,
		FullDescription = "A tapered bronze spike rises from a saucer with a scalloped rim. Beneath it a squat stem swells out into a round knop. The wide foot bears a little row of punched dots.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 880.0,
		Cost = 30.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Household Goods / Luxury Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Container_Tray"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Candlestick with a central spike and shallow base, useful as a candle support.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightRingChandelier() => new()
	{
		Metadata = new("medieval_light_ring_chandelier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9689", []),
		Noun = "chandelier",
		ShortDescription = "a ring chandelier",
		LongDescription = null,
		FullDescription = "Long flat links suspend a broad iron ring from a central hook. Regularly spaced saucers project outwards from the hoop, each with a small spike for a candle. Between them the smith has bent the iron into open curls.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Good,
		WeightInGrams = 7400.0,
		Cost = 74.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Container_Tray"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Heavy ring with candle cups or small lamp rests, intended as a suspended support rather than an active light source.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightRolledWaxCandle() => new()
	{
		Metadata = new("medieval_light_rolled_wax_candle", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9718", []),
		Noun = "candle",
		ShortDescription = "a rolled beeswax candle",
		LongDescription = null,
		FullDescription = "The edge of a thin sheet of beeswax makes a slanting seam up the side of this candle. At the top the sheet curls in a tight spiral around a plaited wick. A faint honeycomb pattern survives on the outer layer.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Standard,
		WeightInGrams = 100.0,
		Cost = 4.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "beeswax",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Candles"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Candle"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Rolled wax candle with the faint ridges of layered sheet wax around the body.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightRushlightHolder() => new()
	{
		Metadata = new("medieval_light_rushlight_holder", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9747", []),
		Noun = "holder",
		ShortDescription = "a rushlight holder",
		LongDescription = null,
		FullDescription = "A pair of narrow iron jaws sit at the top of a slender stem. One jaw extends into a long arm weighted with a curled lump of iron. The stem stands on three short feet bent in different directions.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 620.0,
		Cost = 12.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Container_Tray"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Simple clamp-and-dish holder for a small rushlight or taper; it is a support object only.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightShipboardSignalFire() => new()
	{
		Metadata = new("medieval_light_shipboard_signal_fire", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9776", []),
		Noun = "beacon",
		ShortDescription = "a shipboard signal fire",
		LongDescription = null,
		FullDescription = "This shipboard signal fire is a medium-sized, workmanlike beacon worked from wrought iron. Heat marks, soot-darkened edges, and a steady base make its use around flame immediately visible. Soot-darkened points and heat marks show the places most exposed to flame. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 4200.0,
		Cost = 30.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Torches"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"SignalFire"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Contained signal-fire basket for docks, ships, harbour walls, and night signalling.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightShortBeeswaxTaper() => new()
	{
		Metadata = new("medieval_light_short_beeswax_taper", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9805", []),
		Noun = "taper",
		ShortDescription = "a short beeswax taper",
		LongDescription = null,
		FullDescription = "This short beeswax taper is a tiny, workmanlike taper made from pale beeswax. A visible wick runs through the centre, and the body is smooth from moulding and hand dipping. The base is flattened so it can stand in a holder. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 35.0,
		Cost = 1.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "beeswax",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Candles"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Candle_Bright"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Short clean-burning taper for brief domestic tasks, desk work, or bedside use.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightStableLantern() => new()
	{
		Metadata = new("medieval_light_stable_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9834", []),
		Noun = "lantern",
		ShortDescription = "a stable lantern",
		LongDescription = null,
		FullDescription = "A close cage of iron bars surrounds the pale horn panes of this lantern. The bottom extends into a wide dish beneath the lamp, with a little door set just above its rim. A large hook hangs from the top.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 1450.0,
		Cost = 24.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Plain protected lantern for barns, stables, sheds, and outbuildings.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightTarredRopeTorch() => new()
	{
		Metadata = new("medieval_light_tarred_rope_torch", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9863", []),
		Noun = "torch",
		ShortDescription = "a tarred rope torch",
		LongDescription = null,
		FullDescription = "This tarred rope torch is a small, workmanlike torch made from woven hemp. A straight handle is wrapped near the head with fuel-soaked binding. The burning end is darker and bulkier than the hand grip. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 700.0,
		Cost = 5.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "hemp",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Torches"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Torch_2Hour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Torch with a wrapped rope head, meant to hold fuel and burn steadily.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightTerracottaSpoutedLamp() => new()
	{
		Metadata = new("medieval_light_terracotta_spouted_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9892", []),
		Noun = "lamp",
		ShortDescription = "a terracotta spouted lamp",
		LongDescription = null,
		FullDescription = "This terracotta spouted lamp is a very small, workmanlike lamp formed from terracotta. A small fuel chamber sits below the light opening, with a carrying loop fixed above. The sides shield the flame while still letting light spill through. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Standard,
		WeightInGrams = 330.0,
		Cost = 5.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "terracotta",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Reddish terracotta lamp with a pinched spout for the wick and a low oil chamber.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightThickHouseholdCandle() => new()
	{
		Metadata = new("medieval_light_thick_household_candle", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9921", []),
		Noun = "candle",
		ShortDescription = "a thick household candle",
		LongDescription = null,
		FullDescription = "This thick beeswax candle is scarcely twice as tall as it is wide. Its shoulders slope inwards around a dark, twisted wick. Several shallow dents mark the soft yellow wax near the foot.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Standard,
		WeightInGrams = 120.0,
		Cost = 3.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "beeswax",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Candles"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Candle"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Ordinary household candle with enough wax for sustained room or table light.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightTravelOilLantern() => new()
	{
		Metadata = new("medieval_light_travel_oil_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9950", []),
		Noun = "lantern",
		ShortDescription = "a travel oil lantern",
		LongDescription = null,
		FullDescription = "The body of this compact lantern has rounded corners and a low, domed cap. Metal strips cross the windows, leaving a row of small diamond-shaped openings. A swivel joins the carrying loop to the cap.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 1250.0,
		Cost = 28.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Compact shielded lantern with a carrying handle and reinforced frame.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightTwoSpoutLamp() => new()
	{
		Metadata = new("medieval_light_two_spout_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:9979", []),
		Noun = "lamp",
		ShortDescription = "a two-spout oil lamp",
		LongDescription = null,
		FullDescription = "This two-spout oil lamp is a small, workmanlike lamp formed from earthenware. A small fuel chamber sits below the light opening, with a carrying loop fixed above. The sides shield the flame while still letting light spill through. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 520.0,
		Cost = 7.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "earthenware",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Broader earthenware lamp with two wick points for slightly wider illumination.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightWalnutCandleStand() => new()
	{
		Metadata = new("medieval_light_walnut_candle_stand", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:10008", []),
		Noun = "stand",
		ShortDescription = "a walnut candle stand",
		LongDescription = null,
		FullDescription = "The dark grain of the walnut winds round the turned shaft of this stand. A shallow dish with a neatly cut rim rests on top. Three feet in the shape of small scrolls spread out from the foot of the shaft.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 3600.0,
		Cost = 44.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "walnut",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Small_Table"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Better-finished stand intended to support a candlestick or small lamp.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightWatchSignalBasket() => new()
	{
		Metadata = new("medieval_light_watch_signal_basket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:10037", []),
		Noun = "beacon",
		ShortDescription = "a watch signal basket",
		LongDescription = null,
		FullDescription = "This watch signal basket is a medium-sized, workmanlike beacon worked from wrought iron. Heat marks, soot-darkened edges, and a steady base make its use around flame immediately visible. Soot-darkened points and heat marks show the places most exposed to flame. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 3800.0,
		Cost = 26.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Torches"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"SignalFire"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Metal basket for a bright warning or signalling flame on a tower, wall, or hilltop.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightWillowYardTorch() => new()
	{
		Metadata = new("medieval_light_willow_yard_torch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:10066", []),
		Noun = "torch",
		ShortDescription = "a willow yard torch",
		LongDescription = null,
		FullDescription = "This willow yard torch is a small, workmanlike torch built from willow boards. A straight handle is wrapped near the head with fuel-soaked binding. The burning end is darker and bulkier than the hand grip. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 520.0,
		Cost = 3.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "willow",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Torches"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Torch_1Hour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Light torch for yard work, stables, or brief errands between buildings.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightWorkshopLantern() => new()
	{
		Metadata = new("medieval_light_workshop_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:10095", []),
		Noun = "lantern",
		ShortDescription = "a workshop lantern",
		LongDescription = null,
		FullDescription = "A sheet of polished tin curves round the back of this iron lantern. The front has a broad window behind two narrow bars, with the wick set just below its middle. A heavy loop swivels on the flat top.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 1600.0,
		Cost = 30.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Rugged lantern for benches, sheds, and workshops where the flame needs protection.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightWroughtIronOilLantern() => new()
	{
		Metadata = new("medieval_light_wrought_iron_oil_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:10124", []),
		Noun = "lantern",
		ShortDescription = "a wrought-iron oil lantern",
		LongDescription = null,
		FullDescription = "The black iron frame has broad corner posts linked by small riveted straps. Narrow vents ring the cap beneath a stout handle. A small brass fitting stands out against the dark metal at the base of the lamp.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 1350.0,
		Cost = 26.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Lamps"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Lantern"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Sturdy lantern frame with a protected reservoir, handle, and darkened ironwork.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightWroughtIronWallSconce() => new()
	{
		Metadata = new("medieval_light_wrought_iron_wall_sconce", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:10153", []),
		Noun = "sconce",
		ShortDescription = "a wrought-iron wall sconce",
		LongDescription = null,
		FullDescription = "This wrought-iron wall sconce is a small, workmanlike sconce worked from wrought iron. A metal socket projects from the front face, with soot gathered above the cup. The fixing plate is worn around its holes. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 850.0,
		Cost = 18.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Household Goods / Standard Wares"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"Container_Wall_Shelf"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Wall sconce with a small support shelf or cup for a candle or lamp; it does not produce light by itself.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalHeatNorthernWinterBrazier() => new()
	{
		Metadata = new("medieval_heat_northern_winter_brazier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:10182", []),
		Noun = "brazier",
		ShortDescription = "a winter iron brazier",
		LongDescription = null,
		FullDescription = "This winter iron brazier is a large, workmanlike brazier worked from wrought iron. A vented fuel bowl holds the fuel bed, with heat-darkened marks around the rim. The base is raised slightly to keep heat off the floor beneath. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Standard,
		WeightInGrams = 9800.0,
		Cost = 62.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Functions / Household Items / Household Heating",
				"Market / Domestic Heating / Combustion Heating"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal",
				"PreIndustrial_Brazier"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Large blackened brazier suited to cold chambers, workshops, and guardrooms.",
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalLightNorthernBirchSplintTorch() => new()
	{
		Metadata = new("medieval_light_northern_birch_splint_torch", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalFurniture.cs:10211", []),
		Noun = "torch",
		ShortDescription = "a birch splint torch",
		LongDescription = null,
		FullDescription = "This birch splint torch is a small, workmanlike torch built from birch boards. A straight handle is wrapped near the head with fuel-soaked binding. The burning end is darker and bulkier than the hand grip. Soot, scorch marks, and darkened handling points show where flame and heat have touched it.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 390.0,
		Cost = 3.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "birch",
		Tags = [
				"Functions / Household Items / Household Lighting",
				"Market / Lighting / Torches"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Torch_1Hour"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Fast-lighting splint torch for short outdoor or outbuilding use.",
		AllowLegacyShortDescriptionMatch = true,
	};
}
