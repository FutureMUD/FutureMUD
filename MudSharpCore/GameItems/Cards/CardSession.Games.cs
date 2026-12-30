#nullable enable

using MudSharp.Planes;
using MudSharp.RPG.Checks;

namespace MudSharp.GameItems.Cards;

internal sealed partial class CardSession
{
	// Spectating is a local subscription, never a seat, a hand or a durable claim.
	private readonly HashSet<(long Actor, long Body)> _watchers = [];

	internal static bool CanObserve(ICharacter observer, ICharacter player, IGameItem anchor) =>
		observer.State.IsAble() && observer.ColocatedWith(player) && observer.ColocatedWith(anchor) &&
		observer.CanSee(player) && observer.CanSee(anchor) && observer.IlluminationSightDifficulty() != Difficulty.Impossible &&
		observer.CanInteractPlanar(anchor, PlanarInteractionKind.Inventory);

	internal void Spectate(ICharacter viewer, bool watching)
	{
		if (watching)
		{
			_watchers.Add((viewer.InstanceId, viewer.Body.Id));
		}
		else
		{
			_watchers.Remove((viewer.InstanceId, viewer.Body.Id));
		}
	}

	internal bool PrivateView(ICharacter viewer) => Table.ByInvitation && Table.Game is not null && !Available(viewer);

	internal void ShowOffer()
	{
		if (!Intact || Table.Game is not { Stake: not null } game || Player(Table.Dealer) is not { } keeper) return;

		foreach (var viewer in Anchor.Location.LayerCharacters(Anchor.RoomLayer).ToArray())
		{
			if (!Available(viewer) && AtTable(viewer) && CanObserve(viewer, keeper, Anchor))
			{
				viewer.OutputHandler.Send($"{keeper.HowSeen(viewer, true)} sets out the proposed stakes for {game.Rules.Title.ColourName()}. No money changes hands yet.");
			}
		}
	}

	internal string Status(ICharacter viewer, bool promptOnly = false)
	{
		var game = Table.Game!;
		if (PrivateView(viewer))
		{
			return $"{game.Rules.Title.ColourName()} with {Anchor.HowSeen(viewer)} is by invitation. " +
			       "The players keep the terms and their decisions to themselves.";
		}

		var ownSeat = Available(viewer) ? Seat(viewer) : null;
		var mine = ownSeat?.Number;
		string Name(int number)
		{
			var seat = Table.Seats.Find(x => x.Number == number);
			if (seat is null)
			{
				return "departed";
			}

			var player = Player(number);
			var name = number == mine ? "you" :
				player is not null && viewer.CanSee(player) ? player.HowSeen(viewer) : "an occupied place";
			return name + (number == Table.Dealer ? " (dealer)" : "") +
			       (seat.ReservedUntil.HasValue ? " (reserved)" : "");
		}

		var output = new StringBuilder();
		if (!promptOnly)
		{
			output.AppendLine($"{game.Rules.Title.ColourName()} {(game.Stake is null ? "practice" : "for stakes")} with {Anchor.HowSeen(viewer)} " +
			                  $"(#{game.Definition.ToString("0", viewer)}r{game.Revision.ToString("0", viewer)})" +
			                  (Table.ByInvitation ? " by invitation" : ""));
			output.AppendLine(TableGameText.Report(game, mine, Name, id => Card(id).Front, viewer));
		}

		if (game.Phase == PracticePhase.Forming || !promptOnly)
		{
			output.AppendLine(SupervisedPlay.Describe(game.Handling, game.Rules.UsesDice));
			if (game.Demonstration) output.AppendLine("Voluntary demonstration for counters only. No lesson credit.");
			if (game.Caster > 0) output.AppendLine($"Seat {game.Caster.ToString("N0", viewer)} takes the cup.");
			if (game.Handler > 0) output.AppendLine($"Seat {game.Handler.ToString("N0", viewer)} handles the cards." +
				(game.CutBy > 0 ? " Another player has cut." :
					mine is { } seat && game.CanCut(seat) ? " Use game cut before confirming." : ""));
		}

		if (mine is { } number) output.Append(PrivateHandling(viewer, game, number, promptOnly));

		if (game.Stake is not null && (game.Phase == PracticePhase.Forming || !promptOnly))
		{
			output.AppendLine(Quote(game, viewer));
		}

		if (game.Deadline is { } deadline)
		{
			var remaining = Math.Max(0, Math.Ceiling((deadline - RuntimeClock.UtcNow).TotalSeconds));
			output.AppendLine(Table.Seats.Any(s => s.ReservedUntil.HasValue && game.Awaiting(s.Number))
				? "Waiting for a disconnected player."
				: $"Time left {remaining.ToString("N0", viewer)} {(remaining == 1 ? "second" : "seconds")}.");
		}

		var watching = _watchers.Contains((viewer.InstanceId, viewer.Body.Id));
		if (mine.HasValue || watching || game.Phase != PracticePhase.Finished)
		{
			output.Append(TableGameText.Actions(game, mine, mine == Table.Dealer, Table.ByInvitation, viewer,
				watching, ownSeat is not null && HasFan(viewer, ownSeat),
				Table.Seats.Any(s => s.Number != Table.Dealer && Player(s.Number) is { IsPlayerCharacter: false })));
		}

		return output.ToString().TrimEnd();
	}

	internal void Announce(Func<ICharacter, string> action)
	{
		if (!Current || Table.Game is not { } game)
		{
			return;
		}

		foreach (var viewer in Anchor.Location.LayerCharacters(Anchor.RoomLayer).ToArray())
		{
			if ((!Available(viewer) && !_watchers.Contains((viewer.InstanceId, viewer.Body.Id))) ||
			    !AtTable(viewer) || !CanObserve(viewer, viewer, Anchor))
			{
				continue;
			}

			if (PrivateView(viewer))
			{
				if (game.Phase == PracticePhase.Finished)
				{
					viewer.OutputHandler.Send($"The players finish a round of {game.Rules.Title.ColourName()}.");
				}
				continue;
			}

			var message = $"{game.Rules.Title.ColourName()} - {action(viewer)}";
			if (game.Phase == PracticePhase.Finished)
			{
				message += "\n" + Status(viewer);
			}
			else
			{
				if (game.Turn is { } seat)
				{
					message += $" Seat {seat.ToString("N0", viewer).ColourValue()} to act.";
				}

				if (Available(viewer))
				{
					message += "\n" + Status(viewer, true);
				}
			}

			viewer.OutputHandler.Send(message);
		}
	}

	internal void PruneWatchers()
	{
		if (_watchers.Count == 0)
		{
			return;
		}

		if (Table.Game is null)
		{
			_watchers.Clear();
			return;
		}

		_watchers.IntersectWith(Anchor.Location.LayerCharacters(Anchor.RoomLayer)
			.Where(p => AtTable(p) && Connected(p))
			.Select(p => (p.InstanceId, p.Body.Id)));
	}
}
