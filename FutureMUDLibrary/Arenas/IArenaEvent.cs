#nullable enable

using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Save;
using MudSharp.TimeAndDate;
using System;
using System.Collections.Generic;

namespace MudSharp.Arenas;

/// <summary>
/// Reservation for a particular side or entity during registration.
/// </summary>
public interface IArenaReservation
{
    int SideIndex { get; }
    long? CharacterId { get; }
    long? ClanId { get; }
    DateTime ExpiresAt { get; }
}

/// <summary>
/// Represents a scheduled combat event instance.
/// </summary>
public interface IArenaEvent : IEditableItem, ISaveable
{
    ICombatArena Arena { get; }
    IArenaEventType EventType { get; }
    ArenaEventState State { get; }
    DateTime CreatedAt { get; }
    DateTime ScheduledAt { get; }
	/// <summary>Fixed game-clock start, or null for an ordinary real-time booking.</summary>
	MudDateTime? GameStart { get; }
	void RefreshGameSchedule(DateTime projectedStartUtc);
    DateTime? RegistrationOpensAt { get; }
	TimeSpan RegistrationDuration { get; }
	TimeSpan PreparationDuration { get; }
	TimeSpan? TimeLimit { get; }
    DateTime? StartedAt { get; }
    DateTime? ResolvedAt { get; }
    DateTime? CompletedAt { get; }
    ArenaOutcome? Outcome { get; }
    IReadOnlyCollection<int>? WinningSides { get; }
	BettingModel BettingModel { get; }
    decimal AppearanceFee { get; }
    decimal VictoryFee { get; }
    bool PayNpcAppearanceFee { get; }

    IEnumerable<IArenaParticipant> Participants { get; }
    IEnumerable<IArenaReservation> Reservations { get; }

    void OpenRegistration();
    void CloseRegistration();
    void StartPreparation();
    void Stage();
    void StartLive();
    void MercyStop();
    void Resolve();
    void Cleanup();
    void Complete();
    void Abort(string reason);
    bool TryResolveFromElimination();
    (bool Truth, string Reason) CanSurrender(ICharacter participant);
    void Surrender(ICharacter participant);

    (bool Truth, string Reason) CanSignUp(ICharacter character, int sideIndex, ICombatantClass combatantClass);
    void SignUp(ICharacter character, int sideIndex, ICombatantClass combatantClass);
    void Withdraw(ICharacter character);

    void AddReservation(IArenaReservation reservation);
    void RemoveReservation(IArenaReservation reservation);

    void RecordOutcome(ArenaOutcome outcome, IEnumerable<int>? winningSides);
    void EnforceState(ArenaEventState state);
}
