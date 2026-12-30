#nullable enable
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Economy.Civil;

namespace MudSharp_Unit_Tests;

[TestClass]
public class MunicipalJusticeTests
{
	[TestMethod]
	public void Remand_DoesNotAttachToAnotherBodyUnderTheSameIdentity()
	{
		static ICharacter Body(long identity, long instance)
		{
			var actor = new Mock<ICharacter>();
			actor.SetupGet(x => x.Id).Returns(identity);
			actor.SetupGet(x => x.InstanceId).Returns(instance);
			return actor.Object;
		}

		var prisoner = Body(81, 88);
		var substitute = Body(81, 89);
		var unrelated = Body(80, 88);
		var custody = new MunicipalJusticeCustody { CharacterId = 81, InstanceId = 88 };
		Assert.IsNull(MunicipalService.RemandedInstance([unrelated, substitute], custody));
		Assert.AreSame(prisoner, MunicipalService.RemandedInstance([unrelated, substitute, prisoner], custody));
		Assert.AreSame(substitute, MunicipalService.RemandedInstance([substitute], custody with { InstanceId = 0 }));
	}

	[TestMethod]
	public void Policy_RequiresDistinctBenchAndAValidReviewSchedule()
	{
		var policy = new MunicipalJusticePolicy
		{
			AuthorityId = 1, CourtRoomId = 263, IntakeRoomId = 269,
			RemandRoomIds = [274], JudgeAppointmentId = 706, SeniorJudgeAppointmentId = 682
		};
		Assert.IsTrue(policy.Valid);
		Assert.AreEqual(0m, policy.AutomaticExhibitReserve);
		Assert.IsFalse((policy with { AutomaticExhibitReserve = -1m }).Valid);
		Assert.IsFalse((policy with { SeniorJudgeAppointmentId = 706 }).Valid);
		Assert.IsFalse((policy with { RemandRoomIds = [274, 274] }).Valid);
		Assert.IsFalse((policy with { ReviewSeconds = 3601 }).Valid);
		Assert.IsFalse((policy with { NoticeDays = 8 }).Valid);
	}

	[TestMethod]
	public void ProtectedCases_RequireSeniorOrNamedConflictedBenchRelief()
	{
		Assert.IsTrue(MunicipalJusticeRules.CanHearProtected(false, false, false, false));
		Assert.IsFalse(MunicipalJusticeRules.CanHearProtected(true, false, false, true));
		Assert.IsTrue(MunicipalJusticeRules.CanHearProtected(true, true, false, false));
		Assert.IsFalse(MunicipalJusticeRules.CanHearProtected(true, false, true, false));
		Assert.IsTrue(MunicipalJusticeRules.CanHearProtected(true, false, true, true));
	}

	[TestMethod]
	public void DutyFinding_RequiresARecordedScheduledEventAndEvidenceOrAdmission()
	{
		Assert.IsFalse(MunicipalJusticeRules.CanDutyConvict(false, false, true, true, false, true));
		Assert.IsFalse(MunicipalJusticeRules.CanDutyConvict(false, false, true, true, true, false));
		Assert.IsFalse(MunicipalJusticeRules.CanDutyConvict(true, false, false, true, false, true));
		Assert.IsFalse(MunicipalJusticeRules.CanDutyConvict(false, false, true, false, true, true));
		Assert.IsFalse(MunicipalJusticeRules.CanDutyConvict(true, true, true, true, true, true));
		Assert.IsTrue(MunicipalJusticeRules.CanDutyConvict(true, false, false, false, true, false));
		Assert.IsTrue(MunicipalJusticeRules.CanDutyConvict(false, false, true, true, true, true));
	}

	[TestMethod]
	public void ClaimsAndWitnesses_RejectConflictsExpiredAuthorityAndRepeatedTestimony()
	{
		Assert.IsTrue(MunicipalJusticeRules.CanClaim(true, true, false, true, false, false));
		Assert.IsFalse(MunicipalJusticeRules.CanClaim(true, true, true, true, false, false));
		Assert.IsFalse(MunicipalJusticeRules.CanClaim(true, true, false, true, false, true));
		Assert.IsFalse(MunicipalJusticeRules.CanClaim(true, false, false, true, false, false));
		Assert.IsFalse(MunicipalJusticeRules.CanWitness(7, 7, true, true, false));
		Assert.IsFalse(MunicipalJusticeRules.CanWitness(8, 7, true, false, false));
		Assert.IsFalse(MunicipalJusticeRules.CanWitness(8, 7, true, true, true));
		Assert.IsTrue(MunicipalJusticeRules.CanWitness(8, 7, true, true, false));
	}

	[TestMethod]
	public void CustodyDeadlines_UseElapsedRunningSecondsAndNeverExpireEarly()
	{
		Assert.IsFalse(MunicipalJusticeRules.IsDeadline(999, 1000, 900));
		Assert.IsFalse(MunicipalJusticeRules.IsDeadline(1899, 1000, 900));
		Assert.IsTrue(MunicipalJusticeRules.IsDeadline(1900, 1000, 900));
		Assert.IsFalse(MunicipalJusticeRules.IsDeadline(4599, 1000, 3600));
		Assert.IsTrue(MunicipalJusticeRules.IsDeadline(4600, 1000, 3600));
	}

	[TestMethod]
	public void ComplaintReceipt_RetainsPrivateParticularsAndReferral()
	{
		var receipt = new MunicipalJusticeComplaint
		{
			ZoneId = 11, Number = 7, ReporterId = 42, ReceiverId = 835,
			CrimeId = 99, Statement = "An incident was witnessed.", Supplements = ["At the market."],
			State = "Referred", ReviewedBy = 835, ReviewNote = "Referred for a hearing."
		};
		var copy = JsonSerializer.Deserialize<MunicipalJusticeComplaint>(JsonSerializer.Serialize(receipt));
		Assert.IsNotNull(copy);
		Assert.AreEqual(receipt.ReporterId, copy.ReporterId);
		Assert.AreEqual(receipt.CrimeId, copy.CrimeId);
		Assert.AreEqual(receipt.Supplements[0], copy.Supplements[0]);
		Assert.AreEqual("Referred", copy.State);
	}

	[TestMethod]
	public void CourtRecord_RetainsReliefEvidenceAndAppealOnRoundTrip()
	{
		var original = new MunicipalJusticeCase
		{
			ZoneId = 11, CrimeId = 72, CriminalId = 42, State = "Appealed",
			JudgeId = 834, ReliefJudgeId = 849, ReliefReason = "Conflict",
			PresenterId = 842, AdvocateId = 843, AppellantId = 42,
			AppealReason = "The witness could not identify me.", ReviewNpcAfter = 600,
			Testimony = [new MunicipalJusticeTestimony(31, false, "I saw another person.", 123)],
			Recusals = [new MunicipalJusticeRecusal(834, 835, "Business partner")],
			DefenceRepresentativeId = 51,
			Sentence = new MunicipalJusticeSentence { Fine = 2.5m, Hooks = [12] },
			History = ["A finding was appealed"]
		};
		var copy = JsonSerializer.Deserialize<MunicipalJusticeCase>(JsonSerializer.Serialize(original));
		Assert.IsNotNull(copy);
		Assert.AreEqual(original.CrimeId, copy.CrimeId);
		Assert.AreEqual(original.ReliefReason, copy.ReliefReason);
		Assert.AreEqual(original.ReviewNpcAfter, copy.ReviewNpcAfter);
		Assert.AreEqual(original.Testimony[0], copy.Testimony[0]);
		Assert.AreEqual(original.Recusals[0], copy.Recusals[0]);
		Assert.AreEqual(original.DefenceRepresentativeId, copy.DefenceRepresentativeId);
		Assert.AreEqual(2.5m, copy.Sentence!.Fine);
		Assert.IsTrue(MunicipalJusticeRules.IsHeld(copy.State));
		Assert.IsTrue(MunicipalJusticeRules.IsHeld("Open"));
		Assert.IsTrue(MunicipalJusticeRules.IsHeld("ReviewReady"));
		Assert.IsFalse(MunicipalJusticeRules.IsHeld("Final"));
	}
}
