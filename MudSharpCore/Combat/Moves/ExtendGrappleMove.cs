using MudSharp.Body;
using MudSharp.Character.Heritage;
using MudSharp.Combat;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.RPG.Checks;

namespace MudSharp.Combat.Moves;

public class ExtendGrappleMove : NaturalAttackMove
{
	private readonly IBody _targetBody;
	private readonly IBody _assailantBody;
#nullable enable annotations
	private readonly IGrappling? _originalGrapple;
	private readonly IBeingGrappled? _originalHold;
	private ICombat? _combat;
#nullable restore annotations
	public LimbType TargetLimbType => ((ITargetLimbWeaponAttack)Attack).TargetLimbType;
	public ICharacter CharacterTarget { get; }
	public override CheckType Check => CheckType.ExtendGrappleCheck;
	protected override bool IncludeCurrentCombatTarget => false;

	public ExtendGrappleMove(ICharacter owner, INaturalAttack attack, ICharacter target) : base(owner, attack, target)
	{
		CharacterTarget = target;
		_assailantBody = owner.Body;
		_targetBody = target.Body;
		_originalGrapple = GrappleCombat.GetHold(owner, target);
		_originalHold = _originalGrapple?.TargetEffect;
	}

	internal override bool CanResolveInCombat(ICombat combat) => IsCurrent(combat);

	private bool TargetsAreCurrent(ICombat combat) => ReferenceEquals(Assailant.Body, _assailantBody) &&
		ReferenceEquals(CharacterTarget.Body, _targetBody) && ClinchCombat.TargetIsPresent(Assailant, CharacterTarget, combat);

	private bool IsCurrent(ICombat combat) => _originalHold is not null &&
		TargetsAreCurrent(combat) && ReferenceEquals(_originalHold.Grappling, _originalGrapple) &&
		GrappleCombat.HoldIsCurrent(_originalHold, CharacterTarget);

	private bool IsCurrent() => _combat is not null && CanContinueCommand() && IsCurrent(_combat);

	private bool LimbIsEligible(ILimb limb) => ReferenceEquals(CharacterTarget.Body, _targetBody) &&
		CharacterTarget.Body.Limbs.Any(x => ReferenceEquals(x, limb)) &&
		CharacterTarget.Body.BodypartsForLimb(limb).Any() &&
		!CharacterTarget.Body.EffectsOfType<ILimbIneffectiveEffect>().Any(x =>
			x.Reason == LimbIneffectiveReason.Grappling && x.AppliesToLimb(limb));

	private bool AttackerLimbIsEligible(ILimb limb) => Assailant.Body.Limbs.Any(x => ReferenceEquals(x, limb)) &&
		!Assailant.Body.EffectsOfType<ILimbIneffectiveEffect>().Any(x =>
			x.Reason == LimbIneffectiveReason.Grappling && x.AppliesToLimb(limb));

	public override bool UsesStaminaWithResult(CombatMoveResult result) =>
		!ReferenceEquals(result, CombatMoveResult.Irrelevant) && base.UsesStaminaWithResult(result);

	public override string Description => "Extending a grapple to additional limbs.";

	public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
	{
		using var commandExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterMove(this);
		_combat = Assailant.Combat;
		if (!IsCurrent()) return CombatMoveResult.Irrelevant;
		if (defenderMove is not null && !ReferenceEquals(defenderMove.Assailant, CharacterTarget))
			return CombatMoveResult.Irrelevant;
		defenderMove = MagicDefenseMove.Revalidate(defenderMove, this);
		if (!IsCurrent() || (defenderMove is not null && !ReferenceEquals(defenderMove.Assailant, CharacterTarget)))
			return CombatMoveResult.Irrelevant;
		if (defenderMove is null) defenderMove = new HelplessDefenseMove { Assailant = CharacterTarget };
		if (defenderMove is not (HelplessDefenseMove or DodgeMove or CounterGrappleMove or MagicDefenseMove))
			return CombatMoveResult.Irrelevant;

		var potentialLimbs = CharacterTarget.Body.Limbs
			.Where(x => x.LimbType == TargetLimbType && LimbIsEligible(x))
			.ToList();
		var targetLimb = potentialLimbs.GetRandomElement();
		if (targetLimb is null) return CombatMoveResult.Irrelevant;

		var attackerSize = Assailant.CurrentContextualSize(SizeContext.GrappleAttack);
		var defenderSize = Assailant.CurrentContextualSize(SizeContext.GrappleDefense);
		double offset = (attackerSize - defenderSize) * Gameworld.GetStaticDouble("InitiateGrappleOffsetPerSizeDifference");
		Difficulty baseDifficulty = CheckDifficulty.ApplyBonus(offset);
		var attackRoll = Gameworld.GetCheck(Check)
			.CheckAgainstAllDifficulties(Assailant, baseDifficulty, null, CharacterTarget, Assailant.OffensiveAdvantage);
		string attackEmote = string.Format(
			Gameworld.CombatMessageManager.GetMessageFor(Assailant, CharacterTarget, null, Attack,
				BuiltInCombatMoveType.ExtendGrapple, attackRoll[baseDifficulty], null),
			Bodypart.FullDescription(), targetLimb.Name.ToLowerInvariant())
			.Replace("@hand", Bodypart.Alignment.LeftRightOnly().Describe().ToLowerInvariant());
		if (!IsCurrent() || !LimbIsEligible(targetLimb)) return CombatMoveResult.Irrelevant;

		if (defenderMove is MagicDefenseMove magicalDefense)
		{
			var defended = magicalDefense.TryDefend(this, attackRoll[baseDifficulty], out var magicResult,
				() => IsCurrent() && LimbIsEligible(targetLimb));
			if (!IsCurrent() || !LimbIsEligible(targetLimb)) return CombatMoveResult.Irrelevant;
			if (defended)
			{
				WorsenCombatPosition(CharacterTarget, Assailant);
				return magicResult;
			}
			defenderMove = new HelplessDefenseMove { Assailant = CharacterTarget };
		}

		return defenderMove switch
		{
			HelplessDefenseMove => ResolveMoveHelpless(attackRoll, attackEmote, targetLimb, baseDifficulty),
			DodgeMove => ResolveMoveDodge(defenderMove, attackRoll, attackEmote, targetLimb, offset, baseDifficulty),
			CounterGrappleMove => ResolveMoveCounter(defenderMove, attackRoll, attackEmote, targetLimb, offset, baseDifficulty),
			_ => CombatMoveResult.Irrelevant
		};
	}

	private CombatMoveResult ResolveMoveCounter(ICombatMove defenderMove,
		IReadOnlyDictionary<Difficulty, CheckOutcome> attackRoll, string attackEmote, ILimb targetLimb, double offset,
		Difficulty attackerDifficulty)
	{
		Difficulty defenseDifficulty = Attack.Profile.BaseParryDifficulty.ApplyBonus(-1 * offset);
		var counterCheck = Gameworld.GetCheck(defenderMove.Check)
			.CheckAgainstAllDifficulties(CharacterTarget, defenseDifficulty, null, Assailant,
				CharacterTarget.DefensiveAdvantage - GetPositionPenalty(Assailant.GetFacingFor(CharacterTarget)));
		var result = new OpposedOutcome(attackRoll, counterCheck, attackerDifficulty, defenseDifficulty);
		if (result.Outcome is OpposedOutcomeDirection.Proponent or OpposedOutcomeDirection.Stalemate)
		{
			string failedCounterEmote = string.Format(Gameworld.CombatMessageManager.GetFailMessageFor(CharacterTarget, Assailant,
				null, Attack, BuiltInCombatMoveType.CounterGrapple, counterCheck[defenseDifficulty], Bodypart),
				Bodypart.FullDescription(), targetLimb.Name.ToLowerInvariant());
			if (!IsCurrent() || !LimbIsEligible(targetLimb)) return CombatMoveResult.Irrelevant;
			Assailant.OutputHandler.Handle(new EmoteOutput(
				new Emote($"{attackEmote}{failedCounterEmote}", Assailant, Assailant, CharacterTarget),
				style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
			if (!IsCurrent() || !LimbIsEligible(targetLimb)) return CombatMoveResult.Irrelevant;
			WorsenCombatPosition(CharacterTarget, Assailant);
			if (!IsCurrent() || !LimbIsEligible(targetLimb)) return CombatMoveResult.Irrelevant;
			Assailant.OffensiveAdvantage = 0;
			CharacterTarget.DefensiveAdvantage = 0;
			MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted();
			_originalGrapple!.AddLimb(targetLimb);
			return new CombatMoveResult { AttackerOutcome = attackRoll[attackerDifficulty], DefenderOutcome = counterCheck[defenseDifficulty], MoveWasSuccessful = true, RecoveryDifficulty = RecoveryDifficultySuccess };
		}

		int freeLimbs = result.Degree switch
		{
			OpposedOutcomeDegree.Moderate => 1,
			OpposedOutcomeDegree.Major => 2,
			OpposedOutcomeDegree.Total => 3,
			_ => 0
		};
		var potentialLimbs = Assailant.Body.Limbs.Where(x => x.LimbType == TargetLimbType &&
			!Assailant.Body.EffectsOfType<ILimbIneffectiveEffect>().Any(y =>
				y.Reason == LimbIneffectiveReason.Grappling && y.AppliesToLimb(x))).ToList();
		var freedLimbs = new List<ILimb>();
		while (freeLimbs-- > 0 && potentialLimbs.Count > 0)
		{
			var limb = potentialLimbs.GetRandomElement();
			freedLimbs.Add(limb);
			potentialLimbs.Remove(limb);
		}
		var existingReverse = GrappleCombat.GetHold(CharacterTarget, Assailant);
		var describedLimbs = (existingReverse?.LimbsUnderControl ?? Enumerable.Empty<ILimb>())
			.Concat(freedLimbs).Select(x => x.Name.ToLowerInvariant()).Distinct().ListToString();
		string counterEmote = string.Format(Gameworld.CombatMessageManager.GetMessageFor(CharacterTarget, Assailant,
			null, Attack, BuiltInCombatMoveType.CounterGrapple, counterCheck[defenseDifficulty], Bodypart), describedLimbs);
		if (!IsCurrent() || !LimbIsEligible(targetLimb) || freedLimbs.Any(x => !AttackerLimbIsEligible(x)))
			return CombatMoveResult.Irrelevant;
		Assailant.OutputHandler.Handle(new EmoteOutput(
			new Emote($"{attackEmote}{counterEmote}", Assailant, Assailant, CharacterTarget),
			style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
		if (!IsCurrent() || freedLimbs.Any(x => !AttackerLimbIsEligible(x))) return CombatMoveResult.Irrelevant;
		WorsenCombatPosition(CharacterTarget, Assailant);
		if (!IsCurrent() || freedLimbs.Any(x => !AttackerLimbIsEligible(x))) return CombatMoveResult.Irrelevant;
		Assailant.OffensiveAdvantage = 0;
		CharacterTarget.DefensiveAdvantage = 0;
		MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted();
		Assailant.RemoveEffect(_originalGrapple!, true);
		if (!CanContinueCommand() || !TargetsAreCurrent(_combat!)) return RefusedContinuationResult();
		var reverse = GrappleCombat.GetHold(CharacterTarget, Assailant);
		if (reverse is null)
		{
			reverse = new Grappling(CharacterTarget, Assailant);
			CharacterTarget.AddEffect(reverse);
		}
		foreach (var limb in freedLimbs)
		{
			if (!CanContinueCommand() || !GrappleCombat.HoldIsCurrent(reverse.TargetEffect, Assailant)) break;
			if (AttackerLimbIsEligible(limb)) reverse.AddLimb(limb);
		}
		return new CombatMoveResult { AttackerOutcome = attackRoll[attackerDifficulty], DefenderOutcome = counterCheck[defenseDifficulty], MoveWasSuccessful = false, RecoveryDifficulty = RecoveryDifficultyFailure };
	}

	private CombatMoveResult ResolveMoveDodge(ICombatMove defenderMove,
		IReadOnlyDictionary<Difficulty, CheckOutcome> attackRoll, string attackEmote, ILimb targetLimb, double offset,
		Difficulty attackerDifficulty)
	{
		Difficulty defenseDifficulty = Attack.Profile.BaseDodgeDifficulty.ApplyBonus(-1 * offset);
		var result = Gameworld.GetCheck(CheckType.DodgeCheck)
			.CheckAgainstAllDifficulties(CharacterTarget, defenseDifficulty, null, Assailant, CharacterTarget.DefensiveAdvantage);
		var opposed = new OpposedOutcome(attackRoll, result, attackerDifficulty, defenseDifficulty);
		bool caught = opposed.Outcome is OpposedOutcomeDirection.Proponent or OpposedOutcomeDirection.Stalemate;
		string defenseEmote = string.Format(caught
			? Gameworld.CombatMessageManager.GetFailMessageFor(CharacterTarget, Assailant, null, null,
				BuiltInCombatMoveType.DodgeExtendGrapple, result[defenseDifficulty], null)
			: Gameworld.CombatMessageManager.GetMessageFor(CharacterTarget, Assailant, null, null,
				BuiltInCombatMoveType.DodgeExtendGrapple, result[defenseDifficulty], null),
			Bodypart.FullDescription(), targetLimb.Name.ToLowerInvariant());
		if (!IsCurrent() || !LimbIsEligible(targetLimb)) return CombatMoveResult.Irrelevant;
		Assailant.OutputHandler.Handle(new EmoteOutput(
			new Emote($"{attackEmote}{defenseEmote}".Fullstop(), Assailant, Assailant, CharacterTarget),
			style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
		if (!IsCurrent() || (caught && !LimbIsEligible(targetLimb))) return CombatMoveResult.Irrelevant;
		WorsenCombatPosition(CharacterTarget, Assailant);
		if (!IsCurrent() || (caught && !LimbIsEligible(targetLimb))) return CombatMoveResult.Irrelevant;
		Assailant.OffensiveAdvantage = 0;
		CharacterTarget.DefensiveAdvantage = 0;
		if (caught)
		{
			MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted();
			_originalGrapple!.AddLimb(targetLimb);
		}
		return new CombatMoveResult { AttackerOutcome = attackRoll[attackerDifficulty], DefenderOutcome = result[defenseDifficulty], MoveWasSuccessful = caught, RecoveryDifficulty = caught ? RecoveryDifficultySuccess : RecoveryDifficultyFailure };
	}

	private CombatMoveResult ResolveMoveHelpless(IReadOnlyDictionary<Difficulty, CheckOutcome> attackRoll,
		string attackEmote, ILimb targetLimb, Difficulty primaryDifficulty)
	{
		Assailant.OutputHandler.Handle(new EmoteOutput(
			new Emote($"{attackEmote}, and #1 %1|are|is successful!", Assailant, Assailant, CharacterTarget, null),
			style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
		if (!IsCurrent() || !LimbIsEligible(targetLimb)) return CombatMoveResult.Irrelevant;
		WorsenCombatPosition(CharacterTarget, Assailant);
		if (!IsCurrent() || !LimbIsEligible(targetLimb)) return CombatMoveResult.Irrelevant;
		Assailant.OffensiveAdvantage = 0;
		MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted();
		_originalGrapple!.AddLimb(targetLimb);
		return new CombatMoveResult { AttackerOutcome = attackRoll[primaryDifficulty], DefenderOutcome = Outcome.NotTested, MoveWasSuccessful = true, RecoveryDifficulty = Difficulty.Automatic };
	}
}
