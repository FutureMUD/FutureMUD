using System.Globalization;
using MudSharp.Database;
using MudSharp.GameItems.Interfaces;
using FoodAgeCheckpoint = MudSharp.Models.FoodAgeCheckpoint;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;

#nullable enable

namespace MudSharp.GameItems;

/// <summary>
/// One continuous timeline per world. UTC ticks are the origin so legacy lots keep their earned age.
/// No item has to be online or individually scheduled for elapsed time to count.
/// </summary>
internal sealed class FoodAgeClock
{
	private readonly long _start;
	private readonly DateTime _boot;
	private readonly Func<TimeSpan>? _running;
	private readonly ICalendar? _calendar;
	private readonly long _initialSeconds;
	private readonly bool _persist;
	private long _highWater;
	private sealed record Storage(bool Room, ITag LocationTag, double Rate, ITag? FoodTag);
	private Storage[] _storage = [];
	public bool UsesRooms { get; private set; }

	internal FoodAgeClock(DateTime utcNow, FoodAgeCheckpoint? saved, Func<TimeSpan>? running,
		ICalendar? calendar = null)
	{
		_boot = utcNow;
		_running = running;
		_calendar = calendar;
		_persist = saved is not null || calendar is not null || running is not null;
		_start = saved?.AgeTicks ?? utcNow.Ticks;
		if (calendar is not null)
		{
			var current = GameSeconds();
			_initialSeconds = saved?.CalendarId == calendar.Id ? saved.GameSeconds ?? current : current;
		}
		else if (running is null && saved is not null)
		{
			_start += Math.Max(0, (utcNow - saved.SavedUtc).Ticks);
		}
		_highWater = _start;
	}

	private long GameSeconds() => MudInstant.FromLegacyState(_calendar!).Ticks;

	internal long Now(DateTime utcNow)
	{
		if (!_persist) return utcNow.Ticks;
		var delta = _calendar is null ? (_running?.Invoke() ?? utcNow - _boot).Ticks :
			checked((GameSeconds() - _initialSeconds) * TimeSpan.TicksPerSecond);
		return _highWater = Math.Max(_highWater, checked(_start + delta));
	}

	internal void Save(FoodAgeCheckpoint row, DateTime utcNow)
	{
		row.AgeTicks = Now(utcNow);
		row.SavedUtc = utcNow;
		row.CalendarId = _calendar?.Id;
		// A calendar correction backwards must not cause the same interval to be charged twice.
		row.GameSeconds = _calendar is null ? null : _initialSeconds + (row.AgeTicks - _start) / TimeSpan.TicksPerSecond;
	}

	public void Checkpoint()
	{
		if (!_persist) return;
		using (new FMDB())
		{
			var row = FMDB.Context.FoodAgeCheckpoints.Find(1) ??
				FMDB.Context.FoodAgeCheckpoints.Add(new FoodAgeCheckpoint { Id = 1 }).Entity;
			Save(row, DateTime.UtcNow);
			FMDB.Context.SaveChanges();
		}
	}

	public static FoodAgeClock Load(IFuturemud world)
	{
		using (new FMDB())
		{
			var clock = ParseClock(world, world.GetStaticConfiguration("PreparedFoodClock"),
				FMDB.Context.FoodAgeCheckpoints.Find(1));
			clock._storage = ParseStorage(world, world.GetStaticConfiguration("PreparedFoodStorageRates")).ToArray();
			clock.UsesRooms = clock._storage.Any(x => x.Room);
			return clock;
		}
	}

	public static void Validate(IFuturemud world, string key, string value)
	{
		if (key == "PreparedFoodClock") ParseClock(world, value, null);
		else _ = ParseStorage(world, value).ToArray();
	}

	private static FoodAgeClock ParseClock(IFuturemud world, string value, FoodAgeCheckpoint? saved)
	{
		var input = new StringStack(value.Trim());
		var mode = input.PopSpeech().ToLowerInvariant();
		if (mode == "realtime" && input.IsFinished) return new(DateTime.UtcNow, saved, null);
		if (mode == "runningtime" && input.IsFinished)
		{
			var started = TimeProvider.System.GetTimestamp();
			return new(DateTime.UtcNow, saved, () => TimeProvider.System.GetElapsedTime(started));
		}
		if (mode == "gametime" && long.TryParse(input.SafeRemainingArgument, out var id) &&
		    world.Calendars.Get(id) is { FeedClock: not null } calendar)
			return new(DateTime.UtcNow, saved, null, calendar);
		throw new FormatException("Use RealTime, RunningTime or GameTime followed by a valid calendar ID.");
	}

	private static IEnumerable<Storage> ParseStorage(IFuturemud world, string value)
	{
		foreach (var line in value.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
		{
			var input = new StringStack(line);
			var type = input.PopSpeech().ToLowerInvariant();
			var location = world.Tags.GetByIdOrName(input.PopSpeech());
			var number = input.PopSpeech();
			var anyFood = input.IsFinished;
			var food = anyFood ? null : world.Tags.GetByIdOrName(input.SafeRemainingArgument);
			if (type is not ("container" or "room") || location is null || !anyFood && food is null ||
			    !double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out var rate) ||
			    !double.IsFinite(rate) || rate < 0 || rate > 100)
				throw new FormatException("Use one rule per line, container|room <tag> <rate 0-100> [food tag].");
			yield return new(type == "room", location, rate, food);
		}
	}

	public double Rate(IGameItem item)
	{
		if (_storage.Length == 0) return item.TimeRateMultiplier(ItemTimeRateType.PreparedFoodFreshness);
		var outer = item;
		while (outer.ContainedIn is { } parent)
		{
			foreach (var modifier in parent.Components.OfType<IItemTimeRateModifier>())
			{
				if (modifier.RateMultiplierFor(ItemTimeRateType.PreparedFoodFreshness) is { } rate)
					return double.IsFinite(rate) ? Math.Max(0, rate) : 0;
			}
			foreach (var rule in _storage)
			{
				if (!rule.Room && parent.IsA(rule.LocationTag) && (rule.FoodTag is null || item.IsA(rule.FoodTag)))
					return rule.Rate;
			}
			outer = parent;
		}

		// A cellar preserves stock left there. A customer carrying food through it gets no benefit.
		if (outer is GameItem { DirectLocation: { } room })
		{
			foreach (var rule in _storage)
			{
				if (rule.Room && room.IsA(rule.LocationTag) && (rule.FoodTag is null || item.IsA(rule.FoodTag)))
					return rule.Rate;
			}
		}
		return 1;
	}
}
