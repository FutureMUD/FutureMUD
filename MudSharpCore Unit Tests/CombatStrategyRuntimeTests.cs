#nullable enable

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
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Health;
using MudSharp.Magic.Powers;
using MudSharp.Movement;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;
using MudSharp.Vehicles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TraitExpression = MudSharp.Body.Traits.TraitExpression;

namespace MudSharp_Unit_Tests;

[TestClass]
public class CombatStrategyRuntimeTests
{
	[TestMethod]
	public void ManualActionConsumption_ReleasesBothCombatSubscriptionsBeforeReturningMove()
	{
		var combat = new Mock<ICombat>();
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Gameworld).Returns(Mock.Of<IFuturemud>());
		actor.SetupGet(x => x.Combat).Returns(combat.Object);
		actor.SetupGet(x => x.State).Returns(CharacterState.Awake);
		var action = SelectedCombatAction.GetEffectGetItem(actor.Object, Mock.Of<IGameItem>(), null);
		actor.Setup(x => x.EffectsOfType<SelectedCombatAction>(It.IsAny<Predicate<SelectedCombatAction>>())).Returns([action]);
		actor.Setup(x => x.RemoveEffect(action, It.IsAny<bool>())).Callback<IEffect, bool>((effect, cleanup) =>
		{
			if (cleanup) effect.RemovalEffect();
		});
		var move = typeof(StrategyBase).GetMethod("HandleObligatoryCombatMoves", BindingFlags.Instance | BindingFlags.NonPublic)!
			.Invoke(CombatStrategyFactory.GetStrategy(CombatStrategyMode.StandardMelee), [actor.Object]);
		Assert.IsInstanceOfType(move, typeof(RetrieveItemMove));
		combat.VerifyRemove(x => x.CombatEnds -= It.IsAny<EventHandler>(), Times.Once);
		combat.VerifyRemove(x => x.CombatMerged -= It.IsAny<CombatMergeDelegate>(), Times.Once);
	}

	private static string GetCoreSourcePath(params string[] segments)
	{
		return Path.GetFullPath(Path.Combine(
			new[]
			{
				AppContext.BaseDirectory,
				"..",
				"..",
				"..",
				"..",
				"MudSharpCore"
			}.Concat(segments).ToArray()));
	}

	private static Mock<IFuturemud> CreateGameworld()
	{
		Mock<IFuturemud> gameworld = new();
		gameworld.Setup(x => x.GetStaticDouble("DodgeMoveStaminaCost")).Returns(10.0);
		gameworld.Setup(x => x.GetStaticDouble("DodgeRangeMoveStaminaCost")).Returns(1.0);
		gameworld.Setup(x => x.GetStaticDouble("StartClinchMoveStaminaCost")).Returns(1.0);
		gameworld.SetupGet(x => x.ManualCombatCommands).Returns(new All<IManualCombatCommand>());

		Mock<ICheck> check = new();
		check.Setup(x => x.TargetNumber(
				It.IsAny<IPerceivableHaveTraits>(),
				It.IsAny<Difficulty>(),
				It.IsAny<ITraitDefinition>(),
				It.IsAny<IPerceivable>(),
				It.IsAny<double>(),
				It.IsAny<(string Parameter, object value)[]>()))
			.Returns(50.0);
		gameworld.Setup(x => x.GetCheck(It.IsAny<CheckType>())).Returns(check.Object);

		typeof(CombatBase)
			.GetProperty("GraceMoveStaminaCost", BindingFlags.Static | BindingFlags.NonPublic)!
			.SetValue(null, new TraitExpression("1", gameworld.Object));
		typeof(CombatBase)
			.GetProperty("PowerMoveStaminaCost", BindingFlags.Static | BindingFlags.NonPublic)!
			.SetValue(null, new TraitExpression("1", gameworld.Object));
		typeof(StandardCheck)
			.GetField("_bonusesPerDifficultyLevel", BindingFlags.Static | BindingFlags.NonPublic)!
			.SetValue(null, 10);

		return gameworld;
	}

	private static Mock<ICharacter> CreateDefendingCharacter(IFuturemud gameworld, bool canDefend = true)
	{
		Mock<IBody> body = new();
		body.SetupGet(x => x.WieldedItems).Returns(Array.Empty<IGameItem>());

		Mock<IRace> race = new();
		race.SetupGet(x => x.CombatSettings).Returns(new RacialCombatSettings
		{
			CanAttack = true,
			CanDefend = canDefend,
			CanUseWeapons = true
		});

		Mock<ICharacterCombatSettings> combatSettings = new();

		Mock<ICharacter> character = new();
		character.SetupGet(x => x.Gameworld).Returns(gameworld);
		character.SetupGet(x => x.Race).Returns(race.Object);
		character.SetupGet(x => x.Body).Returns(body.Object);
		character.SetupProperty(x => x.State, CharacterState.Awake);
		character.SetupProperty(x => x.PositionState, PositionStanding.Instance);
		character.SetupProperty(x => x.PreferredDefenseType, DefenseType.Dodge);
		character.SetupProperty(x => x.RidingMount, null);
		character.SetupProperty(x => x.CombatSettings, combatSettings.Object);
		character.SetupGet(x => x.Encumbrance).Returns(EncumbranceLevel.Unencumbered);
		character.SetupGet(x => x.EncumbrancePercentage).Returns(0.0);
		character.SetupGet(x => x.Effects).Returns(Array.Empty<IEffect>());
		character.Setup(x => x.CombinedEffectsOfType<IEffect>()).Returns(Array.Empty<IEffect>());
		character.Setup(x => x.EffectsOfType<ClinchEffect>(It.IsAny<Predicate<ClinchEffect>>()))
			.Returns(Array.Empty<ClinchEffect>());
		character.Setup(x => x.EffectsOfType<IWardBeatenEffect>(It.IsAny<Predicate<IWardBeatenEffect>>()))
			.Returns(Array.Empty<IWardBeatenEffect>());
		character.Setup(x => x.CanSpendStamina(It.IsAny<double>())).Returns(true);
		return character;
	}

	[TestMethod]
	public void StandardMelee_ResponseToStartClinch_CanDodgeWhenStandingAndHasStamina()
	{
		Mock<IFuturemud> gameworld = CreateGameworld();
		Mock<ICharacter> defender = CreateDefendingCharacter(gameworld.Object);
		Mock<ICharacter> attacker = CreateDefendingCharacter(gameworld.Object);
		StartClinchMove move = new(defender.Object) { Assailant = attacker.Object };

		ICombatMove response = StandardMeleeStrategy.Instance.ResponseToMove(move, defender.Object, attacker.Object);

		Assert.IsInstanceOfType(response, typeof(DodgeMove));
	}

	[TestMethod]
	public void StandardMelee_ResponseToWeaponAttack_CanDefendFalseRemainsHelpless()
	{
		Mock<IFuturemud> gameworld = CreateGameworld();
		Mock<ICharacter> defender = CreateDefendingCharacter(gameworld.Object, false);
		Mock<ICharacter> attacker = CreateDefendingCharacter(gameworld.Object);
		Mock<IWeaponAttackMove> move = new();

		ICombatMove response = StandardMeleeStrategy.Instance.ResponseToMove(move.Object, defender.Object,
			attacker.Object);

		Assert.IsInstanceOfType(response, typeof(HelplessDefenseMove));
	}

	[TestMethod]
	public void StandardMelee_ResponseToBreakClinch_CanDefendFalseRetainsHelplessStrategyResponse()
	{
		Mock<IFuturemud> gameworld = CreateGameworld();
		Mock<ICharacter> defender = CreateDefendingCharacter(gameworld.Object, false);
		Mock<ICharacter> attacker = CreateDefendingCharacter(gameworld.Object);
		BreakClinchMove move = new(attacker.Object, defender.Object);

		ICombatMove response = StandardMeleeStrategy.Instance.ResponseToMove(move, defender.Object, attacker.Object);

		Assert.IsInstanceOfType(response, typeof(HelplessDefenseMove));
	}

	[TestMethod]
	public void Clinch_ResponseToBreakClinch_CanDefendFalseContestsEscape()
	{
		Mock<IFuturemud> gameworld = CreateGameworld();
		Mock<ICharacter> defender = CreateDefendingCharacter(gameworld.Object, false);
		Mock<ICharacter> attacker = CreateDefendingCharacter(gameworld.Object);
		BreakClinchMove move = new(attacker.Object, defender.Object);

		ICombatMove response = ClinchStrategy.Instance.ResponseToMove(move, defender.Object, attacker.Object);

		Assert.IsInstanceOfType(response, typeof(StartClinchMove));
	}

	private static (Mock<ICharacter> Actor, Mock<ICharacter> Target, Mock<ICombat> Combat, Mock<IOutputHandler> Output)
		CreateCloseCombatPair()
	{
		var world = CreateGameworld();
		var actor = CreateDefendingCharacter(world.Object);
		var target = CreateDefendingCharacter(world.Object);
		var combat = new Mock<ICombat>();
		var output = new Mock<IOutputHandler>();
		actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
		actor.SetupProperty(x => x.Combat, combat.Object);
		actor.SetupGet(x => x.CombatTarget).Returns(target.Object);
		actor.SetupGet(x => x.MeleeRange).Returns(true);
		actor.Setup(x => x.ColocatedWith(target.Object)).Returns(true);
		target.SetupProperty(x => x.Combat, combat.Object);
		target.SetupGet(x => x.CombatTarget).Returns(actor.Object);
		combat.SetupGet(x => x.Combatants).Returns([actor.Object, target.Object]);
		return (actor, target, combat, output);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void OpposedStand_OnlyTheManualAttemptExplainsTheBlock(bool manual)
	{
		var (actor, target, _, output) = CreateCloseCombatPair();
		actor.Object.PositionState = PositionKneeling.Instance;
		RepositionMove move = manual
			? new RepositionMove { Assailant = actor.Object, TargetState = PositionStanding.Instance }
			: new StandMove { Assailant = actor.Object };
		target.Setup(x => x.ResponseToMove(move, actor.Object)).Returns(new DodgeMove { Assailant = target.Object });

		var result = move.ResolveMove(null!);

		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		Assert.AreSame(PositionKneeling.Instance, actor.Object.PositionState);
		Assert.IsFalse(move.UsesStaminaWithResult(result));
		output.Verify(x => x.Send(It.Is<string>(text => text.Contains("prevents you from standing")), true, false),
			manual ? Times.Once() : Times.Never());
	}

	[TestMethod]
	public void QueuedStand_ExplainsAStaggerThatStartedBeforeTheTurn()
	{
		var (actor, _, _, output) = CreateCloseCombatPair();
		actor.Object.PositionState = PositionKneeling.Instance;
		var action = SelectedCombatAction.GetEffectReposition(actor.Object, PositionStanding.Instance,
			PositionModifier.None, null!, null!, null!);
		var staggered = new Staggered(actor.Object);
		actor.Setup(x => x.EffectsOfType<IPreventPositionChange>(It.IsAny<Predicate<IPreventPositionChange>>()))
			.Returns([staggered]);

		var move = action.GetMove(actor.Object);
		action.RemovalEffect();
		var result = move.ResolveMove(null!);
		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		Assert.AreSame(PositionKneeling.Instance, actor.Object.PositionState);
		Assert.IsFalse(move.UsesStaminaWithResult(result));
		output.Verify(x => x.Send(staggered.WhyPreventsChange(PositionKneeling.Instance, PositionStanding.Instance), true, false),
			Times.Once);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void ClinchMove_TargetLeavesDuringDefensiveResponse_ReportsOnceAndDoesNotSpendStamina(bool breaking)
	{
		var (actor, target, combat, output) = CreateCloseCombatPair();
		CombatMoveBase move;
		if (breaking)
		{
			var clinch = new ClinchEffect(actor.Object, target.Object);
			actor.Setup(x => x.EffectsOfType<ClinchEffect>(It.IsAny<Predicate<ClinchEffect>>())).Returns([clinch]);
			move = new BreakClinchMove(actor.Object, target.Object) { IsManual = true };
		}
		else
		{
			move = new StartClinchMove(target.Object) { Assailant = actor.Object, IsManual = true };
		}
		target.Setup(x => x.ResponseToMove(move, actor.Object)).Callback(() => target.Object.Combat = null!)
			.Returns(new HelplessDefenseMove { Assailant = target.Object });

		Assert.IsTrue(move.CanResolveInCombat(combat.Object));
		var result = move.ResolveMove(target.Object.ResponseToMove(move, actor.Object));

		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		Assert.IsFalse(move.UsesStaminaWithResult(result));
		output.Verify(x => x.Send(ClinchCombat.TargetLost, true, false), Times.Once);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void ClinchMove_UnsupportedResponseDoesNotUseTheOpening(bool breaking)
	{
		var (actor, target, _, output) = CreateCloseCombatPair();
		actor.SetupProperty(x => x.OffensiveAdvantage, 5.0);
		actor.Setup(x => x.CanMove(CanMoveFlags.IgnoreCancellableActionBlockers)).Returns(CanMoveResponse.True);
		actor.Setup(x => x.EffectsOfType<ClinchCooldown>(It.IsAny<Predicate<ClinchCooldown>>())).Returns([]);
		CombatMoveBase move;
		ICombatMove response;
		if (breaking)
		{
			var clinch = new ClinchEffect(actor.Object, target.Object);
			actor.Setup(x => x.EffectsOfType<ClinchEffect>(It.IsAny<Predicate<ClinchEffect>>())).Returns([clinch]);
			move = new BreakClinchMove(actor.Object, target.Object) { IsManual = true };
			response = new DodgeMove { Assailant = target.Object };
		}
		else
		{
			move = new StartClinchMove(target.Object) { Assailant = actor.Object, IsManual = true };
			response = new StartClinchMove(actor.Object) { Assailant = target.Object };
		}

		var result = move.ResolveMove(response);

		Assert.AreSame(CombatMoveResult.Irrelevant, result);
		Assert.AreEqual(5.0, actor.Object.OffensiveAdvantage);
		Assert.IsFalse(move.UsesStaminaWithResult(result));
		output.Verify(x => x.Send(It.Is<string>(text => text.Contains(breaking ? "break the clinch" : "opening to clinch")), true, false), Times.Once);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void StartClinch_InvalidFallbackAfterBeatenWard_CancelsAndKeepsOneWardCost(bool targetLeaves)
	{
		var (actor, target, _, output) = CreateCloseCombatPair();
		var room = Mock.Of<IRoom>();
		actor.SetupGet(x => x.Location).Returns(room);
		target.SetupGet(x => x.Location).Returns(room);
		var world = Mock.Get(actor.Object.Gameworld);
		world.SetupGet(x => x.CombatMessageManager).Returns(Mock.Of<ICombatMessageManager>());
		actor.Setup(x => x.EffectsOfType<ClinchCooldown>(It.IsAny<Predicate<ClinchCooldown>>())).Returns([]);
		foreach (var (type, outcome) in new[]
		         {
			         (CheckType.StartClinch, Outcome.MajorPass), (CheckType.Ward, Outcome.MajorFail),
			         (CheckType.WardDefense, Outcome.MajorPass)
		         })
		{
			var check = new Mock<ICheck>();
			check.Setup(x => x.CheckAgainstAllDifficulties(It.IsAny<IPerceivableHaveTraits>(), It.IsAny<Difficulty>(),
				It.IsAny<ITraitDefinition>(), It.IsAny<IPerceivable>(), It.IsAny<double>(), It.IsAny<TraitUseType>(),
				It.IsAny<(string, object)[]>())).Returns(Enum.GetValues<Difficulty>()
				.ToDictionary(x => x, _ => CheckOutcome.SimpleOutcome(type, outcome)));
			world.Setup(x => x.GetCheck(type)).Returns(check.Object);
		}
		var move = new StartClinchMove(target.Object) { Assailant = actor.Object, IsManual = true };
		target.Setup(x => x.ResponseToMove(move, actor.Object))
			.Callback(() =>
			{
				if (targetLeaves) target.Object.Combat = null!;
			})
			.Returns(new DodgeMove { Assailant = targetLeaves ? target.Object : actor.Object });

		var ward = new WardDefenseMove { Assailant = target.Object };
		var result = move.ResolveMove(ward);

		Assert.IsFalse(result.MoveWasSuccessful);
		Assert.IsTrue(move.UsesStaminaWithResult(result));
		Assert.AreSame(ward, WardDefenseMove.ResponseForSettlement(ward, result));
		actor.Verify(x => x.AddEffect(It.IsAny<ClinchEffect>()), Times.Never);
		target.Verify(x => x.ResponseToMove(move, actor.Object), Times.Once);
		target.Verify(x => x.RemoveEffect(It.IsAny<WardBeaten>(), true), Times.Once);
		var reason = targetLeaves ? "no longer within reach" : "defence is no longer available";
		output.Verify(x => x.Send(It.Is<string>(text => text.Contains(reason)), true, false), Times.Once);
	}

	[TestMethod]
	public void StandardMelee_ChooseMove_PreferUprightStandsBeforeValidSprawledAttack()
	{
		var scenario = CreateNonUprightNaturalAttackScenario(true, true, true);

		var move = StandardMeleeStrategy.Instance.ChooseMove(scenario.Actor.Object);

		Assert.IsInstanceOfType(move, typeof(StandMove));
	}

	[TestMethod]
	public void StandardMelee_ChooseMove_PreferAttackUsesValidSprawledAttackBeforeStanding()
	{
		var scenario = CreateNonUprightNaturalAttackScenario(false, true, true);

		var move = StandardMeleeStrategy.Instance.ChooseMove(scenario.Actor.Object);

		Assert.IsInstanceOfType(move, typeof(NaturalAttackMove));
	}

	[TestMethod]
	public void StandardMelee_ChooseMove_PreferAttackStandsWhenNoAttackIsValid()
	{
		var scenario = CreateNonUprightNaturalAttackScenario(false, true, false);

		var move = StandardMeleeStrategy.Instance.ChooseMove(scenario.Actor.Object);

		Assert.IsInstanceOfType(move, typeof(StandMove));
	}

	[TestMethod]
	public void StandardMelee_ChooseMove_PreferUprightAttacksWhenStandingIsUnavailable()
	{
		var scenario = CreateNonUprightNaturalAttackScenario(true, false, true);

		var move = StandardMeleeStrategy.Instance.ChooseMove(scenario.Actor.Object);

		Assert.IsInstanceOfType(move, typeof(NaturalAttackMove));
	}

	[TestMethod]
	[DataRow(CombatStrategyMode.Dropper)]
	[DataRow(CombatStrategyMode.Drowner)]
	public void PredatorStrategy_ItemTarget_RetainsStandardExhaustionResponse(CombatStrategyMode mode)
	{
		var attack = CreateWeaponAttack(BuiltInCombatMoveType.UseWeaponAttack, CombatMoveIntentions.None);
		var scenario = CreateSubdueMoveSelectionScenario([attack.Object], 1.0, _ => false);
		var item = new Mock<IGameItem>();
		scenario.Actor.Object.CombatTarget = item.Object;
		scenario.Actor.Setup(x => x.ColocatedWith(item.Object)).Returns(true);
		var expected = StandardMeleeStrategy.Instance.ChooseMove(scenario.Actor.Object);
		// The existing melee item factory is unimplemented. Exercise a supported standard
		// fallback response without treating that separate limitation as a new regression.
		Assert.IsInstanceOfType(expected, typeof(TooExhaustedMove));
		var strategy = mode == CombatStrategyMode.Dropper
			? (ICombatStrategy)DropperStrategy.Instance : DrownerStrategy.Instance;
		var actual = strategy.ChooseMove(scenario.Actor.Object);
		Assert.IsNotNull(actual);
		Assert.AreEqual(expected.GetType(), actual.GetType());
	}

	private static (Mock<ICharacter> Actor, Mock<ICharacter> Target)
		CreateNonUprightNaturalAttackScenario(bool preferUpright, bool canStand, bool hasAttack)
	{
		var gameworld = CreateGameworld();
		gameworld.SetupGet(x => x.Vehicles).Returns(new All<IVehicle>());

		Mock<ICombat> combat = new();
		combat.SetupGet(x => x.Friendly).Returns(false);

		Mock<ICharacterCombatSettings> settings = new();
		settings.SetupGet(x => x.InventoryManagement).Returns(AutomaticInventorySettings.FullyManual);
		settings.SetupGet(x => x.ManualPositionManagement).Returns(false);
		settings.SetupGet(x => x.PreferToStandOverAttacking).Returns(preferUpright);
		settings.SetupGet(x => x.MinimumStaminaToAttack).Returns(0.0);
		settings.SetupGet(x => x.AttackHelpless).Returns(true);
		settings.SetupGet(x => x.AttackCriticallyInjured).Returns(true);
		settings.SetupGet(x => x.AttackDisarmed).Returns(true);
		settings.SetupGet(x => x.WeaponUsePercentage).Returns(0.0);
		settings.SetupGet(x => x.NaturalWeaponPercentage).Returns(1.0);
		settings.SetupGet(x => x.MagicUsePercentage).Returns(0.0);
		settings.SetupGet(x => x.PsychicUsePercentage).Returns(0.0);
		settings.SetupGet(x => x.AuxiliaryPercentage).Returns(0.0);
		settings.SetupGet(x => x.PreferredIntentions).Returns(CombatMoveIntentions.None);

		var weaponAttack = CreateWeaponAttack(
			BuiltInCombatMoveType.NaturalWeaponAttack,
			CombatMoveIntentions.None);
		Mock<INaturalAttack> naturalAttack = new();
		naturalAttack.SetupGet(x => x.Attack).Returns(weaponAttack.Object);

		Mock<IRace> race = new();
		race.SetupGet(x => x.CombatSettings).Returns(new RacialCombatSettings
		{
			CanAttack = true,
			CanDefend = true,
			CanUseWeapons = true
		});
		race.Setup(x => x.UsableNaturalWeaponAttacks(
				It.IsAny<ICharacter>(),
				It.IsAny<IPerceiver>(),
				false,
				It.IsAny<BuiltInCombatMoveType[]>()))
		    .Returns(hasAttack ? new[] { naturalAttack.Object } : Array.Empty<INaturalAttack>());

		Mock<IBody> body = new();
		body.Setup(x => x.EffectsOfType<IPacifismEffect>(It.IsAny<Predicate<IPacifismEffect>>()))
		    .Returns(Array.Empty<IPacifismEffect>());
		body.SetupGet(x => x.WieldedItems).Returns(Array.Empty<IGameItem>());

		Mock<ICharacter> actor = new();
		Mock<ICharacter> target = new();
		actor.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		actor.SetupGet(x => x.Race).Returns(race.Object);
		actor.SetupGet(x => x.Body).Returns(body.Object);
		actor.SetupProperty(x => x.CombatSettings, settings.Object);
		actor.SetupProperty(x => x.Combat, combat.Object);
		actor.SetupProperty(x => x.CombatTarget, target.Object);
		actor.SetupProperty(x => x.PositionState, PositionSprawled.Instance);
		actor.SetupProperty(x => x.State, CharacterState.Awake);
		actor.SetupProperty(x => x.MeleeRange, true);
		actor.SetupGet(x => x.CurrentStamina).Returns(100.0);
		actor.SetupGet(x => x.Effects).Returns(Array.Empty<IEffect>());
		actor.Setup(x => x.CanMovePosition(
				PositionStanding.Instance,
				PositionModifier.None,
				null!,
				false))
		    .Returns(canStand);
		actor.Setup(x => x.CanMove(CanMoveFlags.IgnoreCancellableActionBlockers))
		    .Returns(CanMoveResponse.True);
		actor.Setup(x => x.CanSpendStamina(It.IsAny<double>())).Returns(true);
		SetupEmptyCombatEffects(actor);

		target.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		target.SetupProperty(x => x.PositionState, PositionStanding.Instance);
		combat.SetupGet(x => x.Combatants).Returns(new IPerceiver[] { actor.Object, target.Object });

		return (actor, target);
	}

	[TestMethod]
	public void StandardRange_ResponseToMagicPowerAttack_DelegatesToDodgeDefense()
	{
		Mock<IFuturemud> gameworld = CreateGameworld();
		Mock<ICharacter> defender = CreateDefendingCharacter(gameworld.Object);
		Mock<ICharacter> attacker = CreateDefendingCharacter(gameworld.Object);

		Mock<IDamageProfile> profile = new();
		profile.SetupProperty(x => x.BaseBlockDifficulty, Difficulty.Impossible);
		profile.SetupProperty(x => x.BaseParryDifficulty, Difficulty.Impossible);
		profile.SetupProperty(x => x.BaseDodgeDifficulty, Difficulty.Normal);

		Mock<IWeaponAttack> weaponAttack = new();
		weaponAttack.SetupGet(x => x.Profile).Returns(profile.Object);

		Mock<IMagicAttackPower> power = new();
		power.SetupGet(x => x.WeaponAttack).Returns(weaponAttack.Object);
		power.SetupGet(x => x.ValidDefenseTypes).Returns(new[] { DefenseType.Dodge });

		MagicPowerAttackMove move = new(attacker.Object, defender.Object, power.Object);

		ICombatMove response = StandardRangeStrategy.Instance.ResponseToMove(move, defender.Object, attacker.Object);

		Assert.IsInstanceOfType(response, typeof(DodgeMove));
	}

	[TestMethod]
	public void RangePathFunction_SwimOnly_RejectsAbjectFailureAndAllowsCapableSwimmers()
	{
		Mock<ICharacter> character = new();
		Mock<IFuturemud> gameworld = new();
		Mock<ICheck> swimCheck = new();
		Mock<IExit> exitData = new();
		Mock<IRoomExit> exit = new();

		character.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		gameworld.Setup(x => x.GetCheck(CheckType.SwimStayAfloatCheck)).Returns(swimCheck.Object);
		exit.SetupGet(x => x.Exit).Returns(exitData.Object);
		exit.Setup(x => x.MovementTransition(character.Object))
			.Returns((RoomMovementTransition.SwimOnly, RoomLayer.GroundLevel));
		Func<IRoomExit, bool> predicate = StandardRangeStrategy.Instance.GetPathFunction(character.Object);

		swimCheck.Setup(x => x.WouldBeAbjectFailure(character.Object, null)).Returns(true);
		Assert.IsFalse(predicate(exit.Object));

		swimCheck.Setup(x => x.WouldBeAbjectFailure(character.Object, null)).Returns(false);
		Assert.IsTrue(predicate(exit.Object));
	}

	[TestMethod]
	public void RangePathFunction_FlyOnly_RequiresFlightCapability()
	{
		Mock<ICharacter> character = new();
		Mock<IExit> exitData = new();
		Mock<IRoomExit> exit = new();

		character.SetupProperty(x => x.PositionState, PositionStanding.Instance);
		exit.SetupGet(x => x.Exit).Returns(exitData.Object);
		exit.Setup(x => x.MovementTransition(character.Object))
			.Returns((RoomMovementTransition.FlyOnly, RoomLayer.InAir));
		Func<IRoomExit, bool> predicate = StandardRangeStrategy.Instance.GetPathFunction(character.Object);

		character.Setup(x => x.CanFly()).Returns((false, "cannot fly"));
		Assert.IsFalse(predicate(exit.Object));

		character.Setup(x => x.CanFly()).Returns((true, string.Empty));
		Assert.IsTrue(predicate(exit.Object));

		character.Object.PositionState = PositionFlying.Instance;
		character.Setup(x => x.CanFly()).Returns((false, "already airborne"));
		Assert.IsTrue(predicate(exit.Object));
	}

	[TestMethod]
	public void CombatStrategyModeExtensions_Swooper_IsValidMeleeAndRangedMode()
	{
		Assert.IsTrue(CombatStrategyMode.Swooper.IsMeleeStrategy());
		Assert.IsTrue(CombatStrategyMode.Swooper.IsRangedStrategy());
		Assert.IsTrue(CombatStrategyMode.Swooper.IsRangedStartDesiringStrategy());
		Assert.IsFalse(CombatStrategyMode.Swooper.IsMeleeDesiredStrategy());
	}

	[TestMethod]
	public void CombatStrategyModeExtensions_NewPredatorModes_AreClassifiedForMeleeSelection()
	{

		Assert.IsTrue(CombatStrategyMode.Drowner.IsMeleeStrategy());
		Assert.IsTrue(CombatStrategyMode.Dropper.IsMeleeStrategy());
		Assert.IsTrue(CombatStrategyMode.Dropper.IsRangedStrategy());
		Assert.IsTrue(CombatStrategyMode.Drowner.IsRangedStrategy());
		Assert.IsTrue(CombatStrategyMode.PhysicalAvoider.IsMeleeStrategy());
		Assert.IsTrue(CombatStrategyMode.Subdue.IsMeleeStrategy());
		Assert.IsTrue(CombatStrategyMode.PhysicalAvoider.IsRangedStrategy());
		Assert.IsTrue(CombatStrategyMode.Drowner.IsMeleeDesiredStrategy());
		Assert.IsTrue(CombatStrategyMode.Dropper.IsMeleeDesiredStrategy());
		Assert.IsTrue(CombatStrategyMode.Subdue.IsMeleeDesiredStrategy());
		Assert.IsFalse(CombatStrategyMode.Subdue.IsRangedStrategy());
		Assert.IsTrue(CombatStrategyMode.PhysicalAvoider.IsRangedStartDesiringStrategy());
		Assert.IsInstanceOfType(CombatStrategyFactory.GetStrategy(CombatStrategyMode.Subdue), typeof(SubdueStrategy));
	}

	[TestMethod]
	public void CombatStrategyModeExtensions_MountedModes_AreClassifiedAndCreated()
	{
		Assert.IsTrue(CombatStrategyMode.MountedCharge.IsMeleeStrategy());
		Assert.IsTrue(CombatStrategyMode.MountedCharge.IsMeleeDesiredStrategy());
		Assert.IsTrue(CombatStrategyMode.MountedSkirmish.IsRangedStrategy());
		Assert.IsTrue(CombatStrategyMode.MountedSkirmish.IsRangedStartDesiringStrategy());
		Assert.IsTrue(CombatStrategyMode.MountedHitAndRun.IsRangedStrategy());
		Assert.IsInstanceOfType(CombatStrategyFactory.GetStrategy(CombatStrategyMode.MountedCharge),
			typeof(MountedChargeStrategy));
		Assert.IsInstanceOfType(CombatStrategyFactory.GetStrategy(CombatStrategyMode.MountedSkirmish),
			typeof(MountedSkirmishStrategy));
		Assert.IsInstanceOfType(CombatStrategyFactory.GetStrategy(CombatStrategyMode.MountedHitAndRun),
			typeof(MountedHitAndRunStrategy));
	}

	[TestMethod]
	public void MountedChargeStrategy_PrimaryRiderAtRange_ChargesWithAnimalMount()
	{
		var gameworld = CreateGameworld();
		gameworld.Setup(x => x.GetStaticDouble("ChargeToMeleeStaminaCost")).Returns(10.0);

		var location = new Mock<IRoom>();
		var target = new Mock<ICharacter>();
		var mount = new Mock<ICharacter>();
		var settings = new Mock<ICharacterCombatSettings>();
		var rider = new Mock<ICharacter>();

		settings.SetupGet(x => x.MovementManagement).Returns(AutomaticMovementSettings.FullyAutomatic);
		rider.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		rider.SetupGet(x => x.RidingMount).Returns(mount.Object);
		rider.SetupGet(x => x.CombatTarget).Returns(target.Object);
		rider.SetupGet(x => x.MeleeRange).Returns(false);
		rider.SetupGet(x => x.Location).Returns(location.Object);
		rider.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		rider.SetupGet(x => x.CombatSettings).Returns(settings.Object);
		rider.Setup(x => x.CanSpendStamina(It.IsAny<double>())).Returns(true);
		target.SetupGet(x => x.Location).Returns(location.Object);
		target.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		mount.Setup(x => x.IsPrimaryRider(rider.Object)).Returns(true);
		mount.SetupGet(x => x.PositionState).Returns(PositionStanding.Instance);
		mount.Setup(x => x.MoveSpeed(null!)).Returns(0.7);
		mount.Setup(x => x.CurrentContextualSize(SizeContext.BeingRiddenAsMount)).Returns(SizeCategory.VeryLarge);

		var method = typeof(MountedChargeStrategy).GetMethod("HandleCombatMovement",
			BindingFlags.Instance | BindingFlags.NonPublic)!;
		var move = method.Invoke(MountedChargeStrategy.Instance, [rider.Object]);

		Assert.IsInstanceOfType(move, typeof(ChargeToMeleeMove));

		rider.Setup(x => x.CanSpendStamina(It.IsAny<double>())).Returns(false);
		move = method.Invoke(MountedChargeStrategy.Instance, [rider.Object]);

		Assert.IsInstanceOfType(move, typeof(TooExhaustedMove));
	}

	[TestMethod]
	public void CheckTypeExtensions_ForcedPositioningChecks_AreCombatPhysicalChecks()
	{
		foreach (var check in new[]
		         {
			         CheckType.PushbackCheck,
			         CheckType.OpposePushbackCheck,
			         CheckType.ForcedMovementCheck,
			         CheckType.OpposeForcedMovementCheck
		         })
		{
			Assert.IsTrue(check.IsPhysicalActivityCheck(), $"{check} should be a physical activity check.");
			Assert.IsTrue(check.IsTargettedHostileCheck(), $"{check} should be targeted and hostile.");
			Assert.IsTrue(check.IsVisionInfluencedCheck(), $"{check} should be vision influenced.");
		}

		Assert.IsTrue(CheckType.PushbackCheck.IsOffensiveCombatAction());
		Assert.IsTrue(CheckType.ForcedMovementCheck.IsOffensiveCombatAction());
		Assert.IsTrue(CheckType.OpposePushbackCheck.IsDefensiveCombatAction());
		Assert.IsTrue(CheckType.OpposeForcedMovementCheck.IsDefensiveCombatAction());
	}

	[TestMethod]
	public void CheckTypeExtensions_MountedChargeChecks_AreHostilePhysicalChecks()
	{
		foreach (var check in new[]
		         {
			         CheckType.MountedChargeCheck,
			         CheckType.AerialMountedChargeCheck,
			         CheckType.AquaticMountedChargeCheck,
			         CheckType.VehicleChargeCheck,
			         CheckType.AquaticVehicleChargeCheck,
			         CheckType.OpposeMountedChargeCheck
		         })
		{
			Assert.IsTrue(check.IsPhysicalActivityCheck(), check.ToString());
			Assert.IsTrue(check.IsTargettedHostileCheck(), check.ToString());
			Assert.IsTrue(check.IsVisionInfluencedCheck(), check.ToString());
		}

		Assert.IsTrue(CheckType.AvoidMountFallCheck.IsPhysicalActivityCheck());
		Assert.IsFalse(CheckType.AvoidMountFallCheck.IsTargettedHostileCheck());
		Assert.IsFalse(CheckType.AvoidMountFallCheck.IsVisionInfluencedCheck());
	}

	[TestMethod]
	public void CombatForcedMovementUtilities_ApplyPushback_ClearsMeleeAndSchedulesScaledDelay()
	{
		Mock<IScheduler> scheduler = new();
		Mock<IFuturemud> gameworld = new();
		gameworld.SetupGet(x => x.Scheduler).Returns(scheduler.Object);
		gameworld.Setup(x => x.GetStaticDouble("PushbackCombatDelayBaseSeconds")).Returns(2.0);
		gameworld.Setup(x => x.GetStaticDouble("PushbackCombatDelayPerDegreeSeconds")).Returns(5.0);

		Mock<IBody> actorBody = new();
		Mock<IBody> targetBody = new();
		Mock<ICharacter> actor = new();
		Mock<ICharacter> target = new();
		actor.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		actor.SetupGet(x => x.Body).Returns(actorBody.Object);
		actor.SetupProperty(x => x.MeleeRange, true);
		actor.SetupProperty(x => x.CombatTarget, target.Object);
		target.SetupGet(x => x.Body).Returns(targetBody.Object);
		target.SetupProperty(x => x.MeleeRange, true);

		CombatForcedMovementUtilities.ApplyPushback(actor.Object, target.Object, 3);

		Assert.IsFalse(actor.Object.MeleeRange);
		Assert.IsFalse(target.Object.MeleeRange);
		target.Verify(x => x.SetRoutePosition(It.IsAny<double?>()), Times.Never,
			"Ordinary-cell pushback must retain its existing non-coordinate behavior.");
		scheduler.Verify(x => x.DelayScheduleType(
			target.Object,
			ScheduleType.Combat,
			It.Is<TimeSpan>(delay => Math.Abs(delay.TotalSeconds - 17.0 * CombatBase.CombatSpeedMultiplier) < 0.001)),
			Times.Once);
	}

	[TestMethod]
	public void CombatForcedMovementUtilities_ApplyPushback_RouteRoomDisplacesAwayAndClampsAtEndpoint()
	{
		var scheduler = new Mock<IScheduler>();
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.Scheduler).Returns(scheduler.Object);
		gameworld.Setup(x => x.GetStaticDouble("PushbackCombatDelayBaseSeconds")).Returns(2.0);
		gameworld.Setup(x => x.GetStaticDouble("PushbackCombatDelayPerDegreeSeconds")).Returns(5.0);
		gameworld.Setup(x => x.GetStaticDouble("RouteCellPushbackMetresPerSuccessDegree")).Returns(5.0);

		var room = new Mock<IRoom>();
		var route = new Mock<IRouteRoomDefinition>();
		route.SetupGet(x => x.Room).Returns(room.Object);
		route.SetupGet(x => x.LengthMetres).Returns(10_000.0);
		route.SetupGet(x => x.DefaultPositionMetres).Returns(0.0);
		route.SetupGet(x => x.MetresPerRoomEquivalent).Returns(100.0);
		route.SetupGet(x => x.Landmarks).Returns([]);
		route.SetupGet(x => x.ExitAnchors).Returns([]);
		room.SetupGet(x => x.RouteDefinition).Returns(route.Object);

		var actorBody = new Mock<IBody>();
		var targetBody = new Mock<IBody>();
		var actor = new Mock<ICharacter>();
		var target = new Mock<ICharacter>();
		double? targetPosition = 9_998.0;
		actor.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		actor.SetupGet(x => x.Body).Returns(actorBody.Object);
		actor.SetupGet(x => x.Location).Returns(room.Object);
		actor.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		actor.SetupGet(x => x.RoutePositionMetres).Returns(9_990.0);
		actor.SetupGet(x => x.SpatialLocation)
			.Returns(new SpatialLocation(room.Object, RoomLayer.GroundLevel, 9_990.0));
		actor.SetupProperty(x => x.MeleeRange, true);
		actor.SetupProperty(x => x.CombatTarget, target.Object);
		target.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		target.SetupGet(x => x.Body).Returns(targetBody.Object);
		target.SetupGet(x => x.Location).Returns(room.Object);
		target.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		target.SetupGet(x => x.RoutePositionMetres).Returns(() => targetPosition);
		target.SetupGet(x => x.SpatialLocation)
			.Returns(() => new SpatialLocation(room.Object, RoomLayer.GroundLevel, targetPosition));
		target.SetupProperty(x => x.MeleeRange, true);
		target.Setup(x => x.SetRoutePosition(It.IsAny<double?>()))
			.Callback<double?>(value => targetPosition = value);

		CombatForcedMovementUtilities.ApplyPushback(actor.Object, target.Object, 3);

		Assert.AreEqual(10_000.0, targetPosition,
			"Three degrees at five metres each should move away from the actor and clamp at the route endpoint.");
		target.Verify(x => x.SetRoutePosition(It.Is<double?>(value => value == 10_000.0)), Times.Once);
		Assert.IsFalse(actor.Object.MeleeRange);
		Assert.IsFalse(target.Object.MeleeRange);
		scheduler.Verify(x => x.DelayScheduleType(
			target.Object,
			ScheduleType.Combat,
			It.Is<TimeSpan>(delay => Math.Abs(delay.TotalSeconds -
				17.0 * CombatBase.CombatSpeedMultiplier) < 0.001)),
			Times.Once);
	}

	[TestMethod]
	public void ForcedMovementMove_Description_UsesValidVerbParticiple()
	{
		Mock<ICharacter> attacker = new();
		Mock<ICharacter> target = new();
		Mock<IForcedMovementAttack> attack = new();

		ForcedMovementMove shove = new(attacker.Object, target.Object, attack.Object, ForcedMovementVerbs.Shove,
			RoomLayer.GroundLevel);
		ForcedMovementMove pull = new(attacker.Object, target.Object, attack.Object, ForcedMovementVerbs.Pull,
			RoomLayer.GroundLevel);

		StringAssert.StartsWith(shove.Description, "Shoving");
		StringAssert.StartsWith(pull.Description, "Pulling");
	}

	[TestMethod]
	public void BoatForcedMovementSources_PreserveOccupancyAndPropagateSuccessDegrees()
	{
		var room = new Mock<IRoom>();
		var terrain = new Mock<ITerrain>();
		room.Setup(x => x.Terrain(It.IsAny<IPerceiver>())).Returns(terrain.Object);
		room.Setup(x => x.IsSwimmingLayer(RoomLayer.GroundLevel)).Returns(true);
		var profile = new Mock<IVehicleMovementProfilePrototype>();
		profile.SetupGet(x => x.MovementEnvironment).Returns(VehicleMovementEnvironment.SurfaceWater);
		var exterior = new Mock<IGameItem>();
		var slot = new Mock<IVehicleOccupantSlotPrototype>();
		slot.SetupGet(x => x.BoatStabilityDifficulty).Returns(Difficulty.Easy);
		var target = new Mock<ICharacter>();
		var actor = new Mock<ICharacter>();
		var occupancy = new Mock<IVehicleOccupancy>();
		occupancy.SetupGet(x => x.Occupant).Returns(target.Object);
		occupancy.SetupGet(x => x.Slot).Returns(slot.Object);
		target.Setup(x => x.SamePhysicalInstance(target.Object)).Returns(true);
		var vehicle = new Mock<IVehicle>();
		vehicle.SetupGet(x => x.MovementProfile).Returns(profile.Object);
		vehicle.SetupGet(x => x.Location).Returns(room.Object);
		vehicle.SetupGet(x => x.ExteriorItem).Returns(exterior.Object);
		vehicle.SetupGet(x => x.Occupancies).Returns([occupancy.Object]);
		vehicle.Setup(x => x.IsOccupant(target.Object)).Returns(true);
		var world = new Mock<IFuturemud>();
		vehicle.SetupGet(x => x.Id).Returns(1);
		world.SetupGet(x => x.Vehicles).Returns(new All<IVehicle> { vehicle.Object });
		target.SetupGet(x => x.Gameworld).Returns(world.Object);
		target.SetupGet(x => x.Location).Returns(room.Object);
		target.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		target.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
		var expression = new Mock<ITraitExpression>();
		expression.SetupGet(x => x.Parameters).Returns(new Dictionary<string, TraitExpressionParameter>());
		expression.SetupGet(x => x.NonTraitParameters).Returns(["variable"]);
		var check = new Mock<ICheck>();
		check.SetupGet(x => x.Type).Returns(CheckType.BoatStabilityCheck);
		check.SetupGet(x => x.TargetNumberExpression).Returns(expression.Object);
		check.Setup(x => x.Check(It.IsAny<IPerceivableHaveTraits>(), It.IsAny<Difficulty>(),
			It.IsAny<IPerceivable>(), It.IsAny<IUseTrait>(), It.IsAny<double>(), It.IsAny<TraitUseType>(),
			It.IsAny<(string Parameter, object value)[]>()))
			.Returns(CheckOutcome.SimpleOutcome(CheckType.BoatStabilityCheck, Outcome.Pass));
		world.Setup(x => x.GetCheck(CheckType.BoatStabilityCheck)).Returns(check.Object);
		var exit = new Mock<IRoomExit>();
		exit.SetupGet(x => x.Origin).Returns(room.Object);
		exit.SetupGet(x => x.Destination).Returns(Mock.Of<IRoom>());
		exit.SetupGet(x => x.Exit).Returns(Mock.Of<IExit>());
		exit.Setup(x => x.WhichLayersExitAppears()).Returns([RoomLayer.GroundLevel]);
		exit.Setup(x => x.MovementTransition(target.Object)).Returns((RoomMovementTransition.GroundToGround, RoomLayer.GroundLevel));
		target.Setup(x => x.CanMove(exit.Object, It.IsAny<CanMoveFlags>())).Returns(CanMoveResponse.True);
		target.Setup(x => x.CanCross(exit.Object)).Returns((true, null!));

		var moved = CombatForcedMovementUtilities.TryForceExitMovement(actor.Object, target.Object, exit.Object,
			ForcedMovementVerbs.Shove, 3, out var reason);
		Assert.IsFalse(moved);
		StringAssert.Contains(reason, "keeps their footing aboard");
		check.Verify(x => x.Check(target.Object, Difficulty.Hard, exterior.Object, null, 0.0,
			TraitUseType.Practical, It.IsAny<(string Parameter, object value)[]>()), Times.Once);
		target.Verify(x => x.Teleport(It.IsAny<IRoom>(), It.IsAny<RoomLayer>(), It.IsAny<bool>(),
			It.IsAny<bool>()), Times.Never);
		vehicle.Verify(x => x.ForceDisembark(target.Object, It.IsAny<bool>()), Times.Never);

		// The attack must pass the opposed success degree into the movement operation.
		var attackSource = File.ReadAllText(GetCoreSourcePath("Combat", "Moves", "ForcedMovementMove.cs"));
		StringAssert.Contains(attackSource, "TryApplyMovement(displacementSuccessDegrees, out var why)");
		StringAssert.Contains(attackSource, "Math.Max(1, (int)opposed.Degree)");
	}

	[TestMethod]
	public void ManualCombatResolver_AuxiliaryAction_ResolvesRaceMoveWithStamina()
	{
		Mock<IFuturemud> gameworld = CreateGameworld();
		Mock<IAuxiliaryCombatAction> action = new();
		Mock<IManualCombatCommand> command = new();
		Mock<IRace> race = new();
		Mock<ICombat> combat = new();
		Mock<ICharacter> actor = new();
		Mock<ICharacter> target = new();

		action.SetupGet(x => x.Id).Returns(42);
		action.SetupGet(x => x.Name).Returns("Bash");
		action.SetupGet(x => x.StaminaCost).Returns(3.0);
		command.SetupGet(x => x.ActionKind).Returns(ManualCombatActionKind.AuxiliaryAction);
		command.SetupGet(x => x.AuxiliaryAction).Returns(action.Object);
		command.Setup(x => x.IsUsableBy(actor.Object, target.Object)).Returns(true);
		race.Setup(x => x.UsableAuxiliaryMoves(actor.Object, target.Object, false))
		    .Returns(new[] { action.Object });
		combat.SetupGet(x => x.Combatants).Returns(new IPerceiver[] { actor.Object, target.Object });
		target.SetupGet(x => x.Combat).Returns(combat.Object);
		target.SetupGet(x => x.CombatTarget).Returns(actor.Object);
		target.SetupGet(x => x.MeleeRange).Returns(true);
		actor.Setup(x => x.ColocatedWith(target.Object)).Returns(true);
		actor.Setup(x => x.CanSee(target.Object)).Returns(true);
		actor.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		actor.SetupGet(x => x.Race).Returns(race.Object);
		actor.SetupProperty(x => x.Combat, combat.Object);
		actor.SetupProperty(x => x.CombatTarget, null);
		actor.SetupGet(x => x.Encumbrance).Returns(EncumbranceLevel.Unencumbered);
		actor.SetupGet(x => x.EncumbrancePercentage).Returns(0.0);
		actor.Setup(x => x.CanSpendStamina(It.IsAny<double>())).Returns(true);

		ManualCombatMoveResolution result =
			ManualCombatCommandResolver.TryResolve(actor.Object, command.Object, target.Object);

		Assert.IsTrue(result.Success, result.Error);
		Assert.IsNotNull(result.Move);
		Assert.AreEqual("AuxiliaryMove", result.Move.GetType().Name);
		Assert.AreSame(target.Object, actor.Object.CombatTarget);
		actor.Verify(x => x.CanSpendStamina(It.Is<double>(value => value > 0.0)), Times.Once);
	}

	[TestMethod]
	public void ManualCombatResolver_AuxiliaryAction_RejectsMissingActionAndCanReturnExhaustedMove()
	{
		Mock<IFuturemud> gameworld = CreateGameworld();
		Mock<IAuxiliaryCombatAction> action = new();
		Mock<IManualCombatCommand> command = new();
		Mock<IRace> race = new();
		Mock<ICombat> combat = new();
		Mock<ICharacter> actor = new();
		Mock<ICharacter> target = new();
		Mock<ICharacter> originalTarget = new();

		action.SetupGet(x => x.Id).Returns(42);
		action.SetupGet(x => x.StaminaCost).Returns(3.0);
		command.SetupGet(x => x.ActionKind).Returns(ManualCombatActionKind.AuxiliaryAction);
		command.SetupGet(x => x.AuxiliaryAction).Returns(action.Object);
		command.Setup(x => x.IsUsableBy(actor.Object, target.Object)).Returns(true);
		combat.SetupGet(x => x.Combatants).Returns(new IPerceiver[] { actor.Object, target.Object });
		target.SetupGet(x => x.Combat).Returns(combat.Object);
		target.SetupGet(x => x.CombatTarget).Returns(actor.Object);
		target.SetupGet(x => x.MeleeRange).Returns(true);
		actor.Setup(x => x.ColocatedWith(target.Object)).Returns(true);
		actor.Setup(x => x.CanSee(target.Object)).Returns(true);
		actor.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		actor.SetupGet(x => x.Race).Returns(race.Object);
		actor.SetupProperty(x => x.Combat, combat.Object);
		actor.SetupProperty(x => x.CombatTarget, originalTarget.Object);
		actor.SetupGet(x => x.Encumbrance).Returns(EncumbranceLevel.Unencumbered);
		actor.SetupGet(x => x.EncumbrancePercentage).Returns(0.0);

		race.Setup(x => x.UsableAuxiliaryMoves(actor.Object, target.Object, false))
		    .Returns(Array.Empty<IAuxiliaryCombatAction>());
		ManualCombatMoveResolution unavailable =
			ManualCombatCommandResolver.TryResolve(actor.Object, command.Object, target.Object);
		Assert.IsFalse(unavailable.Success);
		StringAssert.Contains(unavailable.Error, "cannot use that auxiliary move");
		Assert.AreSame(originalTarget.Object, actor.Object.CombatTarget);

		race.Setup(x => x.UsableAuxiliaryMoves(actor.Object, target.Object, false))
		    .Returns(new[] { action.Object });
		actor.Setup(x => x.CanSpendStamina(It.IsAny<double>())).Returns(false);

		ManualCombatMoveResolution playerAttempt =
			ManualCombatCommandResolver.TryResolve(actor.Object, command.Object, target.Object);
		Assert.IsFalse(playerAttempt.Success);
		StringAssert.Contains(playerAttempt.Error, "too exhausted");
		Assert.AreSame(originalTarget.Object, actor.Object.CombatTarget);

		ManualCombatMoveResolution selectedActionAttempt =
			ManualCombatCommandResolver.TryResolve(actor.Object, command.Object, target.Object, true);
		Assert.IsTrue(selectedActionAttempt.Success, selectedActionAttempt.Error);
		Assert.IsInstanceOfType(selectedActionAttempt.Move, typeof(TooExhaustedMove));
		Assert.AreSame(target.Object, actor.Object.CombatTarget);
	}

	[TestMethod]
	public void SubdueStrategy_ChooseMove_SecondaryTargetStartsClinchForControl()
	{
		var normalAttack = CreateWeaponAttack(BuiltInCombatMoveType.UseWeaponAttack, CombatMoveIntentions.None);
		var scenario = CreateSubdueMoveSelectionScenario(new[] { normalAttack.Object }, 1.0, _ => true);

		ICombatMove? move = SubdueStrategy.Instance.ChooseMove(scenario.Actor.Object);

		Assert.IsInstanceOfType(move, typeof(StartClinchMove));
	}

	[TestMethod]
	public void SubdueStrategy_ChooseMove_FailedControlUsesSubdualWeaponAttack()
	{
		var staggeringAttack = CreateWeaponAttack(BuiltInCombatMoveType.StaggeringBlow, CombatMoveIntentions.None);
		var scenario = CreateSubdueMoveSelectionScenario(new[] { staggeringAttack.Object }, 1000.0, value => value < 100.0);

		ICombatMove? move = SubdueStrategy.Instance.ChooseMove(scenario.Actor.Object);

		Assert.IsInstanceOfType(move, typeof(StaggeringBlowMove));
	}

	[TestMethod]
	public void SubdueStrategy_ChooseMove_FailedControlDoesNotFallBackToOrdinaryMelee()
	{
		var normalAttack = CreateWeaponAttack(BuiltInCombatMoveType.UseWeaponAttack, CombatMoveIntentions.None);
		var scenario = CreateSubdueMoveSelectionScenario(new[] { normalAttack.Object }, 1000.0, value => value < 100.0);

		ICombatMove? move = SubdueStrategy.Instance.ChooseMove(scenario.Actor.Object);

		Assert.IsNull(move);
	}

	private static Mock<IWeaponAttack> CreateWeaponAttack(BuiltInCombatMoveType moveType,
		CombatMoveIntentions intentions)
	{
		Mock<IWeaponAttack> attack = new();
		attack.SetupGet(x => x.Id).Returns((long)moveType);
		attack.SetupGet(x => x.MoveType).Returns(moveType);
		attack.SetupGet(x => x.Intentions).Returns(intentions);
		attack.SetupGet(x => x.StaminaCost).Returns(1.0);
		attack.SetupGet(x => x.Weighting).Returns(1.0);
		attack.SetupGet(x => x.BaseDelay).Returns(1.0);
		attack.SetupGet(x => x.RecoveryDifficultyFailure).Returns(Difficulty.Normal);
		attack.SetupGet(x => x.RecoveryDifficultySuccess).Returns(Difficulty.Easy);
		attack.SetupGet(x => x.ExertionLevel).Returns(ExertionLevel.Normal);
		return attack;
	}

	private static (Mock<ICharacter> Actor, Mock<ICharacter> Target) CreateSubdueMoveSelectionScenario(
		IEnumerable<IWeaponAttack> weaponAttacks,
		double startClinchCost,
		Func<double, bool> canSpendStamina)
	{
		var attackList = weaponAttacks.ToList();
		Mock<IFuturemud> gameworld = CreateGameworld();
		gameworld.Setup(x => x.GetStaticDouble("StartClinchMoveStaminaCost")).Returns(startClinchCost);

		Mock<ICombat> combat = new();
		combat.SetupGet(x => x.Friendly).Returns(false);

		Mock<ICharacterCombatSettings> settings = new();
		settings.SetupGet(x => x.InventoryManagement).Returns(AutomaticInventorySettings.FullyManual);
		settings.SetupGet(x => x.ManualPositionManagement).Returns(true);
		settings.SetupGet(x => x.MinimumStaminaToAttack).Returns(0.0);
		settings.SetupGet(x => x.AttackHelpless).Returns(true);
		settings.SetupGet(x => x.AttackCriticallyInjured).Returns(true);
		settings.SetupGet(x => x.AttackDisarmed).Returns(true);
		settings.SetupGet(x => x.WeaponUsePercentage).Returns(1.0);
		settings.SetupGet(x => x.NaturalWeaponPercentage).Returns(0.0);
		settings.SetupGet(x => x.AuxiliaryPercentage).Returns(0.0);
		settings.SetupGet(x => x.MagicUsePercentage).Returns(0.0);
		settings.SetupGet(x => x.PsychicUsePercentage).Returns(0.0);
		settings.SetupGet(x => x.FallbackToUnarmedIfNoWeapon).Returns(false);
		settings.SetupGet(x => x.RequiredIntentions).Returns(CombatMoveIntentions.None);
		settings.SetupGet(x => x.ForbiddenIntentions).Returns(CombatMoveIntentions.None);
		settings.SetupGet(x => x.PreferredIntentions).Returns(CombatMoveIntentions.None);
		settings.SetupGet(x => x.MeleeAttackOrderPreferences)
		        .Returns(new List<MeleeAttackOrderPreference> { MeleeAttackOrderPreference.Weapon });
		settings.Setup(x => x.ManualCombatCommandWeightMultiplier(It.IsAny<IManualCombatCommand>()))
		        .Returns(1.0);

		Mock<IRace> race = new();
		race.SetupGet(x => x.CombatSettings).Returns(new RacialCombatSettings
		{
			CanAttack = true,
			CanDefend = true,
			CanUseWeapons = true
		});
		race.Setup(x => x.UsableAuxiliaryMoves(It.IsAny<ICharacter>(), It.IsAny<IPerceiver>(), false))
		    .Returns(Array.Empty<IAuxiliaryCombatAction>());
		race.Setup(x => x.UsableNaturalWeaponAttacks(It.IsAny<ICharacter>(), It.IsAny<IPerceiver>(), false,
			      It.IsAny<BuiltInCombatMoveType[]>()))
		    .Returns(Array.Empty<INaturalAttack>());

		Mock<IGameItem> weaponItem = new();
		Mock<IMeleeWeapon> weapon = new();
		Mock<IWeaponType> weaponType = new();
		weaponItem.Setup(x => x.GetItemType<IMeleeWeapon>()).Returns(weapon.Object);
		weaponItem.Setup(x => x.IsItemType<IMeleeWeapon>()).Returns(true);
		weapon.SetupGet(x => x.Parent).Returns(weaponItem.Object);
		weapon.SetupGet(x => x.WeaponType).Returns(weaponType.Object);
		weapon.SetupGet(x => x.Classification).Returns(WeaponClassification.NonLethal);
		weaponType.Setup(x => x.UsableAttacks(
				It.IsAny<IPerceiver>(),
				It.IsAny<IGameItem>(),
				It.IsAny<IPerceiver>(),
				It.IsAny<AttackHandednessOptions>(),
				false,
				It.IsAny<BuiltInCombatMoveType[]>()))
			.Returns((IPerceiver attacker, IGameItem item, IPerceiver attackTarget,
				AttackHandednessOptions handedness, bool ignorePosition, BuiltInCombatMoveType[] types) =>
				attackList.Where(x => types.Contains(x.MoveType)));

		Mock<IBody> actorBody = new();
		actorBody.SetupGet(x => x.WieldedItems).Returns(new[] { weaponItem.Object });
		actorBody.SetupGet(x => x.HeldOrWieldedItems).Returns(new[] { weaponItem.Object });
		actorBody.SetupGet(x => x.Implants).Returns(Array.Empty<IImplant>());
		actorBody.SetupGet(x => x.Prosthetics).Returns(Array.Empty<IProsthetic>());
		actorBody.Setup(x => x.WieldedHandCount(weaponItem.Object)).Returns(1);
		actorBody.Setup(x => x.EffectsOfType<IPacifismEffect>(It.IsAny<Predicate<IPacifismEffect>>()))
		         .Returns(Array.Empty<IPacifismEffect>());

		Mock<IBody> targetBody = new();
		targetBody.SetupGet(x => x.HeldOrWieldedItems).Returns(Array.Empty<IGameItem>());
		targetBody.Setup(x => x.EffectsOfType<ILimbIneffectiveEffect>(It.IsAny<Predicate<ILimbIneffectiveEffect>>()))
		          .Returns(Array.Empty<ILimbIneffectiveEffect>());

		Mock<ICharacter> actor = new();
		Mock<ICharacter> target = new();
		Mock<ICharacter> ally = new();

		actor.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		actor.SetupGet(x => x.Race).Returns(race.Object);
		actor.SetupGet(x => x.Body).Returns(actorBody.Object);
		actor.SetupProperty(x => x.CombatSettings, settings.Object);
		actor.SetupProperty(x => x.State, CharacterState.Awake);
		actor.SetupProperty(x => x.PositionState, PositionStanding.Instance);
		actor.SetupProperty(x => x.CombatTarget, target.Object);
		actor.SetupProperty(x => x.Combat, combat.Object);
		actor.SetupProperty(x => x.MeleeRange, true);
		actor.SetupGet(x => x.CurrentStamina).Returns(100.0);
		actor.SetupGet(x => x.RidingMount).Returns((ICharacter?)null);
		actor.SetupGet(x => x.Encumbrance).Returns(EncumbranceLevel.Unencumbered);
		actor.SetupGet(x => x.EncumbrancePercentage).Returns(0.0);
		actor.SetupGet(x => x.Effects).Returns(Array.Empty<IEffect>());
		actor.Setup(x => x.CombinedEffectsOfType<IEffect>()).Returns(Array.Empty<IEffect>());
		actor.Setup(x => x.CanMove(CanMoveFlags.IgnoreCancellableActionBlockers)).Returns(CanMoveResponse.True);
		actor.Setup(x => x.CanSpendStamina(It.IsAny<double>()))
		     .Returns((double value) => canSpendStamina(value));
		actor.Setup(x => x.ColocatedWith(target.Object)).Returns(true);
		SetupEmptyCombatEffects(actor);

		target.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		target.SetupGet(x => x.Race).Returns(race.Object);
		target.SetupGet(x => x.Body).Returns(targetBody.Object);
		target.SetupProperty(x => x.CombatSettings, settings.Object);
		target.SetupProperty(x => x.State, CharacterState.Awake);
		target.SetupProperty(x => x.PositionState, PositionStanding.Instance);
		target.SetupProperty(x => x.CombatTarget, ally.Object);
		target.SetupProperty(x => x.MeleeRange, true);
		target.SetupGet(x => x.IsHelpless).Returns(false);
		target.SetupGet(x => x.RidingMount).Returns((ICharacter?)null);
		target.Setup(x => x.EffectsOfType<ClinchEffect>(It.IsAny<Predicate<ClinchEffect>>()))
		      .Returns(Array.Empty<ClinchEffect>());

		combat.SetupGet(x => x.Combatants).Returns(new IPerceiver[] { actor.Object, target.Object, ally.Object });
		return (actor, target);
	}

	private static void SetupEmptyCombatEffects(Mock<ICharacter> character)
	{
		character.Setup(x => x.EffectsOfType<SelectedCombatAction>(It.IsAny<Predicate<SelectedCombatAction>>()))
		         .Returns(Array.Empty<SelectedCombatAction>());
		character.Setup(x => x.EffectsOfType<Rescue>(It.IsAny<Predicate<Rescue>>()))
		         .Returns(Array.Empty<Rescue>());
		character.Setup(x => x.EffectsOfType<IGuardCharacterEffect>(It.IsAny<Predicate<IGuardCharacterEffect>>()))
		         .Returns(Array.Empty<IGuardCharacterEffect>());
		character.Setup(x => x.EffectsOfType<ICombatGetItemEffect>(It.IsAny<Predicate<ICombatGetItemEffect>>()))
		         .Returns(Array.Empty<ICombatGetItemEffect>());
		character.Setup(x => x.EffectsOfType<ClinchEffect>(It.IsAny<Predicate<ClinchEffect>>()))
		         .Returns(Array.Empty<ClinchEffect>());
		character.Setup(x => x.EffectsOfType<ClinchCooldown>(It.IsAny<Predicate<ClinchCooldown>>()))
		         .Returns(Array.Empty<ClinchCooldown>());
		character.Setup(x => x.EffectsOfType<IGrappling>(It.IsAny<Predicate<IGrappling>>()))
		         .Returns(Array.Empty<IGrappling>());
		character.Setup(x => x.EffectsOfType<CombatCoupDeGrace>(It.IsAny<Predicate<CombatCoupDeGrace>>()))
		         .Returns(Array.Empty<CombatCoupDeGrace>());
		character.Setup(x => x.EffectsOfType<FixedCombatMoveType>(It.IsAny<Predicate<FixedCombatMoveType>>()))
		         .Returns(Array.Empty<FixedCombatMoveType>());
	}

	[TestMethod]
	public void SubdueStrategy_ShouldGrappleForControl_WhenTargetIsSecondaryDisadvantagedOrInjured()
	{
		Mock<ICharacter> actor = new();
		actor.Setup(x => x.EffectsOfType<IGrappling>(It.IsAny<Predicate<IGrappling>>()))
		     .Returns(Array.Empty<IGrappling>());

		Mock<IBody> body = new();
		body.Setup(x => x.EffectsOfType<ILimbIneffectiveEffect>(It.IsAny<Predicate<ILimbIneffectiveEffect>>()))
		    .Returns(Array.Empty<ILimbIneffectiveEffect>());

		Mock<IHealthStrategy> health = new();
		IEnumerable<IWound> wounds = Array.Empty<IWound>();

		Mock<ICharacter> target = new();
		target.SetupGet(x => x.Body).Returns(body.Object);
		target.SetupGet(x => x.HealthStrategy).Returns(health.Object);
		target.SetupGet(x => x.Wounds).Returns(() => wounds);
		target.SetupGet(x => x.IsHelpless).Returns(false);
		target.SetupProperty(x => x.CombatTarget, actor.Object);
		target.SetupProperty(x => x.State, CharacterState.Awake);
		target.SetupProperty(x => x.PositionState, PositionStanding.Instance);
		target.SetupProperty(x => x.DefensiveAdvantage, 0.0);
		target.SetupProperty(x => x.OffensiveAdvantage, 0.0);
		target.Setup(x => x.EffectsOfType<Staggered>(It.IsAny<Predicate<Staggered>>()))
		      .Returns(Array.Empty<Staggered>());
		health.Setup(x => x.IsCriticallyInjured(target.Object)).Returns(false);

		Assert.IsFalse(SubdueStrategy.ShouldGrappleForControl(actor.Object, target.Object));

		Mock<ICharacter> ally = new();
		target.Object.CombatTarget = ally.Object;
		Assert.IsTrue(SubdueStrategy.ShouldGrappleForControl(actor.Object, target.Object));

		target.Object.CombatTarget = actor.Object;
		target.Object.DefensiveAdvantage = -1.0;
		Assert.IsTrue(SubdueStrategy.ShouldGrappleForControl(actor.Object, target.Object));

		target.Object.DefensiveAdvantage = 0.0;
		Mock<IWound> wound = new();
		wound.SetupGet(x => x.CurrentDamage).Returns(1.0);
		wounds = new[] { wound.Object };
		Assert.IsTrue(SubdueStrategy.ShouldGrappleForControl(actor.Object, target.Object));
	}

}
