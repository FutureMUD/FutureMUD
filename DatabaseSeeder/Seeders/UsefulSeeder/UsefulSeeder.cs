using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Employment;
using MudSharp.Form.Characteristics;
using MudSharp.Form.Material;
using MudSharp.Form.Shape;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;
using MudSharp.Models;
using MudSharp.NPC.AI;
using MudSharp.RPG.Checks;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Xml.Linq;

namespace DatabaseSeeder.Seeders;

public partial class UsefulSeeder : IFoundationSeeder
{
	private static readonly (string Name, GamePlayerProfile Profile)[] GamePlayers =
	[
		("TeachingGamePlayer", new GamePlayerProfile { Invite = true, Sociability = 60 }),
		("CautiousGamePlayer", new GamePlayerProfile { Teach = false, Caution = 80, Aggression = 25, Deception = 5 }),
		("BoldGamePlayer", new GamePlayerProfile { Teach = false, Ability = 80, Aggression = 75, Caution = 30, Deception = 35 }),
		("WatchfulGamePlayer", new GamePlayerProfile
		{
			Teach = false, Invite = false, PreferredTricks = [GameTrick.Glimpse],
			TrickChance = 0, Risk = 0, FocusChance = 45, Suspicion = 65, ChallengeChance = 45, RefusalChance = 60
		})
	];

    private static readonly string[] StockAiExampleNames =
    [
        "CommandableOwner",
        "CommandableClanOutranks",
        "BasicDoorguard",
        "SparPartner",
        "RandomWanderer",
        "AggressiveToAllOtherSpecies",
        "RescueClanBrothers",
        "VerminScavenge",
        "TrackingAggressiveToAllOtherSpecies",
        "BasicSelfCare",
        "BasicMount",
        "ExampleArenaParticipant",
        "ExampleArborealWanderer",
        "ExampleDenBuilder",
        "ExampleLairScavenger",
		.. GamePlayers.Select(x => x.Name)
    ];

    private static readonly string[] StockItemMarkers =
    [
        "Container_Table",
        "Door_Normal_Tiny",
        "Container_Bookcase_Shelves",
        "Insulation_Minor",
        "Destroyable_Misc",
        "Destroyable_Shield",
        "Torch_Infinite",
        "Smokeable_Cigar",
        "DragAid_Stretcher",
        "Treatment_AntiInflammatory_Single",
        "TimePiece_PocketWatch",
        "TimePiece_Antiquity_Sundial",
        "WaterSource_Antiquity_PublicWell",
        "Infinite_PublicTapWaterSource",
        "Infinite_DrinkingFountainWaterSource",
        "Infinite_PublicPumpWaterSource",
        "Infinite_StandpipeWaterSource",
        "Infinite_PublicTroughWaterSource",
        "Infinite_PublicCisternWaterSource",
        "Dice_Antiquity_Knucklebones",
        "Dice_Triple_d6",
        "PlayingCardPack_French",
        "PlayingCardPack_Italian",
        "GameRules_LastCup",
        "GameRules_Flusso",
        "GameRules_Zara",
        "GameRules_WatchingTheLastCup",
        "GameRules_WatchingFlusso",
        "GameRules_ObservedFlusso",
        "GameRules_HandledFlusso",
        "GameRules_GuestCastZara",
        "GameRules_UnverifiedZara",
        "Dice_WeightedTriple_d6",
        "DragAid_Antiquity_FieldStretcher",
        "Latch_Container_Hook",
        "Latch_Container_Hasp",
        "Latch_Door_Bar",
        "Latch_Gate_DropBar",
        "Latch_Portcullis_Pawl",
        "Locksmithing_Antiquity_BronzePoor",
        "ShopStall_Antiquity_OpenCounter",
        "MarketGoodWeight_Antiquity_StapleFood",
        "Medieval_Parchment_Sheet_Surface",
        "Medieval_Wax_Tablet_Surface",
        "Medieval_Quill_Pen",
        "Variable_JewelleryMotif",
		"Variable_LeatherColour",
		"Variable_WoodColour",
		"Variable_LacquerColour",
        "SealStamp_Antiquity_BronzeSignet",
        "SealStamp_Medieval_BronzeSignet",
        "SealStamp_Medieval_RingSignet",
        "Sealable_Envelope",
        "Sealable_Antiquity_Clay_Bulla",
        "Sealable_Modern_Security_Envelope",
        "MeasuringInstrument_Antiquity_BalanceScale",
        "Medieval_Parchment_Codex_40_Page",
        "Container_Document_Pouch",
        "Container_Archive_Chest",
        "IncenseBurner_Antiquity_BronzeCenser",
        "OfferingReceiver_Antiquity_HouseholdAltar",
        "OfferingReceiver_Antiquity_TempleLibationTable",
        "Repair_Glass",
        "Repair_Composite_Bow",
        "Tool_Blacksmithing_General",
        "Tool_Armouring_General",
        "Tool_Weaponsmithing_General",
        "Tool_Woodcrafting_General",
        "Tool_Coopering_General",
        "Tool_Textilecraft_General",
        "Tool_Dyeing_Fulling_General",
        "Tool_Leatherworking_General",
        "Tool_Parchmentmaking_General",
        "Tool_Papermaking_General",
        "Tool_Bookbinding_General",
        "Tool_Pottery_General",
        "Tool_Masonry_General",
        "Tool_Glassblowing_General",
        "Tool_Lapidary_General",
        "Tool_Jewellery_General",
        "Tool_Apothecary_General",
        "Tool_Medical_General",
        "Tool_Printing_Woodblock_General"
    ];

    private static readonly string[] StockModernItemMarkers =
    [
        "Battery_AA",
        "BatteryPowered_4xAA",
        "BatteryPowered_4xAA_Connectable",
        "BatteryCharger_AA_4Bay",
        "ElectricGridCreator_Standard",
        "LiquidGridCreator_Standard",
        "TelecommunicationsGridCreator_Standard",
        "Telephone_Standard",
        "ElectricGridFeeder_Standard",
        "TelecommunicationsGridFeeder_Standard",
        "TelecommunicationsGridOutlet",
        "GridLiquidSource_Standard",
        "LiquidGridSupplier_Standard",
        "LiquidPump_Standard",
        "LiquidPump_Industrial",
        "LiquidConsumingProp_Standard",
        "LiquidConsumingProp_Basin",
        "BatteryPowered_LaptopStyle",
        "Battery_LiIon_Cell",
        "ElectricGridOutlet_Double",
        "GridPowerSupply_Standard",
        "UnlimitedGenerator_SetPiece",
        "PowerSocket_Mains_Double",
        "PowerSupply_60W",
        "ElectricLight_Medium",
        "HandheldRadio_Standard",
        "CellularPhone_Standard",
        "MediaCamera_Video",
        "MediaCamera_AV",
        "PushToTalkMicrophone_Standard",
        "MediaMonitor_AV",
        "MediaSpeaker_Standard",
        "ComputerMediaInterface_AV",
        "MediaDeck_VHS",
        "MediaStorageMedium_VHS120",
        "MediaDeck_CompactCassette",
        "MediaStorageMedium_CompactCassette60",
        "MediaCable_AV",
        "MediaSplitter_AV",
        "ComputerHost_Personal",
        "AutomationHousing_Panel",
        "SignalCableSegment_Standard",
        "GasContainer_OxygenSmall",
        "RcsThruster_Standard",
        "ZeroGravityTether_3Room",
        "ZeroGravityAnchor_SetPiece",
        "Defibrillator_AED",
        "ElectricHeaterCooler_SpaceHeater",
        "ElectricHeaterCooler_PortableCooler",
        "ConsumableHeaterCooler_SmallFire",
        "ConsumableHeaterCooler_Bonfire",
        "SolidFuelHeaterCooler_Fireplace",
        "SolidFuelHeaterCooler_WoodStove"
    ];

private static readonly string[] StockRangedCoverPackageMarkers =
    [
        "Corridor Doorway",
        "Large Crater",
        "Chunk of Rubble",
        "Bush",
        "Refuse Heap",
        "Stone Wall",
        "Rubble Wall",
        "Small Rock",
        "Large Rock",
        "Fallen Log",
        "Pile of Crates",
        "Barrel Stack",
        "Low Hedge",
        "Thick Hedge",
        "Tall Grass",
        "Shrubs",
        "Vehicle",
        "Broken Vehicle",
        "Collapsed Building",
        "Window Frame",
        "Ruined Wall",
        "Stalagmites",
        "Pile of Junk",
        "Pile of Bones",
        "Dead Body",
        "Sand Dune",
        "Snow Drift",
        "Fallen Statue",
        "Street Corner",
        "Alley Trash Bin",
        "Park Bench",
        "Street Lamp",
        "Old Well",
        "Rock Outcropping",
        "Fallen Tree",
        "Fallen Pillar",
        "Thick Smoke",
        "Dense Fog",
        "Tall Reeds",
        "Thick Seaweed",
        "Dense Vegetation",
        "Boulder Cluster",
        "Abandoned Cart",
        "Bushy Tree",
        "Shrubbery",
        "Counter",
        "Desk",
        "Staircase",
        "Corner"
    ];

    private static readonly IReadOnlyDictionary<string, string[]> StockRangedCoverNamesByTerrainTag =
        new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["Urban"] =
            [
                "Corridor Doorway",
                "Window Frame",
                "Corner",
                "Street Corner",
                "Alley Trash Bin"
            ],
            ["Rural"] =
            [
                "Tree",
                "Bush",
                "Bushy Tree",
                "Shrubbery",
                "Fallen Log",
                "Fallen Tree",
                "Old Well"
            ],
            ["Terrestrial"] =
            [
                "Uneven Ground",
                "Large Crater",
                "Stone Wall",
                "Rubble Wall",
                "Small Rock",
                "Large Rock",
                "Boulder Cluster",
                "Rock Outcropping",
                "Sand Dune",
                "Snow Drift",
                "Low Hedge",
                "Thick Hedge",
                "Tall Grass",
                "Shrubs",
                "Fallen Pillar"
            ],
            ["Aquatic"] = ["Thick Seaweed"],
            ["Littoral"] = ["Sand Dune", "Tall Reeds"],
            ["Riparian"] = ["Tall Reeds", "Dense Vegetation"]
        };

    public bool SafeToRunMoreThanOnce => true;

    public IEnumerable<(string Id, string Question,
        Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, bool> Filter,
        Func<string, FuturemudDatabaseContext, (bool Success, string error)> Validator)> SeederQuestions =>
        new List<(string Id, string Question,
            Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, bool> Filter,
            Func<string, FuturemudDatabaseContext, (bool Success, string error)> Validator)>
        {
            ("ai",
                """
                #BStock AI Examples#0

                #6This package installs:#0
                  #3-#0 commandable-owner and clan-rank command examples
                  #3-#0 door guard, sparring, aggression, rescue and self-care behaviours
                  #3-#0 teaching, cautious and bold card and dice opponents for free practice
                  #3-#0 a disabled gaming venue to configure with your own tables and hosts
                  #3-#0 wandering, tracking, scavenging and mount behaviours
                  #3-#0 arena participant, arboreal wanderer, den-builder and lair-scavenger examples

                Install this package? Please answer #3yes#f or #3no#f:
                """,
                (context, questions) => ClassifyAiPackagePresence(context) != ShouldSeedResult.MayAlreadyBeInstalled,
                (answer, context) =>
                {
                    if (answer.EqualToAny("yes", "y", "no", "n")) { return (true, string.Empty); } return (false, "Invalid answer");
                }),
            ("covers",
                """
                #BSimple Ranged Covers#0

                #6This package installs terrain-linked cover definitions for:#0
                  #3-#0 urban locations: doorways, corners, windows and street furniture
                  #3-#0 rural and wild terrain: trees, brush, hedges, grass, rocks and fallen timber
                  #3-#0 aquatic, coastal and riparian terrain: seaweed, dunes, reeds and dense vegetation
                  #3-#0 other common scenes: rubble, walls, vehicles, smoke, fog, furniture and staircases

                Install this package? Please answer #3yes#f or #3no#f:
                """,
                (context, questions) => context.Terrains.Count() > 1 &&
                                        ClassifyRangedCoverPackagePresence(context) != ShouldSeedResult.MayAlreadyBeInstalled,
                (answer, context) =>
                {
                        if (answer.EqualToAny("yes", "y", "no", "n")) { return (true, string.Empty); } return (false, "Invalid answer");
                }),
            ("items",
                """
                #BStandard Item Components#0

                #6This package installs reusable component prototypes for:#0
                  #3-#0 containers, liquid containers, doors, locks, latches, keys and document storage
                  #3-#0 writing surfaces and implements, seals, measuring instruments, tables and chairs
                  #3-#0 clothing insulation, glasses, identity obscurers, worn expansions and trait changers
                  #3-#0 destroyable items, variables, ranged-cover items, medical items and prosthetics
                  #3-#0 dice, playing cards and practice games for free counters
                  #3-#0 lighting, water sources, smokeables, drag aids, timepieces and repair kits
                  #3-#0 market stalls, market-good weights, offerings, incense, and Antiquity and medieval builder components
                  #3-#0 general tools for blacksmithing, armouring, weaponsmithing, woodcrafting, textiles, leatherwork,
                      parchmentmaking, papermaking, bookbinding, pottery, masonry, glassblowing, lapidary, jewellery,
                      apothecary, medicine and woodblock printing

                Install this package? Please answer #3yes#f or #3no#f:
                """,
                (context, questions) => true,
                (answer, context) =>
                {
                    if (answer.EqualToAny("yes", "y", "no", "n")) { return (true, string.Empty); } return (false, "Invalid answer");
                }),
            ("modernitems",
                """
                #BModern Item Components#0

                #6This package installs reusable component prototypes for:#0
                  #3-#0 disposable and rechargeable batteries, powered devices and battery chargers
                  #3-#0 electrical sockets, power supplies, generators, lights and signal cable
                  #3-#0 telephones, mobile phones, radios, personal computers and automation housings
                  #3-#0 electricity, liquid and telecommunications grid creators, feeders, outlets and pumps
                  #3-#0 oxygen containers, defibrillators, thrusters and zero-gravity anchors and tethers
                  #3-#0 electric, consumable-fuel, solid-fuel and liquid-fuel heaters and coolers

                Install this package? Please answer #3yes#f or #3no#f:
                """,
                (context, questions) => ClassifyModernPackagePresence(context) != ShouldSeedResult.MayAlreadyBeInstalled,
                (answer, context) =>
                {
                    if (answer.EqualToAny("yes", "y", "no", "n")) { return (true, string.Empty); } return (false, "Invalid answer");
                }),
            ("autobuilder",
                """
                #BWilderness Terrain Autobuilder#0

                #6This package installs:#0
                  #3-#0 a terrain-aware random-description room template
                  #3-#0 a random-features area template for the installed terrain catalogue
                  #3-#0 descriptive tags for terrain features, physical layers, sounds, smells, resources and roads
                  #3-#0 wilderness-focused prose for cave, desert, forest, glacial, open-land, road, rock, volcanic,
                      water and wetland terrain

                This is a good companion to #3Terrain Planner#0. Install this package? Please answer #3yes#f or #3no#f:
                """,
                (context, questions) => context.Terrains.Count() > 1 &&
                                        ClassifyAutobuilderPackagePresence(context) != ShouldSeedResult.MayAlreadyBeInstalled,
                (answer, context) =>
                {
                    if (answer.EqualToAny("yes", "y", "no", "n")) { return (true, string.Empty); } return (false, "Invalid answer");
                }),
            ("hints",
                """
                #BNew Player Hints#0

                #6This package installs in-game hints covering:#0
                  #3-#0 help, command syntax, character information and account settings
                  #3-#0 roleplay, communication, staff support and player availability
                  #3-#0 getting around, handling items, looking after yourself and responding to danger
                  #3-#0 names, introductions, skills, journals, plans and learning from others
                  #3-#0 crafting, trade, employment, travel and services available in some worlds

                Install this package? Please answer #3yes#f or #3no#f:
                """,
                (context, questions) => context.NewPlayerHints.Count() == 0,
                (answer, context) =>
                {
                    if (answer.EqualToAny("yes", "y", "no", "n")) { return (true, string.Empty); } return (false, "Invalid answer");
                }),
            ("dreams",
                """
                #BDream Templates#0

                #6This package always installs universal dreams about:#0
                  #3-#0 anxiety, pursuit, exposure, disorientation and everyday frustrations
                  #3-#0 familiar homes and places, work and domestic routines, comfort and connection
                  #3-#0 uncanny landscapes, altered bodies, strange people and surreal objects

                You can optionally add #3modern#0 or #3old#0 era-specific dreams in the next question.

                Install this package? Please answer #3yes#f or #3no#f:
                """,
                (context, questions) => context.Dreams.Count() == 0,
                (answer, context) =>
                {
                    if (answer.EqualToAny("yes", "y", "no", "n")) { return (true, string.Empty); } return (false, "Invalid answer");
                }),
            ("dream-eras",
                """
                #BOptional Dream Packages#0

                #6Universal dreams will be installed. Add any of these packages:#0
                  #3modern#0 - travel and city routines, battery and charger anxiety, unread messages, online identity,
                            password resets, deliveries, browser tabs and group chats
                  #3old#0    - woods, fields, livestock, water, haymaking, orchards, harvests, broken carts, weather,
                            crop blight, lost children and other pre-modern rural life

                List packages separated by spaces, or submit a blank line for universal dreams only:
                """,
                (context, questions) => questions["dreams"].EqualToAny("yes", "y"),
                (answer, context) =>
                {
                    return (true, string.Empty);
                })
        };

    public string SeedData(FuturemudDatabaseContext context, IReadOnlyDictionary<string, string> questionAnswers)
    {
        _context = context;
        context.Database.BeginTransaction();
        List<string> errors = new();
        _tagConsumerDiagnostics.Clear();
        PrepareItemProtoCache(context);

        if (questionAnswers["ai"].EqualToAny("yes", "y"))
        {
            SeedAIExamples(context, errors);
        }

        if (questionAnswers["items"].EqualToAny("yes", "y"))
        {
            SeedItemsPart1(context, questionAnswers, errors);
            SeedItemsPart2(context, questionAnswers, errors);
            SeedItemsPart3(context, questionAnswers, errors);
            SeedItemsPart4(context, questionAnswers, errors);
        }

        if (questionAnswers["modernitems"].EqualToAny("yes", "y"))
        {
            SeedModernItems(context, errors);
        }

        if (questionAnswers["covers"].EqualToAny("yes", "y"))
        {
            SeedRangedCovers(context, errors);
        }

        if (questionAnswers["autobuilder"].EqualToAny("yes", "y"))
        {
            SeedTerrainAutobuilder(context, questionAnswers, errors);
        }

        if (questionAnswers["hints"].EqualToAny("yes", "y"))
        {
            SeedNewbieHints(context, errors);
        }

        if (questionAnswers["dreams"].EqualToAny("yes", "y"))
        {
            SeedDreams(context, questionAnswers);
        }

        context.Database.CommitTransaction();
        errors.AddRange(_tagConsumerDiagnostics);

        if (errors.Count == 0)
        {
            return "The operation completed successfully.";
        }

        return
            $"The operation completed with the following errors or warnings:\n\n{errors.ListToCommaSeparatedValues("\n")}";
    }

    public ShouldSeedResult ShouldSeedData(FuturemudDatabaseContext context)
    {
        if (!context.Accounts.Any())
        {
            return ShouldSeedResult.PrerequisitesNotMet;
        }

        List<ShouldSeedResult> packageStates =
        [
            ClassifyAiPackagePresence(context),
            ClassifyItemPackagePresence(context),
            ClassifyModernPackagePresence(context)
        ];

        if (context.Terrains.Count() > 1)
        {
            packageStates.Add(ClassifyRangedCoverPackagePresence(context));
            packageStates.Add(ClassifyAutobuilderPackagePresence(context));
        }

        return CombinePackageStates(packageStates.ToArray());
    }

    public int SortOrder => 200;
    public string Name => "Kickstart";
    public string Tagline => "A collection of useful stock items, AI, covers and helpers";

    public string FullDescription =>
        @"#BKickstart Package#0

#6Choose from stock starter content for:#0
  #3-#0 reusable item component prototypes for general and modern settings
  #3-#0 AI behaviour examples, terrain-aware ranged covers and wilderness autobuilder templates
  #3-#0 new-player hints and universal or era-specific dream templates

These options are not required by the engine. Install the packages that suit your game, and skip a package only when you intend to supply a substantially different replacement.";

    private readonly List<string> _tagConsumerDiagnostics = [];

    private FuturemudDatabaseContext _context = null!;

    private Account _dbaccount => _context.Accounts.First();

    private Dictionary<string, GameItemComponentProto> _itemProtos = new(StringComparer.OrdinalIgnoreCase);

    private const string ExampleVenueName = "Example Games Room";
	private const string ExampleOperationName = "Example Private Game";
	private const string ExampleHouseName = "Example Gaming House";
	private const string ExampleSiteName = "Example Facility";

    internal static ShouldSeedResult ClassifyAiPackagePresence(FuturemudDatabaseContext context)
    {
        return SeederRepeatabilityHelper.ClassifyByPresence(
            StockAiExampleNames.Select(name => context.ArtificialIntelligences.Any(x => x.Name == name))
                .Append(context.GamingVenues.Any(x => x.Name == ExampleVenueName))
                .Append(context.GamingOperations.Any(x => x.Name == ExampleOperationName))
                .Append(context.GamingOperations.Any(x => x.Name == ExampleHouseName))
                .Append(context.SecuritySites.Any(x => x.Name == ExampleSiteName)));
    }

    internal static IReadOnlyCollection<string> StockAiExampleNamesForTesting => StockAiExampleNames;
    internal static IReadOnlyCollection<string> StockItemMarkersForTesting => StockItemMarkers;
    internal static IReadOnlyCollection<string> StockModernItemMarkersForTesting => StockModernItemMarkers;
    internal static IReadOnlyCollection<string> StockRangedCoverPackageMarkersForTesting => StockRangedCoverPackageMarkers;

    internal static ShouldSeedResult ClassifyItemPackagePresence(FuturemudDatabaseContext context)
    {
        return SeederRepeatabilityHelper.ClassifyByPresence(
            StockItemMarkers.Select(name => context.GameItemComponentProtos.Any(x => x.Name == name)));
    }

    internal static ShouldSeedResult ClassifyModernPackagePresence(FuturemudDatabaseContext context)
    {
        List<bool> presenceChecks = StockModernItemMarkers
            .Select(name => context.GameItemComponentProtos.Any(x => x.Name == name))
            .ToList();

        Tag? fuelTag = context.Tags.Any(x => x.Name == "Fuel") ? CoreTagCatalogue.Require(context, "Materials / Liquids / Fuel") : null;
        if (fuelTag is not null && context.LiquidsTags.Any(x => x.TagId == fuelTag.Id))
        {
            presenceChecks.Add(context.GameItemComponentProtos.Any(x => x.Type == "FuelHeaterCooler"));
            presenceChecks.Add(context.GameItemComponentProtos.Any(x => x.Type == "Fuel Generator"));
        }

        return SeederRepeatabilityHelper.ClassifyByPresence(presenceChecks);
    }

    internal static ShouldSeedResult ClassifyRangedCoverPackagePresence(FuturemudDatabaseContext context)
    {
        HashSet<string> stockCoverNames = new(StockRangedCoverPackageMarkers, StringComparer.OrdinalIgnoreCase);
        Dictionary<string, RangedCover> packageCovers = context.RangedCovers
            .AsEnumerable()
            .Where(x => stockCoverNames.Contains(x.Name))
            .ToDictionary(x => x.Name, x => x, StringComparer.OrdinalIgnoreCase);

        List<bool> presenceChecks = StockRangedCoverPackageMarkers
            .Select(packageCovers.ContainsKey)
            .ToList();

        foreach (Terrain terrain in context.Terrains.ToList())
        {
            foreach (string coverName in GetStockRangedCoverNamesForTerrain(context, terrain)
                         .Where(stockCoverNames.Contains)
                         .Distinct(StringComparer.OrdinalIgnoreCase))
            {
                presenceChecks.Add(packageCovers.TryGetValue(coverName, out RangedCover? cover) &&
                                   context.TerrainsRangedCovers.Any(x =>
                                       x.TerrainId == terrain.Id &&
                                       x.RangedCoverId == cover.Id));
            }
        }

        return SeederRepeatabilityHelper.ClassifyByPresence(presenceChecks);
    }
    private static ShouldSeedResult CombinePackageStates(params ShouldSeedResult[] packageStates)
    {
        if (packageStates.All(x => x == ShouldSeedResult.ReadyToInstall))
        {
            return ShouldSeedResult.ReadyToInstall;
        }

        if (packageStates.All(x => x == ShouldSeedResult.MayAlreadyBeInstalled))
        {
            return ShouldSeedResult.MayAlreadyBeInstalled;
        }

        return ShouldSeedResult.ExtraPackagesAvailable;
    }

    

    private void PrepareItemProtoCache(FuturemudDatabaseContext context)
    {
        _itemProtos = new Dictionary<string, GameItemComponentProto>(StringComparer.OrdinalIgnoreCase);
        foreach (GameItemComponentProto? item in context.GameItemComponentProtos.ToList())
        {
            if (item.EditableItem.RevisionStatus != 4)
            {
                continue;
            }

            _itemProtos[item.Name] = item;
        }
    }

    
    
    private RangedCover CreateOrGetRangedCover(FuturemudDatabaseContext context, string name, int coverType,
        int coverExtent, int highestPositionState, string descriptionString, string actionDescriptionString,
        int maximumSimultaneousCovers, bool coverStaysWhileMoving)
    {
        RangedCover? cover = context.RangedCovers.FirstOrDefault(x => x.Name == name);
        if (cover is not null)
        {
            cover.CoverType = coverType;
            cover.CoverExtent = coverExtent;
            cover.HighestPositionState = highestPositionState;
            cover.DescriptionString = descriptionString;
            cover.ActionDescriptionString = actionDescriptionString;
            cover.MaximumSimultaneousCovers = maximumSimultaneousCovers;
            cover.CoverStaysWhileMoving = coverStaysWhileMoving;
            return cover;
        }

        cover = new RangedCover
        {
            Name = name,
            CoverType = coverType,
            CoverExtent = coverExtent,
            HighestPositionState = highestPositionState,
            DescriptionString = descriptionString,
            ActionDescriptionString = actionDescriptionString,
            MaximumSimultaneousCovers = maximumSimultaneousCovers,
            CoverStaysWhileMoving = coverStaysWhileMoving
        };

        context.RangedCovers.Add(cover);
        return cover;
    }

    private static IEnumerable<string> GetStockRangedCoverNamesForTerrain(FuturemudDatabaseContext context, Terrain terrain)
    {
        Dictionary<long, string> tagsById = context.Tags.ToDictionary(x => x.Id, x => x.Name);
        List<string> tagNames = terrain.TagInformation?.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => long.TryParse(x, out long val) && tagsById.ContainsKey(val)
                ? tagsById[val]
                : null)
            .OfType<string>()
            .ToList() ?? new List<string>();

        foreach (string tag in tagNames)
        {
            if (!StockRangedCoverNamesByTerrainTag.TryGetValue(tag, out string[]? names))
            {
                continue;
            }

            foreach (string name in names)
            {
                yield return name;
            }
        }
    }

    private void SeedTerrainAutobuilder(FuturemudDatabaseContext context,
            IReadOnlyDictionary<string, string> questionAnswers, ICollection<string> errors)
    {
        SeedTerrainAutobuilderCore(context, errors);
    }

    private void SeedRangedCovers(FuturemudDatabaseContext context, ICollection<string> errors)
    {
        List<(string Name, int Type, int Extent, int Position, string Desc, string Action, int Max, bool Moving)> covers = new()
        {
                        ("Uneven Ground", 0, 0, 6, "prone, using the uneven ground as cover", "$0 go|goes prone and begin|begins to use the uneven ground as cover", 0, true),
                        ("Corridor Doorway", 0, 0, 1, "using a doorway as cover", "$0 duck|ducks into a doorway and begin|begins to use it as cover", 0, false),
                        ("Large Crater", 0, 1, 6, "prone, using the edge of a large crater as cover", "$0 go|goes prone and begin|begins to use the edge of a large crater as cover", 0, false),
                        ("Chunk of Rubble", 1, 1, 12, "slumped up against $?0|$0|a large chunk of rubble|$ as cover", "$0 slump|slumps up against $?1|$1|a large chunk of rubble|$ and begin|begins to use it as cover", 2, false),
                        ("Tree", 1, 1, 1, "hiding behind $?0|$0|a tree|$ for cover", "$0 slip|slips behind $?1|$1|a tree|$ and use|uses it to protect &0's vital areas", 1, false),
                        ("Bush", 0, 1, 3, "hiding behind $?0|$0|a bush|$ for cover", "$0 take|takes position behind $?1|$1|a bush|$ and use|uses it to obscure &0's profile", 1, false),
                        ("Refuse Heap", 1, 1, 6, "half-hidden within $?0|$0|a pile of refuse|$, using it as cover", "$0 dive|dives into $?1|$1|a pile of refuse|$, using it to provide cover", 0, false),
                        ("Upright Table", 1, 0, 1, "using $?0|$0|a table|$ as cover", "$0 move|moves behind $?1|$1|a nearby table|$ and use|uses it to obscure &0's profile", 3, false),
                        ("Overturned Table", 1, 1, 3, "hiding behind $?0|$0|an overturned table|$ as cover", "$0 duck|ducks behind $?1|$1|an overturned table|$ and begin|begins to use it as cover", 3, false),
                        ("Smoke", 0, 1, 1, "obscured by $?0|$0|the smoke|$", "$0 move|moves into $?1|$1|the smoke|$ and uses it to obscure &0's form", 0, true),
                        ("Sandbag", 1, 1, 3, "hiding behind $?0|$0|a sandbag barricade|$, using it as cover", "$0 take|takes position behind $?1|$1|a sandbag barricade|$ and begin|begins to use it as cover", 5, false),
                        ("Stone Wall", 1, 2, 1, "hiding behind $?0|$0|a stone wall|$ for cover", "$0 slip|slips behind $?1|$1|a stone wall|$ and use|uses it for protection", 0, false),
                        ("Rubble Wall", 1, 2, 1, "hiding behind $?0|$0|a rubble wall|$ for cover", "$0 hide|hides behind $?1|$1|a rubble wall|$", 0, false),
                        ("Small Rock", 1, 0, 3, "crouched behind $?0|$0|a small rock|$", "$0 crouch|crouches behind $?1|$1|a small rock|$", 1, false),
                        ("Large Rock", 1, 1, 3, "hiding behind $?0|$0|a large rock|$", "$0 slip|slips behind $?1|$1|a large rock|$", 1, false),
                        ("Fallen Log", 1, 1, 3, "hiding behind $?0|$0|a fallen log|$", "$0 slip|slips behind $?1|$1|a fallen log|$", 1, false),
                        ("Pile of Crates", 1, 1, 1, "hiding behind $?0|$0|a pile of crates|$", "$0 hide|hides behind $?1|$1|a pile of crates|$", 2, false),
                        ("Barrel Stack", 1, 1, 1, "hiding behind $?0|$0|a stack of barrels|$", "$0 slip|slips behind $?1|$1|a stack of barrels|$", 2, false),
                        ("Low Hedge", 0, 0, 1, "hiding behind $?0|$0|a low hedge|$", "$0 duck|ducks behind $?1|$1|a low hedge|$", 1, false),
                        ("Thick Hedge", 0, 1, 1, "hiding behind $?0|$0|a thick hedge|$", "$0 take|takes cover behind $?1|$1|a thick hedge|$", 1, false),
                        ("Tall Grass", 0, 1, 6, "hiding in $?0|$0|tall grass|$", "$0 slip|slips into $?1|$1|tall grass|$", 2, true),
                        ("Shrubs", 0, 1, 3, "hiding behind $?0|$0|some shrubs|$", "$0 crouch|crouches behind $?1|$1|some shrubs|$", 1, false),
                        ("Vehicle", 1, 2, 1, "using $?0|$0|a vehicle|$ as cover", "$0 take|takes cover behind $?1|$1|a vehicle|$", 2, false),
                        ("Broken Vehicle", 1, 2, 3, "hiding behind $?0|$0|a broken vehicle|$", "$0 crouch|crouches behind $?1|$1|a broken vehicle|$", 2, false),
                        ("Collapsed Building", 1, 2, 5, "sheltering in $?0|$0|a collapsed building|$", "$0 dive|dives into $?1|$1|a collapsed building|$", 0, false),
                        ("Window Frame", 1, 0, 1, "using $?0|$0|a window frame|$ as cover", "$0 use|uses $?1|$1|a window frame|$ for cover", 1, false),
                        ("Ruined Wall", 1, 2, 1, "hiding behind $?0|$0|a ruined wall|$", "$0 take|takes cover behind $?1|$1|a ruined wall|$", 0, false),
                        ("Stalagmites", 1, 1, 1, "hiding among $?0|$0|stalagmites|$", "$0 dart|darts among $?1|$1|stalagmites|$", 2, false),
                        ("Pile of Junk", 1, 1, 3, "hiding behind $?0|$0|a pile of junk|$", "$0 crouch|crouches behind $?1|$1|a pile of junk|$", 1, false),
                        ("Pile of Bones", 1, 0, 3, "hiding behind $?0|$0|a pile of bones|$", "$0 crouch|crouches behind $?1|$1|a pile of bones|$", 1, false),
                        ("Dead Body", 1, 0, 3, "using $?0|$0|a dead body|$ as cover", "$0 crouch|crouches behind $?1|$1|a dead body|$", 1, false),
                        ("Sand Dune", 0, 1, 1, "hiding behind $?0|$0|a sand dune|$", "$0 use|uses $?1|$1|a sand dune|$ for cover", 0, true),
                        ("Snow Drift", 0, 1, 1, "hiding behind $?0|$0|a snow drift|$", "$0 hide|hides behind $?1|$1|a snow drift|$", 0, true),
                        ("Fallen Statue", 1, 1, 3, "hiding behind $?0|$0|a fallen statue|$", "$0 crouch|crouches behind $?1|$1|a fallen statue|$", 1, false),
                        ("Street Corner", 1, 2, 1, "using $?0|$0|a street corner|$ as cover", "$0 lean|leans around $?1|$1|a street corner|$", 0, false),
                        ("Alley Trash Bin", 1, 1, 1, "hiding behind $?0|$0|a trash bin|$", "$0 duck|ducks behind $?1|$1|a trash bin|$", 1, false),
                        ("Park Bench", 1, 0, 1, "using $?0|$0|a park bench|$ as cover", "$0 sit|sits behind $?1|$1|a park bench|$", 1, false),
                        ("Street Lamp", 1, 0, 1, "using $?0|$0|a street lamp|$ as cover", "$0 dodge|dodges behind $?1|$1|a street lamp|$", 1, false),
                        ("Old Well", 1, 2, 1, "using $?0|$0|an old well|$ as cover", "$0 hide|hides by $?1|$1|an old well|$", 1, false),
                        ("Rock Outcropping", 1, 2, 1, "hiding behind $?0|$0|a rock outcropping|$", "$0 slip|slips behind $?1|$1|a rock outcropping|$", 1, false),
                        ("Fallen Tree", 1, 1, 3, "hiding behind $?0|$0|a fallen tree|$", "$0 duck|ducks behind $?1|$1|a fallen tree|$", 1, false),
                        ("Fallen Pillar", 1, 1, 3, "hiding behind $?0|$0|a fallen pillar|$", "$0 duck|ducks behind $?1|$1|a fallen pillar|$", 1, false),
                        ("Thick Smoke", 0, 2, 1, "obscured by $?0|$0|thick smoke|$", "$0 move|moves into $?1|$1|thick smoke|$", 0, true),
                        ("Dense Fog", 0, 2, 1, "obscured by $?0|$0|dense fog|$", "$0 move|moves into $?1|$1|dense fog|$", 0, true),
                        ("Tall Reeds", 0, 1, 6, "hiding in $?0|$0|tall reeds|$", "$0 slip|slips into $?1|$1|tall reeds|$", 2, true),
                        ("Thick Seaweed", 0, 1, 6, "hiding in $?0|$0|thick seaweed|$", "$0 slip|slips into $?1|$1|thick seaweed|$", 2, true),
                        ("Dense Vegetation", 0, 2, 3, "hiding in $?0|$0|dense vegetation|$", "$0 move|moves into $?1|$1|dense vegetation|$", 2, true),
                        ("Boulder Cluster", 1, 2, 3, "hiding behind $?0|$0|a cluster of boulders|$", "$0 move|moves behind $?1|$1|a cluster of boulders|$", 2, false),
                        ("Abandoned Cart", 1, 1, 1, "hiding behind $?0|$0|an abandoned cart|$", "$0 duck|ducks behind $?1|$1|an abandoned cart|$", 1, false),
                        ("Bushy Tree", 1, 1, 1, "hiding behind $?0|$0|a bushy tree|$", "$0 slip|slips behind $?1|$1|a bushy tree|$", 1, false),
                        ("Shrubbery", 0, 1, 1, "hiding behind $?0|$0|some shrubbery|$", "$0 duck|ducks behind $?1|$1|some shrubbery|$", 1, false),
                        ("Counter", 1, 0, 1, "using $?0|$0|a counter|$ as cover", "$0 duck|ducks behind $?1|$1|a counter|$", 2, false),
                        ("Desk", 1, 0, 1, "using $?0|$0|a desk|$ as cover", "$0 duck|ducks behind $?1|$1|a desk|$", 1, false),
                        ("Staircase", 1, 1, 3, "hiding behind $?0|$0|a staircase|$", "$0 duck|ducks behind $?1|$1|a staircase|$", 1, false),
                        ("Corner", 1, 2, 1, "using $?0|$0|a corner|$ as cover", "$0 press|presses into $?1|$1|a corner|$", 0, false)
                        ,("Trench Firing Step", 1, 2, 1, "firing from behind $?0|$0|a trench parapet|$", "$0 settle|settles behind $?1|$1|a trench parapet|$", 4, false)
                        ,("Reinforced Bunker", 1, 3, 1, "sheltering completely within $?0|$0|a reinforced bunker|$", "$0 shelter|shelters completely within $?1|$1|a reinforced bunker|$", 8, false)
                        ,("Opaque Smoke Screen", 0, 3, 1, "entirely obscured by $?0|$0|an opaque smoke screen|$", "$0 disappear|disappears into $?1|$1|an opaque smoke screen|$", 0, true)
                };

        foreach ((string Name, int Type, int Extent, int Position, string Desc, string Action, int Max, bool Moving) item in covers)
        {
            CreateOrGetRangedCover(context, item.Name, item.Type, item.Extent, item.Position, item.Desc, item.Action, item.Max,
                item.Moving);
        }
        context.SaveChanges();

        Dictionary<string, RangedCover> coversByName = context.RangedCovers.ToDictionary(x => x.Name, x => x, StringComparer.OrdinalIgnoreCase);

        foreach (Terrain? terrain in context.Terrains.ToList())
        {
            HashSet<long> coverIds = new();
            foreach (string name in GetStockRangedCoverNamesForTerrain(context, terrain))
            {
                if (coversByName.TryGetValue(name, out RangedCover? cover))
                {
                    coverIds.Add(cover.Id);
                }
            }

            foreach (long id in coverIds.Where(id => !context.TerrainsRangedCovers.Any(x =>
                         x.TerrainId == terrain.Id &&
                         x.RangedCoverId == id)))
            {
                context.TerrainsRangedCovers.Add(new TerrainsRangedCovers
                {
                    TerrainId = terrain.Id,
                    RangedCoverId = id
                });
            }
        }

        context.SaveChanges();
    }

    private void SeedAIExamples(FuturemudDatabaseContext context, ICollection<string> errors)
    {
        FutureProg? alwaysTrue = context.FutureProgs.FirstOrDefault(x => x.FunctionName == "AlwaysTrue");
        FutureProg? alwaysFalse = context.FutureProgs.FirstOrDefault(x => x.FunctionName == "AlwaysFalse");
        if (alwaysTrue is null || alwaysFalse is null)
        {
            errors.Add(
                "Could not seed AI examples because the prerequisite AlwaysTrue or AlwaysFalse FutureProg was missing.");
            return;
        }

		// Deliberately unbound. Only a builder may choose an employer, fee, keeper, room or licence.
		if (!context.GamingVenues.Any(x => x.Name == ExampleVenueName))
		{
			context.GamingVenues.Add(new GamingVenue
			{
				Name = ExampleVenueName, Opens = 18, Closes = 0,
				LessonPrompt = "A guest asks how to recognise an incomplete pack. Invite them to check the pieces with you before the first hand."
			});
		}

		if (!context.GamingOperations.Any(x => x.Name == ExampleOperationName))
		{
			context.GamingOperations.Add(new GamingOperation { Name = ExampleOperationName });
		}

		// Templates are deliberately independent. Adding a missing house can never attach
		// it to an existing local employer, treasury, or staffed post.
		if (!context.GamingOperations.Any(x => x.Name == ExampleHouseName))
		{
			context.GamingOperations.Add(new GamingOperation { Name = ExampleHouseName, Professional = true });
		}
		if (!context.SecuritySites.Any(x => x.Name == ExampleSiteName))
		{
			context.SecuritySites.Add(new SecuritySite
			{
				Name = ExampleSiteName, InvitationOnly = true, Orders = (int)FacilityOrders.Civil,
				Posts =
				{
					new SecurityPost { Name = "Entrance", Duty = (int)FacilityDuty.Door, Required = true },
					new SecurityPost { Name = "Table watch", Duty = (int)FacilityDuty.Table },
					new SecurityPost { Name = "Keeper", Duty = (int)FacilityDuty.Keeper, Required = true }
				}
			});
		}

		foreach (var (name, profile) in GamePlayers)
		{
			if (!context.ArtificialIntelligences.Any(x => x.Name == name))
			{
				EnsureArtificialIntelligence(context, name, "GamePlayer", profile.ToXml().ToString());
			}
		}

		// Updating a complete older package for the new examples must not rewrite its custom AIs or progs.
		if (StockAiExampleNames.Except(GamePlayers.Select(x => x.Name))
		    .All(name => context.ArtificialIntelligences.Any(x => x.Name == name)))
		{
			context.SaveChanges();
			return;
		}

        EnsureVariableDefinition(context, ProgVariableTypes.Character, "npcownerid", ProgVariableTypes.Number);
        EnsureVariableDefault(context, ProgVariableTypes.Character, "npcownerid", "<var>0</var>");

        FutureProg ownerProg = EnsureAiProg(
            context,
            "IsOwnerCanCommand",
            "Commands",
            ProgVariableTypes.Boolean,
            "Determines if the character has been set as the owner of an NPC.",
            """
			var ownerid as number
			ownerid = ifnull(getregister(@ch, "npcownerid"), 0)
			return @ownerid == @tch.Id
			""",
            (ProgVariableTypes.Character, "ch"),
            (ProgVariableTypes.Character, "tch"),
            (ProgVariableTypes.Text, "cmd"));
        FutureProg cantCommandOwnerProg = EnsureAiProg(
            context,
            "WhyCantCommandNPCOwnerAI",
            "Commands",
            ProgVariableTypes.Text,
            "Returns an error message when a player cannot command an NPC they do not own.",
            @"return ""You are not the owner of "" + HowSeen(@ch, @tch, false, true) + "" and so you cannot issue commands.""",
            (ProgVariableTypes.Character, "ch"),
            (ProgVariableTypes.Character, "tch"),
            (ProgVariableTypes.Text, "cmd"));
        FutureProg outranksProg = EnsureAiProg(
            context,
            "OutranksCanCommand",
            "Commands",
            ProgVariableTypes.Boolean,
            "Determines if the character outranks the NPC in any clan and can therefore command them.",
            """
			foreach (clan in @tch.clans)
				if (outranks(@tch, @ch, @clan))
					return true
				end if
			end foreach
			return false
			""",
            (ProgVariableTypes.Character, "ch"),
            (ProgVariableTypes.Character, "tch"),
            (ProgVariableTypes.Text, "cmd"));
        FutureProg cantCommandOutrankProg = EnsureAiProg(
            context,
            "WhyCantCommandNPCClanOutranks",
            "Commands",
            ProgVariableTypes.Text,
            "Returns an error message when a player cannot command an NPC they do not outrank.",
            @"return ""You do not outrank "" + HowSeen(@ch, @tch, false, true) + "" in any clans.""",
            (ProgVariableTypes.Character, "ch"),
            (ProgVariableTypes.Character, "tch"),
            (ProgVariableTypes.Text, "cmd"));
        FutureProg doorguardWillOpen = EnsureAiProg(
            context,
            "DoorguardWillOpenDoor",
            "Doorguard",
            ProgVariableTypes.Boolean,
            "Determines whether a doorguard will open a door for a person.",
            "return isclanbrother(@guard, @ch)",
            (ProgVariableTypes.Character, "guard"),
            (ProgVariableTypes.Character, "ch"),
            (ProgVariableTypes.Exit, "exit"));
        FutureProg doorguardDelay = EnsureAiProg(
            context,
            "DoorguardActionDelay",
            "Doorguard",
            ProgVariableTypes.Number,
            "A delay in milliseconds between the action that triggers the doorguard and them taking the action.",
            "return 40+random(1,40)",
            (ProgVariableTypes.Character, "guard"),
            (ProgVariableTypes.Character, "ch"),
            (ProgVariableTypes.Exit, "exit"));
        FutureProg doorguardCloseDelay = EnsureAiProg(
            context,
            "DoorguardCloseDelay",
            "Doorguard",
            ProgVariableTypes.Number,
            "A delay in milliseconds between opening the door and closing the door.",
            "return 10000",
            (ProgVariableTypes.Character, "guard"),
            (ProgVariableTypes.Character, "ch"),
            (ProgVariableTypes.Exit, "exit"));
        FutureProg doorguardOpenDoor = EnsureAiProg(
            context,
            "DoorguardOpenDoor",
            "Doorguard",
            ProgVariableTypes.Void,
            "The actual action for the doorguard to take when opening the door.",
            """
			// Assumes doorguard has a key in their inventory
			force @guard ("emote move|moves to open the door for ~" + bestkeyword(@guard, @ch))
			force @guard ("unlock " + @exit.keyword)
			force @guard ("open " + @exit.keyword)
			""",
            (ProgVariableTypes.Character, "guard"),
            (ProgVariableTypes.Character, "ch"),
            (ProgVariableTypes.Exit, "exit"));
        FutureProg doorguardCloseDoor = EnsureAiProg(
            context,
            "DoorguardCloseDoor",
            "Doorguard",
            ProgVariableTypes.Void,
            "The actual action for the doorguard to take when closing the door.",
            """
			// Assumes doorguard has a key in their inventory
			force @guard ("emote move|moves to close the door")
			force @guard ("close " + @exit.keyword)
			force @guard ("lock " + @exit.keyword)
			""",
            (ProgVariableTypes.Character, "guard"),
            (ProgVariableTypes.Character, "ch"),
            (ProgVariableTypes.Exit, "exit"));
        FutureProg doorguardWontOpen = EnsureAiProg(
            context,
            "DoorguardWontOpen",
            "Doorguard",
            ProgVariableTypes.Void,
            "An action for the doorguard to take if someone nods or knocks but they cannot let them in.",
            """
			if (isnull(@exit) or @exit.Origin == @guard.Location)
				force @guard ("tell " + bestkeyword(@guard, @ch) + " I'm not allowed to let you through")
			else
				force @guard ("yell I'm not allowed to let you through")
			end if
			""",
            (ProgVariableTypes.Character, "guard"),
            (ProgVariableTypes.Character, "ch"),
            (ProgVariableTypes.Exit, "exit"));
        FutureProg doorguardWitnessStop = EnsureAiProg(
            context,
            "DoorguardWitnessStop",
            "Doorguard",
            ProgVariableTypes.Void,
            "An action for the doorguard to take if someone walks into a closed door.",
            """
			if (@DoorguardWillOpenDoor(@guard, @ch, @exit))
				force @guard ("tell " + bestkeyword(@guard, @ch) + " Give me a nod and I'll open the door for you")
			end if
			""",
            (ProgVariableTypes.Character, "guard"),
            (ProgVariableTypes.Character, "ch"),
            (ProgVariableTypes.Exit, "exit"));
        FutureProg aggressorWillAttack = EnsureAiProg(
            context,
            "TargetIsOtherRace",
            "Aggressor",
            ProgVariableTypes.Boolean,
            "Determines whether the aggressor will attack someone.",
            "return @ch.Race != @tch.Race",
            (ProgVariableTypes.Character, "ch"),
            (ProgVariableTypes.Character, "tch"));
        FutureProg rescuerWillRescue = EnsureAiProg(
            context,
            "RescuerWillRescue",
            "Combat",
            ProgVariableTypes.Boolean,
            "Determines whether a rescuer will rescue someone who is being attacked.",
            "return isclanbrother(@rescuer, @target)",
            (ProgVariableTypes.Character, "rescuer"),
            (ProgVariableTypes.Character, "target"));
        FutureProg verminWillScavenge = EnsureAiProg(
            context,
            "VerminWillScavenge",
            "Vermin",
            ProgVariableTypes.Boolean,
            "Determines whether a vermin AI will scavenge an item.",
            "return @item.isholdable and (@item.isfood or @item.iscorpse)",
            (ProgVariableTypes.Character, "ch"),
            (ProgVariableTypes.Item, "item"));
        FutureProg verminOnScavenge = EnsureAiProg(
            context,
            "VerminOnScavenge",
            "Vermin",
            ProgVariableTypes.Void,
            "Fires when a scavenger AI decides to scavenge an item.",
            """force @ch ("eat " + BestKeyword(@ch, @item))""",
            (ProgVariableTypes.Character, "ch"),
            (ProgVariableTypes.Item, "item"));
        FutureProg lairFallbackHome = EnsureAiProg(
            context,
            "LairScavengerFallbackHome",
            "Scavenger",
            ProgVariableTypes.Location,
            "Returns the NPC's current location as a fallback lair until it claims a den.",
            "return @ch.Location",
            (ProgVariableTypes.Character, "ch"));

        context.SaveChanges();

        EnsureArtificialIntelligence(
            context,
            "CommandableOwner",
            "Commandable",
            new XElement("Definition",
                new XElement("CanCommandProg", ownerProg.Id),
                new XElement("WhyCannotCommandProg", cantCommandOwnerProg.Id),
                new XElement("CommandIssuedEmote", "You issue the following command to $1: {0}"),
                new XElement("BannedCommands",
                    new XElement("BannedCommand", "ignoreforce"),
                    new XElement("BannedCommand", "return"))).ToString());
        EnsureArtificialIntelligence(
            context,
            "CommandableClanOutranks",
            "Commandable",
            new XElement("Definition",
                new XElement("CanCommandProg", outranksProg.Id),
                new XElement("WhyCannotCommandProg", cantCommandOutrankProg.Id),
                new XElement("CommandIssuedEmote", "You issue the following command to $1: {0}"),
                new XElement("BannedCommands",
                    new XElement("BannedCommand", "ignoreforce"),
                    new XElement("BannedCommand", "return"))).ToString());
        EnsureArtificialIntelligence(
            context,
            "BasicDoorguard",
            "Doorguard",
            new XElement("Definition",
                new XElement("WillOpenDoorForProg", doorguardWillOpen.Id),
                new XElement("WontOpenDoorForActionProg", doorguardWontOpen.Id),
                new XElement("OpenDoorActionProg", doorguardOpenDoor.Id),
                new XElement("CloseDoorActionProg", doorguardCloseDoor.Id),
                new XElement("BaseDelayProg", doorguardDelay.Id),
                new XElement("OpenCloseDelayProg", doorguardCloseDelay.Id),
                new XElement("OnWitnessDoorStopProg", doorguardWitnessStop.Id),
                new XElement("RespectGameRulesForOpeningDoors", false),
                new XElement("OwnSideOnly", false),
                new XElement("Social",
                    new XAttribute("Trigger", "nod"),
                    new XAttribute("TargettedOnly", true),
                    new XAttribute("Direction", false))).ToString());
        EnsureArtificialIntelligence(
            context,
            "SparPartner",
            "CombatEnd",
            new XElement("Definition",
                new XElement("WillAcceptTruce", alwaysTrue.Id),
                new XElement("WillAcceptTargetIncapacitated", alwaysTrue.Id),
                new XElement("OnOfferedTruce", 0),
                new XElement("OnTargetIncapacitated", 0),
                new XElement("OnNoNaturalTargets", 0)).ToString());
        EnsureArtificialIntelligence(
            context,
            "RandomWanderer",
            "Wanderer",
            new XElement("Definition",
                new XElement("FutureProg", alwaysTrue.Id),
                new XElement("WanderTimeDiceExpression", "1d40+100"),
                new XElement("TargetBody", 0),
                new XElement("TargetSpeed", 0),
                new XElement("EmoteText", new XCData(string.Empty))).ToString());
        EnsureArtificialIntelligence(
            context,
            "AggressiveToAllOtherSpecies",
            "Aggressor",
            new XElement("Definition",
                new XElement("WillAttackProg", aggressorWillAttack.Id),
                new XElement("EngageDelayDiceExpression", "1d200+200"),
                new XElement("EngageEmote", new XCData("@ move|moves aggressively towards $1"))).ToString());
        EnsureArtificialIntelligence(
            context,
            "RescueClanBrothers",
            "Rescuer",
            new XElement("Definition",
                new XElement("IsFriendProg", rescuerWillRescue.Id)).ToString());
        EnsureArtificialIntelligence(
            context,
            "VerminScavenge",
            "Scavenge",
            new XElement("Definition",
                new XElement("WillScavengeItemProg", verminWillScavenge.Id),
                new XElement("OnScavengeItemProg", verminOnScavenge.Id),
                new XElement("ScavengeDelayDiceExpression", "1d30+30")).ToString());
        EnsureArtificialIntelligence(
            context,
            "TrackingAggressiveToAllOtherSpecies",
            "TrackingAggressor",
            new XElement("Definition",
                new XElement("WillAttackProg", aggressorWillAttack.Id),
                new XElement("EngageDelayDiceExpression", "1d200+200"),
                new XElement("EngageEmote", new XCData("@ move|moves aggressively towards $1")),
                new XElement("MaximumRange", 2),
                new XElement("PathingEnabledProg", alwaysTrue.Id),
                new XElement("OpenDoors", false),
                new XElement("UseKeys", false),
                new XElement("SmashLockedDoors", false),
                new XElement("CloseDoorsBehind", false),
                new XElement("UseDoorguards", false),
                new XElement("MoveEvenIfObstructionInWay", false)).ToString());
        EnsureArtificialIntelligence(
            context,
            "BasicSelfCare",
            "SelfCare",
            new XElement("Definition",
                new XElement("BindingDelayDiceExpression", "3000+1d2000"),
                new XElement("BleedingEmoteDelayDiceExpression", "3000+1d2000"),
                new XElement("BleedingEmote", new XCData(@"@ shout|shouts out, ""I'm bleeding!"""))).ToString());
        EnsureArtificialIntelligence(
            context,
            "BasicMount",
            "Mount",
            new XElement("Definition",
                new XElement("PermitRiderProg", alwaysTrue.Id),
                new XElement("PermitControlProg", alwaysTrue.Id),
                new XElement("WhyCannotPermitRiderProg", 0),
                new XElement("MountNonConsensualMountDifficulty", (int)Difficulty.Impossible),
                new XElement("MountControlDifficulty", (int)Difficulty.Trivial),
                new XElement("MountResistBuckDifficulty", (int)Difficulty.Normal),
                new XElement("RawMountEmote", new XCData("$1 $1|mount|mounts $0.")),
                new XElement("RawDismountEmote", new XCData("$1 $1|dismount|dismounts $0.")),
                new XElement("RawBuckEmote", new XCData("$0 try|tries to buck $1!")),
                new XElement("RawControlDeniedEmote", new XCData("$0 refuse|refuses to obey $1's order.")),
                new XElement("MaximumNumberOfRiders", 1)).ToString());
        EnsureArtificialIntelligence(
            context,
            "ExampleArenaParticipant",
            "ArenaParticipant",
            new XElement("Definition",
                new XElement("UseAmbushMode", true),
                new XElement("HideDuringPreparation", true),
                new XElement("UseSubtleSneak", true),
                new XElement("EngageDelayDiceExpression", new XCData("1d200+200")),
                new XElement("EngageEmote", new XCData("@ stalk|stalks into position against $1")),
                new XElement("OpenDoors", true),
                new XElement("UseKeys", false),
                new XElement("SmashLockedDoors", false),
                new XElement("CloseDoorsBehind", false),
                new XElement("UseDoorguards", false),
                new XElement("MoveEvenIfObstructionInWay", false)).ToString());
        EnsureArtificialIntelligence(
            context,
            "ExampleArborealWanderer",
            "ArborealWanderer",
            new XElement("Definition",
                new XElement("WillWanderIntoCellProg", alwaysTrue.Id),
                new XElement("IsWanderingProg", alwaysTrue.Id),
                new XElement("AllowDescentProg", alwaysFalse.Id),
                new XElement("WanderTimeDiceExpression", new XCData("1d180+180")),
                new XElement("EmoteText", new XCData("@ spring|springs from branch to branch.")),
                new XElement("PreferredTreeLayer", (int)RoomLayer.HighInTrees),
                new XElement("SecondaryTreeLayer", (int)RoomLayer.InTrees),
                new XElement("OpenDoors", false),
                new XElement("UseKeys", false),
                new XElement("SmashLockedDoors", false),
                new XElement("CloseDoorsBehind", false),
                new XElement("UseDoorguards", false),
                new XElement("MoveEvenIfObstructionInWay", false)).ToString());
        EnsureArtificialIntelligence(
            context,
            "ExampleDenBuilder",
            "DenBuilder",
            new XElement("Definition",
                new XElement("DenCraftId", 0),
                new XElement("DenSiteProg", alwaysTrue.Id),
                new XElement("BuildEnabledProg", alwaysTrue.Id),
                new XElement("WillDefendDenProg", alwaysFalse.Id),
                new XElement("AnchorItemProg", 0),
                new XElement("OpenDoors", false),
                new XElement("UseKeys", false),
                new XElement("SmashLockedDoors", false),
                new XElement("CloseDoorsBehind", false),
                new XElement("UseDoorguards", false),
                new XElement("MoveEvenIfObstructionInWay", false)).ToString());
        EnsureArtificialIntelligence(
            context,
            "ExampleLairScavenger",
            "LairScavenger",
            new XElement("Definition",
                new XElement("WillScavengeItemProg", verminWillScavenge.Id),
                new XElement("ScavengingEnabledProg", alwaysTrue.Id),
                new XElement("HomeLocationProg", lairFallbackHome.Id),
                new XElement("OpenDoors", false),
                new XElement("UseKeys", false),
                new XElement("SmashLockedDoors", false),
                new XElement("CloseDoorsBehind", false),
                new XElement("UseDoorguards", false),
                new XElement("MoveEvenIfObstructionInWay", false)).ToString());

        context.SaveChanges();
    }

    internal void SeedAIExamplesForTesting(FuturemudDatabaseContext context)
    {
        SeedAIExamples(context, new List<string>());
    }

    private static void EnsureVariableDefinition(FuturemudDatabaseContext context, ProgVariableTypes ownerType,
        string property, ProgVariableTypes containedType)
    {
        VariableDefinition? definition = context.VariableDefinitions.Local
                             .FirstOrDefault(x => x.OwnerType == (long)ownerType && x.Property == property) ??
                         context.VariableDefinitions.AsEnumerable()
                             .FirstOrDefault(x => x.OwnerType == (long)ownerType && x.Property == property);
        if (definition is null)
        {
            definition = new VariableDefinition
            {
                OwnerType = (long)ownerType,
                Property = property,
                ContainedType = (long)containedType
            };
            context.VariableDefinitions.Add(definition);
            return;
        }

        definition.OwnerType = (long)ownerType;
        definition.Property = property;
        definition.ContainedType = (long)containedType;
    }

    private static void EnsureVariableDefault(FuturemudDatabaseContext context, ProgVariableTypes ownerType,
        string property, string defaultValue)
    {
        VariableDefault? variableDefault = context.VariableDefaults.Local
                                  .FirstOrDefault(x => x.OwnerType == (long)ownerType && x.Property == property) ??
                              context.VariableDefaults.AsEnumerable()
                                  .FirstOrDefault(x => x.OwnerType == (long)ownerType && x.Property == property);
        if (variableDefault is null)
        {
            variableDefault = new VariableDefault
            {
                OwnerType = (long)ownerType,
                Property = property,
                DefaultValue = defaultValue
            };
            context.VariableDefaults.Add(variableDefault);
            return;
        }

        variableDefault.OwnerType = (long)ownerType;
        variableDefault.Property = property;
        variableDefault.DefaultValue = defaultValue;
    }

    private static FutureProg EnsureAiProg(FuturemudDatabaseContext context, string functionName, string subcategory,
        ProgVariableTypes returnType, string comment, string text,
        params (ProgVariableTypes Type, string Name)[] parameters)
    {
        return SeederRepeatabilityHelper.EnsureProg(
            context,
            functionName,
            "AI",
            subcategory,
            returnType,
            comment,
            text,
            true,
            false,
            FutureProgStaticType.NotStatic,
            parameters);
    }

    private static void EnsureArtificialIntelligence(FuturemudDatabaseContext context, string name, string type,
        string definition)
    {
        ArtificialIntelligence ai = SeederRepeatabilityHelper.EnsureNamedEntity(
            context.ArtificialIntelligences,
            name,
            x => x.Name,
            () =>
            {
                ArtificialIntelligence created = new();
                context.ArtificialIntelligences.Add(created);
                return created;
            });

        ai.Name = name;
        ai.Type = type;
        ai.Definition = definition;
    }

    private void SeedNewbieHints(FuturemudDatabaseContext context, ICollection<string> errors)
    {
        if (context.NewPlayerHints.Any())
        {
            errors.Add("Detected that Newbie Hints were already installed. Did not seed any Newbie Hints.");
            return;
        }

        int index = 10000;

        void AddHint(string text, long? filterProgId = null, bool canRepeat = false)
        {
            context.NewPlayerHints.Add(new NewPlayerHint
            {
                Text = text,
                FilterProgId = filterProgId,
                Priority = index--,
                CanRepeat = canRepeat
            });
        }

        // Getting started
        AddHint("You can use #3help#0 to find out more about the game. You can also put #3?#0 after most commands. For example, #3help look#0 and #3look ?#0 both show you the helpfile for #3look#0.");
        AddHint("Use #3look#0 to see the room you're in. When a helpfile says #3look <target>#0, replace the part in angle brackets with a keyword for the person or thing you want to look at, e.g. #3look guard#0.");
        AddHint("The #3exits#0 command lists the ways out of the room that you can see. To go north, for example, you can type #3north#0 or just #3n#0.");
        AddHint("You can use the #3say#0 command to speak aloud in character. For example, try #3say Excuse me, is this seat taken?#0 If you need to choose a language first, see #3speak ?#0 for more information.");
        AddHint("Use the #3emote#0 command to describe what your character does, e.g. #3emote smiles and gives a little wave.#0 Your character's description is added for you. See #3emote ?#0 for more examples.");
        AddHint("The #3inventory#0 command, or just #3i#0, shows you what you're holding, wielding and wearing. To see what's inside a bag, for example, use #3look in bag#0.");
        AddHint("Square brackets in a helpfile mean something is optional. For example, #3get <item> [<container>]#0 means you could type #3get apple#0 to pick up an apple or #3get apple bag#0 to get one out of a bag.");
        AddHint("Can't remember the command for something? Use #3commands#0 to see the commands available to you, or try searching the helpfiles, e.g. #3help search combat#0. See #3help ?#0 for more information.");
        AddHint("If you need help from staff, you can use #3petition all <message>#0. Let them know what you were trying to do and what happened. You can use #3who#0 to see which staff are available.");
        AddHint("If several things have the same keyword, put a number in front of it to say which one you mean. For example, #3keyword bag#0 shows you what matches 'bag' and #3look 2.bag#0 looks at the second match.");
        AddHint("The #3score#0 command shows you many useful bits of information about your character, including how hungry or thirsty you are, what language you're speaking and how much you're carrying.");
        AddHint("You can use #3ooc <message>#0 to speak out of character to nearby players. Please keep this to a minimum and remember that your character shouldn't act on anything you learn this way.");
        AddHint("You can use #3health#0 to see how you're feeling and #3wounds#0 to see your injuries. If you're bleeding, #3bind#0 will let you try to stop the bleeding. See #3bind ?#0 for more information.");
        AddHint("When you're ready to leave the game, use #3survey#0 to see if the room allows you to quit. If you need somewhere else, try #3landmarks#0. Type #3quit#0 in full. See #3quit ?#0 for more information.");
        AddHint("Use #3set#0 on its own to see your account and character settings, or #3set ?#0 to see how to change them. For example, #3set hints#0 turns these hints off or back on.");

        // Finding your way and meeting people
        AddHint("If a long helpfile or list pauses part way through, type #3more#0 to see the next page. You can change the number of lines on a page with #3set page <number>#0.");
        AddHint("To put something you're holding into a container, use #3put <item> <container>#0, e.g. #3put apple bag#0. You may need to #3open bag#0 first. See #3put ?#0 for more options.");
        AddHint("You can often use a direction to refer to a door. For example, #3open north#0 will try to open the door to the north of you. If you'd rather knock first, try #3knock north#0.");
        AddHint("Looking for company? The #3who#0 command gives you an idea of how busy the game is. In some games it'll also tell you which meeting places have people in them.");
        AddHint("You can use #3tell#0 to speak to someone in particular, e.g. #3tell guard I've come to see the captain.#0 Bear in mind that anyone within earshot may hear what you say.");
        AddHint("When someone tells you their name, you can give them a keyword of your own, e.g. #3dub guard Tomas#0. You can also dub items. Use #3dubs#0 to see who and what you've dubbed.");
        AddHint("When you introduce yourself in character, use #3introduce me#0 as well. This lets people who hear you remember your current name, much as if they'd used #3dub#0 themselves.");
        AddHint("Try to give other players something to respond to. If your character is nervous, for example, they might keep glancing at the door or fidget with a sleeve. Others can then make up their own minds as to why.");
        AddHint("You can include a short emote with many commands. For example, try #3say (glancing over one shoulder) Are you sure we're alone?#0 or #3get coin (with a grin)#0.");
        AddHint("Movement takes time. If you type several directions in a row, you can end up walking straight past your destination. You can use #3stop#0 to try to halt and clear any further moves you've queued up.");
        AddHint("You can narrow down a target by joining keywords with a full stop. For example, #3look red.bag#0 looks for something with both 'red' and 'bag' as keywords. See #3keyword ?#0 for more information.");
        AddHint("You can use #3sit#0, #3stand#0, #3kneel#0 and a number of other commands to change your position. You can also say where, e.g. #3stand by table#0. See #3position ?#0 for more information.");
        AddHint("If you've been asked to #3accept#0 or #3decline#0 something, use #3accept ?#0 to see your pending offers. On its own, #3accept#0 acts on the first one. See #3help accept#0 for how to choose.");
        AddHint("Lost? Type #3landmarks#0 to see which places your character knows about. You can then use #3landmarks <name>#0 to see if you can get directions to one of them.");
        AddHint("If you're new to an area, try asking someone for directions in character. Even if you know the way as a player, it can be a good excuse to strike up a conversation.");

        // Everyday needs and possessions
        AddHint("You can take a bite of something you're holding with #3eat <food>#0, or finish it off with #3eat all <food>#0. You can even eat straight from a container, e.g. #3eat bread from plate#0. See #3eat ?#0 for more information.");
        AddHint("When you're thirsty, use the keyword of the container you're drinking from, e.g. #3drink cup#0. This takes a sip. See #3drink ?#0 for how to take a larger drink.");
        AddHint("If you pick something up and can't work out what it's for, try #3evaluate <item>#0. This can tell you things about the item that aren't apparent from looking at it.");
        AddHint("Sometimes the reason you can't pick something up is as simple as having your hands full. Try putting something away, or use #3drop <item>#0 to put it down where someone else could pick it up.");
        AddHint("Use #3wear <item>#0 to put on something you're holding and #3remove <item>#0 to take it off. You may need to take your coat off before you can get at the shirt underneath.");
        AddHint("You can hand someone an item you're holding with the #3give#0 command, e.g. #3give apple guard#0. See #3give ?#0 for how to give money or just part of a stack of items.");
        AddHint("The #3count#0 command adds up the money you're carrying, including money in your containers. It also lists any bank accounts you own, but leaves their balances out of the total.");
        AddHint("When you're in a shop, use #3list#0 to see what's for sale. You can use #3preview <item>#0 to see what you'd be getting before you buy it. See #3buy ?#0 for more information.");
        AddHint("If you were told you couldn't carry all of your starting money, free up a hand or make room in an open bag and use #3claimallowance#0 to collect the rest.");
        AddHint("The #3speed#0 command lists the speeds available to you. You can use #3speed <name>#0 to choose a pace for walking, crawling, swimming and so on. Each is remembered separately.");
        AddHint("Use #3survey#0 to find out more about the room you're in, including the terrain, how much light there is and how noisy it is.");
        AddHint("The #3time#0 command tells you what your character can make out about the time of day. Having a timepiece handy can give you a more precise answer.");
        AddHint("Wondering whether to take your coat? Use #3weather#0 to check the temperature and weather where you are. You may need to step outside to get a better idea of the conditions.");
        AddHint("If you're told you're too busy to do something, you can often use the #3stop#0 command to give up what you're doing. For example, you might stop searching for tracks when someone comes along.");

        // Your character and other players
        AddHint("Remember to keep what you know as a player separate from what your character knows. For example, someone who was a good friend of your last character might be a complete stranger to this one.");
        AddHint("Use #3attributes#0 to see your character's attributes and #3skills#0 to see your skills and their current levels. You can also use #3skillcategories#0 to see your skills grouped by category.");
        AddHint("If your skill level is shown as a description, you can see where it fits in by using #3skilllevels <skill>#0. This lists the descriptions in order and also works for your attributes.");
        AddHint("You can refer to a person in an emote with #3~#0 and an item with #3*#0, e.g. #3emote shows *letter to ~guard with a grin.#0 The guard will see 'you' in place of their description.");
        AddHint("You can decide where your character's description goes in an emote by using #3@#0, e.g. #3emote With a sigh, @ turns back to the door.#0 See #3emote ?#0 for more ways to use emotes.");
        AddHint("You can include speech in an emote by putting it in double quotes, e.g. #3emote glances at ~guard and asks, \"Is it always this quiet?\"#0 This uses your character's current language and accent.");
        AddHint("When you emote something that involves another character, leave their reaction up to them. For example, you might hold out a hand to help someone to their feet and give them a chance to take it or refuse.");
        AddHint("Remember that the person you're roleplaying with may still be typing. Give them a chance to answer your question before you decide their character is ignoring you!");
        AddHint("The #3socials#0 command lists short-cut emotes available to you. Use #3social <which>#0 to see what a social would say before you try it. The name of the social is the command to use it.");
        AddHint("Want to speak a little more quietly? You can #3talk#0 or #3whisper#0 instead of using #3say#0. To direct a whisper at someone, use #3whisperto <target> <message>#0. You might still be overheard!");
        AddHint("Being in the same room doesn't mean you're right next to someone. The #3vicinity#0 command shows you who's close by, which can make a difference when you're trying to hear a whisper.");
        AddHint("Having trouble making yourself understood? Use #3languages#0 to see which languages you know and #3speak#0 to see which one you're speaking. You can change languages with #3speak <language>#0.");
        AddHint("An emote is a good way to describe how you do something. Remember to use the appropriate command as well. If you emote handing someone a letter, for example, make sure you actually #3give#0 it to them!");
        AddHint("If you're going somewhere together, you can use #3party invite <target>#0 to ask someone to come with you. Members of a party can move together when the leader moves. See #3party ?#0 for more information.");
        AddHint("You can let someone know you're online and available for roleplay with #3notify <character>#0. You can also notify a clan you belong to. Type #3notify#0 on its own to reply to a notification. See #3notify ?#0 for details.");
        AddHint("You can keep a journal of things your character wants to remember. Try #3journal write <title>#0 to make an entry or #3journal#0 to see your entries. Staff can read your journal too.");
        AddHint("When you're in the text editor, use #3*show#0 to see what you've written so far and #3*help#0 for a list of options. Type #3@#0 on a line by itself to submit your text.");
        AddHint("Ever logged in and wondered what you were up to last time? You can use #3plan short <text>#0 and #3plan long <text>#0 to set yourself goals. Staff can see your plans and may use them to involve you in plots.");

        // When exploring or in danger
        AddHint("You can use #3quickscan#0, or just #3qs#0, to take a quick look into adjoining rooms. For example, #3qs north#0 lets you see what you can spot to the north without going there.");
        AddHint("The #3scan#0 command takes a little longer than #3quickscan#0 but can let you see further. If you're standing still and have more time to look, try #3longscan#0. See #3scan ?#0 for more information.");
        AddHint("You can use #3follow <target>#0 to try to follow someone as they move about. Keep an eye on where they're taking you! Use #3follow self#0 to stop following them.");
        AddHint("If you're trying to get away from a fight, use #3flee#0 to start looking for a way out. Resist the temptation to keep typing it, as using it again can make you stop trying to flee!");
        AddHint("If you find yourself in a fight, use #3combat status#0 to see what's going on. You can use #3set combatbrief#0 to cut down on messages about other people's fights and use it again to turn them back on.");
        AddHint("Your character makes many decisions in combat based on your combat settings. Use #3combat list#0 to see the settings available to you and #3combat show <name>#0 to see what one does.");
        AddHint("Remember to #3wield#0 a weapon you intend to fight with. You can hold one in your hand without wielding it. See #3wield ?#0 for how to use both hands.");
        AddHint("If someone else is hurt, you can use #3vitals <target>#0 to check for signs of life and #3bind <target>#0 to try to stop any bleeding. See #3vitals ?#0 and #3bind ?#0 for more information.");
        AddHint("Cleaning a wound can help prevent infection. You may have to remove clothing or armour to get at the wound. See #3cleanwounds ?#0 for more information.");
        AddHint("The #3body#0 command shows you the parts of your body. You can use #3body limbs#0 to list your limbs and #3body <limb>#0 to see the parts of a particular limb.");
        AddHint("Sometimes you can be in the same room as someone and still be out of reach. For example, they might be up a tree or swimming below the surface. Try #3qs#0 to look around you.");
        AddHint("The #3proximity#0 command shows you how close people and things are to you. You can also see how close they are to someone else, e.g. #3proximity guard#0.");
        AddHint("Be careful with #3ally#0. Using it again on an existing ally can make them a trusted ally, allowing them to do things you'd otherwise resist. Use #3allies#0 to check who you trust and #3unally <target>#0 to remove an ally.");
        AddHint("Acting lawfully can stop you from committing some crimes by mistake, e.g. selling contraband. Use #3set#0 to see whether you're acting lawfully and #3set lawful#0 to turn this on or off.");

        // Roleplay and communication
        AddHint("If you want to call out to someone who has just left the room, try #3shout <message>#0. Your voice can carry into other rooms. See #3shout ?#0 for more information.");
        AddHint("If you know more than one accent, you can use #3accents#0 to see them and #3speak <language> <accent>#0 to choose one. See #3preferaccent ?#0 to set a favourite.");
        AddHint("You can use #3tables#0 to see who's sitting where. If a table has chairs, #3sit table#0 will try to find you a spare chair at that table.");
        AddHint("The #3pmote#0 command lets you add something to what others see when they look at the room, e.g. #3pmote drumming his fingers on the table#0. Use #3pmote clear#0 when you're done.");
        AddHint("You can use #3think#0 and #3feel#0 to express your character's thoughts and feelings. If you want people around you to know how you're feeling, give them a clue with an emote as well.");
        AddHint("If you have trouble putting names to faces, try #3set names brackets#0 to see names you know alongside people's descriptions. You can switch this off with #3set names none#0.");
        AddHint("Use #3names#0 to see your name and any aliases you have. You can use #3alias select <name>#0 to choose an alias to introduce yourself by. See #3alias ?#0 for how to create one.");
        AddHint("The #3consider#0 command lets you size someone up. For example, #3consider guard#0 may give you an idea of how tall the guard is compared to you.");
        AddHint("To describe a temporary change in your appearance, you can use #3dmote#0. For example, #3dmote There are dark circles under her eyes.#0 Use #3dmote clear#0 when it no longer applies.");
        AddHint("If you'd like to leave something to chance in your roleplay, you can use #3test#0 to roll against a skill or attribute. It's up to you to roleplay the result. See #3test ?#0 for more information.");
        AddHint("If your character knows a signed language, you can use #3sign#0 to communicate with people who can see you. Use #3signedlanguages#0 to see which ones you know and #3signlanguage ?#0 for how to choose one.");
        AddHint("Some games use an external service to decide what certain non-player characters say and do. See #3npcprivacy ?#0 for how to ask that these decisions be paused in your room and what the setting covers.");
        AddHint("If you've spotted a mistake in a room description, you can use #3typo#0 to report it. The game records where you are, so it's best to do this while you're still in the room.");

        // Learning and making things
        AddHint("You can use #3skillaudit#0 to get an idea of how difficult a task needs to be for you to have a chance of improving a particular skill.");
        AddHint("Some things you learn are recorded as knowledge. Use #3knowledges#0 to see the subjects your character knows about, or #3knowledges <category>#0 to narrow down the list.");
        AddHint("You can use the #3teach#0 command to offer someone a lesson in a skill or a piece of knowledge. Remember to roleplay the lesson as well. See #3teach ?#0 for more information.");
        AddHint("It may take several lessons to learn something new. You can use #3learn#0 to check your progress and see how much learning fatigue you have. It's often worth taking a break between lessons.");
        AddHint("The #3quirks#0 command lists your character's merits and flaws. Some of these only apply in particular circumstances, and you can see which ones apply to you at the moment.");
        AddHint("If you've forgotten which roles you chose when you created your character, you can use the #3roles#0 command to have another look at them.");
        AddHint("You can use #3forage#0 on its own to see what sorts of things you can look for where you are. See #3forage ?#0 for how to look for something in particular.");
        AddHint("You can use #3crafts#0 to see what you know how to make and #3craft view <name>#0 to find out more about a particular craft. See #3craft ?#0 for how to get started.");
        AddHint("If you're wondering which of your tools and supplies a craft would use, try #3craft preview <name>#0 before you start. It's worth checking if you're saving something for another purpose.");
        AddHint("If you've got an item and you're wondering what you can make with it, try #3craft find <item>#0. This can also show you any crafts you know that make that item.");
        AddHint("If you know any recipes, you can use #3cook list#0 to see them. Use #3cook preview <recipe>#0 to see which ingredients and utensils you'd use.");
        AddHint("Some jobs are too big for one person. Use #3projects#0 to see what people are working on locally as well as your own projects. See #3project ?#0 for how to lend a hand.");

        // Equipment, containers and clothing
        AddHint("Looking for something in a crowded bag? Try #3keyword in bag ring#0 to see what matches the keyword 'ring' inside it. You can then use #3get 2.ring bag#0 to get the second one.");
        AddHint("If you only want part of a stack of items, you can often specify a quantity before the keyword, e.g. #3get 2 apple basket#0. See #3get ?#0 for more examples.");
        AddHint("If you're holding a cup, you can use #3fill cup jug#0 to fill it from a jug. If you're holding the jug, you can also #3pour jug into cup#0. See #3pour ?#0 for how to pour a particular amount.");
        AddHint("Some things need a source of flame to light them. For example, you might use #3light candle torch#0 to light a candle from a burning torch. Use #3extinguish candle#0 to put it out.");
        AddHint("The #3lock#0 and #3unlock#0 commands work with both doors and containers. If you need a key, make sure you're holding it. See #3unlock ?#0 for how to open a particular lock.");
        AddHint("Got your hands full and a weapon in the wrong hand? Try #3swap#0 to change hands. See #3swap ?#0 if you have more than two hands.");
        AddHint("You can use #3position#0 to describe where an item in the room is, e.g. #3position sack behind counter#0. Use #3position sack reset#0 to undo this. See #3position ?#0 for more examples.");
        AddHint("The #3omote#0 command lets you add a little detail to the way an item appears in the room, e.g. #3omote shirt folded in a neat square#0. Use #3omote shirt clear#0 to remove it.");
        AddHint("If you're forever changing between the same sets of clothes, you can save them as outfits. Use #3outfits#0 to see yours and #3outfit ?#0 for how to put one together and wear it.");
        AddHint("Got something on your clothes? Try #3clean <item>#0 or #3clean mine#0 for your belongings. Some stains need a particular cleaning fluid or tool. See #3clean ?#0 for more information.");
        AddHint("If you're holding a repair kit and can't work out why you can't fix something, try #3repair <item> why <kit>#0. See #3repair ?#0 for more information.");
        AddHint("If you've got a suitable sheath, you can use #3sheathe#0 to put your weapon away and #3draw#0 to get it out again. See #3draw ?#0 if you have more than one weapon.");

        // Details, writing and personal preferences
        AddHint("You can often see more by looking at the right detail. For example, try #3look guard tattoos#0 or #3look guard scars#0. See #3look ?#0 for other things you can look at.");
        AddHint("Some items have details you can look at more closely. For example, if a shield has a crest painted on it, try #3look crest on shield#0. See #3look ?#0 for more information.");
        AddHint("If you can see the sky, try #3look sky#0 to see what's overhead. What you can make out depends on the time of day and the weather.");
        AddHint("The #3calendar#0 command lets you find out about the calendar in use where you are. If you're trying to arrange a meeting, you can use #3calendar <year>#0 to look up a particular year.");
        AddHint("Use #3read <item>#0 to see the writing and drawings on something. You can also read a particular piece of writing by number, e.g. #3read letter 1#0. See #3read ?#0 for more information.");
        AddHint("If your character can write, you can use #3scripts#0 to see which writing systems you know. See #3script ?#0 for how to choose a script and language and #3write ?#0 for how to use them.");
        AddHint("If you come across a noticeboard, you can look at it to see a list of posts. Use #3board read <number>#0 to read a post. See #3board ?#0 for how to leave a message of your own.");
        AddHint("If you notice some graffiti, try #3look graffiti#0 to get a closer look. There can be graffiti on items as well, e.g. #3look bench graffiti#0.");
        AddHint("You can change the units used to show you weights, distances and other measurements. Type #3set units#0 to see which systems of measurement are available.");
        AddHint("If the text doesn't quite fit your screen, you can change the line width. For example, #3set wrap 80 75#0 wraps ordinary text at 80 characters and longer text blocks at 75.");
        AddHint("If you travel the same way every day, you might like to use #3set brief#0 to skip full room descriptions as you move. You can still use #3look#0 to see the room, or #3set brief#0 again to turn them back on.");
        AddHint("You can change the information you see in your prompt. For example, #3set prompt speaking#0 toggles whether you see which language you're speaking. See #3set ?#0 for more options.");

        // Conflict, concealment and ranged targets
        AddHint("Expecting someone? You can use #3watch north#0 to watch for activity in the room to the north of you. Use #3watch none#0 when you're finished. See #3watch ?#0 for more options.");
        AddHint("Want to practise with someone? You can use #3spar <target>#0 to offer them a friendly fight. You can still get hurt, so give some thought to what weapons you're using. See #3spar ?#0 for details.");
        AddHint("If someone's shooting at you, #3survey cover#0 shows you what you can take cover behind. See #3cover ?#0 for how to take advantage of it.");
        AddHint("Once you've spotted someone with #3scan#0, use #3targets#0 to see if you can target them at range. You can also use #3point <target>#0 to point them out to your companions. See #3point ?#0 for details.");
        AddHint("If you're looking for signs of someone passing through, try #3tracks#0. Use #3stop#0 when you're finished looking. You can't always be sure you've found all the tracks there are to find.");
        AddHint("You can try to keep out of sight with #3hide#0, but don't be surprised if the people who watched you hide still know where you are. Use #3unhide#0 to come out of hiding.");
        AddHint("The #3sneak#0 command lets you try to move about unnoticed. Use it again to stop sneaking. See #3sneak ?#0 for the difference between ordinary and subtle sneaking.");
        AddHint("Where there are laws, you can use #3crimes#0 to see which offences you know you've committed. You can also use #3crimes <target>#0 to see what you know of someone else's crimes.");

        // Work, trade and local services
        AddHint("If you're looking to sell something, try #3list buying#0 in a shop to see what they'll buy. The #3sell#0 command sells the whole stack you're holding, so separate out anything you want to keep first.");
        AddHint("At shops where you can haggle, there's a chance of talking yourself into a worse deal! Use #3haggle status#0 to check your current terms and #3haggle ?#0 to see how it works.");
        AddHint("If you're looking for work, try #3jobs#0 at a job market. Use #3job preview <job>#0 to see what a job entails before you apply for it. See #3job ?#0 for more information.");
        AddHint("You can use #3clans#0 to see which organisations you belong to and where you stand in each of them. See #3clan ?#0 for some of the things you can do as a member.");
        AddHint("You can use #3payday#0 to check your clan pay and collect it if you're in the right place. To collect wages from a job, use #3job payday#0 at a job market.");
        AddHint("At a bank branch you can type #3bank types#0 to see what sorts of accounts the bank offers and #3bank accounts#0 to see the accounts you have access to. See #3bank ?#0 for more information.");
        AddHint("If you're at a hospital, try #3hospital services#0 to see what treatment is available. You can use #3hospital service <number>#0 to find out more before asking for treatment.");
        AddHint("At a cafe or restaurant, you can use #3menu#0 to see what's available, what it costs and how long you might have to wait. See #3order ?#0 for how to order a meal.");
        AddHint("If you're sharing a table at a restaurant, use #3bill#0 to see who's paying for what. Remember that if you order something for someone else, it's still on your bill.");
        AddHint("If you're looking for a place to live, try #3properties#0 at a real estate agent's office. You can use #3property preview <name>#0 to look into a property before buying or leasing it.");
        AddHint("If you only need a place to stay for a night or two, try #3roomrent list#0 at a hotel that rents out rooms. See #3roomrent ?#0 for how to rent a room and check out.");

        // Travel and other activities
        AddHint("Some roads and paths are long enough that you can travel along them within a single room. Try #3look forward#0 or #3look backward#0 to see along the road and #3travel ?#0 for how to get about.");
        AddHint("Where there are scheduled transport services, you can use #3transit departures#0 to check what's leaving. See #3transit ?#0 for how to look for a service to a particular destination.");
        AddHint("You can use #3embark <vehicle>#0 to get aboard a vehicle and #3disembark#0 to get off. See #3embark ?#0 for how to choose a particular seat or entrance.");
        AddHint("If you have a mount, #3mount <target>#0 lets you get on and #3dismount#0 gets you off again. A saddle and bridle can make quite a difference to how easily you can ride.");
        AddHint("At a stable you can use #3stable quote <mount>#0 to see how much it would cost to leave your mount there. If you do, hang on to your ticket! See #3stable ?#0 for how to collect your mount.");
        AddHint("You can use #3events#0 to check for any events awaiting a response from your character. You can also look at these from the character selection menu when you log in.");
        AddHint("If you play a musical instrument, you can use #3play <instrument>#0 to start a performance and #3stop playing#0 to finish. See #3play ?#0 for more information.");
    }
}
