#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Framework.Diagnostics;
using MudSharp.Framework.Save;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Intervals;
using MudSharp.TimeAndDate.Listeners;
using MudSharp.TimeAndDate.Time;
using ScheduleRow = MudSharp.Models.ProgSchedule;

namespace MudSharp.FutureProg;

public class ProgSchedule : SaveableItem, IProgSchedule
{
	private const string Ready = "Ready";
	private const string Running = "Running";

	private string _reference;
	private string? _state;
	private ITemporalListener? _listener;
	private bool _busy;
	private bool _retired;

	public ProgSchedule(MudDateTime reference, RecurringInterval interval, IFutureProg prog)
		: this(Insert(CreateRecord(reference, interval, prog)), prog.Gameworld)
	{
	}

	internal static ScheduleRow CreateRecord(MudDateTime reference, RecurringInterval interval, IFutureProg prog)
	{
		if (reference.Calendar is null || interval.IntervalAmount <= 0)
			throw new ArgumentException("A schedule needs a real date and a positive interval.");

		var due = interval.GetNextDateTime(reference);
		if (due <= reference.Calendar.CurrentDateTime)
			throw new InvalidOperationException("The interval did not advance to a future occurrence.");

		return new ScheduleRow
		{
			Name = $"Prog {prog.FunctionName} {interval.Describe(reference.Calendar)}",
			IntervalType = (int)interval.Type,
			IntervalModifier = interval.IntervalAmount,
			IntervalOther = interval.Modifier,
			IntervalOtherSecondary = interval.SecondaryModifier,
			IntervalFallback = (int)interval.OrdinalFallbackMode,
			ReferenceDate = due.GetDateTimeString(),
			ReferenceTime = string.Empty,
			ExecutionState = Ready,
			FutureProgId = prog.Id
		};
	}

	private static ScheduleRow Insert(ScheduleRow row)
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new FMDB();
		FMDB.Context.ProgSchedules.Add(row);
		FMDB.Context.SaveChanges();
		return row;
	}

	public ProgSchedule(ScheduleRow row, IFuturemud gameworld)
	{
		Gameworld = gameworld;
		_id = row.Id;
		_name = row.Name;
		Interval = new RecurringInterval
		{
			Type = (IntervalType)row.IntervalType,
			IntervalAmount = row.IntervalModifier,
			Modifier = row.IntervalOther,
			SecondaryModifier = row.IntervalOtherSecondary,
			OrdinalFallbackMode = (OrdinalFallbackMode)row.IntervalFallback
		};
		Prog = gameworld.FutureProgs.Get(row.FutureProgId);
		_reference = row.ReferenceDate;
		_state = row.ExecutionState;
		if (!MudDateTime.TryParseStored(_reference, gameworld, out var due, out _) ||
		    due.Calendar is null || Interval.IntervalAmount <= 0 || !Enum.IsDefined(Interval.Type))
		{
			NextReferenceTime = MudDateTime.Never;
			Pause("Invalid schedule");
			return;
		}

		NextReferenceTime = due;
		if (Prog is null)
		{
			Pause("Missing prog");
			return;
		}

		switch (_state)
		{
			case null:
			case Ready:
				if (due <= due.Calendar.CurrentDateTime)
					Pause(_state is null ? "Legacy due" : "Overdue");
				else
					Arm();
				break;
			case Running:
				Pause("Interrupted");
				break;
			case "Failed" or "TimeLimit" or "StepLimit":
				Pause(_state);
				break;
			default:
				Pause("Unknown state");
				break;
		}
	}

	public override string FrameworkItemType => "ProgSchedule";
	public RecurringInterval Interval { get; }
	public MudDateTime NextReferenceTime { get; private set; }
	public IFutureProg? Prog { get; }
	public string? ReviewReason { get; private set; }

	// Transitions are committed synchronously. A stale save must never advance or recreate a row.
	public override void Save() => Changed = false;

	private void Cancel()
	{
		var listener = _listener;
		_listener = null;
		listener?.CancelListener();
	}

	private void Pause(string reason, Exception? error = null)
	{
		Cancel();
		ReviewReason = reason;
		Gameworld.DebugMessage($"Prog schedule #{Id} ({Name}) paused for review at {_reference} ({reason}). " +
		                       (error is null ? "" : error.GetType().Name));
	}

	private void Arm()
	{
		// Own both stages. The general listener factory can invoke inline or hand off to an unowned child.
		var due = NextReferenceTime.GetByTimeZone(NextReferenceTime.Clock.PrimaryTimezone);
		var today = due.Calendar.CurrentDate;
		ITemporalListener? registration = null;
		void Wake(object[] _)
		{
			if (_retired || _busy || registration != _listener) return;
			Cancel();
			if (due > due.Calendar.CurrentDateTime)
				Arm();
			else
				ExecuteOccurrence();
		}

		if (due.Date.Equals(today))
		{
			registration = new TimeListener(due.Clock, due.Time.Seconds, due.Time.Minutes, due.Time.Hours, 1, Wake, []);
		}
		else
		{
			var midnight = MudTime.FromLocalTime(0, 0, 0, due.TimeZone, due.Clock);
			registration = new DateListener(new MudDateTime(due.Date, midnight, due.TimeZone), 1, Wake, [],
				$"Prog Schedule #{Id} {Name}");
		}

		_listener = registration;
		Gameworld.Add(registration);
		ReviewReason = null;
	}

	private void ExecuteOccurrence()
	{
		if (Prog is null) return;
		_busy = true;
		try
		{
			// Nothing in the prog can run until we have a durable claim for this exact occurrence.
			Store(Running, NextReferenceTime);
			ProgRunOutcome outcome;
			try
			{
				outcome = WorldProgCallback.RunGuarded(Gameworld, RuntimeProgCallback.Recurring, Prog, out _, []);
			}
			catch (Exception ex) when (ex is not OutOfMemoryException)
			{
				Gameworld.DebugMessage($"Prog schedule #{Id} threw {ex.GetType().Name}.");
				outcome = ProgRunOutcome.Failed;
			}

			if (_retired) return;
			if (outcome != ProgRunOutcome.Completed)
			{
				Store(outcome.ToString(), NextReferenceTime);
				Pause(outcome.ToString());
				return;
			}

			Advance();
		}
		catch (Exception ex) when (ex is not OutOfMemoryException)
		{
			if (!_retired) Pause("Unconfirmed", ex);
		}
		finally
		{
			_busy = false;
		}
	}

	public bool Acknowledge(ICharacter staff, string reason)
	{
		if (_retired || _busy || Prog is null || ReviewReason is null || NextReferenceTime.Calendar is null ||
		    _state is not (null or Ready or Running or "Failed" or "TimeLimit" or "StepLimit") ||
		    string.IsNullOrWhiteSpace(reason))
			return false;

		_busy = true;
		try
		{
			Advance(staff, reason);
			return !_retired;
		}
		catch (Exception ex) when (ex is not OutOfMemoryException)
		{
			if (!_retired) Pause("Unconfirmed", ex);
			return false;
		}
		finally
		{
			_busy = false;
		}
	}

	private void Advance(ICharacter? staff = null, string? reason = null)
	{
		if (Gameworld.SaveManager.Flushing)
			throw new InvalidOperationException("Cannot confirm a schedule during a save.");
		Gameworld.SaveManager.Flush();
		if (_retired) return;

		// Even if the clock has rolled back, never select the occurrence being reconciled.
		var next = Interval.GetNextDateTime(Interval.GetNextDateTimeAfter(NextReferenceTime));
		if (next <= NextReferenceTime || next <= next.Calendar.CurrentDateTime)
			throw new InvalidOperationException("The schedule did not advance.");
		Store(Ready, next, staff, reason);
		Arm();
	}

	private void Store(string state, MudDateTime due, ICharacter? staff = null, string? reason = null)
	{
		var reference = due.GetDateTimeString();
		WriteOccurrence(_reference, _state, reference, state, staff, reason);
		_state = state;
		_reference = reference;
		NextReferenceTime = due;
	}

	internal virtual void WriteOccurrence(string expectedDate, string? expectedState, string date,
		string state, ICharacter? staff, string? reason)
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new FMDB();
		var progId = Prog?.Id ?? throw new InvalidOperationException("Missing scheduled prog.");
		var db = FMDB.Context;
		using var transaction = staff is null ? null : db.Database.BeginTransaction();
		var count = db.ProgSchedules
			.Where(x => x.Id == Id && x.FutureProgId == progId && x.ReferenceDate == expectedDate &&
			            x.ExecutionState == expectedState)
			.ExecuteUpdate(set => set.SetProperty(x => x.ExecutionState, state).SetProperty(x => x.ReferenceDate, date));
		if (count != 1) throw new InvalidOperationException("Schedule changed or removed.");

		if (staff is null) return;
		db.AccountNotes.Add(new Models.AccountNote
		{
			AccountId = staff.Account.Id,
			CharacterId = staff.Id,
			AuthorId = staff.Account.Id,
			TimeStamp = DateTime.UtcNow,
			InGameTimeStamp = staff.Location.DateTime().GetDateTimeString(),
			Subject = $"[Schedule Recovery] Schedule #{Id}",
			Text = $"Prog #{progId} at {expectedDate} ({ReviewReason}) acknowledged without replay. Next {date}.\nReason: {reason}"
		});
		db.SaveChanges();
		transaction!.Commit();
	}

	public bool Delete()
	{
		if (_retired) return true;
		try
		{
			DeleteRecord();
		}
		catch (Exception ex) when (ex is not OutOfMemoryException)
		{
			Gameworld.DebugMessage($"Could not confirm removal of prog schedule #{Id} ({ex.GetType().Name}).");
			return false;
		}

		_retired = true;
		Cancel();
		SetNoSave(true);
		Gameworld.Destroy(this);
		return true;
	}

	internal virtual void DeleteRecord()
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new FMDB();
		FMDB.Context.ProgSchedules.Where(x => x.Id == Id).ExecuteDelete();
	}
}
