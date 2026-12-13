#nullable enable

using System.Collections.Generic;
using System.Linq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;

namespace MudSharp.Commands.Modules;

internal partial class RoomBuilderModule
{
	private static void RoomExitMapSpan(ICharacter actor, StringStack input)
	{
		const string syntax = "room exit mapspan <exit id|direction> [suggest|clear|<extra columns> <extra rows>]";
		if (input.IsFinished)
		{
			actor.Send($"Use {syntax.ColourCommand()}.");
			return;
		}

		var exit = GetRoomExitForBuilderInput(actor.Location.ExitsFor(actor, true), input, actor);
		if (exit is null || exit.Exit.Id <= 0 || exit.Exit is ITransientExit ||
		    !default(StaffMapSpan).IsValidFor(exit.OutboundDirection))
		{
			actor.Send("Choose a permanent horizontal compass exit in this room.".ColourError());
			return;
		}

		var owner = StaffMapSpanEffect.OwnerFor(exit);
		var exitId = exit.Exit.Id;
		var current = StaffMapSpanEffect.SpanFor(exit);
		if (input.IsFinished)
		{
			actor.Send($"Exit #{exitId.ToString(actor)} uses {current.ExtraColumns.ToString(actor)} extra map columns and {current.ExtraRows.ToString(actor)} extra map rows.");
			return;
		}

		var option = input.PopSpeech();
		var suggest = option.EqualTo("suggest") && input.IsFinished;
		var span = default(StaffMapSpan);
		if (!(option.EqualTo("clear") && input.IsFinished) && !suggest)
		{
			if (!int.TryParse(option, out var columns) || !int.TryParse(input.PopSpeech(), out var rows) || !input.IsFinished)
			{
				actor.Send($"Use {syntax.ColourCommand()}.");
				return;
			}
			span = new StaffMapSpan(columns, rows);
			if (!span.IsValidFor(exit.OutboundDirection))
			{
				actor.Send($"Use zero to {StaffMapSpan.MaximumExtra.ToString(actor)} extra squares along the exit's compass axes.".ColourError());
				return;
			}
		}

		if ((suggest || span.IsStretched) && !IsStaffMapBridge(actor, exit))
		{
			actor.Send("This exit has another compass route between its ends in the selected overlays. A stretch here would change the geometry of a loop.".ColourError());
			return;
		}

		if (suggest)
		{
			SuggestStaffMapSpan(actor, exit, current);
			return;
		}

		owner.RemoveAllEffects<StaffMapSpanEffect>(effect => effect.ExitId == exitId);
		if (span.IsStretched)
		{
			owner.AddEffect(new StaffMapSpanEffect(owner, exitId, span));
		}
		actor.Send(span.IsStretched
			? $"Exit #{exitId.ToString(actor)} will use {span.ExtraColumns.ToString(actor)} extra map columns and {span.ExtraRows.ToString(actor)} extra map rows."
			: $"Exit #{exitId.ToString(actor)} will use standard map spacing.");
	}

	private static bool IsStaffMapBridge(ICharacter actor, IRoomExit chosen)
	{
		// A one-way exit still constrains the positions at both ends. Include each current overlay's outgoing sides.
		var neighbours = new Dictionary<long, HashSet<long>>();
		var overlays = from room in actor.Gameworld.Rooms
			let overlay = room.GetOverlayFor(actor)
			where overlay is not null
			select (room, overlay);
		foreach (var (exitId, room1, room2) in actor.Gameworld.ExitManager.GetStaffMapCompassConnections(overlays))
		{
			if (exitId == chosen.Exit.Id)
			{
				continue;
			}
			AddNeighbour(room1, room2);
			AddNeighbour(room2, room1);
		}

		var visited = new HashSet<long> { chosen.Origin.Id };
		var pending = new Queue<long>();
		pending.Enqueue(chosen.Origin.Id);
		while (pending.TryDequeue(out var room))
		{
			if (room == chosen.Destination.Id)
			{
				return false;
			}
			if (!neighbours.TryGetValue(room, out var connected))
			{
				continue;
			}
			foreach (var next in connected)
			{
				if (visited.Add(next))
				{
					pending.Enqueue(next);
				}
			}
		}
		return true;

		void AddNeighbour(long from, long to)
		{
			if (!neighbours.TryGetValue(from, out var connected))
			{
				connected = new HashSet<long>();
				neighbours.Add(from, connected);
			}
			connected.Add(to);
		}
	}

	private static void SuggestStaffMapSpan(ICharacter actor, IRoomExit chosen, StaffMapSpan current)
	{
		var width = StaffRoomMap.WidthForLineLength(actor.LineFormatLength);
		var baseline = Build(current);
		var originalConflicts = baseline.Conflicts.Select(conflict => (conflict.Exit.Origin.Id, conflict.Exit.Exit.Id)).ToHashSet();
		var originalRooms = (from row in Enumerable.Range(0, width)
			from column in Enumerable.Range(0, width)
			let room = baseline.RoomAt(column, row)
			where room is not null
			select room.Id).ToArray();
		StaffMapSpan[] trials = [new(1, 0), new(0, 1), new(1, 1)];
		foreach (var trial in trials.Where(span => span.IsValidFor(chosen.OutboundDirection) && span != current))
		{
			var preview = Build(trial);
			if (originalRooms.Any(id => !preview.IncludesRoom(id)) || preview.Conflicts.Count >= baseline.Conflicts.Count || preview.Conflicts.Any(conflict =>
				    !originalConflicts.Contains((conflict.Exit.Origin.Id, conflict.Exit.Exit.Id))))
			{
				continue;
			}
			var command = $"room exit mapspan {chosen.Exit.Id} {trial.ExtraColumns} {trial.ExtraRows}";
			actor.Send($"Try {command.ColourCommand()} to reduce the conflicts in this view from {baseline.Conflicts.Count.ToString(actor)} to {preview.Conflicts.Count.ToString(actor)}. Use {"map".ColourCommand()} to check the resulting view.");
			return;
		}
		actor.Send("A one-square stretch along this exit's axes does not improve the conflicts in your current map view.");

		StaffRoomMap Build(StaffMapSpan span) => StaffRoomMap.Build(actor.Location, width,
			room => room.ExitsFor(actor, true), exit => exit.Exit.Id == chosen.Exit.Id ? span : StaffMapSpanEffect.SpanFor(exit));
	}
}
