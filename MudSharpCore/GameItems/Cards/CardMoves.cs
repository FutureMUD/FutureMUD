#nullable enable

namespace MudSharp.GameItems.Cards;

/// <summary>Rule-free operations. Callers authorise the groups first and only publish a validated new layout.</summary>
internal static class CardMoves
{
	internal static bool Deal(CardGroup pile, IReadOnlyList<CardGroup> hands, int count)
	{
		if (pile.IsHand || count < 1 || hands.Count == 0 || count > pile.Cards.Count / hands.Count ||
		    hands.Any(x => !x.IsHand) || hands.Distinct().Count() != hands.Count)
		{
			return false;
		}

		var index = 0;
		for (var round = 0; round < count; round++)
		{
			foreach (var hand in hands)
			{
				hand.Cards.Add(new PlacedCard(pile.Cards[index++].Id));
			}
		}

		pile.Cards.RemoveRange(0, index);
		return true;
	}

	internal static bool MoveTop(CardGroup source, CardGroup destination, int count)
	{
		if (source == destination || source.IsHand || destination.IsHand || count <= 0 || count > source.Cards.Count)
		{
			return false;
		}

		destination.Cards.InsertRange(0, source.Cards.GetRange(0, count));
		source.Cards.RemoveRange(0, count);
		return true;
	}

	internal static bool Cut(CardGroup group, int count)
	{
		if (count <= 0 || count >= group.Cards.Count)
		{
			return false;
		}

		group.Cards.AddRange(group.Cards.GetRange(0, count));
		group.Cards.RemoveRange(0, count);
		return true;
	}

	internal static void Shuffle(CardGroup group)
	{
		var shuffled = group.Cards.OldShuffle().Select(c => new PlacedCard(c.Id)).ToArray();
		group.Cards.Clear();
		group.Cards.AddRange(shuffled);
	}

	internal static bool Pass(CardGroup hand, int index, CardGroup destination, bool up)
	{
		if (!hand.IsHand || hand == destination || index < 0 || index >= hand.Cards.Count)
		{
			return false;
		}

		var card = hand.Cards[index];
		hand.Cards.RemoveAt(index);
		destination.Cards.Insert(destination.IsHand ? destination.Cards.Count : 0,
			new PlacedCard(card.Id, up && !destination.IsHand));
		return true;
	}

	internal static bool Random(CardGroup hand, CardGroup destination, int count)
	{
		if (hand == destination || !hand.IsHand || count < 1 || count > hand.Cards.Count)
		{
			return false;
		}

		// Sample identities without replacement, even if the cards have identical artwork.
		foreach (var card in hand.Cards.OldShuffle().Take(count))
		{
			Pass(hand, hand.Cards.IndexOf(card), destination, false);
		}

		return true;
	}

	internal static bool Swap(CardGroup a, CardGroup b)
	{
		if (a == b || !a.IsHand || !b.IsHand)
		{
			return false;
		}

		var previous = a.Cards.ToArray();
		a.Cards.Clear();
		a.Cards.AddRange(b.Cards);
		b.Cards.Clear();
		b.Cards.AddRange(previous);
		return true;
	}

	/// <summary>Replace a physical card in place, keeping its packing destination. A null input extracts it.</summary>
	internal static PlayingCard? Extract(CardPackState account, CardGroup hand, int index, PlayingCard? incoming)
	{
		if (!hand.IsHand || index < 0 || index >= hand.Cards.Count)
		{
			return null;
		}

		var slot = account.Cards.FindIndex(c => c.Id == hand.Cards[index].Id);
		if (slot < 0 || incoming is not null && account.Cards.Any(c => c.Id == incoming.Id))
		{
			return null;
		}

		var outgoing = account.Cards[slot];
		if (incoming is null)
		{
			account.Cards.RemoveAt(slot);
			hand.Cards.RemoveAt(index);
		}
		else
		{
			account.Cards[slot] = incoming;
			hand.Cards[index] = new PlacedCard(incoming.Id);
		}

		return outgoing;
	}

	internal static bool Insert(CardPackState account, CardGroup? group, PlayingCard card)
	{
		if (account.Cards.Any(c => c.Id == card.Id) || account.Reservation.HasValue != (group is not null))
		{
			return false;
		}

		account.Cards.Add(card);
		group?.Cards.Add(new PlacedCard(card.Id));
		return true;
	}
}
