#nullable enable
using System;
using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Community;
using MudSharp.Economy.Civil;

namespace MudSharp_Unit_Tests;

[TestClass]
public class MunicipalCouncilTests
{
	[TestMethod]
	[DataRow(false, "1,0,0,0", true)]
	[DataRow(false, "1,0,0", false)]
	[DataRow(false, "1,-1,0,0", false)]
	[DataRow(false, "0,0,0,0", false)]
	[DataRow(false, "1,1,-1,0", true)]
	[DataRow(true, "1,1,1,1,1,1,1,0", false)]
	[DataRow(true, "1,1,1,1,1,1,1,1", true)]
	[DataRow(true, "1,1,1,1,1,1,1,1,2", false)]
	public void MotionPasses_RespectsQuorumMajorityAndValidVotes(bool extraordinary, string values, bool expected)
	{
		var votes = values.Split(',').Select(int.Parse);
		Assert.AreEqual(expected, MunicipalService.CouncilVotePasses(extraordinary, votes, 4, 8));
	}

	[TestMethod]
	[DataRow("reserve", "98:99:240", true)]
	[DataRow("reserve", "98:98:240", false)]
	[DataRow("reserve", "98:100:240", false)]
	[DataRow("reserve", "98:99:0", false)]
	[DataRow("reserve", "098:99:240", false)]
	[DataRow("reserve", "98:99:24.0", false)]
	[DataRow("levy", "97:240", true)]
	[DataRow("levy", "97: 240", false)]
	[DataRow("levy", "97:240:1", false)]
	[DataRow("anything", "97:240", false)]
	public void FinancialReference_RequiresCanonicalExactInstitutionAndAmount(string kind, string reference, bool expected)
	{
		Assert.AreEqual(expected, MunicipalService.ValidCouncilFinancialReference(kind, reference, 98, 99, 97));
	}

	[TestMethod]
	[DataRow("market:works:480", true)]
	[DataRow("market:errand:24", false)]
	[DataRow("errand:provision:1", false)]
	[DataRow("market:market:480", false)]
	[DataRow("market:unknown:480", false)]
	[DataRow("market:works:0480", false)]
	[DataRow("market:works:0", false)]
	[DataRow("market:works:-1", false)]
	[DataRow("market:works:4.8", false)]
	[DataRow("market:works:480:1", false)]
	public void BudgetReference_RequiresDistinctConfiguredCategoriesAndCanonicalAmount(string reference, bool expected)
	{
		Assert.AreEqual(expected, MunicipalService.ValidCouncilBudgetReference(reference, ["market", "provision", "works", "errand"]));
	}

	[TestMethod]
	public void CouncilSeat_RequiresBothStandingAndAppointmentAndLivingHolder()
	{
		var office = new Municipality
		{
			CivicClanId = 98,
			Council = new MunicipalCouncilPolicy { SeatId = 701, CouncillorRankId = 561 }
		};
		var clan = new Mock<IClan>();
		clan.SetupGet(x => x.Id).Returns(98);
		var rank = new Mock<IRank>();
		rank.SetupGet(x => x.Id).Returns(561);
		var appointment = new Mock<IAppointment>();
		appointment.SetupGet(x => x.Id).Returns(701);
		var character = new Mock<ICharacter>();
		character.SetupGet(x => x.State).Returns(CharacterState.Awake);
		var member = new Mock<IClanMembership>();
		member.SetupGet(x => x.Clan).Returns(clan.Object);
		member.SetupGet(x => x.Rank).Returns(rank.Object);
		member.SetupGet(x => x.MemberCharacter).Returns(character.Object);
		member.SetupGet(x => x.Appointments).Returns([appointment.Object]);
		Assert.IsTrue(MunicipalService.IsCouncilSeat(office, member.Object));
		var judge = new Mock<IAppointment>();
		judge.SetupGet(x => x.Id).Returns(706);
		var bench = new Mock<IClanMembership>();
		bench.SetupGet(x => x.Appointments).Returns([judge.Object]);
		character.SetupGet(x => x.ClanMemberships).Returns([member.Object, bench.Object]);
		var separated = office with { Justice = new MunicipalJusticePolicy { JudgeAppointmentId = 706 } };
		Assert.IsFalse(MunicipalService.EligibleChair(separated, member.Object));
		Assert.IsTrue(MunicipalService.IsCouncilSeat(separated, member.Object));
		bench.SetupGet(x => x.IsArchivedMembership).Returns(true);
		Assert.IsTrue(MunicipalService.EligibleChair(separated, member.Object));
		member.SetupGet(x => x.IsArchivedMembership).Returns(true);
		Assert.IsFalse(MunicipalService.IsCouncilSeat(office, member.Object));
		member.SetupGet(x => x.IsArchivedMembership).Returns(false);
		member.SetupGet(x => x.Appointments).Returns([]);
		Assert.IsFalse(MunicipalService.IsCouncilSeat(office, member.Object));
		member.SetupGet(x => x.Appointments).Returns([appointment.Object]);
		character.SetupGet(x => x.State).Returns(CharacterState.Dead);
		Assert.IsFalse(MunicipalService.IsCouncilSeat(office, member.Object));
	}

	[TestMethod]
	[DataRow("seat", "council-service", true)]
	[DataRow("seat", "inspection", false)]
	[DataRow("deputy-podesta", "judgment", true)]
	[DataRow("deputy-podesta", "court-practice", false)]
	[DataRow("bailiff", "watch-service", true)]
	[DataRow("bailiff", "handover", true)]
	[DataRow("militia-captain", "command", true)]
	[DataRow("militia-captain", "watch-service", false)]
	[DataRow("bailiff", "inspection", false)]
	[DataRow("messenger", "delivery", true)]
	[DataRow("receiver", "receipts", true)]
	[DataRow("unknown", "judgment", false)]
	public void RelevantDuty_OnlyRenewsItsOwnCommission(string role, string activity, bool expected)
	{
		Assert.AreEqual(expected, MunicipalService.IsCouncilDutyActivity(role, activity));
	}

	[TestMethod]
	public void OfferAndLeave_KeepDecisionAndExpiryAcrossRestart()
	{
		var offer = new CouncilApplication
		{
			Id = 5, ApplicantId = 22, Role = "bailiff", Status = CouncilApplicationStatus.Offered,
			DecisionBy = 11, OfferMotionId = 3, OfferedAt = "start", OfferExpiresAt = "end", Renewal = true
		};
		var restored = JsonSerializer.Deserialize<CouncilApplication>(JsonSerializer.Serialize(offer));
		Assert.IsNotNull(restored);
		Assert.AreEqual(CouncilApplicationStatus.Offered, restored.Status);
		Assert.AreEqual("end", restored.OfferExpiresAt);
		Assert.AreEqual(11L, restored.DecisionBy);
		Assert.IsTrue(restored.Renewal);
		var leave = new CouncilLeave
		{
			CharacterId = 22, Status = CouncilLeaveStatus.Approved, Starts = 20, Ends = 120, DecidedBy = 11
		};
		var restoredLeave = JsonSerializer.Deserialize<CouncilLeave>(JsonSerializer.Serialize(leave));
		Assert.IsNotNull(restoredLeave);
		Assert.AreEqual(CouncilLeaveStatus.Approved, restoredLeave.Status);
		Assert.AreEqual(120L, restoredLeave.Ends);
	}

	[TestMethod]
	public void Charter_RoundTripsWithOfficeRulesAndContinuingSeats()
	{
		var charter = new Municipality
		{
			ZoneId = 2,
			CivicClanId = 98,
			Council = new MunicipalCouncilPolicy
			{
				SeatId = 701, ChairId = 679, CouncillorRankId = 561,
				ContinuingNpcIds = [1, 2, 3, 4], RotatingNpcIds = [5, 6, 7, 8, 9, 10, 11, 12],
				Roles = new() { ["market-warden"] = new MunicipalOfficeRule
					{ ClanId = 98, AppointmentId = 703, Qualification = "inspection", AdditionalQualification = "judgment", AdditionalDays = 1 } }
			}
		};
		var result = JsonSerializer.Deserialize<Municipality>(JsonSerializer.Serialize(charter));
		Assert.IsNotNull(result?.Council);
		Assert.AreEqual(12, result.Council.SeatCapacity);
		Assert.AreEqual(8, result.Council.RotatingNpcIds.Length);
		Assert.AreEqual(703L, result.Council.Roles["market-warden"].AppointmentId);
		Assert.AreEqual("inspection", result.Council.Roles["market-warden"].Qualification);
		Assert.AreEqual("judgment", result.Council.Roles["market-warden"].AdditionalQualification);
		Assert.AreEqual(1, result.Council.Roles["market-warden"].AdditionalDays);
	}

	[TestMethod]
	public void RollReview_AutomaticSeatReviewAllowsOneFilingByTheHolderThatDay()
	{
		var records = new CivilRegistry([]);
		var notice = new CouncilReview(2, 41, "day1", "Review of an unattended seat");
		records.Put(2, "MunicipalCouncilReview", "seat:41:3000", notice);
		var finding = notice with { Finding = "I checked attendance and corrected the names." };
		Assert.IsTrue(MunicipalService.TryRecordCouncilFinding(records, finding));
		Assert.IsFalse(MunicipalService.TryRecordCouncilFinding(records, finding with { Finding = "Replacement" }));
		Assert.AreEqual(notice, records.Get<CouncilReview>(2, "MunicipalCouncilReview", "seat:41:3000"));
		Assert.AreEqual(finding, records.Get<CouncilReview>(2, "MunicipalCouncilReview", "41:day1"));
		Assert.IsTrue(MunicipalService.TryRecordCouncilFinding(records, finding with { Day = "day2" }));
	}
}
