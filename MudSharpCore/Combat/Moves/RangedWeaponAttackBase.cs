using ExpressionEngine;
using MudSharp.Body;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.GameItems;
using MudSharp.RPG.Checks;
using MudSharp.Vehicles;
using MudSharp.RPG.Law;

namespace MudSharp.Combat.Moves;

public abstract class RangedWeaponAttackBase : CombatMoveBase, IRangedWeaponAttackMove
{
    protected RangedWeaponAttackBase(ICharacter assailant, IPerceiver target, IRangedWeapon weapon)
    {
        Assailant = assailant;
        if (target is ICharacter tch)
        {
            _characterTargets.Add(tch);
        }

        if (target != null)
        {
            _targets.Add(target);
        }

        Weapon = weapon;
    }

    private void DetermineTargetBodypart(IHaveABody target, Outcome outcome)
    {
        if (target.Body == null)
        {
            return;
        }

        if (Assailant.TargettedBodypart is not null && !target.Body.Bodyparts.Contains(Assailant.TargettedBodypart))
        {
            Assailant.TargettedBodypart = null;
        }

        if (Assailant.TargettedBodypart == null || Assailant.MeleeRange)
        {
            TargetBodypart = target.Body.RandomBodyPartGeometry(Orientation.Centre, Alignment.Front, Facing.Front);
            return;
        }

        switch (outcome)
        {
            case Outcome.MinorPass:
                TargetBodypart =
                    target.Body.RandomBodyPartGeometry(
                        Assailant.TargettedBodypart.Orientation.RaiseUp(Dice.Roll(1, 2) == 1 ? 1 : -1),
                        Assailant.TargettedBodypart.Alignment, Facing.Front);
                return;
            case Outcome.Pass:
                TargetBodypart =
                    target.Body.RandomBodyPartGeometry(Assailant.TargettedBodypart.Orientation,
                        Assailant.TargettedBodypart.Alignment, Facing.Front);
                return;
            case Outcome.MajorPass:
                TargetBodypart = Assailant.TargettedBodypart;
                return;
            default:
                TargetBodypart = target.Body.RandomBodyPartGeometry(Orientation.Centre, Alignment.Front, Facing.Front);
                return;
        }
    }

    private double GetPenaltyForTargeting(IBody target, int range)
    {
        if (Assailant.TargettedBodypart == null || target?.Bodyparts.Any() != true)
        {
            return 0.0;
        }

        if (Assailant.MeleeRange)
        {
            return 0.0;
        }

        double averageChance = target.Bodyparts.Average(x => x.RelativeHitChance);
        double targetChance = Assailant.TargettedBodypart.RelativeHitChance;
        double targetPenalty = TargetExpression.EvaluateDoubleWith(("range", range), ("average", averageChance),
            ("chance", targetChance));
#if DEBUG
        Console.WriteLine(
            $"Target Range Penalty r{range} a{averageChance} c{targetChance}: {targetPenalty}");
#endif
        return targetPenalty;
    }

    private static Expression _targetExpression;

    public static Expression TargetExpression => _targetExpression ??= new Expression(Futuremud.Games.First()
        .GetStaticConfiguration("RangedCombatTargetBodypartExpression"));

    public bool SuppressAttackMessage { get; init; }

    protected abstract BuiltInCombatMoveType MoveType { get; }

    public IRangedWeapon Weapon { get; set; }

    public IBodypart TargetBodypart { get; set; }

    public override ExertionLevel AssociatedExertion => ExertionLevel.Heavy;

    public override double StaminaCost => IsApproachReaction ? (_approachShotCommitted ? _approachShotCost : 0.0) : ShotStaminaCost(Weapon);

	internal static double ShotStaminaCost(IRangedWeapon weapon) =>
		weapon is IFirearm firearm ? firearm.EffectiveStaminaToFire : weapon.WeaponType.StaminaToFire;

	private bool _shotAdmissionRefused;
	private bool _approachShotCommitted;
	private double _approachShotCost;
	private IEmoteOutput _pendingReactionMessage;
	protected bool IsApproachReaction { get; private set; }
	internal IRangedWeapon ApproachReactionWeapon { get; private set; }
	internal IBody ApproachReactionBody { get; private set; }
	protected virtual double ApproachMovementCost => 0.0;
	internal CombatMoveResult ApproachShotResult { get; private set; }
	internal bool ApproachShotCommitted => _approachShotCommitted;
	public override bool UsesStaminaWithResult(CombatMoveResult result) => IsApproachReaction
		? _approachShotCommitted || ApproachMovementCost > 0.0
		: !_shotAdmissionRefused && base.UsesStaminaWithResult(result);

	internal void BeginApproachShot()
	{
		IsApproachReaction = true;
		ApproachReactionWeapon = Weapon;
		ApproachReactionBody = Assailant.Body;
		_approachShotCost = ShotStaminaCost(Weapon);
		_approachShotCommitted = false;
		_pendingReactionMessage = null;
		ApproachShotResult = null;
	}

	internal void ResolveApproachShot(Func<ICombatMove> response, Func<bool> admission, ICombatMove owner = null,
		double committedMovementCost = 0.0)
	{
		bool CanFire() => Assailant.CanSpendStamina(ApproachMovementCost + committedMovementCost + _approachShotCost) && admission();
		ApproachShotResult = owner is null
			? MudSharp.NPC.AI.CommandExecutionScope.ResolveIndependentReaction(this, response, CanFire)
			: MudSharp.NPC.AI.CommandExecutionScope.ResolveOwnedShot(owner, this, response, CanFire);
		if (!_approachShotCommitted && owner is null) Assailant.Send("You lose the shot.");
	}

	private bool FireWeapon(ICharacter actor, IPerceiver target, Outcome shotOutcome, Outcome coverOutcome,
		OpposedOutcome defenseOutcome, IBodypart bodypart, IEmoteOutput defenseEmote, IPerceiver originalTarget)
	{
		// Message constructors in the arguments can execute authored eligibility before this call.
		if (!CanContinueCommand() || FiringPositionRefused()) return false;
		var aim = actor.Aim;
		var targetedPart = actor.TargettedBodypart;
		var aimLoss = Weapon is IFirearm firearm ? firearm.EffectiveAimLoss : Weapon.WeaponType.AimBonusLostPerShot;
		if (!CanContinueCommand()) return false;
		Weapon.Fire(actor, target, shotOutcome, coverOutcome, defenseOutcome, bodypart, defenseEmote, originalTarget);
		if (IsApproachReaction)
		{
			_approachShotCommitted = MudSharp.NPC.AI.CommandExecutionScope.RangedShotCommitted;
			if (!_approachShotCommitted) return false;
			if (_pendingReactionMessage is { } message) Assailant.OutputHandler.Handle(message);
		}
		if (HostileAttackAdmission.ShotRefusedBeforeCommit)
		{
			_shotAdmissionRefused = true;
			return false;
		}
		if (MudSharp.NPC.AI.CommandExecutionScope.RejectedBeforeCommit) return false;
		if (aim is not null && ReferenceEquals(actor.Aim, aim))
		{
			if (targetedPart is not null) aim.AimPercentage = 0;
			else aim.AimPercentage -= shotOutcome == Outcome.MajorPass ? 0.66 * aimLoss : aimLoss;
		}
		return true;
	}

	private bool FiringPositionRefused()
	{
		if (!Weapon.ReadyToFire || Weapon.WhyCannotFireFromPosition(Assailant) is not { } reason)
		{
			return false;
		}

		_shotAdmissionRefused = true;
		if (!IsApproachReaction)
		{
			Assailant.Send(reason);
		}

		return true;
	}

    public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
    {
		using var commandExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterMove(this);
		_shotAdmissionRefused = false;
		if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
		var reactionTarget = IsApproachReaction ? PrimaryTarget : null;
		using var hostileAttempt = HostileAttackAdmission.BeginAttempt(Assailant,
			IsApproachReaction ? reactionTarget as ICharacter : CharacterTargets.FirstOrDefault());
		defenderMove = MagicDefenseMove.Revalidate(defenderMove, this);
		if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
        IPerceiver target = IsApproachReaction ? reactionTarget : CharacterTargets.FirstOrDefault() ?? _targets.FirstOrDefault();
		if (FiringPositionRefused()) return CombatMoveResult.Irrelevant;
        if (Weapon.ReadyToFire && !Weapon.CanFire(Assailant, target))
        {
            _shotAdmissionRefused = true;
            if (!IsApproachReaction) Assailant.Send(Weapon.WhyCannotFire(Assailant, target));
            return new CombatMoveResult
            {
                RecoveryDifficulty = RecoveryDifficultyFailure,
                AttackerOutcome = Outcome.NotTested,
                DefenderOutcome = Outcome.NotTested
            };
        }

		if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
        if (target == null)
        {
            if (!FireWeapon(Assailant, null, Outcome.NotTested, Outcome.NotTested,
                new OpposedOutcome(Outcome.NotTested, Outcome.NotTested), null, null, null)) return CombatMoveResult.Irrelevant;
            return new CombatMoveResult
            {
                MoveWasSuccessful = true,
                RecoveryDifficulty = RecoveryDifficultySuccess,
                AttackerOutcome = Outcome.NotTested,
                DefenderOutcome = Outcome.NotTested
            };
        }

		if (Assailant.Location.RouteDefinition is not null || target.Location?.RouteDefinition is not null)
		{
			var spatialRange = Assailant.RoomEquivalentDistanceBetween(target);
			var effectiveRange = Weapon is IFirearm firearm
				? firearm.EffectiveRangeInRooms
				: (int)Weapon.WeaponType.DefaultRangeInRooms;
			if (spatialRange < 0.0 || spatialRange > effectiveRange)
			{
				Assailant.OutputHandler.Send("Your target is no longer within the effective range of that weapon.");
				Assailant.Aim?.ReleaseEvents();
				return new CombatMoveResult
				{
					MoveWasSuccessful = false,
					RecoveryDifficulty = RecoveryDifficultyFailure,
					AttackerOutcome = Outcome.NotTested,
					DefenderOutcome = Outcome.NotTested
				};
			}
        }

        IHaveABody targetHb = target as IHaveABody;
        int range = Assailant.DistanceBetween(target, 10);
        ICheck check = Gameworld.GetCheck(Weapon.WeaponType.FireCheck);
        Difficulty difficulty = Assailant.GetDifficultyForTool(Weapon.Parent, Weapon.WeaponType.BaseAimDifficulty)
                                  .StageUp(Assailant.TargettedBodypart != null ? 1 : 0);

        //Shot might be harder based on how cluttered the environment is
        double visionModifiers = GetSpottingModifier(target.Location.Terrain(Assailant).SpotDifficulty);

        //Shot might be harder based on how dark the target environment is
        Difficulty illuminationDifficulty = Assailant.IlluminationSightDifficulty(target.Location);
        visionModifiers += GetSpottingModifier(illuminationDifficulty);

        ICharacter targetAsCharacter = target as ICharacter;
		var effectiveCover = targetAsCharacter is null
			? null
			: VehicleCombatService.Instance.ResolveEffectiveRangedCover(Assailant, targetAsCharacter);
        Difficulty coverDifficulty = Difficulty.Automatic;
        bool bUseCover = true;

        //If target is unconscious and shooter is in the same room and there are no other people attacking shooter, shooter can ICly bypass cover
        //under the assumption that they walk around it due to no one stopping them, assuming the shooter is upright
		if (Assailant.ColocatedWith(target) && (targetAsCharacter?.State.HasFlag(CharacterState.Unconscious) ??
                                                      false)
                                                  && Assailant.PositionState.CompareTo(PositionStanding.Instance) ==
                                                  PositionHeightComparison.Equivalent)
        {
            if (Assailant.Combat?.Combatants.All(x => x.CombatTarget != Assailant || x == target) != true)
            {
                bUseCover = false;
            }
        }

        if (bUseCover)
        {
			coverDifficulty = effectiveCover?.Cover.MinimumRangedDifficulty ?? target.Cover?.Cover.MinimumRangedDifficulty ?? difficulty;
			if (effectiveCover is not null || target.Cover is not null)
            {
                coverDifficulty = coverDifficulty.StageDown((int)Weapon.WeaponType.CoverBonus);
            }

            if (coverDifficulty < difficulty)
            {
                coverDifficulty = difficulty;
            }
        }

        double positionBonus = 0.0;
        //StageUp (or down) based on the size of the target.
        if (targetHb.Body != null)
        {
            positionBonus = GetSizeDifficulty(targetHb.Body.SizeStanding);
			if (!Assailant.ColocatedWith(target))
            //When firing across distances, the target's posture can inflict penalties. 
            {
                positionBonus += GetTargetPositionDifficulty(targetHb.Body.PositionState);
            }
        }
        else if (target is IGameItem)
        {
            IGameItem targetItem = target as IGameItem;
            positionBonus += GetSizeDifficulty(targetItem.Size);
        }

        double noPressureBonus = 0.0;
        // Shots are easier when you're not under pressure
        if (Assailant.Combat == null)
        {
            noPressureBonus = Gameworld.GetStaticDouble("NoPressureBonus");
        }

        Tuple<CheckOutcome, CheckOutcome> results = null;
        if (Weapon.ReadyToFire == false)
        {
            //Don't do the check if trying to fire an empty weapon. This would be expoitable for free
            //skillups.
            CheckOutcome failOutcome = new() { Outcome = Outcome.MajorFail };
            results = new Tuple<CheckOutcome, CheckOutcome>(failOutcome, failOutcome);
        }
        else
        {
            if (Assailant == target)
            {
                if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
                results = check.MultiDifficultyCheck(Assailant, Difficulty.Automatic, coverDifficulty, target,
                    Weapon.WeaponType.FireTrait);
            }
            else
            {
                var accuracy = Weapon.WeaponType.AccuracyBonusExpression.EvaluateWith(Assailant, Weapon.WeaponType.FireTrait,
                    values: [("quality", (int)Weapon.Parent.Quality), ("range", range),
                        ("inmelee", Assailant.MeleeRange ? 1 : 0), ("aim", Assailant.Aim?.AimPercentage ?? 0)]);
                var enhancementBonus = 0.0;
                foreach (var enhancement in Weapon.Parent.EffectsOfType<IMagicWeaponEnhancementEffect>().ToArray())
                {
                    if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
                    var applies = enhancement.AppliesToWeaponAttack(Assailant, target, Weapon.Parent);
                    if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
                    if (applies && Weapon.Parent.EffectsOfType<IMagicWeaponEnhancementEffect>().Any(x => ReferenceEquals(x, enhancement)))
                        enhancementBonus += enhancement.AttackCheckBonus;
                }
                if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
                results = check.MultiDifficultyCheck(Assailant, difficulty, coverDifficulty, target,
                    Weapon.WeaponType.FireTrait,
                    // Bonuses
                    accuracy +
                    ((Weapon as IFirearm)?.EffectiveAccuracyBonus ?? 0.0) +
                    enhancementBonus +
                    GetPenaltyForTargeting(targetHb.Body, range) +
                    noPressureBonus +
                    positionBonus +
                    visionModifiers
                );
            }
        }

        if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
        DetermineTargetBodypart(targetHb, results.Item1);
        if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;

        if (!SuppressAttackMessage)
        {
            string emote =
                string.Format(results.Item1.IsPass()
                    ? Gameworld.CombatMessageManager.GetMessageFor(Assailant, target, Weapon.Parent, null,
                        MoveType, results.Item1, null)
                    : Gameworld.CombatMessageManager.GetFailMessageFor(Assailant, target, Weapon.Parent, null,
                        MoveType, results.Item1, null), Weapon.FireVerbForEchoes);
            var output = new EmoteOutput(new Emote(emote, Assailant, Assailant, target, Weapon.Parent),
                style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap);
            if (IsApproachReaction) _pendingReactionMessage = output;
            else Assailant.OutputHandler.Handle(output);
        }

        if (results.Item1.IsFail())
        {
            if (!FireWeapon(Assailant, target, results.Item1, results.Item2,
                new OpposedOutcome(Outcome.Fail, Outcome.Pass), null, null, target)) return CombatMoveResult.Irrelevant;
            return new CombatMoveResult
            {
                RecoveryDifficulty = RecoveryDifficultyFailure,
                AttackerOutcome = results.Item1.Outcome,
                DefenderOutcome = Outcome.NotTested
            };
        }

        if (defenderMove is MagicDefenseMove magicalDefense)
        {
			using var scope = new MagicDefenseDamageScope(this, magicalDefense);
			var stopped = magicalDefense.TryDefend(this, results.Item1, out var magicResult);
			if (!FireWeapon(Assailant, target, results.Item1, results.Item2,
				stopped ? new OpposedOutcome(Outcome.Fail, Outcome.Pass) : new OpposedOutcome(results.Item1, Outcome.NotTested),
				TargetBodypart, null, target)) return CombatMoveResult.Irrelevant;
			return scope.Finish(stopped ? magicResult : new CombatMoveResult { MoveWasSuccessful = true,
				RecoveryDifficulty = RecoveryDifficultySuccess, AttackerOutcome = results.Item1.Outcome });
        }

        if (defenderMove == null || defenderMove is HelplessDefenseMove || defenderMove is TooExhaustedMove)
        {
            if (!FireWeapon(Assailant, target, results.Item1, results.Item2,
                new OpposedOutcome(results.Item1, Outcome.NotTested), TargetBodypart, null, target)) return CombatMoveResult.Irrelevant;
            return new CombatMoveResult
            {
                MoveWasSuccessful = true,
                RecoveryDifficulty = RecoveryDifficultyFailure,
                AttackerOutcome = results.Item1.Outcome,
                DefenderOutcome = Outcome.NotTested
            };
        }

        ICharacter targetChar = (ICharacter)target;

        if (targetChar is not null)
        {
            if (!Assailant.IsLawfulEnforcementActionAgainst(targetChar, CrimeTypes.AssaultWithADeadlyWeapon))
            {
                CrimeExtensions.CheckPossibleCrimeAllAuthorities(Assailant, CrimeTypes.AssaultWithADeadlyWeapon, targetChar,
                    null, "");
            }
        }
        else
        {
            CrimeExtensions.CheckPossibleCrimeAllAuthorities(Assailant, CrimeTypes.Vandalism, null, (IGameItem)target,
                "");
        }

        if (defenderMove is DodgeRangeMove dodge)
        {
            CheckOutcome dodgeResult = Gameworld.GetCheck(dodge.Check).Check(targetChar, Weapon.BaseDodgeDifficulty, Assailant);
            OpposedOutcome opposed = new(results.Item1, dodgeResult);
            if (opposed.Outcome == OpposedOutcomeDirection.Proponent ||
                opposed.Outcome == OpposedOutcomeDirection.Stalemate)
            {
                if (!FireWeapon(Assailant, target, results.Item1, results.Item2, opposed, TargetBodypart, new EmoteOutput(
                    new Emote(
                        Gameworld.CombatMessageManager.GetFailMessageFor(targetChar, Assailant, Weapon.Parent, null,
                            BuiltInCombatMoveType.DodgeRange, dodgeResult, TargetBodypart), target,
                        target, Assailant, Weapon.Parent), style: OutputStyle.CombatMessage,
                    flags: OutputFlags.InnerWrap), target)) return CombatMoveResult.Irrelevant;
                return new CombatMoveResult
                {
                    MoveWasSuccessful = true,
                    RecoveryDifficulty = RecoveryDifficultyFailure,
                    AttackerOutcome = results.Item1.Outcome,
                    DefenderOutcome = dodgeResult.Outcome
                };
            }

            if (!FireWeapon(Assailant, target, results.Item1, results.Item2, opposed, TargetBodypart, new EmoteOutput(
                new Emote(
                    Gameworld.CombatMessageManager.GetMessageFor(targetChar, Assailant, Weapon.Parent, null,
                        BuiltInCombatMoveType.DodgeRange, dodgeResult, TargetBodypart), target,
                    target, Assailant, Weapon.Parent), style: OutputStyle.CombatMessage,
                flags: OutputFlags.InnerWrap), target)) return CombatMoveResult.Irrelevant;
            return new CombatMoveResult
            {
                RecoveryDifficulty = RecoveryDifficultyFailure,
                AttackerOutcome = results.Item1.Outcome,
                DefenderOutcome = dodgeResult.Outcome
            };
        }

        if (defenderMove is BlockMove block)
        {
            CheckOutcome blockResult = Gameworld.GetCheck(block.Check).Check(targetChar, block.CheckDifficulty, Assailant);
            OpposedOutcome opposed = new(results.Item1, blockResult);
            if (opposed.Outcome == OpposedOutcomeDirection.Proponent)
            {
                if (!FireWeapon(Assailant, target, results.Item1, results.Item2, opposed, TargetBodypart, new EmoteOutput(
                    new Emote(
                        Gameworld.CombatMessageManager.GetFailMessageFor(targetChar, Assailant, Weapon.Parent,
                            null, BuiltInCombatMoveType.BlockRange, blockResult, TargetBodypart),
                        target, target, Assailant, Weapon.Parent, block.Shield.Parent),
                    style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap), target)) return CombatMoveResult.Irrelevant;
                (block.Shield as IConditionDegradingComponent)?.UseCondition(
                    new ItemConditionUseContext(ItemConditionUseKind.ShieldBlock, blockResult, (int)opposed.Degree));
                return new CombatMoveResult
                {
                    MoveWasSuccessful = true,
                    RecoveryDifficulty = RecoveryDifficultyFailure,
                    AttackerOutcome = results.Item1.Outcome,
                    DefenderOutcome = blockResult.Outcome
                };
            }


            if (!FireWeapon(Assailant, block.Shield.Parent, results.Item1, results.Item2, opposed, TargetBodypart,
                new EmoteOutput(
                    new Emote(
                        Gameworld.CombatMessageManager.GetMessageFor(targetChar, Assailant, Weapon.Parent, null,
                            BuiltInCombatMoveType.BlockRange,
                            blockResult, TargetBodypart), target,
                        target, Assailant, Weapon.Parent, block.Shield.Parent),
                    style: OutputStyle.CombatMessage,
                    flags: OutputFlags.InnerWrap), target)) return CombatMoveResult.Irrelevant;
            (block.Shield as IConditionDegradingComponent)?.UseCondition(
                new ItemConditionUseContext(ItemConditionUseKind.ShieldBlock, blockResult, (int)opposed.Degree));
            return new CombatMoveResult
            {
                RecoveryDifficulty = RecoveryDifficultyFailure,
                AttackerOutcome = results.Item1.Outcome,
                DefenderOutcome = blockResult.Outcome
            };
        }

        throw new NotImplementedException("Unknown defenderMove in RangedWeaponAttackBase: " +
                                          defenderMove.Description);
    }

    //This returns baseline modifiers to making the shot based on how hard it is to spot in the
    //terrain, based on lighting and vision
    //Return a positive # since it will be used in a StageUp call
    public double GetSpottingModifier(Difficulty spottingDifficulty)
    {
        switch (spottingDifficulty)
        {
            case Difficulty.Hard:
                return StandardCheck.BonusesPerDifficultyLevel * -1;
            case Difficulty.VeryHard:
                return StandardCheck.BonusesPerDifficultyLevel * -2;
            case Difficulty.ExtremelyHard:
                return StandardCheck.BonusesPerDifficultyLevel * -3;
            case Difficulty.Insane:
                return StandardCheck.BonusesPerDifficultyLevel * -4;
            default:
                return 0;
        }
    }

    public double GetSizeDifficulty(SizeCategory size)
    {
        switch (size)
        {
            case SizeCategory.Nanoscopic:
                return StandardCheck.BonusesPerDifficultyLevel * -6;
            case SizeCategory.Microscopic:
                return StandardCheck.BonusesPerDifficultyLevel * -5;
            case SizeCategory.Miniscule:
                return StandardCheck.BonusesPerDifficultyLevel * -4;
            case SizeCategory.Tiny:
                return StandardCheck.BonusesPerDifficultyLevel * -2.66;
            case SizeCategory.VerySmall:
                return StandardCheck.BonusesPerDifficultyLevel * -1.33;
            case SizeCategory.Small:
                return StandardCheck.BonusesPerDifficultyLevel * -0.5;
            case SizeCategory.Normal:
                return 0;
            case SizeCategory.Large:
                return StandardCheck.BonusesPerDifficultyLevel * 1;
            case SizeCategory.VeryLarge:
                return StandardCheck.BonusesPerDifficultyLevel * 2;
            case SizeCategory.Huge:
                return StandardCheck.BonusesPerDifficultyLevel * 3;
            case SizeCategory.Enormous:
                return StandardCheck.BonusesPerDifficultyLevel * 4;
            case SizeCategory.Gigantic:
                return StandardCheck.BonusesPerDifficultyLevel * 5;
            case SizeCategory.Titanic:
                return StandardCheck.BonusesPerDifficultyLevel * 6;
            default:
                return 0;
        }
    }

    public static double GetTargetPositionDifficulty(IPositionState position)
    {
        if (position.CompareTo(PositionKneeling.Instance) == PositionHeightComparison.Higher)
        {
            return 0;
        }

        if (position.CompareTo(PositionKneeling.Instance) == PositionHeightComparison.Equivalent)
        {
            return StandardCheck.BonusesPerDifficultyLevel * -1;
        }

        if (position.CompareTo(PositionKneeling.Instance) == PositionHeightComparison.Lower)
        {
            return StandardCheck.BonusesPerDifficultyLevel * -2;
        }

        return 0;
    }
}
