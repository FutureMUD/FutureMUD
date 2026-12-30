#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Arenas;
using MudSharp.Character;
using MudSharp.Character.Name;
using MudSharp.Combat;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.Models;
using MudSharp.PerceptionEngine;
using System;
using System.Linq;

namespace MudSharp_Unit_Tests.Arenas;

[TestClass]
public class ArenaEventCleanupTests
{
	[TestMethod]
	[DataRow(ArenaEventState.Resolving, 1)]
	[DataRow(ArenaEventState.Cleanup, 0)]
	public void RebootRecovery_OnlyDisengagesParticipantsWhoseReturnIsPending(ArenaEventState state, int expected)
	{
		var combat = new Mock<ICombat>();
		var character = new Mock<ICharacter>();
		character.SetupGet(x => x.Id).Returns(500L);
		character.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		character.SetupGet(x => x.Combat).Returns(combat.Object);
		character.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		var world = BuildGameworld(character.Object);
		var bout = BuildLiveEvent(world.Object, state: state);
		world.SetupGet(x => x.CombatArenas).Returns(new All<ICombatArena> { bout.Arena });

		new ArenaLifecycleService(world.Object).RebootRecovery();

		Assert.AreEqual(ArenaEventState.Aborted, bout.State);
		combat.Verify(x => x.LeaveCombat(character.Object), Times.Exactly(expected));
		Mock.Get(world.Object.ArenaParticipationService)
			.Verify(x => x.ClearParticipation(bout), Times.Exactly(expected));
	}

    [TestMethod]
    public void Cleanup_ParticipantInCombat_LeavesCombat()
    {
        Mock<ICombat> combat = new();
        Mock<IOutputHandler> outputHandler = new();
        Mock<ICharacter> character = new();
        character.SetupGet(x => x.Id).Returns(500L);
        character.SetupGet(x => x.IsPlayerCharacter).Returns(true);
        character.SetupGet(x => x.Combat).Returns(combat.Object);
        character.SetupGet(x => x.OutputHandler).Returns(outputHandler.Object);
        character.Setup(x => x.CombinedEffectsOfType<ArenaPreparingEffect>())
            .Returns([]);
        character.Setup(x => x.CombinedEffectsOfType<ArenaStagingEffect>())
            .Returns([]);
        character.Setup(x => x.CombinedEffectsOfType<ArenaParticipantPreparationEffect>())
            .Returns([]);

        Mock<IFuturemud> gameworld = BuildGameworld(character.Object);
        IArenaEvent arenaEvent = BuildLiveEvent(gameworld.Object);

        arenaEvent.Cleanup();
		arenaEvent.Complete();

        combat.Verify(x => x.LeaveCombat(character.Object), Times.Once);
    }

    [TestMethod]
    public void Cleanup_ClearsScoringSnapshots()
    {
        Mock<ICharacter> attacker = new();
        attacker.SetupGet(x => x.Id).Returns(500L);
        attacker.SetupGet(x => x.IsPlayerCharacter).Returns(true);
        attacker.Setup(x => x.CombinedEffectsOfType<ArenaPreparingEffect>())
            .Returns([]);
        attacker.Setup(x => x.CombinedEffectsOfType<ArenaStagingEffect>())
            .Returns([]);
        attacker.Setup(x => x.CombinedEffectsOfType<ArenaParticipantPreparationEffect>())
            .Returns([]);
        Mock<ICharacter> defender = new();
        defender.SetupGet(x => x.Id).Returns(501L);

        Mock<IFuturemud> gameworld = BuildGameworld(attacker.Object);
        MudSharp.Arenas.ArenaEvent arenaEvent = (MudSharp.Arenas.ArenaEvent)BuildLiveEvent(gameworld.Object);
        const int samples = 600;
        for (int i = 0; i < samples; i++)
        {
            arenaEvent.RecordScoringCandidate(new ArenaScoringSnapshot(
                attacker.Object,
                defender.Object,
                0,
                1,
                1,
                1,
                "head",
                "head"));
        }

        Assert.IsTrue(arenaEvent.ScoringSnapshots.Any());
        Assert.IsTrue(arenaEvent.ScoringSnapshots.Count < samples);

        arenaEvent.Cleanup();

        Assert.IsFalse(arenaEvent.ScoringSnapshots.Any());
    }

    [TestMethod]
    public void CanSurrender_RegisteredParticipantWithoutArenaBoutCombat_ReturnsFalse()
    {
        Mock<ICharacter> character = new();
        character.SetupGet(x => x.Id).Returns(500L);
        character.SetupGet(x => x.IsPlayerCharacter).Returns(true);

        Mock<IFuturemud> gameworld = BuildGameworld(character.Object);
        IArenaEvent arenaEvent = BuildLiveEvent(gameworld.Object);

        (bool truth, _) = arenaEvent.CanSurrender(character.Object);

        Assert.IsFalse(truth);
    }

	[TestMethod]
	[DataRow(true, false, true)]
	[DataRow(false, false, false)]
	[DataRow(true, true, false)]
	public void Resolve_StopsOnlyFriendlyArenaBoutsBeforeDeferredCleanup(bool friendly, bool outsider, bool stop)
	{
		var room = Mock.Of<IRoom>();
		var combat = new Mock<ICombat>();
		combat.SetupGet(x => x.Friendly).Returns(friendly);
		var red = Mock.Of<ICharacter>(x => x.Id == 500 && x.IsPlayerCharacter && x.Location == room && x.Combat == combat.Object);
		var white = Mock.Of<ICharacter>(x => x.Id == 501 && x.IsPlayerCharacter && x.Location == room && x.Combat == combat.Object);
		var guest = Mock.Of<ICharacter>(x => x.Id == 502 && x.Location == room);
		combat.SetupGet(x => x.Combatants).Returns(outsider ? [red, white, guest] : [red, white]);
		var world = BuildGameworld(red);
		world.Setup(x => x.TryGetCharacter(501L, It.IsAny<bool>())).Returns(white);
		Mock.Get(world.Object.Rooms).Setup(x => x.Get(1L)).Returns(room);
		world.SetupGet(x => x.ArenaBettingService).Returns(Mock.Of<IArenaBettingService>());
		var bout = BuildLiveEvent(world.Object, points: true);
		bout.RecordOutcome(ArenaOutcome.Win, [0]);

		bout.Resolve();
		bout.Resolve();

		Assert.AreEqual(ArenaEventState.Resolving, bout.State);
		Assert.AreEqual(ArenaOutcome.Win, bout.Outcome);
		combat.Verify(x => x.LeaveCombat(red), stop ? Times.Once() : Times.Never());
		combat.Verify(x => x.LeaveCombat(white), stop ? Times.Once() : Times.Never());
		combat.Verify(x => x.LeaveCombat(guest), Times.Never);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void Surrender_PointsBout_ResolvesOnceEvenWhenScorecardFavoursConcedingFighter(bool teammate)
	{
		var room = Mock.Of<IRoom>();
		var combat = new Mock<ICombat>();
		var red = Mock.Of<ICharacter>(x => x.Id == 500 && x.IsPlayerCharacter && x.Location == room && x.Combat == combat.Object);
		var white = Mock.Of<ICharacter>(x => x.Id == 501 && x.IsPlayerCharacter && x.Location == room && x.Combat == combat.Object);
		var partner = Mock.Of<ICharacter>(x => x.Id == 502 && x.IsPlayerCharacter && x.Location == room && x.Combat == combat.Object);
		combat.SetupGet(x => x.Combatants).Returns(teammate ? [red, white, partner] : [red, white]);
		var world = BuildGameworld(red);
		world.Setup(x => x.TryGetCharacter(501L, It.IsAny<bool>())).Returns(white);
		world.Setup(x => x.TryGetCharacter(502L, It.IsAny<bool>())).Returns(partner);
		Mock.Get(world.Object.Rooms).Setup(x => x.Get(1L)).Returns(room);
		var scorecard = new Mock<IFutureProg>();
		scorecard.Setup(x => x.ExecuteCollection<decimal>(It.IsAny<object[]>())).Returns([0m, 0m]);
		Mock.Get(world.Object.FutureProgs).Setup(x => x.Get(2L)).Returns(scorecard.Object);
		var betting = new Mock<IArenaBettingService>();
		world.SetupGet(x => x.ArenaBettingService).Returns(betting.Object);
		world.SetupGet(x => x.ArenaLifecycleService).Returns(new ArenaLifecycleService(world.Object));
		var bout = BuildLiveEvent(world.Object, points: true, teammate: teammate);

		bout.Surrender(red);
		combat.Verify(x => x.LeaveCombat(red), Times.Once);
		if (teammate)
		{
			Assert.AreEqual(ArenaEventState.Live, bout.State);
			Assert.IsNull(bout.Outcome);
			bout.Surrender(partner);
		}

		Assert.AreEqual(ArenaEventState.Resolving, bout.State);
		Assert.AreEqual(ArenaOutcome.Win, bout.Outcome);
		CollectionAssert.AreEqual(new[] { 1 }, bout.WinningSides!.ToArray());
		Assert.IsFalse(bout.TryResolveFromElimination());
		bout.Resolve();
		betting.Verify(x => x.Settle(bout, ArenaOutcome.Win, It.Is<System.Collections.Generic.IEnumerable<int>>(s => s.Single() == 1)), Times.Once);
		scorecard.Verify(x => x.ExecuteCollection<decimal>(It.IsAny<object[]>()), Times.Never);
	}

	[TestMethod]
	public void SignUp_WagerAlreadyPlaced_RejectsBeforeMovingOrRegisteringCharacter()
	{
		var actor = Mock.Of<ICharacter>(x => x.Id == 503 && x.IsPlayerCharacter);
		var world = BuildGameworld(actor);
		var betting = new Mock<IArenaBettingService>();
		world.SetupGet(x => x.ArenaBettingService).Returns(betting.Object);
		var bout = BuildLiveEvent(world.Object, points: true, state: ArenaEventState.RegistrationOpen);
		var combatant = bout.EventType.Sides.First().EligibleClasses.Single();
		betting.Setup(x => x.HasActiveBet(actor, bout)).Returns(true);
		Assert.IsFalse(bout.CanSignUp(actor, 0, combatant).Truth);
		Assert.ThrowsExactly<InvalidOperationException>(() => bout.SignUp(actor, 1, combatant));
		Assert.IsFalse(bout.Participants.Any(x => x.CharacterId == actor.Id));
	}

    private static IArenaEvent BuildLiveEvent(IFuturemud gameworld, bool points = false, bool teammate = false,
		ArenaEventState state = ArenaEventState.Live)
    {
        Arena arenaModel = new()
        {
            Id = 100,
            Name = "Cleanup Test Arena",
            EconomicZoneId = 1,
            CurrencyId = 1,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false,
            SignupEcho = string.Empty
        };

        MudSharp.Models.ArenaCombatantClass classModel = new()
        {
            Id = 400,
            ArenaId = 100,
            Name = "General",
            Description = string.Empty,
            EligibilityProgId = 1,
            ResurrectNpcOnDeath = false,
            FullyRestoreNpcOnCompletion = true,
            DefaultSignatureColour = string.Empty
        };
        arenaModel.ArenaCombatantClasses.Add(classModel);

        MudSharp.Models.ArenaEventType eventTypeModel = new()
        {
            Id = 200,
            ArenaId = 100,
            Name = "Cleanup Type",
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
        arenaModel.ArenaEventTypes.Add(eventTypeModel);

        MudSharp.Models.ArenaEvent eventModel = new()
        {
            Id = 300,
            ArenaId = 100,
            ArenaEventTypeId = 200,
            State = (int)state,
			ResolvedAt = state is ArenaEventState.Resolving or ArenaEventState.Cleanup ? DateTime.UtcNow : null,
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
        eventModel.ArenaSignups.Add(new MudSharp.Models.ArenaSignup
        {
            Id = 600,
            ArenaEventId = 300,
            CharacterId = 500,
            CombatantClassId = 400,
            SideIndex = 0,
            IsNpc = false,
            StageName = string.Empty,
            SignatureColour = string.Empty,
            SignedUpAt = DateTime.UtcNow
        });
		if (points)
		{
			arenaModel.ArenaRooms.Add(new ArenaRoom { RoomId = 1, Role = (int)ArenaRoomRole.ArenaFloor });
			eventTypeModel.EliminationMode = (int)ArenaEliminationMode.PointsElimination;
			eventTypeModel.ResolutionOverrideProgId = 2;
			for (var index = 0; index < 2; ++index)
			{
				eventTypeModel.ArenaEventTypeSides.Add(new MudSharp.Models.ArenaEventTypeSide
				{
					Index = index, Capacity = teammate && index == 0 ? 2 : 1,
					ArenaEventTypeSideAllowedClasses = { new ArenaEventTypeSideAllowedClass { ArenaCombatantClassId = 400 } }
				});
			}

			eventModel.ArenaSignups.Add(new ArenaSignup
			{
				Id = 601, CharacterId = 501, CombatantClassId = 400, SideIndex = 1, StageName = "White"
			});
			if (teammate)
			{
				eventModel.ArenaSignups.Add(new ArenaSignup
				{
					Id = 602, CharacterId = 502, CombatantClassId = 400, SideIndex = 0
				});
			}
		}
        arenaModel.ArenaEvents.Add(eventModel);

        CombatArena arena = new(arenaModel, gameworld);
        return arena.ActiveEvents.Single();
    }

    private static Mock<IFuturemud> BuildGameworld(ICharacter participant)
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
        Mock<IUneditableAll<IRandomNameProfile>> randomNameProfiles = new();
        randomNameProfiles.Setup(x => x.Get(It.IsAny<long>())).Returns((IRandomNameProfile?)null);
        Mock<IUneditableAll<IRoom>> rooms = new();
        rooms.Setup(x => x.Get(It.IsAny<long>())).Returns((IRoom?)null);
        Mock<IArenaScheduler> arenaScheduler = new();
        Mock<IArenaParticipationService> participationService = new();
        Mock<ISaveManager> saveManager = new();

        gameworld.SetupGet(x => x.EconomicZones).Returns(zones.Object);
        gameworld.SetupGet(x => x.Currencies).Returns(currencies.Object);
        gameworld.SetupGet(x => x.BankAccounts).Returns(bankAccounts.Object);
        gameworld.SetupGet(x => x.FutureProgs).Returns(futureProgs.Object);
        gameworld.SetupGet(x => x.RandomNameProfiles).Returns(randomNameProfiles.Object);
        gameworld.SetupGet(x => x.Rooms).Returns(rooms.Object);
        gameworld.SetupGet(x => x.ArenaScheduler).Returns(arenaScheduler.Object);
        gameworld.SetupGet(x => x.ArenaParticipationService).Returns(participationService.Object);
        gameworld.SetupGet(x => x.SaveManager).Returns(saveManager.Object);
        gameworld.SetupGet(x => x.CombatArenas).Returns(new All<ICombatArena>());
        gameworld.SetupGet(x => x.Actors).Returns(new All<ICharacter>());
        gameworld.Setup(x => x.TryGetCharacter(500L, It.IsAny<bool>())).Returns(participant);
        gameworld.Setup(x => x.SystemMessage(It.IsAny<string>(), It.IsAny<bool>()));

        return gameworld;
    }
}
