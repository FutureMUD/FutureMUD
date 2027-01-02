#nullable enable

using MudSharp.Database;
using MudSharp.Movement;

namespace MudSharp.Construction;

/// <summary>Ordinary room removal, including temporary rooms owned by a dwelling.</summary>
internal static class RoomRemoval
{
	// Before the crossing a movement is registered at its origin. The destination
	// can still be empty even when the entire party is on the way in.
	internal static bool Touches(IMovement? movement, IRoom room) =>
		movement is { Cancelled: false, Exit: { } exit } &&
		(ReferenceEquals(exit.Origin, room) || ReferenceEquals(exit.Destination, room));

	internal static IEnumerable<IMovement> At(IRoom room) =>
		room.RegisteredMovements.Concat(room.Characters.Select(x => x.Movement).OfType<IMovement>())
			.Where(x => !x.Cancelled);

	internal static void Interrupt(IEnumerable<IMovement> movements)
	{
		foreach (var movement in movements.Distinct<IMovement>(ReferenceEqualityComparer.Instance).ToArray())
		{
			if (movement.Cancelled) continue;
			var movers = movement.CharacterMovers.ToArray();
			foreach (var mover in movers)
			{
				mover.QueuedMoveCommands.Clear();
			}

			if (!movement.Cancel())
			{
				throw new InvalidOperationException("Cannot retire a room during an uncancellable crossing.");
			}
		}
	}

	internal static ICharacter[] LoadedOccupantsAndTravellers(IRoom room)
	{
		var world = room.Gameworld;
		return world.Actors.Concat(world.CachedActors)
			.SelectMany(x => x.Identity?.Instances.OfType<ICharacter>() ?? [x])
			.Concat(room.Characters)
			.Where(x => ReferenceEquals(x.Location, room) || Touches(x.Movement, room))
			.Distinct<ICharacter>(ReferenceEqualityComparer.Instance)
			.ToArray();
	}

	internal static void RelocatePersisted(FuturemudDatabaseContext context, long roomId, IRoom destination,
		RoomLayer layer)
	{
		// Characters is the compatibility record. Primary and secondary instances
		// can be in different rooms, so each row must qualify independently.
		var point = (decimal?)destination.RouteDefinition?.DefaultPositionMetres;
		foreach (var character in context.Characters.Where(x => x.Location == roomId))
		{
			character.Location = destination.Id;
			character.RoomLayer = (int)layer;
			character.RoutePosition = point;
			if (character.PositionTargetId == roomId && character.PositionTargetType is
			    PersistedFrameworkItemReference.RoomType or PersistedFrameworkItemReference.LegacyCellType)
			{
				character.PositionTargetId = null;
				character.PositionTargetType = string.Empty;
			}
		}

		foreach (var instance in context.CharacterInstances.Where(x => x.LocationId == roomId))
		{
			instance.LocationId = destination.Id;
			instance.RoomLayer = (int)layer;
			instance.RoutePosition = point;
			if (instance.PositionTargetId == roomId && instance.PositionTargetType is
			    PersistedFrameworkItemReference.RoomType or PersistedFrameworkItemReference.LegacyCellType)
			{
				instance.PositionTargetId = null;
				instance.PositionTargetType = string.Empty;
			}
		}
	}
}
