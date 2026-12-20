#nullable enable
using Microsoft.EntityFrameworkCore;
using MudSharp.Arenas;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Models;
using MudSharp.RPG.Law;
using MudSharp.RPG.Influences;
using System.Text.Json;

namespace MudSharp.Arenas;

/// <summary>
/// Handles wager lifecycle for combat arena events.
/// </summary>
public class ArenaBettingService : IArenaBettingService
{
    public const int MaximumBetHistoryCount = 100;

    private readonly IFuturemud _gameworld;
    private readonly IArenaFinanceService _financeService;
    private readonly IArenaBetPaymentService _paymentService;
    private readonly Func<FuturemudDatabaseContext>? _contextFactory;

    public ArenaBettingService(IFuturemud gameworld, IArenaFinanceService financeService,
    IArenaBetPaymentService? paymentService = null, Func<FuturemudDatabaseContext>? contextFactory = null)
    {
        _gameworld = gameworld ?? throw new ArgumentNullException(nameof(gameworld));
        _financeService = financeService ?? throw new ArgumentNullException(nameof(financeService));
        _paymentService = paymentService ?? new ArenaBetPaymentService();
        _contextFactory = contextFactory;
    }

	/// <inheritdoc />
	public bool HasActiveBet(ICharacter actor, IArenaEvent arenaEvent)
	{
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		using var scope = BeginContext(out var context);
		return context.ArenaBets.Any(x => x.ArenaEventId == arenaEvent.Id && x.CharacterId == id && !x.IsCancelled);
	}

    /// <inheritdoc />
    public (bool Truth, string Reason) CanBet(ICharacter actor, IArenaEvent arenaEvent)
    {
        if (actor is null)
        {
            throw new ArgumentNullException(nameof(actor));
        }

        if (arenaEvent is null)
        {
            throw new ArgumentNullException(nameof(arenaEvent));
        }

        switch (arenaEvent.State)
        {
            case ArenaEventState.RegistrationOpen:
            case ArenaEventState.Preparing:
            case ArenaEventState.Staged:
                break;
            default:
                return (false, "Betting is closed for this event.");
        }

        var actorIdentityId = CharacterInstanceIdentityComparer.IdentityId(actor);
        if (arenaEvent.Participants.Any(x => x.CharacterId == actorIdentityId))
        {
            return (false, "Participants cannot bet on their own bout.");
        }

		var bettingRooms = arenaEvent.Arena.BettingRooms;
		if (bettingRooms.Any() && !bettingRooms.Contains(actor.Location))
		{
			return (false, "You must be in one of this arena's betting rooms to place a wager.");
		}

		return HasActiveBet(actor, arenaEvent)
			? (false, "You already have an active wager on this event.")
			: (true, string.Empty);
    }

    /// <inheritdoc />
    public void PlaceBet(ICharacter actor, IArenaEvent arenaEvent, int? sideIndex, decimal stake)
    {
        if (actor is null)
        {
            throw new ArgumentNullException(nameof(actor));
        }

        if (arenaEvent is null)
        {
            throw new ArgumentNullException(nameof(arenaEvent));
        }

        if (stake <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stake));
        }

        (bool allowed, string? reason) = CanBet(actor, arenaEvent);
        if (!allowed)
        {
            throw new InvalidOperationException(reason);
        }

        BettingModel bettingModel = arenaEvent.BettingModel;
        if (sideIndex.HasValue && arenaEvent.EventType.Sides.All(x => x.Index != sideIndex.Value))
        {
            throw new ArgumentOutOfRangeException(nameof(sideIndex));
        }

        var crimeContext =
            $"automatic=arena-bet; arena=#{arenaEvent.Arena.Id}; event=#{arenaEvent.Id}; stake={stake}; model={bettingModel.DescribeEnum()}";
        if (actor.Account?.ActLawfully == true &&
            AutomaticCrimeExtensions.CheckWouldBeACrime(_gameworld, actor, CrimeTypes.Gambling, null, null,
                crimeContext))
        {
            actor.OutputHandler.Send($"That action would be a crime.\n{CrimeExtensions.StandardDisableIllegalFlagText}");
            throw new InvalidOperationException("That wager would be a crime.");
        }

        (bool Success, string Error) stakeResult = _paymentService.CollectStake(actor, arenaEvent, stake);
        if (!stakeResult.Success)
        {
            throw new InvalidOperationException(stakeResult.Error);
        }

        using IDisposable? scope = BeginContext(out FuturemudDatabaseContext? context);
        using var transaction = context.Database.IsRelational() && context.Database.CurrentTransaction is null
            ? context.Database.BeginTransaction()
            : null;
        DateTime now = DateTime.UtcNow;
        ArenaBet bet = new()
        {
            ArenaEventId = arenaEvent.Id,
            CharacterId = CharacterInstanceIdentityComparer.IdentityId(actor),
            SideIndex = sideIndex,
            Stake = stake,
            PlacedAt = now,
            IsCancelled = false,
            ModelSnapshot = string.Empty
        };

        switch (bettingModel)
        {
            case BettingModel.FixedOdds:
                decimal odds = ComputeFixedOdds(arenaEvent, sideIndex);
                bet.FixedDecimalOdds = odds;
                bet.ModelSnapshot = JsonSerializer.Serialize(new
                {
                    Model = "FixedOdds",
                    Odds = odds,
                    CapturedAt = now
                });
                break;
            case BettingModel.PariMutuel:
                ArenaBetPool pool = GetOrCreatePool(context, arenaEvent.Id, sideIndex);
                pool.TotalStake += stake;
                bet.FixedDecimalOdds = null;
                bet.ModelSnapshot = JsonSerializer.Serialize(new
                {
                    Model = "PariMutuel",
                    PoolStake = pool.TotalStake,
                    pool.TakeRate,
                    CapturedAt = now
                });
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(bettingModel));
        }

        context.ArenaBets.Add(bet);
        arenaEvent.Arena.Credit(stake, $"Arena bet stake for event #{arenaEvent.Id}");
        SaveFundingBalances(context, arenaEvent.Arena);
        context.SaveChanges();
        transaction?.Commit();
        // An enclosing transaction may still roll back after this method returns.
        if ((transaction is not null || context.Database.CurrentTransaction is null) &&
            _gameworld.Influences?.Observes(InfluenceFactKind.AcceptedWager) == true)
        {
            _gameworld.Influences.Report(new InfluenceFact(InfluenceFactKind.AcceptedWager, actor,
                $"arena-bet:{bet.Id}", arenaEvent.Id));
        }
        AutomaticCrimeExtensions.CheckPossibleCrime(_gameworld, actor, CrimeTypes.Gambling, null, null, crimeContext);
    }

    /// <inheritdoc />
    public void CancelBet(ICharacter actor, IArenaEvent arenaEvent)
    {
        if (actor is null)
        {
            throw new ArgumentNullException(nameof(actor));
        }

        if (arenaEvent is null)
        {
            throw new ArgumentNullException(nameof(arenaEvent));
        }

        if (arenaEvent.State >= ArenaEventState.Live)
        {
            throw new InvalidOperationException("Bets cannot be cancelled once the fight is live.");
        }

        RefundBets(arenaEvent, "withdrawn by bettor", actor);
    }

    /// <inheritdoc />
    public void Settle(IArenaEvent arenaEvent, ArenaOutcome outcome, IEnumerable<int> winningSides)
    {
        if (arenaEvent is null)
        {
            throw new ArgumentNullException(nameof(arenaEvent));
        }

        List<int>? winningList = winningSides?.ToList();
        arenaEvent.RecordOutcome(outcome, winningList);

        using IDisposable? scope = BeginContext(out FuturemudDatabaseContext? context);
        // Persist the settlement boundary with its payouts. The queued event save can lag a reboot.
        var storedEvent = context.ArenaEvents.Find(arenaEvent.Id);
        if (storedEvent?.ResolvedAt is not null)
        {
            return;
        }

		var winningSet = winningList?.ToHashSet() ?? [];
		var activeBets = context.ArenaBets
			.Where(x => x.ArenaEventId == arenaEvent.Id && !x.IsCancelled)
			.ToList();
        if (outcome == ArenaOutcome.Aborted)
        {
            RefundAll(arenaEvent, "Event ended without a result.");
        }
		else if (activeBets.Count > 0 && arenaEvent.BettingModel == BettingModel.PariMutuel &&
		         !activeBets.Any(x => IsWinningBet(x, outcome, winningSet)) &&
		         _gameworld.GetStaticBool("ArenaRefundUnbackedPools"))
		{
			RefundAll(arenaEvent, "No tickets backed the result.");
			activeBets.Clear();
		}

        using var transaction = context.Database.IsRelational() && context.Database.CurrentTransaction is null
            ? context.Database.BeginTransaction()
            : null;
        if (outcome != ArenaOutcome.Aborted && activeBets.Count > 0)
        {
			SettleWagers(context, arenaEvent, outcome, winningSet, activeBets);
        }

        _financeService.AccrueAppearancePayouts(arenaEvent);
        SaveFundingBalances(context, arenaEvent.Arena);
        if (storedEvent is not null)
        {
            storedEvent.State = (int)ArenaEventState.Resolving;
            storedEvent.ResolvedAt = DateTime.UtcNow;
        }

        context.SaveChanges();
        transaction?.Commit();
    }

	private void SettleWagers(FuturemudDatabaseContext context, IArenaEvent arenaEvent, ArenaOutcome outcome,
		IReadOnlySet<int> winningSet, IReadOnlyCollection<ArenaBet> activeBets)
    {
        List<ArenaBetPool> pools = context.ArenaBetPools.Where(x => x.ArenaEventId == arenaEvent.Id).ToList();
        List<(ICharacter Winner, decimal Amount, bool Online)> payouts = new();

        foreach (ArenaBet? bet in activeBets)
        {
            if (!IsWinningBet(bet, outcome, winningSet))
            {
                continue;
            }

            ICharacter? winner = _gameworld.TryGetCharacter(bet.CharacterId, true);
            if (winner is null)
            {
                continue;
            }

            decimal payout = CalculatePayout(arenaEvent, bet, pools, outcome, winningSet);
            if (payout <= 0)
            {
                continue;
            }

			// Round before checking solvency, debiting the arena or recording a deferred claim.
			payout = ArenaBetPaymentService.PayableWinnings(arenaEvent.Arena.Currency, payout, bet.Stake);
            bool isOnline = _gameworld.Characters.Has(winner);
            payouts.Add((winner, payout, isOnline));
        }

		foreach (var pool in pools)
		{
			pool.TotalStake = 0m;
		}

        if (!payouts.Any())
        {
            return;
        }

        List<(ICharacter Winner, decimal Amount)> financePayouts = payouts.Select(x => (x.Winner, x.Amount)).ToList();
        decimal totalPayout = financePayouts.Sum(x => x.Amount);
        (bool Truth, string Reason) solvency = _financeService.IsSolvent(arenaEvent.Arena, totalPayout);
        if (!solvency.Truth)
        {
            _financeService.BlockPayout(arenaEvent.Arena, arenaEvent, financePayouts);
            return;
        }

        (bool Truth, string Reason) ensure = arenaEvent.Arena.EnsureFunds(totalPayout);
        if (!ensure.Truth)
        {
            _financeService.BlockPayout(arenaEvent.Arena, arenaEvent, financePayouts);
            return;
        }

        foreach ((ICharacter Winner, decimal Amount, bool Online) payout in payouts)
        {
            var winnerIdentityId = CharacterInstanceIdentityComparer.IdentityId(payout.Winner);
            arenaEvent.Arena.Debit(payout.Amount, $"Arena payout for event #{arenaEvent.Id}");
            if (payout.Online && _paymentService.TryDisburse(payout.Winner, arenaEvent, payout.Amount))
            {
                string payoutText = arenaEvent.Arena.Currency
                                          .Describe(payout.Amount, CurrencyDescriptionPatternType.ShortDecimal)
                                          .ColourValue();
                payout.Winner.OutputHandler.Send(
                    $"You receive {payoutText} from betting on {arenaEvent.Name.ColourName()}.".Colour(Telnet.Green));
                ArenaBetPayout record = new()
                {
                    ArenaEventId = arenaEvent.Id,
                    CharacterId = winnerIdentityId,
                    Amount = payout.Amount,
                    PayoutType = (int)ArenaPayoutType.Bet,
                    IsBlocked = false,
                    CreatedAt = DateTime.UtcNow,
                    CollectedAt = DateTime.UtcNow
                };
                context.ArenaBetPayouts.Add(record);
                continue;
            }

            RecordOutstandingPayout(context, arenaEvent, winnerIdentityId, payout.Amount);
            if (payout.Online)
            {
                string owedText = arenaEvent.Arena.Currency
                                         .Describe(payout.Amount, CurrencyDescriptionPatternType.ShortDecimal)
                                         .ColourValue();
                payout.Winner.OutputHandler.Send(
                    $"The arena owes you {owedText} from betting on {arenaEvent.Name.ColourName()}. A payout has been recorded for later collection."
                        .Colour(Telnet.Yellow));
            }
        }

    }

    /// <inheritdoc />
    public void RefundAll(IArenaEvent arenaEvent, string reason)
    {
        if (arenaEvent is null)
        {
            throw new ArgumentNullException(nameof(arenaEvent));
        }

        RefundBets(arenaEvent, reason, null);
    }

    private void RefundBets(IArenaEvent arenaEvent, string reason, ICharacter? cancellingBettor)
    {
        using IDisposable? scope = BeginContext(out FuturemudDatabaseContext? context);
        using var transaction = context.Database.IsRelational() && context.Database.CurrentTransaction is null
            ? context.Database.BeginTransaction()
            : null;
        var storedEvent = context.ArenaEvents.Find(arenaEvent.Id);
        if (storedEvent?.ResolvedAt is not null)
        {
            return;
        }

        var activeBets = context.ArenaBets.Where(x => x.ArenaEventId == arenaEvent.Id && !x.IsCancelled);
        if (cancellingBettor is not null)
        {
            var characterId = CharacterInstanceIdentityComparer.IdentityId(cancellingBettor);
            activeBets = activeBets.Where(x => x.CharacterId == characterId);
        }

        var bets = activeBets.ToList();
        if (bets.Count == 0)
        {
			if (cancellingBettor is not null)
			{
				throw new InvalidOperationException("You have no active wager on that event.");
			}

            return;
        }

        // Keep each cancellation and its funded claim together before attempting coin delivery.
        var refunds = new List<ArenaBetPayout>(bets.Count);
        var now = DateTime.UtcNow;
        if (cancellingBettor is null && storedEvent is not null && arenaEvent.State <= ArenaEventState.RegistrationOpen)
        {
            // Normally an open event survives reboot. Finish its abort if the server stops after funding refunds.
            storedEvent.CompletedAt = now;
        }

        foreach (var bet in bets)
        {
            bet.IsCancelled = true;
            bet.CancelledAt = now;
            var refund = new ArenaBetPayout
            {
                ArenaEventId = arenaEvent.Id,
                CharacterId = bet.CharacterId,
                PayoutType = (int)ArenaPayoutType.Bet,
                Amount = bet.Stake,
                CreatedAt = now
            };
            context.ArenaBetPayouts.Add(refund);
            refunds.Add(refund);
        }

        foreach (var pool in context.ArenaBetPools.Where(x => x.ArenaEventId == arenaEvent.Id))
        {
            pool.TotalStake = cancellingBettor is null
                ? 0m
                : Math.Max(0m, pool.TotalStake - bets.Where(x => x.SideIndex == pool.SideIndex).Sum(x => x.Stake));
        }

        arenaEvent.Arena.Debit(refunds.Sum(x => x.Amount), $"Arena bet refund ({reason}) for event #{arenaEvent.Id}");
        SaveFundingBalances(context, arenaEvent.Arena);
        context.SaveChanges();
        transaction?.Commit();

        foreach (var refund in refunds)
        {
            var bettor = cancellingBettor ?? _gameworld.Characters.Get(refund.CharacterId);
            if (bettor is null)
            {
                continue;
            }

            var amount = arenaEvent.Arena.Currency.Describe(refund.Amount, CurrencyDescriptionPatternType.ShortDecimal);
            if (_paymentService.TryDisburse(bettor, arenaEvent, refund.Amount))
            {
                refund.CollectedAt = DateTime.UtcNow;
                context.SaveChanges();
                bettor.OutputHandler.Send($"Your stake of {amount.ColourValue()} on {arenaEvent.Name.ColourName()} has been refunded.");
            }
            else
            {
                bettor.OutputHandler.Send($"Your refund of {amount.ColourValue()} on {arenaEvent.Name.ColourName()} is available to collect.");
            }
        }
    }

    private static void SaveFundingBalances(FuturemudDatabaseContext context, ICombatArena arena)
    {
        // Arena cash movements normally queue balances for the world save loop. Include them in this financial commit.
        var storedArena = context.Arenas.Find(arena.Id);
        if (storedArena is not null)
        {
            storedArena.VirtualBalance = arena.CashBalance;
        }

        if (arena.BankAccount?.Changed == true)
        {
            arena.BankAccount.Save();
        }
    }

    /// <inheritdoc />
    public (decimal? FixedOdds, (decimal Pool, decimal TakeRate)? PariMutuel) GetQuote(IArenaEvent arenaEvent, int? sideIndex)
    {
        if (arenaEvent is null)
        {
            throw new ArgumentNullException(nameof(arenaEvent));
        }

        if (sideIndex.HasValue && arenaEvent.EventType.Sides.All(x => x.Index != sideIndex.Value))
        {
            throw new ArgumentOutOfRangeException(nameof(sideIndex));
        }

        using IDisposable? scope = BeginContext(out FuturemudDatabaseContext? context);
        return arenaEvent.BettingModel switch
        {
            BettingModel.FixedOdds => (ComputeFixedOdds(arenaEvent, sideIndex), null),
            BettingModel.PariMutuel => (null, GetPoolQuote(context, arenaEvent.Id, sideIndex)),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    /// <inheritdoc />
    public IReadOnlyCollection<ArenaBetSummary> GetActiveBets(ICharacter actor)
    {
        if (actor is null)
        {
            throw new ArgumentNullException(nameof(actor));
        }

        using IDisposable? scope = BeginContext(out FuturemudDatabaseContext? context);
        var actorIdentityId = CharacterInstanceIdentityComparer.IdentityId(actor);
        Dictionary<long, PayoutTotals> payoutTotals = GetPayoutTotals(context, actorIdentityId);
        var bets = context.ArenaBets
                          .Where(x => x.CharacterId == actorIdentityId)
                          .Where(x => !x.IsCancelled)
                          .Where(x => x.ArenaEvent.State < (int)ArenaEventState.Resolving)
                          .OrderByDescending(x => x.PlacedAt)
                          .Select(x => new
                          {
                              Bet = x,
                              ArenaEvent = x.ArenaEvent,
                              ArenaName = x.ArenaEvent.Arena.Name,
                              EventTypeName = x.ArenaEvent.ArenaEventType.Name
                          })
                          .ToList();

        return bets.Select(x => BuildSummary(x.Bet, x.ArenaEvent, x.ArenaName, x.EventTypeName, payoutTotals)).ToList();
    }

    /// <inheritdoc />
    public IReadOnlyCollection<ArenaBetSummary> GetBetHistory(ICharacter actor, int count)
    {
        if (actor is null)
        {
            throw new ArgumentNullException(nameof(actor));
        }

        if (count <= 0)
        {
            return Array.Empty<ArenaBetSummary>();
        }

        count = Math.Min(count, MaximumBetHistoryCount);
        using IDisposable? scope = BeginContext(out FuturemudDatabaseContext? context);
        var actorIdentityId = CharacterInstanceIdentityComparer.IdentityId(actor);
        Dictionary<long, PayoutTotals> payoutTotals = GetPayoutTotals(context, actorIdentityId);
        var bets = context.ArenaBets
                          .Where(x => x.CharacterId == actorIdentityId)
                          .OrderByDescending(x => x.PlacedAt)
                          .Take(count)
                          .Select(x => new
                          {
                              Bet = x,
                              ArenaEvent = x.ArenaEvent,
                              ArenaName = x.ArenaEvent.Arena.Name,
                              EventTypeName = x.ArenaEvent.ArenaEventType.Name
                          })
                          .ToList();

        return bets.Select(x => BuildSummary(x.Bet, x.ArenaEvent, x.ArenaName, x.EventTypeName, payoutTotals)).ToList();
    }

    /// <inheritdoc />
    public IReadOnlyCollection<ArenaBetPayoutSummary> GetOutstandingPayouts(ICharacter actor)
    {
        if (actor is null)
        {
            throw new ArgumentNullException(nameof(actor));
        }

        using IDisposable? scope = BeginContext(out FuturemudDatabaseContext? context);
        var actorIdentityId = CharacterInstanceIdentityComparer.IdentityId(actor);
        var payouts = context.ArenaBetPayouts
                             .Where(x => x.CharacterId == actorIdentityId && x.CollectedAt == null)
                             .OrderBy(x => x.CreatedAt)
                             .Select(x => new
                             {
                                 x.ArenaEventId,
                                 ArenaId = x.ArenaEvent.ArenaId,
                                 ArenaName = x.ArenaEvent.Arena.Name,
                                 EventTypeName = x.ArenaEvent.ArenaEventType.Name,
                                 x.Amount,
                                 x.PayoutType,
                                 x.IsBlocked,
                                 x.CreatedAt
                             })
                             .ToList();

        return payouts.Select(x => new ArenaBetPayoutSummary(
                x.ArenaEventId,
                x.ArenaId,
                x.ArenaName,
                x.EventTypeName,
                x.Amount,
                Enum.IsDefined(typeof(ArenaPayoutType), x.PayoutType) ? (ArenaPayoutType)x.PayoutType : ArenaPayoutType.Bet,
                x.IsBlocked,
                x.CreatedAt))
                      .ToList();
    }

    /// <inheritdoc />
    public ArenaBetCollectionSummary CollectOutstandingPayouts(ICharacter actor, long? arenaEventId = null)
    {
        if (actor is null)
        {
            throw new ArgumentNullException(nameof(actor));
        }

        using IDisposable? scope = BeginContext(out FuturemudDatabaseContext? context);
        var actorIdentityId = CharacterInstanceIdentityComparer.IdentityId(actor);
        IQueryable<ArenaBetPayout> query = context.ArenaBetPayouts
                           .Where(x => x.CharacterId == actorIdentityId && x.CollectedAt == null);
        if (arenaEventId.HasValue)
        {
            query = query.Where(x => x.ArenaEventId == arenaEventId.Value);
        }

        var payouts = query
                      .Select(x => new
                      {
                          Payout = x,
                          ArenaId = x.ArenaEvent.ArenaId
                      })
                      .ToList();

        if (!payouts.Any())
        {
            return new ArenaBetCollectionSummary(0, 0, 0, 0.0m, 0.0m, 0.0m);
        }

        int collectedCount = 0;
        int failedCount = 0;
        int blockedCount = 0;
        decimal collectedAmount = 0.0m;
        decimal failedAmount = 0.0m;
        decimal blockedAmount = 0.0m;

        foreach (var entry in payouts)
        {
            ArenaBetPayout payout = entry.Payout;
            if (payout.IsBlocked)
            {
                blockedCount++;
                blockedAmount += payout.Amount;
                continue;
            }

            ICombatArena? arena = _gameworld.CombatArenas.Get(entry.ArenaId);
            if (arena is null)
            {
                failedCount++;
                failedAmount += payout.Amount;
                continue;
            }

			if (!_paymentService.TryDisburse(actor, arena, payout.Amount) &&
			    !TryPayLegacyWinnings(context, actor, arena, payout))
            {
                failedCount++;
                failedAmount += payout.Amount;
                continue;
            }

            payout.CollectedAt ??= DateTime.UtcNow;
            collectedCount++;
            collectedAmount += payout.Amount;
        }

        context.SaveChanges();

        return new ArenaBetCollectionSummary(collectedCount, failedCount, blockedCount, collectedAmount, failedAmount, blockedAmount);
    }

	private bool TryPayLegacyWinnings(FuturemudDatabaseContext context, ICharacter actor, ICombatArena arena, ArenaBetPayout payout)
	{
		// Some old funded winnings include fractions of a coin. Never discount a refund or appearance fee.
		if (payout.PayoutType != (int)ArenaPayoutType.Bet)
		{
			return false;
		}

		var stake = context.ArenaBets
			.Where(x => x.ArenaEventId == payout.ArenaEventId && x.CharacterId == payout.CharacterId && !x.IsCancelled)
			.Select(x => x.Stake)
			.FirstOrDefault();
		if (stake <= 0m || payout.Amount <= stake)
		{
			return false;
		}

		var payable = ArenaBetPaymentService.PayableWinnings(arena.Currency, payout.Amount, stake);
		var remainder = payout.Amount - payable;
		if (remainder <= 0m || !arena.Currency.Coins.Any(x => x.UseForChange) ||
		    arena.Currency.Coins.Any(x => x.UseForChange && x.Value <= remainder))
		{
			return false;
		}

		using var transaction = context.Database.IsRelational() && context.Database.CurrentTransaction is null
			? context.Database.BeginTransaction()
			: null;
		if (!_paymentService.TryDisburse(actor, arena, payable))
		{
			return false;
		}

		payout.Amount = payable;
		payout.CollectedAt = DateTime.UtcNow;
		arena.Credit(remainder, $"Arena payout rounding for event #{payout.ArenaEventId}");
		SaveFundingBalances(context, arena);
		context.SaveChanges();
		transaction?.Commit();
		return true;
	}

    private void RecordOutstandingPayout(FuturemudDatabaseContext context, IArenaEvent arenaEvent, long characterId, decimal amount)
    {
        if (amount <= 0)
        {
            return;
        }

        int payoutType = (int)ArenaPayoutType.Bet;
        ArenaBetPayout? existing = context.ArenaBetPayouts.FirstOrDefault(x =>
            x.ArenaEventId == arenaEvent.Id &&
            x.CharacterId == characterId &&
            x.PayoutType == payoutType &&
            !x.IsBlocked &&
            x.CollectedAt == null);
        if (existing is null)
        {
            context.ArenaBetPayouts.Add(new ArenaBetPayout
            {
                ArenaEventId = arenaEvent.Id,
                CharacterId = characterId,
                Amount = amount,
                PayoutType = payoutType,
                IsBlocked = false,
                CreatedAt = DateTime.UtcNow
            });
        }
        else
        {
            existing.Amount += amount;
        }
    }

    private IDisposable? BeginContext(out FuturemudDatabaseContext context)
    {
        if (_contextFactory is not null)
        {
            context = _contextFactory();
            return null;
        }

        FMDB scope = new();
        context = FMDB.Context;
        return scope;
    }

    private static bool IsWinningBet(ArenaBet bet, ArenaOutcome outcome, IReadOnlySet<int> winningSides)
    {
        return outcome switch
        {
            ArenaOutcome.Win => bet.SideIndex.HasValue && winningSides.Contains(bet.SideIndex.Value),
            ArenaOutcome.Draw => !bet.SideIndex.HasValue,
            _ => false
        };
    }

    private decimal CalculatePayout(IArenaEvent arenaEvent, ArenaBet bet, IReadOnlyCollection<ArenaBetPool> pools,
        ArenaOutcome outcome, IReadOnlySet<int> winningSides)
    {
        switch (arenaEvent.BettingModel)
        {
            case BettingModel.FixedOdds:
                decimal odds = bet.FixedDecimalOdds ?? ComputeFixedOdds(arenaEvent, bet.SideIndex);
                return bet.Stake * odds;
            case BettingModel.PariMutuel:
                ArenaBetPool? pool = pools.FirstOrDefault(x => x.SideIndex == bet.SideIndex);
                if (pool is null || pool.TotalStake <= 0)
                {
                    return 0.0m;
                }

                decimal totalPool = pools.Sum(x => x.TotalStake);
                if (totalPool <= 0.0m)
                {
                    return 0.0m;
                }

                // Winners always get at least their original stake back.
                decimal winningPoolTotal = pools
                    .Where(x => IsWinningPool(x, outcome, winningSides))
                    .Sum(x => x.TotalStake);
                if (winningPoolTotal <= 0.0m)
                {
                    return bet.Stake;
                }

                decimal losingPool = Math.Max(0.0m, totalPool - winningPoolTotal);
                decimal takeRate = Clamp(pool.TakeRate, 0.0m, 1.0m);
                decimal distributableLosingPool = losingPool * (1.0m - takeRate);
				return bet.Stake + bet.Stake * distributableLosingPool / winningPoolTotal;
            default:
                return 0.0m;
        }
    }

    private static bool IsWinningPool(ArenaBetPool pool, ArenaOutcome outcome, IReadOnlySet<int> winningSides)
    {
        return outcome switch
        {
            ArenaOutcome.Win => pool.SideIndex.HasValue && winningSides.Contains(pool.SideIndex.Value),
            ArenaOutcome.Draw => !pool.SideIndex.HasValue,
            _ => false
        };
    }

    private decimal ComputeFixedOdds(IArenaEvent arenaEvent, int? sideIndex)
    {
        List<IArenaEventTypeSide> sides = arenaEvent.EventType.Sides.ToList();
        if (!sides.Any())
        {
            return 2.0m;
        }

        if (sides.Count == 1)
        {
            return sideIndex.HasValue ? 1.1m : 3.0m;
        }

        Dictionary<int, decimal> sideRatings = sides.ToDictionary(side => side.Index, side => ResolveSideRating(arenaEvent, side.Index));
        IReadOnlyDictionary<int, decimal> sideWinProbabilities = ComputeSideWinProbabilities(sideRatings);
        decimal drawProbability = ComputeDrawProbability(sideRatings);
        decimal sideWinShare = Clamp(1.0m - drawProbability, 0.05m, 0.97m);

        decimal probability;
        if (!sideIndex.HasValue)
        {
            probability = drawProbability;
        }
        else if (sideWinProbabilities.TryGetValue(sideIndex.Value, out decimal sideProbability))
        {
            probability = sideProbability * sideWinShare;
        }
        else
        {
            probability = sideWinShare / Math.Max(1, sides.Count);
        }

        probability = Clamp(probability, 0.02m, 0.95m);
        const decimal houseEdge = 0.05m;
        decimal odds = (1.0m - houseEdge) / probability;
        return Math.Round(Clamp(odds, 1.1m, 20.0m), 2, MidpointRounding.AwayFromZero);
    }

    private decimal ResolveSideRating(IArenaEvent arenaEvent, int sideIndex)
    {
        List<decimal> ratings = arenaEvent.Participants
            .Where(x => x.SideIndex == sideIndex)
            .Select(ResolveParticipantRating)
            .Where(x => x.HasValue)
            .Select(x => x.GetValueOrDefault())
            .ToList();
        if (ratings.Count == 0)
        {
            return ArenaRatingsService.DefaultRating;
        }

        return ratings.Average();
    }

    private decimal? ResolveParticipantRating(IArenaParticipant participant)
    {
        if (participant.StartingRating.HasValue)
        {
            return ArenaRatingLimits.ClampRating(participant.StartingRating.Value);
        }

        return participant.Character is null
            ? null
            : ArenaRatingLimits.ClampRating(_gameworld.ArenaRatingsService.GetRating(participant.Character, participant.CombatantClass));
    }

    private static IReadOnlyDictionary<int, decimal> ComputeSideWinProbabilities(
        IReadOnlyDictionary<int, decimal> sideRatings)
    {
        if (sideRatings.Count == 0)
        {
            return new Dictionary<int, decimal>();
        }

        decimal maxRating = sideRatings.Values.Max();
        Dictionary<int, double> strengths = sideRatings.ToDictionary(
            x => x.Key,
            x =>
            {
                double strength = Math.Pow(10.0, (double)((x.Value - maxRating) / 400.0m));
                return double.IsFinite(strength) && strength > 0.0 ? strength : 0.0;
            });
        double totalStrength = strengths.Sum(x => x.Value);
        if (!double.IsFinite(totalStrength) || totalStrength <= 0.0)
        {
            decimal equalShare = 1.0m / sideRatings.Count;
            return sideRatings.Keys.ToDictionary(x => x, _ => equalShare);
        }

        return strengths.ToDictionary(x => x.Key, x => (decimal)(x.Value / totalStrength));
    }

    private static decimal ComputeDrawProbability(IReadOnlyDictionary<int, decimal> sideRatings)
    {
        if (sideRatings.Count < 2)
        {
            return 0.0m;
        }

        decimal spread = sideRatings.Values.Max() - sideRatings.Values.Min();
        decimal baseline = sideRatings.Count == 2 ? 0.18m : 0.10m;
        decimal reduction = spread / 4000.0m;
        decimal minimum = sideRatings.Count == 2 ? 0.03m : 0.01m;
        decimal maximum = sideRatings.Count == 2 ? 0.25m : 0.15m;
        return Clamp(baseline - reduction, minimum, maximum);
    }

    private static (decimal Pool, decimal TakeRate)? GetPoolQuote(FuturemudDatabaseContext context, long eventId, int? sideIndex)
    {
        ArenaBetPool? pool = context.ArenaBetPools.FirstOrDefault(x => x.ArenaEventId == eventId && x.SideIndex == sideIndex);
		return pool is null ? (0m, ResolveTakeRate()) : (pool.TotalStake, pool.TakeRate);
    }

    private ArenaBetPool GetOrCreatePool(FuturemudDatabaseContext context, long eventId, int? sideIndex)
    {
        ArenaBetPool? pool = context.ArenaBetPools.FirstOrDefault(x => x.ArenaEventId == eventId && x.SideIndex == sideIndex);
        if (pool is not null)
        {
            return pool;
        }

        pool = new ArenaBetPool
        {
            ArenaEventId = eventId,
            SideIndex = sideIndex,
            TakeRate = ResolveTakeRate(),
            TotalStake = 0.0m
        };
        context.ArenaBetPools.Add(pool);
        return pool;
    }

    private static decimal ResolveTakeRate()
    {
        return 0.10m;
    }

    private static decimal Clamp(decimal value, decimal min, decimal max)
    {
        if (value < min)
        {
            return min;
        }

        return value > max ? max : value;
    }

    private static Dictionary<long, PayoutTotals> GetPayoutTotals(FuturemudDatabaseContext context, long characterId)
    {
        return context.ArenaBetPayouts
                          .Where(x => x.CharacterId == characterId)
                          .Where(x => x.PayoutType == (int)ArenaPayoutType.Bet)
                          .GroupBy(x => x.ArenaEventId)
                      .Select(group => new
                      {
                          EventId = group.Key,
                          Collected = group.Where(x => x.CollectedAt != null).Sum(x => (decimal?)x.Amount) ?? 0.0m,
                          Outstanding = group.Where(x => !x.IsBlocked && x.CollectedAt == null).Sum(x => (decimal?)x.Amount) ?? 0.0m,
                          Blocked = group.Where(x => x.IsBlocked && x.CollectedAt == null).Sum(x => (decimal?)x.Amount) ?? 0.0m
                      })
                      .ToDictionary(x => x.EventId, x => new PayoutTotals(x.Collected, x.Outstanding, x.Blocked));
    }

    private static ArenaBetSummary BuildSummary(ArenaBet bet, MudSharp.Models.ArenaEvent arenaEvent, string arenaName,
        string eventTypeName, IReadOnlyDictionary<long, PayoutTotals> payoutTotals)
    {
        PayoutTotals totals = payoutTotals.TryGetValue(bet.ArenaEventId, out PayoutTotals? value)
            ? value
            : new PayoutTotals(0.0m, 0.0m, 0.0m);

        return new ArenaBetSummary(
            bet.Id,
            bet.ArenaEventId,
            arenaEvent.ArenaId,
            arenaName,
            eventTypeName,
            arenaEvent.ScheduledAt,
            bet.SideIndex,
            bet.Stake,
            bet.FixedDecimalOdds,
            (BettingModel)arenaEvent.BettingModel,
            bet.PlacedAt,
            bet.IsCancelled,
            bet.CancelledAt,
            (ArenaEventState)arenaEvent.State,
            totals.Collected,
            totals.Outstanding,
            totals.Blocked);
    }

    private sealed record PayoutTotals(decimal Collected, decimal Outstanding, decimal Blocked);
}
