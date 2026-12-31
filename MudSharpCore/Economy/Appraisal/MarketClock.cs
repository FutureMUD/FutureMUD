#nullable enable
using System.Globalization;
using MudSharp.Economy.Commerce;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Merits.Interfaces;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp.Economy.Appraisal;

/// <summary>A single market instant and reader, used for both sides of every survey comparison.</summary>
internal readonly record struct MarketClock(long MarketId, long CalendarId, long ClockId, long Now, long Day,
	long Hour, decimal Decay, decimal Memory)
{
	internal static bool TryGet(IMarket market, ICharacter reader, out MarketClock clock)
	{
		clock = default;
		try
		{
			var time = CommercialTime.From(market.EconomicZone);
			var date = time.Date;
			var hour = time.Minute * date.Clock.MinutesPerHour;
			if (time.Day <= 0 || hour <= 0 || date.Calendar.Id <= 0 || date.Clock.Id <= 0 ||
			    date.Clock.Id != market.EconomicZone.FinancialPeriodReferenceClock?.Id ||
			    date.Calendar.Id != market.EconomicZone.FinancialPeriodReferenceCalendar?.Id)
			{
				return false;
			}

			var world = reader.Gameworld;
			if (!decimal.TryParse(world.GetStaticConfiguration("MarketKnowledgeDecayStagesPerDay"),
				    NumberStyles.Float, CultureInfo.InvariantCulture, out var rate) || rate < 0)
			{
				return false;
			}

			var merits = reader.Merits.OfType<IMarketMemoryMerit>().Where(x => x.Applies(reader)).Take(2).ToArray();
			if (merits.Length > 1)
			{
				world.SystemMessage($"Character #{reader.Id} has conflicting Market Memory merits. Using ordinary decay.", true);
			}

			clock = new MarketClock(market.Id, date.Calendar.Id, date.Clock.Id, time.Now, time.Day, hour, rate,
				merits is [{ DecayMultiplier: > 0 } merit] ? merit.DecayMultiplier : 1m);
			return true;
		}
		catch (Exception e) when (e is CommercialRefusal or ArgumentException or OverflowException)
		{
			return false;
		}
	}

	internal MarketSurvey Stamp(Difficulty stage) => new(MarketId, CalendarId, ClockId, Now, stage);

	internal bool Compatible(MarketSurvey survey) =>
		survey.IsValid && survey.MarketId == MarketId && survey.ClockId == ClockId &&
		survey.CalendarId == CalendarId && survey.Ticks <= Now && Day > 0 &&
		decimal.Floor(survey.Ticks / (decimal)Day) is >= int.MinValue and <= int.MaxValue;

	internal static string? SurveyDate(MarketSurvey survey, ICalendar? calendar, IClock? clock)
	{
		if (calendar is null || clock is null || survey.ClockId != clock.Id || survey.CalendarId != calendar.Id)
		{
			return null;
		}

		try
		{
			var date = new MudInstant(survey.Ticks).ToMudDateTime(calendar, clock);
			return date.Date is null ? null : date.ToString(CalendarDisplayMode.Long, TimeDisplayTypes.Short);
		}
		catch (Exception e) when (e is ArgumentException or OverflowException or DivideByZeroException)
		{
			return null;
		}
	}

	internal decimal DaysSince(MarketSurvey survey) => ((decimal)Now - survey.Ticks) / Day;

	internal decimal Age(MarketSurvey survey)
	{
		if (!Compatible(survey))
		{
			return (decimal)Difficulty.Impossible;
		}

		try
		{
			// Multiply before dividing so an exact stage boundary stays exact even on non-Earth clocks.
			return Math.Min((decimal)Difficulty.Impossible, (decimal)survey.Stage +
				((decimal)Now - survey.Ticks) * Decay * Memory / Day);
		}
		catch (OverflowException)
		{
			return (decimal)Difficulty.Impossible;
		}
	}

	internal Difficulty Base(MarketSurvey? survey) => survey is { } value
		? (Difficulty)(int)decimal.Floor(Age(value))
		: Difficulty.Impossible;

	internal bool Improves(MarketSurvey candidate, MarketSurvey? existing) =>
		Age(candidate) < (existing is { } old ? Age(old) : (decimal)Difficulty.Impossible);
}
