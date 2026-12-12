#nullable enable

using System;
using System.Collections.Generic;
using System.Text;

namespace MudSharp.Framework.Scheduling;

/// <summary>World-thread FIFO. A late tick reads current state once, without replaying missed intervals.</summary>
internal sealed class AiHeartbeatQueue(IFuturemud world, Action<HeartbeatManagerDelegate, string> invoke,
	TimeProvider clock)
{
	internal const int MaximumCallbacks = 32;
	internal static readonly TimeSpan MaximumElapsed = TimeSpan.FromMilliseconds(20);
	private readonly record struct Entry(HeartbeatManagerDelegate Callback, string Cadence);
	private readonly LinkedList<Entry> _pending = new();
	private readonly Dictionary<HeartbeatManagerDelegate, LinkedListNode<Entry>> _index = new();
	private bool _scheduled;
	private long _coalesced;
	private long _continuations;
	private long _cancelled;

	internal void Enqueue(HeartbeatManagerDelegate callback, string cadence)
	{
		if (_index.ContainsKey(callback))
		{
			_coalesced++;
			return;
		}

		_index.Add(callback, _pending.AddLast(new Entry(callback, cadence)));
	}

	internal void Cancel(HeartbeatManagerDelegate? callback)
	{
		if (_pending.Count == 0 || callback is null) return;

		foreach (var subscriber in Delegate.EnumerateInvocationList(callback))
		{
			if (_index.Remove(subscriber, out var node))
			{
				_pending.Remove(node);
				_cancelled++;
			}
		}
	}

	// A continuation from the previous tick can come due while a new subscriber snapshot
	// is suspended. Let that snapshot finish (including detachments) before running its AI.
	internal bool AwaitingSubscribers { get; set; }

	internal void Dispatch()
	{
		if (AwaitingSubscribers || _scheduled || _pending.Count == 0) return;

		var started = clock.GetTimestamp();
		var fired = 0;
		while (_pending.First is { Value: var entry })
		{
			_pending.RemoveFirst();
			_index.Remove(entry.Callback);
			invoke(entry.Callback, entry.Cadence);
			if (++fired >= MaximumCallbacks || clock.GetElapsedTime(started) >= MaximumElapsed) break;
		}

		if (_pending.Count == 0) return;

		_scheduled = true;
		_continuations++;
		world.Scheduler.AddSchedule(new Schedule(Resume, ScheduleType.System, TimeSpan.Zero,
			"Continue NPC and group AI heartbeats"));
	}

	private void Resume()
	{
		_scheduled = false;
		Dispatch();
	}

	internal void AppendReport(StringBuilder sb)
	{
		sb.AppendLine($"\tAI ticks pending: {_pending.Count:N0}. Since startup: {_continuations:N0} continuations, " +
		              $"{_coalesced:N0} coalesced, {_cancelled:N0} cancelled.");
	}
}
