#nullable enable

using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Arenas;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.NPC;

namespace MudSharp_Unit_Tests.Arenas;

[TestClass]
public sealed class ArenaExhibitionTests
{
	private readonly DateTime _now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
	private readonly Mock<ICombatArena> _venue = new();
	private readonly Mock<IArenaEventType> _type = new();
	private readonly Mock<ICombatantClass> _division = new();
	private readonly Mock<IArenaEventTypeSide> _away = new();
	private readonly Mock<IArenaEvent> _bout = new();
	private readonly Mock<ICharacter> _player = new();
	private readonly Mock<INPC> _opponent = new();

	public ArenaExhibitionTests()
	{
		var gallery = Mock.Of<IRoom>();
		var stables = Mock.Of<IRoom>();
		_venue.SetupGet(x => x.ObservationRooms).Returns([gallery]);
		_venue.SetupGet(x => x.NpcStablesRooms).Returns([stables]);
		_venue.SetupGet(x => x.EventTypes).Returns([_type.Object]);
		_venue.Setup(x => x.IsReadyToHost(_type.Object)).Returns((true, ""));
		_type.SetupGet(x => x.Arena).Returns(_venue.Object);
		_type.SetupGet(x => x.RegistrationDuration).Returns(TimeSpan.FromSeconds(10));
		_type.SetupGet(x => x.PreparationDuration).Returns(TimeSpan.FromSeconds(20));
		_type.SetupGet(x => x.TimeLimit).Returns(TimeSpan.FromMinutes(3));
		_type.SetupGet(x => x.AllowSurrender).Returns(true);
		_type.SetupGet(x => x.BringYourOwn).Returns(true);
		_division.SetupGet(x => x.Arena).Returns(_venue.Object);
		var home = new Mock<IArenaEventTypeSide>();
		_away.SetupGet(x => x.Index).Returns(1);
		_away.SetupGet(x => x.AllowNpcSignup).Returns(true);
		foreach (var side in new[] { home, _away })
		{
			side.SetupGet(x => x.Capacity).Returns(1);
			side.SetupGet(x => x.EligibleClasses).Returns([_division.Object]);
		}

		_type.SetupGet(x => x.Sides).Returns([_away.Object, home.Object]);
		_player.SetupGet(x => x.Id).Returns(10);
		_player.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		_player.SetupGet(x => x.State).Returns(CharacterState.Awake);
		_player.SetupGet(x => x.Location).Returns(gallery);
		_opponent.SetupGet(x => x.Id).Returns(20);
		_opponent.SetupGet(x => x.State).Returns(CharacterState.Awake);
		_opponent.SetupGet(x => x.Location).Returns(stables);
		_type.Setup(x => x.CreateInstance(_now.AddSeconds(30), null)).Returns(_bout.Object);
		_bout.SetupGet(x => x.Id).Returns(101);
		_bout.Setup(x => x.CanSignUp(_player.Object, 0, _division.Object)).Returns((true, ""));
		_bout.Setup(x => x.CanSignUp(_opponent.Object, 1, _division.Object)).Returns((true, ""));
	}

	private long Start() => ArenaExhibition.TryStart([_venue.Object], _type.Object, _division.Object, _player.Object,
		_opponent.Object, _now);

	private void AssertNoBooking()
	{
		Assert.AreEqual(0L, Start());
		_type.Verify(x => x.CreateInstance(It.IsAny<DateTime>(), null), Times.Never);
	}

	[TestMethod]
	public void Start_EligiblePair_UsesNormalSignupWithConfiguredLeadTime()
	{
		Assert.AreEqual(101L, Start());
		_type.Verify(x => x.CreateInstance(_now.AddSeconds(30), null), Times.Once);
		_bout.Verify(x => x.SignUp(_player.Object, 0, _division.Object), Times.Once);
		_bout.Verify(x => x.SignUp(_opponent.Object, 1, _division.Object), Times.Once);
		_venue.Verify(x => x.AbortEvent(_bout.Object, It.IsAny<string>(), null), Times.Never);
	}

	[TestMethod]
	public void Start_NpcFailsEligibility_AbortsWithoutMovingPlayer()
	{
		_bout.Setup(x => x.CanSignUp(_opponent.Object, 1, _division.Object)).Returns((false, "Not fit"));
		Assert.AreEqual(0L, Start());
		_bout.Verify(x => x.SignUp(It.IsAny<ICharacter>(), It.IsAny<int>(), _division.Object), Times.Never);
		_venue.Verify(x => x.AbortEvent(_bout.Object, It.IsAny<string>(), null), Times.Once);
	}

	[TestMethod]
	public void Start_SecondSignupChangesDuringStaging_AbortsThroughVenue()
	{
		_bout.Setup(x => x.SignUp(_opponent.Object, 1, _division.Object)).Throws<InvalidOperationException>();
		Assert.AreEqual(0L, Start());
		_venue.Verify(x => x.AbortEvent(_bout.Object, It.IsAny<string>(), null), Times.Once);
	}

	[TestMethod]
	public void Start_EitherEntrantAbsentOrUnavailable_DoesNotBook()
	{
		_opponent.SetupGet(x => x.State).Returns(CharacterState.Sleeping);
		AssertNoBooking();
		_opponent.SetupGet(x => x.State).Returns(CharacterState.Awake);
		_player.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		AssertNoBooking();
		_player.SetupGet(x => x.Location).Returns(() => _venue.Object.ObservationRooms.First());
		_opponent.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		AssertNoBooking();
	}

	[TestMethod]
	public void Start_ScheduledPaidLethalOrNpcClosedType_DoesNotBook()
	{
		_type.SetupGet(x => x.AutoScheduleEnabled).Returns(true);
		AssertNoBooking();
		_type.SetupGet(x => x.AutoScheduleEnabled).Returns(false);
		_type.SetupGet(x => x.VictoryFee).Returns(1m);
		AssertNoBooking();
		_type.SetupGet(x => x.VictoryFee).Returns(0m);
		_type.SetupGet(x => x.EliminationMode).Returns(ArenaEliminationMode.Death);
		AssertNoBooking();
		_type.SetupGet(x => x.EliminationMode).Returns(ArenaEliminationMode.KnockDown);
		_away.SetupGet(x => x.AllowNpcSignup).Returns(false);
		AssertNoBooking();
	}

	[TestMethod]
	public void Start_BookedEntrantOrOccupiedVenue_DoesNotOpenAnotherRegistration()
	{
		var booking = new Mock<IArenaEvent>();
		_venue.SetupGet(x => x.ActiveEvents).Returns([booking.Object]);
		booking.SetupGet(x => x.State).Returns(ArenaEventState.Live);
		AssertNoBooking();
		booking.SetupGet(x => x.State).Returns(ArenaEventState.Scheduled);
		booking.SetupGet(x => x.RegistrationOpensAt).Returns(_now.AddMinutes(2));
		AssertNoBooking();
		booking.SetupGet(x => x.RegistrationOpensAt).Returns(_now.AddHours(2));
		booking.SetupGet(x => x.Participants).Returns([Mock.Of<IArenaParticipant>(x => x.CharacterId == 20)]);
		AssertNoBooking();
		booking.SetupGet(x => x.Participants).Returns([]);
		Assert.AreEqual(101L, Start());
	}

	[TestMethod]
	public void Start_RecurringRegistrationOpensBeforeCleanup_ProtectsSlotEvenBeforeEventExists()
	{
		var recurring = new Mock<IArenaEventType>();
		recurring.SetupGet(x => x.AutoScheduleEnabled).Returns(true);
		recurring.SetupGet(x => x.AutoScheduleInterval).Returns(TimeSpan.FromHours(1));
		recurring.SetupGet(x => x.AutoScheduleReferenceTime).Returns(_now.AddMinutes(4));
		_venue.SetupGet(x => x.EventTypes).Returns([recurring.Object, _type.Object]);
		AssertNoBooking();
		recurring.SetupGet(x => x.AutoScheduleReferenceTime).Returns(_now.AddMinutes(5));
		Assert.AreEqual(101L, Start());
	}
}
