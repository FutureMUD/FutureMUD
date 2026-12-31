#nullable enable
using MudSharp.RPG.Checks;
using System;
using System.Globalization;
using System.Xml.Linq;

namespace MudSharp.Economy;

/// <summary>A transferable observation. Difficulty is the grade when observed, before the reader's decay.</summary>
public readonly record struct MarketSurvey(long MarketId, long CalendarId, long ClockId, long Ticks, Difficulty Stage)
{
	public bool IsValid => MarketId > 0 && CalendarId > 0 && ClockId > 0 &&
	                       Stage is >= Difficulty.Automatic and <= Difficulty.Impossible;

	public XElement ToXml() => new("Survey",
		new XAttribute("version", 1), new XAttribute("market", MarketId), new XAttribute("calendar", CalendarId),
		new XAttribute("clock", ClockId), new XAttribute("ticks", Ticks), new XAttribute("stage", (int)Stage));

	public static bool TryParse(XElement? element, out MarketSurvey survey)
	{
		survey = default;
		if (element?.Name != "Survey" || (string?)element.Attribute("version") != "1" ||
		    !long.TryParse((string?)element.Attribute("market"), NumberStyles.None, CultureInfo.InvariantCulture, out var market) ||
		    !long.TryParse((string?)element.Attribute("calendar"), NumberStyles.None, CultureInfo.InvariantCulture, out var calendar) ||
		    !long.TryParse((string?)element.Attribute("clock"), NumberStyles.None, CultureInfo.InvariantCulture, out var clock) ||
		    !long.TryParse((string?)element.Attribute("ticks"), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var ticks) ||
		    !int.TryParse((string?)element.Attribute("stage"), NumberStyles.None, CultureInfo.InvariantCulture, out var stage))
		{
			return false;
		}

		var candidate = new MarketSurvey(market, calendar, clock, ticks, (Difficulty)stage);
		if (!candidate.IsValid)
		{
			return false;
		}

		survey = candidate;
		return true;
	}
}
