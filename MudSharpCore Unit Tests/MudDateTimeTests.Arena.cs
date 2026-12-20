#nullable enable

using System;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Arenas;
using MudSharp.Character;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Framework.Scheduling;
using MudSharp.PerceptionEngine;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp_Unit_Tests;

public partial class MudDateTimeTests
{
	private sealed class ArenaTimeFixture
	{
		public Mock<IFuturemud> World { get; } = new();
		public Mock<ICombatArena> Arena { get; } = new();
		public Mock<IArenaEventType> Template { get; } = new();
		public Mock<IArenaLifecycleService> Lifecycle { get; } = new();
		public Clock Clock { get; }
		public Calendar Calendar { get; }
		public IMudTimeZone Local { get; }
		public ArenaScheduler Scheduler { get; }
		public ArenaGameSchedule Schedule { get; }

		public ArenaTimeFixture(int offset = 0)
		{
			World.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
			World.SetupGet(x => x.Scheduler).Returns(Mock.Of<IScheduler>());
			Clock = CreateTestClock(World.Object, 65, out var utc);
			Local = offset == 0 ? utc : new MudTimeZone(67, offset, 0, "Arena time", "YARD", Clock);
			if (offset != 0)
			{
				Clock.AddTimezone(Local);
			}

			var months = MonthXml("first", 1, 30) + MonthXml("second", 2, 30);
			Calendar = new Calendar(XElement.Parse(BuildCalendarXml(string.Empty, months)), World.Object)
			{
				Id = 77, FeedClock = Clock
			};
			Calendar.SetDate("19/first/1200");
			World.SetupGet(x => x.Clocks).Returns(new All<IClock> { Clock });
			World.SetupGet(x => x.Calendars).Returns(new All<ICalendar> { Calendar });
			var zone = Mock.Of<IEconomicZone>(x => x.Id == 1 && x.FinancialPeriodReferenceCalendar == Calendar &&
				x.FinancialPeriodReferenceClock == Clock && x.FinancialPeriodTimezone == Local);
			World.SetupGet(x => x.EconomicZones).Returns(new All<IEconomicZone> { zone });
			World.SetupGet(x => x.Currencies).Returns(new All<ICurrency>());
			Arena.SetupGet(x => x.Id).Returns(1L);
			World.SetupGet(x => x.CombatArenas).Returns(new All<ICombatArena> { Arena.Object });
			Scheduler = new ArenaScheduler(World.Object, Lifecycle.Object);
			World.SetupGet(x => x.ArenaScheduler).Returns(Scheduler);
			Arena.SetupGet(x => x.EconomicZone).Returns(zone);
			Arena.SetupGet(x => x.EventTypes).Returns([Template.Object]);
			Arena.Setup(x => x.IsReadyToHost(Template.Object)).Returns((true, string.Empty));
			Template.SetupGet(x => x.Arena).Returns(Arena.Object);
			Template.SetupGet(x => x.AutoScheduleEnabled).Returns(true);
			Schedule = new ArenaGameSchedule(2, At(19, 9, 0));
			Template.SetupGet(x => x.GameSchedule).Returns(Schedule);
			Template.SetupGet(x => x.RegistrationDuration).Returns(TimeSpan.FromMinutes(10));
			Template.SetupGet(x => x.PreparationDuration).Returns(TimeSpan.FromMinutes(1));
		}

		public MudDateTime At(int day, int hour, int minute)
		{
			return new MudDateTime(Calendar.GetDate($"{day}/first/1200"),
				MudTime.FromLocalTime(0, minute, hour, Local, Clock), Local);
		}

		public void SetClock(int hour, int minute, int second = 0)
		{
			Clock.SetTime(MudTime.CreatePrimaryTime(second, minute, hour, Clock.PrimaryTimezone, Clock));
		}

		public Mock<IArenaEvent> Card(ArenaEventState state)
		{
			var card = new Mock<IArenaEvent>();
			card.SetupGet(x => x.State).Returns(state);
			card.SetupGet(x => x.GameStart).Returns(Schedule.FirstStart);
			card.SetupGet(x => x.RegistrationDuration).Returns(Template.Object.RegistrationDuration);
			card.SetupGet(x => x.PreparationDuration).Returns(Template.Object.PreparationDuration);
			card.SetupGet(x => x.Arena).Returns(Arena.Object);
			card.SetupGet(x => x.EventType).Returns(Template.Object);
			card.SetupGet(x => x.ScheduledAt).Returns(DateTime.UnixEpoch);
			Arena.SetupGet(x => x.ActiveEvents).Returns([card.Object]);
			return card;
		}
	}

	[TestMethod]
	public void ArenaGameSchedule_TwoRealHoursOffline_OnlyMovesTheEstimate()
	{
		var f = new ArenaTimeFixture();
		f.SetClock(8, 0);
		var now = DateTime.UnixEpoch;
		var first = ArenaScheduler.NextOccurrence(f.Template.Object, now)!.Value;
		var reboot = ArenaScheduler.NextOccurrence(f.Template.Object, now.AddHours(2))!.Value;
		Assert.AreEqual(f.At(19, 9, 0), first.GameStart);
		Assert.AreEqual(f.At(19, 8, 38), first.GameOpening);
		Assert.AreEqual(first.GameStart, reboot.GameStart);
		Assert.AreEqual(first.GameOpening, reboot.GameOpening);
		Assert.AreEqual(first.StartsAt.AddHours(2), reboot.StartsAt);
		Assert.AreEqual(now.AddMinutes(19), first.OpensAt);
		Assert.AreEqual(now.AddMinutes(30), first.StartsAt);
		f.SetClock(8, 38);
		Assert.AreEqual(f.At(21, 9, 0), ArenaScheduler.NextOccurrence(f.Template.Object, now)!.Value.GameStart);
	}

	[TestMethod]
	public void ArenaGameSchedule_AlternatingStartsAtFourTimesSpeed_ShowVenueTimesAcrossReboot()
	{
		var f = new ArenaTimeFixture();
		var actor = Mock.Of<ICharacter>(x => x.Gameworld == f.World.Object && x.OutputHandler == Mock.Of<IOutputHandler>());
		Assert.IsTrue(f.Clock.BuildingCommand(actor, new StringStack("speed 4")));
		f.SetClock(7, 53, 36);
		var other = new ArenaGameSchedule(2, f.At(20, 9, 0));
		var first = ArenaScheduler.NextOccurrence(f.Template.Object, DateTime.UnixEpoch)!.Value;
		Assert.AreEqual(f.At(19, 8, 16), first.GameOpening);
		Assert.AreEqual(DateTime.UnixEpoch.AddMinutes(5).AddSeconds(36), first.OpensAt);
		Assert.AreEqual(TimeSpan.FromMinutes(11), first.StartsAt - first.OpensAt);
		var card = f.Card(ArenaEventState.RegistrationOpen);
		var opening = ArenaGameTiming.DescribeOpening(card.Object, actor);
		StringAssert.Contains(opening, "8:16:00");
		StringAssert.Contains(opening, "(game)");
		Assert.IsFalse(opening.Contains("UTC", StringComparison.Ordinal));
		f.SetClock(8, 23);
		f.Scheduler.RecoverAfterReboot();
		Assert.AreEqual(f.At(19, 8, 56), ArenaGameTiming.Before(card.Object.GameStart!, card.Object.PreparationDuration));
		var now = DateTime.UnixEpoch.AddDays(3);
		var next = ArenaGameTiming.Next(other, card.Object.RegistrationDuration, card.Object.PreparationDuration, now)!.Value;
		Assert.AreEqual(f.At(20, 9, 0), next.GameStart);
		Assert.AreEqual(f.At(21, 9, 0), ArenaScheduler.NextOccurrence(f.Template.Object, now)!.Value.GameStart);
	}

	[TestMethod]
	public void ArenaGameSchedule_OpensOnPreviousLocalDay_UsesVenueOffsetAndRollsOverMonth()
	{
		var f = new ArenaTimeFixture(3);
		var game = new ArenaGameSchedule(2, f.At(20, 0, 5));
		f.Template.SetupGet(x => x.GameSchedule).Returns(game);
		f.SetClock(20, 42, 59);
		var next = ArenaScheduler.NextOccurrence(f.Template.Object, DateTime.UnixEpoch)!.Value;
		Assert.AreEqual(f.At(19, 23, 43), next.GameOpening);
		Assert.AreEqual(game.FirstStart, next.GameStart);
		Assert.AreEqual(DateTime.UnixEpoch.AddSeconds(0.5), next.OpensAt);
		f.Scheduler.SyncRecurringSchedule(f.Template.Object);
		f.Clock.CurrentTime.AddSeconds(1);
		f.Template.Verify(x => x.CreateGameInstance(It.Is<MudDateTime>(d => d.Equals(game.FirstStart)), It.IsAny<DateTime>()), Times.Once);
		f.Calendar.SetDate("30/first/1200");
		var afterMonth = ArenaScheduler.NextOccurrence(f.Template.Object, DateTime.UnixEpoch)!.Value;
		Assert.AreEqual("2/second/1200", afterMonth.GameStart!.Date.GetDateString());
	}

	[TestMethod]
	public void ArenaGameSchedule_RepeatedRecovery_OpensOnceAndKeepsAlternateDays()
	{
		var f = new ArenaTimeFixture();
		f.SetClock(8, 37, 59);
		f.Scheduler.RecoverAfterReboot();
		f.Scheduler.RecoverAfterReboot();
		f.Clock.CurrentTime.AddSeconds(1);
		f.Calendar.CurrentDate.AdvanceDays(1);
		f.SetClock(8, 37, 59);
		f.Clock.CurrentTime.AddSeconds(1);
		f.Template.Verify(x => x.CreateGameInstance(It.IsAny<MudDateTime>(), It.IsAny<DateTime>()), Times.Once);
		f.Calendar.CurrentDate.AdvanceDays(1);
		f.SetClock(8, 37, 59);
		f.Clock.CurrentTime.AddSeconds(1);
		f.Template.Verify(x => x.CreateGameInstance(It.IsAny<MudDateTime>(), It.IsAny<DateTime>()), Times.Exactly(2));
	}

	[TestMethod]
	[DataRow(ArenaEventState.Scheduled)]
	[DataRow(ArenaEventState.RegistrationOpen)]
	public void ArenaGameSchedule_SavedCardRebootsOnceWithOriginalEntrantAndClock(ArenaEventState state)
	{
		using var database = new InMemoryDatabaseTestScope();
		var f = new ArenaTimeFixture();
		f.SetClock(8, state == ArenaEventState.Scheduled ? 37 : 40, 59);
		var lifecycle = new ArenaLifecycleService(f.World.Object);
		var scheduler = new ArenaScheduler(f.World.Object, lifecycle);
		f.World.SetupGet(x => x.ArenaScheduler).Returns(scheduler);
		f.World.SetupGet(x => x.ArenaLifecycleService).Returns(lifecycle);
		var anchor = f.Schedule.FirstStart.GetDateTimeString();
		var saved = new MudSharp.Models.ArenaEvent
		{
			Id = 82, ArenaId = 1, ArenaEventTypeId = 5, State = (int)state,
			GameStart = anchor, CreatedAt = DateTime.UnixEpoch, ScheduledAt = DateTime.UnixEpoch.AddMinutes(11),
			RegistrationOpensAt = DateTime.UnixEpoch, RegistrationDurationSeconds = 600, PreparationDurationSeconds = 60
		};
		saved.ArenaSignups.Add(new MudSharp.Models.ArenaSignup { Id = 11, CharacterId = 100, SideIndex = 0 });
		database.Context.ArenaEvents.Add(saved);
		database.Context.SaveChanges();
		var model = new MudSharp.Models.Arena { Id = 1, Name = "Rope yard", EconomicZoneId = 1 };
		model.ArenaEventTypes.Add(new MudSharp.Models.ArenaEventType
		{
			Id = 5, Name = "Wrestling", RegistrationDurationSeconds = 600, PreparationDurationSeconds = 60,
			AutoScheduleGameDays = 2, AutoScheduleGameStart = anchor
		});
		model.ArenaEvents.Add(saved);
		var arena = new CombatArena(model, f.World.Object);
		f.World.SetupGet(x => x.CombatArenas).Returns(new All<ICombatArena> { arena });
		lifecycle.RebootRecovery();
		lifecycle.RebootRecovery();
		f.Clock.CurrentTime.AddSeconds(1);
		var card = arena.ActiveEvents.Single();
		Assert.AreEqual(82L, card.Id);
		Assert.AreEqual(ArenaEventState.RegistrationOpen, card.State);
		Assert.AreEqual(100L, card.Participants.Single().CharacterId);
		Assert.AreEqual(f.Schedule.FirstStart, card.GameStart);
		Assert.IsTrue(card.ScheduledAt > DateTime.UnixEpoch.AddDays(1));
		card.Save();
		database.Context.ChangeTracker.Clear();
		var persisted = database.Context.ArenaEvents.Single();
		Assert.AreEqual(anchor, persisted.GameStart);
		Assert.AreEqual(card.ScheduledAt, persisted.ScheduledAt);
		Assert.AreEqual(f.At(21, 9, 0), ArenaScheduler.NextOccurrence(card.EventType, DateTime.UnixEpoch)!.Value.GameStart);
	}

	[TestMethod]
	public void ArenaGameSchedule_RegistrationSurvivesReboot_IgnoresExpiredUtcAndKeepsGameCutoff()
	{
		var f = new ArenaTimeFixture();
		f.SetClock(8, 57, 59);
		var card = f.Card(ArenaEventState.RegistrationOpen);
		f.Scheduler.RecoverAfterReboot();
		f.Lifecycle.Verify(x => x.Transition(card.Object, It.IsAny<ArenaEventState>()), Times.Never);
		card.Verify(x => x.RefreshGameSchedule(It.Is<DateTime>(d => d > DateTime.UnixEpoch)), Times.Once);
		f.Clock.CurrentTime.AddSeconds(1);
		f.Lifecycle.Verify(x => x.Transition(card.Object, ArenaEventState.Preparing), Times.Once);
		f.Template.Verify(x => x.CreateGameInstance(It.IsAny<MudDateTime>(), It.IsAny<DateTime>()), Times.Never);
	}

	[TestMethod]
	[DataRow(ArenaEventState.Preparing, ArenaEventState.Staged)]
	[DataRow(ArenaEventState.Staged, ArenaEventState.Live)]
	public void ArenaGameSchedule_SandWaitsForTheClock(ArenaEventState from, ArenaEventState to)
	{
		var f = new ArenaTimeFixture();
		f.SetClock(8, 59, 59);
		var card = f.Card(from);
		f.Scheduler.Schedule(card.Object);
		f.Lifecycle.Verify(x => x.Transition(card.Object, to), Times.Never);
		f.Clock.CurrentTime.AddSeconds(1);
		f.Lifecycle.Verify(x => x.Transition(card.Object, to), Times.Once);
	}

	[TestMethod]
	public void ArenaGameSchedule_PastStartOrBusyVenue_NoLateOrOverlappingFight()
	{
		var f = new ArenaTimeFixture();
		f.SetClock(8, 37, 59);
		var card = f.Card(ArenaEventState.Live);
		f.Scheduler.SyncRecurringSchedule(f.Template.Object);
		f.Clock.CurrentTime.AddSeconds(1);
		f.Template.Verify(x => x.CreateGameInstance(It.IsAny<MudDateTime>(), It.IsAny<DateTime>()), Times.Never);
		f.SetClock(10, 25);
		card.SetupGet(x => x.State).Returns(ArenaEventState.RegistrationOpen);
		f.Scheduler.Schedule(card.Object);
		card.Verify(x => x.Abort(It.IsAny<string>()), Times.Once);
		f.Lifecycle.Verify(x => x.Transition(card.Object, It.IsAny<ArenaEventState>()), Times.Never);
	}

	[TestMethod]
	public void ArenaGameSchedule_ChangingToRealTimeOrOff_RemovesPreviousClockListener()
	{
		var f = new ArenaTimeFixture();
		f.SetClock(8, 37, 59);
		f.Scheduler.SyncRecurringSchedule(f.Template.Object);
		f.Template.SetupGet(x => x.GameSchedule).Returns((ArenaGameSchedule?)null);
		f.Template.SetupGet(x => x.AutoScheduleInterval).Returns(TimeSpan.FromDays(1));
		f.Template.SetupGet(x => x.AutoScheduleReferenceTime).Returns(DateTime.UtcNow.AddHours(1));
		f.Scheduler.SyncRecurringSchedule(f.Template.Object);
		f.Clock.CurrentTime.AddSeconds(1);
		f.Template.Verify(x => x.CreateGameInstance(It.IsAny<MudDateTime>(), It.IsAny<DateTime>()), Times.Never);
		f.Template.SetupGet(x => x.AutoScheduleEnabled).Returns(false);
		f.Scheduler.SyncRecurringSchedule(f.Template.Object);
		Mock.Get(f.World.Object.Scheduler).Verify(x => x.AddSchedule(It.IsAny<ISchedule>()), Times.Once);
	}

	[TestMethod]
	public void ArenaGameSchedule_BuilderAndReload_KeepTheSameVenueLocalStart()
	{
		var f = new ArenaTimeFixture(-6);
		var actor = Mock.Of<ICharacter>(x => x.Gameworld == f.World.Object && x.OutputHandler == Mock.Of<IOutputHandler>());
		var arena = new CombatArena(new MudSharp.Models.Arena { Id = 1, EconomicZoneId = 1 }, f.World.Object);
		var model = new MudSharp.Models.ArenaEventType
		{
			Id = 5, Name = "Boxing", RegistrationDurationSeconds = 600, PreparationDurationSeconds = 60,
			AutoScheduleIntervalSeconds = 3600, AutoScheduleReferenceTime = DateTime.UnixEpoch
		};
		var type = new ArenaEventType(model, arena, _ => null);
		Assert.IsTrue(type.BuildingCommand(actor, new StringStack("autoschedule game every 2 days from 19/first/1200 09:00")));
		Assert.IsNull(type.AutoScheduleInterval);
		Assert.IsNull(type.AutoScheduleReferenceTime);
		Assert.AreEqual(f.Schedule, type.GameSchedule);
		Assert.AreSame(f.Local, type.GameSchedule!.FirstStart.TimeZone);
		foreach (var input in new[] { "0 days", "2 months", "2147483647 days" })
		{
			Assert.IsFalse(type.BuildingCommand(actor, new StringStack($"autoschedule game every {input} from 19/first/1200 09:00")));
			Assert.AreEqual(f.Schedule, type.GameSchedule);
		}

		Assert.IsFalse(type.BuildingCommand(actor, new StringStack("autoschedule game every 1 day from 19/first/1200 27:00")));
		model.AutoScheduleGameDays = type.GameSchedule.IntervalDays;
		model.AutoScheduleGameStart = type.GameSchedule.FirstStart.GetDateTimeString();
		var reload = new ArenaEventType(model, arena, _ => null);
		Assert.AreEqual(type.GameSchedule, reload.GameSchedule);
		Assert.IsTrue(reload.AutoScheduleEnabled);
		Assert.IsNull(reload.AutoScheduleReferenceTime);
		Assert.IsTrue(type.BuildingCommand(actor, new StringStack("autoschedule off")));
		Assert.IsFalse(type.AutoScheduleEnabled);
		Assert.IsNull(type.GameSchedule);
	}
}
