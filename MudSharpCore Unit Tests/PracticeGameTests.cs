#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Framework;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;

namespace MudSharp_Unit_Tests;

[TestClass]
public partial class PracticeGameTests
{
	private static readonly DateTime Now = new(2045, 3, 9, 10, 20, 30, DateTimeKind.Utc);
	private static readonly IPerceiver Viewer = Mock.Of<IPerceiver>();

	private sealed class MidpointRandom : Random
	{
		public override int Next(int maxValue) => maxValue / 2;
	}

	private static Dictionary<long, CardPackState> Open(TableGameRules rules, int count, bool deal = true)
	{
		var pack = CardPackState.Print(PlayingCardPattern.Italian());
		var table = CardTable.Open(12, 0, 22, 1, 101, 77, pack);
		var packs = new Dictionary<long, CardPackState> { [77] = pack };
		for (var n = 2; n <= count; n++)
		{
			table.Join(n, 100 + n);
		}

		var game = new PracticeGame(8, 5, rules);
		table.Game = game;
		game.SetRoster(table);
		if (deal)
		{
			foreach (var seat in table.Seats)
			{
				Assert.IsTrue(game.Ready(seat.Number, table, packs, Now));
			}
		}

		Assert.IsTrue(table.AccountsFor(packs));
		return packs;
	}

	private static CardTable OpenDice(int count)
	{
		var game = new PracticeGame(40, 3, TableGameRules.Zara());
		var table = CardTable.OpenDice(12, 0, 22, 1, 101, 88, game);
		for (var n = 2; n <= count; n++)
		{
			table.Join(n, 100 + n);
		}

		game.SetRoster(table);
		var empty = new Dictionary<long, CardPackState>();
		foreach (var seat in table.Seats)
		{
			Assert.IsTrue(game.Ready(seat.Number, table, empty, Now));
		}

		Assert.IsTrue(table.AccountsFor(empty));
		return table;
	}

	private static CardTable Reload(Dictionary<long, CardPackState> packs)
	{
		foreach (var id in packs.Keys.ToArray())
		{
			var xml = packs[id].Save();
			packs[id] = CardPackState.Load(xml);
			Assert.AreEqual(xml, packs[id].Save());
		}

		var table = packs[77].Table!;
		Assert.IsTrue(table.AccountsFor(packs));
		return table;
	}

	// Supply an exact, legal deal after the normal shuffle, independent of random order.
	private static void Arrange(CardPackState pack, params PlayingCard[] cards)
	{
		var table = pack.Table!;
		var size = table.Game!.Rules.HandSize;
		for (var i = 0; i < table.Seats.Count; i++)
		{
			var hand = table.Hand(table.Seats[i]);
			hand.Cards.Clear();
			hand.Cards.AddRange(cards.Skip(i * size).Take(size).Select(c => new PlacedCard(c.Id)));
		}

		table.Stock.Cards.Clear();
		table.Stock.Cards.AddRange(pack.Cards.Except(cards).Select(c => new PlacedCard(c.Id)));
	}

	private static void Conserved(PracticeGame game)
	{
		var balances = game.Players.Select(game.Balance).ToArray();
		Assert.IsTrue(balances.All(b => b.Numerator >= 0 && b.Divisor > 0));
		var denominator = balances.Max(b => b.Divisor);
		Assert.AreEqual(game.Players.Count * game.Rules.Allowance * denominator,
			balances.Sum(b => b.Numerator * (denominator / b.Divisor)));
		Assert.AreEqual(PracticePhase.Finished, game.Phase);
		Assert.IsEmpty(game.Pending);
		Assert.IsNull(game.Deadline);
	}

	[TestMethod]
	public void LastCup_AllOrderedDealsAndFiveEndings_PayExactlyAndRevealOnlyContestedHands()
	{
		var opening = Open(TableGameRules.LastCup(), 2)[77];
		PracticeMove[][] endings =
		[
			[PracticeMove.Check, PracticeMove.Check],
			[PracticeMove.Bet, PracticeMove.Match],
			[PracticeMove.Check, PracticeMove.Bet, PracticeMove.Match],
			[PracticeMove.Bet, PracticeMove.Fold],
			[PracticeMove.Check, PracticeMove.Bet, PracticeMove.Fold]
		];
		string[] order = ["ace", "two", "three", "four", "five", "six", "seven", "knave", "knight", "king"];
		var played = 0;
		foreach (var a in opening.Cards)
		foreach (var b in opening.Cards.Where(b => b != a))
		foreach (var ending in endings)
		{
			var pack = opening.Copy();
			var table = pack.Table!;
			var game = table.Game!;
			var packs = new Dictionary<long, CardPackState> { [77] = pack };
			Arrange(pack, a, b);
			foreach (var move in ending)
			{
				Assert.IsTrue(game.Decide(game.Turn!.Value, move, table, packs, Now));
			}

			var folded = ending[^1] == PracticeMove.Fold;
			var delta = folded ? ending[0] == PracticeMove.Bet ? 1 : -1 :
				Math.Sign(Array.IndexOf(order, a.Face.Rank) - Array.IndexOf(order, b.Face.Rank)) *
				(ending[^1] == PracticeMove.Match ? 2 : 1);
			var result = game.Balance(game.Players[0]);
			Assert.AreEqual((2 + delta) * result.Divisor, result.Numerator);
			Assert.AreEqual(folded ? 1 : 0, game.Unmatched);
			Assert.AreEqual(folded ? 0 : 2, game.Players.Sum(p => p.Shown.Length));
			Assert.IsFalse(game.Decide(1, PracticeMove.Bet, table, packs, Now));
			Assert.IsTrue(table.AccountsFor(packs));
			Conserved(game);
			played++;
		}

		Assert.AreEqual(40 * 39 * 5, played);
	}

	[TestMethod]
	public void Flusso_BetAfterChecksReturnsToEarlierSeats_FoldStaysPrivateAndThreeWinnersSplitSeven()
	{
		var packs = Open(TableGameRules.Flusso(), 4);
		var pack = packs[77];
		var table = pack.Table!;
		PlayingCard Get(string rank, string suit) => pack.Cards.Single(x => x.Face == new PlayingCardFace(rank, suit));
		Arrange(pack,
			Get("knight", "cups"), Get("five", "cups"), Get("seven", "swords"),
			Get("ace", "batons"), Get("four", "batons"), Get("six", "coins"),
			Get("knave", "swords"), Get("five", "swords"), Get("two", "cups"),
			Get("ace", "coins"), Get("king", "coins"), Get("knave", "coins"));
		var game = table.Game!;
		Assert.IsFalse(game.Decide(2, PracticeMove.Check, table, packs, Now));
		Assert.IsTrue(game.Decide(1, PracticeMove.Check, table, packs, Now));
		Assert.IsTrue(game.Decide(2, PracticeMove.Check, table, packs, Now));
		Assert.IsTrue(game.Decide(3, PracticeMove.Bet, table, packs, Now));
		CollectionAssert.AreEqual(new[] { 4, 1, 2 }, game.Pending);
		Assert.IsFalse(game.Decide(4, PracticeMove.Bet, table, packs, Now));
		Assert.IsTrue(game.Decide(4, PracticeMove.Fold, table, packs, Now));
		Assert.IsEmpty(table.Hand(table.Seats[3]).Cards);
		Assert.AreEqual(3, table.Folded.Cards.Count);
		table = Reload(packs);
		game = table.Game!;
		Assert.AreEqual(1, game.Turn);
		Assert.AreEqual(5, game.Revision);
		Assert.AreEqual(Now.AddSeconds(90), game.Deadline);
		Assert.IsTrue(game.Decide(1, PracticeMove.Match, table, packs, Now));
		Assert.IsTrue(game.Decide(2, PracticeMove.Match, table, packs, Now));
		game = Reload(packs).Game!;
		Assert.AreEqual(7, game.Pot);
		Assert.IsTrue(game.Players.Take(3).All(p => p.Score == 15 && p.Winner && game.Balance(p) == new CounterShare(7, 3)));
		Assert.IsEmpty(game.Players[3].Shown);
		Assert.AreEqual(new CounterShare(1, 1), game.Balance(game.Players[3]));
		Assert.AreEqual("2 1/3", TableGameText.Counters(game.Balance(game.Players[0]), Viewer));
		Conserved(game);
		var report = TableGameText.Report(game, null, n => $"P{n}", id => pack.Cards.Single(c => c.Id == id).Front, Viewer);
		StringAssert.Contains(report, "knight of cups");
		Assert.IsFalse(report.Contains("king of coins"));
		var personal = TableGameText.Report(game, 4, n => n == 4 ? "you" : $"P{n}",
			id => pack.Cards.Single(c => c.Id == id).Front, Viewer).StripANSIColour();
		StringAssert.Contains(personal, "you - folded - finish with 1 counter");
		StringAssert.Contains(personal, "finishes with 2 1/3 counters");
		StringAssert.Contains(TableGameText.Actions(game, null, false, false, Viewer, watching: true), "game unwatch");
	}

	[TestMethod]
	public void Zara_AllPossibleCasts_SettleExactlyOnceWithLockedSecretCalls()
	{
		var opening = OpenDice(3);
		for (var i = 1; i <= 6; i++)
		for (var j = 1; j <= 6; j++)
		for (var k = 1; k <= 6; k++)
		{
			var table = opening.Copy();
			var game = table.Game!;
			var dice = new Queue<int>([i, j, k]);
			var total = i + j + k;
			Assert.IsFalse(game.Guess(1, 2, Now, dice.Dequeue));
			Assert.IsFalse(game.Guess(1, 19, Now, dice.Dequeue));
			Assert.IsTrue(game.Guess(2, total, Now, dice.Dequeue));
			Assert.IsFalse(game.Guess(2, 3, Now, dice.Dequeue));
			Assert.IsTrue(game.Guess(1, total, Now, dice.Dequeue));
			Assert.HasCount(3, dice);
			Assert.IsTrue(game.Guess(3, total == 18 ? 17 : total + 1, Now, dice.Dequeue));
			Assert.IsEmpty(dice);
			Assert.IsFalse(game.Guess(3, 10, Now, dice.Dequeue));
			Assert.AreEqual(PracticeResult.Hit, game.Result);
			Assert.AreEqual(2, game.Players.Count(p => p.Winner));
			Assert.AreEqual(new CounterShare(3, 2), game.Balance(game.Players[0]));
			Assert.AreEqual(new CounterShare(0, 1), game.Balance(game.Players[2]));
			Assert.IsTrue(table.AccountsFor(new Dictionary<long, CardPackState>()));
			Conserved(game);
		}
	}

	[TestMethod]
	public void Zara_RestartBeforeAndAfterFinalCall_HidesPendingTotalAndReturnsAntesOnAMiss()
	{
		var table = OpenDice(2);
		var game = table.Game!;
		Assert.IsTrue(game.Guess(1, 17, Now, () => throw new AssertFailedException("Rolled early")));
		var first = DiceGameItemComponent.Serialize(table);
		table = CardTable.Load(XElement.Parse(first).Element("Table")!);
		Assert.AreEqual(first, DiceGameItemComponent.Serialize(table));
		game = table.Game!;
		Assert.IsTrue(table.AccountsFor(new Dictionary<long, CardPackState>()));
		var report = TableGameText.Report(game, null, n => $"P{n}", _ => throw new AssertFailedException(), Viewer);
		Assert.IsFalse(report.Contains("17"));
		StringAssert.Contains(TableGameText.Actions(game, 1, true, false, Viewer), "17");
		Assert.IsFalse(TableGameText.Actions(game, 2, false, false, Viewer).Contains("17"));
		Assert.IsTrue(game.Guess(2, 18, Now, () => 1));
		var final = DiceGameItemComponent.Serialize(table);
		table = CardTable.Load(XElement.Parse(final).Element("Table")!);
		game = table.Game!;
		Assert.AreEqual(PracticeResult.Miss, game.Result);
		Assert.IsFalse(game.Guess(1, 3, Now, () => throw new AssertFailedException("Rolled twice")));
		Assert.AreEqual(final, DiceGameItemComponent.Serialize(table));
		Assert.IsTrue(game.Players.All(p => game.Balance(p) == new CounterShare(1, 1)));
		StringAssert.Contains(TableGameText.Report(game, null, n => $"P{n}", _ => "", Viewer), "17");
		Conserved(game);
	}

	[TestMethod]
	public void Timeout_ChecksOrFoldsOnceAndNeverSpendsAnotherCounter()
	{
		var packs = Open(TableGameRules.LastCup(), 2);
		var table = packs[77].Table!;
		var game = table.Game!;
		var expired = game.Deadline!.Value;
		Assert.IsFalse(game.Expire(table, packs, expired.AddTicks(-1)));
		Assert.IsFalse(game.Decide(1, PracticeMove.Bet, table, packs, expired));
		Assert.IsTrue(game.Expire(table, packs, expired));
		Assert.AreEqual(2, game.Turn);
		Assert.IsFalse(game.Expire(table, packs, expired));
		Assert.IsTrue(game.Decide(2, PracticeMove.Bet, table, packs, expired));
		table = Reload(packs);
		game = table.Game!;
		Assert.IsTrue(game.Expire(table, packs, game.Deadline!.Value));
		Assert.IsTrue(game.Players[0].Folded);
		Assert.IsTrue(game.Players[1].Winner);
		Assert.IsTrue(game.Players.All(p => p.Shown.Length == 0));
		Assert.AreEqual(new CounterShare(3, 1), game.Balance(game.Players[1]));
		Conserved(game);
	}

	[TestMethod]
	public void Departure_ConcedesCardHandAndClearsDiceCallsWithoutPublishingSecrets()
	{
		var packs = Open(TableGameRules.LastCup(), 2);
		var table = packs[77].Table!;
		var game = table.Game!;
		Assert.IsTrue(game.Decide(1, PracticeMove.Bet, table, packs, Now));
		game.Depart(table.Seats[1], table, packs, Now);
		table = Reload(packs);
		Assert.AreEqual(PracticeResult.Uncontested, table.Game!.Result);
		Assert.AreEqual(40, table.Stock.Cards.Count);
		Assert.IsTrue(table.Game.Players.All(p => p.Shown.Length == 0));
		Conserved(table.Game);
		foreach (var timeout in new[] { true, false })
		{
			table = OpenDice(3);
			var none = new Dictionary<long, CardPackState>();
			game = table.Game!;
			Assert.IsTrue(game.Guess(1, 8, Now, () => throw new AssertFailedException()));
			if (timeout)
			{
				Assert.IsTrue(game.Expire(table, none, game.Deadline!.Value));
			}
			else
			{
				game.Depart(table.Seats[0], table, none, Now);
			}

			Assert.AreEqual(PracticeResult.Cancelled, game.Result);
			Assert.IsTrue(game.Players.All(p => !p.Call.HasValue && !p.Winner));
			Assert.IsTrue(table.AccountsFor(none));
			Conserved(game);
		}
	}

	[TestMethod]
	public void Flusso_ChangingSeatsRequiresFreshConsent_RematchRotatesLeadIndependentlyOfDealer()
	{
		var rules = TableGameRules.Flusso() with { Clockwise = false };
		var packs = Open(rules, 3, false);
		var table = packs[77].Table!;
		var game = table.Game!;
		Assert.IsTrue(game.Ready(1, table, packs, Now));
		Assert.IsFalse(game.Ready(1, table, packs, Now));
		table.Join(4, 104);
		game.SetRoster(table);
		Assert.IsTrue(game.Players.All(p => !p.Ready));
		Assert.IsTrue(game.Ready(2, table, packs, Now));
		game.Depart(table.Seats[2], table, packs, Now);
		Assert.IsTrue(game.Players.All(p => !p.Ready));
		Assert.AreEqual(40, table.Stock.Cards.Count);
		foreach (var n in new[] { 1, 2, 4 })
		{
			Assert.IsTrue(game.Ready(n, table, packs, Now));
		}

		CollectionAssert.AreEqual(new[] { 1, 4, 2 }, game.Pending);
		foreach (var n in new[] { 1, 4, 2 })
		{
			Assert.IsTrue(game.Decide(n, PracticeMove.Check, table, packs, Now));
		}

		var next = game.Rematch(table);
		Assert.AreNotEqual(game.Round, next.Round);
		Assert.AreEqual(4, next.Lead);
		Assert.AreEqual(1, table.Dealer);
		Assert.AreEqual(PracticePhase.Forming, next.Phase);
		Assert.IsTrue(next.Players.All(p => !p.Ready && !p.Winner && p.Shown.Length == 0));
		Assert.IsTrue(next.Valid(table, packs));
	}

	[TestMethod]
	public void RealEquipment_RejectsShortMarkedSubstitutedOrWrongFacePacksAndIncompatibleDice()
	{
		var rules = TableGameRules.LastCup();
		var pack = CardPackState.Print(PlayingCardPattern.Italian());
		var original = pack.Cards[0];
		pack.Cards.RemoveAt(0);
		Assert.IsFalse(TableGameEquipment.Matches(rules, pack));
		pack.Cards.Insert(0, original with { Mark = "nick" });
		Assert.IsFalse(TableGameEquipment.Matches(rules, pack));
		pack.Cards[0] = original with { Origin = Guid.NewGuid() };
		Assert.IsFalse(TableGameEquipment.Matches(rules, pack));
		pack.Cards[0] = original with { Face = pack.Cards[1].Face };
		Assert.IsFalse(TableGameEquipment.Matches(rules, pack));
		pack.Cards[0] = original;
		Assert.IsTrue(TableGameEquipment.Matches(rules, pack));
		var dice = TableGameRules.Zara();
		string[] fair = ["6", "5", "4", "3", "2", "1"];
		Assert.IsFalse(TableGameEquipment.Matches(dice, 2, fair, true));
		Assert.IsFalse(TableGameEquipment.Matches(dice, 3, fair, false));
		Assert.IsFalse(TableGameEquipment.Matches(dice, 3, ["1", "2", "3", "4", "6", "6"], true));
		Assert.IsTrue(TableGameEquipment.Matches(dice, 3, fair, true));
	}

	[TestMethod]
	public void HiddenCards_AreMixedBeforeFreePlayOrDirectPacking()
	{
		foreach (var closeEarly in new[] { true, false })
		{
			var packs = Open(TableGameRules.LastCup(), 2);
			var pack = packs[77];
			var table = pack.Table!;
			var hands = table.Seats.Select(s => table.Hand(s).Cards.Single().Id).ToArray();
			using var random = Constants.PushRandom(new MidpointRandom());
			if (!closeEarly)
			{
				Assert.IsTrue(table.Game!.Decide(1, PracticeMove.Bet, table, packs, Now));
				Assert.IsTrue(table.Game.Decide(2, PracticeMove.Fold, table, packs, Now));
				Assert.IsEmpty(table.Stock.Cards.TakeLast(2).Where(card => hands.Contains(card.Id)).ToList());
				Assert.IsTrue(table.AccountsFor(packs));
			}

			table.PackUp(packs);
			Assert.IsEmpty(pack.Cards.TakeLast(2).Where(card => hands.Contains(card.Id)).ToList());
			Assert.AreEqual(2, pack.Cards.Count(card => hands.Contains(card.Id)));
		}
	}

	[TestMethod]
	public void ActiveLayout_RejectsContradictionsAndLeavesOriginalUnaffectedByFailedEdit()
	{
		var packs = Open(TableGameRules.LastCup(), 2);
		var pack = packs[77];
		var before = pack.Save();
		var copy = pack.Copy();
		var table = copy.Table!;
		table.Game!.Pending.Add(1);
		Assert.IsFalse(table.AccountsFor(new Dictionary<long, CardPackState> { [77] = copy }));
		table.Game.Players[0].Folded = true;
		table.Hand(table.Seats[0]).Cards.Clear();
		Assert.AreEqual(before, pack.Save());
		Assert.IsTrue(pack.Table!.AccountsFor(packs));
	}

	[TestMethod]
	public void BuilderVariant_LowTotalTwoPacksNoBetAndCustomValue_UsesExistingCardsAndKeepsOrigins()
	{
		var rules = TableGameRules.LastCup();
		foreach (var (option, value) in new[] { ("score", "low"), ("packs", "2"), ("counters", "2 0"),
			         ("title", "Custom Table"), ("value", "ace 50"), ("seconds", "64") })
		{
			rules = GameRulesGameItemComponentProto.Edit(rules, option, new StringStack(value))!;
			Assert.IsNull(rules.Error);
		}

		Assert.AreEqual(50, rules.Ranks[0].Points);
		Assert.AreEqual("Custom Table", rules.Title);
		Assert.AreEqual(TableGameScoring.LowTotal, rules.Scoring);
		Assert.IsNull(GameRulesGameItemComponentProto.Edit(rules, "dice", new StringStack("2 6")));
		var one = CardPackState.Print(PlayingCardPattern.Italian());
		var two = CardPackState.Print(PlayingCardPattern.Italian());
		var table = CardTable.Open(10, 0, 0, 11, 12, 77, one);
		table.Admit(table.Join(22, 23), 78, two, "blue");
		var packs = new Dictionary<long, CardPackState> { [77] = one, [78] = two };
		var game = new PracticeGame(10, 2, rules);
		table.Game = game;
		game.SetRoster(table);
		Assert.IsTrue(game.Ready(1, table, packs, Now));
		Assert.IsTrue(game.Ready(2, table, packs, Now));
		table = Reload(packs);
		game = table.Game!;
		Assert.AreEqual(78, table.Stock.Cards.Count);
		Assert.IsFalse(game.Decide(1, PracticeMove.Bet, table, packs, Now));
		Assert.IsTrue(game.Decide(1, PracticeMove.Check, table, packs, Now));
		Assert.IsTrue(game.Decide(2, PracticeMove.Check, table, packs, Now));
		Assert.IsTrue(game.Players.All(p => p.Winner == (p.Score == game.Players.Min(x => x.Score))));
		Assert.AreEqual(80, table.Stock.Cards.Count);
		Assert.IsTrue(table.AccountsFor(packs));
		table.PackUp(packs);
		Assert.IsTrue(packs.Values.All(p => p.Cards.Count == 40 && p.Cards.All(card => card.Origin == p.Printing)));
	}
}
