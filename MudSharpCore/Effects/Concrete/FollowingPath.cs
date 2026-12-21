using Humanizer;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Movement;
using MudSharp.NPC.AI;
using MudSharp.NPC.AI.Strategies;

#nullable enable annotations

namespace MudSharp.Effects.Concrete;

public class FollowingPath : Effect, IEffectSubtype, IRemoveOnCombatStart
{
	private const double CoordinateToleranceMetres = 0.0005;
	private readonly Dictionary<IExit, ILock?> _unlockedExits = new(ReferenceEqualityComparer.Instance);
	private readonly Queue<ISpatialPathStep>? _spatialSteps;
	private readonly Func<IRoomExit, bool>? _spatialExitSuitability;
	private readonly Dictionary<IRoom, RouteTopologyPin> _routeTopologyPins =
		new(ReferenceEqualityComparer.Instance);

    public Queue<IRoomExit> Exits { get; set; }
	public bool IsSpatialPath => _spatialSteps is not null;
	public IReadOnlyList<ISpatialPathStep> SpatialSteps => _spatialSteps?.ToArray() ?? [];

    public FollowingPath(ICharacter owner, IEnumerable<IRoomExit> exits) : base(owner, null)
    {
        Exits = new Queue<IRoomExit>(exits);
    }

	public FollowingPath(
		ICharacter owner,
		ISpatialPath path,
		Func<IRoomExit, bool>? exitSuitability = null) : base(owner, null)
	{
		ArgumentNullException.ThrowIfNull(path);
		_spatialSteps = new Queue<ISpatialPathStep>(path.Steps);
		_spatialExitSuitability = exitSuitability ??
			(exit => owner.CanCross(exit).Success && owner.CanMove(exit));
		Exits = new Queue<IRoomExit>(path.Steps
			.OfType<IExitTraversalPathStep>()
			.Select(x => x.Exit));

		foreach (var room in path.Steps
			.SelectMany(x => new[] { x.Origin.Room, x.Destination.Room })
			.Distinct<IRoom>(ReferenceEqualityComparer.Instance))
		{
			if (room.RouteDefinition is { } route)
			{
				_routeTopologyPins[room] = new RouteTopologyPin(route, route.TopologyVersion);
			}
		}
	}

    protected override string SpecificEffectType => "FollowingPath";

    protected virtual bool RemoveWhenExitsEmpty => true;

    public override string Describe(IPerceiver voyeur)
    {
		if (_spatialSteps is not null)
		{
			var steps = _spatialSteps.Select(x => x switch
			{
				ILinearRoutePathStep linear =>
					$"{linear.Direction.DescribeEnum()} {linear.DistanceMetres.ToString("N0", voyeur)}m",
				IExitTraversalPathStep traversal when traversal.Exit.OutboundDirection != CardinalDirection.Unknown =>
					traversal.Exit.OutboundDirection.DescribeBrief(),
				IExitTraversalPathStep traversal when traversal.Exit is NonCardinalRoomExit nc =>
					$"'{nc.Verb} {nc.PrimaryKeyword}'".ToLowerInvariant(),
				_ => "??"
			}).Humanize();
			return $"Following a spatial path: {steps}";
		}

        string exitStrings = Exits.Select(x =>
        {
            if (x.OutboundDirection != CardinalDirection.Unknown)
            {
                return x.OutboundDirection.DescribeBrief();
            }

            return x is NonCardinalRoomExit nc ? $"'{nc.Verb} {nc.PrimaryKeyword}'".ToLowerInvariant() : "??";
        }).Humanize();
        return $"Following a path: {exitStrings}";
    }

    public bool OpenDoors { get; set; }
    public bool UseKeys { get; set; }
    public bool SmashLockedDoors { get; set; }
    public bool UseDoorguards { get; set; }
	public bool CloseDoorsBehind { get; set; }

	/// <summary>
	/// The pathing AI that owns this transient episode, if it was created by one. Ownerless paths remain
	/// available to non-AI consumers such as patrol and group movement.
	/// </summary>
	public PathingAIBase? PathingOwner { get; internal set; }

	public static FollowingPath CreateFullFriendlyPath(ICharacter owner, IEnumerable<IRoomExit> exits,
		bool closeDoorsBehind = false)
	{
		return new FollowingPath(owner, exits)
		{
			UseDoorguards = true,
			UseKeys = true,
			OpenDoors = true,
			CloseDoorsBehind = closeDoorsBehind
		};
	}

	public static FollowingPath CreateFullFriendlyPath(
		ICharacter owner,
		ISpatialPath path,
		Func<IRoomExit, bool> exitSuitability,
		bool closeDoorsBehind = false)
	{
		return new FollowingPath(owner, path, exitSuitability)
		{
			UseDoorguards = true,
			UseKeys = true,
			OpenDoors = true,
			CloseDoorsBehind = closeDoorsBehind
		};
	}

    public virtual void FollowPathAction()
    {
        ICharacter ch = (ICharacter)Owner;

        if (ch.State.HasFlag(CharacterState.Dead) || ch.Corpse != null)
        {
            RemovePath(ch);
            return;
        }

		if (_spatialSteps is not null)
		{
			FollowSpatialPathAction(ch);
			return;
		}

        if (Exits.Count == 0)
        {
            RemovePath(ch);
            return;
        }

        IRoomExit exit = Exits.Peek();
        if (ZeroGravityMovementHelper.IsZeroGravity(ch.Location, ch.RoomLayer, ch) &&
            !ZeroGravityMovementHelper.CanManeuver(ch))
        {
            RemovePath(ch);
            return;
        }

        if (exit.Origin != ch.Location)
        {
	        if (exit.Destination == ch.Location)
	        {
		        Exits.Dequeue();
		        if (CloseDoorsBehind)
		        {
					var opened = _unlockedExits.Remove(exit.Exit, out var builtIn);
					CloseDoorBehind(ch, exit, UseKeys, opened, builtIn);
		        }

		        if (Exits.Count == 0 && RemoveWhenExitsEmpty)
		        {
		        RemovePath(ch);
		        }

		        return;
	        }

	        RemovePath(ch);
	        return;
        }

        if (!exit.WhichLayersExitAppears().Contains(ch.RoomLayer))
        {
            RoomLayer targetLayer = exit.WhichLayersExitAppears()
                                  .OrderBy(x => Math.Abs(ch.RoomLayer.LayerHeight() - x.LayerHeight()))
                                  .FirstOrDefault();
            if (!PathTowardsLayer(targetLayer))
            {
                RemovePath(ch);
                return;
            }
        }

        if (!ch.PositionState.Upright &&
            !ch.PositionState.MoveRestrictions.In(MovementAbility.Flying, MovementAbility.Swimming, MovementAbility.ZeroGravity))
        {
            IPositionState mobile = ch.MostUprightMobilePosition();
            if (mobile == null || !ch.CanMovePosition(mobile))
            {
                RemovePath(ch);
                return;
            }

            ch.MovePosition(mobile, null, null);
        }

		switch (TryMoveThroughExit(ch, exit))
		{
			case MovementStrategyResult.Moved:
				Exits.Dequeue();
				CloseDoorBehindAfterMovement(ch, exit);
				if (Exits.Count == 0 && RemoveWhenExitsEmpty)
				{
					RemovePath(ch);
				}

				return;
			case MovementStrategyResult.Waiting:
				return;
			default:
				RemovePath(ch);
				return;
		}
    }

	private void FollowSpatialPathAction(ICharacter ch)
	{
		if (_spatialSteps is null || _spatialSteps.Count == 0)
		{
			RemovePath(ch);
			return;
		}

		if (ch.Movement is not null)
		{
			return;
		}

		if (!RevalidateTopologyPins())
		{
			RemovePath(ch);
			return;
		}

		var step = _spatialSteps.Peek();
		var current = RouteSpatialService.Instance.GetEffectiveLocation(ch);
		if (LocationsMatch(current, step.Destination))
		{
			ConsumeSpatialStep(step);
			if (_spatialSteps.Count == 0)
			{
				RemovePath(ch);
			}

			return;
		}

		if (!LocationsMatch(current, step.Origin))
		{
			RemovePath(ch);
			return;
		}

		switch (step)
		{
			case ILinearRoutePathStep linear:
				if (!RevalidateLinearStep(linear) || !TryBeginLinearRouteMovement(ch, linear))
				{
					RemovePath(ch);
				}

				return;
			case IExitTraversalPathStep traversal:
				FollowSpatialExitStep(ch, traversal);
				return;
			default:
				RemovePath(ch);
				return;
		}
	}

	private void FollowSpatialExitStep(ICharacter ch, IExitTraversalPathStep traversal)
	{
		var exit = traversal.Exit;
		if (!RevalidateExitStep(ch, traversal))
		{
			RemovePath(ch);
			return;
		}

		if (ZeroGravityMovementHelper.IsZeroGravity(ch.Location, ch.RoomLayer, ch) &&
			!ZeroGravityMovementHelper.CanManeuver(ch))
		{
			RemovePath(ch);
			return;
		}

		if (!ch.PositionState.Upright &&
			!ch.PositionState.MoveRestrictions.In(
				MovementAbility.Flying,
				MovementAbility.Swimming,
				MovementAbility.ZeroGravity))
		{
			var mobile = ch.MostUprightMobilePosition();
			if (mobile is null || !ch.CanMovePosition(mobile))
			{
				RemovePath(ch);
				return;
			}

			ch.MovePosition(mobile, null, null);
		}

		if (_spatialExitSuitability?.Invoke(exit) != true)
		{
			RemovePath(ch);
			return;
		}

		switch (TryMoveThroughExit(ch, exit))
		{
			case MovementStrategyResult.Moved:
				ConsumeSpatialStep(traversal);
				CloseDoorBehindAfterMovement(ch, exit);
				if (_spatialSteps!.Count == 0)
				{
					RemovePath(ch);
				}

				return;
			case MovementStrategyResult.Waiting:
				return;
			default:
				RemovePath(ch);
				return;
		}
	}

	protected virtual MovementStrategyResult TryMoveThroughExit(ICharacter ch, IRoomExit exit)
	{
		if (exit.Exit.Door?.IsOpen == false &&
		    ch.EffectsOfType<BreakDownDoor>()
		      .Any(x => ReferenceEquals(x.PathingEpisode, this) && ReferenceEquals(x.Exit, exit)))
		{
			return MovementStrategyResult.Waiting;
		}

		var existingFoci = ch.EffectsOfType<BreakDownDoor>().ToList();
		var strategy = MovementStrategyFactory.GetStrategy(OpenDoors, UseKeys, SmashLockedDoors, UseDoorguards);
		var result = strategy.TryToMove(ch, exit);
		foreach (var focus in ch.EffectsOfType<BreakDownDoor>()
		                         .Where(x => x.PathingEpisode is null &&
		                                     existingFoci.All(y => !ReferenceEquals(x, y))))
		{
			focus.PathingEpisode = this;
		}

		return result;
	}

	protected void RemovePath(ICharacter ch)
	{
		ch.RemoveAllEffects<BreakDownDoor>(x => ReferenceEquals(x.PathingEpisode, this));
		ch.RemoveEffect(this);
	}

	public override void RemovalEffect()
	{
		((ICharacter)Owner).RemoveAllEffects<BreakDownDoor>(x => ReferenceEquals(x.PathingEpisode, this));
		base.RemovalEffect();
	}

	protected virtual bool TryBeginLinearRouteMovement(ICharacter ch, ILinearRoutePathStep step)
	{
		if (!LinearRouteMovement.TryCreate(
				ch,
				step.Destination.RoutePositionMetres!.Value,
				out var movement,
				out _,
				targetMinimumMetres: step.Destination.RoutePositionMetres.Value,
				targetMaximumMetres: step.Destination.RoutePositionMetres.Value) ||
			movement is null)
		{
			return false;
		}

		movement.InitialAction();
		return ReferenceEquals(ch.Movement, movement);
	}

	private bool RevalidateTopologyPins()
	{
		return _routeTopologyPins.All(x =>
			ReferenceEquals(x.Key.RouteDefinition, x.Value.Definition) &&
			x.Value.Definition.TopologyVersion == x.Value.TopologyVersion);
	}

	private static bool RevalidateLinearStep(ILinearRoutePathStep step)
	{
		var route = step.Origin.Room.RouteDefinition;
		if (route is null ||
			!ReferenceEquals(route, step.RouteRoom) ||
			!double.IsFinite(route.LengthMetres) || route.LengthMetres <= 0.0 ||
			!double.IsFinite(route.MetresPerRoomEquivalent) || route.MetresPerRoomEquivalent <= 0.0 ||
			!ReferenceEquals(step.Origin.Room, step.Destination.Room) ||
			step.Origin.Layer != step.Destination.Layer ||
			!step.Origin.RoutePositionMetres.HasValue ||
			!step.Destination.RoutePositionMetres.HasValue)
		{
			return false;
		}

		var origin = step.Origin.RoutePositionMetres.Value;
		var destination = step.Destination.RoutePositionMetres.Value;
		if (!double.IsFinite(origin) || !double.IsFinite(destination) ||
			!double.IsFinite(step.DistanceMetres) || step.DistanceMetres <= 0.0 ||
			origin < 0.0 || destination < 0.0 ||
			origin > route.LengthMetres || destination > route.LengthMetres ||
			Math.Abs(Math.Abs(destination - origin) - step.DistanceMetres) >= CoordinateToleranceMetres)
		{
			return false;
		}

		return destination > origin
			? step.Direction == RouteRoomDirection.Positive
			: destination < origin && step.Direction == RouteRoomDirection.Negative;
	}

	private bool RevalidateExitStep(ICharacter ch, IExitTraversalPathStep step)
	{
		var exit = step.Exit;
		if (exit is null ||
			!ReferenceEquals(exit.Origin, step.Origin.Room) ||
			!ReferenceEquals(exit.Destination, step.Destination.Room) ||
			!step.Origin.Room.ExitsFor(ch, true).Any(x => ExitSidesMatch(x, exit)) ||
			!exit.WhichLayersExitAppears().Contains(step.Origin.Layer))
		{
			return false;
		}

		var transition = exit.MovementTransition(ch);
		if (transition.TransitionType == RoomMovementTransition.NoViableTransition ||
			transition.TargetLayer != step.Destination.Layer)
		{
			return false;
		}

		if (step.Origin.Room.RouteDefinition is { } sourceRoute)
		{
			var anchor = sourceRoute.ExitAnchors.FirstOrDefault(x => ExitSidesMatch(x.Exit, exit));
			if (anchor is null || !step.Origin.RoutePositionMetres.HasValue ||
				!anchor.Contains(step.Origin.RoutePositionMetres.Value))
			{
				return false;
			}
		}
		else if (step.Origin.RoutePositionMetres.HasValue)
		{
			return false;
		}

		if (step.Destination.Room.RouteDefinition is { } destinationRoute)
		{
			var anchor = destinationRoute.ExitAnchors.FirstOrDefault(x =>
				ReferenceEquals(x.Exit, exit.Opposite) || ExitSidesShareUnderlyingExit(x.Exit, exit));
			return anchor is not null &&
			       step.Destination.RoutePositionMetres.HasValue &&
			       Math.Abs(anchor.ArrivalPositionMetres - step.Destination.RoutePositionMetres.Value) <
			       CoordinateToleranceMetres;
		}

		return !step.Destination.RoutePositionMetres.HasValue;
	}

	private void ConsumeSpatialStep(ISpatialPathStep step)
	{
		_spatialSteps!.Dequeue();
		if (step is not IExitTraversalPathStep traversal || Exits.Count == 0)
		{
			return;
		}

		if (ExitSidesMatch(Exits.Peek(), traversal.Exit))
		{
			Exits.Dequeue();
		}
	}

	private static bool LocationsMatch(SpatialLocation first, SpatialLocation second)
	{
		if (!ReferenceEquals(first.Room, second.Room) || first.Layer != second.Layer)
		{
			return false;
		}

		if (!first.RoutePositionMetres.HasValue || !second.RoutePositionMetres.HasValue)
		{
			return first.RoutePositionMetres.HasValue == second.RoutePositionMetres.HasValue;
		}

		return Math.Abs(first.RoutePositionMetres.Value - second.RoutePositionMetres.Value) <
		       CoordinateToleranceMetres;
	}

	private static bool ExitSidesMatch(IRoomExit first, IRoomExit second)
	{
		return ReferenceEquals(first, second) ||
		       ReferenceEquals(first.Exit, second.Exit) && ReferenceEquals(first.Origin, second.Origin);
	}

	private static bool ExitSidesShareUnderlyingExit(IRoomExit first, IRoomExit second)
	{
		return ReferenceEquals(first.Exit, second.Exit) ||
		       ReferenceEquals(first, second.Opposite) ||
		       ReferenceEquals(first.Opposite, second);
	}

	private sealed record RouteTopologyPin(IRouteRoomDefinition Definition, long TopologyVersion);

	private void CloseDoorBehindAfterMovement(ICharacter ch, IRoomExit exit)
	{
		if (!CloseDoorsBehind)
		{
			return;
		}

		var mustSecure = _unlockedExits.Remove(exit.Exit, out var builtIn);
		if (ch.Location == exit.Destination)
		{
			CloseDoorBehind(ch, exit, UseKeys, mustSecure, builtIn);
			return;
		}

		var movement = ch.Movement;
		var delay = movement is null
			? TimeSpan.FromSeconds(1)
			: movement.Duration + TimeSpan.FromTicks(movement.Duration.Ticks / 5) + TimeSpan.FromMilliseconds(100);
		ch.AddEffect(new DelayedAction(ch, _ =>
		{
			if (ch.Location == exit.Destination)
			{
				CloseDoorBehind(ch, exit, UseKeys, mustSecure, builtIn);
			}
		}, "closing a door behind them"), delay);
	}

	public void RecordUnlockedExit(IRoomExit exit, ILock? unlocked = null)
	{
		if (exit?.Exit is not { } underlying)
		{
			return;
		}

		// A shop's unlocked front door must stay accessible. Only secure the
		// built-in lock when this traversal actually unlocked that same lock.
		if (unlocked is not null && ReferenceEquals(underlying.Door, unlocked))
		{
			_unlockedExits[underlying] = unlocked;
		}
		else
		{
			_unlockedExits.TryAdd(underlying, null);
		}
	}

	internal static bool HasOtherWalkers(ICharacter ch, IRoomExit exit)
	{
		if (ch is null || exit?.Exit is null)
		{
			return false;
		}

		return exit.Origin.Characters
		           .Concat(exit.Destination.Characters)
		           .Where(x => !ch.SamePhysicalInstance(x))
		           .Select(x => x.Movement)
		           .Where(x => x is not null && !x.Cancelled)
		           .Any(x => ReferenceEquals(x.Exit.Exit, exit.Exit));
	}

	public static void CloseDoorBehind(ICharacter ch, IRoomExit exit, bool useKeys, bool mustSecure = false,
		ILock? builtIn = null)
	{
		var door = exit?.Exit.Door;
		if (door is null)
		{
			return;
		}

		if (door.IsOpen)
		{
			if (!mustSecure && HasOtherWalkers(ch, exit))
			{
				return;
			}

			ch.Body.Close(door, null, null);
		}
		else if (!mustSecure)
		{
			return;
		}

		if (!useKeys)
		{
			return;
		}

		var locks = LocksToSecure(door, builtIn).Where(x => !x.IsLocked).ToList();
		if (locks.Count == 0)
		{
			return;
		}

		var usableKeys = AccessibleKeys(ch)
		                 .Where(x => locks.Any(y => y.CanLock(ch, x)))
		                 .Select(x => Tuple.Create(x, GetHoldPlanForItem(ch, x.Parent)))
		                 .Where(x => x.Item2.PlanIsFeasible() == InventoryPlanFeasibility.Feasible)
		                 .ToList();
		if (!usableKeys.Any())
		{
			return;
		}

		LockDoor effect = new(ch, door, usableKeys, builtIn);
		ch.AddEffect(effect);
		ch.RemoveEffect(effect, true);
	}

	internal static IEnumerable<IKey> AccessibleKeys(ICharacter actor)
	{
		foreach (var item in actor.Body.ExternalItems)
		{
			// A ring is itself a key. Removing a key from it can cost a second free
			// hand while carrying stock and would duplicate the plan.
			if (item.GetItemType<IKeyring>() is { } ring)
			{
				yield return ring;
				continue;
			}

			foreach (var key in item.ShallowAccessibleItems(actor).SelectNotNull(x => x.GetItemType<IKey>()))
			{
				yield return key;
			}
		}
	}

	internal static IEnumerable<ILock> LocksToSecure(IDoor door, ILock? builtIn) =>
		ReferenceEquals(door, builtIn) ? door.LocksIncludingBuiltIn() : door.Locks;

	private static IInventoryPlan GetHoldPlanForItem(ICharacter ch, IGameItem item)
	{
		InventoryPlanTemplate template = new(ch.Gameworld, new[]
		{
			new InventoryPlanPhaseTemplate(1, new[]
			{
				new InventoryPlanActionHold(ch.Gameworld, 0, 0, x => x == item, null)
			})
		});
		return template.CreatePlan(ch);
	}

    public bool PathTowardsLayer(RoomLayer targetLayer) => PathTowardsLayer((ICharacter)Owner, targetLayer);

    internal static bool PathTowardsLayer(ICharacter ch, RoomLayer targetLayer)
    {
        if (ZeroGravityMovementHelper.IsZeroGravity(ch.Location, ch.RoomLayer, ch) &&
            !ZeroGravityMovementHelper.HasIndependentPropulsion(ch))
        {
            return false;
        }

        if (ch.RoomLayer.IsLowerThan(targetLayer))
        {
            if (ch.PositionState != PositionSwimming.Instance && ch.Location.IsUnderwaterLayer(ch.RoomLayer))
            {
                ch.MovePosition(PositionSwimming.Instance, PositionModifier.None, null, null, null);
                return true;
            }

            if (ch.Location.IsUnderwaterLayer(ch.RoomLayer))
            {
                ((ISwim)ch).Ascend();
                return true;
            }

            if (ch.PositionState != PositionFlying.Instance && ch.CanFly().Truth)
            {
                ch.Fly();
                return true;
            }

            if (ch.PositionState == PositionFlying.Instance)
            {
                ((IFly)ch).Ascend();
                return true;
            }

            if (ch.CanClimbUp().Truth)
            {
                ch.ClimbUp();
                return true;
            }

            return false;
        }

        if (ch.PositionState != PositionSwimming.Instance && ch.Location.IsSwimmingLayer(ch.RoomLayer))
        {
            ch.MovePosition(PositionSwimming.Instance, PositionModifier.None, null, null, null);
            return true;
        }

        if (ch.Location.IsSwimmingLayer(ch.RoomLayer))
        {
            ((ISwim)ch).Dive();
            return true;
        }

        if (ch.PositionState == PositionFlying.Instance)
        {
            if (ch.RoomLayer == RoomLayer.GroundLevel)
            {
                ch.Land();
                return true;
            }

            ((IFly)ch).Dive();
            return true;
        }

        if (ch.CanClimbDown().Truth)
        {
            ch.ClimbDown();
            return true;
        }

        return false;
    }
}
