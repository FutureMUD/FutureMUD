#nullable enable

using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Intervals;
using MudSharp.TimeAndDate.Listeners;
using MudSharp.TimeAndDate.Time;
using ScheduleRow = MudSharp.Models.ProgSchedule;

namespace MudSharp_Unit_Tests;

public partial class MudDateTimeTests
{
	private sealed class CalendarSchedule : ProgSchedule
	{
		private readonly ScheduleRow _row;

		public CalendarSchedule(ScheduleRow row, IFuturemud world) : base(row, world)
		{
			_row = row;
		}

		public bool Removed { get; private set; }
		public bool RejectRemoval { get; set; }
		public string? RejectState { get; set; }
		public string? Note { get; private set; }
		public List<string> Writes { get; } = [];

		internal override void WriteOccurrence(string expectedDate, string? expectedState, string date,
			string state, ICharacter? staff, string? reason)
		{
			if (Removed || expectedDate != _row.ReferenceDate || expectedState != _row.ExecutionState || state == RejectState)
				throw new InvalidOperationException();
			Writes.Add(state);
			if (staff is not null) Note = reason;
			_row.ReferenceDate = date;
			_row.ExecutionState = state;
		}

		internal override void DeleteRecord()
		{
			if (RejectRemoval) throw new InvalidOperationException();
			Removed = true;
		}
	}

	private sealed class CalendarFixture : IDisposable
	{
		public Mock<IFuturemud> World { get; } = new();
		public Mock<IFutureProg> Prog { get; } = new();
		public Mock<ISaveManager> Saves { get; } = new();
		public List<ListenerBase> Listeners { get; } = [];
		public int Effects { get; private set; }
		public Action? OnRun { get; set; }
		public bool Guarded { get; private set; }

		public CalendarFixture()
		{
			World.SetupGet(x => x.Clocks).Returns(new All<IClock> { _testClock });
			World.SetupGet(x => x.Calendars).Returns(new All<ICalendar> { _testCalendar });
			World.SetupGet(x => x.SaveManager).Returns(Saves.Object);
			World.Setup(x => x.Add(It.IsAny<ITemporalListener>()))
				.Callback<ITemporalListener>(listener => Listeners.Add((ListenerBase)listener));
			Prog.SetupGet(x => x.Id).Returns(15);
			Prog.SetupGet(x => x.FunctionName).Returns("Bell");
			Prog.Setup(x => x.Execute(It.IsAny<object[]>())).Returns(() =>
			{
				Guarded = WorldProgCallback.IsActive;
				Effects++;
				OnRun?.Invoke();
				return null!;
			});
			World.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg> { Prog.Object });
		}

		public ScheduleRow Record(int seconds = 5)
		{
			var row = ProgSchedule.CreateRecord(_testCalendar.CurrentDateTime + MudTimeSpan.FromSeconds(seconds),
				new RecurringInterval { Type = IntervalType.Minutely, IntervalAmount = 1 }, Prog.Object);
			row.Id = 8;
			return row;
		}

		public void Dispose()
		{
			foreach (var listener in Listeners) listener.CancelListener();
		}
	}

	[TestMethod]
	[DataRow(0, 60)]
	[DataRow(-75, 45)]
	[DataRow(90, 90)]
	public void ProgSchedule_FirstStoredTimeIsFutureAndReloadDoesNotFire(int offset, int expected)
	{
		using var f = new CalendarFixture();
		var row = f.Record(offset);
		var due = _testCalendar.CurrentDateTime + MudTimeSpan.FromSeconds(expected);
		Assert.AreEqual(due.GetDateTimeString(), row.ReferenceDate);
		var schedule = new CalendarSchedule(row, f.World.Object);
		Assert.AreEqual(due, schedule.NextReferenceTime);
		Assert.AreEqual(0, f.Effects);
		Assert.AreEqual(1, f.Listeners.Count);
		Assert.IsNull(schedule.ReviewReason);
	}

	[TestMethod]
	public void ProgSchedule_ClaimsBeforeEffectsAndAdvancesOnceAfterFlush()
	{
		using var f = new CalendarFixture();
		var row = f.Record();
		var schedule = new CalendarSchedule(row, f.World.Object);
		var stale = f.Listeners[0].Payload;
		string? during = null, flushing = null;
		f.OnRun = () =>
		{
			during = row.ExecutionState;
			stale([]);
		};
		f.Saves.Setup(x => x.Flush()).Callback(() => flushing = row.ExecutionState);
		_testClock.CurrentTime.AddSeconds(5);
		Assert.IsTrue(f.Guarded);
		Assert.AreEqual("Running", during);
		Assert.AreEqual("Running", flushing);
		CollectionAssert.AreEqual(new[] { "Running", "Ready" }, schedule.Writes);
		Assert.AreEqual((_testCalendar.CurrentDateTime + MudTimeSpan.FromSeconds(60)).GetDateTimeString(), row.ReferenceDate);
		stale([]);
		Assert.AreEqual(1, f.Effects);
		Assert.AreEqual(2, f.Listeners.Count);
		f.Dispose();
		var reloaded = new CalendarSchedule(row, f.World.Object);
		Assert.IsNull(reloaded.ReviewReason);
		Assert.AreEqual(1, f.Effects);
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow("Ready")]
	[DataRow("Running")]
	[DataRow("StepLimit")]
	public void ProgSchedule_ReviewSkipsDisputedOccurrenceAndRemovalInvalidatesStaleCallback(string? state)
	{
		using var f = new CalendarFixture();
		var row = f.Record();
		row.ExecutionState = state;
		if (state != "Running") _testClock.CurrentTime.AddSeconds(65);
		var schedule = new CalendarSchedule(row, f.World.Object);
		Assert.IsNotNull(schedule.ReviewReason);
		Assert.AreEqual(0, f.Listeners.Count);
		var staff = Mock.Of<ICharacter>();
		Assert.IsFalse(schedule.Acknowledge(staff, " "));
		Assert.IsTrue(schedule.Acknowledge(staff, "Checked bell"));
		Assert.AreEqual("Checked bell", schedule.Note);
		Assert.AreEqual("Ready", row.ExecutionState);
		Assert.IsFalse(schedule.Acknowledge(staff, "Again"));
		Assert.AreEqual((_testCalendar.CurrentDateTime + MudTimeSpan.FromSeconds(state == "Running" ? 65 : 60))
			.GetDateTimeString(), row.ReferenceDate);
		var stale = f.Listeners[0].Payload;
		schedule.RejectRemoval = true;
		Assert.IsFalse(schedule.Delete());
		Assert.IsNotNull(f.Listeners[0].Payload);
		schedule.RejectRemoval = false;
		Assert.IsTrue(schedule.Delete());
		Assert.IsNull(f.Listeners[0].Payload);
		_testClock.CurrentTime.AddSeconds(state == "Running" ? 65 : 60);
		stale([]);
		schedule.Changed = true;
		schedule.Save();
		Assert.AreEqual(0, f.Effects);
		Assert.IsFalse(schedule.Changed);
		Assert.AreEqual(1, schedule.Writes.Count);
	}

	[TestMethod]
	public void ProgSchedule_CancelsSecondStageAfterMidnight()
	{
		using var f = new CalendarFixture();
		_testClock.CurrentTime.AddSeconds(86399);
		var row = f.Record(6);
		row.ExecutionState = null;
		var schedule = new CalendarSchedule(row, f.World.Object);
		Assert.IsInstanceOfType<DateListener>(f.Listeners[0]);
		_testClock.CurrentTime.AddSeconds(1);
		Assert.AreEqual(2, f.Listeners.Count);
		Assert.IsInstanceOfType<TimeListener>(f.Listeners[1]);
		Assert.IsTrue(schedule.Delete());
		Assert.IsNull(f.Listeners[1].Payload);
		_testClock.CurrentTime.AddSeconds(5);
		Assert.AreEqual(0, f.Effects);
	}

	[TestMethod]
	public void ProgSchedule_RemovalDuringExecutionPreventsRearm()
	{
		using var f = new CalendarFixture();
		var row = f.Record();
		var schedule = new CalendarSchedule(row, f.World.Object);
		f.OnRun = () => schedule.Delete();
		_testClock.CurrentTime.AddSeconds(5);
		_testClock.CurrentTime.AddSeconds(60);
		Assert.IsTrue(schedule.Removed);
		Assert.AreEqual(1, f.Effects);
		Assert.AreEqual(1, f.Listeners.Count);
		CollectionAssert.AreEqual(new[] { "Running" }, schedule.Writes);
	}

	[TestMethod]
	[DataRow("Running", 0, "Ready")]
	[DataRow("Ready", 1, "Running")]
	[DataRow("throw", 1, "Failed")]
	[DataRow("limit", 1, "StepLimit")]
	public void ProgSchedule_FailureDisarmsAndRestartNeverReplays(string fault, int effects, string persisted)
	{
		using var f = new CalendarFixture();
		var row = f.Record();
		var schedule = new CalendarSchedule(row, f.World.Object) { RejectState = fault };
		f.OnRun = () =>
		{
			if (fault == "throw") throw new InvalidOperationException();
			if (fault == "limit")
				for (var i = 0; i <= WorldProgCallback.MaximumSteps; i++) WorldProgCallback.Checkpoint();
		};
		_testClock.CurrentTime.AddSeconds(5);
		Assert.IsNotNull(schedule.ReviewReason);
		Assert.AreEqual(persisted, row.ExecutionState);
		Assert.IsNull(f.Listeners[0].Payload);
		for (var restart = 0; restart < 2; restart++)
		{
			var loaded = new CalendarSchedule(row, f.World.Object);
			Assert.IsNotNull(loaded.ReviewReason);
			_testClock.CurrentTime.AddSeconds(60);
		}
		Assert.AreEqual(1, f.Listeners.Count);
		Assert.AreEqual(effects, f.Effects);
	}

	[TestMethod]
	public void ProgSchedule_StoredLocalTimeFiresOnceAtTheEquivalentPrimaryInstant()
	{
		using var f = new CalendarFixture();
		var row = f.Record();
		var local = (_testCalendar.CurrentDateTime + MudTimeSpan.FromSeconds(5)).GetByTimeZone(_cstTimezone);
		row.ReferenceDate = local.GetDateTimeString();
		var schedule = new CalendarSchedule(row, f.World.Object);
		_testClock.CurrentTime.AddSeconds(4);
		Assert.AreEqual(0, f.Effects);
		_testClock.CurrentTime.AddSeconds(1);
		Assert.AreEqual(1, f.Effects);
		Assert.AreEqual(_cstTimezone, schedule.NextReferenceTime.TimeZone);
		Assert.AreEqual((local + MudTimeSpan.FromSeconds(60)).GetDateTimeString(), row.ReferenceDate);
	}

	[TestMethod]
	public void ProgSchedule_MissingProgIsVisibleAndRemovable()
	{
		using var f = new CalendarFixture();
		var row = f.Record();
		row.FutureProgId++;
		var schedule = new CalendarSchedule(row, f.World.Object);
		Assert.IsNotNull(schedule.ReviewReason);
		Assert.IsFalse(schedule.Acknowledge(Mock.Of<ICharacter>(), "Reviewed"));
		Assert.AreEqual(0, f.Listeners.Count);
		Assert.IsTrue(schedule.Delete());
	}

	[TestMethod]
	[DataRow("Never")]
	[DataRow("bad-date")]
	public void ProgSchedule_InvalidReferenceCanOnlyBeRemoved(string reference)
	{
		using var f = new CalendarFixture();
		var row = f.Record();
		row.ReferenceDate = reference;
		var schedule = new CalendarSchedule(row, f.World.Object);
		Assert.IsNotNull(schedule.ReviewReason);
		Assert.IsFalse(schedule.Acknowledge(Mock.Of<ICharacter>(), "Reviewed"));
		Assert.IsTrue(schedule.Delete());
		Assert.AreEqual(0, f.Listeners.Count);
	}
}
