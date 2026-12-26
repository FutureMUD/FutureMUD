#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Magic;

namespace MudSharp_Unit_Tests;

[TestClass]
public class ArmageddonReviewedWaterSeeContentTests
{
	private static ArmageddonUtilitySpellContent Content(bool see) => see
		? ArmageddonReviewedWaterSeeContent.SeeTheUnbodied(301, 303, [401, 403, 405, 407, 409])
		: ArmageddonReviewedWaterSeeContent.WaterBreathing([201, 203]);

	[TestMethod, DataRow(false), DataRow(true)]
	public void PureContribution_BindsIdentitiesAndProjectsEligibilityAndDuration(bool see)
	{
		var content = Content(see);
		var xml = content.BuildDefinition(101, 103, 107);
		Assert.AreEqual(content.Key, xml.Element("StockIdentity")!.Value);
		Assert.IsFalse(string.IsNullOrWhiteSpace(content.EligibilitySource));
		Assert.AreEqual(101L, (long)xml.Element("Costs")!.Element("Cost")!.Attribute("resource")!);
		var row = content.SpellRow(11, 13, 17);
		Assert.AreEqual(content.Name, row.Name); Assert.AreEqual(content.Description, row.Description);
		Assert.AreEqual(11L, row.MagicSchoolId); Assert.AreEqual(13L, row.CastingTraitDefinitionId);
		Assert.AreEqual(17L, row.SpellKnownProgId); Assert.IsTrue(row.AppliedEffectsAreExclusive);
		Assert.IsFalse(row.ScrollInscriptionAllowed);
		Assert.AreEqual(content.EligibilitySource, content.EligibilityRow(19)!.FunctionText);
		Assert.AreEqual(content.DurationFormula, content.DurationRow(19).Expression);
		Assert.IsFalse(string.IsNullOrWhiteSpace(content.CostRow(19).Expression));
	}

	[TestMethod]
	public void WaterContribution_CopiesInputsAndReturnsIndependentDefinitionTrees()
	{
		var liquids = new List<long> { 201, 203 };
		var content = ArmageddonReviewedWaterSeeContent.WaterBreathing(liquids);
		liquids[0] = 999; liquids.Clear();
		var first = content.BuildDefinition(101, 103, 107);
		first.Descendants("Liquid").First().SetAttributeValue("id", 999);
		var next = content.BuildDefinition(101, 103, 107);
		CollectionAssert.AreEqual(new long[] { 201, 203 }, next.Descendants("Liquid").Select(x => (long)x.Attribute("id")!).ToArray());
		Assert.AreEqual(211L, (long)content.BuildDefinition(211, 223, 227).Element("Costs")!.Element("Cost")!.Attribute("resource")!);
	}

	[TestMethod]
	public void SeeContribution_CopiesInputsAndReturnsIndependentPlanAndScopeTrees()
	{
		var ranks = new List<long> { 401, 403, 405, 407, 409 };
		var content = ArmageddonReviewedWaterSeeContent.SeeTheUnbodied(301, 303, ranks);
		ranks[0] = 999; ranks.Clear();
		var first = content.BuildDefinition(101, 103, 107);
		first.Descendants("Rank").First().SetAttributeValue("tag", 999);
		first.Descendants("SourceScope").Single().SetAttributeValue("shadow", 999);
		var next = content.BuildDefinition(101, 103, 107);
		CollectionAssert.AreEqual(new long[] { 401, 403, 405, 407, 409 }, next.Descendants("Rank").Select(x => (long)x.Attribute("tag")!).ToArray());
		Assert.AreEqual(303L, (long)next.Descendants("SourceScope").Single().Attribute("shadow")!);
	}

	[TestMethod]
	public void SeeContribution_AllowsDeliberateSiltShadowOverlapWithoutInferringNativeAncestry()
	{
		var content = ArmageddonReviewedWaterSeeContent.SeeTheUnbodied(301, 301, [409, 401, 407, 403, 405]);
		var scope = content.BuildDefinition(1, 2, 3).Descendants("SourceScope").Single();
		Assert.AreEqual((long)scope.Attribute("silt")!, (long)scope.Attribute("shadow")!);
	}

	[TestMethod, DataRow("empty"), DataRow("zero"), DataRow("negative"), DataRow("duplicate"), DataRow("too many")]
	public void WaterContribution_InvalidIdShapeRefuses(string scenario)
	{
		long[] ids = scenario switch { "empty" => [], "zero" => [0], "negative" => [-1], "duplicate" => [201, 201], _ => Enumerable.Range(1, 129).Select(x => (long)x).ToArray() };
		Assert.ThrowsExactly<ArgumentException>(() => ArmageddonReviewedWaterSeeContent.WaterBreathing(ids));
	}

	[TestMethod, DataRow("empty"), DataRow("four"), DataRow("six"), DataRow("zero"), DataRow("negative"), DataRow("duplicate")]
	public void SeeContribution_InvalidRankShapeRefuses(string scenario)
	{
		long[] ids = scenario switch { "empty" => [], "four" => [1, 2, 3, 4], "six" => [1, 2, 3, 4, 5, 6], "zero" => [0, 2, 3, 4, 5], "negative" => [-1, 2, 3, 4, 5], _ => [1, 2, 3, 4, 4] };
		Assert.ThrowsExactly<ArgumentException>(() => ArmageddonReviewedWaterSeeContent.SeeTheUnbodied(301, 303, ids));
	}

	[TestMethod, DataRow(0L, 303L), DataRow(-1L, 303L), DataRow(301L, 0L), DataRow(301L, -1L)]
	public void SeeContribution_NonpositiveTerrainIdsRefuse(long silt, long shadow) =>
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ArmageddonReviewedWaterSeeContent.SeeTheUnbodied(silt, shadow, [1, 2, 3, 4, 5]));

	[TestMethod]
	public void PureContributions_NullListsRefuse()
	{
		Assert.ThrowsExactly<ArgumentNullException>(() => ArmageddonReviewedWaterSeeContent.WaterBreathing(null!));
		Assert.ThrowsExactly<ArgumentNullException>(() => ArmageddonReviewedWaterSeeContent.SeeTheUnbodied(301, 303, null!));
	}
}
