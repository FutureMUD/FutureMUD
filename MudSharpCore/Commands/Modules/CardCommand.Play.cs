#nullable enable

using MudSharp.GameItems.Cards;

namespace MudSharp.Commands.Modules;

internal sealed partial class CardCommand
{
	private void Play(string action, StringStack input)
	{
		if (action is "take" or "swap")
		{
			Exchange(action, input);
			return;
		}

		NeedFan();
		var edit = _session.Edit();
		var hand = edit.Layout.Hand(Seat);
		var random = action == "discard" && Match(input, "random");
		var position = random ? -1 : Position(input);
		if (action == "pass")
		{
			Require(Match(input, "to"), "Use cards pass <position> to <player>.");
			var player = Person(input.SafeRemainingArgument);
			var destination = edit.Layout.Hand(Other(player));
			Require(CardMoves.Pass(hand, position, destination, false), "You cannot pass that card.");
			Commit(edit);
			Echo("@ pass|passes a card face down to $0.", player);
			player.OutputHandler.Send("You receive a card in your table hand.");
			return;
		}

		var count = random && !input.IsFinished && !input.PeekSpeech().EqualTo("to") ? Number(input) : 1;
		var up = action == "play";
		if (Match(input, "down"))
		{
			up = false;
		}
		else if (!random && Match(input, "up"))
		{
			up = true;
		}

		var name = Match(input, "to") ? Word(input) : action == "play" ? "centre" : "waste";
		End(input);
		var pile = Pile(edit.Layout, name, false);
		Require(Dealer || pile.Owner == Seat.Number || !Table.Packs.Any(p => p.Stock == pile.Name),
			"Only the dealer can play onto a common stock.");
		Require(random ? CardMoves.Random(hand, pile, count) : CardMoves.Pass(hand, position, pile, up),
			"You do not have enough cards for that.");
		Commit(edit);
		Echo(action == "play" ? $"@ play|plays a card onto {pile.Description}." : $"@ discard|discards to {pile.Description}.");
		RevealTop(pile);
	}

	private void Exchange(string action, StringStack input)
	{
		var swap = action == "swap";
		Require(swap ? Match(input, "hands") && Match(input, "with") : Match(input, "random") && Match(input, "from"),
			swap ? "Use cards swap hands with <player>." : "Use cards take random from <player>.");
		var other = Person(input.SafeRemainingArgument);
		var responder = Other(other);
		void Ready()
		{
			if (Hand.Cards.Count > 0)
			{
				NeedFan();
			}

			Require(Table.Hand(responder).Cards.Count == 0 || _session.HasFan(other, responder),
				"They need to lift their hand first.");
		}

		Ready();
		Require(!swap || Hand.Cards.Count > 0 || Table.Hand(responder).Cards.Count > 0, "Both hands are empty.");
		Require(swap || Table.Hand(responder).Cards.Count > 0, "There are no cards to draw from.");
		Offer(other, swap ? "exchange your active hands" : "allow one random card to be taken from your hand", () =>
		{
			Ready();
			var edit = _session.Edit();
			var sender = edit.Layout.Hand(responder);
			var receiver = edit.Layout.Hand(Seat);
			Require(swap ? CardMoves.Swap(sender, receiver) : CardMoves.Random(sender, receiver, 1),
				"The hands can no longer be exchanged.");
			Commit(edit);
			Echo(swap ? "@ swap|swaps hands with $0." : "@ draw|draws one card at random from $0's fan.", other);
		});
	}
}
