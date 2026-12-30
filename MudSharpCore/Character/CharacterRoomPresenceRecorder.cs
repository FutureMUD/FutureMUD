using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Models;

#nullable enable
namespace MudSharp.Character;

internal static class CharacterRoomPresenceRecorder
{
	private sealed record ActiveVisit(long Id, long CharacterId, long CharacterInstanceId, long RoomId,
		DateTime EnteredUtc);

	private static readonly Dictionary<long, ActiveVisit> ActiveVisits = new();
	private static bool _trackingStarted;

	private static DateTime _firstTrackedUtc;
	public static DateTime TrackingFloorUtc => new(Math.Max(_firstTrackedUtc.Ticks, DateTime.UtcNow.AddDays(-30).Ticks), DateTimeKind.Utc);

	public static void StartTracking()
	{
		if (_trackingStarted)
		{
			return;
		}

		using (new FMDB())
		{
			var now = DateTime.UtcNow;
			var retentionFloor = now.AddDays(-30.0);
			var coverage = FMDB.Context.CharacterRoomPresenceCoverage.Find(1);
			if (coverage is null)
			{
				coverage = new CharacterRoomPresenceCoverage
				{
					Id = 1,
					TrackingFromUtc = now
				};
				FMDB.Context.CharacterRoomPresenceCoverage.Add(coverage);
			}
			else if (coverage.TrackingFromUtc < retentionFloor)
			{
				coverage.TrackingFromUtc = retentionFloor;
			}

			_firstTrackedUtc = coverage.TrackingFromUtc;

			var openVisits = FMDB.Context.CharacterRoomPresences.Where(x => x.ExitedUtc == null).ToList();
			foreach (var visit in openVisits)
			{
				visit.ExitedUtc = now;
				visit.ExitCertain = false;
			}

			FMDB.Context.SaveChanges();
		}

		_trackingStarted = true;
	}

	internal static IQueryable<CharacterRoomPresence> ExpiredVisits(FuturemudDatabaseContext db, DateTime floor)
		=> db.CharacterRoomPresences.Where(x => x.ExitedUtc != null && x.ExitedUtc <= floor);

	internal static int Prune(FuturemudDatabaseContext db, DateTime floor, int limit)
	{
		var expired = ExpiredVisits(db, floor);
		var ids = expired.OrderBy(x => x.ExitedUtc).ThenBy(x => x.ExitCertain).ThenBy(x => x.Id)
			.Select(x => x.Id).Take(limit).ToArray();
		return ids.Length == 0 ? 0 : expired.Where(x => ids.Contains(x.Id)).ExecuteDelete();
	}

	public static void Begin(ICharacter character)
	{
		if (!character.IsPlayerCharacter || character.Location is null)
		{
			return;
		}

		SetCurrentRoom(character, character.Location.Id);
	}

	public static void Move(ICharacter character)
	{
		if (!character.IsPlayerCharacter || !ActiveVisits.ContainsKey(character.InstanceId))
		{
			return;
		}

		SetCurrentRoom(character, character.Location?.Id);
	}

	public static void End(ICharacter character)
	{
		if (character.IsPlayerCharacter && ActiveVisits.ContainsKey(character.InstanceId))
		{
			SetCurrentRoom(character, null);
		}
	}

	public static bool? HasConfirmedVisit(long characterId, long roomId, DateTime startUtc, DateTime endUtc)
		=> GetVisitEvidence([characterId], roomId, startUtc, endUtc)[characterId];

	public static IReadOnlyDictionary<long, bool?> GetVisitEvidence(IEnumerable<long> identityIds, long roomId,
		DateTime startUtc, DateTime endUtc)
	{
		StartTracking();
		var now = DateTime.UtcNow;
		var floor = TrackingFloorUtc;
		var identities = identityIds.Distinct().ToArray();
		if (startUtc < floor || startUtc >= endUtc || endUtc > now)
		{
			return identities.ToDictionary(id => id, _ => (bool?)null);
		}
		var active = ActiveVisits.Values.Where(x => x.RoomId == roomId && x.EnteredUtc < endUtc)
			.Select(x => x.CharacterId).ToHashSet();
		using (new FMDB())
		{
			var visits = FMDB.Context.CharacterRoomPresences.AsNoTracking()
				.Where(x => identities.Contains(x.CharacterId) && x.RoomId == roomId && x.EnteredUtc < endUtc &&
					(x.ExitedUtc == null || x.ExitedUtc > startUtc))
				.AsEnumerable().ToLookup(x => x.CharacterId);
			return identities.ToDictionary(id => id, id =>
				ClassifyVisitEvidence(startUtc, endUtc, floor, now, active.Contains(id), visits[id]));
		}
	}

	internal static bool? ClassifyVisitEvidence(DateTime startUtc, DateTime endUtc, DateTime trackingFloorUtc,
		DateTime nowUtc, bool activeVisit, IEnumerable<CharacterRoomPresence> possibleVisits)
	{
		if (startUtc < trackingFloorUtc || endUtc > nowUtc || startUtc >= endUtc)
		{
			return null;
		}

		if (activeVisit)
		{
			return true;
		}

		var overlappingVisits = possibleVisits.Where(x => x.EnteredUtc < endUtc &&
			(x.ExitedUtc is null || x.ExitedUtc > startUtc)).ToList();
		if (overlappingVisits.Any(x => x.EnteredUtc >= startUtc || (x.ExitCertain && x.ExitedUtc > startUtc)))
		{
			return true;
		}

		return overlappingVisits.Any() ? null : false;
	}

	private static void SetCurrentRoom(ICharacter character, long? roomId)
	{
		StartTracking();
		var instanceId = character.InstanceId;
		var identityId = CharacterInstanceIdentityComparer.IdentityId(character);
		ActiveVisits.TryGetValue(instanceId, out var activeVisit);
		if (activeVisit is not null && activeVisit.CharacterId == identityId && activeVisit.RoomId == roomId)
		{
			return;
		}

		using (new FMDB())
		{
			var now = DateTime.UtcNow;
			var oldVisit = activeVisit is null
				? null
				: FMDB.Context.CharacterRoomPresences.Find(activeVisit.Id);
			if (oldVisit is not null && oldVisit.ExitedUtc is null)
			{
				oldVisit.ExitedUtc = now;
				oldVisit.ExitCertain = true;
			}

			ActiveVisit? nextVisit = null;
			if (roomId is not null)
			{
				var presence = new CharacterRoomPresence
				{
					CharacterId = identityId,
					CharacterInstanceId = instanceId,
					RoomId = roomId.Value,
					EnteredUtc = now
				};
				FMDB.Context.CharacterRoomPresences.Add(presence);
				nextVisit = new ActiveVisit(0, identityId, instanceId, roomId.Value, now);
				FMDB.Context.SaveChanges();
				nextVisit = nextVisit with { Id = presence.Id };
			}
			else
			{
				FMDB.Context.SaveChanges();
			}

			if (nextVisit is null)
			{
				ActiveVisits.Remove(instanceId);
			}
			else
			{
				ActiveVisits[instanceId] = nextVisit;
			}
		}
	}
}
