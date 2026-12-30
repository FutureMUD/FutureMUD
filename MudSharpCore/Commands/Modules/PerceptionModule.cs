using Humanizer;
using MoreLinq;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Character.Heritage;
using MudSharp.Combat;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Economy;
using MudSharp.Economy.Property;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Material;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;
using MudSharp.Movement;
using MudSharp.Planes;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Law;

namespace MudSharp.Commands.Modules;

internal class PerceptionModule : Module<ICharacter>
{
    private PerceptionModule()
        : base("Perception")
    {
        IsNecessary = true;
    }

    public static PerceptionModule Instance { get; } = new();

	private static IEnumerable<T> PerceivablesWithinRouteRange<T>(
		IPerceiver source,
		double maximumDistanceMetres,
		bool includeOtherLayers = false)
		where T : class, IPerceivable
	{
		if (source.Location?.RouteDefinition is null)
		{
			return (source.Location?.Perceivables ?? [])
				.OfType<T>()
				.Where(x => includeOtherLayers || x.RoomLayer == source.RoomLayer);
		}

		if (!includeOtherLayers)
		{
			return RouteSpatialService.Instance.GetPerceivablesWithin(
				source.SpatialLocation,
				maximumDistanceMetres,
				x => x.RoomLayer == source.RoomLayer)
				.OfType<T>();
		}

		var origin = RouteSpatialService.Instance.GetEffectiveLocation(source);
		return source.Location.Perceivables
			.OfType<T>()
			.Where(x =>
			{
				var target = RouteSpatialService.Instance.GetEffectiveLocation(x);
				return target.RoutePositionMetres.HasValue &&
				       origin.RoutePositionMetres.HasValue &&
				       Math.Abs(target.RoutePositionMetres.Value - origin.RoutePositionMetres.Value) <=
				       maximumDistanceMetres;
			});
	}

	private static double RouteRange(ICharacter actor, string setting, double fallback)
	{
		var value = actor.Gameworld.GetStaticDouble(setting);
		return double.IsFinite(value) && value > 0.0 ? value : fallback;
	}

    [PlayerCommand("Exits", "exits")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("Exits", @"The #3exits#0 command lists the exits available from your current location, including their directions and any information your character can perceive about them.

The syntax is:

	#3exits#0", AutoHelp.HelpArg)]
    protected static void Exits(ICharacter actor, string input)
    {
        List<IRoomExit> exits = actor
                    .Location
                    .ExitsFor(actor)
                    .Where(x => actor.CanSee(actor.Location, x))
                    .ToList();
        StringBuilder sb = new();
        sb.AppendLine($"Exits for {actor.Location.HowSeen(actor)}:");
        foreach (IRoomExit exit in exits)
        {
            if (exit.Exit.Door?.IsOpen == false && !exit.Exit.Door.CanFireThrough && !actor.IsAdministrator())
            {
                sb.AppendLine($"\t{exit.DescribeFor(actor).ColourIfNotColoured(Telnet.Green)}");
                continue;
            }

            sb.AppendLine(
                $"\t{(actor.IsAdministrator() ? $"[#{exit.Exit.Id.ToString("N0", actor)}] " : "")}{exit.DescribeFor(actor).ColourIfNotColoured(Telnet.Green)} to {exit.Destination.HowSeen(actor)}{(actor.IsAdministrator() ? $" (room #{exit.Destination.Id.ToString("N0", actor)})" : "")}");
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    [PlayerCommand("SurveyCover", "surveycover")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("SurveyCover", @"The surveycover command is used to determine what kinds of ranged cover are in the location so that you can take cover from ranged attacks. 

Cover can be classified as either hard or soft. Soft cover makes you harder to hit but ultimately doesn't provide any protection if beaten, whereas hardcover may be struck instead of you. Some kinds of cover can also allow you to move around within the room and stay in cover. Additionally, cover has a maximum position that you can be in when you use it. For example, you may need to be prone behind cover to benefit from it.

The syntax is simply #3surveycover#0.

See the #6cover#0 command for how to take cover. Your combat settings may also automatically move you into cover in a fight.", AutoHelp.HelpArg)]

    protected static void SurveyCover(ICharacter actor, string input)
    {
        InternalSurveyCover(actor, new StringStack(input.RemoveFirstWord()));
    }

    protected static void InternalSurveyCover(ICharacter actor, StringStack input)
    {
        IEnumerable<IRangedCover> covers = actor.Location.GetCoverFor(actor);
        List<IProvideCover> coverItems =
            PerceivablesWithinRouteRange<IGameItem>(actor,
                    RouteRange(actor, "RouteCellImmediateDistanceMetres",
                        RouteSpatialConfiguration.Default.ImmediateDistanceMetres))
                .SelectNotNull(x => x.GetItemType<IProvideCover>())
                 .Where(x => actor.CanSee(x.Parent) && x.Cover != null)
                 .ToList();

        if (!covers.Any() && !coverItems.Any())
        {
            actor.Send("There is no cover available here. You'd better hope you don't get caught in a firefight!");
            return;
        }

        StringBuilder sb = new();
        sb.AppendLine("There is the following cover available in this location:");
        sb.AppendLine();
        sb.AppendLine("From Terrain".ColourName());
        sb.AppendLine(StringUtilities.GetTextTable(
            from cover in covers
            select new List<string>
            {
                cover.Name,
                cover.CoverExtent.Describe(),
                cover.CoverType.Describe(),
                cover.HighestPositionState.Name,
                cover.CoverStaysWhileMoving.ToColouredString()
            },
            new List<string>
            {
                "Name",
                "Extent",
                "Type",
                "Highest Position",
                "Allow Move?"
            },
            actor
        ));
        sb.AppendLine();
        sb.AppendLine("From Items".ColourName());
        sb.AppendLine(StringUtilities.GetTextTable(
            from ci in coverItems
            let cover = ci.Cover
            select new List<string>
            {
                ci.Parent.HowSeen(actor),
                cover.Name,
                cover.CoverExtent.Describe(),
                cover.CoverType.Describe(),
                cover.HighestPositionState.Name,
                cover.CoverStaysWhileMoving.ToColouredString()
            },
            new List<string>
            {
                "Item",
                "Name",
                "Extent",
                "Type",
                "Highest Position",
                "Allow Move?"
            },
            actor
        ));

        actor.Send(sb.ToString());
    }

    [PlayerCommand("Survey", "survey")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("Survey", @"The survey command is used to get detailed information about your surroundings, for example, what the terrain type is or how noisy it is.

The syntax is simply #3survey#0.", AutoHelp.HelpArg)]
    protected static void Survey(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.Peek().Equals("cover", StringComparison.InvariantCultureIgnoreCase))
        {
            InternalSurveyCover(actor, ss);
            return;
        }

        StringBuilder sb = new();
        sb.Append("You can tell the following things about ");
        sb.Append(actor.Location.HowSeen(actor));
        sb.AppendLine(":");
        sb.AppendLine();
        sb.AppendLine(actor.Location.SafeQuit
            ? "It is permitted to quit in this location.".Colour(Telnet.Green)
            : "It is not permitted to quit in this location.".Colour(Telnet.Red));
        ITerrain terrain = actor.Location.Terrain(actor);
        sb.AppendLine($"The terrain here is {terrain.Name.TitleCase().ColourForegroundCustom(terrain.TerrainANSIColour)}.");
        var currentPlane = actor.CurrentPlane();
        if (currentPlane is not null)
        {
            sb.AppendLine($"Your current plane is {currentPlane.Name.ColourName()}.");
        }

        if (actor.IsAdministrator())
        {
            sb.AppendLineFormat(actor, "This room is in zone {0} (#{1:N0})",
                actor.Location.OwningZone.Name.Colour(Telnet.Green),
                actor.Location.OwningZone.Id);
            sb.AppendLine($"Latitude: {actor.Location.Zone.Geography.Latitude.RadiansToDegrees().ToString("N6", actor).ColourValue()}");
            sb.AppendLine($"Longitude: {actor.Location.Zone.Geography.Longitude.RadiansToDegrees().ToString("N6", actor).ColourValue()}");
            sb.AppendLine($"Elevation: {actor.Gameworld.UnitManager.DescribeMostSignificant(actor.Location.Zone.Geography.Elevation / actor.Gameworld.UnitManager.BaseHeightToMetres, Framework.Units.UnitType.Length, actor).ColourValue()}");
        }

        sb.AppendLine($"This location type is {actor.Location.OutdoorsType(actor).Describe().Colour(Telnet.Green)}.");

        List<ILegalAuthority> legals = actor.Gameworld.LegalAuthorities
                          .Where(x => x.PlayersKnowTheirCrimes && x.EnforcementZones.Contains(actor.Location.Zone))
                          .ToList();
        if (legals.Any())
        {
            sb.AppendLine(
                $"This is a lawful zone in the {legals.Select(x => x.Name.ColourName()).Humanize()} enforcement {(legals.Count == 1 ? "regime" : "regimes")}");
        }

        IProperty property = actor.Gameworld.Properties.FirstOrDefault(x => x.PropertyLocations.Contains(actor.Location));
        if (property != null)
        {
            sb.AppendLine($"This location is part of the property called {property.Name.ColourName()}.");
        }

        IBank bank = actor.Gameworld.Banks.FirstOrDefault(x => x.BranchLocations.Contains(actor.Location));
        if (bank != null)
        {
            sb.AppendLine($"This location is a branch of {bank.Name.ColourName()}.");
        }

        IAuctionHouse auctionHouse = actor.Gameworld.AuctionHouses.FirstOrDefault(x => x.AuctionHouseRoom == actor.Location);
        if (auctionHouse != null)
        {
            sb.AppendLine($"This location is an auction house called {auctionHouse.Name.ColourName()}.");
        }

        IStable stable = actor.Gameworld.Stables.FirstOrDefault(x => x.Location == actor.Location);
        if (stable != null)
        {
            sb.AppendLine($"This location is a stable called {stable.Name.ColourName()}.");
        }

        IEconomicZone ez = actor.Gameworld.EconomicZones.FirstOrDefault(x => x.ConveyancingRooms.Contains(actor.Location));
        if (ez != null)
        {
            sb.AppendLine($"This location can be used to manage property in the {ez.Name.ColourName()} economic zone.");
        }
        double illumination = actor.Location.CurrentIllumination(actor);
        sb.AppendLine($"Light levels are {actor.Gameworld.LightModel.GetIlluminationDescription(illumination).Colour(Telnet.Green)}{(actor.IsAdministrator() ? $"{illumination.ToString("N3", actor)} lux".ColourValue().ParenthesesSpacePrior() : "")}.");
        sb.AppendLine($"The base difficulty is {terrain.HideDifficulty.DescribeColoured()} to hide here.");
        Difficulty spotDifficulty = terrain.SpotDifficulty;
        sb.AppendLine($"The base difficulty is {spotDifficulty.DescribeColoured()} to spot hidden things here.");
        sb.AppendLine($"Your base difficulty due to light is {actor.IlluminationSightDifficulty().DescribeColoured()} here.");
        sb.AppendLine(actor.Location.HearingProfile(actor) != null
            ? actor.Location.HearingProfile(actor).SurveyDescription
            : "There is nothing remarkable about the noise levels here.".Colour(Telnet.Yellow));
        if (actor.Location.OutdoorsType(actor) == RoomOutdoorsType.Outdoors)
        {
            sb.AppendLine();
            if (actor.Location.CurrentWeather(actor)?.ObscuresViewOfSky == true)
            {
                sb.AppendLine("You can't see any details about the sky because of the bad weather.");
            }
            else
            {
                sb.AppendLine(actor.Location.OwningZone.DescribeSky);
            }
        }

        if (actor.IsAdministrator())
        {
            if (actor.Location.ForagableProfile == null)
            {
                sb.AppendLine("There is no foragable profile here.");
            }
            else
            {
                sb.AppendLineFormat(actor, "The foragable profile here is {0} (#{1:N0})",
                    actor.Location.ForagableProfile.Name, actor.Location.ForagableProfile.Id);
                foreach (string type in actor.Location.ForagableTypes)
                {
                    double yield = actor.Location.GetForagableYield(type);
                    if (yield > 0.0)
                    {
                        sb.AppendLineFormat(actor, "\tYield [{0}] = {1:N2}", type.Colour(Telnet.Green), yield);
                    }
                }
                sb.AppendLine();
            }

            sb.AppendLine(actor.Location.Atmosphere != null
                ? $"The atmosphere here consists of {actor.Location.Atmosphere.Name.Colour(actor.Location.Atmosphere.DisplayColour)}."
                : $"There is no atmosphere here!");

            sb.AppendLine(
                $"Infections caught here will be of type {terrain.PrimaryInfection.Describe().ColourValue()}, difficulty {terrain.InfectionVirulence.DescribeColoured()} with virulence {terrain.InfectionMultiplier.ToString("P3", actor).ColourValue()}.");
            sb.AppendLine();
            List<ICharacter> territoryOwners = actor.Gameworld.NPCs.Where(x =>
                x.CombinedEffectsOfType<Territory>().Any(y => y.Rooms.Contains(actor.Location))).ToList();
            sb.AppendLine("Territory Claimed By:");
            if (!territoryOwners.Any())
            {
                sb.AppendLine("\tNone");
            }
            else
            {
                foreach (ICharacter owner in territoryOwners)
                {
                    sb.AppendLine(
                        $"\t{owner.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee | PerceiveIgnoreFlags.IgnoreSelf)} (#{owner.Id.ToString("N0", actor)})");
                }
            }
        }
        else
        {
            foreach (EdibleForagableYield yield in actor.Race.EdibleForagableYields)
            {
                double amount = actor.Location.GetForagableYield(yield.YieldType);
                int bites = (int)(amount / yield.YieldPerBite);
                if (bites > 0.0)
                {
                    sb.AppendLine(
                        $"There is approximately {bites.ToString("N0", actor).Colour(Telnet.Green)} bite{(bites == 1 ? "" : "s")} worth of {yield.YieldType.Colour(Telnet.Cyan)} yield here.");
                }
            }
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    [PlayerCommand("Vicinity", "vicinity")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("Vicinity", @"The vicinity command is used to get an idea of which items and characters are in your immediate vicinity or the immediate vicinity of a target. This is helpful because it might affect certain outcomes like who can hear you when you whisper, or who is in close proximity when area damage is taken.

The syntax is either:

	#3vicinity#0 - shows all of the things in your own vicinity
	#3vicinity <target>#0 - shows the vicinity information for the target", AutoHelp.HelpArg)]
    protected static void Vicinity(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        IPerceiver target = actor;
        if (!ss.IsFinished)
        {
            target = actor.TargetLocal(ss.SafeRemainingArgument) as IPerceiver;
            if (target is null)
            {
                actor.OutputHandler.Send("You don't see anything like that here.");
                return;
            }
        }
        StringBuilder sb = new();
        sb.AppendLine($"The following things are in {(target == actor ? "your" : target.HowSeen(actor, type: DescriptionType.Possessive))} vicinity:");
        sb.AppendLine();
        var vicinityRange = RouteRange(actor, "RouteCellImmediateDistanceMetres",
            RouteSpatialConfiguration.Default.ImmediateDistanceMetres);
        foreach (ICharacter thing in PerceivablesWithinRouteRange<ICharacter>(target, vicinityRange)
                     .Where(x => (x.ColocatedWith(target) || x.InVicinity(target)) && actor.CanSee(x)))
        {
            sb.AppendLine(thing.HowSeen(actor));
        }

        foreach (IGameItem thing in PerceivablesWithinRouteRange<IGameItem>(target, vicinityRange)
                     .Where(x => (x.ColocatedWith(target) || x.InVicinity(target)) && actor.CanSee(x)))
        {
            sb.AppendLine(thing.HowSeen(actor));
        }

        foreach (
            IGameItem thing in
            PerceivablesWithinRouteRange<IGameItem>(actor, vicinityRange)
                 .SelectNotNull(x => x.GetItemType<ITable>())
                 .SelectMany(x => x.Chairs)
                 .Select(x => x.Parent)
                 .Where(x => x.InVicinity(actor) && actor.CanSee(x)))
        {
            sb.AppendLine(thing.HowSeen(actor));
        }

        actor.OutputHandler.Send(sb.ToString());
    }

	[PlayerCommand("Proximity", "proximity", "proximities")]
	[RequiredCharacterState(CharacterState.Conscious)]
	[HelpInfo("Proximity", @"The #3proximity#0 command shows visible characters and items ordered by their spatial relationship to you or another target.

	#3proximity#0 - shows how close visible things are to you
	#3proximity <target>#0 - shows how close visible things are to that target", AutoHelp.HelpArg)]
	protected static void Proximity(ICharacter actor, string input)
	{
		var ss = new StringStack(input.RemoveFirstWord());
		IPerceivable target = actor;
		if (!ss.IsFinished)
		{
			target = actor.TargetLocal(ss.SafeRemainingArgument);
			if (target is null)
			{
				actor.Send("You do not see anything like that here.");
				return;
			}
		}

		if (target is not MudSharp.Body.Position.IPositionable positionable)
		{
			actor.Send("That thing does not have a meaningful spatial proximity.");
			return;
		}

		var things = positionable.LocalThingsAndProximities()
			.Where(x => !ReferenceEquals(x.Thing, target) && x.Proximity < MudSharp.Construction.Proximity.Unapproximable &&
			            actor.CanSee(x.Thing))
			.DistinctBy(x => x.Thing)
			.OrderBy(x => x.Proximity)
			.ThenBy(x => x.Thing.Name)
			.ToList();
		if (things.Count == 0)
		{
			actor.Send("You cannot see anything with a meaningful proximity to that target.");
			return;
		}

		var sb = new StringBuilder();
		sb.AppendLine($"Visible proximities relative to {(ReferenceEquals(target, actor) ? "you" : target.HowSeen(actor))}:");
		foreach (var group in things.GroupBy(x => x.Proximity))
		{
			sb.AppendLine();
			sb.AppendLine($"[{group.Key.Describe().ColourValue()}]");
			foreach (var entry in group)
			{
				sb.AppendLine($"\t{entry.Thing.HowSeen(actor)}");
			}
		}

		actor.Send(sb.ToString());
	}

    [PlayerCommand("Look", "look", "l", "lo", "loo")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("look",
        @"The look command is used to show you specific information about your character's surrounds, and has a few simple variants:

To view your general surroundings: #3look#0
To view the sky and visible celestial bodies: #3look sky#0
To look at something in particular: #3look <thing>#0
To inspect a detail on an item: #3look <keyword> on <item>#0
To look inside something: #3look in <thing>#0
To look at something someone else has: #3look <person> <thing>#0
To look at a door installed in an exit: #3look <direction> <doorkeywords>#0
To look at a person's tattoos: #3look <person> tattoos [<bodypart>]#0
To look at a person's scars: #3look <person> scars [<bodypart>]
To look at graffiti in a location: #3look graffiti [<which>]#0
To look at graffiti on an object: #3look <item> graffiti [<which>]#0
In a RouteRoom, to look longitudinally: #3look forward|backward#0

The use of the look command is affected by various factors such as the ambient light level, the relative skill and attribute levels of you and the things you could potentially see, magical effects, and damage to your eyes.

See also: HELP EVALUATE, HELP SEARCH, HELP SCAN",
        AutoHelp.HelpArg)]
    protected static void Look(ICharacter actor, string input)
    {
		foreach (var person in actor.Location.CharactersInSpatialVicinity(actor).Where(x => x.RoomLayer == actor.RoomLayer))
		foreach (var effect in person.EffectsOfType<MudSharp.Effects.Concrete.AttentionSuppressionEffect>()) effect.Notices(actor, true);
        StringStack ss = new(input.RemoveFirstWord());
        string arg = ss.PopSafe();
        if (arg.Length == 0)
        {
            actor.Body.Look();
            return;
        }

        if (arg.EqualTo("sky") && ss.IsFinished)
        {
            var celestials = actor.Location.Celestials.ToArray();
            if (actor.Location.OutdoorsType(actor) is not (RoomOutdoorsType.Outdoors or RoomOutdoorsType.IndoorsWithWindows) ||
                !(celestials.Any(x => actor.CanSee(x)) || celestials.Length == 0 && actor.CanSee(actor.Location)))
            {
                actor.OutputHandler.Send("You cannot see the sky from here.");
                return;
            }
            if (actor.Location.CurrentWeather(actor)?.ObscuresViewOfSky == true)
            {
                actor.OutputHandler.Send("The weather obscures your view of the sky.");
                return;
            }
            var sky = new StringBuilder(actor.Location.Zone.DescribeSky);
            foreach (var celestial in celestials)
            {
                if (!actor.CanSee(celestial) || celestial is MudSharp.Celestial.Authored.AuthoredCelestial authored &&
                    !authored.CanReceiveEcho(actor, MudSharp.Celestial.Authored.CelestialEchoAudience.BodyVisible)) continue;
                sky.AppendLine();
                sky.AppendLine(celestial.Describe(actor.Location.GetInfo(celestial)).Fullstop());
            }
            actor.OutputHandler.Send(sky.ToString());
            return;
        }

		if (ss.IsFinished && TryRouteDirection(actor, arg, out var routeDirection))
		{
			ShowRouteDirection(actor, routeDirection,
				RouteRange(actor, "RouteCellVeryDistantDistanceMetres",
					RouteSpatialConfiguration.Default.VeryDistantDistanceMetres),
				"look");
			return;
		}

        bool lookin = false;

        if (arg.EqualTo("in"))
        {
            arg = ss.PopSafe();
            if (arg.Length == 0)
            {
                actor.OutputHandler.Send("Look in what?");
                return;
            }

            lookin = true;
        }

        if (arg.EqualTo("graffiti"))
        {
            actor.Body.LookGraffiti(ss.SafeRemainingArgument);
            return;
        }

        IPerceivable target = actor.Target(arg);

        if (target == null)
        {
            var visualRange = RouteRange(actor, "RouteCellVeryDistantDistanceMetres",
                RouteSpatialConfiguration.Default.VeryDistantDistanceMetres);
            List<IGameItem> localItems = PerceivablesWithinRouteRange<IGameItem>(actor, visualRange)
                .Where(x => actor.CanSee(x) && x.Permits(ItemInteractionRestriction.RoomListing)).ToList();
            List<IGameItemGroup> groups = localItems
                              .SelectNotNull(x => x.ItemGroup)
                              .Distinct()
                              .ConcatIfNotNull(localItems.Count > 25 ? GameItemProto.TooManyItemsGroup : null)
                              .ToList();
            List<PuddleGameItemComponent> puddles = localItems.SelectNotNull(x => x.GetItemType<PuddleGameItemComponent>()).ToList();
            List<PuddleGameItemComponent> bloodPuddles = puddles.Where(x => x.LiquidMixture.Instances.All(y => y is BloodLiquidInstance)).ToList();
            ITag commodityTag = actor.Gameworld.Tags.Get(actor.Gameworld.GetStaticLong("PuddleResidueTagId"));
            List<ICommodity> residues = (commodityTag is not null ? localItems
                                                       .SelectNotNull(x => x.GetItemType<ICommodity>())
                                                       .Where(x => x.Tag == commodityTag) : Enumerable.Empty<ICommodity>()).ToList();

            if (puddles.Any())
            {
                groups.Add(PuddleGameItemComponentProto.PuddleGroup);
            }

            if (bloodPuddles.Any())
            {
                groups.Add(PuddleGameItemComponentProto.BloodGroup);
            }

            if (residues.Any())
            {
                groups.Add(PuddleGameItemComponentProto.ResidueGroup);
            }

            IGameItemGroup targetGroup = groups.GetFromItemListByKeyword(arg, actor);
            if (targetGroup == null)
            {
                var fullTargetText = string.Join(" ", new[] { arg, ss.SafeRemainingArgument }
                    .Where(x => !string.IsNullOrWhiteSpace(x)));
                if (TryLookAtKeywordDescription(actor, fullTargetText))
                {
                    return;
                }

                actor.OutputHandler.Send("You do not see that to look at.");
                return;
            }

            actor.OutputHandler.Send(targetGroup.LookDescription(actor,
                targetGroup switch
                {
                    not null when GameItemProto.TooManyItemsGroup == targetGroup => localItems,
                    not null when PuddleGameItemComponentProto.PuddleGroup == targetGroup => puddles.Select(x => x.Parent),
                    not null when PuddleGameItemComponentProto.BloodGroup == targetGroup => bloodPuddles.Select(x => x.Parent),
                    not null when PuddleGameItemComponentProto.ResidueGroup == targetGroup => residues.Select(x => x.Parent),
                    _ => localItems.Where(x => x.ItemGroup == targetGroup)
                },
                actor.Location));
            return;
        }

        if (!ss.IsFinished)
        {
            string text = ss.PopSafe();
            // look <item> <lock>
            if (!lookin && ((target as IGameItem)?.IsItemType<ILockable>() ?? false))
            {
                ILockable targetLockable = (target as IGameItem).GetItemType<ILockable>();
                IGameItem targetlock = targetLockable.Locks.Select(x => x.Parent).GetFromItemListByKeyword(text, actor);
                if (targetlock != null)
                {
                    actor.Body.Look(targetlock);
                    return;
                }
            }

            if (target is IMortalPerceiver mp && text.EqualTo("wounds"))
            {
                actor.Body.LookWounds(mp);
                return;
            }

            // look <character> <item>|tattoos|scars
            if (target is ICharacter targetActor)
            {
                if (text.EqualTo("tattoos"))
                {
                    if (!ss.IsFinished)
                    {
                        IBodypart targetPart = targetActor.Body.GetTargetPart(ss.PopSpeech());
                        if (targetPart == null || targetPart is IOrganProto || targetPart is IBone)
                        {
                            actor.OutputHandler.Send(
                                $"{targetActor.HowSeen(actor, true)} does not have any such bodypart.");
                            return;
                        }

                        actor.Body.LookTattoos(targetActor, targetPart);
                        return;
                    }

                    actor.Body.LookTattoos(targetActor);
                    return;
                }

                if (text.EqualTo("scars"))
                {
                    if (!ss.IsFinished)
                    {
                        IBodypart targetPart = targetActor.Body.GetTargetPart(ss.PopSpeech());
                        if (targetPart == null || targetPart is IOrganProto || targetPart is IBone)
                        {
                            actor.OutputHandler.Send(
                                $"{targetActor.HowSeen(actor, true)} does not have any such bodypart.");
                            return;
                        }

                        actor.Body.LookScars(targetActor, targetPart);
                        return;
                    }

                    actor.Body.LookScars(targetActor);
                    return;
                }

                if (lookin && !targetActor.WillingToPermitInventoryManipulation(actor))
                {
                    actor.OutputHandler.Send(
                        $"{targetActor.HowSeen(actor, true)} is not willing to let you interact with {targetActor.ApparentGender(actor).Possessive()} inventory.");
                    return;
                }

                target = targetActor.Body.ExternalItemsForOtherActors.Where(x => actor.CanSee(x))
                                    .GetFromItemListByKeyword(text, actor);
                if (target == null)
                {
                    actor.Send(
                        $"{targetActor.HowSeen(actor, true)} {(targetActor == actor ? "do" : "does")} not have anything like that to look at.");
                    return;
                }
            }
            else if (target is IGameItem item)
            {
                if (text.EqualTo("graffiti"))
                {
                    actor.Body.LookGraffitiThing(item, ss.SafeRemainingArgument);
                    return;
                }
            }
        }

        if (lookin)
        {
            actor.Body.LookIn(target);
        }
        else
        {
            actor.Body.Look(target);
        }
    }

	private static bool TryLookAtKeywordDescription(ICharacter actor, string query)
	{
		if (string.IsNullOrWhiteSpace(query)) return false;

		var explicitOn = query.LastIndexOf(" on ", StringComparison.OrdinalIgnoreCase);
		if (explicitOn > 0)
		{
			var descriptionQuery = query[..explicitOn].Trim();
			var itemQuery = query[(explicitOn + 4)..].Trim();
			if (itemQuery.Length > 0 && actor.Target(itemQuery) is IGameItem explicitItem && actor.CanSee(explicitItem))
			{
				var description = MudSharp.GameItems.KeywordDescriptionResolver.Find(descriptionQuery, false,
					[(true, explicitItem.Components.OfType<MudSharp.GameItems.IKeywordDescriptionProvider>())]);
				if (description is not null)
				{
					actor.OutputHandler.Send(description.Description);
					return true;
				}
			}
		}

		var visualRange = RouteRange(actor, "RouteCellVeryDistantDistanceMetres",
			RouteSpatialConfiguration.Default.VeryDistantDistanceMetres);
		var contextualItems = actor.Body.ExternalItems.Concat(PerceivablesWithinRouteRange<IGameItem>(actor, visualRange)).Distinct().ToArray();
		var providers = contextualItems.Select(item => (actor.CanSee(item),
			item.Components.OfType<MudSharp.GameItems.IKeywordDescriptionProvider>())).ToList();
		providers.Add((actor.CanSee(actor.Location), actor.Location.EffectsOfType<MudSharp.Effects.Concrete.KeywordDescriptionsEffect>().Where(x => x.Applies(actor))
			.Cast<MudSharp.GameItems.IKeywordDescriptionProvider>()));
		var contextualDescription = MudSharp.GameItems.KeywordDescriptionResolver.Find(query, false, providers);
		if (contextualDescription is not null)
		{
			actor.OutputHandler.Send(contextualDescription.Description);
			return true;
		}

		return false;
	}

	private static bool TryHandleDirectionalRouteScan(
		ICharacter actor,
		string argument,
		double roomEquivalentRange,
		string verb)
	{
		if (!TryRouteDirection(actor, argument, out var direction))
		{
			return false;
		}

		var route = actor.Location.RouteDefinition!;
		actor.OutputHandler.Handle(new EmoteOutput(new Emote(
			$"@ {verb}|{verb}s {DirectionLabel(route, direction)}.", actor),
			flags: OutputFlags.Insigificant));
		ShowRouteDirection(
			actor,
			direction,
			Math.Max(0.0, roomEquivalentRange * route.MetresPerRoomEquivalent),
			"scan");
		return true;
	}

	private static bool TryRouteDirection(
		ICharacter actor,
		string argument,
		out RouteRoomDirection direction)
	{
		direction = RouteRoomDirection.Positive;
		if (actor.Location.RouteDefinition is not { } route || string.IsNullOrWhiteSpace(argument))
		{
			return false;
		}

		var text = argument.Trim();
		if (text.EqualToAny("forward", "forwards", "positive") ||
			text.EqualTo(route.PositiveDirectionName))
		{
			direction = RouteRoomDirection.Positive;
			return true;
		}

		if (text.EqualToAny("backward", "backwards", "negative") ||
			text.EqualTo(route.NegativeDirectionName))
		{
			direction = RouteRoomDirection.Negative;
			return true;
		}

		return false;
	}

	private static void ShowRouteDirection(
		ICharacter actor,
		RouteRoomDirection direction,
		double maximumDistanceMetres,
		string action)
	{
		var route = actor.Location.RouteDefinition;
		var origin = RouteSpatialService.Instance.GetEffectiveLocation(actor);
		if (route is null || !origin.RoutePositionMetres.HasValue)
		{
			actor.OutputHandler.Send("You are not positioned in a RouteRoom.");
			return;
		}

		var positive = direction == RouteRoomDirection.Positive;
		var originPosition = origin.RoutePositionMetres.Value;
		var candidates = RouteSpatialService.Instance.GetPerceivablesWithin(
				origin,
				maximumDistanceMetres,
				x => !ReferenceEquals(x, actor) && x.RoomLayer == actor.RoomLayer && actor.CanSee(x))
			.Select(x => (Perceivable: x, Location: RouteSpatialService.Instance.GetEffectiveLocation(x)))
			.Where(x => x.Location.RoutePositionMetres.HasValue)
			.Where(x => positive
				? x.Location.RoutePositionMetres!.Value > originPosition + 0.0005
				: x.Location.RoutePositionMetres!.Value < originPosition - 0.0005)
			.OrderBy(x => Math.Abs(x.Location.RoutePositionMetres!.Value - originPosition))
			.ToList();

		var landmarks = route.Landmarks
			.Where(x => positive
				? x.PositionMetres > originPosition + 0.0005
				: x.PositionMetres < originPosition - 0.0005)
			.Where(x => Math.Abs(x.PositionMetres - originPosition) <= maximumDistanceMetres)
			.OrderBy(x => Math.Abs(x.PositionMetres - originPosition))
			.ToList();
		var portals = route.ExitAnchors
			.Select(x => (Anchor: x, Position: positive ? x.MinimumPositionMetres : x.MaximumPositionMetres))
			.Where(x => RouteSpatialService.Instance.IsExitVisible(
				actor,
				x.Anchor.Exit,
				maximumDistanceMetres))
			.Where(x => positive ? x.Position > originPosition + 0.0005 : x.Position < originPosition - 0.0005)
			.Where(x => Math.Abs(x.Position - originPosition) <= maximumDistanceMetres)
			.OrderBy(x => Math.Abs(x.Position - originPosition))
			.ToList();

		var sb = new StringBuilder();
		sb.AppendLine($"You {action} {DirectionLabel(route, direction).ColourName()} along the route:");
		foreach (var landmark in landmarks)
		{
			sb.AppendLine($"\t{landmark.Name.ColourName()} lies {DescribeRouteDistance(actor, Math.Abs(landmark.PositionMetres - originPosition)).ColourValue()} ahead in that direction.{landmark.Description.LeadingSpaceIfNotEmpty()}");
		}

		foreach (var portal in portals)
		{
			sb.AppendLine($"\t{portal.Anchor.Exit.DescribeFor(actor).ColourName()} is {DescribeRouteDistance(actor, Math.Abs(portal.Position - originPosition)).ColourValue()} ahead in that direction.");
		}

		foreach (var candidate in candidates)
		{
			var distance = Math.Abs(candidate.Location.RoutePositionMetres!.Value - originPosition);
			sb.AppendLine($"\t{candidate.Perceivable.HowSeen(actor, true, DescriptionType.Long)} [{DescribeRouteDistance(actor, distance).ColourValue()}]");
			if (candidate.Perceivable is IMortalPerceiver mortal)
			{
				actor.SeeTarget(mortal);
			}
		}

		if (landmarks.Count == 0 && portals.Count == 0 && candidates.Count == 0)
		{
			sb.AppendLine("\tYou see nothing worth taking notice of.");
		}

		actor.OutputHandler.Send(sb.ToString());
	}

	private static string DirectionLabel(IRouteRoomDefinition route, RouteRoomDirection direction)
	{
		return direction == RouteRoomDirection.Positive
			? route.PositiveDirectionName
			: route.NegativeDirectionName;
	}

	private static string DescribeRouteDistance(ICharacter actor, double metres)
	{
		return actor.Gameworld.UnitManager.DescribeMostSignificantExact(
			metres / actor.Gameworld.UnitManager.BaseHeightToMetres,
			Framework.Units.UnitType.Length,
			actor);
	}

	private static string ScanLayerTag(IPerceivable target, ICharacter actor) =>
		target.Location?.Terrain(actor)?.LayerName(target.RoomLayer) is { } label
			? $"[{label}]".ColourName()
			: target.RoomLayer.ColouredTag();

    private static void DisplayForScan(ICharacter actor, IEnumerable<ICharacter> characters, StringBuilder sb,
        bool useLayerTags)
    {
        foreach (IMovement move in characters.SelectNotNull(x => x.Movement).Distinct().Where(x => x.SeenBy(actor)))
        {
            sb.Append(move.Describe(actor).Colour(Telnet.Yellow));
            if (useLayerTags)
            {
                sb.Append(" ");
                sb.Append(ScanLayerTag(move.CharacterMovers.First(), actor));
            }

            sb.AppendLine();
            foreach (ICharacter ch in move.CharacterMovers.Where(x => actor.CanSee(x)))
            {
                actor.SeeTarget(ch);
            }
        }

        foreach (ICharacter ch in characters.Where(x => x.Movement == null))
        {
            sb.Append(ch.HowSeen(actor, true, DescriptionType.Long));
            if (useLayerTags)
            {
                sb.Append(" ");
                sb.Append(ScanLayerTag(ch, actor));
            }

            sb.AppendLine();
            actor.SeeTarget(ch);
        }
    }

    private static void DisplayForScan(ICharacter actor, IEnumerable<IGameItem> items, StringBuilder sb,
        bool useLayerTags)
    {
        IEnumerable<IGrouping<RoomLayer, IGameItem>> layerItems = items.Where(x => x.Permits(ItemInteractionRestriction.RoomListing)).GroupBy(x => x.RoomLayer);
        foreach (IGrouping<RoomLayer, IGameItem> layerItem in layerItems)
        {
            if (layerItem.GroupBy(x => x.ItemGroup).Sum(x => x.Key != null ? 1 : x.Count()) > 25 &&
                GameItemProto.TooManyItemsGroup != null)
            {
                sb.Append(GameItemProto.TooManyItemsGroup.Describe(actor, layerItem, layerItem.First().Location)
                                       .Fullstop().Colour(Telnet.Cyan));
                if (useLayerTags)
                {
                    sb.Append(" ");
                    sb.Append(ScanLayerTag(layerItem.First(), actor));
                }

                sb.AppendLine();
            }
            else
            {
                foreach (IGrouping<IGameItemGroup, IGameItem> group in layerItem.GroupBy(x => x.ItemGroup).OrderBy(x => x.Key == null))
                {
                    if (group.Key != null)
                    {
                        sb.Append(group.Key.Describe(actor, group.AsEnumerable(), group.First().Location).Fullstop()
                                       .Colour(Telnet.Cyan));
                        if (useLayerTags)
                        {
                            sb.Append(" ");
                            sb.Append(ScanLayerTag(group.First(), actor));
                        }

                        sb.AppendLine();
                    }
                    else
                    {
                        foreach (IGameItem item in group)
                        {
                            sb.Append(item.HowSeen(actor, true, DescriptionType.Long));
                            if (useLayerTags)
                            {
                                sb.Append(" ");
                                sb.Append(ScanLayerTag(item, actor));
                            }

                            sb.AppendLine();
                        }
                    }
                }
            }
        }

        foreach (IGameItem item in items)
        {
            actor.SeeTarget(item);
        }
    }

	// The roll belongs to an explicit scan. Building an ordinary scene must never
	// perform a skill check. Only the player command scans beyond this location.
	internal static (Dictionary<Difficulty, CheckOutcome> Outcomes, List<ICharacter> Characters, List<IGameItem> Items)
		QuickScanHere(ICharacter actor, SizeCategory userSetSize = SizeCategory.Nanoscopic)
	{
		ICheck check = actor.Gameworld.GetCheck(CheckType.QuickscanPerceptionCheck);
		Dictionary<Difficulty, CheckOutcome> allOutcomes = check.CheckAgainstAllDifficulties(actor, Difficulty.Normal, null);
		Difficulty difficulty = actor.Location.SpotDifficulty(actor).StageDown(1);
		CheckOutcome outcome = allOutcomes[difficulty];
		SizeCategory minSize = actor.CurrentContextualSize(SizeContext.None);
		switch (outcome.Outcome)
		{
			case Outcome.MinorPass:
				minSize = minSize.ChangeSize(-1);
				break;
			case Outcome.Pass:
				minSize = minSize.ChangeSize(-2);
				break;
			case Outcome.MajorPass:
				minSize = minSize.ChangeSize(-3);
				break;
		}

		if (minSize < userSetSize)
		{
			minSize = userSetSize;
		}

		var quickScanRange = RouteRange(actor, "RouteCellVeryDistantDistanceMetres",
			RouteSpatialConfiguration.Default.VeryDistantDistanceMetres);
		List<IGameItem> sameRoomItems = PerceivablesWithinRouteRange<IGameItem>(actor, quickScanRange, true).Where(x =>
			x.RoomLayer != actor.RoomLayer &&
			x.Size >= minSize &&
			actor.CanSee(x, PerceiveIgnoreFlags.IgnoreObscured)
		).ToList();
		List<ICharacter> sameRoomCharacters = PerceivablesWithinRouteRange<ICharacter>(actor, quickScanRange, true).Where(x =>
			x.RoomLayer != actor.RoomLayer &&
			x.CurrentContextualSize(SizeContext.Scan) >= minSize &&
			actor.CanSee(x, PerceiveIgnoreFlags.IgnoreObscured)
		).ToList();
		return (allOutcomes, sameRoomCharacters, sameRoomItems);
	}

    [PlayerCommand("QuickScan", "quickscan", "qscan", "qs")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("quickscan", @"The #3quickscan#0 command is used to quickly scan your surroundings, seeing into adjacent rooms and other room layers and potentially acquiring ranged targets.

Quickscan is instant and doesn't echo, but only sees a single room away and has a lower chance to spot than other scan methods.

There are several syntaxes you can use with this command:

	#3qs#0 - quickly scan all of the exits and other layers in your current location
	#3qs <size>#0 - show only items and people equal or larger than a particular size
	#3qs <exit>#0 - show only a particular exit
	#3qs <size> <exit>#0 - combination of the previous two options.
	#3qs forward|backward#0 - scan longitudinally in a RouteRoom.

See also the #3scan#0, #3longscan#0 and #3search#0 commands.", AutoHelp.HelpArg)]
    protected static void QuickScan(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
		if (TryHandleDirectionalRouteScan(actor, ss.SafeRemainingArgument, 1.0, "quickly scan"))
		{
			return;
		}

        List<IRoomExit> exits = null;
        SizeCategory userSetSize = SizeCategory.Nanoscopic;
        List<RoomLayer> layers = actor.Location.Terrain(actor).TerrainLayers.ToList();
        string exitArg = string.Empty;
        if (ss.IsFinished)
        {
            exits = actor.Location
                         .ExitsFor(actor)
                         .ToList();
        }
        else
        {
            string sizeArg = ss.PopSpeech();
            exitArg = ss.IsFinished ? "" : ss.SafeRemainingArgument;

            if (sizeArg.TryParseEnum<SizeCategory>(out SizeCategory setSize))
            {
                userSetSize = setSize;
            }
            else
            {
                exitArg = sizeArg;
            }

            if (!exitArg.Equals(string.Empty))
            {
                IRoomExit exit = actor.Location.GetExitKeyword(exitArg, actor);
                if (exit is null)
                {
                    actor.OutputHandler.Send($"There is no exit identified by the keyword {exitArg.ColourCommand()}.");
                    return;
                }

                exits = [exit];
            }
            else
            {
                exits = actor.Location.ExitsFor(actor).ToList();
            }
        }

        exits = exits.Where(x => actor.CanSee(actor.Location, x)).ToList();

        if ((!exits.Any() && layers.Count <= 1) || exits.Any(x => x == null))
        {
            actor.Send(string.IsNullOrEmpty(exitArg)
                ? "There are no visible exits or other layers for you to scan."
                : $"There is no exit identified by the keyword {exitArg.ColourCommand()}.");
            return;
        }

        var (allOutcomes, sameRoomCharacters, sameRoomItems) = QuickScanHere(actor, userSetSize);
        StringBuilder sb = new();
        if (sameRoomCharacters.Any() || sameRoomItems.Any())
        {
            sb.AppendLine($"In the same location as you, you see:");
            DisplayForScan(actor, sameRoomCharacters, sb, true);
            DisplayForScan(actor, sameRoomItems, sb, true);
        }

        foreach (IRoomExit exit in exits)
        {
            if (sb.Length > 0)
            {
                sb.AppendLine();
            }

            if (exit.Exit.Door?.IsOpen == false)
            {
                if (!exit.Exit.Door.CanSeeThrough(actor.Body))
                {
                    sb.AppendLine(
                        $"To {exit.OutboundDirectionDescription}, you can see nothing because of {exit.Exit.Door.Parent.HowSeen(actor)}.");
                    continue;
                }

                if (!actor.Body.CanSee(exit.Destination))
                {
                    sb.AppendLine($"To {exit.OutboundDirectionDescription}, you can see nothing.");
                    continue;
                }

                sb.AppendLine(
                    $"To {exit.OutboundDirectionDescription} in {exit.Destination.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreLayers)}, you can see the following through {exit.Exit.Door.Parent.HowSeen(actor)}:");
            }
            else if (!actor.Body.CanSee(exit.Destination))
            {
                sb.AppendLine($"To {exit.OutboundDirectionDescription}, you can see nothing.");
                continue;
            }
            else
            {
                sb.AppendLine(
                    $"To {exit.OutboundDirectionDescription} in {exit.Destination.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreLayers)}, you can see the following:");
            }


            var difficulty = exit.Destination.SpotDifficulty(actor);
            var outcome = allOutcomes[difficulty];
            var minSize = actor.CurrentContextualSize(SizeContext.None);
            switch (outcome.Outcome)
            {
                case Outcome.MinorPass:
                    minSize = minSize.ChangeSize(-1);
                    break;
                case Outcome.Pass:
                    minSize = minSize.ChangeSize(-2);
                    break;
                case Outcome.MajorPass:
                    minSize = minSize.ChangeSize(-3);
                    break;
            }

            if (minSize < userSetSize)
            {
                minSize = userSetSize;
            }

            IRoom location = exit.Destination;
            List<ICharacter> characters = location.Characters.Where(x =>
                x.RoomLayer.CanBeSeenFromLayer(actor.RoomLayer) &&
                x.CurrentContextualSize(SizeContext.Scan) >= minSize &&
                actor.CanSee(x, PerceiveIgnoreFlags.IgnoreObscured)).ToList();
            List<IGameItem> items = location.GameItems.Where(x =>
                x.RoomLayer.CanBeSeenFromLayer(actor.RoomLayer) && x.Size > minSize &&
                actor.CanSee(x, PerceiveIgnoreFlags.IgnoreObscured)).ToList();
            if (!items.Any() && !characters.Any())
            {
                sb.AppendLine("You see nothing.");
                continue;
            }

            DisplayForScan(actor, characters, sb, true);
            DisplayForScan(actor, items, sb, true);
        }

        actor.OutputHandler.Send(sb.ToString(), false, true);
    }

    [PlayerCommand("Scan", "scan", "sca")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("scan", @"The #3scan#0 command is used to scan your surroundings, seeing into adjacent rooms and other room layers and potentially acquiring ranged targets.

Scan takes a little bit of time and does echo to others, but can be used while moving and has some bonuses compared to quick scanning. Scan can see up to 2 rooms away.

There are several syntaxes you can use with this command:

	#3scan#0 - scan all of the exits and other layers in your current location
	#3scan <size>#0 - show only items and people equal or larger than a particular size
	#3scan <exit>#0 - show only a particular exit
	#3scan <size> <exit>#0 - combination of the previous two options.
	#3scan forward|backward#0 - scan longitudinally in a RouteRoom.

See also the #3quickscan#0, #3longscan#0 and #3search#0 commands.", AutoHelp.HelpArg)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [NoMeleeCombatCommand]
    protected static void Scan(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
		if (TryHandleDirectionalRouteScan(actor, ss.SafeRemainingArgument, 2.0, "scan"))
		{
			return;
		}

        List<IRoomExit> exits = null;
        List<RoomLayer> layers = actor.Location.Terrain(actor).TerrainLayers.ToList();
        SizeCategory userSetSize = SizeCategory.Nanoscopic;
        string exitArg = string.Empty;
        if (ss.IsFinished)
        {
            exits = actor.Location
                         .ExitsFor(actor)
                         .ToList();
        }
        else
        {
            string sizeArg = ss.PopSpeech();
            exitArg = ss.IsFinished ? "" : ss.SafeRemainingArgument;

            if (sizeArg.TryParseEnum<SizeCategory>(out SizeCategory setSize))
            {
                userSetSize = setSize;
            }
            else
            {
                exitArg = sizeArg;
            }

            if (!exitArg.Equals(string.Empty))
            {
                IRoomExit exit = actor.Location.GetExitKeyword(exitArg, actor);
                if (exit is null)
                {
                    actor.OutputHandler.Send($"There is no exit identified by the keyword {exitArg.ColourCommand()}.");
                    return;
                }

                exits = [exit];
            }
            else
            {
                exits = actor.Location.ExitsFor(actor).ToList();
            }
        }

        exits = exits.Where(x => actor.CanSee(actor.Location, x)).ToList();

        if ((!exits.Any() && layers.Count <= 1) || exits.Any(x => x == null))
        {
            actor.Send(string.IsNullOrEmpty(exitArg)
                ? "There are no visible exits or other layers for you to scan."
                : $"There is no exit identified by the keyword {exitArg.ColourCommand()}.");
            return;
        }

        actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ begin|begins to scan the horizon.", actor),
            flags: OutputFlags.Insigificant));

        ICheck check = actor.Gameworld.GetCheck(CheckType.ScanPerceptionCheck);
        Dictionary<Difficulty, CheckOutcome> allOutcomes = check.CheckAgainstAllDifficulties(actor, Difficulty.Normal, null);
        Difficulty difficulty = actor.Location.SpotDifficulty(actor);
        CheckOutcome outcome = allOutcomes[difficulty];
        SizeCategory minSize = actor.CurrentContextualSize(SizeContext.None).ChangeSize(-2);
        switch (outcome.Outcome)
        {
            case Outcome.MinorPass:
                minSize = minSize.ChangeSize(-1);
                break;
            case Outcome.Pass:
                minSize = minSize.ChangeSize(-2);
                break;
            case Outcome.MajorPass:
                minSize = minSize.ChangeSize(-3);
                break;
        }

        if (minSize < userSetSize)
        {
            minSize = userSetSize;
        }

        var scanRange = RouteRange(actor, "RouteCellVeryDistantDistanceMetres",
            RouteSpatialConfiguration.Default.VeryDistantDistanceMetres);
        List<IGameItem> sameRoomItems = PerceivablesWithinRouteRange<IGameItem>(actor, scanRange, true).Where(x =>
            x.RoomLayer != actor.RoomLayer &&
            x.RoomLayer.CanBeSeenFromLayer(actor.RoomLayer) &&
            x.Size >= minSize &&
            actor.CanSee(x, PerceiveIgnoreFlags.IgnoreObscured)
        ).ToList();
        List<ICharacter> sameRoomCharacters = PerceivablesWithinRouteRange<ICharacter>(actor, scanRange, true).Where(x =>
            x.RoomLayer != actor.RoomLayer &&
            x.RoomLayer.CanBeSeenFromLayer(actor.RoomLayer) &&
            x.CurrentContextualSize(SizeContext.Scan) >= minSize &&
            actor.CanSee(x, PerceiveIgnoreFlags.IgnoreObscured)
        ).ToList();

        if (sameRoomCharacters.Any() || sameRoomItems.Any())
        {
            StringBuilder isb = new();
            isb.AppendLine($"In the same location as you, you see:");
            isb.AppendLine();
            DisplayForScan(actor, sameRoomCharacters, isb, true);
            DisplayForScan(actor, sameRoomItems, isb, true);
            actor.OutputHandler.Send(isb.ToString());
        }

        if (!exits.Any())
        {
            return;
        }

        actor.AddEffect(new Scanning(actor, from exit in exits
                                            select new Action<IPerceivable>(perc =>
                                            {
                                                IRoomExit cexit = exit;
                                                if (cexit.Exit.Door?.IsOpen == false &&
                                                    !cexit.Exit.Door.CanSeeThrough(actor.Body))
                                                {
                                                    actor.Send(
                                                        $"You can see nothing to the {cexit.OutboundDirectionDescription} because {cexit.Exit.Door.Parent.HowSeen(actor)} is closed.");
                                                    return;
                                                }

                                                actor.OutputHandler.Send(
                                                    new EmoteOutput(
                                                        new Emote(
                                                            $"@ scan|scans the distance towards {cexit.OutboundDirectionDescription}.",
                                                            actor)));

                                                List<(IRoom Room, IEnumerable<IRoomExit> Path)> rooms =
                                                    cexit.Destination.RoomsInVicinity(2, true, true,
                                                             Constants.CardinalDirections.Where(x =>
                                                                          !x.IsOpposingDirection(
                                                                              cexit.OutboundDirection))
                                                                      .ToList(), cexit.OutboundDirection)
                                                         .Except(actor.Location)
                                                         .Select(x => (Room: x,
                                                             Path: actor.PathBetween(x, 5, false, true, true)))
                                                         .Where(x => x.Path.Count() > 0)
                                                         .OrderBy(x => x.Path.Count())
                                                         .ToList();
                                                StringBuilder sb = new();
                                                foreach ((IRoom Room, IEnumerable<IRoomExit> Path) room in rooms)
                                                {
                                                    int distance = room.Path.Select(x => x.OutboundDirection)
                                                                       .DistanceAsCrowFlies();
                                                    difficulty = room.Room.SpotDifficulty(actor).StageUp(distance - 1);
                                                    outcome = allOutcomes[difficulty];
                                                    minSize = actor.CurrentContextualSize(SizeContext.None);
                                                    switch (outcome.Outcome)
                                                    {
                                                        case Outcome.MajorFail:
                                                            minSize = minSize.ChangeSize(2);
                                                            break;
                                                        case Outcome.Fail:
                                                            minSize = minSize.ChangeSize(1);
                                                            break;
                                                        case Outcome.MinorPass:
                                                            minSize = minSize.ChangeSize(-1);
                                                            break;
                                                        case Outcome.Pass:
                                                            minSize = minSize.ChangeSize(-2);
                                                            break;
                                                        case Outcome.MajorPass:
                                                            minSize = minSize.ChangeSize(-3);
                                                            break;
                                                    }

                                                    if (minSize < userSetSize)
                                                    {
                                                        minSize = userSetSize;
                                                    }

                                                    string majorDirection =
                                                        room.Path.DescribeDirection().ToLowerInvariant();

                                                    List<IGameItem> visibleItems = room.Room.GameItems.Where(
                                                                               x => x.RoomLayer.CanBeSeenFromLayer(
                                                                                       actor.RoomLayer) &&
                                                                                   x.Size >= minSize &&
                                                                                   actor.CanSee(x,
                                                                                       PerceiveIgnoreFlags
                                                                                           .IgnoreObscured))
                                                                           .ToList();
                                                    List<ICharacter> visibleCharacters = room.Room.Characters.Where(
                                                            x => x.RoomLayer.CanBeSeenFromLayer(actor.RoomLayer) &&
                                                                 x.CurrentContextualSize(SizeContext.Scan) >= minSize &&
                                                                 actor.CanSee(x, PerceiveIgnoreFlags.IgnoreObscured))
                                                        .ToList();

                                                    if (visibleCharacters.Any() || visibleItems.Any())
                                                    {
                                                        if (sb.Length > 0)
                                                        {
                                                            sb.AppendLine();
                                                        }
                                                        switch (room.Path.Select(x => x.OutboundDirection)
                                                                    .DistanceAsCrowFlies())
                                                        {
                                                            case 1:
                                                                sb.AppendLine(
                                                                    $"Immediately to {majorDirection} in {room.Room.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreLayers)} you can see:");
                                                                break;
                                                            case 2:
                                                                sb.AppendLine(
                                                                    $"Close by to {majorDirection} in {room.Room.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreLayers)} you can see:");
                                                                break;
                                                            case 3:
                                                                sb.AppendLine(
                                                                    $"Far to {majorDirection} in {room.Room.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreLayers)} you can see:");
                                                                break;
                                                            case 4:
                                                                sb.AppendLine(
                                                                    $"Very far to {majorDirection} in {room.Room.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreLayers)} you can see:");
                                                                break;
                                                            default:
                                                                sb.AppendLine(
                                                                    $"Extremely far to {majorDirection} in {room.Room.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreLayers)} you can see:");
                                                                break;
                                                        }

                                                        sb.AppendLine();
                                                    }
                                                    else
                                                    {
                                                        continue;
                                                    }

                                                    DisplayForScan(actor, visibleCharacters, sb, true);
                                                    DisplayForScan(actor, visibleItems, sb, true);
                                                }

                                                if (sb.Length > 0)
                                                {
                                                    actor.OutputHandler.Send(sb.ToString(), false, true);
                                                }
                                                else
                                                {
                                                    actor.OutputHandler.Send(
                                                        "You can't see anything worth taking notice of.");
                                                }
                                            }),
            "scanning the horizon",
            new[] { "general", "scanning" },
            exits.Count,
            TimeSpan.FromSeconds(5)
        ), TimeSpan.FromSeconds(5));
    }

    [PlayerCommand("Longscan", "longscan", "lscan", "ls")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("longscan", @"The #3longscan#0 command is used to thoroughly scan your surroundings, seeing into adjacent rooms and other room layers and potentially acquiring ranged targets.

Long scan takes a longer time than other scna methods and does echo to others, and can not be used while moving. It has major bonuses however, has the best ""visibility arc"" with adjacent room layers and can potentially see longer distances, usually 5 rooms away.

There are several syntaxes you can use with this command:

	#3ls#0 - thoroughly scan all of the exits and other layers in your current location
	#3ls <size>#0 - show only items and people equal or larger than a particular size
	#3ls <exit>#0 - show only a particular exit
	#3ls <size> <exit>#0 - combination of the previous two options.
	#3ls forward|backward#0 - scan longitudinally in a RouteRoom.

See also the #3quickscan#0, #3scan#0 and #3search#0 commands.",
        AutoHelp.HelpArg)]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [NoMeleeCombatCommand]
    [NoMovementCommand]
    protected static void LongScan(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
		if (TryHandleDirectionalRouteScan(actor, ss.SafeRemainingArgument, 5.0, "thoroughly scan"))
		{
			return;
		}

        List<IRoomExit> exits = null;
        List<RoomLayer> layers = actor.Location.Terrain(actor).TerrainLayers.ToList();
        SizeCategory userSetSize = SizeCategory.Nanoscopic;
        string exitArg = string.Empty;
        if (ss.IsFinished)
        {
            exits = actor.Location
                         .ExitsFor(actor)
                         .ToList();
        }
        else
        {
            string sizeArg = ss.PopSpeech();
            exitArg = ss.IsFinished ? "" : ss.SafeRemainingArgument;

            if (sizeArg.TryParseEnum<SizeCategory>(out SizeCategory setSize))
            {
                userSetSize = setSize;
            }
            else
            {
                exitArg = sizeArg;
            }

            if (!exitArg.Equals(string.Empty))
            {
                IRoomExit exit = actor.Location.GetExitKeyword(exitArg, actor);
                if (exit is null)
                {
                    actor.OutputHandler.Send($"There is no exit identified by the keyword {exitArg.ColourCommand()}.");
                    return;
                }

                exits = [exit];
            }
            else
            {
                exits = actor.Location.ExitsFor(actor).ToList();
            }
        }

        exits = exits.Where(x => actor.CanSee(actor.Location, x)).ToList();

        if ((!exits.Any() && layers.Count <= 1) || exits.Any(x => x == null))
        {
            actor.Send(string.IsNullOrEmpty(exitArg)
                ? "There are no visible exits or other layers for you to scan."
                : $"There is no exit identified by the keyword {exitArg.ColourCommand()}.");
            return;
        }

        CheckOutcome scanSpeedOutcome =
            actor.Gameworld.GetCheck(CheckType.LongscanPerceptionCheck).Check(actor, Difficulty.Normal);

        actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ begin|begins to scan the horizon thoroughly.", actor),
            flags: OutputFlags.Insigificant));

        ICheck check = actor.Gameworld.GetCheck(CheckType.LongscanPerceptionCheck);
        Dictionary<Difficulty, CheckOutcome> allOutcomes = check.CheckAgainstAllDifficulties(actor, Difficulty.Normal, null);
        Difficulty difficulty = actor.Location.SpotDifficulty(actor);
        CheckOutcome outcome = allOutcomes[difficulty];
        SizeCategory minSize = actor.CurrentContextualSize(SizeContext.None).ChangeSize(-3);
        switch (outcome.Outcome)
        {
            case Outcome.MinorPass:
                minSize = minSize.ChangeSize(-1);
                break;
            case Outcome.Pass:
                minSize = minSize.ChangeSize(-2);
                break;
            case Outcome.MajorPass:
                minSize = minSize.ChangeSize(-3);
                break;
        }

        if (minSize < userSetSize)
        {
            minSize = userSetSize;
        }

        var longScanRange = RouteRange(actor, "RouteCellVeryDistantDistanceMetres",
            RouteSpatialConfiguration.Default.VeryDistantDistanceMetres);
        List<IGameItem> sameRoomItems = PerceivablesWithinRouteRange<IGameItem>(actor, longScanRange, true).Where(x =>
            x.RoomLayer != actor.RoomLayer &&
            x.RoomLayer.CanBeSeenFromLayer(actor.RoomLayer) &&
            x.Size >= minSize &&
            actor.CanSee(x, PerceiveIgnoreFlags.IgnoreObscured)
        ).ToList();
        List<ICharacter> sameRoomCharacters = PerceivablesWithinRouteRange<ICharacter>(actor, longScanRange, true).Where(x =>
            x.RoomLayer != actor.RoomLayer &&
            x.RoomLayer.CanBeSeenFromLayer(actor.RoomLayer) &&
            x.CurrentContextualSize(SizeContext.Scan) >= minSize &&
            actor.CanSee(x, PerceiveIgnoreFlags.IgnoreObscured)
        ).ToList();

        if (sameRoomCharacters.Any() || sameRoomItems.Any())
        {
            StringBuilder isb = new();
            isb.AppendLine($"In the same location as you, you see:");
            isb.AppendLine();
            DisplayForScan(actor, sameRoomCharacters, isb, true);
            DisplayForScan(actor, sameRoomItems, isb, true);
            actor.OutputHandler.Send(isb.ToString());
        }

        if (!exits.Any())
        {
            return;
        }

        actor.AddEffect(new Scanning(actor, from exit in exits
                                            select new Action<IPerceivable>(perc =>
                                            {
                                                IRoomExit cexit = exit;
                                                if (cexit.Exit.Door?.IsOpen == false &&
                                                    !cexit.Exit.Door.CanSeeThrough(actor.Body))
                                                {
                                                    actor.Send(
                                                        $"You can see nothing to the {cexit.OutboundDirectionDescription} because {cexit.Exit.Door.Parent.HowSeen(actor)} is closed.");
                                                    return;
                                                }

                                                actor.OutputHandler.Send(
                                                    new EmoteOutput(
                                                        new Emote(
                                                            $"@ scan|scans the distance towards {cexit.OutboundDirectionDescription}.",
                                                            actor)));

                                                uint range = actor.MaximumPerceptionRange;
                                                List<(IRoom Room, IEnumerable<IRoomExit> Path)> rooms =
                                                    cexit.Destination.RoomsInVicinity(range, true, true,
                                                             Constants.CardinalDirections.Where(x =>
                                                                          !x.IsOpposingDirection(
                                                                              cexit.OutboundDirection))
                                                                      .ToList(), cexit.OutboundDirection)
                                                         .Except(actor.Location)
                                                         .Select(x => (Room: x,
                                                             Path: actor.PathBetween(x, range, false, true, true)))
                                                         .Where(x => x.Path.Count() > 0)
                                                         .OrderBy(x => x.Path.Count())
                                                         .ToList();
                                                StringBuilder sb = new();
                                                foreach ((IRoom Room, IEnumerable<IRoomExit> Path) room in rooms)
                                                {
                                                    int distance = room.Path.Select(x => x.OutboundDirection)
                                                                       .DistanceAsCrowFlies();
                                                    difficulty = room.Room.SpotDifficulty(actor).StageUp(distance - 1);
                                                    outcome = allOutcomes[difficulty];
                                                    minSize = actor.CurrentContextualSize(SizeContext.None);
                                                    switch (outcome.Outcome)
                                                    {
                                                        case Outcome.MajorFail:
                                                            minSize = minSize.ChangeSize(2);
                                                            break;
                                                        case Outcome.Fail:
                                                            minSize = minSize.ChangeSize(1);
                                                            break;
                                                        case Outcome.MinorPass:
                                                            minSize = minSize.ChangeSize(-1);
                                                            break;
                                                        case Outcome.Pass:
                                                            minSize = minSize.ChangeSize(-2);
                                                            break;
                                                        case Outcome.MajorPass:
                                                            minSize = minSize.ChangeSize(-3);
                                                            break;
                                                    }

                                                    if (minSize < userSetSize)
                                                    {
                                                        minSize = userSetSize;
                                                    }

                                                    string majorDirection =
                                                        room.Path.DescribeDirection().ToLowerInvariant();
                                                    List<IGameItem> visibleItems = room.Room.GameItems.Where(
                                                                               x =>
                                                                                   x.RoomLayer
                                                                                       .CanBeSeenFromLayerForLongscan(
                                                                                           actor.RoomLayer) &&
                                                                                   x.Size >= minSize &&
                                                                                   actor.CanSee(x,
                                                                                       PerceiveIgnoreFlags
                                                                                           .IgnoreObscured))
                                                                           .ToList();
                                                    List<ICharacter> visibleCharacters = room.Room.Characters.Where(
                                                            x =>
                                                                x.RoomLayer.CanBeSeenFromLayerForLongscan(
                                                                    actor.RoomLayer) &&
                                                                x.CurrentContextualSize(SizeContext.Scan) >= minSize &&
                                                                actor.CanSee(x, PerceiveIgnoreFlags.IgnoreObscured))
                                                        .ToList();

                                                    if (visibleCharacters.Any() || visibleItems.Any())
                                                    {
                                                        if (sb.Length > 0)
                                                        {
                                                            sb.AppendLine();
                                                        }
                                                        switch (room.Path.Select(x => x.OutboundDirection)
                                                                    .DistanceAsCrowFlies())
                                                        {
                                                            case 1:
                                                                sb.AppendLine(
                                                                    $"Immediately to {majorDirection} in {room.Room.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreLayers)} you can see:");
                                                                break;
                                                            case 2:
                                                                sb.AppendLine(
                                                                    $"Close by to {majorDirection} in {room.Room.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreLayers)} you can see:");
                                                                break;
                                                            case 3:
                                                                sb.AppendLine(
                                                                    $"Far to {majorDirection} in {room.Room.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreLayers)} you can see:");
                                                                break;
                                                            case 4:
                                                                sb.AppendLine(
                                                                    $"Very far to {majorDirection} in {room.Room.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreLayers)} you can see:");
                                                                break;
                                                            default:
                                                                sb.AppendLine(
                                                                    $"Extremely far to {majorDirection} in {room.Room.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreLayers)} you can see:");
                                                                break;
                                                        }

                                                        sb.AppendLine();
                                                    }

                                                    DisplayForScan(actor, visibleCharacters, sb, true);
                                                    DisplayForScan(actor, visibleItems, sb, true);
                                                }

                                                if (sb.Length > 0)
                                                {
                                                    actor.OutputHandler.Send(sb.ToString(), false, true);
                                                }
                                                else
                                                {
                                                    actor.OutputHandler.Send(
                                                        "You can't see anything worth taking notice of.");
                                                }
                                            }),
            "scanning the horizon",
            new[] { "general", "scanning" },
            exits.Count,
            TimeSpan.FromSeconds(25 - 3 * scanSpeedOutcome.SuccessDegrees())
        ), TimeSpan.FromSeconds(25 - 3 * scanSpeedOutcome.SuccessDegrees()));
    }

    [PlayerCommand("Watch", "watch")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [NoMeleeCombatCommand]
    [HelpInfo("watch", @"The #3watch#0 command is used to watch for movement and activity in adjacent locations to where you are, and be alerted when it occurs. It can also watch a non-ambient media monitor feed.

You can watch any or all rooms adjacent to you, however if you move, enter combat or lose consciousness you will stop watching.

The syntax is as follows:

	#3watch <direction>#0 - watch only the room to the direction
	#3watch all#0 - watch all rooms adjacent to you
	#3watch none#0 - stop watching any rooms
	#3watch feed <monitor>#0 - opt in to a local media monitor
	#3watch feed none#0 - stop watching media monitors", AutoHelp.HelpArgOrNoArg)]
    protected static void Watch(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.Peek().EqualTo("feed"))
        {
            WatchFeed(actor, ss);
            return;
        }

        if (ss.Peek().EqualToAny("none", "off", "stop", "clear"))
        {
            if (actor.EffectsOfType<WatchMaster>().Any())
            {
                actor.RemoveAllEffects(x => x.IsEffectType<WatchMaster>(), true);
                actor.OutputHandler.Send("You are no longer watching your surroundings.");
                return;
            }

            actor.OutputHandler.Send("You aren't watching anything in particular to stop.");
            return;
        }

        List<IRoomExit> exits = new();
        if (ss.Peek().EqualTo("all"))
        {
            exits.AddRange(actor.Location.ExitsFor(actor));
        }
        else
        {
            while (!ss.IsFinished)
            {
                IRoomExit exit = actor.Location.GetExitKeyword(ss.PopSpeech(), actor);
                if (exit == null)
                {
                    actor.OutputHandler.Send($"There is no exit with a keyword of {ss.Last.Colour(Telnet.Yellow)}.");
                    return;
                }

                if (exit.Exit.Door?.IsOpen == false && !exit.Exit.Door.CanSeeThrough(actor.Body))
                {
                    actor.OutputHandler.Send(
                        $"You can't see through {exit.Exit.Door.Parent.HowSeen(actor)}, so you can't watch the location with the keyword {ss.Last.Colour(Telnet.Yellow)}.");
                    return;
                }

                if (!exits.Contains(exit))
                {
                    exits.Add(exit);
                }
            }
        }

        if (!exits.Any())
        {
            actor.OutputHandler.Send("You don't see any exits like that to watch.");
            return;
        }

        actor.RemoveAllEffects(x => x.IsEffectType<WatchMaster>(), true);
        WatchMaster effect = new(actor);
        actor.AddEffect(effect);
        foreach (IRoomExit exit in exits)
        {
            effect.AddSpiedRoom(exit.Destination);
        }

        actor.OutputHandler.Send(
            $"You begin watching the locations accessed via the exits to {exits.Select(x => x.OutboundDirectionDescription).ListToString()}.");
    }

	private static void WatchFeed(ICharacter actor, StringStack command)
	{
		command.PopSpeech();
		if (command.IsFinished)
		{
			actor.Send("Which media monitor do you want to watch?");
			return;
		}

		if (command.Peek().EqualToAny("none", "off", "stop", "clear"))
		{
			var stopped = actor.Gameworld.Items
				.SelectMany(x => x.GetItemTypes<IMediaMonitor>())
				.Count(x => x.StopWatching(actor));
			actor.Send(stopped > 0
				? "You stop watching media feeds."
				: "You are not currently watching any media feed.");
			return;
		}

		var item = actor.TargetItem(command.PopSpeech());
		var monitor = item?.GetItemType<IMediaMonitor>();
		if (monitor is null)
		{
			actor.Send("You do not see a media monitor like that.");
			return;
		}

		if (!monitor.Watch(actor, out var error))
		{
			actor.Send(error);
			return;
		}

		actor.Send($"You begin watching {item.HowSeen(actor)}.");
	}

    [PlayerCommand("Point", "point")]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("point",
        @"This command allows you to point out targets that you have sighted (see #3targets#0) to everyone in the same location as you. 

The syntax is #3point <target>#0 or #3point current#0 to point at somebody you're targeting in combat.

Note: The targets are ordered in the same order that they appear in the #3targets#0 command for the purposes of working out the best keywords.",
        AutoHelp.HelpArgOrNoArg)]
    protected static void Point(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        string targetText = ss.PopSpeech();
        IMortalPerceiver target;
        if (targetText.EqualTo("current") && actor.CombatTarget != null)
        {
            target = actor.CombatTarget as IMortalPerceiver;
        }
        else
        {
            target = actor.SeenTargets.Where(x => actor.CanSee(x)).GetFromItemListByKeyword(targetText, actor);
        }

        if (target == null)
        {
            actor.OutputHandler.Send("You don't have eyes on any targets like that.");
            return;
        }

        PlayerEmote pemote = null;
        if (!ss.IsFinished)
        {
            pemote = new PlayerEmote(ss.SafeRemainingArgument, actor);
            if (!pemote.Valid)
            {
                actor.OutputHandler.Send(pemote.ErrorMessage);
                return;
            }
        }

        if (actor.ColocatedWith(target))
        {
            actor.OutputHandler.Handle(new MixedEmoteOutput(new Emote($"@ point|points out $1=0", actor, actor, target))
                .Append(pemote));
        }
        else if (actor.Location == target.Location)
        {
            actor.OutputHandler.Handle(
                new MixedEmoteOutput(new Emote($"@ point|points out $1=0, {target.Location.Terrain(actor).LayerName(target.RoomLayer) ?? target.RoomLayer.LocativeDescription()}",
                    actor, actor, target)).Append(pemote));
        }
        else
        {
            List<IRoomExit> path = actor.PathBetween(target, 10, PathSearch.IncludeFireableDoors).ToList();
            if (!path.Any())
            {
                actor.OutputHandler.Send("You can no longer see that target.");
                actor.LoseTarget(target);
                return;
            }

            string distanceDescriptor = "extremely far";
            switch (path.Select(x => x.OutboundDirection).DistanceAsCrowFlies())
            {
                case 1:
                    distanceDescriptor = "immediately";
                    break;
                case 2:
                    distanceDescriptor = "close by";
                    break;
                case 3:
                    distanceDescriptor = "far";
                    break;
                case 4:
                    distanceDescriptor = "very far";
                    break;
            }

            actor.OutputHandler.Handle(new MixedEmoteOutput(new Emote(
                $"@ point|points out $1=0, {distanceDescriptor} to {path.DescribeDirection()} in $2", actor, actor,
                target, target.Location)).Append(pemote));
        }


        foreach (ICharacter person in PerceivablesWithinRouteRange<ICharacter>(actor,
                     RouteRange(actor, "RouteCellImmediateDistanceMetres",
                         RouteSpatialConfiguration.Default.ImmediateDistanceMetres)))
        {
            person.SeeTarget(target);
        }
    }

    [PlayerCommand("Tracks", "tracks")]
    [DelayBlock("general", "You must first stop {0} before you can do that.")]
    [NoMeleeCombatCommand]
    [NoMovementCommand]
    [RequiredCharacterState(CharacterState.Able)]
    [HelpInfo("tracks", @"The #3tracks#0 command is used to begin searching the area for tracks from movement and smell-trackable scent trails. You will continue to look for tracks until you use the #3stop#0 command. You can never be totally sure whether you have found all the tracks or whether you just aren't good enough to find the hardest ones.

Depending on your racial abilities you may be able to use both visual and smell-based tracking. You don't need to do anything to specify these, it will be automatically applied if it applies.

The syntax is simply #3tracks#0.", AutoHelp.HelpArg)]
    protected static void Tracks(ICharacter actor, string input)
    {
        if (actor.IsAdministrator())
        {
            AdminTracks(actor);
            return;
        }

        StringStack ss = new(input.RemoveFirstWord());
        actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ begin|begins searching the location for tracks.", actor, actor), flags: OutputFlags.SuppressObscured));
        actor.AddEffect(new LookingForTracks(actor), LookingForTracks.GetLookingForTracksTime(actor));
    }

    private static void AdminTracks(ICharacter actor)
    {
        List<ITrack> tracks = actor.Location.Tracks.Where(x => x.RoomLayer == actor.RoomLayer).ToList();
        List<IScentTrailEffect> scents = actor.Location.EffectsOfType<IScentTrailEffect>()
                                              .Where(x => x.RoomLayer == actor.RoomLayer)
                                              .ToList();
        if (tracks.Count == 0 && scents.Count == 0)
        {
            actor.OutputHandler.Send("There are no tracks or scent trails here.");
            return;
        }
        StringBuilder sb = new();
        sb.AppendLine("There are the following tracks and scent trails here:");
        sb.AppendLine();
        int i = 1;
        foreach (ITrack track in tracks)
        {
            sb.AppendLine($"{i++.ToString("N0", actor)}) {track.DescribeForTracksCommand(actor)}");
        }
        foreach (IScentTrailEffect scent in scents)
        {
            sb.AppendLine($"{i++.ToString("N0", actor)}) {scent.DescribeForTracksCommand(actor)}");
        }

        actor.OutputHandler.Send(sb.ToString());
    }
}
