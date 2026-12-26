#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Arenas;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp_Unit_Tests.Arenas;

[TestClass]
public class ArenaEventResolveTests
{
    [TestMethod]
    public void Resolve_SettlesOnce()
    {
        Mock<IArenaBettingService> bettingService = new();
        Mock<IArenaFinanceService> financeService = new();
        Mock<IFuturemud> gameworld = BuildGameworld(bettingService.Object, financeService.Object);

        var arenaEvent = LoadEvent(gameworld, ArenaEventState.Live);

        arenaEvent.Resolve();
        arenaEvent.Resolve();

        bettingService.Verify(
            x => x.Settle(arenaEvent, It.IsAny<ArenaOutcome>(), It.IsAny<IEnumerable<int>>()),
            Times.Once);
    }

    [TestMethod]
    [DataRow(ArenaEventState.RegistrationOpen, false)]
    [DataRow(ArenaEventState.RegistrationOpen, true)]
    [DataRow(ArenaEventState.Preparing, true)]
    [DataRow(ArenaEventState.Staged, true)]
    [DataRow(ArenaEventState.Live, true)]
    [DataRow(ArenaEventState.Resolving, true)]
    [DataRow(ArenaEventState.Cleanup, true)]
    public void Abort_ManualOrRestart_RefundsOnlyUnsettledBouts(ArenaEventState state, bool restart)
    {
        var betting = new Mock<IArenaBettingService>();
        var world = BuildGameworld(betting.Object, Mock.Of<IArenaFinanceService>());
        var settled = state >= ArenaEventState.Resolving;
        var arenaEvent = LoadEvent(world, state, settled, restart && state == ArenaEventState.RegistrationOpen);
        Mock.Get(world.Object.ArenaScheduler).Verify(x => x.Schedule(arenaEvent), Times.Never);
        var lifecycle = new ArenaLifecycleService(world.Object);
        lifecycle.AttachScheduler(world.Object.ArenaScheduler);
        if (restart)
        {
            lifecycle.RebootRecovery();
        }
        else
        {
            lifecycle.Transition(arenaEvent, ArenaEventState.Aborted);
        }

        Assert.AreEqual(ArenaEventState.Aborted, arenaEvent.State);
        arenaEvent.Abort("Repeated cancellation");
        betting.Verify(x => x.RefundAll(arenaEvent, It.IsAny<string>()), settled ? Times.Never() : Times.Once());
    }

	[TestMethod]
	public void StartPreparation_NoEntrantsForContestedBout_AbortsAndRefundsOnce()
	{
		var betting = new Mock<IArenaBettingService>();
		var world = BuildGameworld(betting.Object, Mock.Of<IArenaFinanceService>());
		var bout = LoadEvent(world, ArenaEventState.RegistrationOpen, contested: true);
		var lifecycle = new ArenaLifecycleService(world.Object);
		lifecycle.Transition(bout, ArenaEventState.Live);
		lifecycle.Transition(bout, ArenaEventState.Live);
		Assert.AreEqual(ArenaEventState.Aborted, bout.State);
		Assert.IsNull(bout.StartedAt);
		betting.Verify(x => x.RefundAll(bout, It.IsAny<string>()), Times.Once);
		betting.Verify(x => x.Settle(bout, It.IsAny<ArenaOutcome>(), It.IsAny<IEnumerable<int>>()), Times.Never);
	}

	[TestMethod]
	public void Schedule_SecondBoutWaitsPastOriginalStart_RetainsFullSignupWindow()
	{
		var world = BuildGameworld(Mock.Of<IArenaBettingService>(), Mock.Of<IArenaFinanceService>());
		var queue = new Mock<IScheduler>();
		world.SetupGet(x => x.Scheduler).Returns(queue.Object);
		ISchedule? pending = null;
		queue.Setup(x => x.AddSchedule(It.IsAny<ISchedule>())).Callback<ISchedule>(x => pending = x);
		var scheduler = new ArenaScheduler(world.Object, new ArenaLifecycleService(world.Object));
		var bout = LoadEvent(world, ArenaEventState.Scheduled, contested: true, busy: true);
		var current = bout.Arena.ActiveEvents.Single(x => x.Id != bout.Id);
		scheduler.Schedule(bout);
		Assert.IsNotNull(pending);
		var retry = pending;
		retry.Fire();
		Assert.AreNotSame(retry, pending);
		Assert.AreEqual(ArenaEventState.Scheduled, bout.State);
		current.EnforceState(ArenaEventState.Completed);
		var before = DateTime.UtcNow;
		pending.Fire();
		Assert.AreEqual(ArenaEventState.RegistrationOpen, bout.State);
		Assert.IsTrue(bout.RegistrationOpensAt >= before);
		Assert.AreEqual(bout.RegistrationOpensAt!.Value + bout.RegistrationDuration + bout.PreparationDuration, bout.ScheduledAt);
		Assert.IsTrue(pending.Duration > bout.RegistrationDuration / 2);
	}

    private static ArenaEvent LoadEvent(Mock<IFuturemud> gameworld, ArenaEventState state, bool settled = false,
		bool interruptedAbort = false, bool contested = false, bool busy = false)
    {
        MudSharp.Models.Arena arenaModel = new()
        {
            Id = 100,
            Name = "Resolve Test Arena",
            EconomicZoneId = 1,
            CurrencyId = 1,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false,
            SignupEcho = string.Empty
        };
        MudSharp.Models.ArenaEventType eventTypeModel = new()
        {
            Id = 200,
            ArenaId = 100,
            Name = "Resolve Test Type",
            BringYourOwn = false,
            RegistrationDurationSeconds = 0,
            PreparationDurationSeconds = 0,
            BettingModel = (int)BettingModel.FixedOdds,
            EliminationMode = (int)ArenaEliminationMode.NoElimination,
            AllowSurrender = true,
            AppearanceFee = 0m,
            VictoryFee = 0m,
            PayNpcAppearanceFee = false,
            EloStyle = (int)ArenaEloStyle.TeamAverage,
            EloKFactor = 32m
        };
        MudSharp.Models.ArenaEvent eventModel = new()
        {
            Id = 300,
            ArenaId = 100,
            ArenaEventTypeId = 200,
            State = (int)state,
            ResolvedAt = settled ? DateTime.UtcNow : null,
            CompletedAt = interruptedAbort ? DateTime.UtcNow : null,
            BringYourOwn = false,
            RegistrationDurationSeconds = 0,
            PreparationDurationSeconds = 0,
            BettingModel = (int)BettingModel.FixedOdds,
            AppearanceFee = 0m,
            VictoryFee = 0m,
            PayNpcAppearanceFee = false,
            CreatedAt = DateTime.UtcNow,
            ScheduledAt = DateTime.UtcNow
        };

		if (contested)
		{
			eventTypeModel.ArenaEventTypeSides.Add(new MudSharp.Models.ArenaEventTypeSide { Index = 0, Capacity = 1 });
			eventTypeModel.ArenaEventTypeSides.Add(new MudSharp.Models.ArenaEventTypeSide { Index = 1, Capacity = 1 });
		}

        arenaModel.ArenaEventTypes.Add(eventTypeModel);
		if (busy)
		{
			eventModel.RegistrationOpensAt = DateTime.UtcNow.AddMinutes(-15);
			eventModel.ScheduledAt = eventModel.RegistrationOpensAt.Value.AddMinutes(11);
			eventModel.RegistrationDurationSeconds = 600;
			eventModel.PreparationDurationSeconds = 60;
			arenaModel.ArenaEvents.Add(new MudSharp.Models.ArenaEvent
			{
				Id = 301, ArenaId = 100, ArenaEventTypeId = 200, State = (int)ArenaEventState.Live
			});
		}

        arenaModel.ArenaEvents.Add(eventModel);
        var arena = new CombatArena(arenaModel, gameworld.Object);
        var arenas = new All<ICombatArena> { arena };
        gameworld.SetupGet(x => x.CombatArenas).Returns(arenas);
        return (ArenaEvent)arena.ActiveEvents.Single(x => x.Id == eventModel.Id);
    }

    private static Mock<IFuturemud> BuildGameworld(IArenaBettingService bettingService,
        IArenaFinanceService financeService)
    {
        Mock<IFuturemud> gameworld = new();
        Mock<IEconomicZone> zone = new();
        zone.SetupGet(x => x.Id).Returns(1L);
        zone.SetupGet(x => x.Name).Returns("Zone");
        Mock<ICurrency> currency = new();
        currency.SetupGet(x => x.Id).Returns(1L);
        currency.SetupGet(x => x.Name).Returns("Currency");

        Mock<IUneditableAll<IEconomicZone>> zones = new();
        zones.Setup(x => x.Get(1L)).Returns(zone.Object);
        Mock<IUneditableAll<ICurrency>> currencies = new();
        currencies.Setup(x => x.Get(1L)).Returns(currency.Object);
        Mock<IUneditableAll<IBankAccount>> bankAccounts = new();
        Mock<IUneditableAll<IFutureProg>> futureProgs = new();
        futureProgs.Setup(x => x.Get(It.IsAny<long>())).Returns((IFutureProg?)null);
        Mock<IUneditableAll<IRoom>> rooms = new();
        rooms.Setup(x => x.Get(It.IsAny<long>())).Returns((IRoom?)null);
        Mock<IArenaScheduler> arenaScheduler = new();
        Mock<ISaveManager> saveManager = new();

        gameworld.SetupGet(x => x.EconomicZones).Returns(zones.Object);
        gameworld.SetupGet(x => x.Currencies).Returns(currencies.Object);
        gameworld.SetupGet(x => x.BankAccounts).Returns(bankAccounts.Object);
        gameworld.SetupGet(x => x.FutureProgs).Returns(futureProgs.Object);
        gameworld.SetupGet(x => x.Rooms).Returns(rooms.Object);
        gameworld.SetupGet(x => x.Actors).Returns(new All<ICharacter>());
        gameworld.SetupGet(x => x.ArenaParticipationService).Returns(Mock.Of<IArenaParticipationService>());
        gameworld.SetupGet(x => x.ArenaScheduler).Returns(arenaScheduler.Object);
        gameworld.SetupGet(x => x.SaveManager).Returns(saveManager.Object);
        gameworld.SetupGet(x => x.ArenaBettingService).Returns(bettingService);
        gameworld.SetupGet(x => x.ArenaFinanceService).Returns(financeService);
        gameworld.SetupGet(x => x.CombatArenas).Returns(new All<ICombatArena>());
        gameworld.Setup(x => x.SystemMessage(It.IsAny<string>(), It.IsAny<bool>()));

        return gameworld;
    }
}
