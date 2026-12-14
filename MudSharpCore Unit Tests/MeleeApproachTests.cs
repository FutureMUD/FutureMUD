#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Character.Heritage;
using MudSharp.Combat;
using MudSharp.Combat.Moves;
using MudSharp.Combat.Strategies;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Health;
using MudSharp.Movement;
using MudSharp.NPC.AI;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Law;
using MudSharp.Vehicles;
using TraitExpression = MudSharp.Body.Traits.TraitExpression;

namespace MudSharp_Unit_Tests;

[TestClass]
[DoNotParallelize]
public class MeleeApproachTests
{
	private sealed class ApproachFixture : IDisposable
	{
		private readonly PropertyInfo _grace = typeof(CombatBase).GetProperty("GraceMoveStaminaCost", BindingFlags.Static | BindingFlags.NonPublic)!;
		private readonly object? _previousGrace;
		private readonly FieldInfo _difficultyBonusScale = typeof(StandardCheck)
			.GetField("_bonusesPerDifficultyLevel", BindingFlags.Static | BindingFlags.NonPublic)!;
		private readonly int _previousDifficultyBonusScale;
		public Mock<IFuturemud> World { get; } = new();
		public Mock<ICharacter> Actor { get; } = new();
		public Mock<ICharacter> Target { get; } = new();
		public Mock<ICharacter> Other { get; } = new();
		public Mock<ICombat> Combat { get; } = new();
		public Mock<IRoom> Room { get; } = new();
		public Mock<IOutputHandler> Output { get; } = new();
		public Mock<ICombatMessageManager> Messages { get; } = new();
		public List<ChargeOpening> Openings { get; } = [];

		public ApproachFixture()
		{
			_previousGrace = _grace.GetValue(null);
			_grace.SetValue(null, new TraitExpression("1", World.Object));
			_previousDifficultyBonusScale = (int)_difficultyBonusScale.GetValue(null)!;
			_difficultyBonusScale.SetValue(null, 1);
			World.Setup(x => x.GetStaticDouble("MoveToMeleeStaminaCost")).Returns(5.0);
			World.Setup(x => x.GetStaticDouble("ChargeToMeleeStaminaCost")).Returns(15.0);
			World.Setup(x => x.GetStaticDouble("OffensiveAdvantageFromCharge")).Returns(6.0);
			World.SetupGet(x => x.Vehicles).Returns(new All<IVehicle>());
			World.SetupGet(x => x.CombatMessageManager).Returns(Messages.Object);
			Combat.SetupGet(x => x.Combatants).Returns([Actor.Object, Target.Object, Other.Object]);
			foreach (var character in new[] { Actor, Target, Other })
			{
				character.SetupGet(x => x.Gameworld).Returns(World.Object);
				character.SetupGet(x => x.Location).Returns(Room.Object);
				character.SetupProperty(x => x.RoomLayer, RoomLayer.GroundLevel);
				character.SetupGet(x => x.State).Returns(CharacterState.Awake);
				character.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
				character.Setup(x => x.SamePhysicalInstance(character.Object)).Returns(true);
				character.SetupProperty(x => x.Combat, Combat.Object);
				character.SetupProperty(x => x.CombatTarget);
				character.SetupProperty(x => x.MeleeRange);
				character.Setup(x => x.CanMove(CanMoveFlags.IgnoreCancellableActionBlockers)).Returns(CanMoveResponse.True);
				character.Setup(x => x.CanSpendStamina(It.IsAny<double>())).Returns(true);
			}
			Actor.Object.CombatTarget = Target.Object;
			Target.Object.CombatTarget = Actor.Object;
			Actor.SetupGet(x => x.OutputHandler).Returns(Output.Object);
			Actor.Setup(x => x.AddEffect(It.IsAny<ChargeOpening>()))
				.Callback<IEffect>(effect => Openings.Add((ChargeOpening)effect));
			Actor.Setup(x => x.EffectsOfType<ChargeOpening>(It.IsAny<Predicate<ChargeOpening>>())).Returns(Openings);
			Actor.Setup(x => x.RemoveEffect(It.IsAny<ChargeOpening>(), It.IsAny<bool>()))
				.Callback<IEffect, bool>((effect, _) => Openings.Remove((ChargeOpening)effect));
			Messages.Setup(x => x.GetMessageFor(Actor.Object, Target.Object, null!, null!, It.IsAny<BuiltInCombatMoveType>(),
				It.IsAny<Outcome>(), null!)).Returns("@ close|closes to melee with $1.");
		}

		public MeleeApproachMove Queue(bool charge = false)
		{
			var action = charge ? SelectedCombatAction.GetEffectCharge(Actor.Object, Target.Object)
				: SelectedCombatAction.GetEffectMoveToMelee(Actor.Object, Target.Object);
			action.RemovalEffect();
			return (MeleeApproachMove)action.GetMove(Actor.Object);
		}

		public void Dispose()
		{
			_grace.SetValue(null, _previousGrace);
			_difficultyBonusScale.SetValue(null, _previousDifficultyBonusScale);
		}
	}

	private static void ConfigureSkirmishSpeeds(ApproachFixture f, double approachTime)
	{
		f.World.Setup(x => x.GetCheck(It.IsAny<CheckType>())).Returns(Mock.Of<ICheck>());
		foreach (var character in new[] { f.Actor, f.Target })
		{
			character.SetupGet(x => x.PositionState).Returns(PositionStanding.Instance);
			character.SetupGet(x => x.CurrentSpeed).Returns(Mock.Of<IMoveSpeed>());
			character.SetupGet(x => x.CurrentSpeeds).Returns(new Dictionary<IPositionState, IMoveSpeed>());
		}
		f.Actor.Setup(x => x.MoveSpeed(null!)).Returns(approachTime);
		f.Target.Setup(x => x.MoveSpeed(null!)).Returns(1000.0);
		f.Target.SetupGet(x => x.CombatSettings).Returns(Mock.Of<ICharacterCombatSettings>(x =>
			x.PreferredMeleeMode == CombatStrategyMode.FullSkirmish));
	}

	[TestMethod]
	public void EngageCommand_ChecksEngageStaminaRatherThanChargeStamina()
	{
		using var f = new ApproachFixture();
		f.Actor.Setup(x => x.CanSpendStamina(It.IsAny<double>())).Returns((double cost) => cost <= 5.0);
		var command = typeof(CombatModule).GetMethod("Engage", BindingFlags.Static | BindingFlags.NonPublic)!;
		command.Invoke(null, [f.Actor.Object, "engage"]);

		f.Actor.Verify(x => x.TakeOrQueueCombatAction(It.IsAny<ISelectedCombatAction>()), Times.Once);
		f.Actor.Verify(x => x.CanSpendStamina(5.0), Times.Once);
		f.Actor.Verify(x => x.CanSpendStamina(15.0), Times.Never);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void Approach_SkirmisherKeepsRange_UsesFailureMessage(bool charge)
	{
		using var f = new ApproachFixture();
		ConfigureSkirmishSpeeds(f, 2000.0);
		var moveType = charge ? BuiltInCombatMoveType.ChargeToMelee : BuiltInCombatMoveType.MoveToMelee;
		f.Messages.Setup(x => x.GetFailMessageFor(f.Actor.Object, f.Target.Object, null!, null!, moveType,
			Outcome.MajorFail, null!)).Returns("@ fall|falls short of $1.");

		var move = f.Queue(charge);
		var result = move.ResolveMove(new SkirmishResponseMove { Assailant = f.Target.Object });

		Assert.IsFalse(result.MoveWasSuccessful);
		Assert.IsFalse(f.Actor.Object.MeleeRange);
		Assert.IsFalse(f.Target.Object.MeleeRange);
		Assert.AreEqual(charge ? Difficulty.Hard : Difficulty.Normal, result.RecoveryDifficulty);
		Assert.AreEqual(charge ? 1.5 : 0.2, move.BaseDelay);
		Assert.IsEmpty(f.Openings);
		f.Messages.Verify(x => x.GetFailMessageFor(f.Actor.Object, f.Target.Object, null!, null!, moveType,
			Outcome.MajorFail, null!), Times.Once);
		f.Messages.Verify(x => x.GetMessageFor(f.Actor.Object, f.Target.Object, null!, null!, moveType,
			Outcome.MajorFail, null!), Times.Never);
	}

	[TestMethod]
	public void Charge_PursuitCatchesSkirmisherThatOutpacesEngage_GrantsOneStrikeAgainstThatTarget()
	{
		using var f = new ApproachFixture();
		ConfigureSkirmishSpeeds(f, 1350.0);
		f.Messages.Setup(x => x.GetFailMessageFor(f.Actor.Object, f.Target.Object, null!, null!,
			BuiltInCombatMoveType.MoveToMelee, Outcome.MajorFail, null!)).Returns("@ fall|falls short of $1.");
		var response = new SkirmishResponseMove { Assailant = f.Target.Object };

		Assert.IsFalse(f.Queue().ResolveMove(response).MoveWasSuccessful);
		Assert.IsEmpty(f.Openings);
		Assert.IsTrue(f.Queue(true).ResolveMove(response).MoveWasSuccessful);

		Assert.AreEqual(1, f.Openings.Count);
		Assert.AreEqual(0.0, ChargeOpening.Consume(f.Actor.Object, f.Other.Object));
		Assert.AreEqual(6.0, ChargeOpening.Consume(f.Actor.Object, f.Target.Object));
		Assert.AreEqual(0.0, ChargeOpening.Consume(f.Actor.Object, f.Target.Object));
		Assert.AreEqual(0.0, f.Actor.Object.OffensiveAdvantage);
	}

	[TestMethod]
	public void NaturalStrike_AfterCharge_AddsSixToFirstAttackCheckEvenOnMiss()
	{
		using var f = new ApproachFixture();
		f.Combat.SetupGet(x => x.Friendly).Returns(true);
		var check = new Mock<ICheck>();
		var canContinue = true;
		check.Setup(x => x.CheckAgainstAllDifficulties(f.Actor.Object, Difficulty.Normal, It.IsAny<ITraitDefinition>(),
			f.Target.Object, It.IsAny<double>(), TraitUseType.Practical, It.IsAny<(string, object)[]>())).Returns(() =>
		{
			canContinue = false;
			return new Dictionary<Difficulty, CheckOutcome>
			{
				[Difficulty.Normal] = CheckOutcome.SimpleOutcome(CheckType.NaturalWeaponAttack, Outcome.Fail)
			};
		});
		f.World.Setup(x => x.GetCheck(CheckType.NaturalWeaponAttack)).Returns(check.Object);
		var profile = new SimpleDamageProfile { BaseAttackerDifficulty = Difficulty.Normal };
		var attack = Mock.Of<INaturalAttack>(x => x.Attack == Mock.Of<IWeaponAttack>(y => y.Profile == profile));
		var defense = new HelplessDefenseMove { Assailant = f.Target.Object };
		Assert.IsTrue(f.Queue(true).ResolveMove(null!).MoveWasSuccessful);

		for (var attempt = 0; attempt < 2; attempt++)
		{
			canContinue = true;
			var move = new NaturalAttackMove(f.Actor.Object, attack, f.Target.Object, () => canContinue);
			Assert.AreEqual(Outcome.Fail, move.ResolveMove(defense).AttackerOutcome);
		}

		CollectionAssert.AreEqual(new[] { 6.0, 0.0 }, check.Invocations.Select(x => (double)x.Arguments[4]!).ToArray());
	}

	[TestMethod]
	public void Charge_BracedStrikeWoundsCharger_StopsBeforeContactAndAddsRecovery()
	{
		using var f = new ApproachFixture();
		f.Target.Setup(x => x.ColocatedWith(f.Actor.Object)).Returns(true);
		var wound = Mock.Of<IWound>(x => x.Parent == f.Actor.Object.Body);
		var response = new Mock<ReceiveChargeMove>(f.Target.Object, Mock.Of<IMeleeWeapon>(), Mock.Of<IWeaponAttack>(), f.Actor.Object);
		response.SetupGet(x => x.PrimaryTarget).Returns(f.Actor.Object);
		response.Setup(x => x.ResolveMove(It.IsAny<ICombatMove>())).Returns(new CombatMoveResult { WoundsCaused = [wound] });
		var move = f.Queue(true);

		var result = move.ResolveMove(response.Object);

		Assert.IsFalse(result.MoveWasSuccessful);
		Assert.IsFalse(f.Actor.Object.MeleeRange);
		Assert.IsFalse(f.Target.Object.MeleeRange);
		Assert.AreEqual(Difficulty.Hard, result.RecoveryDifficulty);
		Assert.AreEqual(1.5, move.BaseDelay);
		Assert.IsEmpty(f.Openings);
		response.Verify(x => x.ResolveMove(It.IsAny<ICombatMove>()), Times.Once);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void Charge_MountOrVehicleCatchesSkirmisher_AppliesOnlyImpactAdvantage(bool inVehicle)
	{
		using var f = new ApproachFixture();
		var attackType = inVehicle ? CheckType.VehicleChargeCheck : CheckType.MountedChargeCheck;
		if (inVehicle)
		{
			var vehicle = new Mock<IVehicle>();
			vehicle.SetupGet(x => x.Id).Returns(1L);
			vehicle.SetupGet(x => x.Controller).Returns(f.Actor.Object);
			vehicle.SetupGet(x => x.ExteriorItem).Returns(Mock.Of<IGameItem>());
			vehicle.Setup(x => x.IsOccupant(f.Actor.Object)).Returns(true);
			f.World.SetupGet(x => x.Vehicles).Returns(new All<IVehicle> { vehicle.Object });
		}
		else
		{
			var mount = new Mock<ICharacter>();
			mount.SetupGet(x => x.State).Returns(CharacterState.Awake);
			mount.Setup(x => x.IsPrimaryRider(f.Actor.Object)).Returns(true);
			mount.Setup(x => x.CanMove(CanMoveFlags.IgnoreCancellableActionBlockers)).Returns(CanMoveResponse.True);
			f.Actor.SetupGet(x => x.RidingMount).Returns(mount.Object);
		}

		f.Actor.SetupProperty(x => x.OffensiveAdvantage);
		f.Target.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		foreach (var (actor, opponent, type, outcome) in new[]
			         {
				         (f.Actor.Object, f.Target.Object, attackType, Outcome.MinorPass),
				         (f.Target.Object, f.Actor.Object, CheckType.OpposeMountedChargeCheck, Outcome.MinorFail)
			         })
		{
			var check = new Mock<ICheck>();
			check.SetupGet(x => x.Type).Returns(type);
			check.Setup(x => x.Check(actor, Difficulty.Normal, (ITraitDefinition)null!, opponent, It.IsAny<double>(),
				TraitUseType.Practical, It.IsAny<(string, object)[]>())).Returns(CheckOutcome.SimpleOutcome(type, outcome));
			f.World.Setup(x => x.GetCheck(type)).Returns(check.Object);
		}

		var move = f.Queue(true);
		var result = move.ResolveMove(new SkirmishResponseMove { Assailant = f.Target.Object });

		Assert.IsTrue(result.MoveWasSuccessful);
		Assert.IsTrue(f.Actor.Object.MeleeRange);
		var degree = Math.Max(1, (int)new OpposedOutcome(Outcome.MinorPass, Outcome.MinorFail).Degree);
		Assert.AreEqual(2.0 + degree + 0.125, f.Actor.Object.OffensiveAdvantage, 0.0001);
		Assert.IsEmpty(f.Openings);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void QueuedApproach_TargetLeavesBeforeResolution_ExplainsOnceAndKeepsCurrentTarget(bool charge)
	{
		using var f = new ApproachFixture();
		f.Actor.Object.CombatTarget = f.Other.Object;
		var move = f.Queue(charge);
		Assert.AreSame(f.Target.Object, move.CharacterTargets.Single());
		Assert.IsTrue(move.CanResolveInCombat(f.Combat.Object));
		f.Target.Object.Combat = null!;

		Assert.IsFalse(move.CanResolveInCombat(f.Combat.Object));
		var result = move.ResolveMove(null!);
		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		Assert.IsFalse(move.UsesStaminaWithResult(result));
		Assert.IsFalse(f.Actor.Object.MeleeRange);
		Assert.AreSame(f.Other.Object, f.Actor.Object.CombatTarget);
		f.Output.Verify(x => x.Send(MeleeApproachSelection.TargetLost, true, false), Times.Once);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void Approach_UnsupportedReply_LeavesSpacingAndStaminaIntact(bool charge)
	{
		using var f = new ApproachFixture();
		var move = f.Queue(charge);
		var unrelated = new Mock<ICombatMove>();
		unrelated.SetupGet(x => x.Assailant).Returns(f.Target.Object);

		var result = move.ResolveMove(unrelated.Object);
		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		Assert.IsFalse(move.UsesStaminaWithResult(result));
		Assert.IsFalse(f.Actor.Object.MeleeRange);
		Assert.IsFalse(f.Target.Object.MeleeRange);
		f.Output.Verify(x => x.Send(It.IsAny<string>(), true, false), Times.Once);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void Approach_MessageProgMovesOpponent_CancelsBeforeApplyingMelee(bool charge)
	{
		using var f = new ApproachFixture();
		var move = f.Queue(charge);
		f.Messages.Setup(x => x.GetMessageFor(f.Actor.Object, f.Target.Object, null!, null!, It.IsAny<BuiltInCombatMoveType>(),
			It.IsAny<Outcome>(), null!)).Callback(() => f.Target.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>()))
			.Returns("@ close|closes to melee with $1.");

		var result = move.ResolveMove(null!);
		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		Assert.IsFalse(move.UsesStaminaWithResult(result));
		Assert.IsFalse(f.Actor.Object.MeleeRange);
		Assert.IsFalse(f.Target.Object.MeleeRange);
		f.Output.Verify(x => x.Send(MeleeApproachSelection.TargetLost, true, false), Times.Once);
	}

	[TestMethod]
	public void Engage_ActorStartsMovingDuringMessageSelection_RefusesBeforeContact()
	{
		using var f = new ApproachFixture();
		var move = f.Queue();
		f.Messages.Setup(x => x.GetMessageFor(f.Actor.Object, f.Target.Object, null!, null!, BuiltInCombatMoveType.MoveToMelee,
			It.IsAny<Outcome>(), null!)).Callback(() => f.Actor.SetupGet(x => x.Movement).Returns(Mock.Of<IMovement>()))
			.Returns("@ close|closes to melee with $1.");

		var result = move.ResolveMove(null!);
		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		Assert.IsFalse(move.UsesStaminaWithResult(result));
		Assert.IsFalse(f.Actor.Object.MeleeRange);
		Assert.IsFalse(f.Target.Object.MeleeRange);
		f.Output.Verify(x => x.Send("You must stop moving before you can close to melee.", true, false), Times.Once);
	}

	[TestMethod]
	public void Engage_OpponentLeavesDuringAttackerRangeChange_ClearsTheIncompleteApproach()
	{
		using var f = new ApproachFixture();
		f.Actor.Object.CombatTarget = f.Other.Object;
		var move = f.Queue();
		bool attackerRange = false;
		f.Actor.SetupGet(x => x.MeleeRange).Returns(() => attackerRange);
		f.Actor.SetupSet(x => x.MeleeRange = It.IsAny<bool>()).Callback((bool inMelee) =>
		{
			attackerRange = inMelee;
			if (inMelee) f.Target.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		});

		var result = move.ResolveMove(null!);
		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		Assert.IsFalse(move.UsesStaminaWithResult(result));
		Assert.IsFalse(attackerRange);
		Assert.AreSame(f.Other.Object, f.Actor.Object.CombatTarget);
		f.Target.VerifySet(x => x.MeleeRange = true, Times.Never);
		f.Output.Verify(x => x.Send(MeleeApproachSelection.TargetLost, true, false), Times.Once);
	}

	[TestMethod]
	[DataRow(false, 30.0, true)]
	[DataRow(true, 30.0, true)]
	[DataRow(false, 25.0, false)]
	[DataRow(true, 25.0, false)]
	public void SkirmishStrategy_SelectsTheReadyWeaponOnlyWhenItCanAlsoAffordTheShot(bool charge,
		double availableStamina, bool canFire)
	{
		using var f = new ApproachFixture();
		f.World.Setup(x => x.GetStaticDouble("SkirmishResponseStaminaCost")).Returns(25.0);
		var race = new Mock<IRace>();
		race.SetupGet(x => x.CombatSettings).Returns(new RacialCombatSettings { CanDefend = true });
		f.Target.SetupGet(x => x.Race).Returns(race.Object);
		f.Target.Setup(x => x.CombinedEffectsOfType<IEffect>()).Returns([]);
		f.Target.Setup(x => x.CanSpendStamina(It.IsAny<double>())).Returns((double cost) => cost <= availableStamina);
		var item = new Mock<IGameItem>();
		var weapon = new Mock<IRangedWeapon>();
		weapon.SetupGet(x => x.Parent).Returns(item.Object);
		weapon.SetupGet(x => x.ReadyToFire).Returns(true);
		weapon.SetupGet(x => x.WeaponType).Returns(Mock.Of<IRangedWeaponType>(type => type.StaminaToFire == 5.0));
		item.Setup(x => x.GetItemType<IRangedWeapon>()).Returns(weapon.Object);
		Mock.Get(f.Target.Object.Body).SetupGet(x => x.WieldedItems).Returns([item.Object]);

		var strategy = charge ? MountedSkirmishStrategy.Instance : SkirmishStrategy.Instance;
		var response = strategy.ResponseToMove(f.Queue(charge), f.Target.Object, f.Actor.Object);

		if (canFire)
		{
			Assert.IsInstanceOfType<SkirmishAndFire>(response);
			Assert.AreSame(weapon.Object, ((SkirmishAndFire)response).Weapon);
		}
		else Assert.IsInstanceOfType<SkirmishResponseMove>(response);
	}

	[TestMethod]
	[DataRow(false, false, "")]
	[DataRow(true, false, "")]
	[DataRow(false, false, "weapon")]
	[DataRow(true, false, "sight")]
	[DataRow(false, true, "")]
	[DataRow(true, true, "")]
	[DataRow(false, true, "weapon")]
	[DataRow(true, true, "sight")]
	public void Approach_ReactionFireSettlesTheShotSeparatelyFromMovement(bool charge, bool skirmish, string interruption)
	{
		using var f = new ApproachFixture();
		var moveType = charge ? BuiltInCombatMoveType.ChargeToMelee : BuiltInCombatMoveType.MoveToMelee;
		var reactionType = skirmish ? BuiltInCombatMoveType.SkirmishAndFire : BuiltInCombatMoveType.StandAndFire;
		if (skirmish)
		{
			ConfigureSkirmishSpeeds(f, 2000.0);
			f.World.Setup(x => x.GetStaticDouble("SkirmishResponseStaminaCost")).Returns(25.0);
			f.Messages.Setup(x => x.GetFailMessageFor(f.Actor.Object, f.Target.Object, null!, null!, moveType,
				Outcome.MajorFail, null!)).Returns("@ fall|falls short of $1.");
		}

		var shotCheck = new Mock<ICheck>();
		var miss = CheckOutcome.SimpleOutcome(CheckType.FireCrossbow, Outcome.MajorFail);
		shotCheck.Setup(x => x.MultiDifficultyCheck(f.Target.Object, It.IsAny<Difficulty>(), It.IsAny<Difficulty>(),
			f.Actor.Object, It.IsAny<ITraitDefinition>(), It.IsAny<double>(), It.IsAny<TraitUseType>(),
			It.IsAny<(string, object)[]>())).Returns(Tuple.Create(miss, miss));
		f.World.Setup(x => x.GetCheck(CheckType.FireCrossbow)).Returns(shotCheck.Object);
		f.Room.Setup(x => x.Terrain(f.Target.Object)).Returns(Mock.Of<ITerrain>());
		Mock.Get(f.Actor.Object.Body).SetupGet(x => x.PositionState).Returns(PositionStanding.Instance);
		var visible = true;
		f.Target.Setup(x => x.CanSee(f.Actor.Object, PerceiveIgnoreFlags.IgnoreSpotting)).Returns(() => visible);
		var shooterOutput = new Mock<IOutputHandler>();
		f.Target.SetupGet(x => x.OutputHandler).Returns(shooterOutput.Object);
		var shooterHasOtherTarget = charge && !skirmish && interruption.Length == 0;
		if (shooterHasOtherTarget) f.Target.Object.CombatTarget = f.Other.Object;

		var item = Mock.Of<IGameItem>();
		var weaponType = new Mock<IRangedWeaponType>();
		weaponType.SetupGet(x => x.AccuracyBonusExpression).Returns(new TraitExpression("0", f.World.Object));
		weaponType.SetupGet(x => x.StaminaToFire).Returns(5.0);
		weaponType.SetupGet(x => x.FireCheck).Returns(CheckType.FireCrossbow);
		var weapon = new Mock<IRangedWeapon>();
		weapon.SetupGet(x => x.Parent).Returns(item);
		weapon.SetupGet(x => x.WeaponType).Returns(weaponType.Object);
		weapon.SetupGet(x => x.ReadyToFire).Returns(true);
		weapon.Setup(x => x.CanFire(f.Target.Object, f.Actor.Object)).Returns(true);
		weapon.Setup(x => x.Fire(f.Target.Object, f.Actor.Object, Outcome.MajorFail, Outcome.MajorFail,
			It.IsAny<OpposedOutcome>(), null!, null!, f.Actor.Object))
			.Callback(() => CommandExecutionScope.MarkRangedShotCommitted(f.Target.Object));
		var wielded = true;
		Mock.Get(f.Target.Object.Body).SetupGet(x => x.WieldedItems).Returns(() => wielded ? [item] : []);
		f.Messages.Setup(x => x.GetFailMessageFor(f.Target.Object, f.Actor.Object, item, null!, reactionType,
			Outcome.MajorFail, null!)).Returns(() =>
		{
			wielded = interruption != "weapon";
			visible = interruption != "sight";
			return "@ fire|fires at $1.";
		});

		var reaction = skirmish
			? (RangedWeaponAttackBase)new SkirmishAndFire(f.Target.Object, f.Actor.Object, weapon.Object)
			: new StandAndFireMove(f.Target.Object, f.Actor.Object, weapon.Object);
		var result = f.Queue(charge).ResolveMove(reaction);

		var fired = interruption.Length == 0;
		Assert.AreEqual(!skirmish, result.MoveWasSuccessful);
		Assert.AreEqual(!skirmish, f.Actor.Object.MeleeRange);
		Assert.AreEqual(!skirmish && !shooterHasOtherTarget, f.Target.Object.MeleeRange);
		Assert.AreEqual((skirmish ? 25.0 : 0.0) + (fired ? 5.0 : 0.0), reaction.StaminaCost);
		Assert.AreEqual(skirmish || fired, reaction.UsesStaminaWithResult(result));
		Assert.AreEqual(fired ? Outcome.MajorFail : Outcome.NotTested, reaction.ApproachShotResult!.AttackerOutcome);
		weapon.Verify(x => x.Fire(f.Target.Object, f.Actor.Object, It.IsAny<Outcome>(), It.IsAny<Outcome>(),
			It.IsAny<OpposedOutcome>(), It.IsAny<IBodypart>(), It.IsAny<IEmoteOutput>(), f.Actor.Object),
			fired ? Times.Once() : Times.Never());
		shooterOutput.Verify(x => x.Send("You lose the shot.", true, false), fired ? Times.Never() : Times.Once());
	}

	[TestMethod]
	public void FireAndAdvance_RefusesAStaleSelectionWithoutSubstitutingTheCurrentCombatTarget()
	{
		using var f = new ApproachFixture();
		f.Actor.Object.CombatTarget = f.Other.Object;
		var move = new FireAndAdvanceToMeleeMove(f.Actor.Object, f.Target.Object, Mock.Of<IRangedWeapon>());

		Assert.AreSame(f.Target.Object, move.CharacterTargets.Single());
		Assert.IsFalse(move.CanResolveInCombat(f.Combat.Object));
		Assert.AreSame(CombatMoveResult.Irrelevant, move.ResolveMove(null!));
		Assert.IsFalse(f.Actor.Object.MeleeRange);
	}

	[TestMethod]
	[DataRow(true, false, "")]
	[DataRow(false, true, "")]
	[DataRow(true, false, "weapon")]
	[DataRow(false, false, "target")]
	[DataRow(false, false, "stamina")]
	public void FireAndAdvance_ResolvesApproachAndShotSeparately(bool caught, bool dodged, string interruption)
	{
		using var f = new ApproachFixture();
		ConfigureSkirmishSpeeds(f, caught ? 1000.0 : 2000.0);
		f.World.Setup(x => x.GetStaticDouble("FireAndAdvanceToMeleeStaminaCost")).Returns(20.0);
		f.World.Setup(x => x.GetStaticDouble("SkirmishResponseStaminaCost")).Returns(25.0);
		f.World.Setup(x => x.GetStaticDouble("DodgeRangeMoveStaminaCost")).Returns(3.0);
		f.Actor.Setup(x => x.CanSpendStamina(It.IsAny<double>()))
			.Returns((double cost) => interruption != "stamina" || cost <= 20.0);
		var race = new Mock<IRace>();
		race.SetupGet(x => x.CombatSettings).Returns(new RacialCombatSettings { CanDefend = true });
		f.Target.SetupGet(x => x.Race).Returns(race.Object);
		f.Target.Setup(x => x.CombinedEffectsOfType<IEffect>()).Returns([]);
		f.Actor.Setup(x => x.CanSee(f.Target.Object, PerceiveIgnoreFlags.IgnoreSpotting)).Returns(true);
		f.Room.Setup(x => x.Terrain(f.Actor.Object)).Returns(Mock.Of<ITerrain>());
		Mock.Get(f.Target.Object.Body).SetupGet(x => x.PositionState).Returns(PositionStanding.Instance);
		f.Output.SetupGet(x => x.Perceiver).Returns(f.Actor.Object);
		f.Room.SetupGet(x => x.Characters).Returns([f.Actor.Object]);

		var shotCheck = new Mock<ICheck>();
		var shotOutcome = dodged ? Outcome.Pass : Outcome.MajorFail;
		var roll = CheckOutcome.SimpleOutcome(CheckType.FireCrossbow, shotOutcome);
		shotCheck.Setup(x => x.MultiDifficultyCheck(f.Actor.Object, It.IsAny<Difficulty>(), It.IsAny<Difficulty>(),
			f.Target.Object, It.IsAny<ITraitDefinition>(), It.IsAny<double>(), It.IsAny<TraitUseType>(),
			It.IsAny<(string, object)[]>())).Returns(Tuple.Create(roll, roll));
		f.World.Setup(x => x.GetCheck(CheckType.FireCrossbow)).Returns(shotCheck.Object);
		var dodge = new DodgeRangeMove { Assailant = f.Target.Object };
		f.Target.Setup(x => x.ResponseToMove(It.IsAny<RangedWeaponAttackMove>(), f.Actor.Object)).Returns(dodge);
		if (dodged)
		{
			f.World.SetupGet(x => x.LegalAuthorities).Returns(new All<ILegalAuthority>());
			var dodgeCheck = new Mock<ICheck>();
			dodgeCheck.Setup(x => x.Check(f.Target.Object, It.IsAny<Difficulty>(), f.Actor.Object,
				It.IsAny<IUseTrait>(), It.IsAny<double>(), It.IsAny<TraitUseType>(), It.IsAny<(string, object)[]>()))
				.Returns(CheckOutcome.SimpleOutcome(CheckType.DodgeCheck, Outcome.MajorPass));
			f.World.Setup(x => x.GetCheck(CheckType.DodgeCheck)).Returns(dodgeCheck.Object);
			f.Messages.Setup(x => x.GetMessageFor(f.Target.Object, f.Actor.Object, It.IsAny<IGameItem>(), null!,
				BuiltInCombatMoveType.DodgeRange, Outcome.MajorPass, null!)).Returns("@ dodge|dodges the shot.");
		}

		var item = Mock.Of<IGameItem>();
		var weaponType = new Mock<IRangedWeaponType>();
		weaponType.SetupGet(x => x.AccuracyBonusExpression).Returns(new TraitExpression("0", f.World.Object));
		weaponType.SetupGet(x => x.StaminaToFire).Returns(5.0);
		weaponType.SetupGet(x => x.FireCheck).Returns(CheckType.FireCrossbow);
		var weapon = new Mock<IRangedWeapon>();
		weapon.SetupGet(x => x.Parent).Returns(item);
		weapon.SetupGet(x => x.WeaponType).Returns(weaponType.Object);
		weapon.SetupGet(x => x.ReadyToFire).Returns(true);
		weapon.SetupGet(x => x.FireVerbForEchoes).Returns("fire|fires");
		weapon.Setup(x => x.CanFire(f.Actor.Object, f.Target.Object)).Returns(true);
		weapon.Setup(x => x.Fire(f.Actor.Object, It.IsAny<IPerceiver>(), It.IsAny<Outcome>(), It.IsAny<Outcome>(),
			It.IsAny<OpposedOutcome>(), It.IsAny<IBodypart>(), It.IsAny<IEmoteOutput>(), f.Target.Object))
			.Callback(() => CommandExecutionScope.MarkRangedShotCommitted(f.Actor.Object));
		var wielded = true;
		Mock.Get(f.Actor.Object.Body).SetupGet(x => x.WieldedItems).Returns(() => wielded ? [item] : []);
		string ApproachMessage()
		{
			wielded = interruption != "weapon";
			if (interruption == "target") f.Target.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
			return caught ? "@ {0} $2 and close|closes with $1." : "@ {0} $2 but fall|falls short of $1.";
		}
		f.Messages.Setup(x => x.GetMessageFor(f.Actor.Object, f.Target.Object, item, null!,
			BuiltInCombatMoveType.AdvanceAndFire, Outcome.MajorPass, null!)).Returns(ApproachMessage);
		f.Messages.Setup(x => x.GetFailMessageFor(f.Actor.Object, f.Target.Object, item, null!,
			BuiltInCombatMoveType.AdvanceAndFire, Outcome.MajorFail, null!)).Returns(ApproachMessage);

		var move = new FireAndAdvanceToMeleeMove(f.Actor.Object, f.Target.Object, weapon.Object);
		var response = MountedSkirmishStrategy.Instance.ResponseToMove(move, f.Target.Object, f.Actor.Object);
		Assert.IsInstanceOfType<SkirmishResponseMove>(response);
		var result = move.ResolveMove(response);

		var fired = interruption.Length == 0;
		Assert.AreEqual(caught, result.MoveWasSuccessful);
		Assert.AreEqual(caught, f.Actor.Object.MeleeRange);
		Assert.AreEqual(caught, f.Target.Object.MeleeRange);
		Assert.IsTrue(result.DefenderResponseWasUsed);
		Assert.AreEqual(25.0, response.StaminaCost);
		Assert.IsTrue(move.UsesStaminaWithResult(result));
		Assert.AreEqual(fired ? 25.0 : 20.0, move.StaminaCost);
		Assert.AreEqual(fired ? shotOutcome : Outcome.NotTested, move.ShotResult!.AttackerOutcome);
		Assert.AreEqual(dodged ? dodge : null, move.ShotDefence?.Response);
		weapon.Verify(x => x.Fire(f.Actor.Object, It.IsAny<IPerceiver>(), It.IsAny<Outcome>(), It.IsAny<Outcome>(),
			It.IsAny<OpposedOutcome>(), It.IsAny<IBodypart>(), It.IsAny<IEmoteOutput>(), f.Target.Object),
			fired ? Times.Once() : Times.Never());
		f.Output.Verify(x => x.Send("You lose the shot.", true, false), fired ? Times.Never() : Times.Once());
	}

	[TestMethod]
	public void Charge_DismountAfterSelection_CancelsBeforeImpact()
	{
		using var f = new ApproachFixture();
		var mount = new Mock<ICharacter>();
		mount.SetupGet(x => x.State).Returns(CharacterState.Awake);
		mount.Setup(x => x.IsPrimaryRider(f.Actor.Object)).Returns(true);
		f.Actor.SetupProperty(x => x.RidingMount, mount.Object);
		var move = f.Queue(true);
		Assert.IsTrue(move.CanResolveInCombat(f.Combat.Object));
		f.Actor.Object.RidingMount = null!;

		var result = move.ResolveMove(null!);
		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		Assert.IsFalse(move.UsesStaminaWithResult(result));
		Assert.IsFalse(f.Actor.Object.MeleeRange);
		f.Output.Verify(x => x.Send(It.Is<string>(s => s.Contains("mount or vehicle control has changed")), true, false), Times.Once);
	}

	[TestMethod]
	public void Charge_SameVehicleOccupants_EnterPersonalMeleeWithoutVehicleImpact()
	{
		using var f = new ApproachFixture();
		var vehicle = new Mock<IVehicle>();
		vehicle.SetupGet(x => x.Id).Returns(1L);
		vehicle.SetupGet(x => x.Controller).Returns(f.Actor.Object);
		vehicle.SetupGet(x => x.ExteriorItem).Returns(Mock.Of<IGameItem>());
		vehicle.Setup(x => x.IsOccupant(f.Actor.Object)).Returns(true);
		vehicle.Setup(x => x.IsOccupant(f.Target.Object)).Returns(true);
		f.World.SetupGet(x => x.Vehicles).Returns(new All<IVehicle> { vehicle.Object });
		var move = (ChargeToMeleeMove)f.Queue(true);

		Assert.IsNotNull(MountedCombatService.Instance.ResolveContext(f.Actor.Object));
		Assert.IsFalse(move.IsMountedCharge);
		Assert.IsTrue(move.ResolveMove(null!).MoveWasSuccessful);
		Assert.IsTrue(f.Actor.Object.MeleeRange);
		Assert.IsTrue(f.Target.Object.MeleeRange);
		f.World.Verify(x => x.GetCheck(CheckType.VehicleChargeCheck), Times.Never);
		Assert.AreEqual(1, f.Openings.Count);
	}

	[TestMethod]
	public void Charge_OperatorLosesVehicleControlBeforeResolution_CancelsTheQueuedCharge()
	{
		using var f = new ApproachFixture();
		var vehicle = new Mock<IVehicle>();
		vehicle.SetupGet(x => x.Id).Returns(1L);
		ICharacter controller = f.Actor.Object;
		vehicle.SetupGet(x => x.Controller).Returns(() => controller);
		vehicle.SetupGet(x => x.ExteriorItem).Returns(Mock.Of<IGameItem>());
		vehicle.Setup(x => x.IsOccupant(f.Actor.Object)).Returns(true);
		f.World.SetupGet(x => x.Vehicles).Returns(new All<IVehicle> { vehicle.Object });
		var move = (ChargeToMeleeMove)f.Queue(true);
		Assert.IsTrue(move.IsMountedCharge);
		Assert.IsTrue(move.CanResolveInCombat(f.Combat.Object));
		controller = f.Other.Object;

		var result = move.ResolveMove(null!);
		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		Assert.IsFalse(move.UsesStaminaWithResult(result));
		Assert.IsFalse(f.Actor.Object.MeleeRange);
		f.World.Verify(x => x.GetCheck(CheckType.VehicleChargeCheck), Times.Never);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void Approach_SwimmerCannotCrossAnOccupiedHull_WhenTargetBoardsAfterQueue(bool charge)
	{
		using var f = new ApproachFixture();
		f.Room.Setup(x => x.IsSwimmingLayer(RoomLayer.GroundLevel)).Returns(true);
		var profile = new Mock<IVehicleMovementProfilePrototype>();
		profile.SetupGet(x => x.MovementEnvironment).Returns(VehicleMovementEnvironment.SurfaceWater);
		var boat = new Mock<IVehicle>();
		boat.SetupGet(x => x.Id).Returns(1L);
		bool boarded = false;
		boat.SetupGet(x => x.Name).Returns("the practice boat");
		boat.SetupGet(x => x.MovementProfile).Returns(profile.Object);
		boat.SetupGet(x => x.Location).Returns(f.Room.Object);
		boat.Setup(x => x.IsOccupant(f.Target.Object)).Returns(() => boarded);
		f.World.SetupGet(x => x.Vehicles).Returns(new All<IVehicle> { boat.Object });
		var move = f.Queue(charge);
		boarded = true;

		var result = move.ResolveMove(null!);
		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		Assert.IsFalse(move.UsesStaminaWithResult(result));
		Assert.IsFalse(f.Actor.Object.MeleeRange);
		f.Output.Verify(x => x.Send(It.Is<string>(s => s.Contains("board the practice boat")), true, false), Times.Once);
	}

	[TestMethod]
	public void Engage_VehiclePassengerCannotApproachSomeoneOutside()
	{
		using var f = new ApproachFixture();
		var vehicle = new Mock<IVehicle>();
		vehicle.SetupGet(x => x.Id).Returns(1L);
		vehicle.SetupGet(x => x.Controller).Returns(f.Other.Object);
		vehicle.Setup(x => x.IsOccupant(f.Actor.Object)).Returns(true);
		f.World.SetupGet(x => x.Vehicles).Returns(new All<IVehicle> { vehicle.Object });

		var result = f.Queue().ResolveMove(null!);
		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		Assert.IsFalse(f.Actor.Object.MeleeRange);
		f.Output.Verify(x => x.Send("You must control an operational vehicle to close with an opponent outside it.", true, false), Times.Once);
	}
}
