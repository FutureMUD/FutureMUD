using ExpressionEngine;
using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Character.Name;
using MudSharp.Arenas;
using MudSharp.Combat.Moves;
using MudSharp.Combat.Strategies;
using MudSharp.Commands.Trees;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Events;
using MudSharp.Framework.Scheduling;
using MudSharp.RPG.Checks;

namespace MudSharp.Combat;

public abstract partial class CombatBase : ICombat
{
    protected HashSet<IRoom> CombatRooms { get; } = new();
    protected static ITraitExpression RecoveryTimeExpression { get; set; }
    protected static ITraitExpression PowerMoveStaminaCost { get; set; }
    protected static ITraitExpression GraceMoveStaminaCost { get; set; }
    protected static ITraitExpression StrengthForRelativeStrengthCheck { get; set; }
    protected static Expression RelativeStrengthDefenseStaminaCost { get; set; }

    public static double PowerMoveStaminaMultiplier(ICharacter assailant)
    {
        return PowerMoveStaminaCost.EvaluateWith(assailant, null, TraitBonusContext.CombatPowerMoveStamina,
            ("encumbrance", (int)assailant.Encumbrance),
            ("encpercent", assailant.EncumbrancePercentage));
    }

    public static double GraceMoveStaminaMultiplier(ICharacter assailant)
    {
        return GraceMoveStaminaCost.EvaluateWith(assailant, null, TraitBonusContext.CombatGraceMoveStamina,
            ("encumbrance", (int)assailant.Encumbrance),
            ("encpercent", assailant.EncumbrancePercentage));
    }

    public static double RelativeStrengthDefenseStaminaMultiplier(IPerceiver attacker, ICharacter defender)
    {
        if (attacker is not ICharacter ach)
        {
            return 1.0;
        }

        return RelativeStrengthDefenseStaminaCost.EvaluateDoubleWith(
            ("attacker", StrengthForRelativeStrengthCheck.Evaluate(ach, null,
                TraitBonusContext.CombatRelativeStrengthDefenseStamina)),
            ("defender", StrengthForRelativeStrengthCheck.Evaluate(defender, null,
                TraitBonusContext.CombatRelativeStrengthDefenseStamina)));
    }

    public static double CombatSpeedMultiplier { get; set; } = 1.0;

    public static void SetupCombat(IFuturemud gameworld)
    {
        using (new FMDB())
        {
            string expression = gameworld.GetStaticConfiguration("RecoveryTimeExpressionId");
            if (!long.TryParse(expression, out long value))
            {
                throw new ApplicationException(
                    "The RecoveryTimeExpressionId setting did not convert to a long integer.");
            }

            RecoveryTimeExpression = gameworld.TraitExpressions.Get(value);
            if (RecoveryTimeExpression == null)
            {
                RecoveryTimeExpression = new TraitExpression("max(1, 25 - recovery)", gameworld);
            }
        }

        CombatSpeedMultiplier = gameworld.GetStaticDouble("CombatSpeedMultiplier");
        PowerMoveStaminaCost =
            new TraitExpression(gameworld.GetStaticConfiguration("PowerMoveStaminaCostExpression"), gameworld);
        GraceMoveStaminaCost =
            new TraitExpression(gameworld.GetStaticConfiguration("GraceMoveStaminaCostExpression"), gameworld);
        StrengthForRelativeStrengthCheck =
            new TraitExpression(gameworld.GetStaticConfiguration("StrengthForRelativeStrengthCheckExpression"),
                gameworld);
        RelativeStrengthDefenseStaminaCost =
            new Expression(gameworld.GetStaticConfiguration("RelativeStrengthDefenseStaminaCostExpression"));
    }

    #region Implementation of ICombat

    protected readonly List<IPerceiver> _combatants = new();
    public IEnumerable<IPerceiver> Combatants => _combatants;
    public abstract void JoinCombat(IPerceiver character, Difficulty initialDelayDifficulty = Difficulty.Automatic,
        bool preserveHide = false);
    public IFuturemud Gameworld { get; init; }

    /// <summary>
    ///     Removes a specified combatant from the combat
    /// </summary>
    /// <param name="character">The character leaving the combat</param>
    /// <returns>True if combat ended entirely because of this action</returns>
    public abstract bool LeaveCombat(IPerceiver character);

    public abstract void EndCombat(bool echo);
    public event EventHandler CombatEnds;
    public event CombatMergeDelegate CombatMerged;

    protected void EndCombatEvent()
    {
        CombatEnds?.Invoke(this, null);
        foreach (IRoom room in CombatRooms)
        {
            room.HandleEvent(EventType.CombatEndedHere, room);
        }
    }

    public void MergeCombat(ICombat oldCombat)
    {
        CombatMerged?.Invoke(oldCombat, this);
        foreach (IPerceiver person in oldCombat.Combatants)
        {
            JoinCombat(person);
        }
    }

    public abstract void TruceRequested(IPerceiver combatant);

    public static bool CanFreelyLeaveCombatAgainstOpponent(IPerceiver who, IPerceiver opponent)
    {
        if (opponent is null)
        {
            return true;
        }

        if (opponent.CombatTarget != who)
        {
            return true;
        }

        if (!(opponent is ICharacter character))
        {
            return true;
        }

        if (character.State.HasFlag(CharacterState.Sleeping) || character.State.HasFlag(CharacterState.Unconscious) ||
            character.State.HasFlag(CharacterState.Paralysed) ||
            character.CombatStrategyMode == CombatStrategyMode.Flee)
        {
            return true;
        }

        int maxRangedDistance = character.Body.WieldedItems
										 .SelectNotNull(y => y.GetItemType<IRangedWeapon>())
										 .Select(y => (int)y.WeaponType.DefaultRangeInRooms)
										 .Concat(character.Race
											 .UsableNaturalWeaponAttacks(character, who, false,
												 BuiltInCombatMoveType.RangedNaturalAttack,
												 BuiltInCombatMoveType.BreathWeaponAttack,
												 BuiltInCombatMoveType.SpitNaturalAttack,
												 BuiltInCombatMoveType.ExplosiveNaturalAttack,
												 BuiltInCombatMoveType.BuffetingNaturalAttack)
											 .Select(x => x.Attack.GetAttackType<IRangedNaturalAttack>()?.RangeInRooms ?? 0))
										 .DefaultIfEmpty(0)
										 .Max();

        int distance = character.DistanceBetween(who, 5);
        if (distance == -1)
        {
            distance = 5;
        }

        if (distance >= 5 || maxRangedDistance < distance)
        {
            return true;
        }

        if (maxRangedDistance == 0 && who.Location == opponent.Location && !who.ColocatedWith(opponent) &&
            !opponent.CouldTransitionToLayer(who.RoomLayer))
        {
            return true;
        }

        return false;
    }

    public virtual bool CanFreelyLeaveCombat(IPerceiver who)
    {
        return Combatants.All(x => CanFreelyLeaveCombatAgainstOpponent(who, x));
    }

    public abstract string CombatHeaderDescription { get; }

    public virtual string DescribeFor(ICharacter voyeur)
    {
        StringBuilder sb = new();
        sb.AppendLine(CombatHeaderDescription);
        sb.AppendLine();
        if (Combatants.Contains(voyeur))
        {
            if (voyeur.State.IsDisabled())
            {
                sb.AppendLine($"You are {voyeur.State.DescribeEnum().Colour(Telnet.Red)}.");
            }
            else if (voyeur.CombatTarget is null)
            {
                sb.AppendLine($"You are not fighting anyone.");
            }
            else if (voyeur.MeleeRange)
            {
                switch (voyeur.GetFacingFor(voyeur.CombatTarget))
                {
                    case Facing.Front:
                        sb.AppendLine(
                            $"You are in melee with {voyeur.CombatTarget.HowSeen(voyeur)}.");
                        break;
                    case Facing.RightFlank:
                        sb.AppendLine(
                            $"You are attacking the right flank of {voyeur.CombatTarget.HowSeen(voyeur)}.");
                        break;
                    case Facing.Rear:
                        sb.AppendLine(
                            $"You are attacking {voyeur.CombatTarget.HowSeen(voyeur)} from the rear.");
                        break;
                    case Facing.LeftFlank:
                        sb.AppendLine(
                            $"You are attacking the left flank of {voyeur.CombatTarget.HowSeen(voyeur)}.");
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
            else
            {
                sb.AppendLine($"You are fighting {voyeur.CombatTarget.HowSeen(voyeur)} at range.");
            }

            ICombatStrategy strategy = CombatStrategyFactory.GetStrategy(voyeur.CombatStrategyMode);
            string why = strategy.WhyWontAttack(voyeur);
            if (!string.IsNullOrEmpty(why))
            {
                sb.AppendLine(why);
            }

            string whyTarget = voyeur.CombatTarget is ICharacter tch ? strategy.WhyWontAttack(voyeur, tch) : string.Empty;
            if (!string.IsNullOrEmpty(whyTarget))
            {
                sb.AppendLine($"You won't attack your target {whyTarget}");
            }

            sb.AppendLine();
        }

        sb.AppendLine("Combatants".GetLineWithTitle(voyeur, Telnet.Red, Telnet.White));
        sb.AppendLine();
        foreach (IPerceiver combatant in Combatants)
        {
            if (combatant is not ICharacter ch)
            {
                continue; // TODO
            }

            if (voyeur == ch)
            {
                continue;
            }

            if (!voyeur.CanSee(ch))
            {
                continue;
            }

            if (ch.State.IsDisabled())
            {
                sb.AppendLine($"{ch.HowSeen(voyeur, true)} is {ch.State.Describe().Colour(Telnet.Red)}.");
                continue;
            }

            if (ch.CombatTarget is null)
            {
                sb.AppendLine($"{ch.HowSeen(voyeur, true)} is not fighting anyone.");
                continue;
            }

            if (ch.MeleeRange)
            {
                switch (ch.GetFacingFor(ch.CombatTarget))
                {
                    case Facing.Front:
                        sb.AppendLine(
                            $"{ch.HowSeen(voyeur, true)} is in melee with {ch.CombatTarget.HowSeen(voyeur)}.");
                        continue;
                    case Facing.RightFlank:
                        sb.AppendLine(
                            $"{ch.HowSeen(voyeur, true)} is attacking the right flank of {ch.CombatTarget.HowSeen(voyeur)}.");
                        continue;
                    case Facing.Rear:
                        sb.AppendLine(
                            $"{ch.HowSeen(voyeur, true)} is attacking {ch.CombatTarget.HowSeen(voyeur)} from the rear.");
                        continue;
                    case Facing.LeftFlank:
                        sb.AppendLine(
                            $"{ch.HowSeen(voyeur, true)} is attacking the left flank of {ch.CombatTarget.HowSeen(voyeur)}.");
                        continue;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            sb.AppendLine($"{ch.HowSeen(voyeur, true)} is fighting {ch.CombatTarget.HowSeen(voyeur)} at range.");
        }

        return sb.ToString();
    }

    /// <summary>
    ///     If true, this combat would be considered "Friendly", e.g. a spar, training bout, competition etc.
    /// </summary>
    public abstract bool Friendly { get; }

    public abstract string LDescAddendumFor(ICombatant combatant, IPerceiver voyeur);

    public virtual void EndCombatNoHandling()
    {
        foreach (IPerceiver combatant in Combatants.ToList())
        {
            combatant.Combat = null;
        }
        // TODO - anything else required
        // TODO - combat merge event thrown for effects
    }

    protected virtual TimeSpan GetCombatDelay(IPerceiver perceiver, Difficulty recoverDifficulty,
        double baseTime = 1.0)
    {
        if (perceiver is not IPerceivableHaveTraits haveTraits)
        {
            return TimeSpan.FromSeconds(10);
        }

        CheckOutcome result = Gameworld.GetCheck(CheckType.CombatRecoveryCheck).Check(haveTraits, recoverDifficulty);
#if DEBUG
        TimeSpan time = TimeSpan.FromSeconds(baseTime * RecoveryTimeExpression.EvaluateWith(haveTraits,
            values: [("recovery", result.CheckDegrees())]) * CombatSpeedMultiplier * CombatDelayMultiplier(perceiver));
        Console.WriteLine(
            $"Combat Delay {perceiver.HowSeen(perceiver, colour: false, flags: PerceiveIgnoreFlags.IgnoreSelf)}: {time}");
        return time;
#else
			return TimeSpan.FromSeconds(baseTime * RecoveryTimeExpression.EvaluateWith(haveTraits,
				values: [("recovery", result.CheckDegrees())]) * CombatSpeedMultiplier * CombatDelayMultiplier(perceiver));
#endif
    }

	private static double CombatDelayMultiplier(IPerceiver perceiver) => perceiver is ICharacter character
		? character.CombinedEffectsOfType<ICombatDelayMultiplierEffect>().Where(x => x.Applies())
			.Aggregate(1.0, (value, effect) => value * effect.Multiplier)
		: 1.0;

    protected virtual void HandleCombatResult(IPerceiver perceiver, ICombatMove move, ICombatMove response, CombatMoveResult result)
    {
        if (perceiver is ICharacter attacker)
        {
			foreach (var resolution in ScoringResolutionsFor(move, response, result))
			{
				ArenaScoringHelper.TryRecordCombatResolution(attacker, resolution.Move, resolution.Response,
					resolution.Result);
			}
        }
    }

	internal static IEnumerable<MultiTargetCombatResolution> ScoringResolutionsFor(ICombatMove move,
		ICombatMove response, CombatMoveResult result)
	{
		return move is MultiTargetCombatMove multiTargetMove
			? multiTargetMove.Resolutions
			: [new MultiTargetCombatResolution(move, response, result)];
	}

    protected virtual void FireOnUseProg(ICombatMove move)
    {
        if (move is not IWeaponAttackMove attackMove)
        {
            return;
        }

        attackMove.Attack?.OnUseAttackProg?.Execute(move.Assailant, attackMove.Weapon?.Parent,
            attackMove.CharacterTargets.FirstOrDefault());
    }

    public virtual void CombatAction(IPerceiver perceiver, ICombatMove move)
    {
        // A callback or stale schedule may have retired this exact physical participant.
        if (!ReferenceEquals(perceiver.Combat, this) || !_combatants.Any(x => ReferenceEquals(x, perceiver))) return;
        if (!MudSharp.NPC.AI.CommandExecutionAuthority.MayExecute(move, perceiver as ICharacter)) move = null;
        if (!ReferenceEquals(perceiver.Combat, this) || !_combatants.Any(x => ReferenceEquals(x, perceiver))) return;
        perceiver.RemoveAllEffects(x => x is IEndOnCombatMove e && e.CausesToEnd(move), true);
        if (move == null)
        {
            if (!perceiver.AffectedBy<IdleCombatant>())
            {
                perceiver.AddEffect(new IdleCombatant(perceiver, this));
            }

            Gameworld.Scheduler.AddOrDelaySchedule(
                    new Schedule<IPerceiver>(perceiver, CombatAction, ScheduleType.Combat, TimeSpan.FromMilliseconds(50),
                            $"Combat Idle for {perceiver.HowSeen(perceiver, flags: PerceiveIgnoreFlags.IgnoreCanSee | PerceiveIgnoreFlags.IgnoreSelf)}"),
                    perceiver);

            if (!perceiver.CheckCombatStatus() && ReferenceEquals(perceiver.Combat, this))
            {
                LeaveCombat(perceiver);
            }

            return;
        }

		perceiver.RemoveAllEffects(x => x.IsEffectType<IdleCombatant>());
		if (move is CombatMoveBase combatMove && !combatMove.CanResolveInCombat(this))
		{
			CombatAction(perceiver, null);
			return;
		}
		ICombatMove targetResponse = move is MultiTargetCombatMove or ICombatMoveSequence
			? null
			: move.CharacterTargets.FirstOrDefault()?.ResponseToMove(move, perceiver);
		// A defensive response can invoke callbacks. Check again immediately before resolution.
		if (move is CombatMoveBase respondingMove && !respondingMove.CanResolveInCombat(this))
		{
			CombatAction(perceiver, null);
			return;
		}
		if (!ReferenceEquals(perceiver.Combat, this) || !_combatants.Any(x => ReferenceEquals(x, perceiver))) return;
		if (!MudSharp.NPC.AI.CommandExecutionAuthority.MayExecute(move, perceiver as ICharacter))
		{
			CombatAction(perceiver, null);
			return;
		}
		using var execution = MudSharp.NPC.AI.CommandExecutionScope.EnterMove(move);
		CombatMoveResult result = move is ICombatMoveSequence sequence
			? ResolveSequence(sequence)
			: MudSharp.NPC.AI.CommandExecutionScope.Resolve(move, targetResponse);
		if (move is ICombatMoveSequence && ReferenceEquals(result, CombatMoveResult.Irrelevant))
		{
			CombatAction(perceiver, null);
			return;
		}
		var responseBody = WardDefenseMove.TrackedWard(targetResponse)?.DefenderBody ??
			(targetResponse as RangedWeaponAttackBase)?.ApproachReactionBody ??
			(move as FireAndAdvanceToMeleeMove)?.SkirmisherBody;
		targetResponse = WardDefenseMove.ResponseForSettlement(targetResponse, result);

        Difficulty recovery = result.RecoveryDifficulty;
		if (move is not ICombatMoveSequence) CompleteMoveResolution(perceiver, move, targetResponse, result, defenderBody: responseBody);
		if (!ReferenceEquals(perceiver.Combat, this) || !_combatants.Any(x => ReferenceEquals(x, perceiver))) return;

		foreach (var tactic in perceiver.EffectsOfType<ICombatTacticEffect>().ToList())
		{
			if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue()) break;
			tactic.MoveResolved(move, result);
		}

		if (!ReferenceEquals(perceiver.Combat, this) || !_combatants.Any(x => ReferenceEquals(x, perceiver))) return;
		// Status/recovery scheduling belongs to the ongoing combat, including autonomous turns after hit.
		using var autonomousContinuation = MudSharp.NPC.AI.CommandExecutionScope.EnterIndependent();

        var target = perceiver.CombatTarget;
        if (target?.CheckCombatStatus() == false)
        {
            if (ReferenceEquals(target.Combat, this)) LeaveCombat(target);
            return;
        }

        if (!ReferenceEquals(perceiver.Combat, this)) return;
        if (!perceiver.CheckCombatStatus())
        {
            if (ReferenceEquals(perceiver.Combat, this)) LeaveCombat(perceiver);
            return;
        }

        Gameworld.Scheduler.AddOrDelaySchedule(new Schedule<IPerceiver>(perceiver, CombatAction, ScheduleType.Combat,
                GetCombatDelay(perceiver, recovery, move.BaseDelay),
                $"Combat delay for {perceiver.HowSeen(perceiver, flags: PerceiveIgnoreFlags.IgnoreSelf | PerceiveIgnoreFlags.IgnoreCanSee)}"),
            perceiver);
        NotifyAttackResolved(perceiver, move, result);
    }

    public virtual void CombatAction(IPerceiver perceiver)
    {
        if (perceiver is ICharacter ch)
        {
            CheckCombatEndingConditions(ch);
            if (ch.Combat is null)
            {
                return;
            }
        }

        if (perceiver.CombatTarget == null)
        {
            perceiver.AcquireTarget();
            if (!ReferenceEquals(perceiver.Combat, this)) return;
        }

        if (perceiver.CombatTarget == null)
        {
			if (perceiver is ICharacter targetless && targetless.State.IsAble() &&
			    targetless.EffectsOfType<SelectedCombatAction>().FirstOrDefault(x => x.CanResolveWithoutTarget) is { } manualAction &&
			    !StrategyBase.CheckCoreCombatStoppers(targetless))
			{
				CombatAction(perceiver, manualAction.Consume(targetless));
				return;
			}

            Gameworld.Scheduler.AddSchedule(new Schedule<IPerceiver>(perceiver, CombatAction, ScheduleType.Combat,
                    GetCombatDelay(perceiver, Difficulty.Automatic),
                    $"Combat delay no target for {perceiver.HowSeen(perceiver, flags: PerceiveIgnoreFlags.IgnoreCanSee | PerceiveIgnoreFlags.IgnoreSelf)}"));
            if (!perceiver.AffectedBy<IdleCombatant>())
            {
                perceiver.AddEffect(new IdleCombatant(perceiver, this));
            }

            if (!perceiver.CheckCombatStatus() && ReferenceEquals(perceiver.Combat, this))
            {
                LeaveCombat(perceiver);
            }

            return;
        }

        ICombatMove move = perceiver.ChooseMove();
        CombatAction(perceiver, move);
        if (move != null)
        {
            CheckCombatEndingConditions(move.Assailant);
            foreach (ICharacter target in move.CharacterTargets)
            {
                if (target == null)
                {
                    continue;
                }

                CheckCombatEndingConditions(target);
            }
        }
    }

    private void CheckCombatEndingConditions(ICharacter combatant)
    {
        if (combatant.State.HasFlag(CharacterState.Unconscious) || combatant.State.HasFlag(CharacterState.Sleeping) ||
            combatant.CombatStrategyMode == CombatStrategyMode.Flee)
        {
            if (CanFreelyLeaveCombat(combatant))
            {
                LeaveCombat(combatant);
            }
        }
    }

    public IEnumerable<IPerceiver> MeleeProximityOfCombatant(IPerceiver combatant)
    {
        List<IPerceiver> results = new();
        results.Add(combatant);
        while (true)
        {
            bool found = false;
            foreach (IPerceiver other in Combatants)
            {
                if (results.Contains(other))
                {
                    continue;
                }

                if (results.Any(x =>
                        (x.CombatTarget == other && x.MeleeRange) || (other.CombatTarget == x && other.MeleeRange)))
                {
                    found = true;
                    results.Add(other);
                }
            }

            if (!found)
            {
                break;
            }
        }

        return results;
    }

    public void ReevaluateMeleeRange(IPerceiver whoMoved)
    {
        if (whoMoved.CombatTarget != null && !whoMoved.ColocatedWith(whoMoved.CombatTarget))
        {
            whoMoved.MeleeRange = false;
        }

        foreach (IPerceiver combatant in Combatants.ToList())
        {
            if (combatant.CombatTarget == whoMoved && combatant.MeleeRange && !combatant.ColocatedWith(whoMoved))
            {
                combatant.MeleeRange = false;
            }
        }
    }

    #endregion
}
