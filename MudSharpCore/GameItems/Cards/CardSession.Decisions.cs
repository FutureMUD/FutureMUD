#nullable enable

using System.Globalization;
using MudSharp.NPC.AI;

namespace MudSharp.GameItems.Cards;

internal sealed partial class CardSession
{
	internal string Quote(PracticeGame game, ICharacter viewer)
	{
		var terms = game.Stake!;
		var keeper = terms.Keeper.ColourName();
		if (terms.Unlicensed is { } claim)
		{
			var person = GamingOperations.Keeper(this, claim);
			keeper = "Unlicensed game".ColourError() + ". " +
				(GameLedger.Identity(viewer) == claim.KeeperId
					? "You are keeping this table. A witness could bring a complaint against you."
					: $"Keeper: {(person is not null && viewer.CanSee(person) ? person.HowSeen(viewer) : "someone you cannot identify")}.");
		}

		string Value(decimal amount) => terms.Money(Anchor.Gameworld, amount).ColourValue();
		var max = terms.Maximum(game);
		var fee = terms.Professional ? $"Includes {Value(terms.Fee)} per guest for the house on completion." : "No house charge.";
		var offer = $"{keeper} · {Value(terms.Unit)} per counter. " +
			$"Ante {Value(game.Rules.Ante * terms.Unit)}. Maximum loss {Value(max)} per player. {fee} " +
			"Odd coins go to tied winners in order from the lead.";
		var ready = terms.Professional ? "game ready house #" : terms.Illicit ? "game ready illicit #" : "game ready #";
		return game.Phase == PracticePhase.Forming
			? $"{offer} Use {(ready + max.ToString("G29", CultureInfo.InvariantCulture)).ColourCommand()} or give the same amount in local coin."
			: $"{offer} Use game winnings to see pending returns.";
	}

	internal bool Confirm(int number, decimal? maximum, bool illicit = false, bool house = false)
	{
		if (!Intact || Table.Game is null || Table.Seats.Any(s => Player(s.Number) is not { } p ||
		        !Available(p) || !p.State.IsAble() || p.Combat is not null || p.Movement is not null))
		{
			return false;
		}

		if (GameVenues.Refusal(this, Table.Game, Table.Game.Stake?.Unit) is not null ||
		    Table.Game.Stake is { Illicit: true } terms && GamingOperations.Refusal(this, Table.Game, terms) is not null)
		{
			return false;
		}

		var edit = Edit();
		var game = edit.Layout.Game!;
		if (game.Phase != PracticePhase.Forming) return false;
		var current = SupervisedPlay.At(edit.Layout, game);
		if (current != game.Handling)
		{
			game.ApplyHandling(edit.Layout, current);
			if (edit.Commit()) Announce(_ => "The handling terms have changed. Review and confirm again.");
			return false;
		}

		if (!game.Ready(number, edit.Layout, edit.Packs, RuntimeClock.UtcNow, maximum, illicit, house,
			    () => ResolveDealers(edit))) return false;
		if (game.Phase == PracticePhase.Choosing) ResolveGlimpses(edit);
		if (!edit.Commit())
		{
			return false;
		}

		Announce(v => $"Seat {number.ToString("N0", v)} is ready." + (game.InProgress
			? $" Everyone antes {game.Rules.Ante.ToString("N0", v)}." + (game.Rules.UsesDice
				? " Lock in your calls." : " The cards are shuffled and dealt face down.")
			: ""));
		return true;
	}

	internal bool Act(int number, PracticeMove move, int total = 0)
	{
		if (!Intact || Table.Game is not { InProgress: true } || Player(number) is not { } person ||
		    !Available(person) || !person.CanManipulateItem(Anchor).Truth || !CanObserve(person, person, Anchor))
		{
			return false;
		}

		var edit = Edit();
		var game = edit.Layout.Game!;
		var now = RuntimeClock.UtcNow;
		var valid = move == PracticeMove.Guess
			? Dice is { } dice && game.Guess(number, total, now, ManagedCast(edit, dice))
			: game.Decide(number, move, edit.Layout, edit.Packs, now);
		if (!valid || !edit.Commit(decision: true))
		{
			return false;
		}

		Announce(v => $"Seat {number.ToString("N0", v)} " + (move switch
		{
			PracticeMove.Guess => "locks in a secret call.",
			PracticeMove.Check => "checks.",
			PracticeMove.Bet => $"bets {game.Rules.Bet.ToString("N0", v)}.",
			PracticeMove.Match => "matches.",
			_ => "folds."
		}));

		if (move == PracticeMove.Guess && game.Roll.Length > 0)
		{
			foreach (var listener in Anchor.Location.LayerCharacters(Anchor.RoomLayer).ToArray())
			{
				if (!Available(listener) && AtTable(listener) && listener.CanHear(Anchor))
				{
					listener.OutputHandler.Send("You hear dice clatter and come to rest.");
				}
			}
		}

		if (GamePlayerAI.Active(person) is { } ai && Opponent() is { } opponent)
		{
			ai.React(person, opponent, move.ToString().ToLowerInvariant());
		}

		return true;
	}
}
