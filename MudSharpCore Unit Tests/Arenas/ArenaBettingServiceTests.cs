#nullable enable
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Arenas;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.Models;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Law;
using MudSharp.RPG.Influences;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp_Unit_Tests.Arenas;

[TestClass]
public class ArenaBettingServiceTests
{
	private static ICurrency CashCurrency(params decimal[] denominations)
	{
		var model = new MudSharp.Models.Currency { Id = 1, Name = "Test coins" };
		foreach (var value in denominations)
		{
			model.Coins.Add(new MudSharp.Models.Coin { Id = model.Coins.Count + 1, Value = value, UseForChange = true });
		}

		return new MudSharp.Economy.Currency.Currency(model, Mock.Of<IFuturemud>());
	}

    private static FuturemudDatabaseContext BuildContext()
    {
        DbContextOptions<FuturemudDatabaseContext> options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString())
        .Options;
        return new FuturemudDatabaseContext(options);
    }

    private static ArenaBettingService CreateService(FuturemudDatabaseContext context, Mock<IArenaFinanceService> financeMock, Mock<IArenaBetPaymentService> paymentMock, Dictionary<long, ICharacter> characters, IEnumerable<ILegalAuthority>? legalAuthorities = null, bool refundUnbacked = false, ICombatArena? arena = null, IInfluenceService? influences = null)
    {
        Mock<IUneditableAll<ICharacter>> charactersSet = new();
        charactersSet.Setup(x => x.Get(It.IsAny<long>())).Returns<long>(id => characters.TryGetValue(id, out ICharacter? value) ? value : null!);
        charactersSet.Setup(x => x.Has(It.IsAny<ICharacter>()))
            .Returns<ICharacter>(c => c is not null && characters.ContainsKey(c.Id));
        charactersSet.Setup(x => x.Has(It.IsAny<long>())).Returns<long>(id => characters.ContainsKey(id));
        Mock<IFuturemud> gameworld = new();
        gameworld.SetupGet(x => x.Influences).Returns(influences);
        gameworld.Setup(x => x.Characters).Returns(charactersSet.Object);
        gameworld.Setup(x => x.TryGetCharacter(It.IsAny<long>(), It.IsAny<bool>())).Returns<long, bool>((id, _) => characters.TryGetValue(id, out ICharacter? value) ? value : null!);
        All<ILegalAuthority> authoritySet = new();
        foreach (ILegalAuthority authority in legalAuthorities ?? Enumerable.Empty<ILegalAuthority>())
        {
            authoritySet.Add(authority);
        }
        gameworld.SetupGet(x => x.LegalAuthorities).Returns(authoritySet);
		if (arena is not null)
		{
			gameworld.SetupGet(x => x.CombatArenas).Returns(new All<ICombatArena> { arena });
		}
		gameworld.Setup(x => x.GetStaticBool("ArenaRefundUnbackedPools")).Returns(refundUnbacked);
        return new ArenaBettingService(gameworld.Object, financeMock.Object, paymentMock.Object, () => context);
    }

    private static IArenaEvent BuildEvent(Mock<ICombatArena> arena, BettingModel model, ArenaEventState state,
        IEnumerable<IArenaParticipant>? participants = null, int sideCount = 1)
    {
        List<IArenaEventTypeSide> sides = Enumerable.Range(0, Math.Max(1, sideCount))
            .Select(index =>
            {
                Mock<IArenaEventTypeSide> side = new();
                side.Setup(x => x.Index).Returns(index);
                return side.Object;
            })
            .ToList();
        Mock<IArenaEventType> eventType = new();
        eventType.Setup(x => x.BettingModel).Returns(model);
        eventType.Setup(x => x.Sides).Returns(sides);
        Mock<IArenaEvent> evt = new();
        evt.Setup(x => x.Id).Returns(42L);
        evt.Setup(x => x.State).Returns(state);
		evt.SetupGet(x => x.BettingModel).Returns(model);
        evt.Setup(x => x.Arena).Returns(arena.Object);
        evt.Setup(x => x.EventType).Returns(eventType.Object);
        evt.Setup(x => x.Participants).Returns(participants ?? new List<IArenaParticipant>());
        evt.Setup(x => x.Name).Returns("Test Bout");
        return evt.Object;
    }

    private static IArenaParticipant BuildParticipant(long characterId, int sideIndex, decimal startingRating)
    {
        Mock<ICharacter> character = new();
        character.SetupGet(x => x.Id).Returns(characterId);
        Mock<ICombatantClass> combatantClass = new();
        combatantClass.SetupGet(x => x.Id).Returns(characterId + 1000L);
        Mock<IArenaParticipant> participant = new();
        participant.SetupGet(x => x.CharacterId).Returns(characterId);
        participant.SetupGet(x => x.Character).Returns(character.Object);
        participant.SetupGet(x => x.ActiveCharacter).Returns(character.Object);
        participant.SetupGet(x => x.CombatantClass).Returns(combatantClass.Object);
        participant.SetupGet(x => x.SideIndex).Returns(sideIndex);
        participant.SetupGet(x => x.StartingRating).Returns(startingRating);
        return participant.Object;
    }

    private static Mock<ILegalAuthority> CreateLegalAuthority(long id)
    {
        Mock<ILegalAuthority> authority = new();
        authority.SetupGet(x => x.Id).Returns(id);
        authority.SetupGet(x => x.Name).Returns($"Authority {id}");
        authority.SetupGet(x => x.FrameworkItemType).Returns("LegalAuthority");
        return authority;
    }

    private static void SeedArenaGraph(FuturemudDatabaseContext context, long arenaId, long eventTypeId, long eventId,
        ArenaEventState state = ArenaEventState.Live)
    {
        context.Arenas.Add(new Arena
        {
            Id = arenaId,
            Name = $"Arena {arenaId}",
            EconomicZoneId = 1,
            CurrencyId = 1,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false,
            SignupEcho = string.Empty
        });
        context.ArenaEventTypes.Add(new MudSharp.Models.ArenaEventType
        {
            Id = eventTypeId,
            ArenaId = arenaId,
            Name = $"Type {eventTypeId}",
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
        });
        context.ArenaEvents.Add(new MudSharp.Models.ArenaEvent
        {
            Id = eventId,
            ArenaId = arenaId,
            ArenaEventTypeId = eventTypeId,
            State = (int)state,
            BringYourOwn = false,
            RegistrationDurationSeconds = 0,
            PreparationDurationSeconds = 0,
            BettingModel = (int)BettingModel.FixedOdds,
            AppearanceFee = 0m,
            VictoryFee = 0m,
            PayNpcAppearanceFee = false,
            CreatedAt = DateTime.UtcNow,
            ScheduledAt = DateTime.UtcNow
        });
        context.SaveChanges();
    }

    [TestMethod]
    public void CanBet_ReturnsFalse_WhenStateClosed()
    {
        using FuturemudDatabaseContext context = BuildContext();
        Mock<IArenaFinanceService> financeMock = new();
        Mock<IArenaBetPaymentService> paymentMock = new();
        Dictionary<long, ICharacter> characters = new();
        ArenaBettingService service = CreateService(context, financeMock, paymentMock, characters);
        Mock<ICombatArena> arena = new();
        Mock<IArenaEvent> evt = new();
        evt.Setup(x => x.State).Returns(ArenaEventState.Completed);
        evt.Setup(x => x.Participants).Returns(new List<IArenaParticipant>());
        evt.Setup(x => x.Id).Returns(1L);
        Mock<ICharacter> actor = new();
        actor.Setup(x => x.Id).Returns(5L);
        (bool Truth, string Reason) result = service.CanBet(actor.Object, evt.Object);
        Assert.IsFalse(result.Truth);
    }

    [TestMethod]
    public void CanBet_ReturnsFalse_WhenParticipantCharacterReferenceDiffers()
    {
        using FuturemudDatabaseContext context = BuildContext();
        Mock<IArenaFinanceService> financeMock = new();
        Mock<IArenaBetPaymentService> paymentMock = new();
        ArenaBettingService service = CreateService(context, financeMock, paymentMock, new Dictionary<long, ICharacter>());
        Mock<ICharacter> actor = new();
        actor.SetupGet(x => x.Id).Returns(10L);
        Mock<ICharacter> cachedParticipantCharacter = new();
        cachedParticipantCharacter.SetupGet(x => x.Id).Returns(10L);
        Mock<IArenaParticipant> participant = new();
        participant.SetupGet(x => x.CharacterId).Returns(10L);
        participant.SetupGet(x => x.Character).Returns(cachedParticipantCharacter.Object);
        Mock<ICombatArena> arena = new();
        IArenaEvent evt = BuildEvent(arena, BettingModel.FixedOdds, ArenaEventState.RegistrationOpen,
            new[] { participant.Object }, sideCount: 2);

        (bool Truth, string Reason) result = service.CanBet(actor.Object, evt);

        Assert.IsFalse(result.Truth);
        StringAssert.Contains(result.Reason, "Participants cannot bet");
    }

	[TestMethod]
	public void PlaceBet_WithBettingRooms_RequiresLocalPresenceBeforeTakingCoins()
	{
		using var context = BuildContext();
		var arena = new Mock<ICombatArena>();
		var gallery = Mock.Of<IRoom>();
		var counter = Mock.Of<IRoom>();
		arena.SetupGet(x => x.BettingRooms).Returns([gallery, counter]);
		var evt = BuildEvent(arena, BettingModel.PariMutuel, ArenaEventState.RegistrationOpen);
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Id).Returns(10L);
		actor.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		var payment = new Mock<IArenaBetPaymentService>();
		var service = CreateService(context, new(), payment, new());
		var error = Assert.ThrowsExactly<InvalidOperationException>(() => service.PlaceBet(actor.Object, evt, 0, 24m));
		StringAssert.Contains(error.Message, "betting rooms");
		payment.Verify(x => x.CollectStake(It.IsAny<ICharacter>(), evt, It.IsAny<decimal>()), Times.Never);
		Assert.IsFalse(context.ArenaBets.Any());
		foreach (var allowed in new[] { gallery, counter })
		{
			actor.SetupGet(x => x.Location).Returns(allowed);
			Assert.IsTrue(service.CanBet(actor.Object, evt).Truth);
		}
	}

	[TestMethod]
	[DataRow(true, ArenaOutcome.Win)]
	[DataRow(true, ArenaOutcome.Draw)]
	[DataRow(false, ArenaOutcome.Draw)]
	public void Settle_UnbackedResult_UsesPoolPolicyAndKeepsContestResult(bool refund, ArenaOutcome result)
	{
		using var context = BuildContext();
		var arena = new Mock<ICombatArena>();
		arena.SetupGet(x => x.Id).Returns(1L);
		arena.SetupGet(x => x.Currency).Returns(CashCurrency(1m));
		var evt = BuildEvent(arena, BettingModel.PariMutuel, ArenaEventState.RegistrationOpen, sideCount: 2);
		SeedArenaGraph(context, 1, 1, evt.Id);
		var bettor = Mock.Of<ICharacter>(x => x.Id == 301 && x.OutputHandler == Mock.Of<IOutputHandler>());
		var payment = new Mock<IArenaBetPaymentService>();
		payment.Setup(x => x.CollectStake(bettor, evt, 24m)).Returns((true, string.Empty));
		payment.Setup(x => x.TryDisburse(bettor, evt, 24m)).Returns(true);
		var service = CreateService(context, new(), payment, new() { [301] = bettor }, refundUnbacked: refund);
		service.PlaceBet(bettor, evt, 0, 24m);
		Mock.Get(evt).SetupGet(x => x.State).Returns(ArenaEventState.Resolving);
		Mock.Get(evt.EventType).SetupGet(x => x.BettingModel).Returns(BettingModel.FixedOdds);
		int[] winners = result == ArenaOutcome.Draw ? [] : [1];
		service.Settle(evt, result, winners);
		context.ChangeTracker.Clear();
		service.Settle(evt, result, winners);
		Assert.AreEqual(refund, context.ArenaBets.Single().IsCancelled);
		Assert.AreEqual(refund ? 24m : 0m, context.ArenaBetPayouts.Sum(x => x.Amount));
		Assert.IsNotNull(context.ArenaEvents.Single().ResolvedAt);
		Assert.IsNull(context.ArenaEvents.Single().CompletedAt);
		payment.Verify(x => x.TryDisburse(bettor, evt, 24m), refund ? Times.Once() : Times.Never());
		Mock.Get(evt).Verify(x => x.RecordOutcome(ArenaOutcome.Aborted, It.IsAny<System.Collections.Generic.IEnumerable<int>>()), Times.Never);
	}

	[TestMethod]
	public void HasActiveBet_UsesIdentityAndEventAndClearsOnCancellation()
	{
		using var context = BuildContext();
		var arena = new Mock<ICombatArena>();
		arena.SetupGet(x => x.Currency).Returns(CashCurrency(1m));
		var evt = BuildEvent(arena, BettingModel.PariMutuel, ArenaEventState.RegistrationOpen);
		var bettor = Mock.Of<ICharacter>(x => x.Id == 301 && x.Identity.Id == 10 && x.OutputHandler == Mock.Of<IOutputHandler>());
		var alternate = Mock.Of<ICharacter>(x => x.Id == 302 && x.Identity.Id == 10);
		var payment = new Mock<IArenaBetPaymentService>();
		payment.Setup(x => x.CollectStake(bettor, evt, 24m)).Returns((true, string.Empty));
		var service = CreateService(context, new(), payment, new() { [10] = bettor });
		var quote = service.GetQuote(evt, 0);
		Assert.AreEqual((0m, 0.10m), quote.PariMutuel!.Value);
		Assert.IsFalse(context.ArenaBetPools.Any());
		service.PlaceBet(bettor, evt, 0, 24m);
		context.ChangeTracker.Clear();
		Assert.IsTrue(service.HasActiveBet(alternate, evt));
		Assert.IsFalse(service.CanBet(alternate, evt).Truth);
		Assert.IsFalse(service.HasActiveBet(alternate, Mock.Of<IArenaEvent>(x => x.Id == 43)));
		service.CancelBet(bettor, evt);
		Assert.IsFalse(service.HasActiveBet(alternate, evt));
		Assert.ThrowsExactly<InvalidOperationException>(() => service.CancelBet(bettor, evt));
		Assert.AreEqual(1, context.ArenaBetPayouts.Count());
	}

	[TestMethod]
	public void CollectStake_AmountCannotBeRefundedInCoins_DeclinesBeforeTakingPayment()
	{
		var arena = new Mock<ICombatArena>();
		arena.SetupGet(x => x.Currency).Returns(CashCurrency(2m, 5m));
		var evt = BuildEvent(arena, BettingModel.PariMutuel, ArenaEventState.RegistrationOpen);
		var result = new ArenaBetPaymentService().CollectStake(Mock.Of<ICharacter>(), evt, 3m);
		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Error, "returned exactly");
	}

	[TestMethod]
	[DataRow(true, false)]
	[DataRow(false, false)]
	[DataRow(false, true)]
	public void Settle_FractionalPoolShare_FundsWholeCoinsExactlyOnce(bool delivered, bool draw)
	{
		using var context = BuildContext();
		var arena = new Mock<ICombatArena>();
		arena.SetupGet(x => x.Id).Returns(1L);
		arena.SetupGet(x => x.Currency).Returns(CashCurrency(1m, 2m, 12m, 24m));
		var balance = 0m;
		arena.SetupGet(x => x.CashBalance).Returns(() => balance);
		arena.Setup(x => x.Credit(It.IsAny<decimal>(), It.IsAny<string>())).Callback<decimal, string>((amount, _) => balance += amount);
		arena.Setup(x => x.Debit(It.IsAny<decimal>(), It.IsAny<string>())).Callback<decimal, string>((amount, _) => balance -= amount);
		arena.Setup(x => x.EnsureFunds(45m)).Returns((true, string.Empty));
		var evt = BuildEvent(arena, BettingModel.PariMutuel, ArenaEventState.RegistrationOpen, sideCount: 2);
		SeedArenaGraph(context, 1, 1, evt.Id);
		var finance = new Mock<IArenaFinanceService>();
		finance.Setup(x => x.IsSolvent(arena.Object, 45m)).Returns((true, string.Empty));
		var payment = new Mock<IArenaBetPaymentService>();
		payment.Setup(x => x.CollectStake(It.IsAny<ICharacter>(), evt, 24m)).Returns((true, string.Empty));
		var winner = Mock.Of<ICharacter>(x => x.Id == 25 && x.OutputHandler == Mock.Of<IOutputHandler>());
		var loser = Mock.Of<ICharacter>(x => x.Id == 26);
		payment.Setup(x => x.TryDisburse(winner, evt, 45m)).Returns(delivered);
		var service = CreateService(context, finance, payment, new() { [25] = winner, [26] = loser });
		service.PlaceBet(winner, evt, draw ? null : 0, 24m);
		service.PlaceBet(loser, evt, 1, 24m);
		var outcome = draw ? ArenaOutcome.Draw : ArenaOutcome.Win;
		int[] winners = draw ? [] : [0];
		service.Settle(evt, outcome, winners);
		context.ChangeTracker.Clear();
		service.Settle(evt, outcome, winners);
		var payout = context.ArenaBetPayouts.Single();
		Assert.AreEqual(45m, payout.Amount);
		Assert.AreEqual(25L, payout.CharacterId);
		Assert.AreEqual(delivered, payout.CollectedAt.HasValue);
		Assert.AreEqual(3m, balance);
		Assert.AreEqual(balance, context.Arenas.Single().VirtualBalance);
		payment.Verify(x => x.TryDisburse(winner, evt, 45m), Times.Once);
	}

	[TestMethod]
	[DataRow(ArenaPayoutType.Bet, false, true)]
	[DataRow(ArenaPayoutType.Bet, true, false)]
	[DataRow(ArenaPayoutType.Appearance, false, false)]
	public void Collect_LegacyFraction_RepairsOnlyFundedWinningsOnce(ArenaPayoutType type, bool cancelled, bool paid)
	{
		using var context = BuildContext();
		SeedArenaGraph(context, 1, 1, 42, ArenaEventState.Completed);
		context.ArenaBets.Add(new ArenaBet
		{
			ArenaEventId = 42, CharacterId = 25, Stake = 24m, IsCancelled = cancelled, ModelSnapshot = "{}"
		});
		context.ArenaBetPayouts.Add(new ArenaBetPayout
		{
			ArenaEventId = 42, CharacterId = 25, Amount = 45.6m, PayoutType = (int)type, CreatedAt = DateTime.UtcNow
		});
		context.SaveChanges();
		var arena = new Mock<ICombatArena>();
		arena.SetupGet(x => x.Id).Returns(1L);
		arena.SetupGet(x => x.Currency).Returns(CashCurrency(1m, 24m));
		var actor = Mock.Of<ICharacter>(x => x.Id == 25);
		var payment = new Mock<IArenaBetPaymentService>();
		payment.Setup(x => x.TryDisburse(actor, arena.Object, 45m)).Returns(true);
		var service = CreateService(context, new(), payment, new() { [25] = actor }, arena: arena.Object);
		var first = service.CollectOutstandingPayouts(actor, 42);
		Assert.AreEqual(paid ? 45m : 0m, first.CollectedAmount);
		context.ChangeTracker.Clear();
		Assert.AreEqual(0, service.CollectOutstandingPayouts(actor, 42).CollectedCount);
		Assert.AreEqual(paid ? 45m : 45.6m, context.ArenaBetPayouts.Single().Amount);
		arena.Verify(x => x.Credit(0.6m, It.IsAny<string>()), paid ? Times.Once() : Times.Never());
		payment.Verify(x => x.TryDisburse(actor, arena.Object, 45m), paid ? Times.Once() : Times.Never());
	}

	[TestMethod]
	public void PayableWinnings_NonDecimalChange_PreservesStakeAndUsesCurrencyDenominations()
	{
		var currency = CashCurrency(0.25m, 1m);
		Assert.AreEqual(2.75m, ArenaBetPaymentService.PayableWinnings(currency, 2.98m, 2m));
		Assert.AreEqual(2m, ArenaBetPaymentService.PayableWinnings(currency, 2m, 2m));
	}

    [TestMethod]
    public void PlaceBet_FixedOdds_CreatesBetAndCreditsArena()
    {
        using FuturemudDatabaseContext context = BuildContext();
        Mock<IArenaFinanceService> financeMock = new();
        Mock<IArenaBetPaymentService> paymentMock = new();
        paymentMock.Setup(x => x.CollectStake(It.IsAny<ICharacter>(), It.IsAny<IArenaEvent>(), It.IsAny<decimal>()))
                   .Returns((true, string.Empty));
        Mock<ICharacter> actor = new();
        actor.Setup(x => x.Id).Returns(10L);
        Dictionary<long, ICharacter> characters = new()
        { { 10L, actor.Object } };
        Mock<ICombatArena> arena = new();
        IArenaEvent evt = BuildEvent(arena, BettingModel.FixedOdds, ArenaEventState.RegistrationOpen);
        ArenaBettingService service = CreateService(context, financeMock, paymentMock, characters);
        service.PlaceBet(actor.Object, evt, 0, 100m);
        ArenaBet bet = context.ArenaBets.Single();
        Assert.AreEqual(100m, bet.Stake);
        Assert.AreEqual(0, bet.SideIndex);
        Assert.IsTrue(bet.FixedDecimalOdds.HasValue);
        arena.Verify(x => x.Credit(100m, It.Is<string>(s => s.Contains("stake"))), Times.Once);
        paymentMock.Verify(x => x.CollectStake(actor.Object, evt, 100m), Times.Once);
    }

    [TestMethod]
    public void PlaceBet_ReportsOnlyAfterBetIsSaved()
    {
        using var context = BuildContext();
        Mock<IArenaFinanceService> finance = new();
        Mock<IArenaBetPaymentService> payment = new();
        payment.Setup(x => x.CollectStake(It.IsAny<ICharacter>(), It.IsAny<IArenaEvent>(), It.IsAny<decimal>()))
            .Returns((true, string.Empty));
        Mock<ICharacter> actor = new();
        actor.SetupGet(x => x.Id).Returns(10L);
        Mock<ICombatArena> arena = new();
        var evt = BuildEvent(arena, BettingModel.FixedOdds, ArenaEventState.RegistrationOpen);
        Mock<IInfluenceService> influences = new();
        influences.Setup(x => x.Observes(InfluenceFactKind.AcceptedWager)).Returns(true);
        influences.Setup(x => x.Report(It.IsAny<InfluenceFact>())).Callback<InfluenceFact>(fact =>
        {
            var bet = context.ArenaBets.Single();
            Assert.AreEqual($"arena-bet:{bet.Id}", fact.Occurrence);
            Assert.AreEqual(InfluenceFactKind.AcceptedWager, fact.Kind);
            Assert.AreSame(actor.Object, fact.Actor);
        });
        var service = CreateService(context, finance, payment, new Dictionary<long, ICharacter> { { 10L, actor.Object } },
            influences: influences.Object);

        service.PlaceBet(actor.Object, evt, 0, 100m);

        influences.Verify(x => x.Report(It.IsAny<InfluenceFact>()), Times.Once);
    }

    [TestMethod]
    public void PlaceBet_GamblingCrimeConfigured_ReportsCrimeAfterSuccessfulStakeCollection()
    {
        using FuturemudDatabaseContext context = BuildContext();
        Mock<IArenaFinanceService> financeMock = new();
        Mock<IArenaBetPaymentService> paymentMock = new();
        var stakeCollected = false;
        paymentMock.Setup(x => x.CollectStake(It.IsAny<ICharacter>(), It.IsAny<IArenaEvent>(), It.IsAny<decimal>()))
                   .Callback(() => stakeCollected = true)
                   .Returns((true, string.Empty));
        Mock<IAccount> account = new();
        account.SetupGet(x => x.ActLawfully).Returns(false);
        Mock<ICharacter> actor = new();
        actor.Setup(x => x.Id).Returns(10L);
        actor.SetupGet(x => x.Account).Returns(account.Object);
        Dictionary<long, ICharacter> characters = new()
        { { 10L, actor.Object } };
        Mock<ICombatArena> arena = new();
        arena.SetupGet(x => x.Id).Returns(77L);
        IArenaEvent evt = BuildEvent(arena, BettingModel.FixedOdds, ArenaEventState.RegistrationOpen);
        Mock<ILegalAuthority> authority = CreateLegalAuthority(99L);
        authority.Setup(x => x.CheckPossibleCrime(actor.Object, CrimeTypes.Gambling, null!, null!,
                It.Is<string>(s => s.Contains("automatic=arena-bet") && s.Contains("stake=100")),
                null!, true))
            .Callback(() => Assert.IsTrue(stakeCollected))
            .Returns(Array.Empty<ICrime>());
        ArenaBettingService service = CreateService(context, financeMock, paymentMock, characters,
            new[] { authority.Object });

        service.PlaceBet(actor.Object, evt, 0, 100m);

        authority.Verify(x => x.CheckPossibleCrime(actor.Object, CrimeTypes.Gambling, null!, null!,
            It.Is<string>(s => s.Contains("automatic=arena-bet") && s.Contains("stake=100")),
            null!, true), Times.Once);
        paymentMock.Verify(x => x.CollectStake(actor.Object, evt, 100m), Times.Once);
    }

    [TestMethod]
    public void PlaceBet_StakeCollectionFails_DoesNotReportGamblingCrime()
    {
        using FuturemudDatabaseContext context = BuildContext();
        Mock<IArenaFinanceService> financeMock = new();
        Mock<IArenaBetPaymentService> paymentMock = new();
        paymentMock.Setup(x => x.CollectStake(It.IsAny<ICharacter>(), It.IsAny<IArenaEvent>(), It.IsAny<decimal>()))
                   .Returns((false, "no funds"));
        Mock<ICharacter> actor = new();
        actor.Setup(x => x.Id).Returns(10L);
        Dictionary<long, ICharacter> characters = new()
        { { 10L, actor.Object } };
        Mock<ICombatArena> arena = new();
        arena.SetupGet(x => x.Id).Returns(77L);
        IArenaEvent evt = BuildEvent(arena, BettingModel.FixedOdds, ArenaEventState.RegistrationOpen);
        Mock<ILegalAuthority> authority = CreateLegalAuthority(99L);
        ArenaBettingService service = CreateService(context, financeMock, paymentMock, characters,
            new[] { authority.Object });

        Assert.ThrowsExactly<InvalidOperationException>(() => service.PlaceBet(actor.Object, evt, 0, 100m));

        Assert.AreEqual(0, context.ArenaBets.Count());
        authority.Verify(x => x.CheckPossibleCrime(It.IsAny<ICharacter>(), It.IsAny<CrimeTypes>(),
            It.IsAny<ICharacter>(), It.IsAny<MudSharp.GameItems.IGameItem>(), It.IsAny<string>(),
            It.IsAny<IEnumerable<ICharacter>>(), It.IsAny<bool>()), Times.Never);
        arena.Verify(x => x.Credit(It.IsAny<decimal>(), It.IsAny<string>()), Times.Never);
    }

    [TestMethod]
    public void PlaceBet_InvalidSide_DoesNotCollectStakeOrReportCrime()
    {
        using FuturemudDatabaseContext context = BuildContext();
        Mock<IArenaFinanceService> financeMock = new();
        Mock<IArenaBetPaymentService> paymentMock = new();
        Mock<ICharacter> actor = new();
        actor.Setup(x => x.Id).Returns(10L);
        Dictionary<long, ICharacter> characters = new()
        { { 10L, actor.Object } };
        Mock<ICombatArena> arena = new();
        arena.SetupGet(x => x.Id).Returns(77L);
        IArenaEvent evt = BuildEvent(arena, BettingModel.FixedOdds, ArenaEventState.RegistrationOpen);
        Mock<ILegalAuthority> authority = CreateLegalAuthority(99L);
        ArenaBettingService service = CreateService(context, financeMock, paymentMock, characters,
            new[] { authority.Object });

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => service.PlaceBet(actor.Object, evt, 99, 100m));

        paymentMock.Verify(x => x.CollectStake(It.IsAny<ICharacter>(), It.IsAny<IArenaEvent>(), It.IsAny<decimal>()),
            Times.Never);
        authority.Verify(x => x.CheckPossibleCrime(It.IsAny<ICharacter>(), It.IsAny<CrimeTypes>(),
            It.IsAny<ICharacter>(), It.IsAny<MudSharp.GameItems.IGameItem>(), It.IsAny<string>(),
            It.IsAny<IEnumerable<ICharacter>>(), It.IsAny<bool>()), Times.Never);
        Assert.AreEqual(0, context.ArenaBets.Count());
    }

    [TestMethod]
    public void PlaceBet_ActLawfullyWouldBeGamblingCrime_DoesNotCollectStake()
    {
        using FuturemudDatabaseContext context = BuildContext();
        Mock<IArenaFinanceService> financeMock = new();
        Mock<IArenaBetPaymentService> paymentMock = new();
        Mock<IOutputHandler> outputHandler = new();
        Mock<IAccount> account = new();
        account.SetupGet(x => x.ActLawfully).Returns(true);
        Mock<ICharacter> actor = new();
        actor.Setup(x => x.Id).Returns(10L);
        actor.SetupGet(x => x.Account).Returns(account.Object);
        actor.SetupGet(x => x.OutputHandler).Returns(outputHandler.Object);
        Dictionary<long, ICharacter> characters = new()
        { { 10L, actor.Object } };
        Mock<ICombatArena> arena = new();
        arena.SetupGet(x => x.Id).Returns(77L);
        IArenaEvent evt = BuildEvent(arena, BettingModel.FixedOdds, ArenaEventState.RegistrationOpen);
        Mock<ILegalAuthority> authority = CreateLegalAuthority(99L);
        authority.Setup(x => x.WouldBeACrime(actor.Object, CrimeTypes.Gambling, null!, null!,
                It.IsAny<string>()))
            .Returns(true);
        ArenaBettingService service = CreateService(context, financeMock, paymentMock, characters,
            new[] { authority.Object });

        Assert.ThrowsExactly<InvalidOperationException>(() => service.PlaceBet(actor.Object, evt, 0, 100m));

        paymentMock.Verify(x => x.CollectStake(It.IsAny<ICharacter>(), It.IsAny<IArenaEvent>(), It.IsAny<decimal>()),
            Times.Never);
        authority.Verify(x => x.CheckPossibleCrime(It.IsAny<ICharacter>(), It.IsAny<CrimeTypes>(), It.IsAny<ICharacter>(),
            It.IsAny<MudSharp.GameItems.IGameItem>(), It.IsAny<string>(), It.IsAny<IEnumerable<ICharacter>>(),
            It.IsAny<bool>()), Times.Never);
        outputHandler.Verify(x => x.Send(It.Is<string>(s => s.Contains("That action would be a crime")),
            It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
    }

    [TestMethod]
    public void GetQuote_FixedOdds_FavoursHigherRatedSide()
    {
        using FuturemudDatabaseContext context = BuildContext();
        Mock<IArenaFinanceService> financeMock = new();
        Mock<IArenaBetPaymentService> paymentMock = new();
        ArenaBettingService service = CreateService(context, financeMock, paymentMock, new Dictionary<long, ICharacter>());
        Mock<ICombatArena> arena = new();
        IArenaParticipant[] participants = new[]
        {
            BuildParticipant(1L, 0, 1700.0m),
            BuildParticipant(2L, 0, 1650.0m),
            BuildParticipant(3L, 1, 1300.0m),
            BuildParticipant(4L, 1, 1350.0m)
        };
        IArenaEvent evt = BuildEvent(arena, BettingModel.FixedOdds, ArenaEventState.RegistrationOpen, participants, sideCount: 2);

        decimal? side0Quote = service.GetQuote(evt, 0).FixedOdds;
        decimal? side1Quote = service.GetQuote(evt, 1).FixedOdds;

        Assert.IsTrue(side0Quote.HasValue);
        Assert.IsTrue(side1Quote.HasValue);
        Assert.IsTrue(side0Quote.Value < side1Quote.Value,
            $"Expected side 0 odds ({side0Quote.Value}) to be lower than side 1 odds ({side1Quote.Value}) for higher-rated combatants.");
    }

    [TestMethod]
    public void GetQuote_FixedOdds_ExtremeStartingRatings_DoesNotThrow()
    {
        using FuturemudDatabaseContext context = BuildContext();
        Mock<IArenaFinanceService> financeMock = new();
        Mock<IArenaBetPaymentService> paymentMock = new();
        ArenaBettingService service = CreateService(context, financeMock, paymentMock, new Dictionary<long, ICharacter>());
        Mock<ICombatArena> arena = new();
        IArenaParticipant[] participants =
        [
            BuildParticipant(1L, 0, decimal.MaxValue),
            BuildParticipant(2L, 1, ArenaRatingsService.DefaultRating)
        ];
        IArenaEvent evt = BuildEvent(arena, BettingModel.FixedOdds, ArenaEventState.RegistrationOpen, participants,
            sideCount: 2);

        decimal? quote = service.GetQuote(evt, 0).FixedOdds;

        Assert.IsTrue(quote.HasValue);
        Assert.IsTrue(quote.Value >= 1.1m);
        Assert.IsTrue(quote.Value <= 20.0m);
    }

    [TestMethod]
    public void Settle_Solvent_CreatesPayoutRecords()
    {
        using FuturemudDatabaseContext context = BuildContext();
        Mock<IArenaFinanceService> financeMock = new();
        financeMock.Setup(x => x.IsSolvent(It.IsAny<ICombatArena>(), It.IsAny<decimal>())).Returns((true, string.Empty));
        Mock<ICombatArena> arena = new();
        arena.Setup(x => x.EnsureFunds(It.IsAny<decimal>())).Returns((true, string.Empty));
		arena.SetupGet(x => x.Currency).Returns(CashCurrency(1m));
        Mock<ICharacter> actor = new();
        actor.Setup(x => x.Id).Returns(5L);
        Mock<IOutputHandler> outputHandler = new();
        outputHandler.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
        outputHandler.Setup(x => x.Send(It.IsAny<IOutput>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
        actor.SetupGet(x => x.OutputHandler).Returns(outputHandler.Object);
        Mock<IArenaBetPaymentService> paymentMock = new();
        paymentMock.Setup(x => x.CollectStake(It.IsAny<ICharacter>(), It.IsAny<IArenaEvent>(), It.IsAny<decimal>()))
                   .Returns((true, string.Empty));
        paymentMock.Setup(x => x.TryDisburse(It.IsAny<ICharacter>(), It.IsAny<IArenaEvent>(), It.IsAny<decimal>()))
                   .Returns(true);
        Dictionary<long, ICharacter> characters = new()
        { { 5L, actor.Object } };
        ArenaBettingService service = CreateService(context, financeMock, paymentMock, characters);
        IArenaEvent evt = BuildEvent(arena, BettingModel.FixedOdds, ArenaEventState.RegistrationOpen);
        SeedArenaGraph(context, 1, 1, evt.Id);
        arena.SetupGet(x => x.Id).Returns(1L);
        decimal cash = 1000m;
        arena.SetupGet(x => x.CashBalance).Returns(() => cash);
        arena.Setup(x => x.Debit(It.IsAny<decimal>(), It.IsAny<string>())).Callback<decimal, string>((amount, _) => cash -= amount);
        arena.Setup(x => x.Credit(It.IsAny<decimal>(), It.IsAny<string>())).Callback<decimal, string>((amount, _) => cash += amount);
        service.PlaceBet(actor.Object, evt, 0, 50m);
        Assert.AreEqual(1050m, context.Arenas.Single().VirtualBalance);
        service.Settle(evt, ArenaOutcome.Win, new[] { 0 });
        context.ChangeTracker.Clear();
        service.Settle(evt, ArenaOutcome.Win, new[] { 0 });
        financeMock.Verify(x => x.AccrueAppearancePayouts(evt), Times.Once);
        Assert.IsNotNull(context.ArenaEvents.Single().ResolvedAt);
        Assert.AreEqual(cash, context.Arenas.Single().VirtualBalance);
        Assert.AreEqual(1, context.ArenaBetPayouts.Count());
        ArenaBetPayout payout = context.ArenaBetPayouts.Single();
        Assert.IsFalse(payout.IsBlocked);
        Assert.IsNotNull(payout.CollectedAt);
        arena.Verify(x => x.Debit(It.IsAny<decimal>(), It.Is<string>(s => s.Contains("payout"))), Times.AtLeastOnce);
    }

    [TestMethod]
    public void Settle_PariMutuelSingleWinningBet_ReturnsStakeWithoutTake()
    {
        using FuturemudDatabaseContext context = BuildContext();
        Mock<IArenaFinanceService> financeMock = new();
        financeMock.Setup(x => x.IsSolvent(It.IsAny<ICombatArena>(), It.IsAny<decimal>())).Returns((true, string.Empty));
        Mock<ICombatArena> arena = new();
        arena.Setup(x => x.EnsureFunds(It.IsAny<decimal>())).Returns((true, string.Empty));
		arena.SetupGet(x => x.Currency).Returns(CashCurrency(1m));
        Mock<ICharacter> actor = new();
        actor.Setup(x => x.Id).Returns(15L);
        Mock<IOutputHandler> outputHandler = new();
        outputHandler.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
        outputHandler.Setup(x => x.Send(It.IsAny<IOutput>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
        actor.SetupGet(x => x.OutputHandler).Returns(outputHandler.Object);
        Mock<IArenaBetPaymentService> paymentMock = new();
        paymentMock.Setup(x => x.CollectStake(It.IsAny<ICharacter>(), It.IsAny<IArenaEvent>(), It.IsAny<decimal>()))
            .Returns((true, string.Empty));
        paymentMock.Setup(x => x.TryDisburse(It.IsAny<ICharacter>(), It.IsAny<IArenaEvent>(), It.IsAny<decimal>()))
            .Returns(true);
        Dictionary<long, ICharacter> characters = new()
        { { 15L, actor.Object } };
        ArenaBettingService service = CreateService(context, financeMock, paymentMock, characters);
        IArenaEvent evt = BuildEvent(arena, BettingModel.PariMutuel, ArenaEventState.RegistrationOpen);

        service.PlaceBet(actor.Object, evt, 0, 70m);
        service.Settle(evt, ArenaOutcome.Win, new[] { 0 });

        ArenaBetPayout payout = context.ArenaBetPayouts.Single();
        Assert.AreEqual(70m, payout.Amount);
    }

    [TestMethod]
    public void Settle_PariMutuelMultipleWinningSides_DistributesLosingPoolOnce()
    {
        using FuturemudDatabaseContext context = BuildContext();
        Mock<IArenaFinanceService> financeMock = new();
        financeMock.Setup(x => x.IsSolvent(It.IsAny<ICombatArena>(), It.IsAny<decimal>())).Returns((true, string.Empty));
        Mock<ICombatArena> arena = new();
        arena.Setup(x => x.EnsureFunds(It.IsAny<decimal>())).Returns((true, string.Empty));
		arena.SetupGet(x => x.Currency).Returns(CashCurrency(1m));
        Mock<IArenaBetPaymentService> paymentMock = new();
        paymentMock.Setup(x => x.CollectStake(It.IsAny<ICharacter>(), It.IsAny<IArenaEvent>(), It.IsAny<decimal>()))
            .Returns((true, string.Empty));
        paymentMock.Setup(x => x.TryDisburse(It.IsAny<ICharacter>(), It.IsAny<IArenaEvent>(), It.IsAny<decimal>()))
            .Returns(true);
        Dictionary<long, ICharacter> characters = new();
        foreach (long id in new[] { 21L, 22L, 23L })
        {
            Mock<ICharacter> character = new();
            character.SetupGet(x => x.Id).Returns(id);
            Mock<IOutputHandler> outputHandler = new();
            outputHandler.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
            outputHandler.Setup(x => x.Send(It.IsAny<IOutput>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
            character.SetupGet(x => x.OutputHandler).Returns(outputHandler.Object);
            characters[id] = character.Object;
        }

        ArenaBettingService service = CreateService(context, financeMock, paymentMock, characters);
        IArenaEvent evt = BuildEvent(arena, BettingModel.PariMutuel, ArenaEventState.RegistrationOpen, sideCount: 3);
        var stake = 100m;
        service.PlaceBet(characters[21L], evt, 0, stake);
        service.PlaceBet(characters[22L], evt, 1, stake);
        service.PlaceBet(characters[23L], evt, 2, stake);

        var takeRate = service.GetQuote(evt, 0).PariMutuel!.Value.TakeRate;
        service.Settle(evt, ArenaOutcome.Win, new[] { 0, 1 });

        List<decimal> payouts = context.ArenaBetPayouts
            .OrderBy(x => x.CharacterId)
            .Select(x => x.Amount)
            .ToList();
        var distributable = stake * (1m - takeRate);
        var winnerShare = stake + distributable / 2m;
        CollectionAssert.AreEqual(new[] { winnerShare, winnerShare }, payouts);
        Assert.AreEqual(2m * stake + distributable, payouts.Sum());
    }

    [TestMethod]
    public void Settle_InsufficientFunds_BlocksPayouts()
    {
        using FuturemudDatabaseContext context = BuildContext();
        Mock<IArenaFinanceService> financeMock = new();
        financeMock.Setup(x => x.IsSolvent(It.IsAny<ICombatArena>(), It.IsAny<decimal>())).Returns((false, "insolvent"));
        Mock<IArenaBetPaymentService> paymentMock = new();
        paymentMock.Setup(x => x.CollectStake(It.IsAny<ICharacter>(), It.IsAny<IArenaEvent>(), It.IsAny<decimal>()))
                   .Returns((true, string.Empty));
        Mock<ICombatArena> arena = new();
		arena.SetupGet(x => x.Currency).Returns(CashCurrency(1m));
        Mock<ICharacter> actor = new();
        actor.Setup(x => x.Id).Returns(7L);
        Dictionary<long, ICharacter> characters = new()
        { { 7L, actor.Object } };
        ArenaBettingService service = CreateService(context, financeMock, paymentMock, characters);
        IArenaEvent evt = BuildEvent(arena, BettingModel.FixedOdds, ArenaEventState.RegistrationOpen);
        Mock<ICharacter> bettor = new();
        bettor.Setup(x => x.Id).Returns(7L);
        service.PlaceBet(bettor.Object, evt, 0, 25m);
        service.Settle(evt, ArenaOutcome.Win, new[] { 0 });
        financeMock.Verify(x => x.BlockPayout(arena.Object, evt, It.Is<IEnumerable<(ICharacter Winner, decimal Amount)>>(p => p.Count() == 1)), Times.Once);
        Assert.AreEqual(0, context.ArenaBetPayouts.Count());
    }

    [TestMethod]
    public void CancelBet_UndeliveredRefundSurvivesEventAbort()
    {
        using var context = BuildContext();
        var payment = new Mock<IArenaBetPaymentService>();
        var arena = new Mock<ICombatArena>();
        arena.SetupGet(x => x.Id).Returns(1L);
        arena.SetupGet(x => x.Currency).Returns(Mock.Of<ICurrency>());
        var bettor = new Mock<ICharacter>();
        bettor.SetupGet(x => x.Id).Returns(9L);
        bettor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
        var service = CreateService(context, new Mock<IArenaFinanceService>(), payment, new Dictionary<long, ICharacter>());
        var evt = BuildEvent(arena, BettingModel.PariMutuel, ArenaEventState.RegistrationOpen);
        SeedArenaGraph(context, 1, 1, evt.Id, ArenaEventState.RegistrationOpen);
        context.ArenaBets.AddRange(
            new ArenaBet { ArenaEventId = evt.Id, CharacterId = 9, Stake = 10m, SideIndex = 0, ModelSnapshot = "{}" },
            new ArenaBet { ArenaEventId = evt.Id, CharacterId = 11, Stake = 7m, SideIndex = 0, ModelSnapshot = "{}" });
        context.ArenaBetPools.Add(new ArenaBetPool { ArenaEventId = evt.Id, SideIndex = 0, TotalStake = 17m });
        context.SaveChanges();

        service.CancelBet(bettor.Object, evt);
        context.ChangeTracker.Clear();
        Assert.IsNull(context.ArenaEvents.Single().CompletedAt);
        Assert.AreEqual(7m, context.ArenaBetPools.Single().TotalStake);
        Assert.AreEqual(10m, context.ArenaBetPayouts.Single().Amount);
        Assert.IsNull(context.ArenaBetPayouts.Single().CollectedAt);

        service.RefundAll(evt, "Cancelled by the marshal");
        context.ChangeTracker.Clear();
        Assert.IsNotNull(context.ArenaEvents.Single().CompletedAt);
        Assert.AreEqual(0m, context.ArenaBetPools.Single().TotalStake);
        Assert.AreEqual(2, context.ArenaBetPayouts.Count());
        Assert.AreEqual(17m, context.ArenaBetPayouts.Sum(x => x.Amount));
    }

    [TestMethod]
    public void RefundAll_Replayed_PaysOnlineAndPreservesOfflineClaimOnce()
    {
        using FuturemudDatabaseContext context = BuildContext();
        Mock<IArenaFinanceService> financeMock = new();
        Mock<IArenaBetPaymentService> paymentMock = new();
        paymentMock.Setup(x => x.CollectStake(It.IsAny<ICharacter>(), It.IsAny<IArenaEvent>(), It.IsAny<decimal>()))
                   .Returns((true, string.Empty));
        paymentMock.Setup(x => x.TryDisburse(It.IsAny<ICharacter>(), It.IsAny<IArenaEvent>(), It.IsAny<decimal>()))
                   .Returns(true);
        Mock<ICombatArena> arena = new();
        Mock<ICurrency> currency = new();
        currency.Setup(x => x.Describe(It.IsAny<decimal>(), It.IsAny<CurrencyDescriptionPatternType>()))
            .Returns<decimal, CurrencyDescriptionPatternType>((amount, _) => amount.ToString("F2"));
        arena.SetupGet(x => x.Currency).Returns(currency.Object);
        Mock<ICharacter> actor = new();
        actor.Setup(x => x.Id).Returns(9L);
        Mock<IOutputHandler> outputHandler = new();
        outputHandler.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
        outputHandler.Setup(x => x.Send(It.IsAny<IOutput>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
        actor.SetupGet(x => x.OutputHandler).Returns(outputHandler.Object);
        Dictionary<long, ICharacter> characters = new()
        { { 9L, actor.Object } };
        ArenaBettingService service = CreateService(context, financeMock, paymentMock, characters);
        IArenaEvent evt = BuildEvent(arena, BettingModel.PariMutuel, ArenaEventState.RegistrationOpen);
        service.PlaceBet(actor.Object, evt, 0, 10m);
        context.ArenaBets.AddRange(
            new ArenaBet { ArenaEventId = evt.Id, CharacterId = 11, Stake = 7m, ModelSnapshot = "{}" },
            new ArenaBet { ArenaEventId = evt.Id, CharacterId = 12, Stake = 3m, IsCancelled = true, ModelSnapshot = "{}" });
        context.SaveChanges();

        service.RefundAll(evt, "cancelled");
        context.ChangeTracker.Clear();
        service.RefundAll(evt, "restart");

        Assert.IsTrue(context.ArenaBets.All(x => x.IsCancelled));
        Assert.AreEqual(0m, context.ArenaBetPools.Single().TotalStake);
        Assert.AreEqual(2, context.ArenaBetPayouts.Count());
        var online = context.ArenaBetPayouts.Single(x => x.CharacterId == 9);
        Assert.IsNotNull(online.CollectedAt);
        Assert.AreEqual(10m, online.Amount);
        var offline = context.ArenaBetPayouts.Single(x => x.CharacterId == 11);
        Assert.IsNull(offline.CollectedAt);
        Assert.IsFalse(offline.IsBlocked);
        Assert.AreEqual(7m, offline.Amount);
        paymentMock.Verify(x => x.TryDisburse(actor.Object, evt, 10m), Times.Once);
        arena.Verify(x => x.Debit(17m, It.Is<string>(s => s.Contains("refund"))), Times.Once);
    }

    [TestMethod]
    public void GetBetHistory_IgnoresNonBetPayoutTypesInResultTotals()
    {
        using FuturemudDatabaseContext context = BuildContext();
        SeedArenaGraph(context, arenaId: 1, eventTypeId: 1, eventId: 1, state: ArenaEventState.Completed);

        context.ArenaBets.Add(new ArenaBet
        {
            ArenaEventId = 1,
            CharacterId = 55,
            SideIndex = 0,
            Stake = 50m,
            PlacedAt = DateTime.UtcNow,
            FixedDecimalOdds = 2.0m,
            IsCancelled = false,
            ModelSnapshot = "{}"
        });
        context.ArenaBetPayouts.AddRange(
            new ArenaBetPayout
            {
                ArenaEventId = 1,
                CharacterId = 55,
                Amount = 75m,
                PayoutType = (int)ArenaPayoutType.Bet,
                IsBlocked = false,
                CreatedAt = DateTime.UtcNow,
                CollectedAt = DateTime.UtcNow
            },
            new ArenaBetPayout
            {
                ArenaEventId = 1,
                CharacterId = 55,
                Amount = 999m,
                PayoutType = (int)ArenaPayoutType.Appearance,
                IsBlocked = false,
                CreatedAt = DateTime.UtcNow,
                CollectedAt = DateTime.UtcNow
            });
        context.SaveChanges();

        Mock<IArenaFinanceService> financeMock = new();
        Mock<IArenaBetPaymentService> paymentMock = new();
        Mock<ICharacter> actor = new();
        actor.SetupGet(x => x.Id).Returns(55L);
        ArenaBettingService service = CreateService(context, financeMock, paymentMock, new Dictionary<long, ICharacter> { { 55L, actor.Object } });

        ArenaBetSummary history = service.GetBetHistory(actor.Object, 5).Single();

        Assert.AreEqual(75m, history.CollectedPayout);
    }

    [TestMethod]
    public void GetBetHistory_ClampsRequestedCount()
    {
        using FuturemudDatabaseContext context = BuildContext();
        SeedArenaGraph(context, arenaId: 3, eventTypeId: 3, eventId: 3, state: ArenaEventState.Completed);
        for (int i = 0; i < ArenaBettingService.MaximumBetHistoryCount + 25; i++)
        {
            context.ArenaBets.Add(new ArenaBet
            {
                ArenaEventId = 3,
                CharacterId = 66,
                SideIndex = 0,
                Stake = 1m,
                PlacedAt = DateTime.UtcNow.AddMinutes(-i),
                FixedDecimalOdds = 2.0m,
                IsCancelled = false,
                ModelSnapshot = "{}"
            });
        }
        context.SaveChanges();

        Mock<IArenaFinanceService> financeMock = new();
        Mock<IArenaBetPaymentService> paymentMock = new();
        Mock<ICharacter> actor = new();
        actor.SetupGet(x => x.Id).Returns(66L);
        ArenaBettingService service = CreateService(context, financeMock, paymentMock,
            new Dictionary<long, ICharacter> { { 66L, actor.Object } });

        IReadOnlyCollection<ArenaBetSummary> history = service.GetBetHistory(actor.Object, int.MaxValue);

        Assert.AreEqual(ArenaBettingService.MaximumBetHistoryCount, history.Count);
    }

    [TestMethod]
    public void GetOutstandingPayouts_IncludesPayoutTypeInSummaries()
    {
        using FuturemudDatabaseContext context = BuildContext();
        SeedArenaGraph(context, arenaId: 2, eventTypeId: 2, eventId: 2, state: ArenaEventState.Completed);
        context.ArenaBetPayouts.AddRange(
            new ArenaBetPayout
            {
                ArenaEventId = 2,
                CharacterId = 88,
                Amount = 12m,
                PayoutType = (int)ArenaPayoutType.Bet,
                IsBlocked = false,
                CreatedAt = DateTime.UtcNow
            },
            new ArenaBetPayout
            {
                ArenaEventId = 2,
                CharacterId = 88,
                Amount = 7m,
                PayoutType = (int)ArenaPayoutType.Appearance,
                IsBlocked = true,
                CreatedAt = DateTime.UtcNow
            });
        context.SaveChanges();

        Mock<IArenaFinanceService> financeMock = new();
        Mock<IArenaBetPaymentService> paymentMock = new();
        Mock<ICharacter> actor = new();
        actor.SetupGet(x => x.Id).Returns(88L);
        ArenaBettingService service = CreateService(context, financeMock, paymentMock, new Dictionary<long, ICharacter> { { 88L, actor.Object } });

        List<ArenaBetPayoutSummary> payouts = service.GetOutstandingPayouts(actor.Object).ToList();

        Assert.AreEqual(2, payouts.Count);
        CollectionAssert.AreEquivalent(
            new[] { ArenaPayoutType.Bet, ArenaPayoutType.Appearance },
            payouts.Select(x => x.PayoutType).ToArray());
    }
}
