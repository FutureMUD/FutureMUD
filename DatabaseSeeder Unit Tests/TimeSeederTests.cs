#nullable enable

using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using RuntimeCalendar = MudSharp.TimeAndDate.Date.Calendar;
using RuntimeClock = MudSharp.TimeAndDate.Time.Clock;
using RuntimeICalendar = MudSharp.TimeAndDate.Date.ICalendar;
using RuntimeIClock = MudSharp.TimeAndDate.Time.IClock;

namespace MudSharp_Unit_Tests;

[TestClass]
public class TimeSeederTests
{
    private static readonly string[] Modes =
    [
        "armageddon",
        "gregorian-us",
        "gregorian-uk",
        "gregorian-us-ce",
        "gregorian-uk-ce",
        "julian",
        "latin-7day",
        "latin-8day",
        "latin-ancient",
        "middle-earth",
        "republicain",
        "tranquility",
        "mission",
        "seasonal-360",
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

    private static FuturemudDatabaseContext BuildContext()
    {
        DbContextOptions<FuturemudDatabaseContext> options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new FuturemudDatabaseContext(options);
    }

    [TestMethod]
    public void SeedData_AllModes_CreateLoadableClockAndCalendarContent()
    {
        foreach (string mode in Modes)
        {
            using FuturemudDatabaseContext context = BuildContext();
            TimeSeeder seeder = new();

            seeder.SeedData(context, Answers(mode));

            Assert.IsTrue(context.Clocks.Any(), $"{mode}: no clocks were seeded.");
            Assert.IsTrue(context.Timezones.Any(), $"{mode}: no timezones were seeded.");
            Assert.IsTrue(context.Calendars.Any(), $"{mode}: no calendars were seeded.");

            foreach (Clock clock in context.Clocks)
            {
                XElement definition = XElement.Parse(clock.Definition);
                AssertHasValue(definition, "Alias", mode);
                AssertHasValue(definition, "ShortDisplayString", mode);
                AssertHasValue(definition, "LongDisplayString", mode);
                AssertHasValue(definition, "SuperDisplayString", mode);
                Assert.IsTrue(definition.Element("CrudeTimeIntervals")!.Elements("CrudeTimeInterval").Any(),
                    $"{mode}: clock {clock.Id} has no crude time intervals.");
            }

            foreach (Calendar calendar in context.Calendars)
            {
                XElement definition = XElement.Parse(calendar.Definition);
                AssertHasValue(definition, "alias", mode);
                AssertHasValue(definition, "shortstring", mode);
                AssertHasValue(definition, "longstring", mode);
                AssertHasValue(definition, "wordystring", mode);
                Assert.IsTrue(definition.Element("weekdays")!.Elements("weekday").Any(),
                    $"{mode}: calendar {calendar.Id} has no weekdays.");
                Assert.IsTrue(definition.Element("months")!.Elements("month").Any() ||
                              definition.Element("intercalarymonths")!.Elements("intercalarymonth").Any(),
                    $"{mode}: calendar {calendar.Id} has no months.");
                Assert.IsFalse(string.IsNullOrWhiteSpace(calendar.Date), $"{mode}: calendar {calendar.Id} has no current date.");
            }

            AssertRuntimeLoadable(context, mode);
        }
    }

    [TestMethod]
    [DataRow("islamic-hijri")]
    [DataRow("hebrew")]
    [DataRow("old-persian")]
    [DataRow("babylonian")]
    [DataRow("chinese-minguo")]
    [DataRow("chinese-lunisolar")]
    [DataRow("korean-dangi")]
    [DataRow("korean-lunisolar")]
    [DataRow("japanese-koki")]
    [DataRow("japanese-lunisolar")]
    public void SeedData_AstronomicalAndHistoricalModes_RerunIsIdempotent(string mode)
    {
        using FuturemudDatabaseContext context = BuildContext();
        TimeSeeder seeder = new();
        Dictionary<string, string> answers = Answers(mode);

        seeder.SeedData(context, answers);
        int clockCount = context.Clocks.Count();
        int timezoneCount = context.Timezones.Count();
        int calendarCount = context.Calendars.Count();

        seeder.SeedData(context, answers);

        Assert.AreEqual(clockCount, context.Clocks.Count(), $"{mode}: clock count changed on rerun.");
        Assert.AreEqual(timezoneCount, context.Timezones.Count(), $"{mode}: timezone count changed on rerun.");
        Assert.AreEqual(calendarCount, context.Calendars.Count(), $"{mode}: calendar count changed on rerun.");
    }

    [TestMethod]
    public void SeedData_AdditionalCalendarPackage_PreservesExistingShardBindings()
    {
        using FuturemudDatabaseContext context = BuildContext();
        AddTestShardAndZone(context);

        TimeSeeder seeder = new();
        seeder.SeedData(context, Answers("latin-ancient"));
        var clock = context.Clocks.Single();
        var local = new Timezone { ClockId = clock.Id, Name = "LOCAL", Description = "Local time", OffsetHours = 3 };
        context.Timezones.Add(local);
        context.SaveChanges();
        clock.PrimaryTimezoneId = local.Id;
        context.ZonesTimezones.Remove(context.ZonesTimezones.Single());
        context.SaveChanges();
        context.ZonesTimezones.Add(new ZonesTimezones { ZoneId = 1, ClockId = clock.Id, TimezoneId = local.Id });
        context.SaveChanges();
        context.ChangeTracker.Clear();

        seeder.SeedData(context, Answers("old-persian"));

        Dictionary<long, string> calendarAliases = context.Calendars
            .ToDictionary(x => x.Id, CalendarAlias);
        List<string> shardCalendarAliases = context.ShardsCalendars
            .Where(x => x.ShardId == 1)
            .Select(x => calendarAliases[x.CalendarId])
            .OrderBy(x => x)
            .ToList();

        CollectionAssert.AreEquivalent(new[] { "latin-ancient", "old-persian" }, shardCalendarAliases);
        Assert.AreEqual(1, context.ShardsClocks.Count(x => x.ShardId == 1));
        Assert.AreEqual(local.Id, context.ZonesTimezones.Single(x => x.ZoneId == 1).TimezoneId);
        Assert.AreEqual(local.Id, context.Clocks.Single().PrimaryTimezoneId);
    }

    [TestMethod]
    [DataRow("julian", "latin-7day", "latin-8day", "latin-ancient")]
    [DataRow("gregorian-us", "gregorian-uk", "gregorian-us-ce", "gregorian-uk-ce")]
    public void SeedData_VariantsCoexistAndReselectionPreservesDates(params string[] modes)
    {
        using var context = BuildContext();
        AddTestShardAndZone(context);
        var seeder = new TimeSeeder();
        var rate = seeder.SeederQuestions.Single(x => x.Id == "secondsmultiplier");
        var installed = new Dictionary<long, (string Date, string Definition)>();
        foreach (var mode in modes)
        {
            var answers = Answers(mode);
            Assert.AreEqual(installed.Count == 0, rate.Filter(context, new Dictionary<string, string>()));
            if (installed.Count > 0)
            {
                answers.Remove(rate.Id);
            }

            seeder.SeedData(context, answers);
            context.ChangeTracker.Clear();
            var added = context.Calendars.AsEnumerable().Single(x => !installed.ContainsKey(x.Id));
            Assert.AreEqual(mode, CalendarAlias(added));
            installed.Add(added.Id, (added.Date, added.Definition));
        }

        foreach (var mode in modes)
        {
            seeder.SeedData(context, new Dictionary<string, string> { ["mode"] = mode, ["startyear"] = "999" });
            context.ChangeTracker.Clear();
        }

        Assert.AreEqual(installed.Count, context.Calendars.Count());
        foreach (var calendar in context.Calendars)
        {
            Assert.AreEqual(installed[calendar.Id], (calendar.Date, calendar.Definition));
        }

        CollectionAssert.AreEquivalent(installed.Keys.ToList(), context.ShardsCalendars.Select(x => x.CalendarId).ToList());
        Assert.AreEqual(1, context.Clocks.Count());
        AssertRuntimeLoadable(context, modes[0]);
    }

    [TestMethod]
    [DataRow("latin-7day", "julian", "julian")]
    [DataRow("latin-8day", "julian", "latin-7day")]
    [DataRow("latin-ancient", "julian", "latin-8day")]
    [DataRow("gregorian-us-ce", "gregorian", "gregorian-us")]
    [DataRow("gregorian-uk", "gregorian", "gregorian-us")]
    public void SeedData_LegacySharedAliasPreservesOriginalVariant(string original, string alias, string additional)
    {
        using var context = BuildContext();
        var seeder = new TimeSeeder();
        seeder.SeedData(context, Answers(original));
        var existing = context.Calendars.Single();
        var xml = XElement.Parse(existing.Definition);
        xml.SetElementValue("alias", alias);
        xml.SetElementValue("shortname", "Builder's calendar");
        existing.Definition = xml.ToString();
        context.SaveChanges();
        context.ChangeTracker.Clear();

        seeder.SeedData(context, Answers(additional));
        seeder.SeedData(context, Answers(original));
        seeder.SeedData(context, Answers(additional));
        context.ChangeTracker.Clear();

        Assert.AreEqual(existing.Definition, context.Calendars.Single(x => x.Id == existing.Id).Definition);
        Assert.AreNotEqual(alias, CalendarAlias(context.Calendars.Single(x => x.Id != existing.Id)));
    }

    [TestMethod]
    [DataRow("armageddon", "republicain")]
    [DataRow("julian", "armageddon")]
    public void SeedData_AdditionalClocksInheritLiveRateWithoutAnAnswer(string first, string second)
    {
        using var context = BuildContext();
        var seeder = new TimeSeeder();
        seeder.SeedData(context, Answers(first));
        var clock = context.Clocks.Single();
        var xml = XElement.Parse(clock.Definition);
        xml.SetElementValue("InGameSecondsPerRealSecond", "3.5");
        xml.SetElementValue("Description", "Custom clock");
        clock.Definition = xml.ToString();
        context.SaveChanges();
        context.ChangeTracker.Clear();

        var answers = Answers(second);
        answers.Remove("secondsmultiplier");
        seeder.SeedData(context, answers);
        seeder.SeedData(context, Answers(first));
        context.ChangeTracker.Clear();

        Assert.AreEqual(clock.Definition, context.Clocks.Single(x => x.Id == clock.Id).Definition);
        Assert.IsTrue(context.Clocks.Any(x => x.Id != clock.Id));
        foreach (var installed in context.Clocks)
        {
            Assert.AreEqual("3.5", XElement.Parse(installed.Definition).Element("InGameSecondsPerRealSecond")!.Value);
        }
    }

    [TestMethod]
    public void SeedData_AdditionalClockPackage_PreservesExistingZoneTimezoneBindings()
    {
        using FuturemudDatabaseContext context = BuildContext();
        AddTestShardAndZone(context);

        TimeSeeder seeder = new();
        seeder.SeedData(context, Answers("latin-ancient"));
        seeder.SeedData(context, Answers("republicain"));

        Assert.AreEqual(2, context.ShardsClocks.Count(x => x.ShardId == 1));
        Assert.AreEqual(2, context.ZonesTimezones.Count(x => x.ZoneId == 1));

        Dictionary<long, string> clockAliases = context.Clocks
            .ToDictionary(x => x.Id, ClockAlias);
        List<string> shardClockAliases = context.ShardsClocks
            .Where(x => x.ShardId == 1)
            .Select(x => clockAliases[x.ClockId])
            .OrderBy(x => x)
            .ToList();

        CollectionAssert.AreEquivalent(new[] { "Decimal", "UTC" }, shardClockAliases);
    }

    [TestMethod]
    public void SeedData_MissionCalendar_RerunIsIdempotent()
    {
        using FuturemudDatabaseContext context = BuildContext();
        TimeSeeder seeder = new();
        Dictionary<string, string> answers = Answers("mission");

        seeder.SeedData(context, answers);
        int clockCount = context.Clocks.Count();
        int timezoneCount = context.Timezones.Count();
        int calendarCount = context.Calendars.Count();

        seeder.SeedData(context, answers);

        Assert.AreEqual(clockCount, context.Clocks.Count());
        Assert.AreEqual(timezoneCount, context.Timezones.Count());
        Assert.AreEqual(calendarCount, context.Calendars.Count());
    }

    private static Dictionary<string, string> Answers(string mode)
    {
        return new Dictionary<string, string>
        {
            ["secondsmultiplier"] = "2",
            ["mode"] = mode,
            ["startyear"] = "1200",
            ["ardaage"] = "3"
        };
    }

    private static void AddTestShardAndZone(FuturemudDatabaseContext context)
    {
        context.Shards.Add(new Shard
        {
            Id = 1,
            Name = "Test Shard",
            MinimumTerrestrialLux = 0.0,
            SkyDescriptionTemplateId = 1,
            SphericalRadiusMetres = 6371000.0
        });
        context.Zones.Add(new Zone
        {
            Id = 1,
            Name = "Test Zone",
            ShardId = 1,
            Latitude = 0.0,
            Longitude = 0.0,
            Elevation = 0.0,
            AmbientLightPollution = 0.0
        });
        context.SaveChanges();
    }

    private static void AssertHasValue(XElement definition, string elementName, string mode)
    {
        Assert.IsFalse(string.IsNullOrWhiteSpace(definition.Element(elementName)?.Value),
            $"{mode}: missing or empty {elementName}.");
    }

    private static string ClockAlias(Clock clock)
    {
        return XElement.Parse(clock.Definition)
            .Element("Alias")!
            .Value;
    }

    private static string CalendarAlias(Calendar calendar)
    {
        return XElement.Parse(calendar.Definition)
            .Element("alias")!
            .Value;
    }

    private static void AssertRuntimeLoadable(FuturemudDatabaseContext context, string mode)
    {
        All<RuntimeIClock> clocks = new();
        All<RuntimeICalendar> calendars = new();
        Mock<ISaveManager> saveManager = new();
        saveManager.Setup(x => x.Add(It.IsAny<ISaveable>()));
        Mock<IFuturemud> gameworld = new();
        gameworld.SetupGet(x => x.Clocks).Returns(clocks);
        gameworld.SetupGet(x => x.Calendars).Returns(calendars);
        gameworld.SetupGet(x => x.SaveManager).Returns(saveManager.Object);

        foreach (Clock clockModel in context.Clocks.Include(x => x.Timezones).OrderBy(x => x.Id))
        {
            RuntimeClock clock = new(clockModel, gameworld.Object);
            Assert.IsNotNull(clock.PrimaryTimezone, $"{mode}: runtime clock {clockModel.Id} did not load a primary timezone.");
            Assert.IsNotNull(clock.CurrentTime, $"{mode}: runtime clock {clockModel.Id} did not load a current time.");
            clocks.Add(clock);
        }

        foreach (Calendar calendarModel in context.Calendars.OrderBy(x => x.Id))
        {
            RuntimeCalendar calendar = new(calendarModel, gameworld.Object);
            calendar.FeedClock = clocks.Get(calendar.ClockID);
            Assert.IsNotNull(calendar.FeedClock, $"{mode}: runtime calendar {calendarModel.Id} did not resolve its feed clock.");
            Assert.IsNotNull(calendar.CurrentDate, $"{mode}: runtime calendar {calendarModel.Id} did not load a current date.");
            Assert.IsTrue(calendar.Weekdays.Any(), $"{mode}: runtime calendar {calendarModel.Id} did not load weekdays.");
            Assert.IsTrue(calendar.CreateYear(calendar.CurrentDate.Year).Months.Any(),
                $"{mode}: runtime calendar {calendarModel.Id} could not generate the current year.");
            calendars.Add(calendar);
        }
    }
}
