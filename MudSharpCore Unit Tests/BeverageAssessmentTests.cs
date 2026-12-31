#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Form.Material;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class BeverageAssessmentTests
{
	private static LiquidInstance Part(double amount, string note, double intensity = 100, double alcohol = 0,
		double water = 0, string? hint = null)
	{
		var liquid = new Mock<ILiquid>();
		liquid.SetupGet(x => x.Name).Returns("internal material name");
		liquid.SetupGet(x => x.SmellText).Returns(note);
		liquid.SetupGet(x => x.VagueSmellText).Returns(hint ?? note);
		liquid.SetupGet(x => x.TasteText).Returns(note);
		liquid.SetupGet(x => x.VagueTasteText).Returns(hint ?? note);
		liquid.SetupGet(x => x.TasteIntensity).Returns(intensity);
		liquid.SetupGet(x => x.SmellIntensity).Returns(intensity);
		liquid.SetupGet(x => x.AlcoholLitresPerLitre).Returns(alcohol);
		liquid.SetupGet(x => x.WaterLitresPerLitre).Returns(water);
		return new LiquidInstance { Liquid = liquid.Object, Amount = amount };
	}

	[TestMethod]
	public void FaintClue_RequiresBothPerceptibleSignalAndSuccessfulCheck()
	{
		var wine = Part(98, "It smells fruity", alcohol: 0.12);
		var extract = Part(2, "A distinctive herb", hint: "A medicinal trace");
		var failed = BeverageAssessment.Describe([wine, extract], BeverageAction.Smell, Outcome.Fail);
		StringAssert.Contains(failed, "fruity");
		Assert.IsFalse(failed.Contains("medicinal"));
		StringAssert.Contains(failed, "cannot establish");
		var passed = BeverageAssessment.Describe([wine, extract], BeverageAction.Smell, Outcome.Pass);
		StringAssert.Contains(passed, "medicinal");
		Assert.IsFalse(passed.Contains("distinctive") || passed.Contains("internal material name"));

		var hidden = Part(2, "Secret", 0);
		var matching = Part(2, "It smells fruity");
		var noClue = BeverageAssessment.Describe([wine, hidden, matching], BeverageAction.Assess, Outcome.MajorPass);
		Assert.IsFalse(noClue.Contains("Secret") || noClue.Contains("faint") || noClue.Contains("internal"));
	}

	[TestMethod]
	public void TasteCanRevealAHintWithoutRepeatingOrdinaryDominantFlavour()
	{
		var drink = new[] { Part(99, "Dominant"), Part(1, "Delicate note") };
		var smell = BeverageAssessment.Describe(drink, BeverageAction.Smell, Outcome.Pass);
		var taste = BeverageAssessment.Describe(drink, BeverageAction.Taste, Outcome.Pass);
		Assert.IsFalse(smell.Contains("Delicate note"));
		Assert.IsFalse(taste.Contains("Dominant"));
		StringAssert.Contains(taste, "Delicate note");
		Assert.AreEqual(99.0, drink[0].Amount);
		Assert.AreEqual(1.0, drink[1].Amount);
	}

	[TestMethod]
	public void Assessment_DilutionAndBroadAlcoholBandRequireEvidence()
	{
		var wine = Part(1, "Scent of grapes", alcohol: 0.12);
		var water = Part(1, "No distinct scent", 1, water: 1);
		var estimate = BeverageAssessment.Describe([wine, water], BeverageAction.Assess, Outcome.Pass);
		StringAssert.Contains(estimate, "beer");
		StringAssert.Contains(estimate, "watered down");
		Assert.IsFalse(estimate.Contains("%"));
		var unknown = BeverageAssessment.Describe([wine, water], BeverageAction.Assess, Outcome.MajorFail);
		Assert.IsFalse(unknown.Contains("watered down") || unknown.Contains("beer"));
		var masked = BeverageAssessment.Describe([Part(1, "", 0, 0.3)], BeverageAction.Assess, Outcome.MajorPass);
		Assert.IsFalse(masked.Contains("alcohol"));
	}

	[TestMethod]
	public void SensoryMerit_ReducesActualCheckDifficultyForEachAction()
	{
		foreach (var action in new[] { BeverageAction.Smell, BeverageAction.Taste, BeverageAction.Assess })
			Assert.AreEqual(BeverageAssessment.DifficultyFor(action, 0).StageDown(1),
				BeverageAssessment.DifficultyFor(action, 1));
	}
}
