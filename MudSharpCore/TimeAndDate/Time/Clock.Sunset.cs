#nullable enable

using System.Globalization;
using System.Xml;
using MudSharp.Celestial;

namespace MudSharp.TimeAndDate.Time;

public partial class Clock
{
	private sealed record SunsetReference(int Minutes, long? ZoneId)
	{
		public static SunsetReference? Load(XElement? element)
		{
			if (element is null) return null;
			if ((int?)element.Attribute("minutes") is not int minutes || minutes is < 0 or >= 1440)
				throw new XmlException("Sunset must specify a minute within the civil day.");

			return new SunsetReference(minutes, (long?)element.Attribute("zone"));
		}

		public XElement Save() => new("Sunset", new XAttribute("minutes", Minutes),
			ZoneId is { } id ? new XAttribute("zone", id) : null);
	}

	private SunsetReference? _sunset;
	private (ICelestialObject Sun, GeographicCoordinate Observer, MudInstant Midnight, int Seconds)? _sunsetCache;
	private bool HasCivilUnits => HoursPerDay == 24 && MinutesPerHour == 60 && SecondsPerMinute == 60;

	private int SunsetSeconds(SunsetReference reference)
	{
		var fallback = reference.Minutes * 60;
		if (reference.ZoneId is not { } id || Gameworld?.Zones is not { } zones) return fallback;
		var zone = id == 0 ? zones.OrderBy(x => x.Id).FirstOrDefault() : zones.Get(id);
		if (zone?.Geography is not { } observer ||
		    zone.Celestials.FirstOrDefault(AstronomicalEventService.IsSolar) is not ICelestialTimeContext source ||
		    source.Clock is not { HoursPerDay: 24, MinutesPerHour: 60, SecondsPerMinute: 60 } ||
		    source.Calendar?.CurrentInstant is not { IsNever: false } now)
			return fallback;

		// Use the sun's own date even when this is a secondary clock with no calendar.
		const int day = 86400;
		var local = zone.Clocks.Contains(this) ? zone.TimeZone(this) : PrimaryTimezone;
		var offset = ((local.OffsetHours - PrimaryTimezone.OffsetHours) * 60 +
		              local.OffsetMinutes - PrimaryTimezone.OffsetMinutes) * 60;
		var midnight = now.AddSeconds(-(((now.Ticks + offset) % day + day) % day));
		var sun = (ICelestialObject)source;
		if (_sunsetCache is { } cache && cache.Sun == sun && cache.Observer == observer &&
		    cache.Midnight.Equals(midnight))
			return cache.Seconds;

		// The physical search starts sampling one second after its argument.
		var seconds = fallback;
		if (AstronomicalEventService.Instance.TryFindNextForCelestial(AstronomicalEventType.Sunset,
			    midnight.AddSeconds(-2), 1, sun, observer, out var sunset, out _) &&
		    sunset.Ticks - midnight.Ticks is >= 0 and < day)
			seconds = (int)(sunset.Ticks - midnight.Ticks);

		_sunsetCache = (sun, observer, midnight, seconds);
		return seconds;
	}

	private string DescribeSunset(ICharacter actor)
	{
		if (_sunset is null) return "off";
		var time = $"{_sunset.Minutes / 60:D2}:{_sunset.Minutes % 60:D2}".ColourValue();
		if (!HasCivilUnits) return "Inactive (requires a 24 × 60 × 60 clock)".ColourError();
		return _sunset.ZoneId switch
		{
			null => $"fixed at {time}",
			0 => $"first zone, fallback {time}",
			long id => $"zone #{id.ToString("N0", actor).ColourValue()}, fallback {time}"
		};
	}

	private bool BuildingCommandSunset(ICharacter actor, StringStack command)
	{
		var mode = command.PopForSwitch();
		if (mode != "off" && !HasCivilUnits)
		{
			actor.OutputHandler.Send("Sunset displays require a clock with 24 hours of 60 minutes of 60 seconds.");
			return false;
		}

		switch (mode)
		{
			case "here" when command.IsFinished:
				_sunset = new SunsetReference(_sunset?.Minutes ?? 1080, actor.Location.Zone.Id);
				break;
			case "fixed" when TimeOnly.TryParseExact(command.SafeRemainingArgument, "HH:mm",
				CultureInfo.InvariantCulture, DateTimeStyles.None, out var time):
				_sunset = new SunsetReference(time.Hour * 60 + time.Minute, null);
				break;
			case "off" when command.IsFinished:
				_sunset = null;
				break;
			default:
				actor.OutputHandler.Send($"Use {"clock set sunset here|fixed <HH:mm>|off".ColourCommand()}.");
				return false;
		}

		_sunsetCache = null;
		Changed = true;
		actor.OutputHandler.Send($"The clock's sunset reference is now {DescribeSunset(actor)}.");
		return true;
	}
}
