#nullable enable

using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Character;
using MudSharp.Combat;
using MudSharp.Combat.Moves;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Framework;
using MudSharp.GameItems.Interfaces;
using MudSharp.Movement;
using MudSharp.PerceptionEngine;

namespace MudSharp_Unit_Tests;

[TestClass]
public class RangedCoverResolutionTests
{
	[TestMethod]
	public void GetCoverFor_MovingCoverRequest_RejectsStationaryCover()
	{
		var (actor, room) = CreateActor();
		var stationaryCover = CreateCover(staysWhileMoving: false);
		room.Setup(x => x.GetCoverFor(actor.Object)).Returns([stationaryCover.Object]);

		var result = TakeCover.GetCoverFor(actor.Object, requireMovingCover: true);

		Assert.IsNull(result);
	}

	[TestMethod]
	public void GetCoverFor_MovingCoverRequest_SelectsCoverThatStaysWhileMoving()
	{
		var (actor, room) = CreateActor();
		var movingCover = CreateCover(staysWhileMoving: true);
		room.Setup(x => x.GetCoverFor(actor.Object)).Returns([movingCover.Object]);

		var result = TakeCover.GetCoverFor(actor.Object, requireMovingCover: true);

		Assert.IsNotNull(result);
		Assert.AreSame(movingCover.Object, result!.Cover);
	}

	[TestMethod]
	public void GetCoverFor_StrongerCoverIsFull_SelectsAvailableCover()
	{
		var (actor, room) = CreateActor();
		var fullCover = CreateCover(staysWhileMoving: false);
		fullCover.SetupGet(x => x.MaximumSimultaneousCovers).Returns(1);
		var openCover = CreateCover(staysWhileMoving: false);
		openCover.SetupGet(x => x.CoverType).Returns(CoverType.Soft);
		room.Setup(x => x.GetCoverFor(actor.Object)).Returns([fullCover.Object, openCover.Object]);
		var occupant = new Mock<ICharacter>();
		occupant.SetupGet(x => x.Cover).Returns(new CombatantCover(occupant.Object, fullCover.Object, null));
		actor.Setup(x => x.LocalThingsAndProximities()).Returns([(occupant.Object, Proximity.Immediate)]);

		var result = TakeCover.GetCoverFor(actor.Object, requireMovingCover: false);

		Assert.AreSame(openCover.Object, result?.Cover);
	}

	[TestMethod]
	public void CanFireFromPosition_StockBowMinimum_AllowsRidersButRejectsKneeling()
	{
		var type = new Mock<IRangedWeaponType>();
		type.SetupGet(x => x.MinimumFiringPosition).Returns(RangedWeaponType.Bow.MinimumFiringPosition());
		var weapon = new Mock<IRangedWeapon>();
		weapon.SetupGet(x => x.WeaponType).Returns(type.Object);

		Assert.IsTrue(weapon.Object.CanFireFromPosition(PositionRiding.Instance));
		Assert.IsFalse(weapon.Object.CanFireFromPosition(PositionKneeling.Instance));
	}

	[TestMethod]
	public void RangedWeaponAttack_ReadyWeaponBelowMinimumPosition_RefusesBeforeFiringOrChargingStamina()
	{
		var (actor, _) = CreateActor();
		actor.Object.PositionState = PositionKneeling.Instance;
		var output = new Mock<IOutputHandler>();
		actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
		var type = new Mock<IRangedWeaponType>();
		type.SetupGet(x => x.MinimumFiringPosition).Returns(PositionStanding.Instance);
		var weapon = new Mock<IRangedWeapon>();
		weapon.SetupGet(x => x.WeaponType).Returns(type.Object);
		weapon.SetupGet(x => x.ReadyToFire).Returns(true);
		var move = new RangedWeaponAttackMove(actor.Object, null, weapon.Object);

		var result = move.ResolveMove(null);

		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		Assert.IsFalse(move.UsesStaminaWithResult(result));
		Assert.IsFalse(weapon.Invocations.Any(x => x.Method.Name == nameof(IRangedWeapon.Fire)));
		output.Verify(x => x.Send(It.Is<string>(text => text.Contains("standing or higher")),
			It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
	}

	[TestMethod]
	[DataRow(true, 1)]
	[DataRow(false, 0)]
	public void ResolveMove_QueuedCoverIsNoLongerAvailable_RefusesWithoutStamina(bool manual, int expectedMessages)
	{
		var (actor, room) = CreateActor();
		var cover = CreateCover(staysWhileMoving: true);
		var output = new Mock<IOutputHandler>();
		actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
		room.Setup(x => x.GetCoverFor(actor.Object)).Returns([]);
		var selected = new CombatantCover(actor.Object, cover.Object, null);
		var move = new TakeCover(actor.Object, selected) { IsManual = manual };

		var result = move.ResolveMove(null!);

		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		Assert.IsFalse(move.UsesStaminaWithResult(result));
		Assert.IsNull(actor.Object.Cover);
		output.Verify(x => x.Send(
			It.Is<string>(text => text.Contains("no longer available")),
			It.IsAny<bool>(), It.IsAny<bool>()), Times.Exactly(expectedMessages));
	}

	[TestMethod]
	public void CombatConfigStrategy_RangedSlot_RejectsFullSkirmishWhileMeleeSlotAcceptsIt()
	{
		var settings = new Mock<ICharacterCombatSettings>();
		settings.SetupProperty(x => x.PreferredMeleeMode, CombatStrategyMode.StandardMelee);
		settings.SetupProperty(x => x.PreferredRangedMode, CombatStrategyMode.StandardRange);
		settings.SetupProperty(x => x.Changed, false);
		var account = new Mock<IAccount>();
		account.SetupProperty(x => x.LineFormatLength, 100);
		account.SetupProperty(x => x.UseUnicode, false);
		var output = new Mock<IOutputHandler>();
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.CombatSettings).Returns(settings.Object);
		actor.SetupGet(x => x.Account).Returns(account.Object);
		actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
		var configure = typeof(CombatModule).GetMethod(
			"CombatConfigStrategy", BindingFlags.NonPublic | BindingFlags.Static);
		Assert.IsNotNull(configure);

		configure!.Invoke(null, [actor.Object, new StringStack("FullSkirmish"), true]);

		Assert.AreEqual(CombatStrategyMode.StandardRange, settings.Object.PreferredRangedMode);
		Assert.IsFalse(settings.Object.Changed);
		output.Verify(x => x.Send(It.Is<string>(text => text.Contains("not a valid ranged strategy")),
			It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);

		configure.Invoke(null, [actor.Object, new StringStack("FullSkirmish"), false]);

		Assert.AreEqual(CombatStrategyMode.FullSkirmish, settings.Object.PreferredMeleeMode);
		Assert.IsTrue(settings.Object.Changed);

		configure.Invoke(null, [actor.Object, new StringStack("Fire (No Cover)"), true]);
		Assert.AreEqual(CombatStrategyMode.FireNoCover, settings.Object.PreferredRangedMode);

		configure.Invoke(null, [actor.Object, new StringStack("Standard Ranged"), true]);
		Assert.AreEqual(CombatStrategyMode.StandardRange, settings.Object.PreferredRangedMode);
	}

	private static (Mock<ICharacter> Actor, Mock<IRoom> Room) CreateActor()
	{
		var room = new Mock<IRoom>();
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Location).Returns(room.Object);
		actor.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		actor.SetupProperty(x => x.PositionState, PositionStanding.Instance);
		actor.SetupGet(x => x.PositionModifier).Returns(PositionModifier.None);
		actor.SetupGet(x => x.PositionTarget).Returns((IPerceivable)null!);
		actor.SetupGet(x => x.IsEngagedInMelee).Returns(false);
		actor.Setup(x => x.CanMove(CanMoveFlags.IgnoreCancellableActionBlockers))
			.Returns(CanMoveResponse.True);
		actor.Setup(x => x.LocalThingsAndProximities())
			.Returns(Enumerable.Empty<(IPerceivable Thing, Proximity Proximity)>());
		return (actor, room);
	}

	private static Mock<IRangedCover> CreateCover(bool staysWhileMoving)
	{
		var cover = new Mock<IRangedCover>();
		cover.SetupGet(x => x.CoverStaysWhileMoving).Returns(staysWhileMoving);
		cover.SetupGet(x => x.MaximumSimultaneousCovers).Returns(0);
		cover.SetupGet(x => x.CoverType).Returns(CoverType.Hard);
		cover.SetupGet(x => x.CoverExtent).Returns(CoverExtent.Partial);
		cover.SetupGet(x => x.HighestPositionState).Returns(PositionStanding.Instance);
		cover.SetupGet(x => x.DescriptionString).Returns("the test cover");
		return cover;
	}
}
