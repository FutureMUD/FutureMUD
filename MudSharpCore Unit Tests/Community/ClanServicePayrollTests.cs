#nullable enable

using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Community;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;

namespace MudSharp_Unit_Tests.Community;

[TestClass]
public class ClanServicePayrollTests
{
	private readonly Mock<IFuturemud> _world = new();
	private readonly Mock<ICurrency> _currency = new();
	private readonly Clan _clan = TestObjectFactory.CreateUninitialized<Clan>();
	private readonly IPaygrade _grade;
	private readonly ClanMembership _member;

	public ClanServicePayrollTests()
	{
		_world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		typeof(SaveableItem).GetField("_gameworld", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(_clan, _world.Object);
		_clan.Id = 31;
		_clan.Calendar = Mock.Of<ICalendar>(x => x.CurrentDateTime == MudDateTime.Never);
		_clan.MaximumPeriodsOfUncollectedBackPay = 2;
		_currency.SetupGet(x => x.Id).Returns(3);
		var exact = true;
		_currency.Setup(x => x.FindCoinsForAmount(It.Is<decimal>(n => n % 1 == 0), out exact))
			.Returns(new Dictionary<ICoin, int>());
		_grade = Mock.Of<IPaygrade>(x => x.Id == 4 && x.Name == "Recruit" && x.PayCurrency == _currency.Object &&
		                                  x.PayAmount == 10M);
		_member = new ClanMembership(_world.Object)
		{
			MemberId = 6, Clan = _clan, Paygrade = _grade,
			Rank = Mock.Of<IRank>(x => x.Id == 7 && x.Privileges == ClanPrivilegeType.All)
		};
	}

	[TestMethod]
	public void AccruePay_ArchivedMember_KeepsExistingDebtWithoutAuthorityOrNewPay()
	{
		using var db = new InMemoryDatabaseTestScope();
		_member.IsArchivedMembership = true;
		_member.BackPayDiciontary[_currency.Object] = 5M;
		Clan.AccruePay(_member, _grade);
		Clan.AccruePay(_member, _grade, Mock.Of<IAppointment>());
		Assert.IsFalse(_member.TryAddBackpay(_currency.Object, 2M));
		Assert.AreEqual(5M, _member.BackPayDiciontary[_currency.Object]);
		Assert.AreEqual(ClanPrivilegeType.None, _member.NetPrivileges);
		Assert.AreEqual(0, db.Context.ClanPayrollHistories.Count());
	}

	[TestMethod]
	public void TryAddBackpay_CapAndCashChecks_AcceptsWholeAwardsOnly()
	{
		using var db = new InMemoryDatabaseTestScope();
		_member.BackPayDiciontary[_currency.Object] = 18M;
		Assert.IsFalse(_member.TryAddBackpay(_currency.Object, 0M));
		Assert.IsFalse(_member.TryAddBackpay(_currency.Object, -1M));
		Assert.IsFalse(_member.TryAddBackpay(_currency.Object, 0.5M));
		Assert.IsFalse(_member.TryAddBackpay(_currency.Object, 3M));
		Assert.AreEqual(18M, _member.BackPayDiciontary[_currency.Object]);
		Assert.IsTrue(_member.TryAddBackpay(_currency.Object, 2M));
		Assert.AreEqual(20M, _member.BackPayDiciontary[_currency.Object]);
		Assert.IsTrue(_member.Changed);
		var entry = db.Context.ClanPayrollHistories.Single();
		Assert.AreEqual(2M, entry.Amount);
		Assert.AreEqual(6L, entry.CharacterId);
		Assert.AreEqual(31L, entry.ClanId);
		Assert.AreEqual((int)ClanPayrollHistoryType.PayAccrued, entry.EntryType);
	}

	[TestMethod]
	public void StartingTerms_AppointmentMinimumAndUnpaidRank_UseOnlyValidGrades()
	{
		var unpaid = Mock.Of<IRank>(x => x.RankNumber == 1);
		var other = Mock.Of<IPaygrade>(x => x.PayAmount == 12M);
		var paid = Mock.Of<IRank>(x => x.RankNumber == 2);
		Mock.Get(unpaid).SetupGet(x => x.Paygrades).Returns([]);
		Mock.Get(paid).SetupGet(x => x.Paygrades).Returns([other, _grade]);
		var clan = Mock.Of<IClan>();
		Mock.Get(clan).SetupGet(x => x.Ranks).Returns([paid, unpaid]);
		var office = Mock.Of<IAppointment>(x => x.MinimumRankToHold == paid);
		Assert.IsNull(OngoingJobListing.StartingTerms(clan, null, null, null).Paygrade);
		Assert.AreEqual((paid, _grade), OngoingJobListing.StartingTerms(clan, null, office, null));
		Assert.AreEqual((paid, other), OngoingJobListing.StartingTerms(clan, paid, null, other));
		Assert.IsNull(OngoingJobListing.StartingTerms(clan, unpaid, null, other).Paygrade);
	}

	[TestMethod]
	public void Reactivate_FormerMember_ReusesHistoryAndRestoresOfferIncludingDefaultGrade()
	{
		var actor = new Mock<ICharacter>();
		_member.IsArchivedMembership = true;
		_member.Paygrade = null;
		_member.BackPayDiciontary[_currency.Object] = 8M;
		var rank = Mock.Of<IRank>();
		Mock.Get(rank).SetupGet(x => x.Paygrades).Returns([_grade]);
		var terms = OngoingJobListing.StartingTerms(_clan, rank, null, null);
		ClanMembership.Reactivate(_member, actor.Object, terms.Rank, terms.Paygrade, 11L);
		Assert.IsFalse(_member.IsArchivedMembership);
		Assert.AreSame(rank, _member.Rank);
		Assert.AreSame(_grade, _member.Paygrade);
		Assert.AreEqual(11L, _member.ManagerId);
		Assert.AreEqual(8M, _member.BackPayDiciontary[_currency.Object]);
		actor.Verify(x => x.AddMembership(_member), Times.Once);
	}

	[TestMethod]
	public void PaydayMemberships_FormerAndBonusOnlyMembers_ExposeOnlyOwnPositiveClaims()
	{
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Id).Returns(700);
		actor.SetupGet(x => x.Identity).Returns(Mock.Of<ICharacterIdentity>(x => x.Id == 6));
		actor.SetupGet(x => x.Gameworld).Returns(_world.Object);
		var clan = Mock.Of<IClan>(x => x.Id == 55);
		_member.Clan = clan;
		var other = new ClanMembership(_world.Object) { MemberId = 7, Clan = clan, IsArchivedMembership = true };
		other.BackPayDiciontary[_currency.Object] = 10M;
		_member.IsArchivedMembership = true;
		_member.BackPayDiciontary[_currency.Object] = 3M;
		Mock.Get(clan).SetupGet(x => x.Memberships).Returns([_member, other]);
		_world.SetupGet(x => x.Clans).Returns(new All<IClan> { clan });
		actor.SetupGet(x => x.ClanMemberships).Returns([]);
		Assert.AreSame(_member, ClanModule.PaydayMemberships(actor.Object).Single());
		_member.BackPayDiciontary.Clear();
		Assert.IsFalse(ClanModule.PaydayMemberships(actor.Object).Any());
		_member.IsArchivedMembership = false;
		_member.Paygrade = null;
		actor.SetupGet(x => x.ClanMemberships).Returns([_member]);
		Assert.IsFalse(ClanModule.PaydayMemberships(actor.Object).Any());
		_member.BackPayDiciontary[_currency.Object] = 2M;
		Assert.AreSame(_member, ClanModule.PaydayMemberships(actor.Object).Single());
	}
}
