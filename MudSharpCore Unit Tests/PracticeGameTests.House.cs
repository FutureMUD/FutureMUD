#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;

namespace MudSharp_Unit_Tests;

public partial class PracticeGameTests
{
	private static StakeTerms House => new(null, 42, 12, 1, "The tenant",
		new UnlicensedOffer(9, 2, 70, 0, 10, new HouseCharge(3, 7, 1001, "Clan", 30, 2)));

	[TestMethod]
	public void ProfessionalHouse_RequiresOffTableKeeperFeeAndExactDistinctConsent()
	{
		var terms = House;
		var offer = terms.Unlicensed!;
		var charge = offer.House!;
		Assert.AreEqual(terms, StakeTerms.Load(terms.Save()));
		Assert.IsTrue(terms.Valid(8));
		Assert.IsFalse((terms with { Unlicensed = offer with { Seat = 1 } }).Valid(8));
		Assert.IsFalse((terms with { Unlicensed = offer with { House = null } }).Valid(8));
		foreach (var bad in new[] { charge with { OwnerId = 0 }, charge with { Site = 0 },
			         charge with { Fee = 0 }, charge with { Fee = 1.2m }, charge with { Fee = decimal.MaxValue } })
			Assert.IsFalse((terms with { Unlicensed = offer with { House = bad } }).Valid(8));
		var packs = Open(TableGameRules.Flusso(), 2, false);
		var table = packs[77].Table!;
		var game = table.Game!;
		game.Quote(terms, table);
		Assert.IsFalse(game.Ready(1, table, packs, Now, 26, false, true));
		table.ByInvitation = true;
		Assert.IsFalse(game.Ready(1, table, packs, Now, 26));
		Assert.IsFalse(game.Ready(1, table, packs, Now, 26, true));
		Assert.IsFalse(game.Ready(1, table, packs, Now, 26, true, true));
		Assert.IsFalse(game.Ready(1, table, packs, Now, 24, false, true));
		Assert.IsTrue(game.Ready(1, table, packs, Now, 26, false, true));
		table = Reload(packs);
		game = table.Game!;
		Assert.IsTrue(game.Players.Single(x => x.Number == 1).Ready);
		Assert.AreEqual(terms, game.Stake);
		game.Quote(terms with { Unlicensed = offer with { KeeperId = 71 } }, table);
		Assert.IsTrue(game.Players.All(p => !p.Ready));
		Assert.IsTrue(game.Ready(2, table, packs, Now, 26, false, true));
		Assert.IsFalse(game.Funded);
		game.Quote(Unlicensed, table);
		Assert.IsFalse(game.Ready(1, table, packs, Now, 4, false, true));
	}

	[TestMethod]
	public void House_FlussoCheckAndFoldConserveTheReserveAndChargeExactlyOncePerSeat()
	{
		foreach (var bet in new[] { false, true })
		{
			var packs = Open(TableGameRules.Flusso(), 3, false);
			var table = packs[77].Table!;
			table.ByInvitation = true;
			var game = table.Game!;
			game.Quote(House, table);
			foreach (var seat in table.Seats) Assert.IsTrue(game.Ready(seat.Number, table, packs, Now, 26, false, true));
			Assert.IsTrue(game.Funded);
			Assert.AreEqual(0m, House.Earned(game));
			Assert.IsTrue(game.Decide(1, bet ? PracticeMove.Bet : PracticeMove.Check, table, packs, Now));
			Assert.IsTrue(game.Decide(2, bet ? PracticeMove.Fold : PracticeMove.Check, table, packs, Now));
			table = Reload(packs);
			Assert.IsTrue(table.Game!.Decide(3, bet ? PracticeMove.Match : PracticeMove.Check, table, packs, Now));
			table = Reload(packs);
			game = table.Game!;
			var awards = House.Awards(game);
			Assert.AreEqual(6m, House.Earned(game));
			Assert.AreEqual(78m, awards.Values.Sum() + House.Earned(game));
			Assert.IsTrue(awards.Values.All(x => x >= (bet ? 0 : 12)));
			if (bet) Assert.AreEqual(12m, awards[2]);
			var next = game.Rematch(table);
			Assert.AreEqual(0m, House.Earned(next));
			Assert.IsTrue(next.Players.All(x => !x.Ready));
		}
	}

	[TestMethod]
	public void House_ZaraReturnsEveryFeeOnCancellationOrMissAndEarnsOnePerGuestOnATie()
	{
		foreach (var result in new[] { PracticeResult.Hit, PracticeResult.Miss, PracticeResult.Cancelled })
		{
			var game = new PracticeGame(88, 0, TableGameRules.Zara());
			var table = CardTable.OpenDice(5, 0, 9, 1, 201, 77, game);
			var packs = new Dictionary<long, CardPackState>();
			table.ByInvitation = true;
			table.Join(2, 202);
			table.Join(3, 203);
			game.Quote(House, table);
			foreach (var seat in table.Seats) Assert.IsTrue(game.Ready(seat.Number, table, packs, Now, 14, false, true));
			Assert.IsTrue(game.Guess(2, 9, Now, () => throw new AssertFailedException()));
			Assert.IsTrue(game.Guess(3, 9, Now, () => throw new AssertFailedException()));
			if (result == PracticeResult.Cancelled) game.Depart(table.Seats[1], table, packs, Now);
			else Assert.IsTrue(game.Guess(1, 15, Now, () => result == PracticeResult.Hit ? 3 : 1));
			game = PracticeGame.Load(game.Save());
			Assert.AreEqual(result, game.Result);
			var awards = House.Awards(game);
			Assert.AreEqual(result == PracticeResult.Hit ? 6m : 0m, House.Earned(game));
			Assert.AreEqual(42m, awards.Values.Sum() + House.Earned(game));
			Assert.AreEqual(result == PracticeResult.Hit ? 18m : 14m, awards[2]);
			Assert.AreEqual(awards[2], awards[3]);
		}
	}

	[TestMethod]
	public void House_OperationsAndReceiptsBindSiteFeeKeeperAndPayeeWithoutGivingTheKeeperASeat()
	{
		var table = Open(TableGameRules.Flusso(), 2, false)[77].Table!;
		var game = table.Game!;
		table.ByInvitation = true;
		game.Quote(House, table);
		var operation = new GamingOperation { Id = 9, Version = 2, RoomId = 12, SurfaceId = 22, RulesId = 8,
			Revision = 5, Professional = true, SecuritySiteId = 3, HouseFee = 2, CurrencyId = 42, MaximumUnit = 12,
			LawId = 10, Enabled = true };
		Assert.IsTrue(GamingOperations.Covers(operation, table, game, House));
		Assert.IsFalse(GamingOperations.Covers(operation, table, game, Unlicensed));
		Assert.IsFalse(GamingOperations.Covers(operation, table, game, House with { Unit = 11 }));
		operation.HouseFee = 3;
		Assert.IsFalse(GamingOperations.Covers(operation, table, game, House));
		operation.HouseFee = 2;
		operation.SecuritySiteId = 4;
		Assert.IsFalse(GamingOperations.Covers(operation, table, game, House));
		var round = new GamingRound
		{
			RoundKey = game.Round.ToString("N"), SittingKey = table.Id.ToString("N"), KeeperId = 70, LawId = 10,
			OperationId = 9, OperationVersion = 2, AuthorityId = 12, RulesId = 8, Revision = 5, SurfaceId = 22, RoomId = 12,
			Equipment = "77", Terms = House.Save().ToString(SaveOptions.DisableFormatting), FundedAt = Now
		};
		TableGameWager[] rows = [new() { Seat = 1, CharacterId = 1 }, new() { Seat = 2, CharacterId = 2 }];
		Assert.IsTrue(GamingEvidence.Matches(round, table, game, rows));
		rows[1].CharacterId = 70;
		Assert.IsFalse(GamingEvidence.Matches(round, table, game, rows));
		rows[1].CharacterId = 2;
		round.HouseEarnings = 0;
		Assert.IsFalse(GamingEvidence.Matches(round, table, game, rows));
		round.HouseEarnings = null;
		round.Terms = round.Terms.Replace("owner=\"30\"", "owner=\"31\"");
		Assert.IsFalse(GamingEvidence.Matches(round, table, game, rows));
	}
}
