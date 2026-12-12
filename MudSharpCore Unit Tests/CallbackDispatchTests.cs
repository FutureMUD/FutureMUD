#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Effects;
using MudSharp.Framework;
using MudSharp.Framework.Diagnostics;
using MudSharp.Framework.Scheduling;

namespace MudSharp_Unit_Tests;

[TestClass]
public class CallbackDispatchTests
{
	private sealed class Clock : TimeProvider
	{
		public override long TimestampFrequency => TimeSpan.TicksPerSecond;
		public long Elapsed { get; set; }
		public override long GetTimestamp() => Elapsed;
		public DateTimeOffset Now { get; set; } = DateTimeOffset.UnixEpoch;
		public override DateTimeOffset GetUtcNow() => Now;
	}

	private sealed class TestEffect(IPerceivable owner, Action onExpire) : Effect(owner)
	{
		protected override string SpecificEffectType => "Test";
		public override string Describe(IPerceiver voyeur) => throw new InvalidOperationException("No description");
		public override void ExpireEffect() => onExpire();
	}

	private readonly Clock _clock = new();
	private readonly Mock<IFuturemud> _world = new();
	private readonly IPerceivable _owner = Mock.Of<IPerceivable>();
	private readonly Queue<ISchedule> _continuations = new();
	private readonly RuntimePerformanceMonitor _monitor = new();
	private readonly HeartbeatManager _heartbeat;
	private readonly EffectScheduler _effects;
	private RepeatingSchedule _tick = null!;

	public CallbackDispatchTests()
	{
		var scheduler = new Mock<IScheduler>();
		scheduler.Setup(x => x.AddSchedule(It.IsAny<ISchedule>())).Callback<ISchedule>(schedule =>
		{
			if (schedule is RepeatingSchedule tick) _tick = tick;
			else _continuations.Enqueue(schedule);
		});
		_world.As<IRuntimePerformanceMonitorProvider>().SetupGet(x => x.RuntimePerformanceMonitor).Returns(_monitor);
		_world.SetupGet(x => x.Scheduler).Returns(scheduler.Object);
		_heartbeat = new HeartbeatManager(_world.Object, _clock);
		_heartbeat.StartHeartbeatTick();
		_effects = new EffectScheduler(_world.Object, _clock);
	}

	private EffectSchedule Add(IEffect effect, int seconds = 0)
	{
		var schedule = new EffectSchedule(effect, TimeSpan.FromSeconds(seconds))
		{
			TriggerETA = _clock.Now.UtcDateTime.AddSeconds(seconds)
		};
		_effects.AddSchedule(schedule);
		return schedule;
	}

	[TestMethod]
	public void ReplacingEffect_OnlyLatestTimerCanFireAndItCanRescheduleItself()
	{
		var fired = 0;
		TestEffect effect = null!;
		effect = new TestEffect(_owner, () =>
		{
			Assert.IsFalse(_effects.IsScheduled(effect));
			if (++fired == 1) Add(effect, 1);
		});
		var old = Add(effect);
		var current = Add(effect, 1);
		_effects.AddSchedule(current);
		_effects.DelaySchedule(old, TimeSpan.FromSeconds(5));
		_effects.CheckSchedules();
		Assert.AreEqual(0, fired);
		Assert.AreEqual(1, _effects.ScheduleCount);
		_clock.Now = _clock.Now.AddSeconds(1);
		_effects.CheckSchedules();
		Assert.AreEqual(1, fired);
		Assert.IsTrue(_effects.IsScheduled(effect));
		_clock.Now = _clock.Now.AddSeconds(10);
		_effects.CheckSchedules();
		Assert.AreEqual(2, fired);
		Assert.AreEqual(0, _effects.ScheduleCount);
	}

	[TestMethod]
	public void Destroy_DetachesAllTimersBeforeExpiryCanReplaceAnother()
	{
		var fired = new List<int>();
		var second = new TestEffect(_owner, () => fired.Add(2));
		Add(new TestEffect(_owner, () =>
		{
			fired.Add(1);
			Assert.IsFalse(_effects.IsScheduled(second));
			Add(second, 1);
		}));
		Add(second);
		_effects.Destroy(_owner, fireRemovalAction: true);
		CollectionAssert.AreEqual(new[] { 1, 2 }, fired);
		Assert.IsTrue(_effects.IsScheduled(second));
		_effects.Destroy(_owner);
		Assert.IsFalse(_effects.IsScheduled(second));
		Assert.AreEqual(0, _effects.ScheduleCount);
	}

	[TestMethod]
	public void ExpiryBurst_StopsAtDispatchLimitAndLeavesDeferredMapCancellable()
	{
		var fired = new List<int>();
		var effects = Enumerable.Range(0, Scheduler.MaximumSchedulesPerCheck + 3)
			.Select(id => new TestEffect(_owner, () => fired.Add(id))).ToArray();
		foreach (var effect in effects) Add(effect);
		_effects.CheckSchedules();
		Assert.AreEqual(Scheduler.MaximumSchedulesPerCheck, fired.Count);
		Assert.IsTrue(_effects.IsScheduled(effects[^2]));
		_effects.Unschedule(effects[^2]);
		_effects.CheckSchedules();
		CollectionAssert.AreEqual(Enumerable.Range(0, effects.Length - 2).Append(effects.Length - 1).ToArray(), fired);
		Assert.AreEqual(0, _effects.ScheduleCount);
	}

	[TestMethod]
	public void SaveScheduledEffectDurations_OnlyMarksLivePersistentOwnersOnce()
	{
		static IEffect CreateEffect(IPerceivable owner, bool saving)
		{
			var effect = new Mock<IEffect>();
			effect.SetupGet(x => x.Owner).Returns(owner);
			effect.SetupGet(x => x.SavingEffect).Returns(saving);
			return effect.Object;
		}

		var active = new Mock<IPerceivable>();
		// A persistent owner compares equal to itself through IEquatable<IPerceivable>.
		active.Setup(x => x.Equals(It.IsAny<IPerceivable>()))
			.Returns((IPerceivable other) => ReferenceEquals(active.Object, other));
		var transient = new Mock<IPerceivable>();
		var cancelled = new Mock<IPerceivable>();
		Add(CreateEffect(active.Object, true), 10);
		Add(CreateEffect(active.Object, true), 20);
		Add(CreateEffect(transient.Object, false), 10);
		var removed = CreateEffect(cancelled.Object, true);
		Add(removed, 10);
		_effects.Unschedule(removed);

		_effects.SaveScheduledEffectDurations();

		active.VerifySet(x => x.EffectsChanged = true, Times.Once);
		transient.VerifySet(x => x.EffectsChanged = true, Times.Never);
		cancelled.VerifySet(x => x.EffectsChanged = true, Times.Never);
	}

	[TestMethod]
	public void OverdueEffect_DoesNotDescribeDuringDispatchAndReportsConcreteType()
	{
		_monitor.Enable();
		var fired = false;
		Add(new TestEffect(_owner, () => fired = true), -11);
		_effects.CheckSchedules();
		Assert.IsTrue(fired);
		var report = new StringBuilder();
		_monitor.AppendReport(report, CultureInfo.InvariantCulture);
		StringAssert.Contains(report.ToString(), "overdue 1");
		StringAssert.Contains(report.ToString(), "Slowest effect expiries:");
		StringAssert.Contains(report.ToString(), "TestEffect: count 1");
	}

	[TestMethod]
	public void IndexedHeap_MixedMutationMaintainsStableOrderAndRemovalPositions()
	{
		var heap = new StableScheduleHeap<Schedule>(indexed: true);
		var random = new Random(408);
		var inserted = new List<Schedule>();
		for (var i = 0; i < 1500; i++)
		{
			var entry = new Schedule(() => { }, ScheduleType.System, TimeSpan.Zero, i.ToString())
			{
				TriggerETA = DateTime.UnixEpoch.AddSeconds(random.Next(20))
			};
			inserted.Add(entry);
			heap.Add(entry.TriggerETA, entry);
		}

		bool Remove(Schedule s) => s.DebugDescription.EndsWith('5');
		Assert.AreEqual(inserted.RemoveAll(Remove), heap.RemoveAll(Remove));
		heap.UpdateAll(x => x.DebugDescription.EndsWith('4'), x => x.TriggerETA = DateTime.UnixEpoch, x => x.TriggerETA);
		for (var i = 0; i < 700; i++)
		{
			var index = random.Next(inserted.Count);
			Assert.IsTrue(heap.Remove(inserted[index]));
			Assert.IsFalse(heap.Remove(inserted[index]));
			inserted.RemoveAt(index);
		}

		foreach (var expected in inserted.OrderBy(x => x.TriggerETA))
		{
			Assert.IsTrue(heap.TryDequeue(out var next));
			Assert.AreSame(expected, next.Schedule);
		}
		Assert.AreEqual(0, heap.Count);
	}

	[TestMethod]
	public void AutomaticHeartbeat_YieldsBetweenSubscribersAndKeepsTicksInOrder()
	{
		var fired = new List<string>();
		_heartbeat.SecondHeartbeat += () =>
		{
			fired.Add("first");
			_clock.Elapsed += HeartbeatDispatch.Budget.Ticks;
		};
		_heartbeat.SecondHeartbeat += () => fired.Add("second");
		_tick.Fire();
		_tick.Fire();
		CollectionAssert.AreEqual(new[] { "first" }, fired);
		Assert.AreEqual(1, _continuations.Count);
		_continuations.Dequeue().Fire();
		CollectionAssert.AreEqual(new[] { "first", "second", "first" }, fired);
		_continuations.Dequeue().Fire();
		CollectionAssert.AreEqual(new[] { "first", "second", "first", "second" }, fired);
		Assert.IsEmpty(_continuations);
	}

	[TestMethod]
	public void AutomaticHeartbeat_RemovalAndReattachmentCancelOnlyTheOldCadence()
	{
		var fired = 0;
		HeartbeatManagerDelegate callback = () => fired++;
		_heartbeat.SecondHeartbeat += () => _clock.Elapsed += HeartbeatDispatch.Budget.Ticks;
		_heartbeat.SecondHeartbeat += callback;
		_heartbeat.FuzzyFiveSecondHeartbeat += () => { };
		_heartbeat.FuzzyFiveSecondHeartbeat += callback;
		_tick.Fire();
		_heartbeat.SecondHeartbeat -= callback;
		_heartbeat.SecondHeartbeat += callback;
		_continuations.Dequeue().Fire();
		Assert.AreEqual(1, fired);
		_tick.Fire();
		_continuations.Dequeue().Fire();
		Assert.AreEqual(2, fired);
		_heartbeat.ManuallyFireHeartbeatSecond();
		Assert.AreEqual(3, fired);
		Assert.IsEmpty(_continuations);
	}

	[TestMethod]
	public void AutomaticHeartbeat_MulticastRemovalCancelsLastContiguousSequence()
	{
		var fired = new List<char>();
		HeartbeatManagerDelegate a = () => fired.Add('A');
		HeartbeatManagerDelegate b = () => fired.Add('B');
		HeartbeatManagerDelegate c = () => fired.Add('C');
		_heartbeat.SecondHeartbeat += () => _clock.Elapsed += HeartbeatDispatch.Budget.Ticks;
		_heartbeat.SecondHeartbeat += a + b + a + c + b;
		_tick.Fire();
		_heartbeat.SecondHeartbeat -= a + b;
		_continuations.Dequeue().Fire();
		CollectionAssert.AreEqual(new[] { 'A', 'C', 'B' }, fired);
	}

	[TestMethod]
	public void AutomaticHeartbeat_SuspendedGroupCanCancelAiBeforeAnEarlierContinuationRunsIt()
	{
		var fired = new List<int>();
		var ai = new AiHeartbeatQueue(_world.Object, (callback, _) => callback(), _clock);
		for (var i = 0; i <= AiHeartbeatQueue.MaximumCallbacks; i++)
		{
			var index = i;
			ai.Enqueue(() => fired.Add(index), "Earlier");
		}
		ai.Dispatch();
		Assert.AreEqual(AiHeartbeatQueue.MaximumCallbacks, fired.Count);
		HeartbeatManagerDelegate actor = () => Assert.Fail("Detached AI was invoked");
		HeartbeatManagerDelegate slow = () => _clock.Elapsed += HeartbeatDispatch.Budget.Ticks;
		HeartbeatManagerDelegate cancel = () => ai.Cancel(actor);
		var dispatch = new HeartbeatDispatch(_world.Object, _clock,
			() => [new HeartbeatGroup(actor + slow + cancel, "FuzzyFiveSecond2", true)],
			(callback, _) => callback(), ai, callback => callback == actor);
		dispatch.Tick();
		_continuations.Dequeue().Fire(); // The earlier AI continuation.
		_continuations.Dequeue().Fire(); // Remaining subscribers, then AI dispatch.
		Assert.AreEqual(AiHeartbeatQueue.MaximumCallbacks + 1, fired.Count);
		Assert.IsEmpty(_continuations);
	}

	[TestMethod]
	public void AutomaticHeartbeat_CountLimitPreservesOneTurnPerSubscriber()
	{
		var fired = new List<int>();
		foreach (var id in Enumerable.Range(1, HeartbeatDispatch.MaximumCallbacks + 1))
			_heartbeat.SecondHeartbeat += () => fired.Add(id);
		_tick.Fire();
		Assert.AreEqual(HeartbeatDispatch.MaximumCallbacks, fired.Count);
		_continuations.Dequeue().Fire();
		CollectionAssert.AreEqual(Enumerable.Range(1, HeartbeatDispatch.MaximumCallbacks + 1).ToArray(), fired);
		Assert.IsEmpty(_continuations);
	}

	[TestMethod]
	public void AutomaticHeartbeat_FailureNamesSubscriberAndPreservesOriginalException()
	{
		var failure = new InvalidOperationException("interrupted");
		void FailSubscriber() => throw failure;
		_heartbeat.SecondHeartbeat += FailSubscriber;
		_heartbeat.SecondHeartbeat += () => Assert.Fail("Later subscriber ran");
		var error = Assert.ThrowsExactly<InvalidOperationException>(_tick.Fire);
		Assert.AreSame(failure, error);
		StringAssert.Contains((string)error.Data["Operation"]!, "Heartbeat Second");
		StringAssert.Contains((string)error.Data["Operation"]!, nameof(FailSubscriber));
		Assert.IsEmpty(_continuations);
	}

	[TestMethod]
	public void Monitor_LateSlowSubscriberRemainsIdentifiableAfterCapacityAndResetClearsIt()
	{
		_monitor.Enable();
		HeartbeatManagerDelegate callback = () => { };
		for (var i = 0; i < 40; i++) _monitor.RecordHeartbeatCallback($"Group{i}", callback, 1);
		_monitor.RecordHeartbeatCallback("LateSlow", callback, 1000);
		var report = new StringBuilder();
		_monitor.AppendReport(report, CultureInfo.InvariantCulture);
		StringAssert.Contains(report.ToString(), "LateSlow:");
		StringAssert.Contains(report.ToString(), "Other heartbeat callbacks: count 9,");
		_monitor.Reset();
		report.Clear();
		_monitor.AppendReport(report, CultureInfo.InvariantCulture);
		Assert.IsFalse(report.ToString().Contains("LateSlow:"));
	}
}
