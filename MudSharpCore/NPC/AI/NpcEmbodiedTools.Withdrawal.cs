#nullable enable
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Combat;
using MudSharp.Combat.Moves;
using MudSharp.Combat.Strategies;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	private readonly Dictionary<string, Withdrawal> _withdrawals = new(StringComparer.Ordinal);

	private static bool MayAttemptWithdrawal(ICharacter actor) =>
		actor.Combat is { Friendly: false } && actor.CombatSettings is not null &&
		actor.Movement is null && actor.CombatStrategyMode != CombatStrategyMode.Flee &&
		IndependentBody(actor) && !actor.EffectsOfType<CreaturePursuitEffect>().Any() &&
		!actor.EffectsOfType<ICommandDelay>().Any(x => x.IsDelayed("flee")) && FleeStrategy.CanAttemptFlee(actor);

	private void ObserveWithdrawal()
	{
		if (!CanManageFight() || _fight is null || _npc.AffectedBy<ISelectedCombatAction>() || !MayAttemptWithdrawal(_npc)) return;
		var free = _fight.CanFreelyLeaveCombat(_npc);
		void Add(string handle, IRoomExit? exit)
		{
			_withdrawals.Add(handle, new Withdrawal(_npc, _observedBody, _ai, _routine, _fight, _observedSite,
				_opponent, _observedStrategy, _npc.MeleeRange, free, exit, exit?.Destination, exit?.Exit.Door));
		}

		if (_npc.MeleeRange || free) Add("here", null);
		else if (!PatrolInProgress && _npc.Party is null && Grants("move"))
			foreach (var target in _targets.Values.Where(x => x.Kind == "exit" && StillPerceivable(x)))
				if (target.Entity is IRoomExit exit && _npc.CanCross(exit).Success) Add(target.Handle, exit);
	}

	private IEnumerable<string> WithdrawTargets() =>
		!CanManageFight() || _npc.AffectedBy<ISelectedCombatAction>() || _withdrawals.Count == 0 ||
		!MayAttemptWithdrawal(_npc) ? [] :
			_withdrawals.Where(x => x.Value.SameSituation() &&
				(x.Value.Exit is null || !PatrolInProgress && Grants("move"))).Select(x => x.Key);

	private NpcToolOutcome Withdraw(string handle)
	{
		var choice = _withdrawals[handle];
		if (!choice.Authorised() || !MayAttemptWithdrawal(_npc) || _npc.AffectedBy<ISelectedCombatAction>())
			return NpcToolOutcome.Refused("You cannot try that withdrawal now.");
		if (!_npc.TakeOrQueueCombatAction(new SelectedCombatAction(_npc, choice)))
			return choice.Result() with { EndsTurn = choice.ReviewQueued };
		choice.Queued();
		return NpcToolOutcome.Pending(NpcEmbodiedIntentEffect.WithdrawalQueued) with { EndsTurn = choice.MayReview };
	}

	// This is one normal selected action, not a switch to an unbounded auto-flee strategy.
	// Retain only the facts that authorised the requested action, never the whole observation.
	private sealed class Withdrawal(ICharacter npc, IBody body, AIControlledAI ai, bool routine, ICombat fight,
		SpatialLocation? site, IPerceiver? opponent, CombatStrategyMode strategy, bool inMelee, bool free,
		IRoomExit? exit, IRoom? destination, IDoor? door) : SelectedCombatAction.CombatActionType
	{
		private readonly NpcActionPermit _permit = new(npc, ai, routine);
		private readonly DateTime _expires = DateTime.UtcNow + ai.DecisionDeadline;
		private readonly long _version = NpcAgentRuntime.CombatVersion(npc);
		private NpcEmbodiedIntentEffect? _pending;
		private bool _issued;
		internal bool MayReview { get; } = inMelee && ai.EmbodiedWakeOnDisengage;
		internal bool ReviewQueued { get; private set; }
		internal IRoomExit? Exit => exit;

		internal void Queued() => _pending = NpcEmbodiedIntentEffect.For(npc, ai.Id);

		internal NpcToolOutcome Result() =>
			!ReferenceEquals(npc.Combat, fight) ? NpcToolOutcome.Success("You are out of that fight.")
			: npc.Movement is not null ? NpcToolOutcome.Success(NpcEmbodiedIntentEffect.MovementStarted)
			: inMelee && !npc.MeleeRange ? NpcToolOutcome.Success("You broke out of melee. The fight continues.")
			: NpcToolOutcome.Refused("You did not get away.");

		private void Report(NpcToolOutcome result)
		{
			var intent = _pending;
			_pending = null;
			var completedDeparture = free && _issued && result.Succeeded && _permit.JustLeftCombat;
			if (intent is null || !(_permit.Current || completedDeparture) || !ReferenceEquals(npc.Body, body) ||
			    !ReferenceEquals(intent, NpcEmbodiedIntentEffect.For(npc, ai.Id)) ||
			    !NpcAgentRuntime.HasToolGrant(npc, ai, "withdraw", routine) ||
			    !CommandExecutionAuthority.IsCurrent(npc, false) || !NpcAgentRuntime.HasCombatAuthority(npc, ai)) return;

			if (result.Message == NpcEmbodiedIntentEffect.MovementStarted && npc.Movement is { } movement)
			{
				if (ai.UsesPlanning) intent.BeginActivity("withdraw", DateTime.UtcNow);
				intent.WatchMovement(movement, false);
			}
			if (ai.UsesPlanning)
			{
				var status = !result.Succeeded ? "refused" : npc.Movement is not null ? "started" : "completed";
				intent.RecordExperience(DateTime.UtcNow, "withdraw", status, result.Message);
			}
			intent.DeferredOutcome(result.Message);
		}

		internal bool SameSituation() => _permit.Current &&
			DateTime.UtcNow < _expires && _version == NpcAgentRuntime.CombatVersion(npc) &&
			ReferenceEquals(npc.Combat, fight) && fight.Combatants.Contains(npc) &&
			!fight.Friendly && ReferenceEquals(npc.Body, body) && npc.Movement is null &&
			ReferenceEquals(npc.CombatTarget, opponent) && npc.CombatStrategyMode == strategy &&
			npc.MeleeRange == inMelee && fight.CanFreelyLeaveCombat(npc) == free &&
			site == RouteSpatialService.Instance.GetEffectiveLocation(npc) &&
			(exit is null || npc.Party is null && ReferenceEquals(exit.Origin, npc.Location) &&
			 ReferenceEquals(exit.Destination, destination) && ReferenceEquals(exit.Exit.Door, door) &&
			 VisibleExits(ai, npc, npc.Location).Any(x => ReferenceEquals(x, exit)) && npc.CanCross(exit).Success);

		internal bool Authorised() => SameSituation() && ai.ThinkingEnabled && ai.Thinking.Route("combat") != "off" &&
			NpcAgentRuntime.HasCombatAuthority(npc, ai) && CommandExecutionAuthority.IsCurrent(npc, false) &&
			NpcAgentRuntime.HasToolGrant(npc, ai, "withdraw", routine) &&
			(exit is null || NpcAgentRuntime.HasToolGrant(npc, ai, "move", routine) &&
				!(ai.PatrolAssignment != Guid.Empty && NpcEmbodiedIntentEffect.For(npc, ai.Id)?.Patrol is { Running: true } state &&
					state.Assignment == ai.PatrolAssignment && state.Deadline > DateTime.UtcNow));

		private void Resolved(CombatMoveResult resolution)
		{
			var result = ReferenceEquals(resolution, CombatMoveResult.Irrelevant)
				? NpcToolOutcome.Refused("The situation changed before you could withdraw.")
				: Result();
			Report(result);
			if (MayReview && result.Succeeded && ReferenceEquals(npc.Body, body) &&
			    NpcAgentRuntime.HasToolGrant(npc, ai, "withdraw", routine) && CommandExecutionAuthority.IsCurrent(npc, false))
				ReviewQueued = NpcAgentRuntime.ReviewDisengagement(ai, npc, fight);
		}

		internal override void Cancelled()
		{
			if (_issued) return;
			_issued = true;
			Report(NpcToolOutcome.Refused("Your queued withdrawal ended before you could attempt it."));
		}

		public override ICombatMove? GetCombatMove(ICharacter actor)
		{
			if (_issued || !ReferenceEquals(actor, npc)) return null;
			_issued = true;
			if (!Authorised() || !MayAttemptWithdrawal(actor))
			{
				Report(NpcToolOutcome.Refused("The situation changed before you could withdraw."));
				return null;
			}
			return new SelectedWithdrawal(this)
			{
				Assailant = actor, RequiredExit = exit,
				AllowedRooms = destination is null ? new HashSet<long>() : new HashSet<long> { destination.Id },
				MayWithdraw = () => Authorised() && MayAttemptWithdrawal(npc)
			};
		}

		private sealed class SelectedWithdrawal(Withdrawal request) : FleeMove
		{
			private bool _resolved;

			public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
			{
				if (_resolved) return CombatMoveResult.Irrelevant;
				_resolved = true;
				var result = base.ResolveMove(defenderMove);
				request.Resolved(result);
				return result;
			}
		}

		public override string Describe(IPerceiver voyeur) => "attempting to withdraw from this fight";
	}
}
