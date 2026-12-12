#nullable enable

using System.Diagnostics;

namespace MudSharp.Framework.Diagnostics;

/// <summary>One synchronous stage. Leaving without completion records the failed attempt.</summary>
internal sealed class PersistenceTimer : IDisposable
{
	private readonly IRuntimePerformanceMonitor _monitor;
	private readonly RuntimePersistenceStage _stage;
	private readonly long _started;
	private readonly long _allocated;
	private readonly long _items;
	private bool _recorded;

	private PersistenceTimer(IRuntimePerformanceMonitor monitor, RuntimePersistenceStage stage, long items)
	{
		_monitor = monitor;
		_stage = stage;
		_items = items;
		_allocated = GC.GetAllocatedBytesForCurrentThread();
		_started = Stopwatch.GetTimestamp();
	}

	public static PersistenceTimer? Start(IRuntimePerformanceMonitor? monitor, RuntimePersistenceStage stage,
		long items = 0) => monitor?.Enabled == true ? new PersistenceTimer(monitor, stage, items) : null;

	public void Complete(long? items = null) => Record(items ?? _items, true);
	public void Dispose() => Record(_items, false);

	private void Record(long items, bool succeeded)
	{
		if (_recorded) return;
		_recorded = true;
		_monitor.RecordPersistenceStage(_stage, Stopwatch.GetTimestamp() - _started,
			GC.GetAllocatedBytesForCurrentThread() - _allocated, items, succeeded);
	}
}
