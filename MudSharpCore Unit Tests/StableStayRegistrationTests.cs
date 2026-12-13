#nullable enable

using System;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Character.Name;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Stables;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.NPC;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.Vehicles;

namespace MudSharp_Unit_Tests;

[TestClass]
public class StableStayRegistrationTests
{
	[TestMethod]
	public void LedgerOpeningBalance_WithoutAnActor_UsesANullIdentity()
	{
		var entry = new StableLedgerEntry(Mock.Of<IStableStay>(), StableLedgerEntryType.OpeningBalance,
			null!, null, 5m, "Opening debt fixture");
		Assert.IsNull(entry.ActorId);
		Assert.IsNull(entry.ActorName);
	}

	[TestMethod]
	public void QuoteDailyFee_UnknownOwnerUsesFixedFeeWithoutEvaluatingOwnerProg()
	{
		var fixture = CreateStable(dailyFee: 12.5m);
		var mount = new Mock<ICharacter>();
		var dailyFeeProg = new Mock<IFutureProg>();
		fixture.Stable.DailyFeeProg = dailyFeeProg.Object;

		var fee = fixture.Stable.QuoteDailyFee(mount.Object, null);

		Assert.AreEqual(12.5m, fee);
		dailyFeeProg.Verify(x => x.ExecuteDecimal(It.IsAny<decimal>(), It.IsAny<object[]>()), Times.Never);
	}

	[TestMethod]
	public void QuoteDailyFee_UnknownOwnerStillClampsFixedFeeAtZero()
	{
		var fixture = CreateStable(dailyFee: -3m);
		var mount = new Mock<ICharacter>();

		Assert.AreEqual(0m, fixture.Stable.QuoteDailyFee(mount.Object, null));
	}

	[TestMethod]
	public void RegisterStay_RejectsNonNpcMountBeforePersistence()
	{
		var fixture = CreateStable();

		Assert.ThrowsExactly<ArgumentException>(() => fixture.Stable.RegisterStay(
			new Mock<ICharacter>().Object, null));
	}

	[TestMethod]
	public void RegisterStay_RejectsNegativeOpeningDebtBeforePersistence()
	{
		var fixture = CreateStable();
		var mount = new Mock<INPC>();
		mount.SetupGet(x => x.IsPrimaryInstance).Returns(true);

		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => fixture.Stable.RegisterStay(
			mount.Object, null, -0.01m));
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void CanLodge_HitchedMount_TellsCustomerToUnhitch(bool persistentOnly)
	{
		var fixture = CreateStable();
		var owner = Mock.Of<ICharacter>();
		var mount = new Mock<INPC>();
		mount.SetupGet(x => x.Id).Returns(12L);
		mount.SetupGet(x => x.Location).Returns(fixture.Stable.Location);
		mount.Setup(x => x.CanEverBeMounted(owner)).Returns(true);
		mount.Setup(x => x.AffectedBy<CharacterHitch>()).Returns(!persistentOnly);
		if (persistentOnly)
		{
			var link = Mock.Of<IVehicleHitchLink>(x => x.Id == 1 && x.SourceCharacterId == 12 &&
				x.SourceType == VehicleHitchEndpointType.Character && x.TargetType == VehicleHitchEndpointType.Vehicle);
			fixture.World.SetupGet(x => x.VehicleHitchLinks).Returns(new All<IVehicleHitchLink> { link });
		}

		var result = fixture.Stable.CanLodge(owner, mount.Object);

		Assert.IsFalse(result.Truth);
		StringAssert.Contains(result.Reason, "Unhitch");
	}

	[TestMethod]
	public void CanRedeem_ValidTicketAwayFromStable_DirectsCustomerToIssuingYard()
	{
		var fixture = CreateStable();
		var stay = Mock.Of<IStableStay>(x => x.Stable == fixture.Stable);
		var ticket = Mock.Of<IStableTicket>(x => x.IsValid && x.StableStay == stay);
		var otherRoom = Mock.Of<IRoom>();
		var actor = Mock.Of<ICharacter>(x => x.Location == otherRoom);

		var result = fixture.Stable.CanRedeem(actor, ticket);

		Assert.IsFalse(result.Truth);
		StringAssert.Contains(result.Reason, "Take that ticket to Test Stable");
	}

	[TestMethod]
	public void Lodge_WithValidatedFee_RecordsThatAmountWithoutRepricing()
	{
		using var database = new InMemoryDatabaseTestScope();
		var fixture = CreateStable();
		var feeProg = new Mock<IFutureProg>();
		var name = new Mock<IPersonalName>();
		name.Setup(x => x.SaveToXml()).Returns(new XElement("Name"));
		var customer = Mock.Of<ICharacter>(x => x.Id == 2 && x.CurrentName == name.Object && x.PersonalName == name.Object);
		var mount = Mock.Of<INPC>(x => x.Id == 3);
		fixture.Stable.LodgeFeeProg = feeProg.Object;

		var stay = fixture.Stable.Lodge(customer, mount, 8m);

		Assert.AreEqual(8m, stay.AmountOwing);
		var entry = database.Context.StableStayLedgerEntries.Single();
		Assert.AreEqual((int)StableLedgerEntryType.LodgeFee, entry.EntryType);
		Assert.AreEqual(8m, entry.Amount);
		feeProg.Verify(x => x.ExecuteDecimal(It.IsAny<decimal>(), It.IsAny<object[]>()), Times.Never);
	}

	private static (Stable Stable, Mock<IFuturemud> World) CreateStable(decimal dailyFee = 0m)
	{
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var zone = new Mock<IEconomicZone>();
		var room = new Mock<IRoom>();
		var calendar = new Mock<ICalendar>();
		calendar.SetupGet(x => x.CurrentDateTime).Returns(MudDateTime.Never);
		zone.SetupGet(x => x.Id).Returns(1);
		zone.SetupGet(x => x.FinancialPeriodReferenceCalendar).Returns(calendar.Object);
		room.SetupGet(x => x.Id).Returns(1);
		var zones = new All<IEconomicZone>();
		var rooms = new All<IRoom>();
		var progs = new All<IFutureProg>();
		zones.Add(zone.Object);
		rooms.Add(room.Object);
		world.SetupGet(x => x.EconomicZones).Returns(zones);
		world.SetupGet(x => x.Rooms).Returns(rooms);
		world.SetupGet(x => x.FutureProgs).Returns(progs);
		var stable = new Stable(new MudSharp.Models.Stable
		{
			Id = 1,
			Name = "Test Stable",
			EconomicZoneId = 1,
			RoomId = 1,
			DailyFee = dailyFee,
			EmployeeRecords = "<Employees/>"
		}, world.Object);
		return (stable, world);
	}
}
