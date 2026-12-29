#nullable enable

using MudSharp.GameItems;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Components;

namespace MudSharp.Commands.Modules;

internal sealed partial class CardCommand
{
	private IGameItem? FindLooseItem(string text)
	{
		// Match a private face only among visible loose cards in the holder's own hands.
		// The fan and other people's cards must never answer a query for a particular rank.
		var held = _actor.Body.HeldItems
			.Where(i => i.GetItemType<PlayingCardGameItemComponent>()?.Card is not null && _actor.CanSee(i))
			.ToList();
		var byKeyword = held.GetFromItemListByKeyword(text, _actor);
		if (byKeyword is not null)
		{
			return byKeyword;
		}

		var matches = held.Where(i =>
		{
			var face = i.GetItemType<PlayingCardGameItemComponent>().Card!.Face;
			return face.Rank.EqualTo(text) || face.Name.EqualTo(text);
		}).ToList();
		Require(matches.Count <= 1, "You hold more than one such card. Choose 1.card or 2.card.");
		return matches.FirstOrDefault();
	}

	private PlayingCardGameItemComponent Loose(string text)
	{
		var item = FindLooseItem(text);
		Require(item is not null && _actor.CanManipulateItem(item).Truth && item.InInventoryOf == _actor.Body &&
		        item.Permits(ItemInteractionRestriction.Drop), "Hold a loose playing card in a working hand first.");
		return item.GetItemType<PlayingCardGameItemComponent>();
	}

	private bool StillHeld(PlayingCardGameItemComponent item, PlayingCard card) =>
		!item.Parent.Deleted && item.Card == card && item.Parent.InInventoryOf == _actor.Body &&
		_actor.Body.HeldItems.Contains(item.Parent) && _actor.CanManipulateItem(item.Parent).Truth &&
		item.Parent.Permits(ItemInteractionRestriction.Drop);

	private PackLink ReceivingPack(string name)
	{
		if (name.Length == 0)
		{
			Require(Table.Packs.Count == 1, "Specify the receiving pack with to <stock name>.");
			return Table.Packs[0];
		}

		var link = Table.Packs.Find(p => p.Stock == name);
		if (link is null)
		{
			var selected = _actor.TargetLocalItem(name);
			link = Table.Packs.Find(p => p.Item == selected?.Id);
		}

		Require(link is not null, "Specify a contributing pack by its original stock name.");
		return link;
	}

	private void Return(StringStack input)
	{
		var item = Loose(input.PopSpeech());
		var card = item.Card!;
		Require(Match(input, "to") && !input.IsFinished, "Use cards return <loose card> to <pack or stock>.");
		var name = Word(input);
		End(input);
		var held = _actor.TargetHeldItem(name)?.GetItemType<PlayingCardPackGameItemComponent>();
		_actor.Gameworld.SaveManager.Flush();
		Require(StillHeld(item, card), "You no longer hold that card.");
		if (held is not null)
		{
			Require(!held.InPlay && _actor.Body.HeldItems.Contains(held.Parent) &&
			        _actor.CanManipulateItem(held.Parent).Truth, "You cannot put a card into that pack.");
			var pack = held.State.Copy();
			Require(CardMoves.Insert(pack, null, card) && CardPersistence.Commit(
				[CardPersistence.Update(held, pack), CardPersistence.Update(item, null)]), CouldNotSave);
			item.Parent.Delete();
			Echo("@ return|returns a loose card to $0.", held.Parent);
			return;
		}

		_session = CardSession.Nearby(_actor).FirstOrDefault(x => x.Available(_actor)) ??
		           throw new InvalidMove("Hold a closed pack or sit at the layout receiving the card.");
		Require(Table.Game is null, "End the practice game before returning a loose card to this table.");
		var link = ReceivingPack(name);
		var physical = _session.Pack(link);
		Require(_actor.CanSee(physical) && _actor.CanManipulateItem(physical).Truth, "You cannot reach that pack.");
		WithPermission(link, "allow a loose card to be added to", () =>
		{
			Require(StillHeld(item, card), "The offered card is no longer available.");
			var edit = _session.Edit();
			var destination = edit.Layout.ReturnPile(link);
			Require(CardMoves.Insert(edit.Packs[link.Item], destination, card) &&
			        edit.Commit(CardPersistence.Update(item, null)), CouldNotSave);
			item.Parent.Delete();
			Echo($"@ return|returns a loose card to {destination.Description}.");
		});
	}

	private ICharacter? Custodian(PackLink link)
	{
		var owner = Table.Seats.Find(x => x.Actor == link.Custodian && x.Body == link.Body);
		return owner is null ? null : _session.Player(owner.Number);
	}

	private void WithPermission(PackLink link, string request, Action approved)
	{
		var owner = Custodian(link);
		if (owner == _actor)
		{
			approved();
			return;
		}

		Require(owner is not null && _session.Available(owner),
			"The custodian of that pack must be present to agree to this.");
		Offer(owner, $"{request} the pack contributed as {link.Stock}", approved);
	}

	private void Remove(int index)
	{
		var id = Hand.Cards[index].Id;
		var source = _session.Source(id);
		Require(_actor.Body.FunctioningFreeHands.Any(), "Free another grip for the loose card first.");
		WithPermission(source, "allow one card to be taken away from", () =>
		{
			NeedFan();
			Require(_session.Source(id) == source && Hand.Cards[index].Id == id, "The requested card has moved.");
			Extract(index, source, null);
			Echo($"@ take|takes a card out of play. The pack contributed as {source.Stock} is now one card shorter.");
		});
	}

	private void Extract(int index, PackLink source, PlayingCardGameItemComponent? exchange)
	{
		var original = Table;
		var incoming = exchange?.Card;
		var grip = exchange ?? CardSession.CreateGrip(_actor);
		Require(grip is not null, "You need a second working grip for the loose card.");
		try
		{
			// The persisted shell is deliberately empty and disposable until the transfer commits.
			_actor.Gameworld.SaveManager.Flush();
			Require(_session.Intact && Table == original && _session.Available(_actor) &&
			        _session.HasFan(_actor, Seat) && !grip.Parent.Deleted && grip.Parent.InInventoryOf == _actor.Body &&
			        _actor.Body.HeldItems.Contains(grip.Parent) && grip.Card == incoming &&
			        (incoming is null || StillHeld(grip, incoming)), "You can no longer complete that transfer.");
			var edit = _session.Edit();
			var outgoing = CardMoves.Extract(edit.Packs[source.Item], edit.Layout.Hand(Seat), index, incoming);
			Require(outgoing is not null && edit.Commit(CardPersistence.Update(grip, outgoing)), CouldNotSave);
			if (incoming is not null)
			{
				Send($"You slip the {incoming.Front} into position {(index + 1).ToString("N0", _actor).ColourValue()} in your hand.");
			}

			Send($"You now hold the {outgoing.Front} as a loose card.");
		}
		finally
		{
			if (exchange is null && grip.IsFan && !grip.InDoubt && !grip.Parent.Deleted)
			{
				grip.Parent.Delete();
			}
		}
	}
}
