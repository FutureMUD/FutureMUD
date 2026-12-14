#nullable enable

using MudSharp.Body;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Shape;
using MudSharp.Movement;
using MudSharp.NPC.AI;
using MudSharp.RPG.Checks;

namespace MudSharp.Combat.Moves;

public class FleeMove : CombatMoveBase
{
	/// <summary>Optional rooms this fleeing actor is permitted to enter.</summary>
	public IReadOnlySet<long>? AllowedRooms { get; init; }

	/// <summary>Optional execution-time validation for a scoped flee destination.</summary>
	public Func<long, bool>? CanEnterRoom { get; init; }

	// A single selected escape must never substitute a different way out, even to the same room.
	internal IRoomExit? RequiredExit { get; init; }
	internal Func<bool>? MayWithdraw { get; init; }

	internal static bool CanPursuerFollowFleeingTarget(ICharacter pursuer, ICharacter fleeingTarget, long destinationRoomId)
	{
		var hunt = pursuer.EffectsOfType<CreaturePursuitEffect>()
			.FirstOrDefault(x => x.EmbodiedControllerId != 0 && x.TargetId == fleeingTarget.Id);
		return hunt is null || hunt.Ai is CreatureAIBase huntAi &&
			   huntAi.CanEmbodiedHuntPursueInto(pursuer, hunt, fleeingTarget, destinationRoomId);
	}

	private ICombat? _combat;
	private IRoom? _origin;
	private IBody? _body;
	private ICharacter? _mover;
	private RoomLayer _layer;
	private readonly record struct Pursuer(ICharacter Character, IBody Body, ICharacter Mover);

	public override string Description => "Fleeing from combat";
	public override double BaseDelay => Gameworld.GetStaticDouble("FleeMoveBaseDelay");
	public static double BaseStaminaCost(IFuturemud gameworld) => 0.0;
	public static double MoveStaminaCost(ICharacter assailant) => 0.0;

	public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
	{
		using var execution = CommandExecutionScope.EnterMove(this);
		if (MayWithdraw?.Invoke() == false) return CombatMoveResult.Irrelevant;
		_combat = Assailant.Combat;
		_origin = Assailant.Location;
		_body = Assailant.Body;
		_mover = Assailant.GetCombatMover();
		_layer = Assailant.RoomLayer;
		if (!CanStillFlee()) return CombatMoveResult.Irrelevant;

		var canLeave = _combat!.CanFreelyLeaveCombat(Assailant);
		if (!CanStillFlee()) return CombatMoveResult.Irrelevant;
		if (canLeave)
		{
			if (MayWithdraw?.Invoke() == false) return CombatMoveResult.Irrelevant;
			_combat.LeaveCombat(Assailant);
			return OutcomeOf(!ReferenceEquals(Assailant.Combat, _combat), Difficulty.Automatic);
		}

		if (Assailant.PositionState.MoveRestrictions == MovementAbility.Restricted &&
		    Assailant.PositionState.TransitionOnMovement is { } transition)
		{
			Assailant.MovePosition(transition, PositionModifier.None, null, null, null, true);
		}
		if (!CanStillFlee()) return CombatMoveResult.Irrelevant;
		if (!Assailant.PositionState.Upright && Assailant.Body.CanStand(false) && CanStillFlee())
		{
			Assailant.MovePosition(PositionStanding.Instance, PositionModifier.None, null, null, null);
		}
		if (!CanStillFlee()) return CombatMoveResult.Irrelevant;

		var pursuers = SelectPursuers();
		if (pursuers.Length == 0) return OutcomeOf(TryWithdraw(pursuers), Difficulty.Automatic);

		var temporaryPaces = new List<(ICharacter Mover, PreFleeSpeed Effect)>();
		try
		{
			PreparePace(Assailant, _mover!, temporaryPaces);
			foreach (var pursuer in pursuers)
			{
				if (!CanStillFlee()) return CombatMoveResult.Irrelevant;
				if (CanPursue(pursuer)) PreparePace(pursuer.Character, pursuer.Mover, temporaryPaces);
			}

			if (!CanStillFlee()) return CombatMoveResult.Irrelevant;
			var escapeTime = Assailant.ApplyMovementSpeedCheck(_mover!.MoveSpeed(null!), true);
			var times = new List<(Pursuer Pursuer, double Time)>();
			foreach (var pursuer in pursuers)
			{
				if (!CanStillFlee()) return CombatMoveResult.Irrelevant;
				if (!CanPursue(pursuer)) continue;
				var time = pursuer.Character.ApplyMovementSpeedCheck(pursuer.Mover.MoveSpeed(null!), false);
				if (CanPursue(pursuer)) times.Add((pursuer, time));
			}
			if (!CanStillFlee()) return CombatMoveResult.Irrelevant;

			if (Assailant.MeleeRange && times.Any(x => CanStopInMelee(x.Pursuer)))
			{
				var stopper = ResolveOpposition(times, escapeTime);
				if (!CanStillFlee()) return CombatMoveResult.Irrelevant;
				if (stopper is { } opponent)
				{
					if (RecentFleeBlocker.Record(Assailant, opponent))
						Report("@ try|tries to break away, but $1 $1|stop|stops &0.", opponent);
					return OutcomeOf(false, Difficulty.Normal);
				}
			}

			var activePursuers = times.Where(x => CanPursue(x.Pursuer)).ToArray();
			var progressed = TryWithdraw(activePursuers.Select(x => x.Pursuer).ToArray());
			return OutcomeOf(progressed, progressed && activePursuers.All(x => x.Time > escapeTime)
				? Difficulty.Easy : Difficulty.Normal);
		}
		finally
		{
			foreach (var (mover, effect) in temporaryPaces)
			{
				if (mover.EffectsOfType<PreFleeSpeed>().Contains(effect)) mover.RemoveEffect(effect, true);
			}
		}
	}

	private bool CanStillFlee() => CanContinueCommand() && _combat is not null && _origin is not null &&
		ReferenceEquals(Assailant.Combat, _combat) && _combat.Combatants.Any(x => ReferenceEquals(x, Assailant)) &&
		Assailant.State.IsAble() && ReferenceEquals(Assailant.Body, _body) && ReferenceEquals(Assailant.GetCombatMover(), _mover) &&
		ReferenceEquals(Assailant.Location, _origin) && Assailant.RoomLayer == _layer &&
		Assailant.Movement is null && _mover!.Movement is null;

	private bool CanPursue(Pursuer pursuer) => ReferenceEquals(pursuer.Character.Combat, _combat) &&
		_combat!.Combatants.Any(x => ReferenceEquals(x, pursuer.Character)) && ReferenceEquals(pursuer.Character.CombatTarget, Assailant) &&
		ReferenceEquals(pursuer.Character.Body, pursuer.Body) && ReferenceEquals(pursuer.Character.GetCombatMover(), pursuer.Mover) &&
		pursuer.Character.State.IsAble() && pursuer.Character.CombatStrategyMode != CombatStrategyMode.Flee &&
		pursuer.Character.CombatSettings.PursuitMode != PursuitMode.NeverPursue && pursuer.Character.Movement is null &&
		pursuer.Mover.Movement is null && ReferenceEquals(pursuer.Character.Location, _origin) && pursuer.Character.RoomLayer == _layer;

	private bool CanStopInMelee(Pursuer pursuer) => Assailant.MeleeRange && pursuer.Character.MeleeRange &&
		CanPursue(pursuer) && RouteCombatMovementUtilities.ArePhysicallyImmediate(Assailant, pursuer.Character);

	private Pursuer[] SelectPursuers() => _combat!.Combatants.OfType<ICharacter>().ToArray()
		.Select(x => new Pursuer(x, x.Body, x.GetCombatMover()))
		.Where(x => CanPursue(x) && (x.Character.CombatSettings.PursuitMode != PursuitMode.OnlyAttemptToStop || CanStopInMelee(x)))
		.Where(x => x.Character.CombatSettings.PursuitMode != PursuitMode.OnlyPursueIfWholeGroupPursue ||
		            x.Character.Party is not { } party || party.CharacterMembers.All(WillPartyMemberPursue))
		.ToArray();

	private bool WillPartyMemberPursue(ICharacter member) => member.CombatSettings.PursuitMode switch
	{
		PursuitMode.AlwaysPursue => ReferenceEquals(member.Combat, _combat),
		PursuitMode.OnlyPursueIfWholeGroupPursue => true,
		PursuitMode.OnlyAttemptToStop => Assailant.MeleeRange && member.MeleeRange &&
			RouteCombatMovementUtilities.ArePhysicallyImmediate(Assailant, member),
		_ => false
	};

	private ICharacter? ResolveOpposition(List<(Pursuer Pursuer, double Time)> times, double escapeTime)
	{
		var fleeCheck = Gameworld.GetCheck(CheckType.FleeMeleeCheck);
		var difficulty = Difficulty.Easy.StageUp(times.Count(x => x.Time <= escapeTime));
		var fleeRoll = fleeCheck.Check(Assailant, difficulty);
		var oppose = Gameworld.GetCheck(CheckType.OpposeFleeMeleeCheck);
		var successes = new List<(Pursuer Pursuer, OpposedOutcomeDegree Degree)>();
		foreach (var (pursuer, time) in times)
		{
			if (!CanStillFlee()) return null;
			if (!CanStopInMelee(pursuer)) continue;
			var outcome = new OpposedOutcome(fleeRoll,
				oppose.Check(pursuer.Character, time >= escapeTime ? Difficulty.Normal : Difficulty.VeryHard, Assailant));
			if (outcome.Outcome == OpposedOutcomeDirection.Opponent && CanStopInMelee(pursuer))
				successes.Add((pursuer, outcome.Degree));
		}
		return successes.Where(x => CanStopInMelee(x.Pursuer)).WhereMax(x => x.Degree)
			.Select(x => x.Pursuer.Character).GetRandomElement();
	}

	private static void PreparePace(ICharacter character, ICharacter mover,
		List<(ICharacter Mover, PreFleeSpeed Effect)> temporaryPaces)
	{
		var position = mover.PositionState;
		var fastest = mover.Speeds.Where(x => x.Position == position).FirstMin(x => x.Multiplier);
		if (fastest is null) return;
		if (!character.EffectsOfType<PreFleeSpeed>().Any())
			character.AddEffect(new PreFleeSpeed(character, character.CurrentSpeeds.Values.ToArray()));
		if (!ReferenceEquals(character, mover) && !mover.EffectsOfType<PreFleeSpeed>().Any())
		{
			var saved = new PreFleeSpeed(mover, mover.CurrentSpeeds.Values.ToArray());
			mover.AddEffect(saved);
			temporaryPaces.Add((mover, saved));
		}
		mover.CurrentSpeeds[position] = fastest;
	}

	private bool PermittedExit(IRoomExit exit) =>
		(RequiredExit is null || ReferenceEquals(RequiredExit, exit)) &&
		(AllowedRooms is null || AllowedRooms.Contains(exit.Destination.Id)) &&
		CanEnterRoom?.Invoke(exit.Destination.Id) != false;

	private bool TryWithdraw(Pursuer[] pursuers)
	{
		if (!CanStillFlee() || MayWithdraw?.Invoke() == false) return false;
		if (Assailant.MeleeRange)
		{
			var opponents = _combat!.Combatants.Where(x => ReferenceEquals(x.CombatTarget, Assailant) && x.MeleeRange).ToArray();
			if (!CanStillFlee() || MayWithdraw?.Invoke() == false) return false;
			Assailant.MeleeRange = false;
			if (Assailant.MeleeRange || !CanStillFlee()) return false;
			CommandExecutionScope.MarkCommitted();
			Assailant.RemoveAllEffects<ClinchEffect>(fireRemovalAction: true);
			foreach (var opponent in opponents)
			{
				if (!CanStillFlee()) break;
				if (!ReferenceEquals(opponent.Combat, _combat) || !ReferenceEquals(opponent.CombatTarget, Assailant)) continue;
				opponent.MeleeRange = false;
				opponent.RemoveAllEffects<ClinchEffect>(x => ReferenceEquals(x.Target, Assailant), true);
			}
			if (CanStillFlee())
			{
				Assailant.RemoveAllEffects<RecentFleeBlocker>();
				if (AllowedRooms is null && CanEnterRoom is null && RequiredExit is null)
					RouteCombatMovementUtilities.TryRetreatAlongRoute(Assailant, pursuers.Where(CanPursue).Select(x => x.Character));
				Report("@ break|breaks away from melee.");
			}
			return true;
		}

		if (_origin!.RouteDefinition is not null && AllowedRooms is null && CanEnterRoom is null && RequiredExit is null &&
		    RouteCombatMovementUtilities.TryRetreatAlongRoute(Assailant, pursuers.Where(CanPursue).Select(x => x.Character)))
		{
			Assailant.RemoveAllEffects<RecentFleeBlocker>();
			Assailant.RemoveAllEffects(x => x.IsEffectType<ISneakEffect>());
			Report("@ retreat|retreats along the route.");
			return true;
		}

		var exits = _origin.ExitsFor(Assailant).ToArray()
			.Where(x => CanStillFlee() && PermittedExit(x) && Assailant.CanCross(x).Success).ToList();
		if (!CanStillFlee()) return false;
		if (exits.Count == 0)
		{
			if (RecentFleeBlocker.Record(Assailant)) Assailant.Send("You have nowhere to flee.");
			return false;
		}

		var exit = exits.Where(x => x.Destination.Characters.All(y => !ReferenceEquals(y.Combat, _combat)))
			.GetRandomElement() ?? exits.GetRandomElement();
		if (Assailant.EffectsOfType<RecentFleeBlocker>().Any(x => x.ExitWasBlocked) &&
		    !MudSharp.Movement.Movement.CanStartMovement(_mover!, exit)) return false;
		if (!CanStillFlee()) return false;
		Assailant.RemoveAllEffects(x => x.IsEffectType<ISneakEffect>());
		if (!CanStillFlee()) return false;
		var escape = new PendingCombatEscape(Assailant, exit);
		Assailant.AddEffect(escape);
		if (!CanStillFlee() || MayWithdraw?.Invoke() == false || !PermittedExit(exit) || !_origin.ExitsFor(Assailant).Any(x => ReferenceEquals(x.Exit, exit.Exit) &&
		    ReferenceEquals(x.Destination, exit.Destination)))
		{
			escape.Cancel();
			if (CanStillFlee() && RecentFleeBlocker.Record(Assailant)) Assailant.Send("Your escape route is blocked.");
			return false;
		}
		if (!CanStillFlee() || MayWithdraw?.Invoke() == false || !PermittedExit(exit) || !Assailant.Move(exit, new Emote("fleeing from combat", Assailant)) ||
		    !(escape.TraversalInProgress || escape.Completed))
		{
			escape.Cancel();
			if (CanStillFlee()) RecentFleeBlocker.Record(Assailant);
			return false;
		}
		CommandExecutionScope.MarkCommitted();
		Assailant.RemoveAllEffects<RecentFleeBlocker>();
		FollowThroughExit(pursuers, exit, escape);
		return true;
	}

	private void FollowThroughExit(IEnumerable<Pursuer> pursuers, IRoomExit exit, PendingCombatEscape escape)
	{
		foreach (var pursuer in pursuers)
		{
			if (!CanContinueCommand() || !ReferenceEquals(Assailant.Combat, _combat) ||
			    !(escape.TraversalInProgress || escape.Completed)) break;
			if (!CanPursue(pursuer)) continue;
			var character = pursuer.Character;
			if (character.CombatSettings.PursuitMode == PursuitMode.OnlyAttemptToStop) continue;
			if (character.CombatSettings.PursuitMode == PursuitMode.OnlyPursueIfWholeGroupPursue &&
			    character.Party is { } party && (party.Leader != character || !party.CharacterMembers.All(WillPartyMemberPursue))) continue;

			if (!CanPursuerFollowFleeingTarget(character, Assailant, exit.Destination.Id)) continue;
			using var pursuit = CommandExecutionScope.EnterIndependent();
			character.Move(exit, new Emote("in pursuit of $0", character, Assailant));
		}
	}

	private CombatMoveResult OutcomeOf(bool progressed, Difficulty recovery)
	{
		if (progressed) CommandExecutionScope.MarkCommitted();
		return new CombatMoveResult { MoveWasSuccessful = progressed, RecoveryDifficulty = recovery };
	}

	private void Report(string text, params IPerceivable[] opponents) => Assailant.OutputHandler.Handle(new EmoteOutput(
		new Emote(text, Assailant, [Assailant, .. opponents]), style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
}
