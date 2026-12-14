using MudSharp.Database;

namespace MudSharp.Construction.Boundary;

public class ExitManager : IExitManager, IHaveFuturemud
{
    protected readonly CollectionDictionary<(IRoom Room, IRoomOverlay Overlay), IExit> RoomExitDictionary =
        new();

    protected readonly CollectionDictionary<IRoom, IExit> TransientExitDictionary = new();

    protected readonly DictionaryWithDefault<long, IExit> MasterExitList = new();
#nullable enable annotations
	private Dictionary<long, Models.Exit>? _bootExitRows;
#nullable restore annotations

	internal void PrepareBootCache()
	{
		using (new FMDB()) _bootExitRows = Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
			.AsNoTracking(FMDB.Context.Exits).ToDictionary(x => x.Id);
	}

	internal void ReleaseBootCache() => _bootExitRows = null;

	internal static IEnumerable<Models.Exit> SelectBootExits(IReadOnlyDictionary<long, Models.Exit> rows,
		long roomId, IEnumerable<long> exitIds) => exitIds.Distinct().Where(rows.ContainsKey).Select(x => rows[x])
		.Where(x => x.RoomId1 == roomId || x.RoomId2 == roomId);

    public ExitManager(IFuturemud gameworld)
    {
        Gameworld = gameworld;
        PathfindingService = new PathfindingService(gameworld);
		SpatialPathfinder = new SpatialPathfinder();
    }

    public IFuturemud Gameworld { get; protected set; }
	public event Action<ITransientExit> TransientExitRegistered;
	public event Action<ITransientExit, ITransientExit> TransientExitReplaced;
	public event Action<ITransientExit> TransientExitUnregistered;

    public IPathfindingService PathfindingService { get; }
	public ISpatialPathfinder SpatialPathfinder { get; }

    /// <summary>
    ///     Called the first time that an exit for a particular room and/or overlay is requested. Initialises the room in the
    ///     manager.
    /// </summary>
    /// <param name="room">The room which is being initialised</param>
    /// <param name="overlay">The overlay which is being initialised (if not specified, initialise all overlays)</param>
    public void InitialiseRoom(IRoom room, IRoomOverlay overlay)
    {
        if (overlay == null)
        {
            foreach (IRoomOverlay item in room.Overlays)
            {
                InitialiseRoom(room, item);
            }

            return;
        }

        if (RoomExitDictionary.ContainsKey((room, overlay)))
        {
            return;
        }

        using (new FMDB())
        {
            List<Models.Exit> exits = _bootExitRows is { } cached && overlay.ExitIDs.All(cached.ContainsKey)
				? SelectBootExits(cached, room.Id, overlay.ExitIDs).ToList()
				: FMDB.Context.Exits.Where(
                        x => (x.RoomId1 == room.Id || x.RoomId2 == room.Id) && overlay.ExitIDs.Contains(x.Id))
                    .ToList();
            List<IExit> exitList = new();
            foreach (Models.Exit exit in exits)
            {
				if ((Gameworld.Rooms.Get(exit.RoomId1) is null || Gameworld.Rooms.Get(exit.RoomId2) is null) &&
					(Gameworld.SpellOwnedShelters?.OwnsExit(exit.Id) == true ||
					 Gameworld.SpellOwnedGates?.OwnsExit(exit.Id) == true)) continue;
                IExit newExit;
                if (!MasterExitList.ContainsKey(exit.Id))
                {
                    newExit = new Exit(exit, Gameworld);
                    MasterExitList.Add(exit.Id, newExit);
                    newExit.PostLoadTasks(exit);
                }
                else
                {
                    newExit = MasterExitList[exit.Id];
                }

                exitList.Add(newExit);
            }

            RoomExitDictionary.AddRange((room, overlay), exitList);
        }

        room.OnExitsInitialised();
    }

    #region IExitManager Implementation

    public IRoomExit GetExit(IRoom room, CardinalDirection direction, IPerceiver voyeur)
    {
        IRoomOverlay overlay = room.GetOverlayFor(voyeur);
        if (overlay == null)
        {
            overlay = room.CurrentOverlay;
        }

        InitialiseRoom(room, overlay);

        IExit exit =
            RoomExitDictionary[(room, overlay)]
                .Where(x => overlay.ExitIDs.Contains(x.Id))
                .Concat(TransientExitDictionary[room])
                .FirstOrDefault(x => x.RoomExitFor(room).OutboundDirection == direction);
        IRoomExit cellExit = exit?.RoomExitFor(room);
        if (cellExit?.MovementTransition(voyeur).TransitionType ==
            RoomMovementTransition.NoViableTransition)
        {
            return null;
        }

        return exit?.RoomExitFor(room);
    }

    public IRoomExit GetExit(IRoom room, string verb, string target, IPerceiver voyeur, IRoomOverlay overlay = null)
    {
        if (overlay == null)
        {
            overlay = room.CurrentOverlay;
        }

        if (!RoomExitDictionary.ContainsKey((room, overlay)))
        {
            InitialiseRoom(room, overlay);
        }

        List<IExit> exits =
            RoomExitDictionary[(room, overlay)]
                .Where(x => overlay.ExitIDs.Contains(x.Id))
                .Concat(TransientExitDictionary[room])
                .Where(x => x.IsExit(room, verb) && voyeur.CanSee(x))
                .OrderBy(x => x.RoomExitFor(room).OutboundDirection.ExitCommandPriority())
                .ToList();
        IRoomExit exit = null;
        if (!string.IsNullOrEmpty(target))
        {
            exit = exits.Select(x => x.RoomExitFor(room)).GetFromItemListByKeyword(target, voyeur);
        }
        else
        {
            exit = exits.Any() ? exits.First().RoomExitFor(room) : null;
        }

        if (exit?.MovementTransition(voyeur).TransitionType == RoomMovementTransition.NoViableTransition)
        {
            return null;
        }

        return exit;
    }

    public IRoomExit GetExitKeyword(IRoom room, string keyword, IPerceiver voyeur, IRoomOverlay overlay = null)
    {
        if (overlay == null)
        {
            overlay = room.CurrentOverlay;
        }

        if (!RoomExitDictionary.ContainsKey((room, overlay)))
        {
            InitialiseRoom(room, overlay);
        }

        List<IExit> exits =
            RoomExitDictionary[(room, overlay)]
                .Where(x => overlay.ExitIDs.Contains(x.Id))
                .Concat(TransientExitDictionary[room])
                .Where(x => x.IsExitKeyword(room, keyword) && voyeur.CanSee(x))
                .OrderBy(x => x.RoomExitFor(room).OutboundDirection.ExitCommandPriority())
                .ToList();
        IRoomExit cellExit = exits.FirstOrDefault()?.RoomExitFor(room);
        if (cellExit?.MovementTransition(voyeur).TransitionType ==
            RoomMovementTransition.NoViableTransition)
        {
            return null;
        }

        return cellExit;
    }

    public IEnumerable<IRoomExit> GetExitsFor(IRoom room, IRoomOverlay overlay = null, RoomLayer? layer = null)
    {
        if (overlay == null)
        {
            overlay = room.CurrentOverlay;
        }

        InitialiseRoom(room, overlay);

        return
            RoomExitDictionary[(room, overlay)]
                .Where(x => overlay.ExitIDs.Contains(x.Id))
                .Concat(TransientExitDictionary[room])
                .Select(x => x.RoomExitFor(room))
                .Where(x => layer == null || x.WhichLayersExitAppears().Contains(layer.Value))
                .ToList();
    }

    /// <summary>
    /// Retrieves all exits for the specified room and overlay combination
    /// </summary>
    /// <param name="room">The room for which to request the exit information</param>
    /// <param name="package">The overlay package for which you want to get exits</param>
    /// <returns>An IEnumerable of all the IRoomExits for this room and overlay package</returns>
    public IEnumerable<IRoomExit> GetExitsFor(IRoom room, IRoomOverlayPackage package, RoomLayer? layer = null)
    {
        IRoomOverlay overlay = room.GetOverlay(package);
        if (overlay == null)
        {
            return Enumerable.Empty<IRoomExit>();
        }

        InitialiseRoom(room, overlay);

        return
            RoomExitDictionary[(room, overlay)].Where(x => overlay.ExitIDs.Contains(x.Id))
                                                           .Concat(TransientExitDictionary[room])
                                                           .Select(x => x.RoomExitFor(room))
                                                           .Where(x => layer == null || x.WhichLayersExitAppears()
                                                               .Contains(layer.Value))
                                                           .ToList();
    }

    public void PreloadCriticalExits()
    {
        using (new FMDB())
        {
            foreach (Models.Exit exit in FMDB.Context.Exits.Where(x => x.DoorId.HasValue || x.FallRoom.HasValue).ToList())
            {
                InitialiseRoom(Gameworld.Rooms.Get(exit.RoomId1), null);
                InitialiseRoom(Gameworld.Rooms.Get(exit.RoomId2), null);
            }
        }
    }

	public IEnumerable<(long ExitId, long Room1Id, long Room2Id)> GetStaffMapCompassConnections(
		IEnumerable<(IRoom Room, IRoomOverlay Overlay)> overlays)
	{
		var selected = overlays.ToDictionary(x => x.Room.Id, x => x.Overlay.ExitIDs.ToHashSet());
		const int lastCompass = (int)CardinalDirection.NorthWest;
		using (new FMDB())
		{
			// Read endpoint metadata together without initialising every room's exits or doors.
			var compassExits = FMDB.Context.Exits
				.Where(exit => exit.Direction1 <= lastCompass || exit.Direction2 <= lastCompass)
				.Select(exit => new { exit.Id, exit.RoomId1, exit.RoomId2, exit.Direction1, exit.Direction2 });
			foreach (var exit in compassExits)
			{
				if (selected.TryGetValue(exit.RoomId1, out var first) && selected.TryGetValue(exit.RoomId2, out var second) &&
				    (exit.Direction1 is >= 0 and <= lastCompass && first.Contains(exit.Id) ||
				     exit.Direction2 is >= 0 and <= lastCompass && second.Contains(exit.Id)))
				{
					yield return (exit.Id, exit.RoomId1, exit.RoomId2);
				}
			}
		}

		foreach (var exit in TransientExits)
		{
			foreach (var room in exit.Rooms)
			{
				var side = exit.RoomExitFor(room);
				if (side is not null && default(StaffMapSpan).IsValidFor(side.OutboundDirection) &&
				    selected.ContainsKey(side.Origin.Id) && selected.ContainsKey(side.Destination.Id))
				{
					yield return (exit.Id, side.Origin.Id, side.Destination.Id);
					break;
				}
			}
		}
	}

    public IEnumerable<IRoomExit> GetAllExits(IRoom room)
    {
        // Initialise each of the overlays for the room
        foreach (IRoomOverlay overlay in room.Overlays)
        {
            InitialiseRoom(room, overlay);
        }

        return
            RoomExitDictionary.Where(x => x.Key.Item1 == room)
                              .SelectMany(x => x.Value)
                              .Concat(TransientExitDictionary[room])
                              .Distinct()
                              .Select(x => x.RoomExitFor(room));
    }

    public IExit GetExitByID(long id)
    {
        return MasterExitList.GetValueOrDefault(id) ??
               TransientExitDictionary.SelectMany(x => x.Value).FirstOrDefault(x => x.Id == id);
    }

    public IEnumerable<IExit> TransientExits => TransientExitDictionary
        .SelectMany(x => x.Value)
        .Distinct()
        .ToList();

    public void RegisterTransientExit(IExit exit)
    {
        if (exit is null)
        {
            return;
        }

		var registered = false;
        foreach (var room in exit.Rooms)
        {
            if (!TransientExitDictionary[room].Contains(exit))
            {
                TransientExitDictionary.Add(room, exit);
				registered = true;
            }
        }

		if (!registered)
		{
			return;
		}

        PathfindingService.InvalidateTopology();
		SpatialPathfinder.InvalidateTopology();
		if (exit is ITransientExit transientExit)
		{
			TransientExitRegistered?.Invoke(transientExit);
		}
    }

	public bool ReplaceTransientExit(IExit existingExit, IExit replacementExit)
	{
		if (existingExit is not ITransientExit existingTransient ||
		    replacementExit is not ITransientExit replacementTransient ||
		    !existingTransient.StableKey.Equals(replacementTransient.StableKey, StringComparison.Ordinal) ||
		    !existingExit.Rooms.Select(x => x.Id).OrderBy(x => x)
			    .SequenceEqual(replacementExit.Rooms.Select(x => x.Id).OrderBy(x => x)))
		{
			UnregisterTransientExit(existingExit);
			RegisterTransientExit(replacementExit);
			return false;
		}

		var wasRegistered = existingExit.Rooms.Any(room => TransientExitDictionary[room].Contains(existingExit));
		if (!wasRegistered)
		{
			RegisterTransientExit(replacementExit);
			return false;
		}

		foreach (var room in existingExit.Rooms)
		{
			TransientExitDictionary.Remove(room, existingExit);
		}

		foreach (var room in replacementExit.Rooms)
		{
			if (!TransientExitDictionary[room].Contains(replacementExit))
			{
				TransientExitDictionary.Add(room, replacementExit);
			}
		}

		PathfindingService.InvalidateTopology();
		SpatialPathfinder.InvalidateTopology();
		TransientExitReplaced?.Invoke(existingTransient, replacementTransient);
		return true;
	}

    public void UnregisterTransientExit(IExit exit)
    {
        if (exit is null)
        {
            return;
        }

		var wasRegistered = exit.Rooms.Any(room => TransientExitDictionary[room].Contains(exit));
		if (!wasRegistered)
		{
			return;
		}

        foreach (var room in exit.Rooms)
        {
            TransientExitDictionary.Remove(room, exit);
        }

        PathfindingService.InvalidateTopology();
		SpatialPathfinder.InvalidateTopology();
		if (exit is ITransientExit transientExit)
		{
			TransientExitUnregistered?.Invoke(transientExit);
		}
    }

    public void UpdateRoomOverlayExits(IRoom room, IRoomOverlay overlay)
    {
		ReleaseBootCache(); // Persistent topology may have changed; use authoritative rows again.
        // It is only necessary to update if it is a Room / Room Overlay combo that we have already loaded. Otherwise it can be caught later.
        if (RoomExitDictionary.ContainsKey((room, overlay)))
        {
            RoomExitDictionary.Remove((room, overlay));
        }

        InitialiseRoom(room, overlay);
        PathfindingService.InvalidateTopology(room);
		SpatialPathfinder.InvalidateTopology(room);
    }

    public void DeleteRoom(IRoom room)
    {
        PathfindingService.InvalidateTopology(room);
		SpatialPathfinder.InvalidateTopology();

        // Initialise the room so all exits are in memory
        InitialiseRoom(room, null);

        // Get a list of all the exits that we're deleting
        HashSet<IExit> exitsToDelete = new();
        foreach (IRoomOverlay overlay in room.Overlays)
        {
            foreach (long exit in overlay.ExitIDs)
            {
                exitsToDelete.Add(MasterExitList[exit]);
            }

            // Also remove the room/overlay combo from the master list
            RoomExitDictionary.Remove((room, overlay));
        }

        // Remove the other end exit as well
        List<IRoom> otherRooms = exitsToDelete.SelectMany(x => x.Rooms).Distinct().Except(room).ToList();
        foreach (IRoom other in otherRooms)
        {
            InitialiseRoom(other, null);
            foreach (IRoomOverlay overlay in other.Overlays)
            {
                RoomExitDictionary.RemoveAll((other, overlay), x => x.Rooms.Contains(room));
            }
        }

        // Delete the exits
        foreach (IExit exit in exitsToDelete)
        {
            MasterExitList.Remove(exit.Id);
            foreach (IEditableRoomOverlay overlay in exit.Rooms.First().Overlays)
            {
                overlay.RemoveExit(exit);
            }
            foreach (IEditableRoomOverlay overlay in exit.Rooms.Last().Overlays)
            {
                overlay.RemoveExit(exit);
            }
            exit.Delete();
        }
    }

	public void ForgetCommittedTopology(long roomId, IReadOnlyCollection<long> exitIds)
	{
		if (roomId <= 0 || exitIds.Any(x => x <= 0)) throw new ArgumentException("Explicit committed topology IDs are required.");
		foreach (var room in Gameworld.Rooms.ToArray())
		foreach (var overlay in room.Overlays.OfType<IEditableRoomOverlay>())
		{
			foreach (var id in overlay.ExitIDs.Where(exitIds.Contains).ToArray())
			{
				// Rows are gone; do not resolve a deleted ID or traverse the surrounding room graph.
				if (MasterExitList[id] is { } exit) overlay.RemoveExit(exit);
				else if (overlay is RoomOverlay native) native.ForgetCommittedExit(id);
			}
			if (room.Id == roomId) RoomExitDictionary.Remove((room, overlay));
			else if (RoomExitDictionary.ContainsKey((room, overlay)))
				RoomExitDictionary.RemoveAll((room, overlay), x => exitIds.Contains(x.Id));
		}
		foreach (var id in exitIds)
		{
			if (MasterExitList[id] is { } exit)
			{
				Gameworld.SaveManager.Abort(exit); Gameworld.EffectScheduler.Destroy(exit); Gameworld.Scheduler.Destroy(exit);
			}
			MasterExitList.Remove(id);
		}
		PathfindingService.InvalidateTopology(); SpatialPathfinder.InvalidateTopology();
	}

    #endregion
}
