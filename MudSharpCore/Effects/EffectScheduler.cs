using System.Diagnostics;
using MudSharp.Framework.Diagnostics;
using MudSharp.Framework.Scheduling;
using MudSharp.Server;

namespace MudSharp.Effects;

public partial class EffectScheduler : IScheduler, IHaveFuturemud, IEffectScheduler
{
	protected readonly Dictionary<IEffect, IEffectSchedule> _scheduleMap = new(ReferenceEqualityComparer.Instance);
	private readonly StableScheduleHeap<IEffectSchedule> _schedules = new(indexed: true);
	private readonly TimeProvider _timeProvider;
	public DateTime? NextTriggerUtc => _schedules.TryPeek(out var next) ? next.TriggerUtc : null;
	public int LastCheckFiredCount { get; private set; }
	public int ScheduleCount => _schedules.Count;

	public IFuturemud Gameworld { get; protected set; }

	public EffectScheduler(IFuturemud gameworld, TimeProvider timeProvider = null)
	{
		Gameworld = gameworld;
		_timeProvider = timeProvider ?? TimeProvider.System;
	}

	public void Destroy(IFrameworkItem item)
	{
		if (item is IPerceivable perceivable)
		{
			Destroy(perceivable);
		}
	}

	public void Destroy(IFrameworkItem item, ScheduleType type)
	{
		if (type == ScheduleType.Effect && item is IPerceivable perceivable)
		{
			Destroy(perceivable);
		}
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

	public void AddSchedule(ISchedule schedule)
	{
		AddSchedule((IEffectSchedule)schedule);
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
		var effectSchedule = (IEffectSchedule)schedule;
		if (!_scheduleMap.TryGetValue(effectSchedule.Effect, out var current) ||
		    !ReferenceEquals(current, schedule)) return;
		schedule.TriggerETA += delay;
		AddSchedule(effectSchedule);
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
		var monitor = (Gameworld as IRuntimePerformanceMonitorProvider)?.RuntimePerformanceMonitor;
		TimeSpan oldest = TimeSpan.Zero;
		while (fired < Scheduler.MaximumSchedulesPerCheck && _schedules.TryPeek(out var next) &&
		       UtcNow >= next.TriggerUtc &&
		       (fired == 0 || _timeProvider.GetElapsedTime(workStarted) < Scheduler.MaximumWallTimePerCheck))
		{
			_schedules.TryDequeue(out var entry);
			var schedule = entry.Schedule;
			var now = UtcNow;
			if (now - entry.TriggerUtc > TimeSpan.FromSeconds(10))
			{
				if (overdue++ == 0) oldest = now - entry.TriggerUtc;
			}

			_scheduleMap.Remove(schedule.Effect);
			var fireStarted = Stopwatch.GetTimestamp();
			try { schedule.Fire(); }
			catch (Exception exception)
			{
				ExceptionReporter.Annotate(exception,
					("Operation", () => $"EffectSchedule.Fire: {schedule.Effect.GetType().FullName}"),
					("EntityId", () => schedule.Effect.Owner.Id),
					("EntityType", () => schedule.Effect.Owner.FrameworkItemType));
				throw;
			}
			var elapsedTicks = Stopwatch.GetTimestamp() - fireStarted;
			if (monitor?.Enabled == true)
				monitor.RecordEffectExpiry(schedule.Effect.GetType(), elapsedTicks);
			var fireElapsed = Stopwatch.GetElapsedTime(0, elapsedTicks);
			if (fireElapsed.TotalMilliseconds > 100)
			{
				Console.ForegroundColor = ConsoleColor.DarkYellow;
				Console.WriteLine(
					$"[PERF] Effect Schedule took {fireElapsed.TotalSeconds:N2}s to fire: {schedule.Effect.GetType().FullName}");
				Console.ResetColor();
			}

			fired++;
		}

		LastCheckFiredCount = fired;

		if (overdue > 0)
		{
			// Descriptions can run game code or fail for expired owners. Keep them out of dispatch.
			Console.WriteLine($"[PERF] {overdue:N0} effect expiries over 10s late, oldest {oldest.TotalSeconds:N2}s.");
		}

		monitor?.RecordSchedulerCheck(
			RuntimeSchedulerKind.Effect,
			_schedules.Count,
			fired,
			overdue,
			Stopwatch.GetTimestamp() - started, NextTriggerUtc <= UtcNow);
	}

	/// <summary>
	/// Requests removal of all effects pertaining to the specified perceivable.
	/// </summary>
	public void Destroy(IPerceivable target, bool save = false, bool fireRemovalAction = false)
	{
		if (!fireRemovalAction && !save)
		{
			foreach (var effect in _scheduleMap.Keys.Where(x => ReferenceEquals(x.Owner, target)).ToArray())
				Unschedule(effect);
			return;
		}

		var schedules = _schedules
			.SnapshotOrdered()
			.Where(x => x.Schedule.Effect.Owner == target)
			.Select(x => x.Schedule)
			.ToList();
		if (schedules.Count == 0)
		{
			return;
		}

		// Detach the complete snapshot before callbacks can install replacement timers.
		foreach (var schedule in schedules) Unschedule(schedule.Effect);
		foreach (var schedule in schedules)
		{
			if (fireRemovalAction)
			{
				schedule.Effect.ExpireEffect();
			}

			if (save)
			{
				schedule.Save();
			}
		}
	}

	public TimeSpan RemainingDuration(IEffect effect)
	{
		return IsScheduled(effect) ? _scheduleMap[effect].TriggerETA - UtcNow : TimeSpan.Zero;
	}

	public TimeSpan OriginalDuration(IEffect effect)
	{
		return IsScheduled(effect) ? _scheduleMap[effect].Duration : TimeSpan.Zero;
	}

	public void Unschedule(IEffect effect, bool fireExpireAction = false, bool fireRemovalAction = false)
	{
		if (!_scheduleMap.Remove(effect, out var schedule)) return;
		_schedules.Remove(schedule);
		if (fireExpireAction)
		{
			effect.ExpireEffect();
		}
	}

	public void AddSchedule(IEffectSchedule schedule)
	{
		// A second registration replaces the timer. An older heap entry must never expire
		// the same effect or remove its replacement's lookup.
		if (_scheduleMap.TryGetValue(schedule.Effect, out var previous)) _schedules.Remove(previous);
		_schedules.Add(schedule.TriggerETA, schedule);
		_scheduleMap[schedule.Effect] = schedule;
	}

	public bool IsScheduled(IEffect effect)
	{
		return _scheduleMap.ContainsKey(effect);
	}

	public void ExtendSchedule(IEffect effect, TimeSpan extension)
	{
		var schedule = _scheduleMap[effect];
		Unschedule(effect);
		schedule.ExtendDuration(extension);
		AddSchedule(schedule);
	}

	public void Reschedule(IEffect effect, TimeSpan newTimespan)
	{
		Unschedule(effect);
		AddSchedule(new EffectSchedule(effect, newTimespan));
	}

	public void RescheduleIfLonger(IEffect effect, TimeSpan newTimespan)
	{
		if (!IsScheduled(effect))
		{
			AddSchedule(new EffectSchedule(effect, newTimespan));
			return;
		}

		if (_scheduleMap[effect].TriggerETA - UtcNow < newTimespan)
		{
			Unschedule(effect);
			AddSchedule(new EffectSchedule(effect, newTimespan));
		}
	}

	public string Describe(IEffect effect, IPerceiver voyeur)
	{
		return IsScheduled(effect) ? _scheduleMap[effect].Describe(voyeur) : effect.Describe(voyeur);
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

	public void SetupEffectSaver()
	{
		Gameworld.Scheduler.AddSchedule(new RepeatingSchedule(Gameworld, SaveScheduledEffectDurations,
			ScheduleType.EffectSaving, TimeSpan.FromSeconds(60), "SaveScheduledEffectDurations"));
	}

	public void SaveScheduledEffectDurations()
	{
		foreach (var owner in _scheduleMap.Keys
		         .Where(x => x.SavingEffect)
		         .Select(x => x.Owner)
		         .Distinct())
		{
			owner.EffectsChanged = true;
		}
	}

	private DateTime UtcNow => _timeProvider.GetUtcNow().UtcDateTime;
}
