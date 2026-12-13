namespace MudSharp.Framework.Scheduling;

/// <summary>
/// Stable min-heap. The optional reference index is for queues with unique schedule instances
/// and frequent cancellation. Ordinary schedules can still enqueue the same instance twice.
/// </summary>
internal sealed class StableScheduleHeap<TSchedule> where TSchedule : class
{
	private readonly List<Entry> _entries = [];
	private readonly Dictionary<TSchedule, int> _positions;
	private long _nextSequence;

	public StableScheduleHeap(bool indexed = false)
	{
		if (indexed) _positions = new(ReferenceEqualityComparer.Instance);
	}

	public int Count => _entries.Count;

	public void Add(DateTime triggerUtc, TSchedule schedule)
	{
		_positions?.Add(schedule, _entries.Count);
		_entries.Add(new Entry(triggerUtc, _nextSequence++, schedule));
		SiftUp(_entries.Count - 1);
	}

	public bool TryPeek(out Entry entry)
	{
		if (_entries.Count == 0)
		{
			entry = default;
			return false;
		}

		entry = _entries[0];
		return true;
	}

	public bool TryDequeue(out Entry entry)
	{
		if (!TryPeek(out entry))
		{
			return false;
		}

		RemoveAt(0);
		return true;
	}

	public bool Remove(TSchedule schedule)
	{
		if (_positions is null) throw new InvalidOperationException("Single removal requires an indexed heap.");
		if (!_positions.TryGetValue(schedule, out var index)) return false;
		RemoveAt(index);
		return true;
	}

	private void RemoveAt(int index)
	{
		_positions?.Remove(_entries[index].Schedule);
		var last = _entries[^1];
		_entries.RemoveAt(_entries.Count - 1);
		if (index == _entries.Count) return;

		_entries[index] = last;
		if (_positions is not null) _positions[last.Schedule] = index;
		if (index > 0 && Compare(last, _entries[(index - 1) / 2]) < 0) SiftUp(index);
		else SiftDown(index);
	}

	public TSchedule Find(Func<TSchedule, bool> predicate)
	{
		Entry? earliest = null;
		foreach (var entry in _entries)
		{
			if (predicate(entry.Schedule) &&
			    (earliest is null || Compare(entry, earliest.Value) < 0))
			{
				earliest = entry;
			}
		}

		return earliest?.Schedule;
	}

	public bool Any(Func<TSchedule, bool> predicate)
	{
		return Find(predicate) is not null;
	}

	public int RemoveAll(Func<TSchedule, bool> predicate)
	{
		var writeIndex = 0;
		var removed = 0;
		for (var readIndex = 0; readIndex < _entries.Count; readIndex++)
		{
			var entry = _entries[readIndex];
			if (predicate(entry.Schedule))
			{
				removed++;
				continue;
			}

			if (writeIndex != readIndex)
			{
				_entries[writeIndex] = entry;
			}

			writeIndex++;
		}

		if (removed == 0)
		{
			return 0;
		}

		_entries.RemoveRange(writeIndex, removed);
		if (_positions is not null)
		{
			_positions.Clear();
			for (var i = 0; i < writeIndex; i++) _positions.Add(_entries[i].Schedule, i);
		}
		Heapify();
		return removed;
	}

	public int UpdateAll(Func<TSchedule, bool> predicate, Action<TSchedule> update,
		Func<TSchedule, DateTime> triggerSelector)
	{
		var updated = 0;
		for (var index = 0; index < _entries.Count; index++)
		{
			var entry = _entries[index];
			if (!predicate(entry.Schedule))
			{
				continue;
			}

			update(entry.Schedule);
			_entries[index] = entry with { TriggerUtc = triggerSelector(entry.Schedule) };
			updated++;
		}

		if (updated > 0)
		{
			Heapify();
		}

		return updated;
	}

	public IReadOnlyList<Entry> SnapshotOrdered()
	{
		return _entries
			.OrderBy(x => x.TriggerUtc)
			.ThenBy(x => x.Sequence)
			.ToList();
	}

	private void Heapify()
	{
		for (var i = (_entries.Count / 2) - 1; i >= 0; i--)
		{
			SiftDown(i);
		}
	}

	private void Swap(int a, int b)
	{
		(_entries[a], _entries[b]) = (_entries[b], _entries[a]);
		if (_positions is null) return;
		_positions[_entries[a].Schedule] = a;
		_positions[_entries[b].Schedule] = b;
	}

	private void SiftUp(int index)
	{
		while (index > 0)
		{
			var parent = (index - 1) / 2;
			if (Compare(_entries[parent], _entries[index]) <= 0)
			{
				return;
			}

			Swap(parent, index);
			index = parent;
		}
	}

	private void SiftDown(int index)
	{
		while (true)
		{
			var left = (index * 2) + 1;
			if (left >= _entries.Count)
			{
				return;
			}

			var right = left + 1;
			var smallest = right < _entries.Count && Compare(_entries[right], _entries[left]) < 0 ? right : left;
			if (Compare(_entries[index], _entries[smallest]) <= 0)
			{
				return;
			}

			Swap(index, smallest);
			index = smallest;
		}
	}

	private static int Compare(Entry left, Entry right)
	{
		var triggerComparison = DateTime.Compare(left.TriggerUtc, right.TriggerUtc);
		return triggerComparison != 0 ? triggerComparison : left.Sequence.CompareTo(right.Sequence);
	}

	internal readonly record struct Entry(DateTime TriggerUtc, long Sequence, TSchedule Schedule);
}
