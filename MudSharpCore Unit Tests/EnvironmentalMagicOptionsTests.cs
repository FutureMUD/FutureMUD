#nullable enable

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Magic.Environment;

namespace MudSharp_Unit_Tests;

[TestClass]
public class EnvironmentalMagicOptionsTests
{
	[TestMethod]
	[DataRow("EnvironmentalMagicActiveSeconds", "0")]
	[DataRow("EnvironmentalMagicAuditSeconds", "30")]
	[DataRow("EnvironmentalMagicMaximumCellVisits", "0")]
	[DataRow("EnvironmentalMagicMaximumOutputWork", "7")]
	[DataRow("EnvironmentalMagicBudgetMilliseconds", "NaN")]
	[DataRow("EnvironmentalMagicBudgetMilliseconds", "Infinity")]
	public void InvalidDeploymentEdit_PreservesThePreviouslyAcceptedBudgets(string name, string value)
	{
		var original = new EnvironmentalMagicOptions();
		Assert.ThrowsExactly<ArgumentException>(() => original.WithSetting(name, value));
		Assert.AreEqual(new EnvironmentalMagicOptions(), original);
	}

	[TestMethod]
	public void ValidDeploymentEdit_UpdatesOneBudgetAndRetainsOtherLimits()
	{
		var original = new EnvironmentalMagicOptions();
		var budget = original.SoftBudgetMilliseconds;
		var changed = original.WithSetting("EnvironmentalMagicBudgetMilliseconds", "7.5");
		Assert.AreEqual(7.5, changed.SoftBudgetMilliseconds);
		Assert.AreEqual(original.MaximumRoomVisits, changed.MaximumRoomVisits);
		Assert.AreEqual(original.ActiveCadenceSeconds, changed.ActiveCadenceSeconds);
		Assert.AreEqual(original.ReconciliationSeconds, changed.ReconciliationSeconds);
		Assert.AreEqual(budget, original.SoftBudgetMilliseconds);
	}
}
