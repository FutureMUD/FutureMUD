using MudSharp.Body;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Body.Traits;
using MudSharp.Combat.AuxiliaryEffects;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Material;
using MudSharp.Framework.Scheduling;
using MudSharp.Health;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Merits.Interfaces;
using MudSharp.Vehicles;

namespace MudSharp.Combat.Moves;

public class MeleeWeaponAttack : WeaponAttackMove
{
    private readonly int? _coordinationStages;
    private readonly Func<bool> _physicalGuard;
    private Difficulty? _coordinatedDifficulty;
    internal bool AttackWasAttempted { get; private set; }
    internal bool DefenceWasAttempted { get; private set; }
    private Outcome _attemptOutcome = Outcome.NotTested;
    private Outcome _attemptDefenderOutcome = Outcome.NotTested;
    private readonly IBody _originalDefenderBody;
    private bool CanContinueStrike() => CanContinueCommand() && (_physicalGuard?.Invoke() ?? true);
    private CombatMoveResult InterruptedStrike() => (_coordinationStages.HasValue || _physicalGuard is not null) && AttackWasAttempted
        ? new CombatMoveResult { AttackerOutcome = _attemptOutcome, DefenderOutcome = _attemptDefenderOutcome, RecoveryDifficulty = RecoveryDifficultyFailure,
            DefenderResponseWasUsed = DefenceWasAttempted }
        : CombatMoveResult.Irrelevant;

    public MeleeWeaponAttack(ICharacter owner, IMeleeWeapon weapon, IWeaponAttack attack, ICharacter target,
        int? coordinationStages = null, Func<bool> physicalGuard = null)
        : base(attack)
    {
        _coordinationStages = coordinationStages;
        _physicalGuard = physicalGuard;
        _originalDefenderBody = target?.Body;
#if DEBUG
        if (!owner.ColocatedWith(target))
        {
            throw new ApplicationException("Melee attack at range!");
        }
#endif
        if (target is not null)
        {
            PrimaryTarget = target;
        }

        Assailant = owner;
        Weapon = weapon;
    }

    public override BuiltInCombatMoveType MoveType => BuiltInCombatMoveType.UseWeaponAttack;

    public override string Description => "Attacking with a melee weapon";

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

    public override Difficulty CheckDifficulty => _coordinationStages is { } stages
        ? _coordinatedDifficulty ??= Assailant.GetDifficultyForTool(Weapon.Parent, Attack.Profile.BaseAttackerDifficulty).StageUp(stages)
        : Assailant.GetDifficultyForTool(Weapon.Parent, Attack.Profile.BaseAttackerDifficulty);

    protected virtual ITraitDefinition AttackCheckTrait => Weapon.WeaponType.AttackTrait;
    public override CheckType Check => CheckType.MeleeWeaponCheck;
    public override int Reach => Weapon.WeaponType.Reach; // TODO - natural reach

    public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
    {
		using var commandExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterMove(this);
		if (!CanContinueStrike()) return InterruptedStrike();
		using var hostileAttempt = HostileAttackAdmission.BeginAttempt(Assailant, PrimaryCharacterTarget);
		defenderMove = MagicDefenseMove.Revalidate(defenderMove, this);
		if (!CanContinueStrike()) return InterruptedStrike();
		using var scope = new MagicDefenseDamageScope(this, defenderMove);
		return scope.Finish(ResolveAttackWithDefense(defenderMove));
    }

    private CombatMoveResult ResolveAttackWithDefense(ICombatMove defenderMove)
    {
		var boundaryTarget = PrimaryCharacterTarget;
		if (boundaryTarget is not null &&
		    !VehicleCombatService.Instance.CanCrossVehicleBoundary(Assailant, boundaryTarget, false, false,
			    out var boundaryReason))
		{
			Assailant.OutputHandler.Send(boundaryReason);
			return CombatMoveResult.Irrelevant;
		}
        if (defenderMove == null)
        {
            defenderMove = new HelplessDefenseMove { Assailant = PrimaryCharacterTarget ?? CharacterTargets.First() };
        }

        WorsenCombatPosition(defenderMove.Assailant, Assailant);
        if (!CanContinueStrike()) return InterruptedStrike();
        var magicAttackBonus = ApplicableWeaponEnhancements(Weapon.Parent, defenderMove.Assailant)
            .Sum(x => x.AttackCheckBonus);
        if (!CanContinueStrike()) return InterruptedStrike();
		if (!HostileAttackAdmission.TryNotify(Assailant, defenderMove.Assailant as ICharacter,
			CanContinueStrike)) return InterruptedStrike();
		if (_physicalGuard?.Invoke() == false) return CombatMoveResult.Irrelevant;
		UnseenCombatOpening.Consume(Assailant, defenderMove.Assailant as ICharacter);
        AttackWasAttempted = true;
        if (_coordinationStages.HasValue || _physicalGuard is not null) MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted();
		var chargeBonus = ChargeOpening.Consume(Assailant, defenderMove.Assailant);
        Dictionary<Difficulty, CheckOutcome> attackRoll = CombatCheck.For(Gameworld, Check)
                                  .CheckAgainstAllDifficulties(Assailant, CheckDifficulty,
                                      AttackCheckTrait,
                                      defenderMove.Assailant, Assailant.OffensiveAdvantage + magicAttackBonus + chargeBonus);
        _attemptOutcome = attackRoll[CheckDifficulty].Outcome;
		if (!CanContinueStrike()) return InterruptedStrike();
		ChargeOpening.ReportUse(Assailant, chargeBonus);
        Assailant.OffensiveAdvantage = 0;
        if (defenderMove.Assailant is not IHaveWounds defenderHaveWounds)
        {
            throw new ApplicationException(
                $"Defender {defenderMove.Assailant.FrameworkItemType} ID {defenderMove.Assailant.Id:N0} did not have wounds in ResolveMove.");
        }

        DetermineTargetBodypart(defenderMove, attackRoll[CheckDifficulty]);

        string attackEmote =
            string.Format(
                Gameworld.CombatMessageManager.GetMessageFor(Assailant, defenderMove.Assailant, Weapon.Parent,
                    Attack, MoveType, attackRoll[CheckDifficulty], null), "",
                TargetBodypart.FullDescription());
		if (!CanContinueStrike()) return InterruptedStrike();

        if (defenderMove is MagicDefenseMove magicalDefense)
        {
			if (magicalDefense.TryDefend(this, attackRoll[CheckDifficulty], out var magicResult)) return magicResult;
			if (!CanContinueStrike()) return InterruptedStrike();
			defenderMove = new HelplessDefenseMove { Assailant = magicalDefense.Assailant };
        }

        if (defenderMove is HelplessDefenseMove || defenderMove is TooExhaustedMove)
        {
            return ResolveHelplessDefense(defenderMove, attackRoll, defenderHaveWounds, attackEmote);
        }

        WardDefenseMove ward = defenderMove as WardDefenseMove;
        WardResult wardResult = null;
        if (ward != null)
        {
            DefenceWasAttempted = true;
            wardResult = ResolveWard(ward);
			if (!CanContinueStrike()) return InterruptedStrike();
            if (wardResult.WardSucceeded)
            {
                Assailant.OutputHandler.Handle(
                    new EmoteOutput(new Emote($"{attackEmote}{wardResult.WardEmotes}".Fullstop(), Assailant,
                            Assailant, defenderHaveWounds, Weapon.Parent, null, wardResult.WardWeapon?.Parent),
                        style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
                (Weapon as IConditionDegradingComponent)?.UseCondition(
                    new ItemConditionUseContext(ItemConditionUseKind.MeleeAttack, attackRoll[CheckDifficulty]));
                return new CombatMoveResult { RecoveryDifficulty = RecoveryDifficultyFailure };
            }

			var warder = defenderMove.Assailant;
            WardBeaten newEffect = new(warder, warder.Combat);
            warder.AddEffect(newEffect);
			try { if (!CanContinueStrike()) return InterruptedStrike(); defenderMove = warder.ResponseToMove(this, Assailant) ?? new HelplessDefenseMove { Assailant = warder }; }
			finally { warder.RemoveEffect(newEffect); }
			if (!CanContinueStrike()) return InterruptedStrike();
        }

        if (defenderMove is MagicDefenseMove fallbackMagic)
        {
			if (fallbackMagic.TryDefend(this, attackRoll[CheckDifficulty], out var fallbackResult)) return fallbackResult;
			if (!CanContinueStrike()) return InterruptedStrike();
			defenderMove = new HelplessDefenseMove { Assailant = fallbackMagic.Assailant };
        }

        if (defenderMove is HelplessDefenseMove || defenderMove is TooExhaustedMove)
        {
            return ResolveHelplessDefense(defenderMove, attackRoll, defenderHaveWounds, attackEmote);
        }

        if (defenderMove is DodgeMove dodge)
        {
            DefenceWasAttempted = true;
            return ResolveDodge(defenderMove, attackRoll, defenderHaveWounds, attackEmote, dodge, wardResult);
        }

        if (defenderMove is ParryMove parry)
        {
            DefenceWasAttempted = true;
            return ResolveParry(defenderMove, attackRoll, defenderHaveWounds, attackEmote, parry);
        }

        if (defenderMove is BlockMove block)
        {
            DefenceWasAttempted = true;
            return ResolveBlock(block, attackRoll, defenderHaveWounds, attackEmote, wardResult);
        }

        throw new NotImplementedException(
            $"Unknown defenderMove in MeleeWeaponAttack.ResolveMove: {defenderMove.Description}");
    }

    private CombatMoveResult ResolveBlock(BlockMove defenderMove,
        IReadOnlyDictionary<Difficulty, CheckOutcome> attackRoll, IHaveWounds defenderHaveWounds,
        string attackEmote, WardResult wardResult)
    {
        double blockBonus = BlockMove.GetBlockBonus(this, defenderMove.Alignment, defenderMove.Shield);
        double targetBonus = Assailant.GetBonusForDefendersFromTargeting();
        Difficulty defenderDifficulty = Attack.Profile.BaseBlockDifficulty.StageUp(defenderMove.DifficultStageUps);
        Dictionary<Difficulty, CheckOutcome> blockCheck = CombatCheck.For(Gameworld, defenderMove.Check)
                                  .CheckAgainstAllDifficulties(defenderMove.Assailant, defenderDifficulty,
                                      defenderMove.Shield.ShieldType.BlockTrait, Assailant,
                                      blockBonus - defenderMove.Assailant.GetDefensiveAdvantagePenaltyFromTargeting() +
                                      targetBonus +
                                                  defenderMove.Shield.ShieldType.BlockBonus +
                                                  defenderMove.Assailant.DefensiveAdvantage -
                                                  GetPositionPenalty(Assailant.GetFacingFor(defenderMove.Assailant)));
        _attemptDefenderOutcome = blockCheck[defenderDifficulty].Outcome;
        if ((_coordinationStages.HasValue || _physicalGuard is not null) && !CanContinueStrike())
        {
            if (blockCheck[defenderDifficulty].FailureDegrees() >= 2)
                _originalDefenderBody.SpendStamina(Gameworld.GetStaticDouble("BlockFailureAdditionalStamina"));
            return InterruptedStrike();
        }
        defenderMove.Assailant.DefensiveAdvantage = 0;
        int bsuccess = blockCheck[defenderDifficulty].SuccessDegrees();
        if (bsuccess > 0)
        {
            double adv = bsuccess switch
            {
                1 => Gameworld.GetStaticDouble("BlockDefensiveAdvantageMinorPass"),
                2 => Gameworld.GetStaticDouble("BlockDefensiveAdvantagePass"),
                _ => Gameworld.GetStaticDouble("BlockDefensiveAdvantageMajorPass")
            };
            defenderMove.Assailant.DefensiveAdvantage += adv;
        }
        if (blockCheck[defenderDifficulty].FailureDegrees() >= 2)
        {
            defenderMove.Assailant.SpendStamina(Gameworld.GetStaticDouble("BlockFailureAdditionalStamina"));
        }
        OpposedOutcome result = new(attackRoll, blockCheck, CheckDifficulty, defenderDifficulty);
#if DEBUG
        Console.WriteLine(
            $"MeleeWeaponAttack Block Outcome: {result.Degree.Describe()} to {result.Outcome.Describe()}");
#endif

        List<IWound> wounds = new();
        List<IWound> wardWounds = new();

        if (result.Outcome == OpposedOutcomeDirection.Proponent)
        {
            Damage finalDamage = new()
            {
                ActorOrigin = Assailant,
                LodgableItem = null,
                ToolOrigin = Weapon.Parent,
                AngleOfIncidentRadians = Attack.Profile.BaseAngleOfIncidence,
                Bodypart = TargetBodypart,
                DamageAmount =
                    EvaluateAttackFormula(Attack.Profile.DamageExpression, Assailant,
                        TraitBonusContext.ArmedDamageCalculation, (int)result.Degree, (int)Weapon.Parent.Quality) *
                    2 * Attack.Profile.BaseAngleOfIncidence /
                    Math.PI,
                DamageType = Attack.Profile.DamageType,
                PainAmount =
                    EvaluateAttackFormula(Attack.Profile.PainExpression, Assailant,
                        TraitBonusContext.ArmedDamageCalculation, (int)result.Degree, (int)Weapon.Parent.Quality) *
                    2 * Attack.Profile.BaseAngleOfIncidence /
                    Math.PI,
                PenetrationOutcome =
                    RollTargetPenetration(defenderMove.Assailant, Weapon),
                ShockAmount = 0,
                StunAmount =
                    EvaluateAttackFormula(Attack.Profile.StunExpression, Assailant,
                        TraitBonusContext.ArmedDamageCalculation, (int)result.Degree, (int)Weapon.Parent.Quality) *
                    2 * Attack.Profile.BaseAngleOfIncidence /
                    Math.PI
            };

            string blockEmote = Gameworld.CombatMessageManager.GetFailMessageFor(defenderMove.Assailant, Assailant,
                defenderMove.Shield.Parent, Attack, defenderMove.MoveType, blockCheck[defenderDifficulty], null);
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote(
                        $"{attackEmote}{wardResult?.WardEmotes ?? ""}{string.Format(blockEmote, "", TargetBodypart.FullDescription())}"
                            .Fullstop(), Assailant, Assailant, defenderMove.Assailant, Weapon.Parent,
                        defenderMove.Shield.Parent, wardResult?.WardWeapon?.Parent),
                    style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
            wardWounds.AddRange(ProcessWardFreeAttack(Assailant, defenderMove.Assailant, wardResult));
            if (!CanContinueStrike()) return InterruptedStrike();
            wounds.AddRange(defenderHaveWounds.CommandSufferDamage(PrepareTargetDamage(finalDamage)));
            if (!CanContinueStrike()) return InterruptedStrike();
            wounds.AddRange(defenderMove.Shield.Parent.CommandSufferDamage(finalDamage));
            CheckLodged(wounds);
            wardWounds.ProcessPassiveWounds();
            wounds.ProcessPassiveWounds();
        }
        else
        {
            string blockEmote = Gameworld.CombatMessageManager.GetMessageFor(defenderMove.Assailant, Assailant,
                defenderMove.Shield.Parent, Attack, defenderMove.MoveType, blockCheck[defenderDifficulty], null);
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote(
                        $"{attackEmote}{wardResult?.WardEmotes ?? ""}{string.Format(blockEmote, "", TargetBodypart.FullDescription())}"
                            .Fullstop(), Assailant, Assailant, defenderMove.Assailant, Weapon.Parent,
                        defenderMove.Shield.Parent, wardResult?.WardWeapon?.Parent),
                    style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));

            // The shield itself will still suffer damage
            double angleMultiplier = 0.0;
            switch (result.Degree)
            {
                case OpposedOutcomeDegree.None:
                    angleMultiplier = 0.9;
                    break;
                case OpposedOutcomeDegree.Marginal:
                    angleMultiplier = 0.8;
                    break;
                case OpposedOutcomeDegree.Minor:
                    angleMultiplier = 0.7;
                    break;
                case OpposedOutcomeDegree.Moderate:
                    angleMultiplier = 0.6;
                    break;
                case OpposedOutcomeDegree.Major:
                    angleMultiplier = 0.5;
                    break;
                case OpposedOutcomeDegree.Total:
                    angleMultiplier = 0.4;
                    break;
            }

            double finalAngle = Attack.Profile.BaseAngleOfIncidence * angleMultiplier;

            Damage finalDamage = new()
            {
                ActorOrigin = Assailant,
                LodgableItem = null,
                ToolOrigin = null,
                AngleOfIncidentRadians = finalAngle,
                Bodypart = null,
                DamageAmount =
                    EvaluateAttackFormula(Attack.Profile.DamageExpression, Assailant,
                        TraitBonusContext.ArmedDamageCalculation, (int)result.Degree, (int)Weapon.Parent.Quality) *
                    2 * finalAngle / Math.PI,
                DamageType = Attack.Profile.DamageType,
                PainAmount = 0,
                PenetrationOutcome = Outcome.MajorFail,
                ShockAmount = 0,
                StunAmount = 0
            };
            if (!CanContinueStrike()) return InterruptedStrike();
            wounds.AddRange(defenderMove.Shield.Parent.CommandSufferDamage(finalDamage));
            CheckLodged(wounds);
            wounds.ProcessPassiveWounds();
        }

        Assailant.Body?.SetExertionToMinimumLevel(AssociatedExertion);
        defenderMove.Assailant.Body?.SetExertionToMinimumLevel(defenderMove.AssociatedExertion);
        Difficulty recovery = attackRoll[CheckDifficulty].IsPass()
                        ? RecoveryDifficultySuccess
                        : RecoveryDifficultyFailure;
        if (blockCheck[defenderDifficulty].FailureDegrees() == 2)
        {
            recovery = recovery.StageUp(1);
        }
        else if (blockCheck[defenderDifficulty].FailureDegrees() >= 3)
        {
            recovery = recovery.StageUp(2);
        }
        (Weapon as IConditionDegradingComponent)?.UseCondition(
            new ItemConditionUseContext(ItemConditionUseKind.MeleeAttack, attackRoll[CheckDifficulty], (int)result.Degree));
        (defenderMove.Shield as IConditionDegradingComponent)?.UseCondition(
            new ItemConditionUseContext(ItemConditionUseKind.ShieldBlock, blockCheck[defenderDifficulty], (int)result.Degree));
        return new CombatMoveResult
        {
            MoveWasSuccessful = result.Outcome == OpposedOutcomeDirection.Proponent,
            AttackerOutcome = attackRoll[CheckDifficulty],
            DefenderOutcome = blockCheck[defenderDifficulty],
            RecoveryDifficulty = recovery,
            WoundsCaused = wounds,
            SelfWoundsCaused = wardWounds
        };
    }

    private CombatMoveResult ResolveParry(ICombatMove defenderMove,
        IReadOnlyDictionary<Difficulty, CheckOutcome> attackRoll,
        IHaveWounds defenderHaveWounds, string attackEmote, ParryMove parry)
    {
        double targetBonus = Assailant.GetBonusForDefendersFromTargeting();
        Difficulty defenderDifficulty = Attack.Profile.BaseParryDifficulty.StageUp(parry.DifficultStageUps);
        Dictionary<Difficulty, CheckOutcome> parryCheck = CombatCheck.For(Gameworld, defenderMove.Check)
                                  .CheckAgainstAllDifficulties(defenderMove.Assailant, defenderDifficulty,
                                      parry.Weapon.WeaponType.ParryTrait,
                                      Assailant,
                                      parry.Weapon.WeaponType.ParryBonus -
                                      defenderMove.Assailant.GetDefensiveAdvantagePenaltyFromTargeting() + targetBonus +
                                      parry.Assailant.DefensiveAdvantage -
                                                  GetPositionPenalty(Assailant.GetFacingFor(defenderMove.Assailant)));
        _attemptDefenderOutcome = parryCheck[defenderDifficulty].Outcome;
        if ((_coordinationStages.HasValue || _physicalGuard is not null) && !CanContinueStrike()) return InterruptedStrike();
        parry.Assailant.DefensiveAdvantage = 0;
        double parryDelay = Gameworld.GetStaticDouble("ParryDelaySeconds") *
                           (1.0 - parryCheck[defenderDifficulty].CheckDegrees() / 6.0);
        Gameworld.Scheduler.DelayScheduleType(defenderMove.Assailant, ScheduleType.Combat,
                TimeSpan.FromSeconds(parryDelay));
        int advantageLoss = parryCheck[defenderDifficulty].CheckDegrees() -
                            attackRoll[CheckDifficulty].CheckDegrees();
        if (advantageLoss > 0)
        {
            Assailant.DefensiveAdvantage -=
                    advantageLoss * Gameworld.GetStaticDouble("ParryAdvantagePenaltyPerDegree");
        }
        OpposedOutcome result = new(attackRoll, parryCheck, CheckDifficulty, defenderDifficulty);
#if DEBUG
        Console.WriteLine(
            $"MeleeWeaponAttack Parry Outcome: {result.Degree.Describe()} to {result.Outcome.Describe()}");
#endif

        List<IWound> wounds = new();
        List<IWound> wardWounds = new();

        if (result.Outcome == OpposedOutcomeDirection.Proponent)
        {
            // Parry is a little more forgiving if you fail than dodge
            double angleMultiplier = 1.0;
            switch (result.Degree)
            {
                case OpposedOutcomeDegree.None:
                    angleMultiplier = 0.25;
                    break;
                case OpposedOutcomeDegree.Marginal:
                    angleMultiplier = 0.4;
                    break;
                case OpposedOutcomeDegree.Minor:
                    angleMultiplier = 0.55;
                    break;
                case OpposedOutcomeDegree.Moderate:
                    angleMultiplier = 0.7;
                    break;
                case OpposedOutcomeDegree.Major:
                    angleMultiplier = 0.85;
                    break;
                case OpposedOutcomeDegree.Total:
                    angleMultiplier = 1.0;
                    break;
            }

            double finalAngle = Attack.Profile.BaseAngleOfIncidence * angleMultiplier;
            Damage finalDamage = new()
            {
                ActorOrigin = Assailant,
                LodgableItem = null,
                ToolOrigin = Weapon.Parent,
                AngleOfIncidentRadians = finalAngle,
                Bodypart = TargetBodypart,
                DamageAmount =
                    EvaluateAttackFormula(Attack.Profile.DamageExpression, Assailant,
                        TraitBonusContext.ArmedDamageCalculation, (int)result.Degree, (int)Weapon.Parent.Quality) *
                    2 * finalAngle / Math.PI,
                DamageType = Attack.Profile.DamageType,
                PainAmount =
                    EvaluateAttackFormula(Attack.Profile.PainExpression, Assailant,
                        TraitBonusContext.ArmedDamageCalculation, (int)result.Degree, (int)Weapon.Parent.Quality) *
                    2 * finalAngle / Math.PI,
                PenetrationOutcome =
                    RollTargetPenetration(defenderMove.Assailant, Weapon),
                ShockAmount = 0,
                StunAmount =
                    EvaluateAttackFormula(Attack.Profile.StunExpression, Assailant,
                        TraitBonusContext.ArmedDamageCalculation, (int)result.Degree, (int)Weapon.Parent.Quality) *
                    2 * finalAngle / Math.PI
            };

            string parryEmote = Gameworld.CombatMessageManager.GetFailMessageFor(defenderMove.Assailant, Assailant,
                parry.Weapon.Parent, Attack, parry.MoveType, parryCheck[defenderDifficulty], null);
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote(
                        $"{attackEmote}{string.Format(parryEmote, "", TargetBodypart.FullDescription())}".Fullstop(),
                        Assailant, Assailant, defenderMove.Assailant, Weapon.Parent, parry.Weapon.Parent, null),
                    style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
            if (!CanContinueStrike()) return InterruptedStrike();
            wounds.AddRange(defenderHaveWounds.CommandSufferDamage(PrepareTargetDamage(finalDamage)));
            CheckLodged(wounds);
            if (!CanContinueStrike()) return InterruptedStrike();
            wardWounds.AddRange(parry.Weapon.Parent.CommandSufferDamage(finalDamage));
            CheckLodged(wardWounds);
            wounds.ProcessPassiveWounds();
            wardWounds.ProcessPassiveWounds();
        }
        else
        {
            string parryEmote = Gameworld.CombatMessageManager.GetMessageFor(defenderMove.Assailant, Assailant,
                parry.Weapon.Parent, Attack, parry.MoveType, parryCheck[defenderDifficulty], null);
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote($"{attackEmote}{parryEmote}".Fullstop(), Assailant, Assailant, defenderMove.Assailant,
                        Weapon.Parent, parry.Weapon.Parent, null), style: OutputStyle.CombatMessage,
                    flags: OutputFlags.InnerWrap));

            // The parrying weapon itself may still suffer damage
            double angleMultiplier = 0.0;
            switch (result.Degree)
            {
                case OpposedOutcomeDegree.None:
                    angleMultiplier = 0.25;
                    break;
                case OpposedOutcomeDegree.Marginal:
                    angleMultiplier = 0.175;
                    break;
                case OpposedOutcomeDegree.Minor:
                    angleMultiplier = 0.1;
                    break;
                case OpposedOutcomeDegree.Moderate:
                    angleMultiplier = 0.05;
                    break;
                case OpposedOutcomeDegree.Major:
                    angleMultiplier = 0;
                    break;
                case OpposedOutcomeDegree.Total:
                    angleMultiplier = 0;
                    break;
            }

            double finalAngle = Attack.Profile.BaseAngleOfIncidence * angleMultiplier;

            Damage finalDamage = new()
            {
                ActorOrigin = Assailant,
                LodgableItem = null,
                ToolOrigin = null,
                AngleOfIncidentRadians = finalAngle,
                Bodypart = null,
                DamageAmount = EvaluateAttackFormula(Attack.Profile.DamageExpression, Assailant,
                    TraitBonusContext.None, (int)result.Degree, (int)Weapon.Parent.Quality) * 2 * finalAngle / Math.PI,
                DamageType = Attack.Profile.DamageType,
                PainAmount = 0,
                PenetrationOutcome = Outcome.MajorFail,
                ShockAmount = 0,
                StunAmount = 0
            };
            if (!CanContinueStrike()) return InterruptedStrike();
            wardWounds.AddRange(parry.Weapon.Parent.CommandSufferDamage(finalDamage));
            CheckLodged(wardWounds);
            wardWounds.ProcessPassiveWounds();

            if (!parry.Weapon.Parent.Destroyed && result.Degree == OpposedOutcomeDegree.Total)
            {
                if (!defenderMove.Assailant.CombatSettings.ForbiddenIntentions.HasFlag(CombatMoveIntentions.Disarm)
                    && Assailant.Body.CanBeDisarmed(Weapon.Parent, defenderMove.Assailant))
                {
                    CheckOutcome secondCheck = Gameworld.GetCheck(defenderMove.Check)
                                               .Check(defenderMove.Assailant, defenderMove.CheckDifficulty,
                                                   parry.Weapon.WeaponType.ParryTrait,
                                                   Assailant, parry.Weapon.WeaponType.ParryBonus);
                    if (secondCheck.IsPass() && RandomUtilities.Random(1, 2) == 1)
                    {
                        Assailant.OutputHandler.Handle(
                            new EmoteOutput(new Emote("@ lose|loses &0's grip on $1, sending it flying!",
                                    Assailant, Assailant, Weapon.Parent), style: OutputStyle.CombatMessage,
                                flags: OutputFlags.InnerWrap));
						Assailant.Body.Take(Weapon.Parent);
						Disarm.PlaceDisarmedItem(Weapon.Parent, Assailant);
                        Weapon.Parent.AddEffect(new CombatNoGetEffect(Weapon.Parent,
                            Assailant.Combat), TimeSpan.FromSeconds(90));
                        Assailant.AddEffect(new CombatGetItemEffect(Assailant, Weapon.Parent));
                    }
                }
                else if (!defenderMove.Assailant.CombatSettings.ForbiddenIntentions.HasFlag(
                             CombatMoveIntentions.Advantage))
                {
                    //If our parry was a total success, give defense penalty to target that got parried
                    //based on outcome of a second parry check.
                    Assailant.DefensiveAdvantage -= (int)Gameworld.GetCheck(defenderMove.Check)
                                                                  .Check(defenderMove.Assailant,
                                                                      defenderMove.CheckDifficulty,
                                                                      parry.Weapon.WeaponType.AttackTrait,
                                                                      Assailant,
                                                                      parry.Weapon.WeaponType.ParryBonus).Outcome - 1.0;
                    defenderMove.Assailant.OutputHandler.Handle(
                        new EmoteOutput(
                            new Emote(
                                "@'s highly successful defense puts $1 into a position open to counterattack!",
                                defenderMove.Assailant, defenderMove.Assailant, Assailant),
                            style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
                }
            }
        }

        Assailant.Body?.SetExertionToMinimumLevel(AssociatedExertion);
        defenderMove.Assailant.Body?.SetExertionToMinimumLevel(defenderMove.AssociatedExertion);
        (Weapon as IConditionDegradingComponent)?.UseCondition(
            new ItemConditionUseContext(ItemConditionUseKind.MeleeAttack, attackRoll[CheckDifficulty], (int)result.Degree));
        (parry.Weapon as IConditionDegradingComponent)?.UseCondition(
            new ItemConditionUseContext(ItemConditionUseKind.Parry, parryCheck[defenderDifficulty], (int)result.Degree));
        return new CombatMoveResult
        {
            MoveWasSuccessful = result.Outcome == OpposedOutcomeDirection.Proponent,
            AttackerOutcome = attackRoll[CheckDifficulty],
            DefenderOutcome = parryCheck[defenderDifficulty],
            RecoveryDifficulty = attackRoll[CheckDifficulty].IsPass()
                ? RecoveryDifficultySuccess
                : RecoveryDifficultyFailure,
            WoundsCaused = wounds,
            SelfWoundsCaused = wardWounds
        };
    }

    private CombatMoveResult ResolveDodge(ICombatMove defenderMove,
        IReadOnlyDictionary<Difficulty, CheckOutcome> attackRoll,
        IHaveWounds defenderHaveWounds, string attackEmote, DodgeMove dodge, WardResult wardResult)
    {
        bool echoSlipped = false;
        double targetBonus = Assailant.GetBonusForDefendersFromTargeting();
        Difficulty defenderDifficulty = Attack.Profile.BaseDodgeDifficulty.StageUp(dodge.DifficultStageUps);
        Dictionary<Difficulty, CheckOutcome> dodgeCheck = CombatCheck.For(Gameworld, defenderMove.Check)
                                  .CheckAgainstAllDifficulties(defenderMove.Assailant, defenderDifficulty, null,
                                      Assailant,
                                      targetBonus - defenderMove.Assailant.GetDefensiveAdvantagePenaltyFromTargeting() +
                                      dodge.Assailant.DefensiveAdvantage -
                                                  GetPositionPenalty(Assailant.GetFacingFor(defenderMove.Assailant)));
        _attemptDefenderOutcome = dodgeCheck[defenderDifficulty].Outcome;
        if ((_coordinationStages.HasValue || _physicalGuard is not null) && !CanContinueStrike()) return InterruptedStrike();
        dodge.Assailant.DefensiveAdvantage = 0;
        double dodgeDelay = Gameworld.GetStaticDouble("DodgeDelaySeconds") *
                           (1.0 - dodgeCheck[defenderDifficulty].CheckDegrees() / 6.0);
        Gameworld.Scheduler.DelayScheduleType(defenderMove.Assailant, ScheduleType.Combat,
                TimeSpan.FromSeconds(dodgeDelay));
        int dsuccess = dodgeCheck[defenderDifficulty].SuccessDegrees();
        if (dsuccess > 0)
        {
            double adv = dsuccess switch
            {
                1 => Gameworld.GetStaticDouble("DodgeDefensiveAdvantageMinorPass"),
                2 => Gameworld.GetStaticDouble("DodgeDefensiveAdvantagePass"),
                _ => Gameworld.GetStaticDouble("DodgeDefensiveAdvantageMajorPass")
            };
            defenderMove.Assailant.DefensiveAdvantage += adv;
        }
        if (dodgeCheck[defenderDifficulty].Outcome == Outcome.MajorFail &&
            RandomUtilities.DoubleRandom(0.0, 1.0) < Gameworld.GetStaticDouble("DodgeMajorFailFallChance") &&
            defenderMove.Assailant.PositionState.Upright)
        {
            echoSlipped = true;
            defenderMove.Assailant.DoCombatKnockdown();
        }
        OpposedOutcome result = new(attackRoll, dodgeCheck, CheckDifficulty, defenderDifficulty);
#if DEBUG
        Console.WriteLine(
            $"MeleeWeaponAttack Dodge Outcome: {result.Degree.Describe()} to {result.Outcome.Describe()}");
#endif

        List<IWound> wounds = new();
        List<IWound> selfWounds = new();

        if (result.Outcome == OpposedOutcomeDirection.Proponent ||
            result.Outcome == OpposedOutcomeDirection.Stalemate)
        {
            // Dodge is unforgiving if you lose the check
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
            (IDamage damage, IDamage selfDamage) = GetDamagePlusSelfDamageForWeapon(Weapon, attackRoll[CheckDifficulty],
                result.Degree, defenderHaveWounds, TargetBodypart, finalAngle);

            string dodgeEmote = Gameworld.CombatMessageManager.GetFailMessageFor(defenderMove.Assailant, Assailant,
                Weapon.Parent, Attack, dodge.MoveType, dodgeCheck[defenderDifficulty], null);
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote(
                        $"{attackEmote}{wardResult?.WardEmotes ?? ""}{string.Format(dodgeEmote, "", TargetBodypart.FullDescription())}"
                            .Fullstop(), Assailant, Assailant, defenderMove.Assailant, Weapon.Parent, null,
                        wardResult?.WardWeapon?.Parent), style: OutputStyle.CombatMessage,
                    flags: OutputFlags.InnerWrap));
            if (echoSlipped)
            {
                defenderMove.Assailant.OutputHandler.Handle(new EmoteOutput(new Emote("@ slip|slips and fall|falls to the ground while dodging!", defenderMove.Assailant)));
            }

            selfWounds.AddRange(ProcessWardFreeAttack(Assailant, defenderMove.Assailant, wardResult));
            if (!CanContinueStrike()) return InterruptedStrike();
            wounds.AddRange(defenderHaveWounds.CommandSufferDamage(PrepareTargetDamage(damage)));
            if (!CanContinueStrike()) return InterruptedStrike();
            wounds.AddRange(Weapon.Parent.CommandSufferDamage(selfDamage));
            CheckLodged(wounds);
            CheckLodged(selfWounds);
            wounds.ProcessPassiveWounds();
            selfWounds.ProcessPassiveWounds();
        }
        else
        {
            string dodgeEmote = Gameworld.CombatMessageManager.GetMessageFor(defenderMove.Assailant, Assailant,
                Weapon.Parent, Attack, dodge.MoveType, dodgeCheck[defenderDifficulty], null);
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote($"{attackEmote}{wardResult?.WardEmotes ?? ""}{dodgeEmote}".Fullstop(), Assailant,
                        Assailant, defenderMove.Assailant, Weapon.Parent, null, wardResult?.WardWeapon?.Parent),
                    style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
            selfWounds.AddRange(ProcessWardFreeAttack(Assailant, defenderMove.Assailant, wardResult));
            selfWounds.ProcessPassiveWounds();
            CheckLodged(selfWounds);
            if (Assailant.State != CharacterState.Dead && result.Degree == OpposedOutcomeDegree.Total)
            {
                if (!defenderMove.Assailant.CombatSettings.ForbiddenIntentions.HasFlag(CombatMoveIntentions.Flank))
                {
                    Facing previousFacing = defenderMove.Assailant.GetFacingFor(Assailant);
                    ImproveCombatPosition(defenderMove.Assailant, Assailant);
                    Facing newFacing = defenderMove.Assailant.GetFacingFor(Assailant);

                    defenderMove.Assailant.OffensiveAdvantage += Gameworld.GetStaticDouble("PerfectDodgeAdvantage");

                    if (previousFacing != newFacing)
                    {
                        defenderMove.Assailant.OutputHandler.Handle(
                            new EmoteOutput(
                                new Emote(
                                    $"@'s masterful dodge puts &0 into a perfect position to counterattack!",
                                    defenderMove.Assailant, defenderMove.Assailant, Assailant),
                                flags: OutputFlags.InnerWrap));
                    }
                }
            }
        }

        Assailant.Body?.SetExertionToMinimumLevel(AssociatedExertion);
        defenderMove.Assailant.Body?.SetExertionToMinimumLevel(defenderMove.AssociatedExertion);
        (Weapon as IConditionDegradingComponent)?.UseCondition(
            new ItemConditionUseContext(ItemConditionUseKind.MeleeAttack, attackRoll[CheckDifficulty], (int)result.Degree));
        return new CombatMoveResult
        {
            MoveWasSuccessful = result.Outcome == OpposedOutcomeDirection.Proponent,
            AttackerOutcome = attackRoll[CheckDifficulty],
            DefenderOutcome = dodgeCheck[defenderDifficulty],
            RecoveryDifficulty = attackRoll[CheckDifficulty].IsPass()
                ? RecoveryDifficultySuccess
                : RecoveryDifficultyFailure,
            WoundsCaused = wounds,
            SelfWoundsCaused = selfWounds
        };
    }

    private CombatMoveResult ResolveHelplessDefense(ICombatMove defenderMove,
        IReadOnlyDictionary<Difficulty, CheckOutcome> attackRoll,
        IHaveWounds defenderHaveWounds, string attackEmote)
    {
        WorsenCombatPosition(defenderMove.Assailant, Assailant);
        OpposedOutcome result = new(attackRoll[CheckDifficulty], Outcome.NotTested);
#if DEBUG
        Console.WriteLine(
            $"MeleeWeaponAttack HelplessDefenseMove Outcome: {result.Degree.Describe()} to {result.Outcome.Describe()}");
#endif
        (IDamage damage, IDamage selfDamage) = GetDamagePlusSelfDamageForWeapon(Weapon, attackRoll[CheckDifficulty], result.Degree,
            defenderHaveWounds, TargetBodypart, Attack.Profile.BaseAngleOfIncidence);

        Assailant.OutputHandler.Handle(
            new EmoteOutput(
                new Emote($"{attackEmote}, and #1 %1|are|is struck on &1's {TargetBodypart.FullDescription()}!",
                    Assailant, Assailant, defenderMove.Assailant, Weapon.Parent, null, null),
                style: OutputStyle.CombatMessage,
                flags: OutputFlags.InnerWrap));
        if (!CanContinueStrike()) return InterruptedStrike();
        List<IWound> wounds = defenderHaveWounds.CommandSufferDamage(PrepareTargetDamage(damage)).ToList();
        if (!CanContinueStrike()) return InterruptedStrike();
        wounds.AddRange(Weapon.Parent.CommandSufferDamage(selfDamage));
        CheckLodged(wounds);
        wounds.ProcessPassiveWounds();
        Assailant.Body?.SetExertionToMinimumLevel(AssociatedExertion);
        defenderMove.Assailant.Body?.SetExertionToMinimumLevel(defenderMove.AssociatedExertion);
        (Weapon as IConditionDegradingComponent)?.UseCondition(
            new ItemConditionUseContext(ItemConditionUseKind.MeleeAttack, attackRoll[CheckDifficulty], (int)result.Degree));
        return new CombatMoveResult
        {
            MoveWasSuccessful = true,
            AttackerOutcome = attackRoll[CheckDifficulty],
            RecoveryDifficulty = attackRoll[CheckDifficulty].IsPass()
                ? RecoveryDifficultySuccess
                : RecoveryDifficultyFailure,
            WoundsCaused = wounds
        };
    }
}
