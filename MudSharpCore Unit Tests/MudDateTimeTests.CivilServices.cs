#nullable enable

using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Community;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Burial;
using MudSharp.Economy.Civil;
using MudSharp.Framework;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp_Unit_Tests;

public partial class MudDateTimeTests
{
	private sealed class BurialFixture
	{
		private readonly Mock<IFuturemud> _world = new();
		public IFuturemud World => _world.Object;
		public MudDateTime Now { get; set; } = new("1/kep/22 UTC 12:00:00", _testCalendar, _testClock);
		public IEconomicZone Zone { get; }
		public IRoom Room { get; }
		public ICharacter Worker { get; }

		public BurialFixture()
		{
			// Reuse the calendar definitions. The current instant, registry and plots belong to this test.
			_world.SetupGet(x => x.Calendars).Returns(new All<ICalendar> { _testCalendar });
			_world.SetupGet(x => x.Clocks).Returns(new All<IClock> { _testClock });
			var calendar = new Mock<ICalendar>();
			calendar.SetupGet(x => x.CurrentDateTime).Returns(() => Now);
			Zone = Mock.Of<IEconomicZone>(x => x.Id == 7 && x.Gameworld == World &&
				x.FinancialPeriodReferenceCalendar == calendar.Object);
			_world.SetupGet(x => x.EconomicZones).Returns(new All<IEconomicZone> { Zone });
			Room = Mock.Of<IRoom>(x => x.Id == 25 && x.Gameworld == World);
			Worker = Mock.Of<ICharacter>(x => x.Gameworld == World && x.Location == Room);
			CivilRegistry.For(World).Put(7, "BurialGround", "25",
				new BurialGround(7, 25, "garden", "G", 4, 1, 0, [], false));
		}
	}

	[TestMethod]
	public void CivilServices_AuctionNumbers_MatchChronologicalDisplayAndKeepProbatePrivate()
	{
		var f = new BurialFixture();
		var probate = new AuctionItem { ListingDateTime = f.Now, Seller = Mock.Of<IEstate>() };
		var civic = new AuctionItem { ListingDateTime = f.Now - MudTimeSpan.FromDays(1), CivicExhibitId = 8 };
		var house = Mock.Of<IAuctionHouse>(x => x.ActiveAuctionItems == new[] { probate, civic });
		Assert.AreSame(civic, EconomyModule.ResolveAuctionLot(f.Worker, house, "1"));
		Assert.AreSame(probate, EconomyModule.ResolveAuctionLot(f.Worker, house, "#2"));
		Assert.IsNull(EconomyModule.ResolveAuctionLot(f.Worker, house, "0"));
		Assert.IsNull(EconomyModule.ResolveAuctionLot(f.Worker, house, "3"));
		Assert.AreEqual("Probate sale", CourtService.PublicLabel(probate));
		Assert.AreEqual("Civic sale, exhibit #8", CourtService.PublicLabel(civic));
	}

	[TestMethod]
	public void CivilServices_RegisterCounts_BothRowsIgnoreExpiredWorkAndSeparateAnotherGround()
	{
		var f = new BurialFixture();
		var registry = CivilRegistry.For(f.World);
		var first = BurialService.Grounds(f.World).Single();
		var second = first with { RoomId = 26, FirstNumber = 5, Capacity = 4 };
		var area = new[] { first, second };
		var work = BurialService.ReservePlot(f.World, f.Room)!;
		registry.Put(7, "BurialPlot", "26:6", new BurialPlot(7, 26, 6, "G06", 800, null, null, true, false));
		registry.Put(7, "BurialPlot", "27:1", new BurialPlot(7, 27, 1, "C01", 801, null, null, false, true));
		Assert.AreEqual((5, 1, 1), BurialService.CountPlaces(f.World, area));
		f.Now += MudTimeSpan.FromDays(1);
		Assert.AreEqual((5, 1, 0), BurialService.CountPlaces(f.World, area));
		Assert.IsFalse(BurialService.Current(f.World, work));
	}

	[TestMethod]
	public void CivilServices_LastPlot_OnlyUnusedReservationsExpireAfterOneGameDay()
	{
		var f = new BurialFixture();
		var first = BurialService.ReservePlot(f.World, f.Room)!;
		Assert.AreEqual("G04", first.Reference);
		Assert.IsTrue(BurialService.Current(f.World, first));
		Assert.IsFalse(BurialService.HasSpace(f.Worker, f.Room));
		Assert.IsNull(BurialService.ReservePlot(f.World, f.Room));

		f.Now += MudTimeSpan.FromDays(1);
		Assert.IsFalse(BurialService.Current(f.World, first));
		var replacement = BurialService.ReservePlot(f.World, f.Room)!;
		Assert.AreNotEqual(first.WorkToken, replacement.WorkToken);
		BurialService.Release(f.World, first);
		Assert.IsTrue(BurialService.Current(f.World, replacement));

		var occupied = replacement with { ItemId = 83, Occupied = true, EverOccupied = true };
		CivilRegistry.For(f.World).Put(7, "BurialPlot", "25:4", occupied);
		f.Now += MudTimeSpan.FromDays(90);
		Assert.IsNull(BurialService.ReservePlot(f.World, f.Room));
		Assert.IsTrue(BurialService.Available(f.World, 83));
		var work = BurialService.ReserveGrave(f.World, 83)!;
		Assert.IsNull(BurialService.ReserveGrave(f.World, 83));
		BurialService.Release(f.World, work);
		Assert.IsTrue(BurialService.Plots(f.World).Single().Occupied);
		Assert.IsFalse(BurialService.HasSpace(f.Worker, f.Room));
	}

	[TestMethod]
	public void CivilServices_CharitableFuneral_RequiresStoredBodyAndExpiredVigilAndHold()
	{
		var f = new BurialFixture();
		var funeral = new FuneralCase
		{
			Status = FuneralStatus.Stored,
			BurialDue = FuneralCase.AfterDays(f.Zone, 8),
			VigilUntil = FuneralCase.AfterDays(f.Zone, 9),
			HoldUntil = FuneralCase.AfterDays(f.Zone, 11)
		};
		Assert.IsFalse(funeral.Due(f.Zone));
		f.Now += MudTimeSpan.FromDays(8);
		Assert.IsTrue(funeral.HasVigil(f.Zone));
		Assert.IsFalse(funeral.Due(f.Zone));
		f.Now += MudTimeSpan.FromDays(1);
		Assert.IsFalse(funeral.HasVigil(f.Zone));
		Assert.IsTrue(funeral.HasHold(f.Zone));
		Assert.IsFalse(funeral.Due(f.Zone));
		f.Now += MudTimeSpan.FromDays(2);
		Assert.IsTrue(funeral.Due(f.Zone));
		funeral.Status = FuneralStatus.Released;
		Assert.IsFalse(funeral.Due(f.Zone));
		funeral.Status = FuneralStatus.RevivalReview;
		Assert.IsFalse(funeral.Due(f.Zone));
	}
}
