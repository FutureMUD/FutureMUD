using MudSharp.Celestial;
using MudSharp.Character;
using MudSharp.Climate;
using MudSharp.FutureProg;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Time;
using MudSharp.Work.Foraging;
using System.Collections.Generic;

namespace MudSharp.Construction
{
    public interface IZone : ILocation, IProgVariable
    {
        IShard Shard { get; }
        IMudTimeZone TimeZoneAt(IClock clock, MudInstant instant);
        IReadOnlyList<ZoneTimeRule> TimeZoneRules(IClock clock);
        IRoom DefaultRoom { get; }
        new IEnumerable<IRoom> Rooms { get; }

        GeographicCoordinate Geography { get; }
        double AmbientLightPollution { get; }
        long P { get; }
        double CurrentLightLevel { get; }
        void RecalculateLightLevel();
        string DescribeSky { get; }

        IEditableZone GetEditableZone { get; }
        IForagableProfile ForagableProfile { get; }
        void Register(IRoom room);
        void Unregister(IRoom room);
        void CalculateCoordinates();
        TimeOfDay CurrentTimeOfDay { get; }
        string ShowToBuilder(ICharacter builder);
        void InitialiseCelestials();
        void DeregisterCelestials();
    }

    public interface IEditableZone : IZone
    {
        new double AmbientLightPollution { get; set; }
        new GeographicCoordinate Geography { get; set; }
        // Base assignments only. Use TimeZone or TimeZoneAt for the active offset.
        Dictionary<IClock, IMudTimeZone> TimeZones { get; }
        void SetTimeZoneRules(IClock clock, IReadOnlyList<ZoneTimeRule> rules);
        new IForagableProfile ForagableProfile { get; set; }
        void SetName(string name);
        new IWeatherController WeatherController { get; set; }
    }
}
