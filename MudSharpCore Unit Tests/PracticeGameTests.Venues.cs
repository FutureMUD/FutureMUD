#nullable enable

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;

namespace MudSharp_Unit_Tests;

public partial class PracticeGameTests
{
	[TestMethod]
	public void Hosting_AcrossMidnight_UsesOneOpeningDayAndClosesAtExactHour()
	{
		Assert.IsFalse(GamingShift.At(5, 17, 18, 0, 24).Open);
		Assert.IsTrue(GamingShift.At(5, 18, 18, 0, 24).Open);
		Assert.IsFalse(GamingShift.At(6, 0, 18, 0, 24).Open);
		var first = GamingShift.At(5, 23, 18, 2, 24);
		Assert.AreEqual(first, GamingShift.At(6, 0, 18, 2, 24));
		Assert.IsFalse(GamingShift.At(6, 2, 18, 2, 24).Open);
		Assert.AreNotEqual(first.Window, GamingShift.At(6, 18, 18, 2, 24).Window);
		Assert.AreEqual(new GamingShift(true, -1), GamingShift.At(0, 2, 8, 8, 12));
		Assert.IsFalse(GamingShift.At(4, 2, 8, 13, 12).Open);
	}

	[TestMethod]
	public void PrivateAdmission_ReloadDoesNotGrantAnotherSeatOrVenueTheSameAdmission()
	{
		var packs = Open(TableGameRules.LastCup(), 2, false);
		var layout = packs[77].Table!;
		layout.Seats[0] = layout.Seats[0] with { Admission = 34 };
		var place = new GamingTable { Service = GameVenues.Private, VenueId = 34 };
		var saved = Reload(packs);
		Assert.IsTrue(GameVenues.Admitted(place, saved.Seats[0], true));
		Assert.IsFalse(GameVenues.Admitted(place, saved.Seats[1], true));
		place.VenueId = 35;
		Assert.IsFalse(GameVenues.Admitted(place, saved.Seats[0], true));
		place.Service = GameVenues.Public;
		Assert.IsTrue(GameVenues.Admitted(place, saved.Seats[1], true));
	}

	[TestMethod]
	public void Venue_ClosedOrDifferentPremises_RestrictNewAgreementsButKeepPracticeIndependent()
	{
		var place = new GamingTable
		{
			Service = GameVenues.Public, MinimumUnit = 3, RoomId = 7,
			Venue = new GamingVenue { Enabled = true }, Games = [new GamingTableGame { RulesId = 5 }]
		};
		Assert.IsTrue(GameVenues.Permitted(place, 7, 5));
		Assert.IsFalse(GameVenues.Permitted(place, 8, 5));
		Assert.IsFalse(GameVenues.Permitted(place, 7, 6));
		Assert.IsFalse(GameVenues.MayStake(place, new GamingShift(false, 7), 3));
		Assert.IsFalse(GameVenues.MayStake(place, new GamingShift(true, 7), 2));
		Assert.IsTrue(GameVenues.MayStake(place, new GamingShift(true, 7), 3));
		place.Service = GameVenues.Lesson;
		Assert.IsFalse(GameVenues.MayStake(place, new GamingShift(true, 7), 3));
		Assert.IsTrue(GameVenues.Permitted(place, 7, 5));
		place.Venue.Enabled = false;
		Assert.IsFalse(GameVenues.Permitted(place, 7, 5));
	}

	[TestMethod]
	public void Hosting_AcceptsOnlyTheCurrentPcJobOrAnActiveNpcContractAtThisShop()
	{
		var venue = new GamingVenue { ShopId = 88, JobListingId = 54 };
		var shop = new Mock<IShop>();
		shop.SetupGet(x => x.Id).Returns(88);
		var person = new Mock<ICharacter>();
		person.SetupGet(x => x.Id).Returns(14);
		person.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		var contract = new Mock<IEmploymentContract>();
		contract.SetupGet(x => x.Id).Returns(84);
		contract.SetupGet(x => x.Employee).Returns(person.Object);
		contract.SetupGet(x => x.Schedule).Returns(WorkSchedule.AnyTime);
		shop.SetupGet(x => x.EmploymentContracts).Returns([contract.Object]);

		Assert.IsNull(GamingDuty.For(person.Object, venue, shop.Object, false));
		Assert.AreEqual(new GamingDuty(null, null), GamingDuty.For(person.Object, venue, shop.Object, true));
		var listing = new Mock<IJobListing>();
		listing.SetupGet(x => x.Id).Returns(54);
		var job = new Mock<IActiveJob>();
		job.SetupGet(x => x.Id).Returns(99);
		job.SetupGet(x => x.Listing).Returns(listing.Object);
		job.SetupGet(x => x.Character).Returns(person.Object);
		person.SetupGet(x => x.ActiveJobs).Returns([job.Object]);
		Assert.AreEqual(new GamingDuty(99, null), GamingDuty.For(person.Object, venue, shop.Object, false));
		job.SetupGet(x => x.IsJobComplete).Returns(true);
		Assert.IsNull(GamingDuty.For(person.Object, venue, shop.Object, false));
		job.SetupGet(x => x.IsJobComplete).Returns(false);
		listing.SetupGet(x => x.IsArchived).Returns(true);
		Assert.IsNull(GamingDuty.For(person.Object, venue, shop.Object, false));
		venue.JobListingId = 55;
		listing.SetupGet(x => x.IsArchived).Returns(false);
		Assert.IsNull(GamingDuty.For(person.Object, venue, shop.Object, false));

		person.SetupGet(x => x.IsPlayerCharacter).Returns(false);
		Assert.AreEqual(new GamingDuty(null, 84), GamingDuty.For(person.Object, venue, shop.Object, false));
		contract.SetupGet(x => x.Status).Returns(EmploymentStatus.Suspended);
		Assert.IsNull(GamingDuty.For(person.Object, venue, shop.Object, false));
		contract.SetupGet(x => x.Status).Returns(EmploymentStatus.Active);
		venue.ShopId = 89;
		Assert.IsNull(GamingDuty.For(person.Object, venue, shop.Object, false));
	}

	[TestMethod]
	public void GamingDuty_ContractOvernightWindow_RejectsOffDutyOrExpired()
	{
		var now = new DateTimeOffset(Now.Date.AddHours(21));
		var contract = new Mock<IEmploymentContract>();
		contract.SetupGet(x => x.Schedule).Returns(new WorkSchedule("Night", TimeSpan.FromHours(21), TimeSpan.FromHours(2)));
		Assert.IsTrue(GamingDuty.OnDuty(contract.Object, now));
		Assert.IsTrue(GamingDuty.OnDuty(contract.Object, now.AddHours(4)));
		Assert.IsFalse(GamingDuty.OnDuty(contract.Object, now.AddHours(5)));
		Assert.IsFalse(GamingDuty.OnDuty(contract.Object, now.AddHours(-1)));
		contract.SetupGet(x => x.EndsAt).Returns(now);
		Assert.IsFalse(GamingDuty.OnDuty(contract.Object, now));
	}

	[TestMethod]
	public void Hosting_ChangesToTermsSeatsAndAutomaticTimeoutsRequireAFreshCheck()
	{
		var table = Open(TableGameRules.LastCup(), 2, false)[77].Table!;
		var next = table.Copy();
		Assert.IsFalse(GamingWork.NeedsNewCheck(table, next, false, false));
		next.Seats[0] = next.Seats[0] with { ReservedUntil = Now };
		Assert.IsFalse(GamingWork.NeedsNewCheck(table, next, false, false));
		Assert.IsTrue(GamingWork.NeedsNewCheck(table, next, true, false));
		Assert.IsTrue(GamingWork.NeedsNewCheck(table, next, false, true));
		next.Seats[0] = next.Seats[0] with { Body = 222 };
		Assert.IsTrue(GamingWork.NeedsNewCheck(table, next, false, false));
		next = table.Copy();
		next.Game!.Quote(new StakeTerms(1, 2, 3, 1, "Keeper"), next);
		Assert.AreEqual(table.Game!.Round, next.Game.Round);
		Assert.IsTrue(GamingWork.NeedsNewCheck(table, next, false, false));
		next = table.Copy();
		next.Game = table.Game.Rematch(next);
		Assert.IsTrue(GamingWork.NeedsNewCheck(table, next, false, false));

		var packs = Open(TableGameRules.LastCup(), 2);
		table = packs[77].Table!;
		var game = table.Game!;
		Assert.IsTrue(game.Decide(game.Turn!.Value, PracticeMove.Check, table, packs, Now));
		Assert.IsTrue(game.Decide(game.Turn!.Value, PracticeMove.Check, table, packs, Now));
		Assert.AreEqual(PracticePhase.Finished, game.Phase);
		Assert.IsFalse(GamingWork.NeedsNewCheck(table, table.Copy(), true, false));
	}

	[TestMethod]
	public void Hosting_OnlyAnIntactMatchingUnfinishedHandOccupiesTheEmployee()
	{
		var packs = Open(TableGameRules.LastCup(), 2);
		var table = packs[77].Table!;
		var game = table.Game!;
		var work = new GamingBooking { SurfaceId = table.Surface, RoundKey = game.Round.ToString("N") };
		Assert.IsTrue(GamingWork.SameHand(work, table));
		Assert.IsTrue(GamingWork.SameHand(work, Reload(packs)));
		Assert.IsFalse(GamingWork.SameHand(work, null));
		Assert.IsFalse(GamingWork.SameHand(work, Open(TableGameRules.LastCup(), 2)[77].Table));
		work.SurfaceId++;
		Assert.IsFalse(GamingWork.SameHand(work, table));
		work.SurfaceId--;
		table = packs[77].Table!;
		game = table.Game!;
		Assert.IsTrue(game.Decide(game.Turn!.Value, PracticeMove.Check, table, packs, Now));
		Assert.IsTrue(game.Decide(game.Turn!.Value, PracticeMove.Check, table, packs, Now));
		Assert.IsFalse(GamingWork.SameHand(work, table));
	}

	[TestMethod]
	public void Hosting_ResetHoldsThePaidBookingButReleasesTheRequestedEmployee()
	{
		var job = new GamingBooking
		{
			ActiveHostId = 2, JobId = 3, GuestId = 9, SlotKey = "1/5", CheckedAt = Now, RoundKey = "a", Fee = 24
		};
		GamingWork.ResetCheck(job);
		Assert.IsNull(job.GuestId);
		Assert.IsNull(job.RoundKey);
		Assert.IsNull(job.CheckedAt);
		Assert.IsNull(job.ReleasedAt);
		Assert.AreEqual(2L, job.ActiveHostId);
		Assert.AreEqual("1/5", job.SlotKey);
		var employee = new GamingBooking { ActiveHostId = 4, ContractId = 7, GuestId = 9, RoundKey = "b" };
		GamingWork.ResetCheck(employee);
		Assert.IsNull(employee.ActiveHostId);
		Assert.IsNotNull(employee.ReleasedAt);
		Assert.IsNull(employee.EarnedAt);
	}

	[TestMethod]
	public void Booking_RequiresCheckedRoundOnActualTableWithDistinctGuestAndAwardsOnce()
	{
		var work = new GamingBooking { ActiveHostId = 3, HostId = 3, GuestId = 8, SurfaceId = 1, RoundKey = "a" };
		bool Witness(PracticeResult result = PracticeResult.Showdown) => GamingWork.CanRecord(work, 1, "a", result);
		Assert.IsFalse(Witness());
		work.CheckedAt = Now;
		Assert.IsTrue(Witness());
		Assert.IsTrue(Witness(PracticeResult.Miss));
		Assert.IsTrue(Witness(PracticeResult.Uncontested));
		Assert.IsFalse(Witness(PracticeResult.Cancelled));
		Assert.IsFalse(GamingWork.CanRecord(work, 1, "b", PracticeResult.Showdown));
		Assert.IsFalse(GamingWork.CanRecord(work, 2, "a", PracticeResult.Showdown));
		work.GuestId = 3;
		Assert.IsFalse(Witness());
		work.GuestId = 8;
		work.PlayedAt = Now;
		Assert.IsFalse(Witness());
		work.PlayedAt = null;
		work.ActiveHostId = null;
		Assert.IsFalse(Witness());
	}
}
