#nullable enable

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
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.Framework;
using MudSharp.Movement;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class FleeMoveTests
{
	[TestMethod]
	[DataRow(true, false, CheckType.FleeMovementUnmountedCheck)]
	[DataRow(true, true, CheckType.FleeMovementMountedCheck)]
	[DataRow(false, false, CheckType.PursuitMovementUnmountedCheck)]
	[DataRow(false, true, CheckType.PursuitMovementMountedCheck)]
	public void ApplyMovementSpeedCheck_StockFormulaRewardsSuccessWithLessTime(
		bool fleeing, bool mounted, CheckType expectedCheck)
	{
		var f = new Fixture();
		if (mounted)
		{
			f.Actor.SetupGet(x => x.RidingMount).Returns(Mock.Of<ICharacter>());
		}

		const string key = "CombatMovementSpeedExpression";
		f.World.Setup(x => x.GetStaticConfiguration(key)).Returns(DefaultStaticSettings.DefaultStaticConfigurations[key]);
		var check = new Mock<ICheck>();
		check.SetupGet(x => x.Type).Returns(expectedCheck);
		f.World.Setup(x => x.GetCheck(expectedCheck)).Returns(check.Object);
		double Duration(Outcome outcome)
		{
			check.SetReturnsDefault(CheckOutcome.SimpleOutcome(expectedCheck, outcome));
			return f.Actor.Object.ApplyMovementSpeedCheck(1000.0, fleeing);
		}

		Assert.AreEqual(700.0, Duration(Outcome.MajorPass), 0.001);
		Assert.AreEqual(900.0, Duration(Outcome.MinorPass), 0.001);
		Assert.AreEqual(1100.0, Duration(Outcome.MinorFail), 0.001);
		Assert.AreEqual(1300.0, Duration(Outcome.MajorFail), 0.001);
		f.World.Setup(x => x.GetStaticConfiguration(key)).Returns("baseSpeed + 7");
		Assert.AreEqual(1007.0, Duration(Outcome.Pass));
	}

	[TestMethod]
	public void Flee_AtRangeWithoutAnExit_DoesNotSucceedAndReportsTheBlockerOnce()
	{
		var f = new Fixture();
		Assert.IsFalse(f.Attempt().MoveWasSuccessful);
		Assert.IsFalse(f.Attempt().MoveWasSuccessful);

		f.Output.Verify(x => x.Send("You have nowhere to flee.", true, false), Times.Once());
		f.Actor.Verify(x => x.Move(It.IsAny<IRoomExit>(), It.IsAny<IEmote>(), It.IsAny<bool>()), Times.Never());
		f.Combat.Verify(x => x.LeaveCombat(f.Actor.Object), Times.Never());
	}

	[TestMethod]
	[DataRow(false, false)]
	[DataRow(true, false)]
	[DataRow(true, true)]
	public void Flee_OnlyStartsPursuitWhenTheRunnerActuallyStartsCrossing(bool accepted, bool starts)
	{
		var f = new Fixture();
		f.OpponentSettings.SetupGet(x => x.PursuitMode).Returns(PursuitMode.AlwaysPursue);
		var exit = f.AddExit();
		IMovement? active = null;
		f.Actor.SetupGet(x => x.Movement).Returns(() => active!);
		f.Actor.Setup(x => x.Move(exit, It.IsAny<IEmote>(), false)).Returns(() =>
		{
			if (starts)
			{
				active = Mock.Of<IMovement>(x => x.Exit == exit);
				f.Actor.Raise(x => x.OnStartMove += null, f.Actor.Object, new MoveEventArgs(f.Actor.Object, active));
			}
			return accepted;
		});

		Assert.AreEqual(starts, f.Attempt().MoveWasSuccessful);
		f.Opponent.Verify(x => x.Move(exit, It.IsAny<IEmote>(), false), starts ? Times.Once() : Times.Never());
		f.Combat.Verify(x => x.LeaveCombat(f.Actor.Object), Times.Never());
		Assert.AreEqual(starts, f.Effects.OfType<PendingCombatEscape>().Any());
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void Flee_OnlyAnOpponentStillInMeleeCanStopTheEscape(bool opponentLeavesDuringCheck)
	{
		var f = new Fixture();
		f.Actor.Object.MeleeRange = true;
		f.Opponent.Object.MeleeRange = true;
		f.OpponentSettings.SetupGet(x => x.PursuitMode).Returns(PursuitMode.OnlyAttemptToStop);
		var flee = new Mock<ICheck>();
		flee.Setup(x => x.Check(f.Actor.Object, It.IsAny<Difficulty>(), (IPerceivable)null!, null!, 0.0, TraitUseType.Practical,
			It.IsAny<(string, object)[]>())).Returns(CheckOutcome.SimpleOutcome(CheckType.FleeMeleeCheck, Outcome.MajorFail));
		var oppose = new Mock<ICheck>();
		oppose.Setup(x => x.Check(f.Opponent.Object, It.IsAny<Difficulty>(), f.Actor.Object, null!, 0.0,
			TraitUseType.Practical, It.IsAny<(string, object)[]>())).Returns(() =>
		{
			if (opponentLeavesDuringCheck) f.Opponent.Object.Combat = null!;
			return CheckOutcome.SimpleOutcome(CheckType.OpposeFleeMeleeCheck, Outcome.MajorPass);
		});
		f.World.Setup(x => x.GetCheck(CheckType.FleeMeleeCheck)).Returns(flee.Object);
		f.World.Setup(x => x.GetCheck(CheckType.OpposeFleeMeleeCheck)).Returns(oppose.Object);

		Assert.AreEqual(opponentLeavesDuringCheck, f.Attempt().MoveWasSuccessful);
		Assert.AreEqual(!opponentLeavesDuringCheck, f.Actor.Object.MeleeRange);
		Assert.AreEqual(!opponentLeavesDuringCheck, f.Effects.OfType<RecentFleeBlocker>().Any());
		f.Actor.Verify(x => x.Move(It.IsAny<IRoomExit>(), It.IsAny<IEmote>(), It.IsAny<bool>()), Times.Never());
	}

	[TestMethod]
	public void Flee_WhenTheMeleeTransitionIsRejected_DoesNotReportProgressOrChangeOpponent()
	{
		var f = new Fixture();
		f.Actor.Object.MeleeRange = true;
		f.Opponent.Object.MeleeRange = true;
		f.Actor.SetupSet(x => x.MeleeRange = false);

		Assert.IsFalse(f.Attempt().MoveWasSuccessful);
		Assert.IsTrue(f.Actor.Object.MeleeRange);
		Assert.IsTrue(f.Opponent.Object.MeleeRange);
	}

	private sealed class Fixture
	{
		public Mock<ICharacter> Actor { get; } = new();
		public Mock<ICharacter> Opponent { get; } = new();
		public Mock<ICharacterCombatSettings> OpponentSettings { get; } = new();
		public Mock<ICombat> Combat { get; } = new();
		public Mock<IRoom> Origin { get; } = new();
		public Mock<IFuturemud> World { get; } = new();
		public Mock<IOutputHandler> Output { get; } = new();
		public List<IEffect> Effects { get; } = [];

		public Fixture()
		{
			Combat.SetupGet(x => x.Combatants).Returns([Actor.Object, Opponent.Object]);
			Origin.SetupGet(x => x.Characters).Returns([Actor.Object, Opponent.Object]);
			Origin.Setup(x => x.ExitsFor(Actor.Object, false)).Returns([]);
			foreach (var character in new[] { Actor, Opponent })
			{
				character.SetupProperty(x => x.Combat, Combat.Object);
				character.SetupProperty(x => x.CombatTarget);
				character.SetupProperty(x => x.MeleeRange);
				character.SetupGet(x => x.Location).Returns(Origin.Object);
				character.SetupGet(x => x.PositionState).Returns(PositionStanding.Instance);
				character.SetupGet(x => x.State).Returns(CharacterState.Awake);
				character.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
				character.SetupGet(x => x.Gameworld).Returns(World.Object);
			}
			Actor.Object.CombatTarget = Opponent.Object;
			Opponent.Object.CombatTarget = Actor.Object;
			Actor.SetupGet(x => x.CombatStrategyMode).Returns(CombatStrategyMode.Flee);
			Opponent.SetupGet(x => x.CombatSettings).Returns(OpponentSettings.Object);
			OpponentSettings.SetupGet(x => x.PursuitMode).Returns(PursuitMode.NeverPursue);
			Actor.SetupGet(x => x.OutputHandler).Returns(Output.Object);
			Actor.Setup(x => x.AddEffect(It.IsAny<IEffect>())).Callback<IEffect>(Effects.Add);
			Actor.Setup(x => x.RemoveEffect(It.IsAny<IEffect>(), It.IsAny<bool>())).Callback<IEffect, bool>((effect, fireRemoval) =>
			{
				if (Effects.Remove(effect) && fireRemoval) effect.RemovalEffect();
			});
			Actor.Setup(x => x.EffectsOfType<RecentFleeBlocker>(It.IsAny<System.Predicate<RecentFleeBlocker>>()))
				.Returns(Effects.OfType<RecentFleeBlocker>());
		}

		public IRoomExit AddExit()
		{
			var destination = Mock.Of<IRoom>();
			var exit = Mock.Of<IRoomExit>(x => x.Exit == Mock.Of<IExit>() && x.Origin == Origin.Object && x.Destination == destination);
			Origin.Setup(x => x.ExitsFor(Actor.Object, false)).Returns([exit]);
			Actor.Setup(x => x.CanCross(exit)).Returns((true, null!));
			return exit;
		}

		public CombatMoveResult Attempt() => new FleeMove { Assailant = Actor.Object }.ResolveMove(null!);
	}
}
