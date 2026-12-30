#nullable enable

using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Cards;

/// <summary>Public rules and a viewer-specific projection. A card face is requested only for a contested showdown.</summary>
internal static class TableGameText
{
	internal static string Seats(TableGameRules rules, IPerceiver voyeur) =>
		rules.MinimumPlayers == rules.MaximumPlayers ? $"{rules.MinimumPlayers.ToString("N0", voyeur)} players" :
			$"{rules.MinimumPlayers.ToString("N0", voyeur)} to {rules.MaximumPlayers.ToString("N0", voyeur)} players";

	internal static string Equipment(TableGameRules rules, IPerceiver voyeur, GameHandling? agreement = null)
	{
		if (rules.UsesDice)
		{
			return $"one {((agreement ?? rules.Opportunities).Loaded ? "matching" : "fair")} set of {rules.Dice.ToString("N0", voyeur)}d{rules.Sides.ToString("N0", voyeur)}";
		}

		var size = (rules.Suits.Count * rules.Ranks.Count).ToString("N0", voyeur);
		var complete = (agreement ?? rules.Opportunities).Mixed ? "full-size" : "complete";
		return $"{rules.Packs.ToString("N0", voyeur)} {complete} {size}-card {(rules.Packs == 1 ? "pack" : "packs")} " +
		       $"({rules.Suits.ListToString()})";
	}

	internal static string Guide(TableGameRules rules, IPerceiver voyeur, GameHandling? agreement = null)
	{
		string N(int n) => n.ToString("N0", voyeur).ColourValue();
		var output = new StringBuilder();
		var handling = agreement ?? rules.Opportunities;
		output.AppendLine($"{rules.Title.ColourName()} for {Seats(rules, voyeur)}. Use {Equipment(rules, voyeur, handling)}.");
		output.AppendLine(SupervisedPlay.Describe(handling, rules.UsesDice));
		if (rules.Demonstration) output.AppendLine("Voluntary demonstration. No stakes, pay or lesson credit.");
		output.AppendLine($"Each player starts with {N(rules.Allowance)} {(rules.Allowance == 1 ? "counter" : "counters")} and puts in {N(rules.Ante)}. " +
		                  "Practice counters have no value and reset each round." +
		                  (rules.Demonstration ? "" : " Coin play requires explicit agreement to the terms."));
		if (rules.UsesDice)
		{
			output.AppendLine($"Everyone secretly calls a total from {N(rules.Dice)} to {N(rules.HighestCall)} with " +
			                  $"{"game guess <total>".ColourCommand()}. You cannot change a call. You may call the same total as another player.");
			output.AppendLine("The last call triggers a single cast. Exact calls share the pot. A miss returns all counters.");
			output.AppendLine($"You have {TimeSpan.FromSeconds(rules.Seconds).Describe(voyeur)} to call. " +
			                  "A timeout or departure before the roll cancels the round without showing the calls.");
		}
		else
		{
			var direction = rules.Clockwise ? "clockwise" : "anticlockwise";
			var lead = rules.RotateLead ? "The lead rotates each round." : "The same player leads again if present.";
			if (!handling.Mixed) output.AppendLine("Each pack must start with its own original cards.");
			if (!handling.Marked) output.AppendLine("Use unmarked cards.");
			output.AppendLine($"Each player gets {N(rules.HandSize)} " +
			                  $"private {(rules.HandSize == 1 ? "card" : "cards")}. Play goes {direction}. {lead}");
			output.AppendLine(rules.Scoring switch
			{
				TableGameScoring.LowTotal => "Add all your cards. The lowest total wins.",
				TableGameScoring.BestSuit => "Add the cards in each suit separately. Your highest single suit total is your score. Highest score wins.",
				_ => "Add all your cards. The highest total wins."
			});
			output.AppendLine(rules.Ranks.Select(rank => $"{rank.Name} {N(rank.Points)}").ListToCommaSeparatedValues() + ".");
			if (rules.Bet > 0)
			{
				output.AppendLine($"Check or bet {N(rules.Bet)}. Once someone bets, everyone else must match or fold, " +
				                  "including anyone who checked earlier. No raises. An unmatched bet goes back.");
			}
			else
			{
				output.AppendLine("Check in turn to show down. There is no additional bet.");
			}

			output.AppendLine("Only competing hands show at showdown. A sole survivor wins without showing. Ties split the pot.");
			output.AppendLine($"Each turn lasts {TimeSpan.FromSeconds(rules.Seconds).Describe(voyeur)}. " +
			                  "A timeout checks if free and folds if facing a bet. Leaving forfeits the hand.");
		}

		output.Append(rules.Demonstration ? "Use game ready for the demonstration." :
			"Use game ready for practice or game ready <maximum loss> for stakes. A change of players clears all confirmations.");
		return output.ToString();
	}

	internal static string Actions(PracticeGame game, int? viewer, bool dealer, bool invitation, IPerceiver voyeur,
		bool watching = false, bool holdingCards = false, bool regularCanYield = false)
	{
		var player = game.Players.Find(x => x.Number == viewer);
		if (player is null)
		{
			var follow = watching ? "game unwatch to stop following play" : "game watch to follow play";
			return game.Phase == PracticePhase.Forming && !invitation &&
			       (game.Players.Count < game.Rules.MaximumPlayers || regularCanYield)
				? $"Use game join to take a seat or {follow}." : $"Use {follow}.";
		}

		if (game.Phase == PracticePhase.Finished)
		{
			return dealer ? "Use game rematch for a fresh round or game end to finish." :
				"Only the dealer can start another round. Use game leave to step away.";
		}

		if (game.Phase == PracticePhase.Forming)
		{
			if (game.Players.Count < game.Rules.MinimumPlayers)
			{
				return dealer ? "Use game invite <person> to fill the table." : "Waiting for more players.";
			}

			return player.Ready ? "You are ready. Waiting for the other players." : game.Stake is not null ?
				"Hold your own coin and confirm the maximum loss for this hand." :
				"Use game rules to review the terms, then game ready to agree to this round.";
		}

		if (player.Folded)
		{
			return "You are out of this hand.";
		}

		if (game.Phase == PracticePhase.Calling)
		{
			return player.Call is { } call ? $"Your secret call is {call.ToString("N0", voyeur).ColourValue()}. It is locked." :
				$"Use {"game guess <total>".ColourCommand()} from {game.Rules.Dice.ToString("N0", voyeur)} to {game.Rules.HighestCall.ToString("N0", voyeur)}.";
		}

		if (game.Turn != viewer)
		{
			return holdingCards ? $"Waiting for seat {game.Turn!.Value.ToString("N0", voyeur)}." :
				"Use game hand to look at your cards.";
		}

		var prompt = holdingCards ? "Your turn. Use " : "Your turn. Use game hand to look, then ";
		return prompt + game.Actions(player.Number)
			.Select(move => $"game {move.DescribeEnum().ToLowerInvariant()}".ColourCommand()).ListToString(conjunction: "or ") + ".";
	}

	internal static string Counters(CounterShare share, IPerceiver voyeur)
	{
		var whole = share.Numerator / share.Divisor;
		var remainder = share.Numerator % share.Divisor;
		if (remainder == 0)
		{
			return whole.ToString("N0", voyeur);
		}

		var divisor = share.Divisor;
		for (var factor = remainder; factor > 1; factor--)
		{
			if (remainder % factor == 0 && divisor % factor == 0)
			{
				remainder /= factor;
				divisor /= factor;
				break;
			}
		}

		var fraction = $"{remainder.ToString("N0", voyeur)}/{divisor.ToString("N0", voyeur)}";
		return whole > 0 ? $"{whole.ToString("N0", voyeur)} {fraction}" : fraction;
	}

	internal static string Report(PracticeGame game, int? viewer, Func<int, string> name,
		Func<Guid, string> face, IPerceiver voyeur)
	{
		string N(int n) => n.ToString("N0", voyeur).ColourValue();
		var output = new StringBuilder();
		var kind = game.Stake is null ? "practice " : "";
		var awards = game.Phase == PracticePhase.Finished ? game.Stake?.Awards(game) : null;
		if (game.Phase == PracticePhase.Forming)
		{
			output.AppendLine($"{Seats(game.Rules, voyeur)}. Each starts with {N(game.Rules.Allowance)} {(game.Stake is null ? "free practice " : "")}" +
			                  $"{(game.Rules.Allowance == 1 ? "counter" : "counters")}. Ante {N(game.Rules.Ante)}." +
			                  (game.Rules.Bet > 0 ? $" Optional bet {N(game.Rules.Bet)}." : ""));
		}
		else if (game.InProgress)
		{
			output.AppendLine($"Pot {N(game.Pot)} {kind}counters. " + (game.Turn is { } turn
				? $"Seat {N(turn)} to {(game.Betting ? "match or fold" : "act")}."
				: $"Waiting for {N(game.Pending.Count)} secret {(game.Pending.Count == 1 ? "call" : "calls")}."));
		}
		else
		{
			if (game.Roll.Length > 0)
			{
				output.AppendLine($"The dice show {game.Roll.Select(N).ListToString()}, totalling {N(game.Roll.Sum())}.");
			}

			output.AppendLine(game.Result switch
			{
				PracticeResult.Miss => "Nobody called the total. All counters returned.",
				PracticeResult.Cancelled => "Round cancelled. All counters returned. Calls stay secret.",
				PracticeResult.Uncontested => "An uncontested win. No cards shown.",
				PracticeResult.Showdown => "Showdown.",
				_ => "Exact call."
			});
			if (game.Unmatched > 0)
			{
				output.AppendLine($"Unmatched bet of {N(game.Unmatched)} returned to the bettor.");
			}

			var winners = game.Players.Where(p => p.Winner).Select(p => N(p.Number)).ToList();
			if (winners.Count > 0)
			{
				output.AppendLine((winners.Count == 1 ? $"Seat {winners[0]} wins" : $"Seats {winners.ListToString()} share") +
				                  $" the pot of {N(game.Pot - game.Unmatched)} {kind}counters.");
			}
		}

		foreach (var player in game.Players)
		{
			output.Append($"  {N(player.Number)}. {name(player.Number)}");
			if (game.Phase == PracticePhase.Forming)
			{
				output.Append(player.Ready ? " - ready" : " - deciding");
			}
			else if (player.Folded)
			{
				output.Append(" - folded");
			}
			else if (game.Phase == PracticePhase.Calling)
			{
				output.Append(player.Call.HasValue ? " - locked" : " - deciding");
			}
			else if (game.Phase == PracticePhase.Choosing)
			{
				output.Append(player.AddedBet ? " - bet covered" : game.Pending.Contains(player.Number) ? " - waiting" : " - checked");
			}
			else if (game.Result == PracticeResult.Showdown)
			{
				var score = player.Score!.Value;
				output.Append($" - {player.Shown.Select(face).ListToString()} ({N(score)} {(score == 1 ? "point" : "points")})");
			}
			else if (game.Roll.Length != 0 && player.Call is { } call)
			{
				output.Append($" - called {N(call)}");
			}

			if (awards is not null)
			{
				output.Append($" - return {game.Stake!.Money(voyeur.Gameworld, awards[player.Number]).ColourValue()}");
			}
			else if (game.Phase == PracticePhase.Finished)
			{
				var balance = game.Balance(player);
				var verb = player.Number == viewer ? "finish" : "finishes";
				var unit = balance.Numerator == balance.Divisor ? "counter" : "counters";
				output.Append($" - {verb} with {Counters(balance, voyeur).ColourValue()} {unit}");
			}

			output.AppendLine();
		}

		return output.ToString().TrimEnd();
	}
}
