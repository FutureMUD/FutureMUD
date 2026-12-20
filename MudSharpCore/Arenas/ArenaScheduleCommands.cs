#nullable enable

using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Time;

namespace MudSharp.Arenas;

/// <summary>Shared by the event type editor and the player manager command.</summary>
internal static class ArenaScheduleCommands
{
	public static string Describe(IArenaEventType type, ICharacter actor)
	{
		if (type.GameSchedule is { } game)
		{
			var days = game.IntervalDays == 1 ? "day" : "days";
			var start = ArenaGameTiming.DescribeStart(game.FirstStart, default, actor);
			return $"every {game.IntervalDays.ToString("N0", actor).ColourValue()} game {days} from {start.ColourValue()}";
		}

		return type.AutoScheduleEnabled && type.AutoScheduleInterval is { } interval &&
		       type.AutoScheduleReferenceTime is { } reference
			? $"every {interval.Describe(actor).ColourValue()} from {reference.GetLocalDate(actor).ToString("f", actor).ColourValue()}"
			: "disabled".ColourError();
	}

	public static bool Configure(IArenaEventType type, ICharacter actor, StringStack command)
	{
		if (command.IsFinished)
		{
			actor.OutputHandler.Send(
				$"Current auto-schedule: {Describe(type, actor)}\nUse #3autoschedule every <interval> from <reference>#0, #3autoschedule game every <number> days from <date> <time>#0 or #3autoschedule off#0."
					.SubstituteANSIColour());
			return false;
		}

		var firstToken = command.PopForSwitch();
		if (firstToken == "game")
		{
			return ConfigureGame(type, actor, command);
		}

		if (firstToken.EqualToAny("none", "off", "clear", "remove", "disable"))
		{
			type.ConfigureAutoSchedule(null, null);
			actor.OutputHandler.Send("Automatic scheduling is now disabled for this event type.".Colour(Telnet.Green));
			return true;
		}

		string intervalText = firstToken;
		if (firstToken.EqualTo("every"))
		{
			if (command.IsFinished)
			{
				actor.OutputHandler.Send("You must specify a recurrence interval.".ColourError());
				return false;
			}

			intervalText = command.PopSpeech();
		}

		if (!MudTimeSpan.TryParse(intervalText, actor, out MudTimeSpan? intervalMud))
		{
			actor.OutputHandler.Send(
				"That is not a valid interval. Examples: #36h#0, #390m#0, #31d 2h#0.".SubstituteANSIColour());
			return false;
		}

		TimeSpan interval = intervalMud.AsTimeSpan();
		if (interval <= TimeSpan.Zero)
		{
			actor.OutputHandler.Send("The interval must be greater than zero.".ColourError());
			return false;
		}

		if (interval > ArenaScheduler.MaximumRecurringInterval)
		{
			actor.OutputHandler.Send(
				$"The interval cannot be longer than {ArenaScheduler.MaximumRecurringInterval.Describe(actor).ColourValue()}."
					.ColourError());
			return false;
		}

		if (!command.IsFinished && command.PeekSpeech().EqualToAny("from", "at", "start", "starting"))
		{
			command.PopSpeech();
		}

		if (command.IsFinished)
		{
			actor.OutputHandler.Send("What reference date/time should this recurrence use?".ColourCommand());
			return false;
		}

		if (!DateUtilities.TryParseDateTimeOrRelative(command.SafeRemainingArgument, actor.Account, false,
				out DateTime referenceUtc))
		{
			actor.OutputHandler.Send(
				"That is not a valid reference date/time. Examples: #310:00#0 or #32026-02-18 10:00#0."
					.SubstituteANSIColour());
			return false;
		}

		type.ConfigureAutoSchedule(interval, referenceUtc);
		actor.OutputHandler.Send($"Registration for {type.Name.ColourName()} will open {Describe(type, actor)}.");
		return true;
	}

	private static bool ConfigureGame(IArenaEventType type, ICharacter actor, StringStack command)
	{
		if (command.PopForSwitch() != "every" || !int.TryParse(command.PopSpeech(), out var days) || days <= 0 ||
		    !command.PopForSwitch().EqualToAny("day", "days") || command.PopForSwitch() != "from" || command.IsFinished)
		{
			actor.OutputHandler.Send("Use #3autoschedule game every <number> days from <date> <local fight time>#0.".SubstituteANSIColour());
			return false;
		}

		var zone = type.Arena.EconomicZone;
		var calendar = zone.FinancialPeriodReferenceCalendar;
		var clock = zone.FinancialPeriodReferenceClock;
		var timezone = zone.FinancialPeriodTimezone;
		if (calendar is null || clock is null || timezone is null || calendar.FeedClock != clock)
		{
			actor.OutputHandler.Send("The arena needs a calendar, its feed clock and a local time zone.".ColourError());
			return false;
		}

		if (!calendar.TryGetDate(command.PopSpeech(), actor, out var date, out var error) ||
		    !MudTime.TryParseLocalTime($"{timezone.Alias} {command.SafeRemainingArgument}", clock, out var time, out error))
		{
			actor.OutputHandler.Send(error.ColourError());
			return false;
		}

		var schedule = new ArenaGameSchedule(days, new MudDateTime(date, time, timezone));
		if (!ArenaGameTiming.IsValid(schedule, type.RegistrationDuration, type.PreparationDuration))
		{
			actor.OutputHandler.Send("Choose a valid game-day interval longer than registration and preparation combined.".ColourError());
			return false;
		}

		type.ConfigureGameSchedule(schedule);
		actor.OutputHandler.Send($"{type.Name.ColourName()} will start {Describe(type, actor)}.");
		return true;
	}
}
