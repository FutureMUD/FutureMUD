#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Combat;
using MudSharp.Combat.Moves;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class RescueResolutionTests
{
	[TestMethod]
	[DataRow(true, 1)]
	[DataRow(false, 0)]
	public void ResolveMove_AllyLeaves_ClearsAttemptAndOnlyReportsManualCancel(bool manual, int messages)
	{
		var fixture = new Fixture(manual);
		var move = new RescueMove(fixture.Rescuer.Object, fixture.Attempt);
		fixture.AllyInReach = false;

		Assert.AreSame(CombatMoveResult.Irrelevant, move.ResolveMove(null!));
		Assert.AreSame(CombatMoveResult.Irrelevant, move.ResolveMove(null!));

		Assert.AreSame(fixture.Ally.Object, fixture.Attacker.Object.CombatTarget);
		Assert.IsEmpty(fixture.Rescuer.Object.EffectsOfType<Rescue>());
		fixture.Output.Verify(x => x.Send(It.Is<string>(s => s.Contains("out of reach")),
			It.IsAny<bool>(), It.IsAny<bool>()), Times.Exactly(messages));
	}

	[TestMethod]
	public void ResolveMove_AttackerChangesTargetDuringMessageSelection_PreservesTheirNewTarget()
	{
		var fixture = new Fixture(manual: true);
		var other = new Mock<ICharacter>();
		fixture.SetupSuccessfulChecks();
		fixture.Messages.Setup(x => x.GetMessageFor(fixture.Rescuer.Object, fixture.Attacker.Object,
				null, null, BuiltInCombatMoveType.Rescue, Outcome.MajorPass, null))
			.Callback(() => fixture.Attacker.Object.CombatTarget = other.Object)
			.Returns("@ rescue|rescues $0!");

		var result = new RescueMove(fixture.Rescuer.Object, fixture.Attempt).ResolveMove(null!);

		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		Assert.AreSame(other.Object, fixture.Attacker.Object.CombatTarget);
		fixture.Attacker.Verify(x => x.AddEffect(It.IsAny<RecentlyRescuedTarget>(), It.IsAny<TimeSpan>()), Times.Never);
		fixture.Output.Verify(x => x.Send(It.Is<string>(s => s.Contains("no nearby melee attacker")),
			It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
	}

	[TestMethod]
	public void ResolveMove_Success_TurnsOneAttackerAndAddsTheRetargetProtection()
	{
		var fixture = new Fixture(manual: true);
		fixture.SetupSuccessfulChecks();
		fixture.Messages.Setup(x => x.GetMessageFor(fixture.Rescuer.Object, fixture.Attacker.Object,
				null, null, BuiltInCombatMoveType.Rescue, Outcome.MajorPass, null))
			.Returns("@ rescue|rescues $0!");

		var result = new RescueMove(fixture.Rescuer.Object, fixture.Attempt).ResolveMove(null!);

		Assert.IsTrue(result.MoveWasSuccessful);
		Assert.AreSame(fixture.Rescuer.Object, fixture.Attacker.Object.CombatTarget);
		fixture.Attacker.Verify(x => x.AddEffect(
			It.Is<RecentlyRescuedTarget>(e => e.Rescued == fixture.Ally.Object && e.Rescuer == fixture.Rescuer.Object),
			It.Is<TimeSpan>(duration => duration.TotalSeconds >= 10)), Times.Once);
		Assert.IsEmpty(fixture.Rescuer.Object.EffectsOfType<Rescue>());
	}

	[TestMethod]
	public void TryBegin_NoAttackersTheRescuerCanEngage_DoesNotJoinTheFight()
	{
		var fixture = new Fixture(manual: false);
		fixture.Attempt.Stop();
		var fight = Mock.Get(fixture.Ally.Object.Combat);
		fixture.Rescuer.SetupGet(x => x.Combat).Returns((ICombat)null!);
		fixture.Rescuer.Setup(x => x.CanEngage(fixture.Attacker.Object)).Returns(false);

		Assert.AreEqual(RescueCombat.NoAttacker, RescueCombat.TryBegin(fixture.Rescuer.Object, fixture.Ally.Object, true));
		fight.Verify(x => x.JoinCombat(fixture.Rescuer.Object, It.IsAny<Difficulty>(), It.IsAny<bool>()), Times.Never);
	}

	[TestMethod]
	public void TryBegin_NpcInAnotherHostileFight_EngagesTheAllysAttacker()
	{
		var fixture = new Fixture(manual: false);
		fixture.Attempt.Stop();
		var allyFight = fixture.Ally.Object.Combat;
		var ownFight = new Mock<ICombat>();
		fixture.Rescuer.SetupProperty(x => x.Combat, ownFight.Object);
		fixture.Rescuer.Setup(x => x.CanEngage(fixture.Attacker.Object)).Returns(true);
		fixture.Rescuer.Setup(x => x.Engage(fixture.Attacker.Object, false, false))
			.Callback(() => fixture.Rescuer.Object.Combat = allyFight)
			.Returns(true);

		Assert.IsNull(RescueCombat.TryBegin(fixture.Rescuer.Object, fixture.Ally.Object, manual: false, allowHostileCombatMerge: true));

		fixture.Rescuer.Verify(x => x.Engage(fixture.Attacker.Object, false, false), Times.Once);
		fixture.Rescuer.Verify(x => x.AddEffect(It.Is<Rescue>(e => e.RescueTarget == fixture.Ally.Object)), Times.Once);
	}

	[TestMethod]
	public void GuardCharacter_InitialAllyQuits_ClearsTheGuardTarget()
	{
		var owner = new Mock<ICharacter>();
		var ally = new Mock<ICharacter>();
		ally.Setup(x => x.Equals(It.Is<ICharacter>(other => ReferenceEquals(other, ally.Object)))).Returns(true);
		PerceivableEvent? onQuit = null;
		ally.SetupAdd(x => x.OnQuit += It.IsAny<PerceivableEvent>())
			.Callback((PerceivableEvent handler) => onQuit = handler);
		var effect = new GuardCharacter(owner.Object, ally.Object);

		Assert.IsNotNull(onQuit);
		onQuit(ally.Object);

		Assert.IsEmpty(effect.Targets);
		owner.Verify(x => x.RemoveEffect(effect, true), Times.Once);
	}

	private sealed class Fixture
	{
		public readonly Mock<ICharacter> Rescuer = new();
		public readonly Mock<ICharacter> Ally = new();
		public readonly Mock<ICharacter> Attacker = new();
		public readonly Mock<ICombatMessageManager> Messages = new();
		public readonly Mock<IOutputHandler> Output = new();
		public readonly Rescue Attempt;
		private readonly Mock<IFuturemud> _world = new();
		public bool AllyInReach = true;

		public Fixture(bool manual)
		{
			var fight = new Mock<ICombat>();
			fight.SetupGet(x => x.Combatants).Returns([Rescuer.Object, Ally.Object, Attacker.Object]);
			foreach (var actor in new[] { Rescuer, Ally, Attacker })
			{
				actor.SetupGet(x => x.Combat).Returns(fight.Object);
				actor.SetupGet(x => x.State).Returns(CharacterState.Awake);
				actor.SetupGet(x => x.Gameworld).Returns(_world.Object);
			}

			_world.SetupGet(x => x.CombatMessageManager).Returns(Messages.Object);
			Rescuer.SetupGet(x => x.PositionState).Returns(PositionStanding.Instance);
			Rescuer.SetupGet(x => x.OutputHandler).Returns(Output.Object);
			Rescuer.Setup(x => x.ColocatedWith(Ally.Object)).Returns(() => AllyInReach);
			Attacker.Setup(x => x.ColocatedWith(Ally.Object)).Returns(true);
			Attacker.Setup(x => x.ColocatedWith(Rescuer.Object)).Returns(true);
			Attacker.SetupGet(x => x.MeleeRange).Returns(true);
			Attacker.SetupProperty(x => x.CombatTarget, Ally.Object);
			Attempt = new Rescue(Rescuer.Object, Ally.Object, manual);
			var effects = new List<Rescue> { Attempt };
			Rescuer.Setup(x => x.EffectsOfType<Rescue>(It.IsAny<Predicate<Rescue>>())).Returns(() => effects);
			Rescuer.Setup(x => x.RemoveEffect(Attempt, true)).Callback(() =>
			{
				effects.Remove(Attempt);
				Attempt.RemovalEffect();
			});
		}

		public void SetupSuccessfulChecks()
		{
			SetupCheck(CheckType.RescueCheck, Outcome.MajorPass);
			SetupCheck(CheckType.OpposeRescueCheck, Outcome.MajorFail);
		}

		private void SetupCheck(CheckType type, Outcome outcome)
		{
			var check = new Mock<ICheck>();
			check.Setup(x => x.Check(It.IsAny<IPerceivableHaveTraits>(), It.IsAny<Difficulty>(),
					It.IsAny<IPerceivable>(), It.IsAny<IUseTrait>(), It.IsAny<double>(), It.IsAny<TraitUseType>(),
					It.IsAny<(string, object)[]>()))
				.Returns(new CheckOutcome { Outcome = outcome });
			_world.Setup(x => x.GetCheck(type)).Returns(check.Object);
		}
	}
}
