#nullable enable

using MudSharp.Body.Position;
using MudSharp.GameItems;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Components;

namespace MudSharp.Commands.Modules;

internal sealed partial class CardCommand
{
	private void PlaceEquipment(StringStack input, bool adding, PracticeGame? game = null,
		IGameItem? offered = null, IGameItem? offeredSurface = null)
	{
		Require(adding || !CardSession.Nearby(_actor, true).Any(x => x.Seat(_actor) is not null),
			"Leave your present table before opening another one.");
		var useDice = game?.Rules.UsesDice == true;
		bool Suitable(IGameItem x) => useDice ? x.IsItemType<IDice>() : x.IsItemType<IPlayingCardPack>();
		var keyword = input.PopSpeech();
		Require(offered is not null || keyword.Length > 0, useDice ? "Specify the set of dice to use." : "Specify a pack to open.");
		var fromBag = Match(input, "from");
		var bag = fromBag ? _actor.TargetPersonalItem(input.PopSpeech()) : offered?.ContainedIn;
		Require(!fromBag || bag?.GetItemType<IContainer>() is not null, "You cannot reach such a bag.");
		var item = fromBag ? null : offered ?? _actor.Body.HeldItems
			.Where(x => Suitable(x) && _actor.CanSee(x))
			.GetFromItemListByKeyword(keyword, _actor) ?? _actor.TargetLocalItem(keyword);
		if (item is null)
		{
			var bags = bag is null ? _actor.Body.ExternalItems : [bag];
			item = bags.Where(x => _actor.CanSee(x) && x.GetItemType<IOpenable>()?.IsOpen != false)
				.SelectMany(x => x.GetItemType<IContainer>()?.Contents ?? [])
				.Where(x => Suitable(x) && _actor.CanSee(x))
				.GetFromItemListByKeyword(keyword, _actor);
			bag = item?.ContainedIn;
		}

		var pack = item?.GetItemType<PlayingCardPackGameItemComponent>();
		var dice = item?.GetItemType<DiceGameItemComponent>();
		bool Free() => useDice ? dice is { InPlay: false } && pack is null : pack is { InPlay: false } && dice is null;
		Require(item is not null && Free() && !item.IsItemType<IStackable>(),
			useDice ? "You need a single accessible set of dice that is not already in use." :
				"You need a single accessible playing-card pack that is not already in use.");
		if (game is not null)
		{
			Require(useDice ? dice!.Supports(game.Rules) :
				game.Rules.Packs == 1 && TableGameEquipment.Matches(game.Rules, pack!.State),
				EquipmentError(game.Rules));
		}

		Require(_actor.CanManipulateItem(item).Truth && _actor.Location.CanGet(item, _actor) &&
		        item.Permits(ItemInteractionRestriction.Drop), "You cannot place that item here.");
		var stock = "stock";
		var personal = false;
		IGameItem? surface = offeredSurface;
		if (adding)
		{
			Require(Match(input, "as"), "Use cards add <pack> as <stock name> [personal].");
			stock = Name(input);
			personal = Match(input, "personal");
			Require(Table.Packs.All(x => x.Stock != stock) && Table.Groups.All(x => x.Name != stock),
				"Choose a distinct stock name.");
			surface = Table.Surface == 0 ? null : _actor.Gameworld.Items.Get(Table.Surface);
		}
		else if (Match(input, "on"))
		{
			surface = _actor.TargetLocalItem(input.PopSpeech());
			Require(surface is not null, "You cannot see that table.");
		}
		else
		{
			Match(input, "here");
		}

		End(input);
		bool SurfaceReady() => surface is null || surface != item && !surface.Deleted &&
			(adding || !CardSession.IsSurface(surface)) &&
			surface.Location == _actor.Location && surface.ColocatedWith(_actor) && _actor.CanSee(surface) &&
			_actor.CanManipulateItem(surface).Truth &&
			(surface.IsItemType<ITable>() || surface.GetItemType<IContainer>()?.ContentsPreposition.EqualTo("on") == true);
		Require(SurfaceReady(), "You need an accessible, unused table or other flat playing surface here.");
		if (!adding) Admission(_actor, GameVenues.Find(surface?.Id ?? 0), game);
		var body = _actor.Body;
		var held = body.HeldItems.Contains(item);
		var room = _actor.Location;
		var layer = _actor.RoomLayer;
		if (bag is not null)
		{
			Require(body.ExternalItems.Contains(bag) && _actor.CanManipulateItem(bag).Truth &&
			        body.CanGet(item, bag, 0), "You cannot take that item out of its container.");
			body.Get(item, bag, silent: true);
		}
		else if (!held)
		{
			Require(item.Location == room && body.CanGet(item, 0), "You cannot take that item from here.");
			body.Get(item, silent: true);
		}

		Require(body.HeldItems.Contains(item) && body.CanDrop(item, 0) && Free() && body == _actor.Body &&
		        _actor.Location == room && _actor.RoomLayer == layer && SurfaceReady(), "You cannot put that item into play.");
		body.Drop(item, newStack: true, silent: true);
		bool Placed() => !item.Deleted && Free() && item.Location == room && item.RoomLayer == layer &&
			item.InInventoryOf is null && item.ContainedIn is null && _actor.ColocatedWith(item) &&
			body == _actor.Body && SurfaceReady();
		Require(Placed(), "The item did not come to rest at the playing spot.");
		if (surface is not null)
		{
			item.SetPosition(item.PositionState, PositionModifier.On, surface, null);
		}

		// Make room placement and persistent item identities durable before recording a layout against them.
		_actor.Gameworld.SaveManager.Flush();
		Require(Placed(), "The item is no longer at the playing spot.");
		void RestoreEquipment()
		{
			if ((!held && bag is null) || !Placed() || !body.CanGet(item, 0)) return;
			body.Get(item, silent: true);
			if (bag is not null && body.HeldItems.Contains(item) && body.CanPut(item, bag, _actor, 0, false))
			{
				body.Put(item, bag, _actor, silent: true, allowLesserAmounts: false);
			}

			// Placement was flushed before admission. Persist the return just as promptly.
			_actor.Gameworld.SaveManager.Flush();
		}

		GamingInvitation? invite = null;
		bool success;
		if (adding)
		{
			Require(_session.Available(_actor) && _session.Intact && Table.Game is null, "The layout changed before the pack was added.");
			var edit = _session.Edit();
			edit.Add(pack!, Seat, stock, personal);
			success = edit.Commit();
		}
		else
		{
			// Get and Drop can run item and witness hooks. Check the actual policy and
			// sponsor again before persisting any admission, even for an owner's pack.
			var place = GameVenues.Find(surface?.Id ?? 0);
			try
			{
				invite = Admission(_actor, place, game);
			}
			catch (InvalidMove)
			{
				RestoreEquipment();
				throw;
			}

			var privateVenue = place?.Service == GameVenues.Private ? place.VenueId : (long?)null;
			var opened = useDice ? CardSession.OpenDice(_actor, dice!, surface, game!, privateVenue) :
				CardSession.Open(_actor, pack!, surface, game, privateVenue);
			success = opened is not null;
			if (opened is not null)
			{
				_session = opened;
			}
		}

		if (!success) RestoreEquipment();

		Require(success, CouldNotSave);
		if (invite is not null)
		{
			_actor.RemoveEffect(invite);
		}
		if (adding)
		{
			Echo($"@ add|adds $0 to the deal as {stock}.", item);
		}
		else if (useDice)
		{
			Echo("@ put|puts $0 out for play.", item);
		}
		else if (surface is not null)
		{
			Echo("@ open|opens $0 for play on $1.", item, surface);
		}
		else
		{
			Echo("@ open|opens $0 for play here.", item);
		}
	}

	private CardSeat? ReplaceableRegular() => Table.Seats.FirstOrDefault(s => s.Number != Table.Dealer &&
		_session.Player(s.Number) is { IsPlayerCharacter: false });

	private void Join(ICharacter person, bool regular = false, bool lead = false)
	{
		Require(!CardSession.Nearby(person, true).Any(x => x.Seat(person) is not null) &&
		        Table.Seats.All(s => s.Actor != person.InstanceId && s.Body != person.Body.Id),
			"You are already seated at a table.");
		var place = GameVenues.Find(Table.Surface);
		var invite = Admission(person, place, Table.Game);
		CardSeat? displaced = null;
		if (Table.Game is { } game)
		{
			if (game.Stake is { Illicit: true } terms &&
			    GamingOperations.Refusal(_session, game, terms, person) is { } refusal)
			{
				throw new InvalidMove(refusal);
			}

			Require((person.IsPlayerCharacter || regular) && game.Phase == PracticePhase.Forming,
				"This game has no open seats for that player.");
			if (Table.Seats.Count == game.Rules.MaximumPlayers)
			{
				displaced = person.IsPlayerCharacter ? ReplaceableRegular() : null;
				Require(displaced is not null, "This game has no open seats for that player.");
			}
		}

		var edit = _session.Edit();
		if (displaced is not null)
		{
			// Retain the original player and all confirmations if this seat change cannot be saved.
			edit.Layout.Leave(displaced);
		}

		var seat = edit.Layout.Join(person.InstanceId, person.Body.Id);
		if (place?.Service == GameVenues.Private)
		{
			seat = seat with { Admission = place.VenueId };
			edit.Layout.Seats[^1] = seat;
			edit.Layout.ByInvitation = true;
		}
		if (lead)
		{
			edit.Layout.Dealer = seat.Number;
		}

		edit.Layout.Game?.SetRoster(edit.Layout, lead ? seat.Number : 0);
		Commit(edit);
		if (displaced is not null)
		{
			_session.Detach(displaced.Number);
		}

		if (invite is not null)
		{
			person.RemoveEffect(invite);
		}

		_session.Attach(seat, person);
		if (Table.Game is not null)
		{
			_session.Announce(v => (displaced is null ? "" : $"Seat {displaced.Number.ToString("N0", v)} makes room. ") +
			                       $"Seat {seat.Number.ToString("N0", v)} joins. Everyone must confirm this line-up.");
			return;
		}

		person.OutputHandler.Handle(new EmoteOutput(new Emote("@ join|joins the card table.", person),
			flags: OutputFlags.SuppressObscured));
	}

	private void Manage(string action, StringStack input)
	{
		Require(Dealer, "Only the dealer may do that.");
		var edit = _session.Edit();
		switch (action)
		{
			case "gather":
				End(input);
				edit.Layout.Gather();
				Commit(edit);
				Echo("@ gather|gathers the common piles into the stock, leaving private cards alone.");
				return;
			case "invite":
				var guest = Person(input.SafeRemainingArgument, false);
				Require(_session.Seat(guest) is null, "They are already seated.");
				Offer(guest, "join the card table", () => Join(guest), true);
				return;
			case "dealer":
				var next = Person(input.SafeRemainingArgument);
				Offer(next, "take over as dealer", () =>
				{
					edit.Layout.Dealer = Other(next).Number;
					Commit(edit);
					Echo("@ hand|hands the deal over to $0.", next);
				});
				return;
			default:
				End(input);
				Require(action == "lock" || GameVenues.Find(Table.Surface)?.Service != GameVenues.Private,
					"The establishment requires invitations.");
				edit.Layout.ByInvitation = action == "lock";
				Commit(edit);
				Echo(action == "lock" ? "@ restrict|restricts the card table to invited guests." :
					"@ open|opens the card table to anyone who wants to join.");
				return;
		}
	}

	private void ShowTable()
	{
		var output = new StringBuilder();
		output.AppendLine($"Cards in play with {_session.Anchor.HowSeen(_actor)}" +
		                  (Table.ByInvitation ? " (by invitation)" : ""));
		foreach (var seat in Table.Seats)
		{
			var player = _session.Player(seat.Number);
			var name = player is not null && _actor.CanSee(player) ? player.HowSeen(_actor) : "an occupied place";
			var state = seat.ReservedUntil.HasValue ? "reserved" :
				player is not null && _session.HasFan(player, seat) ? "holding a fan" : "cards laid down";
			output.AppendLine($"  {seat.Number.ToString("N0", _actor).ColourValue()}. {name}" +
			                  $"{(seat.Number == Table.Dealer ? " (dealer)" : "")}, {state}");
		}

		foreach (var pile in Table.Groups.Where(x => !x.IsHand))
		{
			var detail = "empty";
			if (pile.Cards.Count > 0)
			{
				var top = pile.Cards[0];
				var card = _session.Card(top.Id);
				detail = top.Up ? card.Front : $"face down, {card.Reverse}";
			}

			output.AppendLine($"  {pile.Label.ColourName()} - {detail}");
		}

		output.AppendLine("Use cards hand to lift your cards, or cards count to count a pile.");
		Send(output.ToString());
	}
}
