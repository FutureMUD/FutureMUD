#nullable enable

using System;
using System.Collections.Generic;
using System.Text;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;

namespace MudSharp.Framework;

/// <summary>Draws map-only stretched exits into the existing room map grid.</summary>
internal static class StaffMapBridgeRenderer
{
	private sealed class GridLine
	{
		public List<string> Prefixes { get; } = new();
		public List<char> Cells { get; } = new();
		public string Ending { get; set; } = "";
	}

	public static (string Grid, IReadOnlyList<IRoomExit> Continuations, bool HasDrawn) Draw(string grid,
		StaffRoomMap map, bool unicode, Func<IRoomExit, char> doorMarker)
	{
		if (map.Bridges.Count == 0)
		{
			return (grid, Array.Empty<IRoomExit>(), false);
		}

		var lines = Parse(grid);
		var continuations = new List<IRoomExit>();
		var occupied = new HashSet<(int X, int Y)>();
		var drawn = false;
		var h = unicode ? '─' : '-';
		var v = unicode ? '│' : '|';
		var neSw = unicode ? '╱' : '/';
		var nwSe = unicode ? '╲' : '\\';
		var expectedWidth = map.Width * 10 + 10;

		foreach (var bridge in map.Bridges)
		{
			var route = Route(bridge);
			var diagonal = bridge.From.X != bridge.To.X && bridge.From.Y != bridge.To.Y;
			var oneWay = bridge.ReturnExit is null;
			var inset = (X: route[0].X - Math.Sign(bridge.To.X - bridge.From.X),
				Y: route[0].Y - Math.Sign(bridge.To.Y - bridge.From.Y));
			if (map.RoomAt(bridge.To.X, bridge.To.Y)?.Id != bridge.Exit.Destination.Id ||
				!RouteIsClear(route, bridge, map, lines, expectedWidth, occupied) ||
				oneWay && diagonal && (!HasCell(inset.X, inset.Y, lines, expectedWidth) ||
					occupied.Contains(inset) || lines[inset.Y].Cells[inset.X] != ' '))
			{
				continuations.Add(bridge.Exit);
				if (bridge.ReturnExit is not null)
				{
					continuations.Add(bridge.ReturnExit);
				}
				continue;
			}

			if (oneWay && diagonal)
			{
				lines[inset.Y].Cells[inset.X] = Segment(bridge.From, bridge.To, h, v, neSw, nwSe);
				occupied.Add(inset);
			}

			var marker = doorMarker(bridge.Exit);
			var badgeIndex = marker == ' ' ? -1 : route.Count / 2;
			var arrowIndex = oneWay && !diagonal ? route.Count - 1 : -1;
			for (var i = 0; i < route.Count; i++)
			{
				var (x, y) = route[i];
				var line = lines[y];
				if (i == badgeIndex)
				{
					line.Cells[x] = marker;
					line.Prefixes[x] += Telnet.RESETALL + (marker == 'L' ? Telnet.Red : Telnet.Yellow).Colour;
					line.Prefixes[x + 1] = Telnet.RESETALL + Telnet.BoldWhite.Colour + line.Prefixes[x + 1];
				}
				else
				{
					line.Cells[x] = i == arrowIndex ? Arrow(route[^2], route[^1], unicode)
						: diagonal && (i == 0 || i == route.Count - 1) ? Segment(bridge.From, bridge.To, h, v, neSw, nwSe)
						: Segment(route[Math.Max(0, i - 1)], route[Math.Min(route.Count - 1, i + 1)], h, v, neSw, nwSe);
				}
				occupied.Add((x, y));
			}
			drawn = true;
		}

		return (drawn ? Serialize(lines) : grid, continuations, drawn);
	}

	private static List<(int X, int Y)> Route(StaffRoomMapBridge bridge)
	{
		var route = new List<(int X, int Y)>();
		var stepX = Math.Sign(bridge.To.X - bridge.From.X);
		var stepY = Math.Sign(bridge.To.Y - bridge.From.Y);
		var x0 = bridge.From.X * 10 + 5 + stepX * 5;
		var y0 = bridge.From.Y * 4 + 2 + stepY * 2;
		var x1 = bridge.To.X * 10 + 5 - stepX * 5;
		var y1 = bridge.To.Y * 4 + 2 - stepY * 2;
		var adx = Math.Abs(x1 - x0);
		var ady = -Math.Abs(y1 - y0);
		var err = adx + ady;
		while (true)
		{
			route.Add((x0, y0));
			if (x0 == x1 && y0 == y1)
			{
				return route;
			}
			var e2 = 2 * err;
			if (e2 >= ady)
			{
				err += ady;
				x0 += stepX;
			}
			if (e2 <= adx)
			{
				err += adx;
				y0 += stepY;
			}
		}
	}

	private static bool RouteIsClear(List<(int X, int Y)> route, StaffRoomMapBridge bridge, StaffRoomMap map,
		List<GridLine> lines, int expectedWidth, HashSet<(int X, int Y)> occupied)
	{
		foreach (var (x, y) in route)
		{
			if (!HasCell(x, y, lines, expectedWidth) || occupied.Contains((x, y)))
			{
				return false;
			}
			var c = lines[y].Cells[x];
			if (c is not (' ' or '+' or '╔' or '╗' or '╚' or '╝' or '╩' or '╦' or '╠' or '╣' or '╬' or '═' or '-' or '║' or '|'))
			{
				return false;
			}
			for (var column = Math.Max(0, x - 1) / 10; column <= x / 10; column++)
			{
				for (var row = Math.Max(0, y - 1) / 4; row <= y / 4; row++)
				{
					var room = map.RoomAt(column, row);
					if (room is not null && room.Id != bridge.Exit.Origin.Id && room.Id != bridge.Exit.Destination.Id)
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	private static bool HasCell(int x, int y, List<GridLine> lines, int expectedWidth) =>
		y >= 0 && y < lines.Count && x >= 0 && x < expectedWidth && lines[y].Cells.Count == expectedWidth;

	private static char Segment((int X, int Y) a, (int X, int Y) b, char h, char v, char neSw, char nwSe)
	{
		var dx = b.X - a.X; var dy = b.Y - a.Y;
		if (dy == 0) return h;
		if (dx == 0) return v;
		return Math.Sign(dx) == Math.Sign(dy) ? nwSe : neSw;
	}

	private static char Arrow((int X, int Y) from, (int X, int Y) to, bool unicode)
	{
		var dx = to.X - from.X; var dy = to.Y - from.Y;
		if (Math.Abs(dx) >= Math.Abs(dy)) return unicode ? dx >= 0 ? '→' : '←' : dx >= 0 ? '>' : '<';
		return unicode ? dy >= 0 ? '↓' : '↑' : dy >= 0 ? 'v' : '^';
	}

	private static List<GridLine> Parse(string grid)
	{
		var result = new List<GridLine>();
		var line = new GridLine();
		for (var i = 0; i < grid.Length; i++)
		{
			if (grid[i] is '\r' or '\n')
			{
				if (grid[i] == '\r' && i + 1 < grid.Length && grid[i + 1] == '\n')
				{
					line.Ending = "\r\n";
					i++;
				}
				else
				{
					line.Ending = grid[i].ToString();
				}
				result.Add(line);
				line = new GridLine();
				continue;
			}
			if (grid[i] == '\u001b' && i + 1 < grid.Length && grid[i + 1] == '[')
			{
				var j = i + 2;
				while (j < grid.Length && (grid[j] < '@' || grid[j] > '~')) j++;
				if (j < grid.Length) j++;
				if (line.Prefixes.Count == line.Cells.Count) line.Prefixes.Add("");
				line.Prefixes[^1] += grid.Substring(i, j - i); i = j - 1;
				continue;
			}
			if (grid[i] == Telnet.NoWordWrapChar)
			{
				if (line.Prefixes.Count == line.Cells.Count) line.Prefixes.Add("");
				line.Prefixes[^1] += grid[i];
				continue;
			}
			if (line.Prefixes.Count == line.Cells.Count) line.Prefixes.Add("");
			line.Cells.Add(grid[i]);
		}
		if (line.Cells.Count > 0 || line.Prefixes.Count > 0) result.Add(line);
		return result;
	}

	private static string Serialize(List<GridLine> lines)
	{
		var sb = new StringBuilder();
		foreach (var line in lines)
		{
			for (var i = 0; i < line.Cells.Count; i++) sb.Append(line.Prefixes[i]).Append(line.Cells[i]);
			if (line.Prefixes.Count > line.Cells.Count)
			{
				sb.Append(line.Prefixes[^1]);
			}
			sb.Append(line.Ending);
		}
		return sb.ToString();
	}
}
