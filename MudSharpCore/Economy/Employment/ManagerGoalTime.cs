using MudSharp.Community;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

#nullable enable

namespace MudSharp.Economy.Employment;

/// <summary>
/// Conditions and payroll use the established employment timestamp. For goal cadence
/// keep the signed game instant as well, including in worlds whose original
/// employment timestamps were clamped at DateTime.MinValue.
/// </summary>
internal readonly record struct ManagerGoalTime(DateTimeOffset Timestamp, MudInstant? Instant)
{
	internal static ManagerGoalTime Capture(IEmploymentHost host, DateTimeOffset now)
	{
		var current = EmploymentClock.CurrentDateTime(host);
		if (current?.Date is null) return new(now, null);

		var gameTime = MudInstant.FromMudDateTime(current);
		return new(now, gameTime.HasSourceContext &&
			EmploymentClock.FromInstant(gameTime, EmploymentClock.OffsetDays(current.Calendar)) == now
			? gameTime
			: null);
	}

	internal static ManagerGoalTime? Load(DateTimeOffset? timestamp, string? storedInstant, IEmploymentHost? host = null)
	{
		if (timestamp is null) return null;

		return new ManagerGoalTime(timestamp.Value,
			MudInstant.TryParse(storedInstant, out var instant) && instant.HasSourceContext &&
			instant.Epoch == MudInstant.CurrentEpoch && (EmploymentClock.FromInstant(instant) == timestamp ||
				host is not null && EmploymentClock.FromInstant(instant,
					EmploymentClock.OffsetDays(EmploymentClock.CurrentDateTime(host)?.Calendar)) == timestamp)
				? instant
				: null);
	}

	internal bool IsDue(IManagerGoal goal)
	{
		var previous = goal is ManagerGoal concrete
			? concrete.LastEvaluation
			: Load(goal.LastEvaluatedAt, null);
		return IsDue(previous, goal.EvaluationCadence);
	}

	internal bool IsDue(ManagerGoalTime? previous, TimeSpan cadence)
	{
		if (previous is not { } last || cadence <= TimeSpan.Zero) return true;

		if (last.Instant is { } earlier)
		{
			// A changed reference clock or a clock rollback needs a new baseline.
			if (Instant is not { } current || current.SourceCalendarId != earlier.SourceCalendarId ||
			    current.SourceClockId != earlier.SourceClockId || current.Epoch != earlier.Epoch ||
			    current.Ticks < earlier.Ticks)
			{
				return true;
			}

			// MudInstant counts whole game seconds. Widen before subtracting and scaling.
			return ((decimal)current.Ticks - earlier.Ticks) * TimeSpan.TicksPerSecond >= cadence.Ticks;
		}

		// An older save at the lower bound has lost the original negative time.
		// Allow one ordinary evaluation, which records the signed instant for the next check.
		return Instant is { Ticks: < 0 } && last.Timestamp == DateTimeOffset.MinValue ||
		       Timestamp < last.Timestamp || Timestamp - last.Timestamp >= cadence;
	}

	internal string Describe(IEmploymentHost host, ICharacter voyeur)
	{
		if (Instant is { } instant && EmploymentClock.CurrentDateTime(host) is { Date: not null } current &&
		    instant.SourceCalendarId == current.Calendar.Id && instant.SourceClockId == current.Clock.Id)
		{
			var zone = EmploymentClock.EconomicZone(host);
			var time = instant.ToMudDateTime(current.Calendar, current.Clock,
				host is IClan ? current.Clock.PrimaryTimezone : zone?.FinancialPeriodTimezone);
			if (time?.Date is not null)
			{
				return time.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short);
			}
		}

		return EmploymentClock.DescribeInstant(host, Timestamp, voyeur);
	}
}
