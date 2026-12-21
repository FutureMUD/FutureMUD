#nullable enable

using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.TimeAndDate;
using System;
using System.Collections.Generic;

namespace MudSharp.Arenas;

/// <summary>Live starts on a venue's calendar, separated by whole game days.</summary>
public sealed record ArenaGameSchedule(int IntervalDays, MudDateTime FirstStart);

/// <summary>
/// Immutable template describing the structure of a combat event.
/// </summary>
public interface IArenaEventType : IEditableItem
{
    ICombatArena Arena { get; }
    IEnumerable<IArenaEventTypeSide> Sides { get; }
    bool BringYourOwn { get; }
    TimeSpan RegistrationDuration { get; }
    TimeSpan PreparationDuration { get; }
    TimeSpan? TimeLimit { get; }
    TimeSpan? AutoScheduleInterval { get; }
    DateTime? AutoScheduleReferenceTime { get; }
	ArenaGameSchedule? GameSchedule { get; }
    bool AutoScheduleEnabled { get; }
    BettingModel BettingModel { get; }
    decimal AppearanceFee { get; }
    decimal VictoryFee { get; }
    bool PayNpcAppearanceFee { get; }
    IFutureProg? IntroProg { get; }
    IFutureProg? ScoringProg { get; }
    IFutureProg? ResolutionOverrideProg { get; }
    ArenaEloStyle EloStyle { get; }
    decimal EloKFactor { get; }
    IArenaEliminationStrategy? EliminationStrategy { get; }
    ArenaEliminationMode EliminationMode { get; }
    bool AllowSurrender { get; }

    IArenaEvent CreateInstance(DateTime scheduledTime, IEnumerable<IArenaReservation>? reservations = null);
	IArenaEvent CreateGameInstance(MudDateTime gameStart, DateTime projectedStartUtc);
    void ConfigureAutoSchedule(TimeSpan? interval, DateTime? referenceTime);
	void ConfigureGameSchedule(ArenaGameSchedule schedule);
    IArenaEventType Clone(string newName, ICharacter originator);
}
