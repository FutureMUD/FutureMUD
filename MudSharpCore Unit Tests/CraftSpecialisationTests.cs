#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.GameItems;
using MudSharp.Work.Crafts;
using MudSharp.Work.Crafts.Inputs;
using MudSharp.Work.Crafts.Products;
using MudSharp.GameItems.Interfaces;
using System.Linq;
using static MudSharp.RPG.Merits.CharacterMerits.CraftSpecialisationMerit;

namespace MudSharp_Unit_Tests;

[TestClass]
public class CraftSpecialisationTests
{
	[TestMethod]
	[DataRow(ItemQuality.Standard, ItemQuality.Good)]
	[DataRow(ItemQuality.Good, ItemQuality.VeryGood)]
	[DataRow(ItemQuality.VeryGood, ItemQuality.VeryGood)]
	[DataRow(ItemQuality.Legendary, ItemQuality.Legendary)]
	public void Finish_IsProductSpecificAndCannotStackOrLowerGrade(ItemQuality ordinary, ItemQuality expected)
	{
		var finish = new Finish(2, 8, ItemQuality.VeryGood);
		Assert.AreEqual(expected, CraftSpecialisation.AdjustGrade(ordinary, 8, 0, [finish, finish]));
		Assert.AreEqual(ordinary, CraftSpecialisation.AdjustGrade(ordinary, 9, 0, [finish]));
	}

	[TestMethod]
	public void Remnants_PairComplementaryCutsAcrossTwoSlotsAndDoNotRoundUpAShortBatch()
	{
		var groups = FoodRemnants.Groups([4, 4, 6, 6], 10).ToArray();
		Assert.AreEqual(2, groups.Length);
		Assert.AreEqual(4, groups.SelectMany(x => x).Select(x => x.Index).Distinct().Count());
		Assert.IsTrue(groups.All(x => x.Sum(c => c.Mass) == 10));
		Assert.AreEqual(0, FoodRemnants.Groups([40, 49.999], 90).Count());
		Assert.AreEqual(50, FoodRemnants.Groups([40, 130], 90).Single().Last().Mass);
	}

	[TestMethod]
	public void Remnants_DoNotStrandASecondServingWhenTheSmallestPieceNeedsTwoPartners()
	{
		double[] weights = [1, 2, 3, 6, 8];
		var groups = FoodRemnants.Groups(weights, 10).ToArray();
		Assert.AreEqual(2, groups.Length);
		Assert.AreEqual(5, groups.SelectMany(x => x).Select(x => x.Index).Distinct().Count());
		Assert.IsTrue(groups.All(x => x.Sum(c => c.Mass) == 10 && x.All(c => c.Mass == weights[c.Index])));
		Assert.AreEqual(100, FoodRemnants.Groups(Enumerable.Repeat(5.0, 200).ToArray(), 10).Count());
	}

	[TestMethod]
	public void PortionGrade_WeightsByMassAndPreservesExactGrades()
	{
		Assert.AreEqual(ItemQuality.Good, FoodPortion.PortionGrade([(ItemQuality.Good, 0.7)]));
		Assert.AreEqual(ItemQuality.Good, FoodPortion.PortionGrade([(ItemQuality.Good, 0.3), (ItemQuality.Good, 9.7)]));
		Assert.AreEqual(ItemQuality.Good, FoodPortion.PortionGrade([(ItemQuality.Standard, 40), (ItemQuality.VeryGood, 50)]));
		Assert.AreEqual(ItemQuality.Standard, FoodPortion.PortionGrade([(ItemQuality.Standard, 50), (ItemQuality.VeryGood, 40)]));
	}

	[TestMethod]
	public void CookedFood_DividesOneDoseAcrossStackedAndLooseBatches()
	{
		Assert.AreEqual(0.25, CookedFoodProduct.ServingShare(4, 4, FoodServingScope.PerStackUnit));
		Assert.AreEqual(0.25, CookedFoodProduct.ServingShare(4, 1, FoodServingScope.WholeItem));
		Assert.AreEqual(1.0, CookedFoodProduct.ServingShare(4, 4, FoodServingScope.WholeItem));
	}

	[TestMethod]
	public void Kitchen_CanRecoverOnlyOneLostGrade()
	{
		var kitchen = new Kitchen(2);
		Assert.AreEqual(ItemQuality.Good, CraftSpecialisation.AdjustGrade(ItemQuality.Good, 8, 0, [kitchen]));
		Assert.AreEqual(ItemQuality.Standard, CraftSpecialisation.AdjustGrade(ItemQuality.Good, 8, 1, []));
		Assert.AreEqual(ItemQuality.Good, CraftSpecialisation.AdjustGrade(ItemQuality.Good, 8, 1, [kitchen]));
		Assert.AreEqual(ItemQuality.Standard, CraftSpecialisation.AdjustGrade(ItemQuality.Good, 8, 2, [kitchen, kitchen]));
		Assert.AreEqual(ItemQuality.Terrible, CraftSpecialisation.AdjustGrade(ItemQuality.Terrible, 8, 2, []));
	}
}
