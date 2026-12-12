using System;
using System.Text;

namespace MudSharp.Framework.Diagnostics;

public enum RuntimeLoopPhase
{
	Network,
	PendingCommands,
	IdlerWarnings,
	Clocks,
	Scheduler,
	EffectScheduler,
	LogFlush,
	DeadConnections,
	Discord,
	SaveFlush,
	Pathfinding,
	LazyLoad
}

public readonly record struct RuntimeNetworkPerformanceSnapshot(
	long AcceptedConnections,
	long FloodRejectedConnections,
	long ActiveConnections,
	long BytesReceived,
	long BytesSent,
	long ReadOperations,
	long WriteOperations,
	long InputQueueHighWatermark,
	long OutputQueueHighWatermarkBytes,
	long SlowClientDisconnects,
	long AcceptErrors,
	long ReadErrors,
	long WriteErrors);

public interface IRuntimeNetworkPerformanceSource
{
	RuntimeNetworkPerformanceSnapshot GetNetworkPerformanceSnapshot();
	void ResetNetworkPerformanceCounters();
}

public enum RuntimeSchedulerKind
{
	Main,
	Effect
}

/// <summary>Fixed, low-cardinality stages of synchronous world persistence.</summary>
public enum RuntimePersistenceStage
{
	SaveInitialisation,
	SaveInitialisationWrite,
	SavePrepare,
	SaveWrite,
	LogPrepare,
	LogWrite,
	LogCustom,
	EconomyDigestCheck,
	SnapshotBaseline,
	SnapshotPeriodic,
	SnapshotRollover,
	SnapshotManual,
	SnapshotHoldings,
	SnapshotGrouping,
	SnapshotVolume,
	SnapshotEmployment,
	SnapshotEntries,
	SnapshotWrite
}

public enum RuntimeProgCallback
{
	ScriptedEventAudience,
	ScriptedEventAnswerFilter,
	ScriptedEventConsequence,
	ProjectPhaseAction,
	ProjectFinish,
	NpcDecision,
	NpcWander,
	GroupDecision,
	General,
	Manual,
	Delayed,
	Recurring
}

/// <summary>
/// Collects opt-in, bounded runtime performance statistics for a gameworld.
/// </summary>
public interface IRuntimePerformanceMonitor
{
	bool Enabled { get; }
	void Enable();
	void Disable();
	void Reset();
	void RecordLoopPhase(RuntimeLoopPhase phase, long elapsedStopwatchTicks, long allocatedBytes);
	void RecordLoopIteration(long elapsedStopwatchTicks, long allocatedBytes, bool overrun);
	void RecordSchedulerCheck(RuntimeSchedulerKind kind, int queueLength, int fired, int overdue,
		long elapsedStopwatchTicks, bool deferredDueWork = false);
	void RecordHeartbeatCallback(string cadence, Delegate callback, long elapsedStopwatchTicks);
	void RecordPersistenceStage(RuntimePersistenceStage stage, long elapsedStopwatchTicks, long allocatedBytes,
		long items, bool succeeded) { }
	void RecordSaveOwner(Type ownerType, long elapsedStopwatchTicks, long allocatedBytes) { }
	void RecordEffectExpiry(Type effectType, long elapsedStopwatchTicks) { }
	void RecordProgCallback(RuntimeProgCallback kind, long progId, long elapsedStopwatchTicks, bool succeeded,
		bool budgetExceeded);
	void AppendReport(StringBuilder sb, IFormatProvider formatProvider);
}

/// <summary>
/// Provides opt-in runtime performance diagnostics without adding a member to IFuturemud.
/// </summary>
public interface IRuntimePerformanceMonitorProvider
{
	IRuntimePerformanceMonitor RuntimePerformanceMonitor { get; }
}
