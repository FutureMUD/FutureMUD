#nullable enable
using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Economy;
using MudSharp.GameItems.Interfaces;
using MudSharp.RPG.Checks;
using MudSharp.Work.Crafts;
using MudSharp.Work.Crafts.Inputs;
using MudSharp.Work.Crafts.Products;
using MudSharp.Work.Crafts.Tools;

namespace MudSharp_Unit_Tests.Crafts;

[TestClass]
public class CraftArgumentTests
{
	private static ICraft Craft(params CraftArgumentDefinition[] definitions)
	{
		var craft = new Mock<ICraft>();
		craft.SetupGet(x => x.Name).Returns("market report");
		craft.SetupGet(x => x.CraftArgumentDefinitions).Returns(definitions);
		craft.SetupGet(x => x.Inputs).Returns([]);
		craft.SetupGet(x => x.Products).Returns([]);
		craft.SetupGet(x => x.FailProducts).Returns([]);
		return craft.Object;
	}

	[TestMethod]
	public void Resolve_QuotedValuesAndKeywords_PreservesTheWholeValue()
	{
		var craft = Craft(new CraftArgumentDefinition("market", "for", "text", true, "Market name"),
			new("recipient", "to", "text", false, "Recipient"));
		var result = CraftArgumentService.Resolve(Mock.Of<ICharacter>(), [craft],
			"\"market report\" for \"Town for Two\" to \"Old Hill\"", out var args, out var error);
		Assert.AreSame(craft, result);
		Assert.AreEqual(string.Empty, error);
		Assert.AreEqual("Town for Two", args["market"].Value);
		Assert.AreEqual("Old Hill", args["recipient"].Value);
	}

	[TestMethod]
	public void Resolve_QuotedCraftName_FixesTheBoundaryEvenWhenAnotherCraftHasALongerName()
	{
		var report = Craft(new CraftArgumentDefinition("market", "for", "text", true, "Market name"));
		var festival = Craft();
		Mock.Get(festival).SetupGet(x => x.Name).Returns("market report for Hillford festival");
		var actor = Mock.Of<ICharacter>();
		var result = CraftArgumentService.Resolve(actor, [festival, report],
			"\"market report\" for Hillford", out var args, out var error);
		Assert.AreSame(report, result);
		Assert.AreEqual(string.Empty, error);
		Assert.AreEqual("Hillford", args["market"].Value);
		Assert.IsNull(CraftArgumentService.Resolve(actor, [festival, report], "market report for Hillford", out _, out error));
		StringAssert.Contains(error, "quotes");
		Assert.AreSame(festival, CraftArgumentService.Resolve(actor, [festival, report],
			"market report for Hillford festival", out args, out error));
		Assert.AreEqual(0, args.Count);
		Assert.AreEqual(string.Empty, error);
	}

	[TestMethod]
	public void Resolve_QuotedValueEndsAtClosingQuote_RejectsUnknownTrailingArguments()
	{
		var craft = Craft(new CraftArgumentDefinition("market", "for", "text", true, "Market name"));
		CraftArgumentService.Resolve(Mock.Of<ICharacter>(), [craft],
			"\"market report\" for \"Old Town\" with paper", out var args, out var error);
		Assert.AreEqual(0, args.Count);
		StringAssert.Contains(error, "unknown");
	}

	[TestMethod]
	public void Resolve_MissingRepeatedOrMalformedArguments_Refuses()
	{
		var craft = Craft(new CraftArgumentDefinition("market", "for", "text", true, "Market name"));
		foreach (var command in new[] { "market report", "market report for", "market report for A for B",
			         "market report for \"unfinished" })
		{
			CraftArgumentService.Resolve(Mock.Of<ICharacter>(), [craft], command, out _, out var error);
			Assert.IsFalse(string.IsNullOrWhiteSpace(error), command);
		}
	}

	[TestMethod]
	public void SharedArgument_InputAndProductResolveOnceAndValidateTheSameSavedValue()
	{
		var definition = new CraftArgumentDefinition("market", "for", "text", true, "Market name");
		var craft = Mock.Get(Craft());
		craft.CallBase = true;
		var input = new Mock<ICraftInput> { CallBase = true };
		var product = new Mock<ICraftProduct> { CallBase = true };
		input.SetupGet(x => x.CraftArgumentDefinitions).Returns([definition]);
		product.SetupGet(x => x.CraftArgumentDefinitions).Returns([definition with { Help = "Report subject" }]);
		craft.SetupGet(x => x.Inputs).Returns([input.Object]);
		craft.SetupGet(x => x.Products).Returns([product.Object]);
		var actor = Mock.Of<ICharacter>();
		Assert.IsTrue(CraftArgumentService.TryDefinitions(craft.Object, out var definitions, out var error), error);
		Assert.AreEqual(1, definitions.Count);
		Assert.AreSame(craft.Object, CraftArgumentService.Resolve(actor, [craft.Object],
			"\"market report\" for \"Hill Town\"", out var args, out error), error);
		Assert.IsTrue(CraftArgumentService.Prepare(craft.Object, actor, args, false, out var prepared, out error), error);
		var xml = CraftArgumentService.Save(prepared, 77);
		Assert.IsTrue(CraftArgumentService.TryLoad(xml, out var loaded, out var author));
		Assert.AreEqual(77L, author);
		Assert.AreEqual("Hill Town", loaded["market"].Value);
		Assert.IsTrue(CraftArgumentService.ValidatePrepared(craft.Object, actor, loaded, out error), error);
		input.Verify(x => x.ValidatePreparedCraftArguments(actor, loaded, out It.Ref<string>.IsAny), Times.Once);
		product.Verify(x => x.ValidatePreparedCraftArguments(actor, loaded, out It.Ref<string>.IsAny), Times.Once);
		product.SetupGet(x => x.CraftArgumentDefinitions).Returns([definition with { Required = false }]);
		Assert.IsFalse(CraftArgumentService.TryDefinitions(craft.Object, out _, out _));
		Assert.IsFalse(CraftArgumentService.ValidatePrepared(craft.Object, actor, loaded, out _));
	}

	[TestMethod]
	public void ValidateWorkpiece_RejectsAnotherAuthorOrDamagedOrMissingBindings()
	{
		var craft = Mock.Get(Craft(new CraftArgumentDefinition("market", "for", "text", true, "Market")));
		craft.CallBase = true;
		craft.SetupGet(x => x.RequiresOriginalCraftAuthor).Returns(true);
		var work = new Mock<IActiveCraftGameItemComponent>();
		work.SetupGet(x => x.CraftArgumentAuthorId).Returns(77);
		var author = Mock.Of<ICharacter>(x => x.Id == 77);
		Assert.IsFalse(CraftArgumentService.ValidateWorkpiece(craft.Object, author, work.Object, out _));
		work.SetupGet(x => x.CraftArguments).Returns(new Dictionary<string, CraftArgumentValue>
		{
			["market"] = new("market", "text", "Hillford")
		});
		Assert.IsTrue(CraftArgumentService.ValidateWorkpiece(craft.Object, author, work.Object, out var reason), reason);
		Assert.IsFalse(CraftArgumentService.ValidateWorkpiece(craft.Object, Mock.Of<ICharacter>(x => x.Id == 78),
			work.Object, out reason));
		StringAssert.Contains(reason, "original author");
		work.SetupGet(x => x.HasInvalidCraftArguments).Returns(true);
		Assert.IsFalse(CraftArgumentService.ValidateWorkpiece(craft.Object, author, work.Object, out _));
	}

	[TestMethod]
	public void Validate_ConflictingDeclarationsOrChangedResolver_Refuses()
	{
		var conflict = Craft(new CraftArgumentDefinition("market", "for", "text", true, ""), new("recipient", "for", "text", true, ""));
		Assert.IsFalse(CraftArgumentService.TryDefinitions(conflict, out _, out _));
		var craft = Craft(new CraftArgumentDefinition("market", "for", "text", true, ""));
		Assert.IsFalse(CraftArgumentService.Validate(craft,
			new Dictionary<string, CraftArgumentValue> { ["market"] = new("market", "other", "Town") }, out _));
		Assert.IsFalse(CraftArgumentService.Validate(craft, new Dictionary<string, CraftArgumentValue>(), out _));
	}

	[TestMethod]
	public void Bindings_RoundTripFrozenDataAndAuthor_RejectsDamagedPayloads()
	{
		var data = new XElement("Report", new XElement("Survey", 42));
		var original = new Dictionary<string, CraftArgumentValue> { ["market"] = new("market", "text", "12", data) };
		var xml = CraftArgumentService.Save(original, 77);
		Assert.IsTrue(CraftArgumentService.TryLoad(xml, out var loaded, out var author));
		Assert.AreEqual(77L, author);
		Assert.IsTrue(XNode.DeepEquals(data, loaded["market"].Data));
		Assert.AreNotSame(data, loaded["market"].Data);
		xml.Add(new XElement(xml.Element("Argument")!));
		Assert.IsFalse(CraftArgumentService.TryLoad(xml, out _, out _));
		Assert.IsFalse(CraftArgumentService.TryLoad(new XElement("CraftArguments", new XAttribute("invalid", true)), out _, out _));
	}

	[TestMethod]
	public void BlankPaper_AcceptsOnlyOneUntitledUnwrittenSheet()
	{
		Assert.IsTrue(BlankPaperInput.IsBlankSheetState(1, null, 0, 1));
		Assert.IsFalse(BlankPaperInput.IsBlankSheetState(2, null, 0, 1));
		Assert.IsFalse(BlankPaperInput.IsBlankSheetState(1, "A letter", 0, 1));
		Assert.IsFalse(BlankPaperInput.IsBlankSheetState(1, null, 1, 1));
		Assert.IsFalse(BlankPaperInput.IsBlankSheetState(1, null, 0, 2));
	}

	[TestMethod]
	public void WritingTool_RequiresPrimedPaperCompatibleImplement()
	{
		var implement = new Mock<IWritingImplement>();
		implement.SetupGet(x => x.WritingImplementType).Returns(WritingImplementType.Pencil);
		implement.SetupGet(x => x.Primed).Returns(false);
		Assert.IsFalse(WritingTool.CanWriteOnPaper(implement.Object));
		implement.SetupGet(x => x.Primed).Returns(true);
		Assert.IsTrue(WritingTool.CanWriteOnPaper(implement.Object));
		foreach (var type in new[] { WritingImplementType.ComputerStylus, WritingImplementType.Stylus, WritingImplementType.Chisel })
		{
			implement.SetupGet(x => x.WritingImplementType).Returns(type);
			Assert.IsFalse(WritingTool.CanWriteOnPaper(implement.Object));
		}
		Assert.IsFalse(WritingTool.CanWriteOnPaper(null));
	}

	[TestMethod]
	public void MarketReport_FrozenDataMustMatchItsMarketAndWriting()
	{
		var survey = new MarketSurvey(12, 3, 4, 1234, Difficulty.Easy);
		var report = new XElement("Report", new XAttribute("language", 5), new XAttribute("script", 6),
			new XAttribute("style", 0), survey.ToXml(), new XElement("Text", "Market report"));
		var values = new Dictionary<string, CraftArgumentValue>
		{
			["market"] = new("market", "marketreport", "12", new XElement("Data", report))
		};
		Assert.IsTrue(MarketReportProduct.TryReadPrepared(values, out var loaded, out var language, out var script, out _, out var text));
		Assert.AreEqual(survey, loaded);
		Assert.AreEqual(5L, language);
		Assert.AreEqual(6L, script);
		Assert.AreEqual("Market report", text);
		values["market"] = values["market"] with { Value = "13" };
		Assert.IsFalse(MarketReportProduct.TryReadPrepared(values, out _, out _, out _, out _, out _));
		values["market"] = values["market"] with { Value = "12" };
		report.SetAttributeValue("script", "invalid");
		values["market"] = values["market"] with { Data = new XElement("Data", report) };
		Assert.IsFalse(MarketReportProduct.TryReadPrepared(values, out _, out _, out _, out _, out _));
	}
}
