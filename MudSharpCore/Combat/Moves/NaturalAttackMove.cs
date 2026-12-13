using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Material;
using MudSharp.Framework.Scheduling;
using MudSharp.Health;
using MudSharp.RPG.Checks;
using MudSharp.Vehicles;

namespace MudSharp.Combat.Moves;

public class NaturalAttackMove : WeaponAttackMove
{
    private readonly Func<bool> _physicalGuard;
    private bool _attackWasAttempted;
    private Outcome _attemptOutcome = Outcome.NotTested;
    private CombatMoveResult InterruptedAttack() => (_physicalGuard is not null || WardExchangeCommitted) && _attackWasAttempted
        ? new CombatMoveResult { AttackerOutcome = _attemptOutcome, RecoveryDifficulty = RecoveryDifficultyFailure }
        : CombatMoveResult.Irrelevant;

    public NaturalAttackMove(ICharacter owner, INaturalAttack attack, ICharacter target, Func<bool> physicalGuard = null) : base(attack.Attack)
    {
        if (target is not null)
        {
            PrimaryTarget = target;
        }

        _physicalGuard = physicalGuard;
        Assailant = owner;
        NaturalAttack = attack;
    }

    protected virtual bool CanContinueAttack() => CanContinueCommand() && (_physicalGuard?.Invoke() ?? true) && CanContinueWardExchange();

    #region Overrides of CombatMoveBase

    public override BuiltInCombatMoveType MoveType => BuiltInCombatMoveType.NaturalWeaponAttack;
    public override string Description => "Attacking with a natural attack";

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
    protected virtual ITraitDefinition AttackCheckTrait => null;
    public override CheckType Check => CheckType.NaturalWeaponAttack;
    public override int Reach => 0; // TODO - natural reach

    public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
    {
		using var commandExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterMove(this);
		if (!CanContinueAttack()) return InterruptedAttack();
		using var hostileAttempt = HostileAttackAdmission.BeginAttempt(Assailant, PrimaryCharacterTarget);
		defenderMove = MagicDefenseMove.Revalidate(defenderMove, this);
		if (!BeginWardExchange(defenderMove) || !CanContinueAttack()) return InterruptedAttack();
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
        if (!CanContinueAttack()) return InterruptedAttack();
		if (!HostileAttackAdmission.TryNotify(Assailant, defenderMove.Assailant as ICharacter,
			CanContinueAttack)) return CombatMoveResult.Irrelevant;
		if (!CanContinueAttack()) return InterruptedAttack();
		UnseenCombatOpening.Consume(Assailant, defenderMove.Assailant as ICharacter);
        _attackWasAttempted = true;
        if (_physicalGuard is not null) MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted();
		var chargeBonus = ChargeOpening.Consume(Assailant, defenderMove.Assailant);
        Dictionary<Difficulty, CheckOutcome> attackRoll = CombatCheck.For(Gameworld, Check)
                                  .CheckAgainstAllDifficulties(Assailant, CheckDifficulty, AttackCheckTrait, defenderMove.Assailant,
                                      Assailant.OffensiveAdvantage + chargeBonus);
        _attemptOutcome = attackRoll[CheckDifficulty].Outcome;
        if (!CanContinueAttack()) return InterruptedAttack();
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
                      Gameworld.CombatMessageManager.GetMessageFor(Assailant, defenderMove.Assailant, null, Attack,
                          MoveType, attackRoll[CheckDifficulty], Bodypart),
                      Bodypart.FullDescription(), TargetBodypart.FullDescription())
                  .Replace("@hand", Bodypart.Alignment.LeftRightOnly().Describe().ToLowerInvariant());
		if (!CanContinueAttack()) return InterruptedAttack();


        if (defenderMove is MagicDefenseMove magicalDefense)
        {
			if (magicalDefense.TryDefend(this, attackRoll[CheckDifficulty], out var magicResult)) return magicResult;
			if (!CanContinueAttack()) return InterruptedAttack();
			defenderMove = new HelplessDefenseMove { Assailant = magicalDefense.Assailant };
        }

        if (defenderMove is HelplessDefenseMove || defenderMove is TooExhaustedMove)
        {
            return ResolveHelplessDefenseMove(defenderMove, attackRoll, defenderHaveWounds, attackEmote);
        }

        WardDefenseMove ward = defenderMove as WardDefenseMove;
        WardResult wardResult = null;
        if (ward != null)
        {
            wardResult = ResolveWard(ward);
			if (!CanContinueAttack()) return InterruptedAttack();
            if (wardResult?.WardSucceeded == true)
            {
                Assailant.OutputHandler.Handle(
                    new EmoteOutput(new Emote($"{attackEmote}{wardResult.WardEmotes}".Fullstop(), Assailant,
                            Assailant, defenderHaveWounds, null, null, wardResult.WardWeapon?.Parent),
                        style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
                return new CombatMoveResult
                {
                    RecoveryDifficulty = RecoveryDifficultyFailure
                };
            }

			defenderMove = SelectWardFallback(ward);
			if (defenderMove is null || !CanContinueAttack()) return InterruptedAttack();
			RecordWardFallback(defenderMove);
			ReportWardPassed(wardResult, defenderMove);
			if (!CanContinueAttack()) return InterruptedAttack();
        }

        if (defenderMove is MagicDefenseMove fallbackMagic)
        {
			if (fallbackMagic.TryDefend(this, attackRoll[CheckDifficulty], out var fallbackResult)) return fallbackResult;
			if (!CanContinueAttack()) return InterruptedAttack();
			return ResolveHelplessDefenseMove(new HelplessDefenseMove { Assailant = fallbackMagic.Assailant }, attackRoll, defenderHaveWounds, attackEmote);
        }

		if (defenderMove is HelplessDefenseMove or TooExhaustedMove)
		{
			return ResolveHelplessDefenseMove(defenderMove, attackRoll, defenderHaveWounds, attackEmote);
		}

        if (defenderMove is DodgeMove dodge)
        {
            return ResolveDodgeMove(defenderMove, dodge, attackRoll, defenderHaveWounds, attackEmote, wardResult);
        }

        if (defenderMove is ParryMove parry)
        {
            return ResolveParryMove(defenderMove, parry, attackRoll, defenderHaveWounds, attackEmote);
        }

        if (defenderMove is BlockMove block)
        {
            return ResolveBlockMove(defenderMove, block, attackRoll, defenderHaveWounds, attackEmote, wardResult);
        }

        throw new NotImplementedException();
    }


    private CombatMoveResult ResolveBlockMove(ICombatMove defenderMove, BlockMove block,
        IReadOnlyDictionary<Difficulty, CheckOutcome> attackRoll,
        IHaveWounds defenderHaveWounds, string attackEmote, WardResult wardResult)
    {
        double targetBonus = Assailant.GetBonusForDefendersFromTargeting();
        Difficulty defenderDifficulty = Attack.Profile.BaseBlockDifficulty.StageUp(block.DifficultStageUps);
        Dictionary<Difficulty, CheckOutcome> blockCheck = CombatCheck.For(Gameworld, defenderMove.Check)
                                  .CheckAgainstAllDifficulties(defenderMove.Assailant, defenderDifficulty,
                                      block.Shield.ShieldType.BlockTrait,
                                      Assailant,
                                      block.Shield.ShieldType.BlockBonus -
                                      defenderMove.Assailant.GetDefensiveAdvantagePenaltyFromTargeting() + targetBonus +
                                                  block.Assailant.DefensiveAdvantage -
                                                  GetPositionPenalty(Assailant.GetFacingFor(defenderMove.Assailant)));
        if (!CanContinueAttack()) return InterruptedAttack();
        block.Assailant.DefensiveAdvantage = 0;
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
            if (!WardWasAttempted) defenderMove.Assailant.SpendStamina(Gameworld.GetStaticDouble("BlockFailureAdditionalStamina"));
        }
        OpposedOutcome result = new(attackRoll, blockCheck, CheckDifficulty, defenderDifficulty);
#if DEBUG
        Console.WriteLine(
            $"NaturalAttackMove Block Outcome: {result.Degree.Describe()} to {result.Outcome.Describe()}");
#endif
        List<IWound> wounds = new();
        List<IWound> selfWounds = new();

        if (result.Outcome == OpposedOutcomeDirection.Proponent ||
            result.Outcome == OpposedOutcomeDirection.Stalemate)
        {
            double finalAngle = Attack.Profile.BaseAngleOfIncidence;
            Tuple<IDamage, IDamage> damages = GetDamagePlusSelfDamage(defenderMove.Assailant, Bodypart, TargetBodypart, null,
                attackRoll[CheckDifficulty], Attack.Profile.DamageType, finalAngle, NaturalAttack, result.Degree);
            IDamage finalDamage = damages.Item1;
            IDamage selfDamage = damages.Item2;

            string blockEmote = Gameworld.CombatMessageManager.GetFailMessageFor(defenderMove.Assailant, Assailant,
                block.Shield.Parent, Attack, block.MoveType, blockCheck[defenderDifficulty], null);
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote(
                        $"{attackEmote}{wardResult?.WardEmotes ?? ""}{string.Format(blockEmote, "", TargetBodypart.FullDescription())}"
                            .Fullstop(), Assailant, Assailant, defenderMove.Assailant, null, block.Shield.Parent,
                        wardResult?.WardWeapon?.Parent), style: OutputStyle.CombatMessage,
                    flags: OutputFlags.InnerWrap));
            selfWounds.AddRange(ProcessWardFreeAttack(Assailant, defenderMove.Assailant, wardResult));
            if (!CanContinueAttack()) return InterruptedAttack();
            wounds.AddRange(defenderHaveWounds.CommandSufferDamage(PrepareTargetDamage(finalDamage)));
            if (!CanContinueAttack()) return InterruptedAttack();
            selfWounds.AddRange(Assailant.CommandSufferDamage(selfDamage));
            if (!CanContinueAttack()) return InterruptedAttack();
            wounds.AddRange(block.Shield.Parent.CommandSufferDamage(finalDamage));
            wounds.ProcessPassiveWounds();
            selfWounds.ProcessPassiveWounds();
        }
        else
        {
            string blockEmote = Gameworld.CombatMessageManager.GetMessageFor(defenderMove.Assailant, Assailant,
                block.Shield.Parent, Attack, block.MoveType, blockCheck[defenderDifficulty], Bodypart);
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote($"{attackEmote}{wardResult?.WardEmotes ?? ""}{blockEmote}".Fullstop(), Assailant,
                        Assailant,
                        defenderMove.Assailant, null, block.Shield.Parent, wardResult?.WardWeapon?.Parent),
                    style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
            selfWounds.AddRange(ProcessWardFreeAttack(Assailant, defenderMove.Assailant, wardResult));

            // The blocking shield itself may still suffer damage
            double angleMultiplier = 0.0;
            switch (result.Degree)
            {
                case OpposedOutcomeDegree.None:
                    angleMultiplier = 1;
                    break;
                case OpposedOutcomeDegree.Marginal:
                    angleMultiplier = 0.95;
                    break;
                case OpposedOutcomeDegree.Minor:
                    angleMultiplier = 0.9;
                    break;
                case OpposedOutcomeDegree.Moderate:
                    angleMultiplier = 0.85;
                    break;
                case OpposedOutcomeDegree.Major:
                    angleMultiplier = 0.8;
                    break;
                case OpposedOutcomeDegree.Total:
                    angleMultiplier = 0.75;
                    break;
            }

            double finalAngle = Attack.Profile.BaseAngleOfIncidence * angleMultiplier;

            Tuple<IDamage, IDamage> damages = GetDamagePlusSelfDamage(defenderMove.Assailant, Bodypart, null,
                block.Shield.Parent.Material as ISolid, attackRoll[CheckDifficulty], Attack.Profile.DamageType,
                finalAngle,
                NaturalAttack, result.Degree);
            IDamage finalDamage = damages.Item1;
            IDamage selfDamage = damages.Item2;
            if (!CanContinueAttack()) return InterruptedAttack();
            wounds.AddRange(block.Shield.Parent.CommandSufferDamage(finalDamage));
            if (!CanContinueAttack()) return InterruptedAttack();
            selfWounds.AddRange(Assailant.CommandSufferDamage(selfDamage));
            wounds.ProcessPassiveWounds();
            selfWounds.ProcessPassiveWounds();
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
        (block.Shield as IConditionDegradingComponent)?.UseCondition(
            new ItemConditionUseContext(ItemConditionUseKind.ShieldBlock, blockCheck[defenderDifficulty],
                (int)result.Degree));
        return new CombatMoveResult
        {
            MoveWasSuccessful = result.Outcome == OpposedOutcomeDirection.Proponent,
            AttackerOutcome = attackRoll[CheckDifficulty],
            DefenderOutcome = blockCheck[defenderDifficulty],
            RecoveryDifficulty = recovery,
            WoundsCaused = wounds,
            SelfWoundsCaused = selfWounds
        };
    }

    private CombatMoveResult ResolveParryMove(ICombatMove defenderMove, ParryMove parry,
        IReadOnlyDictionary<Difficulty, CheckOutcome> attackRoll,
        IHaveWounds defenderHaveWounds, string attackEmote)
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
        if (!CanContinueAttack()) return InterruptedAttack();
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
            $"NaturalAttackMove Parry Outcome: {result.Degree.Describe()} to {result.Outcome.Describe()}");
#endif
        List<IWound> wounds = new();
        List<IWound> selfWounds = new();

        if (result.Outcome == OpposedOutcomeDirection.Proponent ||
            result.Outcome == OpposedOutcomeDirection.Stalemate)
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
            // TODO

            double finalAngle = Attack.Profile.BaseAngleOfIncidence * angleMultiplier;
            Tuple<IDamage, IDamage> damages = GetDamagePlusSelfDamage(defenderMove.Assailant, Bodypart, TargetBodypart, null,
                attackRoll[CheckDifficulty], Attack.Profile.DamageType, finalAngle, NaturalAttack, result.Degree);
            IDamage finalDamage = damages.Item1;
            IDamage selfDamage = damages.Item2;

            string parryEmote = Gameworld.CombatMessageManager.GetFailMessageFor(defenderMove.Assailant, Assailant,
                parry.Weapon.Parent, Attack, parry.MoveType, parryCheck[defenderDifficulty], Bodypart);
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote(
                        $"{attackEmote}{string.Format(parryEmote, Bodypart.FullDescription(), TargetBodypart.FullDescription())}!",
                        Assailant, Assailant, defenderMove.Assailant, null, parry.Weapon.Parent),
                    style: OutputStyle.CombatMessage,
                    flags: OutputFlags.InnerWrap));
            if (!CanContinueAttack()) return InterruptedAttack();
            wounds.AddRange(defenderHaveWounds.CommandSufferDamage(PrepareTargetDamage(finalDamage)));
            if (!CanContinueAttack()) return InterruptedAttack();
            selfWounds.AddRange(Assailant.CommandSufferDamage(selfDamage));
            if (!CanContinueAttack()) return InterruptedAttack();
            wounds.AddRange(parry.Weapon.Parent.CommandSufferDamage(finalDamage));
            wounds.ProcessPassiveWounds();
            selfWounds.ProcessPassiveWounds();
        }
        else
        {
            string parryEmote = Gameworld.CombatMessageManager.GetMessageFor(defenderMove.Assailant, Assailant,
                parry.Weapon.Parent, Attack, parry.MoveType, parryCheck[defenderDifficulty], Bodypart);
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote(
                        $"{attackEmote}{string.Format(parryEmote, Bodypart.FullDescription(), TargetBodypart.FullDescription())}"
                            .Fullstop(), Assailant, Assailant,
                        defenderMove.Assailant, null, parry.Weapon.Parent), style: OutputStyle.CombatMessage,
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

            Tuple<IDamage, IDamage> damages = GetDamagePlusSelfDamage(defenderMove.Assailant, Bodypart, null,
                parry.Weapon.Parent.Material as ISolid, attackRoll[CheckDifficulty], Attack.Profile.DamageType,
                finalAngle,
                NaturalAttack, result.Degree);
            IDamage finalDamage = damages.Item1;
            IDamage selfDamage = damages.Item2;
            if (!CanContinueAttack()) return InterruptedAttack();
            wounds.AddRange(parry.Weapon.Parent.CommandSufferDamage(finalDamage));
            if (!CanContinueAttack()) return InterruptedAttack();
            selfWounds.AddRange(Assailant.CommandSufferDamage(selfDamage));
            wounds.ProcessPassiveWounds();
            selfWounds.ProcessPassiveWounds();

            if (!Assailant.State.HasFlag(CharacterState.Dead) && !parry.Weapon.Parent.Destroyed &&
                result.Degree == OpposedOutcomeDegree.Total)
            {
                if (!defenderMove.Assailant.CombatSettings.ForbiddenIntentions.HasFlag(
                        CombatMoveIntentions.Advantage))
                {
                    //If our parry was a total success, give defense penalty to target that got parried
                    //based on outcome of a second parry check.
                    Assailant.DefensiveAdvantage -= (int)Gameworld.GetCheck(defenderMove.Check)
                                                                  .Check(defenderMove.Assailant,
                                                                      defenderMove.CheckDifficulty,
                                                                      parry.Weapon.WeaponType.ParryTrait,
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
        (parry.Weapon as IConditionDegradingComponent)?.UseCondition(
            new ItemConditionUseContext(ItemConditionUseKind.Parry, parryCheck[defenderDifficulty],
                (int)result.Degree));
        return new CombatMoveResult
        {
            MoveWasSuccessful = result.Outcome == OpposedOutcomeDirection.Proponent,
            AttackerOutcome = attackRoll[CheckDifficulty],
            DefenderOutcome = parryCheck[defenderDifficulty],
            RecoveryDifficulty = attackRoll[CheckDifficulty].IsPass()
                ? RecoveryDifficultySuccess
                : RecoveryDifficultyFailure,
            WoundsCaused = wounds,
            SelfWoundsCaused = selfWounds
        };
    }

    private CombatMoveResult ResolveDodgeMove(ICombatMove defenderMove, DodgeMove dodge,
        IReadOnlyDictionary<Difficulty, CheckOutcome> attackRoll,
        IHaveWounds defenderHaveWounds, string attackEmote, WardResult wardResult)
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
        if (!CanContinueAttack()) return InterruptedAttack();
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
            $"NaturalAttackMove Dodge Outcome: {result.Degree.Describe()} to {result.Outcome.Describe()}");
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
            IBodypart bodypart = defenderMove.Assailant.Body.RandomBodyPartGeometry(Attack.Orientation, Alignment,
                Assailant.GetFacingFor(defenderMove.Assailant, true));

            Tuple<IDamage, IDamage> damages = GetDamagePlusSelfDamage(defenderMove.Assailant, Bodypart, bodypart, null,
                attackRoll[CheckDifficulty], Attack.Profile.DamageType, finalAngle, NaturalAttack, result.Degree);
            IDamage finalDamage = damages.Item1;
            IDamage selfDamage = damages.Item2;

            string dodgeEmote = Gameworld.CombatMessageManager.GetFailMessageFor(defenderMove.Assailant, Assailant,
                null, Attack,
                dodge.MoveType, dodgeCheck[defenderDifficulty], Bodypart);
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote(
                        $"{attackEmote}{wardResult?.WardEmotes ?? ""}{string.Format(dodgeEmote, Bodypart.FullDescription(), bodypart.FullDescription())}"
                            .Fullstop(),
                        Assailant, Assailant, defenderMove.Assailant, null, null, wardResult?.WardWeapon?.Parent),
                    style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
            if (echoSlipped)
            {
                defenderMove.Assailant.OutputHandler.Handle(new EmoteOutput(new Emote("@ slip|slips and fall|falls to the ground while dodging!", defenderMove.Assailant)));
            }
            selfWounds.AddRange(ProcessWardFreeAttack(Assailant, defenderMove.Assailant, wardResult));
            if (!CanContinueAttack()) return InterruptedAttack();
            wounds.AddRange(defenderHaveWounds.CommandSufferDamage(PrepareTargetDamage(finalDamage)));
            if (!CanContinueAttack()) return InterruptedAttack();
            selfWounds.AddRange(Assailant.CommandSufferDamage(selfDamage));
            wounds.ProcessPassiveWounds();
            selfWounds.ProcessPassiveWounds();
        }
        else
        {
            string dodgeEmote = Gameworld.CombatMessageManager.GetMessageFor(defenderMove.Assailant, Assailant, null,
                Attack, dodge.MoveType, dodgeCheck[defenderDifficulty], Bodypart);
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote($"{attackEmote}{wardResult?.WardEmotes ?? ""}{dodgeEmote}".Fullstop(), Assailant,
                        Assailant,
                        defenderMove.Assailant, null, null, wardResult?.WardWeapon?.Parent),
                    style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
            selfWounds.AddRange(ProcessWardFreeAttack(Assailant, defenderMove.Assailant, wardResult));
            selfWounds.ProcessPassiveWounds();

            if (!Assailant.State.HasFlag(CharacterState.Dead) && result.Degree == OpposedOutcomeDegree.Total)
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

    protected CombatMoveResult ResolveHelplessDefenseMove(ICombatMove defenderMove,
        IReadOnlyDictionary<Difficulty, CheckOutcome> attackRoll,
        IHaveWounds defenderHaveWounds, string attackEmote)
    {
        WorsenCombatPosition(defenderMove.Assailant, Assailant);
        OpposedOutcome result = new(attackRoll[CheckDifficulty], Outcome.NotTested);
#if DEBUG
        Console.WriteLine(
            $"NaturalAttackMove HelplessDefenseMove Outcome: {result.Degree.Describe()} to {result.Outcome.Describe()}");
#endif
        double finalAngle = Attack.Profile.BaseAngleOfIncidence;
        Tuple<IDamage, IDamage> damages = GetDamagePlusSelfDamage(defenderMove.Assailant, Bodypart, TargetBodypart, null,
            attackRoll[CheckDifficulty],
            Attack.Profile.DamageType, finalAngle, NaturalAttack, result.Degree);
        IDamage finalDamage = damages.Item1;
        IDamage selfDamage = damages.Item2;

        Assailant.OutputHandler.Handle(
            new EmoteOutput(
                new Emote($"{attackEmote}, and #1 %1|are|is struck on &1's {TargetBodypart.FullDescription()}!",
                    Assailant,
                    Assailant, defenderMove.Assailant), style: OutputStyle.CombatMessage,
                flags: OutputFlags.InnerWrap));
        if (!CanContinueAttack()) return InterruptedAttack();
        List<IWound> wounds = defenderHaveWounds.CommandSufferDamage(PrepareTargetDamage(finalDamage)).ToList();
        if (!CanContinueAttack()) return InterruptedAttack();
        IEnumerable<IWound> selfWounds = Assailant.CommandSufferDamage(selfDamage);
        wounds.ProcessPassiveWounds();
        selfWounds.ProcessPassiveWounds();
        Assailant.Body?.SetExertionToMinimumLevel(AssociatedExertion);
        defenderMove.Assailant.Body?.SetExertionToMinimumLevel(defenderMove.AssociatedExertion);
        return new CombatMoveResult
        {
            MoveWasSuccessful = result.Outcome == OpposedOutcomeDirection.Proponent,
            AttackerOutcome = attackRoll[CheckDifficulty],
            RecoveryDifficulty = attackRoll[CheckDifficulty].IsPass()
                ? RecoveryDifficultySuccess
                : RecoveryDifficultyFailure,
            WoundsCaused = wounds,
            SelfWoundsCaused = selfWounds
        };
    }

    #endregion
}
