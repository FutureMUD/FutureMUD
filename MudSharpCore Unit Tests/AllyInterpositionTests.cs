#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Character.Heritage;
using MudSharp.Combat;
using MudSharp.Combat.Moves;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.GameItems;

namespace MudSharp_Unit_Tests;

[TestClass]
public class AllyInterpositionTests
{
	[TestMethod]
	public void WhyCannotInterpose_LargeFirstTargetAllowed_AdditionalLargeTargetRefusedSafely()
	{
		var owner = Character(1, SizeCategory.Normal);
		var firstTarget = Character(2, SizeCategory.Large);
		var secondTarget = Character(3, SizeCategory.Large);
		var effects = new List<IEffect>();
		SetupEffects<PassiveInterdiction.PassivelyInterceding>(owner, effects);

		Assert.IsNull(PassiveInterdiction.PassivelyInterceding.WhyCannotInterpose(owner.Object, firstTarget.Object));

		var existing = new PassiveInterdiction.PassivelyInterceding(owner.Object, firstTarget.Object);
		effects.Add(existing);

		Assert.IsNotNull(PassiveInterdiction.PassivelyInterceding.WhyCannotInterpose(owner.Object, secondTarget.Object));
		Assert.IsFalse(PassiveInterdiction.PassivelyInterceding.CanInterpose(owner.Object, secondTarget.Object));
	}

	[TestMethod]
	public void ResolveMove_StaleGuard_DoesNotAddProtection()
	{
		var owner = new Mock<ICharacter>();
		SetupEffects<IGuardCharacterEffect>(owner, []);
		var staleGuard = new Mock<IGuardCharacterEffect>();
		staleGuard.SetupGet(x => x.Targets).Returns([]);
		staleGuard.SetupGet(x => x.Interdicting).Returns(true);
		var ally = Mock.Of<ICharacter>();
		var move = new InterposeMove(owner.Object, ally, staleGuard.Object);

		var result = move.ResolveMove(new HelplessDefenseMove { Assailant = ally });

		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		owner.Verify(x => x.AddEffect(It.IsAny<IEffect>()), Times.Never);
	}

	[TestMethod]
	public void PairedObstruction_SeparatedParticipants_DoNotIntercept()
	{
		var owner = Character(1, SizeCategory.Huge);
		var target = Character(2, SizeCategory.Normal);
		var intercession = new PassiveInterdiction.PassivelyInterceding(owner.Object, target.Object);
		var shooter = Mock.Of<IPerceivable>();

		Assert.IsTrue(intercession.AssociatedEffect.Applies(shooter));
		owner.Setup(x => x.ColocatedWith(target.Object)).Returns(false);
		Assert.IsFalse(intercession.AssociatedEffect.Applies(shooter));
	}

	private static Mock<ICharacter> Character(long id, SizeCategory size)
	{
		var character = new Mock<ICharacter>();
		character.SetupGet(x => x.Id).Returns(id);
		character.SetupGet(x => x.State).Returns(CharacterState.Awake);
		character.SetupGet(x => x.IsEngagedInMelee).Returns(false);
		character.Setup(x => x.CurrentContextualSize(SizeContext.RangedTarget)).Returns(size);
		character.Setup(x => x.ColocatedWith(It.IsAny<IPerceivable>())).Returns(true);
		return character;
	}

	private static void SetupEffects<T>(Mock<ICharacter> owner, IList<IEffect> effects) where T : class, IEffect
	{
		owner.Setup(x => x.EffectsOfType<T>(It.IsAny<Predicate<T>>()))
			.Returns((Predicate<T>? predicate) => effects.OfType<T>().Where(x => predicate == null || predicate(x)));
	}
}
