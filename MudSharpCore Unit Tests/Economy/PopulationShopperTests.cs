#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Economy.Shoppers;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PopulationShopperTests
{
	[TestMethod]
	[DataRow(0, 0, 0)]
	[DataRow(4, 0, 4)]
	[DataRow(4, 50, 2)]
	[DataRow(4, 100, 0)]
	[DataRow(4, 200, 0)]
	[DataRow(4, -20, 4)]
	public void DiscretionaryCapacityClampsStress(int units, int stressPercent, int expected)
	{
		Assert.AreEqual(expected, PopulationShoppingPolicy.DiscretionaryUnits(units, stressPercent / 100M, 0.5M));
	}

	[TestMethod]
	public void SingleUnitRetainsProportionateDemandUnderStress()
	{
		Assert.AreEqual(1, PopulationShoppingPolicy.DiscretionaryUnits(1, 0.1M, 0.89M));
		Assert.AreEqual(0, PopulationShoppingPolicy.DiscretionaryUnits(1, 0.1M, 0.90M));
		Assert.AreEqual(0.9M, PopulationShoppingPolicy.DiscretionaryCapacity(1, 0.1M));
	}

	[TestMethod]
	public void ReserveProtectsLastUnits()
	{
		Assert.IsFalse(PopulationShoppingPolicy.CanTakeUnit(3, 3));
		Assert.IsFalse(PopulationShoppingPolicy.CanTakeUnit(0, 0));
		Assert.IsFalse(PopulationShoppingPolicy.CanTakeUnit(5, -1));
		Assert.IsTrue(PopulationShoppingPolicy.CanTakeUnit(4, 3));
	}
}
