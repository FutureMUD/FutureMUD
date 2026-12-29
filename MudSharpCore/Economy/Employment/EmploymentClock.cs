using System.Globalization;
using MudSharp.Arenas;
using MudSharp.Community;
using MudSharp.Economy.Property;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

#nullable enable

namespace MudSharp.Economy.Employment;

internal static class EmploymentClock
{
	private static readonly DateTime EncodedEpoch = DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Utc);
	private static readonly long MaxEncodedSeconds = (DateTime.MaxValue.Ticks - DateTime.MinValue.Ticks) / TimeSpan.TicksPerSecond;

	public static IEconomicZone? EconomicZone(IEmploymentHost host)
	{
		return host switch
		{
			IShop shop => shop.EconomicZone,
			IAuctionHouse auctionHouse => auctionHouse.EconomicZone,
			ICombatArena arena => arena.EconomicZone,
			IBank bank => bank.EconomicZone,
			IStable stable => stable.EconomicZone,
			IHotel hotel => hotel.EconomicZone,
			IClan clan => ResolveClanEconomicZone(clan),
			_ => host.Market?.EconomicZone
		};
	}

	private static IEconomicZone? ResolveClanEconomicZone(IClan clan)
	{
		if (clan is not IHaveFuturemud haveFuturemud)
		{
			return null;
		}

		var gameworld = haveFuturemud.Gameworld;
		if (gameworld is null)
		{
			return null;
		}

		return (gameworld.EconomicZones ?? Enumerable.Empty<IEconomicZone>())
		       .FirstOrDefault(x => x.ControllingClan == clan) ??
		       (gameworld.Properties ?? Enumerable.Empty<IProperty>())
		       .FirstOrDefault(x =>
			       x.Lease?.Leaseholder is IClan leaseholder && leaseholder.Id == clan.Id ||
			       x.PropertyOwners.Any(y =>
				       y.Owner is IClan ownerClan &&
				       ownerClan.Id == clan.Id))?.EconomicZone;
	}

	public static DateTimeOffset CurrentInstant(IEmploymentHost host)
	{
		var current = CurrentDateTime(host);
		if (current?.Date is null)
		{
			return DateTimeOffset.UtcNow;
		}

		return FromMudDateTime(current);
	}

	public static MudDateTime? CurrentDateTime(IEmploymentHost host)
	{
		if (host is IClan { Calendar: not null } clan)
		{
			return clan.Calendar.CurrentDateTime;
		}

		return EconomicZone(host)?.FinancialPeriodReferenceCalendar?.CurrentDateTime;
	}

	public static DateTimeOffset FromMudDateTime(MudDateTime dateTime)
	{
		return FromInstant(MudInstant.FromMudDateTime(dateTime), OffsetDays(dateTime.Calendar));
	}

	// Existing worlds keep the original encoding. A historical setting can place its signed
	// game times inside the date column's range without changing the time of day or calendar.
	internal static int OffsetDays(ICalendar? calendar) =>
		calendar?.Gameworld?.GetStaticInt("EmploymentClockOffsetDays") ?? 0;

	internal static DateTimeOffset FromInstant(MudInstant instant, int offsetDays = 0)
	{
		if (instant.IsNever)
		{
			return DateTimeOffset.UtcNow;
		}

		var seconds = (long)Math.Clamp((decimal)instant.Ticks + offsetDays * 86400L, 0m, MaxEncodedSeconds);
		return new DateTimeOffset(EncodedEpoch.AddTicks(seconds * TimeSpan.TicksPerSecond), TimeSpan.Zero);
	}

	public static bool IsEncodedInstant(DateTimeOffset instant)
	{
		return instant.UtcDateTime.Year < 1900;
	}

	public static DateTimeOffset NormaliseLoadedInstant(IEmploymentHost host, DateTime value)
	{
		var offset = new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Utc));
		return EconomicZone(host) is not null && !IsEncodedInstant(offset)
			? CurrentInstant(host)
			: offset;
	}

	public static DateTimeOffset? NormaliseLoadedInstant(IEmploymentHost host, DateTime? value)
	{
		return value.HasValue ? NormaliseLoadedInstant(host, value.Value) : null;
	}

	public static MudDateTime? ToMudDateTime(IEmploymentHost host, DateTimeOffset instant)
	{
		if (host is IClan { Calendar: not null } clan && IsEncodedInstant(instant))
		{
			var clock = clan.Calendar.FeedClock;
			var seconds = instant.UtcDateTime.Ticks / TimeSpan.TicksPerSecond - OffsetDays(clan.Calendar) * 86400L;
			return new MudInstant(
					MudInstant.CurrentEpoch,
					seconds,
					clan.Calendar.Id,
					clock.Id)
				.ToMudDateTime(
					clan.Calendar,
					clock,
					clock.PrimaryTimezone);
		}

		var zone = EconomicZone(host);
		if (zone?.FinancialPeriodReferenceCalendar is null || zone.FinancialPeriodReferenceClock is null ||
		    !IsEncodedInstant(instant))
		{
			return null;
		}

		var zoneSeconds = instant.UtcDateTime.Ticks / TimeSpan.TicksPerSecond -
		                  OffsetDays(zone.FinancialPeriodReferenceCalendar) * 86400L;
		return new MudInstant(
				MudInstant.CurrentEpoch,
				zoneSeconds,
				zone.FinancialPeriodReferenceCalendar.Id,
				zone.FinancialPeriodReferenceClock.Id)
			.ToMudDateTime(
				zone.FinancialPeriodReferenceCalendar,
				zone.FinancialPeriodReferenceClock,
				zone.FinancialPeriodTimezone);
	}

	public static string DescribeInstant(IEmploymentHost host, DateTimeOffset instant, ICharacter? voyeur)
	{
		var dateTime = ToMudDateTime(host, instant);
		if (dateTime?.Date is not null)
		{
			return dateTime.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short);
		}

		return instant.ToString("g", (IFormatProvider?)voyeur ?? CultureInfo.InvariantCulture);
	}
}
