using MudSharp.Body;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Material;
using MudSharp.Health;
using MudSharp.RPG.Checks;

namespace MudSharp.Combat.Moves;

public class ClinchAttackMove : WeaponAttackMove
{
    public ClinchAttackMove(ICharacter assailant, ICharacter target, IWeaponAttack attack, IMeleeWeapon weapon)
        : base(attack)
    {
        Assailant = assailant;
        CharacterTarget = target;
        Weapon = weapon;
    }

    public override BuiltInCombatMoveType MoveType => BuiltInCombatMoveType.ClinchAttack;

    public override string Description => "Attacking within a clinch";

    public override int Reach => 0;

    public ICharacter CharacterTarget { get; set; }

    public Alignment Alignment
        => Assailant.Body.WieldedHand(Weapon.Parent).Alignment.LeftRightOnly() == Alignment.Left
            ? Attack.Alignment.SwitchLeftRight()
            : Attack.Alignment;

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

    public override Difficulty CheckDifficulty =>
        Assailant.GetDifficultyForTool(Weapon.Parent, Attack.Profile.BaseAttackerDifficulty);

    public override CheckType Check => CheckType.MeleeWeaponCheck;

    public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
    {
		using var commandExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterMove(this);
		if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
		defenderMove = MagicDefenseMove.Revalidate(defenderMove, this);
		using var scope = new MagicDefenseDamageScope(this, defenderMove);
		return scope.Finish(ResolveAttackWithDefense(defenderMove));
    }

    private CombatMoveResult ResolveAttackWithDefense(ICombatMove defenderMove)
    {
        if (defenderMove == null)
        {
            defenderMove = new HelplessDefenseMove { Assailant = CharacterTarget };
        }

		UnseenCombatOpening.Consume(Assailant, defenderMove.Assailant as ICharacter);
        WorsenCombatPosition(defenderMove.Assailant, Assailant);
		var chargeBonus = ChargeOpening.Consume(Assailant, defenderMove.Assailant);
        CheckOutcome attackRoll = CombatCheck.For(Gameworld, Check)
                                  .Check(Assailant, CheckDifficulty, Weapon.WeaponType.AttackTrait,
                                      defenderMove.Assailant,
                                      Assailant.OffensiveAdvantage + chargeBonus);
		ChargeOpening.ReportUse(Assailant, chargeBonus);
        Assailant.OffensiveAdvantage = 0;
        Assailant.OffensiveAdvantage = 0;
        if (defenderMove.Assailant is not IHaveWounds defenderHaveWounds)
        {
            throw new ApplicationException(
                $"Defender {defenderMove.Assailant.FrameworkItemType} ID {defenderMove.Assailant.Id:N0} did not have wounds in ResolveMove.");
        }

        DetermineTargetBodypart(defenderMove, attackRoll);

        string attackEmote =
            string.Format(
                Gameworld.CombatMessageManager.GetMessageFor(Assailant, defenderMove.Assailant, Weapon.Parent,
                    Attack, BuiltInCombatMoveType.ClinchAttack, attackRoll.Outcome, null), "",
                TargetBodypart.FullDescription());

        if (defenderMove is MagicDefenseMove magicalDefense)
        {
			if (magicalDefense.TryDefend(this, attackRoll, out var magicResult)) return magicResult;
			defenderMove = new HelplessDefenseMove { Assailant = magicalDefense.Assailant };
        }

        if (defenderMove is HelplessDefenseMove || defenderMove is TooExhaustedMove)
        {
            return ResolveHelplessDefense(defenderMove, attackRoll, attackEmote);
        }

        if (defenderMove is DodgeMove dodge)
        {
            return ResolveDodge(attackRoll, attackEmote, dodge);
        }

        throw new NotImplementedException(
            $"Unknown move type in response to clinch attack move - {defenderMove.Description}");
    }

    private CombatMoveResult ResolveDodge(CheckOutcome attackRoll, string attackEmote, DodgeMove dodge)
    {
        CheckOutcome dodgeCheck = CombatCheck.For(Gameworld, dodge.Check)
                                  .Check(CharacterTarget, Attack.Profile.BaseDodgeDifficulty, Assailant, null,
                                      dodge.Assailant.DefensiveAdvantage -
                                      GetPositionPenalty(Assailant.GetFacingFor(CharacterTarget)));
        dodge.Assailant.DefensiveAdvantage = 0;
        OpposedOutcome result = new(attackRoll, dodgeCheck);
#if DEBUG
        Console.WriteLine($"ClinchAttack Dodge Outcome: {result.Degree.Describe()} to {result.Outcome.Describe()}");
#endif
        int finalDegree = result.Outcome == OpposedOutcomeDirection.Opponent ? 0 : (int)result.Degree;
        double angleMultiplier = 1.0;
        switch (result.Degree)
        {
            case OpposedOutcomeDegree.None:
                angleMultiplier = 0.5;
                break;
            case OpposedOutcomeDegree.Marginal:
                angleMultiplier = 0.6;
                break;
            case OpposedOutcomeDegree.Minor:
                angleMultiplier = 0.7;
                break;
            case OpposedOutcomeDegree.Moderate:
                angleMultiplier = 0.8;
                break;
            case OpposedOutcomeDegree.Major:
                angleMultiplier = 0.9;
                break;
            case OpposedOutcomeDegree.Total:
                angleMultiplier = 1.0;
                break;
        }

        double finalAngle = Attack.Profile.BaseAngleOfIncidence * angleMultiplier;
        int quality = (int)Weapon.Parent.Quality;

        Damage finalDamage = new()
        {
            ActorOrigin = Assailant,
            LodgableItem = null,
            ToolOrigin = Weapon.Parent,
            AngleOfIncidentRadians = finalAngle,
            Bodypart = TargetBodypart,
            DamageAmount = EvaluateAttackFormula(Attack.Profile.DamageExpression, Assailant,
                MudSharp.Body.Traits.TraitBonusContext.None, finalDegree, quality) * 2 * finalAngle / Math.PI,
            DamageType = Attack.Profile.DamageType,
            PainAmount = EvaluateAttackFormula(Attack.Profile.PainExpression, Assailant,
                MudSharp.Body.Traits.TraitBonusContext.None, finalDegree, quality) * 2 * finalAngle / Math.PI,
            PenetrationOutcome =
                Gameworld.GetCheck(CheckType.MeleeWeaponPenetrateCheck)
                         .Check(Assailant, GetPenetrationDifficulty(Attack.Profile.DamageType),
                             Weapon.WeaponType.AttackTrait, CharacterTarget),
            ShockAmount = 0,
            StunAmount = EvaluateAttackFormula(Attack.Profile.DamageExpression, Assailant,
                MudSharp.Body.Traits.TraitBonusContext.None, finalDegree, quality) * 2 * finalAngle / Math.PI
        };

        string dodgeEmote = Gameworld.CombatMessageManager.GetMessageFor(CharacterTarget, Assailant, Weapon.Parent,
            Attack, BuiltInCombatMoveType.ClinchDodge, dodgeCheck.Outcome, null);
        Assailant.OutputHandler.Handle(
            new EmoteOutput(
                new Emote(
                    $"{attackEmote}{string.Format(dodgeEmote, "", TargetBodypart.FullDescription())}".Fullstop(),
                    Assailant, Assailant, CharacterTarget, Weapon.Parent, null, null), style: OutputStyle.CombatMessage,
                flags: OutputFlags.InnerWrap));
        List<IWound> wounds = CharacterTarget.CommandSufferDamage(finalDamage).ToList();
        wounds.ProcessPassiveWounds();
        Assailant.Body?.SetExertionToMinimumLevel(AssociatedExertion);
        CharacterTarget.Body?.SetExertionToMinimumLevel(dodge.AssociatedExertion);
        (Weapon as IConditionDegradingComponent)?.UseCondition(
            new ItemConditionUseContext(ItemConditionUseKind.MeleeAttack, attackRoll, (int)result.Degree));
        return new CombatMoveResult
        {
            MoveWasSuccessful = true,
            RecoveryDifficulty = attackRoll.IsPass() ? RecoveryDifficultySuccess : RecoveryDifficultyFailure,
            AttackerOutcome = attackRoll,
            DefenderOutcome = dodgeCheck,
            WoundsCaused = wounds
        };
    }

    private CombatMoveResult ResolveHelplessDefense(ICombatMove defenderMove, CheckOutcome attackRoll,
        string attackEmote)
    {
        WorsenCombatPosition(defenderMove.Assailant, Assailant);
        OpposedOutcome result = new(attackRoll, Outcome.NotTested);
#if DEBUG
        Console.WriteLine(
            $"MeleeWeaponAttack HelplessDefenseMove Outcome: {result.Degree.Describe()} to {result.Outcome.Describe()}");
#endif
        double finalAngle = Attack.Profile.BaseAngleOfIncidence;
        int degree = (int)result.Degree;
        int quality = (int)Weapon.Parent.Quality;

        Damage finalDamage = new()
        {
            ActorOrigin = Assailant,
            LodgableItem = null,
            ToolOrigin = Weapon.Parent,
            AngleOfIncidentRadians = finalAngle,
            Bodypart = TargetBodypart,
            DamageAmount = EvaluateAttackFormula(Attack.Profile.DamageExpression, Assailant,
                MudSharp.Body.Traits.TraitBonusContext.None, degree, quality) * 2 * finalAngle / Math.PI,
            DamageType = Attack.Profile.DamageType,
            PainAmount = EvaluateAttackFormula(Attack.Profile.PainExpression, Assailant,
                MudSharp.Body.Traits.TraitBonusContext.None, degree, quality) * 2 * finalAngle / Math.PI,
            PenetrationOutcome =
                Gameworld.GetCheck(CheckType.MeleeWeaponPenetrateCheck)
                         .Check(Assailant, GetPenetrationDifficulty(Attack.Profile.DamageType),
                             Weapon.WeaponType.AttackTrait, defenderMove.Assailant),
            ShockAmount = 0,
            StunAmount = EvaluateAttackFormula(Attack.Profile.DamageExpression, Assailant,
                MudSharp.Body.Traits.TraitBonusContext.None, degree, quality) * 2 * finalAngle / Math.PI
        };

        Assailant.OutputHandler.Handle(
            new EmoteOutput(
                new Emote($"{attackEmote}, and #1 %1|are|is struck on &1's {TargetBodypart.FullDescription()}!",
                    Assailant, Assailant, CharacterTarget, Weapon.Parent, null, null), style: OutputStyle.CombatMessage,
                flags: OutputFlags.InnerWrap));

        List<IWound> wounds = CharacterTarget.CommandSufferDamage(finalDamage).ToList();
        wounds.ProcessPassiveWounds();
        Assailant.Body?.SetExertionToMinimumLevel(AssociatedExertion);
        CharacterTarget.Body?.SetExertionToMinimumLevel(defenderMove.AssociatedExertion);
        (Weapon as IConditionDegradingComponent)?.UseCondition(
            new ItemConditionUseContext(ItemConditionUseKind.MeleeAttack, attackRoll, (int)result.Degree));
        return new CombatMoveResult
        {
            MoveWasSuccessful = true,
            RecoveryDifficulty = attackRoll.IsPass() ? RecoveryDifficultySuccess : RecoveryDifficultyFailure,
            AttackerOutcome = attackRoll,
            WoundsCaused = wounds
        };
    }
}
