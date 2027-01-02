#nullable enable

using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Database;
using MudSharp.Framework.Save;

namespace MudSharp.GameItems.Components;

public partial class DwellingGameItemComponent
{
	private bool _retiring;

	// Packing is a voluntary, empty-interior operation. Ordinary destruction still
	// has to evacuate anyone left inside and interrupt crossings in either direction.
	internal bool CanPack()
	{
		if (_retiring || Parent.Deleted || Parent.IsInProtectedCustody || _prototype.SharedInterior ||
		    ExteriorRoom is not { } outside || !outside.GameItems.Any(x => ReferenceEquals(x, Parent)) ||
		    EntranceRoom is not { CurrentOverlay.Package: { } package } entrance || !entrance.Temporary)
		{
			return false;
		}

		var rooms = OwnedRooms(entrance, package);
		if (!rooms.Contains(entrance) || rooms.Contains(outside) ||
		    (_instanceRoomIds.Count > 0 && rooms.Count != _instanceRoomIds.Count))
		{
			return false;
		}

		var connected = false;
		foreach (var room in rooms)
		{
			if (room.Characters.Any() || room.GameItems.Any() || RoomRemoval.At(room).Any()) return false;
			foreach (var exit in Gameworld.ExitManager.GetAllExits(room))
			{
				if (exit.Exit.Door is not null) return false;
				if (rooms.Contains(exit.Destination)) continue;
				if (connected || !ReferenceEquals(room, entrance) || !ReferenceEquals(exit.Destination, outside))
				{
					return false;
				}

				connected = true;
			}
		}

		// The only way in is from this exterior. An unrelated movement or an
		// immobile bystander outside must not prevent packing.
		return connected && !RoomRemoval.At(outside).Any(x => RoomRemoval.Touches(x, entrance));
	}

	private HashSet<IRoom> OwnedRooms(IRoom entrance, IRoomOverlayPackage package)
	{
		if (!entrance.Temporary || _prototype.SharedInterior ||
		    _generatedPackageId != 0 && (package.Id != _generatedPackageId ||
		                                package.RevisionNumber != _generatedPackageRevision))
		{
			return [];
		}

		bool BelongsToInstance(IRoom room) => room.Temporary &&
			room.Overlays.Any(x => x.Package.Id == package.Id && x.Package.RevisionNumber == package.RevisionNumber);

		// Old builder-created dwellings saved just EntranceCell. Constrain their
		// historical discovery to the entrance package, even across a linked camp.
		var rooms = _instanceRoomIds.Count > 0
			? _instanceRoomIds.Select(id => Gameworld.Rooms.Get(id)).OfType<IRoom>().Where(BelongsToInstance)
			: entrance.RoomsInVicinity(10U, _ => true, BelongsToInstance);
		return rooms.ToHashSet<IRoom>(ReferenceEqualityComparer.Instance);
	}

	private void DestroyRooms()
	{
		if (_retiring) return;
		_retiring = true;
		ParentRemovedFromLocation(Parent);
		if (_prototype.SharedInterior || EntranceRoom is not { } entrance) return;

		// A builder may have switched the active overlay. Teardown still belongs
		// to the recorded revision, never to the newly selected package.
		var package = _generatedPackageId == 0
			? entrance.CurrentOverlay?.Package
			: entrance.Overlays.Select(x => x.Package)
				.FirstOrDefault(x => x.Id == _generatedPackageId && x.RevisionNumber == _generatedPackageRevision);
		if (package is null) return;
		var rooms = OwnedRooms(entrance, package);
		if (!rooms.Contains(entrance)) return;
		var fallback = _prototype.UsesAuthoredRooms
			? ExteriorRoom ?? Gameworld.Rooms.Get(_lastExteriorRoomId)
			: Gameworld.Rooms.Get(_lastExteriorRoomId) ?? Gameworld.ExitManager.GetAllExits(entrance)
				.FirstOrDefault(x => !x.Destination.Temporary &&
				                     x.OutboundDirection == CardinalDirection.Unknown)?.Destination;
		if (fallback is null || rooms.Contains(fallback))
		{
			throw new InvalidOperationException($"Dwelling #{Parent.Id} has no safe exterior for its occupants.");
		}

		foreach (var room in rooms)
		{
			room.Destroy(fallback);
		}

		// Only a newly recorded, generated revision may be reclaimed. A legacy
		// entrance or an arbitrary package name is not proof of package ownership.
		if (_generatedPackageId != 0) ReleaseEmptyPackage(Gameworld, package);
	}

	internal static void ReleaseEmptyPackage(IFuturemud world, IRoomOverlayPackage package)
	{
		using (new FMDB())
		{
			var context = FMDB.Context;
			var row = context.RoomOverlayPackages.Find(package.Id, package.RevisionNumber);
			if (row is null || context.RoomOverlays.Any(x => x.RoomOverlayPackageId == package.Id &&
			    x.RoomOverlayPackageRevisionNumber == package.RevisionNumber)) return;

			var metadata = context.EditableItems.Find(row.EditableItemId);
			context.RoomOverlayPackages.Remove(row);
			if (metadata is not null && !context.RoomOverlayPackages.Any(x => x.EditableItemId == row.EditableItemId &&
			    (x.Id != row.Id || x.RevisionNumber != row.RevisionNumber)))
			{
				context.EditableItems.Remove(metadata);
			}

			context.SaveChanges();
		}

		if (package is ISaveable saveable) world.SaveManager.Abort(saveable);
		world.Destroy(package);
	}
}
