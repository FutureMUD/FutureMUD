#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using MudSharp.Database;
using MudSharp.Models;

namespace DatabaseSeeder.Seeders;

public partial class TimeSeeder
{
	private static readonly string[] StockClockAliases = ["UTC", "Ecclesiastical", "Italian", "Italian-Fixed", "Decimal", "Armageddon"];

	private static string[] ClockTokens(string answer) =>
		answer.ToLowerInvariant().Split([' ', ',', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries);

	private static (bool Success, string Error) ValidateClocks(string answer)
	{
		var tokens = ClockTokens(answer);
		if (tokens.Length == 0) return (false, "Select at least one clock.");
		foreach (var token in tokens)
		{
			if (token is not ("default" or "utc" or "ecclesiastical" or "italian" or "italian-fixed"))
				return (false, $"Unknown clock '{token}'. Choose default, utc, ecclesiastical, italian or italian-fixed.");
		}

		return (true, string.Empty);
	}

	private static IEnumerable<string> ParseClocks(string answer, string mode)
	{
		var (valid, error) = ValidateClocks(answer);
		if (!valid) throw new ArgumentException(error, nameof(answer));
		var standard = mode switch
		{
			"armageddon" => "armageddon",
			"republicain" => "decimal",
			_ => "utc"
		};
		var choices = ClockTokens(answer).Select(x => x == "default" ? standard : x);
		return (standard == "utc" ? choices : choices.Prepend(standard)).Distinct();
	}

	private static Clock InstallClock(FuturemudDatabaseContext context, string choice, string rate)
	{
		var (alias, description, zone, zoneName) = choice switch
		{
			"utc" => ("UTC", "Universal Time Clock", "UTC", "Universal Time Clock (UTC)"),
			"ecclesiastical" => ("Ecclesiastical", "Ecclesiastical Time", "ECT", "Ecclesiastical Time"),
			"italian" => ("Italian", "Italian Hours", "IT", "Italian Sunset Time"),
			"italian-fixed" => ("Italian-Fixed", "Fixed Italian Hours", "IFT", "Fixed Italian Time"),
			"decimal" => ("Decimal", "Decimal Clock", "PMT", "Paris Mean Time (PMT)"),
			"armageddon" => ("Armageddon", "Zalanthan Time", "ZST", "Zalanthan Standard Time"),
			_ => throw new ArgumentOutOfRangeException(nameof(choice))
		};

		var referenceZone = choice == "italian"
			? context.Zones.OrderBy(x => x.Id).Select(x => (long?)x.Id).FirstOrDefault()
			: null;
		var definition = ClockDefinition(choice, alias, description, rate, referenceZone);
		// A renamed native clock is still owned by its existing calendar.
		var nativeCalendar = choice is "armageddon" or "decimal"
			? context.Calendars.AsEnumerable().FirstOrDefault(x => string.Equals(CalendarAlias(x.Definition),
				choice == "decimal" ? "republicain" : "armageddon", StringComparison.OrdinalIgnoreCase))
			: null;
		var clock = nativeCalendar is null
			? EnsureClock(context, definition.ToString())
			: context.Clocks.Find(nativeCalendar.FeedClockId) ??
			  throw new InvalidOperationException("The installed calendar's feed clock is missing.");
		// MySQL allocates the clock key on insert. Timezone matching must use the real key.
		context.SaveChanges();
		var timezone = EnsureTimezone(context, clock, zone, zoneName, 0, 0);
		if (choice == "utc")
		{
			EnsureTimezone(context, clock, "AEST", "Australian Eastern Standard Time", 10, 0);
			EnsureTimezone(context, clock, "AEDT", "Australian Eastern Daylight Time", 11, 0);
		}
		context.SaveChanges();
		if (!context.Timezones.Any(x => x.Id == clock.PrimaryTimezoneId && x.ClockId == clock.Id))
			clock.PrimaryTimezoneId = timezone.Id;

		return clock;
	}

	private static XElement ClockDefinition(string choice, string alias, string description, string rate, long? referenceZone)
	{
		var hours = 24;
		var units = 60;
		var digits = 0;
		var noZero = true;
		var shortMask = "$j:$m:$s $i";
		var longMask = "$c $i";
		string[] names = ["a.m", "p.m"];
		string[] longNames = ["in the morning", "in the afternoon"];
		(int Start, string Name)[] intervals = [(-2, "night"), (4, "morning"), (12, "afternoon"), (18, "evening")];
		XElement? sunset = null;
		switch (choice)
		{
			case "ecclesiastical":
				intervals = [(0, "Matins"), (5, "Lauds"), (6, "Prime"), (9, "Terce"), (12, "Sext"),
					(15, "None"), (18, "Vespers"), (21, "Compline")];
				shortMask = longMask = "$i";
				names = Enumerable.Range(0, hours).Select(hour => intervals.Last(x => x.Start <= hour).Name).ToArray();
				longNames = names.Select(name => $"during {name}").ToArray();
				break;
			case "italian":
			case "italian-fixed":
				shortMask = "$j:$m:$s";
				longMask = "$c by Italian reckoning";
				names = ["Italian hours"];
				longNames = ["by Italian reckoning"];
				sunset = new XElement("Sunset", new XAttribute("minutes", 18 * 60),
					choice == "italian" ? new XAttribute("zone", referenceZone ?? 0) : null);
				break;
			case "decimal":
				hours = 10;
				units = 100;
				shortMask = "$jh$mm$ss";
				longMask = "$c";
				names = ["o'clock"];
				longNames = ["of the clock"];
				intervals = [(-1, "night"), (2, "morning"), (5, "afternoon"), (7, "evening")];
				break;
			case "armageddon":
				hours = 9;
				digits = 1;
				noZero = false;
				shortMask = "$h:$m:$s";
				longMask = "$i";
				names = longNames = ArmageddonHours;
				intervals = names.Select((name, index) => (index, name)).ToArray();
				break;
		}

		return new XElement("Clock",
			new XElement("Alias", alias), new XElement("Description", description),
			new XElement("ShortDisplayString", shortMask),
			new XElement("SuperDisplayString", choice == "ecclesiastical" ? "$i ($h:$m:$s $t)" : $"{shortMask} $t"),
			new XElement("LongDisplayString", longMask),
			new XElement("SecondsPerMinute", units), new XElement("MinutesPerHour", units),
			new XElement("HoursPerDay", hours), new XElement("InGameSecondsPerRealSecond", rate),
			new XElement("SecondFixedDigits", 2), new XElement("MinuteFixedDigits", 2),
			new XElement("HourFixedDigits", digits), new XElement("NoZeroHour", noZero),
			new XElement("NumberOfHourIntervals", names.Length),
			new XElement("HourIntervalNames", names.Select(x => new XElement("HourIntervalName", x))),
			new XElement("HourIntervalLongNames", longNames.Select(x => new XElement("HourIntervalLongName", x))),
			new XElement("CrudeTimeIntervals", intervals.Select((x, index) => new XElement("CrudeTimeInterval",
				new XAttribute("text", x.Name), new XAttribute("Lower", x.Start),
				new XAttribute("Upper", index + 1 < intervals.Length ? intervals[index + 1].Start : hours + intervals[0].Start)))),
			sunset);
	}
}
