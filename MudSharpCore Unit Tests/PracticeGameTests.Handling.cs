#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Commands.Modules;
using MudSharp.Framework;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

public partial class PracticeGameTests
{
	private static TableGameRules Handled => TableGameRules.Flusso() with
	{
		Handling = new GameHandling(GameSupervision.Handled, GameHandling.Cards, Deal: true, Marked: true)
	};

	[TestMethod]
	public void Handling_BuilderSettingsAndUnknownLimitsFailClosed()
	{
		Assert.AreEqual(GameHandling.Protected, SupervisedPlay.Decode(null));
		Assert.AreEqual(GameHandling.Protected, SupervisedPlay.Decode("<bad>"));
		Assert.AreEqual(GameHandling.Protected, SupervisedPlay.Decode("<Handling v='1' mode='Observed'/>"));
		Assert.IsNull(SupervisedPlay.Parse(new StringStack("observed switch")));
		Assert.IsNull(SupervisedPlay.Parse(new StringStack("handled cast favour loaded")));
		Assert.IsNull(SupervisedPlay.Parse(new StringStack("handled second")));
		Assert.IsNull(SupervisedPlay.Parse(new StringStack("protected extra")));
		Assert.IsNull(SupervisedPlay.Parse(new StringStack("observed fraud 11")));
		var policy = SupervisedPlay.Parse(new StringStack("handled mark switch marked passive fraud 11"), true);
		Assert.AreEqual(new GameHandling(GameSupervision.Handled, GameTrick.Mark | GameTrick.Switch,
			Intervene: false, Marked: true, FraudLaw: 11), policy);
		var lesson = GameRulesGameItemComponentProto.Edit(TableGameRules.LastCup(), "demonstration", new StringStack("on"))!;
		Assert.IsNull(lesson.Error);
		Assert.IsTrue(lesson.Demonstration);
		var table = Open(lesson, 2, false)[77].Table!;
		Assert.ThrowsExactly<InvalidOperationException>(() => table.Game!.Quote(House, table));
	}

	[TestMethod]
	public void Choice_OneActionOrFocusPerSeat_ChangedTermsDiscardReadinessAttentionAndPlans()
	{
		var packs = Open(Handled, 2, false);
		var table = packs[77].Table!;
		var game = table.Game!;
		Assert.IsFalse(game.CanFocus(1, 1));
		Assert.IsTrue(game.CanAttempt(1, GameTrick.Glimpse, Now));
		Assert.IsFalse(game.CanAttempt(1, GameTrick.Mark, Now));
		Assert.IsTrue(game.CanFocus(2, 1));
		game.At(1)!.Trick = new TrickIntent(GameTrick.Glimpse, 2, 2, 102, 0);
		game.At(2)!.Focus = 1;
		Assert.IsFalse(game.CanFocus(1, 2));
		Assert.IsFalse(game.CanAttempt(2, GameTrick.Glimpse, Now));
		Assert.IsTrue(game.Ready(1, table, packs, Now));
		table = Reload(packs);
		game = table.Game!;
		Assert.AreEqual(1, game.At(2)!.Focus);
		Assert.IsTrue(game.At(1)!.Trick!.Addresses(table.Seats[1]));
		Assert.IsFalse(game.At(1)!.Trick!.Addresses(table.Seats[1] with { Body = 104 }));
		var copy = table.Copy();
		copy.Game!.ApplyHandling(copy, GameHandling.Observed);
		Assert.IsTrue(GamingWork.NeedsNewCheck(table, copy, false, false));
		Assert.IsTrue(copy.Game.Players.All(p => p.Focus == 0 && !p.TrickSpent && !p.Ready));
		Assert.IsTrue(table.Game!.At(1)!.Ready);
		game.Depart(table.Seats[1], table, packs, Now);
		Assert.IsFalse(game.At(1)!.TrickSpent);
		Assert.IsFalse(game.At(1)!.Ready);
	}

	[TestMethod]
	public void FirstDecision_ExpiryAndReopenedBetAreNotSecondOpportunities()
	{
		var packs = Open(Handled, 2);
		var table = packs[77].Table!;
		var game = table.Game!;
		Assert.IsTrue(game.CanAttempt(1, GameTrick.Switch, Now));
		Assert.IsFalse(game.CanAttempt(2, GameTrick.Switch, Now));
		Assert.IsFalse(game.CanAttempt(1, GameTrick.Switch, game.Deadline!.Value));
		Assert.IsFalse(game.CanAttempt(1, GameTrick.Glimpse, Now));
		Assert.IsTrue(game.Decide(1, PracticeMove.Check, table, packs, Now));
		game.At(2)!.Trick = new TrickIntent(GameTrick.Mark, 0, 0, 0, 2, TrickResult.Missed);
		Assert.IsFalse(game.CanAttempt(2, GameTrick.Switch, Now));
		Assert.IsTrue(game.Decide(2, PracticeMove.Bet, table, packs, Now));
		table = Reload(packs);
		Assert.AreEqual(1, table.Game!.Turn);
		Assert.IsFalse(table.Game.CanAttempt(1, GameTrick.Palm, Now));
		Assert.AreEqual(TrickResult.Missed, table.Game.At(2)!.Trick!.Result);
		Assert.IsTrue(table.Game.Expire(table, packs, table.Game.Deadline!.Value));
		Conserved(table.Game);
	}

	[TestMethod]
	public void Handling_SubstitutionSurvivesSaveAndSettlement_AndFailedOrStoppedAttemptsLeaveBothGripsAlone()
	{
		foreach (var result in new[] { TrickResult.Completed, TrickResult.Missed, TrickResult.Stopped })
		{
			var packs = Open(Handled, 2, false);
			var pack = packs[77];
			var table = pack.Table!;
			table.ByInvitation = true;
			var game = table.Game!;
			var terms = House with { Unit = 6, Unlicensed = House.Unlicensed! with { House = House.Unlicensed!.House! with { Fee = 1 } } };
			game.Quote(terms, table);
			Assert.IsTrue(game.Ready(1, table, packs, Now, 13, false, true));
			Assert.IsTrue(game.Ready(2, table, packs, Now, 13, false, true));
			PlayingCard Get(string name) => pack.Cards.Single(x => x.Face.Name == name);
			var seven = Get("seven of swords");
			Arrange(pack, Get("knight of cups"), Get("five of cups"), seven,
				Get("king of coins"), Get("seven of coins"), Get("six of coins"));
			var spare = CardPackState.Print(PlayingCardPattern.Italian());
			var knave = spare.Cards.Single(x => x.Face.Name == "knave of cups");
			spare.Cards.Remove(knave);
			var held = knave;
			game.At(1)!.Trick = new TrickIntent(GameTrick.Switch, 0, 0, 0, 3, result);
			game.At(2)!.Sights = [new GameSight(1, seven.Face, "glimpse")];
			if (result == TrickResult.Completed)
			{
				held = CardMoves.Extract(pack, table.Hand(table.Seats[0]), 2, knave)!;
				Assert.IsFalse(table.AccountsFor(packs), "An undeclared transfer cannot pass the inventory check.");
				game.Seal(packs);
			}

			table = Reload(packs);
			game = table.Game!;
			Assert.AreEqual(seven.Face, game.At(2)!.Sights.Single().Face);
			Assert.AreEqual(result == TrickResult.Completed ? seven : knave, held);
			Assert.IsFalse(game.CanAttempt(1, GameTrick.Switch, Now));
			Assert.IsTrue(game.Decide(1, PracticeMove.Bet, table, packs, Now));
			Assert.IsTrue(game.Decide(2, PracticeMove.Match, table, packs, Now));
			game = Reload(packs).Game!;
			Assert.AreEqual(23, game.At(2)!.Score);
			Assert.AreEqual(result == TrickResult.Completed ? 25 : 15, game.At(1)!.Score);
			Assert.AreEqual(24m, terms.Awards(game)[result == TrickResult.Completed ? 1 : 2]);
			Assert.AreEqual(2m, terms.Earned(game));
			Assert.AreEqual(26m, terms.Awards(game).Values.Sum() + terms.Earned(game));
			Assert.AreEqual(80, packs[77].Cards.Concat(spare.Cards).Append(held).Select(x => x.Id).Distinct().Count());
			Assert.IsFalse(game.Discrepancy);
			var report = CardSession.Examine(Viewer, packs[77], PlayingCardPattern.Italian(), true);
			Assert.AreEqual(result == TrickResult.Completed, report.Irregular);
			Assert.IsFalse(CardSession.Examine(Viewer, packs[77], PlayingCardPattern.Italian(), false).Irregular);
			if (result == TrickResult.Completed)
			{
				StringAssert.Contains(report.Text, "missing 1 seven of swords");
				StringAssert.Contains(report.Text, "extra 1 knave of cups");
			}
		}
	}

	[TestMethod]
	public void DuplicateExposedAtShowdownOnly_ReviewFollowsPhysicalPackAndCannotCancelSettlement()
	{
		foreach (var fold in new[] { false, true })
		{
			var packs = Open(Handled, 2);
			var pack = packs[77];
			var table = pack.Table!;
			var game = table.Game!;
			var duplicate = CardPackState.Print(PlayingCardPattern.Italian()).Cards.Single(x =>
				x.Face == pack.Cards.Single(c => c.Id == table.Hand(table.Seats[1]).Cards[0].Id).Face);
			Assert.IsNotNull(CardMoves.Extract(pack, table.Hand(table.Seats[0]), 0, duplicate));
			game.At(1)!.Trick = new TrickIntent(GameTrick.Switch, 0, 0, 0, 1, TrickResult.Completed);
			game.Seal(packs);
			Assert.IsTrue(game.Decide(1, PracticeMove.Bet, table, packs, Now));
			Assert.IsTrue(game.Decide(2, fold ? PracticeMove.Fold : PracticeMove.Match, table, packs, Now));
			table = Reload(packs);
			Assert.AreEqual(!fold, table.Game!.Discrepancy);
			Assert.AreEqual(!fold, packs[77].Review);
			Assert.AreEqual(fold ? 0 : 3, table.Game.At(2)!.Shown.Length);
			Assert.IsFalse(PracticeGame.DuplicateShown(Handled with { Packs = 2 }, [duplicate.Face, duplicate.Face]));
			table.PackUp(packs);
			var closed = CardPackState.Load(packs[77].Save());
			Assert.AreEqual(!fold, closed.Review);
			Assert.AreEqual(40, closed.Cards.Count);
			Assert.IsFalse(TableGameEquipment.Admits(Handled, closed, GameHandling.Protected));
			Assert.AreEqual(fold, TableGameEquipment.Admits(Handled, closed, Handled.Handling with { Mixed = true }));
			Conserved(table.Game);
		}
	}

	[TestMethod]
	public void StockCard_RemainsOutsideScoringHand_ExchangeTimeoutAndDepartureReturnItExactlyOnce()
	{
		foreach (var action in new[] { "exchange", "departure", "timeout" })
		{
			var packs = Open(Handled, 3);
			var table = packs[77].Table!;
			var game = table.Game!;
			var hidden = table.Stock.Cards.First().Id;
			var player = game.At(1)!;
			player.Trick = new TrickIntent(GameTrick.Palm, 0, 0, 0, 0, TrickResult.Completed);
			Assert.IsTrue(game.Conceal(table, player));
			Assert.IsFalse(game.Conceal(table, player));
			table = Reload(packs);
			game = table.Game!;
			Assert.AreEqual(3, table.Hand(table.Seats[0]).Cards.Count);
			Assert.IsFalse(game.ExchangeSleeve(table, 1, 3, Now));
			Assert.IsFalse(game.ExchangeSleeve(table, 2, 0, Now));
			Assert.IsFalse(game.ExchangeSleeve(table, 1, 1, game.Deadline!.Value));
			switch (action)
			{
				case "exchange":
					Assert.IsTrue(game.ExchangeSleeve(table, 1, 1, Now));
					Assert.IsFalse(game.ExchangeSleeve(table, 1, 2, Now));
					Assert.AreEqual(hidden, table.Hand(table.Seats[0]).Cards[1].Id);
					Assert.IsTrue(game.Decide(1, PracticeMove.Check, table, packs, Now));
					break;
				case "departure":
					game.Depart(table.Seats[0], table, packs, Now);
					break;
				default:
					Assert.IsTrue(game.Expire(table, packs, game.Deadline!.Value));
					break;
			}
			table = Reload(packs);
			Assert.IsNull(table.Game!.At(1)!.Sleeve);
			Assert.AreEqual(1, table.Groups.Sum(g => g.Cards.Count(c => c.Id == hidden)));
			while (table.Game.InProgress)
			{
				Assert.IsTrue(table.Game.Decide(table.Game.Turn!.Value, PracticeMove.Check, table, packs, Now));
			}
			Assert.AreEqual(40, Reload(packs).Stock.Cards.Count);
		}
	}

	[TestMethod]
	public void Dealing_CustodyOppositionAndVoluntaryCut_OrderKnownBeforeConfirmationOnly()
	{
		var packs = Open(Handled, 3, false);
		var table = packs[77].Table!;
		var game = table.Game!;
		Assert.AreEqual(1, game.Handler);
		Assert.IsFalse(game.CanAttempt(2, GameTrick.FalseShuffle, Now));
		Assert.IsTrue(game.CanAttempt(1, GameTrick.FalseShuffle, Now));
		Assert.IsFalse(game.Cut(1));
		Assert.IsTrue(game.Cut(2));
		Assert.IsFalse(game.Cut(3));
		Assert.IsFalse(game.CanAttempt(1, GameTrick.SecondDeal, Now));
		Assert.IsTrue(game.Ready(2, table, packs, Now));
		Assert.AreEqual(2, Reload(packs).Game!.CutBy);
		table = packs[77].Table!;
		game = table.Game!;
		game.SetRoster(table, 2);
		Assert.AreEqual(0, game.CutBy);
		Assert.IsTrue(game.Ready(2, table, packs, Now));
		Assert.IsFalse(game.CanAttempt(1, GameTrick.SecondDeal, Now));
		game.SetRoster(table, 2);
		var first = table.Stock.Cards[0];
		var second = table.Stock.Cards[1];
		table.Stock.Cards[0] = first with { Up = true };
		game.At(1)!.Trick = new TrickIntent(GameTrick.SecondDeal, 2, 2, 102, 0);
		Assert.IsTrue(game.Ready(1, table, packs, Now));
		Assert.IsTrue(game.Ready(2, table, packs, Now));
		var calls = 0;
		Assert.IsTrue(game.Ready(3, table, packs, Now, beforeDeal: () =>
		{
			calls++;
			game.At(1)!.Trick = game.At(1)!.Trick! with { Result = TrickResult.Completed };
		}));
		table = Reload(packs);
		Assert.AreEqual(1, calls);
		Assert.AreEqual(second.Id, table.Hand(table.Seats[1]).Cards[0].Id);
		Assert.AreEqual(first.Id, table.Hand(table.Seats[2]).Cards[0].Id);
		Assert.IsTrue(table.Hand(table.Seats[1]).Cards.All(x => !x.Up));
	}

	[TestMethod]
	public void Dice_OneCasterAndOneLockedFavour_NoRerollOnRestart_OrStackingWithWeights()
	{
		var rules = TableGameRules.Zara() with
		{
			Handling = new GameHandling(GameSupervision.Handled, GameTrick.Favour, Cast: true)
		};
		var labels = new[] { "1", "2", "3", "4", "5", "6" };
		Assert.IsFalse(TableGameEquipment.Matches(rules, 3, labels, false));
		Assert.IsTrue(TableGameEquipment.Matches(rules, 3, labels, false, new GameHandling(GameSupervision.Handled, Loaded: true)));
		var game = new PracticeGame(21, 1, rules);
		var table = CardTable.OpenDice(12, 0, 22, 1, 101, 88, game);
		table.Join(2, 102);
		game.SetRoster(table);
		var empty = new Dictionary<long, CardPackState>();
		foreach (var seat in table.Seats) Assert.IsTrue(game.Ready(seat.Number, table, empty, Now));
		Assert.IsTrue(game.CanAttempt(1, GameTrick.Favour, Now));
		Assert.IsFalse(game.CanAttempt(2, GameTrick.Favour, Now));
		game.At(1)!.Trick = new TrickIntent(GameTrick.Favour, 0, 0, 0, 4);
		var calls = 0;
		int Cast()
		{
			calls++;
			if (calls == 1)
			{
				game.At(1)!.Trick = game.At(1)!.Trick! with { Result = TrickResult.Completed };
				return 4;
			}
			return 3;
		}
		Assert.IsTrue(game.Guess(1, 10, Now, Cast));
		Assert.IsFalse(game.CanAttempt(1, GameTrick.Favour, Now));
		table = CardTable.Load(table.Save());
		Assert.IsTrue(table.AccountsFor(empty));
		game = table.Game!;
		Assert.IsFalse(game.Guess(2, 19, Now, Cast));
		Assert.AreEqual(0, calls);
		Assert.IsTrue(game.Guess(2, 11, Now, Cast));
		table = CardTable.Load(table.Save());
		Assert.IsTrue(table.AccountsFor(empty));
		game = table.Game!;
		Assert.IsFalse(game.Guess(2, 10, Now, Cast));
		Assert.AreEqual(3, calls);
		Assert.IsTrue(game.At(1)!.Winner);
		Assert.AreEqual(TrickResult.Completed, game.At(1)!.Trick!.Result);
		CollectionAssert.AreEqual(new[] { 4, 3, 3 }, game.Roll);
	}

	[TestMethod]
	public void LoadedThrow_OnlyOneDieGetsTheExistingCheatMultiplier()
	{
		double Chance(int degrees)
		{
			var multiplier = DiceGameItemComponent.FavourMultiplier(degrees);
			var weights = from first in Enumerable.Range(1, 6)
			              from second in Enumerable.Range(1, 6)
			              from third in Enumerable.Range(1, 6)
			              where first + second + third == 11
			              select first == 4 ? multiplier : 1.0;
			return weights.Sum() / ((5 + multiplier) * 36);
		}
		Assert.AreEqual(0.125, Chance(0), 0.000001);
		Assert.AreEqual(1.2, DiceGameItemComponent.FavourMultiplier(1));
		Assert.AreEqual(1.5, DiceGameItemComponent.FavourMultiplier(2));
		Assert.AreEqual(2.75, DiceGameItemComponent.FavourMultiplier(3));
		Assert.AreEqual(0.1344, Chance(3), 0.00005);
	}

	[TestMethod]
	public void KnownBack_OnlyAnUnambiguousPriorAssociationCanSuggestAFace()
	{
		var ace = new PlayingCardFace("ace", "coins");
		var six = new PlayingCardFace("six", "cups");
		Assert.IsNull(CardSession.Recognise("nick", ["nick"], []));
		Assert.IsNull(CardSession.Recognise("nick", ["nick"], [("crease", ace)]));
		Assert.IsNull(CardSession.Recognise("nick", ["nick", "nick"], [("nick", ace)]));
		Assert.IsNull(CardSession.Recognise("nick", ["nick"], [("nick", ace), ("nick", six)]));
		Assert.AreEqual(ace, CardSession.Recognise("nick", ["nick", "crease"], [("nick", ace)]));
	}

	[TestMethod]
	public void Observation_OneOpposedResult_DistinguishesUncertainAttemptAndCompletedExchange()
	{
		Assert.IsFalse(StealthModule.ClearManagedObservation(Outcome.Pass, Outcome.MajorPass, false));
		Assert.IsTrue(StealthModule.ClearManagedObservation(Outcome.Pass, Outcome.MajorPass, true));
		Assert.IsTrue(StealthModule.ClearManagedObservation(Outcome.MinorPass, Outcome.MajorPass, false));
		Assert.IsFalse(StealthModule.ClearManagedObservation(Outcome.MajorPass, Outcome.MajorPass, true));
		Assert.IsTrue(StealthModule.ClearManagedObservation(Outcome.Fail, Outcome.Pass, false));
		Assert.AreEqual(CardSession.Observation(GameTrick.Mark, false, TrickResult.Missed),
			CardSession.Observation(GameTrick.Switch, false, TrickResult.Completed));
		StringAssert.Contains(CardSession.Observation(GameTrick.Switch, true, TrickResult.Stopped), "intervened");
		StringAssert.Contains(CardSession.Observation(GameTrick.Switch, true, TrickResult.Completed), "exchange");
	}

	[TestMethod]
	public void TableGuide_ShowsTheActualAgreementAndOnlyOffersCutsToEligiblePlayers()
	{
		var stock = TableGameText.Guide(Handled, Viewer);
		StringAssert.Contains(stock, "marked cards accepted");
		StringAssert.Contains(stock, "false shuffle, second deal");
		Assert.IsFalse(stock.Contains("Use unmarked cards", StringComparison.Ordinal));

		var narrowed = TableGameText.Guide(Handled, Viewer, GameHandling.Protected);
		StringAssert.Contains(narrowed, "Protected play");
		StringAssert.Contains(narrowed, "Use unmarked cards");
		Assert.IsFalse(narrowed.Contains("Possible handling", StringComparison.Ordinal));

		var packs = Open(Handled, 2, false);
		var table = packs[77].Table!;
		var game = table.Game!;
		Assert.IsFalse(game.CanCut(1));
		Assert.IsTrue(game.CanCut(2));
		Assert.IsTrue(game.Ready(2, table, packs, Now));
		Assert.IsFalse(game.CanCut(2));
		Assert.IsFalse(game.Cut(2));
		Assert.IsTrue(game.Ready(1, table, packs, Now));
		Assert.IsFalse(game.CanCut(2));
	}

	[TestMethod]
	public void Recovery_RejectsInvalidTargetsTimingsAndInventedKnowledge()
	{
		var packs = Open(Handled, 2, false);
		var table = packs[77].Table!;
		var game = table.Game!;
		var first = game.At(1)!;
		var glimpse = new TrickIntent(GameTrick.Glimpse, 2, 2, 102, 0);
		foreach (var invalid in new[]
		         {
			         glimpse with { Target = 0, Actor = 0, Body = 0 },
			         glimpse with { Target = 1, Actor = 1, Body = 101 },
			         glimpse with { Actor = 3 }, glimpse with { Body = 101 },
			         glimpse with { Position = 1 }, glimpse with { Kind = GameTrick.SecondDeal },
			         glimpse with { Kind = GameTrick.Glimpse | GameTrick.Signal },
			         glimpse with { Result = TrickResult.Completed },
			         new TrickIntent(GameTrick.FalseShuffle, 2, 2, 102, 0)
		         })
		{
			first.Trick = invalid;
			Assert.IsFalse(table.AccountsFor(packs), invalid.ToString());
		}

		first.Trick = new TrickIntent(GameTrick.SecondDeal, 1, 1, 101, 0);
		Assert.IsTrue(table.AccountsFor(packs));
		first.Trick = null;
		Assert.IsTrue(game.Ready(1, table, packs, Now));
		Assert.IsTrue(game.Ready(2, table, packs, Now));
		first.Trick = new TrickIntent(GameTrick.Mark, 0, 0, 0, 4, TrickResult.Completed);
		Assert.IsFalse(table.AccountsFor(packs));
		first.Trick = null;
		first.Sights = [new GameSight(2, packs[77].Cards[0].Face, "private hand")];
		Assert.IsFalse(table.AccountsFor(packs));
		first.Sights = [];
		Assert.IsTrue(table.AccountsFor(packs));
	}

	[TestMethod]
	public void Showdown_RevalidatesPublishedScoresAndWinningSeatsAgainstActualCards()
	{
		var packs = Open(Handled, 2);
		var table = packs[77].Table!;
		Assert.IsTrue(table.Game!.Decide(1, PracticeMove.Check, table, packs, Now));
		Assert.IsTrue(table.Game.Decide(2, PracticeMove.Check, table, packs, Now));
		table = Reload(packs);
		var first = table.Game!.At(1)!;
		first.Score++;
		Assert.IsFalse(table.AccountsFor(packs));
		first.Score--;
		first.Winner = !first.Winner;
		Assert.IsFalse(table.AccountsFor(packs));
		first.Winner = !first.Winner;
		Assert.IsTrue(table.AccountsFor(packs));
	}

	[TestMethod]
	public void TargetDeparture_LeavesOnlyTheObservedFaceAndNeverExposesTheFoldedHand()
	{
		var packs = Open(Handled, 3);
		var table = packs[77].Table!;
		var game = table.Game!;
		var recipient = table.Seats[1];
		var seen = packs[77].Cards.Single(c => c.Id == table.Hand(recipient).Cards[0].Id).Face;
		game.At(1)!.Trick = new TrickIntent(GameTrick.Glimpse, 2, 2, 102, 0, TrickResult.Completed);
		game.At(1)!.Sights = [new GameSight(2, seen, "glimpse")];
		game.Depart(recipient, table, packs, Now);
		table = Reload(packs);
		Assert.IsFalse(table.Seats.Any(s => s.Number == 2));
		Assert.AreEqual(seen, table.Game!.At(1)!.Sights.Single().Face);
		Assert.IsFalse(table.Game.CanAttempt(1, GameTrick.Mark, Now));
		Assert.IsTrue(table.Game.Decide(1, PracticeMove.Check, table, packs, Now));
		Assert.IsTrue(table.Game.Decide(3, PracticeMove.Check, table, packs, Now));
		table = Reload(packs);
		Assert.IsEmpty(table.Game!.At(2)!.Shown);
		Assert.IsNull(table.Game.At(2)!.Score);
		Assert.AreEqual(seen, table.Game.At(1)!.Sights.Single().Face);
		Assert.IsEmpty(table.Game.At(3)!.Sights);
	}

	[TestMethod]
	public void Cancellation_AQueuedFavourDoesNotCastOnDepartureOrAfterRecovery()
	{
		var game = new PracticeGame(42, 1, TableGameRules.Zara() with
		{
			Handling = new GameHandling(GameSupervision.Handled, GameTrick.Favour, Cast: true)
		});
		var table = CardTable.OpenDice(12, 0, 22, 1, 101, 88, game);
		table.Join(2, 102);
		game.SetRoster(table);
		var empty = new Dictionary<long, CardPackState>();
		foreach (var seat in table.Seats) Assert.IsTrue(game.Ready(seat.Number, table, empty, Now));
		game.At(1)!.Trick = new TrickIntent(GameTrick.Favour, 0, 0, 0, 4);
		Assert.IsTrue(game.Guess(1, 11, Now, () => throw new InvalidOperationException("Premature cast.")));
		game.Depart(table.Seats[1], table, empty, Now);
		table = CardTable.Load(table.Save());
		Assert.IsTrue(table.AccountsFor(empty));
		Assert.AreEqual(PracticeResult.Cancelled, table.Game!.Result);
		Assert.IsEmpty(table.Game.Roll);
		Assert.IsTrue(table.Game.Players.All(p => !p.Call.HasValue));
		Assert.AreEqual(TrickResult.Lost, table.Game.At(1)!.Trick!.Result);
		Assert.IsFalse(table.Game.Guess(2, 10, Now, () => throw new InvalidOperationException("Late cast.")));
	}

	[TestMethod]
	public void TwoPackShowdown_TwoGenuineIdenticalFacesRemainLegalAcrossRecovery()
	{
		var one = CardPackState.Print(PlayingCardPattern.Italian());
		var two = CardPackState.Print(PlayingCardPattern.Italian());
		var table = CardTable.Open(10, 0, 0, 11, 12, 77, one);
		table.Admit(table.Join(22, 23), 78, two, "blue");
		var packs = new Dictionary<long, CardPackState> { [77] = one, [78] = two };
		var game = new PracticeGame(42, 1, Handled with { Packs = 2 });
		table.Game = game;
		game.SetRoster(table);
		Assert.AreEqual(0, game.Handler);
		Assert.IsFalse(game.CanAttempt(1, GameTrick.SecondDeal, Now));
		Assert.IsTrue(game.Ready(1, table, packs, Now));
		Assert.IsTrue(game.Ready(2, table, packs, Now));
		table.Stock.Cards.Clear();
		for (var index = 0; index < 2; index++)
		{
			var pack = index == 0 ? one : two;
			var hand = table.Hand(table.Seats[index]);
			hand.Cards.Clear();
			hand.Cards.AddRange(pack.Cards.Take(3).Select(c => new PlacedCard(c.Id)));
			table.Stock.Cards.AddRange(pack.Cards.Skip(3).Select(c => new PlacedCard(c.Id)));
		}

		Assert.IsTrue(game.Decide(1, PracticeMove.Check, table, packs, Now));
		Assert.IsTrue(game.Decide(2, PracticeMove.Check, table, packs, Now));
		table = Reload(packs);
		Assert.IsTrue(table.Game!.Players.All(p => p.Winner));
		Assert.IsFalse(table.Game.Discrepancy);
		Assert.IsTrue(packs.Values.All(p => !p.Review));
		Assert.AreEqual(80, table.Stock.Cards.Count);
	}
}
