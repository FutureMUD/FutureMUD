#nullable enable

using System;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Community;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using Row = MudSharp.Models.ClanPayrollHistory;

namespace MudSharp_Unit_Tests.Community;

[TestClass]
public class ClanPayrollHistoryTests
{
	[TestMethod]
	public void AccruePay_ZeroGradeAndAppointment_StillApplyCapWithoutCreatingAuditRows()
	{
		using var db = new InMemoryDatabaseTestScope();
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var clan = TestObjectFactory.CreateUninitialized<Clan>();
		typeof(SaveableItem).GetField("_gameworld", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(clan, world.Object);
		clan.Id = 31;
		clan.Calendar = Mock.Of<ICalendar>(x => x.CurrentDateTime == MudDateTime.Never);
		clan.MaximumPeriodsOfUncollectedBackPay = 2;
		var currency = Mock.Of<ICurrency>(x => x.Id == 3);
		var grade = Mock.Of<IPaygrade>(x => x.Id == 4 && x.Name == "Recruit" && x.PayCurrency == currency);
		var appointment = Mock.Of<IAppointment>(x => x.Id == 5 && x.Name == "Porter" && x.Paygrade == grade);
		var member = new ClanMembership(world.Object)
		{
			MemberId = 6,
			Clan = clan,
			Paygrade = grade,
			Rank = Mock.Of<IRank>(x => x.Id == 7),
			Appointments = [appointment]
		};

		member.BackPayDiciontary[currency] = 10M;
		Clan.AccruePay(member, grade);
		Assert.AreEqual(0M, member.BackPayDiciontary[currency]);
		member.BackPayDiciontary[currency] = 10M;
		Clan.AccruePay(member, grade, appointment);
		Assert.AreEqual(0M, member.BackPayDiciontary[currency]);
		Assert.AreEqual(0, db.Context.ClanPayrollHistories.Count());

		Mock.Get(grade).SetupGet(x => x.PayAmount).Returns(2.5M);
		Clan.AccruePay(member, grade);
		Clan.AccruePay(member, grade, appointment);
		Assert.AreEqual(5M, member.BackPayDiciontary[currency]);
		ClanPayrollHistoryEntry.Create(member, currency, 0M, ClanPayrollHistoryType.ManualAdjustment, "Reviewed");
		var history = db.Context.ClanPayrollHistories.OrderBy(x => x.Id).ToList();
		Assert.AreEqual(3, history.Count);
		Assert.AreEqual(2.5M, history[0].Amount);
		Assert.AreEqual(4L, history[0].PaygradeId);
		Assert.IsNull(history[0].AppointmentId);
		Assert.AreEqual(5L, history[1].AppointmentId);
		Assert.AreEqual("Appointment Porter payroll accrual", history[1].Description);
		Assert.AreEqual((int)ClanPayrollHistoryType.ManualAdjustment, history[2].EntryType);
	}

	[TestMethod]
	public void ReadPayrollHistory_SeveralCurrenciesAndFilters_MatchesCompleteHistoryWithBoundedDetails()
	{
		using var db = new InMemoryDatabaseTestScope();
		var history = Enumerable.Range(1, 221).Select(id => new Row
		{
			Id = id,
			ClanId = id > 217 ? 2 : 1,
			CharacterId = id % 2 + 10,
			RankId = id % 5 + 30,
			AppointmentId = id % 3 == 1 ? 90 : null,
			CurrencyId = id % 7 < 2 ? 2 : 1,
			EntryType = id % 3,
			Amount = (id % 3) switch { 0 => id < 70 ? 0M : 1.52M, 1 => -0.5M, _ => -2.55M },
			Description = "History",
			DateTime = "Never"
		}).ToList();
		db.Context.ClanPayrollHistories.AddRange(history);
		db.Context.SaveChanges();
		db.Context.ChangeTracker.Clear();

		Check();
		Check(character: 10);
		Check(rank: 31);
		Check(appointment: 90);
		Check(character: 11, rank: 30, appointment: 90);
		Check(character: 999);
		Assert.IsFalse(db.Context.ChangeTracker.Entries<Row>().Any());

		void Check(long? character = null, long? rank = null, long? appointment = null)
		{
			var expected = history
				.Where(x => x.ClanId == 1 && (!character.HasValue || x.CharacterId == character) &&
				            (!rank.HasValue || x.RankId == rank) && (!appointment.HasValue || x.AppointmentId == appointment))
				.OrderByDescending(x => x.Id)
				.ToList();
			var (latest, totals) = Clan.ReadPayrollHistory(1, character, rank, appointment);
			CollectionAssert.AreEqual(expected.Take(50).Select(x => x.Id).ToArray(), latest.Select(x => x.Id).ToArray());
			Assert.AreEqual(expected.LongCount(), totals.Sum(x => x.Count));
			var expectedGroups = expected.GroupBy(x => (x.CurrencyId, x.EntryType)).ToList();
			Assert.AreEqual(expectedGroups.Count, totals.Count);
			foreach (var (group, total) in expectedGroups.Zip(totals))
			{
				Assert.AreEqual(group.Key.CurrencyId, total.CurrencyId);
				Assert.AreEqual(group.Key.EntryType, (int)total.EntryType);
				Assert.AreEqual(group.Sum(x => x.Amount), total.Amount);
				Assert.AreEqual(group.LongCount(), total.Count);
			}
		}
	}
}
