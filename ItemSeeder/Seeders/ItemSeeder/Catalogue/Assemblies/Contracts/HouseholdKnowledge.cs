#nullable enable

using MudSharp.RPG.Checks;
using MudSharp.RPG.Knowledge;

namespace DatabaseSeeder.Seeders;

public static partial class CatalogueRecipeGates
{
	public static readonly CatalogueRecipeGate BreadAndPastryBaking10 = new CatalogueKnowledgeRecipeGate("Baking", 10, "Bread and Pastry", "Crafting", "Cookery", "Bread and Pastry", "Preparing dough, shaping loaves and baking bread and pastry.", 1, Difficulty.Normal, Difficulty.Normal, LearnableType.LearnableAtSkillUp | LearnableType.LearnableFromTeacher);
	public static readonly CatalogueRecipeGate BreadAndPastryBaking20 = new CatalogueKnowledgeRecipeGate("Baking", 20, "Bread and Pastry", "Crafting", "Cookery", "Bread and Pastry", "Preparing dough, shaping loaves and baking bread and pastry.", 1, Difficulty.Normal, Difficulty.Normal, LearnableType.LearnableAtSkillUp | LearnableType.LearnableFromTeacher);
	public static readonly CatalogueRecipeGate DairyWorkCooking10 = new CatalogueKnowledgeRecipeGate("Cooking", 10, "Dairy Work", "Crafting", "Cookery", "Dairy Work", "Working milk and curds into drinks, soft cheeses and cream preparations.", 1, Difficulty.Normal, Difficulty.Normal, LearnableType.LearnableAtSkillUp | LearnableType.LearnableFromTeacher);
	public static readonly CatalogueRecipeGate DairyWorkCooking20 = new CatalogueKnowledgeRecipeGate("Cooking", 20, "Dairy Work", "Crafting", "Cookery", "Dairy Work", "Working milk and curds into drinks, soft cheeses and cream preparations.", 1, Difficulty.Normal, Difficulty.Normal, LearnableType.LearnableAtSkillUp | LearnableType.LearnableFromTeacher);
	public static readonly CatalogueRecipeGate HarvestPreservesCooking10 = new CatalogueKnowledgeRecipeGate("Cooking", 10, "Harvest Preserves", "Crafting", "Cookery", "Harvest Preserves", "Drying produce, salting food and preparing fruit preserves.", 1, Difficulty.Normal, Difficulty.Normal, LearnableType.LearnableAtSkillUp | LearnableType.LearnableFromTeacher);
	public static readonly CatalogueRecipeGate HarvestPreservesCooking20 = new CatalogueKnowledgeRecipeGate("Cooking", 20, "Harvest Preserves", "Crafting", "Cookery", "Harvest Preserves", "Drying produce, salting food and preparing fruit preserves.", 1, Difficulty.Normal, Difficulty.Normal, LearnableType.LearnableAtSkillUp | LearnableType.LearnableFromTeacher);
	public static readonly CatalogueRecipeGate KitchenStaplesCooking10 = new CatalogueKnowledgeRecipeGate("Cooking", 10, "Kitchen Staples", "Crafting", "Cookery", "Kitchen Staples", "Preparing stocks, sauces, dressed vegetables and simple hot meals at a household hearth.", 1, Difficulty.Normal, Difficulty.Normal, LearnableType.LearnableAtSkillUp | LearnableType.LearnableFromTeacher);
	public static readonly CatalogueRecipeGate KitchenStaplesCooking20 = new CatalogueKnowledgeRecipeGate("Cooking", 20, "Kitchen Staples", "Crafting", "Cookery", "Kitchen Staples", "Preparing stocks, sauces, dressed vegetables and simple hot meals at a household hearth.", 1, Difficulty.Normal, Difficulty.Normal, LearnableType.LearnableAtSkillUp | LearnableType.LearnableFromTeacher);
}
