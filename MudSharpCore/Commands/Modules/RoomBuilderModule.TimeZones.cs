#nullable enable

using MudSharp.Construction;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp.Commands.Modules;

internal partial class RoomBuilderModule
{
	private static IClock? ZoneClock(IZone zone, string text) =>
		long.TryParse(text, out var id) ? zone.Clocks.Get(id) :
			zone.Clocks.FirstOrDefault(x => x.Alias.EqualTo(text) || x.Description.EqualTo(text));

	private static IMudTimeZone? TransitionTimezone(IClock clock, string text) =>
		long.TryParse(text, out var id) ? clock.Timezones.Get(id) :
			clock.Timezones.FirstOrDefault(x => x.Alias.EqualTo(text) || x.Description.EqualTo(text));

	internal static void ZoneEditTransitions(ICharacter actor, IEditableZone zone, StringStack command)
	{
		var clock = ZoneClock(zone, command.PopSpeech());
		if (clock is null)
		{
			actor.Send("Specify a clock on this zone's shard.");
			return;
		}

		var rules = zone.TimeZoneRules(clock).ToList();
		switch (command.PopForSwitch())
		{
			case "":
			case "list":
				actor.Send($"{clock.Alias.ColourName()} uses {zone.TimeZone(clock).Alias.ColourValue()} with base " +
				           $"{zone.TimeZones[clock].Alias.ColourValue()}. Switches use {clock.PrimaryTimezone.Alias.ColourName()} time.");
				for (var i = 0; i < rules.Count; i++)
				{
					var rule = rules[i];
					var p = rule.Pattern;
					var date = p.Year is { } year ? $"{p.Day}/{p.Month}/{year}" :
						p.Weekday is null ? $"every {p.Day} {p.Month}" :
						$"every {(p.Day == -1 ? "last" : p.Day.ToOrdinal())} {p.Weekday} of {p.Month}";
					var shift = p.DayOffset switch { -1 => " (previous day)", 1 => " (next day)", _ => "" };
					actor.Send($"{(i + 1).ToString(actor).ColourValue()}. {zone.Calendars.Get(rule.CalendarId)?.Alias} " +
					           $"{date}{shift} {p.Hour:D2}:{p.Minute:D2}:{p.Second:D2} to {clock.Timezones.Get(rule.TargetTimezoneId)?.Alias.ColourName()}");
				}

				return;
			case "clear" when command.IsFinished:
				zone.SetTimeZoneRules(clock, []);
				actor.Send($"Cleared the switches. This zone now uses {zone.TimeZone(clock).Alias.ColourName()}.");
				return;
			case "remove":
				if (!int.TryParse(command.PopSpeech(), out var index) || index < 1 || index > rules.Count || !command.IsFinished)
				{
					actor.Send("Specify a rule number from the list.");
					return;
				}

				rules.RemoveAt(index - 1);
				if (!ZoneTimeSchedule.ValidRules(zone.Shard, clock, rules))
				{
					actor.Send("The remaining switches have missing or invalid references. Restore them or clear the list.");
					return;
				}

				break;
			case "add":
				var calendarText = command.PopSpeech();
				var calendar = long.TryParse(calendarText, out var id) ? zone.Calendars.Get(id) :
					zone.Calendars.FirstOrDefault(x => x.Alias.EqualTo(calendarText));
				var target = TransitionTimezone(clock, command.PopSpeech());
				if (calendar is null || calendar.FeedClock != clock || rules.Any(x => x.CalendarId != calendar.Id) || target is null)
				{
					actor.Send("Use one calendar fed by this clock on the shard and a target timezone on the clock.");
					return;
				}

				if (!TryTransitionPattern(calendar, command, out var pattern, out var error))
				{
					actor.Send(error);
					return;
				}

				rules.Add(new ZoneTimeRule(calendar.Id, target.Id, pattern));
				if (!ZoneTimeSchedule.ValidRules(zone.Shard, clock, rules))
				{
					actor.Send("That switch is invalid or duplicates an existing rule. Use a regular day or a first, second, third, fourth or last weekday.");
					return;
				}

				break;
			default:
				actor.Send("Use list, remove <number>, clear or add <calendar> <target> once|annual <date> <hh:mm[:ss]> [source timezone].");
				return;
		}

		zone.SetTimeZoneRules(clock, rules);
		actor.Send($"Updated the switches for {clock.Alias.ColourName()}. This zone now uses {zone.TimeZone(clock).Alias.ColourName()}.");
	}

	private static bool TryTransitionPattern(ICalendar calendar, StringStack command, out ZoneTimePattern pattern,
		out string error)
	{
		pattern = null!;
		var clock = calendar.FeedClock;
		MudDate? once = null;
		string? weekday = null;
		var month = "";
		var day = 0;
		switch (command.PopForSwitch())
		{
			case "once":
				if (!calendar.TryGetDate(command.PopSpeech(), out once, out error)) return false;
				break;
			case "annual":
				var name = command.PopSpeech();
				var definition = calendar.Months.FirstOrDefault(x =>
					x.Alias.EqualTo(name) || x.FullName.EqualTo(name) || x.ShortName.EqualTo(name));
				error = "Specify an annual month and day, e.g. october 1 or october first sunday.";
				if (definition is null) return false;
				month = definition.Alias;
				var ordinal = command.PopForSwitch();
				if (!int.TryParse(ordinal, out day))
				{
					day = ordinal switch { "first" => 1, "second" => 2, "third" => 3, "fourth" => 4, "last" => -1, _ => 0 };
					var text = command.PopSpeech();
					weekday = calendar.Weekdays.FirstOrDefault(x => x.EqualTo(text));
					if (day == 0 || weekday is null) return false;
				}

				break;
			default:
				error = "Use once <date> or annual <month> <day or ordinal weekday>.";
				return false;
		}

		error = "Enter a valid hh:mm or hh:mm:ss followed optionally by the source timezone on this clock.";
		var parts = command.PopSpeech().Split(':');
		var seconds = 0;
		if (parts.Length is < 2 or > 3 || !int.TryParse(parts[0], out var hours) ||
		    !int.TryParse(parts[1], out var minutes) || (parts.Length == 3 && !int.TryParse(parts[2], out seconds)) ||
		    hours < 0 || hours >= clock.HoursPerDay || minutes < 0 || minutes >= clock.MinutesPerHour ||
		    seconds < 0 || seconds >= clock.SecondsPerMinute) return false;

		var source = command.IsFinished ? clock.PrimaryTimezone : TransitionTimezone(clock, command.PopSpeech());
		if (source is null || !command.IsFinished) return false;
		var primary = MudTime.FromLocalTime(seconds, minutes, hours, source, clock).GetTimeByTimezone(clock.PrimaryTimezone);
		if (once is not null)
		{
			once = new MudDate(once);
			once.AdvanceDays(primary.DaysOffsetFromDatum);
			month = once.Month.Alias;
			day = once.Day;
		}

		pattern = new ZoneTimePattern(once?.Year, month, day, weekday, once is null ? primary.DaysOffsetFromDatum : 0,
			primary.Hours, primary.Minutes, primary.Seconds);
		return true;
	}
}
