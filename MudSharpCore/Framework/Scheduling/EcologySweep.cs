#nullable enable

namespace MudSharp.Framework.Scheduling;

/// <summary>One world-thread cursor per online cadence. Never suspend inside an owner's mutation.</summary>
internal sealed class EcologySweep<T>(IFuturemud world, TimeProvider clock, string name,
	Func<T, bool> advance, Func<T, string> describe)
{
	internal const int MaximumOwners = 16;
	private static readonly TimeSpan Budget = TimeSpan.FromMilliseconds(20);
	// A zero delay can run many slices in one scheduler pass and dirty an entire world before the next save.
	private static readonly TimeSpan Delay = TimeSpan.FromMilliseconds(100);
	private T[] _owners = [];
	private T[]? _deferred;
	private int _next;
	private long _processed;
	private long _skipped;
	private long _failures;
	private long _continuations;
	private long _coalesced;

	internal void Start(T[] owners)
	{
		if (owners.Length == 0) return;
		if (_owners.Length > 0)
		{
			if (_deferred is not null) _coalesced++;
			_deferred = owners;
			return;
		}

		_owners = owners;
		RunSlice();
	}

	internal void Cancel()
	{
		_owners = [];
		_deferred = null;
		_next = 0;
	}

	private void RunSlice()
	{
		var start = clock.GetTimestamp();
		var end = Math.Min(_next + MaximumOwners, _owners.Length);
		while (_next < end)
		{
			var owner = _owners[_next++];
			try
			{
				if (advance(owner)) _processed++;
				else _skipped++;
			}
			catch (Exception error) when (error is not OutOfMemoryException)
			{
				// Native work may have partially applied. Never retry this owner within its sweep.
				_failures++;
				world.DebugMessage($"{name} failed for {describe(owner)}. {error.GetType().Name}: {error.Message}");
			}

			if (clock.GetElapsedTime(start) >= Budget) break;
		}

		if (_next >= _owners.Length)
		{
			_owners = _deferred ?? [];
			_deferred = null;
			_next = 0;
		}

		if (_owners.Length == 0) return;
		_continuations++;
		world.Scheduler.AddSchedule(new Schedule(RunSlice, ScheduleType.System, Delay, $"Continue {name}"));
	}

	internal void AppendReport(StringBuilder sb)
	{
		sb.AppendLine($"\t{name} pending: {_owners.Length - _next + (_deferred?.Length ?? 0):N0}. " +
		              $"Since startup: {_processed:N0} processed, {_skipped:N0} skipped, {_failures:N0} failures, " +
		              $"{_continuations:N0} continuations, {_coalesced:N0} coalesced.");
	}
}
