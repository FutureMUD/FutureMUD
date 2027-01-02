#nullable enable

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body.Implementations;
using MudSharp.Body.Needs;
using MudSharp.Body.PartProtos;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Character.Heritage;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Effects;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;
using MudSharp.Work.Foraging;

namespace MudSharp_Unit_Tests.Commands;

[TestClass]
public class ForageAuditTests
{
	[TestMethod]
	[DataRow("a silver-veined sprig", "sprig", true)]
	[DataRow("a silver-veined sprig", "silver", true)]
	[DataRow("a silver-veined sprig", "a silver", true)]
	[DataRow("a silver-veined sprig", "silver-veined sprig", true)]
	[DataRow("a silver-veined sprig", "ilver", false)]
	[DataRow("a silver-veined sprig", "secret", false)]
	[DataRow("a silver-veined sprig", "", false)]
	public void VisibleForageTerm_MatchesOnlyVisibleWords(string appearance, string target, bool expected)
	{
		var method = typeof(GameModule).GetMethod("MatchesVisibleForageTerm",
			BindingFlags.NonPublic | BindingFlags.Static)!;
		Assert.AreEqual(expected, (bool)method.Invoke(null, [appearance, target])!);
	}

	[TestMethod]
	public void SpecificForage_UsesObserverAppearanceAndProtectsIds()
	{
		var world = BuilderWorkflowRegressionTests.World();
		var novice = BuilderWorkflowRegressionTests.Actor(world.Object).Object;
		var expert = BuilderWorkflowRegressionTests.Actor(world.Object).Object;
		var recognition = new Mock<IRecognitionRule>();
		recognition.Setup(x => x.Recognises(expert)).Returns(true);
		recognition.SetupGet(x => x.Short).Returns("a marked sample");
		var proto = new Mock<IGameItemProto>();
		proto.SetupGet(x => x.Recognition).Returns(recognition.Object);
		proto.SetupGet(x => x.ShortDescription).Returns("a silver sprig");
		var result = new Mock<IForagable>();
		result.SetupGet(x => x.Id).Returns(42);
		result.SetupGet(x => x.Name).Returns("Hidden result");
		result.SetupGet(x => x.ItemProto).Returns(proto.Object);
		result.SetupGet(x => x.ForagableTypes).Returns(["food"]);
		result.SetupGet(x => x.ForageDifficulty).Returns(Difficulty.Normal);
		var profile = new Mock<IForagableProfile>();
		profile.SetupGet(x => x.Foragables).Returns([result.Object]);
		var resolve = typeof(GameModule).GetMethod("ResolveSpecificForagable",
			BindingFlags.NonPublic | BindingFlags.Static)!;

		Assert.AreSame(result.Object, resolve.Invoke(null, [novice, profile.Object, "food", "sprig"]));
		Assert.IsNull(resolve.Invoke(null, [novice, profile.Object, "food", "marked"]));
		Assert.IsNull(resolve.Invoke(null, [novice, profile.Object, "food", "42"]));
		Assert.IsNull(resolve.Invoke(null, [novice, profile.Object, "food", "Hidden result"]));
		Assert.AreSame(result.Object, resolve.Invoke(null, [expert, profile.Object, "food", "marked"]));
		Assert.AreSame(result.Object, resolve.Invoke(null, [expert, profile.Object, "food", "42"]));
		var second = new Mock<IForagable>();
		second.SetupGet(x => x.Id).Returns(43);
		second.SetupGet(x => x.Name).Returns("Another secret");
		second.SetupGet(x => x.ItemProto).Returns(proto.Object);
		second.SetupGet(x => x.ForagableTypes).Returns(["food"]);
		second.SetupGet(x => x.ForageDifficulty).Returns(Difficulty.Normal);
		profile.SetupGet(x => x.Foragables).Returns([result.Object, second.Object]);
		var output = new List<string>();
		Mock.Get(novice.OutputHandler).Setup(x => x.Send(It.IsAny<string>(), true, false))
			.Callback<string, bool, bool>((text, _, _) => output.Add(text.StripANSIColour()));
		Assert.IsNull(resolve.Invoke(null, [novice, profile.Object, "food", "sprig"]));
		StringAssert.Contains(output.Single(), "a silver sprig");
		Assert.IsFalse(output.Single().Contains("#42") || output.Single().Contains("#43") ||
		               output.Single().Contains("Hidden") || output.Single().Contains("secret"));
	}

	[TestMethod]
	public void ProfilePreview_SamplesOnlyUngatedMatchingFindsWithoutChangingStock()
	{
		var world = BuilderWorkflowRegressionTests.World();
		var actor = BuilderWorkflowRegressionTests.Actor(world.Object);
		actor.Setup(x => x.GetFormat(It.IsAny<System.Type>()))
			.Returns((System.Type type) => CultureInfo.InvariantCulture.GetFormat(type));
		var prog = Mock.Of<IFutureProg>(x => x.Id == 42);
		((All<IFutureProg>)world.Object.FutureProgs).Add(prog);
		var prototypes = new RevisableAll<IGameItemProto>();
		prototypes.Add(Mock.Of<IGameItemProto>(x => x.Id == 1 && x.Status == MudSharp.Framework.Revision.RevisionStatus.Current));
		world.SetupGet(x => x.ItemProtos).Returns(prototypes);
		var options = new[]
		{
			CreateResult(1, "Herbs", 1, Outcome.MinorPass),
			CreateResult(2, "Roots", 3, Outcome.MinorPass),
			CreateResult(3, "Gated fruit", 10, Outcome.MinorPass, prog.Id),
			CreateResult(4, "Rare leaf", 10, Outcome.MajorPass)
		};
		var profile = new Mock<IForagableProfile>();
		profile.SetupGet(x => x.Name).Returns("Woodland");
		profile.SetupGet(x => x.Foragables).Returns(options);
		profile.SetupGet(x => x.MaximumYieldPoints).Returns(new Dictionary<string, double> { ["food"] = 3 });
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.ForagableProfile).Returns(profile.Object);
		actor.SetupGet(x => x.Location).Returns(room.Object);
		var output = new List<string>();
		Mock.Get(actor.Object.OutputHandler).Setup(x => x.Send(It.IsAny<string>(), true, false))
			.Callback<string, bool, bool>((text, _, _) => output.Add(text.StripANSIColour()));

		for (var i = 0; i < 2; i++)
		{
			BuilderWorkflowRegressionTests.Invoke(typeof(ActivityBuilderModule), "ForagableProfile", actor.Object,
				"fp preview here food Pass 10000");
		}

		var total = options[0].RelativeChance + options[1].RelativeChance;
		Assert.AreEqual(2, output.Count);
		Assert.AreEqual(output[0], output[1]);
		StringAssert.Contains(output[0], ((double)options[0].RelativeChance / total).ToString("P2", CultureInfo.InvariantCulture));
		StringAssert.Contains(output[0], ((double)options[1].RelativeChance / total).ToString("P2", CultureInfo.InvariantCulture));
		StringAssert.Contains(output[0], "Gated fruit");
		StringAssert.Contains(output[0], "Outcome out of range");
		Mock.Get(prog).Verify(x => x.ExecuteBool(It.IsAny<object[]>()), Times.Never);
		room.Verify(x => x.GetForagableYield(It.IsAny<string>()), Times.Never);
		room.Verify(x => x.TryConsumeYield(It.IsAny<string>(), It.IsAny<double>()), Times.Never);

		Foragable CreateResult(long id, string name, int weight, Outcome minimum, long? gate = null) =>
			new(new MudSharp.Models.Foragable
			{
				Id = id, Name = name, ForagableTypes = "food", ItemProtoId = 1, RelativeChance = weight,
				MinimumOutcome = (int)minimum, MaximumOutcome = (int)Outcome.MajorPass, CanForageProgId = gate,
				EditableItem = new MudSharp.Models.EditableItem()
			}, world.Object);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void ProfilePreview_ByCharacter_UsesSkillAndDifficultyWithoutPractice(bool ignoreBonuses)
	{
		const int trials = 1000;
		var world = BuilderWorkflowRegressionTests.World();
		var builder = BuilderWorkflowRegressionTests.Actor(world.Object);
		builder.Setup(x => x.GetFormat(It.IsAny<System.Type>()))
			.Returns((System.Type type) => CultureInfo.InvariantCulture.GetFormat(type));
		builder.SetupGet(x => x.Name).Returns("Novice");
		var experienced = BuilderWorkflowRegressionTests.Actor(world.Object);
		experienced.SetupGet(x => x.Name).Returns("Experienced");
		experienced.SetupGet(x => x.Id).Returns(7);
		var active = new All<ICharacter>();
		active.Add(experienced.Object);
		world.SetupGet(x => x.Actors).Returns(active);

		var skill = Mock.Of<ITraitDefinition>(x => x.Id == 187 && x.TraitType == TraitType.Skill);
		var definitions = new All<ITraitDefinition>();
		definitions.Add(skill);
		world.SetupGet(x => x.Traits).Returns(definitions);
		var expression = new TraitExpression(new MudSharp.Models.TraitExpression
		{
			Id = 18, Expression = "foraging:187"
		}, world.Object);
		var expressions = new All<ITraitExpression>();
		expressions.Add(expression);
		world.SetupGet(x => x.TraitExpressions).Returns(expressions);
		var trait = Mock.Of<ITrait>(x => x.Definition == skill);
		experienced.Setup(x => x.HasTrait(skill)).Returns(true);
		experienced.Setup(x => x.GetTrait(skill)).Returns(trait);
		experienced.Setup(x => x.TraitValue(skill, It.IsAny<TraitBonusContext>())).Returns(100.0);
		var template = new MudSharp.Models.CheckTemplate
		{
			Name = "Preview Test", ImproveTraits = true, CanBranchIfTraitMissing = true,
			FailIfTraitMissingMode = (int)FailIfTraitMissingType.FailIfAnyMissing
		};
		foreach (var difficulty in StandardCheck.AllDifficulties)
		{
			template.CheckTemplateDifficulties.Add(new MudSharp.Models.CheckTemplateDifficulty
			{
				Difficulty = (int)difficulty, Modifier = difficulty == Difficulty.Hard ? -100.0 : 0.0
			});
		}

		var model = new MudSharp.Models.Check
		{
			Type = (int)CheckType.ForageCheck, TraitExpressionId = expression.Id, CheckTemplate = template
		};
		world.Setup(x => x.GetCheck(CheckType.ForageCheck)).Returns(ignoreBonuses
			? new BonusAbsentCheck(model, world.Object)
			: new StandardCheck(model, world.Object));

		var prototypes = new RevisableAll<IGameItemProto>();
		prototypes.Add(Mock.Of<IGameItemProto>(x => x.Id == 1));
		world.SetupGet(x => x.ItemProtos).Returns(prototypes);
		var profile = new Mock<IForagableProfile>();
		profile.SetupGet(x => x.Name).Returns("Woodland");
		profile.SetupGet(x => x.MaximumYieldPoints).Returns(new Dictionary<string, double> { ["food"] = 3 });
		profile.SetupGet(x => x.Foragables).Returns([Find(1, "Herbs", Difficulty.Normal), Find(2, "Rare leaf", Difficulty.Hard)]);
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.ForagableProfile).Returns(profile.Object);
		builder.SetupGet(x => x.Location).Returns(room.Object);
		var output = new List<string>();
		Mock.Get(builder.Object.OutputHandler).Setup(x => x.Send(It.IsAny<string>(), true, false))
			.Callback<string, bool, bool>((text, _, _) => output.Add(text.StripANSIColour()));

		BuilderWorkflowRegressionTests.Invoke(typeof(ActivityBuilderModule), "ForagableProfile", builder.Object,
			$"fp preview here food character {experienced.Object.Id} {trials}");
		BuilderWorkflowRegressionTests.Invoke(typeof(ActivityBuilderModule), "ForagableProfile", builder.Object,
			$"fp preview here food character me {trials}");

		Assert.AreEqual(2, output.Count);
		StringAssert.Contains(output[0], experienced.Object.Name);
		StringAssert.Contains(Row(output[0], "Herbs"), trials.ToString("N0", CultureInfo.InvariantCulture));
		Assert.IsFalse(Row(output[0], "Rare leaf").Contains(trials.ToString("N0", CultureInfo.InvariantCulture)));
		Assert.IsFalse(Row(output[0], "No result").Contains(trials.ToString("N0", CultureInfo.InvariantCulture)));
		StringAssert.Contains(Row(output[1], "No result"), trials.ToString("N0", CultureInfo.InvariantCulture));
		experienced.Verify(x => x.TraitValue(skill, It.IsAny<TraitBonusContext>()), Times.Once);
		experienced.Verify(x => x.GetTrait(skill), Times.Never);
		world.Verify(x => x.GetCheck(CheckType.TraitBranchCheck), Times.Never);
		room.Verify(x => x.GetForagableYield(It.IsAny<string>()), Times.Never);
		room.Verify(x => x.TryConsumeYield(It.IsAny<string>(), It.IsAny<double>()), Times.Never);

		static string Row(string text, string label) => text.Split('\n').Single(line => line.Contains(label));

		Foragable Find(long id, string name, Difficulty difficulty) => new(new MudSharp.Models.Foragable
		{
			Id = id, Name = name, ForagableTypes = "food", ItemProtoId = 1, RelativeChance = 1,
			ForageDifficulty = (int)difficulty, MinimumOutcome = (int)Outcome.MinorPass,
			MaximumOutcome = (int)Outcome.MajorPass, EditableItem = new MudSharp.Models.EditableItem()
		}, world.Object);
	}

	[TestMethod]
	[DataRow("eat all yield \"wild greens\"", 0.0)]
	[DataRow("eat 2 yield \"wild greens\"", 2.0)]
	[DataRow("eat yield \"wild greens\"", 1.0)]
	public void EatYield_UsesNamedPoolAndRequestedBiteMode(string command, double expectedBites)
	{
		var actor = BuilderWorkflowRegressionTests.Actor(BuilderWorkflowRegressionTests.World().Object);
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.ForagableTypes).Returns(["wild greens"]);
		actor.SetupGet(x => x.Location).Returns(room.Object);

		BuilderWorkflowRegressionTests.Invoke(typeof(ManipulationModule), "Eat", actor.Object, command);

		actor.Verify(x => x.Eat("wild greens", expectedBites, It.IsAny<IEmote>()), Times.Once);
	}

	[TestMethod]
	public void EatYield_WhenStockChanges_DoesNotGrantNutrition()
	{
		var actor = BuilderWorkflowRegressionTests.Actor(BuilderWorkflowRegressionTests.World().Object);
		var room = new Mock<IRoom>();
		room.Setup(x => x.GetForagableYield("food")).Returns(0.125);
		actor.SetupGet(x => x.Location).Returns(room.Object);
		var race = new Mock<IRace>();
		race.Setup(x => x.CanEatForagableYield("food")).Returns(true);
		race.Setup(x => x.BiteYield("food")).Returns(0.25);
		race.Setup(x => x.EatYield("food", 0.5)).Returns(("$0 eat|eats.", Mock.Of<INeedFulfiller>(), 0.125));
		actor.SetupGet(x => x.Race).Returns(race.Object);
		var needs = new Mock<INeedsModel>();
		actor.SetupGet(x => x.NeedsModel).Returns(needs.Object);
		var body = TestObjectFactory.CreateUninitialized<Body>();
		body.Actor = actor.Object;
		typeof(Body).GetField("_cachedOrganFunctionsByType", BindingFlags.Instance | BindingFlags.NonPublic)!
			.SetValue(body, new DoubleCounter<System.Type> { [typeof(EsophagusProto)] = 1.0 });

		var result = body.Eat("food", 1, null);

		Assert.IsFalse(result.Success);
		room.Verify(x => x.GetForagableYield("food"), Times.Once);
		room.Verify(x => x.TryConsumeYield("food", 0.125), Times.Once);
		needs.Verify(x => x.FulfilNeeds(It.IsAny<INeedFulfiller>(), It.IsAny<bool>()), Times.Never);
	}

	[TestMethod]
	[DataRow("forage food for")]
	[DataRow("forage food for into bucket")]
	public void Forage_WithBareFor_DoesNotBeginARandomSearch(string command)
	{
		var actor = BuilderWorkflowRegressionTests.Actor(BuilderWorkflowRegressionTests.World().Object);
		var room = new Mock<IRoom>();
		var prototype = Mock.Of<IGameItemProto>();
		var item = Mock.Of<IForagable>(x => x.ForagableTypes == new[] { "food" } && x.ItemProto == prototype);
		var profile = new Mock<IForagableProfile>();
		profile.SetupGet(x => x.Foragables).Returns([item]);
		profile.SetupGet(x => x.MaximumYieldPoints).Returns(new Dictionary<string, double> { ["food"] = 3 });
		room.SetupGet(x => x.ForagableProfile).Returns(profile.Object);
		actor.SetupGet(x => x.Location).Returns(room.Object);

		BuilderWorkflowRegressionTests.Invoke(typeof(GameModule), "Forage", actor.Object, command);

		Mock.Get(actor.Object.OutputHandler).Verify(x => x.Send(It.Is<string>(s => s.Contains("specific result")), true, false),
			Times.Once);
		actor.Verify(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<System.TimeSpan>()), Times.Never);
	}
}
