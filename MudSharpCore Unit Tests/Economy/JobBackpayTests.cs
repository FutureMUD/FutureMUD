#nullable enable

using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Community;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Payment;
using MudSharp.Events;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.FutureProg.Functions;
using MudSharp.FutureProg.Variables;
using MudSharp.TimeAndDate;

namespace MudSharp_Unit_Tests.Economy;

[TestClass]
public class JobBackpayTests
{
	private readonly Mock<ICharacter> _actor = new();
	private readonly Mock<IOngoingJobListing> _listing = new();
	private readonly Mock<IActiveJob> _job = new();
	private readonly Mock<ICurrency> _currency = new();

	public JobBackpayTests()
	{
		_actor.SetupGet(x => x.Id).Returns(27);
		_actor.SetupGet(x => x.ActiveJobs).Returns([_job.Object]);
		_listing.SetupGet(x => x.Id).Returns(74);
		_listing.SetupGet(x => x.MoneyPaidIn).Returns(new DecimalCounter<ICurrency>());
		_listing.SetupGet(x => x.PayCurrency).Returns(_currency.Object);
		_listing.SetupProperty(x => x.Changed);
		_job.SetupGet(x => x.Listing).Returns(_listing.Object);
		_job.SetupGet(x => x.Character).Returns(_actor.Object);
		_job.SetupGet(x => x.BackpayOwed).Returns(new DecimalCounter<ICurrency>());
		_job.SetupGet(x => x.RevenueEarned).Returns(new DecimalCounter<ICurrency>());
		_job.SetupProperty(x => x.FinalPayAvailable);
		_job.SetupProperty(x => x.Changed);
		_job.SetupProperty(x => x.CurrentPerformance, 47.0);
	}

	[TestMethod]
	public void SettleBackpay_PartlyFundedFormerEmployee_UsesCoffersThenTheBankAndKeepsTheBalance()
	{
		var job = _job.Object;
		var coin = _currency.Object;
		var bank = new Mock<IBankAccount>();
		bank.SetupGet(x => x.Currency).Returns(coin);
		bank.SetupGet(x => x.AccountStatus).Returns(BankAccountStatus.Active);
		bank.Setup(x => x.MaximumWithdrawal()).Returns(4M);
		_listing.SetupGet(x => x.BankAccount).Returns(bank.Object);
		_job.SetupGet(x => x.IsJobComplete).Returns(true);
		var now = MudDateTime.Never;
		job.BackpayOwed[coin] = 12M;
		_listing.Object.MoneyPaidIn[coin] = 5M;
		OngoingJobListing.SettleBackpay(job, now);
		Assert.AreEqual(3M, job.BackpayOwed[coin]);
		Assert.AreEqual(9M, job.RevenueEarned[coin]);
		Assert.AreEqual(0M, _listing.Object.MoneyPaidIn[coin]);
		Assert.AreSame(now, job.FinalPayAvailable);
		Assert.IsTrue(_listing.Object.Changed && job.Changed);
		bank.Verify(x => x.WithdrawFromTransaction(4M, It.IsAny<string>()), Times.Once);
		OngoingJobListing.SettleBackpay(job, MudDateTime.Never);
		OngoingJobListing.SettleBackpay(job, MudDateTime.Never);
		Assert.AreEqual(0M, job.BackpayOwed[coin]);
		Assert.AreEqual(12M, job.RevenueEarned[coin]);
		Assert.AreEqual(47.0, job.CurrentPerformance);
		bank.Verify(x => x.WithdrawFromTransaction(3M, It.IsAny<string>()), Times.Once);
		bank.Verify(x => x.WithdrawFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()), Times.Exactly(2));
	}

	[TestMethod]
	public void SettleBackpay_CashCoversDebt_MarksBothSidesForSaving()
	{
		var coin = _currency.Object;
		_listing.Object.MoneyPaidIn[coin] = 6M;
		_job.Object.BackpayOwed[coin] = 5M;
		OngoingJobListing.SettleBackpay(_job.Object, MudDateTime.Never);
		Assert.AreEqual(1M, _listing.Object.MoneyPaidIn[coin]);
		Assert.AreEqual(5M, _job.Object.RevenueEarned[coin]);
		Assert.IsTrue(_listing.Object.Changed && _job.Object.Changed);
		Assert.IsNull(_job.Object.FinalPayAvailable);
	}

	[TestMethod]
	[DataRow(false, BankAccountStatus.Active)]
	[DataRow(true, BankAccountStatus.Locked)]
	public void SettleBackpay_IncompatibleOrFrozenBank_LeavesDebtUnfunded(bool same, BankAccountStatus status)
	{
		var bank = new Mock<IBankAccount>(MockBehavior.Strict);
		bank.SetupGet(x => x.AccountStatus).Returns(status);
		bank.SetupGet(x => x.Currency).Returns(same ? _currency.Object : Mock.Of<ICurrency>());
		_listing.SetupGet(x => x.BankAccount).Returns(bank.Object);
		_job.Object.BackpayOwed[_currency.Object] = 10M;
		OngoingJobListing.SettleBackpay(_job.Object, MudDateTime.Never);
		Assert.AreEqual(10M, _job.Object.BackpayOwed[_currency.Object]);
		Assert.AreEqual(0M, _job.Object.RevenueEarned[_currency.Object]);
		Assert.IsFalse(_job.Object.Changed);
	}

	[TestMethod]
	public void CanAddCashPayment_UnrepresentableTotalOrOverflow_RejectsCredit()
	{
		// With the actual mint, 2 succeeds but 4 takes the three-unit coin and leaves a remainder.
		var currency = new MudSharp.Economy.Currency.Currency(new MudSharp.Models.Currency(), Mock.Of<IFuturemud>());
		currency.AddCoin(Mock.Of<ICoin>(x => x.UseForChange && x.Value == 3M));
		currency.AddCoin(Mock.Of<ICoin>(x => x.UseForChange && x.Value == 2M));
		Assert.IsTrue(CashPayment.CanAddCashPayment(currency, 0M, 2M));
		Assert.IsFalse(CashPayment.CanAddCashPayment(currency, 2M, 2M));
		Assert.IsFalse(CashPayment.CanAddCashPayment(currency, 0M, 2M, 2M));
		Assert.IsFalse(CashPayment.CanAddCashPayment(currency, decimal.MaxValue, 2M));
	}

	[TestMethod]
	public void TryAddBackpay_ActiveJob_RecordsDebtWithoutChangingPerformanceOrCreatingCash()
	{
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var exact = true;
		_currency.Setup(x => x.FindCoinsForAmount(8M, out exact)).Returns(new Dictionary<ICoin, int>());
		var job = new ActiveOngoingJob(new MudSharp.Models.ActiveJob
		{
			Id = 3, CharacterId = 27, JobCommenced = "Never", CurrentPerformance = 4.0,
			BackpayOwed = "<Pays/>", RevenueEarned = "<Pays/>"
		}, _listing.Object, world.Object);
		Assert.IsTrue(job.TryAddBackpay(8M));
		Assert.IsFalse(job.TryAddBackpay(-8M));
		_listing.SetupGet(x => x.IsArchived).Returns(true);
		Assert.IsFalse(job.TryAddBackpay(8M));
		Assert.AreEqual(8M, job.BackpayOwed[_currency.Object]);
		Assert.AreEqual(0M, job.RevenueEarned[_currency.Object]);
		Assert.AreEqual(4.0, job.CurrentPerformance);
		Assert.IsTrue(job.Changed);
	}

	[TestMethod]
	public void JobFunctions_RequireSingleMatchingActiveListingAndCorrectIdentity()
	{
		_job.Setup(x => x.TryAddBackpay(8M)).Returns(true);
		Assert.IsTrue(Call("hasjob", _actor.Object, 74M));
		Assert.IsTrue(Call("addjobbackpay", _actor.Object, 74M, 8M));
		Assert.IsFalse(Call("addjobbackpay", _actor.Object, 74.1M, 8M));
		Assert.IsFalse(Call("addjobbackpay", _actor.Object, 75M, 8M));
		Assert.IsFalse(Call("addjobbackpay", _actor.Object, 74M, 0M));
		_actor.SetupGet(x => x.ActiveJobs).Returns([_job.Object, _job.Object]);
		Assert.IsFalse(Call("addjobbackpay", _actor.Object, 74M, 8M));
		_actor.SetupGet(x => x.ActiveJobs).Returns([_job.Object]);
		_job.SetupGet(x => x.Character).Returns(Mock.Of<ICharacter>(x => x.Id == 28));
		Assert.IsFalse(Call("addjobbackpay", _actor.Object, 74M, 8M));
		_job.SetupGet(x => x.Character).Returns(_actor.Object);
		_job.SetupGet(x => x.IsJobComplete).Returns(true);
		Assert.IsFalse(Call("hasjob", _actor.Object, 74M));
		Assert.IsFalse(Call("addjobbackpay", _actor.Object, 74M, 8M));
		_job.Verify(x => x.TryAddBackpay(It.IsAny<decimal>()), Times.Once);
	}

	[TestMethod]
	public void AddClanBackpay_PreviousMembershipAndNullArguments_NoAdditionalAwards()
	{
		var clan = Mock.Of<IClan>();
		var member = new Mock<IClanMembership>();
		member.SetupGet(x => x.MemberId).Returns(27);
		member.SetupGet(x => x.Clan).Returns(clan);
		member.Setup(x => x.TryAddBackpay(_currency.Object, 8M)).Returns(true);
		_actor.SetupGet(x => x.ClanMemberships).Returns([member.Object]);
		Assert.IsTrue(Call("addclanbackpay", _actor.Object, clan, _currency.Object, 8M));
		Assert.IsFalse(Call("addclanbackpay", _actor.Object, clan, null, 8M));
		Assert.IsFalse(Call("addclanbackpay", _actor.Object, clan, _currency.Object, -8M));
		Assert.IsFalse(Call("addclanbackpay", null, clan, _currency.Object, 8M));
		member.SetupGet(x => x.IsArchivedMembership).Returns(true);
		Assert.IsFalse(Call("addclanbackpay", _actor.Object, clan, _currency.Object, 8M));
		member.Verify(x => x.TryAddBackpay(It.IsAny<ICurrency>(), It.IsAny<decimal>()), Times.Once);
	}

	[TestMethod]
	public void IndependentPositions_OverlappingContracts_OnlyRemoveTheLastGrant()
	{
		var clan = new Mock<IClan>();
		var post = Mock.Of<IAppointment>();
		var member = Mock.Of<IClanMembership>(x => x.Clan == clan.Object);
		Mock.Get(member).SetupGet(x => x.Appointments).Returns([post]);
		_actor.SetupGet(x => x.ClanMemberships).Returns([member]);
		_listing.SetupGet(x => x.ClanMembership).Returns(clan.Object);
		_listing.SetupGet(x => x.ClanAppointment).Returns(post);
		var second = new Mock<IActiveJob>();
		second.SetupGet(x => x.Listing).Returns(Mock.Of<IOngoingJobListing>(x =>
			x.ClanMembership == clan.Object && x.ClanAppointment == post));
		second.SetupGet(x => x.Character).Returns(_actor.Object);
		Assert.AreEqual((false, false), ActiveJobBase.IndependentPositions(member, post, [_job.Object]));
		_actor.SetupGet(x => x.ActiveJobs).Returns([_job.Object, second.Object]);
		ActiveJobBase.ReleaseClanPosition(_job.Object);
		clan.Verify(x => x.RemoveMembership(member), Times.Never);
		clan.Verify(x => x.DismissAppointment(member, post), Times.Never);
		_job.SetupGet(x => x.IsJobComplete).Returns(true);
		ActiveJobBase.ReleaseClanPosition(second.Object);
		clan.Verify(x => x.RemoveMembership(member), Times.Once);
	}

	[TestMethod]
	public void ReleaseClanPosition_IndependentMember_OnlyDismissesAnAppointmentGrantedByTheJob()
	{
		var clan = new Mock<IClan>();
		var post = Mock.Of<IAppointment>();
		var member = new Mock<IClanMembership>();
		member.SetupGet(x => x.Clan).Returns(clan.Object);
		member.SetupGet(x => x.Appointments).Returns([post]);
		_listing.SetupGet(x => x.ClanMembership).Returns(clan.Object);
		_listing.SetupGet(x => x.ClanAppointment).Returns(post);
		_actor.SetupGet(x => x.ClanMemberships).Returns([member.Object]);
		_job.SetupGet(x => x.AlreadyHadClanPosition).Returns(true);
		Assert.AreEqual((true, true), ActiveJobBase.IndependentPositions(member.Object, post, []));
		Assert.AreEqual((true, false), ActiveJobBase.IndependentPositions(member.Object, post, [_job.Object]));
		_job.SetupGet(x => x.AlreadyHadClanAppointment).Returns(true);
		ActiveJobBase.ReleaseClanPosition(_job.Object);
		clan.Verify(x => x.DismissAppointment(member.Object, post), Times.Never);
		_job.SetupGet(x => x.AlreadyHadClanAppointment).Returns(false);
		ActiveJobBase.ReleaseClanPosition(_job.Object);
		clan.Verify(x => x.DismissAppointment(member.Object, post), Times.Once);
		member.SetupGet(x => x.IsArchivedMembership).Returns(true);
		Assert.AreEqual((false, false), ActiveJobBase.IndependentPositions(member.Object, post, []));
		ActiveJobBase.ReleaseClanPosition(_job.Object);
		clan.Verify(x => x.DismissAppointment(member.Object, post), Times.Once);
		clan.Verify(x => x.RemoveMembership(member.Object), Times.Never);
	}

	[TestMethod]
	public void AlreadyHadClanAppointment_LoadsOptionalServiceTermsAlongsidePay()
	{
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var row = new MudSharp.Models.ActiveJob
		{
			Id = 3, CharacterId = 27, JobCommenced = "Never", AlreadyHadClanPosition = true,
			BackpayOwed = "<Pays/>", RevenueEarned = "<Pays AlreadyHadClanAppointment=\"true\"/>"
		};
		Assert.IsTrue(new ActiveOngoingJob(row, _listing.Object, world.Object).AlreadyHadClanAppointment);
		row.RevenueEarned = "<Pays/>";
		Assert.IsFalse(new ActiveOngoingJob(row, _listing.Object, world.Object).AlreadyHadClanAppointment);
	}

	[TestMethod]
	public void RelinquishClanGrants_LaterAppointmentsAndMembershipsAreIndependent()
	{
		var clan = Mock.Of<IClan>();
		var post = Mock.Of<IAppointment>();
		var member = Mock.Of<IClanMembership>(x => x.Clan == clan && x.MemberId == 27);
		_listing.SetupGet(x => x.ClanMembership).Returns(clan);
		_listing.SetupGet(x => x.ClanAppointment).Returns(post);
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var job = new ActiveOngoingJob(new MudSharp.Models.ActiveJob
		{
			Id = 3, CharacterId = 27, JobCommenced = "Never", BackpayOwed = "<Pays/>", RevenueEarned = "<Pays/>"
		}, _listing.Object, world.Object);
		ActiveJobBase.RelinquishClanGrants([job], member, Mock.Of<IAppointment>());
		ActiveJobBase.RelinquishClanGrants([job], Mock.Of<IClanMembership>(x => x.Clan == clan && x.MemberId == 11));
		Assert.IsFalse(job.AlreadyHadClanAppointment);
		Assert.IsFalse(job.AlreadyHadClanPosition);
		ActiveJobBase.RelinquishClanGrants([job], member, post);
		Assert.IsTrue(job.AlreadyHadClanAppointment);
		Assert.IsFalse(job.AlreadyHadClanPosition);
		ActiveJobBase.RelinquishClanGrants([job], member);
		Assert.IsTrue(job.AlreadyHadClanPosition);
		Assert.IsTrue(job.Changed);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void ReleaseClanPosition_OldGrantRevoked_DoesNotSustainANewJobGrant(bool independentMembership)
	{
		var clan = new Mock<IClan>();
		var post = Mock.Of<IAppointment>();
		var member = Mock.Of<IClanMembership>(x => x.Clan == clan.Object && x.MemberId == 27);
		Mock.Get(member).SetupGet(x => x.Appointments).Returns([post]);
		_actor.SetupGet(x => x.ClanMemberships).Returns([member]);
		_listing.SetupGet(x => x.ClanMembership).Returns(clan.Object);
		_listing.SetupGet(x => x.ClanAppointment).Returns(post);
		_job.SetupGet(x => x.AlreadyHadClanPosition).Returns(independentMembership);
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var formerGrant = new ActiveOngoingJob(new MudSharp.Models.ActiveJob
		{
			Id = 3, CharacterId = 27, JobCommenced = "Never", BackpayOwed = "<Pays/>", RevenueEarned = "<Pays/>",
			AlreadyHadClanPosition = independentMembership
		}, _listing.Object, world.Object);
		ActiveJobBase.RelinquishClanGrants([formerGrant], member, independentMembership ? post : null);
		_actor.SetupGet(x => x.ActiveJobs).Returns([formerGrant, _job.Object]);
		ActiveJobBase.ReleaseClanPosition(_job.Object);
		clan.Verify(x => x.RemoveMembership(member), independentMembership ? Times.Never() : Times.Once());
		clan.Verify(x => x.DismissAppointment(member, post), independentMembership ? Times.Once() : Times.Never());
	}

	[TestMethod]
	public void DescribeStartingPay_SeparatesClanScaleFromDirectAndVariableWages()
	{
		_currency.Setup(x => x.Describe(It.IsAny<decimal>(), CurrencyDescriptionPatternType.ShortDecimal))
			.Returns((decimal value, CurrencyDescriptionPatternType _) => value == 0M ? "nothing" : $"{value} coins");
		const string scale = "14 coins every month";
		var clanOnly = OngoingJobListing.DescribeStartingPay(_currency.Object, 0M, 0M, "every week", scale);
		Assert.AreEqual("14 coins every month (clan scale)", clanOnly);
		var mixed = OngoingJobListing.DescribeStartingPay(_currency.Object, 2M, 5M, "every week", scale);
		StringAssert.Contains(mixed, "2 coins");
		StringAssert.Contains(mixed, "5 coins");
		StringAssert.Contains(mixed, "every week (job), 14 coins every month (clan scale)");
		var direct = OngoingJobListing.DescribeStartingPay(_currency.Object, 3M, 3M, "daily", "");
		StringAssert.Contains(direct, "3 coins");
		Assert.IsFalse(direct.Contains("clan"));
	}

	[TestMethod]
	public void DescribeStartingPay_ShowsSingleBookingFeeWithoutPromisingAnExtraPayday()
	{
		const string terms = "4 coins per completed booking at the inn";
		Assert.AreEqual(terms, OngoingJobListing.DescribeStartingPay(_currency.Object, 0, 0, "daily", "", terms));
		Assert.AreEqual($"weekly wage (clan scale) plus {terms}",
			OngoingJobListing.DescribeStartingPay(_currency.Object, 0, 0, "daily", "weekly wage", terms));
	}

	[TestMethod]
	public void IsEligibleForJob_RequiresAnAffirmativeReplyOnEachCheck()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var eligibility = new Mock<IFutureProg>();
		world.Setup(x => x.FutureProgs.Get(17L)).Returns(eligibility.Object);
		eligibility.SetupSequence(x => x.Execute<bool?>(_actor.Object))
			.Returns(true)
			.Returns((bool?)null)
			.Returns(false);
		var post = new Mock<JobListingBase>(new MudSharp.Models.JobListing
		{
			Id = 44, PosterType = "Clan", PosterId = 9, EligibilityProgId = 17, MoneyPaidIn = "<Moneys/>"
		}, world.Object).Object;

		Assert.IsTrue(post.IsEligibleForJob(_actor.Object).Truth);
		Assert.IsFalse(post.IsEligibleForJob(_actor.Object).Truth);
		Assert.IsFalse(post.IsEligibleForJob(_actor.Object).Truth);
		_actor.Verify(x => x.HandleEvent(EventType.CharacterStartedJob, It.IsAny<object[]>()), Times.Never);
	}

	[TestMethod]
	public void BeginJob_NotifiesEmployeeOfSpecificHire_ButLoadingDoesNot()
	{
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		world.Setup(x => x.TryGetCharacter(27, true)).Returns(_actor.Object);
		var contract = new ActiveOngoingJob(new MudSharp.Models.ActiveJob
		{
			Id = 91, CharacterId = 27, JobCommenced = "Never", BackpayOwed = "<Pays/>", RevenueEarned = "<Pays/>"
		}, _listing.Object, world.Object);
		_actor.SetupGet(x => x.ActiveJobs).Returns([contract]);
		_actor.Verify(x => x.HandleEvent(EventType.CharacterStartedJob, It.IsAny<object[]>()), Times.Never);

		contract.BeginJob();

		_actor.Verify(x => x.HandleEvent(EventType.CharacterStartedJob, _actor.Object, 74L, 91L), Times.Once);
	}

	[TestMethod]
	public void StartJob_AcceptedAtTheBoard_StartsOnceAndIgnoresCompletedJobs()
	{
		SetUpHiringCounter();
		_job.SetupGet(x => x.IsJobComplete).Returns(true);
		_listing.SetupGet(x => x.ActiveJobs).Returns([_job.Object]);
		_listing.Setup(x => x.ApplyForJob(_actor.Object))
			.Callback(() => _job.SetupGet(x => x.IsJobComplete).Returns(false))
			.Returns(_job.Object);

		Assert.IsTrue(Call("startjob", _actor.Object, 74M));
		Assert.IsFalse(Call("startjob", _actor.Object, 74M));
		_listing.Verify(x => x.ApplyForJob(_actor.Object), Times.Once);
	}

	[TestMethod]
	public void StartJob_InvalidApplicantOrListing_RejectsWithoutCheckingEligibility()
	{
		SetUpHiringCounter();
		Assert.IsFalse(Call("startjob", null, 74M));
		foreach (var id in new decimal?[] { null, -1M, 0M, 74.5M, 75M, decimal.MaxValue })
		{
			Assert.IsFalse(Call("startjob", _actor.Object, id));
		}

		_actor.SetupGet(x => x.Id).Returns(0);
		Assert.IsFalse(Call("startjob", _actor.Object, 74M));
		_listing.Verify(x => x.IsEligibleForJob(It.IsAny<ICharacter>()), Times.Never);
		_listing.Verify(x => x.ApplyForJob(It.IsAny<ICharacter>()), Times.Never);
	}

	[TestMethod]
	public void StartJob_WithdrawnOffSiteOrIneligible_DoesNotHire()
	{
		SetUpHiringCounter();
		_listing.SetupGet(x => x.IsArchived).Returns(true);
		Assert.IsFalse(Call("startjob", _actor.Object, 74M));
		_listing.SetupGet(x => x.IsArchived).Returns(false);
		_listing.SetupGet(x => x.IsReadyToBePosted).Returns(false);
		Assert.IsFalse(Call("startjob", _actor.Object, 74M));
		_listing.SetupGet(x => x.IsReadyToBePosted).Returns(true);
		_listing.Setup(x => x.IsEligibleForJob(_actor.Object)).Returns((false, "Full"));
		Assert.IsFalse(Call("startjob", _actor.Object, 74M));
		_listing.Setup(x => x.IsEligibleForJob(_actor.Object)).Returns((true, string.Empty));
		_actor.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		Assert.IsFalse(Call("startjob", _actor.Object, 74M));
		_actor.SetupGet(x => x.Location).Returns((IRoom)null!);
		Assert.IsFalse(Call("startjob", _actor.Object, 74M));
		_listing.Verify(x => x.IsEligibleForJob(_actor.Object), Times.Once);
		_listing.Verify(x => x.ApplyForJob(It.IsAny<ICharacter>()), Times.Never);
	}

	private void SetUpHiringCounter()
	{
		var room = Mock.Of<IRoom>();
		var world = new Mock<IFuturemud>();
		world.Setup(x => x.JobListings.Get(74L)).Returns(_listing.Object);
		_actor.SetupGet(x => x.Gameworld).Returns(world.Object);
		_actor.SetupGet(x => x.Location).Returns(room);
		_listing.SetupGet(x => x.IsReadyToBePosted).Returns(true);
		_listing.SetupGet(x => x.EconomicZone.JobFindingRooms).Returns([room]);
		_listing.Setup(x => x.IsEligibleForJob(_actor.Object)).Returns((true, string.Empty));
	}

	private static bool Call(string name, params object?[] args)
	{
		FutureProgTestBootstrap.EnsureInitialised();
		var registration = FutureProg.GetFunctionCompilerInformations().Single(x => x.FunctionName == name);
		Assert.AreEqual(ProgVariableTypes.Boolean, registration.ReturnType);
		var parameters = args.Select((value, i) =>
		{
			var variable = new Mock<IProgVariable>();
			variable.SetupGet(x => x.GetObject).Returns(value!);
			var function = new Mock<IFunction>();
			function.SetupGet(x => x.ReturnType).Returns(registration.Parameters.ElementAt(i));
			function.SetupGet(x => x.Result).Returns(variable.Object);
			function.Setup(x => x.Execute(It.IsAny<IVariableSpace>())).Returns(StatementResult.Normal);
			return function.Object;
		}).ToArray();
		var call = registration.CompilerFunction(parameters, Mock.Of<IFuturemud>());
		Assert.AreEqual(StatementResult.Normal, call.Execute(Mock.Of<IVariableSpace>()));
		return (bool)call.Result.GetObject;
	}
}
