#nullable enable

using MudSharp.Combat;
using MudSharp.Combat.Moves;
using MudSharp.Combat.Strategies;
using MudSharp.Character.Heritage;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Effects;
using MudSharp.NPC.AI.Groups;
using MudSharp.RPG.Checks;
using MudSharp.Movement;

namespace MudSharp.NPC.AI;

public abstract partial class CreatureAIBase
{
	protected abstract bool CanSeekHunt(ICharacter actor);
	protected abstract bool HuntPolicyExpired(ICharacter actor, CreaturePursuitEffect hunt);
	protected abstract CreaturePursuitEffect CreateHunt(ICharacter actor, ICharacter target);
	protected virtual bool HuntCompleted(ICharacter actor, CreaturePursuitEffect hunt) => false;
	protected virtual void EndHunt(ICharacter actor, CreaturePursuitEffect hunt) => actor.RemoveEffect(hunt);
	protected virtual void ClearHuntPaths(ICharacter actor) => actor.RemoveAllEffects<FollowingPath>(fireRemovalAction: true);

	protected bool BeginHunt(ICharacter actor, ICharacter target)
	{
		if (actor.EffectsOfType<CreaturePursuitEffect>().Any() || !CanHuntTarget(actor, target)) return false;
		var hunt = CreateHunt(actor, target);
		ClearHuntPaths(actor);
		actor.AddEffect(hunt, Hunting.PursuitTimeout);
		return AdvanceHunt(actor, hunt);
	}

	protected bool TickHunt(ICharacter actor)
	{
		var hunt = actor.EffectsOfType<CreaturePursuitEffect>().FirstOrDefault(x => x.AiId == Id);
		if (hunt is not null)
		{
			if (!EmbodiedHuntAuthorityCurrent(actor, hunt))
			{
				hunt.Phase = AnimalHuntPhase.Abandoned;
				if (actor.Combat is null) EndHunt(actor, hunt);
				return true;
			}
			return AdvanceHunt(actor, hunt);
		}
		if (actor.Combat is not null || actor.Movement is not null || !CharacterState.Able.HasFlag(actor.State) ||
		    !CanSeekHunt(actor) ||
		    actor.CombinedEffectsOfType<IEffect>().Any(x => x.IsBlockingEffect("general"))) return false;
		if (PrepareHuntingSite(actor)) return true;
		AcquireRangedTargets(actor);
		var prey = RankPrey(actor, actor.Location.Characters.Concat(actor.SeenTargets.OfType<ICharacter>())).FirstOrDefault();
		if (prey is not null) return BeginHunt(actor, prey);
		// Waiting predators stay at their prepared site instead of wandering after rejected prey.
		return Hunting.Opening != AnimalHuntOpening.Direct;
	}

	private bool EmbodiedHuntAuthorityCurrent(ICharacter actor, CreaturePursuitEffect hunt)
	{
		// Switching ownership modes must not leave a previously persisted hunt executing
		// under the other controller's authority.
		if (hunt.EmbodiedControllerId == 0) return !Hunting.EmbodiedControl;
		if (!Hunting.EmbodiedControl) return false;
		if (actor is not INPC npc || hunt.EmbodiedAllowedRooms is null ||
		    !hunt.EmbodiedAllowedRooms.Contains(actor.Location.Id)) return false;
		var controller = npc.AIs.OfType<AIControlledAI>().FirstOrDefault(x => x.Id == hunt.EmbodiedControllerId);
		var target = hunt.Target;
		return controller is not null && controller.AllowedRoomIds.Count <= CreaturePursuitEffect.MaxEmbodiedAllowedRooms &&
		       controller.AllowedRoomIds.Contains(actor.Location.Id) &&
		       target is not null && target.Id == hunt.TargetId && !target.IsPlayerCharacter && AnimalLineageHelper.IsAnimal(target) &&
		       NpcAgentRuntime.MayContinueEmbodiedHunt(actor, controller, target);
	}

	private static bool HuntRoomAllowed(ICharacter actor, CreaturePursuitEffect hunt, long roomId)
	{
		if (hunt.EmbodiedAllowedRooms is null) return true;
		return hunt.EmbodiedAllowedRooms.Contains(roomId) && actor is INPC npc &&
		       npc.AIs.OfType<AIControlledAI>().FirstOrDefault(x => x.Id == hunt.EmbodiedControllerId)
		       ?.AllowedRoomIds.Contains(roomId) == true;
	}

	internal bool CanEmbodiedHuntPursueInto(ICharacter actor, CreaturePursuitEffect hunt, ICharacter prey, long roomId) =>
		hunt.EmbodiedControllerId != 0 && hunt.TargetId == prey.Id && ReferenceEquals(hunt.Target, prey) &&
		EmbodiedHuntAuthorityCurrent(actor, hunt) && HuntRoomAllowed(actor, hunt, roomId);

	private static IReadOnlySet<long>? CurrentEmbodiedHuntRooms(ICharacter actor, CreaturePursuitEffect hunt)
	{
		if (hunt.EmbodiedAllowedRooms is null) return null;
		if (actor is not INPC npc) return new HashSet<long>();
		var controller = npc.AIs.OfType<AIControlledAI>().FirstOrDefault(x => x.Id == hunt.EmbodiedControllerId);
		return controller is null ? new HashSet<long>() : hunt.EmbodiedAllowedRooms
			.Intersect(controller.AllowedRoomIds).ToHashSet();
	}

	protected bool PrepareHuntingSite(ICharacter actor)
	{
		if (Hunting.Opening == AnimalHuntOpening.Direct) return false;
		if (Hunting.Opening == AnimalHuntOpening.TrapWait &&
		    ResolveHomeBase(actor).HomeRoom is { } homeRoom && !ReferenceEquals(homeRoom, actor.Location) &&
		    !IsGroupControlled(actor, GroupAIControlScope.Movement))
		{
			// A completed or abandoned pursuit must not turn the retreat room into a new waiting site.
			CheckPathingEffect(actor, true);
			return true;
		}
		if (Hunting.Opening == AnimalHuntOpening.TrapWait && !ResolveHomeBase(actor).HasAnchor)
		{
			// Constructing the hunting site is how a hungry trap predator obtains food.
			// The ordinary denning idle strategy deliberately waits until hunger is satisfied.
			if (HomeStrategy == AnimalHomeStrategyType.Denning) EvaluateBurrowLifecycle(actor);
			else HomeStrategyHandler.EvaluateIdle(this, actor);
			if (actor.CombinedEffectsOfType<IEffect>().Any(x => x.IsBlockingEffect("general"))) return true;
		}
		if (Hunting.PreferredLayer is { } layer && actor.RoomLayer != layer &&
		    actor.Location.Terrain(actor).TerrainLayers.Contains(layer) && actor.CouldTransitionToLayer(layer))
		{
			var path = new FollowingMultiLayerPath(actor, [], layer, layer) { PathingOwner = this };
			actor.AddEffect(path);
			FollowPathAction(actor, path);
			return true;
		}
		if (!actor.AffectedBy<IHideEffect>() && !actor.CombinedEffectsOfType<IEffect>().Any(x => x.IsBlockingEffect("general")))
		{
			actor.ExecuteCommand("hide");
			// A failed hide must not permanently prevent an otherwise legal hunt.
			return actor.Effects.Any(x => x.IsBlockingEffect("general"));
		}
		return false;
	}

	protected bool HuntExpired(ICharacter actor, CreaturePursuitEffect hunt)
	{
		var origin = Gameworld.Rooms.Get(hunt.OriginRoomId);
		return RuntimeClock.UtcNow >= hunt.Deadline || RuntimeClock.UtcNow - hunt.LastSeen > Hunting.LostTimeout ||
		       origin is null || actor.DistanceBetween(origin, (uint)Hunting.PursuitRange) < 0 ||
		       HuntPolicyExpired(actor, hunt);
	}

	protected bool AdvanceHunt(ICharacter actor, CreaturePursuitEffect hunt)
	{
		if (HuntExpired(actor, hunt)) hunt.Phase = AnimalHuntPhase.Abandoned;
		if (hunt.Phase == AnimalHuntPhase.Abandoned)
		{
			if (actor.Combat is not null) return true; // The tactic hook performs an ordinary disengagement.
			EndHunt(actor, hunt);
			return false;
		}
		if (actor.Movement is not null) return true;
		var target = hunt.Target;
		var observed = target is not null && CanObserveTarget(actor, target);
		if (observed)
		{
			if (hunt.EmbodiedAllowedRooms is not null && !HuntRoomAllowed(actor, hunt, target!.Location.Id))
			{
				hunt.Phase = AnimalHuntPhase.Abandoned;
				return true;
			}
			hunt.Observe(target!);
			if (target!.State.IsDead())
			{
				actor.RemoveEffect(hunt);
				return HuntCompleted(actor, hunt);
			}
			if (PreyRejection(actor, target, true) is not null || AssessPrey(actor, target).Score < HuntThreshold(actor, true))
			{
				hunt.Phase = AnimalHuntPhase.Abandoned;
				return true;
			}
		}
		if (actor.Combat is not null)
		{
			if (actor.CombatTarget is ICharacter opponent && opponent.Id != hunt.TargetId)
			{
				EndHunt(actor, hunt); // Self-defence against a new attacker owns this fight.
				return false;
			}
			return true;
		}
		if (hunt.Phase == AnimalHuntPhase.Withdrawing) hunt.Phase = AnimalHuntPhase.Shadowing;
		if (actor.CombinedEffectsOfType<IEffect>().Any(x => x.IsBlockingEffect("general") || x.IsBlockingEffect("movement"))) return true;
		if (hunt.Phase == AnimalHuntPhase.Shadowing && observed && !target!.State.IsDisabled())
		{
			// Stay outside melee reach while maintaining a real sighting; never inspect drug doses or hidden health.
			if (actor.ColocatedWith(target)) TryMoveAwayFromAwarenessThreats(actor, [target], CurrentEmbodiedHuntRooms(actor, hunt));
			return true;
		}
		if (observed && ReferenceEquals(actor.Location, target!.Location) &&
		    (actor.Location.RouteDefinition is null || actor.CanEngage(target)))
		{
			QueueHuntEngagement(actor, target, hunt);
			return true;
		}
		if (FollowHuntObservation(actor, hunt)) return true;
		return true; // Bounded by lost-sighting and total deadlines.
	}

	protected void QueueHuntEngagement(ICharacter actor, ICharacter target, CreaturePursuitEffect hunt)
	{
		if (!actor.CanEngage(target)) { hunt.Phase = AnimalHuntPhase.Abandoned; return; }
		BlockingDelayedAction? delay = null;
		delay = new CreatureEngagementDelay(actor, Id, _ =>
		{
			actor.RemoveEffect(delay!);
			var returning = hunt.Phase == AnimalHuntPhase.Shadowing;
			if (!actor.EffectsOfType<CreaturePursuitEffect>().Contains(hunt) || hunt.Phase == AnimalHuntPhase.Abandoned ||
			    !EmbodiedHuntAuthorityCurrent(actor, hunt) || hunt.TargetId != target.Id || HuntExpired(actor, hunt) ||
			    !actor.CanEngage(target) || PreyRejection(actor, target, returning) is not null ||
			    AssessPrey(actor, target).Score < HuntThreshold(actor, returning))
			{
				hunt.Phase = AnimalHuntPhase.Abandoned;
				return;
			}
			if (returning && !target.State.IsDisabled()) return;
			if (hunt.Phase == AnimalHuntPhase.Approach) hunt.Phase = AnimalHuntPhase.Opening;
			else hunt.Phase = AnimalHuntPhase.Fighting;
			PredatorAIHelpers.EngageTarget(actor, target, EngageEmote);
		});
		actor.AddEffect(delay, TimeSpan.FromMilliseconds(Math.Max(1, Dice.Roll(EngageDelayDiceExpression))));
	}

	protected virtual bool FollowHuntObservation(ICharacter actor, CreaturePursuitEffect hunt)
	{
		var room = Gameworld.Rooms.Get(hunt.LastRoomId);
		if (hunt.EmbodiedAllowedRooms is not null && room is not null && !HuntRoomAllowed(actor, hunt, room.Id))
		{
			hunt.Phase = AnimalHuntPhase.Abandoned;
			return false;
		}
		if (room is not null && room != actor.Location)
		{
			var path = actor.PathBetween(room, (uint)Hunting.PursuitRange, GetAnimalSuitabilityFunction(actor)).ToList();
			if (hunt.EmbodiedAllowedRooms is not null && path.Any(x => !HuntRoomAllowed(actor, hunt, x.Destination.Id)))
			{
				hunt.Phase = AnimalHuntPhase.Abandoned;
				return false;
			}
			return path.Count > 0 && actor.CanMove(path[0]) && actor.Move(path[0]);
		}
		// Use the same physical track checks as a player search, only at the last observed site.
		// Route-room tracks require an exact-coordinate path and are deliberately not reduced to an exit.
		if (actor.Location.RouteDefinition is not null) return false;
		var vision = Gameworld.GetCheck(CheckType.SearchForTracksCheck).CheckAgainstAllDifficulties(actor, Difficulty.Normal, null);
		var smell = Gameworld.GetCheck(CheckType.SearchForTracksByScentScheck).CheckAgainstAllDifficulties(actor, Difficulty.Normal, null);
		var exits = actor.Location.Tracks.Where(x => !x.Deleted && x.RoomLayer == actor.RoomLayer && !x.TurnedAround &&
			        x.ToRoomExit is not null && (vision[x.VisualTrackDifficulty(actor)].Outcome == Outcome.MajorPass || smell[x.OlfactoryTrackDifficulty(actor)].IsPass()))
			// Those outcomes reveal race, not exact identity. Ambiguous same-race trails must not reveal the prey's route.
			.Where(x => x.Character?.Race.Id == hunt.LastRaceId).Select(x => x.ToRoomExit!).Distinct().ToList();
		if (exits.Count != 1) return false;
		var exit = exits[0];
		if (hunt.EmbodiedAllowedRooms is not null && !HuntRoomAllowed(actor, hunt, exit.Destination.Id))
		{
			hunt.Phase = AnimalHuntPhase.Abandoned;
			return false;
		}
		if (hunt.EmbodiedAllowedRooms is not null && !hunt.EmbodiedAllowedRooms.Contains(exit.Destination.Id))
		{
			hunt.Phase = AnimalHuntPhase.Abandoned;
			return false;
		}
		if (!GetAnimalSuitabilityFunction(actor)(exit) || !actor.CanMove(exit)) return false;
		hunt.FollowDetectedTrail(exit.Destination);
		return actor.Move(exit);
	}

	internal bool SelectHuntMove(ICharacter actor, CreaturePursuitEffect hunt, out ICombatMove? move)
	{
		move = null;
		var target = hunt.Target;
		if (target is null || actor.CombatTarget != target) return false;
		if (hunt.EmbodiedAllowedRooms is not null && !HuntRoomAllowed(actor, hunt, target.Location.Id))
			hunt.Phase = AnimalHuntPhase.Abandoned;
		if (HuntExpired(actor, hunt) || HuntingAttackPermissionRejection(actor, target) is not null)
			hunt.Phase = AnimalHuntPhase.Abandoned;
		if (CanObserveTarget(actor, target))
		{
			if (PreyRejection(actor, target, true) is not null || AssessPrey(actor, target).Score < HuntThreshold(actor, true))
				hunt.Phase = AnimalHuntPhase.Abandoned;
			else hunt.Observe(target);
		}
		if (hunt.Phase is AnimalHuntPhase.Withdrawing or AnimalHuntPhase.Abandoned)
		{
			if (actor.EffectsOfType<IGrappling>().Any(x => x.Target == target)) move = new DropGrappledTargetMove(actor, target);
			else if (CombatForcedMovementUtilities.HasClinch(actor, target) && actor.CanSpendStamina(BreakClinchMove.MoveStaminaCost(actor)))
				move = new BreakClinchMove(actor, target);
			else if (!actor.CombinedEffectsOfType<IBeingGrappled>().Any() && actor.CanMove(CanMoveFlags.IgnoreCancellableActionBlockers))
				move = new FleeMove
				{
					Assailant = actor,
					AllowedRooms = CurrentEmbodiedHuntRooms(actor, hunt),
					CanEnterRoom = roomId => EmbodiedHuntAuthorityCurrent(actor, hunt) && HuntRoomAllowed(actor, hunt, roomId)
				};
			return true;
		}
		if (hunt.Phase == AnimalHuntPhase.Opening && Hunting.Followup != AnimalHuntFollowup.VenomWithdrawal &&
		    SelectHuntOpeningBackstab(actor, target) is { } backstab)
		{
			move = backstab;
			return true;
		}
		if (hunt.Phase == AnimalHuntPhase.Opening && Hunting.Opening == AnimalHuntOpening.Ambush &&
		    Hunting.Followup != AnimalHuntFollowup.VenomWithdrawal)
		{
			var attack = actor.Race.UsableNaturalWeaponAttacks(actor, target, false, BuiltInCombatMoveType.AmbushAttack)
				.Where(x => actor.CanSpendStamina(NaturalAttackMove.MoveStaminaCost(actor, x.Attack)))
				.FirstOrDefault(x => AmbushAttackMove.CanAmbush(actor, target, x.Attack));
			if (attack is not null) { move = new AmbushAttackMove(actor, attack, target); return true; }
			hunt.Phase = AnimalHuntPhase.Fighting;
		}
		if (Hunting.Followup == AnimalHuntFollowup.Extract && actor.ColocatedWith(target))
		{
			move = SelectExtraction(actor, target);
			if (move is not null) return true;
		}
		if (Hunting.Followup == AnimalHuntFollowup.VenomWithdrawal && !hunt.VenomDelivered && actor.ColocatedWith(target) && actor.MeleeRange)
		{
			var clinch = CombatForcedMovementUtilities.HasClinch(actor, target);
			var attack = actor.Race.UsableNaturalWeaponAttacks(actor, target, false,
					clinch ? BuiltInCombatMoveType.EnvenomingAttackClinch : BuiltInCombatMoveType.EnvenomingAttack)
				.Where(x => actor.CanSpendStamina(NaturalAttackMove.MoveStaminaCost(actor, x.Attack))).GetWeightedRandom(x => x.Attack.Weighting);
			if (attack is not null)
			{
				move = clinch ? new EnvenomingClinchAttack(actor, target, attack, null) : new EnvenomingAttackMove(actor, attack, target);
				return true;
			}
		}
		return false;
	}

	internal static ICombatMove? SelectHuntOpeningBackstab(ICharacter actor, ICharacter target)
	{
		if (!actor.ColocatedWith(target) || actor.RoomLayer != target.RoomLayer || !actor.MeleeRange ||
		    !BackstabCombat.IsEligible(actor, target, false)) return null;
		var attack = actor.Race.UsableNaturalWeaponAttacks(actor, target, false, BuiltInCombatMoveType.BackstabAttackUnarmed)
			.Where(x => x.Attack is IBackstabAttack && x.Attack.Weighting > 0.0 &&
			            BackstabCombat.Validate(actor, target, new(x.Attack, null, x), out _))
			.GetWeightedRandom(x => x.Attack.Weighting);
		return attack is null ? null : new BackstabAttackUnarmedMove(actor, attack, target);
	}

	protected ICombatMove? SelectExtraction(ICharacter actor, ICharacter target)
	{
		if (!Hunting.PreferredLayer.HasValue) return null;
		if (Hunting.PreferredLayer.Value.IsUnderwater() && DrownerStrategy.TargetIsInnatelyWaterSafe(target)) return null;
		if (!CombatForcedMovementUtilities.CanHaulTarget(actor, target)) return null;
		if (!CombatForcedMovementUtilities.HasControlledGrapple(actor, target))
			return GrappleForControlStrategy.Instance.AttemptGrappleForControlOnly(actor);
		var layer = Hunting.PreferredLayer.Value;
		if (actor.RoomLayer == layer) return null;
		if (actor.Location.Terrain(actor).TerrainLayers.Contains(layer) && actor.CouldTransitionToLayer(layer))
		{
			var choice = CombatForcedMovementUtilities.FindBestForcedMovementAttack(actor, target, ForcedMovementVerbs.Pull, ForcedMovementTypes.Layer);
			return choice is null ? null : new ForcedMovementMove(actor, target, choice.Attack, ForcedMovementVerbs.Pull, layer)
				{ Weapon = choice.Weapon, NaturalAttack = choice.NaturalAttack };
		}
		var exit = actor.Location.ExitsFor(actor).Where(GetAnimalSuitabilityFunction(actor))
			.FirstOrDefault(x => x.Destination.Terrain(actor).TerrainLayers.Contains(layer));
		if (exit is null) return null;
		var exitChoice = CombatForcedMovementUtilities.FindBestForcedMovementAttack(actor, target, ForcedMovementVerbs.Pull, ForcedMovementTypes.Exit);
		return exitChoice is null ? null : new ForcedMovementMove(actor, target, exitChoice.Attack, ForcedMovementVerbs.Pull, exit)
			{ Weapon = exitChoice.Weapon, NaturalAttack = exitChoice.NaturalAttack };
	}

	internal void HuntMoveResolved(CreaturePursuitEffect hunt, ICombatMove move, CombatMoveResult result)
	{
		if (move is AmbushAttackMove) hunt.Phase = AnimalHuntPhase.Fighting;
		if (move is BackstabAttackUnarmedMove && !ReferenceEquals(result, CombatMoveResult.Irrelevant))
			hunt.Phase = AnimalHuntPhase.Fighting;
		if (Hunting.Followup == AnimalHuntFollowup.VenomWithdrawal && !hunt.VenomDelivered && result.EnvenomDelivered &&
		    move.CharacterTargets.Any(x => x.Id == hunt.TargetId))
		{
			hunt.RecordVenomDelivery();
			hunt.Phase = AnimalHuntPhase.Withdrawing;
		}
	}
}
