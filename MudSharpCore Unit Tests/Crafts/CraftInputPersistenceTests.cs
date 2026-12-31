using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Work.Crafts;
using MudSharp.Work.Crafts.Inputs;
using System;
using MudSharp.RPG.Checks;
using System.Collections.Generic;
using System.Xml.Linq;

namespace MudSharp_Unit_Tests.Crafts;

[TestClass]
public class CraftInputPersistenceTests
{
	[TestMethod]
	public void TimedPackage_UseBySurvivesReloadAndCapsTheNewFoodLife()
	{
		var now = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
		var life = TimeSpan.FromHours(24);
		var xml = new XElement("Data", new XElement("UseBy", now.AddHours(3)),
			new XElement("ConsumedItems"), new XElement("Quantity", 1));
		var saved = new BaseInput.SimpleItemInputData(xml, Mock.Of<IFuturemud>()).SaveToXml();
		var restored = new BaseInput.SimpleItemInputData(saved, Mock.Of<IFuturemud>());
		Assert.AreEqual(now.AddHours(3), restored.UseBy);
		var packed = MudSharp.Work.Crafts.Products.SimpleProduct.PackedAt(now.AddHours(1), restored.UseBy, life);
		Assert.AreEqual(now.AddHours(3), packed + life);
		Assert.AreEqual(now, MudSharp.Work.Crafts.Products.SimpleProduct.PackedAt(now, now.AddDays(2), life));
		Assert.ThrowsExactly<InvalidOperationException>(() =>
			MudSharp.Work.Crafts.Products.SimpleProduct.PackedAt(now, null, life));
	}

	[TestMethod]
	public void MissingReservedItem_DoesNotCrashLoadAndSourceGradeIsStillRecorded()
	{
		var xml = XElement.Parse("<Data><ConsumedItems><ConsumedItem>27</ConsumedItem></ConsumedItems>" +
			"<SourceCondition>0.75</SourceCondition><SourceQuality>" + (int)ItemQuality.Poor +
			"</SourceQuality><Quantity>1</Quantity></Data>");
		var world = Mock.Of<IFuturemud>();
		var data = new BaseInput.SimpleItemInputData(xml, world);
		data.FinaliseLoadTimeTasks();
		Assert.AreEqual(0, data.ConsumedItems.Count);
		Assert.AreEqual(0.75, data.SourceCondition);
		Assert.AreEqual(ItemQuality.Poor, data.InputQuality);
		var reloaded = new BaseInput.SimpleItemInputData(data.SaveToXml(), world);
		Assert.AreEqual(ItemQuality.Poor, reloaded.InputQuality);
		Assert.AreEqual(0, reloaded.ConsumedItems.Count);
		reloaded.Delete();
	}
	[TestMethod]
	public void Commodity_MissingRemainderDoesNotEraseReceipt_AndOnlyMeasurableCutsAreAllowed()
	{
		var record = XElement.Parse("<Data><Original>17</Original><Consumed>18</Consumed>" +
		                            "<SourceQuality>3</SourceQuality><Weight>25</Weight></Data>");
		var data = new CommodityInput.CommodityInputData(record, Mock.Of<IFuturemud>());
		Assert.IsNotNull(data.Perceivable);
		Assert.AreEqual(ItemQuality.Poor, data.InputQuality);
		Assert.AreEqual(17L, (long)data.SaveToXml().Element("Original")!);
		Assert.AreEqual(18L, (long)data.SaveToXml().Element("Consumed")!);
		data.FinaliseLoadTimeTasks();
		data.Quit();
		data.Delete();

		Assert.IsTrue(GameItem.CanTransferWeight(100, 25));
		Assert.IsTrue(GameItem.CanTransferWeight(100, 100));
		Assert.IsFalse(GameItem.CanTransferWeight(100, 0));
		Assert.IsFalse(GameItem.CanTransferWeight(100, double.Epsilon));
		Assert.IsFalse(GameItem.CanTransferWeight(100, double.NaN));
		Assert.IsFalse(GameItem.CanTransferWeight(100, double.PositiveInfinity));
	}

	[TestMethod]
	public void Workpiece_SaveResumeAndSwapTool_PreservesTheRollAndOneTimeWeightedGradePerSlot()
	{
		var slot = Mock.Of<ICraftTool>(x => x.Id == 55 && x.ToolQualityWeight == 2.0);
		var heat = Mock.Of<ICraftTool>(x => x.Id == 56 && x.ToolQualityWeight == 0.0);
		var craft = new Mock<ICraft>();
		craft.SetupGet(x => x.Id).Returns(42);
		craft.SetupGet(x => x.RevisionNumber).Returns(6);
		craft.SetupGet(x => x.Tools).Returns([slot, heat]);
		var crafts = new Mock<IUneditableRevisableAll<ICraft>>();
		crafts.Setup(x => x.Get(42, 6)).Returns(craft.Object);
		var world = Mock.Of<IFuturemud>(x => x.Crafts == crafts.Object);
		var parent = Mock.Of<IGameItem>(x => x.Gameworld == world);
		var work = new TestActiveCraftComponent(parent) { Craft = craft.Object, QualityCheckOutcome = Outcome.MinorPass };
		work.ToolQuality.Record(slot, 1, ItemQuality.Poor, TimeSpan.FromSeconds(10));
		work.ToolQuality.Record(heat, 1, ItemQuality.Legendary, TimeSpan.FromSeconds(10));
		var saved = XElement.Parse(work.SaveDefinition());
		var resumed = new TestActiveCraftComponent(parent);
		resumed.LoadDefinition(saved);
		Assert.AreEqual(Outcome.MinorPass, resumed.QualityCheckOutcome);
		Assert.AreEqual((ItemQuality.Poor, 2.0), resumed.UsedToolQualities[slot]);
		resumed.ToolQuality.Record(slot, 1, ItemQuality.Legendary, TimeSpan.FromSeconds(20));
		resumed.ToolQuality.Record(slot, 2, ItemQuality.Excellent, TimeSpan.FromSeconds(20));
		Assert.AreEqual(1, resumed.UsedToolQualities.Count);
		Assert.AreEqual((ItemQuality.VeryGood, 2.0), resumed.UsedToolQualities[slot]);
		var copy = (ActiveCraftGameItemComponent)resumed.Copy(parent, true);
		Assert.AreEqual(Outcome.MinorPass, copy.QualityCheckOutcome);
		Assert.AreEqual(resumed.UsedToolQualities[slot], copy.UsedToolQualities[slot]);

		saved.Element("QualityCheckOutcome")!.Remove();
		saved.Element("ToolQuality")!.Remove();
		var legacy = new TestActiveCraftComponent(parent);
		legacy.LoadDefinition(saved);
		Assert.AreEqual(Outcome.NotTested, legacy.QualityCheckOutcome);
		Assert.AreEqual(0, legacy.UsedToolQualities.Count);
	}

	[TestMethod]
    public void ActiveCraft_RoundTripsAndCopiesStandardAndLiquidConsumedInputData()
	{
		var standardXml = new XElement("Data",
			new XElement("Item", 101),
			new XElement("Quantity", 2));
		var liquidXml = new XElement("Input",
			new XElement("Liquid", 202),
			new XElement("Amount", 1.25),
			new XElement("Quality", 7),
			new XElement("Mix", new XElement("Liquid", new XAttribute("id", 202), 1.25)),
			new XElement("OriginalItem", 303));
		var taggedLiquidXml = new XElement("Input",
			new XElement("TagId", 404),
			new XElement("Amount", 2.5),
			new XElement("Quality", 5),
			new XElement("Mix", new XElement("Liquid", new XAttribute("id", 405), 2.5)),
			new XElement("OriginalItem", 505),
			new XElement("OriginalItem", 506));

		var standard = Input(1, standardXml);
		var liquid = Input(2, liquidXml);
		var taggedLiquid = Input(3, taggedLiquidXml);
		var craft = new Mock<ICraft>();
		craft.SetupGet(x => x.Id).Returns(42);
		craft.SetupGet(x => x.RevisionNumber).Returns(6);
		craft.SetupGet(x => x.Inputs).Returns([standard.Input.Object, liquid.Input.Object, taggedLiquid.Input.Object]);

		var crafts = new Mock<IUneditableRevisableAll<ICraft>>();
		crafts.Setup(x => x.Get(42, 6)).Returns(craft.Object);
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.Crafts).Returns(crafts.Object);
		var parent = new Mock<IGameItem>();
		parent.SetupGet(x => x.Gameworld).Returns(gameworld.Object);

		var source = new TestActiveCraftComponent(parent.Object) { Craft = craft.Object, HasFailed = true };
		source.ConsumedInputs[standard.Input.Object] = (standard.Data.Perceivable, standard.Data);
		source.ConsumedInputs[liquid.Input.Object] = (liquid.Data.Perceivable, liquid.Data);
		source.ConsumedInputs[taggedLiquid.Input.Object] = (taggedLiquid.Data.Perceivable, taggedLiquid.Data);

		var saved = XElement.Parse(source.SaveDefinition());
		var loaded = new TestActiveCraftComponent(parent.Object);
		loaded.LoadDefinition(saved);

		Assert.IsTrue(loaded.HasFailed);
		Assert.AreEqual(3, loaded.ConsumedInputs.Count);
        standard.Input.Verify(x => x.LoadDataFromXml(It.Is<XElement>(e => XElement.DeepEquals(e, standardXml)), gameworld.Object), Times.Once);
        liquid.Input.Verify(x => x.LoadDataFromXml(It.Is<XElement>(e => XElement.DeepEquals(e, liquidXml)), gameworld.Object), Times.Once);
        taggedLiquid.Input.Verify(x => x.LoadDataFromXml(It.Is<XElement>(e => XElement.DeepEquals(e, taggedLiquidXml)), gameworld.Object), Times.Once);

        var copy = (IActiveCraftGameItemComponent)source.Copy(parent.Object, true);

        Assert.IsTrue(copy.HasFailed);
        Assert.AreEqual(3, copy.ConsumedInputs.Count);
        standard.Input.Verify(x => x.LoadDataFromXml(It.Is<XElement>(e => XElement.DeepEquals(e, standardXml)), gameworld.Object), Times.Exactly(2));
        liquid.Input.Verify(x => x.LoadDataFromXml(It.Is<XElement>(e => XElement.DeepEquals(e, liquidXml)), gameworld.Object), Times.Exactly(2));
        taggedLiquid.Input.Verify(x => x.LoadDataFromXml(It.Is<XElement>(e => XElement.DeepEquals(e, taggedLiquidXml)), gameworld.Object), Times.Exactly(2));
	}

	[TestMethod]
	public void ReloadedLiquidUseData_HasPerceivableAndCanEnterResumeClashSolver()
	{
		var setup = LiquidWorld();
		var xml = LiquidXml("Liquid", setup.Liquid.Object.Id, setup.Container.Object.Id);

		var data = new LiquidUseInput.LiquidUseInputData(xml, setup.Gameworld.Object);

		Assert.IsNotNull(data.Perceivable);
        Assert.AreEqual(setup.Liquid.Object, data.Liquid);
        Assert.AreEqual(2.0, data.Amount);
        Assert.AreEqual(1, data.OriginalItems.Count);
        Assert.AreEqual("Data", data.SaveToXml().Name.LocalName);
        AssertResumeClashSolverAccepts(data.Perceivable);
	}

	[TestMethod]
	public void ReloadedLiquidTagUseData_HasPerceivableAndCanEnterResumeClashSolver()
	{
		var setup = LiquidWorld();
		var tag = new Mock<ITag>();
		tag.SetupGet(x => x.Id).Returns(99);
		var tags = new Mock<IUneditableAll<ITag>>();
		tags.Setup(x => x.Get(99)).Returns(tag.Object);
		setup.Gameworld.SetupGet(x => x.Tags).Returns(tags.Object);
		var xml = LiquidXml("TagId", tag.Object.Id, setup.Container.Object.Id);

		var data = new LiquidTagUseInput.LiquidUseInputData(xml, setup.Gameworld.Object);

		Assert.IsNotNull(data.Perceivable);
        Assert.AreEqual(tag.Object, data.Target);
        Assert.AreEqual(2.0, data.Amount);
        Assert.AreEqual(1, data.OriginalItems.Count);
        Assert.AreEqual("Data", data.SaveToXml().Name.LocalName);
        AssertResumeClashSolverAccepts(data.Perceivable);
	}

	private static XElement LiquidXml(string targetElement, long targetId, long containerId)
	{
		return new XElement("Input",
			new XElement(targetElement, targetId),
			new XElement("Amount", 2.0),
			new XElement("Quality", (int)ItemQuality.Good),
			new XElement("Mix", new XElement("Liquid",
				new XAttribute("id", 14),
				new XAttribute("amount", 2.0))),
			new XElement("OriginalItem", containerId));
	}

	private static (Mock<IFuturemud> Gameworld, Mock<ILiquid> Liquid, Mock<IGameItem> Container) LiquidWorld()
	{
		var liquid = new Mock<ILiquid>();
		liquid.SetupGet(x => x.Id).Returns(14);
		liquid.SetupGet(x => x.Name).Returns("soapy water");
		liquid.SetupGet(x => x.MaterialDescription).Returns("soapy water");
		liquid.SetupGet(x => x.Description).Returns("soapy water");
		liquid.SetupGet(x => x.Density).Returns(1.0);
		liquid.SetupGet(x => x.DisplayColour).Returns(Telnet.Cyan);
		var liquids = new Mock<IUneditableAll<ILiquid>>();
		liquids.Setup(x => x.Get(14)).Returns(liquid.Object);

		var container = new Mock<IGameItem>();
		container.SetupGet(x => x.Id).Returns(303);
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.Liquids).Returns(liquids.Object);
		gameworld.Setup(x => x.TryGetItem(303, false)).Returns(container.Object);
		return (gameworld, liquid, container);
	}

	private static void AssertResumeClashSolverAccepts(IPerceivable liquidPerceivable)
	{
		var liquidInput = new Mock<ICraftInput>().Object;
		var otherInput = new Mock<ICraftInput>().Object;
		var solver = new OptionSolver<ICraftInput, IPerceivable>(
			new List<IChoice<ICraftInput, IPerceivable>>
			{
				new Choice<ICraftInput, IPerceivable>(liquidInput,
					[new PerceivableOption(liquidPerceivable)]),
				new Choice<ICraftInput, IPerceivable>(otherInput,
					[new PerceivableOption(new DummyPerceivable("later input"))])
			});

		var result = solver.SolveOptions();

		Assert.IsTrue(result.Success);
		Assert.AreEqual(2, result.Solution.Count);
	}

	private static (Mock<ICraftInput> Input, TestCraftInputData Data) Input(long id, XElement xml)
	{
		var perceivable = new Mock<IPerceivable>().Object;
		var input = new Mock<ICraftInput>();
		input.SetupGet(x => x.Id).Returns(id);
		input.Setup(x => x.LoadDataFromXml(It.IsAny<XElement>(), It.IsAny<IFuturemud>()))
			.Returns((XElement _, IFuturemud _) => new TestCraftInputData(perceivable, new XElement(xml)));
		return (input, new TestCraftInputData(perceivable, xml));
	}

	private sealed class TestActiveCraftComponent(IGameItem parent)
		: ActiveCraftGameItemComponent((ActiveCraftGameItemComponentProto)null!, parent, true)
	{
		public string SaveDefinition() => SaveToXml();
		public void LoadDefinition(XElement root) => LoadFromXml(root);
	}

	private sealed class TestCraftInputData(IPerceivable perceivable, XElement xml) : ICraftInputData
	{
		public XElement SaveToXml() => new(xml);
		public IPerceivable Perceivable => perceivable;
		public ItemQuality InputQuality => ItemQuality.Standard;
		public void FinaliseLoadTimeTasks() { }
		public void Delete() { }
		public void Quit() { }
	}
}
