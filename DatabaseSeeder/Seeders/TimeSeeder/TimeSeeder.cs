#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Models;
using System.Collections.Generic;
using CultureInfo = System.Globalization.CultureInfo;
using NumberStyles = System.Globalization.NumberStyles;
using System.Linq;
using System.Xml.Linq;
using System;

namespace DatabaseSeeder.Seeders;

public partial class TimeSeeder : IFoundationSeeder
{
    private static readonly string[] StockCalendarAliases =
    [
        "armageddon",
        "gregorian",
        "gregorian-us",
        "gregorian-uk",
        "gregorian-us-ce",
        "gregorian-uk-ce",
        "julian",
        "julian-english",
        "latin-7day",
        "latin-8day",
        "latin-ancient",
        "middle-earth",
        "eldarin-quenya",
        "tranquility",
        "republicain",
        "mission",
        "seasonal-360",
        "roman",
        "dwarven",
        "shire-reckoning",
        "stewards-reckoning",
        "new-reckoning",
        "orc-reckoning",
        "rivendell",
        "kings-reckoning",
        "islamic-hijri",
        "hebrew",
        "old-persian",
        "babylonian",
        "chinese-minguo",
        "chinese-lunisolar",
        "korean-dangi",
        "korean-lunisolar",
        "japanese-koki",
        "japanese-lunisolar"
    ];

    public IEnumerable<(string Id, string Question,
        Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, bool> Filter,
        Func<string, FuturemudDatabaseContext, (bool Success, string error)> Validator)> SeederQuestions =>
        new List<(string Id, string Question, Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, bool>
            Filter, Func<string, FuturemudDatabaseContext, (bool Success, string error)> Validator)>
        {
            ("secondsmultiplier", @"How many in-game seconds do you want to pass per real second?

#BLabMUD#0 used a #22:1#0 ratio
#BSOI#0, #BHarshlands#0 and #BAtonement#0 all use/used a #24:1#0 ratio
#BArmageddon#0 uses #26:1#0 with its nine-hour clock (90 real minutes/day)

What whole number of in-game seconds should be added for every 1 real second that passes? ",
                (context, answers) => ExistingClockRate(context) is null,
                (answer, context) =>
                {
                    if (!int.TryParse(answer, out int value) || value <= 0) { return (false, "You must supply a valid positive integer."); } return (true, string.Empty);
                }),
            ("mode",
                @"Choose a stock calendar. New choices are added alongside existing calendars.
Choosing an installed calendar preserves its current date and definition.
Read down each column; enter the option name.

	#Bgregorian-us#F: Gregorian, MM/DD/YYYY (AD)
	#Bgregorian-uk#F: Gregorian, DD/MM/YYYY (AD)
	#Bgregorian-us-ce#F: Gregorian, MM/DD/YYYY (CE)
	#Bgregorian-uk-ce#F: Gregorian, DD/MM/YYYY (CE)
	#Bjulian#F: Julian, 46 BC to 16th century
	#Blatin-7day#F: Latin Julian, Rome epoch, 7-day week
	#Blatin-8day#F: Latin Julian, Rome epoch, 8-day week
	#Blatin-ancient#F: Pre-reform Roman, Latin names
	#Bmiddle-earth#F: Multiple Middle-earth calendars
	#Btranquility#F: 13 x 28 days; Moon Landing epoch
	#Brepublicain#F: French Revolution; decimal clock
	#BArmageddon#F: Zalanthan: 9 hours/day; 693 days/year; named 77-year cycle
	#Bmission#F: Ship: 360-day year, 36-day month, 6-day week
	#Bseasonal-360#F: 360 days; Early/Mid/Late seasons; 6-day week
	#Bislamic-hijri#F: Crescent approximation; sunset days
	#Bhebrew#F: Calculated; postponements/leap months
	#Bold-persian#F: Solar, with epagomenal days
	#Bbabylonian#F: Regulated lunisolar approximation
	#Bchinese-minguo#F: Gregorian-derived civil calendar
	#Bchinese-lunisolar#F: Lunisolar approximation
	#Bkorean-dangi#F: Gregorian-derived civil calendar
	#Bkorean-lunisolar#F: Lunisolar approximation
	#Bjapanese-koki#F: Gregorian-derived civil calendar
	#Bjapanese-lunisolar#F: Lunisolar approximation

Lunisolar and crescent approximations use deterministic rules.", (context, answers) => true, (answer, context) =>
                {
                    switch (answer.ToLowerInvariant())
                    {
                        case "gregorian-us":
                        case "gregorian-uk":
                        case "gregorian-us-ce":
                        case "gregorian-uk-ce":
                        case "julian":
                        case "latin-7day":
                        case "latin-8day":
                        case "latin-ancient":
                        case "middle-earth":
                        case "republicain":
                        case "tranquility":
                        case "armageddon":
                        case "mission":
                        case "seasonal-360":
                        case "islamic-hijri":
                        case "hebrew":
                        case "old-persian":
                        case "babylonian":
                        case "chinese-minguo":
                        case "chinese-lunisolar":
                        case "korean-dangi":
                        case "korean-modern":
                        case "korean-lunisolar":
                        case "japanese-koki":
                        case "japanese-modern":
                        case "japanese-lunisolar":
                            return (true, string.Empty);
                    }

                    return (false, "That is not a valid selection.");
                }),
            ("clocks", @"Choose one or more clocks, separated by spaces or commas.
The first clock feeds a new calendar. Existing calendars keep their clock.
Armageddon and Republican calendars always use their native clock.

    #Bdefault#F: UTC, or the native clock for Armageddon and Republican calendars
    #Butc#F: Universal Time Clock
    #Becclesiastical#F: Canonical hours from Matins through Compline
    #Bitalian#F: Hour 24 at the reference zone's sunset (18:00 fallback)
    #Bitalian-fixed#F: Hour 24 at 18:00 every day

For example, enter #Bitalian ecclesiastical#F to install both without UTC.
Use #Bclock set sunset here#F in game to select the reference zone.",
                (_, _) => true, (answer, _) => ValidateClocks(answer)),
            ("startyear", "What starting year do you want to set up for the calendar? ", (context, answers) => true,
                (answer, context) =>
                {
                    if (!int.TryParse(answer, out int value) || value <= 0) { return (false, "You must supply a valid positive integer."); } return (true, string.Empty);
                }),
            ("ardaage", @"Which age do you want your calendars set up for? 

	#B1) First Age
	2) Second Age
	3) Third Age
	4) Fourth Age#F

Your answer: ", (context, answers) => answers["mode"].EqualTo("middle-earth"), (answer, context) =>
            {
                if (!uint.TryParse(answer, out uint value) || value <= 0 || value > 4) { return (false, "You must answer between 1 and 4."); } return (true, string.Empty);
            })
        };

    public string SeedData(FuturemudDatabaseContext context, IReadOnlyDictionary<string, string> questionAnswers)
    {
        var rate = ExistingClockRate(context) ??
                   int.Parse(questionAnswers["secondsmultiplier"], CultureInfo.InvariantCulture)
                       .ToString(CultureInfo.InvariantCulture);
        var mode = questionAnswers["mode"].ToLowerInvariant();
        var choices = ParseClocks(questionAnswers.GetValueOrDefault("clocks", "default"), mode);
        using var transaction = context.Database.BeginTransaction();
        var clocks = choices.Select(choice => InstallClock(context, choice, rate)).ToList();
        var clock = clocks[0];
        string primaryCalendarAlias = ResolvePrimaryCalendarAlias(context, questionAnswers["mode"]);

        switch (mode)
        {
            case "gregorian-us":
                SetupGregorian(context, primaryCalendarAlias, true, false, clock, questionAnswers);
                break;
            case "gregorian-uk":
                SetupGregorian(context, primaryCalendarAlias, false, false, clock, questionAnswers);
                break;
            case "gregorian-us-ce":
                SetupGregorian(context, primaryCalendarAlias, true, true, clock, questionAnswers);
                break;
            case "gregorian-uk-ce":
                SetupGregorian(context, primaryCalendarAlias, false, true, clock, questionAnswers);
                break;
            case "julian":
                SetupJulian(context, primaryCalendarAlias, clock, questionAnswers);
                break;
            case "latin-ancient":
                SetupLatinAncient(context, primaryCalendarAlias, clock, questionAnswers);
                break;
            case "latin-7day":
                SetupLatin(context, primaryCalendarAlias, clock, questionAnswers, false);
                break;
            case "latin-8day":
                SetupLatin(context, primaryCalendarAlias, clock, questionAnswers, true);
                break;
            case "middle-earth":
                SetupMiddleEarth(context, clock, questionAnswers);
                break;
            case "tranquility":
                SetupTranquility(context, clock, questionAnswers);
                break;
            case "mission":
                SetupMissionCalendar(context, clock, questionAnswers);
                break;
            case "seasonal-360":
                SetupSeasonal360Calendar(context, clock, questionAnswers);
                break;
            case "islamic-hijri":
                SetupIslamicHijri(context, clock, questionAnswers);
                break;
            case "hebrew":
                SetupHebrew(context, clock, questionAnswers);
                break;
            case "old-persian":
                SetupOldPersian(context, clock, questionAnswers);
                break;
            case "babylonian":
                SetupBabylonian(context, clock, questionAnswers);
                break;
            case "chinese-minguo":
                SetupChineseMinguo(context, clock, questionAnswers);
                break;
            case "chinese-lunisolar":
                SetupChineseLunisolar(context, clock, questionAnswers);
                break;
            case "korean-dangi":
            case "korean-modern":
                SetupKoreanDangi(context, clock, questionAnswers);
                break;
            case "korean-lunisolar":
                SetupKoreanLunisolar(context, clock, questionAnswers);
                break;
            case "japanese-koki":
            case "japanese-modern":
                SetupJapaneseKoki(context, clock, questionAnswers);
                break;
            case "japanese-lunisolar":
                SetupJapaneseLunisolar(context, clock, questionAnswers);
                break;
            case "armageddon":
                SetupArmageddonCalendar(context, clock, questionAnswers);
                break;
            case "republicain":
                SetupFrenchRepublican(context, clock, questionAnswers);
                break;
            default:
                throw new InvalidOperationException(@"Invalid selection for ""mode"" in TimeSeeder.");
        }

        context.SaveChanges();

        Calendar primaryCalendar = context.Calendars.Local.FirstOrDefault(x =>
                string.Equals(CalendarAlias(x.Definition), primaryCalendarAlias, StringComparison.OrdinalIgnoreCase)) ??
            context.Calendars
                .AsEnumerable()
                .First(x => string.Equals(CalendarAlias(x.Definition), primaryCalendarAlias, StringComparison.OrdinalIgnoreCase));
        if (clocks.All(x => x.Id != primaryCalendar.FeedClockId))
        {
            clocks.Add(context.Clocks.Find(primaryCalendar.FeedClockId) ??
                       throw new InvalidOperationException("The installed calendar's feed clock is missing."));
        }

        SyncShardAndZoneTimeBindings(context, primaryCalendar, clocks);

        context.SaveChanges();
        transaction.Commit();

        return "Successfully set up clock and calendar.";
    }

    public ShouldSeedResult ShouldSeedData(FuturemudDatabaseContext context)
    {
        if (!context.Accounts.Any())
        {
            return ShouldSeedResult.PrerequisitesNotMet;
        }

        var stockClocks = context.Clocks.AsEnumerable()
            .Where(x => StockClockAliases.Contains(ClockAlias(x.Definition) ?? string.Empty, StringComparer.OrdinalIgnoreCase))
            .ToList();
        bool hasStockCalendar = context.Calendars
            .Select(x => x.Definition)
            .AsEnumerable()
            .Any(x => StockCalendarAliases.Contains(CalendarAlias(x) ?? string.Empty, StringComparer.OrdinalIgnoreCase));

        return SeederRepeatabilityHelper.ClassifyByPresence(
        [
            stockClocks.Count > 0,
            stockClocks.Any(clock => context.Timezones.Any(x => x.ClockId == clock.Id && x.Id == clock.PrimaryTimezoneId)),
            hasStockCalendar
        ]);
    }

    public bool SafeToRunMoreThanOnce => true;
    public int SortOrder => 5;
    public string Name => "Time Seeder";
    public string Tagline => "Sets up Calendars and Clocks";

    public string FullDescription =>
        "Install one or more clocks and their timezones alongside a calendar. Run again to add more clocks or calendars without resetting existing dates or times.";

    private static string? ExistingClockRate(FuturemudDatabaseContext context)
    {
        // Prefer the world UTC clock, then the oldest usable clock (including Armageddon-only worlds).
        return context.Clocks.OrderBy(x => x.Id)
            .Select(x => x.Definition)
            .AsEnumerable()
            .Select(x => XElement.Parse(x))
            .OrderByDescending(x => string.Equals(x.Element("Alias")?.Value, "UTC", StringComparison.OrdinalIgnoreCase))
            .Select(ReadClockRate)
            .FirstOrDefault(x => x is not null);
    }

    private static string? ReadClockRate(XElement clock)
    {
        var value = clock.Element("InGameSecondsPerRealSecond")?.Value;
        return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var rate) &&
               double.IsFinite(rate) && rate > 0 ? value : null;
    }

    private static string ResolvePrimaryCalendarAlias(FuturemudDatabaseContext context, string mode)
    {
        mode = mode.ToLowerInvariant();
        var legacyAlias = mode switch
        {
            "gregorian-us" or "gregorian-uk" or "gregorian-us-ce" or "gregorian-uk-ce" => "gregorian",
            "julian" or "latin-ancient" or "latin-7day" or "latin-8day" => "julian",
            _ => null
        };

        if (legacyAlias is null)
        {
            return mode switch
            {
                "middle-earth" => "eldarin-quenya",
                "korean-modern" => "korean-dangi",
                "japanese-modern" => "japanese-koki",
                _ => mode
            };
        }

        // Older installs shared an alias across variants. Keep that row and its references intact.
        var legacy = context.Calendars.Select(x => x.Definition)
            .AsEnumerable()
            .Select(x => XElement.Parse(x))
            .FirstOrDefault(x => string.Equals(x.Element("alias")?.Value, legacyAlias, StringComparison.OrdinalIgnoreCase));
        if (legacy is null)
        {
            return mode;
        }

        if (legacyAlias == "gregorian")
        {
            var region = legacy.Element("shortstring")?.Value.StartsWith("$mo", StringComparison.Ordinal) == true
                ? "us" : "uk";
            var era = legacy.Element("modernerashortstring")?.Value == "CE" ? "-ce" : "";
            return mode == $"gregorian-{region}{era}" ? legacyAlias : mode;
        }

        var months = legacy.Element("months")?.Elements("month").Elements("alias");
        if (months?.Any(x => x.Value == "ianuarius") != true)
        {
            return mode;
        }

        var latinMode = months.Any(x => x.Value == "quintilis") ? "latin-ancient"
            : legacy.Element("weekdays")?.Elements("weekday").Count() == 8 ? "latin-8day" : "latin-7day";
        return mode == latinMode ? legacyAlias : mode == "julian" ? "julian-english" : mode;
    }

    private static string? ClockAlias(string definition)
    {
        return TryReadElementValue(definition, "Alias");
    }

    private static string? CalendarAlias(string definition)
    {
        return TryReadElementValue(definition, "alias");
    }

    private static string? TryReadElementValue(string definition, string elementName)
    {
        XElement root = XElement.Parse(definition);
        return root.Descendants()
            .FirstOrDefault(x => x.Name.LocalName.Equals(elementName, StringComparison.OrdinalIgnoreCase))
            ?.Value;
    }

    private static Clock EnsureClock(FuturemudDatabaseContext context, string definition)
    {
        string alias = ClockAlias(definition) ?? throw new InvalidOperationException("Clock definitions must declare an alias.");
        Clock clock = context.Clocks.Local.FirstOrDefault(x =>
                        string.Equals(ClockAlias(x.Definition), alias, StringComparison.OrdinalIgnoreCase)) ??
                    context.Clocks
                        .AsEnumerable()
                        .FirstOrDefault(x => string.Equals(ClockAlias(x.Definition), alias, StringComparison.OrdinalIgnoreCase)) ??
                    CreateClock(context, definition);

        if (string.IsNullOrWhiteSpace(clock.Definition) || ReadClockRate(XElement.Parse(clock.Definition)) is null)
        {
            clock.Definition = definition;
        }
        return clock;
    }

    private static Timezone EnsureTimezone(FuturemudDatabaseContext context, Clock clock, string name, string description,
        int offsetHours, int offsetMinutes)
    {
        Timezone timezone = SeederRepeatabilityHelper.EnsureEntity(
            context.Timezones,
            x => x.ClockId == clock.Id && string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase),
            x => x.ClockId == clock.Id,
            () =>
            {
                Timezone created = new()
                {
                    Description = description, Clock = clock, ClockId = clock.Id,
                    OffsetHours = offsetHours, OffsetMinutes = offsetMinutes
                };
                context.Timezones.Add(created);
                return created;
            });

        timezone.Name = name;
        return timezone;
    }

    private static Calendar EnsureCalendar(FuturemudDatabaseContext context, Clock clock, string date, string definition)
    {
        string alias = CalendarAlias(definition) ??
                    throw new InvalidOperationException("Calendar definitions must declare an alias.");
        Calendar? calendar = context.Calendars.Local.FirstOrDefault(x =>
                           string.Equals(CalendarAlias(x.Definition), alias, StringComparison.OrdinalIgnoreCase)) ??
                       context.Calendars
                           .AsEnumerable()
                           .FirstOrDefault(x => string.Equals(CalendarAlias(x.Definition), alias, StringComparison.OrdinalIgnoreCase));
        if (calendar is not null)
        {
            return calendar;
        }

        calendar = CreateCalendar(context);

        calendar.FeedClockId = clock.Id;
        calendar.Date = date;
        calendar.Definition = definition;
        return calendar;
    }

    private static Clock CreateClock(FuturemudDatabaseContext context, string definition)
    {
        Clock created = new() { Definition = definition };
        if (IsCivilClock(definition))
        {
            var reference = context.Clocks.OrderBy(x => x.Id)
                .AsEnumerable()
                .FirstOrDefault(x => IsCivilClock(x.Definition));
            if (reference is not null)
            {
                created.Hours = reference.Hours;
                created.Minutes = reference.Minutes;
                created.Seconds = reference.Seconds;
            }
        }

        context.Clocks.Add(created);
        return created;
    }

    private static bool IsCivilClock(string definition)
    {
        var xml = XElement.Parse(definition);
        return xml.Element("HoursPerDay")?.Value == "24" && xml.Element("MinutesPerHour")?.Value == "60" &&
               xml.Element("SecondsPerMinute")?.Value == "60";
    }

    private static Calendar CreateCalendar(FuturemudDatabaseContext context)
    {
        Calendar created = new();
        context.Calendars.Add(created);
        return created;
    }

    private static void SyncShardAndZoneTimeBindings(FuturemudDatabaseContext context, Calendar calendar,
        IEnumerable<Clock> clocks)
    {
        foreach (var shard in context.Shards.Include(x => x.Zones).ToList())
        {
            SeederRepeatabilityHelper.EnsureLink(
                context.ShardsCalendars,
                x => x.ShardId == shard.Id && x.CalendarId == calendar.Id,
                () => new ShardsCalendars { Shard = shard, CalendarId = calendar.Id });

            foreach (var clock in clocks)
            {
                SeederRepeatabilityHelper.EnsureLink(
                    context.ShardsClocks,
                    x => x.ShardId == shard.Id && x.ClockId == clock.Id,
                    () => new ShardsClocks { Shard = shard, ClockId = clock.Id });

                foreach (var zone in shard.Zones)
                {
                    SeederRepeatabilityHelper.EnsureLink(
                        context.ZonesTimezones,
                        x => x.ZoneId == zone.Id && x.ClockId == clock.Id,
                        () => new ZonesTimezones { Zone = zone, ClockId = clock.Id, TimezoneId = clock.PrimaryTimezoneId });
                }
            }
        }
    }
}
