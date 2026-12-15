using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Discord;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.PerceptionEngine;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Intervals;
using MudSharp.TimeAndDate.Listeners;
using MudSharp.TimeAndDate.Time;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace MudSharp_Unit_Tests;

/// <summary>
/// Summary description for DateTimeTests
/// </summary>
[TestClass]
public partial class MudDateTimeTests
{
    public MudDateTimeTests()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    private TestContext testContextInstance;

    /// <summary>
    ///Gets or sets the test context which provides
    ///information about and functionality for the current test run.
    ///</summary>
    public TestContext TestContext
    {
        get => testContextInstance; set => testContextInstance = value;
    }

    private static ICalendar _testCalendar;
    private static IClock _testClock;
    private static IMudTimeZone _cstTimezone;
    private static IMudTimeZone _utcTimezone;
    private static IFuturemud _gameworld;

    #region Additional test attributes
    //
    // You can use the following additional attributes as you write your tests:
    [ClassInitialize]
    public static void MyClassInitialize(TestContext testContext)
    {
        Mock<ISaveManager> saveManagerMock = new();
        saveManagerMock.Setup(x => x.Add(It.IsAny<ISaveable>()));

        All<IClock> clocks = new();

        All<ICalendar> calendars = new();

        Mock<IFuturemud> mock = new();
        mock.SetupGet(t => t.Clocks).Returns(clocks);
        mock.SetupGet(t => t.Calendars).Returns(calendars);
        mock.SetupGet(t => t.SaveManager).Returns(saveManagerMock.Object);
        _gameworld = mock.Object;

        _testCalendar = new Calendar(XElement.Parse(
                @"<calendar><alias>labmud</alias><shortname>The LabMUD Calendar</shortname><fullname>The LabMUD Calendar</fullname><description><![CDATA[The calendar used by test subjects in the Lab, and by which all dates of importance to test subjects are communicated.]]></description><shortstring>$dd/$mo/$yy $ee</shortstring><longstring>$nz$ww the $dt of $mf, year $yy $EE</longstring><wordystring>$nz$ww the $dt of $mf, year $yy $EE</wordystring><plane>earth</plane><feedclock>0</feedclock><epochyear>1</epochyear><weekdayatepoch>5</weekdayatepoch><ancienterashortstring>B.T</ancienterashortstring><ancienteralongstring>before Tranquility</ancienteralongstring><modernerashortstring>A.T</modernerashortstring><moderneralongstring>after Tranquility</moderneralongstring><weekdays><weekday>Work Day</weekday><weekday>Sports Day</weekday><weekday>Science Day</weekday><weekday>Hump Day</weekday><weekday>Garbage Day</weekday><weekday>Laundry Day</weekday><weekday>Lazy Day</weekday></weekdays><months><month><alias>archimedes</alias><shortname>arc</shortname><fullname>Archimedes</fullname><nominalorder>1</nominalorder><normaldays>28</normaldays><intercalarydays /><specialdays></specialdays><nonweekdays /></month><month><alias>brahe</alias><shortname>bra</shortname><fullname>Brahe</fullname><nominalorder>2</nominalorder><normaldays>28</normaldays><intercalarydays/><specialdays /><nonweekdays /></month><month><alias>copernicus</alias><shortname>cop</shortname><fullname>Copernicus</fullname><nominalorder>3</nominalorder><normaldays>28</normaldays><intercalarydays /><specialdays /><nonweekdays /></month><month><alias>darwin</alias><shortname>dar</shortname><fullname>Darwin</fullname><nominalorder>4</nominalorder><normaldays>28</normaldays><intercalarydays /><specialdays /><nonweekdays /></month><month><alias>einstein</alias><shortname>ein</shortname><fullname>Einstein</fullname><nominalorder>5</nominalorder><normaldays>28</normaldays><intercalarydays /><specialdays /><nonweekdays /></month><month><alias>faraday</alias><shortname>far</shortname><fullname>Faraday</fullname><nominalorder>6</nominalorder><normaldays>28</normaldays><intercalarydays /><specialdays /><nonweekdays /></month><month><alias>galileo</alias><shortname>gal</shortname><fullname>Galileo</fullname><nominalorder>7</nominalorder><normaldays>28</normaldays><intercalarydays /><specialdays /><nonweekdays /></month><month><alias>hippocrates</alias><shortname>hip</shortname><fullname>Hippocrates</fullname><nominalorder>8</nominalorder><normaldays>28</normaldays><specialdays /><intercalarydays><intercalary><insertdays>1</insertdays><specialdays><specialday day=""29"" short=""Aldrin Day"" long=""Aldrin Day"" /></specialdays><nonweekdays><nonweekday>29</nonweekday></nonweekdays><removenonweekdays /><removespecialdays /><intercalaryrule><offset>-31</offset><divisor>4</divisor><exceptions><intercalaryrule><offset>-31</offset><divisor>100</divisor><exceptions><intercalaryrule><offset>-31</offset><divisor>400</divisor><exceptions /><ands /><ors /></intercalaryrule></exceptions><ands /><ors /></intercalaryrule></exceptions><ands /><ors /></intercalaryrule></intercalary></intercalarydays><nonweekdays /></month><month><alias>imhotep</alias><shortname>imh</shortname><fullname>Imhotep</fullname><nominalorder>9</nominalorder><normaldays>28</normaldays><intercalarydays /><specialdays /><nonweekdays /></month><month><alias>jung</alias><shortname>jun</shortname><fullname>Jung</fullname><nominalorder>10</nominalorder><normaldays>28</normaldays><intercalarydays /><specialdays /><nonweekdays /></month><month><alias>kepler</alias><shortname>kep</shortname><fullname>Kepler</fullname><nominalorder>11</nominalorder><normaldays>28</normaldays><intercalarydays /><specialdays /><nonweekdays /></month><month><alias>lavoisier</alias><shortname>lav</shortname><fullname>Lavoisier</fullname><nominalorder>12</nominalorder><normaldays>28</normaldays><intercalarydays /><specialdays /><nonweekdays /></month><month><alias>mendel</alias><shortname>men</shortname><fullname>Mendel</fullname><nominalorder>13</nominalorder><normaldays>28</normaldays><intercalarydays></intercalarydays><specialdays /><nonweekdays /></month></months><intercalarymonths><intercalarymonth><position>14</position><month><alias>tranquility</alias><shortname>tra</shortname><fullname>Tranquility</fullname><nominalorder>14</nominalorder><normaldays>1</normaldays><intercalarydays/><specialdays><specialday day=""1"" short=""Armstrong Day"" long=""Armstrong Day"" /></specialdays><nonweekdays><nonweekday>1</nonweekday></nonweekdays></month><intercalaryrule><offset>0</offset><divisor>1</divisor><exceptions/><ands /><ors /></intercalaryrule></intercalarymonth></intercalarymonths></calendar>"),
            _gameworld)
        {
            Id = 1
        };
        _testCalendar.SetDate("27/jun/34");

        _testClock = new Clock(XElement.Parse(@"<Clock>  <Alias>UTC</Alias>  <Description>Universal Time Clock</Description>  <ShortDisplayString>$j:$m:$s $i</ShortDisplayString>  <SuperDisplayString>$j:$m:$s $i $t</SuperDisplayString>  <LongDisplayString>$c $i</LongDisplayString>  <SecondsPerMinute>60</SecondsPerMinute>  <MinutesPerHour>60</MinutesPerHour>  <HoursPerDay>24</HoursPerDay>  <InGameSecondsPerRealSecond>2</InGameSecondsPerRealSecond>  <SecondFixedDigits>2</SecondFixedDigits>  <MinuteFixedDigits>2</MinuteFixedDigits>  <HourFixedDigits>0</HourFixedDigits>  <NoZeroHour>true</NoZeroHour>  <NumberOfHourIntervals>2</NumberOfHourIntervals>  <HourIntervalNames>    <HourIntervalName>a.m</HourIntervalName>    <HourIntervalName>p.m</HourIntervalName>  </HourIntervalNames>  <HourIntervalLongNames>    <HourIntervalLongName>in the morning</HourIntervalLongName>    <HourIntervalLongName>in the afternoon</HourIntervalLongName>  </HourIntervalLongNames>  <CrudeTimeIntervals>    <CrudeTimeInterval text=""night"" Lower=""-2"" Upper=""4""/>    <CrudeTimeInterval text=""morning"" Lower=""4"" Upper=""12""/>    <CrudeTimeInterval text=""afternoon"" Lower=""12"" Upper=""18""/>    <CrudeTimeInterval text=""evening"" Lower=""18"" Upper=""22""/>  </CrudeTimeIntervals></Clock>"), _gameworld) { Id = 1 };

        _testCalendar.FeedClock = _testClock;
        _utcTimezone = new MudTimeZone(1, 0, 0, "Universal Time Clock", "UTC", _testClock);
        _testClock.AddTimezone(_utcTimezone);
        _cstTimezone = new MudTimeZone(2, -6, 0, "Central Time", "CST", _testClock);
        _testClock.AddTimezone(_cstTimezone);
        _testClock.SetTime(MudTime.CreatePrimaryTime(0, 0, 0, _utcTimezone, _testClock));
    }
    //
    // Use ClassCleanup to run code after all tests in a class have run
    // [ClassCleanup()]
    // public static void MyClassCleanup() { }

    // Use TestInitialize to run code before running each test 
    [TestInitialize()]
    public void MyTestInitialize()
    {
        _testCalendar.SetDate("27/jun/34");
        _testClock.SetTime(MudTime.CreatePrimaryTime(0, 0, 0, _utcTimezone, _testClock));
    }

    // Use TestCleanup to run code after each test has run
    // [TestCleanup()]
    // public void MyTestCleanup() { }
    //
    #endregion

    [TestMethod]
    public void StoredMudDateTimeFallback_UsesCurrentDateTimeAndNotifiesAdmins()
    {
        var discord = new Mock<IDiscordConnection>();
        Mock.Get(_gameworld).SetupGet(x => x.DiscordConnection).Returns(discord.Object);

        var result = MudDateTime.FromStoredStringOrFallback("99/jun/34 UTC 0:0:0", _testCalendar, _testClock,
            StoredMudDateTimeFallback.CurrentDateTime, "UnitTestOwner", 42, "Broken Date Holder", "BrokenField");

        Assert.AreEqual(_testCalendar.CurrentDate.GetDateString(), result.Date.GetDateString());
        discord.Verify(x => x.NotifyAdmins(It.Is<string>(text =>
            text.Contains("99/jun/34 UTC 0:0:0") &&
            text.Contains("UnitTestOwner #42") &&
            text.Contains("BrokenField") &&
            text.Contains("Fallback"))), Times.Once);
    }

    [TestMethod]
    public void ClockBuilder_SunsetSettingsSurviveReloadWithoutMovingCivilTime()
    {
        var actor = CreateBuilder();
        actor.SetupGet(x => x.Location.Zone.Id).Returns(27);
        var clock = new Clock(_testClock.SaveToXml(), _gameworld) { Id = 507 };
        Assert.IsTrue(clock.BuildingCommand(actor.Object, new StringStack("sunset fixed 17:45")));
        Assert.IsFalse(clock.BuildingCommand(actor.Object, new StringStack("sunset fixed 24:30")));
        Assert.AreEqual("6:15", clock.DisplayTime(clock.CurrentTime, "$h:$m"));
        Assert.IsTrue(clock.BuildingCommand(actor.Object, new StringStack("sunset here")));
        var saved = clock.SaveToXml();
        Assert.AreEqual(27L, (long)saved.Element("Sunset")!.Attribute("zone")!);
        var loaded = new Clock(saved, _gameworld);
        Assert.AreEqual("6:15", loaded.DisplayTime(loaded.CurrentTime, "$h:$m"));
        Assert.AreEqual(0, loaded.CurrentTime.Hours);
        Assert.IsTrue(loaded.BuildingCommand(actor.Object, new StringStack("sunset off")));
        Assert.IsNull(loaded.SaveToXml().Element("Sunset"));
        Assert.AreEqual("0:00", loaded.DisplayTime(loaded.CurrentTime, "$h:$m"));
    }

    [TestMethod]
    public void ClockBuilder_CanSetPrimaryTimezoneCurrentTimeAndCrudeIntervals()
    {
        var actor = CreateBuilder();
        var clock = new Clock(XElement.Parse(_testClock.SaveToXml().ToString()), _gameworld) { Id = 500 };
        var utc = new MudTimeZone(501, 0, 0, "UTC", "UTC", clock);
        var cst = new MudTimeZone(502, -6, 0, "Central", "CST", clock);
        clock.AddTimezone(utc);
        clock.AddTimezone(cst);
        clock.SetTime(MudTime.CreatePrimaryTime(0, 0, 0, utc, clock));

        Assert.IsTrue(clock.BuildingCommand(actor.Object, new StringStack("primary CST")));
        Assert.AreEqual(cst, clock.PrimaryTimezone);

        Assert.IsTrue(clock.BuildingCommand(actor.Object, new StringStack("time CST 6:30:00")));
        Assert.AreEqual(6, clock.CurrentTime.Hours);
        Assert.AreEqual(30, clock.CurrentTime.Minutes);

        Assert.IsTrue(clock.BuildingCommand(actor.Object, new StringStack("crude add 6 12 morningish")));
        Assert.IsTrue(clock.Show(actor.Object).Contains("morningish"));
    }

    [TestMethod]
    public void Clock_LoadFromXmlRoundTripsFractionalSpeedAndClearsReloadedCollections()
    {
        var xml = new XElement(_testClock.SaveToXml());
        xml.Element("InGameSecondsPerRealSecond")!.Value = "1.25";
        var clock = new Clock(xml, _gameworld) { Id = 505 };

        clock.LoadFromXml(new XElement(xml));

        Assert.AreEqual(1.25, clock.InGameSecondsPerRealSecond, 0.000001);
        Assert.AreEqual(2, clock.HourIntervalNames.Count);
        Assert.AreEqual(2, clock.HourIntervalLongNames.Count);
        Assert.AreEqual("12:00:00 a.m", clock.DisplayTime(clock.CurrentTime, TimeDisplayTypes.Short));
    }

    [TestMethod]
    public void Calendar_LoadFromXmlRejectsUnconfiguredGenericAstronomicalBoundary()
    {
        var xml = new XElement(_testCalendar.SaveToXml());
        xml.Element("dayboundary")!.SetAttributeValue("type", "AstronomicalEvent");

        var exception = Assert.ThrowsExactly<XmlException>(() => new Calendar(xml, _gameworld));

        StringAssert.Contains(exception.Message, "not configured");
    }

    [TestMethod]
    public void TimezoneBuilder_CanEditAliasNameAndOffset()
    {
        var actor = CreateBuilder();
        var clock = new Clock(XElement.Parse(_testClock.SaveToXml().ToString()), _gameworld) { Id = 510 };
        var timezone = new MudTimeZone(99, 1, 0, "Offset One", "O1", clock);
        clock.AddTimezone(timezone);

        Assert.IsTrue(timezone.BuildingCommand(actor.Object, new StringStack("alias O2")));
        Assert.IsTrue(timezone.BuildingCommand(actor.Object, new StringStack("name Offset Two")));
        Assert.IsTrue(timezone.BuildingCommand(actor.Object, new StringStack("offset 2 30")));

        Assert.AreEqual("O2", timezone.Alias);
        Assert.AreEqual("Offset Two", timezone.Description);
        Assert.AreEqual(2, timezone.OffsetHours);
        Assert.AreEqual(30, timezone.OffsetMinutes);
    }

    [TestMethod]
    public void ListenerFactory_FutureNonPrimaryTimezone_DoesNotExecuteImmediately()
    {
        _testClock.SetTime(MudTime.CreatePrimaryTime(34, 23, 13, _utcTimezone, _testClock));
        var target = new MudDateTime(_testCalendar.CurrentDate,
            MudTime.FromLocalTime(0, 0, 8, _cstTimezone, _testClock), _cstTimezone);
        var executed = false;

        var listener = ListenerFactory.CreateDateTimeListener(target, _ => executed = true, [], "Timezone test");

        Assert.IsFalse(executed);
        Assert.IsNotNull(listener);
        listener.CancelListener();
    }

    [TestMethod]
    public void CalendarBuilder_CanEditWeekdaysMonthsAndPreview()
    {
        var actor = CreateBuilder();
        var calendar = new Calendar(XElement.Parse(_testCalendar.SaveToXml().ToString()), _gameworld) { Id = 520 };
        calendar.FeedClock = _testClock;
        calendar.SetDate("27/jun/34");

        Assert.IsTrue(calendar.BuildingCommand(actor.Object, new StringStack("weekday add Bonus Day")));
        Assert.IsTrue(calendar.Weekdays.Any(x => x.EqualTo("Bonus Day")));

        Assert.IsTrue(calendar.BuildingCommand(actor.Object, new StringStack("month add tst testmonth \"Test Month\" 5 99")));
        Assert.IsTrue(calendar.Months.Any(x => x.Alias.EqualTo("testmonth")));

        Assert.IsTrue(calendar.BuildingCommand(actor.Object, new StringStack("month nonweekday add testmonth 5")));
        Assert.IsTrue(calendar.Months.First(x => x.Alias.EqualTo("testmonth")).NonWeekdays.Contains(5));

        Assert.IsFalse(calendar.BuildingCommand(actor.Object, new StringStack("preview 34")));
    }

    [TestMethod]
    public void CalendarBuilder_CanEditAstronomicalMetadata()
    {
        var actor = CreateBuilder();
        var calendar = new Calendar(XElement.Parse(_testCalendar.SaveToXml().ToString()), _gameworld) { Id = 525 };
        calendar.FeedClock = _testClock;
        calendar.SetDate("27/jun/34");

        Assert.IsTrue(calendar.BuildingCommand(actor.Object, new StringStack("authority 10 20 0 0")));
        Assert.IsNotNull(calendar.AuthorityLocation);

        Assert.IsTrue(calendar.BuildingCommand(actor.Object, new StringStack("dayboundary fixed 6:00:00")));
        Assert.AreEqual(CalendarDayBoundaryType.FixedClockTime, calendar.DayBoundary);

        Assert.IsTrue(calendar.BuildingCommand(actor.Object, new StringStack("algorithm tabular-lunar")));
        Assert.AreEqual(CalendarAlgorithmType.TabularLunar, calendar.AlgorithmType);
        Assert.IsTrue(calendar.Show(actor.Object).Contains("MudInstant"));
        Assert.IsTrue(calendar.Show(actor.Object).Contains("Algorithm"));
    }

    [TestMethod]
    public void Calendar_RegnalPeriods_LoadSaveDisplayAndParse()
    {
        var calendar = CreateRegnalCalendar();

        Assert.AreEqual(2, calendar.RegnalPeriods.Count);
        Assert.AreEqual(2, calendar.SaveToXml().Element("regnalperiods")!.Elements("regnalperiod").Count());

        var charlesDate = calendar.GetDate("16/month3/1200");
        Assert.AreEqual("RY1 @charles-iii", calendar.DisplayDate(charlesDate, "$rq"));
        Assert.AreEqual("16/month3/1st year of King Charles III",
            calendar.DisplayDate(charlesDate, "$dd/$mm/$ir{$rt year of $rf}{$yo $EE}"));

        var ordinaryDate = calendar.GetDate("1/month1/1200");
        Assert.AreEqual("1/month1/1200th after era",
            calendar.DisplayDate(ordinaryDate, "$dd/$mm/$ir{$rt year of $rf}{$yo $EE}"));

        Assert.IsTrue(calendar.TryGetDate("month5 3rd RY20 @charles-iii", out var canonical, out var canonicalError), canonicalError);
        Assert.AreEqual("3/month5/1219", canonical.GetDateString());

        Assert.IsTrue(calendar.TryGetDate("regnal:charles-iii:20:month5:3", out var structured, out var structuredError), structuredError);
        Assert.AreEqual(canonical.GetDateString(), structured.GetDateString());

        Assert.IsTrue(calendar.TryGetDate("3 month5 20 King Charles III", out var natural, out var naturalError), naturalError);
        Assert.AreEqual(canonical.GetDateString(), natural.GetDateString());
        Assert.AreEqual("RY12 @arthur", calendar.DisplayDate(canonical, "$rq"));
    }

    [TestMethod]
    public void Calendar_TryGetDate_RejectsOversizedRegnalYearsWithoutThrowing()
    {
        var calendar = CreateRegnalCalendar();
        var oversizedYear = new string('9', 30);

        Assert.IsFalse(calendar.TryGetDate($"regnal:charles-iii:{oversizedYear}:month5:3", out _,
            out var structuredError));
        StringAssert.Contains(structuredError, "regnal year");

        Assert.IsFalse(calendar.TryGetDate($"month5 3rd RY{oversizedYear} @charles-iii", out _,
            out var canonicalError));
        StringAssert.Contains(canonicalError, "regnal year");
    }

    [TestMethod]
    public void MudDateTime_TryParse_AcceptsRegnalDateInput()
    {
        var calendar = CreateRegnalCalendar();
        var offsetTimezone = _testClock.Timezones.FirstOrDefault(x => x.Alias.EqualTo("O1"));
        if (offsetTimezone is null)
        {
            offsetTimezone = new MudTimeZone(907, 1, 0, "Offset One", "O1", _testClock);
            _testClock.AddTimezone(offsetTimezone);
        }

        Assert.IsTrue(MudDateTime.TryParse("month5 3rd RY20 @charles-iii 3:00:00 UTC", calendar, _testClock, null,
            out var parsed, out var error), error);

        Assert.AreEqual("3/month5/1219", parsed.Date.GetDateString());
        Assert.AreEqual(3, parsed.Time.Hours);

        Assert.IsTrue(MudDateTime.TryParse("month5 3rd RY20 @charles-iii 3:00:00 O1", calendar, _testClock, null,
            out var parsedWithDigitTimezone, out var digitTimezoneError), digitTimezoneError);
        Assert.AreEqual("3/month5/1219", parsedWithDigitTimezone.Date.GetDateString());
        Assert.AreEqual(offsetTimezone, parsedWithDigitTimezone.TimeZone);

        Assert.IsTrue(MudDateTime.TryParse("month5 3rd RY20 @charles-iii 3:00:00 O1", calendar, _testClock,
            out var parsedWithoutActor));
        Assert.AreEqual(offsetTimezone, parsedWithoutActor.TimeZone);

        Assert.IsTrue(MudDateTime.TryParse("regnal:charles-iii:20:month5:3 3:00:00 O1", calendar, _testClock, null,
            out var parsedStructuredWithDigitTimezone, out var structuredDigitTimezoneError), structuredDigitTimezoneError);
        Assert.AreEqual("3/month5/1219", parsedStructuredWithDigitTimezone.Date.GetDateString());
        Assert.AreEqual(offsetTimezone, parsedStructuredWithDigitTimezone.TimeZone);
    }

    [TestMethod]
    public void CalendarBuilder_RegnalPeriods_ValidateContinuityAndOpenPeriod()
    {
        var actor = CreateBuilder();
        var months = string.Join("", Enumerable.Range(1, 12).Select(x => MonthXml($"month{x}", x, 30)));
        var calendar = new Calendar(XElement.Parse(BuildCalendarXml(string.Empty, months)), _gameworld)
        {
            Id = 526,
            FeedClock = _testClock
        };
        calendar.SetDate("1/month1/1200");

        Assert.IsTrue(calendar.BuildingCommand(actor.Object,
            new StringStack("regnal add charles-iii \"Charles III\" \"King Charles III\" 15/month3/1200 14/month3/1208")));
        Assert.IsFalse(calendar.BuildingCommand(actor.Object,
            new StringStack("regnal add arthur Arthur \"King Arthur\" 16/month3/1208 open")));
        Assert.IsTrue(calendar.BuildingCommand(actor.Object,
            new StringStack("regnal add arthur Arthur \"King Arthur\" 15/month3/1208 open")));
        Assert.IsFalse(calendar.BuildingCommand(actor.Object,
            new StringStack("regnal add stephen Stephen \"King Stephen\" 15/month3/1210 open")));
        Assert.IsTrue(calendar.BuildingCommand(actor.Object,
            new StringStack("regnal end arthur 14/month3/1210")));
        Assert.IsTrue(calendar.BuildingCommand(actor.Object,
            new StringStack("regnal add stephen Stephen \"King Stephen\" 15/month3/1210 open")));
        Assert.IsFalse(calendar.BuildingCommand(actor.Object,
            new StringStack("regnal start stephen 16/month3/1210")));
    }

    [TestMethod]
    public void MudInstant_RoundTripsStorageOrderingAndLegacyBackfill()
    {
        _testCalendar.SetDate("27/jun/34");
        _testClock.SetTime(MudTime.CreatePrimaryTime(30, 59, 23, _utcTimezone, _testClock));
        var dateTime = new MudDateTime(_testCalendar.CurrentDate, _testClock.CurrentTime, _utcTimezone);

        var instant = MudInstant.FromMudDateTime(dateTime);

        Assert.IsTrue(MudInstant.TryParse(instant.GetStorageString(), out var parsed));
        Assert.AreEqual(instant, parsed);
        Assert.AreEqual(_testCalendar.Id, parsed.SourceCalendarId);
        Assert.AreEqual(_testClock.Id, parsed.SourceClockId);
        Assert.IsTrue(MudInstant.TryParse($"mudinstant:v1:{instant.Ticks}", out var legacyParsed));
        Assert.AreEqual(0, legacyParsed.SourceCalendarId);
        Assert.IsTrue(new MudInstant(instant.Epoch, instant.Ticks + 1) > instant);
        Assert.AreEqual(instant, MudInstant.FromLegacyState(_testCalendar, _testClock));

        var roundTrip = parsed.ToMudDateTime(_testCalendar, _testClock, _utcTimezone);

        Assert.AreEqual(dateTime.Date.GetDateString(), roundTrip.Date.GetDateString());
        Assert.AreEqual(dateTime.Time.Hours, roundTrip.Time.Hours);
        Assert.AreEqual(dateTime.Time.Minutes, roundTrip.Time.Minutes);
        Assert.AreEqual(dateTime.Time.Seconds, roundTrip.Time.Seconds);
    }

    [TestMethod]
    public void MudInstant_ConvertsAcrossSourceCalendarContext()
    {
        All<IClock> clocks = new();
        All<ICalendar> calendars = new();
        Mock<IFuturemud> mock = new();
        mock.SetupGet(x => x.Clocks).Returns(clocks);
        mock.SetupGet(x => x.Calendars).Returns(calendars);
        Mock<ISaveManager> saveManager = new();
        saveManager.Setup(x => x.Add(It.IsAny<ISaveable>()));
        mock.SetupGet(x => x.SaveManager).Returns(saveManager.Object);

        var clock = CreateTestClock(mock.Object, 904, out var utc);
        clocks.Add(clock);
        var months = string.Join("", Enumerable.Range(1, 12).Select(x => MonthXml($"month{x}", x, 30)));
        var source = new Calendar(XElement.Parse(BuildCalendarXml(string.Empty, months)), mock.Object) { Id = 901 };
        source.FeedClock = clock;
        source.SetDate("10/month1/1200");
        calendars.Add(source);

        var target = new Calendar(XElement.Parse(BuildCalendarXml(string.Empty, months)), mock.Object) { Id = 902 };
        target.FeedClock = clock;
        target.SetDate("5/month5/1300");
        calendars.Add(target);

        clock.SetTime(MudTime.CreatePrimaryTime(0, 30, 12, utc, clock));
        var instant = MudInstant.FromMudDateTime(new MudDateTime(source.CurrentDate, clock.CurrentTime, utc));
        var converted = instant.ToMudDateTime(target, clock, utc);

        Assert.AreEqual(source.Id, instant.SourceCalendarId);
        Assert.AreEqual(target.CurrentDate.GetDateString(), converted.Date.GetDateString());
        Assert.AreEqual(12, converted.Time.Hours);
        Assert.AreEqual(30, converted.Time.Minutes);
    }

    [TestMethod]
    public void MudInstant_RejectsUnresolvedSourceContext()
    {
        var instant = new MudInstant(MudInstant.CurrentEpoch, 12345, 999001, 999002);
        var partialContext = new MudInstant(MudInstant.CurrentEpoch, 12345, 999001, 0);

        var result = instant.ToMudDateTime(_testCalendar, _testClock, _utcTimezone);

        Assert.IsTrue(result.Equals(MudDateTime.Never));
        Assert.IsTrue(partialContext.ToMudDateTime(_testCalendar, _testClock, _utcTimezone).Equals(MudDateTime.Never));
    }

    [TestMethod]
    public void Calendar_FixedDayBoundaryAdvancesOnBoundaryInsteadOfMidnight()
    {
        All<IClock> clocks = new();
        All<ICalendar> calendars = new();
        Mock<IFuturemud> mock = new();
        mock.SetupGet(x => x.Clocks).Returns(clocks);
        mock.SetupGet(x => x.Calendars).Returns(calendars);
        Mock<ISaveManager> saveManager = new();
        saveManager.Setup(x => x.Add(It.IsAny<ISaveable>()));
        mock.SetupGet(x => x.SaveManager).Returns(saveManager.Object);

        var clock = CreateTestClock(mock.Object, 905, out var utc);
        clocks.Add(clock);
        var months = string.Join("", Enumerable.Range(1, 12).Select(x => MonthXml($"month{x}", x, 30)));
        var calendar = new Calendar(XElement.Parse(BuildCalendarXml(string.Empty, months,
            @"<dayboundary type=""FixedClockTime"" fixedTime=""6:0:0"" />")), mock.Object)
        {
            Id = 903
        };
        calendar.FeedClock = clock;
        calendar.SetDate("1/month1/1200");
        calendars.Add(calendar);
        clock.SetTime(MudTime.CreatePrimaryTime(0, 59, 23, utc, clock));

        clock.CurrentTime.AddSeconds(60);

        Assert.AreEqual("1/month1/1200", $"{calendar.CurrentDate.Day}/{calendar.CurrentDate.Month.Alias}/{calendar.CurrentDate.Year}");
        var physicalAfterMidnight = calendar.CurrentInstant.ToMudDateTime(calendar, clock, utc);
        Assert.AreEqual("2/month1/1200", $"{physicalAfterMidnight.Date.Day}/{physicalAfterMidnight.Date.Month.Alias}/{physicalAfterMidnight.Date.Year}");

        clock.CurrentTime.AddSeconds(6 * 60 * 60);

        Assert.AreEqual("2/month1/1200", $"{calendar.CurrentDate.Day}/{calendar.CurrentDate.Month.Alias}/{calendar.CurrentDate.Year}");
    }

    [TestMethod]
    public void Calendar_LegacyXmlWithoutAlgorithm_LoadsFixedMonthBehaviour()
    {
        Assert.AreEqual(CalendarAlgorithmType.FixedMonths, _testCalendar.AlgorithmType);
        Assert.AreEqual(CalendarDayBoundaryType.ClockMidnight, _testCalendar.DayBoundary);
        Assert.AreEqual(0, _testCalendar.RegnalPeriods.Count);
        Assert.AreEqual(14, _testCalendar.CreateYear(34).Months.Count);
        Assert.AreEqual(365, _testCalendar.CountDaysInYear(34));
    }

    [TestMethod]
    public void CalendarAlgorithms_GenerateCalculatedAndAstronomicalLeapMonths()
    {
        var hebrew = new Calendar(XElement.Parse(BuildCalendarXml(
            @"<algorithm type=""calculated-hebrew"" />",
            string.Join("", new[]
            {
                MonthXml("nisan", 1, 30),
                MonthXml("iyyar", 2, 29),
                MonthXml("sivan", 3, 30),
                MonthXml("tammuz", 4, 29),
                MonthXml("av", 5, 30),
                MonthXml("elul", 6, 29),
                MonthXml("tishrei", 7, 30),
                MonthXml("heshvan", 8, 29),
                MonthXml("kislev", 9, 30),
                MonthXml("tevet", 10, 29),
                MonthXml("shevat", 11, 30),
                MonthXml("adar", 12, 29),
                MonthXml("adar-i", 13, 30),
                MonthXml("adar-ii", 14, 29)
            }),
            @"<dayboundary type=""SunsetAtAuthorityLocation"" />")), _gameworld);
        hebrew.FeedClock = _testClock;
        var hebrewLeapYear = Enumerable.Range(1200, 19).First(CalculatedHebrewCalendarAlgorithm.IsLeapYear);
        var hebrewYear = hebrew.CreateYear(hebrewLeapYear);

        Assert.AreEqual(CalendarAlgorithmType.CalculatedHebrew, hebrew.AlgorithmType);
        Assert.AreEqual(CalendarDayBoundaryType.SunsetAtAuthorityLocation, hebrew.DayBoundary);
        Assert.IsTrue(hebrewYear.Months.Any(x => x.Alias.EqualTo("adar-i")));
        Assert.IsTrue(hebrewYear.Months.Any(x => x.Alias.EqualTo("adar-ii")));

        var babylonian = new Calendar(XElement.Parse(BuildCalendarXml(
            @"<algorithm type=""astronomical-lunar"" variant=""babylonian-regulated"" />",
            string.Join("", Enumerable.Range(1, 12).Select(x => MonthXml($"month{x}", x, x % 2 == 1 ? 30 : 29)))
            + MonthXml("addaru-ii", 13, 29)
            + MonthXml("ululu-ii", 14, 29))), _gameworld);
        babylonian.FeedClock = _testClock;
        var babylonianLeapYear = Enumerable.Range(1200, 19).First(AstronomicalLunarCalendarAlgorithm.IsMetonicLeapYear);
        var babylonianYear = babylonian.CreateYear(babylonianLeapYear);

        Assert.AreEqual(CalendarAlgorithmType.AstronomicalLunar, babylonian.AlgorithmType);
        Assert.IsTrue(babylonianYear.Months.Any(x => x.Alias.EqualTo("addaru-ii") || x.Alias.EqualTo("ululu-ii")));
    }

    private static Mock<ICharacter> CreateBuilder()
    {
        var output = new Mock<IOutputHandler>();
        output.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
        var account = new Mock<IAccount>();
        account.SetupGet(x => x.LineFormatLength).Returns(120);
        account.SetupGet(x => x.UseUnicode).Returns(false);
        var actor = new Mock<ICharacter>();
        actor.SetupGet(x => x.Gameworld).Returns(_gameworld);
        actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
        actor.SetupGet(x => x.Account).Returns(account.Object);
        actor.SetupGet(x => x.InnerLineFormatLength).Returns(120);
        return actor;
    }

    private static Calendar CreateRegnalCalendar()
    {
        var months = string.Join("", Enumerable.Range(1, 12).Select(x => MonthXml($"month{x}", x, 30)));
        var regnalXml = @"<regnalperiods>
  <regnalperiod key=""charles-iii"" short=""Charles III"" full=""King Charles III"" start=""15/month3/1200"" end=""14/month3/1208"" />
  <regnalperiod key=""arthur"" short=""Arthur"" full=""King Arthur"" start=""15/month3/1208"" />
</regnalperiods>";
        var calendar = new Calendar(XElement.Parse(BuildCalendarXml(string.Empty, months,
            @"<dayboundary type=""ClockMidnight"" />", regnalXml)), _gameworld)
        {
            Id = 906,
            FeedClock = _testClock
        };
        calendar.SetDate("1/month1/1200");
        return calendar;
    }

    private static string BuildCalendarXml(string algorithmXml, string monthsXml, string dayBoundaryXml = @"<dayboundary type=""ClockMidnight"" />",
        string regnalXml = @"<regnalperiods />")
    {
        return $@"<calendar>
  <alias>test-calendar</alias>
  <shortname>Test Calendar</shortname>
  <fullname>Test Calendar</fullname>
  <description>Test</description>
  <shortstring>$dd/$mo/$yy</shortstring>
  <longstring>$dd $mo $yy</longstring>
  <wordystring>$dd $mo $yy</wordystring>
  <plane>earth</plane>
  <feedclock>0</feedclock>
  <epochyear>1200</epochyear>
  <weekdayatepoch>0</weekdayatepoch>
  <ancienterashortstring>BE</ancienterashortstring>
  <ancienteralongstring>before era</ancienteralongstring>
  <modernerashortstring>AE</modernerashortstring>
  <moderneralongstring>after era</moderneralongstring>
  <weekdays>
    <weekday>First</weekday>
    <weekday>Second</weekday>
    <weekday>Third</weekday>
    <weekday>Fourth</weekday>
    <weekday>Fifth</weekday>
    <weekday>Sixth</weekday>
    <weekday>Seventh</weekday>
  </weekdays>
  <months>{monthsXml}</months>
  <intercalarymonths />
  {regnalXml}
  {algorithmXml}
  {dayBoundaryXml}
</calendar>";
    }

    private static string MonthXml(string alias, int order, int days)
    {
        return $@"<month><alias>{alias}</alias><shortname>{alias}</shortname><fullname>{alias}</fullname><nominalorder>{order}</nominalorder><normaldays>{days}</normaldays><intercalarydays /><specialdays /><nonweekdays /></month>";
    }

    private static Clock CreateTestClock(IFuturemud gameworld, long id, out IMudTimeZone utc)
    {
        var clock = new Clock(XElement.Parse(@"<Clock>  <Alias>UTC</Alias>  <Description>Universal Time Clock</Description>  <ShortDisplayString>$j:$m:$s $i</ShortDisplayString>  <SuperDisplayString>$j:$m:$s $i $t</SuperDisplayString>  <LongDisplayString>$c $i</LongDisplayString>  <SecondsPerMinute>60</SecondsPerMinute>  <MinutesPerHour>60</MinutesPerHour>  <HoursPerDay>24</HoursPerDay>  <InGameSecondsPerRealSecond>2</InGameSecondsPerRealSecond>  <SecondFixedDigits>2</SecondFixedDigits>  <MinuteFixedDigits>2</MinuteFixedDigits>  <HourFixedDigits>0</HourFixedDigits>  <NoZeroHour>true</NoZeroHour>  <NumberOfHourIntervals>2</NumberOfHourIntervals>  <HourIntervalNames>    <HourIntervalName>a.m</HourIntervalName>    <HourIntervalName>p.m</HourIntervalName>  </HourIntervalNames>  <HourIntervalLongNames>    <HourIntervalLongName>in the morning</HourIntervalLongName>    <HourIntervalLongName>in the afternoon</HourIntervalLongName>  </HourIntervalLongNames>  <CrudeTimeIntervals>    <CrudeTimeInterval text=""night"" Lower=""-2"" Upper=""4""/>    <CrudeTimeInterval text=""morning"" Lower=""4"" Upper=""12""/>    <CrudeTimeInterval text=""afternoon"" Lower=""12"" Upper=""18""/>    <CrudeTimeInterval text=""evening"" Lower=""18"" Upper=""22""/>  </CrudeTimeIntervals></Clock>"), gameworld) { Id = id };
        utc = new MudTimeZone((int)id + 1, 0, 0, "Universal Time Clock", "UTC", clock);
        clock.AddTimezone(utc);
        clock.SetTime(MudTime.CreatePrimaryTime(0, 0, 0, utc, clock));
        return clock;
    }

    [TestMethod]
    public void TestIntervals()
    {
        bool assertionHit1 = false;
        bool assertionHit2 = false;
        DateListener listener2 = new(_testCalendar, 28, "jung", 34, _utcTimezone, 0, objs => assertionHit1 = true, new object[] { }, "Test");
        DateListener listener1 = new(_testCalendar, 1, "kepler", 34, _utcTimezone, 0, objs => assertionHit2 = true, new object[] { }, "Test");

        _testCalendar.CurrentDate.AdvanceDays(1);
        Assert.AreEqual(true, assertionHit1, "Didn't advance from 27th to 28th");

        MudDate expectedNextDate = _testCalendar.GetDate("1/kep/34");

        RecurringInterval daily = new()
        {
            IntervalAmount = 1,
            Modifier = 0,
            Type = IntervalType.Daily
        };

        Assert.AreEqual(expectedNextDate.GetDateString(), daily.GetNextDateExclusive(_testCalendar, _testCalendar.CurrentDate).GetDateString(), "The daily interval after the 28th was not the 1st");
        _testCalendar.CurrentDate.AdvanceDays(1);
        Assert.AreEqual(true, assertionHit2, "Didn't advance to new month");
    }

    [TestMethod]
    public void TestIntervalsWithDifferentTimezones()
    {
        bool assertionHit1 = false;
        DateListener listener1 = new(_testCalendar, 28, "jung", 34, _cstTimezone, 0, objs => assertionHit1 = true, new object[] { }, "Test");
        _testCalendar.CurrentDate.AdvanceDays(1);
        listener1.CancelListener();
        Assert.AreEqual(false, assertionHit1, "Advanced from 27th to 28th in the CST timezone, should have only advanced in UTC timezone");
    }

    [TestMethod]
    public void TestDateAddMethods()
    {
        Clock clock = new(XElement.Parse(@"<Clock>  <Alias>UTC</Alias>  <Description>Universal Time Clock</Description>  <ShortDisplayString>$j:$m:$s $i</ShortDisplayString>  <SuperDisplayString>$j:$m:$s $i $t</SuperDisplayString>  <LongDisplayString>$c $i</LongDisplayString>  <SecondsPerMinute>60</SecondsPerMinute>  <MinutesPerHour>60</MinutesPerHour>  <HoursPerDay>24</HoursPerDay>  <InGameSecondsPerRealSecond>2</InGameSecondsPerRealSecond>  <SecondFixedDigits>2</SecondFixedDigits>  <MinuteFixedDigits>2</MinuteFixedDigits>  <HourFixedDigits>0</HourFixedDigits>  <NoZeroHour>true</NoZeroHour>  <NumberOfHourIntervals>2</NumberOfHourIntervals>  <HourIntervalNames>    <HourIntervalName>a.m</HourIntervalName>    <HourIntervalName>p.m</HourIntervalName>  </HourIntervalNames>  <HourIntervalLongNames>    <HourIntervalLongName>in the morning</HourIntervalLongName>    <HourIntervalLongName>in the afternoon</HourIntervalLongName>  </HourIntervalLongNames>  <CrudeTimeIntervals>    <CrudeTimeInterval text=""night"" Lower=""-2"" Upper=""4""/>    <CrudeTimeInterval text=""morning"" Lower=""4"" Upper=""12""/>    <CrudeTimeInterval text=""afternoon"" Lower=""12"" Upper=""18""/>    <CrudeTimeInterval text=""evening"" Lower=""18"" Upper=""22""/>  </CrudeTimeIntervals></Clock>"), _gameworld)
        {
            Id = 1
        };
        Calendar calendar = new(XElement.Parse(@"<calendar>
  <alias>gregorian</alias>
  <shortname>Gregorian Calendar (EN-UK)</shortname>
  <fullname>The Gregorian Calendar, in English with British Date Display, circa 2012</fullname>
  <description><![CDATA[The calendar created by pope Gregory to replace the Julian calendar. English edition.]]></description>
  <shortstring>$dd/$mo/$yy</shortstring>
  <longstring>$nz$ww the $dt of $mf, $yy A.D</longstring>
  <wordystring>$NZ$ww on this $DT day of the month of $mf, in the $YO year of our Lord</wordystring>
  <plane>earth</plane>
  <feedclock>0</feedclock>
  <epochyear>2010</epochyear>
  <weekdayatepoch>4</weekdayatepoch>
  <ancienterashortstring>BC</ancienterashortstring>
  <ancienteralongstring>before Christ</ancienteralongstring>
  <modernerashortstring>AD</modernerashortstring>
  <moderneralongstring>year of our Lord</moderneralongstring>
  <weekdays>
	<weekday>Monday</weekday>
	<weekday>Tuesday</weekday>
	<weekday>Wednesday</weekday>
	<weekday>Thursday</weekday>
	<weekday>Friday</weekday>
	<weekday>Saturday</weekday>
	<weekday>Sunday</weekday>
  </weekdays>
  <months>
	<month>
	  <alias>january</alias>
	  <shortname>jan</shortname>
	  <fullname>January</fullname>
	  <nominalorder>1</nominalorder>
	  <normaldays>31</normaldays>
	  <intercalarydays />
	  <specialdays>
		<specialday day=""26"" short=""Australia Day"" long=""Australia Day"" />
	  </specialdays>
	  <nonweekdays />
	</month>
	<month>
	  <alias>february</alias>
	  <shortname>feb</shortname>
	  <fullname>February</fullname>
	  <nominalorder>2</nominalorder>
	  <normaldays>28</normaldays>
	  <intercalarydays>
		<intercalary>
		  <insertdays>1</insertdays>
		  <nonweekdays />
		  <removenonweekdays />
		  <specialdays>
			<specialday day=""29"" short=""Backwards Day"" long=""Backwards Day"" />
		  </specialdays>
		  <removespecialdays />
		  <intercalaryrule>
			<offset>0</offset>
			<divisor>4</divisor>
			<exceptions>
			  <intercalaryrule>
				<offset>0</offset>
				<divisor>100</divisor>
				<exceptions>
				  <intercalaryrule>
					<offset>0</offset>
					<divisor>400</divisor>
					<exceptions />
					<ands />
					<ors />
				  </intercalaryrule>
				</exceptions>
				<ands />
				<ors />
			  </intercalaryrule>
			</exceptions>
			<ands />
			<ors />
		  </intercalaryrule>
		</intercalary>
	  </intercalarydays>
	  <specialdays />
	  <nonweekdays />
	</month>
	<month>
	  <alias>march</alias>
	  <shortname>mar</shortname>
	  <fullname>March</fullname>
	  <nominalorder>3</nominalorder>
	  <normaldays>31</normaldays>
	  <intercalarydays />
	  <specialdays />
	  <nonweekdays />
	</month>
	<month>
	  <alias>april</alias>
	  <shortname>apr</shortname>
	  <fullname>April</fullname>
	  <nominalorder>4</nominalorder>
	  <normaldays>30</normaldays>
	  <intercalarydays />
	  <specialdays />
	  <nonweekdays />
	</month>
	<month>
	  <alias>may</alias>
	  <shortname>may</shortname>
	  <fullname>May</fullname>
	  <nominalorder>5</nominalorder>
	  <normaldays>31</normaldays>
	  <intercalarydays />
	  <specialdays />
	  <nonweekdays />
	</month>
	<month>
	  <alias>june</alias>
	  <shortname>jun</shortname>
	  <fullname>June</fullname>
	  <nominalorder>6</nominalorder>
	  <normaldays>30</normaldays>
	  <intercalarydays />
	  <specialdays />
	  <nonweekdays />
	</month>
	<month>
	  <alias>july</alias>
	  <shortname>jul</shortname>
	  <fullname>July</fullname>
	  <nominalorder>7</nominalorder>
	  <normaldays>31</normaldays>
	  <intercalarydays />
	  <specialdays />
	  <nonweekdays />
	</month>
	<month>
	  <alias>august</alias>
	  <shortname>aug</shortname>
	  <fullname>August</fullname>
	  <nominalorder>8</nominalorder>
	  <normaldays>31</normaldays>
	  <intercalarydays />
	  <specialdays />
	  <nonweekdays />
	</month>
	<month>
	  <alias>september</alias>
	  <shortname>sep</shortname>
	  <fullname>September</fullname>
	  <nominalorder>9</nominalorder>
	  <normaldays>30</normaldays>
	  <intercalarydays />
	  <specialdays />
	  <nonweekdays />
	</month>
	<month>
	  <alias>october</alias>
	  <shortname>oct</shortname>
	  <fullname>October</fullname>
	  <nominalorder>10</nominalorder>
	  <normaldays>31</normaldays>
	  <intercalarydays />
	  <specialdays />
	  <nonweekdays />
	</month>
	<month>
	  <alias>november</alias>
	  <shortname>nov</shortname>
	  <fullname>November</fullname>
	  <nominalorder>11</nominalorder>
	  <normaldays>30</normaldays>
	  <intercalarydays />
	  <specialdays />
	  <nonweekdays />
	</month>
	<month>
	  <alias>december</alias>
	  <shortname>dec</shortname>
	  <fullname>December</fullname>
	  <nominalorder>12</nominalorder>
	  <normaldays>31</normaldays>
	  <intercalarydays />
	  <specialdays>
		<specialday day=""25"" short=""Christmas"" long=""Christmas Day"" />
		<specialday day=""26"" short=""Boxing Day"" long=""Boxing Day"" />
		<specialday day=""31"" short=""New Years Eve"" long=""New Years Eve"" />
	  </specialdays>
	  <nonweekdays />
	</month>
  </months>
  <intercalarymonths />
</calendar>"), _gameworld)
        {
            Id = 1,
            FeedClock = clock
        };
        calendar.SetDate("15/01/2020");

        MudDate cd = calendar.CurrentDate;

        cd.AdvanceDays(1);
        Assert.IsTrue(cd.Day == 16 && cd.Month.Alias == "january" && cd.Year == 2020, $"Advancing 1 day from 15th to 16th January failed: {cd}");

        cd.AdvanceDays(15);
        Assert.IsTrue(cd.Day == 31 && cd.Month.Alias == "january" && cd.Year == 2020, $"Advancing 15 days from 16th to 31st January failed: {cd}");

        cd.AdvanceDays(2);
        Assert.IsTrue(cd.Day == 2 && cd.Month.Alias == "february" && cd.Year == 2020, $"Advancing 2 days from 31st Jan to 2nd Feb failed: {cd}");

        cd.AdvanceDays(-2);
        Assert.IsTrue(cd.Day == 31 && cd.Month.Alias == "january" && cd.Year == 2020, $"Advancing -2 days to 31st Jan from 2nd Feb failed: {cd}");

        cd.AdvanceDays(-31);
        Assert.IsTrue(cd.Day == 31 && cd.Month.Alias == "december" && cd.Year == 2019, $"Advancing -31 days from 31st January to 31st December failed: {cd}");

        cd.AdvanceMonths(1, false, true);
        Assert.IsTrue(cd.Day == 31 && cd.Month.Alias == "january" && cd.Year == 2020, $"Advancing 1 month from 31st December to 31st January failed: {cd}");

        cd.AdvanceMonths(1, false, true);
        Assert.IsTrue(cd.Day == 29 && cd.Month.Alias == "february" && cd.Year == 2020, $"Advancing 1 month from 31st January to 29th February failed: {cd}");

        cd.AdvanceMonths(1, false, true);
        Assert.IsTrue(cd.Day == 29 && cd.Month.Alias == "march" && cd.Year == 2020, $"Advancing 1 month from 29th February to 29th March failed: {cd}");

        calendar.SetDate("31/01/2020");
        cd = calendar.CurrentDate;

        cd.AdvanceMonths(2, false, true);
        Assert.IsTrue(cd.Day == 31 && cd.Month.Alias == "march" && cd.Year == 2020, $"Advancing 2 months from 31st January to 31st March failed: {cd}");

        cd.AdvanceMonths(-4, false, true);
        Assert.IsTrue(cd.Day == 30 && cd.Month.Alias == "november" && cd.Year == 2019, $"Advancing -4 months from 31st March to 30th November failed: {cd}");

        cd.AdvanceYears(1, false);
        Assert.IsTrue(cd.Day == 30 && cd.Month.Alias == "november" && cd.Year == 2020, $"Advancing 1 year from 30 November 2019 to 30 November 2020 failed: {cd}");

        cd.AdvanceYears(2, false);
        Assert.IsTrue(cd.Day == 30 && cd.Month.Alias == "november" && cd.Year == 2022, $"Advancing 2 years from 30 November 2020 to 30 November 2022 failed: {cd}");

        cd.AdvanceYears(-10, false);
        Assert.IsTrue(cd.Day == 30 && cd.Month.Alias == "november" && cd.Year == 2012, $"Advancing -10 years from 30 November 2022 to 30 November 2012 failed: {cd}");

        calendar.SetDate("29/02/2020");
        cd = calendar.CurrentDate;

        cd.AdvanceYears(1, false);
        Assert.IsTrue(cd.Day == 28 && cd.Month.Alias == "february" && cd.Year == 2021, $"Advancing 1 year from 29 Feb 2020 to 28 Feb 2021 failed: {cd}");

        cd.AdvanceYears(-1, false);
        Assert.IsTrue(cd.Day == 28 && cd.Month.Alias == "february" && cd.Year == 2020, $"Advancing -1 year to 29 Feb 2020 from 28 Feb 2021 failed: {cd}");

        calendar.SetDate("29/02/2020");
        cd = calendar.CurrentDate;

        cd.AdvanceYears(1, true);
        Assert.IsTrue(cd.Day == 1 && cd.Month.Alias == "march" && cd.Year == 2021, $"Advancing 1 year (with date normalisation) from 29 Feb 2020 to 1st Mar 2021 failed: {cd}");

        calendar.SetDate("01/01/2020");
        cd = calendar.CurrentDate;

        cd.AdvanceDays(366);
        Assert.IsTrue(cd.Day == 1 && cd.Month.Alias == "january" && cd.Year == 2021, $"Advancing 366 days from 31 Jan 2020 to 31 Jan 2021 failed: {cd}");

        cd.AdvanceDays(-366);
        Assert.IsTrue(cd.Day == 1 && cd.Month.Alias == "january" && cd.Year == 2020, $"Advancing -366 days to 31 Jan 2020 from 31 Jan 2021 failed: {cd}");
    }

    [TestMethod]
    public void TestMudTimeSpan()
    {
        bool result = MudTimeSpan.TryParse("24:0:0", out MudTimeSpan mts);
        Assert.IsTrue(result, "Was not valid using simple colon form for 24days.");
        Assert.AreEqual<TimeSpan>(TimeSpan.FromDays(24), mts);

        result = MudTimeSpan.TryParse("0:24:0:0", out mts);
        Assert.IsTrue(result, "Was not valid using simple colon form for 24hrs.");
        Assert.AreEqual<TimeSpan>(TimeSpan.FromHours(24), mts);

        result = MudTimeSpan.TryParse("24 days", out mts);
        Assert.IsTrue(result, "Was not valid using text - 24 days.");
        Assert.AreEqual<TimeSpan>(TimeSpan.FromDays(24), mts);

        result = MudTimeSpan.TryParse("2 months 5 days", out mts);
        Assert.IsTrue(result, "Was not valid using text - 2 months 5 days.");
        Assert.AreEqual<TimeSpan>(TimeSpan.FromDays(65), mts);

        result = MudTimeSpan.TryParse("3m", out mts);
        Assert.IsTrue(result, "Was not valid using text - 3m.");
        Assert.AreEqual<TimeSpan>(TimeSpan.FromMinutes(3), mts);

        result = MudTimeSpan.TryParse("3.000s", System.Globalization.CultureInfo.CreateSpecificCulture("de-DE"), out mts);
        Assert.IsTrue(result, "MudTimeSpan text parsing should accept invariant decimal syntax.");
        Assert.AreEqual<TimeSpan>(TimeSpan.FromSeconds(3), mts);

        Assert.AreEqual(3, MudTimeSpan.FromDays(3).DayComponentOnly);
        Assert.AreEqual(10, MudTimeSpan.FromMinutes(10).MinuteComponentOnly);
        Assert.AreEqual(2, MudTimeSpan.FromMinutes(120).HourComponentOnly);
        Assert.AreEqual(0, MudTimeSpan.FromMinutes(120).MinuteComponentOnly);

        Assert.AreEqual<string>("5 weeks 302400000ms", MudTimeSpan.FromWeeks(5, 3.5).GetRoundTripParseText);
        Assert.AreEqual<string>("30000ms", MudTimeSpan.FromSeconds(30).GetRoundTripParseText);
        Assert.AreEqual<string>("zero", MudTimeSpan.Zero.GetRoundTripParseText);

        mts = MudTimeSpan.FromMonths(3, 14.357);
        Assert.IsTrue(mts.Equals(MudTimeSpan.Parse(mts.GetRoundTripParseText)), "The round-tripped MudTimeSpan was not equal to itself");

        Assert.AreEqual(120, MudTimeSpan.FromMinutes(2).Seconds);
        Assert.AreEqual(2, MudTimeSpan.FromMinutes(2).Minutes);
        Assert.AreEqual(2, MudTimeSpan.FromHours(2).Hours);
    }

    [TestMethod]
    public void MudDate_SignedDaysDifferenceAndCompletedYearsAreCalendarAware()
    {
        var birthday = _testCalendar.GetDate("20/jung/20");
        var dayBeforeBirthday = _testCalendar.GetDate("19/jung/34");
        var birthdayThisYear = _testCalendar.GetDate("20/jung/34");

        Assert.AreEqual(-1, dayBeforeBirthday.SignedDaysDifference(birthdayThisYear));
        Assert.AreEqual(1, birthdayThisYear.SignedDaysDifference(dayBeforeBirthday));
        Assert.AreEqual(13, dayBeforeBirthday.YearsDifference(birthday));
        Assert.AreEqual(14, birthdayThisYear.YearsDifference(birthday));
    }

    [TestMethod]
    public void MudDate_AdvanceMonthsCanSkipConfiguredIntercalaryMonths()
    {
        var includingIntercalaries = _testCalendar.GetDate("1/mendel/34");
        var skippingIntercalaries = new MudDate(includingIntercalaries);

        includingIntercalaries.AdvanceMonths(1, false, true);
        skippingIntercalaries.AdvanceMonths(1, true, true);

        Assert.AreEqual("tranquility", includingIntercalaries.Month.Alias);
        Assert.AreEqual(34, includingIntercalaries.Year);
        Assert.AreEqual("archimedes", skippingIntercalaries.Month.Alias);
        Assert.AreEqual(35, skippingIntercalaries.Year);
    }

    [TestMethod]
    public void Calendar_RandomBirthdayAlwaysProducesTheRequestedCompletedAge()
    {
        _testCalendar.SetDate("19/jung/34");
        for (var i = 0; i < 20; i++)
        {
            var birthday = _testCalendar.GetRandomBirthday(14);
            Assert.AreEqual(14, _testCalendar.CurrentDate.YearsDifference(birthday));
        }
    }

    [TestMethod]
    public void MudDateTime_MonthBoundariesRespectCalendarDayBoundary()
    {
        var value = new MudDateTime(_testCalendar.GetDate("14/jung/34"),
            MudTime.FromLocalTime(0, 0, 12, _utcTimezone, _testClock), _utcTimezone);

        var start = value.StartOfMonth();
        var end = value.EndOfMonth();

        Assert.AreEqual("1/jung/34", start.Date.GetDateString());
        Assert.AreEqual(0, start.Time.Hours);
        Assert.AreEqual("28/jung/34", end.Date.GetDateString());
        Assert.AreEqual(23, end.Time.Hours);
        Assert.AreEqual(59, end.Time.Minutes);
        Assert.AreEqual(59, end.Time.Seconds);
    }

    [TestMethod]
    public void TestMudTimeSpanDescribe()
    {
        Assert.AreEqual<string>("less than a second", MudTimeSpan.Zero.Describe());
        Assert.AreEqual<string>("3 days", MudTimeSpan.FromDays(3).Describe());
        Assert.AreEqual<string>("3 weeks", MudTimeSpan.FromWeeks(3).Describe());
        Assert.AreEqual<string>("1 week and 1 day", MudTimeSpan.FromWeeks(1, 1.0).Describe());
        Assert.AreEqual<string>("4 minutes and 30 seconds", MudTimeSpan.FromMinutes(4.5).Describe());
    }

    [TestMethod]
    public void TestTimeCompare()
    {
        Assert.IsTrue(new MudDateTime("2/kep/22 UTC 14:22:17", _testCalendar, _testClock) < new MudDateTime("2/kep/22 UTC 14:28:17", _testCalendar, _testClock));
        Assert.IsTrue(new MudDateTime("2/kep/22 UTC 14:22:17", _testCalendar, _testClock) < new MudDateTime("2/kep/22 UTC 15:22:17", _testCalendar, _testClock));
        Assert.IsTrue(new MudDateTime("2/kep/22 UTC 14:22:17", _testCalendar, _testClock) < new MudDateTime("2/kep/22 UTC 14:22:18", _testCalendar, _testClock));
        Assert.IsTrue(new MudDateTime("2/kep/22 CST 14:22:17", _testCalendar, _testClock) < new MudDateTime("2/kep/22 CST 14:22:18", _testCalendar, _testClock));
        Assert.IsTrue(new MudDateTime("2/kep/22 CST 3:22:17", _testCalendar, _testClock) < new MudDateTime("2/kep/22 CST 3:22:18", _testCalendar, _testClock));
        Assert.IsFalse(new MudDateTime("2/kep/22 CST 3:22:17", _testCalendar, _testClock) < new MudDateTime("2/kep/22 CST 3:22:17", _testCalendar, _testClock));
        Assert.IsTrue(new MudDateTime("1/kep/22 CST 3:22:17", _testCalendar, _testClock) < new MudDateTime("2/kep/22 CST 3:22:17", _testCalendar, _testClock));
        Assert.IsTrue(new MudDateTime("2/kep/22 CST 3:22:17", _testCalendar, _testClock).CompareTo(new MudDateTime("2/kep/22 CST 3:22:17", _testCalendar, _testClock)) == 0);
        Assert.IsFalse(new MudDateTime("2/kep/22 UTC 8:22:17", _testCalendar, _testClock).CompareTo(new MudDateTime("2/kep/22 CST 3:22:17", _testCalendar, _testClock)) == 0);
        Assert.IsTrue(new MudDateTime("2/kep/22 UTC 9:22:17", _testCalendar, _testClock).CompareTo(new MudDateTime("2/kep/22 CST 3:22:17", _testCalendar, _testClock)) == 0);
    }

    [TestMethod]
    public void TestConversionBetweenCalendars()
    {
        Calendar calendar1 = new(XElement.Parse(@"<calendar>
   <alias>eldarin-sindarin</alias>
   <shortname>Eldarin Calendar (Sindarin)</shortname>
   <fullname>The Eldarin Calendar, in Sindarin</fullname>
   <description><![CDATA[The Eldarin Calendar of the Sindarin elves, with Sindarin month and holiday names]]></description>
   <shortstring>$dd/$mo/$yy</shortstring>
   <longstring>$nz$ww the $dt of $mf, $ee $yy</longstring>
   <wordystring>$NZ$ww on this $DT day of the month of $mf, in the $YO $EE</wordystring>
   <plane>arda</plane>
   <feedclock>0</feedclock>
   <epochyear>0</epochyear>
   <weekdayatepoch>1</weekdayatepoch>
   <ancienterashortstring>bef.</ancienterashortstring>
   <ancienteralongstring>Before the Third Age</ancienteralongstring>
   <modernerashortstring>T.A.</modernerashortstring>
   <moderneralongstring>Third Age</moderneralongstring>
   <weekdays>
	 <weekday>Orgilion</weekday>
	 <weekday>Oranor</weekday>
	 <weekday>Orithil</weekday>
	 <weekday>Orgaladhad</weekday>
	 <weekday>Ormenel</weekday>
	 <weekday>Orbelain</weekday>
   </weekdays>
   <months>
	<month>
	   <alias>yestare</alias>
	   <shortname>yes</shortname>
	   <fullname>Yestarë</fullname>
	   <nominalorder>1</nominalorder>
	   <normaldays>1</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	 <month>
	   <alias>ethuil</alias>
	   <shortname>eth</shortname>
	   <fullname>Ethuil</fullname>
	   <nominalorder>2</nominalorder>
	   <normaldays>54</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	 <month>
	   <alias>laer</alias>
	   <shortname>lae</shortname>
	   <fullname>Laer</fullname>
	   <nominalorder>3</nominalorder>
	   <normaldays>72</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	 <month>
	   <alias>iavas</alias>
	   <shortname>iav</shortname>
	   <fullname>Iavas</fullname>
	   <nominalorder>4</nominalorder>
	   <normaldays>54</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	 <month>
	   <alias>enedhin</alias>
	   <shortname>ene</shortname>
	   <fullname>Enedhin</fullname>
	   <nominalorder>5</nominalorder>
	   <normaldays>3</normaldays>
	   <intercalarydays>
		<intercalary>
		  <insertdays>3</insertdays>
		  <specialdays>
			</specialdays>
		  <nonweekdays/>
			  <removenonweekdays />
			  <removespecialdays />
			  <intercalaryrule>
				<offset>0</offset>
				<divisor>12</divisor>
				<exceptions>
				  <intercalaryrule>
					<offset>0</offset>
					<divisor>144</divisor>
					<exceptions>
					</exceptions>
					<ands />
					<ors />
				  </intercalaryrule>
				</exceptions>
				<ands />
				<ors />
			  </intercalaryrule>
		</intercalary>
	  </intercalarydays>
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	 <month>
	   <alias>firith</alias>
	   <shortname>fir</shortname>
	   <fullname>Firith</fullname>
	   <nominalorder>6</nominalorder>
	   <normaldays>54</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	 <month>
	   <alias>rhiw</alias>
	   <shortname>rhi</shortname>
	   <fullname>Rhîw</fullname>
	   <nominalorder>7</nominalorder>
	   <normaldays>72</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	 <month>
	   <alias>echuir</alias>
	   <shortname>ech</shortname>
	   <fullname>Echuir</fullname>
	   <nominalorder>8</nominalorder>
	   <normaldays>54</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	 <month>
	   <alias>penninor</alias>
	   <shortname>pen</shortname>
	   <fullname>Penninor</fullname>
	   <nominalorder>9</nominalorder>
	   <normaldays>1</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
   </months>
   <intercalarymonths>
   </intercalarymonths>
 </calendar>"), _gameworld)
        {
            Id = 1,
            FeedClock = _testClock
        };
        calendar1.SetDate("47/iavas/2481");

        Calendar calendar2 = new(XElement.Parse(@"<calendar>
   <alias>kings-reckoning-sindarin</alias>
   <shortname>King's Reckoning Calendar (Sindarin)</shortname>
   <fullname>The King's Reckoning Calendar, in Sindarin</fullname>
   <description><![CDATA[The King's Reckoning Calendar of the 2nd Age Numenoreans, with Sindarin month and holiday names]]></description>
   <shortstring>$dd/$mo/$yy</shortstring>
   <longstring>$nz$ww the $dt of $mf, $ee $yy</longstring>
   <wordystring>$NZ$ww on this $DT day of the month of $mf, in the $YO $EE</wordystring>
   <plane>arda</plane>
   <feedclock>0</feedclock>
   <epochyear>0</epochyear>
   <weekdayatepoch>1</weekdayatepoch>
   <ancienterashortstring>bef.</ancienterashortstring>
   <ancienteralongstring>Before the Third Age</ancienteralongstring>
   <modernerashortstring>T.A.</modernerashortstring>
   <moderneralongstring>Third Age</moderneralongstring>
   <weekdays>
	 <weekday>Orgilion</weekday>
	 <weekday>Oranor</weekday>
	 <weekday>Orithil</weekday>
	 <weekday>Orgaladh</weekday>
	 <weekday>Ormenel</weekday>
	 <weekday>Orbelain</weekday>
	<weekday>Oraearon</weekday>
   </weekdays>
   <months>
	<month>
	   <alias>yestare</alias>
	   <shortname>yes</shortname>
	   <fullname>Yestarë</fullname>
	   <nominalorder>1</nominalorder>
	   <normaldays>1</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	 <month>
	   <alias>narwain</alias>
	   <shortname>nar</shortname>
	   <fullname>Narwain</fullname>
	   <nominalorder>2</nominalorder>
	   <normaldays>30</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	 <month>
	   <alias>ninui</alias>
	   <shortname>nin</shortname>
	   <fullname>Nínui</fullname>
	   <nominalorder>3</nominalorder>
	   <normaldays>30</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	 <month>
	   <alias>gwaeron</alias>
	   <shortname>gwa</shortname>
	   <fullname>Gwaeron</fullname>
	   <nominalorder>4</nominalorder>
	   <normaldays>30</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	 <month>
	   <alias>gwirith</alias>
	   <shortname>gwi</shortname>
	   <fullname>Gwirith</fullname>
	   <nominalorder>5</nominalorder>
	   <normaldays>30</normaldays>
	   <intercalarydays>
	  </intercalarydays>
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	 <month>
	   <alias>lothron</alias>
	   <shortname>lot</shortname>
	   <fullname>Lothron</fullname>
	   <nominalorder>6</nominalorder>
	   <normaldays>30</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	 <month>
	   <alias>norui</alias>
	   <shortname>nor</shortname>
	   <fullname>Nórui</fullname>
	   <nominalorder>7</nominalorder>
	   <normaldays>31</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	 <month>
	   <alias>enedhin</alias>
	   <shortname>ene</shortname>
	   <fullname>Enedhin</fullname>
	   <nominalorder>8</nominalorder>
	   <normaldays>1</normaldays>
	   <intercalarydays>
	  <intercalary>
		  <insertdays>1</insertdays>
		  <specialdays>
			</specialdays>
			<nonweekdays>
			  </nonweekdays>
			  <removenonweekdays />
			  <removespecialdays />
			  <intercalaryrule>
				<offset>0</offset>
				<divisor>4</divisor>
				<exceptions>
				  <intercalaryrule>
					<offset>0</offset>
					<divisor>100</divisor>
					<exceptions>
					</exceptions>
					<ands />
					<ors />
				  </intercalaryrule>
				</exceptions>
				<ands />
				<ors />
			  </intercalaryrule>
		</intercalary>
	  </intercalarydays>
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	 <month>
	   <alias>cerveth</alias>
	   <shortname>cer</shortname>
	   <fullname>Cerveth</fullname>
	   <nominalorder>9</nominalorder>
	   <normaldays>31</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	<month>
	   <alias>urui</alias>
	   <shortname>uru</shortname>
	   <fullname>Urui</fullname>
	   <nominalorder>10</nominalorder>
	   <normaldays>30</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	<month>
	   <alias>ivanneth</alias>
	   <shortname>iva</shortname>
	   <fullname>Ivanneth</fullname>
	   <nominalorder>10</nominalorder>
	   <normaldays>30</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	<month>
	   <alias>narbeleth</alias>
	   <shortname>nar</shortname>
	   <fullname>Narbeleth</fullname>
	   <nominalorder>11</nominalorder>
	   <normaldays>30</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	<month>
	   <alias>hithui</alias>
	   <shortname>hit</shortname>
	   <fullname>Hithui</fullname>
	   <nominalorder>12</nominalorder>
	   <normaldays>30</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	<month>
	   <alias>Girithron</alias>
	   <shortname>gir</shortname>
	   <fullname>Girithron</fullname>
	   <nominalorder>13</nominalorder>
	   <normaldays>30</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
	<month>
	   <alias>penninor</alias>
	   <shortname>pen</shortname>
	   <fullname>Penninor</fullname>
	   <nominalorder>14</nominalorder>
	   <normaldays>1</normaldays>
	   <intercalarydays />
	   <specialdays>
	  </specialdays>
	   <nonweekdays />
	 </month>
   </months>
   <intercalarymonths>
   </intercalarymonths>
 </calendar>"), _gameworld)
        {
            Id = 2,
            FeedClock = _testClock
        };
        calendar2.SetDate("23/norui/2481");

        Assert.IsTrue(calendar1.CurrentDate.DayNumberInYear() == calendar2.CurrentDate.DayNumberInYear(), $"1st Calendar was day #{calendar1.CurrentDate.DayNumberInYear()} and 2nd was {calendar2.CurrentDate.DayNumberInYear()}");
        MudDate date1to2 = calendar1.CurrentDate.ConvertToOtherCalendar(calendar2);
        Assert.IsTrue(date1to2.Equals(calendar2.CurrentDate));

    }

    [TestMethod]
    public void MudDate_CopyConstructor_PreservesWeekdayState()
    {
        MudDate original = _testCalendar.GetDate("1/archimedes/34");
        MudDate copy = new(original);

        Assert.AreEqual(original.WeekdayIndex, copy.WeekdayIndex);
        Assert.AreEqual(original.Weekday, copy.Weekday);
    }

    [TestMethod]
    public void MudDateTime_Never_CopyCompareRoundTripAndMidnight_DoNotThrow()
    {
        MudDateTime never = MudDateTime.Never;
        MudDateTime copy = new(never);
        MudDateTime roundTrip = new("Never", _testCalendar, _testClock);
        MudDateTime converted = copy.ConvertToOtherCalendar(_testCalendar);
        MudDateTime midnight = (MudDateTime)copy.GetProperty("midnight");

        Assert.IsTrue(copy.Equals(MudDateTime.Never));
        Assert.IsTrue(roundTrip.Equals(MudDateTime.Never));
        Assert.IsTrue(converted.Equals(MudDateTime.Never));
        Assert.IsTrue(midnight.Equals(MudDateTime.Never));
        Assert.AreEqual(0, copy.CompareTo(MudDateTime.Never));
        Assert.IsFalse(copy.Equals(_testCalendar.CurrentDate));
    }

    [TestMethod]
    public void MudDateAndDateTime_CompareByContextWhenValuesAreOtherwiseEquivalent()
    {
        var otherCalendar = new Calendar(XElement.Parse(_testCalendar.SaveToXml().ToString()), _gameworld)
        {
            Id = 2,
            FeedClock = _testClock
        };
        otherCalendar.SetDate("27/jun/34");

        var leftDate = _testCalendar.GetDate("14/jung/34");
        var rightDate = otherCalendar.GetDate("14/jung/34");
        Assert.IsFalse(leftDate.Equals(rightDate));
        Assert.IsTrue(leftDate.CompareTo(rightDate) < 0);

        var left = new MudDateTime(leftDate, MudTime.FromLocalTime(0, 0, 12, _utcTimezone, _testClock),
            _utcTimezone);
        var right = new MudDateTime(rightDate, MudTime.FromLocalTime(0, 0, 12, _utcTimezone, _testClock),
            _utcTimezone);
        Assert.IsFalse(left.Equals(right));
        Assert.IsTrue(left.CompareTo(right) < 0);

        var otherClock = CreateTestClock(_gameworld, 2, out var otherTimezone);
        var differentClock = new MudDateTime(leftDate,
            MudTime.FromLocalTime(0, 0, 12, otherTimezone, otherClock), otherTimezone);
        Assert.IsFalse(left.Equals(differentClock));
        Assert.IsTrue(left.CompareTo(differentClock) < 0);
    }

    [TestMethod]
    public void RecurringInterval_FastForwardHandlesLargeIntervalAmountsWithoutOverflow()
    {
        var reference = new MudDateTime(_testCalendar.GetDate("1/archimedes/34"),
            MudTime.FromLocalTime(0, 0, 0, _utcTimezone, _testClock), _utcTimezone);
        var interval = new RecurringInterval
        {
            IntervalAmount = int.MaxValue,
            Type = IntervalType.Minutely
        };
        var referenceInstant = MudInstant.FromMudDateTime(reference);
        var intervalSeconds = checked((long)interval.IntervalAmount * _testClock.SecondsPerMinute);
        var current = referenceInstant
            .AddSeconds(checked(intervalSeconds * 2))
            .ToMudDateTime(_testCalendar, _testClock, _utcTimezone);
        _testCalendar.SetDate(current.Date.GetDateString());
        _testClock.SetTime(MudTime.CreatePrimaryTime(current.Time.Seconds, current.Time.Minutes, current.Time.Hours,
            _utcTimezone, _testClock));

        var result = interval.GetNextDateTime(reference);
        var expected = referenceInstant
            .AddSeconds(checked(intervalSeconds * 3))
            .ToMudDateTime(_testCalendar, _testClock, _utcTimezone);

        Assert.IsTrue(result.Equals(expected));
    }

    [TestMethod]
    public void RecurringInterval_SpecificWeekday_BackwardReturnsPriorWeekday()
    {
        _testCalendar.SetDate("7/jung/34");
        _testClock.SetTime(MudTime.CreatePrimaryTime(0, 0, 10, _utcTimezone, _testClock));
        MudDate priorMatchingDate = _testCalendar.CurrentDate;
        MudDateTime reference = new(_testCalendar.GetDate("8/jung/34"),
            MudTime.FromLocalTime(0, 0, 9, _utcTimezone, _testClock), _utcTimezone);
        RecurringInterval interval = new()
        {
            IntervalAmount = 1,
            Modifier = priorMatchingDate.WeekdayIndex,
            Type = IntervalType.SpecificWeekday
        };

        MudDateTime result = interval.GetLastDateTime(reference);

        Assert.AreEqual(priorMatchingDate.GetDateString(), result.Date.GetDateString());
        Assert.AreEqual(priorMatchingDate.Weekday, result.Date.Weekday);
        Assert.AreEqual(9, result.Time.Hours);
    }

    [TestMethod]
    public void TimeListener_RepeatZero_FiresOnce()
    {
        int fireCount = 0;
        TimeListener listener = new(_testClock, 0, -1, -1, 0, _ => fireCount++, Array.Empty<object>());

        _testClock.UpdateSeconds();
        _testClock.UpdateSeconds();
        listener.CancelListener();

        Assert.AreEqual(1, fireCount);
    }

    [TestMethod]
    public void MudDateTime_AddSubtractTimeSpan_RoundTripsAcrossBoundaries()
    {
        MudDateTime start = new(_testCalendar.GetDate("27/jung/34"),
            MudTime.FromLocalTime(30, 59, 23, _utcTimezone, _testClock), _utcTimezone);
        MudTimeSpan duration = MudTimeSpan.FromMinutes(2);

        MudDateTime advanced = start + duration;
        MudDateTime roundTrip = advanced - duration;

        Assert.AreEqual("28/jung/34", advanced.Date.GetDateString());
        Assert.AreEqual(0, advanced.Time.Hours);
        Assert.AreEqual(1, advanced.Time.Minutes);
        Assert.AreEqual(30, advanced.Time.Seconds);
        Assert.IsTrue(start.Equals(roundTrip));
    }

    [TestMethod]
    public void MudDateTime_TryParseTimezoneWallTime_ConvertsToExpectedUtcInstant()
    {
        Assert.IsTrue(MudDateTime.TryParse("27/jung/34 3:00:00 CST", _testCalendar, _testClock, null,
            out MudDateTime parsed, out string error), error);

        MudDateTime utc = parsed.GetByTimeZone(_utcTimezone);

        Assert.AreEqual(_cstTimezone, parsed.TimeZone);
        Assert.AreEqual(3, parsed.Time.Hours);
        Assert.AreEqual(9, utc.Time.Hours);
        Assert.AreEqual(parsed.Date.GetDateString(), utc.Date.GetDateString());
        Assert.IsFalse(MudDateTime.TryParse("27/jung/34 3:00:00 moontime", _testCalendar, _testClock, null,
            out _, out _));
        Assert.IsFalse(MudDateTime.TryParse("27/jung/34 3:00:00zz", _testCalendar, _testClock, null,
            out _, out _));
    }

    [TestMethod]
    public void ClockManager_ReplaysOverdueTicksWithoutAdvancingFutureDeadlines()
    {
        All<IClock> clocks = new();
        Mock<IFuturemud> gameworld = new();
        Mock<ISaveManager> saveManager = new();
        saveManager.Setup(x => x.Add(It.IsAny<ISaveable>()));
        gameworld.SetupGet(x => x.Clocks).Returns(clocks);
        gameworld.SetupGet(x => x.SaveManager).Returns(saveManager.Object);
        gameworld.Setup(x => x.GetStaticBool("TimeIsFrozen")).Returns(false);
        var clock = CreateTestClock(gameworld.Object, 990, out _);
        clocks.Add(clock);
        var provider = new ManualTimeProvider(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
        var manager = new ClockManager(gameworld.Object, provider);

        manager.Initialise();
        provider.UtcNow = provider.UtcNow.AddSeconds(5);
        manager.UpdateClocks();

        Assert.AreEqual(10, clock.CurrentTime.Seconds);
        manager.UpdateClocks();
        Assert.AreEqual(10, clock.CurrentTime.Seconds);
    }

    [TestMethod]
    public void Calendar_GetFirstWeekday_NonSevenDayCalendarPreEpochUsesModulo()
    {
        Calendar calendar = CreateFiveWeekdayCalendar();

        int firstWeekday = calendar.GetFirstWeekday(9);

        Assert.AreEqual(0, firstWeekday);
        Assert.IsTrue(firstWeekday < calendar.Weekdays.Count);
    }

    [TestMethod]
    public void Month_IntercalaryNonweekdayEdits_AffectGeneratedMonth()
    {
        Calendar calendar = CreateIntercalaryNonweekdayCalendar();
        Year year = calendar.CreateYear(1);
        Month month = year.Months.Single();

        Assert.IsFalse(month.NonWeekdays.Contains(2));
        Assert.IsTrue(month.NonWeekdays.Contains(4));
        Assert.AreEqual(calendar.CountWeekdaysInYear(1), year.Months.Sum(x => x.CountWeekdays()));
    }

    [TestMethod]
    public void RecurringInterval_HighOrdinalWeekday_UsesCalendarWeekAndLongMonth()
    {
        Calendar calendar = CreateOrdinalCalendar();
        calendar.SetDate("1/long/1");
        _testClock.SetTime(MudTime.CreatePrimaryTime(0, 0, 0, _utcTimezone, _testClock));
        Assert.IsTrue(RecurringInterval.TryParse("every month on the 12th Marketday", calendar, out RecurringInterval interval, out string error), error);

        MudDateTime reference = new(calendar.CurrentDate,
            MudTime.FromLocalTime(0, 0, 0, _utcTimezone, _testClock), _utcTimezone);
        MudDateTime result = interval.GetNextDateTime(reference);

        Assert.AreEqual("long", result.Date.Month.Alias);
        Assert.AreEqual(67, result.Date.Day);
        Assert.AreEqual("Marketday", result.Date.Weekday);
    }

    [TestMethod]
    public void RecurringInterval_ExactOrdinalWeekday_SkipsMonthsWithoutOccurrence()
    {
        Calendar calendar = CreateOrdinalCalendar();
        calendar.SetDate("1/short/1");
        _testClock.SetTime(MudTime.CreatePrimaryTime(0, 0, 0, _utcTimezone, _testClock));
        Assert.IsTrue(RecurringInterval.TryParse("every month on the 3rd Marketday", calendar, out RecurringInterval interval, out string error), error);

        MudDateTime reference = new(calendar.CurrentDate,
            MudTime.FromLocalTime(0, 0, 0, _utcTimezone, _testClock), _utcTimezone);
        MudDateTime result = interval.GetNextDateTime(reference);

        Assert.AreEqual("long", result.Date.Month.Alias);
        Assert.AreEqual(13, result.Date.Day);
        Assert.AreEqual("Marketday", result.Date.Weekday);
    }

    [TestMethod]
    public void RecurringInterval_OrdinalWeekdayOrLast_FallsBackInShortMonths()
    {
        Calendar calendar = CreateOrdinalCalendar();
        calendar.SetDate("1/short/1");
        _testClock.SetTime(MudTime.CreatePrimaryTime(0, 0, 0, _utcTimezone, _testClock));
        Assert.IsTrue(RecurringInterval.TryParse("every month on the 3rd or last Marketday", calendar, out RecurringInterval interval, out string error), error);

        MudDateTime reference = new(calendar.CurrentDate,
            MudTime.FromLocalTime(0, 0, 0, _utcTimezone, _testClock), _utcTimezone);
        MudDateTime result = interval.GetNextDateTime(reference);

        Assert.AreEqual("short", result.Date.Month.Alias);
        Assert.AreEqual(7, result.Date.Day);
        Assert.AreEqual("Marketday", result.Date.Weekday);
    }

    [TestMethod]
    public void RecurringInterval_OrdinalDayOfMonth_ClampsToLastValidDay()
    {
        Calendar calendar = CreateOrdinalCalendar();
        calendar.SetDate("1/short/1");
        _testClock.SetTime(MudTime.CreatePrimaryTime(0, 0, 0, _utcTimezone, _testClock));
        Assert.IsTrue(RecurringInterval.TryParse("every month on day 15", calendar, out RecurringInterval interval, out string error), error);

        MudDateTime reference = new(calendar.CurrentDate,
            MudTime.FromLocalTime(0, 0, 0, _utcTimezone, _testClock), _utcTimezone);
        MudDateTime result = interval.GetNextDateTime(reference);

        Assert.AreEqual("short", result.Date.Month.Alias);
        Assert.AreEqual(12, result.Date.Day);
    }

    [TestMethod]
    public void RecurringInterval_OrdinalWeekday_BackwardSearchFindsPriorOccurrence()
    {
        Calendar calendar = CreateOrdinalCalendar();
        calendar.SetDate("1/short/2");
        _testClock.SetTime(MudTime.CreatePrimaryTime(0, 0, 0, _utcTimezone, _testClock));
        Assert.IsTrue(RecurringInterval.TryParse("every month on the 3rd Marketday", calendar, out RecurringInterval interval, out string error), error);

        MudDateTime reference = new(calendar.CurrentDate,
            MudTime.FromLocalTime(0, 0, 0, _utcTimezone, _testClock), _utcTimezone);
        MudDateTime result = interval.GetLastDateTime(reference);

        Assert.AreEqual(1, result.Date.Year);
        Assert.AreEqual("long", result.Date.Month.Alias);
        Assert.AreEqual(13, result.Date.Day);
    }

    private static Calendar CreateFiveWeekdayCalendar()
    {
        return new Calendar(XElement.Parse(@"<calendar>
  <alias>fiveweek</alias>
  <shortname>Five Week Calendar</shortname>
  <fullname>Five Week Calendar</fullname>
  <description>Calendar with five weekdays.</description>
  <shortstring>$dd/$mo/$yy</shortstring>
  <longstring>$dd/$mo/$yy</longstring>
  <wordystring>$dd/$mo/$yy</wordystring>
  <plane>test</plane>
  <feedclock>0</feedclock>
  <epochyear>10</epochyear>
  <weekdayatepoch>1</weekdayatepoch>
  <ancienterashortstring>BT</ancienterashortstring>
  <ancienteralongstring>before test</ancienteralongstring>
  <modernerashortstring>AT</modernerashortstring>
  <moderneralongstring>after test</moderneralongstring>
  <weekdays>
    <weekday>One</weekday>
    <weekday>Two</weekday>
    <weekday>Three</weekday>
    <weekday>Four</weekday>
    <weekday>Five</weekday>
  </weekdays>
  <months>
    <month>
      <alias>one</alias>
      <shortname>one</shortname>
      <fullname>One</fullname>
      <nominalorder>1</nominalorder>
      <normaldays>6</normaldays>
      <intercalarydays />
      <specialdays />
      <nonweekdays />
    </month>
  </months>
  <intercalarymonths />
</calendar>"), _gameworld)
        {
            Id = 101,
            FeedClock = _testClock
        };
    }

    private static Calendar CreateOrdinalCalendar()
    {
        return new Calendar(XElement.Parse(@"<calendar>
  <alias>ordinal</alias>
  <shortname>Ordinal Calendar</shortname>
  <fullname>Ordinal Calendar</fullname>
  <description>Calendar with a six day week and long months.</description>
  <shortstring>$dd/$mo/$yy</shortstring>
  <longstring>$dd/$mo/$yy</longstring>
  <wordystring>$dd/$mo/$yy</wordystring>
  <plane>test</plane>
  <feedclock>0</feedclock>
  <epochyear>1</epochyear>
  <weekdayatepoch>0</weekdayatepoch>
  <ancienterashortstring>BT</ancienterashortstring>
  <ancienteralongstring>before test</ancienteralongstring>
  <modernerashortstring>AT</modernerashortstring>
  <moderneralongstring>after test</moderneralongstring>
  <weekdays>
    <weekday>Marketday</weekday>
    <weekday>Moonday</weekday>
    <weekday>Starday</weekday>
    <weekday>Fireday</weekday>
    <weekday>Waterday</weekday>
    <weekday>Restday</weekday>
  </weekdays>
  <months>
    <month>
      <alias>short</alias>
      <shortname>short</shortname>
      <fullname>Short</fullname>
      <nominalorder>1</nominalorder>
      <normaldays>12</normaldays>
      <intercalarydays />
      <specialdays />
      <nonweekdays />
    </month>
    <month>
      <alias>long</alias>
      <shortname>long</shortname>
      <fullname>Long</fullname>
      <nominalorder>2</nominalorder>
      <normaldays>72</normaldays>
      <intercalarydays />
      <specialdays />
      <nonweekdays />
    </month>
  </months>
  <intercalarymonths />
</calendar>"), _gameworld)
        {
            Id = 103,
            FeedClock = _testClock
        };
    }

    private static Calendar CreateIntercalaryNonweekdayCalendar()
    {
        return new Calendar(XElement.Parse(@"<calendar>
  <alias>intercalary-edit</alias>
  <shortname>Intercalary Edit Calendar</shortname>
  <fullname>Intercalary Edit Calendar</fullname>
  <description>Calendar with intercalary weekday edits.</description>
  <shortstring>$dd/$mo/$yy</shortstring>
  <longstring>$dd/$mo/$yy</longstring>
  <wordystring>$dd/$mo/$yy</wordystring>
  <plane>test</plane>
  <feedclock>0</feedclock>
  <epochyear>1</epochyear>
  <weekdayatepoch>0</weekdayatepoch>
  <ancienterashortstring>BT</ancienterashortstring>
  <ancienteralongstring>before test</ancienteralongstring>
  <modernerashortstring>AT</modernerashortstring>
  <moderneralongstring>after test</moderneralongstring>
  <weekdays>
    <weekday>One</weekday>
    <weekday>Two</weekday>
    <weekday>Three</weekday>
  </weekdays>
  <months>
    <month>
      <alias>one</alias>
      <shortname>one</shortname>
      <fullname>One</fullname>
      <nominalorder>1</nominalorder>
      <normaldays>3</normaldays>
      <intercalarydays>
        <intercalary>
          <insertdays>1</insertdays>
          <nonweekdays>
            <nonweekday>4</nonweekday>
          </nonweekdays>
          <removenonweekdays>
            <removenonweekday>2</removenonweekday>
          </removenonweekdays>
          <specialdays />
          <removespecialdays />
          <intercalaryrule>
            <offset>0</offset>
            <divisor>1</divisor>
            <exceptions />
            <ands />
            <ors />
          </intercalaryrule>
        </intercalary>
      </intercalarydays>
      <specialdays />
      <nonweekdays>
        <nonweekday>2</nonweekday>
      </nonweekdays>
    </month>
  </months>
  <intercalarymonths />
</calendar>"), _gameworld)
        {
            Id = 102,
            FeedClock = _testClock
        };
    }

    [TestMethod]
    public void TestTimeDescribers()
    {
        Assert.AreEqual("1:38:49 a.m", _testClock.DisplayTime(MudTime.FromLocalTime(49, 38, 1, _utcTimezone, _testClock), "$j:$m:$s $i"));
        Assert.AreEqual("12:00:00 a.m", _testClock.DisplayTime(MudTime.FromLocalTime(0, 0, 0, _utcTimezone, _testClock), "$j:$m:$s $i"));
        Assert.AreEqual("12:00:01 a.m", _testClock.DisplayTime(MudTime.FromLocalTime(1, 0, 0, _utcTimezone, _testClock), "$j:$m:$s $i"));
        Assert.AreEqual("11:59:59 p.m", _testClock.DisplayTime(MudTime.FromLocalTime(59, 59, 23, _utcTimezone, _testClock), "$j:$m:$s $i"));
        Assert.AreEqual("23:59:59", _testClock.DisplayTime(MudTime.FromLocalTime(59, 59, 23, _utcTimezone, _testClock), "$h:$m:$s"));
        Assert.AreEqual("1:38:49", _testClock.DisplayTime(MudTime.FromLocalTime(49, 38, 1, _utcTimezone, _testClock), "$h:$m:$s"));
        Assert.AreEqual("twelve o'clock a.m", _testClock.DisplayTime(MudTime.FromLocalTime(59, 59, 23, _utcTimezone, _testClock), "$c $l"));
        Assert.AreEqual("twelve o'clock a.m", _testClock.DisplayTime(MudTime.FromLocalTime(0, 0, 0, _utcTimezone, _testClock), "$c $l"));

        // Testing the incorrect one
        Assert.AreEqual("twelve o'clock p.m", _testClock.DisplayTime(MudTime.FromLocalTime(59, 59, 23, _utcTimezone, _testClock), "$c $i"));
    }

    private sealed class ManualTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public DateTimeOffset UtcNow { get; set; } = utcNow;

        public override DateTimeOffset GetUtcNow()
        {
            return UtcNow;
        }
    }
}
