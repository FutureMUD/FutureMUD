#nullable enable

using System.Text.Json;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp.Construction;

/// <summary>Resolve from primary civil time, without a listener, a saved summer flag or local-time feedback.</summary>
internal sealed class ZoneTimeSchedule
{
	private readonly record struct Transition(MudDate Date, ZoneTimeRule Rule);
	private Year? _cachedYear;
	private Transition[] _transitions = [];

	public ZoneTimeSchedule(IReadOnlyList<ZoneTimeRule> rules)
	{
		Rules = Array.AsReadOnly(rules.ToArray());
	}

	public IReadOnlyList<ZoneTimeRule> Rules { get; }

	public static string? Serialize(IReadOnlyList<ZoneTimeRule> rules) =>
		rules.Count == 0 ? null : JsonSerializer.Serialize(rules);

	public static ZoneTimeSchedule Load(string text) =>
		new(JsonSerializer.Deserialize<ZoneTimeRule[]>(text) ?? throw new JsonException("Missing zone transition list."));

	public static bool ValidRules(IShard shard, IClock clock, IReadOnlyList<ZoneTimeRule> rules)
	{
		if (rules.Count == 0) return true;
		var calendar = shard.Calendars.FirstOrDefault(x => x.Id == rules[0].CalendarId && x.FeedClock == clock);
		if (calendar is null) return false;
		var seen = new HashSet<ZoneTimePattern>();
		foreach (var rule in rules)
		{
			var p = rule.Pattern;
			if (rule.CalendarId != calendar.Id || clock.Timezones.Get(rule.TargetTimezoneId) is null ||
			    p is null || !ValidTime(p, clock) || !seen.Add(p)) return false;
			if (p.Year is { } year)
			{
				if (p.Weekday is not null || p.DayOffset != 0 || ResolveDate(calendar, p, year) is null) return false;
				continue;
			}

			var month = calendar.Months.FirstOrDefault(x => x.Alias == p.Month);
			if (month is null) return false;
			if (p.Weekday is null)
			{
				if (p.Day < 1 || p.Day > month.NormalDays) return false;
			}
			else if (!calendar.Weekdays.Contains(p.Weekday) || p.Day is not (-1 or 1 or 2 or 3 or 4))
			{
				return false;
			}
		}

		return true;
	}

	private static bool ValidTime(ZoneTimePattern pattern, IClock clock) =>
		pattern.Hour >= 0 && pattern.Hour < clock.HoursPerDay &&
		pattern.Minute >= 0 && pattern.Minute < clock.MinutesPerHour &&
		pattern.Second >= 0 && pattern.Second < clock.SecondsPerMinute &&
		pattern.DayOffset is >= -1 and <= 1;

	private static MudDate? ResolveDate(ICalendar calendar, ZoneTimePattern pattern, int year)
	{
		if (string.IsNullOrWhiteSpace(pattern.Month)) return null;
		Year generated;
		try
		{
			generated = calendar.CreateYear(year);
		}
		catch (Exception ex) when (ex is ArgumentOutOfRangeException or OverflowException)
		{
			// A neighbouring year may be outside this calendar algorithm's range.
			return null;
		}

		var month = generated.Months.FirstOrDefault(x => x.Alias.EqualTo(pattern.Month));
		if (month is null) return null;
		var day = pattern.Day;
		if (pattern.Weekday is { } weekday)
		{
			if (day is 0 or < -1 || day > month.Days || !calendar.Weekdays.Any(x => x.EqualTo(weekday))) return null;
			var occurrence = day;
			day = 0;
			for (var i = 1; i <= month.Days; i++)
			{
				if (month.NonWeekdays.Contains(i)) continue;
				var candidate = new MudDate(calendar, i, year, month, generated, false);
				if (!candidate.Weekday.EqualTo(weekday)) continue;
				if (occurrence != -1 && --occurrence != 0) continue;
				day = i;
				if (pattern.Day != -1) break;
			}
		}

		if (day < 1 || day > month.Days) return null;
		var date = new MudDate(calendar, day, year, month, generated, false);
		if (pattern.DayOffset != 0) date.AdvanceDays(pattern.DayOffset);
		return date;
	}

	private void Prepare(ICalendar calendar, int year)
	{
		var generated = calendar.CreateYear(year);
		if (ReferenceEquals(generated, _cachedYear)) return;
		var transitions = new List<Transition>();
		foreach (var rule in Rules)
		{
			var pattern = rule.Pattern;
			if (pattern.Year is { } once)
			{
				if (ResolveDate(calendar, pattern, once) is { } date)
					transitions.Add(new Transition(date, rule));
				continue;
			}

			// The earlier year covers southern summers and dates shifted across New Year.
			for (long y = (long)year - 2; y <= (long)year + 1; y++)
			{
				if (y is >= int.MinValue and <= int.MaxValue &&
				    ResolveDate(calendar, pattern, (int)y) is { } date)
					transitions.Add(new Transition(date, rule));
			}
		}

		_transitions = transitions.OrderByDescending(x => x.Date.Year)
			.ThenByDescending(x => x.Date.Month.TrueOrder)
			.ThenByDescending(x => x.Date.Day)
			.ThenByDescending(x => TimeKey(x.Rule.Pattern))
			.ThenByDescending(x => x.Rule.Pattern.Year.HasValue)
			.ToArray();
		_cachedYear = generated;
	}

	private static (int, int, int) TimeKey(ZoneTimePattern p) => (p.Hour, p.Minute, p.Second);

	public IMudTimeZone Resolve(IClock clock, ICalendar calendar, IMudTimeZone fallback, MudInstant? instant)
	{
		if (calendar.FeedClock != clock || calendar.CurrentDate is null) return fallback;
		var requested = instant?.ToMudDateTime(calendar, clock, clock.PrimaryTimezone);
		if (instant.HasValue && requested?.Date is null) return fallback;
		var date = requested?.Date ?? calendar.CurrentClockDate;
		var time = requested?.Time ?? clock.CurrentTime;
		Prepare(calendar, date.Year);
		foreach (var transition in _transitions)
		{
			if (transition.Date > date || !ValidTime(transition.Rule.Pattern, clock)) continue;
			if (!(transition.Date < date) &&
			    TimeKey(transition.Rule.Pattern).CompareTo((time.Hours, time.Minutes, time.Seconds)) > 0) continue;
			return clock.Timezones.Get(transition.Rule.TargetTimezoneId) ?? fallback;
		}

		return fallback;
	}
}
