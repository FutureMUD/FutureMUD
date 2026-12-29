#nullable enable

using System;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Form.Shape;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Save;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class DiceGameItemComponentTests
{
	private sealed class TestDie(string xml, IFuturemud world) : DiceGameItemComponentProto(
		new MudSharp.Models.GameItemComponentProto
		{
			Id = 12, Type = "Dice", Name = "Test", Description = "Test die", Definition = xml,
			EditableItem = new MudSharp.Models.EditableItem { RevisionStatus = (int)RevisionStatus.Current }
		}, world)
	{
		public string SaveDefinition() => SaveToXml();
	}

	private static string Definition(params double[] weights) =>
		new XElement("Definition",
			new XElement("Faces", weights.Select((_, i) => new XElement("Face", $"face{i}"))),
			new XElement("Weights", weights.Select((value, i) =>
				new XElement("Weight", new XElement("Face", i), new XElement("Probability", value)))))
			.ToString();

	private static ICharacter Builder() => Mock.Of<ICharacter>(x => x.OutputHandler == Mock.Of<IOutputHandler>());

	private static DiceGameItemComponent MakeItem(TestDie proto, int quantity = 1) =>
		new(proto, Mock.Of<IGameItem>(x => x.Quantity == quantity && x.Gameworld == proto.Gameworld), true);

	[TestMethod]
	[DataRow(1.5, 0.5, 1.0, "biased towards face0 and against face1.")]
	[DataRow(1.0, 0.0, 1.0, "biased towards face0 and face2 and against face1.")]
	[DataRow(2.0, 1.0, 1.0, "biased towards face0 and against face1 and face2.")]
	[DataRow(0.5, 1.5, 3.0, "biased towards face2 and against face0 and face1.")]
	[DataRow(5.0, 15.0, 30.0, "biased towards face2 and against face0 and face1.")]
	[DataRow(1.0, 1.0, 1.0, "a fair die.")]
	[DataRow(3.0, 3.0, 3.0, "a fair die.")]
	public void Evaluate_DisclosesRelativeBiasOnlyOnMajorPass(double first, double second, double third, string expected)
	{
		var world = new Mock<IFuturemud>();
		var actor = Builder();
		var check = new Mock<ICheck>();
		world.Setup(x => x.GetCheck(CheckType.EvaluateDiceFairnessCheck)).Returns(check.Object);
		check.SetupSequence(x => x.Check(actor, Difficulty.Normal, (IPerceivable)null!, (IUseTrait)null!, 0.0,
				TraitUseType.Practical, It.IsAny<(string Parameter, object value)[]>()))
			.Returns(CheckOutcome.SimpleOutcome(CheckType.EvaluateDiceFairnessCheck, Outcome.Pass))
			.Returns(CheckOutcome.SimpleOutcome(CheckType.EvaluateDiceFairnessCheck, Outcome.MajorPass));
		var die = MakeItem(new TestDie(Definition(first, second, third), world.Object));
		string Evaluate() => die.Decorate(actor, "die", "Made of bone.", DescriptionType.Evaluate, false, default)
			.StripANSIColour();
		Assert.AreEqual("Made of bone.", Evaluate());
		var revealed = Evaluate();
		StringAssert.StartsWith(revealed, "Made of bone.");
		StringAssert.EndsWith(revealed, expected);
	}

	[TestMethod]
	[DataRow(0.5, 1.5, 1.0, "This is a fair die.")]
	[DataRow(0.5, 1.5, 4.0, "It is biased towards face2 and against blank.")]
	public void Evaluate_RepeatedLabelsCountTogether(double firstBlank, double secondBlank, double star, string expected)
	{
		var world = new Mock<IFuturemud>();
		var actor = Builder();
		var check = new Mock<ICheck>();
		world.Setup(x => x.GetCheck(CheckType.EvaluateDiceFairnessCheck)).Returns(check.Object);
		check.Setup(x => x.Check(actor, Difficulty.Normal, (IPerceivable)null!, (IUseTrait)null!, 0.0,
				TraitUseType.Practical, It.IsAny<(string Parameter, object value)[]>()))
			.Returns(CheckOutcome.SimpleOutcome(CheckType.EvaluateDiceFairnessCheck, Outcome.MajorPass));
		var xml = Definition(firstBlank, secondBlank, star).Replace("face0", "blank").Replace("face1", "blank");
		var die = MakeItem(new TestDie(xml, world.Object));

		Assert.AreEqual(expected, die.Decorate(actor, "die", "", DescriptionType.Evaluate, false, default)
			.StripANSIColour());
	}

	[TestMethod]
	public void EmptyLegacyDie_DoesNotCrashAndCanBeRepairedWithATemplate()
	{
		var world = Mock.Of<IFuturemud>(x => x.SaveManager == Mock.Of<ISaveManager>());
		var proto = new TestDie(Definition(), world);
		var die = MakeItem(proto);
		var actor = Builder();
		Assert.AreEqual("no result", die.Roll());
		Assert.AreEqual("no result", die.Roll(actor, "6"));
		Assert.IsFalse(proto.BuildingCommand(actor, new StringStack("template d9999999999999999999")));
		Assert.IsTrue(proto.BuildingCommand(actor, new StringStack("template d6")));
		Assert.IsTrue(proto.Faces.Contains(die.Roll()));
	}

	[TestMethod]
	public void FaceEdits_RoundTripWithoutLosingWeightsOrCreatingImpossibleRolls()
	{
		var world = Mock.Of<IFuturemud>(x => x.SaveManager == Mock.Of<ISaveManager>());
		var proto = new TestDie(Definition(0, 0.5, 2.5, 0), world);
		var actor = Builder();
		bool Edit(string command) => proto.BuildingCommand(actor, new StringStack(command));
		Assert.IsTrue(Edit("face remove 2"));
		Assert.IsTrue(Edit("face weight 2 125%"));
		Assert.IsFalse(Edit("face 2 weight -20%"));
		Assert.IsFalse(Edit("face 2 weight NaN"));
		Assert.IsFalse(Edit("face 2 weight 0%"));
		Assert.IsFalse(Edit("face remove 2"));
		Assert.IsTrue(Edit("face add star"));
		Assert.IsTrue(Edit("face 4 weight 0%"));
		Assert.IsTrue(Edit("face swap 2 4"));
		Assert.IsFalse(Edit("count 0"));
		Assert.IsFalse(Edit("count 101"));
		Assert.IsTrue(Edit("count 2"));
		var restored = new TestDie(proto.SaveDefinition(), world);
		Assert.AreEqual(2, restored.DicePerItem);
		Assert.AreEqual(1.25, restored.FaceProbabilities[3]);
		var pair = MakeItem(restored, 2);
		var single = MakeItem(new TestDie(Definition(1, 0), world));
		Assert.AreEqual(1, single.DicePerItem);
		CollectionAssert.AreEqual(new[] { "face2", "face2", "face2", "face2", "face0" },
			ManipulationModule.RollDice([pair, single]));
	}

	[TestMethod]
	public void RollDice_RollsEachMemberIndependently()
	{
		var pair = new Mock<IDice>();
		pair.SetupGet(x => x.Parent).Returns(Mock.Of<IGameItem>(x => x.Quantity == 1));
		pair.SetupGet(x => x.DicePerItem).Returns(2);
		pair.SetupSequence(x => x.Roll()).Returns("first").Returns("second");
		CollectionAssert.AreEqual(new[] { "first", "second" }, ManipulationModule.RollDice([pair.Object]));
	}

	[TestMethod]
	public void Load_CompactsLegacyGapsAndRecoversBothFacesOfOldTwentySidedDice()
	{
		var world = Mock.Of<IFuturemud>();
		var sparse = new TestDie(Definition(0, 0, 1).Replace("<Face>2</Face>", "<Face>3</Face>"), world);
		Assert.AreEqual("face2", MakeItem(sparse).Roll());

		var original = XElement.Parse(Definition(Enumerable.Repeat(1.0, 21).ToArray()));
		original.Element("Faces")!.ReplaceNodes(Enumerable.Range(1, 20)
			.Select(i => new XElement("Face", new XCData(i.ToString()))));
		var broken = original.ToString().Replace("[13]]>", "[13]>");
		var loaded = new TestDie(broken, world);
		CollectionAssert.AreEqual(Enumerable.Range(1, 20).Select(i => i.ToString()).ToArray(), loaded.Faces.ToArray());
		Assert.AreEqual(loaded.Faces.Count(), loaded.FaceProbabilities.Count);
		Assert.IsTrue(loaded.IsFair);
	}
}
