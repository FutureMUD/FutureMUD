using MudSharp.Body;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Body.Traits;
using MudSharp.Effects.Concrete;
using MudSharp.Framework.Scheduling;
using MudSharp.Health;
using MudSharp.RPG.Checks;
using MudSharp.Vehicles;

namespace MudSharp.Combat.Moves;

public class TakedownMove : WeaponAttackMove
{
    public TakedownMove(ICharacter owner, INaturalAttack attack, ICharacter target) : base(attack.Attack)
    {
        Assailant = owner;
        NaturalAttack = attack;
        if (target == null && owner.CombatTarget is ICharacter ct)
        {
            _characterTargets.Add(ct);
        }
        else if (target != null)
        {
            _characterTargets.Add(target);
        }

        CharacterTarget = _characterTargets.Single();
        TargetBodypart = target.Body.RandomBodyPartGeometry(Attack.Orientation, Attack.Alignment, Facing.Front, false);
    }

    public ICharacter CharacterTarget { get; set; }

    public Alignment Alignment => Bodypart.Alignment.LeftRightOnly() == Alignment.Left
        ? Attack.Alignment.SwitchLeftRight()
        : Attack.Alignment;

    public INaturalAttack NaturalAttack { get; set; }
    public IBodypart Bodypart => NaturalAttack.Bodypart;

    private bool _calculatedStamina = false;
    private double _staminaCost = 0.0;

    public override double StaminaCost
    {
        get
        {
            if (!_calculatedStamina)
            {
                _staminaCost = MoveStaminaCost(Assailant, Attack);
                _calculatedStamina = true;
            }

            return _staminaCost;
        }
    }

    public static double MoveStaminaCost(ICharacter assailant, IWeaponAttack attack)
    {
        return attack.StaminaCost * CombatBase.PowerMoveStaminaMultiplier(assailant);
    }

    public override double BaseDelay => Attack.BaseDelay;
    public override ExertionLevel AssociatedExertion => Attack.ExertionLevel;
    public override Difficulty RecoveryDifficultyFailure => Attack.RecoveryDifficultyFailure;
    public override Difficulty RecoveryDifficultySuccess => Attack.RecoveryDifficultySuccess;
    public override Difficulty CheckDifficulty => Attack.Profile.BaseAttackerDifficulty;
    public override CheckType Check => CheckType.TakedownCheck;
    public override int Reach => 0; // TODO - natural reach

    public override BuiltInCombatMoveType MoveType => BuiltInCombatMoveType.TakedownMove;

    public override string Description => "Performing a takedown";

	internal static bool FollowsTargetDown(IWeaponAttack attack, Outcome roll) =>
		attack is not ITakedownAttack { StandingFinish: true } || !roll.IsPass();

	internal static void ReleaseThrowingHold(ICharacter attacker, ICharacter target)
	{
		// A retained hold makes the grappler kneel as soon as the opponent falls.
		if (GrappleCombat.GetHold(attacker, target) is { } hold)
		{
			attacker.RemoveEffect(hold, true);
		}
	}

    public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
    {
		using var commandExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterMove(this);
		if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
		defenderMove = MagicDefenseMove.Revalidate(defenderMove, this);
        CheckOutcome attackRoll = Gameworld.GetCheck(Check)
                                  .Check(Assailant, CheckDifficulty, defenderMove.Assailant, null,
                                      Assailant.OffensiveAdvantage);
        Assailant.OffensiveAdvantage = 0;
        if (defenderMove.Assailant is not IHaveWounds defenderHaveWounds)
        {
            throw new ApplicationException(
                $"Defender {defenderMove.Assailant.FrameworkItemType} ID {defenderMove.Assailant.Id:N0} did not have wounds in ResolveMove.");
        }

        if (defenderMove is MagicDefenseMove magicalDefense)
        {
			if (magicalDefense.TryDefend(this, attackRoll, out var magicResult)) return magicResult;
			defenderMove = new HelplessDefenseMove { Assailant = magicalDefense.Assailant };
        }
        DetermineTargetBodypart(defenderMove, attackRoll);

        string attackEmote =
            string.Format(
                      Gameworld.CombatMessageManager.GetMessageFor(Assailant, defenderMove.Assailant, null, Attack,
                          MoveType, attackRoll.Outcome, Bodypart),
                      Bodypart.FullDescription(), TargetBodypart.FullDescription())
                  .Replace("@hand", Bodypart.Alignment.LeftRightOnly().Describe().ToLowerInvariant());
        Assailant.OutputHandler.Handle(new EmoteOutput(new Emote(attackEmote, Assailant, Assailant, CharacterTarget)));

        OpposedOutcome result = new(attackRoll, Outcome.NotTested);
        OpposedOutcomeDegree degree = result.Degree;

        int formulaDegree = (int)degree;
        int quality = (int)Assailant.NaturalWeaponQuality(NaturalAttack);

        double damageResult =
            Attack.Profile.DamageExpression.EvaluateWith(Assailant, null, TraitBonusContext.UnarmedDamageCalculation,
                ("degree", formulaDegree), ("quality", quality));
        double stunResult =
            Attack.Profile.DamageExpression.EvaluateWith(Assailant, null, TraitBonusContext.UnarmedDamageCalculation,
                ("degree", formulaDegree), ("quality", quality));
        double painResult =
            Attack.Profile.DamageExpression.EvaluateWith(Assailant, null, TraitBonusContext.UnarmedDamageCalculation,
                ("degree", formulaDegree), ("quality", quality));

        if (!CanContinueCommand()) return RefusedContinuationResult();
		var followsTargetDown = FollowsTargetDown(Attack, attackRoll.Outcome);
		if (!followsTargetDown)
		{
			ReleaseThrowingHold(Assailant, CharacterTarget);
			if (!CanContinueCommand()) return RefusedContinuationResult();
		}
        ApplyOwnedMutation(CharacterTarget, () => CharacterTarget.DoCombatKnockdown(attackRoll.Outcome.SuccessDegrees(),
            VehicleCombatDisplacementType.Throw));
        if (!CanContinueCommand()) return RefusedContinuationResult();
		if (followsTargetDown)
		{
			Assailant.DoCombatKnockdown();
		}
        if (!CanContinueCommand()) return RefusedContinuationResult();
        Gameworld.Scheduler.DelayScheduleType(CharacterTarget, ScheduleType.Combat,
            TimeSpan.FromMilliseconds(Gameworld.GetStaticDouble("TakedownReelTime")));
        CharacterTarget.AddEffect(new Staggered(CharacterTarget),
            TimeSpan.FromMilliseconds(Gameworld.GetStaticDouble("StaggeringBlowStaggerEffectLength")));
        if (!CanContinueCommand()) return RefusedContinuationResult();
        CharacterTarget.DefensiveAdvantage -= Gameworld.GetStaticDouble("TakedownDefensiveAdvantage");

        IEnumerable<IWound> wounds = CharacterTarget.CommandSufferDamage(new Damage
        {
            ActorOrigin = Assailant,
            LodgableItem = null,
            ToolOrigin = null,
            AngleOfIncidentRadians = Attack.Profile.BaseAngleOfIncidence,
            Bodypart = TargetBodypart,
            DamageAmount = damageResult * 2.0 * Attack.Profile.BaseAngleOfIncidence / Math.PI,
            DamageType = Attack.Profile.DamageType,
            PainAmount = painResult * 2.0 * Attack.Profile.BaseAngleOfIncidence / Math.PI,
            PenetrationOutcome = Outcome.NotTested,
            ShockAmount = 0,
            StunAmount = stunResult * 2.0 * Attack.Profile.BaseAngleOfIncidence / Math.PI
        });
        wounds.ProcessPassiveWounds();

        return new CombatMoveResult
        {
            AttackerOutcome = attackRoll,
            DefenderOutcome = Outcome.NotTested,
            RecoveryDifficulty = Attack.RecoveryDifficultySuccess,
            MoveWasSuccessful = true,
            SelfWoundsCaused = Enumerable.Empty<IWound>(),
            WoundsCaused = wounds
        };
    }
}
