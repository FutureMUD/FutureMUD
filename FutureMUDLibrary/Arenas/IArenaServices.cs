#nullable enable

using MudSharp.Character;
using MudSharp.Construction;
using System.Collections.Generic;

namespace MudSharp.Arenas;

/// <summary>
/// Handles scheduling and recovery of arena events.
/// </summary>
public interface IArenaScheduler
{
    void Schedule(IArenaEvent arenaEvent);
    void Cancel(IArenaEvent arenaEvent);
    void SyncRecurringSchedule(IArenaEventType eventType);
    void RecoverAfterReboot();
}

/// <summary>
/// Provides state transition orchestration and crash safety.
/// </summary>
public interface IArenaLifecycleService
{
    void Transition(IArenaEvent arenaEvent, ArenaEventState targetState);
    void RebootRecovery();
}

/// <summary>
/// Manages remote observation mirrors for arena fights.
/// </summary>
public interface IArenaObservationService
{
    (bool Truth, string Reason) CanObserve(ICharacter observer, IArenaEvent arenaEvent);
    void StartObserving(ICharacter observer, IArenaEvent arenaEvent, IRoom observationRoom);
    void StopObserving(ICharacter observer, IArenaEvent arenaEvent);
}

/// <summary>
/// Handles betting lifecycle including settlement and refunds.
/// </summary>
public interface IArenaBettingService
{
	bool HasActiveBet(ICharacter actor, IArenaEvent arenaEvent);
    (bool Truth, string Reason) CanBet(ICharacter actor, IArenaEvent arenaEvent);
    void PlaceBet(ICharacter actor, IArenaEvent arenaEvent, int? sideIndex, decimal stake);
    void CancelBet(ICharacter actor, IArenaEvent arenaEvent);
    void Settle(IArenaEvent arenaEvent, ArenaOutcome outcome, IEnumerable<int> winningSides);
    void RefundAll(IArenaEvent arenaEvent, string reason);
    (decimal? FixedOdds, (decimal Pool, decimal TakeRate)? PariMutuel) GetQuote(IArenaEvent arenaEvent, int? sideIndex);
    IReadOnlyCollection<ArenaBetSummary> GetActiveBets(ICharacter actor);
    IReadOnlyCollection<ArenaBetSummary> GetBetHistory(ICharacter actor, int count);
    IReadOnlyCollection<ArenaBetPayoutSummary> GetOutstandingPayouts(ICharacter actor);
    ArenaBetCollectionSummary CollectOutstandingPayouts(ICharacter actor, long? arenaEventId = null);
}

/// <summary>
/// Updates and queries combat arena ratings.
/// </summary>
public interface IArenaRatingsService
{
    decimal GetRating(ICharacter character, ICombatantClass combatantClass);
    IReadOnlyCollection<ArenaRatingSummary> GetArenaRatings(ICombatArena arena);
    IReadOnlyCollection<ArenaRatingSummary> GetCharacterRatings(ICombatArena arena, ICharacter character);
    void UpdateRatings(IArenaEvent arenaEvent, IReadOnlyDictionary<ICharacter, decimal> deltas);
    void ApplyDefaultElo(IArenaEvent arenaEvent);
}

/// <summary>
/// Arena financial guardrails (solvency, tax, deferred payouts).
/// </summary>
public interface IArenaFinanceService
{
    (bool Truth, string Reason) IsSolvent(ICombatArena arena, decimal required);
    void WithholdTax(ICombatArena arena, decimal amount, string reference);
    void PostProfitLoss(ICombatArena arena, string reference);
    void BlockPayout(ICombatArena arena, IArenaEvent arenaEvent, IEnumerable<(ICharacter Winner, decimal Amount)> payouts);
    void UnblockPayouts(ICombatArena arena);
    void AccrueAppearancePayouts(IArenaEvent arenaEvent);
    decimal GetUnclaimedMoney(ICombatArena arena);
}

/// <summary>
/// Handles taking stakes from bettors and disbursing winnings/refunds.
/// </summary>
public interface IArenaBetPaymentService
{
    (bool Success, string Error) CollectStake(ICharacter bettor, IArenaEvent arenaEvent, decimal amount);
    bool TryDisburse(ICharacter bettor, IArenaEvent arenaEvent, decimal amount);
    bool TryDisburse(ICharacter bettor, ICombatArena arena, decimal amount);
}

/// <summary>
/// Provides NPC auto-fill, outfitting, and restoration flows.
/// </summary>
public interface IArenaNpcService
{
    IEnumerable<ICharacter> AutoFill(IArenaEvent arenaEvent, int sideIndex, int slotsNeeded);
    void PrepareNpc(ICharacter npc, IArenaEvent arenaEvent, int sideIndex, ICombatantClass combatantClass);
    void ReturnNpc(ICharacter npc, IArenaEvent arenaEvent, bool resurrect, bool fullRestoreBeforeInventory);
}

/// <summary>
/// Applies participation locks that keep players in the arena until the event concludes.
/// </summary>
public interface IArenaParticipationService
{
    void EnsureParticipation(ICharacter participant, IArenaEvent arenaEvent);
    void EnsureParticipation(IArenaEvent arenaEvent);
    bool HasParticipation(ICharacter participant, IArenaEvent arenaEvent);
    void ClearParticipation(ICharacter participant, IArenaEvent arenaEvent);
    void ClearParticipation(IArenaEvent arenaEvent);
}

/// <summary>
/// Centralises arena-related output helpers for commands and builders.
/// </summary>
public interface IArenaCommandService
{
    void ShowArena(ICharacter actor, ICombatArena arena);
    void ShowEvent(ICharacter actor, IArenaEvent arenaEvent);
    void ShowEventType(ICharacter actor, IArenaEventType eventType);
}
