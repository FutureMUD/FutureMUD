using MudSharp.Economy.Civil;
using MudSharp.Character.Name;
using MudSharp.Combat;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Movement;
using MudSharp.NPC;
using MudSharp.NPC.AI;

namespace MudSharp.RPG.Law.PatrolStrategies;

public abstract class PatrolStrategyBase : IPatrolStrategy
{
    public abstract string Name { get; }

    protected PatrolStrategyBase(IFuturemud gameworld)
    {
        Gameworld = gameworld;
    }

    protected IFuturemud Gameworld { get; }

    protected virtual EnforcementStrategy MinimumEnforcementStrategyToAct => EnforcementStrategy.ArrestAndDetain;

    public virtual void HandlePatrolTick(IPatrol patrol)
    {
        if (patrol.ActiveEnforcementTarget != null)
        {
            PatrolTickActiveEnforcement(patrol);
            return;
        }

        if (PatrolTickGeneral(patrol))
        {
            return;
        }

        switch (patrol.PatrolPhase)
        {
            case PatrolPhase.Preperation:
                PatrolTickPreparationPhase(patrol);
                return;
            case PatrolPhase.Deployment:
                PatrolTickDeploymentPhase(patrol);
                return;
            case PatrolPhase.Return:
                PatrolTickReturnPhase(patrol);
                return;
            case PatrolPhase.Patrol:
                PatrolTickPatrolPhase(patrol);
                return;
        }
    }

    protected virtual bool PatrolTickGeneral(IPatrol patrol)
    {
        ILegalAuthority authority = patrol.LegalAuthority;
        patrol.PatrolLeader ??= patrol.PatrolMembers.GetRandomElement();
        if (patrol.PatrolLeader is null)
        {
            patrol.AbortPatrol();
            return true;
        }

        // Check for presence of criminals
        foreach (ICharacter person in patrol.PatrolLeader.Location.CharactersInSpatialVicinity(patrol.PatrolLeader))
        {
            var beingDraggedByPatrol = IsBeingDraggedByPatrol(patrol, person);
            if (!PatrolEnforcementPolicy.CanConsiderCandidate(
                    person == patrol.PatrolLeader || patrol.PatrolMembers.ContainsPhysicalInstance(person),
                    person.State.IsDead() || person.State.IsInStatis(),
                    () => patrol.PatrolLeader.CanSee(person),
                    () => person.AffectedBy<InCustodyOfEnforcer>(patrol.LegalAuthority),
                    () => person.AffectedBy<WarnedByEnforcer>(authority),
                    () => person.AffectedBy<Dragging.DragTarget>(authority) && !beingDraggedByPatrol,
                    () => person.AffectedBy<OnTrial>(authority)))
            {
                continue;
            }

            List<ICrime> crimes = authority.KnownCrimesForIndividual(person)
                                           .Where(x => EnforcementCustodyHelper.CrimeAppliesToVisibleCriminal(x, person))
                                           .Where(x => !x.HasBeenFinalised)
                                           .Where(x => !x.BailPosted)
                                           .Where(x => !MunicipalService.IsReleasedOnSummons(Gameworld, x))
                                           .Where(x => beingDraggedByPatrol
                                               ? x.Law.EffectiveEnforcementStrategy().IsArrestable()
                                               : x.Law.EffectiveEnforcementStrategy() >= MinimumEnforcementStrategyToAct)
                                           .ToList();
            var candidateAction = PatrolEnforcementPolicy.SelectCandidateAction(beingDraggedByPatrol, crimes.Any());
            if (candidateAction == PatrolCandidateAction.None)
            {
                continue;
            }

            ICrime targetCrime = crimes
                              .WhereMax(x => x.Law.EffectiveEnforcementStrategy())
                              .OrderByDescending(x => x.Law.EnforcementPriority)
                              .First();
            patrol.ActiveEnforcementTarget = person;
            patrol.ActiveEnforcementCrime = targetCrime;
            if (candidateAction == PatrolCandidateAction.ResumeCustody)
            {
                person.RemoveAllEffects(x => x.IsEffectType<WarnedByEnforcer>(), true);
                patrol.PatrolLeader.RemoveAllEffects<FollowingPath>(fireRemovalAction: true);
                return true;
            }

            patrol.WarnCriminal(person, targetCrime);
            patrol.PatrolLeader.RemoveAllEffects<FollowingPath>(fireRemovalAction: true);
            patrol.LegalAuthority.HandleDiscordNotificationOfEnforcement(targetCrime, patrol);
            return true;
        }

        return false;
    }

    protected abstract void PatrolTickPatrolPhase(IPatrol patrol);

    protected virtual IInventoryPlanTemplate NonLethalWeaponTemplate { get; } = new InventoryPlanTemplate(
        Futuremud.Games.First(), new List<InventoryPlanPhaseTemplate>
        {
            new(1, new List<IInventoryPlanAction>
            {
                new InventoryPlanActionWield(Futuremud.Games.First(), 0, 0,
                    item => item.GetItemType<IMeleeWeapon>()?.WeaponType.Classification ==
                            WeaponClassification.NonLethal, null, null)
            })
        });

    protected virtual IInventoryPlanTemplate LethalWeaponTemplate { get; } = new InventoryPlanTemplate(
        Futuremud.Games.First(), new List<InventoryPlanPhaseTemplate>
        {
            new(1, new List<IInventoryPlanAction>
            {
                new InventoryPlanActionWield(Futuremud.Games.First(), 0, 0,
                    item => item.GetItemType<IMeleeWeapon>()?.WeaponType.Classification !=
                            WeaponClassification.NonLethal, null, null)
                {
                    PrimaryItemFitnessScorer =
                        item => item.GetItemType<IMeleeWeapon>().WeaponType.Classification switch
                        {
                            WeaponClassification.Ceremonial => 100,
                            WeaponClassification.Military => 50,
                            WeaponClassification.Lethal => 30,
                            WeaponClassification.NonLethal => -100,
                            WeaponClassification.Training => -1000,
                            WeaponClassification.Shield => -150,
                            _ => 0
                        }
                }
            })
        });

    protected virtual void EngageInCombat(ICharacter member, ICharacter criminal, ICrime crime, IPatrol patrol)
    {
        if (member.Combat != null && member.CombatTarget == criminal)
        {
            return;
        }

        if (member.CanEngage(criminal))
        {
            member.Engage(criminal);
        }

        if (member.CombatTarget == criminal)
        {
            switch (crime.Law.EffectiveEnforcementStrategy())
            {
                case EnforcementStrategy.ArrestAndDetainedUnarmedOnly:
                    if (member.CombatSettings.PreferredMeleeMode.In(CombatStrategyMode.GrappleForControl,
                            CombatStrategyMode.GrappleForIncapacitation))
                    {
                        return;
                    }

                    ICharacterCombatSettings grapple = member.Gameworld.CharacterCombatSettings
                                        .FirstOrDefault(x =>
                                            x.PreferredMeleeMode.In(CombatStrategyMode.GrappleForControl,
                                                CombatStrategyMode.GrappleForIncapacitation) &&
                                            x.CanUse(member)
                                        );
                    if (grapple != null)
                    {
                        member.CombatSettings = grapple;
                    }

                    break;
                case EnforcementStrategy.ArrestAndDetainIfArmed:
                case EnforcementStrategy.ArrestAndDetain:
                case EnforcementStrategy.ArrestAndDetainNoWarning:
                    NonLethalWeaponTemplate.CreatePlan(member).ExecuteWholePlan();
                    break;
                case EnforcementStrategy.LethalForceArrestAndDetain:
                case EnforcementStrategy.LethalForceArrestAndDetainNoWarning:
                case EnforcementStrategy.KillOnSight:
                    LethalWeaponTemplate.CreatePlan(member).ExecuteWholePlan();
                    break;
            }
        }
    }

    private static void LeaveCombatIfAble(ICharacter member)
    {
        if (member.Combat?.CanFreelyLeaveCombat(member) == true)
        {
            member.Combat.LeaveCombat(member);
        }
    }

	private static bool IsBeingDraggedByPatrol(IPatrol patrol, ICharacter criminal)
	{
		return EnforcementCustodyHelper.IsBeingDraggedBy(patrol.PatrolMembers, criminal);
	}

	private bool TryStartDraggingHelplessCriminal(IPatrol patrol, ICharacter criminal)
	{
		if (!criminal.IsHelpless)
        {
            return false;
        }

		var localPatrolMembers = patrol.PatrolMembers
		                               .Where(x => x.ColocatedWith(criminal))
		                               .ToList();

		foreach (ICharacter member in localPatrolMembers)
		{
			LeaveCombatIfAble(member);
		}

		if (criminal.Combat is not null &&
		    criminal.MeleeRange &&
		    criminal.Combat.Combatants
		            .OfType<ICharacter>()
		            .Any(x =>
			            !CharacterInstanceIdentityComparer.SamePhysicalInstanceOrBody(x, criminal) &&
			            !patrol.PatrolMembers.ContainsPhysicalInstance(x)))
		{
			return true;
		}

		ICharacter random = localPatrolMembers
		                           .Where(x => x.State.IsAble())
		                           .FirstOrDefault(x => x.SamePhysicalInstance(patrol.PatrolLeader)) ??
		                    localPatrolMembers
		                   .Where(x => x.State.IsAble())
		                   .GetRandomElement();
		if (random is null)
		{
			return true;
		}

		if (EnforcementCustodyHelper.BeginDragging(random, criminal, localPatrolMembers.Where(x => !x.SamePhysicalInstance(random))) is not null)
		{
			EnforcementCustodyHelper.ReleaseGrapplesAndCombatAgainst(criminal, localPatrolMembers);
		}

		return true;
	}

    protected virtual void PatrolTickActiveEnforcement(IPatrol patrol)
    {
        ICharacter criminal = patrol.ActiveEnforcementTarget;
        ICrime crime = patrol.ActiveEnforcementCrime;
        ICharacter leader = patrol.PatrolLeader;

        if (criminal is null ||
            crime is null ||
            criminal.State.IsDead() ||
            criminal.State.IsInStatis() ||
            crime.HasBeenFinalised ||
            MunicipalService.IsReleasedOnSummons(Gameworld, crime) ||
            crime.Law.EffectiveEnforcementStrategy() == EnforcementStrategy.NoActiveEnforcement ||
            crime.BailPosted)
        {
            patrol.InvalidateActiveCrime();
            return;
        }

        if (criminal.AffectedBy<InCustodyOfEnforcer>(patrol.LegalAuthority))
        {
            patrol.InvalidateActiveCrime();
            return;
        }

        if (IsBeingDraggedByPatrol(patrol, criminal))
        {
            criminal.RemoveAllEffects(x => x.IsEffectType<WarnedByEnforcer>(), true);
        }

        FollowingPath effect = patrol.PatrolLeader.CombinedEffectsOfType<FollowingPath>().FirstOrDefault();
        if (effect != null)
        {
            return;
        }

        // Is criminal detained by an enforcer?
        if (IsBeingDraggedByPatrol(patrol, criminal))
        {
            // Get rest of team to join drag
            foreach (ICharacter member in patrol.PatrolMembers)
            {
                LeaveCombatIfAble(member);
            }

            if (!leader.CouldMove(false, null).Success)
            {
                return;
            }

            if (leader.Location == patrol.LegalAuthority.PrisonLocation)
            {
                criminal.RemoveAllEffects<Dragging.DragTarget>(fireRemovalAction: true);
                // Release prisoner
                EnforcerAI ai = ((INPC)patrol.PatrolLeader).AIs.OfType<EnforcerAI>().First();
                foreach (string action in (ai.ThrowInPrisonEchoProg?.Execute<string>(leader, criminal, crime) ??
                                        string.Empty).Split('\n'))
                {
                    leader.ExecuteCommand(action);
                }

                patrol.LegalAuthority.IncarcerateCriminal(criminal);
                patrol.LegalAuthority.OnPrisonerImprisoned?.Execute(criminal);
                patrol.ActiveEnforcementCrime = null;
                patrol.ActiveEnforcementTarget = null;
                return;
            }

            // Move to prison
            List<IRoomExit> path = patrol.PatrolLeader.PathBetween(patrol.LegalAuthority.PrisonLocation, 50,
                PathSearch.PathIncludeUnlockableDoors(patrol.PatrolLeader)).ToList();
            // If we can't find a path, try to get closer at least
            if (path.Count == 0)
            {
                path = patrol.PatrolLeader.PathBetween(patrol.NextMajorNode, 50,
                    PathSearch.IgnorePresenceOfDoors).ToList();
                if (path.Count == 0)
                {
                    if (RuntimeClock.UtcNow - patrol.LastArrivedTime > TimeSpan.FromMinutes(3))
                    {
                        // Abort patrol
                        patrol.AbortPatrol();
                        return;
                    }

                    return;
                }
            }

            BeginPatrolPath(patrol.PatrolLeader, path);
            return;
        }

        // Is criminal incapacitated?
        if (PatrolEnforcementPolicy.ShouldBeginCustody(crime.Law.EffectiveEnforcementStrategy().IsArrestable(), criminal.IsHelpless) &&
            TryStartDraggingHelplessCriminal(patrol, criminal))
        {
            return;
        }

        // Is criminal in combat with enforcers?
        if (criminal.Combat?.Combatants.OfType<ICharacter>().Any(x => patrol.PatrolMembers.ContainsPhysicalInstance(x)) == true)
        {
            // Get the other enforcers to join in up to a limit
            foreach (ICharacter member in patrol.PatrolMembers)
            {
                EngageInCombat(member, criminal, crime, patrol);
            }

            return;
        }

        // Are any of the enforcers engaged with other targets?
        List<ICharacter> engagedPatrolMembers = patrol.PatrolMembers.Where(x =>
                                             x.Combat != null && x.Combat.Combatants.Any(y =>
                                                 y.CombatTarget is ICharacter target && patrol.PatrolMembers.ContainsPhysicalInstance(target)))
                                         .ToList();
        if (engagedPatrolMembers.Any())
        {
            foreach (ICharacter enforcer in patrol.PatrolMembers.Where(x => !engagedPatrolMembers.ContainsPhysicalInstance(x)).ToArray())
            {
                enforcer.ExecuteCommand($"support {enforcer.BestKeywordFor(engagedPatrolMembers.GetRandomElement())}");
            }

            return;
        }

        // Has criminal been warned to surrender?
        if (PatrolEnforcementPolicy.ShouldWaitForSurrender(
                criminal.AffectedBy<WarnedByEnforcer>(patrol.LegalAuthority)))
        // If lethal force detention or greater move to block exits
        {
            return;
        }

        // Else try to apprehend or kill them
        foreach (ICharacter member in patrol.PatrolMembers)
        {
            EngageInCombat(member, criminal, crime, patrol);
        }
    }

    protected virtual void PatrolTickReturnPhase(IPatrol patrol)
    {
        if (patrol.PatrolLeader.Location == patrol.OriginLocation)
        {
            // Patrol is complete
            patrol.ConcludePatrol();
            return;
        }

        if (!patrol.PatrolLeader.AffectedBy<FollowingPath>())
        {
			TryBeginPatrolPath(
				patrol.PatrolLeader,
				patrol.OriginLocation,
				50.0,
				PathSearch.PathIncludeUnlockableDoors(patrol.PatrolLeader));
        }
    }

    protected virtual void PatrolTickDeploymentPhase(IPatrol patrol)
    {
        if (patrol.PatrolLeader.Location == patrol.LegalAuthority.MarshallingLocation)
        {
            patrol.PatrolPhase = PatrolPhase.Patrol;
            patrol.LastArrivedTime = RuntimeClock.UtcNow;
            patrol.LastMajorNode = patrol.LegalAuthority.MarshallingLocation;
            return;
        }

        ICharacter leader = patrol.PatrolLeader;
        if (leader.Location != patrol.LegalAuthority.MarshallingLocation &&
            !leader.CombinedEffectsOfType<FollowingPath>().Any())
        {
			TryBeginPatrolPath(
				leader,
				patrol.LegalAuthority.MarshallingLocation,
				50.0,
				PathSearch.PathIncludeUnlockableDoors(leader));

            return;
        }

        if (patrol.PatrolMembers.All(x => x.Location == patrol.LegalAuthority.MarshallingLocation) &&
            !patrol.PatrolLeader.AffectedBy<FollowingPath>())
        {
			if (TryBeginPatrolPath(
					patrol.PatrolLeader,
					patrol.NextMajorNode,
					50.0,
					PathSearch.PathIncludeUnlockableDoors(patrol.PatrolLeader)) ||
				TryBeginPatrolPath(
					patrol.PatrolLeader,
					patrol.NextMajorNode,
					50.0,
					PathSearch.IgnorePresenceOfDoors))
			{
				return;
			}

			if (RuntimeClock.UtcNow - patrol.LastArrivedTime > TimeSpan.FromMinutes(3))
			{
				patrol.AbortPatrol();
			}
        }
    }

    protected virtual void DoPreparationRoomAction(ICharacter member)
    {
        // Do nothing
    }

    public virtual void HandlePatrolCompleted(IPatrol patrol)
    {
        // Do nothing
    }

    public virtual void HandlePatrolAborted(IPatrol patrol)
    {
        // Do nothing
    }

    protected static void PrepareInventoryPlan(ICharacter member, IInventoryPlanTemplate template)
    {
        IInventoryPlan plan = template.CreatePlan(member);
        if (plan.PlanIsFeasible() == InventoryPlanFeasibility.Feasible)
        {
            plan.ExecuteWholePlan();
        }

        plan.FinalisePlanNoRestore();
    }

    protected static IEnumerable<IKey> AccessibleKeys(ICharacter member)
    {
        return member.Body.ExternalItems
                     .SelectMany(x => x.ShallowAccessibleItems(member))
                     .SelectNotNull(x => x.GetItemType<IKey>());
    }

    protected static bool KeyWorksForLock(ICharacter member, ILock theLock, IKey key)
    {
        return theLock.CanUnlock(member, key) || theLock.CanLock(member, key);
    }

    protected static bool HasKeyForLock(ICharacter member, ILock theLock)
    {
        return AccessibleKeys(member).Any(x => KeyWorksForLock(member, theLock, x));
    }

    protected static IEnumerable<ILock> DoorLocksForExits(IEnumerable<IRoomExit> exits)
    {
        return exits
               .SelectNotNull(x => x.Exit.Door)
               .SelectMany(x => x.Locks)
               .Distinct();
    }

    protected static IEnumerable<IRoomExit> DoorExitsForRooms(ICharacter member, IEnumerable<IRoom> rooms)
    {
        return rooms
               .SelectMany(x => x.ExitsFor(member, true))
               .Where(x => x.Exit.Door?.Locks.Any() == true)
               .DistinctBy(x => x.Exit);
    }

    protected static bool HasKeysForLocks(ICharacter member, IEnumerable<ILock> locks)
    {
        return locks.Distinct().All(x => HasKeyForLock(member, x));
    }

    protected static bool HasKeysForExits(ICharacter member, IEnumerable<IRoomExit> exits)
    {
        return HasKeysForLocks(member, DoorLocksForExits(exits));
    }

    protected static bool HasKeysForRooms(ICharacter member, IEnumerable<IRoom> rooms)
    {
        return HasKeysForExits(member, DoorExitsForRooms(member, rooms));
    }

    protected static bool PrepareKeysForLocks(ICharacter member, IEnumerable<ILock> locks)
    {
        List<ILock> requiredLocks = locks.Distinct().ToList();
        foreach (ILock theLock in requiredLocks)
        {
            if (HasKeyForLock(member, theLock))
            {
                continue;
            }

            IInventoryPlanTemplate template = new InventoryPlanTemplate(member.Gameworld,
                new InventoryPlanActionHold(member.Gameworld, 0, 0,
                    item => item.GetItemType<IKey>() is IKey key && KeyWorksForLock(member, theLock, key),
                    null,
                    1)
                {
                    ItemsAlreadyInPlaceMultiplier = 10.0
                });
            PrepareInventoryPlan(member, template);
        }

        return HasKeysForLocks(member, requiredLocks);
    }

    protected static bool PrepareKeysForExits(ICharacter member, IEnumerable<IRoomExit> exits)
    {
        return PrepareKeysForLocks(member, DoorLocksForExits(exits));
    }

    protected static bool PrepareKeysForRooms(ICharacter member, IEnumerable<IRoom> rooms)
    {
        return PrepareKeysForExits(member, DoorExitsForRooms(member, rooms));
    }

    protected static void FormParty(IPatrol patrol)
    {
        if (patrol.PatrolLeader.Party != null)
        {
            patrol.PatrolLeader.LeaveParty();
        }

        Party party = new(patrol.PatrolLeader);
        patrol.PatrolLeader.JoinParty(party);
        foreach (ICharacter member in patrol.PatrolMembers.Where(x => x.ColocatedWith(patrol.PatrolLeader)).ToList())
        {
            if (member == patrol.PatrolLeader)
            {
                continue;
            }

            if (member.Party != null)
            {
                member.LeaveParty();
            }

            member.JoinParty(party);
        }
    }

	protected static FollowingPath CreatePatrolPath(ICharacter member, IEnumerable<IRoomExit> path)
	{
		return FollowingPath.CreateFullFriendlyPath(member, path, closeDoorsBehind: true);
	}

	protected static FollowingPath CreatePatrolPath(
		ICharacter member,
		ISpatialPath path,
		Func<IRoomExit, bool> suitabilityFunction)
	{
		return FollowingPath.CreateFullFriendlyPath(
			member,
			path,
			suitabilityFunction,
			closeDoorsBehind: true);
	}

	protected static void BeginPatrolPath(ICharacter member, IEnumerable<IRoomExit> path)
	{
		FollowingPath fp = CreatePatrolPath(member, path);
		member.AddEffect(fp);
		fp.FollowPathAction();
	}

	internal static bool TryCreatePatrolPath(
		ICharacter member,
		IRoom target,
		double maximumRoomEquivalentCost,
		Func<IRoomExit, bool> suitabilityFunction,
		out FollowingPath path)
	{
		path = null;
		if (member?.Location is null || target is null)
		{
			return false;
		}

		if (!TryResolvePatrolDestination(member, target, out var destination))
		{
			return false;
		}

		return TryCreatePatrolPath(
			member,
			destination,
			maximumRoomEquivalentCost,
			suitabilityFunction,
			out path);
	}

	internal static bool TryResolvePatrolDestination(
		ICharacter member,
		IRoom target,
		out SpatialLocation destination)
	{
		destination = default;
		if (member?.Location is null || target is null)
		{
			return false;
		}

		var origin = RouteSpatialService.Instance.GetEffectiveLocation(member);
		destination = new SpatialLocation(
			target,
			origin.Layer,
			target.RouteDefinition?.DefaultPositionMetres);
		return RouteSpatialService.Instance.TryValidateLocation(destination, out _);
	}

	internal static bool HasReachedPatrolDestination(ICharacter member, IRoom target)
	{
		if (member?.Location is null || target is null || !ReferenceEquals(member.Location, target))
		{
			return false;
		}

		if (target.RouteDefinition is null)
		{
			return true;
		}

		if (!TryResolvePatrolDestination(member, target, out var destination))
		{
			return false;
		}

		var current = RouteSpatialService.Instance.GetEffectiveLocation(member);
		return RouteSpatialService.Instance.GetExactSeparation(current, destination) is { } separation &&
		       separation <= 0.0005;
	}

	internal static bool HasReachedPatrolDestination(ICharacter member, IPerceivable target)
	{
		return member is not null && target is not null && member.ColocatedWith(target);
	}

	internal static bool TryCreatePatrolPath(
		ICharacter member,
		IPerceivable target,
		double maximumRoomEquivalentCost,
		Func<IRoomExit, bool> suitabilityFunction,
		out FollowingPath path)
	{
		path = null;
		if (target?.Location is null)
		{
			return false;
		}

		return TryCreatePatrolPath(
			member,
			RouteSpatialService.Instance.GetEffectiveLocation(target),
			maximumRoomEquivalentCost,
			suitabilityFunction,
			out path);
	}

	internal static bool TryCreatePatrolPath(
		ICharacter member,
		SpatialLocation destination,
		double maximumRoomEquivalentCost,
		Func<IRoomExit, bool> suitabilityFunction,
		out FollowingPath path)
	{
		path = null;
		if (member?.Location is null || destination.Room is null ||
			!double.IsFinite(maximumRoomEquivalentCost) || maximumRoomEquivalentCost <= 0.0)
		{
			return false;
		}
		if (!RouteSpatialService.Instance.TryValidateLocation(destination, out _))
		{
			return false;
		}

		var ordinaryExits = member
			.PathBetween(destination.Room, (uint)Math.Ceiling(maximumRoomEquivalentCost), suitabilityFunction)
			.ToList();
		if (member.Location.RouteDefinition is null &&
			destination.Room.RouteDefinition is null &&
			ordinaryExits.Count > 0)
		{
			path = CreatePatrolPath(member, ordinaryExits);
			return true;
		}

		var origin = RouteSpatialService.Instance.GetEffectiveLocation(member);
		ISpatialPathfinder pathfinder;
		try
		{
			pathfinder = member.Gameworld.ExitManager.SpatialPathfinder;
		}
		catch (NotSupportedException)
		{
			return false;
		}

		if (!pathfinder.TryFindPath(
				origin,
				destination,
				suitabilityFunction,
				false,
				maximumRoomEquivalentCost,
				out var spatialPath) ||
			spatialPath is null ||
			spatialPath.Steps.Count == 0 ||
			!RequiresSpatialFollowing(spatialPath))
		{
			return false;
		}

		path = CreatePatrolPath(member, spatialPath, suitabilityFunction);
		return true;
	}

	protected static bool TryBeginPatrolPath(
		ICharacter member,
		IRoom target,
		double maximumRoomEquivalentCost,
		Func<IRoomExit, bool> suitabilityFunction)
	{
		if (!TryCreatePatrolPath(
				member,
				target,
				maximumRoomEquivalentCost,
				suitabilityFunction,
				out var path))
		{
			return false;
		}

		member.AddEffect(path);
		path.FollowPathAction();
		return true;
	}

	protected static bool TryBeginPatrolPath(
		ICharacter member,
		IPerceivable target,
		double maximumRoomEquivalentCost,
		Func<IRoomExit, bool> suitabilityFunction)
	{
		if (!TryCreatePatrolPath(
				member,
				target,
				maximumRoomEquivalentCost,
				suitabilityFunction,
				out var path))
		{
			return false;
		}

		member.AddEffect(path);
		path.FollowPathAction();
		return true;
	}

	protected static bool TryBeginPatrolPath(
		ICharacter member,
		SpatialLocation target,
		double maximumRoomEquivalentCost,
		Func<IRoomExit, bool> suitabilityFunction)
	{
		if (!TryCreatePatrolPath(
				member,
				target,
				maximumRoomEquivalentCost,
				suitabilityFunction,
				out var path))
		{
			return false;
		}

		member.AddEffect(path);
		path.FollowPathAction();
		return true;
	}

	private static bool RequiresSpatialFollowing(ISpatialPath path)
	{
		return path.Origin.Room.RouteDefinition is not null ||
		       path.Destination.Room.RouteDefinition is not null ||
		       path.Steps.Any(x => x is ILinearRoutePathStep);
	}

    protected virtual void PatrolTickPreparationPhase(IPatrol patrol)
    {
        foreach (ICharacter member in patrol.PatrolMembers)
        {
            if (member.Location != patrol.LegalAuthority.PreparingLocation &&
                !member.CombinedEffectsOfType<FollowingPath>().Any())
            {
				TryBeginPatrolPath(
					member,
					patrol.LegalAuthority.PreparingLocation,
					25.0,
					PathSearch.PathIncludeUnlockableDoors(member));

                continue;
            }

            DoPreparationRoomAction(member);
        }

        if (RuntimeClock.UtcNow - patrol.LastArrivedTime > TimeSpan.FromMinutes(1))
        {
            FormParty(patrol);
            patrol.PatrolPhase = PatrolPhase.Deployment;
            patrol.LastArrivedTime = RuntimeClock.UtcNow;
            patrol.LastMajorNode = patrol.PatrolLeader.Location;
            patrol.NextMajorNode = patrol.PatrolRoute.PatrolNodes.First();
        }
    }

    public virtual IEnumerable<ICharacter> SelectEnforcers(IPatrolRoute patrol, IEnumerable<ICharacter> pool,
        int numberToPick)
    {
        return pool.PickUpToRandom(numberToPick);
    }
}
