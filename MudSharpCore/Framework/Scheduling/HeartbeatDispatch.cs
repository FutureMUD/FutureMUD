#nullable enable

namespace MudSharp.Framework.Scheduling;

internal readonly record struct HeartbeatGroup(HeartbeatManagerDelegate? Subscribers, string Cadence,
	bool SeparateAi = false);

/// <summary>Resume an automatic heartbeat between subscribers. Additional due seconds are counted,
/// so a slow tick never creates a queue of delegate snapshots or drops a simulation second.</summary>
internal sealed class HeartbeatDispatch(IFuturemud world, TimeProvider clock,
	Func<IEnumerable<HeartbeatGroup>> dueGroups, Action<HeartbeatManagerDelegate, string> invoke,
	AiHeartbeatQueue ai, Func<HeartbeatManagerDelegate, bool> isAi)
{
	internal const int MaximumCallbacks = 512;
	internal static readonly TimeSpan Budget = TimeSpan.FromMilliseconds(20);
	private readonly List<HeartbeatManagerDelegate?> _current = [];
	private IEnumerator<HeartbeatGroup>? _groups;
	private string _cadence = string.Empty;
	private int _next;
	private long _waiting;
	private long _continuations;
	private long _cancelled;

	internal void Tick()
	{
		_waiting++;
		if (_groups is null) RunSlice();
	}

	internal void Cancel(string cadence, HeartbeatManagerDelegate before, HeartbeatManagerDelegate removed)
	{
		if (_cadence != cadence || _next >= _current.Count) return;
		// The snapshot is a prefix of the live list. New subscriptions append, and a removal
		// detaches the last matching contiguous sequence, possibly spanning the cursor.
		var index = -1;
		var length = 1;
		if (removed.HasSingleTarget)
		{
			var i = 0;
			foreach (var callback in Delegate.EnumerateInvocationList(before))
			{
				if (callback == removed) index = i;
				i++;
			}
		}
		else
		{
			var all = before.GetInvocationList();
			var sequence = removed.GetInvocationList();
			length = sequence.Length;
			for (var i = all.Length - length; i >= 0; i--)
			{
				if (!all.AsSpan(i, length).SequenceEqual(sequence)) continue;
				index = i;
				break;
			}
		}

		if (index < 0 || index >= _current.Count) return;
		length = Math.Min(length, _current.Count - index);
		var consumed = Math.Clamp(_next - index, 0, length);
		_cancelled += length - consumed;
		_current.RemoveRange(index, length);
		_next -= consumed;
	}

	private bool NextGroup()
	{
		_current.Clear();
		_next = 0;
		while (_groups!.MoveNext())
		{
			var group = _groups.Current;
			_cadence = group.Cadence;
			foreach (var callback in Delegate.EnumerateInvocationList(group.Subscribers))
			{
				if (group.SeparateAi && isAi(callback))
				{
					ai.AwaitingSubscribers = true;
					ai.Enqueue(callback, group.Cadence);
					_current.Add(null); // Keep event positions aligned for cancellation.
				}
				else _current.Add(callback);
			}

			if (_current.Count > 0) return true;
		}

		return false;
	}

	private void RunSlice()
	{
		var start = clock.GetTimestamp();
		var count = 0;
		while (true)
		{
			if (_groups is null)
			{
				_waiting--;
				_groups = dueGroups().GetEnumerator();
			}

			if (_next == _current.Count && !NextGroup())
			{
				_groups.Dispose();
				_groups = null;
				ai.AwaitingSubscribers = false;
				ai.Dispatch();
				if (_waiting == 0) return;
				// Reserve the next tick before yielding so another due second cannot start a second cursor.
				_waiting--;
				_groups = dueGroups().GetEnumerator();
				if (clock.GetElapsedTime(start) >= Budget) break;
				continue;
			}

			var callback = _current[_next++];
			if (callback is null) continue;
			invoke(callback, _cadence);
			if (++count >= MaximumCallbacks || clock.GetElapsedTime(start) >= Budget) break;
		}

		_continuations++;
		world.Scheduler.AddSchedule(new Schedule(RunSlice, ScheduleType.System, TimeSpan.Zero,
			"Continue automatic heartbeat"));
	}

	internal void AppendReport(StringBuilder sb)
	{
		sb.AppendLine($"\tAutomatic heartbeat: {(_groups is null ? "idle" : _cadence)}, {_waiting:N0} waiting ticks. " +
		              $"Since startup: {_continuations:N0} continuations, {_cancelled:N0} cancelled subscribers.");
	}
}
