using System.Diagnostics;
using MudSharp.Framework.Diagnostics;
using MudSharp.Server;

namespace MudSharp.Framework.Scheduling;

public class Scheduler : IScheduler
{
	public const int MaximumSchedulesPerCheck = 1000;
	internal static readonly TimeSpan MaximumWallTimePerCheck = TimeSpan.FromMilliseconds(25);

	private readonly StableScheduleHeap<ISchedule> _schedules = new();
	private readonly TimeProvider _timeProvider;
	private readonly IRuntimePerformanceMonitor _performanceMonitor;
	public DateTime? NextTriggerUtc => _schedules.TryPeek(out var next) ? next.TriggerUtc : null;
	public int LastCheckFiredCount { get; private set; }
	public int ScheduleCount => _schedules.Count;

	public Scheduler(TimeProvider timeProvider = null, IRuntimePerformanceMonitor performanceMonitor = null)
	{
		_timeProvider = timeProvider ?? TimeProvider.System;
		_performanceMonitor = performanceMonitor;
	}

	public void AddSchedule(ISchedule schedule)
	{
		_schedules.Add(schedule.TriggerETA, schedule);
	}

	public void AddOrDelaySchedule(ISchedule schedule, IFrameworkItem item)
	{
		var existing = _schedules.Find(x => x.PertainsTo(item, schedule.Type));
		if (existing is not null)
		{
			DelaySchedule(existing, schedule.Duration);
			return;
		}

		AddSchedule(schedule);
	}

	public void DelaySchedule(ISchedule schedule, TimeSpan delay)
	{
		schedule.TriggerETA += delay;
		_schedules.RemoveAll(x => ReferenceEquals(x, schedule));
		AddSchedule(schedule);
	}

	public void DelayScheduleType(IFrameworkItem item, ScheduleType type, TimeSpan delay)
	{
		if (delay.Ticks <= 0)
		{
			return;
		}

		_schedules.UpdateAll(
			x => x.PertainsTo(item, type),
			x => x.TriggerETA += delay,
			x => x.TriggerETA);
	}

	public void CheckSchedules()
	{
		var started = Stopwatch.GetTimestamp();
		var workStarted = _timeProvider.GetTimestamp();
		var fired = 0;
		var overdue = 0;
		while (fired < MaximumSchedulesPerCheck && _schedules.TryPeek(out var next) && UtcNow >= next.TriggerUtc &&
		       (fired == 0 || _timeProvider.GetElapsedTime(workStarted) < MaximumWallTimePerCheck))
		{
			_schedules.TryDequeue(out var entry);
			var schedule = entry.Schedule;
			var now = UtcNow;
			if (now - entry.TriggerUtc > TimeSpan.FromSeconds(10))
			{
				overdue++;
				Console.ForegroundColor = ConsoleColor.Yellow;
				Console.WriteLine(
					$"[PERF] Schedule was {(now - entry.TriggerUtc).TotalSeconds:N2}s overdue: {schedule.DebugInfoString.RawText()}");
				Console.ResetColor();
			}

			var fireStarted = Stopwatch.GetTimestamp();
			try { schedule.Fire(); }
			catch (Exception exception)
			{
				ExceptionReporter.Annotate(exception, ("Operation", () => $"Schedule.Fire: {schedule.GetType().FullName}"));
				throw;
			}
			var fireElapsed = Stopwatch.GetElapsedTime(fireStarted);
			if (fireElapsed.TotalMilliseconds > 100)
			{
				Console.ForegroundColor = ConsoleColor.DarkYellow;
				Console.WriteLine(
					$"[PERF] Schedule took {fireElapsed.TotalSeconds:N2}s to fire: {schedule.DebugInfoString.RawText()}");
				Console.ResetColor();
			}

			fired++;
		}

		LastCheckFiredCount = fired;

		_performanceMonitor?.RecordSchedulerCheck(RuntimeSchedulerKind.Main, _schedules.Count, fired, overdue,
			Stopwatch.GetTimestamp() - started, NextTriggerUtc <= UtcNow);
	}

	public void Destroy(IFrameworkItem item)
	{
		_schedules.RemoveAll(x => x.PertainsTo(item));
	}

	public void Destroy(IFrameworkItem item, ScheduleType type)
	{
		_schedules.RemoveAll(x => x.PertainsTo(item, type));
	}

	public TimeSpan RemainingDuration(IFrameworkItem item, ScheduleType type)
	{
		var schedule = _schedules.Find(x => x.PertainsTo(item, type));
		return schedule is null ? TimeSpan.MinValue : schedule.TriggerETA - UtcNow;
	}

	public TimeSpan OriginalDuration(IFrameworkItem item, ScheduleType type)
	{
		var schedule = _schedules.Find(x => x.PertainsTo(item, type));
		return schedule?.Duration ?? TimeSpan.MinValue;
	}

	public void DebugOutputForScheduler(StringBuilder sb)
	{
		sb.AppendLine("Schedules:");
		foreach (var entry in _schedules.SnapshotOrdered())
		{
			sb.AppendLine(
				$"\t{(entry.TriggerUtc - UtcNow).TotalSeconds:N3}s - {entry.Schedule.Type.DescribeEnum()} - {entry.Schedule.DebugInfoString}");
		}
	}

	private DateTime UtcNow => _timeProvider.GetUtcNow().UtcDateTime;
}
