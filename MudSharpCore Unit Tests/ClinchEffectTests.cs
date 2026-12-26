#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using Moq;
using MudSharp.Character;
using MudSharp.Combat;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using System;
using System.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class ClinchEffectTests
{
	[TestMethod]
	public void ClincherLeavesCombat_ExpiresEffect()
	{
		var (effect, clincher, target) = CreateFixture();

		clincher.Raise(x => x.OnLeaveCombat += null!, clincher.Object);

		clincher.Verify(x => x.RemoveEffect(effect, true), Times.Once);
		target.Verify(x => x.RemoveEffect(It.IsAny<IEffect>(), It.IsAny<bool>()), Times.Never);
	}

	[TestMethod]
	public void TargetLeavesCombat_ExpiresEffect()
	{
		var (effect, clincher, target) = CreateFixture();

		target.Raise(x => x.OnLeaveCombat += null!, target.Object);

		clincher.Verify(x => x.RemoveEffect(effect, true), Times.Once);
	}

	[TestMethod]
	public void UnrelatedParticipantLeavesCombat_DoesNotExpireEffect()
	{
		var (effect, clincher, _) = CreateFixture();
		var unrelated = new Mock<ICharacter>();

		unrelated.Raise(x => x.OnLeaveCombat += null!, unrelated.Object);

		clincher.Verify(x => x.RemoveEffect(effect, true), Times.Never);
	}

	[TestMethod]
	public void OneTargetLeavesCombat_OtherHolderEffectRemains()
	{
		var combat = new Mock<ICombat>();
		var holder = CreateCharacter(combat.Object);
		var firstTarget = CreateCharacter(combat.Object);
		var secondTarget = CreateCharacter(combat.Object);
		var firstEffect = new ClinchEffect(holder.Object, firstTarget.Object);
		var secondEffect = new ClinchEffect(holder.Object, secondTarget.Object);

		firstTarget.Raise(x => x.OnLeaveCombat += null!, firstTarget.Object);

		holder.Verify(x => x.RemoveEffect(firstEffect, true), Times.Once);
		holder.Verify(x => x.RemoveEffect(secondEffect, true), Times.Never);
	}

	[TestMethod]
	public void RemovalEffect_UnsubscribesParticipants()
	{
		var (effect, clincher, target) = CreateFixture();

		effect.RemovalEffect();
		clincher.Raise(x => x.OnLeaveCombat += null!, clincher.Object);
		target.Raise(x => x.OnLeaveCombat += null!, target.Object);

		clincher.Verify(x => x.RemoveEffect(effect, true), Times.Never);
		clincher.VerifyRemove(x => x.OnLeaveCombat -= It.IsAny<PerceivableEvent>(), Times.Once);
		target.VerifyRemove(x => x.OnLeaveCombat -= It.IsAny<PerceivableEvent>(), Times.Once);
	}

	[TestMethod]
	public void ClinchRemovalPaths_FireRemovalEffect()
	{
		var combat = new Mock<ICombat>();
		var runner = CreateCharacter(combat.Object);
		var room = new Mock<MudSharp.Construction.IRoom>();
		runner.SetupGet(x => x.Location).Returns(room.Object);
		runner.SetupGet(x => x.Body).Returns(Mock.Of<MudSharp.Body.IBody>());
		runner.SetupGet(x => x.State).Returns(MudSharp.Character.CharacterState.Awake);
		runner.SetupGet(x => x.PositionState).Returns(MudSharp.Body.Position.PositionStates.PositionStanding.Instance);
		runner.SetupGet(x => x.OutputHandler).Returns(Mock.Of<MudSharp.PerceptionEngine.IOutputHandler>());
		runner.SetupProperty(x => x.MeleeRange, true);
		combat.SetupGet(x => x.Combatants).Returns([runner.Object]);
		combat.Setup(x => x.CanFreelyLeaveCombat(runner.Object)).Returns(false);
		new MudSharp.Combat.Moves.FleeMove { Assailant = runner.Object, AllowedRooms = new HashSet<long>() }.ResolveMove(null!);
		runner.Verify(x => x.RemoveAllEffects<ClinchEffect>(null!, true), Times.Once);

		var (clinch, enforcer, criminal) = CreateFixture();
		enforcer.Setup(x => x.ColocatedWith(criminal.Object)).Returns(true);
		MudSharp.RPG.Law.EnforcementCustodyHelper.ReleaseGrapplesAndCombatAgainst(criminal.Object, [enforcer.Object]);
		enforcer.Verify(x => x.RemoveAllEffects<ClinchEffect>(
			It.Is<Predicate<ClinchEffect>>(p => p(clinch)), true), Times.Once);
		var reverse = new ClinchEffect(criminal.Object, enforcer.Object);
		criminal.Verify(x => x.RemoveAllEffects<ClinchEffect>(
			It.Is<Predicate<ClinchEffect>>(p => p(reverse)), true), Times.Once);
	}

	private static (ClinchEffect Effect, Mock<ICharacter> Clincher, Mock<ICharacter> Target) CreateFixture()
	{
		var combat = new Mock<ICombat>();
		var clincher = CreateCharacter(combat.Object);
		var target = CreateCharacter(combat.Object);
		return (new ClinchEffect(clincher.Object, target.Object), clincher, target);
	}

	private static Mock<ICharacter> CreateCharacter(ICombat combat)
	{
		var character = new Mock<ICharacter>();
		character.SetupGet(x => x.Combat).Returns(combat);
		return character;
	}
}
