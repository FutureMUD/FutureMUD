#nullable enable

using MudSharp.Framework.Revision;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.Commands.Modules;

internal sealed partial class CardCommand
{
	private IEnumerable<ITableGameRulesPrototype> Catalogue() =>
		_actor.Gameworld.ItemComponentProtos.OfType<ITableGameRulesPrototype>()
			.Where(p => p.Status == RevisionStatus.Current && p.Rules.Error is null)
			.OrderBy(p => p.Rules.Title);

	private static string Keyword(string title) =>
		new string((title.StartsWith("The ", StringComparison.OrdinalIgnoreCase) ? title[4..] : title)
			.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();

	private void ListGames()
	{
		var output = new StringBuilder("Practice uses free counters. Only an explicit agreement to stakes risks your coin.\n");
		foreach (var entry in Catalogue())
		{
			var rules = entry.Rules;
			output.AppendLine($"  #{entry.Id.ToString("0", _actor)} {rules.Title.ColourName()} " +
			                  $"({Keyword(rules.Title).ColourCommand()}) - {TableGameText.Seats(rules, _actor)}, " +
			                  $"{TableGameText.Equipment(rules, _actor)}. {rules.Opportunities.Mode.DescribeEnum()}" +
			                  (rules.Demonstration ? " demonstration" : "") + ".");
		}

		output.Append("Use game rules <game> to learn a game or help game to get started.");
		Send(output.ToString());
	}

	private ITableGameRulesPrototype ReadRules(StringStack input)
	{
		var key = input.PopSpeech();
		Require(key.Length > 0, "Which game? Use game list to see the available games.");
		var catalogue = Catalogue().ToList();
		if (long.TryParse(key.TrimStart('#'), out var id))
		{
			return catalogue.Find(p => p.Id == id) ?? throw new InvalidMove("There is no current game with that number.");
		}

		// Accept a short keyword, a quoted title or a multi-word title typed as printed.
		var matches = catalogue.Where(p => p.Name.EqualTo(key) || Keyword(p.Rules.Title).EqualTo(key) ||
		                                    p.Rules.Title.EqualTo(key)).ToList();
		while (matches.Count == 0 && !input.IsFinished &&
		       catalogue.Any(p => p.Rules.Title.StartsWith(key + " ", StringComparison.OrdinalIgnoreCase)))
		{
			key += " " + input.PopSpeech();
			matches = catalogue.Where(p => p.Rules.Title.EqualTo(key)).ToList();
		}

		Require(matches.Count != 0, "No such published game. Use game list to see the available games.");
		Require(matches.Count == 1, "More than one game uses that title. Use its number from game list.");
		return matches[0];
	}

	private string EquipmentError(TableGameRules rules) =>
		$"This game requires {TableGameText.Equipment(rules, _actor)}." + (rules.UsesDice ? "" :
			" Check the pack against the published terms. Inspect any disputed faces and empty private hands and piles first.");

	private void SelectTable(StringStack input, bool specify, bool free = false)
	{
		var candidates = CardSession.Nearby(_actor, true)
			.Where(s => s.Intact && _actor.CanSee(s.Anchor) && (free ? s.Table.Game is null : s.Table.Game is not null))
			.ToList();
		if (specify && !input.IsFinished)
		{
			var item = _actor.TargetLocalItem(input.PopSpeech());
			End(input);
			candidates.RemoveAll(s => item is null || s.Anchor != item && s.Table.Surface != item.Id &&
			                          s.Table.Packs.All(p => p.Item != item.Id));
		}
		else if (candidates.Find(s => s.Seat(_actor) is not null) is { } mine)
		{
			candidates = [mine];
		}

		Require(candidates.Count != 0, free ? "Open a pack with cards open first or specify a pack after the game name." :
			"There is no such game here. Use game list or help game.");
		Require(candidates.Count == 1, "Specify the pack, dice or playing surface to identify the game.");
		_session = candidates[0];
		Require(CanObserve(_actor, _actor, _session.Anchor), "You cannot see the table well enough.");
	}

	private void StartGame(StringStack input)
	{
		var definition = ReadRules(input);
		Match(input, "practice");
		var game = new PracticeGame(definition.Id, definition.RevisionNumber, definition.Rules);
		if (!input.IsFinished || game.Rules.UsesDice)
		{
			PlaceEquipment(input, false, game);
		}
		else
		{
			SelectTable(input, false, true);
			Require(_session.Available(_actor) && Dealer && _actor.CanManipulateItem(_session.Anchor).Truth,
				"Only the seated dealer can start a game here.");
			Require(Table.Seats.Count <= game.Rules.MaximumPlayers &&
			        Table.Seats.All(s => _session.Player(s.Number) is { IsPlayerCharacter: true }),
				$"Choose a table for {TableGameText.Seats(game.Rules, _actor)} with only players seated.");
			CheckVenue(game, null);
			var edit = _session.Edit();
			Require(TableGameEquipment.Ready(game.Rules, edit.Layout, edit.Packs), EquipmentError(game.Rules));
			edit.Layout.ByInvitation |= GameLedger.Licence(Table, game)?.InvitationOnly == true;
			game.SetRoster(edit.Layout);
			edit.Layout.Game = game;
			Commit(edit);
		}

		Echo($"@ propose|proposes a practice game of {game.Rules.Title} with $0.", _session.Anchor);
		_session.Announce(v => $"Practice for {TableGameText.Seats(game.Rules, v)}. No money changes hands.");
	}

	private void ExecuteGame(StringStack input)
	{
		var action = Word(input);
		switch (action)
		{
			case "handling":
				Handling(input);
				return;
			case "inspect":
				InspectEquipment(input);
				return;
			case "tables":
				ShowGamingTables(input);
				return;
			case "sponsor":
			case "request":
				Sponsor(action, input);
				return;
			case "venue":
				Venues(input);
				return;
			case "operation":
				Operations(input);
				return;
			case "host":
				Hosting(input);
				return;
			case "challenge":
				var opponent = _actor.TargetActor(input.PopSpeech());
				var choice = ReadRules(input);
				End(input);
				Require(opponent is not null, "Choose a willing opponent here.");
				Challenge(opponent, choice);
				return;
			case "winnings":
			case "collect":
				Claims(action, input);
				return;
			case "licence":
			case "license":
				Licences(input);
				return;
			case "list":
				End(input);
				ListGames();
				return;
			case "rules" when !input.IsFinished:
				var definition = ReadRules(input);
				Match(input, "scoring");
				End(input);
				Send(TableGameText.Guide(definition.Rules, _actor));
				return;
			case "start":
				Require(_actor.IsPlayerCharacter, "A player must start a practice game.");
				StartGame(input);
				return;
			case "" when !CardSession.Nearby(_actor, true).Any(s => s.Table.Game is not null && _actor.CanSee(s.Anchor)):
				ListGames();
				return;
		}

		SelectTable(input, action is "" or "status" or "join" or "watch" or "unwatch" or "end");
		var game = Table.Game!;
		switch (action)
		{
			case "rules":
				Send(TableGameText.Guide(game.Rules, _actor, _session.PrivateView(_actor) ? null : game.Handling));
				return;
			case "":
			case "status":
			case "actions":
				End(input);
				Send(_session.Status(_actor, action == "actions"));
				return;
			case "watch":
			case "unwatch":
				_session.Spectate(_actor, action == "watch");
				Send(action == "watch" ? $"You follow the game.\n{_session.Status(_actor)}" : "You stop following the game.");
				return;
			case "leave":
				End(input);
				Require(_session.Seat(_actor) is { } && _session.Leave(Seat.Number), "You could not leave that table.");
				Send("You leave the game.");
				return;
		}

		var (canReach, reason) = _actor.CanManipulateItem(_session.Anchor);
		Require(canReach, reason);
		if (action == "join")
		{
			Require(!Table.ByInvitation && GameLedger.Licence(Table, game)?.InvitationOnly != true,
				"This game is by invitation only.");
			Join(_actor);
			return;
		}

		if (action == "end")
		{
			Require(!game.Funded, "You cannot cancel a funded hand. Use game leave to concede.");
			Require(Table.CanClose(_actor.InstanceId, _actor.Body.Id), "Only the dealer or a custodian may end the game.");
			var end = _session.Edit();
			if (game.Rules.UsesDice || game.Lender != 0)
			{
				Require(end.Commit(close: true), CouldNotSave);
			}
			else
			{
				if (game.InProgress)
				{
					end.Layout.CollectPracticeCards();
				}

				end.Layout.Game = null;
				Commit(end);
			}

			Echo(game.InProgress ? "@ cancel|cancels the round without revealing any hands or calls. All counters are returned." :
				game.Stake is null ? "@ end|ends the practice game." : "@ end|ends the game.");
			return;
		}

		Require(_session.Available(_actor), "Use game join to take a seat first.");
		var number = Seat.Number;
		switch (action)
		{
			case "stakes":
				Stakes(input);
				return;
			case "invite":
				Require(Dealer && game.Phase == PracticePhase.Forming &&
				        (Table.Seats.Count < game.Rules.MaximumPlayers || ReplaceableRegular() is not null),
					"Only the dealer may invite players to open seats before a round.");
				var guest = Person(input.SafeRemainingArgument, false);
				Require(_session.Seat(guest) is null, "Choose someone who is not already seated.");
				if (!guest.IsPlayerCharacter)
				{
					Require(Table.Seats.Count < game.Rules.MaximumPlayers, "There is no spare seat for another regular.");
					InviteRegular(guest, game);
					return;
				}

				var request = game.Stake?.Illicit == true ?
					$"join an unlicensed game of {game.Rules.Title}, subject to separate confirmation" :
					game.Stake is null ? $"join a practice game of {game.Rules.Title}" :
					$"join a game of {game.Rules.Title} with proposed stakes, subject to separate confirmation";
				Offer(guest, request, () => Join(guest), true, true);
				return;
			case "lock":
			case "unlock":
				End(input);
				Require(Dealer && game.Phase == PracticePhase.Forming, "Only the dealer may change invitations between rounds.");
				Require(action == "lock" || game.Stake?.Illicit != true, "Return to practice with game stakes off before unlocking.");
				Require(action == "lock" || GameLedger.Licence(Table, game)?.InvitationOnly != true &&
				        GameVenues.Find(Table.Surface)?.Service != GameVenues.Private,
					"The licence here requires invitations.");
				var access = _session.Edit();
				access.Layout.ByInvitation = action == "lock";
				Commit(access);
				_session.Announce(_ => Table.ByInvitation ? "New seats require an invitation." : "New seats are open.");
				return;
			case "trick" or "cut" or "dispute" or "focus" or "exchange":
				Manoeuvre(action, input);
				return;
			case "hand":
				End(input);
				Require(game.Phase == PracticePhase.Choosing && Hand.Cards.Count > 0, "You have no cards in hand.");
				HandleHand("hand", input);
				return;
			case "rematch":
				End(input);
				Require(Dealer && game.Phase == PracticePhase.Finished, "Only the dealer can propose a rematch after a result.");
				Require(!Table.Packs.Any(x => _session.Pack(x).GetItemType<PlayingCardPackGameItemComponent>()?.State.Review == true),
					"Inspect the faces of the disputed packs before another deal.");
				CheckVenue(game, game.Stake?.Unit);
				var next = _session.Edit();
				next.Layout.Game = game.Rematch(next.Layout);
				if (!game.Rules.UsesDice && !TableGameEquipment.Ready(game.Rules, next.Layout, next.Packs,
				    SupervisedPlay.At(next.Layout, next.Layout.Game)))
					throw new InvalidMove("This pack no longer meets the terms. End the game and replace or restore the pack.");
				if (next.Layout.Game.Stake is { Illicit: true } terms &&
				    GamingOperations.Refusal(_session, next.Layout.Game, terms) is { } message)
				{
					throw new InvalidMove(message);
				}
				Commit(next);
				_session.Announce(_ => "New round proposed. Everyone must agree again.");
				return;
		}

		PlayGame(action, input, number);
	}

	private void PlayGame(string action, StringStack input, int number)
	{
		var game = Table.Game!;
		if (action == "ready")
		{
			var house = Match(input, "house");
			var illicit = !house && Match(input, "illicit");
			Require(house == (game.Stake?.Professional == true) &&
			        illicit == (game.Stake is { Illicit: true, Professional: false }),
				"Your confirmation must match the type of game. Review game status first.");
			decimal? maximum = null;
			if (game.Stake is { } stake)
			{
				var currency = _actor.Gameworld.Currencies.Get(stake.Currency);
				Require(currency is not null, "The quoted currency is unavailable.");
				maximum = ReadMoney(currency, input.SafeRemainingArgument);
				Require(maximum == stake.Maximum(game), $"You must explicitly agree to the maximum loss. {_session.Quote(game, _actor)}");
				Require(GameLedger.CanFund(_actor, game, null), "Hold enough of your own coin to cover the maximum loss and make exact change.");
			}
			else
			{
				End(input);
			}

			Require(game.Phase == PracticePhase.Forming, "The round is no longer taking confirmations.");
			Require(Table.Seats.Count >= game.Rules.MinimumPlayers,
				$"This game needs {TableGameText.Seats(game.Rules, _actor)} before anyone confirms.");
			Require(Table.Seats.All(s => _session.Player(s.Number) is { } p && _session.Available(p)),
				"Wait for all players to be present and connected.");
			CheckVenue(game, game.Stake?.Unit);
			Require(_session.Confirm(number, maximum, illicit, house), game.Stake is null
				? "You are already ready or the equipment has changed."
				: "The round could not start. Check confirmations, table permissions and everyone's held coin. No new stake was taken.");
			return;
		}

		if (action == "guess")
		{
			var total = Number(input);
			End(input);
			Require(game.Phase == PracticePhase.Calling && _session.Dice is not null,
				"The table is not taking secret calls.");
			Require(_session.Act(number, PracticeMove.Guess, total),
				"That call is out of range, already locked or out of time. Use game actions.");
			return;
		}

		End(input);
		var move = action switch
		{
			"check" => PracticeMove.Check,
			"bet" => PracticeMove.Bet,
			"match" => PracticeMove.Match,
			"fold" => PracticeMove.Fold,
			_ => throw new InvalidMove("Use game actions for the available decisions or help game for commands.")
		};
		Require(_session.Act(number, move),
			"That is not a legal decision for you now. Use game actions.");
	}
}
