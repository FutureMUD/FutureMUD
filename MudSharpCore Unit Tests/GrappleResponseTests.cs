#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Character.Heritage;
using MudSharp.Combat;
using MudSharp.Combat.Moves;
using MudSharp.Effects;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class GrappleResponseTests
{
	[TestMethod]
	public void SizeBonus_UsesTheOpponentsDefensiveSizeAndTheCurrentWorldsStage()
	{
		var f = new Fixture();
		f.Actor.Setup(x => x.CurrentContextualSize(SizeContext.GrappleAttack)).Returns(SizeCategory.Large);
		f.Actor.Setup(x => x.CurrentContextualSize(SizeContext.GrappleDefense)).Returns(SizeCategory.Huge);
		f.Target.Setup(x => x.CurrentContextualSize(SizeContext.GrappleDefense)).Returns(SizeCategory.Small);
		f.World.Setup(x => x.GetStaticDouble("ExtendGrappleOffsetPerSizeDifference")).Returns(3);
		f.World.Setup(x => x.GetStaticInt("CheckBonusPerDifficultyLevel")).Returns(5);
		var bonus = GrappleCombat.SizeBonus(f.Actor.Object, f.Target.Object, "ExtendGrappleOffsetPerSizeDifference");
		Assert.AreEqual(6.0, bonus);
		Assert.AreEqual(Difficulty.Normal.StageDown(1), GrappleCombat.Adjust(f.World.Object, Difficulty.Normal, bonus));
		Assert.AreEqual(Difficulty.Normal.StageUp(1), GrappleCombat.Adjust(f.World.Object, Difficulty.Normal, -bonus));
	}

	[TestMethod]
	public void InitiateGrapple_UsesExplicitTargetAndRejectsAnotherCharactersResponse()
	{
		var f = new Fixture();
		var other = Mock.Of<ICharacter>();
		f.Actor.SetupProperty(x => x.CombatTarget, other);
		f.Target.SetupProperty(x => x.CombatTarget, f.Actor.Object);
		f.Target.SetupGet(x => x.MeleeRange).Returns(true);
		f.Combat.SetupGet(x => x.Combatants).Returns([f.Actor.Object, f.Target.Object, other]);
		var move = new InitiateGrappleMove(f.Actor.Object, f.Natural, f.Target.Object);

		Assert.AreEqual(1, move.CharacterTargets.Count());
		Assert.AreSame(f.Target.Object, move.CharacterTargets.Single());
		Assert.AreSame(CombatMoveResult.Irrelevant,
			move.ResolveMove(new DodgeMove { Assailant = other }));
		Assert.IsFalse(move.UsesStaminaWithResult(CombatMoveResult.Irrelevant));
		f.World.Verify(x => x.GetCheck(It.IsAny<CheckType>()), Times.Never);
	}

	[TestMethod]
	public void ExtendGrapple_RejectsSelectedLimbRemovedByAuthoredMessageWithoutChargingStamina()
	{
		var f = new Fixture();
		var check = new Mock<ICheck>();
		check.Setup(x => x.CheckAgainstAllDifficulties(It.IsAny<IPerceivableHaveTraits>(), It.IsAny<Difficulty>(),
			It.IsAny<ITraitDefinition>(), It.IsAny<IPerceivable>(), It.IsAny<double>(), It.IsAny<TraitUseType>(),
			It.IsAny<(string, object)[]>())).Returns(() => Enum.GetValues<Difficulty>().ToDictionary(
				x => x, x => CheckOutcome.SimpleOutcome(CheckType.ExtendGrappleCheck, Outcome.MajorPass)));
		f.World.Setup(x => x.GetCheck(CheckType.ExtendGrappleCheck)).Returns(check.Object);

		var limb = new Mock<ILimb>();
		limb.SetupGet(x => x.LimbType).Returns(LimbType.Arm);
		limb.SetupGet(x => x.Name).Returns("arm");
		var targetLimbs = new List<ILimb> { limb.Object };
		f.TargetBody.SetupGet(x => x.Limbs).Returns(() => targetLimbs);
		f.TargetBody.Setup(x => x.BodypartsForLimb(limb.Object)).Returns([f.Part.Object]);
		f.TargetBody.Setup(x => x.EffectsOfType<ILimbIneffectiveEffect>(It.IsAny<Predicate<ILimbIneffectiveEffect>>()))
			.Returns(Array.Empty<ILimbIneffectiveEffect>());

		var grapple = new Mock<IGrappling>();
		var beingGrappled = new Mock<IBeingGrappled>();
		grapple.SetupGet(x => x.CharacterOwner).Returns(f.Actor.Object);
		grapple.SetupGet(x => x.Target).Returns(f.Target.Object);
		grapple.SetupGet(x => x.TargetEffect).Returns(beingGrappled.Object);
		grapple.SetupGet(x => x.LimbsUnderControl).Returns(Array.Empty<ILimb>());
		beingGrappled.SetupGet(x => x.Grappling).Returns(grapple.Object);
		f.Actor.Setup(x => x.EffectsOfType<IGrappling>(It.IsAny<Predicate<IGrappling>>()))
			.Returns((Predicate<IGrappling>? predicate) => predicate?.Invoke(grapple.Object) == false
				? Array.Empty<IGrappling>() : [grapple.Object]);
		f.Target.Setup(x => x.CombinedEffectsOfType<IBeingGrappled>()).Returns([beingGrappled.Object]);
		f.Target.Setup(x => x.ColocatedWith(f.Actor.Object)).Returns(true);

		var messages = new Mock<ICombatMessageManager>();
		messages.Setup(x => x.GetMessageFor(f.Actor.Object, f.Target.Object, null, It.IsAny<IWeaponAttack>(),
			BuiltInCombatMoveType.ExtendGrapple, It.IsAny<Outcome>(), It.IsAny<IBodypart>()))
			.Returns(() =>
			{
				targetLimbs.Clear();
				return "@ reaches for {1}";
			});
		f.World.SetupGet(x => x.CombatMessageManager).Returns(messages.Object);

		var attack = new Mock<ITargetLimbWeaponAttack>();
		var profile = new Mock<IDamageProfile>();
		profile.SetupGet(x => x.BaseAttackerDifficulty).Returns(Difficulty.Normal);
		profile.SetupGet(x => x.BaseDodgeDifficulty).Returns(Difficulty.Normal);
		profile.SetupGet(x => x.BaseParryDifficulty).Returns(Difficulty.Normal);
		attack.SetupGet(x => x.Profile).Returns(profile.Object);
		attack.SetupGet(x => x.TargetLimbType).Returns(LimbType.Arm);
		var natural = new NaturalAttack { Attack = attack.Object, Bodypart = f.Part.Object, Quality = ItemQuality.Standard };
		var move = new ExtendGrappleMove(f.Actor.Object, natural, f.Target.Object);
		var result = move.ResolveMove(new HelplessDefenseMove { Assailant = f.Target.Object });

		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		Assert.IsFalse(move.UsesStaminaWithResult(result));
		grapple.Verify(x => x.AddLimb(It.IsAny<ILimb>()), Times.Never);
		f.Actor.Verify(x => x.SpendStamina(It.IsAny<double>()), Times.Never);
	}

	private sealed class Fixture
	{
		public Mock<IFuturemud> World { get; } = new();
		public Mock<ICharacter> Actor { get; } = new();
		public Mock<ICharacter> Target { get; } = new();
		public Mock<IBody> TargetBody { get; } = new();
		public Mock<IBodypart> Part { get; } = new();
		public Mock<ICombat> Combat { get; } = new();
		public NaturalAttack Natural { get; }

		public Fixture()
		{
			Actor.SetupGet(x => x.Gameworld).Returns(World.Object);
			Target.SetupGet(x => x.Gameworld).Returns(World.Object);
			Actor.SetupGet(x => x.Account).Returns(Mock.Of<IAccount>(x => x.Culture == CultureInfo.InvariantCulture));
			Actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
			Target.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
			Actor.SetupProperty(x => x.Combat, Combat.Object);
			Target.SetupProperty(x => x.Combat, Combat.Object);
			Actor.SetupProperty(x => x.CombatTarget, Target.Object);
			Target.SetupProperty(x => x.CombatTarget, Actor.Object);
			Combat.SetupGet(x => x.Combatants).Returns([Actor.Object, Target.Object]);
			Actor.SetupGet(x => x.State).Returns(CharacterState.Awake);
			Target.SetupGet(x => x.State).Returns(CharacterState.Awake);
			Actor.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
			Target.SetupGet(x => x.Body).Returns(TargetBody.Object);
			Actor.SetupGet(x => x.MeleeRange).Returns(true);
			Target.SetupGet(x => x.MeleeRange).Returns(true);
			Actor.Setup(x => x.ColocatedWith(Target.Object)).Returns(true);
			Target.Setup(x => x.ColocatedWith(Actor.Object)).Returns(true);
			Actor.SetupGet(x => x.PositionState).Returns(MudSharp.Body.Position.PositionStates.PositionStanding.Instance);
			Target.SetupGet(x => x.PositionState).Returns(MudSharp.Body.Position.PositionStates.PositionStanding.Instance);
			Actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
			Actor.SetupGet(x => x.OffensiveAdvantage).Returns(0.0);
			Target.SetupGet(x => x.DefensiveAdvantage).Returns(0.0);
			Actor.Setup(x => x.GetFacingFor(Target.Object, It.IsAny<bool>())).Returns(Facing.Front);
			Natural = new NaturalAttack
			{
				Attack = Mock.Of<IWeaponAttack>(),
				Bodypart = Part.Object,
				Quality = ItemQuality.Standard
			};
		}
	}
}
