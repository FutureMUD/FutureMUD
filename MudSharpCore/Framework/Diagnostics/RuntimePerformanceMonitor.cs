using System.Diagnostics;
using System.Numerics;
using System.Reflection;
using System.Text;
using MudSharp.Framework.Diagnostics;

namespace MudSharp.Framework.Diagnostics;

public sealed class RuntimePerformanceMonitor : IRuntimePerformanceMonitor
{
	private const int HistogramBucketCount = 32;
	private const int MaximumCallbackKinds = 32;
	private readonly Dictionary<RuntimeLoopPhase, TimingStatistics> _loopPhases = [];
	private readonly Dictionary<RuntimeSchedulerKind, SchedulerStatistics> _schedulers = [];
	private readonly Dictionary<HeartbeatCallbackKey, TimingStatistics> _heartbeatCallbacks = [];
	private readonly TimingStatistics _otherHeartbeatCallbacks = new();
	private readonly Dictionary<RuntimePersistenceStage, PersistenceStatistics> _persistence = [];
	private readonly Dictionary<Type, TimingStatistics> _saveOwners = [];
	private readonly TimingStatistics _otherSaveOwners = new();
	private readonly Dictionary<Type, TimingStatistics> _effectExpiries = [];
	private readonly TimingStatistics _otherEffectExpiries = new();
	private const int MaximumProgCallbacks = 64;
	private readonly ProgTimings _guarded = new();
	private readonly ProgTimings _general = new();
	private readonly Process _process = Process.GetCurrentProcess();
	private readonly IRuntimeNetworkPerformanceSource _networkPerformanceSource;
	private TimeSpan _startProcessorTime;
	private long _startAllocatedBytes;
	private readonly int[] _startCollections = new int[GC.MaxGeneration + 1];
	private long _sessionStartTimestamp = Stopwatch.GetTimestamp();
	private long _loopCount;
	private long _loopOverruns;
	private long _totalLoopTicks;
	private long _maximumLoopTicks;
	private long _totalLoopAllocatedBytes;

	public RuntimePerformanceMonitor(IRuntimeNetworkPerformanceSource networkPerformanceSource = null)
	{
		_networkPerformanceSource = networkPerformanceSource;
	}

	public bool Enabled { get; private set; }

	public void Enable()
	{
		Reset();
		Enabled = true;
	}

	public void Disable()
	{
		Enabled = false;
	}

	public void Reset()
	{
		_loopPhases.Clear();
		_schedulers.Clear();
		_heartbeatCallbacks.Clear();
		_otherHeartbeatCallbacks.Clear();
		_persistence.Clear();
		_saveOwners.Clear();
		_otherSaveOwners.Clear();
		_effectExpiries.Clear();
		_otherEffectExpiries.Clear();
		_guarded.Clear();
		_general.Clear();
		_loopCount = 0;
		_loopOverruns = 0;
		_totalLoopTicks = 0;
		_maximumLoopTicks = 0;
		_totalLoopAllocatedBytes = 0;
		_networkPerformanceSource?.ResetNetworkPerformanceCounters();
		_sessionStartTimestamp = Stopwatch.GetTimestamp();
		_startProcessorTime = _process.TotalProcessorTime;
		_startAllocatedBytes = GC.GetTotalAllocatedBytes(false);
		for (var i = 0; i <= GC.MaxGeneration; i++)
		{
			_startCollections[i] = GC.CollectionCount(i);
		}
	}

	public void RecordLoopPhase(RuntimeLoopPhase phase, long elapsedStopwatchTicks, long allocatedBytes)
	{
		if (!Enabled)
		{
			return;
		}

		if (!_loopPhases.TryGetValue(phase, out var statistics))
		{
			_loopPhases[phase] = statistics = new TimingStatistics();
		}

		statistics.Record(elapsedStopwatchTicks, allocatedBytes);
	}

	public void RecordLoopIteration(long elapsedStopwatchTicks, long allocatedBytes, bool overrun)
	{
		if (!Enabled)
		{
			return;
		}

		_loopCount++;
		_totalLoopTicks += elapsedStopwatchTicks;
		_maximumLoopTicks = Math.Max(_maximumLoopTicks, elapsedStopwatchTicks);
		_totalLoopAllocatedBytes += Math.Max(0, allocatedBytes);
		if (overrun)
		{
			_loopOverruns++;
		}
	}

	public void RecordSchedulerCheck(RuntimeSchedulerKind kind, int queueLength, int fired, int overdue,
		long elapsedStopwatchTicks, bool deferredDueWork = false)
	{
		if (!Enabled)
		{
			return;
		}

		if (!_schedulers.TryGetValue(kind, out var statistics))
		{
			_schedulers[kind] = statistics = new SchedulerStatistics();
		}

		statistics.QueueLength = queueLength;
		statistics.Fired += fired;
		statistics.Overdue += overdue;
		if (deferredDueWork)
		{
			statistics.ChecksWithDeferredWork++;
		}
		statistics.Timing.Record(elapsedStopwatchTicks, 0);
	}

	public void RecordHeartbeatCallback(string cadence, Delegate callback, long elapsedStopwatchTicks)
	{
		if (!Enabled)
		{
			return;
		}

		RecordCallback(_heartbeatCallbacks, _otherHeartbeatCallbacks,
			new HeartbeatCallbackKey(cadence, callback.Method), elapsedStopwatchTicks);
	}

	public void RecordPersistenceStage(RuntimePersistenceStage stage, long elapsedStopwatchTicks,
		long allocatedBytes, long items, bool succeeded)
	{
		if (!Enabled || !Enum.IsDefined(stage)) return;
		if (!_persistence.TryGetValue(stage, out var sample))
			_persistence.Add(stage, sample = new PersistenceStatistics());

		if (sample.Timing.Count == 0 || elapsedStopwatchTicks > sample.Timing.MaximumTicks)
			sample.ItemsAtMaximum = items;
		sample.Items += items;
		if (!succeeded) sample.Failures++;
		sample.Timing.Record(elapsedStopwatchTicks, allocatedBytes);
	}

	public void RecordSaveOwner(Type ownerType, long elapsedStopwatchTicks, long allocatedBytes)
	{
		if (Enabled) RecordCallback(_saveOwners, _otherSaveOwners, ownerType, elapsedStopwatchTicks, allocatedBytes);
	}

	public void RecordEffectExpiry(Type effectType, long elapsedStopwatchTicks)
	{
		if (Enabled) RecordCallback(_effectExpiries, _otherEffectExpiries, effectType, elapsedStopwatchTicks);
	}

	private static void RecordCallback<TKey>(Dictionary<TKey, TimingStatistics> samples,
		TimingStatistics other, TKey key, long ticks, long allocatedBytes = 0) where TKey : notnull
	{
		if (!samples.TryGetValue(key, out var timing))
		{
			if (samples.Count < MaximumCallbackKinds)
			{
				timing = new TimingStatistics();
			}
			else
			{
				// A late slow callback must not disappear behind the first 32 registrations.
				var fastest = samples.MinBy(x => x.Value.MaximumTicks);
				if (ticks <= fastest.Value.MaximumTicks)
				{
					other.Record(ticks, allocatedBytes);
					return;
				}

				samples.Remove(fastest.Key);
				timing = fastest.Value;
				other.Merge(timing);
				timing.Clear();
			}

			samples.Add(key, timing);
		}

		timing.Record(ticks, allocatedBytes);
	}

	public void RecordProgCallback(RuntimeProgCallback kind, long progId, long elapsedStopwatchTicks, bool succeeded,
		bool budgetExceeded)
	{
		if (!Enabled)
		{
			return;
		}

		var timings = kind == RuntimeProgCallback.General ? _general : _guarded;
		timings.Record((kind, progId), elapsedStopwatchTicks, succeeded, budgetExceeded);
	}

	public void AppendReport(StringBuilder sb, IFormatProvider formatProvider)
	{
		var elapsed = ToTimeSpan(Stopwatch.GetTimestamp() - _sessionStartTimestamp);
		var allocated = GC.GetTotalAllocatedBytes(false) - _startAllocatedBytes;
		var processor = _process.TotalProcessorTime - _startProcessorTime;

		sb.AppendLine($"Runtime performance monitoring is {(Enabled ? "enabled" : "disabled")}.");
		sb.AppendLine($"Session: {elapsed:hh\\:mm\\:ss} | Loops: {_loopCount:N0} | Overruns: {_loopOverruns:N0}");
		sb.AppendLine($"Process CPU: {processor.TotalSeconds.ToString("N2", formatProvider)}s | Working set: {_process.WorkingSet64.ToString("N0", formatProvider)} bytes | Managed heap: {GC.GetTotalMemory(false).ToString("N0", formatProvider)} bytes");
		sb.AppendLine($"Allocated: {allocated.ToString("N0", formatProvider)} bytes | GC: {string.Join(", ", Enumerable.Range(0, GC.MaxGeneration + 1).Select(x => $"Gen{x} +{GC.CollectionCount(x) - _startCollections[x]:N0}"))}");

		if (_loopCount > 0)
		{
			sb.AppendLine($"Game loop: avg {FormatTicks(_totalLoopTicks / _loopCount, formatProvider)}, max {FormatTicks(_maximumLoopTicks, formatProvider)}, main-thread alloc {_totalLoopAllocatedBytes:N0} bytes");
		}

		if (_loopPhases.Count > 0)
		{
			sb.AppendLine("Loop phases:");
			foreach (var (phase, statistics) in _loopPhases.OrderBy(x => x.Key))
			{
				sb.AppendLine($"\t{phase}: {statistics.Describe(formatProvider)}");
			}
		}

		if (_schedulers.Count > 0)
		{
			sb.AppendLine("Schedulers:");
			foreach (var (kind, statistics) in _schedulers.OrderBy(x => x.Key))
			{
				sb.AppendLine($"\t{kind}: queued {statistics.QueueLength:N0}, fired {statistics.Fired:N0}, overdue {statistics.Overdue:N0}, passes deferring due work {statistics.ChecksWithDeferredWork:N0}, {statistics.Timing.Describe(formatProvider)}");
			}
		}

		if (_persistence.Count > 0)
		{
			sb.AppendLine("Synchronous persistence (nested timings overlap):");
			foreach (var (stage, sample) in _persistence.OrderBy(x => x.Key))
			{
				sb.AppendLine($"\t{stage}: {sample.Timing.Describe(formatProvider)}, " +
					$"items {sample.Items.ToString("N0", formatProvider)}, " +
					$"at max {sample.ItemsAtMaximum.ToString("N0", formatProvider)}, " +
					$"failures {sample.Failures.ToString("N0", formatProvider)}");
			}
		}

		AppendCallbacks(sb, formatProvider, "save owners", _saveOwners, _otherSaveOwners,
			type => type.FullName ?? type.Name);
		AppendCallbacks(sb, formatProvider, "heartbeat callbacks", _heartbeatCallbacks, _otherHeartbeatCallbacks,
			key => key.Describe());
		AppendCallbacks(sb, formatProvider, "effect expiries", _effectExpiries, _otherEffectExpiries,
			type => type.FullName ?? type.Name);

		_guarded.Append(sb, formatProvider, "authored prog callbacks");
		_general.Append(sb, formatProvider, "ordinary prog executions");

		if (_networkPerformanceSource is not null)
		{
			var network = _networkPerformanceSource.GetNetworkPerformanceSnapshot();
			sb.AppendLine("Network transport:");
			sb.AppendLine($"\tConnections: accepted {network.AcceptedConnections:N0}, flood-rejected {network.FloodRejectedConnections:N0}, active {network.ActiveConnections:N0}, slow-client disconnects {network.SlowClientDisconnects:N0}");
			sb.AppendLine($"\tInput: {network.BytesReceived:N0} bytes in {network.ReadOperations:N0} reads, queue high-water {network.InputQueueHighWatermark:N0} commands");
			sb.AppendLine($"\tOutput: {network.BytesSent:N0} bytes in {network.WriteOperations:N0} writes, queue high-water {network.OutputQueueHighWatermarkBytes:N0} bytes");
			sb.AppendLine($"\tErrors: accept {network.AcceptErrors:N0}, read {network.ReadErrors:N0}, write {network.WriteErrors:N0}");
		}
	}

	private static TimeSpan ToTimeSpan(long ticks)
	{
		return TimeSpan.FromSeconds((double)ticks / Stopwatch.Frequency);
	}

	private static string FormatTicks(long ticks, IFormatProvider formatProvider)
	{
		return ToTimeSpan(ticks).TotalMilliseconds.ToString("N3", formatProvider) + "ms";
	}

	private static void AppendCallbacks<TKey>(StringBuilder sb, IFormatProvider formatProvider, string label,
		Dictionary<TKey, TimingStatistics> samples, TimingStatistics other, Func<TKey, string> describe)
		where TKey : notnull
	{
		if (samples.Count == 0) return;
		sb.AppendLine($"Slowest {label}:");
		foreach (var (key, timing) in samples.OrderByDescending(x => x.Value.MaximumTicks)
			         .ThenByDescending(x => x.Value.TotalTicks).Take(10))
		{
			sb.AppendLine($"\t{describe(key)}: {timing.Describe(formatProvider)}");
		}

		if (other.Count > 0) sb.AppendLine($"\tOther {label}: {other.Describe(formatProvider)}");
	}

	// Ordinary executions can happen outside the world loop. Keep their timings independent
	// so high-volume general traffic cannot evict guarded callbacks or race a report/reset.
	private sealed class ProgTimings
	{
		private readonly Dictionary<(RuntimeProgCallback Kind, long Id), ProgCallbackStatistics> _samples = [];
		private readonly ProgCallbackStatistics _other = new();

		public void Clear()
		{
			lock (_samples)
			{
				_samples.Clear();
				_other.Clear();
			}
		}

		public void Record((RuntimeProgCallback Kind, long Id) key, long ticks, bool succeeded, bool exceeded)
		{
			lock (_samples)
			{
				if (!_samples.TryGetValue(key, out var stats))
				{
					if (_samples.Count < MaximumProgCallbacks)
					{
						_samples.Add(key, stats = new ProgCallbackStatistics());
					}
					else
					{
						var fastest = _samples.MinBy(x => x.Value.Timing.MaximumTicks);
						stats = _other;
						if (ticks > fastest.Value.Timing.MaximumTicks)
						{
							_samples.Remove(fastest.Key);
							stats = fastest.Value;
							_other.Timing.Merge(stats.Timing);
							_other.Failures += stats.Failures;
							_other.BudgetExceeded += stats.BudgetExceeded;
							stats.Clear();
							_samples.Add(key, stats);
						}
					}
				}

				stats.Timing.Record(ticks, 0);
				if (!succeeded) stats.Failures++;
				if (exceeded) stats.BudgetExceeded++;
			}
		}

		public void Append(StringBuilder sb, IFormatProvider formatProvider, string label)
		{
			lock (_samples)
			{
				if (_samples.Count == 0) return;
				sb.AppendLine($"Slowest {label}:");
				var progs = _samples
					.OrderByDescending(x => x.Value.Timing.MaximumTicks)
					.ThenByDescending(x => x.Value.Timing.TotalTicks)
					.Take(10)
					.Select(x => ($"{x.Key.Kind.DescribeEnum()} prog #{x.Key.Id.ToString("N0", formatProvider)}", x.Value));
				foreach (var (name, stats) in progs.Append(($"Other {label}", _other)))
				{
					if (stats.Timing.Count == 0) continue;
					sb.AppendLine($"\t{name}: {stats.Timing.Describe(formatProvider)}, failures {stats.Failures.ToString("N0", formatProvider)}, budget exceeded {stats.BudgetExceeded.ToString("N0", formatProvider)}");
				}
			}
		}
	}

	private sealed class ProgCallbackStatistics
	{
		public TimingStatistics Timing { get; } = new();
		public long Failures { get; set; }
		public long BudgetExceeded { get; set; }

		public void Clear()
		{
			Timing.Clear();
			Failures = 0;
			BudgetExceeded = 0;
		}
	}

	private sealed class PersistenceStatistics
	{
		public TimingStatistics Timing { get; } = new();
		public long Items { get; set; }
		public long ItemsAtMaximum { get; set; }
		public long Failures { get; set; }
	}

	private sealed class SchedulerStatistics
	{
		public int QueueLength { get; set; }
		public long Fired { get; set; }
		public long Overdue { get; set; }
		public long ChecksWithDeferredWork { get; set; }
		public TimingStatistics Timing { get; } = new();
	}

	private sealed class TimingStatistics
	{
		private readonly long[] _histogram = new long[HistogramBucketCount];
		public long Count { get; private set; }
		public long TotalTicks { get; private set; }
		public long MaximumTicks { get; private set; }
		public long AllocatedBytes { get; private set; }

		public void Clear()
		{
			Array.Clear(_histogram);
			Count = 0;
			TotalTicks = 0;
			MaximumTicks = 0;
			AllocatedBytes = 0;
		}

		public void Merge(TimingStatistics other)
		{
			Count += other.Count;
			TotalTicks += other.TotalTicks;
			MaximumTicks = Math.Max(MaximumTicks, other.MaximumTicks);
			AllocatedBytes += other.AllocatedBytes;
			for (var i = 0; i < _histogram.Length; i++) _histogram[i] += other._histogram[i];
		}

		public void Record(long ticks, long allocatedBytes)
		{
			Count++;
			TotalTicks += ticks;
			MaximumTicks = Math.Max(MaximumTicks, ticks);
			AllocatedBytes += Math.Max(0, allocatedBytes);
			_histogram[BucketFor(ticks)]++;
		}

		public string Describe(IFormatProvider formatProvider)
		{
			if (Count == 0)
			{
				return "no samples";
			}

			return $"count {Count.ToString("N0", formatProvider)}, avg {FormatTicks(TotalTicks / Count, formatProvider)}, p95 {FormatTicks(ApproximatePercentile(0.95), formatProvider)}, max {FormatTicks(MaximumTicks, formatProvider)}, alloc {AllocatedBytes.ToString("N0", formatProvider)} bytes";
		}

		private long ApproximatePercentile(double percentile)
		{
			var target = (long)Math.Ceiling(Count * percentile);
			var total = 0L;
			for (var i = 0; i < _histogram.Length; i++)
			{
				total += _histogram[i];
				if (total >= target)
				{
					return i == 0 ? 1L : 1L << Math.Min(62, i + 1);
				}
			}

			return MaximumTicks;
		}

		private static int BucketFor(long ticks)
		{
			if (ticks <= 1)
			{
				return 0;
			}

			return Math.Min(HistogramBucketCount - 1, BitOperations.Log2((ulong)ticks));
		}
	}

	private readonly record struct HeartbeatCallbackKey(string Cadence, MethodInfo Method)
	{
		public string Describe()
		{
			return $"{Cadence}: {Method.DeclaringType?.FullName ?? "<unknown>"}.{Method.Name}";
		}
	}
}
