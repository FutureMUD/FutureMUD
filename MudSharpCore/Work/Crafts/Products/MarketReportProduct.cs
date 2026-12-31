#nullable enable
using System;
using System.Collections.Generic;
using CultureInfo = System.Globalization.CultureInfo;
using NumberStyles = System.Globalization.NumberStyles;
using System.Linq;
using System.Xml.Linq;
using MudSharp.Character;
using MudSharp.Communication.Language;
using MudSharp.Economy;
using MudSharp.Economy.Appraisal;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;
using MudSharp.Work.Crafts.Inputs;
using MudSharp.Work.Crafts.Tools;

namespace MudSharp.Work.Crafts.Products;

/// <summary>Creates an immutable report only after the final phase succeeds.</summary>
public sealed class MarketReportProduct : BaseProduct, ICraftProductOnSuccessfulCompletion, ICraftArgumentConsumer
{
	private const string MarketArgument = "market";
	private long _prototypeId;
	public override string ProductType => "MarketReport";

	private MarketReportProduct(CraftProduct product, ICraft craft, IFuturemud world) : base(product, craft, world)
	{
		_prototypeId = (long?)XElement.Parse(product.Definition).Element("Prototype") ?? 0;
	}

	private MarketReportProduct(ICraft craft, IFuturemud world, bool fail) : base(craft, world, fail) { }

	public static void RegisterCraftProduct()
	{
		CraftProductFactory.RegisterCraftProductType("MarketReport", (product, craft, world) => new MarketReportProduct(product, craft, world));
		CraftProductFactory.RegisterCraftProductTypeForBuilders("marketreport", (craft, world, fail) => new MarketReportProduct(craft, world, fail));
		CraftArgumentService.RegisterResolver("marketreport", (actor, text) =>
		{
			if (!MarketKnowledge.TrySurveyForReport(actor, text, true, out var survey, out _))
				return (null, "You cannot prepare a report for that market.");
			return (survey.MarketId.ToString(CultureInfo.InvariantCulture), null);
		});
	}

	IEnumerable<CraftArgumentDefinition> ICraftArgumentConsumer.CraftArgumentDefinitions =>
		[new(MarketArgument, "for", "marketreport", true, "Choose a market you have surveyed.")];
	bool ICraftArgumentConsumer.RequiresOriginalCraftAuthor => true;

	bool ICraftArgumentConsumer.PrepareCraftArguments(ICharacter actor, IDictionary<string, CraftArgumentValue> arguments,
		bool preview, out string error)
	{
		error = "Choose a market you have surveyed.";
		if (!actor.IsLiterate || actor.CurrentWritingLanguage is not { } language || actor.CurrentScript is not { } script ||
		    !actor.Languages.Contains(language) || !actor.Scripts.Contains(script))
		{
			error = "You must be literate and set a writing language and script before preparing a market report.";
			return false;
		}
		if (!arguments.TryGetValue(MarketArgument, out var value) ||
		    !MarketKnowledge.TrySurveyForReport(actor, value.Value, preview, out var survey, out error)) return false;
		var market = Gameworld.Markets.Get(survey.MarketId);
		var calendar = Gameworld.Calendars.Get(survey.CalendarId);
		var clock = Gameworld.Clocks.Get(survey.ClockId);
		if (market is null || MarketClock.SurveyDate(survey, calendar, clock) is not { } date)
		{
			error = "The survey's market or clock is unavailable.";
			return false;
		}
		if (!preview)
		{
			var text = $"Market report for {market.Name}\nSurveyed {date}.\nSurvey quality {survey.Stage.DescribeEnum(true)}.";
			var data = value.Data is null ? new XElement("Data") : new XElement(value.Data);
			if (data.Name != "Data" || data.Element("Report") is not null)
			{
				error = "The market report argument has conflicting prepared data.";
				return false;
			}
			data.Add(new XElement("Report", new XAttribute("language", language.Id), new XAttribute("script", script.Id),
				new XAttribute("style", (int)actor.WritingStyle), survey.ToXml(), new XElement("Text", text)));
			arguments[MarketArgument] = value with
			{
				Data = data
			};
		}
		error = string.Empty;
		return true;
	}

	internal static bool TryReadPrepared(IReadOnlyDictionary<string, CraftArgumentValue> arguments,
		out MarketSurvey survey, out long languageId, out long scriptId, out WritingStyleDescriptors style, out string text)
	{
		survey = default;
		languageId = scriptId = 0;
		style = default;
		text = string.Empty;
		if (!arguments.TryGetValue(MarketArgument, out var value) ||
		    !long.TryParse(value.Value, NumberStyles.None, CultureInfo.InvariantCulture, out var marketId) ||
		    value.Data?.Name != "Data" || value.Data.Element("Report") is not { } report ||
		    !MarketSurvey.TryParse(report.Element("Survey"), out survey) || survey.MarketId != marketId ||
		    !long.TryParse((string?)report.Attribute("language"), NumberStyles.None, CultureInfo.InvariantCulture, out languageId) || languageId <= 0 ||
		    !long.TryParse((string?)report.Attribute("script"), NumberStyles.None, CultureInfo.InvariantCulture, out scriptId) || scriptId <= 0 ||
		    !int.TryParse((string?)report.Attribute("style"), NumberStyles.None, CultureInfo.InvariantCulture, out var styleValue) ||
		    (string?)report.Element("Text") is not { Length: > 0 and <= 4096 } reportText) return false;
		var knownFlags = Enum.GetValues<WritingStyleDescriptors>().Aggregate(0, (mask, flag) => mask | (int)flag);
		if (styleValue < 0 || (styleValue & ~knownFlags) != 0 || string.IsNullOrWhiteSpace(reportText)) return false;
		style = (WritingStyleDescriptors)styleValue;
		text = reportText;
		return true;
	}

	bool ICraftArgumentConsumer.ValidatePreparedCraftArguments(ICharacter actor,
		IReadOnlyDictionary<string, CraftArgumentValue> arguments, out string error) =>
		ValidateSurvey(actor, arguments, out error);

	internal static bool ValidateSurvey(ICharacter actor, IReadOnlyDictionary<string, CraftArgumentValue> arguments,
		out string error)
	{
		if (!TryReadPrepared(arguments, out var survey, out var languageId, out var scriptId, out _, out _))
		{
			error = "The saved market report survey or writing is invalid.";
			return false;
		}

		if (!actor.IsLiterate || actor.Gameworld.Languages.Get(languageId) is not { } language ||
		    actor.Gameworld.Scripts.Get(scriptId) is not { } script ||
		    !actor.Languages.Contains(language) || !actor.Scripts.Contains(script))
		{
			error = "You must still be able to write in the original language and script.";
			return false;
		}

		return MarketKnowledge.CanFinishReport(actor, survey, out error);
	}

	private bool ValidPrototype(IGameItemProto? proto) => proto is not null &&
		!proto.IsItemType<StackableGameItemComponentProto>() &&
		proto.Components.Count(x => x is MarketReportGameItemComponentProto) == 1 &&
		!proto.Components.Any(x => x is IReadablePrototype && x is not MarketReportGameItemComponentProto);

	public override bool IsValid() => ValidPrototype(Gameworld.ItemProtos.Get(_prototypeId)) &&
		Craft.Products.OfType<MarketReportProduct>().Take(2).ToList() is [var report] && report == this &&
		!Craft.FailProducts.OfType<MarketReportProduct>().Any() &&
		Craft.Inputs.Count(x => x is BlankPaperInput) == 1 && Craft.Tools.Any(x => x is WritingTool);
	public override string WhyNotValid() => "A market report needs a blank-paper input, a writing tool and a non-stackable prototype with only a MarketReport readable component.";
	public override bool RefersToItemProto(long id) => _prototypeId == id;
	public override bool IsItem(IGameItem item) => item.Prototype.Id == _prototypeId;
	public override string HowSeen(IPerceiver voyeur) => $"a market report ({Gameworld.ItemProtos.Get(_prototypeId)?.ShortDescription ?? "no prototype"})";
	protected override string SaveDefinition() => new XElement("Definition", new XElement("Prototype", _prototypeId)).ToString();
	protected override string BuildingHelpText => "Use prototype <item prototype> to select the report item.";

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		if (command.PopForSwitch() is not ("prototype" or "item")) return base.BuildingCommand(actor, command);
		var proto = Gameworld.ItemProtos.GetByIdOrName(command.SafeRemainingArgument);
		if (!ValidPrototype(proto)) { actor.Send("Choose a non-stackable item with only a MarketReport readable component."); return false; }
		_prototypeId = proto!.Id;
		ProductChanged = true;
		actor.Send("The report prototype has been set.");
		return true;
	}

	public override ICraftProductData ProduceProduct(IActiveCraftGameItemComponent component, ItemQuality referenceQuality)
	{
		var proto = Gameworld.ItemProtos.Get(_prototypeId);
		if (!ValidPrototype(proto)) throw new InvalidOperationException("The report prototype is unavailable.");
		var item = proto!.CreateNew();
		item.RoomLayer = component.Parent.RoomLayer;
		if (!Gameworld.GetStaticBool("DisableCraftQualityCalculation")) item.Quality = referenceQuality;
		Gameworld.Add(item);
		return new SimpleProductData([item]);
	}

	public bool CompleteProduct(ICharacter actor, IActiveCraftGameItemComponent component, ICraftProductData data, out string reason)
	{
		reason = "The original market survey or report item is unavailable.";
		if (!TryReadPrepared(component.CraftArguments, out var survey, out var languageId, out var scriptId, out var style, out var text) ||
		    data is not ICraftProductDataWithItems items || items.Products.ToList() is not [var item] ||
		    item.GetItemType<MarketReportGameItemComponent>() is not { } componentReport) return false;
		if (componentReport.Survey is { } existing)
		{
			if (existing != survey) return false;
			reason = string.Empty;
			return true;
		}
		if (component.CraftArgumentAuthorId != actor.Id || component.HasInvalidCraftArguments ||
		    !ValidateSurvey(actor, component.CraftArguments, out reason)) return false;
		if (Gameworld.Languages.Get(languageId) is not { } language || Gameworld.Scripts.Get(scriptId) is not { } script ||
		    string.IsNullOrWhiteSpace(text))
		{
			reason = "The original writing language, script or text is unavailable.";
			return false;
		}
		var writing = new SimpleWriting(Gameworld, actor, text, language, script, style);
		if (!componentReport.Stamp(survey, writing))
		{
			Gameworld.SaveManager.Abort(writing);
			reason = "The report could not be stamped.";
			return false;
		}
		reason = string.Empty;
		return true;
	}
}
