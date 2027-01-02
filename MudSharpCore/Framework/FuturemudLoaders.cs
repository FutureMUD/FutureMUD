using Microsoft.EntityFrameworkCore;
using MudSharp.Accounts;
using MudSharp.Arenas;
using MudSharp.Body;
using MudSharp.Body.Disfigurements;
using MudSharp.Body.Implementations;
using MudSharp.Body.Needs;
using MudSharp.Body.PartProtos;
using MudSharp.Body.Position;
using MudSharp.Body.Traits.Decorators;
using MudSharp.Body.Traits.Improvement;
using MudSharp.Celestial;
using MudSharp.CharacterCreation;
using MudSharp.CharacterCreation.Resources;
using MudSharp.Combat;
using MudSharp.Combat.Simulation;
using MudSharp.Commands;
using MudSharp.Commands.Modules;
using MudSharp.Documentation.Export;
using MudSharp.Commands.Trees;
using MudSharp.Communication.Language;
using MudSharp.Community;
using MudSharp.Community.Boards;
using MudSharp.Computers;
using MudSharp.Construction;
using MudSharp.Construction.Autobuilder.Areas;
using MudSharp.Construction.Boundary;
using MudSharp.Construction.Grids;
using MudSharp.Database;
using MudSharp.Discord;
using MudSharp.Economy;
using MudSharp.Framework.Diagnostics;
using MudSharp.Economy.Auctions;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Hospitals;
using MudSharp.Economy.Shoppers;
using MudSharp.Economy.Stables;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Email;
using MudSharp.Events.Hooks;
using MudSharp.Form.Characteristics;
using MudSharp.Form.Material;
using MudSharp.Traps;
using MudSharp.Framework.Save;
using MudSharp.Framework.Scheduling;
using MudSharp.Framework.Units;
using MudSharp.FutureProg.Functions;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Groups;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health.Corpses;
using MudSharp.Health.Strategies;
using MudSharp.Health.Surgery;
using MudSharp.Help;
using MudSharp.Logging;
using MudSharp.Magic.Generators;
using MudSharp.Magic.Powers;
using MudSharp.Magic.Resources;
using MudSharp.Models;
using MudSharp.Movement;
using MudSharp.Network;
using MudSharp.NPC;
using MudSharp.NPC.AI;
using MudSharp.NPC.Templates;
using MudSharp.PerceptionEngine.Light;
using MudSharp.Planes;
using MudSharp.RPG.AIStorytellers;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Hints;
using MudSharp.RPG.Law;
using MudSharp.RPG.Merits;
using MudSharp.TimeAndDate.Time;
using MudSharp.Vehicles;
using MudSharp.Work.Butchering;
using MudSharp.Work.Projects;
using MudSharp.Work.Loot;
using System.Diagnostics;
using System.IO;
using System.Numerics;
using System.Reflection;
using AmmunitionType = MudSharp.Combat.AmmunitionType;
using ArmourType = MudSharp.Combat.ArmourType;
using BodypartShape = MudSharp.Form.Shape.BodypartShape;
using Calendar = MudSharp.TimeAndDate.Date.Calendar;
using Room = MudSharp.Construction.Room;
using RoomOverlayPackage = MudSharp.Construction.RoomOverlayPackage;
using Channel = MudSharp.Communication.Channel;
using CharacteristicDefinition = MudSharp.Form.Characteristics.CharacteristicDefinition;
using CharacteristicProfile = MudSharp.Form.Characteristics.CharacteristicProfile;
using CharacteristicValue = MudSharp.Form.Characteristics.CharacteristicValue;
using Chargen = MudSharp.CharacterCreation.Chargen;
using ChargenRole = MudSharp.CharacterCreation.Roles.ChargenRole;
using Clan = MudSharp.Models.Clan;
using Clock = MudSharp.TimeAndDate.Time.Clock;
using Colour = MudSharp.Form.Colour.Colour;
using Craft = MudSharp.Work.Crafts.Craft;
using Culture = MudSharp.Character.Heritage.Culture;
using Currency = MudSharp.Economy.Currency.Currency;
using DefaultHook = MudSharp.Events.Hooks.DefaultHook;
using Dream = MudSharp.RPG.Dreams.Dream;
using Drug = MudSharp.Health.Drug;
using Effect = MudSharp.Effects.Effect;
using EntityDescriptionPattern = MudSharp.Form.Shape.EntityDescriptionPattern;
using Ethnicity = MudSharp.Character.Heritage.Ethnicity;
using ExternalClanControl = MudSharp.Community.ExternalClanControl;
using AgricultureCropDefinitionModel = MudSharp.Models.AgricultureCropDefinition;
using AgricultureFieldModel = MudSharp.Models.AgricultureField;
using AgricultureFieldProfileModel = MudSharp.Models.AgricultureFieldProfile;
using AgricultureHerdDefinitionModel = MudSharp.Models.AgricultureHerdDefinition;
using AgricultureOperationModel = MudSharp.Models.AgricultureOperation;
using AgricultureWoodlandDefinitionModel = MudSharp.Models.AgricultureWoodlandDefinition;
using Foragable = MudSharp.Work.Foraging.Foragable;
using ForagableProfile = MudSharp.Work.Foraging.ForagableProfile;
using GameItem = MudSharp.Models.GameItem;
using GameItemComponentProto = MudSharp.GameItems.GameItemComponentProto;
using GameItemProto = MudSharp.GameItems.GameItemProto;
using Gas = MudSharp.Form.Material.Gas;
using HeightWeightModel = MudSharp.NPC.Templates.HeightWeightModel;
using Helpfile = MudSharp.Help.Helpfile;
using Knowledge = MudSharp.RPG.Knowledge.Knowledge;
using Language = MudSharp.Communication.Language.Language;
using LanguageDifficultyModel = MudSharp.Communication.Language.DifficultyModels.LanguageDifficultyModel;
using Limb = MudSharp.Body.PartProtos.Limb;
using Liquid = MudSharp.Form.Material.Liquid;
using Material = MudSharp.Models.Material;
using NameCulture = MudSharp.Character.Name.NameCulture;
using NonCardinalExitTemplate = MudSharp.Construction.Boundary.NonCardinalExitTemplate;
using ProgSchedule = MudSharp.FutureProg.ProgSchedule;
using Race = MudSharp.Character.Heritage.Race;
using RaceButcheryProfile = MudSharp.Work.Butchering.RaceButcheryProfile;
using RangedCover = MudSharp.Combat.RangedCover;
using Script = MudSharp.Communication.Language.Script;
using Shard = MudSharp.Construction.Shard;
using ShieldType = MudSharp.Combat.ShieldType;
using SkyDescriptionTemplate = MudSharp.Construction.SkyDescriptionTemplate;
using Social = MudSharp.Commands.Socials.Social;
using StackDecorator = MudSharp.GameItems.Decorators.StackDecorator;
using Terrain = MudSharp.Construction.Terrain;
using Track = MudSharp.Movement.Track;
using TraitDefinition = MudSharp.Body.Traits.TraitDefinition;
using TraitExpression = MudSharp.Body.Traits.TraitExpression;
using WeaponType = MudSharp.Combat.WeaponType;
using WearableSize = MudSharp.GameItems.Inventory.Size.WearableSize;
using WearProfile = MudSharp.GameItems.Inventory.WearProfile;
using Zone = MudSharp.Construction.Zone;
using Plane = MudSharp.Planes.Plane;

namespace MudSharp.Framework;

public sealed partial class Futuremud : IFuturemudLoader, IFuturemud, ICombatSimulationRuntimeRegistry, IDisposable
{
    private List<ICharacterCommandTree> _actorCommandTrees = new();
    private readonly ConnectionSnapshotRegistry _connections = new();
	private readonly List<IPlayerConnection> _pendingCommandConnections = [];
    public IServer Server { get; private set; }
	public IRuntimePerformanceMonitor RuntimePerformanceMonitor { get; }
	private IScheduler _scheduler;
	public IScheduler Scheduler
	{
		get => CombatSimulationRuntimeScope.Current?.Scheduler ?? _scheduler;
		private set => _scheduler = value;
	}
    public IArenaLifecycleService ArenaLifecycleService { get; private set; }
    public IArenaScheduler ArenaScheduler { get; private set; }
    public IArenaObservationService ArenaObservationService { get; private set; }
    public IArenaFinanceService ArenaFinanceService { get; private set; }
    public IArenaBettingService ArenaBettingService { get; private set; }
    public IArenaRatingsService ArenaRatingsService { get; private set; }
    public IArenaNpcService ArenaNpcService { get; private set; }
    public IArenaParticipationService ArenaParticipationService { get; private set; }
    public IArenaCommandService ArenaCommandService { get; private set; }
	private IEffectScheduler _effectScheduler;
	public IEffectScheduler EffectScheduler
	{
		get => CombatSimulationRuntimeScope.Current?.EffectScheduler ?? _effectScheduler;
		private set => _effectScheduler = value;
	}
	private ISaveManager _saveManager;
	public ISaveManager SaveManager
	{
		get => CombatSimulationRuntimeScope.Current?.SaveManager ?? _saveManager;
		private set => _saveManager = value;
	}
    public IGameItemComponentManager GameItemComponentManager { get; private set; }
    public IClockManager ClockManager { get; private set; }
    public IUnitManager UnitManager { get; private set; }
	private IHeartbeatManager _heartbeatManager;
	public IHeartbeatManager HeartbeatManager
	{
		get => CombatSimulationRuntimeScope.Current?.HeartbeatManager ?? _heartbeatManager;
		private set => _heartbeatManager = value;
	}
    public IProximityEventService ProximityEventService { get; private set; }
    public IEconomyAnalyticsService EconomyAnalytics { get; }
	public IServerMaintenance ServerMaintenance { get; private set; }
    public IComputerExecutionService ComputerExecutionService { get; private set; }
    public IComputerHelpService ComputerHelpService { get; private set; }
    public IComputerNetworkIdentityService ComputerNetworkIdentityService { get; private set; }
    public IComputerNetworkTunnelService ComputerNetworkTunnelService { get; private set; }
    public IComputerBoardService ComputerBoardService { get; private set; }
	public IComputerMailService ComputerMailService { get; private set; }
	public IComputerFileTransferService ComputerFileTransferService { get; private set; }
	public IMediaChannelService MediaChannelService { get; private set; }
	public IMediaRecordingService MediaRecordingService { get; private set; }
	public IComputerMediaService ComputerMediaService { get; private set; }
	public IComputerMediaNetworkService ComputerMediaNetworkService { get; private set; }
    public IEnumerable<IPlayerConnection> Connections => _connections.Snapshot;

    void IFuturemudLoader.LoadFromDatabase()
    {
        SaveManager.MudBootingMode = true;
        _startupDiagnostics = new StartupDiagnostics();
        var bootTimings = _startupDiagnostics;
		using var identityInitialisation = (SaveManager as MudSharp.Framework.Save.SaveManager)?.DeferUnrelatedIdentitySaves();
        RoomTemplateInstance.BeginBootPopulation(this);
        SetCharacterMaterialisationBootPhase(CharacterMaterialisationBootPhase.Disallowed);
        Stopwatch sw = new();
        sw.Start();
        GameStatistics = new GameStatistics(this) { LastBootTime = DateTime.UtcNow };
        ConsoleUtilities.WriteLine("#DBooting Futuremud Server...#0\n");

        ConsoleUtilities.WriteLine("#C========================================#0");
        ConsoleUtilities.WriteLine("#5Constructing FutureMUD...#0");

        ConsoleUtilities.WriteLine("\n#EInitialising Non-Database Statics.#0");
        PositionState.SetupPositions();
        FutureProg.FutureProg.Initialise();

#if DEBUG
        ConsoleUtilities.WriteLine("\n#EWriting prog help text htmls...#0");
        DocumentationCatalogueExporter.WriteLegacyHtml(this, Directory.GetCurrentDirectory());
        ConsoleUtilities.WriteLine("#ADone.#0");
#endif

        IFuturemudLoader game = (IFuturemudLoader)this;

        ConsoleUtilities.WriteLine("\n#EEnsuring that Database migrations are applied...#0");
        DatabaseUpgradeCoordinator upgradeCoordinator = new();
        _startupDatabaseUpgradePreparation = upgradeCoordinator.PrepareForStartup(new DatabaseUpgradeRequest
        {
            ConnectionString = FMDB.ConnectionString,
            WorkingDirectory = AppContext.BaseDirectory,
            ExecutableType = "MudSharpCore"
        });
        if (_startupDatabaseUpgradePreparation.RestoredPreviousFailedUpgrade)
        {
            ConsoleUtilities.WriteLine(
                "#9Recovered a previous incomplete database upgrade by restoring the last pre-upgrade backup.#0");
        }

        try
        {
            upgradeCoordinator.ApplyPreparedMigrations(_startupDatabaseUpgradePreparation, progress =>
            {
                Console.Write(
                    $"...Applying migration {progress.CurrentMigrationNumber} of {progress.TotalMigrations}: ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                ConsoleUtilities.WriteLine(progress.MigrationName);
                Console.ForegroundColor = ConsoleColor.White;
            });
        }
        catch (Exception e)
        {
            try
            {
                upgradeCoordinator.RollbackPreparedUpgrade(_startupDatabaseUpgradePreparation, e);
            }
            catch (Exception rollbackException)
            {
                throw new ApplicationException(
                    "Encountered an exception while applying database migrations, and automatic rollback also failed.",
                    new AggregateException(e, rollbackException));
            }

            throw new ApplicationException(
                "Encountered an exception while applying database migrations. The database was restored to its last pre-upgrade backup.",
                e);
        }

        ConsoleUtilities.WriteLine("#ADatabase is up to date.#0");

        ConsoleUtilities.WriteLine("#EConnecting to Database...#0");

        using (new FMDB())
        {
#if DEBUG
            StreamWriter sqlwriter = new("SqlDebugLog.txt");
#endif
            ConsoleUtilities.WriteLine("#ADatabase connection opened.#0");
			// Keep EF's pooled connection for this bounded load rather than resetting a
			// session on every navigation query. Disposing FMDB still owns its lifetime.
			FMDB.Context.Database.OpenConnection();
			bootTimings.Measure("RecoverNativeItemDeletions", () => MudSharp.GameItems.GameItem.RecoverCheckpointedNativeDeletions(FMDB.Context));
			bootTimings.Measure("ApplyQueuedAnatomyPackages", MudSharp.Body.AnatomyPackages.AnatomyPackageService.RunStartupQueue);

            ConsoleUtilities.WriteLine("\n#ESetting up Email Server...#0");
            ConsoleUtilities.WriteLine(EmailHelper.SetupEmailClient()
                ? "#AEmail Server successfully setup.#0"
                : "#9Warning! Email Server did not successfully setup!#0");

            bootTimings.Measure("LoadStaticValues", game.LoadStaticValues); // Definitely call this before all other Loader methods as it caches values that many of them look up later.
            LogManager = new LogManager(this); // Should go as early as possible after LoadStaticValues
            bootTimings.Measure("LoadPlanes", game.LoadPlanes);
            bootTimings.Measure("LoadAuthorityGroups", game.LoadAuthorityGroups);
            bootTimings.Measure("LoadChargenResources", game.LoadChargenResources);

            VariableRegister = new VariableRegister(this); // must come before LoadFutureProgs

            bootTimings.Measure("LoadFutureProgs", game.LoadFutureProgs); // Needs to come after VariableRegister is initialised
            bootTimings.Measure("LoadScriptedEvents", game.LoadScriptedEvents);
            bootTimings.Measure("LoadTraitExpressions", game.LoadTraitExpressions);
            bootTimings.Measure("LoadTags", game.LoadTags);
            bootTimings.Measure("LoadChargenAdvices", game.LoadChargenAdvices); // Needs to come after LoadFutureProgs
            bootTimings.Measure("LoadGrids", game.LoadGrids);
            bootTimings.Measure("LoadDrugs", game.LoadDrugs); // Needs to come after LoadFutureProgs
            bootTimings.Measure("LoadKnowledges", game.LoadKnowledges); // Needs to come after LoadFutureProgs
            bootTimings.Measure("LoadMaterials", game.LoadMaterials); // Needs to come after LoadFutureProgs, LoadTags and LoadDrugs
            bootTimings.Measure("LoadChannels", game.LoadChannels); // Needs to come after LoadFutureProgs
            bootTimings.Measure("LoadHooks", game.LoadHooks); // Needs to come after LoadFutureProgs
            bootTimings.Measure("LoadCurrencies", game.LoadCurrencies); // Needs to come after LoadFutureProgs
            bootTimings.Measure("LoadEntityDescriptionPatterns", game.LoadEntityDescriptionPatterns); // Needs to come after LoadFutureProgs
            bootTimings.Measure("LoadHelpFiles", game.LoadHelpFiles); // Needs to come after LoadFutureProgs
            bootTimings.Measure("LoadEntityDescriptions", game.LoadEntityDescriptions); // Needs to come after LoadEntityDescriptionPatterns
            bootTimings.Measure("LoadColours", game.LoadColours);
            bootTimings.Measure("LoadCharacterCombatSettings", game.LoadCharacterCombatSettings);
            bootTimings.Measure("LoadBodypartShapes", game.LoadBodypartShapes); // Must come before LoadCharacteristics
            bootTimings.Measure("LoadCharacteristics", game.LoadCharacteristics);

            bootTimings.Measure("LoadDreams", game.LoadDreams);

            // Body Related Loads
            bootTimings.Measure("LoadArmourTypes", game.LoadArmourTypes); // Should come before GameItemComponentProtos and LoadBodies

            bootTimings.Measure("LoadBodies", game.LoadBodies);
            // End Body Related Loads

            // World File Loads

            bootTimings.Measure("LoadClocks", game.LoadClocks); // Must come before calendars/celestials/listeners
            bootTimings.Measure("LoadCalendars", game.LoadCalendars);
			FoodClock = FoodAgeClock.Load(this);
            bootTimings.Measure("LoadCelestials", game.LoadCelestials);

            bootTimings.Measure("LoadHearingProfiles", game.LoadHearingProfiles); // must come before LoadWorld(), and after LoadClocks() / LoadCalendars()
            bootTimings.Measure("LoadRoomOverlayPackages", game.LoadRoomOverlayPackages);
            bootTimings.Measure("LoadCover", game.LoadCover); // Must come before LoadTerrains
            bootTimings.Measure("LoadTerrains", game.LoadTerrains);
            bootTimings.Measure("LoadNonCardinalExitTemplates", game.LoadNonCardinalExitTemplates);
            bootTimings.Measure("LoadSkyDescriptionTemplates", game.LoadSkyDescriptionTemplates);

            InitialiseTypes(); // Presume this needs to happen before LoadWorld but not sure
            Effect.InitialiseEffects(); // Should come before LoadWorld
            PrimeGameItems();
            bootTimings.Measure("LoadClimate", game.LoadClimate); // Should come before LoadWorld and after LoadCelestials

            bootTimings.Measure("LoadWorld", game.LoadWorld);
            // Needs to come after LoadCellOverlayPackages, LoadSkyDescriptionTemplates and LoadTerrains
            // End World File Loads

            bootTimings.Measure("LoadImprovementModels", game.LoadImprovementModels);
            bootTimings.Measure("LoadTraitDecorators", game.LoadTraitDecorators);
            bootTimings.Measure("LoadTraits", game.LoadTraits); // Depends on LoadImprovementModels and LoadTraitDecorators
			bootTimings.Measure("LoadNPCSkillPackages", game.LoadNPCSkillPackages); // Depends on LoadTraits and must precede LoadRaces
            bootTimings.Measure("LoadChecks", game.LoadChecks); // Depends on LoadTraits

            bootTimings.Measure("LoadSurgery", game.LoadSurgery); // Needs to come after LoadFutureProgs, LoadKnowledges and LoadTags, and LoadBodies

            bootTimings.Measure("LoadHeightWeightModels", game.LoadHeightWeightModels);
            bootTimings.Measure("LoadHealthStrategies", game.LoadHealthStrategies); // Depends on LoadTraits
            bootTimings.Measure("LoadCorpseModels", game.LoadCorpseModels); // Depends on LoadTerrains
            bootTimings.Measure("LoadButchering", game.LoadButchering); // Depends on LoadTags, LoadFutureProgs, LoadBodies
            bootTimings.Measure("LoadBloodtypes", game.LoadBloodtypes);
            bootTimings.Measure("LoadWeaponTypes", game.LoadWeaponTypes); // Should come before GameItemComponentProtos
            bootTimings.Measure("LoadRaces", game.LoadRaces); // Depends on LoadBloodtypes, LoadCorpseModels, LoadHealthStrategies, LoadTraits, LoadArmourTypes, LoadWeaponTypes, and LoadCharacterCombatSettings
            bootTimings.Measure("LoadBoards", game.LoadBoards); // Must come before GameItemComponentProtos
                               // Game Item Related Loads
            bootTimings.Measure("LoadWearProfiles", game.LoadWearProfiles); // Depends on LoadBodies
            bootTimings.Measure("LoadStackDecorators", game.LoadStackDecorators);

            bootTimings.Measure("LoadShieldTypes", game.LoadShieldTypes); // Should come before GameItemComponentProtos and after LoadArmourTypes and LoadTraits
            bootTimings.Measure("LoadGameItemComponentProtos", game.LoadGameItemComponentProtos); // Depends on LoadWearProfiles and LoadStackDecorators
            bootTimings.Measure("LoadGameItemGroups", game.LoadGameItemGroups); // Depends on LoadWorld
            bootTimings.Measure("LoadGameItemProtos", game.LoadGameItemProtos); // Depends on LoadHealthStrategies, LoadGameItemComponentProtos and LoadGameItemGroups
            bootTimings.Measure("LoadVehiclePrototypes", game.LoadVehiclePrototypes); // Depends on LoadGameItemProtos and Vehicle Exterior item components
			bootTimings.Measure("LoadVehicleRoutes", game.LoadVehicleRoutes); // Depends on world rooms/exits and vehicle access-point prototypes
            bootTimings.Measure("LoadGameItemSkins", game.LoadGameItemSkins);
            bootTimings.Measure("LoadOutfitTemplates", game.LoadOutfitTemplates);

            // End Game Item Related Loads

            bootTimings.Measure("LoadForagables", game.LoadForagables); // Depends on LoadGameItemProtos
			bootTimings.Measure("LoadLootTables", game.LoadLootTables); // Depends on item prototypes, materials, tags and characteristics

            bootTimings.Measure("LoadNameCultures", game.LoadNameCultures);
            bootTimings.Measure("LoadEthnicities", game.LoadEthnicities); // depends on LoadCharacteristics and LoadNameCultures
            bootTimings.Measure("LoadCultures", game.LoadCultures); // depends on LoadNameCultures

            bootTimings.Measure("LoadClans", game.LoadClans); // Needs to come after LoadCalendars, LoadFutureProgs, LoadCultures and LoadCurrencies

            bootTimings.Measure("LoadLanguageDifficultyModels", game.LoadLanguageDifficultyModels); // Languages need to come after traits
            bootTimings.Measure("LoadLanguages", game.LoadLanguages);
			bootTimings.Measure("LoadSignedLanguages", game.LoadSignedLanguages);
            bootTimings.Measure("LoadScripts", game.LoadScripts); // Must come after LoadLanguages

            bootTimings.Measure("LoadUnits", game.LoadUnits);
            bootTimings.Measure("LoadMagic", game.LoadMagic); // Needs to come before LoadMerits
            bootTimings.Measure("LoadTrapTemplates", game.LoadTrapTemplates); // Needs traits, magic and item prototypes, and must precede world-item effects
            bootTimings.Measure("LoadManualCombatCommands", game.LoadManualCombatCommands); // Needs weapon attacks, auxiliary actions, FutureProgs, and dynamic magic verbs loaded first
            bootTimings.Measure("LoadMerits", game.LoadMerits); // ToDO - where should this be loaded?
            bootTimings.Measure("LoadAIs", game.LoadAIs); // Needs to come after LoadFutureProgs and LoadBodies
            bootTimings.Measure("LoadDisfigurements", game.LoadDisfigurements);
            bootTimings.Measure("LoadRoles", game.LoadRoles);
            bootTimings.Measure("LoadNPCTemplates", game.LoadNPCTemplates); // Needs to come after LoadRoles, LoadAIs, LoadMerits and LoadHeightWeightModels
            bootTimings.Measure("LoadWritings", game.LoadWritings); // Needs to come after LoadScripts and before LoadWorldItems
            bootTimings.Measure("LoadDrawings", game.LoadDrawings); // Needs to come before LoadWorldItems
            bootTimings.Measure("LoadWritingCollections", game.LoadWritingCollections); // Needs writings and drawings, and must come before LoadWorldItems


            bootTimings.Measure("LoadProjects", game.LoadProjects); // Needs to come before LoadNPCs
            bootTimings.Measure("LoadAgriculture", game.LoadAgriculture); // Needs projects and world rooms loaded

            Character.Character.InitialiseCharacterClass(this);
            LightModel = PerceptionEngine.Light.LightModel.LoadLightModel(this);


            // Needs to come after LoadFutureprogs, LoadClans, LoadCurrencies, LoadMerits and LoadGameItemProtos
            bootTimings.Measure("LoadCrafts", game.LoadCrafts); // Needs to come after LoadFutureProgs and before LoadWorldItems
            bootTimings.Measure("LoadEconomy", game.LoadEconomy); // Should come before LoadWorldItems as late as possible
            bootTimings.Measure("LoadMarkets", game.LoadMarkets); // Should come after LoadEconomy as late as possible
            bootTimings.Measure("LoadLegal", game.LoadLegal); // Should come after LoadWorld, LoadEconomy and after LoadFutureProgs
            bootTimings.Measure("LoadJobs", game.LoadJobs); // Needs to come after LoadEconomy
			DatabaseRouteMotionPersistence.FreezeInterruptedCharacterMotions();
			DatabaseVehicleRouteMotionPersistence.FreezeInterruptedVehicleMotions();
            bootTimings.Measure("LoadWorldItems", game.LoadWorldItems); // Depends on LoadWorld and LoadGameItemProtos and LoadRaces
			InitialiseRoomTrapEffects(); // Needs trap templates and bound world items to be loaded
            SetCharacterMaterialisationBootPhase(CharacterMaterialisationBootPhase.Allowed);
            bootTimings.Measure("LoadNPCs", game.LoadNPCs); // Needs to come after InitialiseCharacterClass and LightModel loading
            bootTimings.Measure("LoadVehicles", game.LoadVehicles); // Needs world items and characters available for exterior/occupant recovery
            bootTimings.Measure("LoadVehicleHitchLinks", game.LoadVehicleHitchLinks); // Needs vehicles, world items and NPCs available for endpoint recovery
			bootTimings.Measure("LoadVehicleOperations", game.LoadVehicleOperations); // Needs routes, vehicles and hitch links before recovery/scheduling
            bootTimings.Measure("LoadMagicPortalTopology", game.LoadMagicPortalTopology); // Needs world items and rooms available before exit pathing preload
			ReconcileTransientExitTrapEffects(); // Needs every reboot-surviving transient exit source to be rebuilt
            FinalisePostCharacterLoadObjects();
            bootTimings.Measure("LoadFacilitySecurity", MudSharp.Economy.Employment.FacilitySecurity.For(this).Reload);
            bootTimings.Measure("LoadGroupAIs", game.LoadGroupAIs); // Needs to come after LoadNPCs
            bootTimings.Measure("PreloadCriticalExits", ExitManager.PreloadCriticalExits);
            (ExitManager as ExitManager)?.ReleaseBootCache(); // Needs to come after LoadGameItemProtos
            ReleasePrimedGameItems();
            bootTimings.Measure("LoadSocials", game.LoadSocials);
            bootTimings.Measure("LoadAutobuilderTemplates", game.LoadAutobuilderTemplates);
            bootTimings.Measure("LoadCharacterIntroTemplates", game.LoadCharacterIntroTemplates); // Needs to come after LoadFutureProgs
            bootTimings.Measure("LoadNewPlayerHints", game.LoadNewPlayerHints); // Needs to come after LoadFutureProgs
            bootTimings.Measure("LoadChargen", game.LoadChargen); // Needs to come after LoadFutureProgs and LoadRoles
            bootTimings.Measure("LoadTracks", game.LoadTracks);

			Economy.Civil.MortuaryDispatch.Attach(this);
			Economy.Civil.MunicipalService.Attach(this);
		Economy.Wages.WageService.Attach(this);
            bootTimings.Measure("LoadTemporalListeners", game.LoadTemporalListeners); // Should come after everything else is loaded
            bootTimings.Measure("LoadProgSchedules", game.LoadProgSchedules); // Should come after everything else is loaded
            bootTimings.Measure("LoadAIStorytellers", game.LoadAIStorytellers); // Should come after everything else is loaded

            SaveManager.MudBootingMode = false;

            // Rooms need to do a few things that have to happen outside the boot order. Todo - use reflection to solve problems like this
            ConsoleUtilities.WriteLine("#EFinalising Rooms...#0");
            var rooms = FMDB.Context.Rooms.Include(x => x.RoomsForagableYields).ToDictionary(x => x.Id);
            foreach (IRoom room in _rooms)
            {
                room.PostLoadTasks(rooms.GetValueOrDefault(room.Id));
				(room as Room)?.CompleteMagicLoad();
            }
			if (EnvironmentalMagic is MudSharp.Magic.Environment.EnvironmentalMagicCoordinator environment)
			{
				try { environment.Configure(MudSharp.Magic.Environment.EnvironmentalMagicOptions.FromGameworld(this)); }
				catch (Exception ex) when (ex is ArgumentException or FormatException or OverflowException)
				{
					SystemMessage($"Invalid environmental scheduler configuration; retaining safe default budgets: {ex.Message}", true);
				}
			}
			EnvironmentalMagic?.Initialise();

            ConsoleUtilities.WriteLine("#ADone Finalising Rooms.#0");
            ConsoleUtilities.WriteLine("#ELoading Statistics...#0");
            GameStatistics.LoadStatistics(game);
            ConsoleUtilities.WriteLine("#ADone Loading Statistics.#0");
            ConsoleUtilities.WriteLine("#ELoading Maintenance Mode...#0");
            StaticConfiguration maintenanceSetting = FMDB.Context.StaticConfigurations.Find("MaintenanceMode");
            if (maintenanceSetting == null || !maintenanceSetting.Definition.IsInteger())
            {
                MaintenanceMode = MaintenanceModeSetting.None;
            }
            else
            {
                _maintenanceMode = (MaintenanceModeSetting)int.Parse(maintenanceSetting.Definition);
            }

            ConsoleUtilities.WriteLine("#ADone Loading Maintenance Mode.#0");

            ConsoleUtilities.WriteLine("#ELoading Combat Messages...#0");
            CombatMessageManager = new CombatMessageManager(this);
            ConsoleUtilities.WriteLine("#ADone Loading Combat Messages.#0");
            // Setup Combat - todo - where should this live?
            Type pType = typeof(ICombat);
            foreach (
                Type type in GetAllTypes().Where(x => x.GetInterfaces().Contains(pType))
            )
            {
                MethodInfo method = type.GetMethod("SetupCombat", BindingFlags.Static | BindingFlags.Public);
                method?.Invoke(null, new object[] { this });
            }
            PreloadAccounts();
            PreloadCharacterNames();
            EnsureCoreHelpfiles();
#if DEBUG
            sqlwriter.Close();
#endif
        }


        ConsoleUtilities.WriteLine("\n\n#BDatabase connection closed.#0");
        ConsoleUtilities.WriteLine("#AFutureMUD constructed.#0");
        ConsoleUtilities.WriteLine("#C========================================#0");
        ConsoleUtilities.WriteLine("\n#EScheduling core system tasks...#0");
        ClockManager.Initialise();
        EconomyAnalytics.Initialise();
        ArenaLifecycleService.RebootRecovery();
		MudSharp.RPG.Performances.PerformanceService.For(this).Initialise();
        // Scheduler.AddSchedule(new RepeatingSchedule<Game>(this, this, fm => fm.SaveManager.Flush(), ScheduleType.System, new TimeSpan(0, 0, 10), "Main Save Loop"));
        //Scheduler.AddSchedule(new RepeatingSchedule<Game>(this, this, fm => new Monitoring.DuplicationMonitor(this).AuditCharacters(), ScheduleType.System, TimeSpan.FromHours(1)));
        Scheduler.AddSchedule(new RepeatingSchedule<IFuturemud>(this, this, fm =>
            {
                using (new FMDB())
                {
                    foreach (ICharacter ch in Characters)
                    {
                        ch.SaveMinutes(null);
                    }

                    FMDB.Context.SaveChanges();
                }
            },
            ScheduleType.System, new TimeSpan(0, 5, 0), "Main Character Minutes Loop"));
		var projectTicks = new ProjectTickDispatcher(this, TimeProvider.System);
		Scheduler.AddSchedule(new RepeatingSchedule<IFuturemud>(this, this, _ => projectTicks.Tick(),
			ScheduleType.System, TimeSpan.FromMinutes(GetStaticDouble("ProjectTickMinutes")),
            "Main ActiveProjects Tick"));
		Scheduler.AddSchedule(new RepeatingSchedule<IFuturemud>(this, this, fm => EcologyTicks.For(fm).TickFields(),
			ScheduleType.System, TimeSpan.FromMinutes(60), "Main Agriculture Tick"));
        Scheduler.AddSchedule(new RepeatingSchedule<IFuturemud>(this, this,
            fm => { fm.GameStatistics.DoPlayerActivitySnapshot(); }, ScheduleType.System, TimeSpan.FromMinutes(15),
            "Update Online Snapshot"));
        Scheduler.AddSchedule(new RepeatingSchedule<IFuturemud>(this, this, fm =>
        {
            foreach (INPCSpawner spawner in fm.NPCSpawners)
            {
                spawner.CheckSpawn();
            }
        }, ScheduleType.System, TimeSpan.FromMinutes(5), "Check NPC Spawners"));
        Scheduler.AddSchedule(new RepeatingSchedule<IFuturemud>(this, this,
            fm =>
            {
                foreach (Economy.Markets.Market market in fm.Markets.OfType<Economy.Markets.Market>())
                {
                    market.RefreshPricingCache();
                }

                foreach (IMarketPopulation population in fm.MarketPopulations)
                {
                    population.MarketPopulationHeartbeat();
                }
            }, ScheduleType.System, TimeSpan.FromMinutes(60),
            "Market Population Heartbeats"));
        Scheduler.AddSchedule(new RepeatingSchedule<IFuturemud>(this, this, Economy.Shops.Shop.DoAutopayShopTaxes, ScheduleType.System, TimeSpan.FromMinutes(60), "Shop Autopay Taxes"));
        Economy.Commerce.CommercialBoard.Load(this);
        Scheduler.AddSchedule(new RepeatingSchedule<IFuturemud>(this, this,
            fm =>
            {
                if (Economy.Commerce.CommercialBoard.Enabled(fm))
                    Economy.Commerce.CommercialBoard.For(fm).Tick();
                EmploymentOperationsDispatcher.For(fm).Tick();
            }, ScheduleType.System, TimeSpan.FromMinutes(1),
            "Employment Scheduled Rule Evaluation"));
        Chargen.SetupChargen(this);
		bootTimings.Measure("Refresh environmental exposure", () => MudSharp.Form.Material.EnvironmentalExposureService.For(this).Refresh());
		HeartbeatManager.FuzzyMinuteHeartbeat -= ReconcileSpellOwnedNpcDeaths;
		HeartbeatManager.FuzzyMinuteHeartbeat += ReconcileSpellOwnedNpcDeaths;
        CommodityGameItemComponentProto.CreateGlobalHeartbeatEvent();
        EffectScheduler.SetupEffectSaver();
        Scheduler.AddSchedule(new RepeatingSchedule<IFuturemud>(this, this, fm =>
        {
            CheckNewPlayerHints();
        }, ScheduleType.System, TimeSpan.FromMinutes(1), "Check New Player Hints"));
		if (ComputerExecutionService is ComputerExecutionService computerExecutionService)
		{
			computerExecutionService.LoadPersistedState();
		}
		if (MediaRecordingService is MediaRecordingService mediaRecordingService)
		{
			mediaRecordingService.RecoverInterruptedRecordings();
		}
		bootTimings.Measure("NPC boot-finished hooks", () =>
		{
			foreach (ICharacter npc in NPCs)
			{
				npc.HandleEvent(Events.EventType.NPCOnGameLoadFinished, npc);
			}
		});
		bootTimings.Measure("Room boot-finished hooks", () =>
		{
			foreach (var location in Rooms.ToArray())
			{
				location.HandleEvent(Events.EventType.LocationOnGameLoadFinished, location);
			}
		});
        bootTimings.Measure("Deferred interior population", () => RoomTemplateInstance.CompleteBootPopulation(this));
		bootTimings.Measure("Reconcile spell-owned NPC deaths", ReconcileSpellOwnedNpcDeaths);
		bootTimings.Measure("Persist startup changes", SaveManager.Flush);
		InfluenceRuntime = new MudSharp.RPG.Influences.InfluenceService(this);
		bootTimings.Measure("Initialise influence scales", InfluenceRuntime.Initialise);

        DiscordConnection = new DiscordConnection(this);
        if (GetStaticBool("UseDiscordBot"))
        {
            ConsoleUtilities.WriteLine("\n#EAttempting to connect to Discord Server...#0");
            ConsoleUtilities.WriteLine(DiscordConnection.OpenTcpConnection()
                ? "#ASuccessfully connected to the Discord Server.#0"
                : "#9Was unable to connect to the Discord Server.#0");
        }

        sw.Stop();
        GameStatistics.LastStartupSpan = sw.Elapsed;
        ConsoleUtilities.WriteLine($"Total Boot Time: #2{sw.Elapsed}#0");
        bootTimings.LoaderComplete();

        // Boot-finished hooks can populate a large world. Begin the live heartbeat
        // after those callbacks so their runtime is not replayed as overdue ticks.
        HeartbeatManager.FuzzyFiveMinuteHeartbeat += () => EmploymentHiringPass.For(this).Run(this);
		FoodClock.Checkpoint();
		HeartbeatManager.FuzzyMinuteHeartbeat += FoodClock.Checkpoint;
		HeartbeatManager.FuzzyFiveMinuteHeartbeat += () => MudSharp.Economy.Shops.Shop.ReviewPerishables(this);
		HeartbeatManager.FuzzyMinuteHeartbeat += () => MudSharp.GameItems.Cards.GamingWork.Expire(this);
		HeartbeatManager.FuzzyFiveSecondHeartbeat += () => NpcAbsences.For(this).Run(this);
		ServerMaintenance = ServerMaintenanceService.Start(this);
		_ambientEchoes ??= new AmbientEchoService(this, TimeProvider.System, Random.Shared);
		_ambientEchoes.Reload();
        HeartbeatManager.StartHeartbeatTick();
        ConsoleUtilities.WriteLine("\n#ECreating listening server thread...#0");
    }

	private void InitialiseRoomTrapEffects()
	{
		ConsoleUtilities.WriteLine("#EInitialising Room Traps...#0");
		var traps = _rooms
			.SelectMany(x => x.EffectsOfType<TrapEffect>())
			.ToList();
		foreach (var trap in traps)
		{
			trap.InitialiseAfterWorldItems();
		}

		ConsoleUtilities.WriteLine("Initialised #2{0:N0}#0 room {1}.", traps.Count,
			traps.Count == 1 ? "trap" : "traps");
	}

	private void ReconcileTransientExitTrapEffects()
	{
		ConsoleUtilities.WriteLine("#EReconciling Transient Exit Traps...#0");
		var traps = _rooms
			.SelectMany(x => x.EffectsOfType<TrapEffect>())
			.Where(x => x.BoundTransientExitKey is not null || x.BoundExitId < 0)
			.ToList();
		var retained = traps.Count(x => x.ReconcileTransientExitBinding());
		ConsoleUtilities.WriteLine("Retained #2{0:N0}#0 and removed #2{1:N0}#0 transient exit {2}.", retained,
			traps.Count - retained, traps.Count == 1 ? "trap" : "traps");
	}

    private void EnsureCoreHelpfiles()
    {
        if (Helpfiles.Any(x => x.Name == "Communication"))
        {
            return;
        }

        Models.Helpfile dbhelp = new()
        {
            Name = "Communication",
            Category = "Communication",
            Subcategory = "General",
            PublicText = @"There are several in-character communication commands that you can use in this game. There are two important things to know about each command - the volume at which it will cause your character to speak, and whether it is a targeted or non-targeted command. You will always use the language and accent set by the #3speak#0 command.

The twelve principle in-character communication commands are (in ascending order of loudness and with non-targeted / targeted versions shown)

#3whisper#0 / #3whisperto#0
#3talk#0 / #3talkto#0
#3say#0 / #3tell#0
#3loudsay#0 / #3loudtell#0
#3yell#0 / #3yellat#0
#3shout#0 / #3shoutat#0

There is also #3sing#0 / #3singto#0 outside of this hierarchy.

Each of the commands follows the same syntax, with say/tell used as an example:

#0say <message>#0
#3tell <target> <message>#0

In addition, you may also include a short emote in your communication commands that clarifies some action that you are taking as you speak, which is done with the following syntax:

#3tell <target> (<emote>) <message>#0
e.g #3whisperto tall.man (with a conspiratorial glance towards ~short.bald) I suspect that baldy is going to try and make a move for the throne.#0

The targeted versions of the command can be used to target either people or objects, so for instance you may talk directly to an individual, or you could whisper the name of someone you are about to kill to your dagger.

Finally, the yell and shout level of volume is so loud, that it can be heard in nearby rooms (albeit at a lesser volume there).

For information on the syntax to use in emotes (such as those included in brackets after your communication command), see #3help emote#0.".SubstituteANSIColour(),
            LastEditedBy = "System",
            LastEditedDate = DateTime.UtcNow,
            Keywords = "Communication",
            TagLine = "Information about communication commands"
        };
        FMDB.Context.Helpfiles.Add(dbhelp);
        FMDB.Context.SaveChanges();
        _helpfiles.Add(new Helpfile(dbhelp, this));
    }

    void IFuturemudLoader.LoadNewPlayerHints()
    {
        ConsoleUtilities.WriteLine("\nLoading #5New Player Hints#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif

        List<Models.NewPlayerHint> hints = FMDB.Context.NewPlayerHints
            .AsNoTracking()
            .ToList();
        foreach (Models.NewPlayerHint hint in hints)
        {
            _newPlayerHints.Add(new RPG.Hints.NewPlayerHint(hint, this));
        }

#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = _newPlayerHints.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Hint" : "Hints");

    }

    void IFuturemudLoader.LoadAIStorytellers()
    {
        ConsoleUtilities.WriteLine("\nLoading #5AI Storyteller Reference Documents#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif

        List<Models.AIStorytellerReferenceDocument> referenceDocuments = FMDB.Context.AIStorytellerReferenceDocuments
            .AsNoTracking()
            .ToList();
        foreach (Models.AIStorytellerReferenceDocument item in referenceDocuments)
        {
            _aiStorytellerReferenceDocuments.Add(
                new MudSharp.RPG.AIStorytellers.AIStorytellerReferenceDocument(item, this));
        }

#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int referenceCount = _aiStorytellerReferenceDocuments.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 AI Storyteller Reference {1}.", referenceCount,
            referenceCount == 1 ? "Document" : "Documents");

        ConsoleUtilities.WriteLine("\nLoading #5AI Storytellers#0...");
#if DEBUG
        sw.Restart();
#endif

        List<Models.AIStoryteller> storytellers = FMDB.Context.AIStorytellers
            .AsNoTracking()
            .ToList();
        foreach (Models.AIStoryteller item in storytellers)
        {
            _aiStorytellers.Add(new MudSharp.RPG.AIStorytellers.AIStoryteller(item, this));
        }

        List<Models.AIStorytellerSituation> situations = FMDB.Context.AIStorytellerSituations
            .AsNoTracking()
            .ToList();
        foreach (Models.AIStorytellerSituation item in situations)
        {
            RPG.AIStorytellers.AIStoryteller storyteller = _aiStorytellers.Get(item.AIStorytellerId) as MudSharp.RPG.AIStorytellers.AIStoryteller;
            if (storyteller is null)
            {
                continue;
            }

            RPG.AIStorytellers.AIStorytellerSituation situation = new(item, storyteller);
            storyteller.RegisterLoadedSituation(situation);
        }

        List<Models.AIStorytellerCharacterMemory> memories = FMDB.Context.AIStorytellerCharacterMemories
            .AsNoTracking()
            .ToList();
        foreach (Models.AIStorytellerCharacterMemory item in memories)
        {
            RPG.AIStorytellers.AIStoryteller storyteller = _aiStorytellers.Get(item.AIStorytellerId) as MudSharp.RPG.AIStorytellers.AIStoryteller;
            if (storyteller is null)
            {
                continue;
            }

            RPG.AIStorytellers.AIStorytellerCharacterMemory memory = new(item, storyteller);
            if (memory.Character is null)
            {
                continue;
            }

            storyteller.RegisterLoadedMemory(memory);
        }

        foreach (RPG.AIStorytellers.AIStoryteller storyteller in _aiStorytellers.OfType<MudSharp.RPG.AIStorytellers.AIStoryteller>())
        {
            storyteller.SubscribeEvents();
        }

#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int storytellerCount = _aiStorytellers.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 AI Storyteller{1}.", storytellerCount,
            storytellerCount == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadTracks()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Tracks#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Track> tracks = FMDB.Context.Tracks
                              .AsNoTracking()
                              .ToList();
        foreach (Models.Track item in tracks)
        {
            _tracks.Add(new Track(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = _tracks.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Track" : "Tracks");

        ConsoleUtilities.WriteLine("\n#EInitialising Tracks...#0");
        IReadOnlyCollectionDictionary<IRoom, ITrack> trackDictionary = _tracks.AsEnumerable().Select(x => (x.Room, x)).ToCollectionDictionary().AsReadOnlyCollectionDictionary();
        foreach (IRoom room in _rooms)
        {
            room.InitialiseTracks(trackDictionary);
        }
        ConsoleUtilities.WriteLine("#ADone.#0");
    }

    void IFuturemudLoader.LoadMarkets()
    {
        #region Categories
        ConsoleUtilities.WriteLine("\nLoading #5Market Categories#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif

        List<MarketCategory> categories = FMDB.Context.MarketCategories
                        .AsNoTracking()
                        .ToList();
        foreach (MarketCategory item in categories)
        {
            _marketCategories.Add(new Economy.Markets.MarketCategory(this, item));
        }

        foreach (var category in _marketCategories.OfType<Economy.Markets.MarketCategory>())
        {
            category.ResolveCombinationComponents();
        }

#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = _marketCategories.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Category" : "Categories");
        #endregion

        #region Influence Templates
        ConsoleUtilities.WriteLine("\nLoading #5Market Influence Templates#0...");
#if DEBUG
        sw.Restart();
#endif
        List<MarketInfluenceTemplate> templates = FMDB.Context.MarketInfluenceTemplates.AsNoTracking().ToList();
        foreach (MarketInfluenceTemplate item in templates)
        {
            _marketInfluenceTemplates.Add(new Economy.Markets.MarketInfluenceTemplate(this, item));
        }


#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = _marketInfluenceTemplates.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Template" : "Templates");
        #endregion

        #region Markets
        ConsoleUtilities.WriteLine("\nLoading #5Markets#0...");
#if DEBUG
        sw.Restart();
#endif
        List<Market> markets = FMDB.Context.Markets
                          .Include(x => x.MarketCategories)
                          .Include(x => x.Influences)
                          .AsNoTracking().ToList();
        foreach (Market item in markets)
        {
            _markets.Add(new Economy.Markets.Market(this, item));
        }


#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = _markets.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Market" : "Markets");
        #endregion

        #region Market Populations
        ConsoleUtilities.WriteLine("\nLoading #5Market Populations#0...");
#if DEBUG
        sw.Restart();
#endif
        List<MarketPopulation> populations = FMDB.Context.MarketPopulations
                              .AsNoTracking()
                              .ToList();
        foreach (MarketPopulation item in populations)
        {
            _marketPopulations.Add(new Economy.Markets.MarketPopulation(this, item));
        }
        foreach (var template in _marketInfluenceTemplates.OfType<Economy.Markets.MarketInfluenceTemplate>())
        {
            template.ResolvePopulationImpacts();
        }

        foreach (var influence in _marketInfluences.OfType<Economy.Markets.MarketInfluence>())
        {
            influence.ResolvePopulationImpacts();
        }

        // Income impacts refer to populations and can only be resolved after all of them exist.
        foreach (var population in _marketPopulations.OfType<Economy.Markets.MarketPopulation>())
        {
            population.RefreshStressPreview();
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = _marketPopulations.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Market Population" : "Market Populations");

        #endregion

        #region Shoppers
        ShopperBase.RegisterShopperTypes();
        ConsoleUtilities.WriteLine("\nLoading #5Shoppers#0...");
#if DEBUG
        sw.Restart();
#endif
        List<Shopper> shoppers = FMDB.Context.Shoppers
                              .AsNoTracking()
                              .ToList();
        foreach (Shopper item in shoppers)
        {
            _shoppers.Add(Economy.Shoppers.ShopperBase.LoadShopper(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = _shoppers.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Shopper" : "Shoppers");

        #endregion

    }

    void IFuturemudLoader.LoadLegal()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Legal System#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<MudSharp.Models.LegalAuthority> authorities = FMDB.Context.LegalAuthorities
                              .Include(x => x.Laws)
                              .ThenInclude(x => x.Crimes)
                              .Include(x => x.Laws)
                              .ThenInclude(x => x.LawsOffenderClasses)
                              .Include(x => x.Laws)
                              .ThenInclude(x => x.LawsVictimClasses)
                              .Include(x => x.LegalClasses)
                              .Include(x => x.EnforcementAuthorities)
                              .ThenInclude(x => x.EnforcementAuthoritiesParentAuthoritiesChild)
                              .Include(x => x.EnforcementAuthorities)
                              .ThenInclude(x => x.EnforcementAuthoritiesAccusableClasses)
                              .Include(x => x.EnforcementAuthorities)
                              .ThenInclude(x => x.EnforcementAuthoritiesArrestableLegalClasses)
                              .Include(x => x.LegalAuthoritiesZones)
                              .Include(x => x.PatrolRoutes)
                              .ThenInclude(x => x.PatrolRouteNodes)
                              .Include(x => x.PatrolRoutes)
                              .ThenInclude(x => x.PatrolRouteNumbers)
                              .Include(x => x.PatrolRoutes)
                              .ThenInclude(x => x.TimesOfDay)
                              .Include(x => x.Patrols)
                              .ThenInclude(x => x.PatrolMembers)
                              .Include(x => x.LegalAuthorityRooms)
                              .Include(x => x.LegalAuthorityJailRooms)
                              .Include(x => x.Fines)
                              .Include(x => x.CorpseRecoveryReports)
                              .AsSplitQuery()
                              .AsNoTracking()
                              .ToList();
        foreach (Models.LegalAuthority item in authorities)
        {
            _legalAuthorities.Add(new RPG.Law.LegalAuthority(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = _legalAuthorities.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Legal Authority" : "Legal Authorities");

#if DEBUG
        sw.Restart();
#endif
        List<MudSharp.Models.WitnessProfile> profiles = FMDB.Context.WitnessProfiles
                           .Include(x => x.WitnessProfilesCooperatingAuthorities)
                           .Include(x => x.WitnessProfilesIgnoredCriminalClasses)
                           .ThenInclude(x => x.LegalClass)
                           .Include(x => x.WitnessProfilesIgnoredVictimClasses)
                           .ThenInclude(x => x.LegalClass)
                           .AsNoTracking().ToList();
        foreach (Models.WitnessProfile item in profiles)
        {
            _witnessProfiles.Add(new RPG.Law.WitnessProfile(item, this));
        }

#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = _witnessProfiles.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Witness Profile" : "Witness Profiles");
    }

    void IFuturemudLoader.LoadGrids()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Grids#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Grid> grids = FMDB.Context.Grids.AsNoTracking().ToList();
        foreach (Grid grid in grids)
        {
            _grids.Add(GridFactory.LoadGrid(grid, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = grids.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Grid" : "Grids");
    }

    void IFuturemudLoader.LoadDisfigurements()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Disfigurement Templates#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.DisfigurementTemplate> templates = FMDB.Context.DisfigurementTemplates.Include(x => x.EditableItem).AsNoTracking().ToList();
        foreach (Models.DisfigurementTemplate template in templates)
        {
            IDisfigurementTemplate loaded = DisfigurementFactory.LoadTemplate(template, this);
            if (loaded is not null)
            {
                _disfigurementTemplates.Add(loaded);
            }
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = templates.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Disfigurement Template" : "Disfigurement Templates");
    }

    void IFuturemudLoader.LoadEconomy()
    {
        Economy.Civil.CivilRegistry.Load(this);
        Economy.Lending.LoanService.LoadPortfolio(this);
        ConsoleUtilities.WriteLine("\nLoading #5Economic Zones#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<MudSharp.Models.EconomicZone> zones = FMDB.Context.EconomicZones
                        .Include(x => x.FinancialPeriods)
                        .Include(x => x.ShopFinancialPeriodResults)
                        .Include(x => x.EconomicZoneRevenues)
                        .Include(x => x.EconomicZoneShopTaxes)
                        .Include(x => x.EconomicZoneTaxes)
                        .Include(x => x.ConveyancingLocations)
                        .Include(x => x.JobFindingLocations)
                        .Include(x => x.ProbateLocations)
                        .AsSplitQuery()
                        .AsNoTracking()
                        .ToList();
        foreach (Models.EconomicZone zone in zones)
        {
            _economicZones.Add(new MudSharp.Economy.EconomicZone(zone, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = zones.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Economic Zone" : "Economic Zones");

        ConsoleUtilities.WriteLine("\nLoading #5Banks#0...");
#if DEBUG
        sw.Restart();
#endif
        List<Bank> banks = FMDB.Context.Banks
                        .Include(x => x.BankAccountTypes)
                        .Include(x => x.BankAccounts)
                        .Include(x => x.BankCurrencyReserves)
                        .Include(x => x.BankExchangeRates)
                        .Include(x => x.BankBranches)
                        .Include(x => x.BankManagers)
                        .AsNoTracking()
                        .ToList();
        foreach (Bank bank in banks)
        {
            _banks.Add(new Economy.Banking.Bank(bank, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = banks.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Bank" : "Banks");

        ConsoleUtilities.WriteLine("\nLoading #5Combat Arenas#0...");
#if DEBUG
        sw.Restart();
#endif
        List<Arena> combatArenas = FMDB.Context.Arenas
                                     .Include(x => x.ArenaManagers)
                                     .Include(x => x.ArenaRooms)
                                     .Include(x => x.ArenaCombatantClasses)
                                     .Include(x => x.ArenaEventTypes)
                                     .ThenInclude(x => x.ArenaEventTypeSides)
                                     .ThenInclude(x => x.ArenaEventTypeSideAllowedClasses)
                                     .Include(x => x.ArenaEvents)
                                     .ThenInclude(x => x.ArenaSignups)
                                     .Include(x => x.ArenaEvents)
                                     .ThenInclude(x => x.ArenaReservations)
                                     .AsSplitQuery()
                                     .AsNoTracking()
                                     .ToList();
        foreach (Arena arena in combatArenas)
        {
            _combatArenas.Add(new CombatArena(arena, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = combatArenas.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count,
            count == 1 ? "Combat Arena" : "Combat Arenas");

        ConsoleUtilities.WriteLine("\nLoading #5Properties#0...");
#if DEBUG
        sw.Restart();
#endif
        List<Property> properties = FMDB.Context.Properties
                             .Include(x => x.PropertyLocations)
                             .Include(x => x.LeaseOrders)
                             .Include(x => x.SaleOrder)
                             .Include(x => x.PropertyLeases)
                             .Include(x => x.PropertyOwners)
                             .Include(x => x.PropertyKeys)
                             .Include(x => x.LeaseOrder)
                             .Include(x => x.Hotel)
                             .ThenInclude(x => x.Rooms)
                             .ThenInclude(x => x.Keys)
                             .Include(x => x.Hotel)
                             .ThenInclude(x => x.Rooms)
                             .ThenInclude(x => x.Furnishings)
                             .Include(x => x.Hotel)
                             .ThenInclude(x => x.Rooms)
                             .ThenInclude(x => x.ActiveRental)
                             .Include(x => x.Hotel)
                             .ThenInclude(x => x.LostProperties)
                             .Include(x => x.Hotel)
                             .ThenInclude(x => x.PatronBalances)
                             .Include(x => x.Hotel)
                             .ThenInclude(x => x.BannedPatrons)
                             .AsSplitQuery()
                             .AsNoTracking()
                             .ToList();
        foreach (Property property in properties)
        {
            _properties.Add(new Economy.Property.Property(property, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = properties.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Property" : "Properties");

        ConsoleUtilities.WriteLine("\nLoading #5Auction Houses#0...");
#if DEBUG
        sw.Restart();
#endif
		if (!FMDB.WritesAreSuppressed)
			Economy.Auctions.AuctionHouse.StampLegacyResults(FMDB.Context, DateTime.UtcNow);
        List<Models.AuctionHouse> auctionhouses = FMDB.Context.AuctionHouses
								.Include(x => x.EstateEvidence)
								.AsSplitQuery()
                                .AsNoTracking()
                                .ToList();
        foreach (Models.AuctionHouse auctionhouse in auctionhouses)
        {
            _auctionHouses.Add(new Economy.Auctions.AuctionHouse(auctionhouse, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = auctionhouses.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Auction House" : "Auction Houses");

        ConsoleUtilities.WriteLine("\nLoading #5Shops#0...");
#if DEBUG
        sw.Restart();
#endif
        List<Shop> shops = FMDB.Context.Shops
                        .Include(x => x.Merchandises)
                        .Include(x => x.ShopTransactionRecords)
                        .Include(x => x.ShopsTills)
						.Include(x => x.DisplayContainers)
                        .Include(x => x.ShopsStoreroomRooms)
                        .Include(x => x.LineOfCreditAccounts)
                        .ThenInclude(x => x.AccountUsers)
                        .Include(x => x.Restaurant)
                        .ThenInclude(x => x.Rooms)
                        .Include(x => x.Restaurant)
                        .ThenInclude(x => x.Tables)
                        .Include(x => x.Restaurant)
                        .ThenInclude(x => x.MenuItems)
                        .Include(x => x.Restaurant)
                        .ThenInclude(x => x.TableSessions)
                        .ThenInclude(x => x.Participants)
                        .Include(x => x.Restaurant)
                        .ThenInclude(x => x.Orders)
                        .ThenInclude(x => x.Payments)
                        .Include(x => x.Restaurant)
                        .ThenInclude(x => x.Orders)
                        .ThenInclude(x => x.ProducedItems)
                        .AsSplitQuery()
                        .AsNoTracking()
                        .ToList();
		var shopsWithTasks = EmploymentPersistenceStore.ShopIdsWithUnfinishedTasks(FMDB.Context);
		var shopsWithPriceGoals = EmploymentPersistenceStore.ShopIdsWithPriceGoals(FMDB.Context);
		foreach (Shop shop in shops)
		{
			_shops.Add(Economy.Shops.Shop.LoadShop(shop, this, shopsWithTasks.Contains(shop.Id),
				shopsWithPriceGoals.Contains(shop.Id)));
		}
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = shops.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Shop" : "Shops");

        ConsoleUtilities.WriteLine("\nLoading #5Stables#0...");
#if DEBUG
        sw.Restart();
#endif
        List<Models.Stable> stables = FMDB.Context.Stables
                        .Include(x => x.Stays)
                        .ThenInclude(x => x.LedgerEntries)
                        .Include(x => x.StableAccounts)
                        .ThenInclude(x => x.AccountUsers)
                        .AsSplitQuery()
                        .AsNoTracking()
                        .ToList();
        foreach (Models.Stable stable in stables)
        {
            _stables.Add(new Economy.Stables.Stable(stable, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = stables.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Stable" : "Stables");

        ConsoleUtilities.WriteLine("\nLoading #5Hospitals#0...");
#if DEBUG
        sw.Restart();
#endif
        List<Models.Hospital> hospitals = FMDB.Context.Hospitals
                        .Include(x => x.Locations)
                        .Include(x => x.Services)
                        .Include(x => x.PatientDebtAccounts)
                        .Include(x => x.BloodStockPolicies)
                        .Include(x => x.ServiceRequests)
                        .AsSplitQuery()
                        .AsNoTracking()
                        .ToList();
        foreach (Models.Hospital hospital in hospitals)
        {
            _hospitals.Add(new MudSharp.Economy.Hospitals.Hospital(hospital, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = hospitals.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Hospital" : "Hospitals");
        ConsoleUtilities.WriteLine("\nLoading #5Estates#0...");
#if DEBUG
        sw.Restart();
#endif
        List<Estate> estates = FMDB.Context.Estates
            .Include(x => x.EstateAssets)
            .Include(x => x.EstateClaims)
            .Include(x => x.EstatePayouts)
            .AsSplitQuery()
            .AsNoTracking()
            .ToList();
        foreach (Estate estate in estates)
        {
            _estates.Add(new Economy.Estates.Estate(estate, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = estates.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Estate" : "Estates");
    }


    void IFuturemudLoader.LoadClimate()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Seasons#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Season> seasons = FMDB.Context.Seasons.AsNoTracking().ToList();
        foreach (Season season in seasons)
        {
            _seasons.Add(new Climate.Season(season, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = _seasons.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Season" : "Seasons");

        ConsoleUtilities.WriteLine("\nLoading #5Weather Events#0...");
#if DEBUG
        sw = new Stopwatch();
        sw.Start();
#endif
        List<WeatherEvent> weatherevents = FMDB.Context.WeatherEvents.AsNoTracking().ToList();
        foreach (WeatherEvent weatherevent in weatherevents)
        {
            _weatherEvents.Add(Climate.WeatherEventFactory.LoadWeatherEvent(weatherevent, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = _weatherEvents.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Weather Event" : "Weather Events");

        ConsoleUtilities.WriteLine("\nLoading #5Climate Models#0...");
#if DEBUG
        sw = new Stopwatch();
        sw.Start();
#endif
        List<ClimateModel> models = FMDB.Context.ClimateModels
            .Include(x => x.ClimateModelSeasons)
            .ThenInclude(x => x.SeasonEvents)
            .AsSplitQuery()
            .AsNoTracking()
            .ToList();
        foreach (ClimateModel model in models)
        {
            _climateModels.Add(Climate.ClimateModelFactory.LoadClimateModel(model, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = _climateModels.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Climate Model" : "Climate Models");

        ConsoleUtilities.WriteLine("\nLoading #5Regional Climates#0...");
#if DEBUG
        sw = new Stopwatch();
        sw.Start();
#endif
        List<RegionalClimate> regionals = FMDB.Context.RegionalClimates
                            .Include(x => x.RegionalClimatesSeasons)
                            .AsNoTracking().ToList();
        foreach (RegionalClimate regional in regionals)
        {
            _regionalClimates.Add(new Climate.RegionalClimate(regional, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = regionals.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Regional Climate" : "Regional Climates");

        ConsoleUtilities.WriteLine("\nLoading #5Weather Controllers#0...");
#if DEBUG
        sw = new Stopwatch();
        sw.Start();
#endif
        List<WeatherController> controllers = FMDB.Context.WeatherControllers
                              .AsNoTracking().ToList();
        foreach (WeatherController controller in controllers)
        {
            _weatherControllers.Add(new Climate.WeatherController(controller, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = controllers.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Weather Controller" : "Weather Controllers");
    }


    void IFuturemudLoader.LoadMagic()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Magic Schools#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<MagicSchool> schools = FMDB.Context.MagicSchools.AsNoTracking().ToList();
        foreach (MagicSchool school in schools)
        {
            _magicSchools.Add(new Magic.MagicSchool(school, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = schools.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "School" : "Schools");

        ConsoleUtilities.WriteLine("\nLoading #5Magic Resources#0...");
#if DEBUG
        sw = new Stopwatch();
        sw.Start();
#endif
        List<MagicResource> resources = FMDB.Context.MagicResources.AsNoTracking().ToList();
        foreach (MagicResource resource in resources)
        {
            _magicResources.Add(BaseMagicResource.LoadResource(resource, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = resources.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Resource" : "Resources");

        ConsoleUtilities.WriteLine("\nLoading #5Magic Resource Generators#0...");
#if DEBUG
        sw = new Stopwatch();
        sw.Start();
#endif
        List<MagicGenerator> generators = FMDB.Context.MagicGenerators.AsNoTracking().ToList();
        foreach (MagicGenerator generator in generators)
        {
            _magicResourceRegenerators.Add(BaseMagicResourceGenerator.LoadFromDatabase(generator, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = generators.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Generator" : "Generators");

        ConsoleUtilities.WriteLine("\nLoading #5Magic Powers#0...");
#if DEBUG
        sw = new Stopwatch();
        sw.Start();
#endif
        List<MagicPower> powers = FMDB.Context.MagicPowers.AsNoTracking().ToList();
        foreach (MagicPower power in powers)
        {
            _magicPowers.Add(MagicPowerFactory.LoadPower(power, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");

#endif
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}", count, count == 1 ? "Magic Power" : "Magic Powers");

        ConsoleUtilities.WriteLine("\nLoading #5Magic Spells#0...");
#if DEBUG
        sw = new Stopwatch();
        sw.Start();
#endif
        List<MagicSpell> spells = FMDB.Context.MagicSpells.AsNoTracking().ToList();
        foreach (MagicSpell spell in spells)
        {
            _magicSpells.Add(new Magic.MagicSpell(spell, this));
        }
        foreach (var substance in FMDB.Context.MagicalSubstances.AsNoTracking().ToList())
        {
            _magicalSubstances.Add(new Magic.MagicalSubstance(substance, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = spells.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Spell" : "Spells");

        ConsoleUtilities.WriteLine("\nLoading #5Magic Capabilities#0...");
#if DEBUG
        sw = new Stopwatch();
        sw.Start();
#endif
        List<MagicCapability> capabilities =
            FMDB.Context.MagicCapabilities
                .AsNoTracking().ToList();
        foreach (MagicCapability capability in capabilities)
        {
            _magicCapabilities.Add(Magic.Capabilities.MagicCapabilityFactory.LoadCapability(capability, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = capabilities.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Capability" : "Capabilities");


        foreach (string verb in _magicSchools.Select(x => x.SchoolVerb).Distinct())
        {
            MagicModule.EnsureMagicSchoolVerbRegistered(verb);
        }
    }

    void IFuturemudLoader.LoadManualCombatCommands()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Manual Combat Commands#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.ManualCombatCommand> commands = FMDB.Context.ManualCombatCommands
            .AsNoTracking()
            .ToList();
        foreach (Models.ManualCombatCommand item in commands)
        {
            _manualCombatCommands.Add(new Combat.ManualCombatCommand(item, this));
        }

        ManualCombatCommandRegistry.Rebuild(this);
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = commands.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count,
            count == 1 ? "Manual Combat Command" : "Manual Combat Commands");
    }

    void IFuturemudLoader.LoadChargenAdvices()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Chargen Advices#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.ChargenAdvice> advices = FMDB.Context.ChargenAdvices.AsNoTracking().ToList();
        foreach (Models.ChargenAdvice item in advices)
        {
            _chargenAdvices.Add(new CharacterCreation.ChargenAdvice(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = advices.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Advice" : "Advices");
    }

    void IFuturemudLoader.LoadCharacterIntroTemplates()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Character Intro Templates#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.CharacterIntroTemplate> templates = FMDB.Context.CharacterIntroTemplates
                            .AsNoTracking().ToList();
        foreach (Models.CharacterIntroTemplate item in templates)
        {
            _characterIntroTemplates.Add(new CharacterCreation.CharacterIntroTemplate(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = templates.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Template" : "Templates");
    }

    void IFuturemudLoader.LoadBloodtypes()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Bloodtype Antigens#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<BloodtypeAntigen> antigens = FMDB.Context.BloodtypeAntigens.AsNoTracking().ToList();
        foreach (BloodtypeAntigen item in antigens)
        {
            _bloodtypeAntigens.Add(new Health.Bloodtypes.BloodtypeAntigen(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = antigens.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Antigen" : "Antigens");
        ConsoleUtilities.WriteLine("\n\nLoading #5Bloodtypes#0...");
#if DEBUG
        sw.Restart();
#endif
        List<Bloodtype> bloodtypes = FMDB.Context.Bloodtypes
                             .Include(x => x.BloodtypesBloodtypeAntigens)
                             .AsNoTracking().ToList();
        foreach (Bloodtype item in bloodtypes)
        {
            _bloodtypes.Add(new Health.Bloodtypes.Bloodtype(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = bloodtypes.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Bloodtype" : "Bloodtypes");

        ConsoleUtilities.WriteLine("\n\nLoading #5Blood Models#0...");
#if DEBUG
        sw.Restart();
#endif
        List<BloodModel> bloodModels = FMDB.Context.BloodModels
                              .Include(x => x.BloodModelsBloodtypes)
                              .AsNoTracking().ToList();
        foreach (BloodModel item in bloodModels)
        {
            _bloodModels.Add(new Health.Bloodtypes.BloodModel(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = bloodModels.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Blood Model" : "Blood Models");

        ConsoleUtilities.WriteLine("\n\nLoading #5Population Blood Models#0...");
#if DEBUG
        sw.Restart();
#endif
        List<PopulationBloodModel> popBloodModels = FMDB.Context.PopulationBloodModels
                                 .Include(x => x.PopulationBloodModelsBloodtypes)
                                 .AsNoTracking().ToList();
        foreach (PopulationBloodModel item in popBloodModels)
        {
            _populationBloodModels.Add(new Health.Bloodtypes.PopulationBloodModel(item, this));
        }

#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = antigens.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count,
            count == 1 ? "Population Blood Model" : "Population Blood Models");
    }

    void IFuturemudLoader.LoadAutobuilderTemplates()
    {
        ConsoleUtilities.WriteLine("\n#ELoading Autobuilder Templates...#0");
        Construction.Autobuilder.AutobuilderFactory.InitialiseAutobuilders();
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        ConsoleUtilities.WriteLine("\nLoading #5Room Templates...#0");
        List<AutobuilderRoomTemplate> roomTemplates = FMDB.Context.AutobuilderRoomTemplates.AsNoTracking().ToList();
        foreach (AutobuilderRoomTemplate item in roomTemplates)
        {
            _autobuilderRooms.Add(Construction.Autobuilder.AutobuilderFactory.LoadRoom(item, this));
        }

        int count = _autobuilderRooms.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Room Template" : "Room Templates");

        ConsoleUtilities.WriteLine("\nLoading #5Area Templates...#0");
        List<AutobuilderAreaTemplate> areaTemplates = FMDB.Context.AutobuilderAreaTemplates.AsNoTracking().ToList();
        foreach (AutobuilderAreaTemplate item in areaTemplates)
        {
            try
            {
                _autobuilderAreas.Add(Construction.Autobuilder.AutobuilderFactory.LoadArea(item, this));
            }
            catch (UnsupportedAutobuilderFeatureException exception)
            {
                ConsoleUtilities.WriteLine("#1Skipped a saved area template. Its XML is unchanged. {0}#0", exception.Message);
            }
        }

        count = _autobuilderAreas.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Area Template" : "Area Templates");
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        // An unavailable template still occupies its saved slot and name.
        if (areaTemplates.Count < 6)
        {
            if (!areaTemplates.Any(x => x.Name == "Rectangle"))
            {
                AutobuilderAreaTemplate dbitem = new()
                {
                    Name = "Rectangle",
                    TemplateType = "rectangle",
                    Definition =
                        @"<Template><ShowCommandByLine><![CDATA[A simple rectangle with a single terrain type]]></ShowCommandByLine></Template>"
                };
                FMDB.Context.AutobuilderAreaTemplates.Add(dbitem);
                FMDB.Context.SaveChanges();
                _autobuilderAreas.Add(Construction.Autobuilder.AutobuilderFactory.LoadArea(dbitem, this));
            }

            if (!areaTemplates.Any(x => x.Name.CollapseString().EqualTo("RectangleDiagonals")))
            {
                AutobuilderAreaTemplate dbitem = new()
                {
                    Name = "Rectangle Diagonals",
                    TemplateType = "rectangle diagonals",
                    Definition =
                        @"<Template><ShowCommandByLine><![CDATA[A simple rectangle with a single terrain type and diagonal connections]]></ShowCommandByLine></Template>"
                };
                FMDB.Context.AutobuilderAreaTemplates.Add(dbitem);
                FMDB.Context.SaveChanges();
                _autobuilderAreas.Add(Construction.Autobuilder.AutobuilderFactory.LoadArea(dbitem, this));
            }

            if (!areaTemplates.Any(x => x.Name.CollapseString().EqualTo("TerrainRectangle")))
            {
                AutobuilderAreaTemplate dbitem = new()
                {
                    Name = "Terrain Rectangle",
                    TemplateType = "terrain rectangle",
                    Definition =
                        @"<Definition connect_diagonals=""false""><ShowCommandByLine><![CDATA[A simple rectangle with supplied terrain mask]]></ShowCommandByLine></Definition>"
                };
                FMDB.Context.AutobuilderAreaTemplates.Add(dbitem);
                FMDB.Context.SaveChanges();
                _autobuilderAreas.Add(Construction.Autobuilder.AutobuilderFactory.LoadArea(dbitem, this));
            }

            if (!areaTemplates.Any(x => x.Name.CollapseString().EqualTo("TerrainRectangleDiagonals")))
            {
                AutobuilderAreaTemplate dbitem = new()
                {
                    Name = "Terrain Rectangle Diagonals",
                    TemplateType = "terrain rectangle",
                    Definition =
                        @"<Definition connect_diagonals=""true""><ShowCommandByLine><![CDATA[A simple rectangle with supplied terrain mask and diagonal exits]]></ShowCommandByLine></Definition>"
                };
                FMDB.Context.AutobuilderAreaTemplates.Add(dbitem);
                FMDB.Context.SaveChanges();
                _autobuilderAreas.Add(Construction.Autobuilder.AutobuilderFactory.LoadArea(dbitem, this));
            }

            if (!areaTemplates.Any(x => x.Name.CollapseString().EqualTo("FeatureRectangle")))
            {
                AutobuilderAreaTemplate dbitem = new()
                {
                    Name = "Feature Rectangle",
                    TemplateType = "terrain feature rectangle",
                    Definition =
                        @"<Definition connect_diagonals=""false""><ShowCommandByLine><![CDATA[A simple rectangle with a supplied terrain and feature mask]]></ShowCommandByLine></Definition>"
                };
                FMDB.Context.AutobuilderAreaTemplates.Add(dbitem);
                FMDB.Context.SaveChanges();
                _autobuilderAreas.Add(Construction.Autobuilder.AutobuilderFactory.LoadArea(dbitem, this));
            }

            if (!areaTemplates.Any(x => x.Name.CollapseString().EqualTo("FeatureRectangleDiagonals")))
            {
                AutobuilderAreaTemplate dbitem = new()
                {
                    Name = "Feature Rectangle Diagonals",
                    TemplateType = "terrain feature rectangle",
                    Definition =
                        @"<Definition connect_diagonals=""true""><ShowCommandByLine><![CDATA[A simple rectangle with a supplied terrain and feature mask and diagonal exits]]></ShowCommandByLine></Definition>"
                };
                FMDB.Context.AutobuilderAreaTemplates.Add(dbitem);
                FMDB.Context.SaveChanges();
                _autobuilderAreas.Add(Construction.Autobuilder.AutobuilderFactory.LoadArea(dbitem, this));
            }
        }
    }

    void IFuturemudLoader.LoadButchering()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Butchery Products#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<ButcheryProducts> products = FMDB.Context.ButcheryProducts
                           .Include(x => x.ButcheryProductsBodypartProtos)
                           .Include(x => x.ButcheryProductItems)
                           .AsNoTracking()
                           .ToList();
        foreach (ButcheryProducts product in products)
        {
            _butcheryProducts.Add(new ButcheryProduct(product, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = products.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Product" : "Products");

#if DEBUG
        sw.Restart();
#endif
        List<Models.RaceButcheryProfile> profiles = FMDB.Context.RaceButcheryProfiles
                           .Include(x => x.RaceButcheryProfilesBreakdownChecks)
                           .Include(x => x.RaceButcheryProfilesBreakdownEmotes)
                           .Include(x => x.RaceButcheryProfilesSkinningEmotes)
                           .Include(x => x.RaceButcheryProfilesButcheryProducts)
                           .ThenInclude(x => x.ButcheryProduct)
                           .ThenInclude(x => x.ButcheryProductItems)
                           .Include(x => x.RaceButcheryProfilesButcheryProducts)
                           .ThenInclude(x => x.ButcheryProduct)
                           .ThenInclude(x => x.ButcheryProductsBodypartProtos)
                           .AsSplitQuery()
                           .AsNoTracking()
                           .ToList();
        foreach (Models.RaceButcheryProfile profile in profiles)
        {
            _raceButcheryProfiles.Add(new RaceButcheryProfile(profile, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = profiles.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Profile" : "Profiles");
    }

    void IFuturemudLoader.LoadBoards()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Boards#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Board> boards =
            FMDB.Context.Boards
                .Include(x => x.BoardPosts)
                .AsNoTracking()
                .ToList();
        foreach (Models.Board board in boards)
        {
            _boards.Add(new Community.Boards.Board(board, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = boards.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Board" : "Boards");
    }

    void IFuturemudLoader.LoadTraitExpressions()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Trait Expressions#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.TraitExpression> expressions = FMDB.Context.TraitExpressions
                              .Include(x => x.TraitExpressionParameters)
                              .AsNoTracking().ToList();
        foreach (Models.TraitExpression item in expressions)
        {
            _traitExpressions.Add(new TraitExpression(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = expressions.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Trait Expression" : "Trait Expressions");
    }

    void IFuturemudLoader.LoadCrafts()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Crafts#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Craft> crafts = FMDB.Context.Crafts
                         .Include(x => x.EditableItem)
                         .Include(x => x.CraftPhases)
                         .Include(x => x.CraftInputs)
                         .Include(x => x.CraftProducts)
                         .Include(x => x.CraftTools)
                         .AsSplitQuery()
                         .AsNoTracking()
                         .ToList();
        foreach (Models.Craft item in crafts)
        {
            _crafts.Add(new Craft(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = crafts.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Craft" : "Crafts");
    }

    void IFuturemudLoader.LoadScripts()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Scripts#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Script> scripts = FMDB.Context.Scripts
                          .Include(x => x.ScriptsDesignedLanguages)
                          .AsNoTracking().ToList();
        foreach (Models.Script item in scripts)
        {
            _scripts.Add(new Script(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = scripts.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Script" : "Scripts");
    }

    void IFuturemudLoader.LoadDrawings()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Drawings#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Drawing> drawings = FMDB.Context.Drawings.AsNoTracking().ToList();
        foreach (Drawing item in drawings)
        {
            _drawings.Add(new Communication.Drawing(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = drawings.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Drawing" : "Drawings");
    }

    void IFuturemudLoader.LoadWritings()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Writings#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Writing> writings = FMDB.Context.Writings.AsNoTracking().ToList();
        foreach (Writing item in writings)
        {
            _writings.Add(WritingFactory.LoadWriting(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = writings.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Writing" : "Writings");
    }

    void IFuturemudLoader.LoadWritingCollections()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Writing Collections#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.WritingCollection> collections = FMDB.Context.WritingCollections
            .Include(x => x.WritingCollectionEntries)
            .AsNoTracking()
            .ToList();
        foreach (Models.WritingCollection item in collections)
        {
            _writingCollections.Add(new MudSharp.Communication.WritingCollection(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = collections.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Writing Collection" : "Writing Collections");
    }
    void IFuturemudLoader.LoadCover()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Ranged Cover#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.RangedCover> covers = FMDB.Context.RangedCovers.AsNoTracking().ToList();
        foreach (Models.RangedCover cover in covers)
        {
            _rangedCovers.Add(new RangedCover(this, cover));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = covers.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Cover" : "Covers");
    }

    void IFuturemudLoader.LoadSurgery()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Surgical Procedures#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.SurgicalProcedure> surgeries = FMDB.Context.SurgicalProcedures
                            .Include(x => x.SurgicalProcedurePhases)
                            .AsNoTracking().ToList();
        foreach (Models.SurgicalProcedure item in surgeries)
        {
            _surgicalProcedures.Add(SurgicalProcedureFactory.Instance.LoadProcedure(this, item));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = surgeries.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Procedure" : "Procedures");
    }

    void IFuturemudLoader.LoadKnowledges()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Knowledges#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Knowledge> knowledges = FMDB.Context.Knowledges.Include(x => x.KnowledgesCosts).AsNoTracking().ToList();
        foreach (Models.Knowledge item in knowledges)
        {
            _knowledges.Add(new Knowledge(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = knowledges.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Knowledge" : "Knowledges");
    }

    void IFuturemudLoader.LoadDrugs()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Drugs#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Drug> drugs = FMDB.Context.Drugs
                        .Include(x => x.DrugsIntensities)
                        .AsNoTracking().ToList();
        foreach (Models.Drug drug in drugs)
        {
            _drugs.Add(new Drug(drug, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = drugs.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Drug" : "Drugs");
    }

    void IFuturemudLoader.LoadCharacterCombatSettings()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Character Combat Settings#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<CharacterCombatSetting> combatSettings = FMDB.Context.CharacterCombatSettings
            .Include(x => x.CharacterCombatSettingsManualCombatCommands)
            .AsNoTracking()
            .ToList();
        foreach (CharacterCombatSetting item in combatSettings)
        {
            _characterCombatSettings.Add(new CharacterCombatSettings(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = combatSettings.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count,
            count == 1 ? "Character Combat Setting" : "Character Combat Settings");
    }

    void IFuturemudLoader.LoadArmourTypes()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Armour Types#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.ArmourType> armourTypes = (from type in FMDB.Context.ArmourTypes.AsNoTracking() select type).ToList();
        foreach (Models.ArmourType type in armourTypes)
        {
            _armourTypes.Add(new ArmourType(type, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = armourTypes.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Armour Type" : "Armour Types");
    }

    void IFuturemudLoader.LoadWeaponTypes()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Weapon Attacks#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.WeaponAttack> attacks = (from type in FMDB.Context.WeaponAttacks
                                        .AsNoTracking()
                                             select type).ToList();
        foreach (Models.WeaponAttack type in attacks)
        {
            _weaponAttacks.Add(Combat.WeaponAttack.LoadWeaponAttack(type, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = attacks.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Weapon Attack" : "Weapon Attacks");

        ConsoleUtilities.WriteLine("\nLoading #5Auxiliary Combat Action Types#0...");
        List<Models.CombatAction> actions = (from action in FMDB.Context.CombatActions.AsNoTracking() select action).ToList();
        foreach (Models.CombatAction action in actions)
        {
            _auxiliaryCombatActions.Add(new AuxiliaryCombatAction(action, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        count = attacks.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Auxiliary Combat Action" : "Auxiliary Combat Actions");

#if DEBUG
        sw.Restart();
#endif

        ConsoleUtilities.WriteLine("\nLoading #5Melee Weapon Types#0...");
#if DEBUG
        sw.Restart();
#endif
        List<Models.WeaponType> weaponTypes = (from type in FMDB.Context.WeaponTypes
                                            .Include(x => x.WeaponAttacks)
                                            .AsNoTracking()
                                               select type).ToList();
        foreach (Models.WeaponType type in weaponTypes)
        {
            _weaponTypes.Add(new WeaponType(type, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        count = weaponTypes.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Weapon Type" : "Weapon Types");

        ConsoleUtilities.WriteLine("\nLoading #5Ranged Weapon Types#0...");
#if DEBUG
        sw.Restart();
#endif
        List<RangedWeaponTypes> rangedTypes = (from type in FMDB.Context.RangedWeaponTypes.AsNoTracking() select type).ToList();
        foreach (RangedWeaponTypes type in rangedTypes)
        {
            _rangedWeaponTypes.Add(new RangedWeaponTypeDefinition(type, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = rangedTypes.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Weapon Type" : "Weapon Types");

        ConsoleUtilities.WriteLine("\nLoading #5Ammunition Types#0...");
#if DEBUG
        sw.Restart();
#endif
        List<AmmunitionTypes> ammoTypes = (from type in FMDB.Context.AmmunitionTypes.AsNoTracking() select type).ToList();
        foreach (AmmunitionTypes type in ammoTypes)
        {
            _ammunitionTypes.Add(new AmmunitionType(type, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = ammoTypes.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Ammo Type" : "Ammo Types");
    }

    void IFuturemudLoader.LoadShieldTypes()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Shield Types#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.ShieldType> shieldTypes = (from type in FMDB.Context.ShieldTypes.AsNoTracking() select type).ToList();
        foreach (Models.ShieldType type in shieldTypes)
        {
            _shieldTypes.Add(new ShieldType(type, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = shieldTypes.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Shield Type" : "Shield Types");
    }

    void IFuturemudLoader.LoadDreams()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Dreams#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Dream> dreams = (from dream in FMDB.Context.Dreams
                                        .Include(x => x.DreamPhases)
                                        .Include(x => x.DreamsAlreadyDreamt)
                                        .Include(x => x.DreamsCharacters)
                                        .AsNoTracking()
                                     select dream).ToList();
        foreach (Models.Dream dream in dreams)
        {
            _dreams.Add(new Dream(dream, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = dreams.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Dream" : "Dreams");
    }

    void IFuturemudLoader.LoadMerits()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Merits and Flaws#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        MeritFactory.InitialiseMerits();
        List<Merit> merits = (from merit in FMDB.Context.Merits
                                        .Include(x => x.MeritsChargenResources)
                                        .AsNoTracking()
                              select merit).ToList();
        foreach (Merit merit in merits)
        {
            _merits.Add(MeritFactory.LoadMerit(merit, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = _merits.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Merit or Flaw" : "Merits and Flaws");
    }

    void IFuturemudLoader.LoadHealthStrategies()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Health Strategies#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        BaseHealthStrategy.SetupHealthStrategies();
        List<HealthStrategy> strategies = (from strategy in FMDB.Context.HealthStrategies
                                               .AsNoTracking()
                                           select strategy).ToList();
        foreach (HealthStrategy strategy in strategies)
        {
            _healthStrategies.Add(BaseHealthStrategy.LoadStrategy(strategy, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = strategies.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Health Strategy" : "Health Strategies");
    }

    void IFuturemudLoader.LoadForagables()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Foragables#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Foragable> foragables = (from foragable in FMDB.Context.Foragables
                                                .Include(x => x.EditableItem)
                                                .AsNoTracking()
                                             select foragable).ToList();
        foreach (Models.Foragable foragable in foragables)
        {
            _foragables.Add(new Foragable(foragable, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = foragables.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Foragable" : "Foragables");

        ConsoleUtilities.WriteLine("\nLoading #5Foragable Profiles#0...");
#if DEBUG
        sw.Restart();
#endif
        List<Models.ForagableProfile> foragableProfiles =
            (from profile in FMDB.Context.ForagableProfiles
                                 .Include(x => x.EditableItem)
                                 .Include(x => x.ForagableProfilesForagables)
                                 .Include(x => x.ForagableProfilesHourlyYieldGains)
                                 .Include(x => x.ForagableProfilesMaximumYields)
                                 .AsNoTracking()
             select profile).ToList();
        foreach (Models.ForagableProfile profile in foragableProfiles)
        {
            _foragableProfiles.Add(new ForagableProfile(profile, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = foragableProfiles.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Foragable Profile" : "Foragable Profiles");
    }

    void IFuturemudLoader.LoadTrapTemplates()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Trap Templates#0...");
#if DEBUG
        var sw = new Stopwatch();
        sw.Start();
#endif
        var templates = FMDB.Context.TrapTemplates
            .Include(x => x.EditableItem)
            .AsNoTracking()
            .ToList();
        foreach (var template in templates)
        {
            _trapTemplates.Add(new MudSharp.Traps.TrapTemplate(template, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        var count = templates.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Trap Template" : "Trap Templates");
    }

    void IFuturemudLoader.LoadLootTables()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Loot Tables#0...");
        using (new FMDB())
        {
            var rows = FMDB.Context.LootTables.Include(x => x.EditableItem).AsNoTracking().ToList();
            foreach (var row in rows)
            {
                _lootTables.Add(new MudSharp.Work.Loot.LootTable(row, this));
            }
            ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", rows.Count, rows.Count == 1 ? "Loot Table" : "Loot Tables");
        }
    }

    void IFuturemudLoader.LoadCorpseModels()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Corpse Models#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        CorpseModelFactory.RegisterCorpseModelTypeLoaders();
        List<Models.CorpseModel> models = (from model in FMDB.Context.CorpseModels.AsNoTracking() select model).ToList();
        foreach (Models.CorpseModel model in models)
        {
            _corpseModels.Add(CorpseModelFactory.LoadCorpseModel(model, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = models.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Corpse Model" : "Corpse Models");
    }

    void IFuturemudLoader.LoadWorldItems()
    {
        ConsoleUtilities.WriteLine("\nLoading #5World Items#0...");
        EmploymentEquipmentRegister.LoadIndex(this);
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
#if DEBUG
        //FMDB.Context.Database.Log = ConsoleUtilities.WriteLine;
#endif
        List<IGrouping<Models.Room, GameItem>> roomItems = _bootTimeCachedGameItems.Values
                                                .GroupBy(x => x.RoomsGameItems.FirstOrDefault()?.Room)
                                                .Where(x => x.Key is not null)
                                                .ToList();
        int count = 0;
        foreach (IGrouping<Models.Room, GameItem> room in roomItems)
        {
            IRoom gameRoom = _rooms.Get(room.Key.Id);
            count += gameRoom?.LoadItems(room) ?? 0;
        }

		// Components can materialise independent connected items which have no direct room row of their own.
		// Finalise every item that entered the world-item graph, including items discovered while finalising it.
		// GameItem.FinaliseLoadTimeTasks is deliberately idempotent to make nested and cyclic graphs safe.
		FinaliseWorldItemGraph(() => _items.ToList());
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
#if DEBUG
        //FMDB.Context.Database.Log = null;
#endif
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1} in #2{2}#0 {3}.", count, count == 1 ? "Item" : "Items", roomItems.Count, roomItems.Count == 1 ? "Room" : "Rooms");

        // Initialise all the grids after the items are definitely loaded and in game
        ConsoleUtilities.WriteLine("#EInitialising Grids...#0");
        foreach (IGrid grid in _grids)
        {
            grid.LoadTimeInitialise();
        }

        ConsoleUtilities.WriteLine("#EInitialising Shops...#0");
        foreach (IShop shop in _shops)
        {
            shop.PostLoadInitialisation();
        }

		ConsoleUtilities.WriteLine("#ELogging in world game items...#0");
		foreach (var item in _items.ToList())
		{
			item.Login();
		}
	}

	internal static void FinaliseWorldItemGraph(Func<IReadOnlyCollection<IGameItem>> snapshotItems)
	{
		var finalisedItems = new HashSet<IGameItem>(ReferenceEqualityComparer.Instance);
		while (true)
		{
			var pendingItems = snapshotItems()
				.Where(finalisedItems.Add)
				.ToList();
			if (!pendingItems.Any())
			{
				return;
			}

			foreach (var item in pendingItems)
			{
				item.FinaliseLoadTimeTasks();
			}
		}
	}

    void IFuturemudLoader.LoadGameItemGroups()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Game Item Groups#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<ItemGroup> groups = (from item in FMDB.Context.ItemGroups.Include(x => x.ItemGroupForms).AsNoTracking()
                                  select item).ToList();

        foreach (ItemGroup item in groups)
        {
            _itemGroups.Add(GameItemGroupFactory.CreateGameItemGroup(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = groups.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Item Group" : "Item Groups");
    }

    void IFuturemudLoader.LoadSkyDescriptionTemplates()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Sky Description Templates#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.SkyDescriptionTemplate> templates = (from item in FMDB.Context.SkyDescriptionTemplates
                                          .Include(x => x.SkyDescriptionTemplatesValues)
                                          .AsNoTracking()
                                                         select item).ToList();

        foreach (Models.SkyDescriptionTemplate item in templates)
        {
            _skyDescriptionTemplates.Add(new SkyDescriptionTemplate(item));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = templates.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Template" : "Templates");
    }

    void IFuturemudLoader.LoadRoles()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Roles#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.ChargenRole> roles = (from item in FMDB.Context.ChargenRoles
                                      .Include(x => x.ChargenAdvicesChargenRoles)
                                      .Include(x => x.ChargenRolesApprovers)
                                      .ThenInclude(x => x.Approver)
                                      .Include(x => x.ChargenRolesClanMemberships)
                                      .ThenInclude(x => x.ChargenRolesClanMembershipsAppointments)
                                      .Include(x => x.ChargenRolesCosts)
                                      .Include(x => x.ChargenRolesCurrencies)
                                      .Include(x => x.ChargenRolesMerits)
                                      .Include(x => x.ChargenRolesTraits)
                                      .AsSplitQuery()
                                      .AsNoTracking()
                                          select item).ToList();

        foreach (Models.ChargenRole item in roles)
        {
            _roles.Add(new ChargenRole(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = roles.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Role" : "Roles");
    }

    void IFuturemudLoader.LoadMaterials()
    {
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        ConsoleUtilities.WriteLine("\nLoading #5Solids#0...");
        List<Material> materials = (from item in FMDB.Context.Materials
                                          .Include(x => x.MaterialsTags)
                                          .AsNoTracking()
                                    where item.Type == (int)MaterialType.Solid
                                    select item).ToList();

        foreach (Material item in materials)
        {
            Solid newItem = new(item, this);
            _materials.Add(newItem);
        }

        int count = materials.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Solid" : "Solids");

        ConsoleUtilities.WriteLine("\nLoading #5Liquids#0...");
        List<Models.Liquid> liquids = (from item in FMDB.Context.Liquids
                                        .Include(x => x.LiquidsTags)
                                        .AsNoTracking()
                                       select item).ToList();

        foreach (Models.Liquid item in liquids)
        {
            _liquids.Add(new Liquid(item, this));
        }

        count = liquids.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Liquid" : "Liquids");

        ConsoleUtilities.WriteLine("\nLoading #5Gases#0...");
        List<Models.Gas> gases = (from item in FMDB.Context.Gases
                                      .Include(x => x.GasesTags)
                                      .AsNoTracking()
                                  select item).ToList();

        foreach (Models.Gas item in gases)
        {
            _gases.Add(new Gas(item, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = gases.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Gas" : "Gases");

        ConsoleUtilities.WriteLine("\nLoading #5Commodity Spoilage Rules#0...");
        var spoilageRules = (from item in FMDB.Context.CommoditySpoilageRules.AsNoTracking()
                             select item).ToList();

        foreach (var item in spoilageRules)
        {
            _commoditySpoilageRules.Add(new MudSharp.GameItems.CommoditySpoilageRule(item, this));
        }

        count = spoilageRules.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Commodity Spoilage Rule" : "Commodity Spoilage Rules");
    }

    void IFuturemudLoader.LoadSocials()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Socials#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Social> socials = (from item in FMDB.Context.Socials.AsNoTracking()
                                       select item).ToList();

        foreach (Models.Social item in socials)
        {
            _socials.Add(new Social(item, this));
        }

        foreach (ICharacterCommandTree tree in _actorCommandTrees)
        {
            tree.Commands.AddSocials(Socials);
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = socials.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Social" : "Socials");
    }

    void IFuturemudLoader.LoadChargenResources()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Chargen Resources#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<ChargenResource> resources = (from item in FMDB.Context.ChargenResources.AsNoTracking()
                                           select item).ToList();

        Dictionary<IChargenResource, ChargenResource> stagingTable = new();
        foreach (ChargenResource item in resources)
        {
            IChargenResource newItem = ChargenResourceBase.LoadFromDatabase(this, item);
            stagingTable.Add(newItem, item);
            _chargenResources.Add(newItem);
        }

        foreach (KeyValuePair<IChargenResource, ChargenResource> item in stagingTable)
        {
            item.Key.PerformPostLoadUpdate(item.Value, this);
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = resources.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Chargen Resource" : "Chargen Resources");
    }

    void IFuturemudLoader.LoadHeightWeightModels()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Height Weight Models#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.HeightWeightModel> models = (from item in FMDB.Context.HeightWeightModels.AsNoTracking()
                                                 select item).ToList();
        foreach (Models.HeightWeightModel item in models)
        {
            _heightWeightModels.Add(new HeightWeightModel(this, item));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = models.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count,
            count == 1 ? "Height Weight Model" : "Height Weight Models");
    }


    void IFuturemudLoader.LoadStaticValues()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Static Values#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        _staticStrings.Clear();
        List<StaticString> strings = (from item in FMDB.Context.StaticStrings.AsNoTracking()
                                      select item).ToList();

        _staticStrings.Clear();
        foreach (StaticString item in strings)
        {
            _staticStrings.Add(item.Id, item.Text);
        }

        int count = strings.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Static String" : "Static Strings");

        List<StaticConfiguration> settings = (from item in FMDB.Context.StaticConfigurations.AsNoTracking()
                                              select item).ToList();

        _staticConfigurations.Clear();
        foreach (StaticConfiguration item in settings)
        {
            _staticConfigurations.Add(item.SettingName, item.Definition);
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = settings.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Static Setting" : "Static Settings");
    }

    void IFuturemudLoader.LoadChannels()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Channels#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Channel> channels = (from channel in FMDB.Context.Channels
                                            .Include(x => x.ChannelCommandWords)
                                            .AsNoTracking()
                                         select channel).ToList();

        foreach (Models.Channel channel in channels)
        {
            _channels.Add(new Channel(channel, this));
        }

        PlayerCommandTree.Instance.Commands.Add("Channel",
            FMDB.Context.ChannelCommandWords
                .Where(x => x.Channel.AddToPlayerCommandTree)
                .Select(x => x.Word)
                .AsEnumerable()
                .Concat(new[] { "channel" })
                .ToList(), Channel.ChannelCommandDelegate, options: CommandDisplayOptions.DisplayCommandWords);
        GuestCommandTree.Instance.Commands.Add("Channel",
            FMDB.Context.ChannelCommandWords.Where(x => x.Channel.AddToPlayerCommandTree)
                .Select(x => x.Word)
                .AsEnumerable()
                .Concat(new[] { "channel" })
                .ToList(), Channel.ChannelCommandDelegate, options: CommandDisplayOptions.DisplayCommandWords);
        GuideCommandTree.Instance.Commands.Add("Channel",
            FMDB.Context.ChannelCommandWords.Where(x => x.Channel.AddToGuideCommandTree)
                .Select(x => x.Word)
                .AsEnumerable()
                .Concat(new[] { "channel" })
                .ToList(), Channel.ChannelCommandDelegate, options: CommandDisplayOptions.DisplayCommandWords);
        AdminCommandTree.StandardAdminCommandTree.Commands.Add("Channel",
            FMDB.Context.ChannelCommandWords.Select(x => x.Word).AsEnumerable().Concat(new[] { "channel" }).ToList(),
            Channel.ChannelCommandDelegate, options: CommandDisplayOptions.DisplayCommandWords);
        AdminCommandTree.SeniorAdminCommandTree.Commands.Add("Channel",
            FMDB.Context.ChannelCommandWords.Select(x => x.Word).AsEnumerable().Concat(new[] { "channel" }).ToList(),
            Channel.ChannelCommandDelegate, options: CommandDisplayOptions.DisplayCommandWords);
        AdminCommandTree.JuniorAdminCommandTree.Commands.Add("Channel",
            FMDB.Context.ChannelCommandWords.Select(x => x.Word).AsEnumerable().Concat(new[] { "channel" }).ToList(),
            Channel.ChannelCommandDelegate, options: CommandDisplayOptions.DisplayCommandWords);
        AdminCommandTree.HighAdminCommandTree.Commands.Add("Channel",
            FMDB.Context.ChannelCommandWords.Select(x => x.Word).AsEnumerable().Concat(new[] { "channel" }).ToList(),
            Channel.ChannelCommandDelegate, options: CommandDisplayOptions.DisplayCommandWords);
        FounderCommandTree.Instance.Commands.Add("Channel",
            FMDB.Context.ChannelCommandWords.Select(x => x.Word).AsEnumerable().Concat(new[] { "channel" }).ToList(),
            Channel.ChannelCommandDelegate, options: CommandDisplayOptions.DisplayCommandWords);
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = channels.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Channel{1}.", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadNonCardinalExitTemplates()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Non Cardinal Exit Templates#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.NonCardinalExitTemplate> templates = (from template in FMDB.Context.NonCardinalExitTemplates.AsNoTracking()
                                                          select template).ToList();

        foreach (Models.NonCardinalExitTemplate template in templates)
        {
            _nonCardinalExitTemplates.Add(new NonCardinalExitTemplate(template, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = templates.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Non Cardinal Exit Template{1}.", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadNPCTemplates()
    {
        ConsoleUtilities.WriteLine("\nLoading #5NPC Templates#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<NpcTemplate> templates = (from template in FMDB.Context.NpcTemplates
                                              .Include(x => x.NpctemplatesArtificalIntelligences)
                                              .Include(x => x.EditableItem)
                                              .AsNoTracking()
                                       select template).ToList();

        foreach (NpcTemplate template in templates)
        {
            _npcTemplates.Add(NPCTemplateBase.LoadTemplate(template, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = templates.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 NPC Template{1}.", count, count == 1 ? "" : "s");
    }

	void IFuturemudLoader.LoadNPCSkillPackages()
	{
		ConsoleUtilities.WriteLine("\nLoading #5NPC Skill Packages#0...");
		var packages = FMDB.Context.NpcSkillPackages
			.Include(x => x.Skills)
			.AsNoTracking()
			.ToList();
		foreach (var package in packages)
		{
			_npcSkillPackages.Add(new NPCSkillPackage(package, this));
		}

		ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 NPC Skill Package{1}.", packages.Count,
			packages.Count == 1 ? "" : "s");
	}

    internal static bool ShouldLoadNpcAtBoot(long npcCharacterId, CharacterState state, ISet<long> activeStableMountIds)
    {
        return !state.HasFlag(CharacterState.Dead) &&
               !activeStableMountIds.Contains(npcCharacterId);
    }

	// LoginCharacter drains the principal's cache, including for NPC principals. Prepare the
	// assigned characters before the first login, regardless of the order returned by MySQL.
	internal static IEnumerable<ICharacter> NpcsForDirectLogin(IReadOnlyList<Npc> records,
		Func<long, ICharacter> load, Func<ICharacter, long, bool> tryCache)
	{
		var detached = new Dictionary<long, ICharacter>();
		foreach (var record in records)
		{
			if (record.BodyguardCharacterId is not { } principalId)
			{
				continue;
			}

			var guard = load(record.CharacterId);
			if (!tryCache(guard, principalId))
			{
				detached.Add(record.CharacterId, guard);
			}
		}

		foreach (var record in records)
		{
			if (detached.TryGetValue(record.CharacterId, out var guard))
			{
				yield return guard;
			}
			else if (record.BodyguardCharacterId is null)
			{
				yield return load(record.CharacterId);
			}
		}
	}

    internal static ISet<long> ActiveStablePrimaryMountIdentityIds(IEnumerable<MudSharp.Models.StableStay> activeStableMounts,
        IEnumerable<MudSharp.Models.CharacterInstance> characterInstances)
    {
        var activeStableMountList = activeStableMounts.ToList();
        var activeStableMountIds = activeStableMountList
                                   .Where(x => x.MountInstanceId is null)
                                   .Select(x => x.MountId)
                                   .ToHashSet();
        var activeStableInstanceIds = activeStableMountList
                                      .Select(x => x.MountInstanceId)
                                      .Where(x => x is not null)
                                      .Select(x => x!.Value)
                                      .ToHashSet();
        if (activeStableInstanceIds.Any())
        {
            activeStableMountIds.UnionWith(characterInstances
                                               .Where(x => activeStableInstanceIds.Contains(x.Id) && x.IsPrimary)
                                               .Select(x => x.CharacterId));
        }

        return activeStableMountIds;
    }

    void IFuturemudLoader.LoadNPCs()
    {
        ConsoleUtilities.WriteLine("\nLoading #5NPCs#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        DummyAccount.Instance.SetupGameworld(this);
        var activeStableMounts = FMDB.Context.StableStays
                                     .AsNoTracking()
                                     .Where(x => x.Status == (int)StableStayStatus.Active)
                                     .ToList();
        var activeStableMountIds = ActiveStablePrimaryMountIdentityIds(activeStableMounts,
            FMDB.Context.CharacterInstances.AsNoTracking());
#if DEBUG
        sw.Restart();
#endif
        List<Npc> npcs = (from npc in FMDB.Context.Npcs
                                    .Include(x => x.NpcsArtificialIntelligences)
                                    .Include(x => x.Character)
                          where !npc.Character.IsArchived && !((CharacterState)npc.Character.State).HasFlag(CharacterState.Dead)
                              && !FMDB.Context.MagicSpellLifecycles.Any(life => life.Diagnostic.StartsWith(MudSharp.Magic.Lifecycle.SpellOwnedNpcService.ActivationPendingDiagnostic)
                                  && life.Entities.Any(e => e.Kind == (int)MudSharp.Magic.SpellOwnedEntityKind.AutonomousCharacter && e.EntityId == npc.CharacterId))
                          select npc).ToList();
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"#E...Queried {npcs.Count:N0} NPC records in #2{sw.ElapsedMilliseconds:N0}ms#0");
        sw.Restart();
#endif
		// Agriculture loads before NPCs. Stored individuals return only through their enclosure.
		var enclosed = MudSharp.Work.Agriculture.AgricultureField.EnclosedCharacters(_agricultureFields);
        List<Npc> loadableNpcs = npcs
                                 .Where(x => !enclosed.Contains(x.CharacterId) && ShouldLoadNpcAtBoot(x.CharacterId,
                                     (CharacterState)x.Character.State, activeStableMountIds))
                                 .ToList();

        var companionHandlerIds = loadableNpcs.Where(x => x.BodyguardCharacterId.HasValue)
            .Select(x => x.BodyguardCharacterId!.Value).Distinct().ToArray();
        var companionHandlers = FMDB.Context.Characters.AsNoTracking()
            .Where(x => companionHandlerIds.Contains(x.Id))
            .Select(x => new { x.Id, x.Location, x.RoomLayer, x.State, x.IsArchived }).ToDictionary(x => x.Id);
        var companionPrimaryInstances = FMDB.Context.CharacterInstances.AsNoTracking()
            .Where(x => x.IsPrimary && companionHandlerIds.Contains(x.CharacterId))
            .Select(x => new { x.CharacterId, x.LocationId, x.RoomLayer, x.State }).ToDictionary(x => x.CharacterId);

		bool TryCacheCompanion(ICharacter companion, long handlerId)
		{
			if (NpcCompanionLifecycle.RequiresColocation(companion))
			{
				companionHandlers.TryGetValue(handlerId, out var handler);
				companionPrimaryInstances.TryGetValue(handlerId, out var primary);
				if (handler is null || handler.IsArchived ||
				    ((CharacterState)(primary?.State ?? handler.State)).HasFlag(CharacterState.Dead))
				{
					((INPC)companion).BodyguardingCharacterID = null;
					return false;
				}

				if (!NpcCompanionLifecycle.CanReunite(companion,
					    primary is not null ? primary.LocationId : handler.Location, primary?.RoomLayer ?? handler.RoomLayer))
				{
					return false;
				}
			}

			if (!CachedBodyguards.TryGetValue(handlerId, out var guards))
			{
				guards = [];
				CachedBodyguards.Add(handlerId, guards);
			}

			if (!guards.ContainsPhysicalInstance(companion))
			{
				guards.Add(companion);
			}

			return true;
		}

		_bootTimeCachedCharacters = CharacterBootGraph.Load(FMDB.Context, loadableNpcs.Select(x => x.CharacterId));
		try
		{
			foreach (var newNpc in NpcsForDirectLogin(loadableNpcs, id => TryGetCharacter(id), TryCacheCompanion))
			{
				if (newNpc.AffectedBy<EmploymentStasisEffect>())
				{
					// Already in the offline character cache. The hiring pass owns re-entry.
					EmploymentHiringPass.TrackDormant((INPC)newNpc);
					continue;
				}

				if (newNpc is INPC resident && NpcAbsences.For(this).Restore(resident))
				{
					continue;
				}

				Add(newNpc, true);
				(newNpc.Location ?? Rooms.First()).Login(newNpc);
			}
		}
        finally
        {
            _bootTimeCachedCharacters = null;
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"#E...Materialised {loadableNpcs.Count:N0} NPCs in #2{sw.ElapsedMilliseconds:N0}ms#0");
#endif
        int count = loadableNpcs.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 NPC{1}.", count, count == 1 ? "" : "s");

        ConsoleUtilities.WriteLine("\nLoading #5Guests#0...");
#if DEBUG
        sw.Restart();
#endif
        List<Guest> guests = (from guest in FMDB.Context.Guests select guest).ToList();


        foreach (Guest guest in guests)
        {
            ICharacter newGuest = TryGetCharacter(guest.CharacterId);
            _guests.Add(newGuest);
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        count = guests.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Guest{1}.", count, count == 1 ? "" : "s");

        foreach (ILegalAuthority authority in _legalAuthorities)
        {
            authority.LoadPatrols();
        }

#if DEBUG
        sw.Restart();
#endif
        ConsoleUtilities.WriteLine("\nLoading #5NPC Spawners#0...");

        List<Models.NPCSpawner> spawners = (from spawner in FMDB.Context.NpcSpawners select spawner).ToList();

        foreach (Models.NPCSpawner spawner in spawners)
        {
            _npcSpawners.Add(new NPC.NPCSpawner(spawner, this));
        }

        count = spawners.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 NPC Spawner{1}.", count, count == 1 ? "" : "s");
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
    }

    void IFuturemudLoader.LoadGroupAIs()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Group AI Templates#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<GroupAiTemplate> templates = (from template in FMDB.Context.GroupAiTemplates.AsNoTracking() select template).ToList();

        foreach (GroupAiTemplate template in templates)
        {
            _groupAITemplates.Add(new NPC.AI.Groups.GroupAITemplate(template, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = templates.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Template{1}.", count, count == 1 ? "" : "s");

        ConsoleUtilities.WriteLine("\nLoading #5Group AIs#0...");
#if DEBUG
        sw.Restart();
#endif

        List<GroupAi> ais = FMDB.Context.GroupAis.AsNoTracking().ToList();
        foreach (GroupAi ai in ais)
        {
            _groupAIs.Add(new NPC.AI.Groups.GroupAI(ai, this));
        }

		int reconciledMemberships = NPC.AI.Groups.GroupAI.ReconcileLegacyDuplicateMemberships(_groupAIs);
		if (reconciledMemberships > 0)
		{
			ConsoleUtilities.WriteLine(
				"#1Warning:#0 reconciled {0:N0} duplicate legacy Group AI membership{1}; the lowest-ID group was retained.",
				reconciledMemberships, reconciledMemberships == 1 ? string.Empty : "s");
		}
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = templates.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 AI{1}.", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadAIs()
    {
        ConsoleUtilities.WriteLine("\nLoading #5AIs#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        ArtificialIntelligenceBase.SetupAI();
        List<ArtificialIntelligence> ais = (from ai in FMDB.Context.ArtificialIntelligences.AsNoTracking()
                                            select ai).ToList();

        foreach (ArtificialIntelligence ai in ais)
        {
            _AIs.Add(ArtificialIntelligenceBase.LoadIntelligence(ai, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = ais.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 AI{1}.", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadHooks()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Hooks#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        HookBase.SetupHooks();
        List<Hooks> hooks = (from hook in FMDB.Context.Hooks.AsNoTracking()
                             select hook).ToList();

        foreach (Hooks hook in hooks)
        {
            _hooks.Add(HookBase.LoadHook(hook, this));
        }

        int count = hooks.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Hook{1}.", count, count == 1 ? "" : "s");

        ConsoleUtilities.WriteLine("\nLoading #5Default Hooks#0...");
        List<Models.DefaultHook> defaultHooks = (from hook in FMDB.Context.DefaultHooks.AsNoTracking() select hook).ToList();
        foreach (Models.DefaultHook hook in defaultHooks)
        {
            _defaultHooks.Add(new DefaultHook(hook, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = defaultHooks.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Default Hook{1}.", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadCurrencies()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Currencies#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Currency> currencies = (from currency in
                              FMDB.Context.Currencies
                                  .Include(x => x.Coins)
                                  .Include(x => x.CurrencyDivisions)
                                  .ThenInclude(x => x.CurrencyDivisionAbbreviations)
                                  .Include(x => x.CurrencyDescriptionPatterns)
                                  .ThenInclude(x => x.CurrencyDescriptionPatternElements)
                                  .ThenInclude(x => x.CurrencyDescriptionPatternElementSpecialValues)
                                  .AsSplitQuery()
                                  .AsNoTracking()
                                            select currency).ToList();

        foreach (Models.Currency currency in currencies)
        {
            _currencies.Add(new Currency(currency, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = currencies.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Currenc{1}.", count, count == 1 ? "y" : "ies");
    }

    void IFuturemudLoader.LoadChargen()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Character Creation Storyboard#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        ChargenStoryboard = new ChargenStoryboard(this);
		MudSharp.CharacterCreation.QuestionnaireStore.Load(this);
		foreach (var group in FMDB.Context.ChargenSkillSelectionGroups.Include(x => x.Members).AsNoTracking())
		{
			ChargenSkillSelectionGroups.Add(new MudSharp.CharacterCreation.ChargenSkillSelectionGroup(group, this));
		}
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        ConsoleUtilities.WriteLine("Done.");
    }

    void IFuturemudLoader.LoadEntityDescriptionPatterns()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Entity Description Patterns#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.EntityDescriptionPattern> patterns = (from pattern in FMDB.Context.EntityDescriptionPatterns.AsNoTracking()
                                                          select pattern).ToList();

        foreach (Models.EntityDescriptionPattern pattern in patterns)
        {
            _entityDescriptionPatterns.Add(new EntityDescriptionPattern(pattern, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = patterns.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Entity Description Pattern{1}.", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadRoomOverlayPackages()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Cell Overlay Packages#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.RoomOverlayPackage> packages = (from package in FMDB.Context.RoomOverlayPackages
                                            .Include(x => x.EditableItem)
                                            .Include(x => x.RoomOverlays)
                                            .AsNoTracking()
                                                    select package).ToList();

        foreach (Models.RoomOverlayPackage package in packages)
        {
            _roomOverlayPackages.Add(new RoomOverlayPackage(package, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = packages.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Room Overlay Package{1}.", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadHelpFiles()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Help Files#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Helpfile> helpfiles = (from helpfile in FMDB.Context.Helpfiles
                                              .Include(x => x.HelpfilesExtraTexts)
                                              .AsNoTracking()
                                           select helpfile).ToList();

        foreach (Models.Helpfile helpfile in helpfiles)
        {
            _helpfiles.Add(new Helpfile(helpfile, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = helpfiles.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Help File{1}.", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadFutureProgs()
    {
        ConsoleUtilities.WriteLine("\nLoading #5FutureProgs#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.FutureProg> progs = (from prog in FMDB.Context.FutureProgs
                                      .Include(x => x.FutureProgsParameters)
                                      .AsNoTracking()
                                         select prog).ToList();

        foreach (Models.FutureProg prog in progs)
        {
            _futureProgs.Add(FutureProgFactory.CreateNew(prog, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = progs.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 FutureProg{1}...Compiling...", count, count == 1 ? "" : "s");

#if DEBUG
        sw.Restart();
        List<(IFutureProg Prog, long Milliseconds)> compilationTimes = new();
#endif
		using (new FutureProg.FutureProgCompilationBatch(this, _futureProgs))
        foreach (IFutureProg prog in _futureProgs)
        {
#if DEBUG
            Stopwatch compilationStopwatch = Stopwatch.StartNew();
#endif
            if (!prog.Compile())
            {
                ConsoleUtilities.WriteLine("#9FutureProg {0} ({2}) failed to compile: \n{1}#0", prog.Id, prog.CompileError, prog.FunctionName);
            }
#if DEBUG
            compilationStopwatch.Stop();
            compilationTimes.Add((prog, compilationStopwatch.ElapsedMilliseconds));
#endif
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"#ECompiled {count:N0} FutureProgs in #2{sw.ElapsedMilliseconds:N0}ms#0.");
        foreach ((IFutureProg prog, long milliseconds) in compilationTimes
                     .OrderByDescending(x => x.Milliseconds)
                     .Take(10))
        {
            ConsoleUtilities.WriteLine(
                $"#E...Slow FutureProg #{prog.Id:N0} ({prog.FunctionName}) #2{milliseconds:N0}ms#0");
        }
#endif
    }

    void IFuturemudLoader.LoadScriptedEvents()
    {
        MudSharp.Character.CharacterRoomPresenceRecorder.StartTracking();
        ConsoleUtilities.WriteLine("\nLoading #5Scripted Events#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<ScriptedEvent> scripteds = (from scripted in FMDB.Context.ScriptedEvents
                                      .Include(x => x.FreeTextQuestions)
                                      .Include(x => x.MultipleChoiceQuestions)
                                      .ThenInclude(x => x.Answers)
                                      .AsSplitQuery()
                                      .AsNoTracking()
                                         select scripted).ToList();

        foreach (ScriptedEvent scripted in scripteds)
        {
            _scriptedEvents.Add(new RPG.ScriptedEvents.ScriptedEvent(scripted, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = scripteds.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Scripted Event{1}.", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadCharacteristics()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Characteristics#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif

        // Load Relative Height separately
        RelativeHeightDescriptors = new RankedRange<ICharacteristicValue>();
        CharacteristicDefinition relativeHeightDefinition =
            new(FMDB.Context.CharacteristicDefinitions.First(
                x => (CharacteristicType)x.Type == CharacteristicType.RelativeHeight), this);
        List<Models.CharacteristicValue> heightValues =
            FMDB.Context.CharacteristicValues.AsNoTracking().Where(
                x => x.DefinitionId == relativeHeightDefinition.Id).ToList();
        foreach (
            Models.CharacteristicValue item in
            heightValues.OrderBy(x => double.Parse(x.Value)))
        {
            CharacteristicValue newValue = new(item.Name, relativeHeightDefinition, item.Value,
                item.AdditionalValue, true);
            RelativeHeightDescriptors.Add(newValue, double.Parse(item.Value), double.Parse(item.AdditionalValue));
            if (item.Default)
            {
                relativeHeightDefinition.SetDefaultValue(newValue);
            }
        }
        //_characteristics.Add(relativeHeightDefinition);

        List<Models.CharacteristicDefinition> definitions =
            (from definition in
                 FMDB.Context.CharacteristicDefinitions.AsNoTracking()
                     .Where(x => (CharacteristicType)x.Type != CharacteristicType.RelativeHeight)
             orderby definition.ParentId == null descending
             select definition).ToList();
        foreach (Models.CharacteristicDefinition definition in definitions)
        {
            _characteristics.Add(CharacteristicDefinitionFactory.LoadDefinition(definition, this));
        }

        int count = definitions.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Characteristic Definition{1}.", count, count == 1 ? "" : "s");

        List<Models.CharacteristicValue> values = (from value in FMDB.Context.CharacteristicValues.AsNoTracking()
                                                   where value.DefinitionId != relativeHeightDefinition.Id
                                                   select value).ToList();
        foreach (Models.CharacteristicValue value in values)
        {
            ICharacteristicValue cvalue = CharacteristicValue.LoadValue(value, this);
            if (cvalue == null)
            {
                throw new ApplicationException($"Null Characteristic Value for Definition {value.DefinitionId}.");
            }

            _characteristicValues.Add(cvalue);
        }

        count = values.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Characteristic Value{1}.", count, count == 1 ? "" : "s");

        List<Models.CharacteristicProfile> profiles = (from profile in FMDB.Context.CharacteristicProfiles.AsNoTracking() select profile).ToList();
        foreach (Models.CharacteristicProfile profile in profiles)
        {
            _characteristicProfiles.Add(CharacteristicProfile.LoadProfile(profile, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = profiles.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Characteristic Profile{1}.", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadUnits()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Units of Measure#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        UnitManager = new UnitManager(this);
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = UnitManager.Units.Count();
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Unit{1} of Measure.", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadStackDecorators()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Stack Decorators#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.StackDecorator> decorators = (from decorator in FMDB.Context.StackDecorators.AsNoTracking()
                                                  select decorator).ToList();

        foreach (Models.StackDecorator decorator in decorators)
        {
            _stackDecorators.Add(StackDecorator.LoadStackDecorator(decorator));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = _stackDecorators.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Stack Decorator{1}.", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadHearingProfiles()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Hearing Profiles#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<HearingProfile> profiles = (from profile in FMDB.Context.HearingProfiles.AsNoTracking()
                                         select profile).ToList();

        Dictionary<long, Tuple<HearingProfile, Form.Audio.HearingProfiles.HearingProfile>> stagingtable = new();
        foreach (HearingProfile profile in profiles)
        {
            Form.Audio.HearingProfiles.HearingProfile newprofile = Form.Audio.HearingProfiles.HearingProfile.LoadProfile(profile, this);
            stagingtable.Add(profile.Id, Tuple.Create(profile, newprofile));
            _hearingProfiles.Add(newprofile);
        }

        foreach (KeyValuePair<long, Tuple<HearingProfile, Form.Audio.HearingProfiles.HearingProfile>> profile in stagingtable)
        {
            profile.Value.Item2.Initialise(profile.Value.Item1, this);
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = profiles.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Hearing Profile{1}.", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadPlanes()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Planes#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Plane> planes = FMDB.Context.Planes
                                         .AsNoTracking()
                                         .OrderBy(x => x.DisplayOrder)
                                         .ThenBy(x => x.Id)
                                         .ToList();

        if (!planes.Any())
        {
            Models.Plane prime = new()
            {
                Name = "Prime Material",
                Alias = "prime material mundane physical",
                Description = "The ordinary physical plane of the game world.",
                RoomDescriptionAddendum = null,
                RoomNameFormat = null,
                RemoteObservationTag = null,
                DisplayOrder = 0,
                IsDefault = true
            };
            FMDB.Context.Planes.Add(prime);
            FMDB.Context.SaveChanges();
            planes.Add(prime);
        }

        if (!planes.Any(x => x.IsDefault))
        {
            planes[0].IsDefault = true;
            FMDB.Context.Planes.Find(planes[0].Id).IsDefault = true;
            FMDB.Context.SaveChanges();
        }

        foreach (Models.Plane plane in planes)
        {
            _planes.Add(new Plane(plane, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = planes.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Plane{1}.", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadLanguageDifficultyModels()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Language Difficulty Models#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<LanguageDifficultyModels> models = (from model in FMDB.Context.LanguageDifficultyModels.AsNoTracking()
                                                 select model).ToList();
        foreach (LanguageDifficultyModels model in models)
        {
            _languageDifficultyModels.Add(LanguageDifficultyModel.LoadModel(model));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = models.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Language Difficulty Model{1}.", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadLanguages()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Languages and Accents#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Language> languages = (from language in FMDB.Context.Languages
                                              .Include(x => x.Accents)
                                              .Include(x => x.MutualIntelligabilitiesListenerLanguage)
                                              .AsNoTracking()
                                           select language).ToList();

        foreach (Models.Language language in languages)
        {
            _languages.Add(new Language(language, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = languages.Count;
        int accents = _accents.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Language{1} and #2{2}#0 Accent{3}.", count, count == 1 ? "" : "s", accents,
            accents == 1 ? "" : "s");
    }

	void IFuturemudLoader.LoadSignedLanguages()
	{
		ConsoleUtilities.WriteLine("\nLoading #5Signed Languages#0...");
		var languages = FMDB.Context.SignedLanguages
			.Include(x => x.Varieties)
			.Include(x => x.MutualIntelligibilitiesListenerLanguage)
			.Include(x => x.ArticulationProfiles)
				.ThenInclude(x => x.Requirements)
			.AsNoTracking()
			.ToList();
		foreach (var language in languages)
		{
			_signedLanguages.Add(new MudSharp.Communication.Language.SignedLanguage(language, this));
		}
		ConsoleUtilities.WriteLine("Loaded #2{0}#0 Signed Language{1}.", languages.Count,
			languages.Count == 1 ? "" : "s");
	}

    void IFuturemudLoader.LoadAuthorityGroups()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Authority Groups#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<AuthorityGroup> authorityGroups = (from authorityGroup in FMDB.Context.AuthorityGroups.AsNoTracking()
                                                select authorityGroup).ToList();
        foreach (AuthorityGroup authorityGroup in authorityGroups)
        {
            Authority newAuthority = new(authorityGroup);
            _authorities.Add(newAuthority);
            if (newAuthority.Level == PermissionLevel.NPC)
            {
                DummyAccount.Instance.Authority = newAuthority;
            }
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = authorityGroups.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Authority Group" : "Authority Groups");
    }

    void IFuturemudLoader.LoadTerrains()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Terrains#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Terrain> terrains = (from terrain in FMDB.Context.Terrains.Include(x => x.TerrainsRangedCovers).AsNoTracking()
                                         select terrain).ToList();
        foreach (Models.Terrain terrain in terrains)
        {
            _terrains.Add(new Terrain(terrain, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = terrains.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Terrain" : "Terrains");
    }

    void IFuturemudLoader.LoadWorld()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Shards#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Shard> shards = (from plane in FMDB.Context.Shards
                                        .Include(x => x.HooksPerceivables)
                                        .Include(x => x.ShardsCalendars)
                                        .Include(x => x.ShardsCelestials)
                                        .Include(x => x.ShardsClocks)
                                        .AsNoTracking()
                                     select plane).ToList();
        foreach (Models.Shard shard in shards)
        {
            _shards.Add(new Shard(shard, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = shards.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Shard" : "Shards");

        // ------------------------------------------------------------------- //

        ConsoleUtilities.WriteLine("\nLoading #5Zones#0...");
#if DEBUG
        sw.Restart();
#endif
        List<Models.Zone> zones = (from zone in FMDB.Context.Zones
                                      .Include(x => x.HooksPerceivables)
                                      .Include(x => x.ZonesTimezones)
                                      .AsNoTracking()
                                   select zone).ToList();
        foreach (Models.Zone zone in zones)
        {
            _zones.Add(new Zone(zone, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = zones.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 {1}.", count, count == 1 ? "Zone" : "Zones");

        // ------------------------------------------------------------------- //

        ConsoleUtilities.WriteLine("\nLoading #5Cells#0...");
#if DEBUG
        sw.Restart();
#endif
        List<Models.Room> rooms = (from room in
                         FMDB.Context.Rooms
                             .Include(x => x.RoomOverlays)
                             .ThenInclude(x => x.RoomOverlaysExits)
                             .Include(x => x.RoomsForagableYields)
                             .Include(x => x.RoomsGameItems)
                             .Include(x => x.RoomsMagicResources)
							 .Include(x => x.EnvironmentalState)
                             .Include(x => x.RoomsRangedCovers)
                             .Include(x => x.RoomsTags)
                             .Include(x => x.HooksPerceivables)
							 .Include(x => x.RouteRoom)
							 .ThenInclude(x => x.Landmarks)
							 .Include(x => x.RouteRoom)
							 .ThenInclude(x => x.ExitAnchors)
                             .AsSplitQuery()
                             .AsNoTracking()
                                   select room).ToList();
        Dictionary<Models.Room, Room> loadedRooms = new();
		Room.ValidatePersistedUniqueNames(rooms);
        foreach (Models.Room room in rooms)
        {
            Room newRoom = new(room, _zones.Get(room.ZoneId));
            loadedRooms[room] = newRoom;
            _rooms.Add(newRoom);
            RoomTemplateInstanceIndex.For(this).Register(newRoom);
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = rooms.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Room" : "Rooms");

        ConsoleUtilities.WriteLine("\nLoading #5Areas#0...");
#if DEBUG
        sw.Restart();
#endif
        List<Areas> areas = (from room in FMDB.Context.Areas
                                      .Include(x => x.AreasRooms)
                                      .AsNoTracking()
                             select room).ToList();
        foreach (Areas area in areas)
        {
            _areas.Add(new Construction.Area(area, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = areas.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Area" : "Areas");

        // ------------------------------------------------------------------- //


        ConsoleUtilities.WriteLine("\n#ELoading Exit Manager and Preloading Critical Room Exits...#0");
#if DEBUG
        sw.Restart();
#endif
        ExitManager = new ExitManager(this);
        ((ExitManager)ExitManager).PrepareBootCache();
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        ConsoleUtilities.WriteLine("#AExit Manager Complete.#0");

        foreach (IZone zone in _zones)
        {
            (zone as Zone)?.PostLoadSetup();
        }
    }

    void IFuturemudLoader.LoadEntityDescriptions()
    {
    }

    void IFuturemudLoader.LoadBodies()
    {
        ConsoleUtilities.WriteLine("\n#ELoading Bodies...#0");
        ConsoleUtilities.WriteLine("\nLoading #5#5Bodypart Group Describers#0#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<BodypartGroupDescriber> rules = (from rule in FMDB.Context.BodypartGroupDescribers
                                      .Include(x => x.BodypartGroupDescribersBodypartProtos)
                                      .Include(x => x.BodypartGroupDescribersShapeCount)
                                      .Include(x => x.BodypartGroupDescribersBodyProtos)
                                      .AsNoTracking()
                                              select rule).ToList();

        Dictionary<IBodypartGroupDescriber, BodypartGroupDescriber> bodypartStagingTable = new();
        foreach (BodypartGroupDescriber rule in rules)
        {
            IBodypartGroupDescriber newRule = Body.Grouping.BodypartGroupDescriber.LoadDescriber(rule, this);
            _bodypartGroupDescriptionRules.Add(newRule);
            bodypartStagingTable.Add(newRule, rule);
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = _bodypartGroupDescriptionRules.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count,
            count == 1 ? "Bodypart Group Describer" : "Bodypart Group Describers");

#if DEBUG
        sw.Restart();
#endif
        ConsoleUtilities.WriteLine("\nLoading #5Bodyparts#0...");

        List<BodypartProto> bpprotos = FMDB.Context.BodypartProtos
                           .Include(x => x.BodypartInternalInfosBodypartProto)
                           .Include(x => x.BodypartInternalInfosInternalPart)
                           .Include(x => x.BodyProtosAdditionalBodyparts)
                           .Include(x => x.BodypartProtoBodypartProtoUpstreamChildNavigation)
                           .Include(x => x.BoneOrganCoveragesBone)
                           .Include(x => x.BoneOrganCoveragesOrgan)
                           .AsSplitQuery()
                           .ToList();
        foreach (BodypartProto bpproto in bpprotos)
        {
            _bodypartPrototypes.Add(BodypartPrototype.LoadFromDatabase(bpproto, this));
        }

        // Setup Organ Info
        foreach (BodypartProto organ in bpprotos.Where(x => x.IsOrgan == 1).ToList())
        {
            IOrganProto iorgan = (IOrganProto)BodypartPrototypes.Get(organ.Id);
            foreach (BodypartInternalInfos info in organ.BodypartInternalInfosInternalPart)
            {
                IBodypart part = BodypartPrototypes.Get(info.BodypartProtoId);
                part.LinkOrgan(iorgan,
                    new BodypartInternalInfo(info.HitChance, info.IsPrimaryOrganLocation, info.ProximityGroup));
            }
        }

        // Setup Bone Info
        foreach (BodypartProto bone in bpprotos.Where(x => ((BodypartTypeEnum)x.BodypartType).IsBone()).ToList())
        {
            IBone ibone = (IBone)BodypartPrototypes.Get(bone.Id);
            ibone.PostLoadProcessing(null, bone);
            foreach (BodypartInternalInfos info in bone.BodypartInternalInfosInternalPart)
            {
                IBodypart part = BodypartPrototypes.Get(info.BodypartProtoId);
                part.LinkBone(
                    ibone,
                    new BodypartInternalInfo(info.HitChance, info.IsPrimaryOrganLocation, info.ProximityGroup));
            }
        }

        // Link bodyparts
        foreach (BodypartProto part in bpprotos.Where(x => x.IsOrgan == 0 && !((BodypartTypeEnum)x.BodypartType).IsBone())
                                     .ToList())
        {
            IBodypart thisPart = BodypartPrototypes.Get(part.Id);
            if (part.BodypartProtoBodypartProtoUpstreamChildNavigation.Count <= 0)
            {
                continue;
            }

            IBodypart targetUpstream =
                BodypartPrototypes.Get(part.BodypartProtoBodypartProtoUpstreamChildNavigation.First().Parent);
            if (targetUpstream != null)
            {
                thisPart.LinkUpstream(targetUpstream);
            }
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        ConsoleUtilities.WriteLine("\nLoading #5Body Protos#0...");
#if DEBUG
        sw.Restart();
#endif
        Dictionary<IBodyPrototype, BodyProto> bodyStaging = new();
        List<BodyProto> bodies = (from body in FMDB.Context.BodyProtos
                                       .Include(x => x.BodyProtosAdditionalBodyparts)
                                       .Include(x => x.BodypartGroupDescribersBodyProtos)
                                       .Include(x => x.MoveSpeeds)
                                       .Include(x => x.WearSizeParameter)
                                       .Include(x => x.BodyProtosPositions)
                                  select body)
                     .AsNoTracking()
                     .ToList();
        foreach (BodyProto dbbody in bodies)
        {
            BodyPrototype body = new(dbbody, this);
            _bodyPrototypes.Add(body);
            bodyStaging[body] = dbbody;
        }

#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = bodies.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Body Prototype" : "Body Prototypes");

        ConsoleUtilities.WriteLine("\n#ELinking Bodyparts...#0");
        foreach (BodypartProto part in bpprotos)
        {
            BodypartPrototypes.Get(part.Id).SetBodyProto(BodyPrototypes.Get(part.BodyId));
        }

        ConsoleUtilities.WriteLine("#EFinalising Bodyparts...#0");
        foreach (IBodyPrototype body in BodyPrototypes)
        {
            body.FinaliseBodyparts(bodyStaging[body]);
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        ConsoleUtilities.WriteLine("\nLoading #5Limbs#0...");
#if DEBUG
        sw.Restart();
#endif
        List<Models.Limb> limbs = (from limb in FMDB.Context.Limbs
                                      .Include(x => x.LimbsSpinalParts)
                                      .Include(x => x.LimbsBodypartProto)
                                   select limb).ToList();
        foreach (Models.Limb limb in limbs)
        {
            _limbs.Add(new Limb(limb, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = limbs.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Limb" : "Limbs");

        ConsoleUtilities.WriteLine("#EFinalising Bodypart Group Describers...#0");
        foreach (KeyValuePair<IBodypartGroupDescriber, BodypartGroupDescriber> item in bodypartStagingTable)
        {
            item.Key.FinaliseLoad(item.Value, this);
        }

        ConsoleUtilities.WriteLine("#ADone finalising Bodypart Group Describers...#0");

        foreach (var prototype in BodyPrototypes.OfType<BodyPrototype>())
        {
			prototype.InvalidateCachedBodyparts();
        }
    }

    void IFuturemudLoader.LoadBodypartShapes()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Bodypart Shapes#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.BodypartShape> shapes = (from shape in FMDB.Context.BodypartShapes.AsNoTracking()
                                             select shape).ToList();

        foreach (Models.BodypartShape shape in shapes)
        {
            _bodypartShapes.Add(new BodypartShape(shape, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = _bodypartShapes.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Bodypart Shape" : "Bodypart Shapes");
    }

    void IFuturemudLoader.LoadClans()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Clans#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Clan> clans = (from clan in FMDB.Context.Clans
                                      .Include(x => x.ClansAdministrationRooms)
                                      .Include(x => x.ClansHallRooms)
                                      .Include(x => x.ClansTreasuryRooms)
                                      .Include(x => x.Ranks)
                                      .ThenInclude(x => x.RanksAbbreviations)
                                      .Include(x => x.Ranks)
                                      .ThenInclude(x => x.RanksPaygrades)
                                      .Include(x => x.Ranks)
                                      .ThenInclude(x => x.RanksTitles)
                                      .Include(x => x.Paygrades)
                                      .Include(x => x.Appointments)
                                      .ThenInclude(x => x.AppointmentsAbbreviations)
                                      .Include(x => x.Appointments)
                                      .ThenInclude(x => x.AppointmentsTitles)
                                      .Include(x => x.ClanBudgets)
                                      .ThenInclude(x => x.ClanBudgetTransactions)
                                      .Include(x => x.ExternalClanControlsLiegeClan)
                                      .AsSplitQuery()
                                      .AsNoTracking()
                            select clan).ToList();

        List<Models.ClanMembership> memberships = (from membership in FMDB.Context.ClanMemberships
                                                  .Include(x => x.ClanMembershipsAppointments)
                                                  .Include(x => x.ClanMembershipsBackpay)
                                                  .AsNoTracking()
                                                   select membership
            ).ToList();

#if DEBUG
        ConsoleUtilities.WriteLine($"#E...Creating Clan objects#0 [#2{sw.ElapsedMilliseconds}ms#0]");
#endif
        Dictionary<IClan, Clan> staging = new();
        foreach (Clan clan in clans)
        {
            IClan newClan = Community.Clan.ClanFactory.LoadClan(clan, this);
            _clans.Add(newClan);
            staging.Add(newClan, clan);
        }

#if DEBUG
        ConsoleUtilities.WriteLine($"#E...Finalising Load of Clans#0 [#2{sw.ElapsedMilliseconds}ms#0]");
#endif
        foreach (KeyValuePair<IClan, Clan> clan in staging)
        {
            clan.Key.FinaliseLoad(clan.Value, memberships, loadElections: false);
        }

#if DEBUG
        ConsoleUtilities.WriteLine($"#E...Loading External Controls#0 [#2{sw.ElapsedMilliseconds}ms#0]");
#endif
        IQueryable<Models.ExternalClanControl> externals = from external
                            in FMDB.Context.ExternalClanControls
                                   .Include(x => x.ExternalClanControlsAppointments)
                                   .AsNoTracking()
                                                           select external;

        foreach (Models.ExternalClanControl external in externals)
        {
            new ExternalClanControl(external, this);
        }
        // Resuming an overdue election may immediately install holders or start a vacancy ballot.
        // All confirming offices and reserved external slots must exist before that can happen.
        foreach (var clan in staging.Keys)
        {
            clan.LoadElections();
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = clans.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Clan" : "Clans");
        count = externals.Count();
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count,
            count == 1 ? "External Clan Control" : "External Clan Controls");
    }

    void IFuturemudLoader.LoadColours()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Colours#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Colour> colours = FMDB.Context.Colours.AsNoTracking().ToList();
        foreach (Models.Colour colour in colours)
        {
            _colours.Add(new Colour(colour, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = _colours.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Colour" : "Colours");
    }

    void IFuturemudLoader.LoadTags()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Tags#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif

        List<Models.Tag> tags = (from tag in FMDB.Context.Tags
                                 select tag).ToList();

        Dictionary<Models.Tag, ILoadingTag> staging = new();
        foreach (Models.Tag tag in tags)
        {
            Tag newTag = new(tag, this);
            staging.Add(tag, newTag);
            _tags.Add(newTag);
        }

        foreach (KeyValuePair<Models.Tag, ILoadingTag> tag in staging)
        {
            tag.Value.FinaliseLoad(tag.Key);
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = tags.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Tag" : "Tags");
    }

    void IFuturemudLoader.LoadWearProfiles()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Wear Profiles#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.WearProfile> profiles = (from profile in FMDB.Context.WearProfiles.AsNoTracking()
                                             select profile).ToList();
        foreach (Models.WearProfile profile in profiles)
        {
            _wearProfiles.Add(WearProfile.LoadWearProfile(profile, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = _wearProfiles.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Wear Profile{1}.", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadGameItemComponentProtos()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Game Item Component Protos#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.GameItemComponentProto> protos = (from proto in FMDB.Context.GameItemComponentProtos
                                        .Include(x => x.EditableItem)
                                        .AsNoTracking()
                                                      select proto).ToList();
        foreach (Models.GameItemComponentProto proto in protos)
        {
            var component = GameItemComponentManager.GetProto(proto, this);
            if (component is null)
            {
                throw new InvalidOperationException(
                    $"Game item component prototype #{proto.Id:N0} ({proto.Name}) has the unregistered type " +
                    $"'{proto.Type}'. Recreate that retired component definition with a supported component type.");
            }

            _itemComponentProtos.Add(component);
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = _itemComponentProtos.Count();
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count,
            count == 1 ? "Game Item Component Proto" : "Game Item Component Protos");
    }

    void IFuturemudLoader.LoadGameItemProtos()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Game Item Protos#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.GameItemProto> protos = (from proto in FMDB.Context.GameItemProtos
                                        .Include(x => x.EditableItem)
                                        .Include(x => x.GameItemProtosDefaultVariables)
                                        .Include(x => x.GameItemProtosTags)
                                        .Include(x => x.GameItemProtosGameItemComponentProtos)
                                        .Include(x => x.GameItemProtosOnLoadProgs)
                                        .Include(x => x.ExtraDescriptions)
                                        .AsNoTracking()
                                             select proto).ToList();
        foreach (Models.GameItemProto proto in protos)
        {
            _itemProtos.Add(new GameItemProto(proto, this));
        }

        // Special Game Item Protos
        // TODO: Make a programmatic way to do this
        foreach (
            Type type in
            GetAllTypes().Where(x => x.IsSubclassOf(typeof(GameItemComponentProto))))
        {
            MethodInfo method = type.GetMethod("InitialiseItemType", BindingFlags.Public | BindingFlags.Static);
            method?.Invoke(null, new object[] { this });
        }
        //CurrencyGameItemComponentProto.ItemPrototype = _itemProtos.Single(x => x.IsItemType<CurrencyGameItemComponentProto>());
        // End Special Section

        StaticConfiguration config =
            FMDB.Context.StaticConfigurations
                .AsNoTracking()
                .FirstOrDefault(x => x.SettingName == "TooManyItemsGameItemGroup");

        if (config != null)
        {
            GameItemProto.TooManyItemsGroup = _itemGroups.Get(long.Parse(config.Definition));
        }

        config =
            FMDB.Context.StaticConfigurations
                .AsNoTracking()
                .FirstOrDefault(x => x.SettingName == "DefaultItemHealthStrategy");

        if (config != null)
        {
            GameItemProto.DefaultItemHealthStrategy = _healthStrategies.Get(long.Parse(config.Definition));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = _itemProtos.Count();
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Game Item Proto" : "Game Item Protos");
    }

    void IFuturemudLoader.LoadOutfitTemplates()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Outfit Templates#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        var templates = FMDB.Context.OutfitTemplates
                            .Include(x => x.OutfitTemplateItems)
                            .AsNoTracking()
                            .ToList();
        foreach (var template in templates)
        {
            _outfitTemplates.Add(new TemplateOutfit(template, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = _outfitTemplates.Count();
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Outfit Template" : "Outfit Templates");
    }

    void IFuturemudLoader.LoadVehiclePrototypes()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Vehicle Prototypes#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.VehicleProto> protos = (from proto in FMDB.Context.VehicleProtos
                                            .Include(x => x.EditableItem)
                                            .Include(x => x.Compartments)
											.Include(x => x.CompartmentLinks)
                                            .Include(x => x.OccupantSlots)
                                            .Include(x => x.ControlStations)
                                            .Include(x => x.MovementProfiles).ThenInclude(x => x.PropulsionProfiles)
	                                            .ThenInclude(x => x.RiderStaminaModifiers)
                                            .Include(x => x.AccessPoints)
                                            .Include(x => x.CargoSpaces)
                                            .Include(x => x.InstallationPoints)
                                            .Include(x => x.TowPoints)
                                            .Include(x => x.DamageZones).ThenInclude(x => x.Effects)
                                            .AsNoTracking()
                                            select proto).ToList();
        foreach (Models.VehicleProto proto in protos)
        {
            _vehiclePrototypes.Add(new VehiclePrototype(proto, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = _vehiclePrototypes.Count();
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Vehicle Prototype" : "Vehicle Prototypes");
    }

    void IFuturemudLoader.LoadVehicles()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Vehicles#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Vehicle> vehicles = (from vehicle in FMDB.Context.Vehicles
										 .Include(x => x.Compartments)
                                         .Include(x => x.Occupancies)
                                         .Include(x => x.AccessStates)
                                         .Include(x => x.AccessPoints).ThenInclude(x => x.Locks)
                                         .Include(x => x.CargoSpaces)
                                         .Include(x => x.Installations)
                                         .Include(x => x.SourceTowLinks)
                                         .Include(x => x.TargetTowLinks)
                                         .Include(x => x.DamageZones).ThenInclude(x => x.Wounds)
										 .Include(x => x.Dockings)
                                         .AsSplitQuery()
                                         .AsNoTracking()
                                         select vehicle).ToList();
        var repairedProjectionLinks = 0;
        foreach (Models.Vehicle vehicle in vehicles)
        {
            var newVehicle = new MudSharp.Vehicles.Vehicle(vehicle, this);
            _vehicles.Add(newVehicle);
			if (!newVehicle.EnsureExteriorProjectionLink(out var projectionRepaired, out var projectionReason))
			{
				ConsoleUtilities.WriteLine(
					$"#1Warning: Vehicle #{newVehicle.Id:N0} ({newVehicle.Name}) has an invalid exterior projection link: {projectionReason} Use vehicle audit {newVehicle.Id:N0} recovery.#0");
			}
			else if (projectionRepaired)
			{
				repairedProjectionLinks++;
				ConsoleUtilities.WriteLine(
					$"#3Recovered the missing exterior component link for Vehicle #{newVehicle.Id:N0} ({newVehicle.Name}) from its canonical exterior item ID.#0");
			}

			if (newVehicle.Prototype.Scale == VehicleScale.RoomScale)
			{
				foreach (var compartment in newVehicle.Compartments.Where(x => x.InteriorRoom is null))
				{
					var missingRoom = compartment.InteriorRoomId is null
						? "has no hosted interior room assigned"
						: $"points to missing hosted room #{compartment.InteriorRoomId:N0}";
					ConsoleUtilities.WriteLine(
						$"#1Warning: Vehicle #{newVehicle.Id:N0} ({newVehicle.Name}) compartment {compartment.Name} {missingRoom}. Normal load did not create a replacement; use vehicle audit {newVehicle.Id:N0} interior and vehicle recover {newVehicle.Id:N0} interior fix.#0");
				}
			}

            newVehicle.RecoverInterruptedMovement();
            newVehicle.SynchroniseExteriorItemToLocation();
        }
		if (repairedProjectionLinks > 0)
		{
			SaveManager.Flush();
		}
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = _vehicles.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Vehicle" : "Vehicles");
    }

    void IFuturemudLoader.LoadVehicleHitchLinks()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Vehicle Hitch Links#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.VehicleHitchLink> links = (from link in FMDB.Context.VehicleHitchLinks
                                               .AsNoTracking()
                                               select link).ToList();
        foreach (Models.VehicleHitchLink link in links)
        {
            _vehicleHitchLinks.Add(new MudSharp.Vehicles.VehicleHitchLink(this, link));
        }

        new VehicleHitchService().RecoverPersistentLinks(this);
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = _vehicleHitchLinks.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Vehicle Hitch Link" : "Vehicle Hitch Links");
    }

    void IFuturemudLoader.LoadMagicPortalTopology()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Magic Portal Topology#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.MagicPortalNetwork> networks = FMDB.Context.MagicPortalNetworks
            .Include(x => x.MagicPortalEndpoints)
            .Include(x => x.MagicPortalLinks)
            .AsNoTracking()
            .ToList();
        foreach (Models.MagicPortalNetwork network in networks)
        {
            _magicPortalNetworks.Add(new Magic.MagicPortalNetwork(network, this));
        }

        new Magic.MagicPortalTopologyService().RebuildAll(this);
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = _magicPortalNetworks.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Magic Portal Network" : "Magic Portal Networks");
    }

    void IFuturemudLoader.LoadGameItemSkins()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Game Item Skins#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.GameItemSkin> skins = (from skin in FMDB.Context.GameItemSkins
                                      .Include(x => x.EditableItem)
                                      .AsNoTracking()
                                           select skin).ToList();
        foreach (Models.GameItemSkin skin in skins)
        {
            _itemSkins.Add(new GameItems.GameItemSkin(skin, this));
        }


#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = _itemSkins.Count();
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Game Item Skin" : "Game Item Skins");
    }

    void IFuturemudLoader.LoadImprovementModels()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Improvement Models#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Improver> models = (from model in FMDB.Context.Improvers.AsNoTracking() select model).ToList();
        foreach (Improver model in models)
        {
            _improvementModels.Add(ImprovementModel.LoadModel(model, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = _improvementModels.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Improvement Model{1}", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadTraits()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Trait Definitions#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.TraitDefinition> traits = (from trait in FMDB.Context.TraitDefinitions
                                        .Include(x => x.TraitDefinitionsChargenResources)
                                        .AsNoTracking()
                                               select trait).ToList();
        foreach (Models.TraitDefinition trait in traits)
        {
            _traits.Add(TraitDefinition.LoadTraitDefinition(trait, this));
        }

        foreach (Models.TraitDefinition trait in traits)
        {
            _traits.Get(trait.Id).Initialise(trait);
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = traits.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Trait Definition{1}", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadTraitDecorators()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Trait Decorators#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<TraitDecorator> decorators = (from decorator in FMDB.Context.TraitDecorators.AsNoTracking() select decorator).ToList();
        foreach (TraitDecorator decorator in decorators)
        {
            _traitDecorators.Add(DecoratorBase.GetDecorator(decorator));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = decorators.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Trait Decorator{1}", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadEthnicities()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Ethnicities#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Ethnicity> ethnicities = (from ethnicity in FMDB.Context.Ethnicities
                                                 .Include(x => x.EthnicitiesCharacteristics)
                                                 .Include(x => x.EthnicitiesChargenResources)
                                                 .Include(x => x.EthnicitiesNameCultures)
                                                 .Include(x => x.ChargenAdvicesEthnicities)
                                                 .Include(x => x.PopulationBloodModel)
                                                 .AsNoTracking()
                                              select ethnicity).ToList();
        foreach (Models.Ethnicity ethnicity in ethnicities)
        {
            _ethnicities.Add(new Ethnicity(ethnicity, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = ethnicities.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Ethnicit{1}", count, count == 1 ? "y" : "ies");
    }

    void IFuturemudLoader.LoadNameCultures()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Name Cultures#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.NameCulture> namecultures =
            (from nameculture in FMDB.Context.NameCultures
                                     .Include(x => x.RandomNameProfiles)
                                     .ThenInclude(x => x.RandomNameProfilesDiceExpressions)
                                     .Include(x => x.RandomNameProfiles)
                                     .ThenInclude(x => x.RandomNameProfilesElements)
                                     .AsSplitQuery()
                                     .AsNoTracking()
             select nameculture).ToList();
        foreach (Models.NameCulture nameculture in namecultures)
        {
            _nameCultures.Add(new NameCulture(nameculture, this));
        }

        int count = namecultures.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Name Culture{1}", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadCultures()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Cultures#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif

        List<Models.Culture> cultures = (from culture in FMDB.Context.Cultures
                                            .Include(x => x.CulturesChargenResources)
                                            .Include(x => x.ChargenAdvicesCultures)
                                            .Include(x => x.CulturesNameCultures)
                                         select culture).ToList();
        foreach (Models.Culture culture in cultures)
        {
            _cultures.Add(new Culture(culture, this));
        }

        int count = cultures.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Culture{1}", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadRaces()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Races#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Race> races = (from race in FMDB.Context.Races
                                      .Include(x => x.ChargenAdvicesRaces)
                                      .Include(x => x.RacesChargenResources)
                                      .Include(x => x.RacesAdditionalBodyparts)
                                      .ThenInclude(x => x.Bodypart)
                                      .Include(x => x.RacesAdditionalCharacteristics)
                                      .Include(x => x.RacesWeaponAttacks)
                                      .Include(x => x.RacesAttributes)
									  .Include(x => x.RacesMerits)
                                      .Include(x => x.RacesBreathableGases)
                                      .Include(x => x.RacesBreathableLiquids)
                                      .Include(x => x.RacesEdibleMaterials)
                                      .Include(x => x.RaceEdibleForagableYields)
                                      .Include(x => x.RacesCombatActions)
									  .Include(x => x.NpcSkillPackages)
                                      .AsSplitQuery()
                                      .AsNoTracking()
                                   select race).ToList();
        List<Tuple<Race, Models.Race>> staging = new();

        foreach (Models.Race race in races)
        {
            Race newRace = new(race, this);
            staging.Add(Tuple.Create(newRace, race));
            _races.Add(newRace);
        }

        foreach (Tuple<Race, Models.Race> race in staging)
        {
            race.Item1.LinkParents(race.Item2);
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = staging.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Race{1}", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadProjects()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Projects#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Project> projects = FMDB.Context.Projects
                           .Include(x => x.EditableItem)
                           .Include(x => x.ProjectPhases)
                           .ThenInclude(x => x.ProjectActions)
                           .Include(x => x.ProjectPhases)
                           .ThenInclude(x => x.ProjectLabourRequirements)
                           .ThenInclude(x => x.ProjectLabourImpacts)
                           .Include(x => x.ProjectPhases)
                           .ThenInclude(x => x.ProjectMaterialRequirements)
                           .AsSplitQuery()
                           .AsNoTracking().ToList();

        foreach (Project project in projects)
        {
            _projects.Add(ProjectFactory.LoadProject(project, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = projects.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Project" : "Projects");

        ConsoleUtilities.WriteLine("\nLoading #5Active Projects#0...");
#if DEBUG
        sw.Restart();
#endif
        List<ActiveProject> actives = FMDB.Context.ActiveProjects
                          .Include(x => x.AgricultureProjectContext)
                          .Include(x => x.ActiveProjectLabours)
                          .Include(x => x.ActiveProjectMaterials)
                          .Include(x => x.Characters)
                          .AsNoTracking().ToList();
        foreach (ActiveProject active in actives)
        {
            _activeProjects.Add(ProjectFactory.LoadActiveProject(active, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        count = projects.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Active Project" : "Active Projects");
    }

    void IFuturemudLoader.LoadAgriculture()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Agriculture#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif

        List<AgricultureFieldProfileModel> profiles = FMDB.Context.AgricultureFieldProfiles.AsNoTracking().ToList();
        foreach (var profile in profiles)
        {
            _agricultureFieldProfiles.Add(new MudSharp.Work.Agriculture.AgricultureFieldProfile(profile, this));
        }

        List<AgricultureCropDefinitionModel> crops = FMDB.Context.AgricultureCropDefinitions.AsNoTracking().ToList();
        foreach (var crop in crops)
        {
            _agricultureCropDefinitions.Add(new MudSharp.Work.Agriculture.AgricultureCropDefinition(crop, this));
        }

        List<AgricultureHerdDefinitionModel> herds = FMDB.Context.AgricultureHerdDefinitions.AsNoTracking().ToList();
        foreach (var herd in herds)
        {
            _agricultureHerdDefinitions.Add(new MudSharp.Work.Agriculture.AgricultureHerdDefinition(herd, this));
        }

        List<AgricultureWoodlandDefinitionModel> woodlands = FMDB.Context.AgricultureWoodlandDefinitions.AsNoTracking().ToList();
        foreach (var woodland in woodlands)
        {
            _agricultureWoodlandDefinitions.Add(new MudSharp.Work.Agriculture.AgricultureWoodlandDefinition(woodland, this));
        }

        List<AgricultureOperationModel> operations = FMDB.Context.AgricultureOperations.AsNoTracking().ToList();
        foreach (var operation in operations)
        {
            _agricultureOperations.Add(new MudSharp.Work.Agriculture.AgricultureOperation(operation, this));
        }

        List<AgricultureFieldModel> fields = FMDB.Context.AgricultureFields
                                                   .Include(x => x.AgricultureFieldCrop)
                                                   .Include(x => x.AgricultureFieldHerds)
                                                   .Include(x => x.AgricultureFieldWoodland)
                                                   .AsSplitQuery()
                                                   .AsNoTracking()
                                                   .ToList();
        foreach (var field in fields)
        {
            _agricultureFields.Add(new MudSharp.Work.Agriculture.AgricultureField(field, this));
        }

#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 agriculture profile{1}, #2{2:N0}#0 crop{3}, #2{4:N0}#0 herd{5}, #2{6:N0}#0 woodland definition{7}, #2{8:N0}#0 operation{9}, and #2{10:N0}#0 field{11}.",
            profiles.Count, profiles.Count == 1 ? "" : "s",
            crops.Count, crops.Count == 1 ? "" : "s",
            herds.Count, herds.Count == 1 ? "" : "s",
            woodlands.Count, woodlands.Count == 1 ? "" : "s",
            operations.Count, operations.Count == 1 ? "" : "s",
            fields.Count, fields.Count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadJobs()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Job Listings#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<JobListing> listings = FMDB.Context
                           .JobListings
                           .Include(x => x.ActiveJobs)
                           .AsNoTracking()
                           .ToList();
        foreach (JobListing listing in listings)
        {
            _jobListings.Add(JobListingFactory.Load(listing, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = _jobListings.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Job Listing" : "Job Listings");
    }

    public void ReleasePrimedGameItems()
    {
        _bootTimeCachedGameItems = new Dictionary<long, GameItem>();
    }

    public void PrimeGameItems()
    {
        ConsoleUtilities.WriteLine("Preparing to Cache Game Items...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        _bootTimeCachedGameItems = new Dictionary<long, GameItem>();
        IOrderedQueryable<GameItem> query = FMDB.Context.GameItems
                        .Include(x => x.WoundsGameItem)
                        .Include(x => x.GameItemComponents)
                        .Include(x => x.HooksPerceivables)
                        .Include(x => x.GameItemsMagicResources)
                        .Include(x => x.BodiesGameItems)
                        .Include(x => x.BodiesImplants)
                        .Include(x => x.BodiesProsthetics)
                        .Include(x => x.WoundsLodgedItem)
                        .Include(x => x.RoomsGameItems)
                        .ThenInclude(x => x.Room)
                        .AsSplitQuery()
                        .OrderBy(x => x.Id);
        foreach (GameItem item in query)
        {
            _bootTimeCachedGameItems.Add(item.Id, item);
        }
        var custodyTypes = FMDB.Context.GameItemComponentProtos.AsNoTracking()
			.Where(x => x.Type == "Container" || x.Type == "LockingContainer" || x.Type == "Automation Housing" || x.Type == "AmmoClip" ||
			            x.Type == "Pile" || x.Type == "BatteryPowered" || x.Type == "Bodypart" ||
			            x.Type == "Gun" || x.Type == "BoltAction" || x.Type == "InternalMagazineGun" ||
			            x.Type == "Sheath" || x.Type == "Belt" || x.Type == "Table" ||
			            x.Type == "BatteryCharger" || x.Type == "Fuel Generator" || x.Type == "ImplantContainer" ||
			            x.Type == "ImplantRefrigerator" || x.Type == "Refrigerator" || x.Type == "Dryer" || x.Type == "FoldedPocket" ||
			            x.Type == "CashRegister" || x.Type == "LockingCashRegister" || x.Type == "WashingMachine" || x.Type == "FaxMachine" ||
			            x.Type == "Photocopier" || x.Type == "ShopStall")
            .Select(x => new { x.Id, x.RevisionNumber, x.Type })
            .ToDictionary(x => (x.Id, x.RevisionNumber), x => x.Type);
        IndexLegacyItemCustodyClaims(_bootTimeCachedGameItems.Values, custodyTypes);
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        ConsoleUtilities.WriteLine("Done Caching Game Items.");
    }

    #region IFuturemudLoader Members

    void IFuturemudLoader.LoadCalendars()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Calendars#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Models.Calendar> calendars = (from calendar in FMDB.Context.Calendars.AsNoTracking()
                                           select calendar).ToList();
        foreach (Models.Calendar calendar in calendars)
        {
            _calendars.Add(new Calendar(calendar, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = calendars.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Calendar{1}", count, count == 1 ? "" : "s");
    }

    void IFuturemudLoader.LoadClocks()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Clocks#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        // TODO - this needs to find a new home
        ChangingNeedsModelBase.StaticRealSecondsToInGameSeconds =
            double.Parse(FMDB.Context.StaticConfigurations.Find("RealSecondsToInGameSeconds").Definition);

        List<Models.Clock> clocks = (from clock in FMDB.Context.Clocks
                                        .Include(x => x.Timezones)
                                        .AsNoTracking()
                                     select clock).ToList();
        foreach (Models.Clock clock in clocks)
        {
            _clocks.Add(new Clock(clock, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = clocks.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Clock{1}", count, count == 1 ? "" : "s");
    }

    private Models.CheckTemplate CreateDualWieldCheckTemplate()
    {
        const string name = "Dual Wield Coordination Check";
        var existing = FMDB.Context.CheckTemplates.Include(x => x.CheckTemplateDifficulties)
            .FirstOrDefault(x => x.Name == name);
        if (existing is not null) return existing;
        var ordinary = FMDB.Context.CheckTemplates.Include(x => x.CheckTemplateDifficulties)
            .FirstOrDefault(x => x.Name == "Skill Check" || x.Name == "SkillCheck");
        int[] modifiers = [100, 75, 50, 33, 15, 0, -10, -20, -33, -50, -100];
        var template = new Models.CheckTemplate
        {
            Name = name, CheckMethod = "Standard", ImproveTraits = true,
            CanBranchIfTraitMissing = false, FailIfTraitMissingMode = (short)FailIfTraitMissingType.FailIfAnyMissing
        };
        foreach (var difficulty in Enum.GetValues<Difficulty>())
            template.CheckTemplateDifficulties.Add(new Models.CheckTemplateDifficulty
            {
                Difficulty = (int)difficulty,
                Modifier = ordinary?.CheckTemplateDifficulties.FirstOrDefault(x => x.Difficulty == (int)difficulty)?.Modifier ?? modifiers[(int)difficulty]
            });
        FMDB.Context.CheckTemplates.Add(template);
        return template;
    }

    void IFuturemudLoader.LoadChecks()
    {
        ConsoleUtilities.WriteLine("\nLoading #5Checks#0...");
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        List<Check> checks = (from check in FMDB.Context.Checks
                                        .Include(x => x.CheckTemplate)
                                        .ThenInclude(x => x.CheckTemplateDifficulties)
                                        .AsNoTracking()
                              select check).ToList();
        foreach (Check check in checks)
        {
            ICheck fmcheck = StandardCheck.LoadCheck(check, this);
            _checksIDs[fmcheck.Type] = fmcheck.Id;
            _checks.Add(fmcheck);
        }

        foreach (CheckType checkType in Enum.GetValues<CheckType>())
        {
            if (checkType == CheckType.None)
            {
                continue;
            }

            if (!_checksIDs.ContainsKey(checkType))
            {
                // Existing worlds acquire this optional capability disabled, with a deterministic check.
                // Never use the ordinary missing-check fallback (50% skill check) for entitlement.
                CheckTemplate analysisTemplate = null;
                if (checkType == CheckType.AnalyzeEligibilityCheck)
                {
                    analysisTemplate = FMDB.Context.CheckTemplates
                        .Include(x => x.CheckTemplateDifficulties)
                        .FirstOrDefault(x => x.Name == "Static Check" && x.CheckMethod == "Static");
                    if (analysisTemplate is null ||
                        Enum.GetValues<Difficulty>().Any(d =>
                            !analysisTemplate.CheckTemplateDifficulties.Any(x => x.Difficulty == (int)d && x.Modifier == 0)))
                    {
                        analysisTemplate = new CheckTemplate
                        {
                            Name = "Analyze Eligibility Static Check",
                            CheckMethod = "Static",
                            ImproveTraits = false,
                            CanBranchIfTraitMissing = false,
                            FailIfTraitMissingMode = 1
                        };
                        foreach (var difficulty in Enum.GetValues<Difficulty>())
                        {
                            analysisTemplate.CheckTemplateDifficulties.Add(new CheckTemplateDifficulty
                            {
                                Difficulty = (int)difficulty,
                                Modifier = 0
                            });
                        }
                    }
                }

                Check newCheck = checkType == CheckType.PoisonResistanceCheck
                    ? PoisonResistanceCheckDefaults.Create(FMDB.Context)
                    : new()
                {
                    CheckTemplate =
                        checkType switch
                        {
							CheckType.PeekCheck or CheckType.PeekRevealCheck => CreatePeekCheckTemplate(FMDB.Context, checkType),
							CheckType.MarketAppraisalCheck or CheckType.MarketOutlookCheck =>
								FMDB.Context.CheckTemplates.Include(x => x.CheckTemplateDifficulties)
									.SingleOrDefault(x => x.Name == MarketCheckDefaults.TemplateName(checkType)) ??
								MarketCheckDefaults.CreateTemplate(checkType),
                            CheckType.DualWieldCoordinationCheck => CreateDualWieldCheckTemplate(),
                            CheckType.AnalyzeEligibilityCheck => analysisTemplate,
							CheckType.GuardingExitChallengeCheck or CheckType.GuardingItemChallengeCheck => GuardingCheckDefaults.EnsureTemplate(FMDB.Context),
                            CheckType.WritingComprehendCheck or CheckType.WeatherForecastCapability => FMDB.Context.CheckTemplates.FirstOrDefault(x =>
                                x.Name == "CapabilityCheck" || x.Name == "Capability Check"),
                            _ => FMDB.Context.CheckTemplates.FirstOrDefault(x =>
                                x.Name == "SkillCheck" || x.Name == "Skill Check")

                        } ??
                        FMDB.Context.CheckTemplates.First(),
                    MaximumDifficultyForImprovement = (int)Difficulty.Impossible,
                    Type = (int)checkType,
                    TraitExpression = new Models.TraitExpression
                    {
                        Name = checkType is CheckType.GuardingExitChallengeCheck or CheckType.GuardingItemChallengeCheck
							? $"{checkType} Formula" : $"{checkType.DescribeEnum(true)} Check",
                        Expression = checkType switch
                        {
                            CheckType.BlindFightingCheck => "100",
                            CheckType.AnalyzeEligibilityCheck or CheckType.PeekCheck or CheckType.PeekRevealCheck => "0",
                            CheckType.WritingComprehendCheck or CheckType.HaggleCheck => "variable",
							CheckType.CommercialAppraisalCheck => CommercialAppraisalDefaults.Formula,
							CheckType.MarketAppraisalCheck or CheckType.MarketOutlookCheck => MarketCheckDefaults.Formula(checkType),
                            CheckType.WeatherForecastCapability or CheckType.WeatherForecast or CheckType.DualWieldCoordinationCheck => "0",
							CheckType.GuardingExitChallengeCheck or CheckType.GuardingItemChallengeCheck => "15",
                            CheckType.ClimbTreetoTreeCheck => _checks.FirstOrDefault(x => x.Type == CheckType.ClimbCheck)?.TargetNumberExpression.OriginalFormulaText ?? "50",
                            _ => "50"
                        }
                    }
                };
                FMDB.Context.Checks.Add(newCheck);
                FMDB.Context.TraitExpressions.Add(newCheck.TraitExpression);
                FMDB.Context.SaveChanges();
                _traitExpressions.Add(new TraitExpression(newCheck.TraitExpression, this));
                ICheck fmcheck = StandardCheck.LoadCheck(newCheck, this);
                _checksIDs[fmcheck.Type] = fmcheck.Id;
                _checks.Add(fmcheck);
            }
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = checks.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Check{1}", count, count == 1 ? "" : "s");
        foreach (CheckType value in Enum.GetValues(typeof(CheckType)).OfType<CheckType>())
        {
            if (_checksIDs.ContainsKey(value))
            {
                continue;
            }

            ConsoleUtilities.WriteLine(
                $"#1Warning - no check defined for check type {(int)value:N0} ({Enum.GetName(typeof(CheckType), value)})#0");
        }
    }

    void IFuturemudLoader.LoadTemporalListeners()
    {
		// Payday can run synchronously and flush new NPC tracks. Wait until existing
		// tracks have loaded so the loader never reads those new tracks a second time.
		foreach (var clan in _clans.OfType<Community.Clan>().ToList())
		{
			clan.EnsurePaydayListener();
		}
    }

    void IFuturemudLoader.LoadProgSchedules()
    {
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        ConsoleUtilities.WriteLine("\nLoading #5Prog Schedules#0...");
        List<Models.ProgSchedule> schedules = (from schedule in FMDB.Context.ProgSchedules.AsNoTracking() select schedule).ToList();
        foreach (Models.ProgSchedule schedule in schedules)
        {
            _progSchedules.Add(new ProgSchedule(schedule, this));
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif
        int count = schedules.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0:N0}#0 {1}.", count, count == 1 ? "Prog Schedule" : "Prog Schedules");
    }

    void IFuturemudLoader.LoadCelestials()
    {
#if DEBUG
        Stopwatch sw = new();
        sw.Start();
#endif
        ConsoleUtilities.WriteLine("\nLoading #5Celestials#0...");

        List<Models.Celestial> celestials = (from celestial in FMDB.Context.Celestials.AsNoTracking()
                                             select celestial).ToList();
        foreach (Models.Celestial celestial in celestials)
        {
            switch (celestial.CelestialType)
            {
                case "RailSun":
                case "RailMoon":
                case "ScriptedSun":
                case "ScriptedMoon":
                    _celestialObjects.Add(Celestial.Authored.AuthoredCelestial.Load(celestial, this));
                    continue;
                case "OldSun":
                    throw new ApplicationException(
                        $"Celestial #{celestial.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)} uses deprecated type OldSun, which is no longer supported. Replace it with the modern Sun type before loading this world.");
                case "Sun":
                    _celestialObjects.Add(new NewSun(celestial, this));
                    continue;
                case "PlanetaryMoon":
                    _celestialObjects.Add(new PlanetaryMoon(celestial, this));
                    continue;
                case "PlanetFromMoon":
                    _celestialObjects.Add(new PlanetFromMoon(celestial, this));
                    continue;
                case "SunFromPlanetaryMoon":
                    _celestialObjects.Add(new SunFromPlanetaryMoon(celestial, this));
                    continue;
                default:
                    throw new ApplicationException($"Unknown Celestial type {celestial.CelestialType}.");
            }
        }
#if DEBUG
        sw.Stop();
        ConsoleUtilities.WriteLine($"Duration: #2{sw.ElapsedMilliseconds}ms#0");
#endif

        int count = celestials.Count;
        ConsoleUtilities.WriteLine("Loaded #2{0}#0 Celestial Object{1}", count, count == 1 ? "" : "s");
    }

    #endregion
}
