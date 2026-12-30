#nullable enable

using MudSharp.GameItems;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Components;

namespace MudSharp.Commands.Modules;

internal sealed partial class CardCommand
{
	private void NeedFan() => Require(_session.HasFan(_actor, Seat),
		"Lift your hand with cards fan or cards hand first. You need a free grip.");

	private int Position(StringStack input)
	{
		var position = Number(input);
		Require(position <= Hand.Cards.Count, "You do not have a card in that position.");
		return position - 1;
	}

	private static string DescribeCount(int count, ICharacter viewer) =>
		$"{count.ToString("N0", viewer).ColourValue()} {(count == 1 ? "card" : "cards")}";

	private void ListHand()
	{
		NeedFan();
		var output = new StringBuilder();
		output.AppendLine($"Your {Seat.Active.ColourName()} hand holds {DescribeCount(Hand.Cards.Count, _actor)}.");
		var index = 0;
		foreach (var card in Hand.Cards)
		{
			var held = _session.Card(card.Id);
			CardSession.RememberBack(_actor, held);
			output.AppendLine($"  {(++index).ToString("N0", _actor).ColourValue()}. {held.Front}" +
			                  (held.Mark.Length == 0 ? "" : $" — {held.Mark}"));
		}

		if (Table.Game is { Phase: PracticePhase.Choosing } game)
		{
			var score = TableGameEquipment.Score(game.Rules, Hand.Cards.Select(c => _session.Card(c.Id).Face));
			output.AppendLine($"Your score is {score.ToString("N0", _actor).ColourValue()}.");
			output.Append(_session.Status(_actor, true));
		}

		Send(output.ToString());
	}

	private void HandleHand(string action, StringStack input)
	{
		var edit = _session.Edit();
		var hand = edit.Layout.Hand(Seat);
		switch (action)
		{
			case "lay":
				End(input);
				NeedFan();
				_session.Lay(Seat.Number);
				Echo("@ lay|lays a hand of cards face down.");
				return;
			case "fold":
				End(input);
				Require(hand.Cards.Count != 0, "That hand is empty.");
				edit.Layout.Folded.Cards.AddRange(hand.Cards);
				hand.Cards.Clear();
				Commit(edit);
				Echo("@ fold|folds a hand of cards face down.");
				return;
			case "show":
				Show(input);
				return;
			case "arrange":
				NeedFan();
				var from = Position(input);
				var to = Position(input);
				End(input);
				var card = hand.Cards[from];
				hand.Cards.RemoveAt(from);
				hand.Cards.Insert(to, card);
				Commit(edit);
				ListHand();
				return;
		}

		var create = action == "hand" && Match(input, "create");
		var name = !create && input.IsFinished ? Seat.Active : Name(input);
		End(input);
		if (create)
		{
			Require(!Table.Groups.Any(x => x.Owner == Seat.Number && x.Name == name),
				"You already have a hand or pile with that name.");
			edit.Layout.Groups.Add(new CardGroup(Seat.Number, name, true));
		}

		Require(edit.Layout.Groups.Any(x => x.Owner == Seat.Number && x.IsHand && x.Name == name),
			"That is not one of your hands. Use cards hand create <name> to make one.");
		if (name != Seat.Active)
		{
			edit.Layout.Seats[edit.Layout.Seats.IndexOf(Seat)] = Seat with { Active = name };
			Commit(edit);
		}

		if (Hand.Cards.Count == 0)
		{
			Send(Table.Game is null ? $"Your {name.ColourName()} hand is empty. Draw a card or have someone deal to you." :
				"You have no cards in hand. Use game status to see the round.");
			return;
		}

		var holding = _session.HasFan(_actor, Seat);
		Require(_session.Lift(_actor, Seat), $"Your {name} hand is face down. Free a working grip to lift it.");
		if (!holding)
		{
			Echo("@ lift|lifts a fan of playing cards.");
		}

		ListHand();
	}

	private void Show(StringStack input)
	{
		NeedFan();
		Require(Hand.Cards.Count != 0, "That hand is empty.");
		var all = Match(input, "all");
		var cards = all ? Hand.Cards : new List<PlacedCard> { Hand.Cards[Position(input)] };
		var faces = cards.Select(card => _session.Card(card.Id).Front).ListToString();
		if (Match(input, "to"))
		{
			var recipient = Person(input.SafeRemainingArgument, false);
			Require(CanObserve(recipient, _actor, _session.Anchor), "They cannot see what you are showing.");
			recipient.OutputHandler.Send($"{_actor.HowSeen(recipient, true)} privately shows you {faces}.");
			Send($"You privately show {recipient.HowSeen(_actor)} {faces}.");
			return;
		}

		End(input);
		foreach (var witness in _actor.Location.LayerCharacters(_actor.RoomLayer).ToArray())
		{
			if (witness == _actor || !CanObserve(witness, _actor, _session.Anchor))
			{
				continue;
			}

			witness.OutputHandler.Send($"{_actor.HowSeen(witness, true)} shows {faces}.");
		}

		Send($"You show {faces} to those around you.");
	}

	private bool CheckHeld(string action, string text)
	{
		if (int.TryParse(text, out _))
		{
			return false;
		}

		var item = action == "inspect" ? FindLooseItem(text) : _actor.TargetHeldItem(text);
		if (item is null || !_actor.Body.HeldItems.Contains(item) || !_actor.CanManipulateItem(item).Truth)
		{
			return false;
		}

		if (action == "count" && item.GetItemType<IPlayingCardPack>() is { InPlay: false } pack)
		{
			Send($"You count {DescribeCount(pack.CardCount, _actor)} in {item.HowSeen(_actor)}.");
			return true;
		}

		if (action == "inspect" && item.GetItemType<PlayingCardGameItemComponent>()?.Card is { } card)
		{
			Send($"You inspect the {card.Front}. The back shows {card.Reverse}.");
			return true;
		}

		return false;
	}

	private void Examine(string action, StringStack input)
	{
		if (action == "inspect" && int.TryParse(input.PeekSpeech(), out _))
		{
			NeedFan();
			var pos = Position(input);
			End(input);
			var card = _session.Card(Hand.Cards[pos].Id);
			Send($"You inspect the {card.Front}. The back shows {card.Reverse}.");
			return;
		}

		var name = input.IsFinished ? "stock" : input.SafeRemainingArgument.ToLowerInvariant();
		var group = FindPile(Table, name);
		if (group is null && action == "count")
		{
			var other = Person(name);
			group = Table.Hand(Other(other));
			Require(_session.HasFan(other, Other(other)), "They are not holding a visible fan.");
		}

		Require(group is not null, "There is no such pile here.");
		if (action == "count")
		{
			Send($"You count {DescribeCount(group.Cards.Count, _actor)}.");
			Echo("@ take|takes a moment to count the cards.");
			return;
		}

		Require(group.Cards.Count > 0, "That pile is empty.");
		var top = group.Cards[0];
		var visible = _session.Card(top.Id);
		Send(top.Up ? $"The top card is the {visible.Front}." : $"The top card is face down. Its back shows {visible.Reverse}.");
	}
}
