#nullable enable

using MudSharp.Framework;

namespace MudSharp.RPG.ScriptedEvents;

internal static class ScriptedEventAvailability
{
    public static IEnumerable<IScriptedEvent> DueForCharacter(
        IFuturemud gameworld,
        long characterId,
        IReadOnlySet<long>? deferredEventIds = null,
        DateTime? utcNow = null)
    {
        DateTime now = utcNow ?? DateTime.UtcNow;
        return gameworld.ScriptedEvents
            .Where(x => x.CharacterId == characterId && x.IsReady && !x.IsFinished && x.EarliestDate <= now)
			.Where(x => x.BallotClosesUtc is null || now < x.BallotClosesUtc)
            .Where(x => deferredEventIds is null || !deferredEventIds.Contains(x.Id));
    }
}
