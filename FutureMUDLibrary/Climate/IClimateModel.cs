using MudSharp.Celestial;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MudSharp.Climate
{
    public interface IClimateModel : IEditableItem
    {
        string Description { get; }
        IWeatherEvent HandleWeatherTick(IWeatherEvent currentWeather, ISeason currentSeason, TimeOfDay currentTime, int consecutiveUnchangedPeriods);
        IWeatherEvent HandleWeatherTick(IWeatherEvent currentWeather, ISeason currentSeason, TimeOfDay currentTime, int consecutiveUnchangedPeriods, Func<double> nextRandom);
		/// <summary>Sample plausible conditions for an uncertain reading without applying startup preferences.</summary>
		IWeatherEvent SampleWeather(ISeason season, TimeOfDay time, Func<double> nextRandom) =>
			HandleWeatherTick(null, season, time, 0, nextRandom);
        /// <summary>
        /// The number of in-character minutes between checking for weather changes
        /// </summary>
        int MinuteProcessingInterval { get; }

        /// <summary>
        /// The minimum number of in-character minutes between flavour echoes for current weather being sent
        /// </summary>
        int MinimumMinutesBetweenFlavourEchoes { get; }

        /// <summary>
        /// The chance (0.0-1.0) of a flavour echo being issued every in-character minute
        /// </summary>
        double MinuteFlavourEchoChance { get; }

        IEnumerable<IWeatherEvent> PermittedTransitions(IWeatherEvent currentEvent, ISeason currentSeason, TimeOfDay timeOfDay);
        IClimateModel Clone(string name);
        IEnumerable<ISeason> Seasons { get; }
        IEnumerable<IWeatherEvent> WeatherEvents { get; }

    }
}
