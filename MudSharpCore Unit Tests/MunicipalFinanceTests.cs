#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Economy.Civil;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Community;
using MudSharp.Framework;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp_Unit_Tests;

[TestClass]
[DoNotParallelize]
public class MunicipalFinanceTests
{
	internal static (IFuturemud World, MudDateTime Start) CalendarFixture()
	{
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<MudSharp.Framework.Save.ISaveManager>());
		var calendars = new All<ICalendar>();
		var clocks = new All<IClock>();
		world.SetupGet(x => x.Calendars).Returns(calendars);
		world.SetupGet(x => x.Clocks).Returns(clocks);
		var clock = new Clock(XElement.Parse(@"<Clock><Alias>UTC</Alias><Description>Test</Description><ShortDisplayString>$j:$m:$s</ShortDisplayString><SuperDisplayString>$j:$m:$s</SuperDisplayString><LongDisplayString>$j:$m:$s</LongDisplayString><SecondsPerMinute>60</SecondsPerMinute><MinutesPerHour>60</MinutesPerHour><HoursPerDay>24</HoursPerDay><InGameSecondsPerRealSecond>1</InGameSecondsPerRealSecond><SecondFixedDigits>2</SecondFixedDigits><MinuteFixedDigits>2</MinuteFixedDigits><HourFixedDigits>0</HourFixedDigits><NoZeroHour>false</NoZeroHour><NumberOfHourIntervals>1</NumberOfHourIntervals><HourIntervalNames><HourIntervalName>day</HourIntervalName></HourIntervalNames><HourIntervalLongNames><HourIntervalLongName>day</HourIntervalLongName></HourIntervalLongNames><CrudeTimeIntervals><CrudeTimeInterval text='day' Lower='0' Upper='24'/></CrudeTimeIntervals></Clock>"), world.Object) { Id = 1 };
		var zone = new MudTimeZone(1, 0, 0, "Test", "UTC", clock);
		clock.AddTimezone(zone);
		clock.SetTime(MudTime.CreatePrimaryTime(0, 0, 0, zone, clock));
		clocks.Add(clock);
		var calendar = new Calendar(1, world.Object);
		calendar.SetNoSave(true);
		calendar.SetupTestData();
		calendar.FeedClock = clock;
		calendar.SetDate("1/jan/2026");
		calendars.Add(calendar);
		return (world.Object, new MudDateTime(calendar.CurrentDate, clock.CurrentTime, zone));
	}

	[TestMethod]
	[DataRow(5, 3, 3, 5)]
	[DataRow(100, 2, 3, 5)]
	[DataRow(0, 2, 3, 0)]
	public void TaxAllocation_ConservesUnitsAndRespectsNeeds(int amount, int first, int second, int expected)
	{
		var allocation = MunicipalService.AllocateTax(amount, new decimal[] { first, second });
		Assert.AreEqual((decimal)expected, allocation[0] + allocation[1]);
		Assert.IsTrue(allocation[0] >= 0 && allocation[0] <= first);
		Assert.IsTrue(allocation[1] >= 0 && allocation[1] <= second);
		if (amount == 5)
		{
			CollectionAssert.AreEqual(new decimal[] { 3, 2 }, allocation);
		}
	}

	[TestMethod]
	public void TaxAllocation_RemainderUsesStableOrder()
	{
		CollectionAssert.AreEqual(new decimal[] { 1, 0, 0 },
			MunicipalService.AllocateTax(1, new decimal[] { 1, 1, 1 }));
		CollectionAssert.AreEqual(Array.Empty<decimal>(), MunicipalService.AllocateTax(10, Array.Empty<decimal>()));
	}

	[TestMethod]
	public void VirtualTax_CannotExceedHeadroomOrRoundUp()
	{
		Assert.AreEqual(0M, MunicipalService.VirtualTaxFor(100, 110, 0, 20));
		Assert.AreEqual(4M, MunicipalService.VirtualTaxFor(100, 90.5M, 5, 20));
		Assert.AreEqual(2M, MunicipalService.VirtualTaxFor(100, 10, 20, 2.9M));
		Assert.AreEqual(0M, MunicipalService.VirtualTaxFor(100, 10, 20, -1));
	}

	[TestMethod]
	public void Holds_IncludeUncollectedClaimsFutureTermsAndPendingOrders()
	{
		var book = new MunicipalFinanceBook
		{
			Terms = new Dictionary<string, MunicipalPayTerm>
			{
				["term"] = new("term", "token", 1, 2, 3, 10, 100, 3, "", "", "", 80),
				["closed"] = new("closed", "other", 1, 2, 4, 10, 100, 3, "", "", "", 50, true)
			},
			Payables = new Dictionary<string, MunicipalPayable>
			{
				["claim"] = new("claim", 3, 10, 80, "salary"),
				["paid"] = new("paid", 3, 10, 40, "salary", true)
			},
			Reservations = new Dictionary<string, MunicipalReservation>
			{
				["pending"] = new("pending", "market", "", 4, 5, 25),
				["settled"] = new("settled", "market", "", 4, 5, 50, "Settled")
			}
		};
		var office = new Municipality { Finance = new MunicipalFinancePolicy { CivicAccountId = 10 } };
		Assert.AreEqual(300M, MunicipalService.FinanceHeld(book, 10));
		Assert.AreEqual(325M, MunicipalService.FinanceHeld(office, book, 10));
		Assert.AreEqual(0M, MunicipalService.FinanceHeld(office, book, 11));
	}

	private static (IFuturemud World, Municipality Office) OrderFixture()
	{
		var (world, start) = CalendarFixture();
		var mock = Mock.Get(world);
		var zones = new All<IEconomicZone>();
		var accounts = new All<IBankAccount>();
		var clans = new All<IClan>();
		mock.SetupGet(x => x.EconomicZones).Returns(zones);
		mock.SetupGet(x => x.BankAccounts).Returns(accounts);
		mock.SetupGet(x => x.Clans).Returns(clans);
		var zone = new Mock<IEconomicZone>();
		zone.SetupGet(x => x.Id).Returns(1);
		zone.SetupGet(x => x.FinancialPeriodReferenceCalendar).Returns(world.Calendars.Get(1)!);
		zones.Add(zone.Object);
		var currency = new Mock<ICurrency>();
		currency.SetupGet(x => x.Id).Returns(1);
		var clan = new Mock<IClan>();
		clan.SetupGet(x => x.Id).Returns(2);
		clans.Add(clan.Object);
		var account = new Mock<IBankAccount>();
		account.SetupGet(x => x.Id).Returns(11);
		account.SetupGet(x => x.Currency).Returns(currency.Object);
		account.SetupGet(x => x.AccountStatus).Returns(BankAccountStatus.Active);
		account.SetupGet(x => x.CurrentBalance).Returns(1000);
		account.Setup(x => x.IsAccountOwner(clan.Object)).Returns(true);
		accounts.Add(account.Object);
		var office = new Municipality
		{
			ZoneId = 1, CurrencyId = 1, CivicClanId = 2, CourtClanId = 3, LordshipClanId = 4,
			Finance = new MunicipalFinancePolicy
			{
				Enabled = true, LordshipAccountId = 10, CivicAccountId = 11, CourtAccountId = 12,
				PayDay = 1, PayHour = 0, OrderCaps = new() { ["market"] = 20 }
			}
		};
		MunicipalService.SaveCharter(world, office);
		CivilRegistry.For(world).Put(1, "MunicipalFinance", "book", new MunicipalFinanceBook
		{
			Commissioned = true, PeriodStart = start.GetDateTimeString()
		});
		return (world, office);
	}

	[TestMethod]
	public void TaxReceipts_SurviveLedgerRetentionAndCannotBeSignedTwice()
	{
		VirtualCashLedger.ClearInMemoryForTests();
		try
		{
			var (world, office) = OrderFixture();
			var zone = Mock.Get(world.EconomicZones.Get(1)!);
			var currency = Mock.Of<ICurrency>(x => x.Id == 1);
			zone.SetupGet(x => x.Gameworld).Returns(world);
			zone.SetupGet(x => x.Currency).Returns(currency);
			zone.SetupGet(x => x.FrameworkItemType).Returns("EconomicZone");
			VirtualCashLedger.Credit(zone.Object, currency, 7, null, null, "ShopTax", "shop tax");
			VirtualCashLedger.Credit(zone.Object, currency, 5, null, null, "Other", "other credit");
			VirtualCashLedger.Credit(zone.Object, currency, 3, null, null, "HotelTax", "hotel tax");
			VirtualCashLedger.ApplyStatementRetention(new long[] { 1, 2, 3 });
			Assert.IsTrue(MunicipalService.ReceiptTax(world, office, out var amount));
			Assert.AreEqual(10M, amount);
			Assert.IsFalse(MunicipalService.ReceiptTax(world, office, out _));
			VirtualCashLedger.Credit(zone.Object, currency, 2, null, null, "LendingTax", "lending tax");
			Assert.IsTrue(MunicipalService.ReceiptTax(world, office, out amount));
			Assert.AreEqual(2M, amount);
			var book = CivilRegistry.For(world).Get<MunicipalFinanceBook>(1, "MunicipalFinance", "book")!;
			Assert.AreEqual(12M, book.UnallocatedRealTax);
			Assert.AreEqual(12M, book.PendingMeasuredTax);
			Assert.AreEqual(2, book.TaxSignatures.Count);
		}
		finally { VirtualCashLedger.ClearInMemoryForTests(); }
	}

	[TestMethod]
	public void Orders_RequireIndependentVerificationAndCannotBePaidTwice()
	{
		var (world, office) = OrderFixture();
		Assert.IsTrue(MunicipalService.TryReserve(world, office, "market:one", 10, 20, 12, out _));
		Assert.IsTrue(MunicipalService.TryReserve(world, office, "market:one", 10, 20, 12, out _));
		Assert.IsFalse(MunicipalService.TryReserve(world, office, "market:two", 10, 21, 9, out _));
		Assert.IsFalse(MunicipalService.TrySettle(world, office, "market:one", 10, out _));
		Assert.IsFalse(MunicipalService.TrySettle(world, office, "market:one", 20, out _));
		Assert.IsTrue(MunicipalService.TrySettle(world, office, "market:one", 30, out _));
		Assert.IsTrue(MunicipalService.TrySettle(world, office, "market:one", 30, out _));
		Assert.IsFalse(MunicipalService.TrySettle(world, office, "market:one", 31, out _));
		Assert.IsFalse(MunicipalService.CancelReservation(world, office, "market:one", out _));
		var book = CivilRegistry.For(world).Get<MunicipalFinanceBook>(1, "MunicipalFinance", "book")!;
		Assert.AreEqual(1, book.Payables.Count);
		Assert.AreEqual(12M, book.Payables["order:market:one"].Amount);
		Assert.AreEqual(12M, MunicipalService.FinanceHeld(office, book, 11));
	}

	[TestMethod]
	public void Orders_CancellationReleasesAllocationButDoesNotPermitReferenceReuse()
	{
		var (world, office) = OrderFixture();
		Assert.IsFalse(MunicipalService.TryReserve(world, office, "unknown:one", 10, 20, 1, out _));
		Assert.IsFalse(MunicipalService.TryReserve(world, office, "market:one", 10, 10, 1, out _));
		Assert.IsTrue(MunicipalService.TryReserve(world, office, "market:one", 10, 20, 20, out _));
		Assert.IsTrue(MunicipalService.CancelReservation(world, office, "market:one", out _));
		Assert.IsTrue(MunicipalService.CancelReservation(world, office, "market:one", out _));
		Assert.IsFalse(MunicipalService.TryReserve(world, office, "market:one", 10, 20, 20, out _));
		Assert.IsTrue(MunicipalService.TryReserve(world, office, "market:two", 10, 20, 20, out _));
	}

	[TestMethod]
	public void Salary_UsesCalendarMonthsAndNeverBooksTheSamePeriodTwice()
	{
		var (world, start) = CalendarFixture();
		var office = new Municipality { Finance = new MunicipalFinancePolicy { PayDay = 1, PayHour = 0 } };
		var end = start + MudTimeSpan.FromMonths(3);
		var first = start + MudTimeSpan.FromMonths(1);
		Assert.AreEqual(300M, MunicipalService.FinanceEarned(office, start, end, 100, 3));
		Assert.AreEqual(0M, MunicipalService.FinanceEarned(office, start, start, 100, 3));
		var term = new MunicipalPayTerm("term", "token", 1, 2, 3, 10, 100, 3,
			start.GetDateTimeString(), end.GetDateTimeString(), "");
		var book = MunicipalService.BookEarned(world, office, new MunicipalFinanceBook(), term, first, false);
		Assert.AreEqual(100M, book.Terms["term"].Booked);
		Assert.AreEqual(1, book.Payables.Count);
		book = MunicipalService.BookEarned(world, office, book, book.Terms["term"], first, false);
		Assert.AreEqual(1, book.Payables.Count);
		book = MunicipalService.BookEarned(world, office, book, book.Terms["term"], end, true);
		Assert.AreEqual(300M, book.Terms["term"].Booked);
		Assert.IsTrue(book.Terms["term"].Closed);
		Assert.AreEqual(2, book.Payables.Count);
		Assert.AreEqual(300M, MunicipalService.FinanceHeld(book, 10));
	}

	[TestMethod]
	public void Salary_ClosingEarlyReleasesUnearnedReservation()
	{
		var (world, start) = CalendarFixture();
		var office = new Municipality { Finance = new MunicipalFinancePolicy { PayDay = 1, PayHour = 0 } };
		var end = start + MudTimeSpan.FromMonths(3);
		var term = new MunicipalPayTerm("term", "token", 1, 2, 3, 10, 100, 3,
			start.GetDateTimeString(), end.GetDateTimeString(), "");
		var book = MunicipalService.BookEarned(world, office, new MunicipalFinanceBook(), term,
			start + MudTimeSpan.FromMonths(1), true);
		Assert.IsTrue(book.Terms["term"].Closed);
		Assert.AreEqual(100M, MunicipalService.FinanceHeld(book, 10));
	}

	[TestMethod]
	public void Salary_AcrossAShortMonthPaysTheFullPublishedRateAndDefersResignedDebt()
	{
		var (world, dayOne) = CalendarFixture();
		var office = new Municipality { Finance = new MunicipalFinancePolicy { PayDay = 19, PayHour = 9 } };
		var start = dayOne + MudTimeSpan.FromDays(23);
		var next = MunicipalService.FinanceNextPeriod(office, MunicipalService.FinancePeriod(office, start));
		var following = MunicipalService.FinanceNextPeriod(office, next);
		var end = start + MudTimeSpan.FromMonths(3);
		var term = new MunicipalPayTerm("term", "token", 1, 2, 3, 10, 4800, 3,
			start.GetDateTimeString(), end.GetDateTimeString(), "");
		var freeze = MunicipalService.BookEarned(world, office, new MunicipalFinanceBook(), term,
			start + MudTimeSpan.FromDays(2), true);
		Assert.AreEqual(next.GetDateTimeString(), freeze.Payables.Values.Single().PayableOn);
		var first = MunicipalService.BookEarned(world, office, new MunicipalFinanceBook(), term, next, false);
		var second = MunicipalService.BookEarned(world, office, first, first.Terms["term"], following, false);
		Assert.AreEqual(4800M, second.Terms["term"].Booked - first.Terms["term"].Booked);
		Assert.AreEqual(4800M, second.Payables.Values.Single(x => x.PayableOn == following.GetDateTimeString()).Amount);
		Assert.AreEqual(14400M, MunicipalService.FinanceEarned(office, start, end, 4800M, 3));
	}

	[TestMethod]
	[DataRow("budget", "market:works:24")]
	[DataRow("reserve", "4:2:24")]
	[DataRow("levy", "3:24")]
	public void CouncilMandate_OnlyAnUnusedExactApprovalInTheCurrentPayPeriodIsValid(string kind, string reference)
	{
		var (world, office) = OrderFixture();
		var register = CivilRegistry.For(world);
		var calendar = world.Calendars.Get(1)!;
		var start = calendar.CurrentDateTime;
		var approval = new CouncilMotion
		{
			ZoneId = office.ZoneId, Kind = kind, Reference = reference,
			Status = CouncilMotionStatus.Passed, ResolvedAt = start.GetDateTimeString()
		};
		void Put(long id, CouncilMotion motion) =>
			register.Put(office.ZoneId, "MunicipalCouncilMotion", id.ToString(), motion with { Id = id });
		Put(1, approval with { ResolvedAt = (start - MudTimeSpan.FromSeconds(1)).GetDateTimeString() });
		Put(2, approval with { Status = CouncilMotionStatus.Open });
		Put(3, approval with { Status = CouncilMotionStatus.Failed });
		Put(4, approval with { Executed = true });
		Put(5, approval with { ResolvedAt = "never" });
		Put(6, approval with { ResolvedAt = "" });
		Put(7, approval with { ResolvedAt = (start + MudTimeSpan.FromMonths(2)).GetDateTimeString() });
		Assert.IsFalse(MunicipalService.CouncilMandate(world, office, kind, reference, out _));
		Put(8, approval);
		Assert.IsFalse(MunicipalService.CouncilMandate(world, office, kind, reference + "0", out _));
		Assert.IsTrue(MunicipalService.CouncilMandate(world, office, kind, reference, out var number));
		Assert.AreEqual(8L, number);
		MunicipalService.MarkCouncilMandateUsed(world, office, number);
		Assert.IsFalse(MunicipalService.CouncilMandate(world, office, kind, reference, out _));
		Put(9, approval);
		calendar.SetDate((start + MudTimeSpan.FromMonths(1)).Date.GetDateString());
		Assert.IsFalse(MunicipalService.CouncilMandate(world, office, kind, reference, out _));
	}

	[TestMethod]
	public void CouncilMandate_AResolutionInThePreviousMonthSurvivesUntilTheConfiguredPayday()
	{
		var (world, configured) = OrderFixture();
		var office = configured with { Finance = configured.Finance with { PayDay = 19, PayHour = 9 } };
		var calendar = world.Calendars.Get(1)!;
		var accountDay = calendar.CurrentDateTime + MudTimeSpan.FromDays(18) + MudTimeSpan.FromHours(9);
		const string reference = "market:works:1";
		CivilRegistry.For(world).Put(1, "MunicipalCouncilMotion", "1", new CouncilMotion
		{
			ZoneId = 1, Id = 1, Kind = "budget", Reference = reference,
			Status = CouncilMotionStatus.Passed, ResolvedAt = accountDay.GetDateTimeString()
		});
		var next = MunicipalService.FinanceNextPeriod(office, accountDay);
		calendar.SetDate(next.Date.GetDateString());
		calendar.FeedClock.SetTime((next - MudTimeSpan.FromSeconds(1)).Time);
		Assert.IsTrue(MunicipalService.CouncilMandate(world, office, "budget", reference, out _));
		calendar.FeedClock.SetTime(next.Time);
		Assert.IsFalse(MunicipalService.CouncilMandate(world, office, "budget", reference, out _));
	}
}
