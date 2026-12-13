#nullable enable

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Economy.Analytics;

namespace FutureMUDLibrary_Unit_Tests;

[TestClass]
public class EconomyRetentionPolicyTests
{
	[TestMethod]
	public void Horizons_UseOriginalDateAndOnlyPromoteWholeUtcMonths()
	{
		Assert.IsTrue(EconomyRetentionPolicy.TryParse(EconomyRetentionPolicy.DefaultSetting, out var policy));
		var now = new DateTime(2028, 2, 29, 23, 51, 40, DateTimeKind.Utc);
		Assert.AreEqual(new DateTime(2027, 12, 1), policy.DetailCutoff(now));
		Assert.AreEqual(new DateTime(2026, 2, 1), policy.DailyCutoff(now));
		Assert.AreEqual(new DateTime(2018, 2, 1), policy.MonthlyCutoff(now));
		Assert.IsTrue(EconomyRetentionPolicy.TryParse("30 1 forever", out var permanent));
		Assert.IsNull(permanent.MonthlyCutoff(now));
		Assert.AreEqual("30 1 forever", permanent.ToSetting());
	}

	[TestMethod]
	[DataRow("0 2 10")]
	[DataRow("90 0 10")]
	[DataRow("400 1 10")]
	[DataRow("90 2 1")]
	[DataRow("90 2 forever unexpected")]
	[DataRow("90 -1 forever")]
	public void InvalidHorizons_CannotSelectAnEarlierExpiry(string setting)
	{
		Assert.IsFalse(EconomyRetentionPolicy.TryParse(setting, out _));
	}
}
