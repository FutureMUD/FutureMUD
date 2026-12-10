#nullable enable

using MudSharp.Effects.Concrete;
using MudSharp.NPC.AI;
using MudSharp.RPG.Checks;

namespace MudSharp.Combat.Moves;

public class RescueMove : CombatMoveBase
{
	private readonly Rescue _attempt;
	private readonly ICombat? _fight;

	public RescueMove(ICharacter rescuer, Rescue attempt)
	{
		Assailant = rescuer;
		_attempt = attempt;
		_fight = attempt.Fight;
	}

	public ICharacter Target => _attempt.RescueTarget;
	protected override bool IncludeCurrentCombatTarget => false;
	public override string Description => $"Trying to rescue {Target.HowSeen(Assailant)}";
	public override double BaseDelay => Gameworld.GetStaticDouble("RescueMoveDelay");

	private string? GetAttemptFailure()
	{
		if (!CanContinueCommand() || !ReferenceEquals(_fight, _attempt.Fight)) return RescueCombat.FightEnded;
		return RescueCombat.WhyCannotContinue(Assailant, _attempt);
	}

	private CombatMoveResult Cancel(string reason)
	{
		_attempt.Stop(reason);
		return CombatMoveResult.Irrelevant;
	}

	private string? GetAttackerFailure(ICharacter attacker)
	{
		if (GetAttemptFailure() is { } reason) return reason;
		return _fight!.Combatants.Any(x => ReferenceEquals(x, attacker)) &&
		       RescueCombat.IsAttackingAlly(Assailant, Target, attacker, _fight) ? null : RescueCombat.NoAttacker;
	}

	public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
	{
		using var execution = CommandExecutionScope.EnterMove(this);
		if (!Assailant.EffectsOfType<Rescue>().Contains(_attempt)) return CombatMoveResult.Irrelevant;
		if (GetAttemptFailure() is { } refused) return Cancel(refused);

		var attacker = RescueCombat.Attackers(Assailant, Target, _fight!).GetRandomElement();
		if (attacker is null) return Cancel(RescueCombat.NoAttacker);
		var difficulty = Difficulty.Normal.StageUp(_fight!.Combatants.Count(x => x.CombatTarget == Assailant));
		var attempt = CombatCheck.For(Gameworld, CheckType.RescueCheck).Check(Assailant, difficulty, attacker);
		if (GetAttackerFailure(attacker) is { } afterAttempt) return Cancel(afterAttempt);
		var defence = CombatCheck.For(Gameworld, CheckType.OpposeRescueCheck).Check(attacker, Difficulty.Hard, Assailant);
		if (GetAttackerFailure(attacker) is { } afterDefence) return Cancel(afterDefence);

		var outcome = new OpposedOutcome(attempt, defence);
		var success = outcome.Outcome != OpposedOutcomeDirection.Opponent;
		var messages = Gameworld.CombatMessageManager;
		var message = success
			? messages.GetMessageFor(Assailant, attacker, null, null, BuiltInCombatMoveType.Rescue, attempt, null)
			: messages.GetFailMessageFor(Assailant, attacker, null, null, BuiltInCombatMoveType.Rescue, attempt, null);
		// Authored message selection can run progs. Confirm the original fight and attacker before redirecting them.
		if (!Assailant.EffectsOfType<Rescue>().Contains(_attempt)) return CombatMoveResult.Irrelevant;
		if (GetAttackerFailure(attacker) is { } afterMessage) return Cancel(afterMessage);

		if (success)
		{
			CommandExecutionScope.MarkCommitted();
			attacker.CombatTarget = Assailant;
			_attempt.Stop();
			var duration = TimeSpan.FromSeconds((1 + (int)outcome.Degree) * 10);
			var recent = attacker.EffectsOfType<RecentlyRescuedTarget>()
				.FirstOrDefault(x => ReferenceEquals(x.Rescued, Target) && ReferenceEquals(x.Rescuer, Assailant));
			if (recent is null)
			{
				attacker.AddEffect(new RecentlyRescuedTarget(attacker, Target, Assailant), duration);
			}
			else
			{
				attacker.RescheduleIfLonger(recent, duration);
			}
		}

		Assailant.OutputHandler.Handle(new EmoteOutput(new Emote(message, Assailant, Assailant, Target, attacker),
			style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
		return new CombatMoveResult
		{
			MoveWasSuccessful = success,
			RecoveryDifficulty = success ? RecoveryDifficultySuccess : RecoveryDifficultyFailure,
			AttackerOutcome = attempt.Outcome,
			DefenderOutcome = defence.Outcome
		};
	}
}
