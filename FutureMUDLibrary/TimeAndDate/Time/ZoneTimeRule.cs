#nullable enable

using MudSharp.Construction;

namespace MudSharp.TimeAndDate.Time;

/// <summary>
/// A null year repeats annually. Day is a day number, or the occurrence of Weekday (-1 for last).
/// DayOffset moves that date to the primary clock day after conversion at authoring time.
/// </summary>
public sealed record ZoneTimePattern(int? Year, string Month, int Day, string? Weekday,
	int DayOffset, int Hour, int Minute, int Second);

public sealed record ZoneTimeRule(long CalendarId, long TargetTimezoneId, ZoneTimePattern Pattern);

public static class ZoneTimeExtensions
{
	/// <summary>Render a historical or future value with the offset in force at its own instant.</summary>
	public static MudDateTime InZone(this MudDateTime value, IZone zone)
	{
		if (value.Date is null) return value;
		var clock = value.Clock;
		var timezone = zone.TimeZoneRules(clock) is { Count: > 0 }
			? zone.TimeZoneAt(clock, MudInstant.FromMudDateTime(value))
			: zone.TimeZone(clock);
		return value.GetByTimeZone(timezone);
	}
}
