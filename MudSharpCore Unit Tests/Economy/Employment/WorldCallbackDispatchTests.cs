#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Economy.Employment;
using MudSharp.Effects;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using MudSharp.FutureProg.Functions;
using MudSharp.FutureProg.Statements;
using MudSharp.FutureProg.Variables;
using MudSharp.Work.Projects;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	private sealed class DispatchClock : TimeProvider
	{
		private long _milliseconds;
		public override long TimestampFrequency => 1000;
		public override long GetTimestamp() => _milliseconds;
		public override DateTimeOffset GetUtcNow() => DateTimeOffset.UnixEpoch.AddMilliseconds(_milliseconds);
		public void Advance(int milliseconds) => _milliseconds += milliseconds;
	}

	[TestMethod]
	public void WorldCallbacks_OverlappingSlicesDrainWithoutReplayingInterruptedWork()
	{
		var clock = new DispatchClock();
		using var scope = RuntimeClock.Push(clock);
		var (shop, state) = ShopHost(71, "Notice shop", Currency().Object, null);
		var (world, _) = OperationsWorld(shop.Object);
		var scheduler = new Scheduler(clock);
		world.SetupGet(x => x.Scheduler).Returns(scheduler);
		var effects = new EffectScheduler(world.Object, clock);
		var events = new List<string>();
		void Queue(Action action) => scheduler.AddSchedule(new Schedule(action, ScheduleType.System,
			TimeSpan.Zero, "Mixed world workload"));

		var projects = new All<IActiveProject>();
		world.SetupGet(x => x.ActiveProjects).Returns(projects);
		foreach (var id in new long[] { 1, 2 })
		{
			var project = new Mock<IActiveProject>();
			project.SetupGet(x => x.Id).Returns(id);
			project.SetupGet(x => x.CurrentPhase).Returns(Mock.Of<IProjectPhase>());
			project.Setup(x => x.DoProjectsTick()).Callback(() =>
			{
				events.Add($"project {id}");
				if (id == 1) clock.Advance(25);
			});
			projects.Add(project.Object);
		}
		Queue(new ProjectTickDispatcher(world.Object, clock).Tick);

		var rules = Enumerable.Range(0, EmploymentOperationsDispatcher.MaximumSteps + 1)
			.Select(i => NoticeRule(shop.Object, i)).ToArray();
		Queue(new EmploymentOperationsDispatcher(world.Object, clock, _ => clock.GetUtcNow()).Tick);
		var recovered = new List<int>();
		var sweep = new EcologySweep<int>(world.Object, clock, "Recovery", id =>
		{
			recovered.Add(id);
			return true;
		}, id => id.ToString());
		var owners = Enumerable.Range(1, EcologySweep<int>.MaximumOwners + 1).ToArray();
		Queue(() => sweep.Start(owners));

		var ai = new AiHeartbeatQueue(world.Object, (callback, _) => callback(), clock);
		HeartbeatManagerDelegate decision = () => events.Add("AI");
		HeartbeatManagerDelegate slow = () => clock.Advance(25);
		HeartbeatManagerDelegate tail = () => events.Add("subscriber");
		var heartbeat = new HeartbeatDispatch(world.Object, clock,
			() => [new HeartbeatGroup(decision + slow + tail, "FuzzyFiveSecond2", true)],
			(callback, _) => callback(), ai, callback => callback == decision);
		Queue(heartbeat.Tick);

		var first = new Mock<IEffect>();
		first.Setup(x => x.ExpireEffect()).Callback(() => clock.Advance(25));
		var pending = new Mock<IEffect>();
		effects.AddSchedule(new EffectSchedule(first.Object, TimeSpan.Zero));
		effects.AddSchedule(new EffectSchedule(pending.Object, TimeSpan.Zero));

		var child = new Mock<IFutureProg>();
		child.SetupGet(x => x.FunctionName).Returns("DelayedChild");
		child.Setup(x => x.Execute(It.IsAny<object[]>())).Callback(() =>
		{
			events.Add("child started");
			for (var i = 0; i <= WorldProgCallback.MaximumSteps; i++) WorldProgCallback.Checkpoint();
			events.Add("child finished");
		});
		var delay = new DelayProg(new ConstantFunction(new NumberVariable(1M)), child.Object, [], world.Object);
		Assert.AreEqual(StatementResult.Normal, delay.Execute(new VariableSpace()));

		scheduler.CheckSchedules();
		effects.CheckSchedules();
		CollectionAssert.AreEqual(new[] { "project 1" }, events);
		Assert.IsTrue(effects.IsScheduled(pending.Object));
		scheduler.CheckSchedules();
		Assert.AreEqual(EmploymentOperationsDispatcher.MaximumSteps, state.TaskBoard.ActiveTasks.Count);
		Assert.AreEqual(owners.Length - 1, recovered.Count);
		Assert.AreEqual(1, events.Count);

		// Change live state between passes while four independent continuations are waiting.
		rules[^1].Pause();
		effects.Reschedule(pending.Object, TimeSpan.FromMilliseconds(100));
		effects.CheckSchedules();
		pending.Verify(x => x.ExpireEffect(), Times.Never);
		scheduler.CheckSchedules();
		CollectionAssert.AreEqual(new[] { "project 1", "child started", "project 2", "subscriber", "AI" }, events);
		Assert.IsFalse(WorldProgCallback.IsActive);
		Assert.AreEqual(rules.Length - 1, state.TaskBoard.ActiveTasks.Count);
		Assert.IsNull(rules[^1].LastSpawnedAt);
		Assert.AreEqual(1, scheduler.ScheduleCount);
		clock.Advance(100);
		scheduler.CheckSchedules();
		effects.CheckSchedules();
		CollectionAssert.AreEqual(owners, recovered);
		pending.Verify(x => x.ExpireEffect(), Times.Once);
		world.Verify(x => x.DebugMessage(It.Is<string>(text => text.Contains("DelayedChild"))), Times.Once);
		Assert.AreEqual(0, scheduler.ScheduleCount);
		Assert.AreEqual(0, effects.ScheduleCount);
	}
}
