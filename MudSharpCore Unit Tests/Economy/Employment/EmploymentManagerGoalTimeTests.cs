using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.Framework.Save;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Time;

#nullable enable

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	private static IEconomicZone ManagerZone(string date)
	{
		EconomicZoneTests.CreateGameworld(Mock.Of<ISaveManager>(), out var calendar, out _, out _);
		calendar.SetDate(date);
		var zone = new Mock<IEconomicZone>();
		zone.SetupGet(x => x.FinancialPeriodReferenceCalendar).Returns(calendar);
		zone.SetupGet(x => x.FinancialPeriodReferenceClock).Returns(calendar.FeedClock);
		zone.SetupGet(x => x.FinancialPeriodTimezone).Returns(calendar.FeedClock.PrimaryTimezone);
		return zone.Object;
	}

	private static ManagerGoal CreateNoticeGoal(IEmploymentHost host, ICharacter manager) =>
		(ManagerGoal)host.ManagerGoalBoard.CreateGoal(new ManagerGoalDefinition(
			ManagerGoalType.MaintainMinimumStock, EmploymentAuthority.PostToHostBoard,
			new ManagerGoalConfiguration("Notify manager", new EmploymentActionPlan([
				new BoardPostActionStep("Stock", "Check stocks.")
			])), 1, TimeSpan.FromMinutes(1)), manager);

	[TestMethod]
	public void WorkSchedule_DayComponentsDoNotMakeTheEmployeeAvailableForExtraHours()
	{
		var midnight = DateTimeOffset.MinValue;
		foreach (var hour in new[] { 12, 36, -12 })
		{
			var shift = new WorkSchedule("Afternoon", TimeSpan.FromHours(hour), TimeSpan.FromHours(hour + 4));
			Assert.AreEqual(TimeSpan.FromHours(4), shift.ScheduledDurationWithin(midnight, midnight.AddDays(1)));
			Assert.AreEqual(TimeSpan.Zero, shift.ScheduledDurationWithin(midnight, midnight.AddSeconds(1)));
			Assert.AreEqual(TimeSpan.FromHours(8), shift.ScheduledDurationWithin(midnight.AddHours(15),
				midnight.AddDays(2).AddHours(15)));
		}
	}

	[TestMethod]
	public void EmploymentClock_OffsetWorldKeepsNegativeCalendarAdvancingAcrossMidnightAndReload()
	{
		var zone = ManagerZone("19/january/1511");
		var calendar = zone.FinancialPeriodReferenceCalendar;
		var clock = calendar.FeedClock;
		Mock.Get(calendar.Gameworld).Setup(x => x.GetStaticInt("EmploymentClockOffsetDays")).Returns(600000);
		var (shop, state) = ShopHost(95, "Watch", Currency().Object, null);
		shop.SetupGet(x => x.EconomicZone).Returns(zone);
		clock.SetTime(MudTime.CreatePrimaryTime(0, 0, 22, clock.PrimaryTimezone, clock));
		var watch = new WorkSchedule("Night watch", TimeSpan.FromHours(22), TimeSpan.FromHours(3));
		var worker = Character(21, "Doorman").Object;
		var offer = Offer(shop.Object.Currency, EmploymentRole.Employee);
		var contract = state.Hire(worker, offer with { Schedule = watch }, null);
		var start = EmploymentClock.CurrentInstant(shop.Object);
		Assert.AreEqual(22, start.Hour);
		Assert.IsTrue(start.Year is >= 1000 and < 1900);
		var then = ManagerGoalTime.Capture(shop.Object, start);
		Assert.AreEqual(then, ManagerGoalTime.Load(start, then.Instant!.Value.ToString(), shop.Object));
		Assert.AreEqual(then.Instant!.Value, MudInstant.FromMudDateTime(EmploymentClock.ToMudDateTime(shop.Object, start)!));
		calendar.SetDate("20/january/1511");
		clock.SetTime(MudTime.CreatePrimaryTime(0, 0, 3, clock.PrimaryTimezone, clock));
		var end = EmploymentClock.CurrentInstant(shop.Object);
		Assert.AreEqual(TimeSpan.FromHours(5), end - contract.StartedAt);
		Assert.AreEqual(TimeSpan.FromHours(5), watch.ScheduledDurationWithin(start, end));
		Assert.AreEqual(TimeSpan.FromHours(53), watch.ScheduledDurationWithin(DateTimeOffset.MinValue,
			DateTimeOffset.MinValue.AddDays(10).AddHours(4)));
		Assert.AreEqual(TimeSpan.Zero, watch.ScheduledDurationWithin(end, end.AddHours(1)));
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void EmploymentManagerGoal_AdvancesBeforeEpochWithoutAdvancingPayroll(bool queued)
	{
		var money = Currency().Object;
		var (shop, state) = ShopHost(93, "Cottage", money, null);
		var zone = ManagerZone("1/january/1300");
		var clock = zone.FinancialPeriodReferenceClock;
		shop.SetupGet(x => x.EconomicZone).Returns(zone);
		var manager = Character(1, "Manager").Object;
		var contract = state.Hire(manager, Offer(money, EmploymentRole.Manager,
			EmploymentAuthority.CreateManagerGoals | EmploymentAuthority.PostToHostBoard), null);
		var (world, schedules) = OperationsWorld(shop.Object);
		var dispatcher = new EmploymentOperationsDispatcher(world.Object, new OperationsClock());

		void Tick(int minute, int second)
		{
			clock.SetTime(MudTime.CreatePrimaryTime(second, minute, 9, clock.PrimaryTimezone, clock));
			var now = EmploymentClock.CurrentInstant(shop.Object);
			Assert.AreEqual(DateTimeOffset.MinValue, now, "The existing contract and payroll time basis must not shift.");
			if (queued)
			{
				dispatcher.RequestWork(shop.Object, now, () => true);
				Assert.IsEmpty(schedules);
			}
			else
			{
				EmploymentHostOperationsScheduler.TryEvaluateHost(shop.Object, now, TimeSpan.FromMinutes(1), out _);
			}
		}

		Tick(0, 0);
		var goal = CreateNoticeGoal(shop.Object, manager);
		Tick(0, 59);
		if (queued) Assert.IsNull(goal.LastEvaluatedAt);
		Tick(1, 0);
		Assert.AreEqual(1, state.TaskBoard.ActiveTasks.Count);
		Assert.IsTrue(goal.LastEvaluation?.Instant?.Ticks < 0);
		var firstCheck = goal.LastEvaluation;
		Tick(2, 0);
		Assert.AreNotEqual(firstCheck, goal.LastEvaluation);
		Assert.AreEqual(1, state.TaskBoard.ActiveTasks.Count, "The outstanding task must still cover the goal.");
		Assert.AreEqual(DateTimeOffset.MinValue, contract.StartedAt);
	}

	[TestMethod]
	public void EmploymentManagerGoal_PersistsSignedTimeAndKeepsTheIntervalAcrossTheEpoch()
	{
		var fmdb = CaptureFMDBState();
		using var context = BuildContext();
		try
		{
			PrimeFMDB(context);
			var currency = Currency().Object;
			var manager = Character(100, "Manager").Object;
			var world = Gameworld(currency, new Dictionary<long, ICharacter> { [manager.Id] = manager });
			var market = new Mock<IMarket>();
			var zone = ManagerZone("31/december/1999");
			market.SetupGet(x => x.EconomicZone).Returns(zone);
			var calendar = zone.FinancialPeriodReferenceCalendar;
			var clock = zone.FinancialPeriodReferenceClock;
			clock.SetTime(MudTime.CreatePrimaryTime(30, 59, 23, clock.PrimaryTimezone, clock));
			IEmploymentHost LoadHost() =>
				new PersistedEmploymentHost(33, "Cottage", world.Object, currency) { Market = market.Object };

			var host = LoadHost();
			host.Hire(manager, Offer(currency, EmploymentRole.Manager,
				EmploymentAuthority.CreateManagerGoals | EmploymentAuthority.PostToHostBoard), null);
			var goal = CreateNoticeGoal(host, manager);
			goal.MarkSatisfied(EmploymentClock.CurrentInstant(host), "Stocked");
			context.ChangeTracker.Clear();
			var row = context.EmploymentManagerGoals.Single();
			Assert.AreEqual(-30L, MudInstant.Parse(row.LastEvaluationMudInstant!).Ticks);
			Assert.AreEqual(DateTime.MinValue, row.LastEvaluatedAt);
			var approval = row.ApprovalConfigurationJson;

			calendar.SetDate("1/january/2000");
			clock.SetTime(MudTime.CreatePrimaryTime(29, 0, 0, clock.PrimaryTimezone, clock));
			var loaded = LoadHost();
			var restored = (ManagerGoal)loaded.ManagerGoalBoard.Goals.Single();
			Assert.AreEqual(goal.LastEvaluation, restored.LastEvaluation);
			var work = new EmploymentTaskContext(loaded);
			Assert.IsEmpty(loaded.ManagerGoalBoard.EvaluateGoals(work, EmploymentClock.CurrentInstant(loaded)));
			Assert.AreEqual("Stocked", restored.LastEvaluationResult);

			clock.SetTime(MudTime.CreatePrimaryTime(30, 0, 0, clock.PrimaryTimezone, clock));
			Assert.AreEqual(1, loaded.ManagerGoalBoard.EvaluateGoals(work, EmploymentClock.CurrentInstant(loaded)).Count);
			context.ChangeTracker.Clear();
			row = context.EmploymentManagerGoals.Single();
			Assert.AreEqual(30L, MudInstant.Parse(row.LastEvaluationMudInstant!).Ticks);
			Assert.AreEqual(approval, row.ApprovalConfigurationJson);
		}
		finally
		{
			RestoreFMDBState(fmdb);
		}
	}

	[TestMethod]
	public void EmploymentManagerGoal_RecoversLegacyClampsButRetainsOrdinaryCadence()
	{
		var cadence = TimeSpan.FromMinutes(1);
		var epoch = DateTimeOffset.MinValue;
		var early = new ManagerGoalTime(epoch, new MudInstant(MudInstant.CurrentEpoch, -300, 1, 1));
		Assert.IsTrue(early.IsDue(ManagerGoalTime.Load(epoch, null), cadence));
		Assert.IsFalse(early.IsDue(early, cadence));
		Assert.IsTrue(early.IsDue(early with { Instant = early.Instant!.Value.AddSeconds(1) }, cadence));
		Assert.IsTrue(early.IsDue(new ManagerGoalTime(epoch, new MudInstant(MudInstant.CurrentEpoch, -300, 2, 1)), cadence));
		Assert.IsTrue(early.IsDue(new ManagerGoalTime(epoch, new MudInstant(MudInstant.CurrentEpoch, -300, 1, 2)), cadence));

		var regular = new ManagerGoalTime(epoch.AddSeconds(120), new MudInstant(MudInstant.CurrentEpoch, 120, 1, 1));
		Assert.IsFalse(regular.IsDue(ManagerGoalTime.Load(epoch.AddSeconds(61), null), cadence));
		Assert.IsTrue(regular.IsDue(ManagerGoalTime.Load(epoch.AddSeconds(60), null), cadence));
		var utc = new ManagerGoalTime(DateTimeOffset.UtcNow, null);
		Assert.IsFalse(utc.IsDue(utc, cadence));
		Assert.IsTrue(utc.IsDue(utc with { Timestamp = utc.Timestamp - cadence }, cadence));
	}
}
