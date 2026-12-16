#nullable enable

using MudSharp.GameItems;

namespace DatabaseSeeder.Seeders;

public static partial class Historical06Stock
{
	public static CatalogueItemDefinition MedievalWritingLyingPress() => new()
	{
		Metadata = new("medieval_writing_lying_press", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:6827", []),
		Noun = "press",
		ShortDescription = "a bookbinder's lying press",
		LongDescription = null,
		FullDescription = "This bookbinder's lying press is a wooden pressure tool for flattening sheets, gatherings, or newly made paper stock. The frame and boards are heavy and plain, built to squeeze evenly rather than decorate a room. It is used where wet or newly assembled writing materials need to dry flat.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Good,
		WeightInGrams = 11500.0,
		Cost = 70.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Market / Professional Tools / Standard Tools",
				"Functions / Tools / Bookbinding Tools / Lying Press"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingBookPress() => new()
	{
		Metadata = new("medieval_writing_book_press", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:6854", []),
		Noun = "press",
		ShortDescription = "a wooden book press",
		LongDescription = null,
		FullDescription = "This wooden book press is a wooden pressure tool for flattening sheets, gatherings, or newly made paper stock. The frame and boards are heavy and plain, built to squeeze evenly rather than decorate a room. It is used where wet or newly assembled writing materials need to dry flat.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Good,
		WeightInGrams = 18000.0,
		Cost = 110.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Market / Professional Tools / Standard Tools",
				"Functions / Tools / Bookbinding Tools / Book Press"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingBookPlough() => new()
	{
		Metadata = new("medieval_writing_book_plough", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:6881", []),
		Noun = "plough",
		ShortDescription = "a bookbinder's plough",
		LongDescription = null,
		FullDescription = "This bookbinder's plough is a bookbinder's trimming tool guided against a press-held book block. The body is wooden with a cutting element set to shave the page edges gradually and evenly. It is used to square and neaten a bound manuscript's fore edge.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 3200.0,
		Cost = 48.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Market / Professional Tools / Standard Tools",
				"Functions / Tools / Bookbinding Tools / Book Plough"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingScrollRollerRod() => new()
	{
		Metadata = new("medieval_writing_scroll_roller_rod", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:6908", []),
		Noun = "rod",
		ShortDescription = "a scroll roller rod",
		LongDescription = null,
		FullDescription = "This scroll roller rod is a scrollmaking aid used to finish, label, tie, or protect rolled documents. It is small, practical, and shaped for contact with paper, parchment, cord, or wrapper rather than heavy carpentry. It belongs with the final preparation of scrolls and rolls before storage or delivery.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 90.0,
		Cost = 4.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "cedar",
		Tags = [
				"Market / Professional Tools / Standard Tools",
				"Functions / Tools / Scrollmaking Tools / Scroll Roller Rod"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingScrollSmoothingStone() => new()
	{
		Metadata = new("medieval_writing_scroll_smoothing_stone", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:6935", []),
		Noun = "stone",
		ShortDescription = "a scroll smoothing stone",
		LongDescription = null,
		FullDescription = "This scroll smoothing stone is a scrollmaking aid used to finish, label, tie, or protect rolled documents. It is small, practical, and shaped for contact with paper, parchment, cord, or wrapper rather than heavy carpentry. It belongs with the final preparation of scrolls and rolls before storage or delivery.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 180.0,
		Cost = 3.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "stone",
		Tags = [
				"Market / Professional Tools / Standard Tools",
				"Functions / Tools / Scrollmaking Tools / Scroll Smoothing Stone"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingScrollEndKnob() => new()
	{
		Metadata = new("medieval_writing_scroll_end_knob", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:6962", []),
		Noun = "knob",
		ShortDescription = "a scroll end knob",
		LongDescription = null,
		FullDescription = "This scroll end knob is a scrollmaking aid used to finish, label, tie, or protect rolled documents. It is small, practical, and shaped for contact with paper, parchment, cord, or wrapper rather than heavy carpentry. It belongs with the final preparation of scrolls and rolls before storage or delivery.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 45.0,
		Cost = 3.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Market / Professional Tools / Standard Tools",
				"Functions / Tools / Scrollmaking Tools / Scroll End Knob"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingScrollTieRibbon() => new()
	{
		Metadata = new("medieval_writing_scroll_tie_ribbon", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:6989", []),
		Noun = "ribbon",
		ShortDescription = "a scroll tie ribbon",
		LongDescription = null,
		FullDescription = "This scroll tie ribbon is a scrollmaking aid used to finish, label, tie, or protect rolled documents. It is small, practical, and shaped for contact with paper, parchment, cord, or wrapper rather than heavy carpentry. It belongs with the final preparation of scrolls and rolls before storage or delivery.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 8.0,
		Cost = 0.6m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "linen",
		Tags = [
				"Market / Professional Tools / Standard Tools",
				"Functions / Tools / Scrollmaking Tools / Scroll Tie Ribbon"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingScrollSealCord() => new()
	{
		Metadata = new("medieval_writing_scroll_seal_cord", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7016", []),
		Noun = "cord",
		ShortDescription = "a scroll seal cord",
		LongDescription = null,
		FullDescription = "A pair of red linen threads winds round a thicker white core. The short ends are knotted off and the loose fibres spread into little fans.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 12.0,
		Cost = 1.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "linen",
		Tags = [
				"Market / Professional Tools / Standard Tools",
				"Functions / Tools / Scrollmaking Tools / Scroll Seal Cord"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingScrollLabelTab() => new()
	{
		Metadata = new("medieval_writing_scroll_label_tab", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7043", []),
		Noun = "tab",
		ShortDescription = "a scroll label tab",
		LongDescription = null,
		FullDescription = "This scroll label tab is a scrollmaking aid used to finish, label, tie, or protect rolled documents. It is small, practical, and shaped for contact with paper, parchment, cord, or wrapper rather than heavy carpentry. It belongs with the final preparation of scrolls and rolls before storage or delivery.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 4.0,
		Cost = 0.8m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "parchment",
		Tags = [
				"Market / Professional Tools / Standard Tools",
				"Functions / Tools / Scrollmaking Tools / Scroll Label Tab"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingBlockCarvingKnife() => new()
	{
		Metadata = new("medieval_writing_block_carving_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7070", []),
		Noun = "knife",
		ShortDescription = "a block carving knife",
		LongDescription = null,
		FullDescription = "This block carving knife is a small sharp tool for cutting lines into woodblock faces. The working edge is narrow and controlled, made for careful relief carving rather than heavy chopping. It belongs with block preparation, correction, and fine carving work before printing.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Standard,
		WeightInGrams = 85.0,
		Cost = 8.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Market / Professional Tools / Standard Tools",
				"Functions / Tools / Woodblock Printing Tools / Block Carving Knife"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingBlockClearingChisel() => new()
	{
		Metadata = new("medieval_writing_block_clearing_chisel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7097", []),
		Noun = "chisel",
		ShortDescription = "a block clearing chisel",
		LongDescription = null,
		FullDescription = "This block clearing chisel is a small sharp tool for cutting lines into woodblock faces. The working edge is narrow and controlled, made for careful relief carving rather than heavy chopping. It belongs with block preparation, correction, and fine carving work before printing.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Standard,
		WeightInGrams = 110.0,
		Cost = 8.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wrought iron",
		Tags = [
				"Market / Professional Tools / Standard Tools",
				"Functions / Tools / Woodblock Printing Tools / Block Clearing Chisel"
			],
		Components = [
				"Holdable",
				"Destroyable_HeavyMetal"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingWoodblockInkDauber() => new()
	{
		Metadata = new("medieval_writing_woodblock_ink_dauber", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7124", []),
		Noun = "dauber",
		ShortDescription = "a woodblock ink dauber",
		LongDescription = null,
		FullDescription = "This woodblock ink dauber is a tool or support good for East Asian copying and woodblock printing. Its form is practical, hand-sized, and intended for paper, ink, block faces, or drying sheets. It belongs in a manuscript-copying or block-printing workspace.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Standard,
		WeightInGrams = 120.0,
		Cost = 6.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bamboo",
		Tags = [
				"Market / Professional Tools / Standard Tools",
				"Functions / Tools / Woodblock Printing Tools / Ink Dauber"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingPaperDampeningBrush() => new()
	{
		Metadata = new("medieval_writing_paper_dampening_brush", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7151", []),
		Noun = "brush",
		ShortDescription = "a paper dampening brush",
		LongDescription = null,
		FullDescription = "This paper dampening brush is a broad brush for spreading ink across a carved block or copying surface. The bristles are wide and flexible, meant to cover raised areas without gouging the wood. It is a practical printing tool rather than a fine writing brush.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Standard,
		WeightInGrams = 140.0,
		Cost = 7.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bamboo",
		Tags = [
				"Market / Professional Tools / Standard Tools",
				"Functions / Tools / Woodblock Printing Tools / Paper Dampening Brush"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingPrintingPastePot() => new()
	{
		Metadata = new("medieval_writing_printing_paste_pot", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7178", []),
		Noun = "pot",
		ShortDescription = "a printing paste pot",
		LongDescription = null,
		FullDescription = "This printing paste pot is a tool or support good for East Asian copying and woodblock printing. Its form is practical, hand-sized, and intended for paper, ink, block faces, or drying sheets. It belongs in a manuscript-copying or block-printing workspace.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Standard,
		WeightInGrams = 300.0,
		Cost = 8.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "ceramic",
		Tags = [
				"Market / Professional Tools / Standard Tools",
				"Functions / Tools / Woodblock Printing Tools / Paste Pot"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingPrintingBaren() => new()
	{
		Metadata = new("medieval_writing_printing_baren", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7205", []),
		Noun = "baren",
		ShortDescription = "a printing baren",
		LongDescription = null,
		FullDescription = "This printing baren is a hand rubbing pad used to press paper against an inked block. Its rounded face spreads pressure across the sheet without needing a heavy press. It belongs to brush-and-block printing, especially for small sheets and handscroll work.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Good,
		WeightInGrams = 90.0,
		Cost = 10.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bamboo",
		Tags = [
				"Market / Professional Tools / Standard Tools",
				"Functions / Tools / Woodblock Printing Tools / Printing Baren"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingImpressionSpoon() => new()
	{
		Metadata = new("medieval_writing_impression_spoon", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7232", []),
		Noun = "spoon",
		ShortDescription = "an impression spoon",
		LongDescription = null,
		FullDescription = "This impression spoon is a tool or support good for East Asian copying and woodblock printing. Its form is practical, hand-sized, and intended for paper, ink, block faces, or drying sheets. It belongs in a manuscript-copying or block-printing workspace.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 70.0,
		Cost = 5.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Market / Professional Tools / Standard Tools",
				"Functions / Tools / Woodblock Printing Tools / Impression Spoon"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingRegistrationPins() => new()
	{
		Metadata = new("medieval_writing_registration_pins", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7259", []),
		Noun = "pins",
		ShortDescription = "a set of registration pins",
		LongDescription = null,
		FullDescription = "This set of registration pins is a simple guide used to align sheets, blocks, or repeated impressions. Its straight edges and marked positions help keep paper from drifting while copies are made. It supports more consistent woodblock printing and repeated document work.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 35.0,
		Cost = 4.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bamboo",
		Tags = [
				"Market / Professional Tools / Standard Tools",
				"Functions / Tools / Woodblock Printing Tools / Registration Pin"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingBlankWoodblock() => new()
	{
		Metadata = new("medieval_writing_blank_woodblock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7286", []),
		Noun = "block",
		ShortDescription = "a blank printing woodblock",
		LongDescription = null,
		FullDescription = "This blank printing woodblock is a smooth piece of wood left ready for carving into a printing surface. The grain is even enough for fine knife work, and the face has been planed flat before cutting begins. It is an unfinished but useful stock piece for block printing.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 1500.0,
		Cost = 12.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Tools / Woodblock Printing Tools",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingCarvedTextBlock() => new()
	{
		Metadata = new("medieval_writing_carved_text_block", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7313", []),
		Noun = "block",
		ShortDescription = "a carved text woodblock",
		LongDescription = null,
		FullDescription = "This carved text woodblock is a flat wooden block prepared for relief printing. The face is smooth and even, with the working surface meant to carry carved text, lines, or image areas. It belongs to woodblock copying, where ink is applied to the raised design and transferred to paper.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 1600.0,
		Cost = 28.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Tools / Woodblock Printing Tools",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingSutraPrintingBlock() => new()
	{
		Metadata = new("medieval_writing_sutra_printing_block", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7340", []),
		Noun = "block",
		ShortDescription = "a sutra printing block",
		LongDescription = null,
		FullDescription = "This sutra printing block is a flat wooden block prepared for relief printing. The face is smooth and even, with the working surface meant to carry carved text, lines, or image areas. It belongs to woodblock copying, where ink is applied to the raised design and transferred to paper.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 1700.0,
		Cost = 36.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Tools / Woodblock Printing Tools",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingBambooPrintingBoard() => new()
	{
		Metadata = new("medieval_writing_bamboo_printing_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7367", []),
		Noun = "board",
		ShortDescription = "a bamboo printing board",
		LongDescription = null,
		FullDescription = "This bamboo printing board is a tool or support good for East Asian copying and woodblock printing. Its form is practical, hand-sized, and intended for paper, ink, block faces, or drying sheets. It belongs in a manuscript-copying or block-printing workspace.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 980.0,
		Cost = 16.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bamboo",
		Tags = [
				"Functions / Tools / Woodblock Printing Tools",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingWoodblockProofSheet() => new()
	{
		Metadata = new("medieval_writing_woodblock_proof_sheet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7394", []),
		Noun = "sheet",
		ShortDescription = "a woodblock proof sheet",
		LongDescription = null,
		FullDescription = "A faint rectangle is pressed into the fibres of the paper. The grain of a wooden block shows through the smudges along one side of the impression.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 4.0,
		Cost = 2.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "paper",
		Tags = [
				"Functions / Tools / Woodblock Printing Tools",
				"Market / Professional Tools / Standard Tools",
				"Functions / Writing Goods",
				"Materials / Writing Product",
				"Market / Writing Materials / Paper"
			],
		Components = [
				"Holdable",
				"Destroyable_Paper"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingPrintingPaperStack() => new()
	{
		Metadata = new("medieval_writing_printing_paper_stack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7424", []),
		Noun = "stack",
		ShortDescription = "a stack of printing paper",
		LongDescription = null,
		FullDescription = "This stack of printing paper is a tool or support good for East Asian copying and woodblock printing. Its form is practical, hand-sized, and intended for paper, ink, block faces, or drying sheets. It belongs in a manuscript-copying or block-printing workspace.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 220.0,
		Cost = 24.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "paper",
		Tags = [
				"Functions / Tools / Woodblock Printing Tools",
				"Market / Professional Tools / Standard Tools",
				"Functions / Writing Goods",
				"Materials / Writing Product",
				"Market / Writing Materials / Paper"
			],
		Components = [
				"Holdable",
				"Destroyable_Paper",
				"Stack_Number"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingInkedPrintingPad() => new()
	{
		Metadata = new("medieval_writing_inked_printing_pad", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7455", []),
		Noun = "pad",
		ShortDescription = "an inked printing pad",
		LongDescription = null,
		FullDescription = "This inked printing pad is a tool or support good for East Asian copying and woodblock printing. Its form is practical, hand-sized, and intended for paper, ink, block faces, or drying sheets. It belongs in a manuscript-copying or block-printing workspace.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Standard,
		WeightInGrams = 180.0,
		Cost = 10.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "linen",
		Tags = [
				"Functions / Tools / Woodblock Printing Tools",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingBlockRubbingPad() => new()
	{
		Metadata = new("medieval_writing_block_rubbing_pad", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7482", []),
		Noun = "pad",
		ShortDescription = "a block rubbing pad",
		LongDescription = null,
		FullDescription = "This block rubbing pad is a tool or support good for East Asian copying and woodblock printing. Its form is practical, hand-sized, and intended for paper, ink, block faces, or drying sheets. It belongs in a manuscript-copying or block-printing workspace.",
		Size = SizeCategory.VerySmall,
		Quality = ItemQuality.Standard,
		WeightInGrams = 160.0,
		Cost = 8.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "linen",
		Tags = [
				"Functions / Tools / Woodblock Printing Tools",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingPrintRegistrationFrame() => new()
	{
		Metadata = new("medieval_writing_print_registration_frame", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7509", []),
		Noun = "frame",
		ShortDescription = "a print registration frame",
		LongDescription = null,
		FullDescription = "This print registration frame is a simple guide used to align sheets, blocks, or repeated impressions. Its straight edges and marked positions help keep paper from drifting while copies are made. It supports more consistent woodblock printing and repeated document work.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 1600.0,
		Cost = 24.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Tools / Woodblock Printing Tools",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingPrintDryingLine() => new()
	{
		Metadata = new("medieval_writing_print_drying_line", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7536", []),
		Noun = "line",
		ShortDescription = "a print drying line",
		LongDescription = null,
		FullDescription = "This print drying line is a light rack for holding freshly printed or brushed sheets while they dry. The supports keep paper separated so wet ink does not smear or transfer to the next leaf. It is useful in copying rooms, schools, and woodblock workshops.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 220.0,
		Cost = 6.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "hemp",
		Tags = [
				"Functions / Tools / Woodblock Printing Tools",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingScribesSlopedBoard() => new()
	{
		Metadata = new("medieval_writing_scribes_sloped_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7563", []),
		Noun = "board",
		ShortDescription = "a scribe's sloped board",
		LongDescription = null,
		FullDescription = "A shallow ledge along the bottom of the board is cut away in the middle. One side of the sloping face has a narrow channel stained dark with ink.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 2400.0,
		Cost = 30.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Writing_Desk_Surface"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingPortableLapDesk() => new()
	{
		Metadata = new("medieval_writing_portable_lap_desk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7593", []),
		Noun = "desk",
		ShortDescription = "a portable lap desk",
		LongDescription = null,
		FullDescription = "This portable lap desk provides a stable surface for books, tablets, or loose sheets. The wooden body is plain and work-worn, shaped to hold a page at a useful angle or keep it steady while writing. It belongs on a scholar's bench, clerk's table, school desk, or travelling scribe's setup.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 3200.0,
		Cost = 42.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Writing_Desk_Surface"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingDeskDrawers() => new()
	{
		Metadata = new("medieval_writing_desk_drawers", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7623", []),
		Noun = "desk",
		ShortDescription = "a small writing desk",
		LongDescription = null,
		FullDescription = "This small writing desk provides a stable surface for books, tablets, or loose sheets. The oak body is plain and work-worn, shaped to hold a page at a useful angle or keep it steady while writing. It belongs on a scholar's bench, clerk's table, school desk, or travelling scribe's setup.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Good,
		WeightInGrams = 12000.0,
		Cost = 85.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "oak",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Writing_Desk_Drawers"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingCopyistsBoard() => new()
	{
		Metadata = new("medieval_writing_copyists_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7653", []),
		Noun = "board",
		ShortDescription = "a copyist's writing board",
		LongDescription = null,
		FullDescription = "A thin strip of wood runs across the lower end of the gently sloping board. The edge nearest the writer has been rounded off along its whole length.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 2600.0,
		Cost = 28.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Writing_Desk_Surface"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingManuscriptRest() => new()
	{
		Metadata = new("medieval_writing_manuscript_rest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7683", []),
		Noun = "rest",
		ShortDescription = "a small manuscript rest",
		LongDescription = null,
		FullDescription = "This small manuscript rest provides a stable surface for books, tablets, or loose sheets. The wooden body is plain and work-worn, shaped to hold a page at a useful angle or keep it steady while writing. It belongs on a scholar's bench, clerk's table, school desk, or travelling scribe's setup.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 1400.0,
		Cost = 22.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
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
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingPortableBookStand() => new()
	{
		Metadata = new("medieval_writing_portable_book_stand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7713", []),
		Noun = "stand",
		ShortDescription = "a portable book stand",
		LongDescription = null,
		FullDescription = "This portable book stand provides a stable surface for books, tablets, or loose sheets. The wooden body is plain and work-worn, shaped to hold a page at a useful angle or keep it steady while writing. It belongs on a scholar's bench, clerk's table, school desk, or travelling scribe's setup.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 2200.0,
		Cost = 32.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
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
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingAccountTableBoard() => new()
	{
		Metadata = new("medieval_writing_account_table_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7743", []),
		Noun = "board",
		ShortDescription = "an account table board",
		LongDescription = null,
		FullDescription = "A broad board of pale wood lies flat on four little feet. Faint lines divide the top into long lanes with a narrower space across one end.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 1600.0,
		Cost = 20.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Writing Surface",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Medieval_Practice_Board_Surface"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingSchoolTabletRack() => new()
	{
		Metadata = new("medieval_writing_school_tablet_rack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7773", []),
		Noun = "rack",
		ShortDescription = "a school tablet rack",
		LongDescription = null,
		FullDescription = "A row of short upright dividers rises from a broad wooden base. Two rails at the back keep the slots between them open to the light.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Standard,
		WeightInGrams = 4200.0,
		Cost = 28.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Narrow_Shelves"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingNarrowArchiveTray() => new()
	{
		Metadata = new("medieval_writing_narrow_archive_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7803", []),
		Noun = "tray",
		ShortDescription = "a narrow archive tray",
		LongDescription = null,
		FullDescription = "This narrow archive tray is a shallow working tray sized for papers, seals, pens, or small document tools. Its raised edges keep small pieces from sliding away while leaving the contents visible and easy to sort. It is meant for desk work, archive sorting, sealing, or manuscript preparation.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 900.0,
		Cost = 16.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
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
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingScribeToolRoll() => new()
	{
		Metadata = new("medieval_writing_scribe_tool_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7833", []),
		Noun = "roll",
		ShortDescription = "a scribe's tool roll",
		LongDescription = null,
		FullDescription = "This scribe's tool roll is a flexible tool roll with spaces for small writing implements. The material folds around pens, knives, brushes, or other narrow tools and can be tied into a compact bundle. It suits a travelling scribe, calligrapher, clerk, or copyist who needs portable equipment.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 260.0,
		Cost = 16.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "leather",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Container_Document_Pouch"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingCalligrapherToolRoll() => new()
	{
		Metadata = new("medieval_writing_calligrapher_tool_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7863", []),
		Noun = "roll",
		ShortDescription = "a calligrapher's tool roll",
		LongDescription = null,
		FullDescription = "This calligrapher's tool roll is a flexible tool roll with spaces for small writing implements. The material folds around pens, knives, brushes, or other narrow tools and can be tied into a compact bundle. It suits a travelling scribe, calligrapher, clerk, or copyist who needs portable equipment.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 180.0,
		Cost = 34.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "silk",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Misc",
				"Container_Document_Pouch"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingCopyistKitBox() => new()
	{
		Metadata = new("medieval_writing_copyist_kit_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7893", []),
		Noun = "box",
		ShortDescription = "a copyist's kit box",
		LongDescription = null,
		FullDescription = "A cedar case opens on a row of narrow channels and a square well at one end. A pale pad of felt lines the underside of the lid.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 1100.0,
		Cost = 28.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "cedar",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Seal_Box"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingClerkWritingBox() => new()
	{
		Metadata = new("medieval_writing_clerk_writing_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7923", []),
		Noun = "box",
		ShortDescription = "a clerk's writing box",
		LongDescription = null,
		FullDescription = "This clerk's writing box is a compact storage box for writing tools, seals, ink goods, or manuscript supplies. Its interior is arranged for small working objects rather than general household storage, and the exterior is built for repeated handling. It belongs with clerks, copyists, messengers, and travelling scribes.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 3600.0,
		Cost = 52.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "oak",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Writing_Desk_Drawers"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingTravellingScribeBox() => new()
	{
		Metadata = new("medieval_writing_travelling_scribe_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7953", []),
		Noun = "box",
		ShortDescription = "a travelling scribe's box",
		LongDescription = null,
		FullDescription = "This travelling scribe's box is a compact storage box for writing tools, seals, ink goods, or manuscript supplies. Its interior is arranged for small working objects rather than general household storage, and the exterior is built for repeated handling. It belongs with clerks, copyists, messengers, and travelling scribes.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Good,
		WeightInGrams = 2900.0,
		Cost = 46.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "cedar",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Writing_Desk_Drawers"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingScholarsBookBoard() => new()
	{
		Metadata = new("medieval_writing_scholars_book_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:7983", []),
		Noun = "board",
		ShortDescription = "a scholar's book board",
		LongDescription = null,
		FullDescription = "Two narrow pegs stand out from a shelf at the foot of this sloping board. The surface between them is rubbed smooth in a wide arc.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 2100.0,
		Cost = 26.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Writing_Desk_Surface"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingStandingCopyBoard() => new()
	{
		Metadata = new("medieval_writing_standing_copy_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:8013", []),
		Noun = "board",
		ShortDescription = "a standing copy board",
		LongDescription = null,
		FullDescription = "Two uprights carry a broad board tilted back at a gentle angle. A ledge runs along its foot, edged with a strip of soft leather.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Standard,
		WeightInGrams = 5200.0,
		Cost = 45.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Writing_Desk_Surface"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingDocumentSortingTray() => new()
	{
		Metadata = new("medieval_writing_document_sorting_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:8043", []),
		Noun = "tray",
		ShortDescription = "a document sorting tray",
		LongDescription = null,
		FullDescription = "The front of a shallow wooden tray is left open between two low rails. A broad half-circle cut from the base leaves room for the fingers under a stack of sheets.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 800.0,
		Cost = 14.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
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
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingSealImpressionTray() => new()
	{
		Metadata = new("medieval_writing_seal_impression_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:8073", []),
		Noun = "tray",
		ShortDescription = "a seal impression tray",
		LongDescription = null,
		FullDescription = "A narrow rim of bronze turns up round a flat, heavy tray. Small, overlapping circles show in the dull green of the bottom, with a little wax caught between them.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Good,
		WeightInGrams = 850.0,
		Cost = 32.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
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
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingInkAndPenTray() => new()
	{
		Metadata = new("medieval_writing_ink_and_pen_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:8103", []),
		Noun = "tray",
		ShortDescription = "an ink and pen tray",
		LongDescription = null,
		FullDescription = "A little wooden rim surrounds a smooth bed darkened at one end by ink. Two shallow grooves run lengthwise along the other side of the tray.",
		Size = SizeCategory.Small,
		Quality = ItemQuality.Standard,
		WeightInGrams = 600.0,
		Cost = 12.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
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
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingSmallManuscriptShelf() => new()
	{
		Metadata = new("medieval_writing_small_manuscript_shelf", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:8133", []),
		Noun = "shelf",
		ShortDescription = "a small manuscript shelf",
		LongDescription = null,
		FullDescription = "This small manuscript shelf is a small portable storage support for manuscripts, scrolls, tablets, or document cases. The open structure keeps records upright or separated so they can be found quickly. It is suited to archive rooms, classrooms, scriptoria, or temporary workspaces.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Standard,
		WeightInGrams = 5200.0,
		Cost = 42.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Document_Bookcase_Shelves"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingPortableScrollRack() => new()
	{
		Metadata = new("medieval_writing_portable_scroll_rack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:8163", []),
		Noun = "rack",
		ShortDescription = "a portable scroll rack",
		LongDescription = null,
		FullDescription = "This portable scroll rack is a flexible tool roll with spaces for small writing implements. The material folds around pens, knives, brushes, or other narrow tools and can be tied into a compact bundle. It suits a travelling scribe, calligrapher, clerk, or copyist who needs portable equipment.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Standard,
		WeightInGrams = 4800.0,
		Cost = 38.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Document_Bookcase_Shelves"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingWaxTabletStand() => new()
	{
		Metadata = new("medieval_writing_wax_tablet_stand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:8193", []),
		Noun = "stand",
		ShortDescription = "a wax-tablet stand",
		LongDescription = null,
		FullDescription = "Two angled supports rise from the ends of a flat wooden base. Small lips jut out from the foot of each, with a strip of felt along the upper edge.",
		Size = SizeCategory.Normal,
		Quality = ItemQuality.Standard,
		WeightInGrams = 1200.0,
		Cost = 18.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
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
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition MedievalWritingLecternBoard() => new()
	{
		Metadata = new("medieval_writing_lectern_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.MedievalWriting.cs:8223", []),
		Noun = "board",
		ShortDescription = "a portable lectern board",
		LongDescription = null,
		FullDescription = "A thin board rests at an angle on a pair of folding supports. A ridge along the foot ends short of both corners, with a thumb's breadth to spare.",
		Size = SizeCategory.Large,
		Quality = ItemQuality.Good,
		WeightInGrams = 3600.0,
		Cost = 40.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "wood",
		Tags = [
				"Functions / Container",
				"Functions / Writing Goods",
				"Functions / Household Items / Household Wares",
				"Market / Professional Tools / Standard Tools"
			],
		Components = [
				"Holdable",
				"Destroyable_Furniture",
				"Container_Writing_Desk_Surface"
			],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = null,
		AllowLegacyShortDescriptionMatch = true,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryRing01() => new()
	{
		Metadata = new("preindustrial_jewellery_ring_01", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:15", []),
		Noun = "ring",
		ShortDescription = "a carnelian ring with paired shells",
		LongDescription = null,
		FullDescription = "At the crown of the band, a small oval of carnelian rises between two tapered shoulders. Shallow lines form two scallop shells lying lip to lip.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 20.0,
		Cost = 8.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "carnelian",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Rings", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Ring", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewellerySignetRing02() => new()
	{
		Metadata = new("preindustrial_jewellery_signet_ring_02", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:38", []),
		Noun = "ring",
		ShortDescription = "a lapis lazuli ring with bent rushes",
		LongDescription = null,
		FullDescription = "A broad face of deep blue lapis lazuli sits above a band worn smooth on the inside. The face bears a cluster of reeds bent sharply at their tips.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.VeryGood,
		WeightInGrams = 27.0,
		Cost = 17.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "lapis lazuli",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Rings", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Ring", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryPendant03() => new()
	{
		Metadata = new("preindustrial_jewellery_pendant_03", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:61", []),
		Noun = "pendant",
		ShortDescription = "a turquoise pendant with a rosette design",
		LongDescription = null,
		FullDescription = "A raised edge protects the turquoise face of the pendant where it rests against the chest. Against the smooth ground stands the outline of a rosette with six petals folded towards a central boss.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Good,
		WeightInGrams = 34.0,
		Cost = 26.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "turquoise",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Pendants", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Necklace", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryBeadNecklace04() => new()
	{
		Metadata = new("preindustrial_jewellery_bead_necklace_04", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:84", []),
		Noun = "necklace",
		ShortDescription = "a jade necklace with a chequered panel",
		LongDescription = null,
		FullDescription = "Small pieces of jade gather towards the middle of the necklace in a graduated row. The clearest detail is a double line of diamonds, every other one shaded.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 41.0,
		Cost = 35.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "jade",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Bead Strings", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Necklace", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryChainNecklace05() => new()
	{
		Metadata = new("preindustrial_jewellery_chain_necklace_05", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:107", []),
		Noun = "necklace",
		ShortDescription = "a quartz necklace with a triple braid",
		LongDescription = null,
		FullDescription = "Small pieces of milky quartz gather towards the middle of the necklace in a graduated row. The design shows a plait of three lines that pass under one another in turn.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.VeryGood,
		WeightInGrams = 48.0,
		Cost = 44.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "quartz",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Necklaces", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Necklace", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryBracelet06() => new()
	{
		Metadata = new("preindustrial_jewellery_bracelet_06", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:130", []),
		Noun = "bracelet",
		ShortDescription = "a faience bracelet with a fluted fan",
		LongDescription = null,
		FullDescription = "A thin border sets off the glazed faience on this narrow wrist band. The clearest detail is fine rays spreading like a fan from a single point.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Good,
		WeightInGrams = 55.0,
		Cost = 53.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "faience",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Bracelets", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Bracelet", "Destroyable_Glassware"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryArmlet07() => new()
	{
		Metadata = new("preindustrial_jewellery_armlet_07", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:153", []),
		Noun = "armlet",
		ShortDescription = "a pewter armlet with a leafy scroll",
		LongDescription = null,
		FullDescription = "A line of soft grey pewter settings traces the outer curve of the upper arm. The clearest detail is a stem curling back on itself beneath a lobed leaf.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 62.0,
		Cost = 62.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "pewter",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Armlets", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Armlet", "Destroyable_HeavyMetal"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryAnklet08() => new()
	{
		Metadata = new("preindustrial_jewellery_anklet_08", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:176", []),
		Noun = "anklet",
		ShortDescription = "a copper anklet with a rayed disc",
		LongDescription = null,
		FullDescription = "The red copper ornaments are spaced along a cord with a short braided tail. The clearest detail is a half sun rising above a fine straight line.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Poor,
		WeightInGrams = 69.0,
		Cost = 71.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "copper",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Anklets", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Anklet", "Destroyable_HeavyMetal"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryEarrings09() => new()
	{
		Metadata = new("preindustrial_jewellery_earrings_09", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:199", []),
		Noun = "earrings",
		ShortDescription = "a pair of bronze earrings with a wave border",
		LongDescription = null,
		FullDescription = "Each earring carries a small drop of bronze swinging from a fine loop. The surface bears a line of curling waves with dots of spray above them.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 76.0,
		Cost = 80.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Earrings", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Earrings", "Destroyable_HeavyMetal"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryBrooch10() => new()
	{
		Metadata = new("preindustrial_jewellery_brooch_10", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:222", []),
		Noun = "brooch",
		ShortDescription = "a silver brooch with interlaced loops",
		LongDescription = null,
		FullDescription = "A long pin crosses the hollow back of the silver brooch. The pattern resolves into a single line passing over and under itself to form an endless knot.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Good,
		WeightInGrams = 83.0,
		Cost = 89.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "silver",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Brooches", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Brooch", "Destroyable_HeavyMetal"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryPin11() => new()
	{
		Metadata = new("preindustrial_jewellery_pin_11", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:245", []),
		Noun = "pin",
		ShortDescription = "a gold pin with a floral spray",
		LongDescription = null,
		FullDescription = "The pin ends in a long, polished point beneath a gold head. The pattern resolves into a pair of flowers joined at their outermost petals.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Good,
		WeightInGrams = 90.0,
		Cost = 98.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "gold",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Pins", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Pin", "Destroyable_HeavyMetal"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryHairpin12() => new()
	{
		Metadata = new("preindustrial_jewellery_hairpin_12", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:268", []),
		Noun = "hairpin",
		ShortDescription = "a brass hairpin with an eight-pointed star",
		LongDescription = null,
		FullDescription = "A long tapering shank supports a delicate brass head. Fine lines trace an eight-pointed star with a hollow at its centre.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 20.0,
		Cost = 107.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "brass",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Hair Ornaments", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Hairpin", "Destroyable_HeavyMetal"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryCirclet13() => new()
	{
		Metadata = new("preindustrial_jewellery_circlet_13", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:291", []),
		Noun = "circlet",
		ShortDescription = "a glass circlet with a perched bird",
		LongDescription = null,
		FullDescription = "The circlet bears small glass ornaments at even intervals along the front. The central motif takes the form of a little bird perched at the fork of a twig.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.VeryGood,
		WeightInGrams = 27.0,
		Cost = 116.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "glass",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Circlets", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Circlet", "Destroyable_Glassware"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryDiadem14() => new()
	{
		Metadata = new("preindustrial_jewellery_diadem_14", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:314", []),
		Noun = "diadem",
		ShortDescription = "a bone diadem with a vine border",
		LongDescription = null,
		FullDescription = "The band of the diadem sweeps up into a row of pale bone settings. The face bears two vines growing in opposite directions from the same root.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Good,
		WeightInGrams = 34.0,
		Cost = 125.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bone",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Diadems", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Diadem", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryWaistChain15() => new()
	{
		Metadata = new("preindustrial_jewellery_waist_chain_15", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:337", []),
		Noun = "waist chain",
		ShortDescription = "a shell waist chain with stepped triangles",
		LongDescription = null,
		FullDescription = "A single piece of shell marks the clasp of a chain long enough to circle the waist. The central motif takes the form of a chain of stepped triangles within a narrow band.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 41.0,
		Cost = 134.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "shell",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Waist Chains", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Waist_Chain", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryBeltOrnament16() => new()
	{
		Metadata = new("preindustrial_jewellery_belt_ornament_16", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:360", []),
		Noun = "belt ornament",
		ShortDescription = "an ivory belt ornament with a cloud pattern",
		LongDescription = null,
		FullDescription = "A broad plate set with ivory has two slots for the belt to pass through. Against the smooth ground stands the outline of a cluster of round clouds trailing off into thin wisps.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Poor,
		WeightInGrams = 48.0,
		Cost = 143.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "ivory",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Belt Ornaments", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Belt_Ornament", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryBadge17() => new()
	{
		Metadata = new("preindustrial_jewellery_badge_17", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:383", []),
		Noun = "badge",
		ShortDescription = "a pearl badge with a fan of shells",
		LongDescription = null,
		FullDescription = "A narrow, raised frame encloses the pearl centre of the badge. A narrow border frames two scallop shells lying lip to lip.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 55.0,
		Cost = 152.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "pearl",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Badges", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Badge", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryTempleRing18() => new()
	{
		Metadata = new("preindustrial_jewellery_temple_ring_18", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:406", []),
		Noun = "temple ring",
		ShortDescription = "an amber temple ring with bent rushes",
		LongDescription = null,
		FullDescription = "The curve of this slender hoop broadens around an amber setting just above the cheek. Shallow lines form a cluster of reeds bent sharply at their tips.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Good,
		WeightInGrams = 62.0,
		Cost = 8.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "amber",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Temple Rings", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Temple_Rings", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryTorc19() => new()
	{
		Metadata = new("preindustrial_jewellery_torc_19", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:429", []),
		Noun = "torc",
		ShortDescription = "a coral torc with a petalled roundel",
		LongDescription = null,
		FullDescription = "The ends of the stiff collar curve upwards around pieces of rose-red coral. The design shows a rosette with six petals folded towards a central boss.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Good,
		WeightInGrams = 69.0,
		Cost = 17.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "coral",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Torcs", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Torc", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryWreath20() => new()
	{
		Metadata = new("preindustrial_jewellery_wreath_20", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:452", []),
		Noun = "wreath",
		ShortDescription = "a garnet wreath with chequered lozenges",
		LongDescription = null,
		FullDescription = "Fine ties at the back draw the ends of the garnet wreath together. A band of tiny dots frames a chequerboard with a small dot in each dark square.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 76.0,
		Cost = 26.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "garnet",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Wreaths", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Wreath", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryRing21() => new()
	{
		Metadata = new("preindustrial_jewellery_ring_21", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:475", []),
		Noun = "ring",
		ShortDescription = "an agate ring with a two-strand braid",
		LongDescription = null,
		FullDescription = "At the crown of the band, a small oval of banded agate rises between two tapered shoulders. The surface bears two strands winding together around an unbroken centre line.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.VeryGood,
		WeightInGrams = 83.0,
		Cost = 35.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "agate",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Rings", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Ring", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewellerySignetRing22() => new()
	{
		Metadata = new("preindustrial_jewellery_signet_ring_22", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:498", []),
		Noun = "ring",
		ShortDescription = "a carnelian ring with a fan of rays",
		LongDescription = null,
		FullDescription = "A broad face of carnelian sits above a band worn smooth on the inside. The face bears fine rays spreading like a fan from a single point.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Good,
		WeightInGrams = 90.0,
		Cost = 44.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "carnelian",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Rings", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Ring", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryPendant23() => new()
	{
		Metadata = new("preindustrial_jewellery_pendant_23", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:521", []),
		Noun = "pendant",
		ShortDescription = "a lapis lazuli pendant with turned leaves",
		LongDescription = null,
		FullDescription = "The pendant tapers from a thick curve of lapis lazuli to a narrow pierced neck. A narrow border frames a stem curling back on itself beneath a lobed leaf.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 20.0,
		Cost = 53.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "lapis lazuli",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Pendants", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Necklace", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryBeadNecklace24() => new()
	{
		Metadata = new("preindustrial_jewellery_bead_necklace_24", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:544", []),
		Noun = "necklace",
		ShortDescription = "a turquoise necklace with a sunburst",
		LongDescription = null,
		FullDescription = "Small pieces of blue-green turquoise gather towards the middle of the necklace in a graduated row. The surface bears a round sun with long tapering rays.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Poor,
		WeightInGrams = 27.0,
		Cost = 62.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "turquoise",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Bead Strings", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Necklace", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryChainNecklace25() => new()
	{
		Metadata = new("preindustrial_jewellery_chain_necklace_25", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:567", []),
		Noun = "necklace",
		ShortDescription = "a jade necklace with a curling wave",
		LongDescription = null,
		FullDescription = "A fine strand loops back on itself to carry a row of mottled green jade ornaments. The pattern resolves into a line of curling waves with dots of spray above them.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 34.0,
		Cost = 71.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "jade",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Necklaces", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Necklace", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryBracelet26() => new()
	{
		Metadata = new("preindustrial_jewellery_bracelet_26", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:590", []),
		Noun = "bracelet",
		ShortDescription = "a quartz bracelet with a knotted band",
		LongDescription = null,
		FullDescription = "A row of small quartz pieces follows the bend of the wrist. A narrow border frames a knot with four open loops and a tightly crossed centre.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Good,
		WeightInGrams = 41.0,
		Cost = 80.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "quartz",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Bracelets", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Bracelet", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryArmlet27() => new()
	{
		Metadata = new("preindustrial_jewellery_armlet_27", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:613", []),
		Noun = "armlet",
		ShortDescription = "a faience armlet with a floral spray",
		LongDescription = null,
		FullDescription = "Two slender bands of the armlet meet at a single faience ornament. A band of tiny dots frames a pair of flowers joined at their outermost petals.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Good,
		WeightInGrams = 48.0,
		Cost = 89.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "faience",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Armlets", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Armlet", "Destroyable_Glassware"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryAnklet28() => new()
	{
		Metadata = new("preindustrial_jewellery_anklet_28", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:636", []),
		Noun = "anklet",
		ShortDescription = "a pewter anklet with paired stars",
		LongDescription = null,
		FullDescription = "The soft grey pewter ornaments are spaced along a cord with a short braided tail. The pattern resolves into two stars joined at the tips of their longest points.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 55.0,
		Cost = 98.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "pewter",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Anklets", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Anklet", "Destroyable_HeavyMetal"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryEarrings29() => new()
	{
		Metadata = new("preindustrial_jewellery_earrings_29", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:659", []),
		Noun = "earrings",
		ShortDescription = "a pair of copper earrings with a bird motif",
		LongDescription = null,
		FullDescription = "Each earring carries a small drop of red copper swinging from a fine loop. Set into the design is the outline of the outline of a bird in flight with its tail spread wide.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.VeryGood,
		WeightInGrams = 62.0,
		Cost = 107.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "copper",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Earrings", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Earrings", "Destroyable_HeavyMetal"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryBrooch30() => new()
	{
		Metadata = new("preindustrial_jewellery_brooch_30", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:682", []),
		Noun = "brooch",
		ShortDescription = "a bronze brooch with a trailing vine",
		LongDescription = null,
		FullDescription = "The rounded face of brown bronze sits slightly off centre above a sturdy pin. The pattern resolves into a looping stem heavy with bunches of small berries.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Good,
		WeightInGrams = 69.0,
		Cost = 116.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bronze",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Brooches", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Brooch", "Destroyable_HeavyMetal"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryPin31() => new()
	{
		Metadata = new("preindustrial_jewellery_pin_31", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:705", []),
		Noun = "pin",
		ShortDescription = "a silver pin with nested diamonds",
		LongDescription = null,
		FullDescription = "A fine collar supports the silver head just above the smooth shank. The pattern resolves into a set of nested diamonds enclosing a single dot.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 76.0,
		Cost = 125.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "silver",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Pins", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Pin", "Destroyable_HeavyMetal"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryHairpin32() => new()
	{
		Metadata = new("preindustrial_jewellery_hairpin_32", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:728", []),
		Noun = "hairpin",
		ShortDescription = "a gold hairpin with rolling clouds",
		LongDescription = null,
		FullDescription = "A rounded piece of gold caps the smooth point of the hairpin's handle. A band of tiny dots frames a bank of overlapping cloud shapes outlined in fine lines.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Poor,
		WeightInGrams = 83.0,
		Cost = 134.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "gold",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Hair Ornaments", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Hairpin", "Destroyable_HeavyMetal"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryCirclet33() => new()
	{
		Metadata = new("preindustrial_jewellery_circlet_33", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:751", []),
		Noun = "circlet",
		ShortDescription = "a brass circlet with a scallop",
		LongDescription = null,
		FullDescription = "A narrow band rises to a low point over a piece of brass at the brow. Shallow lines form a fan of fine ribs spreading from the foot of a scallop.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 90.0,
		Cost = 143.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "brass",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Circlets", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Circlet", "Destroyable_HeavyMetal"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryDiadem34() => new()
	{
		Metadata = new("preindustrial_jewellery_diadem_34", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:774", []),
		Noun = "diadem",
		ShortDescription = "a glass diadem with a reed border",
		LongDescription = null,
		FullDescription = "The band of the diadem sweeps up into a row of glass settings. Shallow lines form a reed bed with seed heads drooping to one side.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Good,
		WeightInGrams = 20.0,
		Cost = 152.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "glass",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Diadems", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Diadem", "Destroyable_Glassware"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryWaistChain35() => new()
	{
		Metadata = new("preindustrial_jewellery_waist_chain_35", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:797", []),
		Noun = "waist chain",
		ShortDescription = "a bone waist chain with a rosette design",
		LongDescription = null,
		FullDescription = "Short links join a row of bone ornaments in a long, flexible chain. The clearest detail is a little rosette made up of alternating long and short petals.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Good,
		WeightInGrams = 27.0,
		Cost = 8.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "bone",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Waist Chains", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Waist_Chain", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryBeltOrnament36() => new()
	{
		Metadata = new("preindustrial_jewellery_belt_ornament_36", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:820", []),
		Noun = "belt ornament",
		ShortDescription = "a shell belt ornament with a chequerboard",
		LongDescription = null,
		FullDescription = "The shell ornament curves gently to follow the waist. A narrow border frames a double line of diamonds, every other one shaded.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 34.0,
		Cost = 17.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "shell",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Belt Ornaments", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Belt_Ornament", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryBadge37() => new()
	{
		Metadata = new("preindustrial_jewellery_badge_37", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:843", []),
		Noun = "badge",
		ShortDescription = "an ivory badge with a two-strand braid",
		LongDescription = null,
		FullDescription = "The badge has a slightly convex face set with creamy ivory and a neatly folded pin behind it. A narrow border frames two strands winding together around an unbroken centre line.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.VeryGood,
		WeightInGrams = 41.0,
		Cost = 26.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "ivory",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Badges", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Badge", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryTempleRing38() => new()
	{
		Metadata = new("preindustrial_jewellery_temple_ring_38", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:866", []),
		Noun = "temple ring",
		ShortDescription = "a pearl temple ring with a wheel of spokes",
		LongDescription = null,
		FullDescription = "The curve of this slender hoop broadens around a creamy pearl setting just above the cheek. Set into the design is the outline of a circle of straight spokes around a hollow centre.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Good,
		WeightInGrams = 48.0,
		Cost = 35.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "pearl",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Temple Rings", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Temple_Rings", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryTorc39() => new()
	{
		Metadata = new("preindustrial_jewellery_torc_39", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:889", []),
		Noun = "torc",
		ShortDescription = "an amber torc with turned leaves",
		LongDescription = null,
		FullDescription = "The torc is narrowest at the nape. Its tips swell into rounded knobs set with amber. A narrow border frames a pair of serrated leaves on a twisting stalk.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 55.0,
		Cost = 44.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "amber",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Torcs", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Torc", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryWreath40() => new()
	{
		Metadata = new("preindustrial_jewellery_wreath_40", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:912", []),
		Noun = "wreath",
		ShortDescription = "a coral wreath with a rayed disc",
		LongDescription = null,
		FullDescription = "Fine ties at the back draw the ends of the rose-red coral wreath together. Set into the design is the outline of the disc of the sun surrounded by short, curling flames.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Poor,
		WeightInGrams = 62.0,
		Cost = 53.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "coral",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Wreaths", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Wreath", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryRing41() => new()
	{
		Metadata = new("preindustrial_jewellery_ring_41", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:935", []),
		Noun = "ring",
		ShortDescription = "a garnet ring with breaking waves",
		LongDescription = null,
		FullDescription = "A low setting keeps the dark red garnet close to the curve of the finger. The clearest detail is a succession of waves breaking against a short upright line.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 69.0,
		Cost = 62.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "garnet",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Rings", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Ring", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewellerySignetRing42() => new()
	{
		Metadata = new("preindustrial_jewellery_signet_ring_42", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:958", []),
		Noun = "ring",
		ShortDescription = "an agate ring with a knotted band",
		LongDescription = null,
		FullDescription = "A broad face of banded agate sits above a band worn smooth on the inside. A band of tiny dots frames two broad loops threaded through a smaller one.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Excellent,
		WeightInGrams = 76.0,
		Cost = 71.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "agate",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Rings", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Ring", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryPendant43() => new()
	{
		Metadata = new("preindustrial_jewellery_pendant_43", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:981", []),
		Noun = "pendant",
		ShortDescription = "a carnelian pendant with a petalled flower",
		LongDescription = null,
		FullDescription = "A raised edge protects the deep orange carnelian face of the pendant where it rests against the chest. A band of tiny dots frames a spray of blossoms opening on a crooked stem.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Good,
		WeightInGrams = 83.0,
		Cost = 80.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "carnelian",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Pendants", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Necklace", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryBeadNecklace44() => new()
	{
		Metadata = new("preindustrial_jewellery_bead_necklace_44", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:1004", []),
		Noun = "necklace",
		ShortDescription = "a lapis lazuli necklace with paired stars",
		LongDescription = null,
		FullDescription = "The lapis lazuli drops lie close together, with just enough space between them to move. Shallow lines form two stars joined at the tips of their longest points.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 90.0,
		Cost = 89.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "lapis lazuli",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Bead Strings", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Necklace", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryChainNecklace45() => new()
	{
		Metadata = new("preindustrial_jewellery_chain_necklace_45", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:1027", []),
		Noun = "necklace",
		ShortDescription = "a turquoise necklace with a bird motif",
		LongDescription = null,
		FullDescription = "A fine strand loops back on itself to carry a row of turquoise ornaments. The surface bears a bird turning its head back towards its raised wing.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.VeryGood,
		WeightInGrams = 20.0,
		Cost = 98.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "turquoise",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Necklaces", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Necklace", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryBracelet46() => new()
	{
		Metadata = new("preindustrial_jewellery_bracelet_46", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:1050", []),
		Noun = "bracelet",
		ShortDescription = "a jade bracelet with a trailing vine",
		LongDescription = null,
		FullDescription = "A thin border sets off the jade on this narrow wrist band. Against the smooth ground stands the outline of two vines growing in opposite directions from the same root.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Good,
		WeightInGrams = 27.0,
		Cost = 107.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "jade",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Bracelets", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Bracelet", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryArmlet47() => new()
	{
		Metadata = new("preindustrial_jewellery_armlet_47", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:1073", []),
		Noun = "armlet",
		ShortDescription = "a quartz armlet with a diamond panel",
		LongDescription = null,
		FullDescription = "Two slender bands of the armlet meet at a single milky quartz ornament. A narrow border frames a row of lozenges joined point to point.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 34.0,
		Cost = 116.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "quartz",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Armlets", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Armlet", "Destroyable_Misc"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryAnklet48() => new()
	{
		Metadata = new("preindustrial_jewellery_anklet_48", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:1096", []),
		Noun = "anklet",
		ShortDescription = "a faience anklet with a cloud pattern",
		LongDescription = null,
		FullDescription = "A line of faience beads hangs loosely around the ankle. Set into the design is the outline of a single cloud curling into a hook at either end.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Poor,
		WeightInGrams = 41.0,
		Cost = 125.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "faience",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Anklets", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Anklet", "Destroyable_Glassware"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryEarrings49() => new()
	{
		Metadata = new("preindustrial_jewellery_earrings_49", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:1119", []),
		Noun = "earrings",
		ShortDescription = "a pair of pewter earrings with a scallop",
		LongDescription = null,
		FullDescription = "The pewter ornaments hang freely below the ear on short, delicate links. The clearest detail is two scallop shells lying lip to lip.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Standard,
		WeightInGrams = 48.0,
		Cost = 134.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "pewter",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Earrings", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Earrings", "Destroyable_HeavyMetal"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};

	public static CatalogueItemDefinition PreindustrialJewelleryBrooch50() => new()
	{
		Metadata = new("preindustrial_jewellery_brooch_50", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, CatalogueReadiness.ProductionReady, "DatabaseSeeder/Seeders/ItemSeeder/ItemSeeder.PreIndustrialBaseline.JewelleryDoors.Generated.cs:1142", []),
		Noun = "brooch",
		ShortDescription = "a copper brooch with a rush pattern",
		LongDescription = null,
		FullDescription = "A narrow rim holds the copper face above the folded catch of the brooch. A band of tiny dots frames a sheaf of reeds tied twice across the stems.",
		Size = SizeCategory.Tiny,
		Quality = ItemQuality.Good,
		WeightInGrams = 55.0,
		Cost = 143.0m,
		Skinnable = true,
		HiddenFromPlayers = false,
		Material = "copper",
		Tags = ["Era / Pre-Industrial Era", "Functions / Worn Items / Jewellery", "Functions / Worn Items / Jewellery / Brooches", "Market / Jewellery / Standard Jewellery"],
		Components = ["Holdable", "Wear_Brooch", "Destroyable_HeavyMetal"],
		MorphToStableReference = null,
		MorphEmote = null,
		MorphSeconds = null,
		DestroyedItemStableReference = null,
		BuilderNotes = "Pre-industrial personal adornment catalogue; culture admission cross-cultural; availability Antiquity / Medieval / Renaissance / Early Modern. Description is form-led and makes no unsupported devotional or mechanical claim.",
		AllowLegacyShortDescriptionMatch = false,
	};
}
