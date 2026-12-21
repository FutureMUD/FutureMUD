#nullable enable

using MudSharp.RPG.Checks;
using MudSharp.RPG.Knowledge;

namespace DatabaseSeeder.Seeders;

public static partial class CatalogueRecipeGates
{
	// A world may already have taught either of these knowledges. Keep its identity
	// and entry level while binding each recipe to the trade that does the work.
	private static CatalogueKnowledgeRecipeGate MedievalFinishing(string trade) =>
		new(trade, 10, "Medieval Residual Stock Crafting", "Crafting", "Residual Stock",
			"Practical medieval residual stock work.",
			"This knowledge supports the documented medieval residual stock catalogue through material-based workshop crafts.",
			1, Difficulty.Normal, Difficulty.Normal, LearnableType.LearnableAtSkillUp | LearnableType.LearnableFromTeacher);

	private static CatalogueKnowledgeRecipeGate RenaissanceFinishing(string trade, string subtype = "General craftwork") =>
		new(trade, 15, "Renaissance Finished Item Crafting", "Crafting", subtype,
			"Artisan Workshop Practice",
			"The finishing work of an artisan, from joining a chest or binding a ledger to dressing a hide, lining a garment or fitting a vessel with its lid.",
			1, Difficulty.Normal, Difficulty.Normal, LearnableType.LearnableAtSkillUp | LearnableType.LearnableFromTeacher);

	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingApothecary10 = MedievalFinishing("Apothecary");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingArmourcrafting10 = MedievalFinishing("Armourcrafting");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingBaking10 = MedievalFinishing("Baking");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingBasketry10 = MedievalFinishing("Basketry");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingBlacksmithing10 = MedievalFinishing("Blacksmithing");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingBowmaking10 = MedievalFinishing("Bowmaking");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingCarpentry10 = MedievalFinishing("Carpentry");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingCobbling10 = MedievalFinishing("Cobbling");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingCooking10 = MedievalFinishing("Cooking");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingCoopering10 = MedievalFinishing("Coopering");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingFletching10 = MedievalFinishing("Fletching");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingGemcraft10 = MedievalFinishing("Gemcraft");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingGlassblowing10 = MedievalFinishing("Glassblowing");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingGlassworking10 = MedievalFinishing("Glassworking");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingLacquerwork10 = MedievalFinishing("Lacquerwork");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingLeathermaking10 = MedievalFinishing("Leathermaking");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingLocksmithing10 = MedievalFinishing("Locksmithing");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingMasonry10 = MedievalFinishing("Masonry");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingMilling10 = MedievalFinishing("Milling");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingPainting10 = MedievalFinishing("Painting");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingPottery10 = MedievalFinishing("Pottery");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingRopemaking10 = MedievalFinishing("Ropemaking");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingScribing10 = MedievalFinishing("Scribing");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingScrimshawing10 = MedievalFinishing("Scrimshawing");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingSilversmithing10 = MedievalFinishing("Silversmithing");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingTailoring10 = MedievalFinishing("Tailoring");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingWeaponcrafting10 = MedievalFinishing("Weaponcrafting");
	public static readonly CatalogueRecipeGate MedievalResidualStockCraftingWeaving10 = MedievalFinishing("Weaving");

	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingApothecary15 = RenaissanceFinishing("Apothecary", "Medical and repair");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingArmourcrafting15 = RenaissanceFinishing("Armourcrafting");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingBasketry15 = RenaissanceFinishing("Basketry");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingBlacksmithing15 = RenaissanceFinishing("Blacksmithing", "Metalwork");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingBookbinding15 = RenaissanceFinishing("Bookbinding", "Writing and administration");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingBowmaking15 = RenaissanceFinishing("Bowmaking");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingCarpentry15 = RenaissanceFinishing("Carpentry", "Carpentry and joinery");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingCobbling15 = RenaissanceFinishing("Cobbling");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingCoopering15 = RenaissanceFinishing("Coopering");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingGemcraft15 = RenaissanceFinishing("Gemcraft");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingGlassworking15 = RenaissanceFinishing("Glassworking", "Ceramic and glass work");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingGunsmithing15 = RenaissanceFinishing("Gunsmithing");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingInstrumentMaking15 = RenaissanceFinishing("Instrument Making");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingLabouring15 = RenaissanceFinishing("Labouring");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingLacquerwork15 = RenaissanceFinishing("Lacquerwork");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingLeathermaking15 = RenaissanceFinishing("Leathermaking", "Textile and leather work");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingMasonry15 = RenaissanceFinishing("Masonry");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingPapermaking15 = RenaissanceFinishing("Papermaking");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingPottery15 = RenaissanceFinishing("Pottery");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingRopemaking15 = RenaissanceFinishing("Ropemaking");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingScrimshawing15 = RenaissanceFinishing("Scrimshawing");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingTailoring15 = RenaissanceFinishing("Tailoring", "Textile and leather work");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingWeaponcrafting15 = RenaissanceFinishing("Weaponcrafting");
	public static readonly CatalogueRecipeGate RenaissanceFinishedItemCraftingWeaving15 = RenaissanceFinishing("Weaving");
}
