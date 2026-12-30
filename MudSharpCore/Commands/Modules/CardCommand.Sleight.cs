#nullable enable

using MudSharp.Effects;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Components;

namespace MudSharp.Commands.Modules;

internal sealed partial class CardCommand
{
	private sealed class TrickDelay(ICharacter actor) : Effect(actor)
	{
		protected override string SpecificEffectType => "CardTrickDelay";
		public override string Describe(IPerceiver voyeur) => "Waiting to attempt another card trick.";
	}

	private sealed class Glimpse(ICharacter actor, Guid area, int seat, int target) : Effect(actor)
	{
		internal Guid Area { get; } = area;
		internal int SeatNumber { get; } = seat;
		internal int Target { get; } = target;
		protected override string SpecificEffectType => "CardGlimpse";
		public override string Describe(IPerceiver voyeur) => "Watching for a card being dealt.";
	}

	private void Sleight(string action, StringStack input)
	{
		if (action == "glimpse")
		{
			Require(PeekInspection.CanUse(_actor), "You do not know how to glimpse cards covertly.");
			var target = Person(input.SafeRemainingArgument);
			BeginTrick();
			_actor.RemoveAllEffects(effect => effect is Glimpse);
			_actor.AddEffect(new Glimpse(_actor, Table.Id, Seat.Number, Other(target).Number), TimeSpan.FromSeconds(30));
			Send($"You watch for the next card dealt to {target.HowSeen(_actor)} over the next thirty seconds.");
			return;
		}

		NeedFan();
		if (action == "palm")
		{
			action = Word(input);
			Require(action is "in" or "out", "Use cards palm in <loose card> or cards palm out <position>.");
		}

		if (action == "in")
		{
			var loose = Loose(input.PopSpeech());
			var specified = Match(input, "to");
			var stock = specified ? Word(input) : "";
			Require(!specified || stock.Length > 0, "Specify which pack should receive the card.");
			End(input);
			InsertSecretly(ReceivingPack(stock), loose);
			return;
		}

		var index = Position(input);
		var id = Hand.Cards[index].Id;
		if (action == "remove")
		{
			End(input);
			Remove(index);
			return;
		}

		var link = _session.Source(id);
		var original = Table;
		var mark = "";
		PlayingCardGameItemComponent? exchange = null;
		switch (action)
		{
			case "switch":
				Require(Match(input, "with"), "Use cards switch <position> with <loose card>.");
				exchange = Loose(input.PopSpeech());
				break;
			case "mark":
				mark = (input.IsFinished ? "nick" : Word(input)) switch
				{
					"nick" => "a tiny nick at one corner",
					"crease" => "a faint diagonal crease",
					_ => throw new InvalidMove("Mark the back with a nick or a crease.")
				};
				Require(_session.Card(id).Mark.Length == 0, "That card already bears a mark.");
				break;
			default:
				Require(_actor.Body.FunctioningFreeHands.Any(), "Free another grip for the loose card first.");
				break;
		}

		End(input);
		var incoming = exchange?.Card;
		if (!Trick(link, action, out var report))
		{
			return;
		}

		Require(_session.Intact && Table == original && _session.Available(_actor) &&
		        _session.HasFan(_actor, Seat) && Hand.Cards[index].Id == id && exchange?.Card == incoming,
			"The opportunity has passed.");
		if (action == "mark")
		{
			var edit = _session.Edit();
			var cards = edit.Packs[link.Item].Cards;
			var pos = cards.FindIndex(x => x.Id == id);
			cards[pos] = cards[pos] with { Mark = mark };
			Commit(edit);
			report?.Invoke();
			CardSession.RememberBack(_actor, cards[pos]);
			Send($"You leave {mark} on the back of the card.");
			return;
		}

		Extract(index, link, exchange);
		report?.Invoke();
	}

	private void BeginTrick()
	{
		Require(!_actor.EffectsOfType<TrickDelay>().Any(), "Wait a moment before attempting another card trick.");
		_actor.AddEffect(new TrickDelay(_actor), TimeSpan.FromSeconds(5));
	}

	private bool Trick(PackLink link, string action, out Action? report)
	{
		BeginTrick();
		var owner = Custodian(link);
		var opponent = owner == _actor ? _session.Player(Table.Dealer) : owner;
		return StealthModule.ResolveCardTrick(_actor, opponent == _actor ? null : opponent, _session.Pack(link), false,
			action is "out" or "switch" && owner != _actor, out report, action);
	}

	private void InsertSecretly(PackLink link, PlayingCardGameItemComponent loose)
	{
		var original = Table;
		var card = loose.Card!;
		if (!Trick(link, "in", out var report))
		{
			return;
		}

		_actor.Gameworld.SaveManager.Flush();
		Require(_session.Intact && Table == original && _session.Available(_actor) && StillHeld(loose, card) &&
		        _session.HasFan(_actor, Seat), "You can no longer slip that card into your hand.");
		var edit = _session.Edit();
		Require(CardMoves.Insert(edit.Packs[link.Item], edit.Layout.Hand(Seat), card) &&
		        edit.Commit(CardPersistence.Update(loose, null)), CouldNotSave);
		loose.Parent.Delete();
		report?.Invoke();
		Send($"You slip the {card.Front} into your hand.");
	}

	private void ResolveGlimpses(ICharacter recipient, CardSeat target, Guid dealt)
	{
		var layout = Table;
		foreach (var seat in layout.Seats)
		{
			var watcher = _session.Player(seat.Number);
			var attempt = watcher?.EffectsOfType<Glimpse>().FirstOrDefault(x =>
				x.Area == layout.Id && x.SeatNumber == seat.Number && x.Target == target.Number);
			if (watcher is null || attempt is null)
			{
				continue;
			}

			watcher.RemoveEffect(attempt);
			bool Opportunity() => _session.Intact && _session.Table == layout && _session.Available(watcher) &&
				_session.Available(recipient) && watcher.Combat is null && watcher.Movement is null &&
				CanObserve(watcher, recipient, _session.Anchor) && CanObserve(watcher, _actor, _session.Anchor) &&
				layout.Hand(target).Cards.Any(x => x.Id == dealt);
			if (Opportunity() && PeekInspection.CanUse(watcher) &&
			    StealthModule.ResolveCardTrick(watcher, recipient, _session.Anchor, true, false, out _) && Opportunity())
			{
				watcher.OutputHandler.Send($"As the card changes hands, you glimpse the {_session.Card(dealt).Front}.");
			}
		}
	}
}
