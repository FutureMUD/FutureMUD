#nullable enable

using MudSharp.Commands.Modules;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.RPG.Law;

namespace MudSharp.GameItems.Cards;

internal sealed partial class CardSession
{
	private const string LostChance = "You no longer have that opportunity. Use game actions.";
	private const string NotSaved = "The table could not be saved safely. Review game status before continuing.";

	internal IReadOnlyList<PlayingCardFace> RememberedFaces(int observerSeat, int opponentSeat) =>
		Table.Game?.At(observerSeat)?.Sights.Where(s => s.Seat == opponentSeat).Select(s => s.Face).ToArray() ?? [];

	private bool ReadyToHandle(ICharacter actor) => Intact && Available(actor) && actor.Movement is null &&
		actor.Combat is null && CanObserve(actor, actor, Anchor) && actor.CanManipulateItem(Anchor).Truth;

	private bool VisibleOpponent(ICharacter actor, int target) =>
		Player(target) is { } person && actor != person && Available(person) && CanObserve(actor, person, Anchor);

	internal string? TryFocus(ICharacter actor, int target)
	{
		if (!ReadyToHandle(actor) || Seat(actor) is not { } seat || Table.Game is not { } game ||
		    !game.CanFocus(seat.Number, target) || !VisibleOpponent(actor, target))
			return "Choose another visible player before you confirm, focus or attempt a trick.";
		var subject = Player(target)!;
		var edit = Edit();
		edit.Layout.Game!.At(seat.Number)!.Focus = target;
		if (!edit.Commit()) return NotSaved;
		actor.OutputHandler.Send($"You concentrate on {subject.HowSeen(actor)} for this hand.");
		if (game.Demonstration && !subject.IsPlayerCharacter) NpcFocused(actor, subject);
		return null;
	}

	internal string? Dispute(ICharacter actor, int target)
	{
		if (!ReadyToHandle(actor) || Seat(actor) is not { } seat || Table.Game is not { } game ||
		    game.Phase == PracticePhase.Forming || game.At(seat.Number) is not { Disputed: false } ||
		    !VisibleOpponent(actor, target))
			return "Name another visible player at your table once during or after the hand.";
		var subject = Player(target)!;
		var edit = Edit();
		edit.Layout.Game!.At(seat.Number)!.Disputed = true;
		if (!edit.Commit()) return NotSaved;
		foreach (var witness in Anchor.Location.LayerCharacters(Anchor.RoomLayer).ToArray())
		{
			if (!AtTable(witness) || !CanObserve(witness, actor, Anchor) || !witness.CanHear(actor)) continue;
			witness.OutputHandler.Send($"{actor.HowSeen(witness, true)} " +
				(actor == witness ? "challenge" : "challenges") +
				$" the handling of {subject.HowSeen(witness)}. That allegation does not change the result or the clock.");
		}
		NpcChallenged(subject, actor);
		return null;
	}

	private static bool Holds(ICharacter actor, PlayingCardGameItemComponent item, PlayingCard card) =>
		!item.InDoubt && !item.Parent.Deleted && item.Card == card && item.Parent.InInventoryOf == actor.Body &&
		actor.Body.HeldItems.Contains(item.Parent) && actor.CanSee(item.Parent) &&
		actor.CanManipulateItem(item.Parent).Truth && item.Parent.Permits(ItemInteractionRestriction.Drop);

	private static bool Lawful(ICharacter actor) => !actor.IsAdministrator() && actor.Account?.ActLawfully == true;
	private const string IllegalMove = "That would be a crime.";

	private bool CanAddress(ICharacter actor, GameTrick kind, int target) =>
		kind == GameTrick.SecondDeal && Player(target) == actor
			? Available(actor)
			: VisibleOpponent(actor, target);

	private bool HasOrder(PracticeGame game, int target) =>
		game.Handler > 0 && Table.Stock.Cards.Count > 1 && Table.Stock.Cards[0].Up &&
		(target == 0 || target == game.Lead) && game.Players.All(p => !p.Ready);

	internal string? TryTrick(ICharacter actor, GameTrick kind, int target = 0, int position = 0,
		string? detail = null, PlayingCardGameItemComponent? loose = null)
	{
		if (!ReadyToHandle(actor) || Seat(actor) is not { } seat || Table.Game is not { } game ||
		    !game.CanAttempt(seat.Number, kind, RuntimeClock.UtcNow)) return LostChance;
		if (!StealthModule.HasTraining(actor, kind))
			return "You lack the training for that manoeuvre.";
		var recipient = Table.Seats.Find(s => s.Number == target);
		var needsTarget = kind is GameTrick.Glimpse or GameTrick.SecondDeal or GameTrick.Signal;
		if (needsTarget ? recipient is null || !CanAddress(actor, kind, target) : target != 0)
			return "Choose another visible player by seat number.";
		if (kind == GameTrick.Favour && (position < 1 || position > game.Rules.Sides))
			return "Choose one face of the die before calling.";
		if (kind is GameTrick.FalseShuffle or GameTrick.SecondDeal && !HasOrder(game, target))
			return "You must have custody and know the exposed top card before anyone confirms. A second deal diverts the first delivery.";
		if (kind == GameTrick.Palm)
		{
			if (Table.Stock.Cards.Count == 0) return "The stock is empty.";
			if (!HasFan(actor, seat) || !actor.Body.FunctioningFreeHands.Any())
				return "Lift your hand with game hand and free a second working grip first.";
		}
		var index = position - 1;
		var handlesCard = kind is GameTrick.Mark or GameTrick.Switch or GameTrick.Signal;
		if (handlesCard && (!HasFan(actor, seat) || index < 0 || index >= Table.Hand(seat).Cards.Count))
			return "Use game hand and select one of the cards in your grip.";
		if (kind == GameTrick.Signal && game.At(target)?.Folded != false)
			return "That player is out of the hand.";

		var selected = handlesCard ? Card(Table.Hand(seat).Cards[index].Id) : null;
		var source = selected is null ? null : Source(selected.Id);
		var item = source is null ? Anchor : Pack(source);
		if (!actor.CanManipulateItem(item).Truth || !CanObserve(actor, actor, item)) return LostChance;
		if (kind == GameTrick.Signal && (Player(target) is not { } partner || !CanObserve(partner, actor, item)))
			return "Choose a player who can see your handling.";
		var mark = detail switch
		{
			null or "nick" => "a tiny nick at one corner",
			"crease" => "a faint diagonal crease",
			_ => null
		};
		if (kind == GameTrick.Mark && (mark is null || selected!.Mark.Length != 0))
			return "Use nick or crease on an unmarked card.";

		var incoming = loose?.Card;
		var owner = source is null ? null : Anchor.Location.LayerCharacters(Anchor.RoomLayer).FirstOrDefault(p =>
			p.InstanceId == source.Custodian && p.Body.Id == source.Body);
		var theft = kind == GameTrick.Switch && source is not null &&
		            (source.Custodian != actor.InstanceId || source.Body != actor.Body.Id);
		if (kind == GameTrick.Switch)
		{
			if (loose is null || incoming is null || !Holds(actor, loose, incoming) ||
			    !TableGameEquipment.Compatible(game.Rules, incoming) ||
			    _packs.Values.Any(p => p.State.Cards.Any(c => c.Id == incoming.Id)))
				return "Hold a different, compatible loose card in a working grip.";
			actor.Gameworld.SaveManager.Flush();
			if (Table.Game != game || !ReadyToHandle(actor) || !HasFan(actor, seat) || !Holds(actor, loose, incoming))
				return LostChance;
		}

		if (Lawful(actor) && (Fraud(game, actor) is not null ||
		    theft && CrimeTypes.Theft.CheckWouldBeACrime(actor, owner!, item)))
			return $"{IllegalMove}\n{CrimeExtensions.StandardDisableIllegalFlagText}";

		var edit = Edit();
		var next = edit.Layout.Game!;
		var player = next.At(seat.Number)!;
		player.Trick = new TrickIntent(kind, target, recipient?.Actor ?? 0, recipient?.Body ?? 0, position);
		if (kind is GameTrick.Glimpse or GameTrick.FalseShuffle or GameTrick.SecondDeal or GameTrick.Favour)
		{
			if (!edit.Commit()) return NotSaved;
			actor.OutputHandler.Send(kind == GameTrick.Favour
				? "You plan to favour one face on a single die when the cup is cast. Lock your call as usual."
				: "You commit to the attempt on this deal. Confirm the terms when ready.");
			return null;
		}

		var other = kind == GameTrick.Signal ? Player(target) : owner == actor ? null : owner;
		var attempt = Resolve(edit, player, actor, other, item, theft);
		CardPersistence.Change? change = null;
		if (!ReadyToHandle(actor) || Table.Game != game || !game.CanAttempt(seat.Number, kind, RuntimeClock.UtcNow) ||
		    handlesCard && !HasFan(actor, seat) ||
		    kind == GameTrick.Palm && (!HasFan(actor, seat) || !actor.Body.FunctioningFreeHands.Any())) return LostChance;
		if (attempt.Completed)
		{
			switch (kind)
			{
				case GameTrick.Mark:
					var cards = edit.Packs[source!.Item].Cards;
					var slot = cards.FindIndex(c => c.Id == selected!.Id);
					var marked = selected! with { Mark = mark! };
					cards[slot] = marked;
					next.Seal(edit.Packs);
					attempt.Audit.Transfer = $"mark={marked.Id:N}";
					attempt.PrivateMessage = $"You leave {marked.Mark} on the {marked.Front}.";
					attempt.OnSuccess = () => RememberBack(actor, marked);
					break;
				case GameTrick.Switch:
					if (!Holds(actor, loose!, incoming!) ||
					    CardMoves.Extract(edit.Packs[source!.Item], edit.Layout.Hand(seat), index, incoming)
						    is not { } outgoing) return LostChance;
					change = CardPersistence.Update(loose!, outgoing);
					next.Seal(edit.Packs);
					attempt.Audit.Transfer = FormattableString.Invariant(
						$"grip={loose!.Parent.Id};from={incoming!.Origin:N}/{incoming.Id:N};to={outgoing.Origin:N}/{outgoing.Id:N}");
					attempt.PrivateMessage = $"You slip in the {incoming.Front}. The {outgoing.Front} is now loose in your other grip.";
					break;
				case GameTrick.Signal:
					if (!VisibleOpponent(actor, target) || !CanObserve(other!, actor, item)) return LostChance;
					var receiver = next.At(target)!;
					receiver.Sights = [..receiver.Sights, new GameSight(seat.Number, selected!.Face, "signal")];
					attempt.PrivateMessage = $"You signal the {selected.Front} to {other!.HowSeen(actor)}.";
					attempt.OnSuccess = () => other.OutputHandler.Send($"{actor.HowSeen(other, true)} signals the {selected.Front} to you.");
					break;
				case GameTrick.Palm:
					if (!next.Conceal(edit.Layout, player)) return LostChance;
					attempt.Audit.Transfer = $"reserve={player.Sleeve:N}";
					attempt.PrivateMessage = $"You palm the {Card(player.Sleeve!.Value).Front}. Use game exchange <position> before deciding or lose it to the muck.";
					break;
				default:
					return LostChance;
			}
		}

		return edit.Commit(change) ? null : NotSaved;
	}

	internal string? Exchange(ICharacter actor, int position)
	{
		if (!ReadyToHandle(actor) || Seat(actor) is not { } seat || !HasFan(actor, seat)) return "Lift your hand first.";
		var edit = Edit();
		if (!edit.Layout.Game!.ExchangeSleeve(edit.Layout, seat.Number, position - 1, RuntimeClock.UtcNow))
			return "You have no reserved card to exchange at that position.";
		if (!edit.Commit()) return NotSaved;
		actor.OutputHandler.Send("You swap the reserved card for one in your hand. The displaced card goes to the muck.");
		return null;
	}
}
