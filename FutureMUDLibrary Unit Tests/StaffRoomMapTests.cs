#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Economy;
using MudSharp.Framework;
using MudSharp.GameItems.Interfaces;

namespace MudSharp_Unit_Tests;

[TestClass]
public class StaffRoomMapTests
{
	[TestMethod]
	public void Build_NamedAndVerticalExits_ListDestinationsWithoutPlacingThem()
	{
		var graph = new RoomGraph();
		graph.AddExit(2, 3, CardinalDirection.NorthEast);
		graph.AddExit(2, 4, CardinalDirection.Up);
		graph.AddExit(2, 5, CardinalDirection.Down);
		graph.AddExit(2, 6, CardinalDirection.Unknown, "kitchen", 'L');
		graph.AddExit(2, 7, CardinalDirection.Unknown, "office");
		graph.AddExit(6, 8, CardinalDirection.East);
		graph.AddExit(4, 9, CardinalDirection.North);

		var map = graph.Build(2);
		Assert.AreEqual(2L, map.RoomAt(1, 1)?.Id);
		Assert.AreEqual(3L, map.RoomAt(2, 0)?.Id);
		Assert.IsNull(map.RoomAt(1, 0));
		Assert.IsNull(map.RoomAt(2, 1));
		Assert.IsTrue(map.HasLinks(map.Centre));
		Assert.IsEmpty(map.Conflicts);
		CollectionAssert.AreEqual(new long[] { 4, 5, 6, 7 }, map.Links.Select(exit => exit.Destination.Id).ToArray());

		var text = Render(map);
		StringAssert.Contains(text, "#2 up to #4");
		StringAssert.Contains(text, "#2 down to #5");
		StringAssert.Contains(text, "#2 enter kitchen to #6 (locked door)");
		StringAssert.Contains(text, "#2 enter office to #7");
		Assert.DoesNotContain("Layout conflicts", text);
	}

	[TestMethod]
	public void Build_CompetingCompassPaths_FlagsBothKindsOfConflictAndKeepsStablePlacement()
	{
		var graph = new RoomGraph();
		graph.AddExit(1, 3, CardinalDirection.East);
		graph.AddExit(1, 2, CardinalDirection.North);
		graph.AddExit(2, 4, CardinalDirection.East);
		graph.AddExit(3, 5, CardinalDirection.North);
		graph.AddExit(3, 4, CardinalDirection.East);
		graph.AddExit(4, 3, CardinalDirection.South);

		var map = graph.Build(1, width: 5);
		Assert.AreEqual(4L, map.RoomAt(3, 1)?.Id);
		Assert.IsNull(map.RoomAt(4, 2));
		Assert.HasCount(2, map.Conflicts);
		Assert.AreEqual(4L, map.Conflicts[0].Occupant?.Id);
		Assert.IsFalse(map.Conflicts[0].DestinationAlreadyPlaced);
		Assert.IsNull(map.Conflicts[1].Occupant);
		Assert.IsTrue(map.Conflicts[1].DestinationAlreadyPlaced);
		Assert.IsTrue(map.HasConflict(3, 1));
		Assert.IsTrue(map.HasConflict(3, 2));

		var text = Render(map);
		StringAssert.Contains(text, "#3 north to #5 overlaps #4");
		StringAssert.Contains(text, "#3 east to #4 (destination mapped elsewhere)");
	}

	[TestMethod]
	public void DrawMap_OneWayExits_DrawsOnlyTheDoorToTheDisplayedNeighbour()
	{
		var graph = new RoomGraph();
		graph.AddExit(1, 2, CardinalDirection.North);
		graph.AddExit(1, 3, CardinalDirection.East, door: 'L');
		graph.AddExit(2, 4, CardinalDirection.East);
		graph.AddExit(3, 5, CardinalDirection.North, door: 'L');
		graph.AddExit(3, 6, CardinalDirection.West);

		var lines = Render(graph.Build(1)).Split('\n');
		var row = Array.FindIndex(lines, line => line.Contains("00001"));
		Assert.IsTrue(row >= 0);
		StringAssert.Contains(lines[row], "00001  L  00003");
		Assert.DoesNotContain("L", lines[row - 2]);
		StringAssert.Contains(lines[row - 2], "+---------+");
	}

	[TestMethod]
	[DataRow('C', 'O')]
	[DataRow('L', '.')]
	public void DrawMap_CrossingDiagonals_PlacesEachDoorBadgeAtItsOwnEndpoints(char fallingDoor, char risingDoor)
	{
		var graph = new RoomGraph();
		graph.AddExit(1, 2, CardinalDirection.East);
		graph.AddExit(1, 3, CardinalDirection.South);
		graph.AddExit(1, 4, CardinalDirection.SouthEast, door: fallingDoor);
		graph.AddExit(4, 1, CardinalDirection.NorthWest, door: fallingDoor);
		graph.AddExit(2, 3, CardinalDirection.SouthWest, door: risingDoor);
		graph.AddExit(3, 2, CardinalDirection.NorthEast, door: risingDoor);

		var map = graph.Build(1);
		Assert.IsEmpty(map.Conflicts);
		Assert.IsEmpty(map.Links);
		Assert.IsFalse(map.HasLinks(map.Centre));
		var lines = Render(map, unicode: true).Split('\n');
		var row = Array.FindIndex(lines, line => line.Contains("00001"));
		Assert.IsTrue(row >= 0);
		var junction = lines[row].IndexOf("00001", StringComparison.Ordinal) + 7;
		Assert.AreEqual('╳', lines[row + 2][junction]);
		Assert.AreEqual(fallingDoor, lines[row + 1][junction - 1]);
		Assert.AreEqual(risingDoor, lines[row + 1][junction + 1]);
		Assert.AreEqual(risingDoor, lines[row + 3][junction - 1]);
		Assert.AreEqual(fallingDoor, lines[row + 3][junction + 1]);
	}

	[TestMethod]
	[DataRow(true, '╱', ' ')]
	[DataRow(false, '/', ' ')]
	[DataRow(true, 'L', 'L')]
	public void DrawMap_OneWayDiagonal_MarksOnlyItsOrigin(bool unicode, char expected, char door)
	{
		var graph = new RoomGraph();
		graph.AddExit(1, 2, CardinalDirection.NorthEast, door: door);

		var text = Render(graph.Build(1), unicode: unicode);
		var grid = text[..text.IndexOf("Legend", StringComparison.Ordinal)];
		var lines = grid.Split('\n');
		var row = Array.FindIndex(lines, line => line.Contains("00001"));
		Assert.IsTrue(row >= 0);
		var originCorner = lines[row].IndexOf("00001", StringComparison.Ordinal) + 6;
		Assert.AreEqual(expected, lines[row - 1][originCorner]);
		Assert.AreEqual(1, grid.Count(character => character == expected));
		Assert.DoesNotContain("Exit links", text);
	}

	[TestMethod]
	public void DrawMap_DiagonalConflict_DoesNotDrawADoorForTheWrongRoom()
	{
		var graph = new RoomGraph();
		graph.AddExit(1, 2, CardinalDirection.North);
		graph.AddExit(1, 3, CardinalDirection.East);
		graph.AddExit(3, 4, CardinalDirection.NorthWest, door: 'L');

		var text = Render(graph.Build(1), unicode: true);
		var grid = text[..text.IndexOf("Legend", StringComparison.Ordinal)];
		Assert.DoesNotContain("L", grid);
		StringAssert.Contains(text, "#3 northwest to #4 overlaps #2");
	}

	[TestMethod]
	public void DrawMap_ManyDetails_ReservesRowsForBothSectionsAndStartsAtTheCentre()
	{
		var graph = new RoomGraph();
		for (var i = 2; i < 12; i++)
		{
			graph.AddExit(1, i, CardinalDirection.North);
			graph.AddExit(1, i + 20, CardinalDirection.Unknown, $"door{i}");
		}

		var text = Render(graph.Build(1), maximumDetails: 8);
		StringAssert.Contains(text, "Exit links (showing 4 of 10)");
		StringAssert.Contains(text, "#1 enter door2 to #22");
		Assert.DoesNotContain("#1 enter door6 to #26", text);
		StringAssert.Contains(text, "Layout conflicts (showing 4 of 9)");
		StringAssert.Contains(text, "#1 north to #3 overlaps #2");
	}

	[TestMethod]
	public void DrawMap_StretchedEastWestExit_ShiftsItsBranchAndDrawsOneDoor()
	{
		var graph = new RoomGraph();
		graph.AddExit(1, 2, CardinalDirection.East, door: 'C', exitId: 10);
		graph.AddExit(2, 1, CardinalDirection.West, door: 'C', exitId: 10);
		graph.AddExit(1, 3, CardinalDirection.North);
		graph.AddExit(1, 4, CardinalDirection.South);
		graph.AddExit(2, 5, CardinalDirection.NorthWest);
		graph.AddExit(2, 6, CardinalDirection.SouthWest);
		Assert.HasCount(2, graph.Build(1, width: 5).Conflicts);

		StaffMapSpan SpanFor(IRoomExit exit) => exit.Exit.Id == 10 ? new StaffMapSpan(1, 0) : default;
		var map = graph.Build(1, width: 5, spanFor: SpanFor);
		Assert.IsEmpty(map.Conflicts);
		Assert.AreEqual(2L, map.RoomAt(4, 2)?.Id);
		Assert.AreEqual(5L, map.RoomAt(3, 1)?.Id);
		Assert.AreEqual(6L, map.RoomAt(3, 3)?.Id);
		Assert.AreEqual(1L, graph.Build(2, width: 5, spanFor: SpanFor).RoomAt(0, 2)?.Id);

		var text = Render(map, unicode: true);
		var line = text.Split('\n').Single(row => row.Contains("00001"));
		StringAssert.Contains(line, "─C─");
		Assert.AreEqual(1, line.Count(character => character == 'C'));
		Assert.DoesNotContain("Bridge continuations", text);
	}

	[TestMethod]
	public void DrawMap_StretchedExitAcrossOccupiedSquare_ShowsContinuation()
	{
		var graph = new RoomGraph();
		graph.AddExit(1, 2, CardinalDirection.East, exitId: 10);
		graph.AddExit(1, 3, CardinalDirection.North);
		graph.AddExit(3, 4, CardinalDirection.SouthEast);
		var map = graph.Build(1, width: 5, spanFor: exit => exit.Exit.Id == 10 ? new StaffMapSpan(1, 0) : default);

		var text = Render(map, unicode: true);
		StringAssert.Contains(text, "Bridge continuations");
		StringAssert.Contains(text, "#1 east to #2");
		Assert.DoesNotContain("a single exit spanning a gap", text);
		Assert.AreEqual(4L, map.RoomAt(3, 2)?.Id);
	}

	[TestMethod]
	public void DrawMap_StretchedOneWaySouthExit_UsesAsciiArrowOrClippedContinuation()
	{
		var graph = new RoomGraph();
		graph.AddExit(1, 2, CardinalDirection.South, exitId: 10);
		StaffMapSpan SpanFor(IRoomExit _) => new(0, 1);

		var text = Render(graph.Build(1, width: 5, spanFor: SpanFor));
		var grid = text[..text.IndexOf("Legend", StringComparison.Ordinal)];
		Assert.AreEqual(1, grid.Count(character => character == 'v'));
		Assert.DoesNotContain("Bridge continuations", text);

		var clipped = Render(graph.Build(1, width: 3, spanFor: SpanFor));
		StringAssert.Contains(clipped, "Bridge continuations");
		StringAssert.Contains(clipped, "#1 south to #2");
	}

	[TestMethod]
	[DataRow(1, 0)]
	[DataRow(0, 1)]
	[DataRow(1, 1)]
	public void DrawMap_StretchedOneWayDiagonal_UsesCornerStrokesAndOneDoorwayBadge(int columns, int rows)
	{
		var graph = new RoomGraph();
		graph.AddExit(1, 2, CardinalDirection.NorthEast, door: '.', exitId: 10);
		var map = graph.Build(1, width: 5, spanFor: _ => new StaffMapSpan(columns, rows));
		Assert.AreEqual(2L, map.RoomAt(3 + columns, 1 - rows)?.Id);

		var text = Render(map, unicode: true);
		var grid = text[..text.IndexOf("Legend", StringComparison.Ordinal)];
		Assert.AreEqual(1, grid.Count(character => character == '.'));
		Assert.IsTrue(grid.Count(character => character == '╱') >= 3);
		Assert.DoesNotContain("Bridge continuations", text);
	}

	private static string Render(StaffRoomMap map, int maximumDetails = 24, bool unicode = false)
	{
		var account = new Mock<IAccount>();
		account.SetupGet(x => x.UseUnicode).Returns(unicode);
		var viewer = new Mock<IPerceiver>();
		viewer.SetupGet(x => x.Account).Returns(account.Object);
		return StringUtilities.DrawMap(viewer.Object, map, maximumDetails).RawText();
	}

	private sealed class RoomGraph
	{
		private readonly Dictionary<long, IRoom> _rooms = new();
		private readonly Dictionary<long, List<IRoomExit>> _exits = new();
		private readonly IFuturemud _world;
		private readonly ITerrain _terrain = Mock.Of<ITerrain>(terrain => terrain.TerrainANSIColour == "");

		public RoomGraph()
		{
			var world = new Mock<IFuturemud>();
			world.SetupGet(x => x.Banks).Returns(Empty<IBank>());
			world.SetupGet(x => x.AuctionHouses).Returns(Empty<IAuctionHouse>());
			_world = world.Object;
		}

		public StaffRoomMap Build(long centre, int width = 3, Func<IRoomExit, StaffMapSpan>? spanFor = null) =>
			StaffRoomMap.Build(Room(centre), width, room => _exits[room.Id], spanFor);

		public void AddExit(long from, long to, CardinalDirection direction, string? keyword = null, char door = ' ', long exitId = 0)
		{
			var origin = Room(from);
			var destination = Room(to);
			var connector = new Mock<IExit>();
			connector.SetupGet(x => x.Id).Returns(exitId);
			if (door != ' ')
			{
				connector.SetupGet(x => x.AcceptsDoor).Returns(true);
				if (door != '.')
				{
					var installed = new Mock<IDoor>();
					installed.SetupGet(x => x.IsOpen).Returns(door == 'O');
					installed.SetupGet(x => x.IsLocked).Returns(door == 'L');
					connector.SetupGet(x => x.Door).Returns(installed.Object);
				}
			}
			var exit = new Mock<IRoomExit>();
			exit.SetupGet(x => x.Origin).Returns(origin);
			exit.SetupGet(x => x.Destination).Returns(destination);
			exit.SetupGet(x => x.OutboundDirection).Returns(direction);
			exit.SetupGet(x => x.Exit).Returns(connector.Object);
			if (keyword is not null)
			{
				var named = exit.As<INonCardinalRoomExit>();
				named.SetupGet(x => x.Verb).Returns("enter");
				named.SetupGet(x => x.PrimaryKeyword).Returns(keyword);
			}
			_exits[from].Add(exit.Object);
		}

		private IRoom Room(long id)
		{
			if (_rooms.TryGetValue(id, out var existing))
			{
				return existing;
			}
			var room = new Mock<IRoom>();
			room.SetupGet(x => x.Id).Returns(id);
			room.SetupGet(x => x.Gameworld).Returns(_world);
			room.Setup(x => x.Terrain(It.IsAny<IPerceiver>())).Returns(_terrain);
			_rooms.Add(id, room.Object);
			_exits.Add(id, new List<IRoomExit>());
			return room.Object;
		}

		private static IUneditableAll<T> Empty<T>() where T : class, IFrameworkItem
		{
			var collection = new Mock<IUneditableAll<T>>();
			collection.Setup(x => x.GetEnumerator()).Returns(() => Enumerable.Empty<T>().GetEnumerator());
			return collection.Object;
		}
	}
}
