#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Framework;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp_Unit_Tests;

public partial class MudDateTimeTests
{
	[TestMethod]
	public void Zone_MissingSavedTimezone_UsesPrimaryForLocalTimeAndDate()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var shard = new Mock<IShard>();
		shard.SetupGet(x => x.Clocks).Returns([_testClock]);
		shard.SetupGet(x => x.Calendars).Returns([_testCalendar]);
		world.Setup(x => x.Shards.Get(1L)).Returns(shard.Object);
		world.Setup(x => x.Clocks.Get(_testClock.Id)).Returns(_testClock);
		world.SetupGet(x => x.WeatherControllers).Returns(new All<MudSharp.Climate.IWeatherController>());
		var zone = new Zone(new MudSharp.Models.Zone
		{
			Id = 3,
			Name = "Southern Kingdom",
			ShardId = 1,
			ZonesTimezones = { new MudSharp.Models.ZonesTimezones { ClockId = _testClock.Id, TimezoneId = 99999 } }
		}, world.Object);

		Assert.AreSame(_testClock.PrimaryTimezone, zone.TimeZone(_testClock));
		Assert.AreSame(_testClock.PrimaryTimezone, zone.Time(_testClock).Timezone);
		Assert.IsNotNull(zone.Date(_testCalendar));

		var clockless = new Mock<IZone>();
		clockless.SetupGet(x => x.Id).Returns(4);
		clockless.SetupGet(x => x.Name).Returns("Clockless");
		clockless.SetupGet(x => x.Shard).Returns(shard.Object);
		clockless.SetupGet(x => x.Calendars).Returns([_testCalendar]);
		world.SetupGet(x => x.Zones).Returns(new All<IZone> { zone, clockless.Object });
		var actor = CreateBuilder();
		actor.SetupGet(x => x.Gameworld).Returns(world.Object);
		typeof(RoomBuilderModule).GetMethod("Zones", BindingFlags.NonPublic | BindingFlags.Static)!
			.Invoke(null, [actor.Object, "zones"]);
		Mock.Get(actor.Object.OutputHandler).Verify(x => x.Send(It.Is<string>(text =>
			text.Contains("Southern Kingdom") && text.Contains("Clockless") &&
			text.Contains(_testClock.DisplayTime(zone.Time(_testClock), TimeDisplayTypes.Immortal))),
			It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
		clockless.Verify(x => x.Date(It.IsAny<ICalendar>()), Times.Never);
	}

	[TestMethod]
	[DoNotParallelize]
	public void ClockManager_FreezeAndUnfreeze_RestoreSavedStateAcrossRestart()
	{
		using var context = new FuturemudDatabaseContext(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
		var contextProperty = typeof(FMDB).GetProperty(nameof(FMDB.Context), BindingFlags.Public | BindingFlags.Static)!;
		var previous = contextProperty.GetValue(null);
		contextProperty.SetValue(null, context);
		try
		{
			using var scope = new FMDB();
			var world = new Mock<IFuturemud>();
			var clocks = new All<IClock>();
			clocks.Add(_testClock);
			world.SetupGet(x => x.Clocks).Returns(clocks);
			world.Setup(x => x.GetStaticBool("TimeIsFrozen")).Returns(() =>
				bool.Parse(context.StaticConfigurations.AsNoTracking().Single(x => x.SettingName == "TimeIsFrozen").Definition));
			var provider = new ManualTimeProvider(DateTimeOffset.UnixEpoch);
			new ClockManager(world.Object, provider).FreezeTime();
			var frozen = new ClockManager(world.Object, provider);
			frozen.Initialise();
			provider.UtcNow = provider.UtcNow.AddSeconds(10);
			frozen.UpdateClocks();
			Assert.AreEqual(0, _testClock.CurrentTime.Seconds);
			frozen.UnfreezeTime();
			var running = new ClockManager(world.Object, provider);
			running.Initialise();
			provider.UtcNow = provider.UtcNow.AddSeconds(1);
			running.UpdateClocks();
			Assert.AreEqual(2, _testClock.CurrentTime.Seconds);
			world.Verify(x => x.UpdateStaticConfiguration("TimeIsFrozen", "true"), Times.Once);
			world.Verify(x => x.UpdateStaticConfiguration("TimeIsFrozen", "false"), Times.Once);
		}
		finally
		{
			contextProperty.SetValue(null, previous);
		}
	}

	[TestMethod]
	public void ZoneCommands_NormaliseOnceAndAnnualRulesAndRejectInvalidEdits()
	{
		var clock = new Clock(_testClock.SaveToXml(), _gameworld) { Id = 707 };
		var utc = new MudTimeZone(701, 0, 0, "Universal", "UTC", clock);
		var east = new MudTimeZone(702, 10, 0, "Standard", "AEST", clock);
		var summer = new MudTimeZone(703, 11, 0, "Daylight", "AEDT", clock);
		clock.AddTimezone(utc);
		clock.AddTimezone(east);
		clock.AddTimezone(summer);
		clock.SetPrimaryTimezone(utc);
		var calendar = new Calendar(_testCalendar.SaveToXml(), _gameworld) { Id = 708, FeedClock = clock };
		calendar.SetDate("27/jun/34");
		var shard = new Mock<IShard>();
		shard.SetupGet(x => x.Calendars).Returns([calendar]);
		var zone = new Mock<IEditableZone>();
		zone.SetupGet(x => x.Shard).Returns(shard.Object);
		zone.SetupGet(x => x.Clocks).Returns([clock]);
		zone.SetupGet(x => x.Calendars).Returns([calendar]);
		zone.SetupGet(x => x.TimeZones).Returns(new Dictionary<IClock, IMudTimeZone> { [clock] = east });
		zone.Setup(x => x.TimeZone(clock)).Returns(east);
		IReadOnlyList<ZoneTimeRule> rules = [];
		zone.Setup(x => x.TimeZoneRules(clock)).Returns(() => rules);
		zone.Setup(x => x.SetTimeZoneRules(clock, It.IsAny<IReadOnlyList<ZoneTimeRule>>()))
			.Callback<IClock, IReadOnlyList<ZoneTimeRule>>((_, updated) => rules = updated.ToArray());
		var actor = CreateBuilder().Object;
		void Edit(string input) => RoomBuilderModule.ZoneEditTransitions(actor, zone.Object, new StringStack("UTC " + input));

		Edit("add labmud AEDT annual jun first \"Work Day\" 02:00 AEST");
		Assert.AreEqual(new ZoneTimePattern(null, "jung", 1, "Work Day", -1, 16, 0, 0), rules.Single().Pattern);
		Edit("add labmud AEST annual jun last \"Sports Day\" 03:00:22 AEDT");
		Assert.AreEqual(new ZoneTimePattern(null, "jung", -1, "Sports Day", -1, 16, 0, 22), rules.Last().Pattern);
		Edit("add labmud AEST once 27/jun/34 03:00 AEDT");
		Assert.AreEqual(new ZoneTimePattern(34, "jung", 26, null, 0, 16, 0, 0), rules.Last().Pattern);
		Edit("add labmud AEDT once 26/jun/34 16:00");
		Edit("add labmud AEST annual jun 1 24:01");
		Edit("add labmud AEST annual jun 1 03:00 other");
		Edit("add labmud AEST annual jun 99 03:00");
		Edit("add labmud AEST annual jun first invalid 03:00");
		Edit("remove 0");
		Edit("list");
		Assert.AreEqual(3, rules.Count);
		var schedule = ZoneTimeSchedule.Load(ZoneTimeSchedule.Serialize(rules)!);
		CollectionAssert.AreEqual(rules.ToArray(), schedule.Rules.ToArray());
		shard.SetupGet(x => x.Calendars).Returns(Array.Empty<ICalendar>());
		Assert.IsFalse(ZoneTimeSchedule.ValidRules(shard.Object, clock, rules));
		shard.SetupGet(x => x.Calendars).Returns([calendar]);
		Edit("remove 2");
		Assert.AreEqual(2, rules.Count);
		Edit("clear");
		Assert.AreEqual(0, rules.Count);
		Assert.IsNull(ZoneTimeSchedule.Serialize(rules));
	}

	[TestMethod]
	public void OneOffTransition_TakesPrecedenceAtSameSecondAndDoesNotRepeat()
	{
		var schedule = new ZoneTimeSchedule([
			new(_testCalendar.Id, _cstTimezone.Id, new(null, "jung", 27, null, 0, 0, 0, 1)),
			new(_testCalendar.Id, _utcTimezone.Id, new(34, "jung", 27, null, 0, 0, 0, 1))
		]);
		IMudTimeZone Current() => schedule.Resolve(_testClock, _testCalendar, _utcTimezone, null);
		Assert.AreSame(_cstTimezone, Current());
		_testClock.SetTime(MudTime.CreatePrimaryTime(1, 0, 0, _utcTimezone, _testClock));
		Assert.AreSame(_utcTimezone, Current());
		_testCalendar.SetDate("27/jun/35");
		Assert.AreSame(_cstTimezone, Current());
		_testCalendar.SetDate("27/jun/34");
		Assert.AreSame(_utcTimezone, Current());
	}
}
