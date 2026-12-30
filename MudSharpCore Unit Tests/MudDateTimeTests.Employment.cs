#nullable enable

using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.Models;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp_Unit_Tests;

public partial class MudDateTimeTests
{
	[TestMethod]
	[DoNotParallelize]
	public void JobHeartbeat_LateFinalPay_ReloadKeepsTheFullCollectionWindowFromFunding()
	{
		using var scope = new InMemoryDatabaseTestScope();
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var beats = new Mock<IHeartbeatManager>();
		var worker = new Mock<ICharacter>();
		var currency = Mock.Of<ICurrency>(x => x.Id == 7);
		var calendar = new MudSharp.TimeAndDate.Date.Calendar(
			((MudSharp.TimeAndDate.Date.Calendar)_testCalendar).SaveToXml(), world.Object)
		{
			Id = 1,
			FeedClock = _testClock
		};
		calendar.SetDate("12/kep/22");
		world.SetupGet(x => x.Calendars).Returns(new All<ICalendar> { calendar });
		world.SetupGet(x => x.Clocks).Returns(new All<IClock> { _testClock });
		world.SetupGet(x => x.Currencies).Returns(new All<ICurrency> { currency });
		world.SetupGet(x => x.HeartbeatManager).Returns(beats.Object);
		world.Setup(x => x.GetStaticDouble("JobFinishedAutoDeleteDays")).Returns(3);
		world.Setup(x => x.TryGetCharacter(27, true)).Returns(worker.Object);
		var now = calendar.CurrentDateTime.GetDateTimeString();
		var row = new ActiveJob
		{
			Id = 3, JobListingId = 74, CharacterId = 27, IsJobComplete = true,
			JobCommenced = (calendar.CurrentDateTime - MudTimeSpan.FromDays(10)).GetDateTimeString(),
			JobEnded = (calendar.CurrentDateTime - MudTimeSpan.FromDays(5)).GetDateTimeString(),
			BackpayOwed = "<Pays><Pay currency=\"7\" amount=\"6\"/></Pays>", RevenueEarned = "<Pays/>"
		};
		scope.Context.ActiveJobs.Add(row);
		scope.Context.SaveChanges();

		OngoingJobListing Load() => new(new JobListing
		{
			Id = 74, Name = "Workshop hand", Description = "Workshop work", PosterId = 5, PosterType = "Character",
			MoneyPaidIn = "<Money/>", ActiveJobs = { scope.Context.ActiveJobs.Single() },
			Definition = $"<Definition><PayInterval>every 1 week</PayInterval><PayCurrency>7</PayCurrency><PayReference>{now}</PayReference><PayExpression>1</PayExpression></Definition>"
		}, world.Object);
		void Tick() => beats.Raise(x => x.FuzzyThirtySecondHeartbeat += null);

		var listing = Load();
		Tick();
		Assert.AreEqual(6M, listing.ActiveJobs.Single().BackpayOwed[currency]);
		listing.MoneyPaidIn[currency] = 6M;
		Tick();
		var paid = listing.ActiveJobs.Single();
		Assert.AreEqual(0M, paid.BackpayOwed[currency]);
		Assert.AreEqual(6M, paid.RevenueEarned[currency]);
		Assert.AreEqual(0M, listing.MoneyPaidIn[currency]);
		paid.Save();
		scope.Context.SaveChanges();
		listing.RemoveEvents();
		scope.Context.ChangeTracker.Clear();

		calendar.SetDate("14/kep/22");
		var reloaded = Load();
		Tick();
		var claim = reloaded.ActiveJobs.Single();
		Assert.AreEqual(now, claim.FinalPayAvailable?.GetDateTimeString());
		Assert.AreEqual(6M, claim.RevenueEarned[currency]);
		worker.Verify(x => x.RemoveJob(It.IsAny<MudSharp.Economy.IActiveJob>()), Times.Never);
		calendar.SetDate("15/kep/22");
		Tick();
		Tick();
		Assert.IsFalse(reloaded.ActiveJobs.Any());
		Assert.AreEqual(6M, reloaded.MoneyPaidIn[currency]);
		worker.Verify(x => x.RemoveJob(claim), Times.Once);
		Assert.IsFalse(scope.Context.ActiveJobs.Any());
		reloaded.RemoveEvents();
	}
}
