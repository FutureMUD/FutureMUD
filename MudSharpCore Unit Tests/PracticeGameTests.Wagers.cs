#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Commands.Modules;
using MudSharp.Economy.Currency;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;
using MudSharp.NPC.AI;

namespace MudSharp_Unit_Tests;

public partial class PracticeGameTests
{
	private static readonly StakeTerms Offer = new(6, 42, 2, 1, "The inn");

	[TestMethod]
	public void Loan_AfterClosure_ReservesOnlyTheBorrowedItemAcrossReload()
	{
		var packs = Open(TableGameRules.LastCup(), 2, false);
		var pack = packs[77];
		var originalIds = pack.Cards.Select(x => x.Id).ToArray();
		var saved = pack.Save();
		pack.Table!.PackUp(packs);
		pack.ReturnTo = 103;
		var restored = CardPackState.Load(pack.Save()).Copy();
		Assert.AreEqual(103L, restored.ReturnTo);
		Assert.IsNull(restored.Table);
		Assert.IsNull(restored.Reservation);
		CollectionAssert.AreEquivalent(originalIds, restored.Cards.Select(c => c.Id).ToArray());
		restored.ReturnTo = 0;
		Assert.IsNull(XElement.Parse(restored.Save()).Attribute("returnTo"));
		var contradictory = XElement.Parse(saved);
		contradictory.SetAttributeValue("returnTo", 103);
		Assert.ThrowsExactly<InvalidOperationException>(() => CardPackState.Load(contradictory.ToString()));
		var dice = XElement.Parse(DiceGameItemComponent.Serialize(null, 103));
		Assert.AreEqual(103L, (long)dice.Attribute("returnTo")!);
		Assert.IsNull(dice.Element("Table"));
		Assert.AreEqual("<Definition />", DiceGameItemComponent.Serialize(null));
	}

	[TestMethod]
	public void Licence_BindsPhysicalSpotRevisionTermsAndPrivateSeating()
	{
		var table = Open(TableGameRules.LastCup(), 2, false)[77].Table!;
		var game = table.Game!;
		var licence = new TableGameLicence
		{
			Id = 6, CurrencyId = 42, Keeper = "The inn", RulesId = 8, Revision = 5, RoomId = 12,
			SurfaceId = 22, MaximumUnit = 2
		};
		Assert.IsTrue(GameLedger.Covers(licence, table, game, Offer));
		licence.InvitationOnly = true;
		Assert.IsFalse(GameLedger.Covers(licence, table, game, Offer));
		table.ByInvitation = true;
		Assert.IsTrue(GameLedger.Covers(licence, table, game, Offer));
		Assert.IsFalse(GameLedger.Covers(licence, table, game, Offer with { Unit = 3 }));
		Assert.IsFalse(GameLedger.Covers(licence, table, game, Offer with { Currency = 3 }));
		Assert.IsFalse(GameLedger.Covers(licence, table, game, Offer with { Licence = 7 }));
		Assert.IsFalse(GameLedger.Covers(licence, table, game, Offer with { Keeper = "Other" }));
		Assert.IsFalse(GameLedger.Covers(licence, table, new PracticeGame(8, 6, game.Rules), Offer));
		Assert.IsFalse(GameLedger.Covers(licence, table, new PracticeGame(9, 5, game.Rules), Offer));
		licence.SurfaceId = 0;
		Assert.IsFalse(GameLedger.Covers(licence, table, game, Offer));
		licence.SurfaceId = table.Surface;
		licence.RoomId++;
		Assert.IsFalse(GameLedger.Covers(licence, table, game, Offer));
	}

	[TestMethod]
	public void RegularYieldsSeat_PreservesLenderAndInvitationButRequiresEveryoneToAgreeAgain()
	{
		var packs = Open(TableGameRules.LastCup(), 2, false);
		var table = packs[77].Table!;
		var game = table.Game!;
		table.ByInvitation = true;
		table.Dealer = 2;
		game.Lender = 1;
		game.Quote(Offer, table);
		Assert.IsTrue(game.Ready(2, table, packs, Now, 4));
		table.Leave(table.Seats.Single(s => s.Number == 1));
		var guest = table.Join(3, 103);
		game.SetRoster(table);
		table = Reload(packs);
		Assert.IsTrue(table.ByInvitation);
		Assert.AreEqual(1L, table.Game!.Lender);
		Assert.AreEqual(2, table.Dealer);
		Assert.IsTrue(table.Game.Players.All(p => !p.Ready));
		Assert.IsTrue(table.Game.Ready(guest.Number, table, packs, Now, 4));
		Assert.IsFalse(table.Game.Funded);
		Assert.IsTrue(table.Game.Ready(2, table, packs, Now, 4));
		Assert.IsTrue(Reload(packs).Game!.Funded);
	}

	[TestMethod]
	public void Money_RequiresOneExactAmount_RejectsSurroundingWordsNegativesAndOverflow()
	{
		var division = new Mock<ICurrencyDivision>();
		division.SetupGet(x => x.BaseUnitConversionRate).Returns(2);
		division.SetupGet(x => x.Patterns).Returns([new Regex(@"(-?\d+(?:\.\d+)?)d$")]);
		var currency = new Mock<ICurrency>();
		currency.SetupGet(x => x.CurrencyDivisions).Returns([division.Object]);
		Assert.AreEqual(4m, CardCommand.ReadMoney(currency.Object, "2d"));
		Assert.AreEqual(3m, CardCommand.ReadMoney(currency.Object, "1.5d"));
		Assert.AreEqual(3m, CardCommand.ReadMoney(currency.Object, "#3"));
		foreach (var invalid in new[] { "2", "0d", "-1d", "#-3", "x2d", "2d 1d", "1d later", new string('9', 40) + "d" })
		{
			Assert.IsNull(CardCommand.ReadMoney(currency.Object, invalid), invalid);
		}

		Assert.IsFalse((Offer with { Quantum = 3 }).Valid(4));
		Assert.IsFalse((Offer with { Unit = decimal.MaxValue }).Valid(4));
		Assert.IsFalse((Offer with { Quantum = 0.00000000000001m }).Valid(4));
	}

	[TestMethod]
	public void Wager_ConsentIsBoundToMaximumRosterAndRound_EvenAcrossSaveAndRematch()
	{
		var packs = Open(TableGameRules.LastCup(), 2, false);
		var table = packs[77].Table!;
		var game = table.Game!;
		Assert.IsFalse(game.Ready(1, table, packs, Now, 4));
		game.Quote(Offer, table);
		Assert.IsFalse(game.Ready(1, table, packs, Now));
		Assert.IsFalse(game.Ready(1, table, packs, Now, 2));
		Assert.IsTrue(game.Ready(1, table, packs, Now, 4));
		game.Quote(Offer with { Unit = 3 }, table);
		Assert.IsTrue(game.Players.All(p => !p.Ready));
		Assert.IsFalse(game.Ready(1, table, packs, Now, 4));
		Assert.IsTrue(game.Ready(1, table, packs, Now, 6));
		game.SetRoster(table);
		Assert.IsTrue(game.Players.All(p => !p.Ready));
		Assert.IsTrue(game.Ready(1, table, packs, Now, 6));
		table = Reload(packs);
		game = table.Game!;
		Assert.AreEqual(Offer with { Unit = 3 }, game.Stake);
		Assert.IsTrue(game.Ready(2, table, packs, Now, 6));
		Assert.IsTrue(game.Funded);
		Assert.ThrowsExactly<InvalidOperationException>(() => game.Quote(null, table));
		Assert.IsTrue(game.Decide(1, PracticeMove.Bet, table, packs, Now));
		table = Reload(packs);
		game = table.Game!;
		game.Depart(table.Seats[1], table, packs, Now);
		Assert.AreEqual(PracticeResult.Uncontested, game.Result);
		Assert.AreEqual(9m, game.Stake!.Awards(game)[1]);
		Assert.AreEqual(3m, game.Stake.Awards(game)[2]);
		table.Join(3, 103);
		var next = game.Rematch(table);
		Assert.AreNotEqual(game.Round, next.Round);
		Assert.AreEqual(game.Stake, next.Stake);
		Assert.IsTrue(next.Players.All(p => !p.Ready));
		Assert.IsFalse(next.Ready(1, table, packs, Now));
	}

	[TestMethod]
	public void Flusso_FundedThreeWayTie_RotatingLeadGetsFirstOddCoinAndFoldKeepsUnspentReserve()
	{
		var packs = Open(TableGameRules.Flusso(), 4, false);
		var table = packs[77].Table!;
		var game = table.Game!;
		game.SetRoster(table, 2);
		game.Quote(Offer, table);
		foreach (var seat in table.Seats) Assert.IsTrue(game.Ready(seat.Number, table, packs, Now, 4));
		var pack = packs[77];
		PlayingCard Get(string rank, string suit) => pack.Cards.Single(x => x.Face == new PlayingCardFace(rank, suit));
		Arrange(pack,
			Get("knight", "cups"), Get("five", "cups"), Get("seven", "swords"),
			Get("ace", "batons"), Get("four", "batons"), Get("six", "coins"),
			Get("knave", "swords"), Get("five", "swords"), Get("two", "cups"),
			Get("ace", "coins"), Get("king", "coins"), Get("knave", "coins"));
		Assert.IsTrue(game.Decide(2, PracticeMove.Bet, table, packs, Now));
		Assert.IsTrue(game.Decide(3, PracticeMove.Match, table, packs, Now));
		Assert.IsTrue(game.Decide(4, PracticeMove.Fold, table, packs, Now));
		table = Reload(packs);
		Assert.IsTrue(table.Game!.Decide(1, PracticeMove.Match, table, packs, Now));
		var awards = Offer.Awards(Reload(packs).Game!);
		CollectionAssert.AreEqual(new decimal[] { 4, 5, 5, 2 }, Enumerable.Range(1, 4).Select(n => awards[n]).ToArray());
	}

	[TestMethod]
	public void Zara_FundedCalls_PayExactWinnersAndRefundMissOrUnrolledCancellation()
	{
		foreach (var result in new[] { PracticeResult.Hit, PracticeResult.Miss, PracticeResult.Cancelled })
		{
			var game = new PracticeGame(88, 0, TableGameRules.Zara());
			var table = CardTable.OpenDice(5, 0, 9, 1, 201, 77, game);
			var packs = new Dictionary<long, CardPackState>();
			table.Join(2, 202);
			table.Join(3, 203);
			game.Quote(Offer, table);
			foreach (var seat in table.Seats) Assert.IsTrue(game.Ready(seat.Number, table, packs, Now, 2));
			Assert.IsTrue(game.Guess(2, 9, Now, () => throw new AssertFailedException()));
			Assert.IsTrue(game.Guess(3, 9, Now, () => throw new AssertFailedException()));
			if (result == PracticeResult.Cancelled)
			{
				game.Depart(table.Seats[1], table, packs, Now);
				Assert.IsTrue(game.Players.All(p => !p.Call.HasValue));
			}
			else
			{
				Assert.IsTrue(game.Guess(1, 15, Now, () => result == PracticeResult.Hit ? 3 : 1));
			}

			Assert.AreEqual(result, game.Result);
			var awards = Offer.Awards(PracticeGame.Load(game.Save()));
			Assert.AreEqual(6m, awards.Values.Sum());
			Assert.AreEqual(result == PracticeResult.Hit ? 0m : 2m, awards[1]);
			Assert.AreEqual(awards[2], awards[3]);
		}
	}

	[TestMethod]
	public void RiskWindow_ReservesMaximum_AndWinningDoesNotResetLosses()
	{
		TableGameWager[] rows = [new() { Reserved = 4, Award = 1 }, new() { Reserved = 4, Award = 8 },
			new() { Reserved = 4 }, new() { Reserved = 4, Award = 4 }];
		Assert.IsFalse(GameLedger.WithinBudget(rows, 10, 4));
		Assert.IsTrue(GameLedger.WithinBudget(rows, 11, 4));
		Assert.IsFalse(GameLedger.WithinBudget([], 3, 4));
	}

	[TestMethod]
	public void Opponent_UsesOnlyOwnSuitTotalsVisibleBetAndRules_AndCanBluffOrSlowPlay()
	{
		var strong = new GameView(TableGameRules.LastCup(), [new("king", "cups")], 1, false, 0, 0);
		var weak = strong with { Hand = [new("ace", "cups")] };
		var ai = new GamePlayerProfile { Ability = 100, Deception = 35 };
		Assert.AreEqual(PracticeMove.Bet, GameStrategy.Choose(strong, ai, n => n - 1));
		Assert.AreEqual(PracticeMove.Check, GameStrategy.Choose(strong, ai, _ => 0));
		Assert.AreEqual(PracticeMove.Bet, GameStrategy.Choose(weak, ai, _ => 0));
		Assert.AreEqual(PracticeMove.Fold, GameStrategy.Choose(weak with { FacingBet = true }, ai, n => n - 1));
		Assert.AreEqual(PracticeMove.Match, GameStrategy.Choose(strong with { FacingBet = true }, ai, _ => 0));
		var scattered = new GameView(TableGameRules.Flusso(),
			[new("king", "cups"), new("knave", "coins"), new("knight", "batons")], 2, false, 0, 0);
		var paired = scattered with { Hand = [new("ace", "cups"), new("king", "cups"), new("two", "coins")] };
		Assert.IsTrue(GameStrategy.Strength(scattered, true) < GameStrategy.Strength(paired, true));
		Assert.IsTrue(GameStrategy.Strength(scattered, false) > GameStrategy.Strength(paired, false));
		Assert.AreEqual(10, GameStrategy.Call(TableGameRules.Zara(), ai, _ => 0));
		Assert.AreEqual(11, GameStrategy.Call(TableGameRules.Zara(), ai, n => n - 1));
		Assert.AreEqual(18, GameStrategy.Call(TableGameRules.Zara(), ai with { Ability = 0 }, n => n - 1));
	}
}
