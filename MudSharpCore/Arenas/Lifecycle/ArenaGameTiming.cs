#nullable enable

using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp.Arenas;

internal readonly record struct ArenaOccurrence(DateTime OpensAt, DateTime StartsAt,
	MudDateTime? GameOpening = null, MudDateTime? GameStart = null);

/// <summary>
/// The game start is authoritative. UTC values are estimates for ordering, reporting and legacy consumers.
/// </summary>
internal static class ArenaGameTiming
{
	public static bool IsValid(ArenaGameSchedule schedule, TimeSpan registration, TimeSpan preparation)
	{
		if (schedule.IntervalDays <= 0 || schedule.FirstStart?.Date is null ||
		    registration <= TimeSpan.Zero || preparation < TimeSpan.Zero)
		{
			return false;
		}

		var clock = schedule.FirstStart.Clock;
		if (clock is null || schedule.FirstStart.Calendar.FeedClock != clock ||
		    !double.IsFinite(clock.InGameSecondsPerRealSecond) || clock.InGameSecondsPerRealSecond <= 0)
		{
			return false;
		}

		var cycle = (double)schedule.IntervalDays * clock.HoursPerDay * clock.MinutesPerHour * clock.SecondsPerMinute;
		var lead = (registration.TotalSeconds + preparation.TotalSeconds) * clock.InGameSecondsPerRealSecond;
		return cycle is > 0 and <= int.MaxValue && Math.Ceiling(lead) < cycle &&
		       cycle / clock.InGameSecondsPerRealSecond <= ArenaScheduler.MaximumRecurringInterval.TotalSeconds;
	}

	public static ArenaOccurrence? Next(ArenaGameSchedule schedule, TimeSpan registration, TimeSpan preparation, DateTime now)
	{
		if (!IsValid(schedule, registration, preparation))
		{
			return null;
		}

		var reference = schedule.FirstStart;
		var clock = reference.Clock;
		var current = reference.Calendar.CurrentInstant;
		var first = MudInstant.FromMudDateTime(reference);
		if (current.IsNever || first.IsNever)
		{
			return null;
		}

		var cycle = (long)schedule.IntervalDays * clock.HoursPerDay * clock.MinutesPerHour * clock.SecondsPerMinute;
		var lead = GameSeconds(clock, registration + preparation);
		// A restart in the entry window recovers the existing event. Never issue the same card twice.
		var elapsed = current.Ticks - (first.Ticks - lead);
		var start = elapsed < 0 ? first : first.AddSeconds((elapsed / cycle + 1) * cycle);
		var opening = start.AddSeconds(-lead);
		return new ArenaOccurrence(
			Project(opening, current, clock, now),
			Project(start, current, clock, now),
			opening.ToMudDateTime(reference.Calendar, clock, reference.TimeZone),
			start.ToMudDateTime(reference.Calendar, clock, reference.TimeZone));
	}

	public static MudDateTime Before(MudDateTime start, TimeSpan duration)
	{
		return MudInstant.FromMudDateTime(start)
			.AddSeconds(-GameSeconds(start.Clock, duration))
			.ToMudDateTime(start.Calendar, start.Clock, start.TimeZone);
	}

	private static long GameSeconds(IClock clock, TimeSpan duration)
	{
		return checked((long)Math.Ceiling(duration.TotalSeconds * clock.InGameSecondsPerRealSecond));
	}

	public static DateTime Project(MudDateTime target, DateTime now)
	{
		return Project(MudInstant.FromMudDateTime(target), target.Calendar.CurrentInstant, target.Clock, now);
	}

	private static DateTime Project(MudInstant target, MudInstant current, IClock clock, DateTime now)
	{
		var seconds = (target.Ticks - current.Ticks) / clock.InGameSecondsPerRealSecond;
		if (seconds >= (DateTime.MaxValue - now).TotalSeconds)
		{
			return DateTime.MaxValue;
		}

		return seconds <= (DateTime.MinValue - now).TotalSeconds ? DateTime.MinValue : now.AddSeconds(seconds);
	}

	public static string DescribeStart(MudDateTime? gameStart, DateTime utc, ICharacter actor, string format = "f")
	{
		return gameStart?.Date is not null
			? $"{gameStart.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short)} (game)"
			: utc.GetLocalDate(actor).ToString(format, actor);
	}

	public static string DescribeOpening(IArenaEvent evt, ICharacter actor, string format = "f")
	{
		if (evt.GameStart is { Date: not null } start)
		{
			var opening = Before(start, evt.RegistrationDuration + evt.PreparationDuration);
			return DescribeStart(opening, default, actor);
		}

		return evt.RegistrationOpensAt?.GetLocalDate(actor).ToString(format, actor) ?? "Not Set";
	}
}
