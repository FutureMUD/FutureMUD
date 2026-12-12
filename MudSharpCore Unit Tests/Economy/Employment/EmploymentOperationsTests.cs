#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Shops;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	private sealed class OperationsClock : TimeProvider
	{
		public bool Slow { get; set; }
		private long _ticks;
		public override long TimestampFrequency => TimeSpan.TicksPerSecond;
		public override long GetTimestamp() => _ticks += Slow ? EmploymentOperationsDispatcher.SliceBudget.Ticks : 0;
	}

	private static (Mock<IFuturemud> World, Queue<ISchedule> Schedules) OperationsWorld(params IShop[] shops)
	{
		var world = new Mock<IFuturemud>();
		var loaded = new All<IShop>();
		foreach (var shop in shops) loaded.Add(shop);
		world.SetupGet(x => x.Shops).Returns(loaded);
		var schedules = new Queue<ISchedule>();
		world.Setup(x => x.Scheduler.AddSchedule(It.IsAny<ISchedule>())).Callback<ISchedule>(schedules.Enqueue);
		return (world, schedules);
	}

	private static EmploymentScheduledTaskRule NoticeRule(IEmploymentHost host, int number)
	{
		return (EmploymentScheduledTaskRule)host.TaskBoard.CreateScheduledRule($"Notice {number}", $"notice-{number}",
			[], new EmploymentActionPlan([new BoardPostActionStep("Notice", "Work due.")]), TimeSpan.Zero, null);
	}

	[TestMethod]
	public void EmploymentSweep_LargeHostYieldsCoalescesAndRechecksPausedRules()
	{
		var (shop, state) = ShopHost(71, "Notice shop", Currency().Object, null);
		var (world, schedules) = OperationsWorld(shop.Object);
		var rules = Enumerable.Range(0, EmploymentOperationsDispatcher.MaximumSteps + 3)
			.Select(i => NoticeRule(shop.Object, i)).ToArray();
		var dispatcher = new EmploymentOperationsDispatcher(world.Object, new OperationsClock());

		dispatcher.Tick();
		Assert.AreEqual(EmploymentOperationsDispatcher.MaximumSteps, state.TaskBoard.ActiveTasks.Count);
		dispatcher.Tick();
		Assert.AreEqual(1, schedules.Count);
		rules[^2].Pause();
		var added = NoticeRule(shop.Object, 1000);
		schedules.Dequeue().Fire();

		Assert.IsEmpty(schedules);
		Assert.IsNull(added.LastSpawnedAt);
		Assert.IsNull(rules[^2].LastSpawnedAt);
		Assert.AreEqual(rules.Length - 1, state.TaskBoard.ActiveTasks.Count);
		Assert.AreEqual(rules.Length - 1, state.TaskBoard.ActiveTasks.Select(x => x.IdempotencyKey).Distinct().Count());
		Assert.AreEqual(rules.Length, state.EmploymentRegister.Entries.Count(x =>
			x.EntryType == EmploymentRegisterEntryType.ScheduledRuleEvaluated));
	}

	[TestMethod]
	public void EmploymentSweep_OneBrokenRuleDoesNotStarveLaterRules()
	{
		var (shop, state) = ShopHost(76, "Employer", Currency().Object, null);
		var (world, _) = OperationsWorld(shop.Object);
		var broken = new Mock<IEmploymentTaskCondition>();
		broken.SetupGet(x => x.RequiredAuthority).Returns(EmploymentAuthoritySet.Empty);
		broken.Setup(x => x.IsSatisfied(It.IsAny<IEmploymentTaskContext>(), It.IsAny<DateTimeOffset>(),
			out It.Ref<string>.IsAny)).Throws<InvalidOperationException>();
		var rejected = state.TaskBoard.CreateScheduledRule("Broken", "broken", [broken.Object],
			new EmploymentActionPlan([new BoardPostActionStep("Alert", "Work due.")]), TimeSpan.Zero, null);
		var healthy = NoticeRule(shop.Object, 2);
		var dispatcher = new EmploymentOperationsDispatcher(world.Object, new OperationsClock());
		dispatcher.Tick();
		Assert.IsNull(rejected.LastSpawnedAt);
		Assert.AreEqual(healthy.Id, state.TaskBoard.ActiveTasks.Single().SourceRuleId);
		world.Verify(x => x.DebugMessage(It.Is<string>(s => s.Contains(rejected.Id.ToString()))), Times.Once);
	}

	[TestMethod]
	public void EmploymentSweep_SlowHostAllowsAnotherHostAndSkipsReplacedInstance()
	{
		var currency = Currency().Object;
		var (first, state) = ShopHost(71, "First", currency, null);
		var (second, other) = ShopHost(72, "Second", currency, null);
		NoticeRule(first.Object, 1);
		NoticeRule(first.Object, 2);
		NoticeRule(second.Object, 3);
		var (world, schedules) = OperationsWorld(first.Object, second.Object);
		var clock = new OperationsClock { Slow = true };
		var dispatcher = new EmploymentOperationsDispatcher(world.Object, clock);
		dispatcher.Tick();
		Assert.AreEqual(1, state.TaskBoard.ActiveTasks.Count);
		Assert.IsEmpty(other.TaskBoard.ActiveTasks);
		var replacement = ShopHost(71, "Replacement", currency, null);
		world.SetupGet(x => x.Shops).Returns(new All<IShop> { replacement.Shop.Object, second.Object });
		clock.Slow = false;
		schedules.Dequeue().Fire();
		Assert.AreEqual(1, other.TaskBoard.ActiveTasks.Count);
		Assert.AreEqual(1, state.TaskBoard.ActiveTasks.Count);
		Assert.IsEmpty(replacement.State.TaskBoard.ActiveTasks);
		Assert.IsEmpty(schedules);
	}

	[TestMethod]
	public void EmploymentSweep_ManagerLosesAuthorityWhileWaitingAndCannotSpawnLaterGoals()
	{
		var currency = Currency().Object;
		var (shop, state) = ShopHost(73, "Manager", currency, null);
		var manager = Character(71, "Manager").Object;
		state.Hire(manager, Offer(currency, EmploymentRole.Manager,
			EmploymentAuthority.CreateManagerGoals | EmploymentAuthority.PostToHostBoard), null);
		foreach (var priority in new[] { 1, 9 })
		{
			state.ManagerGoalBoard.CreateGoal(new ManagerGoalDefinition(ManagerGoalType.MaintainHotelOperations,
				EmploymentAuthority.PostToHostBoard, new ManagerGoalConfiguration($"Priority {priority}",
					new EmploymentActionPlan([new BoardPostActionStep("Alert", "Report.")])), priority, TimeSpan.Zero), manager);
		}

		var (world, schedules) = OperationsWorld(shop.Object);
		var dispatcher = new EmploymentOperationsDispatcher(world.Object, new OperationsClock { Slow = true });
		var eligible = true;
		dispatcher.RequestWork(shop.Object, DateTimeOffset.UtcNow, () => eligible);
		schedules.Dequeue().Fire();
		Assert.AreEqual(9, state.TaskBoard.ActiveTasks.Single().Priority);
		eligible = false;
		schedules.Dequeue().Fire();
		Assert.AreEqual(1, state.TaskBoard.ActiveTasks.Count);
		Assert.IsEmpty(schedules);
	}

	[TestMethod]
	public void Payroll_ManualRunOvertakesQueuedAccrualWithoutDuplicatingPeriodsOrRegisterEntries()
	{
		var currency = Currency().Object;
		var (shop, state) = ShopHost(74, "Employer", currency, null);
		var contract = state.Hire(Character(1, "Worker").Object, Offer(currency, EmploymentRole.Employee), null);
		var (world, schedules) = OperationsWorld(shop.Object);
		var dispatcher = new EmploymentOperationsDispatcher(world.Object, new OperationsClock { Slow = true });
		var now = contract.StartedAt.AddDays(70);
		dispatcher.RequestPayroll(shop.Object, now);
		Assert.AreEqual(EmploymentPayroll.BatchSize, state.Payroll.Payables.Count);
		dispatcher.RequestPayroll(shop.Object, now);
		Assert.AreEqual(1, schedules.Count);
		Assert.AreEqual(70 - EmploymentPayroll.BatchSize, state.Payroll.EvaluatePayroll(now).Count);
		schedules.Dequeue().Fire();
		Assert.IsEmpty(schedules);
		Assert.AreEqual(70, state.Payroll.Payables.Select(x => x.PayPeriodStart).Distinct().Count());
		Assert.AreEqual(70, state.Payroll.Payables.Count);
		CollectionAssert.AreEquivalent(state.Payroll.Payables.Select(x => x.CorrelationId).ToArray(),
			state.EmploymentRegister.Entries.Where(x => x.EntryType == EmploymentRegisterEntryType.WageAccrued)
				.Select(x => x.CorrelationId).ToArray());
	}

	[TestMethod]
	public void EmploymentSweep_PayrollConditionWaitsForAllBatchesBeforeDeciding()
	{
		var currency = Currency().Object;
		var (shop, state) = ShopHost(75, "Payroll rule", currency, null);
		var contract = state.Hire(Character(1, "Worker").Object, Offer(currency, EmploymentRole.Employee), null);
		var now = contract.StartedAt.AddDays(70);
		var (world, schedules) = OperationsWorld(shop.Object);
		state.TaskBoard.CreateScheduledRule("Payroll notice", "pay-notice",
			[new PayrollLiabilityCondition(PayrollLiabilityCondition.OutstandingMetric, 65, true)],
			new EmploymentActionPlan([new BoardPostActionStep("Pay", "Wages overdue.")]), TimeSpan.Zero, null);
		var dispatcher = new EmploymentOperationsDispatcher(world.Object, new OperationsClock { Slow = true }, _ => now);

		dispatcher.Tick();
		Assert.AreEqual(32, state.Payroll.Payables.Count);
		Assert.IsEmpty(state.TaskBoard.ActiveTasks);
		schedules.Dequeue().Fire();
		Assert.AreEqual(64, state.Payroll.Payables.Count);
		Assert.IsEmpty(state.TaskBoard.ActiveTasks);
		schedules.Dequeue().Fire();
		Assert.AreEqual(70, state.Payroll.Payables.Count);
		schedules.Dequeue().Fire();
		Assert.AreEqual(1, state.TaskBoard.ActiveTasks.Count);
		schedules.Dequeue().Fire();
		Assert.IsEmpty(schedules);
	}

	[TestMethod]
	public void Payroll_RestartAfterFirstBatchContinuesOnlyRemainingPeriods()
	{
		var fmdbState = CaptureFMDBState();
		using var context = BuildContext();
		try
		{
			PrimeFMDB(context);
			var currency = Currency().Object;
			var employee = Character(151, "Employee").Object;
			var world = Gameworld(currency, new Dictionary<long, ICharacter> { [employee.Id] = employee });
			IEmploymentHost Load() => new PersistedEmploymentHost(151, "Payroll", world.Object, currency);
			var host = Load();
			var contract = host.Hire(employee, Offer(currency, EmploymentRole.Employee), null);
			var now = contract.StartedAt.AddDays(50);
			var payroll = (EmploymentPayroll)host.Payroll;
			Assert.AreEqual(EmploymentPayroll.BatchSize, payroll.AccrueBatches(now).First().Count);
			context.ChangeTracker.Clear();
			var restarted = Load();
			Assert.AreEqual(50 - EmploymentPayroll.BatchSize, restarted.Payroll.EvaluatePayroll(now).Count);
			Assert.IsEmpty(restarted.Payroll.EvaluatePayroll(now));
			Assert.AreEqual(50, context.EmploymentPayables.Count());
			Assert.AreEqual(50, context.EmploymentRegisterEntries.Count(x =>
				x.EntryType == (int)EmploymentRegisterEntryType.WageAccrued));
		}
		finally
		{
			RestoreFMDBState(fmdbState);
		}
	}
}
