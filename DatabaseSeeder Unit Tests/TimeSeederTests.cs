#nullable enable

using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Celestial;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Models;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Time;
using Clock = MudSharp.Models.Clock;
using IShard = MudSharp.Construction.IShard;
using System;
using System.Collections.Generic;
using CultureInfo = System.Globalization.CultureInfo;
using JulianCalendar = System.Globalization.JulianCalendar;
using System.Linq;
using System.Xml.Linq;
using IZone = MudSharp.Construction.IZone;
using MudTime = MudSharp.TimeAndDate.Time.MudTime;
using TimeDisplayTypes = MudSharp.TimeAndDate.Time.TimeDisplayTypes;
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
	public void Clocks_ValidateMultipleSelectionsAndRejectIncompleteInput()
	{
		using var context = BuildContext();
		var question = new TimeSeeder().SeederQuestions.Single(x => x.Id == "clocks");
		Assert.IsTrue(question.Validator("ITALIAN, ecclesiastical italian-fixed utc", context).Success);
		Assert.IsFalse(question.Validator(" , ", context).Success);
		Assert.IsFalse(question.Validator("italian unknown", context).Success);
	}

	[TestMethod]
	public void SeedData_MultipleClocksWithoutUtc_BindsAndPreservesCalendarAndZoneLinks()
	{
		using var context = BuildContext();
		AddTestShardAndZone(context);
		var seeder = new TimeSeeder();
		var answers = Answers("julian");
		answers["clocks"] = "Ecclesiastical, italian-fixed ecclesiastical";
		seeder.SeedData(context, answers);
		context.ChangeTracker.Clear();
		var calendar = context.Calendars.Single();
		var original = context.Clocks.Single(x => x.Id == calendar.FeedClockId);
		Assert.AreEqual("Ecclesiastical", ClockAlias(original));
		original.Hours = 13;
		original.Minutes = 42;
		context.SaveChanges();
		var oldLinks = context.ZonesTimezones.ToDictionary(x => x.ClockId, x => x.TimezoneId);
		Assert.IsTrue(oldLinks.ContainsKey(original.Id));

		answers.Remove("secondsmultiplier");
		answers["clocks"] = "italian italian-fixed";
		seeder.SeedData(context, answers);
		seeder.SeedData(context, answers);
		context.ChangeTracker.Clear();
		var clocks = context.Clocks.ToList();
		Assert.AreEqual(clocks.Count, clocks.Select(ClockAlias).Distinct().Count());
		Assert.AreEqual(original.Id, context.Calendars.Single().FeedClockId);
		Assert.AreEqual(13, clocks.Single(x => x.Id == original.Id).Hours);
		var added = clocks.Single(x => ClockAlias(x) == "Italian");
		Assert.AreEqual((13, 42), (added.Hours, added.Minutes));
		Assert.IsFalse(context.Timezones.Any(x => x.Name == "UTC"));
		foreach (var clock in clocks)
		{
			Assert.IsTrue(context.ShardsClocks.Any(x => x.ClockId == clock.Id && x.ShardId == 1));
			var link = context.ZonesTimezones.Single(x => x.ClockId == clock.Id && x.ZoneId == 1);
			Assert.AreEqual(oldLinks.GetValueOrDefault(clock.Id, clock.PrimaryTimezoneId), link.TimezoneId);
			Assert.IsTrue(context.Timezones.Any(x => x.Id == link.TimezoneId && x.ClockId == clock.Id));
		}

		AssertRuntimeLoadable(context, "julian");
	}

	[TestMethod]
	public void GregorianDaylightSaving_UsesPrimaryInstantsAcrossSpringAutumnAndReload()
	{
		using var context = BuildContext();
		AddTestShardAndZone(context);
		var seeder = new TimeSeeder();
		var answers = Answers("gregorian-uk");
		answers["startyear"] = "2026";
		seeder.SeedData(context, answers);
		var row = context.ZonesTimezones.Single();
		var standard = context.Timezones.Single(x => x.Name == "AEST");
		var daylight = context.Timezones.Single(x => x.Name == "AEDT");
		Assert.AreEqual("UTC", context.Timezones.Single(x => x.Id == row.TimezoneId).Name);
		context.ZonesTimezones.Remove(row);
		row = new ZonesTimezones { ZoneId = row.ZoneId, ClockId = row.ClockId, TimezoneId = standard.Id };
		context.ZonesTimezones.Add(row);
		var calendarId = context.Calendars.Single().Id;
		ZoneTimeRule[] switches =
		[
			new(calendarId, daylight.Id, new(null, "october", 1, "Sunday", -1, 16, 0, 0)),
			new(calendarId, standard.Id, new(null, "april", 1, "Sunday", -1, 16, 0, 0))
		];
		row.TransitionRules = System.Text.Json.JsonSerializer.Serialize(switches);
		context.SaveChanges();
		seeder.SeedData(context, answers);
		context.ChangeTracker.Clear();

		var world = new Mock<IFuturemud>();
		var clocks = new All<RuntimeIClock>();
		var calendars = new All<RuntimeICalendar>();
		var shards = new All<IShard>();
		world.SetupGet(x => x.Clocks).Returns(clocks);
		world.SetupGet(x => x.Calendars).Returns(calendars);
		world.SetupGet(x => x.Shards).Returns(shards);
		world.SetupGet(x => x.WeatherControllers).Returns(new All<MudSharp.Climate.IWeatherController>());
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var clock = new RuntimeClock(context.Clocks.Include(x => x.Timezones).Single(), world.Object);
		clocks.Add(clock);
		var calendar = new RuntimeCalendar(context.Calendars.Single(), world.Object) { FeedClock = clock };
		calendars.Add(calendar);
		var shard = new Mock<IShard>();
		shard.SetupGet(x => x.Id).Returns(1);
		shard.SetupGet(x => x.Clocks).Returns(clocks);
		shard.SetupGet(x => x.Calendars).Returns(calendars);
		shard.SetupGet(x => x.SphericalRadiusMetres).Returns(6371000);
		shards.Add(shard.Object);
		var model = context.Zones.Include(x => x.ZonesTimezones).Single();
		var zone = new MudSharp.Construction.Zone(model, world.Object);
		CollectionAssert.AreEqual(switches, zone.TimeZoneRules(clock).ToArray());
		void Check(string date, int hour, int minute, int second, string alias, int localDay, int localHour)
		{
			calendar.SetDate(date);
			clock.SetTime(MudTime.CreatePrimaryTime(second, minute, hour, clock.PrimaryTimezone, clock));
			var local = zone.DateTime(calendar);
			Assert.AreEqual(alias, zone.TimeZone(clock).Alias, date);
			Assert.AreEqual((localDay, localHour, minute, second), (local.Date.Day, local.Time.Hours, local.Time.Minutes, local.Time.Seconds));
			Assert.AreEqual(calendar.CurrentInstant, MudInstant.FromMudDateTime(local));
			Assert.AreEqual(alias, ((MudDateTime)zone.GetProperty("now")).TimeZone.Alias);
			Assert.AreEqual("AEST", zone.TimeZones[clock].Alias);
			Assert.AreEqual("UTC", clock.PrimaryTimezone.Alias);
		}

		Check("3/october/2026", 15, 59, 59, "AEST", 4, 1);
		var winter = new MudDateTime(calendar.CurrentDateTime);
		var summer = calendar.CurrentInstant.AddSeconds(1).ToMudDateTime(calendar, clock);
		Assert.AreEqual("AEDT", summer.InZone(zone).TimeZone.Alias);
		Assert.AreEqual("AEDT", zone.TimeZoneAt(clock, calendar.CurrentInstant.AddSeconds(1)).Alias);
		Assert.AreEqual("AEST", zone.TimeZone(clock).Alias);
		Check("3/october/2026", 16, 0, 0, "AEDT", 4, 3);
		Check("1/january/2027", 0, 0, 0, "AEDT", 1, 11);
		Assert.AreEqual("AEST", winter.InZone(zone).TimeZone.Alias);
		zone = new MudSharp.Construction.Zone(model, world.Object);
		Check("3/april/2027", 15, 59, 59, "AEDT", 4, 2);
		Check("3/april/2027", 16, 0, 0, "AEST", 4, 2);
		Check("3/october/2026", 16, 0, 0, "AEDT", 4, 3);
		zone.SetTimeZoneRules(clock, []);
		Check("3/october/2026", 16, 0, 0, "AEST", 4, 2);
	}

	[TestMethod]
	public void SeedData_CanonicalHours_RenderOfficeTransitionsAndLeaveTimeIntact()
	{
		using var context = BuildContext();
		var answers = Answers("julian");
		answers["clocks"] = "ecclesiastical";
		new TimeSeeder().SeedData(context, answers);
		var model = context.Clocks.Single();
		var clock = new RuntimeClock(context.Clocks.Include(x => x.Timezones).Single(), Mock.Of<IFuturemud>());
		var intervals = XElement.Parse(model.Definition).Element("CrudeTimeIntervals")!.Elements("CrudeTimeInterval").ToArray();
		Assert.IsTrue(intervals.Any());
		foreach (var interval in intervals)
		{
			var hour = (int)interval.Attribute("Lower")!;
			var office = (string)interval.Attribute("text")!;
			var time = MudTime.FromLocalTime(0, 0, hour, clock.PrimaryTimezone, clock);
			Assert.AreEqual(office, clock.DisplayTime(time, TimeDisplayTypes.Long));
			Assert.AreEqual(office, clock.DisplayTime(time, TimeDisplayTypes.Vague));
			StringAssert.Contains(clock.DisplayTime(time, TimeDisplayTypes.Crude), office);
		}
	}

	[TestMethod]
	public void SeedData_EnglishJulianCalendar_MatchesJulianWeekdaysBeforeAndAfterEpoch()
	{
		using var context = BuildContext();
		AddTestShardAndZone(context);
		new TimeSeeder().SeedData(context, Answers("julian"));
		var calendar = AssertRuntimeLoadable(context, "julian").Single();
		var reference = new JulianCalendar();
		foreach (var (year, month, day) in new[]
		         {
			         (1500, 2, 29), (1500, 3, 1), (1511, 1, 19), (2010, 1, 1), (2100, 3, 1)
		         })
		{
			var expected = reference.ToDateTime(year, month, day, 0, 0, 0, 0).DayOfWeek;
			var date = $"{day}/{CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(month)}/{year}";
			Assert.AreEqual(expected.ToString(), calendar.GetDate(date).Weekday, date);
		}
	}

	[TestMethod]
	public void SeedData_JulianWithEarthSun_ItalianClockShowsHourTwentyFourAtLocalSunset()
	{
		using var context = BuildContext();
		AddTestShardAndZone(context);
		var answers = Answers("julian");
		answers["clocks"] = "italian";
		answers["startyear"] = "1511";
		new TimeSeeder().SeedData(context, answers);
		new CelestialSeeder().SeedData(context, new Dictionary<string, string>
		{
			["packages"] = "EarthSun", ["sunepoch"] = "01/january/1511"
		});

		var world = new Mock<IFuturemud>();
		var clocks = new All<RuntimeIClock>();
		var calendars = new All<RuntimeICalendar>();
		var zones = new All<IZone>();
		world.SetupGet(x => x.Clocks).Returns(clocks);
		world.SetupGet(x => x.Calendars).Returns(calendars);
		world.SetupGet(x => x.Zones).Returns(zones);
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var clock = new RuntimeClock(context.Clocks.Include(x => x.Timezones).Single(), world.Object);
		clocks.Add(clock);
		var calendar = new RuntimeCalendar(context.Calendars.Single(), world.Object) { FeedClock = clock };
		calendars.Add(calendar);
		var sun = new NewSun(context.Celestials.Single(), world.Object);
		var observer = new GeographicCoordinate(44.89.DegreesToRadians(), 11.07.DegreesToRadians(), 20, 6371000);
		var zone = new Mock<IZone>();
		zone.SetupGet(x => x.Id).Returns(1);
		zone.SetupGet(x => x.Geography).Returns(observer);
		zone.SetupGet(x => x.Celestials).Returns([sun]);
		zones.Add(zone.Object);

		foreach (var date in new[] { "19/january/1511", "19/june/1511" })
		{
			calendar.SetDate(date);
			Assert.IsTrue(AstronomicalEventService.Instance.TryFindNextForCelestial(AstronomicalEventType.Sunset,
				calendar.CurrentInstant, 1, sun, observer, out var sunset, out var error), error);
			var time = sunset.ToMudDateTime(calendar, clock, clock.PrimaryTimezone).Time;
			Assert.AreNotEqual((18, 0, 0), (time.Hours, time.Minutes, time.Seconds),
				"The fixture must distinguish sunset from the fixed reference.");
			Assert.AreEqual($"{clock.HoursPerDay}:00:00", clock.DisplayTime(time, TimeDisplayTypes.Short), date);
		}
	}

	[TestMethod]
	public void SeedData_ItalianClocks_UseDailySunsetOrFixedReferenceAfterReload()
	{
		using var context = BuildContext();
		AddTestShardAndZone(context);
		var answers = Answers("julian");
		answers["clocks"] = "italian-fixed italian";
		new TimeSeeder().SeedData(context, answers);
		var world = new Mock<IFuturemud>();
		var zones = new All<IZone>();
		world.SetupGet(x => x.Zones).Returns(zones);
		var rows = context.Clocks.Include(x => x.Timezones).OrderBy(x => x.Id).ToList();
		var fixedClock = new RuntimeClock(rows.First(), world.Object);
		var automatic = new RuntimeClock(rows.Last(), world.Object);
		automatic.LoadFromXml(automatic.SaveToXml());
		var fixedSunset = (int)XElement.Parse(rows.First().Definition).Element("Sunset")!.Attribute("minutes")!;
		string Expected(RuntimeClock clock, int hour, int minute, int sunset)
		{
			var day = clock.HoursPerDay * clock.MinutesPerHour;
			var elapsed = ((hour * clock.MinutesPerHour + minute - sunset) % day + day) % day;
			var hours = elapsed / clock.MinutesPerHour;
			return $"{(hours == 0 ? clock.HoursPerDay : hours)}:{elapsed % clock.MinutesPerHour:D2}:00";
		}
		string Reading(RuntimeClock clock, int hour, int minute = 0) => clock.DisplayTime(
			MudTime.FromLocalTime(0, minute, hour, clock.PrimaryTimezone, clock), TimeDisplayTypes.Short);
		Assert.AreEqual(Expected(automatic, 18, 0, fixedSunset), Reading(automatic, 18));
		Assert.AreEqual(Expected(fixedClock, 17, 59, fixedSunset), Reading(fixedClock, 17, 59));
		Assert.AreEqual(Expected(fixedClock, 18, 0, fixedSunset), Reading(fixedClock, 18));
		Assert.AreEqual(Expected(fixedClock, 19, 0, fixedSunset), Reading(fixedClock, 19));
		Assert.AreEqual(Expected(automatic, automatic.CurrentTime.Hours, automatic.CurrentTime.Minutes, fixedSunset), automatic.DisplayTime(TimeDisplayTypes.Short));
		Assert.AreEqual(0, automatic.CurrentTime.Hours);

		var observer = new GeographicCoordinate(0.7, 0.1, 0, 6371000);
		var zone = new Mock<IZone>();
		zone.SetupGet(x => x.Id).Returns(1);
		zone.SetupGet(x => x.Geography).Returns(observer);
		var sun = new Mock<ICelestialObject>();
		var calendar = new Mock<RuntimeICalendar>();
		var day = 1;
		calendar.SetupGet(x => x.CurrentInstant).Returns(() => new MudInstant(day * 86400L + 3600));
		var source = sun.As<ICelestialTimeContext>();
		source.SetupGet(x => x.Calendar).Returns(calendar.Object);
		source.SetupGet(x => x.Clock).Returns(fixedClock);
		sun.As<ISolarEphemeris>().Setup(x => x.ApparentAltitudeAt(It.IsAny<MudInstant>(), observer))
			.Returns((MudInstant instant, GeographicCoordinate _) =>
				(day == 1 ? 17 * 3600 + 15 * 60 : 19 * 3600) - instant.Ticks % 86400);
		zone.SetupGet(x => x.Celestials).Returns([sun.Object]);
		zones.Add(zone.Object);
		Assert.AreEqual(Expected(automatic, 17, 15, 17 * automatic.MinutesPerHour + 15), Reading(automatic, 17, 15));
		Assert.AreEqual(Expected(automatic, 18, 30, 17 * automatic.MinutesPerHour + 15), Reading(automatic, 18, 30));
		day++;
		Assert.AreEqual(Expected(automatic, 19, 0, 19 * automatic.MinutesPerHour), Reading(automatic, 19));
		Assert.AreEqual(Expected(fixedClock, 19, 0, fixedSunset), Reading(fixedClock, 19));

		var local = new MudSharp.TimeAndDate.Time.MudTimeZone(99, 2, 0, "Local", "L", automatic);
		zone.SetupGet(x => x.Clocks).Returns([automatic]);
		zone.Setup(x => x.TimeZone(automatic)).Returns(local);
		var localSunset = MudTime.FromLocalTime(0, 0, 21, local, automatic);
		Assert.AreEqual($"{automatic.HoursPerDay}:00:00", automatic.DisplayTime(localSunset, TimeDisplayTypes.Short));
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
        var clocks = context.Clocks.Select(x => x.Id).OrderBy(x => x).ToArray();
        var timezones = context.Timezones.Select(x => x.Id).OrderBy(x => x).ToArray();
        var calendars = context.Calendars.Select(x => x.Id).OrderBy(x => x).ToArray();

        seeder.SeedData(context, answers);

        CollectionAssert.AreEqual(clocks, context.Clocks.Select(x => x.Id).OrderBy(x => x).ToArray());
        CollectionAssert.AreEqual(timezones, context.Timezones.Select(x => x.Id).OrderBy(x => x).ToArray());
        CollectionAssert.AreEqual(calendars, context.Calendars.Select(x => x.Id).OrderBy(x => x).ToArray());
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

        Assert.IsTrue(installed.Keys.ToHashSet().SetEquals(context.Calendars.Select(x => x.Id)));
        foreach (var calendar in context.Calendars)
        {
            Assert.AreEqual(installed[calendar.Id], (calendar.Date, calendar.Definition));
        }

        CollectionAssert.AreEquivalent(installed.Keys.ToList(), context.ShardsCalendars.Select(x => x.CalendarId).ToList());
        var clock = context.Clocks.Single();
        Assert.IsTrue(context.Calendars.All(x => x.FeedClockId == clock.Id));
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
        const string customRate = "3.5";
        xml.SetElementValue("InGameSecondsPerRealSecond", customRate);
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
            Assert.AreEqual(customRate, XElement.Parse(installed.Definition).Element("InGameSecondsPerRealSecond")!.Value);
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

        CollectionAssert.AreEquivalent(context.Clocks.Select(x => x.Id).ToArray(), context.ShardsClocks.Where(x => x.ShardId == 1).Select(x => x.ClockId).ToArray());
        CollectionAssert.AreEquivalent(context.Clocks.Select(x => x.Id).ToArray(), context.ZonesTimezones.Where(x => x.ZoneId == 1).Select(x => x.ClockId).ToArray());

        Dictionary<long, string> clockAliases = context.Clocks
            .ToDictionary(x => x.Id, ClockAlias);
        List<string> shardClockAliases = context.ShardsClocks
            .Where(x => x.ShardId == 1)
            .Select(x => clockAliases[x.ClockId])
            .OrderBy(x => x)
            .ToList();

        Assert.IsTrue(shardClockAliases.All(x => !string.IsNullOrWhiteSpace(x)));
    }

    [TestMethod]
    public void SeedData_MissionCalendar_RerunIsIdempotent()
    {
        using FuturemudDatabaseContext context = BuildContext();
        TimeSeeder seeder = new();
        Dictionary<string, string> answers = Answers("mission");

        seeder.SeedData(context, answers);
        var clocks = context.Clocks.Select(x => x.Id).OrderBy(x => x).ToArray();
        var timezones = context.Timezones.Select(x => x.Id).OrderBy(x => x).ToArray();
        var calendars = context.Calendars.Select(x => x.Id).OrderBy(x => x).ToArray();

        seeder.SeedData(context, answers);

        CollectionAssert.AreEqual(clocks, context.Clocks.Select(x => x.Id).OrderBy(x => x).ToArray());
        CollectionAssert.AreEqual(timezones, context.Timezones.Select(x => x.Id).OrderBy(x => x).ToArray());
        CollectionAssert.AreEqual(calendars, context.Calendars.Select(x => x.Id).OrderBy(x => x).ToArray());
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

    private static All<RuntimeICalendar> AssertRuntimeLoadable(FuturemudDatabaseContext context, string mode)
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

        return calendars;
    }
}
