#nullable enable

using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Community;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Property;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Listeners;
using MudSharp.TimeAndDate.Time;
using PropertyRow = MudSharp.Models.Property;
using LeaseRow = MudSharp.Models.PropertyLease;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PropertyLeaseSchedulingTests
{
	private sealed class Fixture
	{
		private readonly Mock<IFuturemud> _world;
		private readonly ICalendar _calendar;
		private readonly List<ListenerBase> _listeners = [];
		public List<EconomicActivityEvent> Activity { get; } = [];
		public int ActiveListeners => _listeners.Count(listener => listener.Payload is not null);
		public IClock Clock => _calendar.FeedClock;

		public Fixture()
		{
			_world = EconomicZoneTests.CreateNativeFinancialPeriodTestWorld(Mock.Of<ISaveManager>(), out _calendar);
			_world.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
			_world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
			_world.SetupGet(x => x.Stables).Returns(new All<IStable>());
			_world.SetupGet(x => x.Properties).Returns(new All<IProperty>());
			_world.SetupGet(x => x.Hospitals).Returns(new All<IHospital>());
			var zone = new Mock<IEconomicZone>();
			zone.SetupGet(x => x.Id).Returns(1);
			zone.SetupGet(x => x.FinancialPeriodReferenceCalendar).Returns(_calendar);
			zone.SetupGet(x => x.Currency).Returns(_world.Object.Currencies.Get(1)!);
			_world.SetupGet(x => x.EconomicZones).Returns(new All<IEconomicZone> { zone.Object });
			_world.Setup(x => x.Add(It.IsAny<ITemporalListener>()))
				.Callback<ITemporalListener>(listener => _listeners.Add((ListenerBase)listener));
			var analytics = new Mock<IEconomyAnalyticsService>();
			analytics.Setup(x => x.RecordActivity(It.IsAny<EconomicActivityEvent>()))
				.Callback<EconomicActivityEvent>(Activity.Add);
			_world.SetupGet(x => x.EconomyAnalytics).Returns(analytics.Object);
		}

		public void At(int year, int day, int hour, int minute, int second, string month = "january")
		{
			_calendar.SetDate($"{day}/{month}/{year}");
			Clock.SetTime(MudTime.CreatePrimaryTime(second, minute, hour, Clock.PrimaryTimezone, Clock));
		}

		public Property Load(decimal balance = 48m, string interval = "every 1 years +000",
			bool history = false, bool active = true, int endYear = 2099)
		{
			const string start = "1_19/january/2000_1_utc 10:55:23";
			var row = new PropertyRow
			{
				Id = 12, Name = "Weighing House", EconomicZoneId = 1, LastChangeOfOwnership = start,
				LeaseOrderId = 17, LeaseId = active ? 21 : null
			};
			row.LeaseOrders.Add(new MudSharp.Models.PropertyLeaseOrder
			{
				Id = 17, PropertyId = 12, Interval = interval, PricePerInterval = 24m,
				PropertyOwnerConsentInfo = "<Owners />", MinimumLeaseDurationDays = 365,
				MaximumLeaseDurationDays = 365
			});

			LeaseRow Lease(long id, int end) => new()
			{
				Id = id, PropertyId = 12, LeaseOrderId = 17, LeaseholderReference = "7|Clan",
				PricePerInterval = 24m, PaymentBalance = balance, LeaseStart = start, LastLeasePayment = start,
				LeaseEnd = $"1_19/january/{end}_1_utc 10:55:23", Interval = interval, TenantInfo = "<Tenants />"
			};

			if (history) row.PropertyLeases.Add(Lease(20, 2001));
			if (active) row.PropertyLeases.Add(Lease(21, endYear));
			return new Property(row, _world.Object);
		}
	}

	[TestMethod]
	[DataRow(7, 53, 36)]
	[DataRow(10, 55, 23)]
	[DataRow(11, 49, 47)]
	public void Load_SigningDayKeepsBothPrepaidPeriods(int hour, int minute, int second)
	{
		var f = new Fixture();
		f.At(2000, 19, hour, minute, second);
		var lease = f.Load().Lease;
		Assert.AreEqual(48m, lease.PaymentBalance);
		Assert.AreEqual(2, f.ActiveListeners);
		f.Clock.CurrentTime.AddSeconds(5 * 3600);
		Assert.AreEqual(48m, lease.PaymentBalance);
		Assert.IsEmpty(f.Activity);
	}

	[TestMethod]
	public void Load_RearmingAndTwoAnniversariesChargeExactlyOnceEach()
	{
		var f = new Fixture();
		f.At(2000, 19, 11, 49, 47);
		var lease = f.Load().Lease;
		lease.SetupListeners();
		lease.SetupListeners();
		Assert.AreEqual(2, f.ActiveListeners);
		foreach (var year in new[] { 2001, 2002 })
		{
			f.At(year, 18, 23, 59, 59);
			f.Clock.CurrentTime.AddSeconds(1);
			f.Clock.CurrentTime.AddSeconds(10 * 3600 + 55 * 60 + 22);
			Assert.AreEqual(year - 2001, f.Activity.Count);
			f.Clock.CurrentTime.AddSeconds(1);
			Assert.AreEqual(year - 2000, f.Activity.Count);
			Assert.AreEqual(48m - 24m * f.Activity.Count, lease.PaymentBalance);
			Assert.AreEqual(2, f.ActiveListeners);
		}

		Assert.IsTrue(f.Activity.All(x => x.Amount == 24m && x.ReferenceId == 21 &&
			x.Classification == EconomicVolumeClassification.AccruedExchange));
	}

	[TestMethod]
	[DataRow(23)]
	[DataRow(24)]
	public void Load_AnniversaryAlreadyProcessedDoesNotReplay(int second)
	{
		var f = new Fixture();
		f.At(2001, 19, 10, 55, second);
		var lease = f.Load(24m).Lease;
		f.Clock.CurrentTime.AddSeconds(60);
		Assert.AreEqual(24m, lease.PaymentBalance);
		Assert.IsEmpty(f.Activity);
	}

	[TestMethod]
	public void Load_UpcomingAnniversaryStillFiresAtItsOriginalSecond()
	{
		var f = new Fixture();
		f.At(2001, 19, 10, 55, 22);
		var lease = f.Load().Lease;
		f.Clock.CurrentTime.AddSeconds(1);
		Assert.AreEqual(24m, lease.PaymentBalance);
		Assert.HasCount(1, f.Activity);
	}

	[TestMethod]
	public void Load_HistoricalRecordsAreDormantAndExpiryDoesNotBill()
	{
		var f = new Fixture();
		f.At(2002, 19, 10, 55, 22);
		var historyOnly = f.Load(history: true, active: false);
		Assert.IsNull(historyOnly.Lease);
		Assert.AreEqual(0, f.ActiveListeners);
		var current = f.Load(history: true, endYear: 2002);
		var lease = current.Lease;
		f.Clock.CurrentTime.AddSeconds(60);
		Assert.IsNull(current.Lease);
		Assert.HasCount(2, current.ExpiredLeases.ToList());
		Assert.AreEqual(0, f.ActiveListeners);
		Assert.AreEqual(48m, lease.PaymentBalance);
		Assert.IsEmpty(f.Activity);
	}

	[TestMethod]
	public void Load_MonthlyChargeSurvivesReloadAndRearming()
	{
		const string monthly = "every 1 months +000";
		var f = new Fixture();
		f.At(2000, 19, 10, 55, 22, "february");
		var original = f.Load(interval: monthly).Lease;
		f.Clock.CurrentTime.AddSeconds(1);
		Assert.HasCount(1, f.Activity);
		Assert.AreEqual(24m, original.PaymentBalance);

		var reloaded = new Fixture();
		reloaded.At(2000, 19, 10, 56, 0, "february");
		var lease = reloaded.Load(original.PaymentBalance, monthly).Lease;
		lease.SetupListeners();
		Assert.IsEmpty(reloaded.Activity);
		Assert.AreEqual(24m, lease.PaymentBalance);
		reloaded.At(2000, 18, 23, 59, 59, "march");
		reloaded.Clock.CurrentTime.AddSeconds(1);
		reloaded.Clock.CurrentTime.AddSeconds(10 * 3600 + 55 * 60 + 23);
		Assert.HasCount(1, reloaded.Activity);
		Assert.AreEqual(0m, lease.PaymentBalance);
	}

	[TestMethod]
	[DoNotParallelize]
	public void Expiry_RenewalCarriesCreditAndOnlyTheNewLeaseAccruesRent()
	{
		using var db = new InMemoryDatabaseTestScope();
		using var handle = new FMDB();
		var f = new Fixture();
		f.At(2001, 19, 10, 55, 22);
		var property = f.Load(interval: "every 1 months +000", endYear: 2001);
		var prior = property.Lease;
		prior.AutoRenew = true;
		prior.BondPayment = 30M;
		property.LeaseOrder.RekeyOnLeaseEnd = true;
		var key = new Mock<IPropertyKey>();
		key.SetupGet(x => x.IsReturned).Returns(true);
		key.SetupGet(x => x.GameItem).Returns(Mock.Of<IGameItem>());
		property.AddKey(key.Object);
		prior.Leaseholder = Mock.Of<IClan>(x => x.Id == 7L && x.FrameworkItemType == "Clan");
		f.Clock.CurrentTime.AddSeconds(60);
		var renewal = property.Lease;
		Assert.AreNotSame(prior, renewal);
		prior.TerminateLease();
		Assert.AreSame(renewal, property.Lease);
		key.VerifySet(x => x.AddedToPropertyOnDate = It.IsAny<MudDateTime>(), Times.Never);
		Assert.AreEqual(prior.LeaseEnd, renewal.LeaseStart);
		Assert.AreEqual(prior.PricePerInterval, renewal.PricePerInterval);
		Assert.IsTrue(prior.BondReturned);
		Assert.IsFalse(renewal.BondReturned);
		Assert.AreEqual(30M, renewal.BondPayment);
		Assert.AreEqual(48m, renewal.PaymentBalance);
		Assert.AreEqual(2, f.ActiveListeners);
		Assert.IsEmpty(f.Activity);
		f.At(2001, 18, 23, 59, 59, "february");
		f.Clock.CurrentTime.AddSeconds(1);
		f.Clock.CurrentTime.AddSeconds(10 * 3600 + 55 * 60 + 23);
		Assert.AreEqual(renewal.Id, f.Activity.Single().ReferenceId);
		Assert.AreEqual(24m, renewal.PaymentBalance);
		Assert.AreEqual(48m, prior.PaymentBalance);
		renewal.TerminateLease();
		Assert.AreEqual(0, f.ActiveListeners);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void Expiry_OnlyActualTurnoverResetsKeyRegistrationAndIgnoresRepeatedTermination(bool enabled)
	{
		var f = new Fixture();
		f.At(2001, 19, 10, 55, 22);
		var property = f.Load(endYear: 2001);
		property.LeaseOrder.RekeyOnLeaseEnd = enabled;
		var lease = property.Lease;
		var key = new Mock<IPropertyKey>();
		key.SetupGet(x => x.IsReturned).Returns(true);
		key.SetupGet(x => x.GameItem).Returns(Mock.Of<IGameItem>());
		key.SetupProperty(x => x.AddedToPropertyOnDate, lease.LeaseStart);
		property.AddKey(key.Object);
		f.Clock.CurrentTime.AddSeconds(60);
		Assert.IsNull(property.Lease);
		Assert.AreEqual(enabled, key.Object.AddedToPropertyOnDate > lease.LeaseStart);
		lease.TerminateLease();
		key.VerifySet(x => x.AddedToPropertyOnDate = It.IsAny<MudDateTime>(),
			enabled ? Times.Once() : Times.Never());
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void Termination_ReplacesAnOutstandingKeyOnceAndCapsTheClaimAtTheBond(bool rekey)
	{
		var f = new Fixture();
		f.At(2001, 19, 10, 55, 22);
		var property = f.Load();
		property.LeaseOrder.RekeyOnLeaseEnd = rekey;
		var prior = property.Lease;
		prior.AutoRenew = true;
		prior.BondPayment = 20M;
		var original = new Mock<IGameItem>();
		var replacement = Mock.Of<IGameItem>(item => item.Gameworld == property.Gameworld);
		var prototype = new Mock<IGameItemProto>();
		prototype.Setup(x => x.CreateNew(null)).Returns(replacement);
		original.SetupGet(x => x.Prototype).Returns(prototype.Object);
		var registration = new Mock<IPropertyKey>();
		registration.SetupProperty(x => x.IsReturned, false);
		registration.SetupProperty(x => x.GameItem, original.Object);
		registration.SetupGet(x => x.CostToReplace).Returns(24M);
		property.AddKey(registration.Object);

		prior.TerminateLease();
		prior.TerminateLease();
		Assert.IsNull(property.Lease);
		Assert.AreEqual(20M, prior.BondClaimed);
		Assert.AreSame(replacement, registration.Object.GameItem);
		Assert.IsTrue(registration.Object.IsReturned);
		prototype.Verify(x => x.CreateNew(null), Times.Once);
		Mock.Get(replacement).Verify(x => x.Quit(), Times.Once);
		Assert.AreEqual(0, f.ActiveListeners);
	}

	[TestMethod]
	public void Load_SubdailyRentKeepsItsPhaseAndCanBeCancelled()
	{
		var f = new Fixture();
		f.At(2000, 19, 11, 49, 47);
		var lease = f.Load(interval: "every 1 hours +000").Lease;
		f.Clock.CurrentTime.AddSeconds(5 * 60 + 35);
		Assert.AreEqual(48m, lease.PaymentBalance);
		f.Clock.CurrentTime.AddSeconds(1);
		f.Clock.CurrentTime.AddSeconds(3600);
		Assert.AreEqual(0m, lease.PaymentBalance);
		Assert.HasCount(2, f.Activity);
		lease.TerminateLease();
		f.Clock.CurrentTime.AddSeconds(3600);
		Assert.HasCount(2, f.Activity);
		Assert.AreEqual(0, f.ActiveListeners);
	}
}
