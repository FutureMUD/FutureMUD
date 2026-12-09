#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body.Traits;
using MudSharp.Body.Traits.Improvement;
using MudSharp.Body.Traits.Subtypes;
using MudSharp.Framework;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class TheoreticalSkillProgressionTests
{
	[TestMethod]
	public void CanImprove_UsesTheExercisedComponentAndStopsAtItsCeiling()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var owner = new Mock<IHaveTraits>();
		var definition = new TheoreticalSkillDefinition(new MudSharp.Models.TraitDefinition
		{
			Name = "Theory fixture",
			TraitGroup = "Fixture",
			Type = (int)TraitType.TheoreticalSkill,
			ValueExpression = "(practical + theory) / 2"
		}, world.Object);
		var skill = new TheoreticalSkill(definition, new MudSharp.Models.Trait { Value = 70, AdditionalValue = 20 }, owner.Object);
		owner.Setup(x => x.TraitMaxValue(skill)).Returns(70.0);
		var improver = new TheoreticalImprovementModel(world.Object, new MudSharp.Models.Improver
		{
			Name = "Component thresholds",
			Definition = "<Definition Chance=\"1\" Expression=\"1\" DifficultyThresholdInterval=\"10\" />"
		});

		Assert.AreEqual("1", improver.ImprovementExpression.OriginalFormulaText);
		Assert.IsTrue(improver.CanImprove(owner.Object, skill, Difficulty.ExtremelyEasy, TraitUseType.Theoretical, true));
		Assert.IsFalse(improver.CanImprove(owner.Object, skill, Difficulty.Insane, TraitUseType.Practical, true));
	}
}
