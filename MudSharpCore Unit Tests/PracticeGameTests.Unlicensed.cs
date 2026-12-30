#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;
using MudSharp.RPG.Law;

namespace MudSharp_Unit_Tests;

public partial class PracticeGameTests
{
	private static StakeTerms Unlicensed => new(null, 42, 2, 1, "Unlicensed", new UnlicensedOffer(9, 2, 1, 1, 10));

	[TestMethod]
	public void Terms_LegacyLicenceRoundTripsAndAmbiguousAuthorityFailsClosed()
	{
		var original = XElement.Parse("""<Stake licence="6" currency="42" unit="2" quantum="1" keeper="The inn" />""");
		var terms = StakeTerms.Load(original);
		Assert.AreEqual(Offer, terms);
		Assert.IsTrue(terms.Licensed);
		Assert.IsTrue(XNode.DeepEquals(original, terms.Save()));
		original.Attribute("licence")!.Remove();
		Assert.IsFalse(StakeTerms.Load(original).Valid(4));
		Assert.IsFalse((Unlicensed with { Licence = 6 }).Valid(4));
		Assert.IsFalse((Unlicensed with { Licence = 0 }).Valid(4));
		Assert.IsFalse((Unlicensed with { Unlicensed = Unlicensed.Unlicensed! with { KeeperId = 0 } }).Valid(4));
		var saved = Unlicensed.Save();
		Assert.IsNull(saved.Attribute("licence"));
		Assert.AreEqual(Unlicensed, StakeTerms.Load(saved));
	}

	[TestMethod]
	public void IllicitConsent_SameAmountNeverCrossesModesAndDealerSuccessionClearsOffer()
	{
		var packs = Open(TableGameRules.LastCup(), 2, false);
		var table = packs[77].Table!;
		var game = table.Game!;
		table.ByInvitation = true;
		game.Quote(Offer, table);
		Assert.IsFalse(game.Ready(1, table, packs, Now, 4, true));
		Assert.IsTrue(game.Ready(1, table, packs, Now, 4));
		game.Quote(Unlicensed, table);
		Assert.IsTrue(game.Players.All(x => !x.Ready));
		Assert.IsFalse(game.Ready(1, table, packs, Now, 4));
		Assert.IsFalse(game.Ready(1, table, packs, Now, 2, true));
		Assert.IsTrue(game.Ready(1, table, packs, Now, 4, true));
		table = Reload(packs);
		game = table.Game!;
		Assert.IsFalse(game.Ready(2, table, packs, Now, 4));
		Assert.IsFalse(game.Funded);
		game.Depart(table.Seats[0], table, packs, Now);
		Assert.IsNull(game.Stake);
		Assert.AreEqual(2, table.Dealer);
		Assert.IsTrue(game.Players.All(x => !x.Ready));
	}

	[TestMethod]
	public void Operation_CannotCoverOpenSeatsAnotherRevisionBorrowedPiecesOrChangedAuthority()
	{
		var table = Open(TableGameRules.LastCup(), 2, false)[77].Table!;
		var op = new GamingOperation { Id = 9, Version = 2, RoomId = 12, SurfaceId = 22, RulesId = 8, Revision = 5,
			CurrencyId = 42, MaximumUnit = 2, LawId = 10, Enabled = true };
		var game = table.Game!;
		bool Covers() => GamingOperations.Covers(op, table, game, Unlicensed);
		Assert.IsFalse(Covers());
		table.ByInvitation = true;
		Assert.IsTrue(Covers());
		Assert.IsFalse(GamingOperations.Covers(op, table, game, Offer));
		Assert.IsFalse(GamingOperations.Covers(op, table, game, Unlicensed with { Unit = 3 }));
		game.Lender = 11;
		Assert.IsFalse(Covers());
		game.Lender = 0;
		op.Version++;
		Assert.IsFalse(Covers());
		op.Version--;
		op.Revision++;
		Assert.IsFalse(Covers());
		op.Revision--;
		op.KeeperId = 32;
		Assert.IsFalse(Covers());
		op.KeeperId = 1;
		Assert.IsTrue(Covers());
		op.Enabled = false;
		Assert.IsFalse(Covers());
	}

	[TestMethod]
	public void UnlicensedZara_MissReturnsBothStakesAndReconfirmationSurvivesSave()
	{
		var game = new PracticeGame(40, 3, TableGameRules.Zara());
		var table = CardTable.OpenDice(12, 0, 22, 1, 101, 88, game);
		table.ByInvitation = true;
		table.Join(2, 102);
		game.Quote(Unlicensed, table);
		var packs = new Dictionary<long, CardPackState>();
		Assert.IsTrue(game.Ready(1, table, packs, Now, 2, true));
		Assert.IsTrue(game.Ready(2, table, packs, Now, 2, true));
		table = CardTable.Load(table.Save());
		Assert.IsTrue(table.AccountsFor(packs));
		game = table.Game!;
		Assert.IsTrue(game.Funded);
		Assert.IsTrue(game.Stake!.Illicit);
		var dice = new Queue<int>([2, 4, 5]);
		Assert.IsTrue(game.Guess(1, 9, Now, dice.Dequeue));
		Assert.IsTrue(game.Guess(2, 12, Now, dice.Dequeue));
		Assert.AreEqual(PracticeResult.Miss, game.Result);
		Assert.IsTrue(game.Stake.Awards(game).Values.SequenceEqual([2m, 2m]));
		var next = game.Rematch(table);
		Assert.AreEqual(game.Stake, next.Stake);
		Assert.IsTrue(next.Players.All(x => !x.Ready));
		Assert.IsFalse(next.Ready(1, table, packs, Now, 2));
	}

	[TestMethod]
	public void Evidence_ReceiptAndVoluntaryStatementBindKeeperCourtAndOriginalHand()
	{
		var table = Open(TableGameRules.LastCup(), 2, false)[77].Table!;
		table.ByInvitation = true;
		var game = table.Game!;
		game.Quote(Unlicensed, table);
		var round = new GamingRound
		{
			RoundKey = game.Round.ToString("N"), SittingKey = table.Id.ToString("N"), KeeperId = 1, LawId = 10,
			OperationId = 9, OperationVersion = 2, AuthorityId = 12, RulesId = 8, Revision = 5, SurfaceId = 22, RoomId = 12,
			Equipment = "77", Terms = Unlicensed.Save().ToString(SaveOptions.DisableFormatting), FundedAt = Now
		};
		TableGameWager[] wagers = [new() { Seat = 1, CharacterId = 1 }, new() { Seat = 2, CharacterId = 2 }];
		Assert.IsTrue(GamingEvidence.Matches(round, table, game, wagers));
		Assert.IsFalse(GamingEvidence.Matches(null, table, game, wagers));
		wagers[0].CharacterId = 3;
		Assert.IsFalse(GamingEvidence.Matches(round, table, game, wagers));
		var memory = new GamingObservation { WitnessId = 2, ObservedAt = Now, KeeperId = 1, AuthorityId = 12,
			SittingKey = round.SittingKey, RoundKey = round.RoundKey };
		Assert.IsFalse(GamingStatements.Supports(memory, round, 12, 10, 1));
		memory.ReportedAt = Now.AddDays(1);
		Assert.IsTrue(GamingStatements.Supports(memory, round, 12, 10, 1));
		Assert.IsFalse(GamingStatements.Supports(memory, round, 12, 10, 2));
		Assert.IsFalse(GamingStatements.Supports(memory, round, 13, 10, 1));
		Assert.IsFalse(GamingStatements.Supports(memory, round, 12, 11, 1));
		round.LicenceId = 7;
		Assert.IsFalse(GamingStatements.Supports(memory, round, 12, 10, 1));
	}

	[TestMethod]
	public void Statement_RequiresVerifiedIdentityAndAnUnobscuredKeeperAtTheTime()
	{
		var keeper = new Mock<ICharacter>();
		var witness = new Mock<ICharacter>();
		var dub = new Mock<IDub>();
		dub.SetupGet(x => x.Owner).Returns(witness.Object);
		dub.SetupGet(x => x.TargetId).Returns(42);
		dub.SetupGet(x => x.TargetType).Returns(CharacterInstanceIdentityComparer.CharacterRecognitionTargetType);
		witness.SetupGet(x => x.Dubs).Returns([dub.Object]);
		bool Known() => GamingEvidence.Recognises(witness.Object, keeper.Object, 42);
		Assert.IsFalse(Known());
		dub.SetupGet(x => x.HasVerifiedIdentity).Returns(true);
		keeper.Setup(x => x.IdentityIsObscuredTo(witness.Object)).Returns(true);
		Assert.IsFalse(Known());
		keeper.Setup(x => x.IdentityIsObscuredTo(witness.Object)).Returns(false);
		keeper.SetupGet(x => x.Body.WornItems).Returns([]);
		Assert.IsTrue(Known());
		dub.SetupGet(x => x.WasIdentityConcealed).Returns(true);
		Assert.IsFalse(Known());
	}

	[TestMethod]
	public void LegalInquiry_OnlyMatchingKeeperAndLawCanUseContextAndExceptionsRestoreIt()
	{
		var keeper = Mock.Of<ICharacter>();
		var bystander = Mock.Of<ICharacter>();
		var law = new Mock<ILaw>();
		law.SetupGet(x => x.CrimeType).Returns(CrimeTypes.Gambling);
		law.SetupGet(x => x.Id).Returns(10);
		law.Setup(x => x.IsCrime(keeper, null!, null!, "manual")).Returns(() =>
		{
			Assert.IsTrue(GamingLaw.Supported(keeper, null, 10));
			Assert.IsFalse(GamingLaw.Supported(keeper, null, 11));
			Assert.IsFalse(GamingLaw.Supported(bystander, null, 10));
			throw new InvalidOperationException("Simulated law failure.");
		});
		Assert.ThrowsExactly<InvalidOperationException>(() => GamingLaw.Applies(law.Object, keeper));
		Assert.IsFalse(GamingLaw.Supported(keeper, null, 10));
	}
}
