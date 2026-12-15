#nullable enable annotations

﻿using MudSharp.Character;
using MudSharp.Climate;
using MudSharp.Combat;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.Health;
using MudSharp.RPG.Checks;
using MudSharp.Work.Agriculture;
using MudSharp.Work.Foraging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MudSharp.Construction
{
    public interface ITerrain : IFrameworkItem, ISaveable, IHaveFuturemud, IProgVariable, IHaveTags
    {
		long? EnvironmentalMagicProfileId => null;
		TerrainImmersionProfile? Immersion => null;
		string? LayerName(RoomLayer layer) => null;
		GroundHazard? GroundHazard => null;
        double MovementRate { get; }
        double StaminaCost { get; }
        double InfectionMultiplier { get; }
        InfectionType PrimaryInfection { get; }
        Difficulty InfectionVirulence { get; }
        IForagableProfile ForagableProfile { get; }
        IAgricultureFieldProfile DefaultAgricultureFieldProfile { get; }
        bool DefaultTerrain { get; set; }
        IFluid Atmosphere { get; }
        Difficulty HideDifficulty { get; }
        Difficulty SpotDifficulty { get; }
        IWeatherController OverrideWeatherController { get; }
        IEnumerable<IRangedCover> TerrainCovers { get; }
        bool BuildingCommand(ICharacter actor, StringStack command);
        string Show(ICharacter actor);
        IEnumerable<RoomLayer> TerrainLayers { get; }
        string RoomNameForLayer(string baseRoomName, RoomLayer layer);
        IFluid WaterFluid { get; }
        RoomOutdoorsType DefaultRoomOutdoorsType { get; }
        string TerrainBehaviourString { get; }
        string TerrainEditorColour { get; }
        string TerrainEditorText { get; }
        string TerrainANSIColour { get; }
        bool CanHaveTracks { get; }
        double TrackIntensityMultiplierVisual { get; }
        double TrackIntensityMultiplierOlfactory { get; }
        GravityModel GravityModel { get; }
    }
}
