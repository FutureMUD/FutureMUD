using MudSharp.Celestial;
using MudSharp.Climate;
using MudSharp.Economy;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Magic;
using MudSharp.Magic.Environment;
using MudSharp.Planes;
using MudSharp.RPG.Law;
using System.Numerics;
using System.Text.RegularExpressions;

namespace MudSharp.Construction;

public partial class Room
{
    #region Description Methods

    /// <summary>
    /// Form is environment{conditions,text}{optional more conds,text}{fallback}
    /// </summary>
    private readonly Regex _weatherAndLightRegex = new(
        @"environment\{(?<qualifiers1>[a-zA-Z0-9_:!*><, -]+)=(?<text1>[^}]*)\}(?:\{(?<qualifiers2>[a-zA-Z0-9_:!*><, -]+)=(?<text2>[^}]*)\}){0,1}(?:\{(?<qualifiers3>[a-zA-Z0-9_:!*><, -]+)=(?<text3>[^}]*)\}){0,1}(?:\{(?<qualifiers4>[a-zA-Z0-9_:!*><, -]+)=(?<text4>[^}]*)\}){0,1}(?:\{(?<qualifiers5>[a-zA-Z0-9_:!*><, -]+)=(?<text5>[^}]*)\}){0,1}(?:\{(?<qualifiers6>[a-zA-Z0-9_:!*><, -]+)=(?<text6>[^}]*)\}){0,1}(?:\{(?<qualifiers7>[a-zA-Z0-9_:!*><, -]+)=(?<text7>[^}]*)\}){0,1}(?:\{(?<qualifiers8>[a-zA-Z0-9_:!*><, -]+)=(?<text8>[^}]*)\}){0,1}(?:\{(?<fallback>[^}=]*)\}){0,1}");

    private PrecipitationLevel? PrecipitationFromString(string text)
    {
        switch (text.ToLowerInvariant())
        {
            case "parched":
                return PrecipitationLevel.Parched;
            case "dry":
                return PrecipitationLevel.Dry;
            case "humid":
                return PrecipitationLevel.Humid;
            case "lrain":
            case "lightrain":
                return PrecipitationLevel.LightRain;
            case "rain":
                return PrecipitationLevel.Rain;
            case "hrain":
            case "heavyrain":
                return PrecipitationLevel.HeavyRain;
            case "train":
            case "torrential":
            case "torrent":
            case "torrentialrain":
                return PrecipitationLevel.TorrentialRain;
            case "lsnow":
            case "lightsnow":
                return PrecipitationLevel.LightSnow;
            case "snow":
                return PrecipitationLevel.Snow;
            case "hsnow":
            case "heavysnow":
                return PrecipitationLevel.HeavySnow;
            case "blizzard":
                return PrecipitationLevel.Blizzard;
            case "sleet":
                return PrecipitationLevel.Sleet;
        }

        return null;
    }

    private string SubstituteWeatherAndLightText(string baseDescription, IPerceiver voyeur, RoomDescriptionOverrides conditions)
    {
        bool QualifiersApply(string qualifiers)
        {
            if (string.IsNullOrEmpty(qualifiers))
            {
                return false;
            }

            bool EvaluateQualifier(string qualifier)
            {
                if (string.IsNullOrWhiteSpace(qualifier))
                {
                    return true;
                }

                string text = qualifier.ToLowerInvariant();

                if (text[0] == '!')
                {
                    return !EvaluateQualifier(text[1..]);
                }

                if (text[0] == '*')
                {
                    return (conditions?.RecentRain ?? HighestRecentPrecipitationLevel(voyeur)) >=
                           (PrecipitationFromString(text[1..]) ?? PrecipitationLevel.Parched);
                }

                TimeOfDay Time() => conditions?.Time ?? CurrentTimeOfDay;
                switch (text)
                {
                    case "day": return Time().In(TimeOfDay.Morning, TimeOfDay.Afternoon);
                    case "notnight": return Time() != TimeOfDay.Night;
                    case "night": return Time() == TimeOfDay.Night;
                    case "morning": return Time() == TimeOfDay.Morning;
                    case "afternoon": return Time() == TimeOfDay.Afternoon;
                    case "dusk": return Time() == TimeOfDay.Dusk;
                    case "dawn": return Time() == TimeOfDay.Dawn;
                }

                bool greaterThan = false, lessThan = false;
                if (text[0] == '>')
                {
                    greaterThan = true;
                    text = text[1..];
                }
                else if (text[0] == '<')
                {
                    lessThan = true;
                    text = text[1..];
                }

                if (text.StartsWith("wind:", StringComparison.Ordinal))
                {
                    if (!text[5..].TryParseEnum<WindLevel>(out var threshold)) return false;
                    var wind = conditions?.Wind ?? CurrentWeather(voyeur)?.Wind;
                    if (greaterThan) return wind >= threshold;
                    if (lessThan) return wind < threshold;
                    return wind == threshold;
                }

                var controller = Zone.WeatherController;
                var season = conditions?.Season ?? controller?.CurrentSeason;
                if (conditions?.Season?.Name.EqualTo(text) == true ||
                    controller?.RegionalClimate.Seasons.Any(x => x.Name.EqualTo(text)) == true)
                {
                    return season?.Name.EqualTo(text) == true;
                }

                if (conditions?.Season?.SeasonGroup.EqualTo(text) == true ||
                    controller?.RegionalClimate.Seasons.Any(x => x.SeasonGroup.EqualTo(text)) == true)
                {
                    return season?.SeasonGroup.EqualTo(text) == true;
                }

                var precip = PrecipitationFromString(text);
                if (precip.HasValue)
                {
                    var current = conditions?.Rain ?? CurrentWeather(voyeur)?.Precipitation;
                    if (greaterThan) return current >= precip;
                    if (lessThan) return current < precip;
                    return current == precip;
                }

                var lux = conditions?.Lux ?? CurrentIllumination(voyeur);
                if (greaterThan) return lux >= Gameworld.LightModel.GetMinimumIlluminationForDescription(text);
                if (lessThan) return lux < Gameworld.LightModel.GetMinimumIlluminationForDescription(text);
                return Gameworld.LightModel.GetIlluminationDescription(lux).EqualTo(text);
            }

            foreach (string qualifier in qualifiers.Split(','))
            {
                if (!EvaluateQualifier(qualifier.Trim()))
                {
                    return false;
                }
            }

            return true;
        }

        return _weatherAndLightRegex.Replace(baseDescription, match =>
        {
            if (QualifiersApply(match.Groups["qualifiers1"].Value))
            {
                return match.Groups["text1"].Value;
            }

            if (QualifiersApply(match.Groups["qualifiers2"].Value))
            {
                return match.Groups["text2"].Value;
            }

            if (QualifiersApply(match.Groups["qualifiers3"].Value))
            {
                return match.Groups["text3"].Value;
            }

            if (QualifiersApply(match.Groups["qualifiers4"].Value))
            {
                return match.Groups["text4"].Value;
            }

            if (QualifiersApply(match.Groups["qualifiers5"].Value))
            {
                return match.Groups["text5"].Value;
            }

            if (QualifiersApply(match.Groups["qualifiers6"].Value))
            {
                return match.Groups["text6"].Value;
            }

            if (QualifiersApply(match.Groups["qualifiers7"].Value))
            {
                return match.Groups["text7"].Value;
            }

            if (QualifiersApply(match.Groups["qualifiers8"].Value))
            {
                return match.Groups["text8"].Value;
            }

            if (match.Groups["fallback"].Length > 0)
            {
                return match.Groups["fallback"].Value;
            }

            return string.Empty;
        });
    }

#nullable enable
    public override string HowSeen(IPerceiver? voyeur, bool proper = false, DescriptionType type = DescriptionType.Short,
        bool colour = true, PerceiveIgnoreFlags flags = PerceiveIgnoreFlags.None)
    {
        StringBuilder sb = new();
        IRoomOverlay overlay = GetOverlayFor(voyeur);
        switch (type)
        {
            case DescriptionType.Short:
                string output = flags.HasFlag(PerceiveIgnoreFlags.IgnoreCanSee) || (voyeur?.CanSee(this) ?? true)
                    ? overlay.RoomName
                    : "Somewhere";
				output = SubstituteDescriptionVariables(output, voyeur, flags, "name", nameOverlay: overlay);
                return colour ? output.ColourRoom() : output;
            case DescriptionType.Long:
                ICharacter? character = voyeur as ICharacter;
                if (character?.IsAdministrator() == true)
                {
                    sb
                        .AppendLine(HowSeen(voyeur, proper, DescriptionType.Short, colour, flags))
                        .AppendLine(AdminInfoStrings(character))
                        .Append(ExitStrings(character, overlay, colour));

                    return sb.ToString();
                }

                if (!flags.HasFlag(PerceiveIgnoreFlags.IgnoreCanSee) && voyeur?.CanSee(this) == false)
                {
                    return "You cannot see your surroundings.";
                }

                sb
                    .AppendLine(HowSeen(voyeur, proper, DescriptionType.Short, colour, flags))
                    .AppendLine()
                    .Append(ExitStrings(character, overlay, colour));

                return sb.ToString();
            case DescriptionType.Full:
                return RoomFullDescription(voyeur, proper, colour, flags, overlay);

            default:
                return HowSeen(voyeur, proper);
        }
    }
#nullable restore
	public string PublicLandmarkDescription(bool nameOnly) =>
		SubstituteDescriptionVariables(nameOnly ? CurrentOverlay.RoomName : CurrentOverlay.RoomDescription,
			null, PerceiveIgnoreFlags.None, nameOnly ? "name" : "description", publicLandmark: true).RawText();

	public string PreviewDescription(IPerceiver voyeur, RoomDescriptionOverrides conditions)
	{
		var overlay = GetOverlayFor(voyeur);
		string Render(string text, string field) => SubstituteDescriptionVariables(text, voyeur, PerceiveIgnoreFlags.None, field,
			conditions: conditions);
		return $"{Render(overlay.RoomName, "name").ColourRoom()}\n{Render(overlay.RoomDescription, "description")}";
	}

	private string SubstituteDescriptionVariables(string source, IPerceiver voyeur, PerceiveIgnoreFlags flags,
		string field, bool publicLandmark = false, RoomDescriptionOverrides conditions = null, IRoomOverlay nameOverlay = null)
	{
		// Only the overlay can introduce calls. A player-named shop, a layer or plane
		// wrapper, and a prog's return value must never become new source.
		if (!RoomProgMarkup.Contains(source))
			return SubstituteOrdinaryRoomText(DecorateName(source, nameOverlay, voyeur, flags), voyeur, publicLandmark, conditions);

		return RenderRoomProgText(source, voyeur, flags, field, publicLandmark, conditions, nameOverlay);
	}

	private string RenderRoomProgText(string source, IPerceiver voyeur, PerceiveIgnoreFlags flags,
		string field, bool publicLandmark, RoomDescriptionOverrides conditions, IRoomOverlay nameOverlay)
	{
		string RenderOrdinary(string text) => SubstituteOrdinaryRoomText(text, voyeur, publicLandmark, conditions);
		var rendered = RoomProgMarkup.Parse(source).Render(this, field, voyeur as ICharacter, RenderOrdinary);
		if (nameOverlay is null) return rendered;

		// Keep colour codes in the layer/plane format working without reinterpreting
		// the title. A same-width slot preserves alignment and the plane output limit,
		// including formats which repeat the title. Display strings cannot supply NUL.
		if (rendered.Length == 0) return RenderOrdinary(DecorateName("", nameOverlay, voyeur, flags));
		var slot = new string('\0', rendered.Length);
		var decorated = DecorateName(slot, nameOverlay, voyeur, flags);
		return ReferenceEquals(slot, decorated) ? rendered : RenderOrdinary(decorated).Replace(slot, rendered);
	}

	private string DecorateName(string name, IRoomOverlay overlay, IPerceiver voyeur, PerceiveIgnoreFlags flags)
	{
		if (overlay is null) return name;
		if (!flags.HasFlag(PerceiveIgnoreFlags.IgnoreLayers))
			name = overlay.Terrain.RoomNameForLayer(name, voyeur?.RoomLayer ?? RoomLayer.GroundLevel);
		return RoomNameForPlane(name, voyeur, flags);
	}

	private string SubstituteOrdinaryRoomText(string description, IPerceiver voyeur, bool publicLandmark,
		RoomDescriptionOverrides conditions)
	{
        description = SubstituteWeatherAndLightText(description, voyeur, conditions);
        description = description.SubstituteANSIColour();
        description = description.Replace("@shop", Shop?.Name ?? "An Empty Shop",
            StringComparison.InvariantCultureIgnoreCase);
		if (publicLandmark)
		{
			return description.SubstitutePublicRoomDetails();
		}
        description = description.SubstituteCheckTrait(voyeur, Gameworld);
        description = description.SubstituteWrittenLanguage(voyeur, Gameworld);
        return description;
    }

    private static IEnumerable<IDescriptionAdditionEffect> OrderDescriptionAdditionEffects(IEnumerable<IDescriptionAdditionEffect> effects)
    {
        var effectList = effects.ToList();
        return effectList
            .Where(x => x is not IIllusionEffect)
            .Concat(effectList
                .Where(x => x is IIllusionEffect)
                .OrderByDescending(x => ((IIllusionEffect)x).IllusionPriority)
                .ThenBy(x => (x as IEffect)?.Id ?? 0L));
    }

    private string RoomFullDescription(IPerceiver voyeur, bool proper, bool colour, PerceiveIgnoreFlags flags,
        IRoomOverlay overlay)
    {
        if (!flags.HasFlag(PerceiveIgnoreFlags.IgnoreCanSee) && voyeur?.CanSee(this) == false)
        {
            return "You cannot see your surroundings.";
        }

        StringBuilder sb = new();
        ICharacter character = voyeur as ICharacter;
        StringBuilder descSubSB = new();
        IWeatherEvent weather = CurrentWeather(voyeur);

        sb.AppendLine(HowSeen(voyeur, proper, DescriptionType.Short, colour, flags));
        if (character?.IsAdministrator() == true)
        {
            sb.AppendLine(AdminInfoStrings(character));
        }
        else
        {
            sb.AppendLine();
        }

        sb.AppendLine(ExitStrings(character, overlay, colour));
        if (character?.Account.TabRoomDescriptions == true)
        {
            descSubSB.Append("\t");
        }

        bool addedAdditionalLines = false;
        // Here is the room description itself (comment added to help see through the clutter)
        descSubSB.Append(ProcessedFullDescription(voyeur, flags, overlay));
		if (character is not null && Gameworld?.Influences?.Description(this, character) is { } cue)
			descSubSB.Append($" {cue}");
        if (character?.Account.CodedRoomDescriptionAdditionsOnNewLine == true)
        {
            descSubSB.AppendLine();
            descSubSB.AppendLine();
            if (weather != null &&
                overlay.OutdoorsType.In(RoomOutdoorsType.Outdoors, RoomOutdoorsType.IndoorsClimateExposed) &&
                !IsUnderwaterLayer(voyeur?.RoomLayer ?? RoomLayer.GroundLevel) &&
                !string.IsNullOrWhiteSpace(weather.WeatherRoomAddendum))
            {
                addedAdditionalLines = true;
                descSubSB.AppendLine(
                    $"{(character?.Account.TabRoomDescriptions == true ? "\t" : "")}{weather.WeatherRoomAddendum.SubstituteANSIColour()}");
            }

            foreach (IDescriptionAdditionEffect effect in OrderDescriptionAdditionEffects(Zone.EffectsOfType<IDescriptionAdditionEffect>(x => x.DescriptionAdditionApplies(voyeur))))
            {
                string text = effect.GetAdditionalText(voyeur, colour);
                if (string.IsNullOrWhiteSpace(text))
                {
                    continue;
                }

                addedAdditionalLines = true;
                descSubSB.AppendLine($"{(character?.Account.TabRoomDescriptions == true ? "\t" : "")}{text}");
            }

            foreach (IDescriptionAdditionEffect effect in OrderDescriptionAdditionEffects(EffectsOfType<IDescriptionAdditionEffect>(x => x.DescriptionAdditionApplies(voyeur))))
            {
                string text = effect.GetAdditionalText(voyeur, colour);
                if (string.IsNullOrWhiteSpace(text))
                {
                    continue;
                }

                addedAdditionalLines = true;
                descSubSB.AppendLine($"{(character?.Account.TabRoomDescriptions == true ? "\t" : "")}{text}");
            }

            string surfaceText = DescribeLiquidSurface(voyeur?.RoomLayer ?? RoomLayer.GroundLevel, voyeur, colour);
            if (!string.IsNullOrWhiteSpace(surfaceText))
            {
                addedAdditionalLines = true;
                descSubSB.AppendLine($"{(character?.Account.TabRoomDescriptions == true ? "\t" : "")}{surfaceText}");
            }

            addedAdditionalLines = true;
            descSubSB.AppendLine(
                $"{(character?.Account.TabRoomDescriptions == true ? "\t" : "")}{Gameworld.LightModel.GetIlluminationRoomDescription(CurrentIllumination(character))}");
        }
        else
        {
            descSubSB.Append(" ");
            descSubSB.Append(Gameworld.LightModel.GetIlluminationRoomDescription(CurrentIllumination(character)));
            if (weather != null &&
                overlay.OutdoorsType.In(RoomOutdoorsType.Outdoors, RoomOutdoorsType.IndoorsClimateExposed) &&
                !IsUnderwaterLayer(voyeur?.RoomLayer ?? RoomLayer.GroundLevel) &&
                !string.IsNullOrWhiteSpace(weather.WeatherRoomAddendum))
            {
                descSubSB.Append(" ");
                descSubSB.Append(weather.WeatherRoomAddendum.SubstituteANSIColour());
            }

            foreach (IDescriptionAdditionEffect effect in OrderDescriptionAdditionEffects(Zone.EffectsOfType<IDescriptionAdditionEffect>(x => x.DescriptionAdditionApplies(voyeur))))
            {
                descSubSB.Append(" ");
                descSubSB.AppendLine(effect.GetAdditionalText(voyeur, colour));
            }

            foreach (IDescriptionAdditionEffect effect in OrderDescriptionAdditionEffects(EffectsOfType<IDescriptionAdditionEffect>(x => x.DescriptionAdditionApplies(voyeur))))
            {
                descSubSB.Append(" ");
                descSubSB.AppendLine(effect.GetAdditionalText(voyeur, colour));
            }

            string surfaceText = DescribeLiquidSurface(voyeur?.RoomLayer ?? RoomLayer.GroundLevel, voyeur, colour);
            if (!string.IsNullOrWhiteSpace(surfaceText))
            {
                descSubSB.Append(" ");
                descSubSB.Append(surfaceText);
            }
        }

        // Ecological damage is a derived local observation, never an edit to the builder's base prose.
        var environmental = Gameworld.EnvironmentalMagic;
        var profileView = environmental?.InspectOrganicProfile(this);
        var profile = profileView?.ProfileId is { } profileId
            ? Gameworld.MagicResourceRegenerators.Get(profileId) as IEnvironmentalMagicProfile
            : null;
        var ecologicalState = profile?.ShowLandScarAddendum == true ? environmental?.InspectState(this) : null;
        string scarText = LandScarRoomDescriptionAddendum(profile, ecologicalState);
        if (scarText is not null)
        {
            if (character?.Account.CodedRoomDescriptionAdditionsOnNewLine == true)
            {
                descSubSB.AppendLine($"{(character.Account.TabRoomDescriptions ? "\t" : "")}{scarText}");
            }
            else
            {
                descSubSB.Append(' ').Append(scarText);
            }
        }

        string auraText = MagicPerceptionUtilities.DescribeMagicAuras(voyeur, Effects);
        if (!string.IsNullOrEmpty(auraText))
        {
            if (!addedAdditionalLines)
            {
                addedAdditionalLines = true;
                descSubSB.AppendLine();
            }

            if (character?.Account.TabRoomDescriptions == true)
            {
                descSubSB.Append("\t");
            }

            descSubSB.AppendLine(auraText.Replace("\n", $"\n{(character?.Account.TabRoomDescriptions == true ? "\t" : "")}"));
        }

        IShop shop = null;
        if (Shop is not null)
        {
            shop = Shop;
        }
        else
        {
            IShopStall stall =
            GameItems.
            SelectNotNull(x => x.GetItemType<IShopStall>()).
            FirstOrDefault(x => x.Shop is not null);
            shop = stall?.Shop;
        }
        if (shop != null && Gameworld.GetStaticBool("ShowShopInRoomDescription"))
        {
            if (!addedAdditionalLines)
            {
                addedAdditionalLines = true;
                descSubSB.AppendLine();
            }

            if (character?.Account.TabRoomDescriptions == true)
            {
                descSubSB.Append("\t");
            }

            descSubSB.AppendLine((shop is IRestaurant
                ? "A restaurant is here. You can use the command MENU to view its dishes and drinks."
                : "A shop is here. You can use the command LIST to view items for sale.").Colour(Telnet.Yellow));
        }

        IBank bank = Gameworld.Banks.FirstOrDefault(x => x.BranchLocations.Contains(this));
        if (bank != null && Gameworld.GetStaticBool("ShowShopInRoomDescription"))
        {
            if (!addedAdditionalLines)
            {
                addedAdditionalLines = true;
                descSubSB.AppendLine();
            }

            if (character?.Account.TabRoomDescriptions == true)
            {
                descSubSB.Append("\t");
            }

            descSubSB.AppendLine($"This is a branch of {bank.Name.ColourName()}. Use the command BANK here."
                .ColourIncludingReset(Telnet.Yellow));
        }

        IAuctionHouse auctionHouse = Gameworld.AuctionHouses.FirstOrDefault(x => x.AuctionHouseRoom == this);
        if (auctionHouse != null && Gameworld.GetStaticBool("ShowShopInRoomDescription"))
        {
            if (!addedAdditionalLines)
            {
                addedAdditionalLines = true;
                descSubSB.AppendLine();
            }

            if (character?.Account.TabRoomDescriptions == true)
            {
                descSubSB.Append("\t");
            }

            descSubSB.AppendLine($"This is an auction house. Use the commands AUCTION and AUCTIONS here."
                .ColourIncludingReset(Telnet.Yellow));
        }

        IStable stable = Gameworld.Stables.FirstOrDefault(x => x.Location == this);
        if (stable != null && Gameworld.GetStaticBool("ShowShopInRoomDescription"))
        {
            if (!addedAdditionalLines)
            {
                addedAdditionalLines = true;
                descSubSB.AppendLine();
            }

            if (character?.Account.TabRoomDescriptions == true)
            {
                descSubSB.Append("\t");
            }

            descSubSB.AppendLine($"This is a stable. Use the command STABLE here."
                .ColourIncludingReset(Telnet.Yellow));
        }

        AppendHospitalLobbyRoomDescriptionAddenda(descSubSB, character, ref addedAdditionalLines);

        if (Gameworld.EconomicZones.Any(x => x.ConveyancingRooms.Contains(this)) &&
            Gameworld.GetStaticBool("ShowShopInRoomDescription"))
        {
            if (!addedAdditionalLines)
            {
                addedAdditionalLines = true;
                descSubSB.AppendLine();
            }

            if (character?.Account.TabRoomDescriptions == true)
            {
                descSubSB.Append("\t");
            }

            descSubSB.AppendLine(
                $"You can use the PROPERTY and PROPERTIES commands here.".ColourIncludingReset(Telnet.Yellow));
        }

        if (Gameworld.EconomicZones.Any(x => x.JobFindingRooms.Contains(this)) &&
            Gameworld.GetStaticBool("ShowShopInRoomDescription"))
        {
            if (!addedAdditionalLines)
            {
                addedAdditionalLines = true;
                descSubSB.AppendLine();
            }

            if (character?.Account.TabRoomDescriptions == true)
            {
                descSubSB.Append("\t");
            }

            descSubSB.AppendLine($"You can use the JOBS and JOB commands here.".ColourIncludingReset(Telnet.Yellow));
        }

        if (Gameworld.EconomicZones.Any(x => x.EstatesEnabled && x.ProbateOfficeRooms.Contains(this)) &&
            Gameworld.GetStaticBool("ShowShopInRoomDescription"))
        {
            if (!addedAdditionalLines)
            {
                addedAdditionalLines = true;
                descSubSB.AppendLine();
            }

            if (character?.Account.TabRoomDescriptions == true)
            {
                descSubSB.Append("\t");
            }

            descSubSB.AppendLine($"You can use the ESTATE command here.".ColourIncludingReset(Telnet.Yellow));
        }

        if (Gameworld.EconomicZones.Any(x => x.MorgueOfficeRoom == this) &&
            Gameworld.GetStaticBool("ShowShopInRoomDescription"))
        {
            if (!addedAdditionalLines)
            {
                addedAdditionalLines = true;
                descSubSB.AppendLine();
            }

            if (character?.Account.TabRoomDescriptions == true)
            {
                descSubSB.Append("\t");
            }

            descSubSB.AppendLine($"You can use the MORGUE command here.".ColourIncludingReset(Telnet.Yellow));
        }

        AppendLegalSurrenderRoomDescriptionAddenda(descSubSB, character, ref addedAdditionalLines);

        AppendPlaneRoomDescriptionAddendum(descSubSB, character, voyeur, flags, ref addedAdditionalLines);

        if (Characters.Any(x => x.AffectedBy<OnTrial>()))
        {
            descSubSB.AppendLine("There is a trial taking place here. You can use the TRIAL command to see details.".ColourIncludingReset(Telnet.BoldOrange));
        }

		sb.Append(descSubSB.ToString().Wrap(character?.Account.InnerLineFormatLength ?? 120));
		return sb.ToString().Wrap(character?.Account.LineFormatLength ?? 120);
    }

    private void AppendLegalSurrenderRoomDescriptionAddenda(StringBuilder descSubSB, ICharacter character,
        ref bool addedAdditionalLines)
    {
        if (character is null || !Gameworld.GetStaticBool("ShowShopInRoomDescription"))
        {
            return;
        }

        foreach (string addendum in LegalSurrenderRoomDescriptionAddenda(character, this))
        {
            if (!addedAdditionalLines)
            {
                addedAdditionalLines = true;
                descSubSB.AppendLine();
            }

            if (character.Account.TabRoomDescriptions == true)
            {
                descSubSB.Append("\t");
            }

            descSubSB.AppendLine(addendum);
        }
    }

    private void AppendHospitalLobbyRoomDescriptionAddenda(StringBuilder descSubSB, ICharacter character,
        ref bool addedAdditionalLines)
    {
        if (!Gameworld.GetStaticBool("ShowShopInRoomDescription"))
        {
            return;
        }

        foreach (string addendum in HospitalLobbyRoomDescriptionAddenda(Gameworld.Hospitals, this))
        {
            if (!addedAdditionalLines)
            {
                addedAdditionalLines = true;
                descSubSB.AppendLine();
            }

            if (character?.Account.TabRoomDescriptions == true)
            {
                descSubSB.Append("\t");
            }

            descSubSB.AppendLine(addendum);
        }
    }

    internal static IEnumerable<string> HospitalLobbyRoomDescriptionAddenda(IEnumerable<IHospital> hospitals, IRoom room)
    {
        if (hospitals is null || !hospitals.Any(x => x.HasLocationRole(room, HospitalLocationRole.WaitingRoom)))
        {
            yield break;
        }

        yield return
            "You are in a hospital. You can use the HOSPITAL SERVICES command here to procure services."
                .ColourIncludingReset(Telnet.Yellow);
    }

    internal static IEnumerable<string> LegalSurrenderRoomDescriptionAddenda(ICharacter character, IRoom room)
    {
        if (character.Location != room)
        {
            yield break;
        }

        foreach (ILegalAuthority authority in character.EffectsOfType<OnBail>()
                                                       .Select(x => x.LegalAuthority)
                                                       .Where(x => x.PrisonLocation == room)
                                                       .Distinct())
        {
            yield return
                $"You are on bail in the {authority.Name.ColourName()} jurisdiction. Use the command RETURNBAIL here to surrender yourself back to custody."
                    .ColourIncludingReset(Telnet.Yellow);
        }

        foreach (ILegalAuthority authority in character.EffectsOfType<WarnedByEnforcer>()
                                                       .Where(x => x.WhichPatrol.PatrolMembers.Any(y => y.ColocatedWith(character)))
                                                       .Select(x => x.WhichAuthority)
                                                       .Distinct())
        {
            yield return
                $"You are wanted by the {authority.Name.ColourName()} authorities, and officers are here to accept your surrender. Use the command SURRENDER here to submit to them."
                    .ColourIncludingReset(Telnet.Yellow);
        }
    }

    private string RoomNameForPlane(string baseRoomName, IPerceiver voyeur, PerceiveIgnoreFlags flags)
    {
        if (flags.HasFlag(PerceiveIgnoreFlags.IgnorePlanes) || voyeur is null)
        {
            return baseRoomName;
        }

        var plane = ((IPerceivable)voyeur).CurrentPlane();
        if (plane is null || string.IsNullOrWhiteSpace(plane.RoomNameFormat))
        {
            return baseRoomName;
        }

        return PlaneDisplayFormat.TryFormat(plane.RoomNameFormat, baseRoomName, out var formatted)
            ? formatted : baseRoomName;
    }

    private void AppendPlaneRoomDescriptionAddendum(StringBuilder descSubSB, ICharacter character, IPerceiver voyeur,
        PerceiveIgnoreFlags flags, ref bool addedAdditionalLines)
    {
        if (flags.HasFlag(PerceiveIgnoreFlags.IgnorePlanes) || voyeur is null)
        {
            return;
        }

        var plane = ((IPerceivable)voyeur).CurrentPlane();
        if (plane is null || string.IsNullOrWhiteSpace(plane.RoomDescriptionAddendum))
        {
            return;
        }

        if (!addedAdditionalLines)
        {
            addedAdditionalLines = true;
            descSubSB.AppendLine();
        }

        if (character?.Account.TabRoomDescriptions == true)
        {
            descSubSB.Append("\t");
        }

        descSubSB.AppendLine(plane.RoomDescriptionAddendum.SubstituteANSIColour());
    }

    public string ProcessedFullDescription(IPerceiver voyeur, PerceiveIgnoreFlags flags, IRoomOverlay overlay)
    {
		return SubstituteDescriptionVariables(overlay.RoomDescription, voyeur, flags, "description");
    }

    private string AdminInfoStrings(IPerceiver perceiver)
    {
        IRoomOverlay overlay = GetOverlayFor(perceiver);
        ITerrain terrain = Terrain(perceiver);
        string terrainString = overlay.Terrain == terrain ? $"{overlay.Terrain.Name.TitleCase().Colour(Telnet.Green)}" : $"{terrain.Name.TitleCase().Colour(Telnet.Magenta)}";
        return
            $"ID[{Id.ToString("N0", perceiver).Colour(Telnet.Green)}] #3|#0 Terrain[{terrainString}] #3|#0 {(overlay.SafeQuit ? "[SafeQuit]".Colour(Telnet.Green) : "[NoQuit]".Colour(Telnet.Yellow))}{(EffectsOfType<IPeacefulEffect>().Any() ? " [Peaceful]".Colour(Telnet.BoldCyan) : "")} #3|#0 Overlay[{overlay.Package.Name.TitleCase().Colour(overlay == CurrentOverlay ? Telnet.Green : Telnet.Red)} #2(##{overlay.Package.Id.ToString("N0", perceiver)}r{overlay.Package.RevisionNumber.ToString("N0", perceiver)})#0] #3|#0 Coordinates[#2{X?.ToString("F0", perceiver) ?? "x"},{Y?.ToString("F0", perceiver) ?? "y"},{Z?.ToString("F0", perceiver) ?? "z"}#0]".SubstituteANSIColour();
    }

    public string ExitStrings(IPerceiver voyeur, IRoomOverlay overlay, bool colour = true)
    {
        StringBuilder sb = new();
        sb.Append(colour ? Telnet.Cyan + "Exits: " + Telnet.Green : "Exits: ");

        ICharacter chVoyeur = voyeur as ICharacter;
        List<string> outputStrings =
            Gameworld.ExitManager
                     .GetExitsFor(this, overlay, voyeur?.RoomLayer)
                     .OrderBy(x => x.OutboundDirection)
					 .Where(x => IsSpatiallyAccessibleExit(voyeur, x))
                     .Where(x => chVoyeur?.CanSee(this, x) != false)
                     .Select(exit => exit.DescribeFor(voyeur, colour))
                     .ToList();
        sb.Append(outputStrings.ListToString());
        if (colour)
        {
            sb.AppendLine(Telnet.RESET);
        }

        return sb.ToString();
    }

    internal static string LandScarRoomDescriptionAddendum(IEnvironmentalMagicProfile profile,
        EnvironmentalMagicStateSnapshot snapshot)
    {
        if (profile?.ShowLandScarAddendum != true || snapshot is null) return null;
        double scar = snapshot.State.ScarDamage;
        double pressure = snapshot.Pressure;
        if (!double.IsFinite(scar) || !double.IsFinite(pressure)) return null;
        string scarText = scar >= 10.0
            ? "Wide patches of the land look stripped and slow to recover."
            : scar > 0.0
                ? "Small patches of the land look stripped and slow to recover."
                : null;
        string pressureText = pressure >= 10.0
            ? "A heavy unnatural stillness hangs over the area."
            : pressure > 0.0
                ? "A faint unnatural stillness hangs over the area."
                : null;
        return scarText is null ? pressureText : pressureText is null ? scarText : $"{scarText} {pressureText}";
    }

    #endregion
}
