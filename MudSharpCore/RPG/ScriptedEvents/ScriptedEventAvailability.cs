#nullable enable

using MudSharp.Framework;

namespace MudSharp.RPG.ScriptedEvents;

internal static class ScriptedEventAvailability
{
    internal static bool IsDue(IScriptedEvent assignment, long characterId, DateTime now) =>
        assignment.CharacterId == characterId && assignment.IsReady && !assignment.IsFinished &&
        !assignment.IsTemplate && assignment.EarliestDate <= now &&
        (assignment.BallotClosesUtc is null || now < assignment.BallotClosesUtc);

    public static IEnumerable<IScriptedEvent> DueForCharacter(
        IFuturemud gameworld,
        long characterId,
        IReadOnlySet<long>? deferredEventIds = null,
        DateTime? utcNow = null)
    {
        DateTime now = utcNow ?? DateTime.UtcNow;
        return gameworld.ScriptedEvents
            .Where(x => IsDue(x, characterId, now))
            .Where(x => deferredEventIds is null || !deferredEventIds.Contains(x.Id));
    }
}
