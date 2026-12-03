#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using MudSharp.Construction.Boundary;

namespace MudSharp.Construction;

public sealed class StaffRoomMap
{
	private readonly IRoom?[,] _rooms;
	private readonly Dictionary<long, (int X, int Y)> _positions = new();
	private readonly Dictionary<long, IRoomExit[]> _exits = new();
	private readonly Dictionary<long, StaffMapSpan> _spans = new();
	private readonly HashSet<long> _roomsWithLinks = new();
	private readonly HashSet<(int X, int Y)> _conflictSquares = new();
	private readonly List<IRoomExit> _links = new();
	private readonly List<StaffRoomMapConflict> _conflicts = new();

	private StaffRoomMap(IRoom centre, int width)
	{
		Centre = centre;
		Width = width;
		_rooms = new IRoom?[width, width];
	}

	public IRoom Centre { get; }
	public int Width { get; }
	public IReadOnlyList<IRoomExit> Links => _links;
	public IReadOnlyList<StaffRoomMapConflict> Conflicts => _conflicts;
	internal IReadOnlyList<StaffRoomMapBridge> Bridges { get; private set; } = [];

	public static int WidthForLineLength(int lineLength)
	{
		var width = (Math.Max(21, lineLength) - 11) / 10;
		return width % 2 == 0 ? width - 1 : width;
	}

	public static StaffRoomMap Build(IRoom centre, int width, Func<IRoom, IEnumerable<IRoomExit>> exitsFor,
		Func<IRoomExit, StaffMapSpan>? spanFor = null)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
		var map = new StaffRoomMap(centre, width);
		var pending = new Queue<IRoom>();
		map.Place(centre, (width / 2, width / 2));
		pending.Enqueue(centre);

		while (pending.TryDequeue(out var room))
		{
			var origin = map._positions[room.Id];
			var exits = exitsFor(room)
				.OrderBy(exit => exit.OutboundDirection)
				.ThenBy(exit => exit.Destination.Id)
				.ThenBy(exit => exit.Exit.Id)
				.ToArray();
			map._exits.Add(room.Id, exits);

			foreach (var exit in exits)
			{
				var direction = exit.OutboundDirection;
				var dx = direction.Eastness() - direction.Westness();
				var dy = direction.Southness() - direction.Northness();
				if (dx == 0 && dy == 0)
				{
					map._roomsWithLinks.Add(room.Id);
					map._links.Add(exit);
					continue;
				}

				var span = default(StaffMapSpan);
				if (spanFor is not null && !map._spans.TryGetValue(exit.Exit.Id, out span))
				{
					span = spanFor(exit);
					map._spans.Add(exit.Exit.Id, span);
				}
				var expected = span.Destination(origin, direction);
				var alreadyPlaced = map._positions.TryGetValue(exit.Destination.Id, out var actual);
				if (alreadyPlaced && actual == expected)
				{
					continue;
				}

				var occupant = map.RoomAt(expected.X, expected.Y);
				if (alreadyPlaced || occupant is not null)
				{
					map._conflicts.Add(new StaffRoomMapConflict(exit, occupant, alreadyPlaced));
					map._conflictSquares.Add(origin);
					if (occupant is not null)
					{
						map._conflictSquares.Add(expected);
					}
					continue;
				}

				if (map.Contains(expected.X, expected.Y))
				{
					map.Place(exit.Destination, expected);
					pending.Enqueue(exit.Destination);
				}
			}
		}

		if (map._spans.Values.Any(span => span.IsStretched))
		{
			map.Bridges = map.GetBridges();
		}
		return map;
	}

	public IRoom? RoomAt(int x, int y) => Contains(x, y) ? _rooms[x, y] : null;
	public bool IncludesRoom(long id) => _positions.ContainsKey(id);
	public bool HasConflict(int x, int y) => _conflictSquares.Contains((x, y));
	public bool HasLinks(IRoom room) => _roomsWithLinks.Contains(room.Id);

	internal IRoomExit? ExitAcross(int x, int y, CardinalDirection direction)
	{
		var (outbound, inbound) = ExitsAcross(x, y, direction);
		return outbound ?? inbound;
	}

	internal (IRoomExit? Outbound, IRoomExit? Inbound) ExitsAcross(int x, int y, CardinalDirection direction)
	{
		var otherX = x + direction.Eastness() - direction.Westness();
		var otherY = y + direction.Southness() - direction.Northness();
		var room = RoomAt(x, y);
		var other = RoomAt(otherX, otherY);
		return (Find(room, direction, other, Contains(otherX, otherY)),
			Find(other, direction.Opposite(), room, Contains(x, y)));

		IRoomExit? Find(IRoom? origin, CardinalDirection outbound, IRoom? destination, bool destinationInMap)
		{
			if (origin is null)
			{
				return null;
			}

			return _exits[origin.Id].FirstOrDefault(exit => exit.OutboundDirection == outbound &&
				!_spans.GetValueOrDefault(exit.Exit.Id).IsStretchedIn(outbound) &&
				(destinationInMap ? exit.Destination.Id == destination?.Id : !_positions.ContainsKey(exit.Destination.Id)));
		}
	}

	private IReadOnlyList<StaffRoomMapBridge> GetBridges()
	{
		var bridges = new List<StaffRoomMapBridge>();
		foreach (var exit in _exits.Values.SelectMany(exits => exits))
		{
			var span = _spans.GetValueOrDefault(exit.Exit.Id);
			if (!span.IsStretchedIn(exit.OutboundDirection))
			{
				continue;
			}

			var from = _positions[exit.Origin.Id];
			var to = span.Destination(from, exit.OutboundDirection);
			if (!_positions.TryGetValue(exit.Destination.Id, out var actual))
			{
				if (!Contains(to.X, to.Y))
				{
					bridges.Add(new StaffRoomMapBridge(exit, from, to, null));
				}
				continue;
			}
			if (to != actual)
			{
				continue;
			}

			var returnExit = _exits[exit.Destination.Id].FirstOrDefault(other => other.Exit.Id == exit.Exit.Id &&
				other.Destination.Id == exit.Origin.Id && other.OutboundDirection == exit.OutboundDirection.Opposite());
			if (returnExit is null || exit.Origin.Id < exit.Destination.Id)
			{
				bridges.Add(new StaffRoomMapBridge(exit, from, to, returnExit));
			}
		}

		return bridges.OrderBy(bridge => bridge.Exit.Exit.Id).ToArray();
	}

	private bool Contains(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Width;

	private void Place(IRoom room, (int X, int Y) position)
	{
		_positions.Add(room.Id, position);
		_rooms[position.X, position.Y] = room;
	}
}

public sealed record StaffRoomMapConflict(IRoomExit Exit, IRoom? Occupant, bool DestinationAlreadyPlaced);

internal sealed record StaffRoomMapBridge(IRoomExit Exit, (int X, int Y) From, (int X, int Y) To, IRoomExit? ReturnExit);
