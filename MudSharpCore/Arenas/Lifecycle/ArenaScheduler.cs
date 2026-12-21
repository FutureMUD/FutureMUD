#nullable enable
using MudSharp.Framework.Scheduling;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Listeners;

namespace MudSharp.Arenas;

/// <summary>
///     Schedules arena event transitions using the global game scheduler.
/// </summary>
public class ArenaScheduler : IArenaScheduler
{
    public static readonly TimeSpan MaximumRecurringInterval = TimeSpan.FromSeconds(int.MaxValue);

    private static readonly TimeSpan ResolvingGracePeriod = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan CleanupGracePeriod = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan LivePollingInterval = TimeSpan.FromSeconds(2);

    private readonly IFuturemud _gameworld;
    private readonly IArenaLifecycleService _lifecycleService;
	private readonly Dictionary<object, Action> _gameTimers = new(ReferenceEqualityComparer.Instance);

    public ArenaScheduler(IFuturemud gameworld, IArenaLifecycleService lifecycleService)
    {
        _gameworld = gameworld;
        _lifecycleService = lifecycleService;
        if (lifecycleService is ArenaLifecycleService concrete)
        {
            concrete.AttachScheduler(this);
        }
    }

    /// <inheritdoc />
    public void Schedule(IArenaEvent arenaEvent)
    {
        if (arenaEvent is null)
        {
            throw new ArgumentNullException(nameof(arenaEvent));
        }

        if (arenaEvent.State is ArenaEventState.Completed or ArenaEventState.Aborted)
        {
            Cancel(arenaEvent);
            return;
        }

        Cancel(arenaEvent);
        if (arenaEvent.State == ArenaEventState.Live)
        {
            ScheduleLiveMonitoring(arenaEvent);
            return;
        }

		if (arenaEvent.GameStart is { } start && arenaEvent.State is >= ArenaEventState.Scheduled and < ArenaEventState.Live)
		{
			ScheduleGameTransition(arenaEvent, start);
			return;
		}

        if (!TryGetNextTransition(arenaEvent, out ArenaEventState nextState, out DateTime trigger))
        {
            return;
        }

        if (trigger <= DateTime.UtcNow)
        {
            _lifecycleService.Transition(arenaEvent, nextState);
            return;
        }

        ArenaEventState pendingState = nextState;
		Schedule<IArenaEvent> schedule = new(arenaEvent, evt =>
		{
			if (pendingState == ArenaEventState.RegistrationOpen)
			{
				// Recheck the room at opening time and on every retry while another bout occupies it.
				Schedule(evt);
				return;
			}

			_lifecycleService.Transition(evt, pendingState);
		},
            ScheduleType.ArenaEvent, trigger - DateTime.UtcNow,
            $"ArenaEvent #{arenaEvent.Id} -> {pendingState}");
        _gameworld.Scheduler.AddSchedule(schedule);
    }

    /// <inheritdoc />
    public void Cancel(IArenaEvent arenaEvent)
    {
        if (arenaEvent is null)
        {
            return;
        }

		CancelGameTimer(arenaEvent);
        _gameworld.Scheduler.Destroy(arenaEvent, ScheduleType.ArenaEvent);
    }

    /// <inheritdoc />
    public void SyncRecurringSchedule(IArenaEventType eventType)
    {
        if (eventType is null)
        {
            return;
        }

		CancelGameTimer(eventType);
        _gameworld.Scheduler.Destroy(eventType, ScheduleType.ArenaRecurringEvent);
		var now = DateTime.UtcNow;
		if (NextOccurrence(eventType, now) is not { } next)
		{
			return;
		}

		if (next.GameOpening is { } opening)
		{
			WatchGameTime(eventType, opening, () => HandleRecurringTrigger(eventType, next),
				() => SyncRecurringSchedule(eventType));
			return;
		}

		var delay = next.OpensAt - now;
		Schedule<IArenaEventType> schedule = new(eventType, template => HandleRecurringTrigger(template, next),
            ScheduleType.ArenaRecurringEvent, delay, $"ArenaEventType #{eventType.Id} recurring trigger");
        _gameworld.Scheduler.AddSchedule(schedule);
    }

	private void ScheduleGameTransition(IArenaEvent evt, MudDateTime start)
	{
		if (start.Date is null || start.Calendar.CurrentInstant.IsNever)
		{
			evt.Abort("The game's date or clock could not be restored.");
			return;
		}

		var current = start.Calendar.CurrentInstant;
		var due = MudInstant.FromMudDateTime(start);
		if (due < current || due == current && evt.State <= ArenaEventState.RegistrationOpen && evt.PreparationDuration > TimeSpan.Zero)
		{
			evt.Abort("The scheduled game time has passed.");
			return;
		}

		evt.RefreshGameSchedule(ArenaGameTiming.Project(start, DateTime.UtcNow));
		var (phase, target) = evt.State switch
		{
			ArenaEventState.Scheduled => (ArenaEventState.RegistrationOpen,
				ArenaGameTiming.Before(start, evt.RegistrationDuration + evt.PreparationDuration)),
			ArenaEventState.RegistrationOpen => (ArenaEventState.Preparing,
				ArenaGameTiming.Before(start, evt.PreparationDuration)),
			ArenaEventState.Preparing => (ArenaEventState.Staged, start),
			ArenaEventState.Staged => (ArenaEventState.Live, start),
			_ => throw new InvalidOperationException("Unexpected pre-fight phase.")
		};

		if (phase == ArenaEventState.Preparing && IsEventFull(evt))
		{
			_lifecycleService.Transition(evt, phase);
			return;
		}

		if (MudInstant.FromMudDateTime(target) > current)
		{
			WatchGameTime(evt, target, () => Schedule(evt), () => Schedule(evt));
			return;
		}

		if (phase == ArenaEventState.RegistrationOpen && HasConcurrentCurrentEvent(evt))
		{
			evt.Abort("The arena was occupied at the scheduled opening.");
			return;
		}

		_lifecycleService.Transition(evt, phase);
	}

	private void CancelGameTimer(object owner)
	{
		if (_gameTimers.Remove(owner, out var cancel))
		{
			cancel();
		}
	}

	// TimeListener checks the primary clock without doing calendar arithmetic on every tick.
	// On intervening days and administrative clock changes, re-evaluate the anchored date.
	private void WatchGameTime(object owner, MudDateTime target, Action fire, Action resync)
	{
		var clock = target.Clock;
		var primary = target.GetByTimeZone(clock.PrimaryTimezone);
		var instant = MudInstant.FromMudDateTime(target);
		void OnClockChanged()
		{
			CancelGameTimer(owner);
			resync();
		}

		void OnTime(object[] _)
		{
			if (clock.IsTimeBeingSet)
			{
				return;
			}

			CancelGameTimer(owner);
			if (target.Calendar.CurrentInstant == instant)
			{
				fire();
			}
			else
			{
				resync();
			}
		}

		var listener = new TimeListener(clock, primary.Time.Seconds, primary.Time.Minutes, primary.Time.Hours,
			1, OnTime, [owner]);
		clock.TimeChanged += OnClockChanged;
		_gameTimers.Add(owner, () =>
		{
			clock.TimeChanged -= OnClockChanged;
			listener.CancelListener();
		});
		_gameworld.Add(listener);
	}

    private void ScheduleLiveMonitoring(IArenaEvent arenaEvent)
    {
        if (arenaEvent.TryResolveFromElimination())
        {
            return;
        }

        DateTime now = DateTime.UtcNow;
        DateTime? deadline = ResolveLiveDeadline(arenaEvent, now);
        if (deadline.HasValue && deadline.Value <= now)
        {
            _lifecycleService.Transition(arenaEvent, ArenaEventState.Resolving);
            return;
        }

        if (!deadline.HasValue && !RequiresLiveMonitoring(arenaEvent))
        {
            return;
        }

        DateTime nextTrigger = now + LivePollingInterval;
        if (deadline.HasValue && deadline.Value < nextTrigger)
        {
            nextTrigger = deadline.Value;
        }

        TimeSpan delay = nextTrigger > now ? nextTrigger - now : TimeSpan.Zero;
        Schedule<IArenaEvent> schedule = new(arenaEvent, HandleLiveMonitoringTick, ScheduleType.ArenaEvent, delay,
            $"ArenaEvent #{arenaEvent.Id} live monitor");
        _gameworld.Scheduler.AddSchedule(schedule);
    }

    private void HandleLiveMonitoringTick(IArenaEvent arenaEvent)
    {
        if (arenaEvent.State != ArenaEventState.Live)
        {
            return;
        }

        Schedule(arenaEvent);
    }

    private static DateTime? ResolveLiveDeadline(IArenaEvent arenaEvent, DateTime now)
    {
        if (arenaEvent.TimeLimit is not { } limit)
        {
            return null;
        }

        DateTime startedAt = arenaEvent.StartedAt ?? arenaEvent.ScheduledAt;
        if (startedAt == DateTime.MinValue)
        {
            startedAt = now;
        }

        return startedAt + limit;
    }

    private static bool RequiresLiveMonitoring(IArenaEvent arenaEvent)
    {
        return arenaEvent.TimeLimit.HasValue ||
               arenaEvent.EventType.EliminationMode != ArenaEliminationMode.NoElimination;
    }

    /// <inheritdoc />
    public void RecoverAfterReboot()
    {
        // An overdue timer may advance synchronously. Only schedule survivors of reboot cleanup.
        foreach (var arenaEvent in _gameworld.CombatArenas.SelectMany(arena => arena.ActiveEvents).ToList())
        {
            Schedule(arenaEvent);
        }

        foreach (IArenaEventType? eventType in _gameworld.CombatArenas.SelectMany(x => x.EventTypes))
        {
            SyncRecurringSchedule(eventType);
        }
    }

    private static bool TryGetNextTransition(IArenaEvent arenaEvent, out ArenaEventState nextState, out DateTime trigger)
    {
        DateTime now = DateTime.UtcNow;
        trigger = DateTime.MinValue;
        nextState = arenaEvent.State;
        switch (arenaEvent.State)
        {
            case ArenaEventState.Draft:
                nextState = ArenaEventState.Scheduled;
                trigger = now;
                break;
            case ArenaEventState.Scheduled:
                nextState = ArenaEventState.RegistrationOpen;
				trigger = ResolveRegistrationOpen(arenaEvent);
                if (trigger <= now && HasConcurrentCurrentEvent(arenaEvent))
                {
                    // Keep retrying while another event is already in progress in this arena.
                    trigger = now.AddMinutes(1);
                }

                break;
            case ArenaEventState.RegistrationOpen:
                nextState = ArenaEventState.Preparing;
                trigger = IsEventFull(arenaEvent)
                    ? now
                    : ResolveRegistrationOpen(arenaEvent) + arenaEvent.RegistrationDuration;
                break;
            case ArenaEventState.Preparing:
                nextState = ArenaEventState.Staged;
                trigger = ResolveRegistrationOpen(arenaEvent) + arenaEvent.RegistrationDuration + arenaEvent.PreparationDuration;
                break;
            case ArenaEventState.Staged:
                nextState = ArenaEventState.Live;
                trigger = arenaEvent.ScheduledAt;
                break;
            case ArenaEventState.Resolving:
                nextState = ArenaEventState.Cleanup;
                trigger = now + ResolvingGracePeriod;
                break;
            case ArenaEventState.Cleanup:
                nextState = ArenaEventState.Completed;
                trigger = now + CleanupGracePeriod;
                break;
            default:
                return false;
        }

        if (trigger < now)
        {
            trigger = now;
        }

        return true;
    }

    private static DateTime ResolveRegistrationOpen(IArenaEvent arenaEvent)
    {
        if (arenaEvent.RegistrationOpensAt.HasValue)
        {
            return arenaEvent.RegistrationOpensAt.Value;
        }

        DateTime fallback = arenaEvent.ScheduledAt - arenaEvent.PreparationDuration - arenaEvent.RegistrationDuration;
        return fallback > arenaEvent.CreatedAt ? fallback : arenaEvent.CreatedAt;
    }

	private void HandleRecurringTrigger(IArenaEventType eventType, ArenaOccurrence occurrence)
	{
		if (!eventType.AutoScheduleEnabled)
		{
			return;
		}

		try
		{
			TryCreateRecurringEvent(eventType, occurrence);
		}
		catch (Exception ex)
		{
			_gameworld.SystemMessage($"Could not create a recurring arena event for {eventType.Name} (#{eventType.Id}): {ex.Message}", true);
		}
		finally
		{
			SyncRecurringSchedule(eventType);
		}
	}

	private void TryCreateRecurringEvent(IArenaEventType eventType, ArenaOccurrence occurrence)
    {
        ICombatArena arena = eventType.Arena;
        (bool ready, string _) = arena.IsReadyToHost(eventType);
        if (!ready)
        {
            return;
        }

		if (occurrence.GameStart is { } start)
		{
			// Missing a fixed clock slot must not push a daylight bout into darkness.
			if (arena.ActiveEvents.Any(evt => evt.State is > ArenaEventState.Scheduled and < ArenaEventState.Completed ||
			                                   evt.EventType == eventType && start.Equals(evt.GameStart)))
			{
				return;
			}

			eventType.CreateGameInstance(start, ArenaGameTiming.Project(start, DateTime.UtcNow));
			return;
		}

		if (!arena.ActiveEvents.Any(evt => ReferenceEquals(evt.EventType, eventType) &&
		                                  Math.Abs((evt.ScheduledAt - occurrence.StartsAt).TotalSeconds) < 1.0))
		{
			eventType.CreateInstance(occurrence.StartsAt);
		}
    }

    private static bool IsRecurringEnabled(IArenaEventType eventType)
    {
        return eventType.AutoScheduleEnabled &&
               eventType.AutoScheduleInterval.HasValue &&
               eventType.AutoScheduleInterval.Value > TimeSpan.Zero &&
               eventType.AutoScheduleInterval.Value <= MaximumRecurringInterval &&
               eventType.AutoScheduleReferenceTime.HasValue;
    }

	internal static ArenaOccurrence? NextOccurrence(IArenaEventType eventType, DateTime now)
	{
		if (eventType.GameSchedule is { } game)
		{
			return ArenaGameTiming.Next(game, eventType.RegistrationDuration, eventType.PreparationDuration, now);
		}

		if (!IsRecurringEnabled(eventType))
		{
			return null;
		}

		// The recurring reference is the meeting time. CreateInstance expects the live start.
		var opensAt = ResolveNextRecurringTrigger(eventType, now);
		var lead = eventType.RegistrationDuration + eventType.PreparationDuration;
		if (lead < TimeSpan.Zero || DateTime.MaxValue - opensAt < lead)
		{
			return null;
		}

		return new ArenaOccurrence(opensAt, opensAt + lead);
	}

    private static DateTime ResolveNextRecurringTrigger(IArenaEventType eventType, DateTime now)
    {
        DateTime reference = eventType.AutoScheduleReferenceTime!.Value;
        TimeSpan interval = eventType.AutoScheduleInterval!.Value;
        if (reference >= now)
        {
            return reference;
        }

        long elapsedTicks = now.Ticks - reference.Ticks;
        long intervalTicks = interval.Ticks;
        if (intervalTicks <= 0)
        {
            return now;
        }

        long cycles = elapsedTicks / intervalTicks;
        long nextTicks = reference.Ticks + cycles * intervalTicks;
        if (nextTicks < now.Ticks)
        {
            if (DateTime.MaxValue.Ticks - nextTicks < intervalTicks)
            {
                return DateTime.MaxValue;
            }

            nextTicks += intervalTicks;
        }

        return new DateTime(nextTicks, reference.Kind);
    }

    private static bool IsEventFull(IArenaEvent arenaEvent)
    {
        List<IArenaEventTypeSide> sides = arenaEvent.EventType.Sides.ToList();
        if (!sides.Any())
        {
            return false;
        }

        Dictionary<int, int> participantCounts = arenaEvent.Participants
            .GroupBy(x => x.SideIndex)
            .ToDictionary(x => x.Key, x => x.Count());

        return sides.All(side =>
            participantCounts.TryGetValue(side.Index, out int count) &&
            count >= side.Capacity);
    }

    private static bool HasConcurrentCurrentEvent(IArenaEvent arenaEvent)
    {
        return arenaEvent.Arena?.ActiveEvents.Any(evt =>
            evt.Id != arenaEvent.Id &&
            evt.State > ArenaEventState.Scheduled &&
            evt.State < ArenaEventState.Completed) == true;
    }
}
