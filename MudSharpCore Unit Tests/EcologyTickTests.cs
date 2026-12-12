#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Construction;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.Work.Agriculture;

namespace MudSharp_Unit_Tests;

[TestClass]
public class EcologyTickTests
{
	private sealed class Clock : TimeProvider
	{
		public long Milliseconds { get; set; }
		public override long TimestampFrequency => 1000;
		public override long GetTimestamp() => Milliseconds;
	}

	private readonly Clock _clock = new();
	private readonly Queue<ISchedule> _continuations = new();
	private readonly All<IAgricultureField> _fields = new();
	private readonly All<IRoom> _rooms = new();
	private readonly List<long> _advanced = [];
	private readonly Mock<IFuturemud> _world = new();
	private readonly EcologyTicks _ticks;
	private readonly HeartbeatManager _heartbeat;

	public EcologyTickTests()
	{
		var scheduler = new Mock<IScheduler>();
		scheduler.Setup(x => x.AddSchedule(It.IsAny<ISchedule>())).Callback<ISchedule>(_continuations.Enqueue);
		_world.SetupGet(x => x.Scheduler).Returns(scheduler.Object);
		_world.SetupGet(x => x.AgricultureFields).Returns(_fields);
		_world.SetupGet(x => x.Rooms).Returns(_rooms);
		_heartbeat = new HeartbeatManager(_world.Object);
		_world.SetupGet(x => x.HeartbeatManager).Returns(_heartbeat);
		_ticks = new EcologyTicks(_world.Object, _clock);
	}

	private IRoom AddRoom(long id)
	{
		var room = Mock.Of<IRoom>(x => x.Id == id);
		_rooms.Add(room);
		return room;
	}

	private void AddField(long id, Action? action = null)
	{
		var room = _rooms.Get(id) ?? AddRoom(id);
		var field = new Mock<IAgricultureField>();
		field.SetupGet(x => x.Id).Returns(id);
		field.SetupGet(x => x.Room).Returns(room);
		field.Setup(x => x.DailyTick()).Callback(() =>
		{
			_advanced.Add(id);
			action?.Invoke();
		});
		_fields.Add(field.Object);
	}

	[TestMethod]
	public void TickFields_CountLimitPreservesOrderAndSkipsDeletedOrReplacedOwners()
	{
		const int limit = EcologySweep<IAgricultureField>.MaximumOwners;
		for (var id = 1; id <= limit + 4; id++) AddField(id);
		_ticks.TickFields();
		Assert.AreEqual(limit, _advanced.Count);
		Assert.IsTrue(_continuations.Peek().Duration > TimeSpan.Zero);
		_fields.Remove(limit + 1);
		_fields.Remove(limit + 2);
		AddField(limit + 2);
		_rooms.Remove(limit + 3);
		AddRoom(limit + 3);
		AddField(limit + 5);
		_continuations.Dequeue().Fire();
		CollectionAssert.AreEqual(Enumerable.Range(1, limit).Select(x => (long)x).Append(limit + 4L).ToArray(), _advanced);
		Assert.AreEqual(0, _continuations.Count);
	}

	[TestMethod]
	public void TickFields_ExpensiveFieldYieldsAndOverlapsKeepOnlyOneFollowUp()
	{
		AddField(1, () => _clock.Milliseconds += 20);
		AddField(2);
		_ticks.TickFields();
		_ticks.TickFields();
		_ticks.TickFields();
		AddField(3);
		CollectionAssert.AreEqual(new long[] { 1 }, _advanced);
		Assert.AreEqual(1, _continuations.Count);
		for (var i = 0; i < 3; i++) _continuations.Dequeue().Fire();
		CollectionAssert.AreEqual(new long[] { 1, 2, 1, 2 }, _advanced);
		Assert.AreEqual(0, _continuations.Count);
	}

	[TestMethod]
	public void TickFields_PartialFailureIsReportedWithoutRepeatingOrStarvingFollowingField()
	{
		AddField(1, () => throw new InvalidOperationException("partial growth"));
		AddField(2);
		_ticks.TickFields();
		CollectionAssert.AreEqual(new long[] { 1, 2 }, _advanced);
		_world.Verify(x => x.DebugMessage(It.Is<string>(m => m.Contains("field #1") &&
			m.Contains("partial growth"))), Times.Once);
		var report = new StringBuilder();
		_ticks.AppendReport(report);
		StringAssert.Contains(report.ToString(), "1 failures");
		Assert.AreEqual(0, _continuations.Count);
	}

	[TestMethod]
	public void TickForage_SingleSubscriptionSkipsReplacementsAndNewDepletionsUntilNextHour()
	{
		var first = AddRoom(1);
		var removed = AddRoom(2);
		var refilled = AddRoom(3);
		var replaced = AddRoom(4);
		var last = AddRoom(5);
		_ticks.TrackForage(first, () =>
		{
			_advanced.Add(1);
			_clock.Milliseconds += 20;
			_ticks.TrackForage(first, null);
		});
		foreach (var room in new[] { removed, refilled, replaced, last, last })
		{
			_ticks.TrackForage(room, () => _advanced.Add(room.Id));
		}
		_heartbeat.ManuallyFireHeartbeatHour();
		CollectionAssert.AreEqual(new long[] { 1 }, _advanced);
		_ticks.TrackForage(removed, null);
		_ticks.TrackForage(refilled, null);
		_ticks.TrackForage(refilled, () => _advanced.Add(30));
		_rooms.Remove(4);
		_ticks.TrackForage(AddRoom(4), () => _advanced.Add(40));
		_ticks.TrackForage(AddRoom(6), () => _advanced.Add(6));
		_continuations.Dequeue().Fire();
		CollectionAssert.AreEqual(new long[] { 1, 5 }, _advanced);
		_advanced.Clear();
		_heartbeat.ManuallyFireHeartbeatHour();
		CollectionAssert.AreEquivalent(new long[] { 30, 40, 5, 6 }, _advanced);
		Assert.AreEqual(0, _continuations.Count);
	}

	[TestMethod]
	public void Cancel_DisposedRegionalSweepDoesNotAdvancePendingOwners()
	{
		var sweep = new EcologySweep<long>(_world.Object, _clock, "Test", id =>
		{
			_advanced.Add(id);
			_clock.Milliseconds += 21;
			return true;
		}, id => id.ToString());
		sweep.Start([1, 2]);
		sweep.Start([1, 2]);
		sweep.Cancel();
		_continuations.Dequeue().Fire();
		CollectionAssert.AreEqual(new long[] { 1 }, _advanced);
		Assert.AreEqual(0, _continuations.Count);
	}
}
