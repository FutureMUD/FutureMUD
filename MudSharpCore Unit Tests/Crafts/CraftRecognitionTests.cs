#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.Form.Material;
using MudSharp.Form.Colour;
using MudSharp.Framework.Units;
using MudSharp.GameItems.Interfaces;
using MudSharp.PerceptionEngine.Lists;
using System.Linq;
using System.Reflection;
using MudSharp.Commands.Modules;
using MudSharp.Framework.Revision;
using MudSharp_Unit_Tests.Commands;
using MudSharp.RPG.Knowledge;
using MudSharp.Work.Crafts;
using MudSharp.Work.Crafts.Inputs;

namespace MudSharp_Unit_Tests.Crafts;

[TestClass]
public class CraftRecognitionTests
{
	[TestMethod]
	public void CraftBegin_RecipeVisibilityIsIndependentOfSampleRecognition()
	{
		var world = BuilderWorkflowRegressionTests.World();
		var recipeOnly = BuilderWorkflowRegressionTests.Actor(world.Object);
		var expert = BuilderWorkflowRegressionTests.Actor(world.Object);
		recipeOnly.SetupGet(x => x.State).Returns(CharacterState.Awake);
		expert.SetupGet(x => x.State).Returns(CharacterState.Awake);
		var recipe = new Mock<ICraft>();
		recipe.SetupGet(x => x.Id).Returns(34);
		recipe.SetupGet(x => x.Name).Returns("test dye");
		recipe.SetupGet(x => x.Status).Returns(RevisionStatus.Current);
		recipe.Setup(x => x.AppearInCraftsList(recipeOnly.Object)).Returns(true);
		var recipes = new RevisableAll<ICraft>();
		recipes.Add(recipe.Object);
		world.SetupGet(x => x.Crafts).Returns(recipes);
		var begin = typeof(CraftModule).GetMethod("CraftBegin", BindingFlags.Static | BindingFlags.NonPublic)!;
		begin.Invoke(null, [expert.Object, new StringStack("test dye")]);
		begin.Invoke(null, [expert.Object, new StringStack("34")]);
		begin.Invoke(null, [recipeOnly.Object, new StringStack("test dye")]);
		recipe.Verify(x => x.BeginCraft(expert.Object), Times.Never);
		recipe.Verify(x => x.BeginCraft(recipeOnly.Object), Times.Once);
	}

	private sealed class ExactItemInput(IFuturemud world) : SimpleItemInput(
		new MudSharp.Models.CraftInput
		{
			Definition = "<Definition><TargetItemId>42</TargetItemId><Quantity>1</Quantity></Definition>"
		}, Mock.Of<ICraft>(), world);

	[TestMethod]
	public void ExactInput_PreviewUsesVisibleWordingAndHidesUnrecognisedIds()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var novice = Mock.Of<ICharacter>(x => x.Gameworld == world.Object);
		var expert = Mock.Of<ICharacter>(x => x.Gameworld == world.Object);
		var rule = new Mock<IRecognitionRule>();
		rule.Setup(x => x.Recognises(expert)).Returns(true);
		rule.SetupGet(x => x.Short).Returns("a dusk sprig");
		var proto = new Mock<IGameItemProto>();
		proto.SetupGet(x => x.Id).Returns(42);
		proto.SetupGet(x => x.Status).Returns(RevisionStatus.Current);
		proto.SetupGet(x => x.ShortDescription).Returns("a silver sprig");
		proto.SetupGet(x => x.Recognition).Returns(rule.Object);
		var prototypes = new RevisableAll<IGameItemProto>();
		prototypes.Add(proto.Object);
		world.SetupGet(x => x.ItemProtos).Returns(prototypes);
		var input = new ExactItemInput(world.Object);

		Assert.AreEqual("1x a silver sprig", input.HowSeen(novice));
		Assert.AreEqual("1x a silver sprig", input.HowSeen(null!));
		Assert.AreEqual("1x a dusk sprig (#42)", input.HowSeen(expert));
		proto.SetupGet(x => x.Recognition).Returns((IRecognitionRule?)null);
		Assert.AreEqual("1x a silver sprig (#42)", input.HowSeen(novice));
	}

	[TestMethod]
	public void TagInput_RecognisedAppearance_UsesVisibleTagsForEachActor()
	{
		var apparent = new Mock<ITag>().Object;
		var actual = new Mock<ITag>().Object;
		Mock.Get(apparent).Setup(x => x.IsA(apparent)).Returns(true);
		Mock.Get(actual).Setup(x => x.IsA(actual)).Returns(true);
		var novice = Mock.Of<ICharacter>();
		var expert = Mock.Of<ICharacter>();
		var rule = new Mock<IRecognitionRule>();
		rule.Setup(x => x.Recognises(expert)).Returns(true);
		rule.SetupGet(x => x.AddedTags).Returns([actual]);
		rule.SetupGet(x => x.RemovedTags).Returns([apparent]);
		var proto = new Mock<IGameItemProto>();
		proto.SetupGet(x => x.Recognition).Returns(rule.Object);
		var item = new Mock<IGameItem>();
		item.SetupGet(x => x.Prototype).Returns(proto.Object);
		item.SetupGet(x => x.Tags).Returns([apparent]);
		item.Setup(x => x.IsA(apparent)).Returns(true);

		var tags = new Mock<IUneditableAll<ITag>>();
		tags.Setup(x => x.Get(1)).Returns(apparent);
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.Tags).Returns(tags.Object);
		var input = new TestTagInput(world.Object) { TargetTag = apparent };

		Assert.IsTrue(input.IsInputForActor(item.Object, novice));
		Assert.IsFalse(input.IsInputForActor(item.Object, expert));
		input.TargetTag = actual;
		Assert.IsFalse(input.IsInputForActor(item.Object, novice));
		Assert.IsTrue(input.IsInputForActor(item.Object, expert));
		Assert.IsFalse(input.IsInputForActor(item.Object, novice));
		Assert.IsTrue(item.Object.IsA(apparent));
	}

	[TestMethod]
	public void IsCraftTag_RemovingOneBranch_PreservesOtherRoutesToAParent()
	{
		var actor = Mock.Of<ICharacter>();
		var parent = Mock.Of<ITag>();
		var branch = Mock.Of<ITag>();
		var leaf = Mock.Of<ITag>();
		var sibling = Mock.Of<ITag>();
		Mock.Get(leaf).Setup(x => x.IsA(branch)).Returns(true);
		Mock.Get(leaf).Setup(x => x.IsA(parent)).Returns(true);
		Mock.Get(sibling).Setup(x => x.IsA(parent)).Returns(true);
		var rule = new Mock<IRecognitionRule>();
		rule.Setup(x => x.Recognises(actor)).Returns(true);
		rule.SetupGet(x => x.RemovedTags).Returns([branch]);
		rule.SetupGet(x => x.AddedTags).Returns([]);
		var material = new Mock<ISolid>();
		material.SetupGet(x => x.Recognition).Returns(rule.Object);
		material.SetupGet(x => x.Tags).Returns([leaf]);
		material.Setup(x => x.IsA(parent)).Returns(true);
		Assert.IsTrue(material.Object.IsCraftTag(null, parent));
		Assert.IsFalse(material.Object.IsCraftTag(actor, parent));
		material.SetupGet(x => x.Tags).Returns([leaf, sibling]);
		Assert.IsTrue(material.Object.IsCraftTag(actor, parent));
		Assert.IsFalse(material.Object.IsCraftTag(actor, branch));
		material.SetupGet(x => x.Tags).Returns([leaf]);
		rule.SetupGet(x => x.AddedTags).Returns([sibling]);
		Assert.IsTrue(material.Object.IsCraftTag(actor, parent));
	}

	[TestMethod]
	public void ScoutInput_TwoLookalikes_RechecksTheOriginalSelectionWhenKnowledgeChanges()
	{
		var world = new Mock<IFuturemud>();
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
		var lore = Mock.Of<IKnowledge>(x => x.Id == 7);
		var knowledges = new All<IKnowledge>();
		knowledges.Add(lore);
		world.SetupGet(x => x.Knowledges).Returns(knowledges);
		var common = Mock.Of<ITag>(x => x.Id == 1);
		var distinct = Mock.Of<ITag>(x => x.Id == 2);
		Mock.Get(common).Setup(x => x.IsA(common)).Returns(true);
		Mock.Get(distinct).Setup(x => x.IsA(distinct)).Returns(true);
		var tags = new All<ITag>();
		tags.Add(common);
		tags.Add(distinct);
		world.SetupGet(x => x.Tags).Returns(tags);
		var rule = RecognitionRule.Load(world.Object, """{"Knowledge":7,"Add":[2],"Remove":[1]}""");
		var imitation = Mock.Of<IGameItem>(x => x.Quantity == 1 && x.Prototype.Recognition == rule);
		var genuine = Mock.Of<IGameItem>(x => x.Quantity == 1);
		Mock.Get(imitation).SetupGet(x => x.Tags).Returns([common]);
		Mock.Get(genuine).SetupGet(x => x.Tags).Returns([common]);
		actor.SetupGet(x => x.DeepContextualItems).Returns([imitation, genuine]);
		actor.SetupGet(x => x.Knowledges).Returns([]);
		var input = new TestTagInput(world.Object);
		var selection = input.ScoutInput(actor.Object).Cast<IPerceivableGroup>().ToList();
		Assert.AreEqual(2, selection.Count);
		Assert.AreSame(imitation, selection[0].Members.Single());
		var canReserve = typeof(Craft).GetMethod("CanReserve", BindingFlags.Static | BindingFlags.NonPublic)!;
		bool StillEligible() => (bool)canReserve.Invoke(null, [actor.Object, input, selection[0], null])!;

		Assert.IsTrue(StillEligible());
		actor.SetupGet(x => x.Knowledges).Returns([lore]);
		Assert.IsFalse(StillEligible());
		Assert.AreSame(genuine, input.ScoutInput(actor.Object).Cast<IPerceivableGroup>().Single().Members.Single());
		input.TargetTag = distinct;
		Assert.AreSame(imitation, input.ScoutInput(actor.Object).Cast<IPerceivableGroup>().Single().Members.Single());
		actor.SetupGet(x => x.Knowledges).Returns([]);
		Assert.IsFalse(input.ScoutInput(actor.Object).Any());
		Assert.AreSame(common, imitation.Tags.Single());
	}

	private sealed class ExactLiquidInput(IFuturemud world) : LiquidUseInput(
		new MudSharp.Models.CraftInput { Definition = "<Definition><Liquid>1</Liquid><Amount>3</Amount></Definition>" },
		Mock.Of<ICraft>(), world);

	[TestMethod]
	public void ExactLiquid_RecipePreviewsNoSpecificColour_ReservedDoseAndReloadShowActualColour()
	{
		var novice = Mock.Of<ICharacter>();
		var expert = Mock.Of<ICharacter>();
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var rule = new Mock<IRecognitionRule>();
		rule.Setup(x => x.Recognises(expert)).Returns(true);
		rule.SetupGet(x => x.Short).Returns("{0} dusk dye");
		var violet = Mock.Of<IColour>(x => x.Name == "violet" && x.Id == 3);
		var dye = Mock.Of<ILiquid>(x => x.Id == 1 && x.Recognition == rule.Object &&
			x.MaterialDescription == "{0} fluid" && x.DisplayColour == Telnet.Cyan);
		Mock.Get(dye).Setup(x => x.LiquidCountsAs(dye)).Returns(true);
		world.Setup(x => x.Liquids.Get(1)).Returns(dye);
		world.Setup(x => x.Colours.Get(3)).Returns(violet);
		world.Setup(x => x.UnitManager.DescribeMostSignificantExact(3, UnitType.FluidVolume, It.IsAny<IPerceiver>())).Returns("3 measures");
		var input = new ExactLiquidInput(world.Object);
		Assert.AreEqual("3 measures of coloured fluid", input.HowSeen(novice).StripANSIColour());
		Assert.AreEqual("3 measures of coloured dusk dye", input.HowSeen(expert).StripANSIColour());
		var mix = new LiquidMixture(new ColourLiquidInstance(dye, violet, 5), world.Object);
		var vessel = Mock.Of<ILiquidContainer>(x => x.IsOpen && x.LiquidMixture == mix && x.LiquidVolume == 5);
		var item = Mock.Of<IGameItem>(x => x.GetItemType<ILiquidContainer>() == vessel);
		var taken = input.ReserveInput(new PerceivableGroup([item]));
		Assert.AreEqual(2.0, mix.TotalVolume);
		foreach (var data in new[] { taken, input.LoadDataFromXml(taken.SaveToXml(), world.Object) })
		{
			Assert.AreEqual("3 measures of violet fluid", data.Perceivable.HowSeen(novice, colour: false));
			Assert.AreEqual("3 measures of violet dusk dye", data.Perceivable.HowSeen(expert, colour: false));
		}
	}

	[TestMethod]
	public void LiquidTag_ReservationTakesOnlyRecognisedPortion()
	{
		var actor = Mock.Of<ICharacter>();
		var tag = new Mock<ITag>();
		tag.Setup(x => x.IsA(tag.Object)).Returns(true);
		var rule = new Mock<IRecognitionRule>();
		rule.Setup(x => x.Recognises(actor)).Returns(true);
		rule.SetupGet(x => x.AddedTags).Returns([tag.Object]);
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		world.Setup(x => x.Tags.Get(1)).Returns(tag.Object);
		var dye = Mock.Of<ILiquid>(x => x.Recognition == rule.Object && x.MaterialDescription == "dye" && x.DisplayColour == Telnet.Green);
		var other = Mock.Of<ILiquid>(x => x.MaterialDescription == "clear" && x.DisplayColour == Telnet.White);
		var mix = new LiquidMixture(other, 5, world.Object);
		mix.AddLiquid(new LiquidMixture(dye, 4, world.Object));
		var item = new Mock<IGameItem>();
		item.SetupGet(x => x.Gameworld).Returns(world.Object);
		var vessel = Mock.Of<ILiquidContainer>(x => x.IsOpen && x.LiquidMixture == mix && x.Parent == item.Object);
		item.Setup(x => x.GetItemType<ILiquidContainer>()).Returns(vessel);
		ICraftInput input = new TestLiquidInput(world.Object);
		Assert.IsFalse(input.IsInput(item.Object));
		Assert.IsTrue(input.IsInputForActor(item.Object, actor));
		var consumed = (ICraftInputConsumeLiquidData)input.ReserveInput(new PerceivableGroup([item.Object]), null!, actor);
		Assert.AreEqual(3.0, consumed.ConsumedMixture.TotalVolume);
		Assert.AreSame(dye, consumed.ConsumedMixture.Instances.Single().Liquid);
		Assert.AreEqual(6.0, mix.TotalVolume);
		Assert.AreEqual(5.0, mix.Instances.Single(x => x.Liquid == other).Amount);
		Assert.Throws<System.InvalidOperationException>(() =>
			input.ReserveInput(new PerceivableGroup([item.Object]), null!, actor));
		Assert.AreEqual(6.0, mix.TotalVolume);
	}

	private sealed class TestLiquidInput(IFuturemud world) : LiquidTagUseInput(
		new MudSharp.Models.CraftInput { Definition = "<Definition><Tag>1</Tag><Amount>3</Amount></Definition>" },
		Mock.Of<ICraft>(), world);

	private sealed class TestTagInput(IFuturemud world) : TagInput(
		new MudSharp.Models.CraftInput
		{
			Definition = "<Definition><TargetTagId>1</TargetTagId><Quantity>1</Quantity></Definition>"
		}, Mock.Of<ICraft>(), world);
}
