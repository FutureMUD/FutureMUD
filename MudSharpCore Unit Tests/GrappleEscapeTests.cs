#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Combat;
using MudSharp.Combat.Moves;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class GrappleEscapeTests
{
	private sealed class TargetlessCombat(IFuturemud world) : SimpleMeleeCombat(world)
	{
		public ICombatMove? ChosenMove { get; private set; }
		public override void CombatAction(IPerceiver perceiver, ICombatMove move) => ChosenMove = move;
	}

	private sealed class HoldFixture
	{
		public Mock<ICharacter> Holder { get; } = new();
		public Mock<ICharacter> Victim { get; } = new();
		public Mock<IBody> Body { get; } = new();
		public Mock<IFuturemud> World { get; } = new();
		public Mock<IOutputHandler> Output { get; } = new();
		private readonly List<IGrappling> _grapples = [];
		private readonly List<IBeingGrappled> _holds = [];

		public HoldFixture()
		{
			Holder.SetupGet(x => x.Gameworld).Returns(World.Object);
			Victim.SetupGet(x => x.Gameworld).Returns(World.Object);
			Victim.SetupGet(x => x.OutputHandler).Returns(Output.Object);
			Victim.SetupGet(x => x.Body).Returns(Body.Object);
			Victim.Setup(x => x.ColocatedWith(Holder.Object)).Returns(true);
			Victim.Setup(x => x.CanSpendStamina(It.IsAny<double>())).Returns(true);
			World.Setup(x => x.GetStaticDouble("BreakoutFromGrappleStaminaCost")).Returns(10.0);
			World.Setup(x => x.GetStaticConfiguration("BreakoutAttackerStrengthExpression")).Returns("10");
			World.Setup(x => x.GetStaticConfiguration("BreakoutDefenderStrengthExpression")).Returns("10");
			Victim.Setup(x => x.CombinedEffectsOfType<IBeingGrappled>()).Returns(() => _holds);
			Holder.Setup(x => x.EffectsOfType<IGrappling>(It.IsAny<Predicate<IGrappling>>()))
				.Returns((Predicate<IGrappling> predicate) => predicate is null ? _grapples : _grapples.Where(x => predicate(x)));
			Holder.Setup(x => x.AddEffect(It.IsAny<IEffect>())).Callback<IEffect>(effect => _grapples.Add((IGrappling)effect));
			Body.Setup(x => x.AddEffect(It.IsAny<IEffect>())).Callback<IEffect>(effect => _holds.Add((IBeingGrappled)effect));
			Holder.Setup(x => x.RemoveEffect(It.IsAny<IEffect>(), It.IsAny<bool>())).Callback<IEffect, bool>((effect, fire) =>
			{
				if (fire) effect.RemovalEffect();
				if (_grapples.Remove((IGrappling)effect)) ((IEffectRemovalNotification)effect).OnRemovedFromOwner();
			});
			Body.Setup(x => x.RemoveEffect(It.IsAny<IEffect>(), It.IsAny<bool>())).Callback<IEffect, bool>((effect, fire) =>
			{
				if (fire) effect.RemovalEffect();
				if (_holds.Remove((IBeingGrappled)effect)) ((IEffectRemovalNotification)effect).OnRemovedFromOwner();
			});
		}

		public Grappling StartHold()
		{
			var grapple = new Grappling(Holder.Object, Victim.Object);
			Holder.Object.AddEffect(grapple);
			return grapple;
		}

		public ICombatMove Consume(SelectedCombatAction action)
		{
			action.RemovalEffect();
			return action.GetMove(Victim.Object);
		}

		public void VerifyCancellation()
		{
			Victim.Verify(x => x.SpendStamina(It.IsAny<double>()), Times.Never);
			Holder.Verify(x => x.SpendStamina(It.IsAny<double>()), Times.Never);
			Output.Verify(x => x.Send(GrappleCombat.HoldEndedMessage, true, false), Times.Once);
			Output.Verify(x => x.Send(It.IsAny<IOutput>(), It.IsAny<bool>(), It.IsAny<bool>()), Times.Never);
		}
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void StandingFinish_ReleasesTheHoldBeforeTheOpponentsPostureChanges(bool release)
	{
		var fixture = new HoldFixture();
		fixture.Holder.SetupProperty(x => x.PositionState, PositionStanding.Instance);
		fixture.Victim.SetupProperty(x => x.PositionState, PositionStanding.Instance);
		var hold = fixture.StartHold();
		if (release) TakedownMove.ReleaseThrowingHold(fixture.Holder.Object, fixture.Victim.Object);

		fixture.Victim.Object.PositionState = PositionSprawled.Instance;
		fixture.Victim.Raise(x => x.OnPositionChanged += null, fixture.Victim.Object);

		Assert.AreEqual(release, fixture.Holder.Object.PositionState.Upright);
		Assert.AreSame(release ? null : hold, GrappleCombat.GetHold(fixture.Holder.Object, fixture.Victim.Object));
		fixture.Body.Verify(x => x.RemoveEffect(hold.TargetEffect, true), release ? Times.Once() : Times.Never());
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void QueuedEscape_OriginalHoldReplaced_CancelsOnceWithoutSpendingStamina(bool breakout)
	{
		var fixture = new HoldFixture();
		var original = fixture.StartHold();
		var queued = breakout
			? SelectedCombatAction.GetEffectBreakout(fixture.Victim.Object)
			: SelectedCombatAction.GetEffectStruggle(fixture.Victim.Object);
		fixture.Holder.Object.RemoveEffect(original, true);
		var replacement = fixture.StartHold();

		var result = fixture.Consume(queued).ResolveMove(null!);

		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		fixture.VerifyCancellation();
		Assert.AreSame(replacement, GrappleCombat.GetHold(fixture.Holder.Object, fixture.Victim.Object));
	}

	[TestMethod]
	public void Breakout_HoldEndsInMessageProg_CancelsBeforeNarratingOrCharging()
	{
		var fixture = new HoldFixture();
		var grapple = fixture.StartHold();
		var queued = SelectedCombatAction.GetEffectBreakout(fixture.Victim.Object);
		var check = new Mock<ICheck>();
		check.Setup(x => x.CheckAgainstAllDifficulties(fixture.Victim.Object, Difficulty.Normal, null!, null!,
			0, TraitUseType.Practical, It.IsAny<(string, object)[]>()))
			.Returns(new Dictionary<Difficulty, CheckOutcome> { [Difficulty.Normal] = CheckOutcome.SimpleOutcome(CheckType.BreakoutCheck, Outcome.Pass) });
		fixture.World.Setup(x => x.GetCheck(CheckType.BreakoutCheck)).Returns(check.Object);
		var messages = new Mock<ICombatMessageManager>();
		messages.Setup(x => x.GetMessageFor(fixture.Victim.Object, null!, null!, null!, BuiltInCombatMoveType.Breakout,
			Outcome.Pass, null!)).Callback(() => fixture.Holder.Object.RemoveEffect(grapple, true))
			.Returns("@ try|tries to escape.");
		fixture.World.SetupGet(x => x.CombatMessageManager).Returns(messages.Object);

		var result = fixture.Consume(queued).ResolveMove(null!);

		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		fixture.VerifyCancellation();
		Assert.IsNull(GrappleCombat.GetHold(fixture.Holder.Object, fixture.Victim.Object));
	}

	[TestMethod]
	public void Breakout_StaminaDropsBeforeTheTurn_ExplainsTheBlockAndKeepsTheHold()
	{
		var fixture = new HoldFixture();
		var grapple = fixture.StartHold();
		var queued = SelectedCombatAction.GetEffectBreakout(fixture.Victim.Object);
		fixture.Victim.Setup(x => x.CanSpendStamina(10.0)).Returns(false);

		Assert.AreSame(CombatMoveResult.Irrelevant, fixture.Consume(queued).ResolveMove(null!));

		fixture.Victim.Verify(x => x.SpendStamina(It.IsAny<double>()), Times.Never);
		fixture.Holder.Verify(x => x.SpendStamina(It.IsAny<double>()), Times.Never);
		fixture.Output.Verify(x => x.Send("You are too exhausted to break free of the grapple.", true, false), Times.Once);
		Assert.AreSame(grapple, GrappleCombat.GetHold(fixture.Holder.Object, fixture.Victim.Object));
	}

	[TestMethod]
	[DataRow("((2*str:1)-(3*limbs)", "((2*str:1)-(3*limbs))")]
	[DataRow("(2*str:1)-(2*limbs)", "(2*str:1)-(2*limbs)")]
	public void Breakout_RepairsLegacyStockFormulaAndKeepsValidCustomFormula(string configured, string expected)
	{
		var fixture = new HoldFixture();
		fixture.World.Setup(x => x.GetStaticConfiguration("BreakoutAttackerStrengthExpression")).Returns(configured);
		var expression = new BreakoutMove(fixture.Victim.Object).AttackerStrengthExpression;

		Assert.IsFalse(expression.HasErrors());
		Assert.AreEqual(expected, expression.OriginalFormulaText);
	}

	[TestMethod]
	public void Breakout_InvalidCustomFormula_ExplainsTheBlockWithoutCharging()
	{
		var fixture = new HoldFixture();
		fixture.StartHold();
		fixture.World.Setup(x => x.GetStaticConfiguration("BreakoutAttackerStrengthExpression")).Returns("(4*limbs");

		Assert.AreSame(CombatMoveResult.Irrelevant, new BreakoutMove(fixture.Victim.Object).ResolveMove(null!));

		fixture.Victim.Verify(x => x.SpendStamina(It.IsAny<double>()), Times.Never);
		fixture.Output.Verify(x => x.Send("Breakout is unavailable because its strength check is misconfigured.", true, false), Times.Once);
	}

	[TestMethod]
	public void Struggle_HoldEndsDuringInitialCheck_ExplainsTheCancellationWithoutCharging()
	{
		var fixture = new HoldFixture();
		var grapple = fixture.StartHold();
		var queued = SelectedCombatAction.GetEffectStruggle(fixture.Victim.Object);
		var check = new Mock<ICheck>();
		check.Setup(x => x.Check(fixture.Victim.Object, Difficulty.Normal, fixture.Holder.Object,
			null!, 0, TraitUseType.Practical, It.IsAny<(string, object)[]>()))
			.Callback(() => fixture.Holder.Object.RemoveEffect(grapple, true))
			.Returns(CheckOutcome.SimpleOutcome(CheckType.StruggleFreeFromGrapple, Outcome.Pass));
		fixture.World.Setup(x => x.GetCheck(CheckType.StruggleFreeFromGrapple)).Returns(check.Object);

		Assert.AreSame(CombatMoveResult.Irrelevant, fixture.Consume(queued).ResolveMove(null!));

		fixture.VerifyCancellation();
	}

	[TestMethod]
	public void Breakout_NoCombatTarget_ConsumesQueuedEscapeOnTheCombatTurn()
	{
		var fixture = new HoldFixture();
		var combat = new TargetlessCombat(fixture.World.Object);
		fixture.Victim.SetupGet(x => x.Combat).Returns(combat);
		fixture.Victim.SetupGet(x => x.State).Returns(CharacterState.Awake);
		fixture.Victim.SetupGet(x => x.CombatSettings).Returns(Mock.Of<ICharacterCombatSettings>());
		fixture.Victim.SetupGet(x => x.Effects).Returns([]);
		var grapple = fixture.StartHold();
		var queued = SelectedCombatAction.GetEffectBreakout(fixture.Victim.Object);
		fixture.Victim.Setup(x => x.EffectsOfType<SelectedCombatAction>(It.IsAny<Predicate<SelectedCombatAction>>()))
			.Returns((Predicate<SelectedCombatAction> predicate) => predicate is null || predicate(queued) ? [queued] : []);
		fixture.Victim.Setup(x => x.RemoveEffect(queued, true)).Callback(queued.RemovalEffect);
		fixture.Holder.Object.RemoveEffect(grapple, true);

		combat.CombatAction(fixture.Victim.Object);

		fixture.Victim.Verify(x => x.RemoveEffect(queued, true), Times.Once);
		Assert.IsNull(fixture.Victim.Object.CombatTarget);
		Assert.IsNotNull(combat.ChosenMove);
		Assert.AreSame(CombatMoveResult.Irrelevant, combat.ChosenMove.ResolveMove(null!));
		fixture.VerifyCancellation();
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void Grapple_RemovingEitherEffectSilently_ClearsPairAndUnsubscribes(bool removeHolder)
	{
		var fixture = new HoldFixture();
		var grapple = fixture.StartHold();
		if (removeHolder)
		{
			fixture.Holder.Object.RemoveEffect(grapple, false);
		}
		else
		{
			fixture.Body.Object.RemoveEffect(grapple.TargetEffect, false);
		}

		Assert.IsFalse(fixture.Holder.Object.EffectsOfType<IGrappling>().Any());
		Assert.IsFalse(fixture.Victim.Object.CombinedEffectsOfType<IBeingGrappled>().Any());
		fixture.Holder.VerifyRemove(x => x.OnLeaveCombat -= It.IsAny<PerceivableEvent>(), Times.Once);
		fixture.Victim.VerifyRemove(x => x.OnLeaveCombat -= It.IsAny<PerceivableEvent>(), Times.Once);
	}
}
