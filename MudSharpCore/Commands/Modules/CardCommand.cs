#nullable enable

using System.Diagnostics.CodeAnalysis;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Components;

namespace MudSharp.Commands.Modules;

internal sealed partial class CardCommand(ICharacter actor)
{
	private sealed class InvalidMove(string message) : Exception(message);

	private readonly ICharacter _actor = actor;
	private CardSession _session = null!;
	private CardTable Table => _session.Table;
	private CardSeat Seat => _session.Seat(_actor) ?? throw new InvalidMove("Take a seat with cards join first.");
	private CardGroup Hand => Table.Hand(Seat);
	private bool Dealer => Seat.Number == Table.Dealer;
	private const string CouldNotSave = "The table could not be saved safely. Check the layout before trying again.";

	internal void Run(StringStack input, bool game = false)
	{
		try
		{
			if (game)
			{
				ExecuteGame(input);
			}
			else
			{
				Execute(input);
			}
		}
		catch (InvalidMove error)
		{
			Send(error.Message);
		}
	}

	internal static bool CanObserve(ICharacter observer, ICharacter player, IGameItem anchor) =>
		CardSession.CanObserve(observer, player, anchor);

	private void Execute(StringStack input)
	{
		var action = Word(input);
		if (action == "open")
		{
			PlaceEquipment(input, false);
			return;
		}

		if (action == "return")
		{
			Return(input);
			return;
		}

		if (action is "count" or "inspect" && !input.IsFinished && CheckHeld(action, input.SafeRemainingArgument))
		{
			return;
		}

		var sessions = CardSession.Nearby(_actor).Where(x => x.Intact && _actor.CanSee(x.Anchor)).ToList();
		var own = sessions.Find(x => x.Seat(_actor) is not null);
		if (action is "" or "table" or "join" or "close" && !input.IsFinished)
		{
			var selected = _actor.TargetLocalItem(input.PopSpeech());
			End(input);
			sessions.RemoveAll(x => selected is null || x.Anchor != selected && x.Table.Surface != selected.Id &&
			                       x.Table.Packs.All(p => p.Item != selected.Id));
		}
		else if (own is not null)
		{
			sessions = [own];
		}

		Require(sessions.Count > 0, "You see no such card layout here. Use cards open <pack> here or help cards.");
		Require(sessions.Count == 1, "Specify which pack or table with cards table <pack> or cards join <pack>.");
		_session = sessions[0];
		Require(CanObserve(_actor, _actor, _session.Anchor), "You cannot see the cards well enough.");
		if (action is "" or "table")
		{
			if (!_session.PrivateView(_actor)) ShowTable();
			if (Table.Game is not null)
			{
				Send(_session.Status(_actor));
			}

			return;
		}

		if (action == "leave")
		{
			Require(_session.Leave(Seat.Number), CouldNotSave);
			Echo("@ leave|leaves the card table, folding any remaining cards face down.");
			return;
		}

		var (canReach, reason) = _actor.CanManipulateItem(_session.Anchor);
		Require(canReach, reason);
		if (action == "close")
		{
			Require(Table.Game?.Funded != true, "You cannot cancel a funded hand. Use game leave to concede.");
			// An invitation-only table cannot keep a returning contributor from recovering their pack.
			Require(Table.CanClose(_actor.InstanceId, _actor.Body.Id),
				"Only the dealer or the custodian of a contributing pack may close the deal.");
			Require(_session.Edit().Commit(close: true), CouldNotSave);
			Echo("@ close|closes the deal, gathering the remaining cards into their packs.");
			return;
		}

		if (Table.Game is not null)
		{
			Require(action is "inspect" or "count" or "lay" || (action is "hand" or "fan") && input.IsFinished,
				(Table.Game.Stake is null ? "A practice game" : "A game for stakes") +
				" controls these cards. Use game join, game actions or game leave.");
		}

		if (action == "join")
		{
			Require(!Table.ByInvitation, "This table is by invitation only.");
			Join(_actor);
			return;
		}

		Require(_session.Available(_actor), "You must be seated here and connected. Use cards join to take a seat.");
		switch (action)
		{
			case "add": PlaceEquipment(input, true); break;
			case "dealer":
			case "lock":
			case "unlock":
			case "invite":
			case "gather": Manage(action, input); break;
			case "count":
			case "inspect": Examine(action, input); break;
			case "hand":
			case "fan":
			case "lay":
			case "arrange":
			case "fold":
			case "show": HandleHand(action, input); break;
			case "pile":
			case "combine":
			case "shuffle":
			case "reverse":
			case "flip":
			case "turn":
			case "cut":
			case "move": Piles(action, input); break;
			case "deal":
			case "draw": Deal(action == "draw", input); break;
			case "play":
			case "discard":
			case "pass":
			case "swap":
			case "take": Play(action, input); break;
			case "remove":
			case "palm":
			case "switch":
			case "mark":
			case "glimpse": Sleight(action, input); break;
			default: Send("Use help cards for the available actions."); break;
		}
	}

	private static void Require([DoesNotReturnIf(false)] bool valid, string message)
	{
		if (!valid)
		{
			throw new InvalidMove(message);
		}
	}

	private void Send(string message) => _actor.OutputHandler.Send(message);
	private void Echo(string message, params IPerceivable[] targets) =>
		_actor.OutputHandler.Handle(new EmoteOutput(new Emote(message, _actor, targets), flags: OutputFlags.SuppressObscured));

	private static string Word(StringStack input) => input.PopSpeech().ToLowerInvariant();
	private static bool Match(StringStack input, string word)
	{
		if (!input.PeekSpeech().EqualTo(word))
		{
			return false;
		}

		input.PopSpeech();
		return true;
	}

	private static void End(StringStack input) =>
		Require(input.IsFinished, "There is unexpected text after that action. Check help cards.");

	private static int Number(StringStack input)
	{
		Require(int.TryParse(input.PopSpeech(), out var n) && n > 0, "Supply a positive whole number.");
		return n;
	}

	private static string Name(StringStack input)
	{
		var name = Word(input);
		Require(name.Length is > 0 and <= 20 && char.IsAsciiLetter(name[0]) && name.All(char.IsAsciiLetterOrDigit),
			"Choose a one-word name of up to twenty letters and digits, starting with a letter.");
		return name;
	}

	private ICharacter Person(string text, bool seated = true)
	{
		var person = _actor.TargetActor(text);
		Require(person is not null && person != _actor && CanObserve(_actor, person, _session.Anchor) &&
		        (!seated || _session.Available(person)), "There is no such available person here.");
		return person;
	}

	private CardSeat Other(ICharacter target) => _session.Seat(target) ?? throw new InvalidMove("They have left the table.");

	private void Offer(ICharacter target, string request, Action accept, bool joining = false, bool game = false)
	{
		var layout = Table;
		var keyword = game ? "game" : "cards";
		var body = target.Body;
		var owner = Seat;
		var responder = _session.Seat(target);
		Require(target.CanSee(_actor) && CanObserve(target, _actor, _session.Anchor), "They cannot see the offer.");
		target.AddEffect(new Accept(target, new GenericProposal(
			_ =>
			{
				try
				{
					Require(_session.Intact && (game
						        ? Table.Game is { Phase: PracticePhase.Forming } live && live.Round == layout.Game?.Round &&
						          live.Stake == layout.Game.Stake && Dealer
						        : Table == layout) &&
					        _session.Seat(_actor) == owner && target.Body == body &&
					        _session.Seat(target) == responder && _session.Available(_actor) &&
					        (joining || _session.Available(target)) && _actor.Combat is null && target.Combat is null &&
					        _actor.Movement is null && target.Movement is null &&
					        CanObserve(_actor, target, _session.Anchor) && CanObserve(target, _actor, _session.Anchor) &&
					        target.CanManipulateItem(_session.Anchor).Truth && _actor.CanManipulateItem(_session.Anchor).Truth,
						"The circumstances or the table have changed. Ask for a fresh offer.");
					accept();
				}
				catch (InvalidMove error)
				{
					target.OutputHandler.Send(error.Message);
					Send($"Your offer concerning the {keyword} could not be completed.");
				}
			},
			_ => Send($"Your offer concerning the {keyword} was declined."),
			() => Send($"Your offer concerning the {keyword} expired."), request, keyword)), TimeSpan.FromSeconds(30));
		target.OutputHandler.Send($"{_actor.HowSeen(target, true)} asks you to {request}. Use {($"accept {keyword}").ColourCommand()} or {($"decline {keyword}").ColourCommand()} within thirty seconds.");
		Send($"You ask {target.HowSeen(_actor)} to {request}.");
	}

	private void Commit(CardSession.CardEdit edit) => Require(edit.Commit(), CouldNotSave);
}
