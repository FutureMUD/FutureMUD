#nullable enable

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.GameItems.Cards;
using MudSharp.Models;
using MudSharp.RPG.Law;

namespace MudSharp_Unit_Tests.GameItems.Cards;

[TestClass]
public class GamingFraudTests
{
	private static (GamingWitness Witness, GamingRound Round, TableGameWager[] Wagers) Evidence()
	{
		var funded = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
		var key = "11111111111111111111111111111111";
		var round = new GamingRound { RoundKey = key, RoomId = 7, RulesId = 8, Revision = 2,
			LicenceId = 4, FundedAt = funded };
		var witness = new GamingWitness { Id = 11, Account = "I saw the exchange.", RoundKey = key, RoomId = 7, SubjectId = 1, WitnessId = 3,
			LawId = 10, AuthorityId = 12, Completed = true, ObservedAt = funded.AddMinutes(2),
			ReportedAt = funded.AddMinutes(3), Reporter = "a witness" };
		TableGameWager Seat(int seat, long character) => new()
		{
			RoundKey = key, Seat = seat, CharacterId = character, BodyId = seat + 100, ComponentId = 5, RulesId = 8,
			Revision = 2, LicenceId = 4, FundedAt = funded, CurrencyId = 2, Unit = 1, Quantum = 1,
			Reserved = 3, Committed = 1
		};
		return (witness, round, [Seat(1, 1), Seat(2, 2)]);
	}

	[TestMethod]
	public void Supports_CompletedReportedActAndTwoFundedPlayers_AcceptsLaterObservation()
	{
		var (witness, round, wagers) = Evidence();
		Assert.IsTrue(GamingFraud.Supports(witness, round, wagers, 12, 10, 1, 2, round.FundedAt.AddHours(1)));
		Assert.IsFalse(GamingFraud.Supports(witness, round, wagers, 12, 10, 2, 1, round.FundedAt.AddHours(1)));
		Assert.IsFalse(GamingFraud.Supports(witness, round, wagers, 12, 10, 1, 1, round.FundedAt.AddHours(1)));
		Assert.IsFalse(GamingFraud.Supports(witness, round, wagers, 12, 10, 1, 9, round.FundedAt.AddHours(1)));
		Assert.IsFalse(GamingFraud.Supports(witness, round, wagers, 13, 10, 1, 2, round.FundedAt.AddHours(1)));
		Assert.IsFalse(GamingFraud.Supports(witness, round, wagers, 12, 11, 1, 2, round.FundedAt.AddHours(1)));
	}

	[TestMethod]
	[DataRow("attempt")]
	[DataRow("unreported")]
	[DataRow("no reporter")]
	[DataRow("self report")]
	[DataRow("wrong room")]
	[DataRow("wrong round")]
	[DataRow("before funding")]
	[DataRow("before observation")]
	[DataRow("future report")]
	[DataRow("fake key")]
	[DataRow("no account")]
	[DataRow("no body")]
	[DataRow("no receipt")]
	[DataRow("unfunded")]
	[DataRow("wrong funding")]
	[DataRow("wrong rules")]
	[DataRow("wrong licence")]
	[DataRow("same seat")]
	[DataRow("different table")]
	public void Supports_IncompleteOrMismatchedEvidence_Rejects(string defect)
	{
		var (witness, round, wagers) = Evidence();
		GamingRound? receipt = round;
		switch (defect)
		{
			case "attempt": witness.Completed = false; break;
			case "unreported": witness.ReportedAt = null; break;
			case "no reporter": witness.Reporter = null; break;
			case "self report": witness.WitnessId = 1; break;
			case "wrong room": witness.RoomId++; break;
			case "wrong round": witness.RoundKey = "other"; break;
			case "before funding": witness.ObservedAt = round.FundedAt.AddSeconds(-1); break;
			case "before observation": witness.ReportedAt = round.FundedAt; break;
			case "future report": witness.ReportedAt = round.FundedAt.AddHours(2); break;
			case "fake key": round.RoundKey = witness.RoundKey = "round"; break;
			case "no account": witness.Account = ""; break;
			case "no body": wagers[1].BodyId = 0; break;
			case "no receipt": receipt = null; break;
			case "unfunded": wagers[1].Reserved = 0; break;
			case "wrong funding": wagers[1].FundedAt = round.FundedAt.AddSeconds(1); break;
			case "wrong rules": wagers[1].Revision++; break;
			case "wrong licence": wagers[1].LicenceId = null; break;
			case "same seat": wagers[1].Seat = wagers[0].Seat; break;
			case "different table": wagers[1].ComponentId++; break;
		}

		Assert.IsFalse(GamingFraud.Supports(witness, receipt, wagers, 12, 10, 1, 2, round.FundedAt.AddHours(1)));
	}

	[TestMethod]
	public void Identification_DescriptionRequiresOfficerCorroboration()
	{
		var (witness, _, _) = Evidence();
		Assert.IsFalse(GamingFraud.CanIdentify(witness, null));
		Assert.IsFalse(GamingFraud.CanIdentify(witness, " "));
		Assert.IsTrue(GamingFraud.CanIdentify(witness, "The witness identified his distinctive coat."));
		witness.Recognised = true;
		Assert.IsTrue(GamingFraud.CanIdentify(witness, null));
	}

	[TestMethod]
	public void Applicable_RequiresManualFraudLawAndVictimAwareLawEvaluation()
	{
		var accused = Mock.Of<ICharacter>();
		var victim = Mock.Of<ICharacter>();
		var other = Mock.Of<ICharacter>();
		var law = new Mock<ILaw>();
		law.SetupGet(x => x.CrimeType).Returns(CrimeTypes.Fraud);
		law.Setup(x => x.IsCrime(accused, victim, null!, "manual")).Returns(true);
		Assert.IsTrue(GamingFraud.Applicable(law.Object, accused, victim));
		Assert.IsFalse(GamingFraud.Applicable(law.Object, accused, other));
		law.SetupGet(x => x.CanBeAppliedAutomatically).Returns(true);
		Assert.IsFalse(GamingFraud.Applicable(law.Object, accused, victim));
		law.SetupGet(x => x.CanBeAppliedAutomatically).Returns(false);
		law.SetupGet(x => x.CrimeType).Returns(CrimeTypes.Gambling);
		Assert.IsFalse(GamingFraud.Applicable(law.Object, accused, victim));
	}

	[TestMethod]
	public void Incident_SameActAcrossWitnesses_HasOnePersistentChargeKey()
	{
		var key = GamingFraud.Incident("round", 12, 1);
		var snapshot = ManualCrimeEvidence.Capture(null, "A reported exchange.", key);
		Assert.AreEqual(key, ManualCrimeEvidence.Incident(snapshot));
		Assert.AreEqual(key, GamingFraud.Incident("round", 12, 1));
		Assert.AreNotEqual(key, GamingFraud.Incident("other", 12, 1));
		Assert.AreNotEqual(key, GamingFraud.Incident("round", 13, 1));
		Assert.AreNotEqual(key, GamingFraud.Incident("round", 12, 2));
	}
}
