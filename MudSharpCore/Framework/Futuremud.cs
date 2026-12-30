using Microsoft.EntityFrameworkCore;
using MudSharp.Accounts;
using MudSharp.Arenas;
using MudSharp.Body;
using MudSharp.Body.Disfigurements;
using MudSharp.Body.Traits;
using MudSharp.Body.Traits.Decorators;
using MudSharp.Body.Traits.Improvement;
using MudSharp.Celestial;
using MudSharp.Character.Heritage;
using MudSharp.Character.Name;
using MudSharp.CharacterCreation;
using MudSharp.CharacterCreation.Resources;
using MudSharp.CharacterCreation.Roles;
using MudSharp.Climate;
using MudSharp.Combat;
using MudSharp.Computers;
using MudSharp.Commands.Trees;
using MudSharp.Communication;
using MudSharp.Communication.Language;
using MudSharp.Communication.Language.Scramblers;
using MudSharp.Community;
using MudSharp.Community.Boards;
using MudSharp.Construction;
using MudSharp.Construction.Autobuilder;
using MudSharp.Construction.Boundary;
using MudSharp.Construction.Grids;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Analytics;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Property;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Email;
using MudSharp.Events.Hooks;
using MudSharp.Form.Audio;
using MudSharp.Form.Characteristics;
using MudSharp.Form.Colour;
using MudSharp.Form.Material;
using MudSharp.Traps;
using MudSharp.Framework.Save;
using MudSharp.Framework.Scheduling;
using MudSharp.Framework.Diagnostics;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Size;
using MudSharp.Health;
using MudSharp.Help;
using MudSharp.Magic;
using MudSharp.Movement;
using MudSharp.Network;
using MudSharp.NPC;
using MudSharp.NPC.AI;
using MudSharp.NPC.AI.Groups;
using MudSharp.NPC.Templates;
using MudSharp.PerceptionEngine.Handlers;
using MudSharp.Planes;
using MudSharp.RPG.AIStorytellers;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Dreams;
using MudSharp.RPG.Hints;
using MudSharp.RPG.Knowledge;
using MudSharp.RPG.Law;
using MudSharp.RPG.Merits;
using MudSharp.RPG.ScriptedEvents;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Listeners;
using MudSharp.TimeAndDate.Time;
using MudSharp.Work.Agriculture;
using MudSharp.Vehicles;
using MudSharp.Work.Butchering;
using MudSharp.Work.Crafts;
using MudSharp.Work.Foraging;
using MudSharp.Work.Loot;
using MudSharp.Work.Projects;
using System.Diagnostics;
using System.Numerics;
using System.Reflection;
using System.Threading;

namespace MudSharp.Framework;

public sealed partial class Futuremud : IFuturemud, IDisposable, IRuntimePerformanceMonitorProvider
{
    public static IEnumerable<Type> GetAllTypes()
    {
        Assembly databaseAssembly = Assembly.GetAssembly(typeof(FuturemudDatabaseContext));
        Assembly libraryAssembly = Assembly.GetAssembly(typeof(IFuturemud));
        return new[] { Assembly.GetExecutingAssembly(), databaseAssembly, libraryAssembly }.SelectMany(x =>
            x.GetTypes());
    }

    private readonly Dictionary<string, Func<long, IPerceivable>> _perceivableTypeDictionary =
        new();

    private readonly Dictionary<string, string> _staticConfigurations = new();

    private readonly Dictionary<string, string> _staticStrings = new();

    private MaintenanceModeSetting _maintenanceMode;

    private bool _needsToHalt;

    public Futuremud(IServer server)
    {
        Server = server;
		RuntimePerformanceMonitor = new RuntimePerformanceMonitor(server as IRuntimeNetworkPerformanceSource);
        EffectScheduler = new EffectScheduler(this);

        _allgames.Add(this);

        _actorCommandTrees.Add(PlayerCommandTree.Instance);
        _actorCommandTrees.Add(GuestCommandTree.Instance);
        _actorCommandTrees.Add(GuideCommandTree.Instance);
        _actorCommandTrees.Add(AdminCommandTree.JuniorAdminCommandTree);
        _actorCommandTrees.Add(AdminCommandTree.StandardAdminCommandTree);
        _actorCommandTrees.Add(AdminCommandTree.SeniorAdminCommandTree);
        _actorCommandTrees.Add(AdminCommandTree.HighAdminCommandTree);
        _actorCommandTrees.Add(FounderCommandTree.Instance);
        _actorCommandTrees.Add(NPCCommandTree.Instance);

        // A missing override can use the default in memory during output rendering.
        LanguageScrambler = new WordMaskScrambler(
            () => _staticStrings.GetValueOrDefault(DefaultStaticSettings.LanguageWordMaskSetting));
        ElectronicLanguageScrambler = ElectronicWordMaskScrambler.Instance;

        ClockManager = new ClockManager(this);
        GameItemComponentManager = new GameItemComponentManager();
        Scheduler = new Scheduler(performanceMonitor: RuntimePerformanceMonitor);
        ArenaLifecycleService = new ArenaLifecycleService(this);
        ArenaScheduler = new ArenaScheduler(this, ArenaLifecycleService);
        ArenaObservationService = new ArenaObservationService(this);
        ArenaFinanceService = new ArenaFinanceService();
        ArenaBettingService = new ArenaBettingService(this, ArenaFinanceService, new ArenaBetPaymentService());
        ArenaRatingsService = new ArenaRatingsService(this);
        ArenaNpcService = new ArenaNpcService(this);
        ArenaParticipationService = new ArenaParticipationService(this);
        ArenaCommandService = new ArenaCommandService(this);
        SaveManager = new SaveManager(RuntimePerformanceMonitor);
        HeartbeatManager = new HeartbeatManager(this);
		EnvironmentalMagic = new MudSharp.Magic.Environment.EnvironmentalMagicCoordinator(this,
			regionalGathering: new MudSharp.Magic.Environment.RegionalGatheringCoordinator(this));
		MagicGathering = new MudSharp.Magic.Gathering.MagicGatheringService(this);
		MagicCasting = new MudSharp.Magic.Casting.MagicCastingService(this);
        ProximityEventService = new ProximityEventService();
        EconomyAnalytics = new EconomyAnalyticsService(this);
        ComputerHelpService = new ComputerHelpService();
        ComputerNetworkIdentityService = new ComputerNetworkIdentityService(this);
        ComputerNetworkTunnelService = new ComputerNetworkTunnelService(this);
        ComputerBoardService = new ComputerBoardService(this);
		ComputerMailService = new ComputerMailService(this);
		ComputerFileTransferService = new ComputerFileTransferService(this);
		MediaRecordingService = new MediaRecordingService(this);
		MediaChannelService = new MediaChannelService(this);
		ComputerMediaService = new ComputerMediaService(this);
		ComputerExecutionService = new ComputerExecutionService(this);
		ComputerMediaNetworkService = new ComputerMediaNetworkService(this);

        server?.Bind(_connections, AddConnection);

        ExpressionEngine.Expression.ExpressionError += Expression_ExpressionError;
    }

    private void Expression_ExpressionError(object sender, string e)
    {
        SystemMessage(e, true);
    }

    public string Name => GetStaticString("MudName");

    /// <summary>
    ///     Determines whether or not players can log into the game
    /// </summary>
    public MaintenanceModeSetting MaintenanceMode
    {
        get => _maintenanceMode;
        set
        {
            _maintenanceMode = value;
            using (new FMDB())
            {
                Models.StaticConfiguration dbitem = FMDB.Context.StaticConfigurations.Find("MaintenanceMode");
                if (dbitem == null)
                {
                    dbitem = new Models.StaticConfiguration();
                    FMDB.Context.StaticConfigurations.Add(dbitem);
                }

                dbitem.Definition = ((int)_maintenanceMode).ToString();
                FMDB.Context.SaveChanges();
            }
        }
    }

    public static IEnumerable<IFuturemud> Games => _allgames;

    public void InitialiseTypes()
    {
        Type pType = typeof(IPerceivable);
        foreach (
            Type type in GetAllTypes().Where(x => x.GetInterfaces().Contains(pType)))
        {
            MethodInfo method = type.GetMethod("RegisterPerceivableType", BindingFlags.Static | BindingFlags.Public);
            method?.Invoke(null, new object[] { this });
        }
    }

    public IPerceivable GetPerceivable(string type, long id)
    {
        if (!_perceivableTypeDictionary.ContainsKey(type))
        {
            throw new ApplicationException(
                $"Perceivable Type {type} requested in Futuremud.GetPerceivable with ID {id}");
        }

        return _perceivableTypeDictionary[type](id);
    }

    public T GetPerceivable<T>(long id) where T : class, IPerceivable
    {
        var type = typeof(T).Name == "Room" ? PersistedFrameworkItemReference.RoomType : typeof(T).Name;
        return (T)_perceivableTypeDictionary[type](id);
    }

    public void RegisterPerceivableType(string type, Func<long, IPerceivable> func)
    {
        _perceivableTypeDictionary.Add(type, func);
    }

    public void HaltGameLoop()
    {
        _needsToHalt = true;
    }

    public IAccount LogIn(string loginName, string password, IPlayerController controller)
    {
        var snapshot = AccountSecurityService.ReadCredentials(loginName);
        if (snapshot is null) return null;
#if DEBUG
        // Intentional support impersonation. Never rehash an unverified Debug password.
        return LogInVerified(snapshot, controller, null);
#else
        var check = AccountSecurityService.VerifyCredential(snapshot, password);
        return check.Valid ? LogInVerified(snapshot, controller, check.UpgradedHash) : null;
#endif
    }

    internal IAccount LogInVerified(AccountCredentialSnapshot snapshot, IPlayerController controller, string upgradedHash)
    {
        using (new FMDB())
        {
            var accountLookup = FMDB.Context.Accounts.Find(snapshot.Id);
            if (accountLookup is null || !snapshot.Matches(accountLookup)) return null;
            if (upgradedHash is not null)
            {
                accountLookup.Password = upgradedHash;
                accountLookup.Salt = 0;
            }
            accountLookup.LoginAttempts = 0;
            accountLookup.LoginBlockedUntilUtc = null;
            IAccount account = Accounts.Get(accountLookup.Id);

            Output output = null;
            if (account != null)
            {
                Console.WriteLine("Account " + account.Name.Proper() + " has reconnected.");
                output = new EmoteOutput(new Emote("Account " + account.Name.Proper() + " has logged in.", null));
            }
            else
            {
                account = new Account(accountLookup, this,
                    Authorities.FirstOrDefault(
                        x => x.Id == accountLookup.AuthorityGroupId));
                _accounts.Add(account);

                if (accountLookup.LastLoginIp == null)
                {
                    Console.WriteLine("Account " + account.Name.Proper() + " has been created.");
                    output = new EmoteOutput("Account " + account.Name.Proper() + " has been created.", null);
                }
                else
                {
                    Console.WriteLine("Account " + account.Name.Proper() + " has logged in.");
                    output = new EmoteOutput(
                        new Emote("Account " + account.Name.Proper() + " has logged in.", null));
                }
            }

            SystemMessage(output, true);

            account.PreviousLastLoginTime = accountLookup.LastLoginTime ?? DateTime.MinValue;
            accountLookup.LastLoginTime = DateTime.UtcNow;
            account.LastLoginTime = DateTime.UtcNow;

            accountLookup.LastLoginIp = controller.IPAddress;
            GameStatistics.UpdateActiveAccount(accountLookup);
            //FMDB.Context.sp_LoginIP(controller.IPAddress, accountLookup.Id); // Having issues in Mysql80 with this for some reason
            // TODO: Missing first seen IP date/time
            FMDB.Context.SaveChanges();
            return account;
        }
    }

#nullable enable annotations
    private StartupDiagnostics? _startupDiagnostics;
#nullable restore annotations

	internal FoodAgeClock FoodClock { get; private set; }

    public void StartGameLoop()
    {
        _needsToHalt = false;
        NpcAgentRuntime.Start(this);
		new RPG.Stories.StoryClock(this).Start();

        if (!Server.IsListeningAndResponding)
        {
            Server.Start();
        }

        EmailHelper.Instance.StartEmailThread();
        Thread.Sleep(50);
        try
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[SUCCESS] - MUD is now ready to connect");
            Console.ResetColor();

            Stopwatch totalTime = new();
            Stopwatch sw = new();
            Stopwatch saveStopWatch = new();
            saveStopWatch.Start();
			while (!_needsToHalt)
			{
				totalTime.Restart();
				var collectPerformance = RuntimePerformanceMonitor.Enabled;
				var loopStartedTimestamp = collectPerformance ? Stopwatch.GetTimestamp() : 0L;
				var loopAllocatedBefore = collectPerformance ? GC.GetAllocatedBytesForCurrentThread() : 0L;
				var phaseAllocatedBefore = collectPerformance ? GC.GetAllocatedBytesForCurrentThread() : 0L;

				sw.Restart();
				MudSharp.Server.ExceptionReporter.Operation = "Game loop: Network";
				ProcessNetwork();
				RecordLoopPhase(RuntimeLoopPhase.Network, sw, collectPerformance, phaseAllocatedBefore);
				if (sw.ElapsedMilliseconds > 250)
				{
					Console.ForegroundColor = ConsoleColor.Red;
					Console.WriteLine($"[PERF] - ProcessNetwork took {sw.ElapsedMilliseconds}ms");
					Console.ResetColor();
				}

				phaseAllocatedBefore = collectPerformance ? GC.GetAllocatedBytesForCurrentThread() : 0L;
				sw.Restart();
				MudSharp.Server.ExceptionReporter.Operation = "Game loop: PendingCommands";
				AccountSecurityWorkQueue.ProcessCompleted(this);
				MudSharp.OpenAI.OpenAIHandler.ProcessGptCompletions(this);
				ProcessPendingCommands();
				RecordLoopPhase(RuntimeLoopPhase.PendingCommands, sw, collectPerformance, phaseAllocatedBefore);
                if (sw.ElapsedMilliseconds > 250)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
					Console.WriteLine($"[PERF] - ProcessPendingCommands took {sw.ElapsedMilliseconds}ms");
                    Console.ResetColor();
                }

                phaseAllocatedBefore = collectPerformance ? GC.GetAllocatedBytesForCurrentThread() : 0L;
                sw.Restart();
                MudSharp.Server.ExceptionReporter.Operation = "Game loop: IdlerWarnings";
                WarnIdlers();
				RecordLoopPhase(RuntimeLoopPhase.IdlerWarnings, sw, collectPerformance, phaseAllocatedBefore);
                if (sw.ElapsedMilliseconds > 250)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[PERF] - WarnIdlers took {sw.ElapsedMilliseconds}ms");
                    Console.ResetColor();
                }

                phaseAllocatedBefore = collectPerformance ? GC.GetAllocatedBytesForCurrentThread() : 0L;
                sw.Restart();
                MudSharp.Server.ExceptionReporter.Operation = "Game loop: Clocks";
                ClockManager.UpdateClocks();
				RecordLoopPhase(RuntimeLoopPhase.Clocks, sw, collectPerformance, phaseAllocatedBefore);
                if (sw.ElapsedMilliseconds > 250)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
					Console.WriteLine($"[PERF] - ClockManager.UpdateClocks() took {sw.ElapsedMilliseconds}ms");
                    Console.ResetColor();
                }

                phaseAllocatedBefore = collectPerformance ? GC.GetAllocatedBytesForCurrentThread() : 0L;
                sw.Restart();
                MudSharp.Server.ExceptionReporter.Operation = "Game loop: Scheduler";
                Scheduler.CheckSchedules();
                foreach (var storyteller in AIStorytellers.ToArray()) storyteller.ProcessPendingWork();
                if (!_needsToHalt) NpcAgentRuntime.Process(this);
				RecordLoopPhase(RuntimeLoopPhase.Scheduler, sw, collectPerformance, phaseAllocatedBefore);
                if (sw.ElapsedMilliseconds > 250)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[PERF] - Scheduler.CheckSchedules() took {sw.ElapsedMilliseconds}ms");
                    Console.ResetColor();
                }

                phaseAllocatedBefore = collectPerformance ? GC.GetAllocatedBytesForCurrentThread() : 0L;
                sw.Restart();
                MudSharp.Server.ExceptionReporter.Operation = "Game loop: EffectScheduler";
                EffectScheduler.CheckSchedules();
				RecordLoopPhase(RuntimeLoopPhase.EffectScheduler, sw, collectPerformance, phaseAllocatedBefore);
                if (sw.ElapsedMilliseconds > 250)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[PERF] - EffectScheduler.CheckSchedules() took {sw.ElapsedMilliseconds}ms");
                    Console.ResetColor();
                }

                phaseAllocatedBefore = collectPerformance ? GC.GetAllocatedBytesForCurrentThread() : 0L;
                sw.Restart();
                MudSharp.Server.ExceptionReporter.Operation = "Game loop: LogFlush";
                LogManager.FlushLog();
				RecordLoopPhase(RuntimeLoopPhase.LogFlush, sw, collectPerformance, phaseAllocatedBefore);
                if (sw.ElapsedMilliseconds > 250)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[PERF] - LogManager.FlushLog() took {sw.ElapsedMilliseconds}ms");
                    Console.ResetColor();
                }

                phaseAllocatedBefore = collectPerformance ? GC.GetAllocatedBytesForCurrentThread() : 0L;
                sw.Restart();
                MudSharp.Server.ExceptionReporter.Operation = "Game loop: DeadConnections";
                ClearDeadConnections();
				RecordLoopPhase(RuntimeLoopPhase.DeadConnections, sw, collectPerformance, phaseAllocatedBefore);
                if (sw.ElapsedMilliseconds > 250)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[PERF] - ClearDeadConnections took {sw.ElapsedMilliseconds}ms");
                    Console.ResetColor();
                }

                phaseAllocatedBefore = collectPerformance ? GC.GetAllocatedBytesForCurrentThread() : 0L;
                sw.Restart();
				MudSharp.Server.ExceptionReporter.Operation = "Game loop: Discord";
				MudSharp.Server.MudSharp.FlushBackgroundCrashNotifications();
                if (GetStaticBool("UseDiscordBot"))
                {
                    DiscordConnection.HandleMessages();

                    if (sw.ElapsedMilliseconds > 250)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(
                            $"[PERF] - DiscordConnection.HandleMessages() took {sw.ElapsedMilliseconds}ms");
                        Console.ResetColor();
                    }
                }
				RecordLoopPhase(RuntimeLoopPhase.Discord, sw, collectPerformance, phaseAllocatedBefore);

                if (saveStopWatch.ElapsedMilliseconds > 10000)
                {
                    phaseAllocatedBefore = collectPerformance ? GC.GetAllocatedBytesForCurrentThread() : 0L;
                    sw.Restart();
                    MudSharp.Server.ExceptionReporter.Operation = "Game loop: SaveFlush";
                    SaveManager.Flush();
					RecordLoopPhase(RuntimeLoopPhase.SaveFlush, sw, collectPerformance, phaseAllocatedBefore);
                    if (sw.ElapsedMilliseconds > 250)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"[PERF] - SaveManager.Flush() took {sw.ElapsedMilliseconds}ms");
                        Console.ResetColor();
                    }

                    saveStopWatch.Restart();
                }

                sw.Stop();
                totalTime.Stop();
                _startupDiagnostics?.FirstIterationComplete();
                //#if DEBUG
                //#else
                if (totalTime.ElapsedMilliseconds < 250)
                {
                    long milliseconds = 250 - totalTime.ElapsedMilliseconds;
                    totalTime.Start();
                    TimeSpan pathfindingBudget = TimeSpan.FromMilliseconds(Math.Min(milliseconds, 3));
					phaseAllocatedBefore = collectPerformance ? GC.GetAllocatedBytesForCurrentThread() : 0L;
                    sw.Restart();
                    MudSharp.Server.ExceptionReporter.Operation = "Game loop: Pathfinding";
                    ExitManager.PathfindingService.DoIdleWork(pathfindingBudget);
                    if (sw.ElapsedMilliseconds > 50)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.WriteLine($"[PERF] - PathfindingService.DoIdleWork() took {sw.ElapsedMilliseconds}ms");
                        Console.ResetColor();
                    }

                    milliseconds = Math.Max(0, milliseconds - sw.ElapsedMilliseconds);
					RecordLoopPhase(RuntimeLoopPhase.Pathfinding, sw, collectPerformance, phaseAllocatedBefore);
					phaseAllocatedBefore = collectPerformance ? GC.GetAllocatedBytesForCurrentThread() : 0L;
					sw.Restart();
                    MudSharp.Server.ExceptionReporter.Operation = "Game loop: LazyLoad";
                    SaveManager.FlushLazyLoad(TimeSpan.FromMilliseconds(milliseconds));
					RecordLoopPhase(RuntimeLoopPhase.LazyLoad, sw, collectPerformance, phaseAllocatedBefore);
                }

				// Let a committed NPC reservation interrupt only spare sleep time.
				// Leave a little headroom for revalidation before the next network poll.
				var idleTicks = _needsToHalt ? 0L :
					NpcAgentRuntime.ProcessIdle(this, 245 - (int)totalTime.ElapsedMilliseconds);
                totalTime.Stop();
				if (collectPerformance)
				{
					RuntimePerformanceMonitor.RecordLoopIteration(
						Stopwatch.GetTimestamp() - loopStartedTimestamp - idleTicks,
						GC.GetAllocatedBytesForCurrentThread() - loopAllocatedBefore,
						totalTime.ElapsedTicks - idleTicks >= Stopwatch.Frequency / 4);
				}
                //#endif
                Thread.Sleep(Math.Max(1, 250 - (int)totalTime.ElapsedMilliseconds));
			}

			NpcAgentRuntime.Stop(this);
			(ServerMaintenance as ServerMaintenanceService)?.Stop();
			ForceOutgoingMessages();
			LinearRouteMovement.MaterialiseAllForShutdown(this);
			RouteVehicleMovementStrategy.MaterialiseAllForShutdown(this);
			InfluenceRuntime?.Checkpoint();
			FoodClock?.Checkpoint();
			// A periodic save may still hold up to a minute of elapsed time on a quiet owner.
			MudSharp.Server.ExceptionReporter.Operation = "Game loop: Save effect durations";
			EffectScheduler.SaveScheduledEffectDurations();
            MudSharp.Server.ExceptionReporter.Operation = "Game loop: SaveFlush";
            SaveManager.Flush();
			LogManager.CloseCustomLogs();
        }
        finally
        {
            using (new FMDB())
            {
                DateTime time = DateTime.UtcNow;
                foreach (Models.Character dbchar in Characters.SelectNotNull(ch => FMDB.Context.Characters.Find(ch.Id)))
                {
                    dbchar.LastLogoutTime = time;
                }

                FMDB.Context.SaveChanges();
            }
        }
    }

	private void RecordLoopPhase(RuntimeLoopPhase phase, Stopwatch stopwatch, bool collectPerformance,
		long allocatedBefore)
	{
		if (!collectPerformance)
		{
			return;
		}

		RuntimePerformanceMonitor.RecordLoopPhase(phase, stopwatch.ElapsedTicks,
			GC.GetAllocatedBytesForCurrentThread() - allocatedBefore);
	}

    public IAccount TryAccount(long accountid)
    {
        if (_accounts.Any(x => x.Id == accountid))
        {
            return _accounts.Get(accountid);
        }

        using (new FMDB())
        {
            Models.Account dbaccount = FMDB.Context.Accounts.Find(accountid);
            if (dbaccount is null)
            {
                return null;
            }

            Account newAccount = new(dbaccount, this,
                Authorities.FirstOrDefault(x => x.Id == dbaccount.AuthorityGroupId));
            _accounts.Add(newAccount);

            return newAccount;
        }
    }

    public IAccount TryAccount(Models.Account account)
    {
        if (_accounts.Any(x => x.Id == account.Id))
        {
            return _accounts.Get(account.Id);
        }

        Account newAccount = new(account, this,
            Authorities.FirstOrDefault(x => x.Id == account.AuthorityGroupId));
        _accounts.Add(newAccount);

        return newAccount;
    }

    public ICharacter TryPlayerCharacterByName(string name)
    {
        CharacterPersonalNameLookup result =
            _cachedPersonalNames.GetByPersonalName(name);
        if (result is null)
        {
            return null;
        }

        return TryGetCharacter(result.Id, true);
    }

    private void CheckNewPlayerHints()
    {
        foreach (ICharacter character in Characters)
        {
            if (character.OutputHandler.QuietMode)
            {
                continue;
            }

            if (!character.Account.HintsEnabled)
            {
                continue;
            }

            NewPlayerHintsShown effect = character.CombinedEffectsOfType<NewPlayerHintsShown>().FirstOrDefault();
            if (effect is null)
            {
                effect = new NewPlayerHintsShown(character);
                effect.LastHintShown = DateTime.UtcNow;
                character.AddEffect(effect);
            }

            if ((DateTime.UtcNow - effect.LastHintShown) < TimeSpan.FromMinutes(15))
            {
                continue;
            }

            INewPlayerHint hint = NewPlayerHints
                .Where(x => !effect.ShownHintIds.Contains(x.Id))
                .Where(x => x.FilterProg?.ExecuteBool(character) != false)
                .OrderByDescending(x => x.Priority)
                .WhereMax(x => x.Priority)
                .GetRandomElement();
            if (hint is null)
            {
                continue;
            }

            character.OutputHandler.Send($"#G[Hint]#0 {hint.Text}".SubstituteANSIColour().Wrap(character.InnerLineFormatLength));
            if (!hint.CanRepeat)
            {
                effect.ShownHintIds.Add(hint.Id);
            }

            effect.LastHintShown = DateTime.UtcNow;
            character.EffectsChanged = true;
            continue;
        }
    }

    public void PreloadAccounts()
    {
        ConsoleUtilities.WriteLine("\nPreloading #5Accounts#0...");
        using (new FMDB())
        {
            foreach (Models.Account dbaccount in FMDB.Context.Accounts.ToList())
            {
                if (_accounts.Has(dbaccount.Id))
                {
                    continue;
                }

                Account newAccount = new(dbaccount, this,
                    Authorities.FirstOrDefault(x => x.Id == dbaccount.AuthorityGroupId));
                _accounts.Add(newAccount);
            }
        }
        ConsoleUtilities.WriteLine($"Preloaded #2{_accounts.Count:N0}#0 Accounts...");
    }

    public IEnumerable<ICharacter> LoadAllPlayerCharacters()
    {
        List<ICharacter> loadedPCs = new();
        HashSet<long> onlinePCIDs = Characters.Select(x => x.Id).Concat(_cachedActors.Select(x => x.Id)).Distinct().ToHashSet();
        using (new FMDB())
        {
            List<long> PCsToLoad =
                FMDB.Context.Characters.Where(
                        x => !x.IsArchived && !x.NpcsCharacter.Any() && x.Guest == null && !onlinePCIDs.Contains(x.Id))
                    .OrderBy(x => x.Id)
                    .Select(x => x.Id)
                    .ToList();
            foreach (long pc in PCsToLoad)
            {
                ICharacter character = TryGetCharacter(pc, true); // This will add to the cache
                if (character is null) continue;
                character.Register(new NonPlayerOutputHandler());
                loadedPCs.Add(character);
            }
        }

        Console.WriteLine($"Loaded {loadedPCs.Count} offline PCs", true);
        return loadedPCs;
    }

    private record CharacterPersonalNameLookup : IHavePersonalName
    {
        public IPersonalName PersonalName { get; init; }
        public long Id { get; init; }
    }

    public void PreloadCharacterNames()
    {
        ConsoleUtilities.WriteLine("\nPreloading #5Character Name Lookups#0...");
        using (new FMDB())
        {
            foreach (Models.Character dbcharacter in FMDB.Context.Characters
                .Where(x => x.AccountId.HasValue)
                .OrderByDescending(x => x.Status == (int)CharacterStatus.Active)
                .ThenBy(x => x.TotalMinutesPlayed)
                .ToList())
            {
                _cachedPersonalNames.Add(new CharacterPersonalNameLookup
                {
                    PersonalName = new PersonalName(XElement.Parse(dbcharacter.NameInfo).Element("PersonalName").Element("Name"), this),
                    Id = dbcharacter.Id
                });
            }
        }

        ConsoleUtilities.WriteLine($"Preloaded #2{_cachedPersonalNames.Count:N0}#0 Character Names...");
    }

    private void AddConnection(IPlayerConnection connection)
    {
        connection.Bind(new FuturemudControlContext(connection, this));
        if (connection.State == ConnectionState.Closed)
        // If this occurs, there has been an exception while initialising the player connection
        {
            return;
        }

		_connections.Add(connection);
    }

    ~Futuremud()
    {
        Dispose(false);
    }

    #region System Messaging

    /// <summary>
    ///     Send a text message to every player character in game who meets the criteria specified in the filter function
    /// </summary>
    /// <param name="message">The message to be sent</param>
    /// <param name="filterFunc">The filter function to be applied to characters</param>
    public void SystemMessage(string message, Func<ICharacter, bool> filterFunc)
    {
        string realMessage = $"{"[System Message]".Colour(Telnet.Green)} {message}\n";
        foreach (ICharacter person in Actors.Where(filterFunc))
        {
            person.OutputHandler?.Send(realMessage, nopage: true);
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[System Message] {message.RawText()}");
        Console.ResetColor();
    }

    public void DebugMessage(string message)
    {
        string realMessage = $"{"[Debug Message]".Colour(Telnet.BoldCyan)} {message}\n";
        foreach (ICharacter person in Actors.Where(x => x.AffectedBy<DebugMode>()))
        {
            person.OutputHandler?.Send(realMessage, nopage: true);
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"[Debug Message] {message.RawText()}");
        Console.ResetColor();
    }

    /// <summary>
    ///     Send a text message to every player character in game, with a filter for admin-only messages
    /// </summary>
    /// <param name="message">The message to be sent</param>
    /// <param name="adminonly">If true, only sends to admin avatars. Otherwise sends to all players</param>
    public void SystemMessage(string message, bool adminonly = false)
    {
        if (adminonly)
        {
            SystemMessage(message, character => character.IsAdministrator());
        }
        else
        {
            SystemMessage(message, character => true);
        }
    }

    /// <summary>
    ///     Send an Output to the OutputHandler every player character in game who meets the criteria specified in the filter
    ///     function
    /// </summary>
    /// <param name="message">An Output to be handled by the character's OutputHandler</param>
    /// <param name="filterFunc">The filter function to be applied to characters</param>
    public void SystemMessage(IOutput message, Func<ICharacter, bool> filterFunc)
    {
        string systemMessage = "[System Message] ".Colour(Telnet.Green);
        foreach (ICharacter person in Actors.Where(x => filterFunc(x) && message.ShouldSee(x)))
        {
            person.OutputHandler?.Send($"{systemMessage}{message.ParseFor(person)}", nopage: true);
        }
    }

    /// <summary>
    ///     Send an Output to the OutputHandler every player character in game, with a filter for admin-only messages
    /// </summary>
    /// <param name="message">An Output to be handled by the character's OutputHandler</param>
    /// <param name="adminonly">If true, only sends to admin avatars. Otherwise sends to all players</param>
    public void SystemMessage(IOutput message, bool adminonly = false)
    {
        if (adminonly)
        {
            SystemMessage(message, character => character.IsAdministrator());
        }
        else
        {
            SystemMessage(message, character => true);
        }
    }

    #endregion

    #region Special Add Methods

    public void AddGuest(ICharacter character)
    {
        _guests.Add(character);
    }

    public void Add(ITrack track)
    {
        _tracks.Add(track);
    }

    public void Add(IMoveSpeed speed)
    {
        _moveSpeeds.Add(speed);
    }

    public void Add(IImprovementModel model)
    {
        _improvementModels.Add(model);
    }
    public void Add(ICurrency currency)
    {
        _currencies.Add(currency);
    }

    public void Add(ICoin coin)
    {
        _coins.Add(coin);
    }
    public void Add(IChannel channel)
    {
        _channels.Add(channel);
    }

    public void Add(IAuxiliaryCombatAction action)
    {
        _auxiliaryCombatActions.Add(action);
    }

    public void Add(IManualCombatCommand command)
    {
        _manualCombatCommands.Add(command);
        ManualCombatCommandRegistry.Rebuild(this);
    }

    public void Add(IBoard board)
    {
        _boards.Add(board);
    }

    public void Add(IBodypartShape shape)
    {
        _bodypartShapes.Add(shape);
    }

    public void Add(IBodypartGroupDescriber describer)
    {
        _bodypartGroupDescriptionRules.Add(describer);
    }

    public void Add(INPCSpawner spawner)
    {
        _npcSpawners.Add(spawner);
    }

    public void Add(IJobListing listing)
    {
        _jobListings.Add(listing);
    }

    public void Add(IActiveJob job)
    {
        _activeJobs.Add(job);
    }

    public void Add(IGameItemSkin skin)
    {
        _itemSkins.Add(skin);
    }

    public void Add(IAuctionHouse house)
    {
        _auctionHouses.Add(house);
    }

    public void Add(IProperty property)
    {
        _properties.Add(property);
    }

    public void Add(IEstate estate)
    {
        _estates.Add(estate);
    }

    public void Add(IBank bank)
    {
        _banks.Add(bank);
    }

    public void Add(IBankAccount account)
    {
        _bankAccounts.Add(account);
    }

    public void Add(IBankAccountType type)
    {
        _bankAccountTypes.Add(type);
    }

    public void Add(IDream dream)
    {
        _dreams.Add(dream);
    }

    public void Add(IPatrol patrol)
    {
        _patrols.Add(patrol);
    }

    public void Add(IMagicSpell spell)
    {
        _magicSpells.Add(spell);
    }

    public void Add(INameCulture culture)
    {
        _nameCultures.Add(culture);
    }

    public void Add(ICulture culture)
    {
        _cultures.Add(culture);
    }

    public void Add(IRace race)
    {
        _races.Add(race);
    }

    public void Add(IRandomNameProfile profile)
    {
        _randomNameProfiles.Add(profile);
    }

    public void Add(ILineOfCreditAccount account)
    {
        _lineOfCreditAccounts.Add(account);
    }

    public void Add(ICombatArena arena)
    {
        _combatArenas.Add(arena);
    }

    public void Add(IElection election)
    {
        _elections.Add(election);
    }

    public void Add(ILanguage language)
    {
        _languages.Add(language);
    }

	public void Add(ISignedLanguage language)
	{
		_signedLanguages.Add(language);
	}

    public void Add(IAccent accent)
    {
        _accents.Add(accent);
    }

    public void Add(IDrawing drawing)
    {
        _drawings.Add(drawing);
    }

    public void Add(ILegalAuthority item)
    {
        _legalAuthorities.Add(item);
    }

    public void Add(ILegalClass item)
    {
        _legalClasses.Add(item);
    }

    public void Add(IEnforcementAuthority item)
    {
        _enforcementAuthorities.Add(item);
    }

    public void Add(ILaw law)
    {
        _laws.Add(law);
    }

    public void Add(IWitnessProfile profile)
    {
        _witnessProfiles.Add(profile);
    }

    public void Add(ICrime crime)
    {
        _crimes.Add(crime);
    }

    public void Add(IGroupAITemplate item)
    {
        _groupAITemplates.Add(item);
    }

    public void Add(IGroupAI item)
    {
        _groupAIs.Add(item);
    }

    public void Add(ITerrain terrain)
    {
        _terrains.Add(terrain);
    }

    public void Add(IGrid grid)
    {
        _grids.Add(grid);
    }

    public void Add(IDisfigurementTemplate template)
    {
        _disfigurementTemplates.Add(template);
    }

    public void Add(IActiveProject project)
    {
        _activeProjects.Add(project);
    }

    public void Add(IProject project)
    {
        _projects.Add(project);
    }

    public void Add(IShop shop)
    {
        _shops.Add(shop);
    }

    public void Add(IStable stable)
    {
        _stables.Add(stable);
    }

    public void Add(IHospital hospital)
    {
        _hospitals.Add(hospital);
    }

    public void Add(IEconomicZone zone)
    {
        _economicZones.Add(zone);
    }

    public void Add(IArea area)
    {
        _areas.Add(area);
    }

    public void Add(IClimateModel model)
    {
        _climateModels.Add(model);
    }

    public void Add(IRegionalClimate climate)
    {
        _regionalClimates.Add(climate);
    }

    public void Add(ISeason season)
    {
        _seasons.Add(season);
    }

    public void Add(IWeatherEvent weather)
    {
        _weatherEvents.Add(weather);
    }

    public void Add(IWeatherController controller)
    {
        _weatherControllers.Add(controller);
    }

    public void Add(ITraitExpression item)
    {
        _traitExpressions.Add(item);
    }

    public void Add(IWeaponAttack attack)
    {
        _weaponAttacks.Add(attack);
    }

    public void Add(IMagicSchool school)
    {
        _magicSchools.Add(school);
        MudSharp.Commands.Modules.MagicModule.EnsureMagicSchoolVerbRegistered(school.SchoolVerb);
    }

    public void Add(IMagicCapability capability)
    {
        _magicCapabilities.Add(capability);
    }

    public void Add(IMagicPower power)
    {
        _magicPowers.Add(power);
    }

    public void Add(IMagicResource resource)
    {
        _magicResources.Add(resource);
        EnvironmentalMagic?.SourceDefinitionChanged();
    }

    public void Add(IMagicResourceRegenerator regenerator)
    {
        _magicResourceRegenerators.Add(regenerator);
        EnvironmentalMagic?.SourceDefinitionChanged();
    }

    public void Add(IChargenAdvice advice)
    {
        _chargenAdvices.Add(advice);
    }

    public void Add(ICharacterIntroTemplate template)
    {
        _characterIntroTemplates.Add(template);
    }

    public void Add(ICraft craft)
    {
        _crafts.Add(craft);
    }

    public void Add(IPopulationBloodModel model)
    {
        _populationBloodModels.Add(model);
    }

    public void Add(IBloodtype type)
    {
        _bloodtypes.Add(type);
    }

    public void Add(IBloodtypeAntigen antigen)
    {
        _bloodtypeAntigens.Add(antigen);
    }

    public void Add(IBloodModel model)
    {
        _bloodModels.Add(model);
    }

    public void Add(IAutobuilderRoom room)
    {
        _autobuilderRooms.Add(room);
    }

    public void Add(IAutobuilderArea area)
    {
        _autobuilderAreas.Add(area);
    }

    public void Add(IRaceButcheryProfile profile)
    {
        _raceButcheryProfiles.Add(profile);
    }

    public void Add(IButcheryProduct product)
    {
        _butcheryProducts.Add(product);
    }

    public void Add(IWriting writing)
    {
        _writings.Add(writing);
    }

    public void Add(IWritingCollection collection)
    {
        _writingCollections.Add(collection);
    }

    public void Add(IScript script)
    {
        _scripts.Add(script);
    }

    public void Add(ISurgicalProcedure procedure)
    {
        _surgicalProcedures.Add(procedure);
    }

    public void Add(IWearProfile profile)
    {
        _wearProfiles.Add(profile);
    }

    public void Add(ILimb limb)
    {
        _limbs.Add(limb);
    }

    public void Add(IBodyPrototype prototype)
    {
        _bodyPrototypes.Add(prototype);
    }

    public void Add(IWeaponType type)
    {
        _weaponTypes.Add(type);
    }

    public void Add(IRangedWeaponType type)
    {
        _rangedWeaponTypes.Add(type);
    }

    public void Add(IRangedCover cover)
    {
        _rangedCovers.Add(cover);
    }

    public void Add(IAmmunitionType type)
    {
        _ammunitionTypes.Add(type);
    }

    public void Add(IWearableSize size)
    {
        _wearableSizes.Add(size);
    }

    public void Add(ICharacterCombatSettings setting)
    {
        _characterCombatSettings.Add(setting);
    }

    public void Add(IProgSchedule schedule)
    {
        _progSchedules.Add(schedule);
    }

    public void Add(IMerit merit)
    {
        _merits.Add(merit);
    }

    public void Add(IHealthStrategy strategy)
    {
        _healthStrategies.Add(strategy);
    }

    public void Add(IBodypart proto)
    {
        _bodypartPrototypes.Add(proto);
    }

    public void Add(IForagableProfile foragableProfile)
    {
        _foragableProfiles.Add(foragableProfile);
        EnvironmentalMagic?.SourceDefinitionChanged();
    }

    public void Add(ITrapTemplate trapTemplate)
    {
        _trapTemplates.Add(trapTemplate);
    }

    public void Add(ILootTable lootTable)
    {
        _lootTables.Add(lootTable);
    }

    public void Add(IForagable foragable)
    {
        _foragables.Add(foragable);
    }

    public void Add(IGameItemGroup group)
    {
        _itemGroups.Add(group);
    }

    public void Add(ICorpseModel model)
    {
        _corpseModels.Add(model);
    }

    public void Add(IGas gas)
    {
        _gases.Add(gas);
    }

    public void Add(ILiquid liquid)
    {
        _liquids.Add(liquid);
    }

    public void Add(IDefaultHook hook)
    {
        _defaultHooks.Add(hook);
    }

    public void Add(IKnowledge knowledge)
    {
        _knowledges.Add(knowledge);
    }

    public void Add(ITag tag)
    {
        _tags.Add(tag);
    }

    public void Add(IChargenRole role)
    {
        _roles.Add(role);
    }

    public void Add(ISkyDescriptionTemplate template)
    {
        _skyDescriptionTemplates.Add(template);
    }

    public void Add(IMaterial material)
    {
        _materials.Add(material);
    }

    public void Add(ICommoditySpoilageRule item)
    {
        _commoditySpoilageRules.Add(item);
    }

    public void Add(IOutfitTemplate template)
    {
        _outfitTemplates.Add(template);
    }

    public void Add(IRoom room)
    {
		var conflict = _rooms.GetUniqueNameConflict(room.UniqueName, room.Id);
		if (conflict is not null)
			throw new InvalidOperationException($"Cannot register room #{room.Id}: unique name '{room.UniqueName}' is already used by room #{conflict.Id}.");
        _rooms.Add(room);
		RoomTemplateInstanceIndex.For(this).Register(room);
		EnvironmentalMagic?.Register(room);
    }



    public void Add(IZone zone)
    {
        _zones.Add(zone);
    }

    public void Add(IShard shard)
    {
        _shards.Add(shard);
    }

    public void Add(IPlane plane)
    {
        _planes.Add(plane);
    }

    public void Add(IArtificialIntelligence ai)
    {
        _AIs.Add(ai);
    }

    public void Add(INPCTemplate template)
    {
        _npcTemplates.Add(template);
    }

    public void Add(IHook hook)
    {
        _hooks.Add(hook);
    }

    public void Add(IEthnicity ethnicity)
    {
        _ethnicities.Add(ethnicity);
    }

    public void Add(IEntityDescriptionPattern pattern)
    {
        _entityDescriptionPatterns.Add(pattern);
    }

    public void Add(INonCardinalExitTemplate template)
    {
        _nonCardinalExitTemplates.Add(template);
    }

    public void Add(ICharacteristicDefinition definition)
    {
        _characteristics.Add(definition);
    }

    public void Add(ICharacteristicProfile profile)
    {
        _characteristicProfiles.Add(profile);
    }

    public void Add(ICharacteristicValue value)
    {
        _characteristicValues.Add(value);
    }

    public void Add(IBody body)
    {
        _bodies.Add(body);
    }

    public void Add(ICharacter actor, bool isNPC)
    {
		if (actor is Character.Character { IsArchived: true })
			throw new InvalidOperationException("Archived identities cannot be returned to active world collections.");
		MudSharp.Form.Material.EnvironmentalExposureService.TrackExisting(this, actor);
        if (!_actors.Has(actor))
        {
            _actors.Add(actor);
            (actor as Character.Character)?.ResumeHookSubscriptions();
            Character.PossessionEffectIndex.For(this).RegisterOwner(actor);
        }

        if (isNPC)
        {
            if (!_NPCs.Has(actor))
            {
                _NPCs.Add(actor);
            }
        }
        else
        {
            if (!_characters.Has(actor))
            {
                _characters.Add(actor);
                var actorIdentityId = CharacterInstanceIdentityComparer.IdentityId(actor);
                _cachedPersonalNames.RemoveAll(x => x.Id == actorIdentityId);
                _cachedPersonalNames.Add(new CharacterPersonalNameLookup { PersonalName = actor.PersonalName, Id = actorIdentityId });
            }

            GameStatistics.UpdateOnlinePlayers();
        }

        if (_cachedActors.Has(actor))
        {
            _cachedActors.Remove(actor);
        }
		Influences?.Refresh(actor);
    }

	/// <summary>Publishes a prepared NPC to native lookup collections without running environmental callbacks.</summary>
	internal void AddPreparedNativeNpc(MudSharp.NPC.NPC npc)
	{
		if (!_actors.Has(npc)) _actors.Add(npc);
		Character.PossessionEffectIndex.For(this).RegisterOwner(npc);
		if (!_NPCs.Has(npc)) _NPCs.Add(npc);
		if (_cachedActors.Has(npc)) _cachedActors.Remove(npc);
	}

    internal bool ContainsExactItem(IGameItem item) => item is ILateInitialisingItem { IdHasBeenRegistered: false }
        ? _items.Values.Any(x => ReferenceEquals(x, item))
        : ReferenceEquals(_items.Get(item.Id), item);

    public void Add(IGameItem item)
    {
        if (ContainsExactItem(item)) return;
        _items.Add(item);
		Character.PossessionEffectIndex.For(this).RegisterOwner(item);
		(MediaChannelService as MediaChannelService)?.RegisterItem(item);
		MudSharp.Form.Material.EnvironmentalExposureService.TrackExisting(this, item);
    }

    public void Add(IRoomOverlayPackage package)
    {
        _roomOverlayPackages.Add(package);
    }

    public void Add(IGameItemProto proto)
    {
        _itemProtos.Add(proto);
    }

    public void Add(IGameItemComponentProto proto)
    {
        _itemComponentProtos.Add(proto);
    }

    public void Add(IVehiclePrototype proto)
    {
        _vehiclePrototypes.Add(proto);
    }

    public void Add(IVehicle vehicle)
    {
        _vehicles.Add(vehicle);
    }

    public void Add(IVehicleHitchLink link)
    {
        _vehicleHitchLinks.Add(link);
    }

	public void Add(IVehicleRoute route)
	{
		_vehicleRoutes.Add(route);
	}

	public void Add(IVehicleService service)
	{
		_vehicleServices.Add(service);
	}

	public void Add(IVehicleJourney journey)
	{
		_vehicleJourneys.Add(journey);
	}

    public void Add(IMagicPortalNetwork network)
    {
        _magicPortalNetworks.Add(network);
    }

    public void Add(ITemporalListener listener)
    {
        _listeners.Add(listener);
    }

    public void Add(IHelpfile helpfile)
    {
        _helpfiles.Add(helpfile);
    }

    public void Add(ITraitDefinition trait)
    {
        _traits.Add(trait);
    }

    public void Add(IClock clock)
    {
        _clocks.Add(clock);
    }

    public void Add(ICalendar calendar)
    {
        _calendars.Add(calendar);
    }

    public void Add(ICelestialObject celestial)
    {
        _celestialObjects.Add(celestial);
    }

    public void Add(IFutureProg prog)
    {
        _futureProgs.Add(prog);
        EnvironmentalMagic?.SourceDefinitionChanged();
    }

    public void Add(IClan clan)
    {
        _clans.Add(clan);
    }

    public void Add(IArmourType type)
    {
        _armourTypes.Add(type);
    }

    public void Add(IScriptedEvent item)
    {
        _scriptedEvents.Add(item);
    }

    public void Add(INewPlayerHint hint)
    {
        _newPlayerHints.Add(hint);
    }

    public void Add(IMarket market)
    {
        _markets.Add(market);
    }
    public void Add(IMarketCategory category)
    {
        _marketCategories.Add(category);
    }
    public void Add(IMarketInfluenceTemplate item)
    {
        _marketInfluenceTemplates.Add(item);
    }
    public void Add(IMarketInfluence item)
    {
        _marketInfluences.Add(item);
    }

    public void Add(IMarketPopulation item)
    {
        _marketPopulations.Add(item);
    }

    public void Add(IHeightWeightModel model)
    {
        _heightWeightModels.Add(model);
    }

	public void Add(INPCSkillPackage package)
	{
		_npcSkillPackages.Add(package);
	}

    public void Add(IHearingProfile profile)
    {
        _hearingProfiles.Add(profile);
    }

    public void Add(IShieldType shield)
    {
        _shieldTypes.Add(shield);
    }

    public void Add(IChargenResource resource)
    {
        _chargenResources.Add(resource);
    }

    public void Add(IColour colour)
    {
        _colours.Add(colour);
    }

    public void Add(IDrug drug)
    {
        _drugs.Add(drug);
    }

    public void Add(IAIStoryteller item)
    {
        _aiStorytellers.Add(item);
    }

    public void Add(IAgricultureField field)
    {
        _agricultureFields.Add(field);
		EnvironmentalMagic?.FieldChanged(field);
    }

    public void Add(IAgricultureFieldProfile profile)
    {
        _agricultureFieldProfiles.Add(profile);
    }

    public void Add(IAgricultureCropDefinition definition)
    {
        _agricultureCropDefinitions.Add(definition);
    }

    public void Add(IAgricultureHerdDefinition definition)
    {
        _agricultureHerdDefinitions.Add(definition);
    }

    public void Add(IAgricultureWoodlandDefinition definition)
    {
        _agricultureWoodlandDefinitions.Add(definition);
    }

    public void Add(IAgricultureOperation operation)
    {
        _agricultureOperations.Add(operation);
    }

    public void Add(IAIStorytellerReferenceDocument item)
    {
        _aiStorytellerReferenceDocuments.Add(item);
    }

    public void Add(IShopper shopper)
    {
        _shoppers.Add(shopper);
    }

    #endregion Special Add Methods

    #region Special Find

    private readonly Dictionary<CheckType, long> _checksIDs = new();

    public ICheck GetCheck(CheckType type)
    {
        return _checksIDs.ContainsKey(type) ? Checks.Get(_checksIDs[type]) : Checks.Get(_checksIDs[CheckType.None]);
    }

    public void RegisterPostCharacterLoadFinalisable(IPostCharacterLoadFinalisable finalisable)
    {
        if (finalisable == null)
        {
            return;
        }

        if (_characterMaterialisationBootPhase == CharacterMaterialisationBootPhase.Allowed &&
            SaveManager?.MudBootingMode == true)
        {
            finalisable.FinaliseLoading();
            return;
        }

        if (_postCharacterLoadFinalisables.Contains(finalisable))
        {
            return;
        }

        _postCharacterLoadFinalisables.Add(finalisable);
    }

    internal CharacterMaterialisationBootPhase CharacterMaterialisationBootPhase =>
        _characterMaterialisationBootPhase;

    internal void SetCharacterMaterialisationBootPhase(CharacterMaterialisationBootPhase phase)
    {
        _characterMaterialisationBootPhase = phase;
    }

    internal void FinalisePostCharacterLoadObjects()
    {
        if (!_postCharacterLoadFinalisables.Any())
        {
            return;
        }

        ConsoleUtilities.WriteLine("#EFinalising post-character boot loaders...#0");
        foreach (IPostCharacterLoadFinalisable item in _postCharacterLoadFinalisables.ToList())
        {
            item.FinaliseLoading();
        }

        _postCharacterLoadFinalisables.Clear();
        ConsoleUtilities.WriteLine("#ADone Finalising post-character boot loaders.#0");
    }

    /// <summary>
    ///     Returns a character if they exist, but if they do not, loads them but does not add them to the game world
    /// </summary>
    /// <param name="id"></param>
    /// <param name="useCachedValues"></param>
    /// <returns></returns>
#nullable enable annotations
	private Dictionary<long, Models.Character>? _bootTimeCachedCharacters;
#nullable restore annotations

    public ICharacter TryGetCharacter(long id, bool useCachedValues = false)
        => GetOrLoadCharacter(id, useCachedValues, null);

    public ICharacter TryGetCharacterForHookReview(long id, IHook hook)
    {
        var character = GetOrLoadCharacter(id, true, hook);
        if (character is Character.Character offline && !_actors.Has(offline))
            offline.SuspendHookSubscriptions();
        return character;
    }

#nullable enable annotations
    private ICharacter GetOrLoadCharacter(long id, bool useCachedValues, IHook? deferredDefaultHook)
#nullable restore annotations
    {
        if (id == 0)
        {
            return null;
        }

        if (_characters.Has(id))
        {
            // Only successful native teardown can forget this actor. After a post-commit
            // failure the retirement reconciler still needs the exact cached instance.
            var actor = _characters.Get(id);
            return actor is Character.Character { IsArchived: true } ? null : actor;
        }

        if (_actors.Has(id))
        {
            var actor = _actors.Get(id);
            return actor is Character.Character { IsArchived: true } ? null : actor;
        }

        if (_cachedActors.Has(id))
        {
            var cached = _cachedActors.Get(id);
            if (cached is Character.Character { IsArchived: true })
            {
                return null;
            }
            if (useCachedValues || cached.AffectedBy<EmploymentStasisEffect>() ||
                cached.AffectedBy<ScheduledNpcAbsence>() ||
                _characterMaterialisationBootPhase == CharacterMaterialisationBootPhase.Disallowed)
            {
                return _cachedActors.Get(id);
            }

            Character.PossessionEffectIndex.For(this).UnregisterOwner(cached);
            _cachedActors.RemoveAll(x => x.Id == id);
        }

        if (_characterMaterialisationBootPhase == CharacterMaterialisationBootPhase.Disallowed)
        {
            throw new InvalidOperationException(
                $"Character #{id:N0} cannot be materialised before jobs and NPCs have loaded.");
        }

        using (new FMDB())
        {
            Models.Character dbchar = _bootTimeCachedCharacters?.GetValueOrDefault(id) ??
                FMDB.Context.Characters.FirstOrDefault(ch => ch.Id == id && !ch.IsArchived);
            if (dbchar == null)
            {
                return null;
            }
			if (MudSharp.Magic.Lifecycle.SpellOwnedNpcService.IsActivationPending(FMDB.Context, id)) return null;

            Models.Npc dbnpc = null;
            if (dbchar.NpcsCharacter.Any())
            {
                dbnpc = dbchar.NpcsCharacter.First();
            }

            Models.Guest dbguest = dbchar.Guest;

            ICharacter newChar;
            if (dbguest != null)
            {
                newChar = new GuestCharacter(dbchar, this, false, deferredDefaultHook);
            }
            else if (dbnpc != null)
            {
                newChar = new NPC.NPC(dbnpc, dbchar, this, deferredDefaultHook);
            }
            else
            {
                newChar = new Character.Character(dbchar, this, true, deferredDefaultHook);
            }

            newChar.SilentAssumeControl(new NPCController());
            _cachedActors.Add(newChar);
            Character.PossessionEffectIndex.For(this).RegisterOwner(newChar);
            return newChar;
        }
    }

	private readonly HashSet<long> _loadingItemIds = [];
	private Dictionary<long, GameItem> _offlineMaintenanceItems;

	internal bool LoadingOfflineMaintenanceItems => _offlineMaintenanceItems is not null;

	internal bool IsOfflineMaintenanceItem(GameItem item) => _offlineMaintenanceItems is not null &&
		ReferenceEquals(_offlineMaintenanceItems.GetValueOrDefault(item.Id), item);

	internal int UpdateOfflineItemRevisions(IEnumerable<long> ids)
	{
		_offlineMaintenanceItems = new Dictionary<long, GameItem>();
		try
		{
			PrimeGameItems();
			var items = ids.Select(id => TryGetItem(id, true)).OfType<GameItem>().ToArray();
			var updated = items.Count(item => item.CheckPrototypeForUpdate());
			FMDB.Context.SaveChanges();
			SaveManager.Flush();
			return updated;
		}
		finally
		{
			foreach (var item in _offlineMaintenanceItems.Values) SaveManager.Abort(item);
			_offlineMaintenanceItems = null;
			ReleasePrimedGameItems();
		}
	}
	private Dictionary<long, Models.GameItem> _bootTimeCachedGameItems = new();
	internal void ForgetPrimedDeletedItem(long itemId) => _bootTimeCachedGameItems.Remove(itemId);
	private IReadOnlySet<long> _ambiguousLegacyItemCustody = new HashSet<long>();

	internal bool HasAmbiguousLegacyItemCustody(long childId) => _ambiguousLegacyItemCustody.Contains(childId);

	internal void IndexLegacyItemCustodyClaims(IEnumerable<Models.GameItem> items,
		IReadOnlyDictionary<(long Id, int Revision), string> types) =>
		_ambiguousLegacyItemCustody = LegacyItemCustody.FindAmbiguousChildren(items, types, DebugMessage);

	public IGameItem TryGetItem(Models.GameItem dbitem, bool addToGameworld)
	{
		if (dbitem is null || dbitem.Id == 0) return null;
		if (_items.TryGet(dbitem.Id, out var existing)) return existing;
		if (_offlineMaintenanceItems?.TryGetValue(dbitem.Id, out var detached) == true) return detached;
		if (SpellOwnedItems.IsActivationPending(dbitem.Id)) return null;
		if (!_loadingItemIds.Add(dbitem.Id))
		{
			DebugMessage($"Recursive load for item {dbitem.Id:N0}; the requested item is still being constructed.");
			return null;
		}

		try
		{
			var item = new GameItem(dbitem, this);
			if (_offlineMaintenanceItems is not null) _offlineMaintenanceItems.Add(dbitem.Id, item);
			else if (addToGameworld) Add(item);
			return item;
		}
		finally
		{
			_loadingItemIds.Remove(dbitem.Id);
		}
	}

	public IGameItem TryGetItem(long id, bool addToGameworld = false)
	{
		if (id == 0) return null;
		if (_items.TryGet(id, out var existing)) return existing;
		if (_offlineMaintenanceItems?.TryGetValue(id, out var detached) == true) return detached;
		if (_bootTimeCachedGameItems.TryGetValue(id, out var cached)) return TryGetItem(cached, addToGameworld);
		using (new FMDB())
		{
			var row = FMDB.Context.GameItems
				.Include(x => x.WoundsGameItem)
				.Include(x => x.GameItemComponents)
				.Include(x => x.HooksPerceivables)
				.Include(x => x.GameItemsMagicResources)
				.Include(x => x.RoomsGameItems)
				.Include(x => x.BodiesGameItems)
				.Include(x => x.BodiesImplants)
				.Include(x => x.BodiesProsthetics)
				.Include(x => x.WoundsLodgedItem)
				.AsSplitQuery()
				.SingleOrDefault(x => x.Id == id);
			return TryGetItem(row, addToGameworld);
		}
	}

	internal bool HasDifferentItemInstance(GameItem item) => item.IdHasBeenRegistered &&
		_items.Get(item.Id) is { } current && !ReferenceEquals(item, current);

    public IVehicle TryGetVehicle(long id)
    {
        if (id == 0)
        {
            return null;
        }

        if (_vehicles.Has(id))
        {
            return _vehicles.Get(id);
        }

        using (new FMDB())
        {
		var dbitem = FMDB.Context.Vehicles
		                 .Include(x => x.Occupancies)
		                 .Include(x => x.AccessStates)
		                 .Include(x => x.AccessPoints).ThenInclude(x => x.Locks)
		                 .Include(x => x.CargoSpaces)
		                 .Include(x => x.Installations)
		                 .Include(x => x.SourceTowLinks)
		                 .Include(x => x.TargetTowLinks)
		                 .Include(x => x.DamageZones).ThenInclude(x => x.Wounds)
		                 .AsNoTracking()
		                 .FirstOrDefault(x => x.Id == id);
            if (dbitem is null)
            {
                return null;
            }

            var vehicle = new MudSharp.Vehicles.Vehicle(dbitem, this);
            _vehicles.Add(vehicle);
            return vehicle;
        }
    }

    #endregion Special Find

    #region Destruction

    private void DestroyListeners(object obj)
    {
        foreach (ITemporalListener listener in _listeners.Where(x => x.PertainsTo(obj)).ToArray())
        {
            listener.CancelListener();
        }
    }

    public void Destroy(object obj)
    {
        throw new ApplicationException("No game level destroy implemented for this type.");
    }

    public void Destroy(IAIStoryteller item)
    {
        _aiStorytellers.Remove(item);
    }

    public void Destroy(IAgricultureField field)
    {
        _agricultureFields.Remove(field);
		EnvironmentalMagic?.FieldChanged(field, removed: true);
    }

    public void Destroy(IAgricultureFieldProfile profile)
    {
        _agricultureFieldProfiles.Remove(profile);
    }

    public void Destroy(IAgricultureCropDefinition definition)
    {
        _agricultureCropDefinitions.Remove(definition);
    }

    public void Destroy(IAgricultureHerdDefinition definition)
    {
        _agricultureHerdDefinitions.Remove(definition);
    }

    public void Destroy(IAgricultureWoodlandDefinition definition)
    {
        _agricultureWoodlandDefinitions.Remove(definition);
    }

    public void Destroy(IAgricultureOperation operation)
    {
        _agricultureOperations.Remove(operation);
    }

    public void Destroy(IAIStorytellerReferenceDocument item)
    {
        _aiStorytellerReferenceDocuments.Remove(item);
    }

    public void Destroy(IShopper shopper)
    {
        _shoppers.Remove(shopper);
    }
    public void Destroy(IHeightWeightModel model)
    {
        _heightWeightModels.Remove(model);
    }

	public void Destroy(INPCSkillPackage package)
	{
		_npcSkillPackages.Remove(package);
	}

    public void Destroy(IHearingProfile profile)
    {
        _hearingProfiles.Remove(profile);
    }

    public void Destroy(ITrack track)
    {
        _tracks.Remove(track);
    }

    public void Destroy(ICurrency currency)
    {
        _currencies.Remove(currency);
    }

    public void Destroy(ICoin coin)
    {
        _coins.Remove(coin);
    }
    public void Destroy(ICrime crime)
    {
        _crimes.Remove(crime);
    }

    public void Destroy(ILaw law)
    {
        _laws.Remove(law);
    }

    public void Destroy(ILegalClass legalClass)
    {
        _legalClasses.Remove(legalClass);
    }

    public void Destroy(INPCSpawner spawner)
    {
        _npcSpawners.Remove(spawner);
    }

    public void Destroy(IJobListing listing)
    {
        _jobListings.Remove(listing);
    }

    public void Destroy(IActiveJob job)
    {
        _activeJobs.Remove(job);
    }

    public void Destroy(IGameItemSkin skin)
    {
        _itemSkins.Remove(skin);
    }

    public void Destroy(IAuctionHouse house)
    {
        _auctionHouses.Remove(house);
    }

    public void Destroy(IProperty property)
    {
        _properties.Remove(property);
    }

    public void Destroy(IEstate estate)
    {
        _estates.Remove(estate);
    }

    public void Destroy(IPatrol patrol)
    {
        _patrols.Remove(patrol);
    }

    public void Destroy(IMagicSpell spell)
    {
        _magicSpells.Remove(spell);
    }

    public void Destroy(ILineOfCreditAccount account)
    {
        _lineOfCreditAccounts.Remove(account);
    }

    public void Destroy(ICombatArena arena)
    {
        _combatArenas.Remove(arena);
    }

    public void Destroy(IElection election)
    {
        _elections.Remove(election);
    }

    public void Destroy(IDrawing drawing)
    {
        _drawings.Remove(drawing);
    }

    public void Destroy(IGroupAI item)
    {
        _groupAIs.Remove(item);
    }

    public void Destroy(IGroupAITemplate item)
    {
        _groupAITemplates.Remove(item);
    }

    public void Destroy(ITerrain terrain)
    {
        _terrains.Remove(terrain);
    }

    public void Destroy(IGrid grid)
    {
        _grids.Remove(grid);
    }

    public void Destroy(IProject project)
    {
        _projects.Remove(project);
    }

    public void Destroy(IDisfigurementTemplate template)
    {
        _disfigurementTemplates.Remove(template);
    }

    public void Destroy(IActiveProject project)
    {
        _activeProjects.Remove(project);
    }

    public void Destroy(IShop shop)
    {
        _shops.Remove(shop);
    }

    public void Destroy(IStable stable)
    {
        _stables.Remove(stable);
    }

    public void Destroy(IHospital hospital)
    {
        _hospitals.Remove(hospital);
    }

    public void Destroy(IEconomicZone zone)
    {
        _economicZones.Remove(zone);
    }

    public void Destroy(IArea area)
    {
        _areas.Remove(area);
    }

    public void Destroy(IClimateModel model)
    {
        _climateModels.Remove(model);
    }

    private void Destroy(IRegionalClimate climate)
    {
        _regionalClimates.Remove(climate);
    }

    private void Destroy(ISeason season)
    {
        _seasons.Remove(season);
    }

    private void Destroy(IWeatherController controller)
    {
        _weatherControllers.Remove(controller);
    }

    private void Destroy(IWeatherEvent weather)
    {
        _weatherEvents.Remove(weather);
    }

    public void Destroy(ITraitExpression expression)
    {
        _traitExpressions.Remove(expression);
    }

    public void Destroy(IWeaponAttack attack)
    {
        _weaponAttacks.Remove(attack);
    }

    public void Destroy(IManualCombatCommand command)
    {
        _manualCombatCommands.Remove(command);
        ManualCombatCommandRegistry.Rebuild(this);
    }

    public void Destroy(ICombatMessage message)
    {
        CombatMessageManager.RemoveCombatMessage(message);
    }

    public void Destroy(IChargenAdvice advice)
    {
        _chargenAdvices.Remove(advice);
    }

    public void Destroy(ICharacterIntroTemplate template)
    {
        _characterIntroTemplates.Remove(template);
    }

    public void Destroy(ICraft craft)
    {
        _crafts.Remove(craft);
    }

    public void Destroy(IPopulationBloodModel model)
    {
        _populationBloodModels.Remove(model);
    }

    public void Destroy(IBloodtype type)
    {
        _bloodtypes.Remove(type);
    }

    public void Destroy(IBloodtypeAntigen antigen)
    {
        _bloodtypeAntigens.Remove(antigen);
    }

    public void Destroy(IBloodModel model)
    {
        _bloodModels.Remove(model);
    }

    public void Destroy(IAutobuilderArea area)
    {
        _autobuilderAreas.Remove(area);
    }

    public void Destroy(IAutobuilderRoom room)
    {
        _autobuilderRooms.Remove(room);
    }

    public void Destroy(IRaceButcheryProfile profile)
    {
        _raceButcheryProfiles.Remove(profile);
    }

    public void Destroy(IButcheryProduct product)
    {
        _butcheryProducts.Remove(product);
    }

    public void Destroy(ISurgicalProcedure procedure)
    {
        _surgicalProcedures.Remove(procedure);
    }

    public void Destroy(IWearProfile profile)
    {
        _wearProfiles.Remove(profile);
    }

    public void Destroy(IWeaponType type)
    {
        _weaponTypes.Remove(type);
    }

    public void Destroy(ILimb limb)
    {
        _limbs.Remove(limb);
    }

    public void Destroy(IRangedWeaponType type)
    {
        _rangedWeaponTypes.Remove(type);
    }

    public void Destroy(IRangedCover cover)
    {
        _rangedCovers.Remove(cover);
    }

    public void Destroy(IAmmunitionType type)
    {
        _ammunitionTypes.Remove(type);
    }

    public void Destroy(IWearableSize size)
    {
        _wearableSizes.Remove(size);
    }

    public void Destroy(ICharacterCombatSettings setting)
    {
        _characterCombatSettings.Remove(setting);
    }

    public void Destroy(IProgSchedule schedule)
    {
        _progSchedules.Remove(schedule);
    }

    public void Destroy(IArmourType type)
    {
        _armourTypes.Remove(type);
    }

    public void Destroy(IMerit merit)
    {
        _merits.Remove(merit);
    }

    public void Destroy(IHealthStrategy strategy)
    {
        _healthStrategies.Remove(strategy);
    }

    public void Destroy(IBodypart proto)
    {
        _bodypartPrototypes.Remove(proto);
    }

    public void Destroy(IForagableProfile foragableProfile)
    {
        _foragableProfiles.Remove(foragableProfile);
        EnvironmentalMagic?.SourceDefinitionChanged();
    }

    public void Destroy(ITrapTemplate trapTemplate)
    {
        _trapTemplates.Remove(trapTemplate);
    }

    public void Destroy(ILootTable lootTable)
    {
        _lootTables.Remove(lootTable);
    }

    public void Destroy(IForagable foragable)
    {
        _foragables.Remove(foragable);
    }

    public void Destroy(ICorpseModel model)
    {
        _corpseModels.Remove(model);
    }

    public void Destroy(IGameItemGroup group)
    {
        _itemGroups.Remove(group);
    }

    public void Destroy(IKnowledge knowledge)
    {
        _knowledges.Remove(knowledge);
    }

    public void Destroy(IDefaultHook hook)
    {
        _defaultHooks.Remove(hook);
    }

    public void Destroy(ILiquid item)
    {
        _liquids.Remove(item);
    }

    public void Destroy(IGas gas)
    {
        _gases.Remove(gas);
    }

    public void Destroy(ITag tag)
    {
        _tags.Remove(tag);
    }

    public void Destroy(ISkyDescriptionTemplate template)
    {
        _skyDescriptionTemplates.Remove(template);
    }

    public void Destroy(IChargenRole role)
    {
        _roles.Remove(role);
    }

    public void Destroy(ISolid material)
    {
        _materials.Remove(material);
    }

    public void Destroy(ICommoditySpoilageRule item)
    {
        _commoditySpoilageRules.Remove(item);
    }

    public void Destroy(INPCTemplate template)
    {
        _npcTemplates.Remove(template);
    }

    public void Destroy(IArtificialIntelligence ai)
    {
        _AIs.Remove(ai);
    }

    public void Destroy(IHook hook)
    {
        _hooks.Remove(hook);
    }

    public void Destroy(IEthnicity ethnicity)
    {
        _ethnicities.Remove(ethnicity);
    }

    public void Destroy(IEntityDescriptionPattern pattern)
    {
        _entityDescriptionPatterns.Remove(pattern);
    }

    public void Destroy(IPlayerConnection connection)
    {
		_connections.Remove(connection);
    }

    public void Destroy(INonCardinalExitTemplate template)
    {
        _nonCardinalExitTemplates.Remove(template);
    }

    public void Destroy(IRoomOverlayPackage package)
    {
        _roomOverlayPackages.Remove(package);
    }

    public void Destroy(ICharacteristicDefinition definition)
    {
        _characteristics.Remove(definition);
    }

    public void Destroy(ICharacteristicProfile profile)
    {
        _characteristicProfiles.Remove(profile);
    }

    public void Destroy(ICharacteristicValue value)
    {
        _characteristicValues.Remove(value);
    }

    public void Destroy(IBody body)
    {
        _bodies.Remove(body);
        DestroyListeners(body);
    }

    public void Destroy(ICharacter actor)
    {
		if (actor.Location is { } room) Influences?.Leave(actor, room);
        CharacterRoomPresenceRecorder.End(actor);
		MudSharp.Form.Material.EnvironmentalExposureService.ForgetExisting(this, actor);
        _actors.Remove(actor);
        if (_characters.Remove(actor))
        {
            GameStatistics.UpdateOnlinePlayers();
        }

        _NPCs.Remove(actor);
        DestroyListeners(actor);
        if (!_cachedActors.Has(actor))
        {
            _cachedActors.Add(actor);
        }
    }

    public void Destroy(IHelpfile helpfile)
    {
        _helpfiles.Remove(helpfile);
    }

    public void Destroy(IGameItem item)
    {
		MudSharp.Form.Material.EnvironmentalExposureService.ForgetExisting(this, item);
        _items.RemoveExact(item);
		Character.PossessionEffectIndex.For(this).UnregisterOwner(item);
		(MediaChannelService as MediaChannelService)?.UnregisterItem(item);
        DestroyListeners(item);
    }

    public void Destroy(IGameItemProto proto)
    {
        _itemProtos.Remove(proto);
    }

    public void Destroy(IGameItemComponentProto proto)
    {
        _itemComponentProtos.Remove(proto);
    }

    public void Destroy(IVehiclePrototype proto)
    {
        _vehiclePrototypes.Remove(proto);
    }

    public void Destroy(IVehicle vehicle)
    {
        _vehicles.Remove(vehicle);
    }

    public void Destroy(IVehicleHitchLink link)
    {
        _vehicleHitchLinks.Remove(link);
    }

	public void Destroy(IVehicleRoute route)
	{
		_vehicleRoutes.Remove(route);
	}

	public void Destroy(IVehicleService service)
	{
		_vehicleServices.Remove(service);
	}

	public void Destroy(IVehicleJourney journey)
	{
		_vehicleJourneys.Remove(journey);
	}

    public void Destroy(IMagicPortalNetwork network)
    {
        new MagicPortalTopologyService().RemoveNetworkExits(network);
        _magicPortalNetworks.Remove(network);
    }

    public void Destroy(IAccount account)
    {
        _accounts.Remove(account);
    }

    public void Destroy(IRoom room)
    {
		EcologyTicks.For(this).TrackForage(room, null);
		EnvironmentalMagic?.Unregister(room);
        room.OwningZone.Unregister(room);
        _rooms.Remove(room);
		RoomTemplateInstanceIndex.For(this).Unregister(room);
        DestroyListeners(room);
    }



    public void Destroy(IZone zone)
    {
        _zones.Remove(zone);
        DestroyListeners(zone);
    }

    public void Destroy(IShard plane)
    {
        _shards.Remove(plane);
        DestroyListeners(plane);
    }

    public void Destroy(IPlane plane)
    {
        _planes.Remove(plane);
        DestroyListeners(plane);
    }

    public void Destroy(ICelestialObject celestial)
    {
        if (celestial is IAuthoredCelestial && celestial is IDisposable disposable) disposable.Dispose();
        _celestialObjects.Remove(celestial);
        DestroyListeners(celestial);
    }

    public void Destroy(ITemporalListener listener)
    {
        _listeners.Remove(listener);
    }

    public void Destroy(ICalendar calendar)
    {
        _calendars.Remove(calendar);
    }

    public void Destroy(IClock clock)
    {
        _clocks.Remove(clock);
    }

    public void Destroy(ICulture culture)
    {
        _cultures.Remove(culture);
    }

    public void Destroy(INameCulture culture)
    {
        _nameCultures.Remove(culture);
    }

    public void Destroy(IRace race)
    {
        _races.Remove(race);
    }

    public void Destroy(IBodyPrototype body)
    {
        _bodyPrototypes.Remove(body);
    }

    public void Destroy(IBodypartGroupDescriber rule)
    {
        _bodypartGroupDescriptionRules.Remove(rule);
    }

    public void Destroy(IBodypartShape shape)
    {
        _bodypartShapes.Remove(shape);
    }

    public void Destroy(IColour colour)
    {
        _colours.Remove(colour);
    }

    public void Destroy(ITraitDefinition trait)
    {
        _traits.Remove(trait);
    }

    public void Destroy(ITraitValueDecorator decorator)
    {
        _traitDecorators.Remove(decorator);
    }

    public void Destroy(ICheck check)
    {
        _checks.Remove(check);
    }

    public void Destroy(IFutureProg prog)
    {
        _futureProgs.Remove(prog);
        EnvironmentalMagic?.SourceDefinitionChanged();
    }

    public void Destroy(IClan clan)
    {
        _clans.Remove(clan);
    }

    public void Destroy(IWriting writing)
    {
        _writings.Remove(writing);
    }

    public void Destroy(IWritingCollection collection)
    {
        _writingCollections.Remove(collection);
    }

    public void Destroy(IScript script)
    {
        _scripts.Remove(script);
    }

    public void Destroy(IScriptedEvent item)
    {
        _scriptedEvents.Remove(item);
    }

    public void Destroy(INewPlayerHint hint)
    {
        _newPlayerHints.Remove(hint);
    }

    public void Destroy(IMarket market)
    {
        _markets.Remove(market);
    }

    public void Destroy(IMarketCategory category)
    {
        _marketCategories.Remove(category);
    }

    public void Destroy(IMarketInfluenceTemplate template)
    {
        _marketInfluenceTemplates.Remove(template);
    }

    public void Destroy(IMarketInfluence influence)
    {
        _marketInfluences.Remove(influence);
    }

    #endregion Destruction

    #region IDisposable Members

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    #endregion IDisposable Members

    private void ProcessPendingCommands()
    {
		var connections = _connections.Snapshot;
		_pendingCommandConnections.Clear();
		foreach (var connection in connections)
		{
			if (connection.HasIncomingCommands && connection.State == ConnectionState.Open)
			{
				_pendingCommandConnections.Add(connection);
			}
		}

		for (var index = _pendingCommandConnections.Count - 1; index > 0; index--)
		{
			var swapIndex = Random.Shared.Next(index + 1);
			(_pendingCommandConnections[index], _pendingCommandConnections[swapIndex]) =
				(_pendingCommandConnections[swapIndex], _pendingCommandConnections[index]);
		}

		foreach (var player in _pendingCommandConnections)
		{
			player.AttemptCommand();
		}

		foreach (var connection in connections)
		{
			connection.PrepareOutgoing();
			if (connection is IAsyncPlayerConnection && connection.HasOutgoingCommands)
			{
				connection.SendOutgoing();
			}
		}
    }

	private void ProcessNetwork()
	{
		if (Server is IAsyncServer asyncServer)
		{
			asyncServer.ProcessPendingConnections();
		}

		foreach (var connection in _connections.Snapshot)
		{
			if (connection is IAsyncPlayerConnection asyncConnection)
			{
				asyncConnection.ProcessPendingTransportEvents();
			}
		}
	}

    public void ForceOutgoingMessages()
    {
		foreach (var connection in _connections.Snapshot)
        {
            connection.PrepareOutgoing();
            connection.SendOutgoing();
        }
    }

    private void WarnIdlers()
    {
		foreach (var connection in _connections.Snapshot)
        {
			if (connection.State == ConnectionState.Open)
			{
				connection.WarnTimeout();
			}
        }
    }

    private void ClearDeadConnections()
    {
		foreach (var connection in _connections.Snapshot)
		{
			if (connection.State == ConnectionState.Closing &&
			    connection is IAsyncPlayerConnection { IsReadyForDisposal: true })
			{
				connection.Dispose();
			}
		}

		_connections.RemoveClosed();
    }

    public override string ToString()
    {
        return Name.Proper();
    }

    private void Dispose(bool disposed)
    {
		InfluenceRuntime?.Dispose();
		EnvironmentalMagic?.Dispose();
        _allgames.Remove(this);
		ExpressionEngine.Expression.ExpressionError -= Expression_ExpressionError;
		// A constructor failure can still run the finalizer before field initialisers have completed.
		if (_connections is null)
		{
			return;
		}

		foreach (var connection in _connections.Snapshot)
		{
			connection.Dispose();
		}
    }

    public void Broadcast(string text)
    {
		foreach (var connection in _connections.Snapshot)
		{
			connection.AddOutgoing(text);
		}
    }

    public ICharacterCommandTree RetrieveAppropriateCommandTree(ICharacter character)
    {
        if (character == null)
        {
            return _actorCommandTrees.OrderByDescending(x => x.PermissionLevel).First();
        }

        ICharacterCommandTree biggestTree = null;

        if (character.IsGuest)
        {
            ICharacterCommandTree guestPermission = _actorCommandTrees.FirstOrDefault(x => x.PermissionLevel == PermissionLevel.Guest);
            if (guestPermission != null)
            {
                return guestPermission;
            }
        }

        foreach (ICharacterCommandTree tree in _actorCommandTrees.Where(x => x.PermissionLevel <= character.PermissionLevel))
        {
            if (biggestTree == null)
            {
                biggestTree = tree;
            }
            else
            {
                biggestTree = tree.PermissionLevel > biggestTree.PermissionLevel ? tree : biggestTree;
            }
        }

        return biggestTree;
    }
}
