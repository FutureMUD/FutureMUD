#nullable enable

using System.Linq;
using System;
using System.Xml.Linq;
using DatabaseSeeder.Seeders;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PreIndustrialFoodCatalogueTests
{
	[TestMethod]
	public void PreparedFoodDefinition_ScalesUnspecifiedServingsAndPreservesMeasuredRecipe()
	{
		var food = ItemSeeder.PreIndustrialFoodItemsForTesting.First(x => x.Kind == FoodCatalogueKind.Prepared) with
		{
			Nutrition = FoodNutritionBand.Standard,
			Family = FoodCatalogueFamily.Soup,
			WeightInGrams = 200,
			Serving = null
		};
		static XElement Profile(PreIndustrialFoodItemCatalogueEntry entry) =>
			XElement.Parse(ItemSeeder.PreIndustrialPreparedFoodDefinitionForTesting(entry));
		var small = Profile(food);
		var large = Profile(food with { WeightInGrams = 400 });
		foreach (var name in new[] { "Water", "Thirst", "Satiation" })
		{
			Assert.IsTrue((double)small.Attribute(name)! > 0);
			Assert.AreEqual(2 * (double)small.Attribute(name)!, (double)large.Attribute(name)!, 1e-8);
		}

		var measured = Profile(food with { Serving = new(0.7, 0.09, -0.2, 0.004) });
		Assert.AreEqual(0.7, (double)measured.Attribute("Satiation")!);
		Assert.AreEqual(0.09, (double)measured.Attribute("Water")!);
		Assert.AreEqual(-0.2, (double)measured.Attribute("Thirst")!);
		Assert.AreEqual(0.004, (double)measured.Attribute("Alcohol")!);
		Assert.ThrowsExactly<InvalidOperationException>(() => Profile(food with { Serving = new(1, 0.21, 1) }));
		Assert.ThrowsExactly<InvalidOperationException>(() => Profile(food with { Serving = new(1, 0.19, 1, 0.02) }));
	}

	[TestMethod]
	public void PreparedFoodDefinitions_PreserveItemDescriptionsAndCopySuppliedTaste()
	{
		var item = ItemSeeder.PreIndustrialFoodItemsForTesting
			.First(x => x.Kind == FoodCatalogueKind.Prepared) with { Taste = "A test flavour supplied by the caller." };
		var definition = XElement.Parse(ItemSeeder.PreIndustrialPreparedFoodDefinitionForTesting(item));
		Assert.AreEqual(string.Empty, definition.Element("Short")?.Value);
		Assert.AreEqual(string.Empty, definition.Element("Full")?.Value);
		Assert.AreEqual(item.Taste, definition.Element("Taste")?.Value);
	}
}
