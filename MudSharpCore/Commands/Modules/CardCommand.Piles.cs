#nullable enable

using MudSharp.GameItems.Cards;

namespace MudSharp.Commands.Modules;

internal sealed partial class CardCommand
{
	private CardGroup? FindPile(CardTable layout, string name)
	{
		var split = name.IndexOf('.');
		if (split < 0)
		{
			return layout.Groups.Find(x => x.Owner == 0 && x.Name == name);
		}

		var qualifier = name[..split];
		var label = name[(split + 1)..];
		var owner = qualifier == "my" ? Seat.Number : int.TryParse(qualifier, out var n) ? n : -1;
		return layout.Groups.Find(x => !x.IsHand && x.Owner == owner && x.Name == label);
	}

	private CardGroup Pile(CardTable layout, string name, bool controlled)
	{
		var pile = FindPile(layout, name);
		Require(pile is not null, "No such pile. Use its name from cards table, including a seat number for personal piles.");
		Require(pile.Owner == Seat.Number || pile.Owner == 0 && (!controlled || Dealer),
			"You do not control that pile.");
		return pile;
	}

	private void Piles(string action, StringStack input)
	{
		var edit = _session.Edit();
		var layout = edit.Layout;
		if (action == "pile")
		{
			Require(Match(input, "create"), "Use cards pile create <name> [personal].");
			var name = Name(input);
			var personal = Match(input, "personal");
			End(input);
			Require(Dealer || personal, "Only the dealer can create common piles. Use personal to create your own.");
			var owner = personal ? Seat.Number : 0;
			Require(layout.Groups.All(x => x.Name != name || x.Owner != owner), "That name is already in use.");
			layout.Groups.Add(new CardGroup(owner, name));
			Commit(edit);
			Echo($"@ set|sets aside a place for a pile called {name}.");
			return;
		}

		if (action == "move")
		{
			Require(Match(input, "top"), "Use cards move top <number> from <pile> to <pile>.");
			var count = Number(input);
			Require(Match(input, "from"), "Specify the source with from.");
			var from = Pile(layout, Word(input), true);
			Require(Match(input, "to"), "Specify the destination with to.");
			var to = Pile(layout, Word(input), true);
			End(input);
			Require(CardMoves.MoveTop(from, to, count), "Choose different piles and a quantity available in the first pile.");
			Commit(edit);
			Echo($"@ transfer|transfers cards from {from.Description} to {to.Description}.");
			return;
		}

		if (action == "combine")
		{
			var first = Pile(layout, Word(input), true);
			var second = Pile(layout, Word(input), true);
			Require(first != second && Match(input, "into"), "Use cards combine <pile> <other pile> into <new name>.");
			var name = Name(input);
			End(input);
			var owner = first.Owner == Seat.Number && second.Owner == Seat.Number ? Seat.Number : 0;
			Require(layout.Groups.All(g => g.Owner != owner || g.Name != name), "Choose a new pile name.");
			var combined = new CardGroup(owner, name);
			combined.Cards.AddRange(first.Cards);
			combined.Cards.AddRange(second.Cards);
			first.Cards.Clear();
			second.Cards.Clear();
			layout.Groups.Add(combined);
			Commit(edit);
			Echo($"@ combine|combines {first.Description} and {second.Description} into {combined.Description}.");
			return;
		}

		var pile = Pile(layout, input.IsFinished ? "stock" : Word(input), true);
		Require(pile.Cards.Count > 0, "That pile is empty.");
		string movement;
		switch (action)
		{
			case "cut":
				Require(CardMoves.Cut(pile, Number(input)), "Leave at least one card on either side of the cut.");
				movement = "cut|cuts";
				break;
			case "shuffle":
				CardMoves.Shuffle(pile);
				movement = "shuffle|shuffles";
				break;
			case "turn":
				pile.Cards[0] = pile.Cards[0] with { Up = !pile.Cards[0].Up };
				movement = "turn|turns over the top card of";
				break;
			case "flip":
				pile.Cards.Reverse();
				for (var i = 0; i < pile.Cards.Count; i++)
				{
					pile.Cards[i] = pile.Cards[i] with { Up = !pile.Cards[i].Up };
				}

				movement = "turn|turns over the whole of";
				break;
			default:
				pile.Cards.Reverse();
				movement = "reverse|reverses the order of";
				break;
		}

		End(input);
		Commit(edit);
		Echo($"@ {movement} {pile.Description}.");
		RevealTop(pile);
	}

	private void RevealTop(CardGroup pile)
	{
		if (pile.Cards.Count > 0 && pile.Cards[0].Up)
		{
			var face = _session.Card(pile.Cards[0].Id).Front;
			foreach (var observer in _actor.Location.LayerCharacters(_actor.RoomLayer).ToArray())
			{
				if (CanObserve(observer, _actor, _session.Anchor))
				{
					observer.OutputHandler.Send($"The {face} lies face up on {pile.Label}.");
				}
			}
		}
	}

	private void Deal(bool drawing, StringStack input)
	{
		var count = drawing && (input.IsFinished || input.PeekSpeech().EqualTo("from")) ? 1 : Number(input);
		var edit = _session.Edit();
		var layout = edit.Layout;
		List<CardSeat> seats;
		if (drawing)
		{
			seats = [Seat];
		}
		else if (Match(input, "each"))
		{
			seats = layout.Seats;
		}
		else
		{
			Require(Match(input, "to"), "Deal to each seat or to a particular player.");
			seats = [Other(Person(input.PopSpeech()))];
		}

		var name = Match(input, "from") ? Word(input) : "stock";
		End(input);
		var from = Pile(layout, name, !drawing);
		Require(from.Name != "folded" || from.Owner != 0, "Gather folded cards before using them again.");
		Require(seats.All(s => _session.Player(s.Number) is { } target && _session.Available(target)),
			"One of the seats is reserved for a disconnected player. Wait for them or deal individually.");
		var hands = seats.Select(layout.Hand).ToList();
		Require(CardMoves.Deal(from, hands, count), "There are not enough cards to complete that deal.");
		Commit(edit);
		Echo(drawing ? $"@ draw|draws from {from.Description}." : $"@ deal|deals cards from {from.Description}.");
		for (var i = 0; i < seats.Count; i++)
		{
			var recipient = _session.Player(seats[i].Number);
			if (recipient is null)
			{
				continue;
			}

			recipient.OutputHandler.Send($"You receive {DescribeCount(count, recipient)} in your {seats[i].Active} hand. " +
				$"Use {"cards hand".ColourCommand()} to look.");
			ResolveGlimpses(recipient, seats[i], hands[i].Cards[^count].Id);
		}
	}
}
