#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.GameItems;

namespace MudSharp_Unit_Tests;

[TestClass]
public class ItemQualityWeightTests
{
	[TestMethod]
	public void GetNetQuality_NeutralWeights_DoNotTurnTheWholeGroupIntoTerribleQuality()
	{
		var ignored = new[] { (ItemQuality.Legendary, 0.0), (ItemQuality.Poor, 0.0) };
		Assert.AreEqual(ItemQuality.Standard, ignored.GetNetQuality());
		var items = new[] { (ItemQuality.Legendary, 0.0), (ItemQuality.VeryGood, 1.0), (ItemQuality.Poor, 2.0) };
		Assert.AreEqual(ItemQuality.Substandard, items.GetNetQuality());
	}
}
