using MudSharp.Celestial;
using MudSharp.Climate;
using MudSharp.Form.Material;
using MudSharp.Construction.Boundary;
using MudSharp.Database;
using MudSharp.Framework.Revision;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;
using MudSharp.Work.Foraging;

namespace MudSharp.Construction;

public class Zone : Location, IEditableZone
{
    protected readonly All<IRoom> _rooms = new();

    protected readonly Dictionary<ICelestialObject, CelestialInformation> CelestialInfo =
        new();

    private readonly Dictionary<ICelestialObject, double> LightLevelDictionary =
        new();

    private readonly Dictionary<IClock, ZoneTimeSchedule> _schedules = new();

    private double _ambientLightPollution;

    private GeographicCoordinate _geography;

    public override IEnumerable<IRoom> Rooms => _rooms;

    public Zone(MudSharp.Models.Zone zone, IFuturemud game) : base(game)
    {
        _noSave = true;
        _id = zone.Id;
        _name = zone.Name;
        _defaultRoomId = zone.DefaultRoomId;
        Shard = game.Shards.Get(zone.ShardId);
        AmbientLightPollution = zone.AmbientLightPollution;
        Geography = new GeographicCoordinate(zone.Latitude, zone.Longitude, zone.Elevation,
            Shard.SphericalRadiusMetres);
        _foragableProfileId = zone.ForagableProfileId ?? 0;

        TimeZones = new Dictionary<IClock, IMudTimeZone>();
        foreach (ZonesTimezones timezone in zone.ZonesTimezones)
        {
            var clock = Gameworld.Clocks.Get(timezone.ClockId);
            // Older worlds can retain a binding to a deleted timezone. Treat it
            // like a missing binding, including when this zone is next saved.
            if (clock == null) continue;
            TimeZones.Add(clock, clock.Timezones.Get(timezone.TimezoneId) ?? clock.PrimaryTimezone);
            if (!string.IsNullOrWhiteSpace(timezone.TransitionRules))
            {
                _schedules[clock] = ZoneTimeSchedule.Load(timezone.TransitionRules);
            }
        }

        foreach (IClock clock in Clocks.Where(x => !TimeZones.ContainsKey(x)))
        {
            TimeZones[clock] = clock.PrimaryTimezone;
        }

        WeatherController = Gameworld.WeatherControllers.Get(zone.WeatherControllerId ?? 0L);

        InitialiseCelestials();
        Shard.Register(this);
        _noSave = false;
        //LoadEffects();
    }

    public override string FrameworkItemType => "Zone";

    public IShard Shard { get; }

    private long? _defaultRoomId;
    public IRoom DefaultRoom => _rooms.Get(_defaultRoomId ?? 0L) ?? Rooms.FirstOrDefault();

    public long P => Shard.Id;

    public double AmbientLightPollution
    {
        get => _ambientLightPollution;
        set
        {
            _ambientLightPollution = value;
            if (!_noSave)
            {
                Changed = true;
            }
        }
    }

    public TimeOfDay CurrentTimeOfDay
    {
        get
        {
            CelestialInformation sunPosition = Celestials.FirstOrDefault(x => x.CelestialAngleIsUsedToDetermineTimeOfDay)
                                        ?.CurrentPosition(Geography);
            if (sunPosition == null)
            {
                return TimeOfDay.Night;
            }

            if (sunPosition.LastAscensionAngle > 0.05)
            {
                if (sunPosition.Direction == CelestialMoveDirection.Ascending)
                {
                    return TimeOfDay.Morning;
                }

                return TimeOfDay.Afternoon;
            }

            // 12 degrees below horizon is a good general measure of the beginning of dawn or end of dusk
            if (sunPosition.LastAscensionAngle < -0.20944)
            {
                return TimeOfDay.Night;
            }

            if (sunPosition.Direction == CelestialMoveDirection.Ascending)
            {
                return TimeOfDay.Dawn;
            }

            return TimeOfDay.Dusk;
        }
    }

    // TODO - weather effects
    public double CurrentLightLevel { get; private set; }

    public void RecalculateLightLevel()
    {
        CurrentLightLevel = AmbientLightPollution + LightLevelDictionary.Sum(x => x.Value) +
                            EffectsOfType<IAreaLightEffect>(x => x.Applies()).Sum(x => x.AddedLight);
    }

    public void Register(IRoom room)
    {
        _rooms.Add(room);
        Shard.Register(room);
		if (_defaultRoomId is null)
		{
			_defaultRoomId = room.Id;
			if (!_noSave) Changed = true;
		}
    }

    public void Unregister(IRoom room)
    {
        _rooms.Remove(room);
        Shard.Unregister(room);
		if (_defaultRoomId == room.Id)
		{
			_defaultRoomId = Rooms.FirstOrDefault()?.Id;
			if (!_noSave) Changed = true;
		}
    }

    public GeographicCoordinate Geography
    {
        get => _geography;
        set
        {
            _geography = value;
            Changed = true;
        }
    }

    public override CelestialInformation GetInfo(ICelestialObject celestial)
    {
        return CelestialInfo.ContainsKey(celestial) ? CelestialInfo[celestial] : null;
    }

    public void SetName(string name)
    {
        _name = name;
        Changed = true;
    }

    public override void Enter(ICharacter movingCharacter, IRoomExit exit = null, bool noSave = false,
        RoomLayer roomLayer = RoomLayer.GroundLevel)
    {
        base.Enter(movingCharacter, exit);
        Shard.Enter(movingCharacter, exit);
    }

    public override void Leave(ICharacter movingCharacter)
    {
        base.Leave(movingCharacter);
        Shard.Leave(movingCharacter);
    }

    public override void Extract(IGameItem thing)
    {
        base.Extract(thing);
        Shard.Extract(thing);
    }

    public override void Insert(IGameItem thing, bool newStack)
    {
        base.Insert(thing, newStack);
        Shard.Insert(thing, newStack);
    }

    public override IEnumerable<ICalendar> Calendars => Shard.Calendars;

    public override IEnumerable<ICelestialObject> Celestials => Shard.Celestials;

    public override IEnumerable<IClock> Clocks => Shard.Clocks;

    private IWeatherController _weather;

    public override IWeatherController WeatherController
    {
        get => _weather;
        set
        {
			if (ReferenceEquals(_weather, value)) return;
			using var exposureChange = EnvironmentalExposureService.ChangingDefinitions(Gameworld);
            _weather = value;
			foreach (var room in Rooms.OfType<Room>()) room.RefreshWeatherSubscriptions();
            Changed = true;
        }
    }

    public override IMudTimeZone TimeZone(IClock whichClock) => ResolveTimeZone(whichClock ?? Clocks.First(), null);

    public IMudTimeZone TimeZoneAt(IClock clock, MudInstant instant) => ResolveTimeZone(clock, instant);

    public IReadOnlyList<ZoneTimeRule> TimeZoneRules(IClock clock) =>
        _schedules.TryGetValue(clock, out var schedule) ? schedule.Rules : [];

    public void SetTimeZoneRules(IClock clock, IReadOnlyList<ZoneTimeRule> rules)
    {
        if (!TimeZones.ContainsKey(clock) || !ZoneTimeSchedule.ValidRules(Shard, clock, rules))
        {
            throw new ArgumentException("Invalid timezone transitions for this zone and clock.", nameof(rules));
        }

        if (rules.Count == 0)
        {
            _schedules.Remove(clock);
        }
        else
        {
            _schedules[clock] = new ZoneTimeSchedule(rules);
        }

        Changed = true;
    }

    private IMudTimeZone ResolveTimeZone(IClock clock, MudInstant? instant)
    {
        if (!TimeZones.TryGetValue(clock, out var baseline))
            throw new ApplicationException("Zone.TimeZone was asked for a clock it doesn't have.");
        if (!_schedules.TryGetValue(clock, out var schedule) || schedule.Rules.Count == 0)
            return baseline;

        var calendar = Calendars.FirstOrDefault(x => x.Id == schedule.Rules[0].CalendarId);
        return calendar == null ? baseline : schedule.Resolve(clock, calendar, baseline, instant);
    }

    public override MudDate Date(ICalendar whichCalendar)
    {
        if (Calendars.Contains(whichCalendar))
        {
            return Calendars.First(x => x == whichCalendar).CurrentDate.GetDateByTime(Time(whichCalendar.FeedClock));
        }

        return Calendars.First().CurrentDate.GetDateByTime(Time(Calendars.First().FeedClock));
    }

    public Dictionary<IClock, IMudTimeZone> TimeZones { get; protected set; }

    public override MudTime Time(IClock whichClock)
    {
        var clock = Clocks.Contains(whichClock) ? whichClock : Clocks.First();
        return clock.CurrentTime.GetTimeByTimezone(TimeZone(clock));
    }

    public string DescribeSky => Shard.DescribeSky(CurrentLightLevel);

    public IEditableZone GetEditableZone => this;

    public override void Save()
    {
        using (new FMDB())
        {
            Models.Zone dbzone = FMDB.Context.Zones.Find(Id);
			_defaultRoomId = DefaultRoom?.Id;
            dbzone.DefaultRoomId = _defaultRoomId;
            dbzone.AmbientLightPollution = AmbientLightPollution;
            dbzone.Latitude = Geography.Latitude;
            dbzone.Longitude = Geography.Longitude;
            dbzone.Elevation = Geography.Elevation;
            dbzone.Name = Name;
            dbzone.ForagableProfileId = ForagableProfile?.Id;
            dbzone.WeatherControllerId = WeatherController?.Id;
            // TimezoneId is part of the key. Only replace a row if its base assignment changes.
            var bindings = FMDB.Context.ZonesTimezones.Where(x => x.ZoneId == Id).ToList();
            foreach (var (clock, baseline) in TimeZones)
            {
                var binding = bindings.FirstOrDefault(x => x.ClockId == clock.Id && x.TimezoneId == baseline.Id);
                if (binding == null)
                {
                    binding = new ZonesTimezones { ZoneId = Id, ClockId = clock.Id, TimezoneId = baseline.Id };
                    FMDB.Context.ZonesTimezones.Add(binding);
                }
                else
                {
                    bindings.Remove(binding);
                }

                binding.TransitionRules = ZoneTimeSchedule.Serialize(TimeZoneRules(clock));
            }

            FMDB.Context.ZonesTimezones.RemoveRange(bindings);
            FMDB.Context.SaveChanges();
        }

        Changed = false;
    }

    public static void RegisterPerceivableType(IFuturemud gameworld)
    {
        gameworld.RegisterPerceivableType("Zone", id => gameworld.Zones.Get(id));
    }

    public void InitialiseCelestials()
    {
        DeregisterCelestials();
        CelestialInfo.Clear();
        LightLevelDictionary.Clear();
        foreach (ICelestialObject celestial in Celestials)
        {
            celestial.MinuteUpdateEvent -= celestial_MinuteUpdateEvent;
            celestial.MinuteUpdateEvent += celestial_MinuteUpdateEvent;
            CelestialInfo[celestial] = celestial.ReturnNewCelestialInformation(this, null, Geography);
            LightLevelDictionary[celestial] = celestial.CurrentIllumination(Geography);
        }

        RecalculateLightLevel();
    }

    public void DeregisterCelestials()
    {
        foreach (ICelestialObject celestial in CelestialInfo.Keys)
        {
            celestial.MinuteUpdateEvent -= celestial_MinuteUpdateEvent;
            (celestial as IAuthoredCelestial)?.ForgetSubscriber(this);
        }
    }

    private void celestial_MinuteUpdateEvent(ICelestialObject sender)
    {
        CelestialInfo[sender] = sender.ReturnNewCelestialInformation(this, CelestialInfo[sender], Geography);
        LightLevelDictionary[sender] = sender.CurrentIllumination(Geography);
        RecalculateLightLevel();
    }

    public IRoom DetermineRoomByCoordinates(int x, int y, int z)
    {
        return Shard.DetermineRoomByCoordinates(x, y, z);
    }

    public IRoom DetermineRoomByDirection(IRoom fromRoom, CardinalDirection direction)
    {
        return Shard.DetermineRoomByDirection(fromRoom, direction);
    }

    public void PostLoadSetup()
    {
        _noSave = true;
        // Insert anything that needs to happen after all rooms are loaded
        _noSave = false;
    }

    private void RoomCoordinateVisitor(IRoom c, int x, int y, int z, ref HashSet<IRoom> alreadyTouched)
    {
        c.SetCoordinates(x, y, z);
        alreadyTouched.Add(c);
        foreach (IRoomExit exit in c.ExitsFor(null))
        {
            if (alreadyTouched.Contains(exit.Destination))
            {
                continue;
            }

            RoomCoordinateVisitor(
                exit.Destination,
                x + exit.OutboundDirection.Eastness() - exit.OutboundDirection.Westness(),
                y + exit.OutboundDirection.Northness() - exit.OutboundDirection.Southness(),
                z + exit.OutboundDirection.Upness() - exit.OutboundDirection.Downness(),
                ref alreadyTouched
            );
        }
    }

    public void CalculateCoordinates()
    {
        HashSet<IRoom> alreadyTouched = new();
        if (!Rooms.Any())
        {
            return;
        }

        RoomCoordinateVisitor(DefaultRoom ?? Rooms.First(), 0, 0, 0, ref alreadyTouched);
        IEnumerable<IRoom> zoneRooms = Rooms;
        List<IRoom> missingRooms = zoneRooms.Where(x => !alreadyTouched.Contains(x)).ToList();
        if (missingRooms.Any())
        {
            Console.WriteLine(
                $"Warning: The following rooms in zone {Id:N0} ({Name}) were not linked to the main grid:\n{missingRooms.Select(x => x.Id.ToString("N0")).ArrangeStringsOntoLines(7, 60)}");
        }
    }

    public string ShowToBuilder(ICharacter builder)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Zone #{Id.ToString("N0", builder)} - {Name.Colour(Telnet.Cyan)}");
        sb.AppendLine($"Shard: {Shard.Name.Colour(Telnet.Green)}");
        foreach (var (clock, baseline) in TimeZones)
        {
            sb.AppendLine($"{clock.Alias.ColourName()} uses {TimeZone(clock).Alias.ColourValue()} " +
                          $"(base {baseline.Alias.ColourValue()}, {TimeZoneRules(clock).Count.ToString("N0", builder).ColourValue()} transition rules)");
        }

        if (DefaultRoom != null)
        {
            sb.AppendLine($"Default Room: {DefaultRoom.HowSeen(builder)} #{DefaultRoom.Id.ToString("N0", builder)}");
        }
        else
        {
            sb.AppendLine($"Default Room: {"None".Colour(Telnet.Red)}");
        }

        sb.AppendLine(
            $"Latitude: {Geography.Latitude.RadiansToDegrees().ToString("N5", builder).Colour(Telnet.Green)}");
        sb.AppendLine(
            $"Longitude: {Geography.Longitude.RadiansToDegrees().ToString("N5", builder).Colour(Telnet.Green)}");
        sb.AppendLine($"Elevation: {Geography.Elevation.ToString("N0", builder).Colour(Telnet.Green)}");
        sb.AppendLine(
            $"Ambient Light Pollution: {$"{AmbientLightPollution.ToString("N5", builder)} lumens".Colour(Telnet.Green)}");
        sb.AppendLine(
            $"Weather Controller: {(WeatherController != null ? $"{WeatherController.Name.Colour(Telnet.Green)} (#{WeatherController.Id.ToString("N0", builder)})" : "None".Colour(Telnet.Red))}");
        return sb.ToString();
    }

    #region IFutureProgVariable Members

    private static IReadOnlyDictionary<string, ProgVariableTypes> DotReferenceHandler()
    {
        return new Dictionary<string, ProgVariableTypes>(StringComparer.InvariantCultureIgnoreCase)
        {
            { "id", ProgVariableTypes.Number },
            { "name", ProgVariableTypes.Text },
            { "type", ProgVariableTypes.Text },
            { "effects", ProgVariableTypes.Effect | ProgVariableTypes.Collection },
            { "rooms", ProgVariableTypes.Collection | ProgVariableTypes.Location },
            { "latitude", ProgVariableTypes.Number },
            { "longitude", ProgVariableTypes.Number },
            { "elevation", ProgVariableTypes.Number },
            { "now", ProgVariableTypes.MudDateTime },
            { "characters", ProgVariableTypes.Character | ProgVariableTypes.Collection },
            { "items", ProgVariableTypes.Item | ProgVariableTypes.Collection },
            { "timeofday", ProgVariableTypes.Text }
        };
    }

    private static IReadOnlyDictionary<string, string> DotReferenceHelp()
    {
        return new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
        {
            { "id", "The ID of the zone" },
            { "name", "The name of the zone" },
            { "type", "Returns the name of the framework item type, for example, character or gameitem or clan" },
            { "effects", "A collection of effects on this zone" },
            { "latitude", "The latitude in degrees" },
            { "longitude", "The longitude in degrees" },
            { "elevation", "The elevation in metres" },
            { "rooms", "A collection of the rooms in this zone" },
            { "now", "The current datetime in this zone" },
            { "characters", "The characters in this zone" },
            { "items", "The items in this zone" },
            { "timeofday", "The current time of day in this zone" }
        };
    }

    public new static void RegisterFutureProgCompiler()
    {
        ProgVariable.RegisterDotReferenceCompileInfo(ProgVariableTypes.Zone, DotReferenceHandler(),
            DotReferenceHelp());
    }

    public override IProgVariable GetProperty(string property)
    {
        switch (property.ToLowerInvariant())
        {
            case "rooms":
                return new CollectionVariable(_rooms.ToList(),
                    ProgVariableTypes.Location);
            case "latitude":
                return new NumberVariable(Geography.Latitude.RadiansToDegrees());
            case "longitude":
                return new NumberVariable(Geography.Longitude.RadiansToDegrees());
            case "elevation":
                return new NumberVariable(Geography.Elevation);
            case "now":
                return DateTime(Calendars.First());
            case "characters":
                return new CollectionVariable(Characters.ToList(), ProgVariableTypes.Character);
            case "items":
                return new CollectionVariable(GameItems.ToList(), ProgVariableTypes.Character);
            case "timeofday":
                return new TextVariable(CurrentTimeOfDay.DescribeEnum());
            default:
                return base.GetProperty(property);
        }
    }

    public override ProgVariableTypes Type => ProgVariableTypes.Zone;

    #endregion

    #region IEditableZone Members

    private long _foragableProfileId;
    private IForagableProfile _foragableProfile;

    public IForagableProfile ForagableProfile
    {
        get
        {
            if (_foragableProfileId == 0 && _foragableProfile is { Status: not RevisionStatus.Current })
            {
                _foragableProfileId = _foragableProfile.Id;
            }

            if (_foragableProfileId != 0)
            {
                var profile = Gameworld.ForagableProfiles.Get(_foragableProfileId);
                if (profile is null)
                {
                    return null;
                }

                _foragableProfile = profile;
                _foragableProfileId = 0;
            }

            return _foragableProfile;
        }
        set
        {
            if (_foragableProfileId != 0
                    ? _foragableProfileId == value?.Id && (_foragableProfile is null || ReferenceEquals(_foragableProfile, value))
                    : ReferenceEquals(_foragableProfile, value))
            {
                return;
            }

            _foragableProfile = value;
            _foragableProfileId = 0;
            Changed = true;
            Gameworld.EnvironmentalMagic?.SourceDefinitionChanged();
        }
    }

    #endregion
}
