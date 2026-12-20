#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.RPG.Law;
using MudSharp.RPG.Law.PunishmentStrategies;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp_Unit_Tests;

[TestClass]
public class AutomaticSentencingTests
{
	[TestMethod]
	[DataRow(false, false)]
	[DataRow(true, true)]
	public void LegalHeartbeat_OnlyChargeBecomesSummons_ReleasesOnceAndPreservesCharge(bool automatic, bool changeStrategy)
	{
		var remand = new RemandCase(automatic);
		remand.Authority.LegalHeartbeat();
		remand.VerifyRelease(Times.Never());

		if (changeStrategy)
		{
			remand.Law.SetupGet(x => x.EnforcementStrategy).Returns(EnforcementStrategy.NoActiveEnforcement);
		}
		else
		{
			remand.Law.SetupGet(x => x.CanBeArrested).Returns(false);
		}

		remand.Authority.LegalHeartbeat();
		remand.Authority.LegalHeartbeat();

		remand.VerifyRelease(Times.Once());
		Assert.AreSame(remand.Charge.Object, remand.Authority.KnownCrimesForIndividual(remand.Actor.Object).Single());
		remand.Charge.Verify(x => x.Convict(It.IsAny<ICharacter>(), It.IsAny<PunishmentResult>(), It.IsAny<string>()), Times.Never);
	}

	[TestMethod]
	public void LegalHeartbeat_AnotherChargeStillPermitsArrest_KeepsRemand()
	{
		var remand = new RemandCase(false);
		var other = Mock.Of<ILaw>(x => x.CanBeArrested && x.EnforcementStrategy == EnforcementStrategy.ArrestAndDetain);
		remand.Authority.AccuseCrime(Mock.Of<ICrime>(x => x.CriminalId == 100 && x.Law == other));
		remand.Law.SetupGet(x => x.CanBeArrested).Returns(false);

		remand.Authority.LegalHeartbeat();

		remand.VerifyRelease(Times.Never());
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void LegalHeartbeat_DetentionPermissionRemovedDuringBailOrTrial_PreservesProceedings(bool onBail)
	{
		var remand = new RemandCase(false);
		remand.Law.SetupGet(x => x.CanBeArrested).Returns(false);
		remand.Actor.Setup(x => x.AffectedBy<OnBail>(remand.Authority)).Returns(onBail);
		remand.Actor.Setup(x => x.AffectedBy<OnTrial>(remand.Authority)).Returns(!onBail);

		remand.Authority.LegalHeartbeat();

		remand.VerifyRelease(Times.Never());
	}

	[TestMethod]
	public void LegalHeartbeat_PrisonerMovedOutOfRemand_DoesNotReleaseRemotely()
	{
		var remand = new RemandCase(false);
		remand.Law.SetupGet(x => x.CanBeArrested).Returns(false);
		remand.Actor.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());

		remand.Authority.LegalHeartbeat();

		remand.VerifyRelease(Times.Never());
	}

	[TestMethod]
	public void LegalHeartbeat_NoBelongingsStore_DefersReleaseUntilConfigured()
	{
		var remand = new RemandCase(false);
		remand.Law.SetupGet(x => x.CanBeArrested).Returns(false);
		remand.Authority.PrisonerBelongingsStorageLocation = null;
		remand.Authority.LegalHeartbeat();
		remand.VerifyRelease(Times.Never());

		remand.Authority.PrisonerBelongingsStorageLocation = Mock.Of<IRoom>();
		remand.Authority.LegalHeartbeat();

		remand.VerifyRelease(Times.Once());
	}

	private sealed class RemandCase
	{
		public LegalAuthority Authority { get; }
		public Mock<ICharacter> Actor { get; } = new();
		public Mock<ICrime> Charge { get; } = new();
		public Mock<ILaw> Law { get; } = new();
		private readonly AwaitingSentencing _waiting;
		private readonly Mock<IRoom> _release = new();

		public RemandCase(bool automatic)
		{
			var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
			Actor.SetupGet(x => x.Id).Returns(100);
			var calendar = new Mock<ICalendar>();
			calendar.SetupGet(x => x.Id).Returns(1);
			calendar.SetupGet(x => x.CurrentDateTime).Returns(MudDateTime.Never);
			world.SetupGet(x => x.Calendars).Returns(new All<ICalendar> { calendar.Object });
			world.SetupGet(x => x.Actors).Returns(new All<ICharacter> { Actor.Object });
			world.SetupGet(x => x.FutureProgs).Returns(new All<MudSharp.FutureProg.IFutureProg>());
			var holding = new Mock<IRoom>();
			holding.SetupGet(x => x.Id).Returns(7);
			var occupants = new List<ICharacter> { Actor.Object };
			holding.SetupGet(x => x.Characters).Returns(occupants);
			holding.Setup(x => x.Leave(Actor.Object)).Callback(occupants.Clear);
			world.SetupGet(x => x.Rooms).Returns(new All<IRoom> { holding.Object });
			Authority = new LegalAuthority(new MudSharp.Models.LegalAuthority
			{
				Id = 1, Name = "Guard", AutomaticallyConvict = automatic,
				LegalAuthorityRooms = { new MudSharp.Models.LegalAuthorityRooms { RoomId = 7 } }
			}, world.Object)
			{
				PrisonReleaseLocation = _release.Object,
				PrisonerBelongingsStorageLocation = Mock.Of<IRoom>()
			};
			Actor.SetupGet(x => x.Location).Returns(holding.Object);
			Actor.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
			_waiting = new AwaitingSentencing(Actor.Object, Authority, MudDateTime.Never);
			Actor.Setup(x => x.EffectsOfType<AwaitingSentencing>(It.IsAny<Predicate<AwaitingSentencing>>()))
				.Returns([_waiting]);
			Law.SetupGet(x => x.CanBeArrested).Returns(true);
			Law.SetupGet(x => x.EnforcementStrategy).Returns(EnforcementStrategy.ArrestAndDetain);
			Charge.SetupGet(x => x.CriminalId).Returns(100);
			Charge.SetupGet(x => x.Criminal).Returns(Actor.Object);
			Charge.SetupGet(x => x.Law).Returns(Law.Object);
			Charge.SetupGet(x => x.HasBeenEnforced).Returns(true);
			Authority.AccuseCrime(Charge.Object);
		}

		public void VerifyRelease(Times count)
		{
			Actor.Verify(x => x.RemoveEffect(_waiting, true), count);
			_release.Verify(x => x.Enter(Actor.Object, null, false, RoomLayer.GroundLevel), count);
		}
	}

	[TestMethod]
	public void AutomaticTrialCharges_SheriffAndHeartbeatExcludeSummonsAndUnenforcedCases()
	{
		var person = Mock.Of<ICharacter>();
		var law = Mock.Of<ILaw>(x => x.CanBeArrested && x.EnforcementStrategy == EnforcementStrategy.ArrestAndDetain);
		var held = Mock.Of<ICrime>(x => x.Law == law && x.EligableForAutomaticConviction());
		var notYetEnforced = Mock.Of<ICrime>(x => x.Law == law);
		var summons = Mock.Of<ICrime>(x => x.Law == Mock.Of<ILaw>() && x.EligableForAutomaticConviction());
		var authority = new Mock<ILegalAuthority>();
		authority.Setup(x => x.KnownCrimesForIndividual(person)).Returns([summons, held, notYetEnforced]);

		var charges = authority.Object.AutomaticTrialCharges(person);
		Assert.AreEqual(1, charges.Count);
		Assert.AreSame(held, charges[0]);
	}

	[TestMethod]
	public void AutomaticConviction_ElapsedRemandRecordsFineAndReleasesPrisoner()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var calendars = new All<ICalendar>(); var clocks = new All<IClock>();
		world.SetupGet(x => x.Calendars).Returns(calendars); world.SetupGet(x => x.Clocks).Returns(clocks);
		world.SetupGet(x => x.Rooms).Returns(new All<IRoom>());
		world.SetupGet(x => x.FutureProgs).Returns(new All<MudSharp.FutureProg.IFutureProg>());
		var clock = new Clock(XElement.Parse(@"<Clock><Alias>UTC</Alias><Description>Test</Description><ShortDisplayString>$j:$m:$s</ShortDisplayString><SuperDisplayString>$j:$m:$s</SuperDisplayString><LongDisplayString>$j:$m:$s</LongDisplayString><SecondsPerMinute>60</SecondsPerMinute><MinutesPerHour>60</MinutesPerHour><HoursPerDay>24</HoursPerDay><InGameSecondsPerRealSecond>1</InGameSecondsPerRealSecond><SecondFixedDigits>2</SecondFixedDigits><MinuteFixedDigits>2</MinuteFixedDigits><HourFixedDigits>0</HourFixedDigits><NoZeroHour>false</NoZeroHour><NumberOfHourIntervals>1</NumberOfHourIntervals><HourIntervalNames><HourIntervalName>day</HourIntervalName></HourIntervalNames><HourIntervalLongNames><HourIntervalLongName>day</HourIntervalLongName></HourIntervalLongNames><CrudeTimeIntervals><CrudeTimeInterval text='day' Lower='0' Upper='24'/></CrudeTimeIntervals></Clock>"), world.Object) { Id = 1 };
		var timezone = new MudTimeZone(1, 0, 0, "Test", "UTC", clock); clock.AddTimezone(timezone);
		clock.SetTime(MudTime.CreatePrimaryTime(0, 0, 0, timezone, clock)); clocks.Add(clock);
		var calendar = new Calendar(1, world.Object); calendar.SetNoSave(true); calendar.SetupTestData();
		calendar.FeedClock = clock; calendar.SetDate("1/jan/2026"); calendars.Add(calendar);
		var now = new MudDateTime(calendar.CurrentDate, clock.CurrentTime, timezone);
		var authority = new LegalAuthority(new MudSharp.Models.LegalAuthority { Id = 1, Name = "Guard",
			AutomaticallyConvict = true, AutomaticConvictionTime = 300 }, world.Object);
		var holding = new Mock<IRoom>(); var release = new Mock<IRoom>(); var storage = new Mock<IRoom>();
		authority.PrisonReleaseLocation = release.Object; authority.PrisonerBelongingsStorageLocation = storage.Object;
		((List<IRoom>)typeof(LegalAuthority).GetField("_roomLocations", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(authority)!).Add(holding.Object);
		var actor = new Mock<ICharacter>(); actor.SetupGet(x => x.Id).Returns(100);
		actor.SetupGet(x => x.Location).Returns(holding.Object); actor.SetupGet(x => x.Body).Returns(new Mock<IBody>().Object);
		var awaiting = new AwaitingSentencing(actor.Object, authority, now);
		actor.Setup(x => x.EffectsOfType<AwaitingSentencing>(It.IsAny<Predicate<AwaitingSentencing>>())).Returns([awaiting]);
		var fine = new PunishmentStrategyFine(world.Object, XElement.Parse("<Strategy type='fine'><DefaultFineAmount>25</DefaultFineAmount><MaximumFineAmount>25</MaximumFineAmount></Strategy>"), authority);
		var law = new Mock<ILaw>();
		law.SetupGet(x => x.PunishmentStrategy).Returns(fine);
		law.SetupGet(x => x.CanBeArrested).Returns(true);
		law.SetupGet(x => x.EnforcementStrategy).Returns(EnforcementStrategy.ArrestAndDetain);
		var crime = new Mock<ICrime>(); crime.SetupGet(x => x.CriminalId).Returns(100);
		crime.SetupGet(x => x.Criminal).Returns(actor.Object); crime.SetupGet(x => x.Law).Returns(law.Object);
		crime.Setup(x => x.EligableForAutomaticConviction()).Returns(true);
		crime.Setup(x => x.Convict(null, It.IsAny<PunishmentResult>(), It.IsAny<string>()))
			.Callback<ICharacter, PunishmentResult, string>((_, result, _) => authority.ConvictCrime(actor.Object, crime.Object, result));
		authority.AccuseCrime(crime.Object);
		var summons = new Mock<ICrime>();
		summons.SetupGet(x => x.CriminalId).Returns(100);
		summons.SetupGet(x => x.Criminal).Returns(actor.Object);
		summons.SetupGet(x => x.Law).Returns(Mock.Of<ILaw>());
		authority.AccuseCrime(summons.Object);
		var heartbeat = typeof(LegalAuthority).GetMethod("SentencingHeartbeat", BindingFlags.Instance | BindingFlags.NonPublic)!;
		heartbeat.Invoke(authority, [now + MudTimeSpan.FromSeconds(299)]);
		release.Verify(x => x.Enter(actor.Object, null, false, RoomLayer.GroundLevel), Times.Never);
		heartbeat.Invoke(authority, [now + MudTimeSpan.FromSeconds(301)]);
		summons.Verify(x => x.Convict(It.IsAny<ICharacter>(), It.IsAny<PunishmentResult>(), It.IsAny<string>()), Times.Never);
		Assert.AreEqual(25m, authority.FinesOwed(actor.Object).Fine);
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
		using (var writer = new FuturemudDatabaseContext(options))
		{
			authority.StageFineBalance(writer, 100);
			writer.SaveChanges();
		}
		using (var reader = new FuturemudDatabaseContext(options))
		{
			var stored = reader.LegalAuthorityFines.Find(1L, 100L)!;
			Assert.AreEqual(25m, stored.FinesOwned);
			Assert.AreEqual(authority.FinesOwed(actor.Object).DueDate.GetDateTimeString(), stored.PaymentRequiredBy);
		}
		release.Verify(x => x.Enter(actor.Object, null, false, RoomLayer.GroundLevel), Times.Once);
		actor.Verify(x => x.RemoveAllEffects<AwaitingSentencing>(It.IsAny<Predicate<AwaitingSentencing>>(), false), Times.Once);
	}

	[TestMethod]
	public void Fine_ZeroSeverityUsesStandardAndOneUsesMaximum()
	{
		var world = new Mock<IFuturemud>(); var authority = new Mock<ILegalAuthority>();
		world.SetupGet(x => x.FutureProgs).Returns(new All<MudSharp.FutureProg.IFutureProg>());
		var fine = new PunishmentStrategyFine(world.Object, XElement.Parse(
			"<Strategy type='fine'><DefaultFineAmount>10</DefaultFineAmount><MaximumFineAmount>50</MaximumFineAmount></Strategy>"), authority.Object);
		Assert.AreEqual(10m, fine.GetResult(null!, null!).Fine);
		Assert.AreEqual(30m, fine.GetResult(null!, null!, 0.5).Fine);
		Assert.AreEqual(50m, fine.GetResult(null!, null!, 1).Fine);
		foreach (var amount in new[] { 10m, 25m, 50m })
		{
			fine.FineAmount = fine.MaximumFineAmount = amount;
			Assert.AreEqual(amount, fine.GetResult(null!, null!).Fine);
		}
	}

	[TestMethod]
	public void AutomaticSentence_FineOnlyReleasesAndReturnsBelongings_ExecutionRemainsHeld()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		world.SetupGet(x => x.Rooms).Returns(new All<IRoom>());
		world.SetupGet(x => x.FutureProgs).Returns(new All<MudSharp.FutureProg.IFutureProg>());
		var authority = new LegalAuthority(new MudSharp.Models.LegalAuthority { Id = 1, Name = "Guard" }, world.Object);
		var holding = new Mock<IRoom>(); var release = new Mock<IRoom>(); var storage = new Mock<IRoom>();
		authority.PrisonReleaseLocation = release.Object; authority.PrisonerBelongingsStorageLocation = storage.Object;
		var actor = new Mock<ICharacter>(); actor.SetupGet(x => x.Location).Returns(holding.Object);
		var body = new Mock<IBody>(); actor.SetupGet(x => x.Body).Returns(body.Object);
		var bundle = new Mock<IGameItem>(); bundle.Setup(x => x.AffectedBy<PrisonerBelongings>(actor.Object)).Returns(true);
		storage.SetupGet(x => x.GameItems).Returns([bundle.Object]);
		body.Setup(x => x.CanGet(bundle.Object, 0, It.IsAny<ItemCanGetIgnore>())).Returns(true);
		authority.CompleteAutomaticSentencing(actor.Object);
		holding.Verify(x => x.Leave(actor.Object), Times.Once);
		release.Verify(x => x.Enter(actor.Object, null, false, RoomLayer.GroundLevel), Times.Once);
		body.Verify(x => x.Get(bundle.Object, 0, null, true, It.IsAny<ItemCanGetIgnore>()), Times.Once);
		actor.Setup(x => x.EffectsOfType<AwaitingExecution>(It.IsAny<Predicate<AwaitingExecution>>()))
			.Returns([new AwaitingExecution(actor.Object, authority, MudDateTime.Never)]);
		authority.CompleteAutomaticSentencing(actor.Object);
		release.Verify(x => x.Enter(actor.Object, null, false, RoomLayer.GroundLevel), Times.Once);
	}
}
