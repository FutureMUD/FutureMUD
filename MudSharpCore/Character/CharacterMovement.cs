using ExpressionEngine;
using MudSharp.Body;
using MudSharp.Body.PartProtos;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Body.Traits;
using MudSharp.Character.Heritage;
using MudSharp.Climate;
using MudSharp.Combat;
using MudSharp.Construction;
using Room = MudSharp.Construction.Room;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Concrete.SpellEffects;
using MudSharp.Events;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.Health;
using MudSharp.Models;
using MudSharp.Movement;
using MudSharp.NPC.AI.Groups;
using MudSharp.Planes;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Merits.CharacterMerits;
using MudSharp.RPG.Merits.Interfaces;
using MudSharp.Vehicles;

#nullable enable annotations

namespace MudSharp.Character;

public partial class Character
{
    public double MaximumDragWeight => Race.GetMaximumDragWeight(this);

    public void TransferTo(IRoom target, RoomLayer layer)
	{
		TransferTo(new SpatialLocation(
			target,
			layer,
			target.RouteDefinition?.DefaultPositionMetres));
	}

	public void TransferTo(SpatialLocation target)
    {
        OutputHandler.Handle(
            new EmoteOutput(
                new Emote("$0 opens a swirling vortex of energy and disappears as #0 steps through.", this, this),
                flags: OutputFlags.SuppressObscured | OutputFlags.SuppressSource));
        OutputHandler.Send(
            "You open a swirling vortex of magical energies, stepping through and emerging somewhere new.");

        Teleport(target.Room, target.Layer, true, false, routePositionMetres: target.RoutePositionMetres);

        OutputHandler.Handle(
            new EmoteOutput(new Emote("A swirling vortex of energy opens up briefly, and @ steps through.", this),
                flags: OutputFlags.SuppressObscured | OutputFlags.SuppressSource));
    }

    public void Teleport(IRoom target, RoomLayer layer, bool includeFollowers, bool echo,
        string playerEchoLeave = "@ leaves the area.",
        string playerEchoArrive = "@ enters the area.",
        string playerEchoSelf = "",
        string followerEchoLeave = "@ leaves the area.",
        string followerEchoArrive = "@ enters the area.",
		string followerEchoSelf = "")
	{
		Teleport(
			target,
			layer,
			includeFollowers,
			echo,
			null,
			playerEchoLeave,
			playerEchoArrive,
			playerEchoSelf,
			followerEchoLeave,
			followerEchoArrive,
			followerEchoSelf);
	}

	public void Teleport(
		IRoom target,
		RoomLayer layer,
		bool includeFollowers,
		bool echo,
		double? routePositionMetres,
		string playerEchoLeave = "@ leaves the area.",
		string playerEchoArrive = "@ enters the area.",
		string playerEchoSelf = "",
		string followerEchoLeave = "@ leaves the area.",
		string followerEchoArrive = "@ enters the area.",
		string followerEchoSelf = "")
    {
		var spatialTarget = new SpatialLocation(
			target,
			layer,
			target.RouteDefinition is null
				? routePositionMetres
				: routePositionMetres ?? target.RouteDefinition.DefaultPositionMetres);
		if (!RouteSpatialService.Instance.TryValidateLocation(spatialTarget, out var spatialError))
		{
			throw new ArgumentException(spatialError, nameof(routePositionMetres));
		}
		if (ProjectionSpatialPolicy.Error(this, spatialTarget, false) is { } projectionError)
		{ OutputHandler.Send(projectionError.ColourError()); return; }


		if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(this)) return;
		using var displacement = MudSharp.NPC.AI.CommandExecutionScope.BeginDisplacement(this, target, layer, spatialTarget.RoutePositionMetres);
		if (MudSharp.NPC.AI.CommandExecutionScope.RequiresDisplacementReceipt(this) && displacement is null) return;
		if (displacement is not null && (target is not Room || Location is not Room)) return;
        IRoom sourceLocation = Location;
        Movement?.CancelForMoverOnly(this);
		if (displacement is not null && !displacement.Continue()) return;
        RemoveAllEffects(x => x.IsEffectType<IActionEffect>(), true);
		if (displacement is not null && !displacement.Continue()) return;
        RemoveAllEffects<IRemoveOnMovementEffect>(fireRemovalAction: true);
		if (displacement is not null && !displacement.Continue()) return;
        RemoveAllEffects<Dragging.DragTarget>(fireRemovalAction: true);
		if (displacement is not null && !displacement.Continue()) return;
		if (displacement is not null && !displacement.Continue()) return;
        List<ICharacter> otherMovers = new();
        List<IGameItem> otherItems = new();
        IDragging drag = EffectHandler.EffectsOfType<IDragging>().FirstOrDefault();
        if (includeFollowers)
        {
            if (drag is not null)
            {
                if (drag.Target is ICharacter ch)
                {
                    otherMovers.Add(ch);
                }
                else if (drag.Target is IGameItem item)
                {
                    otherItems.Add(item);
                }
                otherMovers.AddRange(drag.CharacterDraggers
                                          .Where(x => !CharacterInstanceIdentityComparer.SamePhysicalInstance(x, this))
                                          .Where(x => !otherMovers.ContainsPhysicalInstance(x))
                                          .Where(x => x.ColocatedWith(this)));
            }

            if (Party is not null && CharacterInstanceIdentityComparer.SamePhysicalInstance(Party.Leader, this))
            {
                otherMovers.AddRange(Party.CharacterMembers
                                          .Where(x => !CharacterInstanceIdentityComparer.SamePhysicalInstance(x, this))
                                          .Where(x => !otherMovers.ContainsPhysicalInstance(x))
                                          .Where(x => x.ColocatedWith(this)));
            }
        }
        else
        {
            if (drag is not null)
            {
                RemoveEffect(drag, true);
		if (displacement is not null && !displacement.Continue()) return;
            }
        }

        if (RidingMount is not null)
        {
            otherMovers.Add(RidingMount);
        }

        otherMovers.AddRange(_riders);
        otherMovers = otherMovers.Distinct().ToList();

		if (displacement is not null && !displacement.CaptureCompanions(otherMovers)) return;
        foreach (ICharacter mover in otherMovers)
        {
            mover.Movement?.CancelForMoverOnly(mover);
            mover.RemoveAllEffects(x => x.IsEffectType<IActionEffect>(), true);
            mover.RemoveAllEffects<IRemoveOnMovementEffect>(fireRemovalAction: true);
			if (displacement is not null && !displacement.Continue()) return;
        }

        if (echo)
        {
            OutputHandler.Handle(new EmoteOutput(new Emote(playerEchoLeave, this, this), flags: OutputFlags.SuppressObscured | OutputFlags.SuppressSource));
            foreach (ICharacter mover in otherMovers)
            {
                mover.OutputHandler.Handle(new EmoteOutput(new Emote(followerEchoLeave, mover, mover, this), flags: OutputFlags.SuppressObscured | OutputFlags.SuppressSource));
                if (!string.IsNullOrEmpty(followerEchoSelf))
                {
                    mover.OutputHandler.Send(new EmoteOutput(new Emote(followerEchoSelf, mover, mover, this)));
                }
            }

            if (!string.IsNullOrEmpty(playerEchoSelf))
            {
                OutputHandler.Send(new EmoteOutput(new Emote(playerEchoSelf, this, this)));
            }
        }

		if (displacement is not null && !displacement.Continue()) return;
		if (displacement is not null && !displacement.CaptureItems(otherItems)) return;
        SetPosition(PositionState, PositionModifier.None, null, null);
		if (displacement is not null && !displacement.Continue()) return;

		if (displacement is not null)
		{
			if (!((Room)sourceLocation).LeaveDisplaced(this, displacement)) return;
		}
		else sourceLocation?.Leave(this);
        foreach (IGameItem item in otherItems)
        {
			if (displacement is not null && !displacement.Continue()) return;
            sourceLocation?.Extract(item);
        }
        // Room entry publishes the destination room, layer and route position together.
        // Keep the captured source position intact while the membership receipt is leaving.
        if (displacement is null) RoomLayer = layer;
        Dictionary<ICharacter, IRoom> moverOrigins = new();

        foreach (ICharacter mover in otherMovers)
        {
			if (displacement is not null && !displacement.Continue()) return;
            mover.SetPosition(mover.PositionState, PositionModifier.None, null, null);
			if (displacement is not null && !displacement.Continue()) return;
            IRoom moverSourceLocation = mover.Location;
            moverOrigins[mover] = moverSourceLocation;

			if (displacement is not null)
			{
				if (moverSourceLocation is not Room nativeSource || !nativeSource.LeaveDisplaced(mover, displacement)) return;
			}
			else moverSourceLocation?.Leave(mover);
            if (displacement is null) mover.RoomLayer = layer;
        }


		if (displacement is not null)
		{
			if (!((Room)target).EnterDisplaced(this, displacement)) return;
		}
		else target.Enter(this, roomLayer: layer);
        foreach (ICharacter mover in otherMovers)
        {

			if (displacement is not null)
			{
				if (!((Room)target).EnterDisplaced(mover, displacement)) return;
			}
			else target.Enter(mover, roomLayer: layer);
        }

        foreach (IGameItem item in otherItems)
        {
            item.RoomLayer = layer;
			if (displacement is not null && !displacement.Continue()) return;
            target.Insert(item, true);
			if (displacement is not null && !displacement.Continue()) return;
        }

		SetRoutePosition(spatialTarget.RoutePositionMetres);
		foreach (var mover in otherMovers)
		{
			mover.SetRoutePosition(spatialTarget.RoutePositionMetres);
		}

		foreach (var item in otherItems)
		{
			item.SetRoutePosition(spatialTarget.RoutePositionMetres);
		}

        ReconcileTeleportRoomMembership(this, target, sourceLocation);
        foreach (ICharacter mover in otherMovers)
        {
            ReconcileTeleportRoomMembership(mover, target, moverOrigins.GetValueOrDefault(mover));
        }

        if (echo)
        {
            OutputHandler.Handle(new EmoteOutput(new Emote(playerEchoArrive, this), flags: OutputFlags.SuppressObscured | OutputFlags.SuppressSource));
            foreach (ICharacter mover in otherMovers)
            {
                mover.OutputHandler.Handle(new EmoteOutput(new Emote(followerEchoArrive, mover), flags: OutputFlags.SuppressObscured | OutputFlags.SuppressSource));
            }
        }

		if (displacement is not null && !displacement.Complete()) return;
        Body.Look();
		if (displacement is not null && !displacement.Continue()) return;
        foreach (ICharacter mover in otherMovers)
        {
            mover.Body.Look();
			if (displacement is not null && !displacement.Continue()) return;
        }
    }

    private static void ReconcileTeleportRoomMembership(ICharacter character, IRoom target, IRoom source)
    {
        IRoom canonicalRoom = character.Location ?? target;
        foreach (IRoom duplicateRoom in new[] { source, target }
                 .Where(x => x is not null && !ReferenceEquals(x, canonicalRoom))
                 .Distinct()
                 .Where(x => x.Characters.ContainsPhysicalInstance(character)))
        {
            duplicateRoom.Leave(character);
        }
    }

	public override (bool Success, IEmoteOutput FailureOutput) CanCross(IRoomExit exit)
	{
		if (exit.Exit is IAdmittedMagicPortalExit portal && !portal.AllowsTraversal(this, exit))
			return (false, new EmoteOutput(new Emote("@ cannot cross the closed or warded threshold.", this, this)));
		if (EffectHandler.AffectedBy<IImmwalkEffect>() || RidingMount?.AffectedBy<IImmwalkEffect>() == true)
		{
			return (true, null);
		}
		if (RoomPolicyRules.EntryDenial(this, exit, GetRequiredMovementPosition(exit)) is { } policyDenial)
			return (false, new EmoteOutput(new Emote(policyDenial, this)));

		if (exit.Exit.EffectsOfType<IExitBarrierEffect>().Any(x => MudSharp.Movement.ExitBarrierTraversal.Blocks(x, this, exit)) && !this.CanCrossMagicalBarriersPlanar())
		{
			return (false,
				new EmoteOutput(
					new Emote($"@ stop|stops at the exit to {exit.OutboundDirectionDescription} because a magical barrier blocks the way.",
						this, this),
					flags: OutputFlags.SuppressObscured));
		}

		if (exit.Exit.Door?.IsOpen == false && !this.CanCrossClosedDoorsPlanar())
		{
			return (false,
                new EmoteOutput(new Emote("@ stop|stops at $0 because it is closed.", this, exit.Exit.Door.Parent),
                    flags: OutputFlags.SuppressObscured));
        }

        ICharacter guardCharacter = null;
        foreach (ICharacter ch in exit.Origin.CharactersInImmediateVicinity(this))
        {
            if (ch == this || ch == RidingMount || _riders.Contains(ch))
            {
                continue;
            }

            if (ch.EffectsOfType<IGuardExitEffect>()
                  .Any(x =>
                      (!x.PermittedToCross(this, exit) ||
                      !x.PermittedToCross(RidingMount, exit) ||
                      _riders.Any(y => !x.PermittedToCross(y, exit))) &&
                      HostileGuardChallenge.Current?.Bypasses(this, exit, x) != true
                    ))
            {
                guardCharacter = ch;
                break;
            }
        }
        if (guardCharacter != null)
        {
            return (false,
                new EmoteOutput(
                    new Emote(
                        $"@ stop|stops at the exit to {exit.OutboundDirectionDescription} because $1 $1|are|is guarding it.",
                        this, this, guardCharacter), flags: OutputFlags.SuppressObscured));
        }

        return (true, null);
    }

    public Dictionary<IPositionState, IMoveSpeed> CurrentSpeeds => Body.CurrentSpeeds;

    public IMoveSpeed CurrentSpeed => CurrentSpeeds.ContainsKey(PositionState) ? CurrentSpeeds[PositionState] : null;

    public IEnumerable<IMoveSpeed> Speeds => Body.Speeds;

    public bool CanSee(IRoom thing, IRoomExit exit, PerceiveIgnoreFlags flags = PerceiveIgnoreFlags.None)
    {
        return Body.CanSee(thing, exit, flags);
    }

    public IPositionState MostUprightMobilePosition(bool ignoreCouldMove = false)
    {
        if (Location.ExitsFor(this).Any(x => x.IsFallExit) && PositionState.SafeFromFalling)
        {
            return PositionState;
        }

		return MostUprightLandMovementPosition(ignoreCouldMove);
	}

	private IPositionState MostUprightLandMovementPosition(bool ignoreCouldMove = false)
	{
        if ((CanMovePosition(PositionStanding.Instance, ignoreCouldMove) ||
             PositionState == PositionStanding.Instance) &&
            (ignoreCouldMove || CouldMove(true, PositionStanding.Instance).Success))
        {
            return PositionStanding.Instance;
        }

        if ((CanMovePosition(PositionProstrate.Instance, ignoreCouldMove) ||
             PositionState == PositionProstrate.Instance) &&
            (ignoreCouldMove || CouldMove(true, PositionProstrate.Instance).Success))
        {
            return PositionProstrate.Instance;
        }

        if ((CanMovePosition(PositionProne.Instance, ignoreCouldMove) || PositionState == PositionProne.Instance) &&
            (ignoreCouldMove || CouldMove(true, PositionProne.Instance).Success))
        {
            return PositionProne.Instance;
        }

        return null;
    }

    private static ITraitExpression _fallDamageExpression;

    public static ITraitExpression FallDamageExpression
    {
        get
        {
            if (_fallDamageExpression == null)
            {
                _fallDamageExpression =
                    new Body.Traits.TraitExpression(Futuremud.Games.First().GetStaticConfiguration("CharacterFallDamageExpression"),
                        Futuremud.Games.First());
            }

            return _fallDamageExpression;
        }
    }

    public override void DoFallDamage(double fallDistance)
    {
        var fallMitigationEffects = CombinedEffectsOfType<IFallDamageMitigationEffect>()
            .Where(x => x.Applies())
            .ToList();
        var effectiveFallDistance = fallMitigationEffects.Aggregate(fallDistance,
            (current, effect) => current * Math.Max(0.0, effect.FallDistanceMultiplier));
        var damageMultiplier = fallMitigationEffects.Aggregate(1.0,
            (current, effect) => current * Math.Max(0.0, effect.FallDamageMultiplier));

        ICheck check = Gameworld.GetCheck(CheckType.FallingImpactCheck);
        CheckOutcome result = check.Check(this, Difficulty.Normal.StageUp((int)effectiveFallDistance));
        double damageAmount = FallDamageExpression.EvaluateWith(this,
                                  values: [("rooms", effectiveFallDistance), ("weight", Weight),
                                      ("check", result.CheckDegrees()), ("success", result.SuccessDegrees()),
                                      ("failure", result.FailureDegrees())]) * damageMultiplier;
        if (damageAmount <= 0.0)
        {
            return;
        }

        Damage damage = new()
        {
            DamageType = DamageType.Falling,
            DamageAmount = damageAmount,
            PainAmount = damageAmount
        };

        List<LimbType> targetLimbs = new();
        switch (result.Outcome)
        {
            case Outcome.MajorFail:
                if (Dice.Roll(1, 2) == 1)
                {
                    targetLimbs.Add(LimbType.Head);
                }

                targetLimbs.Add(LimbType.Torso);
                targetLimbs.Add(LimbType.Torso);
                targetLimbs.Add(LimbType.Appendage);
                targetLimbs.Add(LimbType.Arm);
                targetLimbs.Add(LimbType.Leg);
                targetLimbs.Add(LimbType.Wing);
                targetLimbs.Add(LimbType.Genitals);
                break;
            case Outcome.Fail:
                if (Dice.Roll(1, 3) == 1)
                {
                    targetLimbs.Add(LimbType.Torso);
                    targetLimbs.Add(LimbType.Torso);
                    targetLimbs.Add(LimbType.Appendage);
                    targetLimbs.Add(LimbType.Leg);
                }
                else
                {
                    targetLimbs.Add(LimbType.Torso);
                    targetLimbs.Add(LimbType.Appendage);
                    targetLimbs.Add(LimbType.Appendage);
                    targetLimbs.Add(LimbType.Arm);
                    targetLimbs.Add(LimbType.Arm);
                    targetLimbs.Add(LimbType.Wing);
                    targetLimbs.Add(LimbType.Wing);
                    break;
                }

                break;
            case Outcome.MinorFail:
                if (Dice.Roll(1, 3) == 1)
                {
                    targetLimbs.Add(LimbType.Appendage);
                    targetLimbs.Add(LimbType.Leg);
                }
                else
                {
                    targetLimbs.Add(LimbType.Appendage);
                    targetLimbs.Add(LimbType.Arm);
                    targetLimbs.Add(LimbType.Wing);
                    break;
                }

                break;
            default:
                targetLimbs.Add(LimbType.Leg);
                break;
        }

        List<IWound> wounds = new();
        foreach (LimbType target in targetLimbs)
        {
            ILimb limb = Body.Limbs.Where(x => x.LimbType == target).GetRandomElement();
            if (limb == null)
            {
                continue;
            }

            IBodypart bodypart = Body.BodypartsForLimb(limb).GetWeightedRandom(x => x.RelativeHitChance);
            Damage partDamage = new(damage) { Bodypart = bodypart };
            wounds.AddRange(Body.PassiveSufferDamage(partDamage));
        }

        wounds.ProcessPassiveWounds();
    }

    public override bool CouldTransitionToLayer(RoomLayer otherLayer)
    {
        switch (otherLayer)
        {
            case RoomLayer.GroundLevel:
                return true;
            case RoomLayer.Underwater:
            case RoomLayer.DeepUnderwater:
            case RoomLayer.VeryDeepUnderwater:
                return Race.CanSwim;
            case RoomLayer.InTrees:
            case RoomLayer.HighInTrees:
            case RoomLayer.OnRooftops:
                return this.HasClimbingAbility() || (PositionState == PositionFlying.Instance ? CanContinueFlying().Truth : CanFly().Truth);
            case RoomLayer.InAir:
            case RoomLayer.HighInAir:
                return PositionState == PositionFlying.Instance ? CanContinueFlying().Truth : CanFly().Truth;
        }

        return base.CouldTransitionToLayer(otherLayer);
    }

    #region IMove Members

    public event EventHandler<MoveEventArgs> OnMoved;
    public event EventHandler<MoveEventArgs> OnMovedConsensually;
    public event EventHandler<MoveEventArgs> OnStartMove;
    public event EventHandler<MoveEventArgs> OnStopMove;
    public event PerceivableResponseEvent OnWantsToMove;

    public void Moved(IMovement movement)
    {
		MudSharp.Magic.Casting.PatronMagicService.Refill(this);
		MudSharp.NPC.AI.NpcAgentRuntime.Invalidate(this, moved: true);
        OnMoved?.Invoke(this, new MoveEventArgs(this, movement));
        if (movement.IsConsensualMover(this))
        {
            OnMovedConsensually?.Invoke(this, new MoveEventArgs(this, movement));
        }
    }

    public void StopMovement(IMovement movement)
    {
        OnStopMove?.Invoke(this, new MoveEventArgs(this, movement));
    }

    public void StartMove(IMovement movement)
    {
        OnStartMove?.Invoke(this, new MoveEventArgs(this, movement));
        EffectHandler.RemoveAllEffects(x => x.IsEffectType<IRemoveOnStartMovement>(), true);
        Body.RemoveAllEffects(x => x.IsEffectType<IRemoveOnStartMovement>(), true);
        if (PositionState.TransitionOnMovement != null)
        {
            SetState(PositionState.TransitionOnMovement);
        }

        IPositionState requiredPosition = GetRequiredMovementPosition(movement?.Exit);
        if (requiredPosition is not null && PositionState != requiredPosition &&
            (requiredPosition != PositionFlying.Instance || movement.IsConsensualMover(this)) &&
            !(requiredPosition == PositionSwimming.Instance && EffectsOfType<IImmwalkEffect>().Any()))
        {
            SetState(requiredPosition);
            if (requiredPosition == PositionFlying.Instance)
            {
                RemoveAllEffects<HideInvis>(fireRemovalAction: true);
            }
        }

        SetModifier(PositionModifier.None);
        SetTarget(null);
    }

    public void JoinParty(IParty party)
    {
		ArgumentNullException.ThrowIfNull(party);
		using var proximityChange = Gameworld?.ProximityEventService?.BeginChange(ProximityChangeCause.Party);
		proximityChange?.TrackParty(party.CharacterMembers.Append(this));
        Party = party;
        Party.Join(this);
		proximityChange.Complete();
    }

    public void LeaveParty(bool echo = true)
    {
        if (Party == null)
        {
            return;
        }

		var party = Party;
		using var proximityChange = Gameworld?.ProximityEventService?.BeginChange(ProximityChangeCause.Party);
		proximityChange?.TrackParty(party.CharacterMembers);
		if (party.Leave(this) && echo)
        {
			foreach (IMove ch in party.Members.ToList())
            {
                ch.OutputHandler.Send("Your party is disbanded.");
                ch.LeaveParty();
            }
        }

        Party = null;
		proximityChange.Complete();
    }

    public IParty Party { get; protected set; }

    public Queue<string> QueuedMoveCommands { get; protected set; } = new();

    public void ConvertGrapplesToDrags()
    {
        IGrappling grappling = CombinedEffectsOfType<IGrappling>().FirstOrDefault();
        if (grappling?.TargetEffect.UnderControl == true && !IsEngagedInMelee)
        {
            ICharacter target = grappling.Target;
            RemoveEffect(grappling, true);
            Dragging drag = new(this, null, target);
            RemoveAllEffects<Dragging>(fireRemovalAction: true);
            AddEffect(drag);
        }
    }

	public void DoCombatKnockdown(int successDegrees = 1,
		VehicleCombatDisplacementType displacementType = VehicleCombatDisplacementType.Knockdown)
    {
        if (RidingMount is not null)
        {
            DoFallOffHorse();
        }

		var occupiedVehicle = VehicleCombatService.Instance.VehicleFor(this);
		var overboard = VehicleCombatService.Instance.ResolveDisplacement(this, displacementType, successDegrees);
		if (overboard.FellOverboard)
		{
			return;
		}

		if (occupiedVehicle is not null && !overboard.WasApplicable)
		{
			occupiedVehicle.ForceDisembark(this, false);
		}

        // TODO - check sprawled is a valid position and maybe give a chance (skill based?) to land in another position
        SetPosition(PositionSprawled.Instance, PositionModifier.None, PositionTarget, null);
		MountedCombatService.Instance.ResolveMountSprawl(this, successDegrees);
    }

    public void DoFallOffHorse()
    {
        if (RidingMount is null)
        {
            return;
        }

        OutputHandler.Handle(new EmoteOutput(new Emote("@ fall|falls off $1!", this, this, RidingMount)));
        RidingMount.RemoveRider(this);
        RidingMount = null;
        DoFallDamage(0.5);
    }

    public bool Move(IRoomExit exit, IEmote? emote = null, bool ignoreSafeMovement = false) =>
        MoveCore(exit, emote, ignoreSafeMovement, false);

    private bool MoveCore(IRoomExit exit, IEmote? emote, bool ignoreSafeMovement, bool silent,
        bool mountControlChecked = false, ICharacter? directionObserver = null, IRoomExit? intendedExit = null)
    {
        if (Movement != null)
        {
            return false;
        }
		SpellFeignedDeathEffect.BreakOnVoluntaryAction(this, "move");

        if (RidingMount is not null)
        {
            if (!mountControlChecked && !silent) return RidingMount.RiderMove(exit, this, emote, ignoreSafeMovement);
            if (!mountControlChecked && !MountGearService.CanControlMount(RidingMount, this)) return false;
            return RidingMount is Character mount && mount.MoveCore(exit, emote, ignoreSafeMovement, silent,
                directionObserver: directionObserver, intendedExit: intendedExit);
        }

        ConvertGrapplesToDrags();

        CanMoveFlags flags = CanMoveFlags.IgnoreWhetherExitCanBeCrossed | CanMoveFlags.IgnoreCancellableActionBlockers;
        if (ignoreSafeMovement)
        {
            flags |= CanMoveFlags.IgnoreSafeMovement;
        }

        CanMoveResponse response = CanMove(exit, flags);
        if (!response.Result)
        {
            if (!silent) OutputHandler.Send(response.ErrorMessage);
			response.DenyingRoomPolicy?.OnDeniedAttempt(this, exit);
            if (!silent) HandleEvent(EventType.CharacterCannotMove, this, Location, exit);
            return false;
        }

        IMovement movement = MudSharp.Movement.Movement.CreateMovement(this, exit, emote, ignoreSafeMovement, silent);
        if (movement is null)
        {
            return false;
        }

        foreach (ICharacter mover in movement.CharacterMovers)
        {
            mover.Movement = movement;
        }

		if (movement is MudSharp.Movement.Movement roomMovement && directionObserver is not null && intendedExit is not null)
			roomMovement.SetPerceivedExit(directionObserver, intendedExit);
        movement.InitialAction();
        return true;
    }

    /// <summary>Resolve an opt-in slowest native ground pace without relying on gait names.</summary>
    [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNull(nameof(selected))]
    public static IMoveSpeed? ImmersionMovementSpeed(ICharacter character, IMoveSpeed? selected,
        IPositionState posture, IRoom destination = null, RoomLayer? destinationLayer = null)
    {
        if (selected is null || posture.In(PositionSwimming.Instance, PositionFlying.Instance,
                PositionClimbing.Instance, PositionFloatingInZeroGravity.Instance, PositionRiding.Instance) ||
            !(TerrainImmersionHelper.ProfileFor(character.Location, character.RoomLayer)?.RestrictRunning == true ||
              destination is not null && TerrainImmersionHelper.ProfileFor(destination,
                  destinationLayer ?? character.RoomLayer)?.RestrictRunning == true))
        {
            return selected;
        }

        return character.Speeds.Where(x => x.Position == posture)
            .OrderByDescending(x => x.Multiplier).ThenBy(x => x.Id).FirstOrDefault() ?? selected;
    }

	private sealed record PostureOnlyMovementSpeed(IPositionState Position) : IMoveSpeed
	{
		public string Name => "";
		public long Id => 0;
		public string FrameworkItemType => "MoveSpeed";
		public double Multiplier => 1.0;
		public string FirstPersonVerb => "";
		public string ThirdPersonVerb => "";
		public string PresentParticiple => "";
		public double StaminaMultiplier => 1.0;
	}

	/// <summary>One effective merit contribution per identity, using the posture actually being charged.</summary>
	internal static double MovementStaminaMeritMultiplier(ICharacter actor, IPositionState posture, IMoveSpeed? speed = null)
	{
		var effectiveSpeed = speed is not null && speed.Position == posture
			? speed : new PostureOnlyMovementSpeed(posture);
		var multiplier = 1.0;
		foreach (var merit in actor.Merits
			.Where(x => x is IMovementStaminaMerit ||
				posture == PositionSwimming.Instance && x is SwimmingStaminaMerit ||
				posture == PositionFlying.Instance && x is FlyingStaminaMerit)
			.DistinctBy(x => x.Id)
			.Where(x => x.Applies(actor)))
		{
			var adjustment = merit switch
			{
				IMovementStaminaMerit movement => movement.StaminaMultiplier(effectiveSpeed),
				SwimmingStaminaMerit swimming => swimming.Multiplier,
				FlyingStaminaMerit flying => flying.Multiplier,
				_ => 1.0
			};
			// Old builder definitions can predate validation; never turn movement into a stamina grant.
			if (!double.IsFinite(adjustment) || adjustment < 0.0) continue;
			var combined = multiplier * adjustment;
			if (double.IsFinite(combined)) multiplier = combined;
		}
		return multiplier;
	}

	private double MovementStaminaMultiplierFor(IPositionState posture, IMoveSpeed? speed = null)
	{
		return MovementStaminaMeritMultiplier(this, posture, speed ?? CurrentSpeeds?.GetValueOrDefault(posture));
	}

    protected double StaminaForMovement(IPositionState movingPosition, IMoveSpeed speed, double staminaMultiplier,
        bool ignoreTerrainStamina)
    {
        speed = ImmersionMovementSpeed(this, speed, movingPosition);
		var meritMultiplier = MovementStaminaMultiplierFor(movingPosition, speed);
        if (movingPosition == PositionFloatingInZeroGravity.Instance)
        {
            return
                (1 + EncumbrancePercentage * Gameworld.GetStaticDouble("StaminaMultiplierPerEncumbrancePercentage")) *
                staminaMultiplier *
                (speed?.StaminaMultiplier ?? 1.0) * meritMultiplier;
        }

        if (movingPosition == PositionFlying.Instance)
        {
            return
                (FlyStaminaMultiplier() *
                staminaMultiplier *
                speed?.StaminaMultiplier ?? 1.0 *
                (1 + EncumbrancePercentage * Gameworld.GetStaticDouble("StaminaMultiplierPerEncumbrancePercentage"))) * meritMultiplier;
        }

        return
            (1 + EncumbrancePercentage * Gameworld.GetStaticDouble("StaminaMultiplierPerEncumbrancePercentage")) *
            (ignoreTerrainStamina ? 1.0 : Location.Terrain(this)?.StaminaCost ?? 0) *
            staminaMultiplier *
            (TerrainImmersionHelper.IsWading(this, movingPosition)
                ? TerrainImmersionHelper.WadingStaminaMultiplier : 1.0) *
            (speed?.StaminaMultiplier ?? 1.0) * meritMultiplier;
    }



    private IPositionState GetRequiredMovementPosition(IRoomExit exit)
    {
        if (exit is null)
        {
            return TerrainImmersionHelper.RequiresSwimming(this,
                posture: PositionState.TransitionOnMovement ?? PositionState)
                ? PositionSwimming.Instance : null;
        }

        if (exit.IsClimbExit)
        {
            return PositionClimbing.Instance;
        }

        if (exit.IsFlyExit)
        {
            return PositionFlying.Instance;
        }

        (RoomMovementTransition transition, RoomLayer _) = exit.MovementTransition(this);
        if (ZeroGravityMovementHelper.IsZeroGravity(Location, RoomLayer, this) &&
            !transition.In(RoomMovementTransition.SwimOnly, RoomMovementTransition.SwimToLand, RoomMovementTransition.FlyOnly))
        {
            return PositionFloatingInZeroGravity.Instance;
        }

        return transition switch
        {
            RoomMovementTransition.SwimOnly or RoomMovementTransition.SwimToLand => PositionSwimming.Instance,
            RoomMovementTransition.FlyOnly => PositionFlying.Instance,
            _ => null
        };
    }

    private CanMoveResponse CanMoveInternal(CanMoveFlags flags, IPositionState movingPositionOverride,
		IRoomExit vehicleInteriorExit = null)
    {
		if (EffectsOfType<MudSharp.Magic.ISpellProjectionBoundary>().Any(x => x.Kind == MudSharp.Magic.SpellProjectionKind.SandEffigy))
			return new CanMoveResponse { Result = false, ErrorMessage = "The sand effigy cannot move from its anchor." };
		if (vehicleInteriorExit?.Destination is { } projectionDestination &&
			ProjectionSpatialPolicy.Error(this, new SpatialLocation(projectionDestination, RoomLayer), true) is { } projectionError)
			return new CanMoveResponse { Result = false, ErrorMessage = projectionError };
        var vehicle = Gameworld.Vehicles.FirstOrDefault(x => x.IsOccupant(this));
        if (vehicle is not null && !IsPermittedVehicleInteriorExit(vehicle, Location, vehicleInteriorExit))
        {
            return new CanMoveResponse
            {
                Result = false,
                ErrorMessage = $"You cannot move while you are aboard {vehicle.Name.ColourName()}. Use {"disembark".ColourCommand()} first."
            };
        }

        if (EffectsOfType<IImmwalkEffect>().Any())
        {
            return CanMoveResponse.True;
        }


        if (!flags.HasFlag(CanMoveFlags.IgnoreCancellableActionBlockers) && Effects.Any(x => x.IsBlockingEffect("movement") && !x.CanBeStoppedByPlayer))
        {
            return new CanMoveResponse
            {
                Result = false,
                ErrorMessage = $"You cannot move because you are {Effects.First(x => x.IsBlockingEffect("movement") && !x.CanBeStoppedByPlayer).BlockingDescription("movement", this)}."
            };
        }

        if (PositionState.MoveRestrictions == MovementAbility.Restricted ||
            (PositionState.MoveRestrictions == MovementAbility.FreeIfNotInOn &&
             (PositionModifier == PositionModifier.On || PositionModifier == PositionModifier.In)))
        {
            return new CanMoveResponse
            {
                Result = false,
                ErrorMessage = "Your position prevents you from moving. You should stand up first."
            };
        }

        movingPositionOverride ??= GetRequiredMovementPosition(vehicleInteriorExit);
        bool dragging = CombinedEffectsOfType<Dragging>().Any();
        double staminaMultiplier = 1.0;
        bool ignoreTerrainStamina = false;

        IPositionState movingPosition;
        if (movingPositionOverride is not null)
        {
            movingPosition = movingPositionOverride;
            staminaMultiplier = movingPositionOverride is PositionSwimming or PositionClimbing
                ? dragging ? 2.5 : 1.5
                : dragging ? 2.0 : 1.0;
            ignoreTerrainStamina = movingPositionOverride.In(PositionFlying.Instance, PositionFloatingInZeroGravity.Instance);
        }
        else
        {
            switch (PositionState)
            {
                case PositionSwimming _:
                    movingPosition = PositionSwimming.Instance;
                    staminaMultiplier = dragging ? 2.5 : 1.5;
                    break;
                case PositionClimbing _:
                    movingPosition = PositionClimbing.Instance;
                    staminaMultiplier = dragging ? 2.5 : 1.5;
                    break;
                case PositionFlying _:
                    movingPosition = PositionFlying.Instance;
                    ignoreTerrainStamina = true;
                    goto default;
                case PositionFloatingInZeroGravity _:
                    movingPosition = PositionFloatingInZeroGravity.Instance;
                    ignoreTerrainStamina = true;
                    staminaMultiplier = dragging ? 2.0 : 1.0;
                    break;
                default:
                    movingPosition = ZeroGravityMovementHelper.ZeroGravityMovementPosition(this, PositionState.TransitionOnMovement ?? PositionState);
                    ignoreTerrainStamina = movingPosition == PositionFloatingInZeroGravity.Instance;
                    staminaMultiplier = dragging ? 2.0 : 1.0;
                    break;
            }
        }

        if (!CurrentSpeeds.ContainsKey(movingPosition))
        {
            return new CanMoveResponse
            {
                Result = false,
                ErrorMessage = "Your position prevents you from moving. You should stand up first."
            };
        }

        double staminaCost = StaminaForMovement(movingPosition,
            ImmersionMovementSpeed(this, CurrentSpeeds[movingPosition], movingPosition,
                vehicleInteriorExit?.Destination), staminaMultiplier,
            ignoreTerrainStamina);
        if (RidingMount is null && !EffectHandler.AffectedBy<IImmwalkEffect>() &&
        Race.RaceUsesStamina &&
        !CanSpendStamina(staminaCost))
        {
            return new CanMoveResponse
            {
                Result = false,
                ErrorMessage = Gameworld.GetStaticBool("ShowStaminaCostInExhaustedMessage")
                    ? $"You are too exhausted to move ({staminaCost.ToString("N2", this).ColourValue()} stamina required)."
                    : "You are too exhausted to move."
            };
        }

        if (Body.ExternalItems.Any(x => x.PreventsMovement()))
        {
            return new CanMoveResponse
            {
                Result = false,
                ErrorMessage = $"You cannot move because {Body.ExternalItems.First(x => x.PreventsMovement()).WhyPreventsMovement(this)}"
            };
        }

        if ((PositionState == PositionProne.Instance ||
             movingPosition == PositionProne.Instance ||
             movingPosition.TransitionOnMovement == PositionProne.Instance) &&
            !Body.Limbs.Any(x =>
                x.LimbType.In(LimbType.Leg, LimbType.Arm, LimbType.Appendage, LimbType.Wing) &&
                Body.CanUseLimb(x) == CanUseLimbResult.CanUse)
           )
        {
            return new CanMoveResponse
            {
                Result = false,
                ErrorMessage = $"You need at least one working arm, leg, limb or other appendage to crawl."
            };
        }

        if ((PositionState == PositionProstrate.Instance ||
             movingPosition.TransitionOnMovement == PositionProstrate.Instance) &&
            Body.Limbs.Count(x => x.LimbType == LimbType.Leg && Body.CanUseLimb(x) == CanUseLimbResult.CanUse) <
            Body.Prototype.MinimumLegsToStand)
        {
            return new CanMoveResponse
            {
                Result = false,
                ErrorMessage = $"All of your {Body.Prototype.LegDescriptionPlural} need to be working in order for you to shuffle."
            };
        }

        if (movingPosition == PositionClimbing.Instance && !Body.Limbs.Any(x =>
                x.LimbType.In(LimbType.Leg, LimbType.Arm, LimbType.Appendage, LimbType.Wing) &&
                Body.CanUseLimb(x) == CanUseLimbResult.CanUse)
           )
        {
            return new CanMoveResponse
            {
                Result = false,
                ErrorMessage = "You need at least one working arm, leg, limb or other appendage to climb."
            };
        }

        PerceivableRejectionResponse args = new();
        OnWantsToMove?.Invoke(this, args);

        if (args.Rejected)
        {
            return new CanMoveResponse
            {
                Result = false,
                ErrorMessage = args.Reason
            };
        }

        return CanMoveResponse.True;
    }

    public CanMoveResponse CanMove(CanMoveFlags flags)
    {
        return CanMoveInternal(flags, null, null);
    }

    public CanMoveResponse CanMove(IRoomExit exit, CanMoveFlags flags)
    {
		return CanMoveThroughExit(exit, flags, requireCurrentOrigin: true);
    }

	public CanMoveResponse CanMoveForPathPlanning(IRoomExit exit, CanMoveFlags flags = CanMoveFlags.None)
	{
		return CanMoveThroughExit(exit, flags, requireCurrentOrigin: false);
	}

	private CanMoveResponse CanMoveThroughExit(IRoomExit exit, CanMoveFlags flags, bool requireCurrentOrigin)
    {
		if (exit?.Destination is { } destination && Gameworld?.SpellOwnedShelters is { } shelters &&
			shelters.OwnsRoom(destination.Id) && !shelters.CanEnter(destination, this))
		{
			return new CanMoveResponse { Result = false, ErrorMessage = "That shelter is full or closing." };
		}
		if (exit?.Destination is { } gateDestination && Gameworld?.SpellOwnedGates is { } gates &&
			gates.OwnsRoom(gateDestination.Id) && !gates.CanEnter(gateDestination, this, false))
			return new CanMoveResponse { Result = false, ErrorMessage = "That Nilaz passage is closing." };
        // Execution remains anchored to this room, including for Immwalk. Planning may inspect
        // a later edge without relocating the character; all other current-state checks remain
        // shared, and normal movement must revalidate the edge when the character reaches it.
        if (exit is null ||
            exit.Origin is null ||
            exit.Destination is null ||
            Location is null ||
            requireCurrentOrigin && exit.Origin.Id != Location.Id ||
            exit.MovementTransition(this).TransitionType == RoomMovementTransition.NoViableTransition)
        {
            return new CanMoveResponse
            {
                Result = false,
                ErrorMessage = "That exit is not currently available to you."
            };
        }

        IPositionState requiredPosition = GetRequiredMovementPosition(exit);
        CanMoveResponse response = CanMoveInternal(flags, requiredPosition, exit);
        if (!response.Result)
        {
            return response;
        }

        // Immwalk is a staff traversal override. CanMoveInternal has already retained the
        // vehicle-interior boundary check, but the remaining checks are ordinary physical and
        // safe-movement restrictions that Immwalk deliberately bypasses.
        if (EffectsOfType<IImmwalkEffect>().Any())
        {
            return CanMoveResponse.True;
        }

		if (RoomPolicyRules.EntryDenial(this, exit, requiredPosition, out var denyingPolicy) is { } policyDenial)
			return new CanMoveResponse { Result = false, ErrorMessage = policyDenial, DenyingRoomPolicy = denyingPolicy };

        response = ZeroGravityMovementHelper.CanMoveInZeroGravity(this, exit);
        if (!response.Result)
        {
            return response;
        }

        if (exit.Exit.MaximumSizeToEnter < Body.CurrentContextualSize(SizeContext.RoomExit))
        {
            return new CanMoveResponse
            {
                Result = false,
                ErrorMessage = $"Only something of size {exit.Exit.MaximumSizeToEnter.Describe().Colour(Telnet.Green)} or smaller can use that exit, and you are size {Body.CurrentContextualSize(SizeContext.RoomExit).Describe().Colour(Telnet.Green)}."
            };
        }

        if (exit.Exit.MaximumSizeToEnterUpright < Body.CurrentContextualSize(SizeContext.RoomExit) &&
            PositionState.Upright && PositionState != PositionFlying.Instance &&
            PositionState != PositionSwimming.Instance && PositionState != PositionClimbing.Instance)
        {
            return new CanMoveResponse
            {
                Result = false,
                ErrorMessage = $"Only something of size {exit.Exit.MaximumSizeToEnterUpright.Describe().Colour(Telnet.Green)} or smaller can use that exit while standing up, and you are size {Body.CurrentContextualSize(SizeContext.RoomExit).Describe().Colour(Telnet.Green)}. Consider crawling."
            };
        }

        if (exit.IsFlyExit && PositionState != PositionFlying.Instance && requiredPosition != PositionFlying.Instance)
        {
            return new CanMoveResponse
            {
                Result = false,
                ErrorMessage = "You cannot move in that direction unless you can fly."
            };
        }

        if (exit.IsClimbExit && !this.HasClimbingAbility())
        {
            return new CanMoveResponse
            {
                Result = false,
                ErrorMessage = "Your kind are not built for climbing."
            };
        }

        if (requiredPosition == PositionFlying.Instance && PositionState != PositionFlying.Instance)
        {
            (bool truth, string error) = CanFly();
            if (!truth)
            {
                return new CanMoveResponse
                {
                    Result = false,
                    ErrorMessage = error
                };
            }
        }

        if (!flags.HasFlag(CanMoveFlags.IgnoreSafeMovement))
        {
            switch (exit.MovementTransition(this).TransitionType)
            {
                case RoomMovementTransition.TreesToTrees:
                    break;
                case RoomMovementTransition.FlyOnly:
                    break;

                case RoomMovementTransition.SwimOnly:
                    if (PositionState != PositionSwimming.Instance)
                    {
                        return new CanMoveResponse
                        {
                            Result = false,
                            ErrorMessage = Gameworld.GetCheck(CheckType.SwimStayAfloatCheck).WouldBeAbjectFailure(this) ?
                                $"You would begin swimming if you moved in that direction.\nYou must append ! to your movement command to move anyway due to your safe movement settings.\n{"WARNING: You are unable to swim. If you swim into the water, you will probably drown.".Colour(Telnet.BoldRed).Blink()}" :
                                "You would begin swimming if you moved in that direction.\nYou must append ! to your movement command to move anyway due to your safe movement settings."
                        };
                    }

                    break;
                case RoomMovementTransition.FallExit:
                    break;
                case RoomMovementTransition.SwimToLand:
                    break;
            }
        }

        return CanMoveResponse.True;
    }

    public (bool Success, IPositionState MovingState, IMoveSpeed Speed) CouldMove(bool ignoreBlockingEffects,
        IPositionState fixedPosition)
    {
        var vehicle = Gameworld.Vehicles.FirstOrDefault(x => x.IsOccupant(this));
        if (vehicle is not null && !HasPermittedVehicleInteriorExit(vehicle, Location))
        {
            _cannotMoveReason = $"You cannot move while you are aboard {vehicle.Name.ColourName()}. Use {"disembark".ColourCommand()} first.";
            return (false, null, null);
        }

        if (!ignoreBlockingEffects && Effects.Any(x => x.IsBlockingEffect("movement")))
        {
            _cannotMoveReason =
                $"You cannot move because you are {Effects.First(x => x.IsBlockingEffect("movement")).BlockingDescription("movement", this)}.";
            return (false, null, null);
        }

        PerceivableRejectionResponse args = new();
        OnWantsToMove?.Invoke(this, args);

        if (args.Rejected)
        {
            _cannotMoveReason = args.Reason;
            return (false, null, null);
        }

        if (Body.ExternalItems.Any(x => x.PreventsMovement()))
        {
            _cannotMoveReason =
                $"You cannot move because {Body.ExternalItems.First(x => x.PreventsMovement()).WhyPreventsMovement(this)}";
            return (false, null, null);
        }

        IPositionState movingPosition;
        if (fixedPosition != null)
        {
            movingPosition = fixedPosition;
        }
        else
        {
            switch (PositionState)
            {
                case PositionSwimming _:
                case PositionClimbing _:
                case PositionFlying _:
                case PositionFloatingInZeroGravity _:
                    movingPosition = PositionState;
                    break;
                default:
                    movingPosition = ZeroGravityMovementHelper.ZeroGravityMovementPosition(this, PositionState.TransitionOnMovement ?? PositionState);
                    break;
            }
        }

        if (!CurrentSpeeds.ContainsKey(movingPosition))
        {
            _cannotMoveReason = "Your position prevents you from moving. You should stand up first.";
            return (false, null, null);
        }

        (bool Success, IMoveSpeed FastestMoveSpeed) CanMovePositionGeneralLogic(IPositionState state)
        {
            if (EffectHandler.AffectedBy<IImmwalkEffect>())
            {
                return (true, CurrentSpeeds[state]);
            }

            if (Race.RaceUsesStamina)
            {
                IMoveSpeed speed = Body.Speeds.Where(x => x.Position == state)
                                .Where(x => CanSpendStamina(StaminaForMovement(state, x, 1.0, false)))
                                .OrderBy(x => x.Multiplier)
                                .FirstOrDefault();
                if (speed == null)
                {
                    return (false, null);
                }

                return (true, speed);
            }

            IMoveSpeed cspeed = Body.Speeds.Where(x => x.Position == state).OrderByDescending(x => x.Multiplier)
                             .FirstOrDefault();
            if (cspeed == null)
            {
                return (false, null);
            }

            return (true, cspeed);
        }

        (bool Success, IMoveSpeed FastestMoveSpeed) CanMoveStanding()
        {
            if ((PositionState.TransitionOnMovement ?? PositionState) != PositionStanding.Instance &&
                !CanMovePosition(PositionStanding.Instance, PositionModifier.None, null, true))
            {
                return (false, null);
            }

            return CanMovePositionGeneralLogic(PositionStanding.Instance);
        }

        (bool Success, IMoveSpeed FastestMoveSpeed) CanMoveProne()
        {
            (bool Success, IMoveSpeed FastestMoveSpeed) general = CanMovePositionGeneralLogic(PositionProne.Instance);
            if (!general.Success)
            {
                return (false, null);
            }

            if (!Body.Limbs.Any(x =>
                    x.LimbType.In(LimbType.Arm, LimbType.Appendage, LimbType.Leg, LimbType.Wing) &&
                    Body.CanUseLimb(x) == CanUseLimbResult.CanUse))
            {
                _cannotMoveReason = $"You need at least one working arm or leg to crawl.";
                return (false, null);
            }

            if ((PositionState.TransitionOnMovement ?? PositionState) != PositionProne.Instance &&
                !CanMovePosition(PositionProne.Instance, PositionModifier.None, null, true))
            {
                return (false, null);
            }

            return general;
        }

        (bool Success, IMoveSpeed FastestMoveSpeed) CanMoveProstrate()
        {
            (bool Success, IMoveSpeed FastestMoveSpeed) general = CanMovePositionGeneralLogic(PositionProne.Instance);
            if (!general.Success)
            {
                return (false, null);
            }

            if (Body.Limbs.Count(x => x.LimbType.In(LimbType.Leg) && Body.CanUseLimb(x) == CanUseLimbResult.CanUse) <
                Body.Prototype.MinimumLegsToStand)
            {
                return (false, null);
            }

            if ((PositionState.TransitionOnMovement ?? PositionState) != PositionProstrate.Instance &&
                !CanMovePosition(PositionProstrate.Instance, PositionModifier.None, null, true))
            {
                return (false, null);
            }

            return general;
        }

        IMoveSpeed fastestspeed;
        bool success;
        switch (movingPosition)
        {
            case PositionStanding _:
                (success, fastestspeed) = CanMoveStanding();
                return (success, PositionStanding.Instance, fastestspeed);
            case PositionProstrate _:
                (success, fastestspeed) = CanMoveProstrate();
                return (success, PositionStanding.Instance, fastestspeed);
            case PositionProne _:
                (success, fastestspeed) = CanMoveProne();
                return (success, PositionStanding.Instance, fastestspeed);
            case PositionFloatingInZeroGravity _:
                (success, fastestspeed) = CanMovePositionGeneralLogic(PositionFloatingInZeroGravity.Instance);
                return (success, PositionFloatingInZeroGravity.Instance, fastestspeed);
            default:
                return (false, null, null);
        }
    }

	internal static bool HasPermittedVehicleInteriorExit(IVehicle vehicle, IRoom actorLocation)
	{
		return actorLocation?.ExitsFor(null)
		                    .Any(x => IsPermittedVehicleInteriorExit(vehicle, actorLocation, x)) == true;
	}

	internal static bool IsPermittedVehicleInteriorExit(IVehicle vehicle, IRoom actorLocation, IRoomExit exit)
	{
		if (vehicle?.Prototype.Scale != VehicleScale.RoomScale ||
			actorLocation is null ||
			exit?.Origin is null ||
			exit.Destination is null ||
			exit.Origin.Id != actorLocation.Id)
		{
			return false;
		}

		var hostedRoomIds = vehicle.Compartments
		                           .Select(x => x.InteriorRoom?.Id)
		                           .Where(x => x.HasValue)
		                           .Select(x => x!.Value)
		                           .ToHashSet();
		return hostedRoomIds.Contains(actorLocation.Id) && hostedRoomIds.Contains(exit.Destination.Id);
	}

    private IMovement _movement;

    public IMovement Movement
    {
        get => _movement;
        set
        {
            IMovement old = _movement;
            _movement = value;
            if (old is not null && old != value)
            {
                old.CancelForMoverOnly(this, false);
            }
            if (value != null)
            {
                SetEmote(null);
            }
        }
    }

    public double MoveSpeed(IRoomExit exit)
    {
        IPositionState requiredPosition = GetRequiredMovementPosition(exit);
        IMoveSpeed speed;
        if (requiredPosition is not null)
        {
            if (!Body.CurrentSpeeds.TryGetValue(requiredPosition, out speed))
            {
                return -1;
            }
        }
        else
        {
            if (!Body.CurrentSpeeds.TryGetValue(PositionState, out speed))
            {
                return -1;
            }
        }

        if (speed == null)
        {
            return -1;
        }

        speed = ImmersionMovementSpeed(this, speed, requiredPosition ?? PositionState,
            exit?.Destination, exit?.MovementTransition(this).TargetLayer);
        double sightMultiplier = 1.0;
        switch (IlluminationSightDifficulty())
        {
            case Difficulty.Impossible:
                sightMultiplier = 3.0;
                break;
            case Difficulty.ExtremelyHard:
                sightMultiplier = 2.0;
                break;
            case Difficulty.VeryHard:
                sightMultiplier = 1.6;
                break;
            case Difficulty.Hard:
                sightMultiplier = 1.2;
                break;
        }

        double baseSpeed = BaseSpeedExpression.EvaluateWith(this,
            values: [("encumbrance", (int)Encumbrance), ("encpercent", EncumbrancePercentage)]);
        double woundPenalty = WoundPenaltyToMoveSpeedPenalty * Body.HealthStrategy.WoundPenaltyFor(this);

        double aidePenalty = 1.0;
        if (PositionState.Upright && !Body.CanStand(true))
        {
            Difficulty armourUseDifficulty = ArmourUseCheckDifficulty(ArmourUseDifficultyContext.AidedWalking);
            Gameworld.GetCheck(CheckType.ArmourUseCheck).Check(this, armourUseDifficulty);
            ICheck check = Gameworld.GetCheck(CheckType.CrutchWalking);
            CheckOutcome crutchResult = check.Check(this, armourUseDifficulty);
            switch (crutchResult.Outcome)
            {
                case Outcome.MajorFail:
                    aidePenalty = 2.8;
                    break;
                case Outcome.Fail:
                    aidePenalty = 2.3;
                    break;
                case Outcome.MinorFail:
                    aidePenalty = 1.9;
                    break;
                case Outcome.MinorPass:
                    aidePenalty = 1.6;
                    break;
                case Outcome.Pass:
                    aidePenalty = 1.4;
                    break;
                case Outcome.MajorPass:
                    aidePenalty = 1.25;
                    break;
            }
        }

        baseSpeed += woundPenalty;
        baseSpeed += Dice.Roll(1, 100); // Inject a little bit of randomness to break up close ties

        double meritMultiplier =
            Merits.OfType<IMovementSpeedMerit>()
                  .Where(x => x.Applies(this))
                  .Select(x => x.SpeedMultiplier(speed))
                  .Aggregate(1.0, (x, y) => x * y);

        double multiplier = (exit?.Exit.TimeMultiplier ?? 1.0) +
                         meritMultiplier +
                         speed.Multiplier +
                         sightMultiplier +
                         Location.Terrain(this).MovementRate +
                         aidePenalty -
                         5.0;
        if (multiplier < 0)
        {
            multiplier = 0;
        }

        double result = baseSpeed * multiplier;
        if (TerrainImmersionHelper.IsWading(this, requiredPosition ?? PositionState))
        {
            result *= TerrainImmersionHelper.WadingTimeMultiplier;
        }
        result *= CombinedEffectsOfType<IMovementDelayEffect>()
            .Aggregate(1.0, (current, effect) => current * effect.DelayMultiplier(speed));
        return result;
    }

    public bool Move(string rawInput)
    {
		if (!GuardChallengeSyntax.TryExtract(rawInput, out var parsedInput, out var challenge, out var syntaxError, minimumWords: 1))
		{
			OutputHandler.Send(syntaxError);
			return false;
		}
        var vehicleMoveResult = VehicleMovementCommand.TryMoveControlledVehicle(this, rawInput, false);
        if (vehicleMoveResult != VehicleMovementCommandResult.NotVehicleController)
        {
            return vehicleMoveResult == VehicleMovementCommandResult.StartedOrQueued;
        }

        StringStack ss = new(parsedInput);
        string direction = ss.PopSpeech();
        bool force = false;
        if (ss.Peek().EqualTo("!"))
        {
            force = true;
            ss.PopSpeech();
        }

        string target = ss.PopSafe();

        PlayerEmote emote = new(ss.PopParentheses(), this);

        if (!emote.Valid)
        {
            OutputHandler.Send(emote.ErrorMessage);
            QueuedMoveCommands.Clear();
            return false;
        }
		if (challenge)
		{
			if (!ss.IsFinished || Movement is not null)
			{
				OutputHandler.Send("Guard challenges cannot be queued. Finish moving before challenging an exit guard.");
				return false;
			}
			var challengedExit = Location.GetExit(direction, target, this);
			if (challengedExit is null && string.IsNullOrEmpty(target) &&
			    Constants.CardinalDirectionStringToDirection.TryGetValue(direction, out var cardinal))
				challengedExit = Location.GetExit(cardinal, this);
			if (challengedExit is null || !Body.CanSee(Location, challengedExit))
			{
				OutputHandler.Send("You cannot move in that direction.");
				return false;
			}
			var attempt = HostileGuardChallenge.ForExit(this, challengedExit);
			if (attempt is null) return false;
            if (!attempt.HasBlockingExitGuards)
            {
                attempt.Dispose();
                OutputHandler.Send("There is no eligible guard blocking that action to challenge.");
                return false;
            }
			using var authority = attempt.Enter();
			var moved = challengedExit is not INonCardinalRoomExit &&
                Constants.CardinalDirectionStringToDirection.TryGetValue(direction, out var requestedDirection) &&
                DirectionSenseMovement.IsCompassDirection(requestedDirection)
                ? MoveManualCompass(challengedExit, emote, force)
                : Move(challengedExit, emote, force);
            // A random alternative never owns the challenge captured for the requested exit.
            if (!moved || attempt.PendingMovement(this, challengedExit) is not null) attempt.Dispose();
			return moved;
		}

        // Check non-cardinal exits.
        bool exitFound = false;
        if (TryMove(direction, target, emote, force, out exitFound, manualCommand: true))
        {
            return true;
        }

        // Check cardinal exits next
        if (!exitFound && Constants.CardinalDirectionStringToDirection.ContainsKey(direction))
        {
            CardinalDirection targetDirection = Constants.CardinalDirectionStringToDirection[direction];
            IRoomExit exit = Location.GetExit(targetDirection, this);
            if (exit != null && Body.CanSee(Location, exit))
            {
                exitFound = true;

                if (DirectionSenseMovement.IsCompassDirection(targetDirection)
                    ? MoveManualCompass(exit, emote, force)
                    : Move(exit, emote, force))
                {
                    return true;
                }
            }
            else
            {
                _cannotMoveReason = "You cannot move in that direction.";
            }
        }

        if (!exitFound)
        {
            OutputHandler.Send(WhyCannotMove());
        }

        QueuedMoveCommands.Clear();
        return false;
    }

    private bool MoveManualCompass(IRoomExit exit, IEmote emote, bool force)
    {
        if (DirectionSenseMovement.IsActive(this, Location))
        {
            if (RidingMount is not null &&
                (!RidingMount.IsPrimaryRider(this) || !RidingMount.PermitControl(this)))
            {
                return Move(exit, emote, force);
            }

            var initiatingMover = RidingMount ?? this;
            var flags = force ? CanMoveFlags.IgnoreSafeMovement : CanMoveFlags.None;
            // A blocked request follows the ordinary failure path without an orientation roll.
            if (Movement is null && initiatingMover.CanMove(exit, flags).Result &&
                MudSharp.Movement.Movement.CanStartMovement(initiatingMover, exit, force))
            {
                // Resolve the existing rider control check once, before a direction check can learn.
                if (RidingMount is not null && !MountGearService.CanControlMount(RidingMount, this)) return false;

                var selected = DirectionSenseMovement.Resolve(this, exit, Location.ExitsFor(this), candidate =>
                    initiatingMover.CanMove(candidate, CanMoveFlags.None).Result &&
                    MudSharp.Movement.Movement.CanStartMovement(initiatingMover, candidate, requireSafe: true));
                if (selected is null)
                {
                    DirectionSenseMovement.NoProgress(this);
                    return false;
                }

                if (!ReferenceEquals(selected, exit))
                {
                    if (!Location.ExitsFor(this).Contains(selected) ||
                        !DirectionSenseMovement.IsSafeVisibleCompassExit(this, Location, selected) ||
                        !initiatingMover.CanMove(selected, CanMoveFlags.None).Result ||
                        !MudSharp.Movement.Movement.CanStartMovement(initiatingMover, selected, requireSafe: true) ||
                        !MoveCore(selected, emote, false, true, mountControlChecked: true, directionObserver: this, intendedExit: exit))
                    {
                        DirectionSenseMovement.NoProgress(this);
                        return false;
                    }

                    return true;
                }

                return MoveCore(exit, emote, force, false, mountControlChecked: true);
            }
        }

        return Move(exit, emote, force);
    }

    public bool Move(CardinalDirection direction, IEmote? emote = null, bool ignoreSafeMovement = false)
    {
        IRoomExit exit = Location.GetExit(direction, this);
        if (exit == null || !Body.CanSee(Location, exit))
        {
            _cannotMoveReason = "You cannot move in that direction.";
            return false;
        }

        return Move(exit, emote, ignoreSafeMovement);
    }

    public bool Move(string cmd, string target, IEmote? emote = null, bool ignoreSafeMovement = false)
    {
        return TryMove(cmd, target, emote, ignoreSafeMovement, out _);
    }

    private bool TryMove(string cmd, string target, IEmote emote, bool ignoreSafeMovement, out bool exitFound, bool manualCommand = false)
    {
        IRoomExit exit = Location.GetExit(cmd, target, this);
        if (exit == null || !Body.CanSee(Location, exit))
        {
            _cannotMoveReason = "You cannot move in that direction.";
            exitFound = false;
            return false;
        }

        exitFound = true;
        return manualCommand && exit is not INonCardinalRoomExit &&
               Constants.CardinalDirectionStringToDirection.TryGetValue(cmd, out var direction) &&
               DirectionSenseMovement.IsCompassDirection(direction)
            ? MoveManualCompass(exit, emote, ignoreSafeMovement)
            : Move(exit, emote, ignoreSafeMovement);
    }

    private string _cannotMoveReason = "You cannot move.";

    public string WhyCannotMove()
    {
        return CanMove(CanMoveFlags.None).ErrorMessage;
    }

    protected void TargetMoved(object sender, MoveEventArgs args)
    {
		if (args.Movement.Exit is null)
		{
			// Linear RouteRoom movements form their following/party cohort before OnStartMove.
			// There is no boundary direction to replay as an ordinary movement command.
			return;
		}

        // Another start handler may have released this subscription during event dispatch.
        if (Following is not null && ColocatedWith(Following) && CanSee(Following) &&
            Body.CanSee(Location, args.Movement.Exit) &&
            MudSharp.NPC.AI.NpcAgentRuntime.PermitFollow(this, Following, args.Movement))
        {
            // TODO - check trespassing
            if (Movement != null && Movement.Exit == args.Movement.Exit)
            {
                return;
            }

            Move(args.Movement.Exit);
        }
    }

    protected void TargetStopped(object sender, MoveEventArgs args)
    {
		// FinalStep also clears Movement and raises OnStopMove. A guide who
		// crossed successfully must not cancel a slower companion's crossing.
		if (args.Movement.Phase == MovementPhase.NewRoom &&
		    MudSharp.NPC.AI.NpcAgentRuntime.IsGuidedFollower(this, args.Mover)) return;
        if (Movement?.IsMovementLeader(this) != true)
        {
            return;
        }

        if (Movement.Phase == MovementPhase.NewRoom && !QueuedMoveCommands.Any())
        {
            return;
        }

        if (Movement.Phase == MovementPhase.NewRoom)
        {
            QueuedMoveCommands.Clear();
            return;
        }

        Movement.StopMovement();
        QueuedMoveCommands.Clear();
    }

    public IMove Following { get; protected set; }

    public void Follow(IMove? thing)
    {
		using var execution = MudSharp.NPC.AI.CommandExecutionScope.EnterBodyOperation(this);
		if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(this)) return;
		MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted(this);
        CeaseFollowing();
		if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(this)) return;
        Following = thing;
        if (thing is not null)
        {
            thing.OnStartMove += TargetMoved;
            thing.OnStopMove += TargetStopped;
            thing.OnQuit += FollowingThingDisappeared;
        }
    }

    public void CeaseFollowing()
    {
        if (Following != null)
        {
            Following.OnStartMove -= TargetMoved;
            Following.OnStopMove -= TargetStopped;
            Following.OnQuit -= FollowingThingDisappeared;
            var previous = Following;
            Following = null;
            MudSharp.NPC.AI.NpcAgentRuntime.StoppedFollowing(this, previous);
        }
    }

    private void FollowingThingDisappeared(IPerceivable thing)
    {
        CeaseFollowing();
    }

    public string DisplayInGroup(IPerceiver voyeur, int indent = 0)
    {
        return new string(' ', indent) + HowSeen(voyeur);
    }

    public override bool ShouldFall()
    {
        if (RidingMount != null)
        {
            return false;
        }

        if (EffectHandler.AffectedBy<IImmwalkEffect>())
        {
            return false;
        }

        if (this.SuspendsPhysicalContact())
        {
            return false;
        }

        if (CombinedEffectsOfType<IPreventFallingEffect>().Any(x => x.Applies()) ||
            MudSharp.Combat.Moves.CombatForcedMovementUtilities.IsSupportedByGrapple(this))
        {
            return false;
        }

        if (ZeroGravityMovementHelper.IsZeroGravity(Location, RoomLayer, this))
        {
            return false;
        }

        if (IsSupportedRooftopsOnlyLayer(Location, this, RoomLayer))
        {
            return false;
        }

        if (!RoomLayer.IsHigherThan(RoomLayer.GroundLevel))
        {
            return false;
        }

        if (EffectsOfType<Dragging.DragTarget>().Any())
        {
            return false;
        }

        if (PositionState?.SafeFromFalling == true)
        {
            return false;
        }

        if (!State.IsAble())
        {
            return true;
        }

        return true;
    }

    public void ExecuteMove(IMovement movement, IMoveSpeed speedOverride = null)
    {
		if (movement?.Exit?.Destination is { } projectionDestination &&
			ProjectionSpatialPolicy.Error(this, new SpatialLocation(projectionDestination, RoomLayer), true) is { } projectionError)
		{ OutputHandler.Send(projectionError.ColourError()); movement.CancelForMoverOnly(this); return; }
        if (RidingMount is null && !EffectHandler.AffectedBy<IImmwalkEffect>())
        {
            var movingPosition = (TerrainImmersionHelper.ProfileFor(Location, RoomLayer) is not null ||
                                  TerrainImmersionHelper.ProfileFor(movement?.Exit?.Destination, RoomLayer) is not null)
                ? GetRequiredMovementPosition(movement?.Exit) ?? PositionState : PositionState;
            CurrentSpeeds.TryGetValue(movingPosition, out var selectedSpeed);
            var effectiveSpeed = ImmersionMovementSpeed(this, speedOverride ?? selectedSpeed,
                movingPosition, movement?.Exit?.Destination);
            if (effectiveSpeed is not null) CurrentSpeeds[movingPosition] = effectiveSpeed;
            SpendStamina(StaminaForMovement(movingPosition, effectiveSpeed, movement.StaminaMultiplier,
                movingPosition.IgnoreTerrainStaminaCostsForMovement));
        }

        movement?.Exit?.Origin?.Leave(this);
        RoomLayer originalLayer = RoomLayer;
        (RoomMovementTransition transition, RoomLayer targetLayer) = movement?.Exit?.MovementTransition(this) ??
                                        (RoomMovementTransition.NoViableTransition, RoomLayer.GroundLevel);
        ITerrain destinationTerrain = movement?.Exit?.Destination.Terrain(this);
        if (destinationTerrain?.TerrainLayers.Contains(targetLayer) == false)
        {
            if (destinationTerrain.TerrainLayers.LowestLayer().IsHigherThan(RoomLayer))
            {
                targetLayer = destinationTerrain.TerrainLayers.LowestLayer();
            }
            else
            {
                targetLayer = destinationTerrain.TerrainLayers.Where(x => x.IsLowerThan(RoomLayer)).HighestLayer();
            }
        }

        Moved(movement);
        movement?.Exit?.Destination?.Enter(this, movement.Exit, roomLayer: targetLayer);
        ZeroGravityMovementHelper.EnsureFloating(this);

        foreach (ICharacter rider in Riders)
        {
            movement?.Exit?.Origin?.Leave(rider);
            rider.RoomLayer = targetLayer;
            movement?.Exit?.Destination?.Enter(rider, movement.Exit, roomLayer: targetLayer);
            rider.Moved(movement);
            ZeroGravityMovementHelper.EnsureFloating(rider);
        }

        switch (transition)
        {
            case RoomMovementTransition.TreesToTrees:
                if (AffectedBy<Immwalk>())
                {
                    break;
                }
                ICheck check = Gameworld.GetCheck(CheckType.ClimbTreetoTreeCheck);
                IWeatherEvent weather = Location.CurrentWeather(this);
                Dictionary<Difficulty, CheckOutcome> result = check.CheckAgainstAllDifficulties(this, Difficulty.VeryEasy, null,
                    externalBonus:
                    (weather?.Precipitation.PrecipitationClimbingBonus() ?? 0.0) +
                    (weather?.Wind.WindClimbingBonus() ?? 0.0),
                    customParameters: [(CheckEvaluationContext.FlatBonusParameterName, ClimbingAidRules.Bonus(Body.HeldItems, Body.WornItems))]);
                if (result[Difficulty.VeryEasy].Outcome.IsFail())
                {
                    OutputHandler.Handle(new EmoteOutput(new Emote(Gameworld.GetStaticString("FallFromTreesWhenMovingRoomToRoom"), this, this)));
                    RemoveAllEffects<HideInvis>(fireRemovalAction: true);
                    FallToGround();
                    Body.Look(true);
                }
                break;
            case RoomMovementTransition.FlyOnly:
                if (!PositionState.SafeFromFalling && CanFly().Truth)
                {
                    MovePosition(PositionFlying.Instance, PositionModifier.None, null, null);
                    RemoveAllEffects<HideInvis>(fireRemovalAction: true);
                }

                break;
            case RoomMovementTransition.SwimOnly:
                if (PositionState != PositionSwimming.Instance && !EffectsOfType<IImmwalkEffect>().Any())
                {
                    SetPosition(PositionSwimming.Instance, PositionModifier.None, null, null);
                }

                break;
            case RoomMovementTransition.FallExit:
                if (ZeroGravityMovementHelper.IsZeroGravity(Location, RoomLayer, this))
                {
                    MovePosition(PositionFloatingInZeroGravity.Instance, PositionModifier.None, null, null);
                    break;
                }

                if (!PositionState.SafeFromFalling && CanFly().Truth)
                {
                    MovePosition(PositionFlying.Instance, PositionModifier.None, null, null);
                    RemoveAllEffects<HideInvis>(fireRemovalAction: true);
                }

                break;
            case RoomMovementTransition.SwimToLand:
				SetPosition(MostUprightLandMovementPosition() ?? PositionSprawled.Instance,
					PositionModifier.None, null, null);
                break;
        }

		foreach (ICharacter character in movement?.Exit?.Origin?.CharactersInImmediateVicinity(this)
		                                  .Where(x => x.Movement != movement) ??
                                  Enumerable.Empty<ICharacter>())
        {
            character.RemoveAllEffects(x => x.GetSubtype<ISawHiderEffect>()?.Hider == this);
        }

        InvalidatePositionTargets();
        EffectHandler.RemoveAllEffects(x => x.IsEffectType<ISawHiderEffect>());
        HideInvis hideEffect = EffectsOfType<HideInvis>().FirstOrDefault();
        hideEffect?.EffectiveHideSkill = Gameworld.GetCheck(CheckType.HideCheck)
                                                     .Check(this, Location.Terrain(this).HideDifficulty).TargetNumber;

        AcquireTarget();
        ForceAcquireTargetCheckForOpponents();
        Changed = true;
    }

    public Difficulty ArmourUseCheckDifficulty(ArmourUseDifficultyContext context)
    {
        Difficulty baseDifficulty = Difficulty.Automatic;
        switch (Encumbrance)
        {
            case EncumbranceLevel.LightlyEncumbered:
                baseDifficulty = Difficulty.ExtremelyEasy;
                break;
            case EncumbranceLevel.ModeratelyEncumbered:
                baseDifficulty = Difficulty.VeryEasy;
                break;
            case EncumbranceLevel.HeavilyEncumbered:
                baseDifficulty = Difficulty.Easy;
                break;
            case EncumbranceLevel.CriticallyEncumbered:
                baseDifficulty = Difficulty.Normal;
                break;
        }

        switch (context)
        {
            case ArmourUseDifficultyContext.Flying:
            case ArmourUseDifficultyContext.Climbing:
            case ArmourUseDifficultyContext.Swimming:
                baseDifficulty = baseDifficulty.StageUp(2);
                break;
            case ArmourUseDifficultyContext.AidedWalking:
                baseDifficulty = baseDifficulty.StageUp(1);
                break;
        }

        return baseDifficulty;
    }

    #endregion

    #region IHaveStamina Members

    public double MaximumStamina => Body.MaximumStamina;

    public double CurrentStamina
    {
        get => Body.CurrentStamina;
        set => Body.CurrentStamina = value;
    }

    public ExertionLevel CurrentExertion => Body.CurrentExertion;

    public ExertionLevel LongtermExertion => Body.LongtermExertion;

    public void StaminaTenSecondHeartbeat()
    {
        Body.StaminaTenSecondHeartbeat();
    }

    public void StaminaMinuteHeartbeat()
    {
        Body.StaminaMinuteHeartbeat();
    }

    public bool CanSpendStamina(double amount)
    {
        return Body.CanSpendStamina(amount);
    }

    public void GainStamina(double amount)
    {
        Body.GainStamina(amount);
    }

    public void SpendStamina(double amount)
    {
        Body.SpendStamina(amount);
    }

    public EncumbranceLevel Encumbrance => Body.Encumbrance;

    public double EncumbrancePercentage => Body.EncumbrancePercentage;

    public void SetExertion(ExertionLevel level)
    {
        Body.SetExertion(level);
    }

    public void SetExertionToMinimumLevel(ExertionLevel level)
    {
        Body.SetExertionToMinimumLevel(level);
    }

    public void InitialiseStamina()
    {
        Body.InitialiseStamina();
    }

    public event ExertionEvent OnExertionChanged
    {
        add => Body.OnExertionChanged += value;
        remove => Body.OnExertionChanged -= value;
    }

    #endregion

    private (bool Truth, string Error) CheckGeneralMovementRestrictions(string actionVerb)
    {
        if (!CharacterState.Able.HasFlag(State))
        {
            return (false, $"You cannot {actionVerb} because you are {State.Describe()}.");
        }

        if (IsEngagedInMelee)
        {
            return (false, $"You must first escape melee combat before you can {actionVerb}.");
        }

        if (Movement != null)
        {
            return (false, $"You must finish moving before you can {actionVerb}.");
        }

        List<IEffect> blockers = CombinedEffectsOfType<IEffect>().Where(x => x.IsBlockingEffect("move")).ToList();
        if (blockers.Any())
        {
            return (false,
                $"You must first stop {blockers.Select(x => x.BlockingDescription("move", this)).ListToString()} before you can {actionVerb}.");
        }

        List<string> itemBlockers = Body.AllItems.Where(x => x.PreventsMovement()).Select(x => x.WhyPreventsMovement(this))
                               .ToList();
        if (itemBlockers.Any())
        {
            return (false, $"You cannot {actionVerb} because {itemBlockers.ListToString()}.");
        }

        return (true, string.Empty);
    }

    #region IFly Members

    public TimeSpan FlyDelay => TimeSpan.FromSeconds(5); // TODO

    private (bool Truth, string Error) CanFlyInternal(bool allowAlreadyFlying, IFlightEffect ignoredEffect = null)
    {
		if (RoomPolicyRules.Restricts(Location, RoomRestrictions.Flight) && !EffectsOfType<IImmwalkEffect>().Any())
			return (false, "You cannot fly in this location.");
        if (!allowAlreadyFlying)
        {
            (bool truth, string error) = CheckGeneralMovementRestrictions("fly");
            if (!truth)
            {
                return (false, error);
            }
        }

        if (Location.IsUnderwaterLayer(RoomLayer))
        {
            return (false, "You cannot fly when you are underwater. That's called swimming.");
        }

        if (!allowAlreadyFlying && PositionState == PositionFlying.Instance)
        {
            return (false, "You are already flying.");
        }

        if (CombinedEffectsOfType<IFlightEffect>().Any(x => !ReferenceEquals(x, ignoredEffect) && x.Applies()))
        {
            return (true, string.Empty);
        }

        if (CombinedEffectsOfType<IImmwalkEffect>().Any())
        {
            return (true, string.Empty);
        }

        List<IBodypart> wings = Body.Bodyparts.Where(x => x is WingProto).ToList();
        int workingWings = wings.Where(x => Body.CanUseBodypart(x) == CanUseBodypartResult.CanUse)
                                .Select(x => Body.GetLimbFor(x)).Distinct().Count();
        if (Body.Prototype.MinimumWingsToFly <= workingWings)
        {
            return (true, string.Empty);
        }

        // TODO - more ways people could fly

        if (wings.Any())
        {
            return (false, $"You need {Body.Prototype.MinimumWingsToFly} working wings to fly.");
        }


        return (false, "You weren't made to fly.");
    }

    public (bool Truth, string Error) CanFly()
    {
        return CanFlyInternal(false);
    }

    public (bool Truth, string Error) CanContinueFlying(IFlightEffect ignoredEffect = null)
    {
        return CanFlyInternal(true, ignoredEffect);
    }

    public void Fly(IEmote actionEmote = null)
    {
        if (RidingMount is not null && RidingMount.IsPrimaryRider(this))
        {
            RidingMount.RiderFly(this, actionEmote);
            return;
        }

        (bool truth, string error) = CanFly();
        if (!truth)
        {
            OutputHandler.Send(error);
            return;
        }

        MovePosition(PositionFlying.Instance, PositionModifier.None, null, actionEmote, null);
        if (!AffectedBy<Immwalk>())
        {
            AddEffect(new BlockLayerChange(this), FlyDelay);
        }

        RemoveAllEffects<HideInvis>(fireRemovalAction: true);
    }

    public (bool Truth, string Error) CanLand()
    {
        if (PositionState != PositionFlying.Instance)
        {
            return (false, "You are not flying.");
        }

        (bool truth, string error) = CheckGeneralMovementRestrictions("land");
        if (!truth)
        {
            return (false, error);
        }

        return (true, string.Empty);
    }

    public void Land(IEmote actionEmote = null)
    {
        var mount = RidingMount;
        if (mount is not null && mount.IsPrimaryRider(this))
        {
            var landing = mount.CanLand();
            if (!landing.Truth)
            {
                OutputHandler.Send(landing.Error);
                return;
            }

            mount.RiderMovePosition(Location.IsSwimmingLayer(RoomLayer) || TerrainImmersionHelper.RequiresSwimming(mount, posture: PositionStanding.Instance) ? PositionSwimming.Instance : PositionStanding.Instance,
                    PositionModifier.None, null, this, actionEmote, null);
            return;
        }

        (bool truth, string error) = CanLand();
        if (!truth)
        {
            OutputHandler.Send(error);
            return;
        }

        if (Location.IsSwimmingLayer(RoomLayer) || TerrainImmersionHelper.RequiresSwimming(this, posture: PositionStanding.Instance))
        {
            MovePosition(PositionSwimming.Instance, PositionModifier.None, null, actionEmote, null);
            return;
        }

        MovePosition(PositionStanding.Instance, PositionModifier.None, null, actionEmote, null);
        if (!AffectedBy<Immwalk>())
        {
            AddEffect(new BlockLayerChange(this), FlyDelay);
        }
    }

    public double FlyStaminaMultiplier()
    {
        double multiplier = 1.0;
        ICheck check = Gameworld.GetCheck(CheckType.FlyCheck);
        Difficulty difficulty;
        switch (Encumbrance)
        {
            case EncumbranceLevel.LightlyEncumbered:
                difficulty = Difficulty.ExtremelyEasy;
                break;
            case EncumbranceLevel.ModeratelyEncumbered:
                difficulty = Difficulty.VeryEasy;
                break;
            case EncumbranceLevel.HeavilyEncumbered:
                difficulty = Difficulty.Easy;
                break;
            case EncumbranceLevel.CriticallyEncumbered:
                difficulty = Difficulty.Normal;
                break;
            default:
                difficulty = Difficulty.Trivial;
                break;
        }

        switch (Location.CurrentWeather(this)?.Wind ?? WindLevel.None)
        {
            case WindLevel.Still:
            case WindLevel.OccasionalBreeze:
                difficulty = difficulty.StageUp(1);
                break;
            case WindLevel.Breeze:
            case WindLevel.Wind:
                difficulty = difficulty.StageUp(2);
                break;
            case WindLevel.StrongWind:
                difficulty = difficulty.StageUp(3);
                break;
            case WindLevel.GaleWind:
                difficulty = difficulty.StageUp(4);
                break;
            case WindLevel.HurricaneWind:
                difficulty = difficulty.StageUp(5);
                break;
            case WindLevel.MaelstromWind:
                difficulty = difficulty.StageUp(6);
                break;
        }

        CheckOutcome outcome = check.Check(this, difficulty);
        if (outcome.TargetNumber <= 0)
        {
            return 1000;
        }

        multiplier /= (outcome.TargetNumber / 100.0);
        return multiplier;
    }

    public double FlyStaminaCost()
    {
        return
            FlyStaminaMultiplier() *
            MovementStaminaMultiplierFor(PositionFlying.Instance) *
            Gameworld.GetStaticDouble("FlyStaminaCost") *
            (
                EffectsOfType<Dragging>().Any()
                ? 1.0 + ((IHaveWeight)EffectsOfType<Dragging>().First().Target).Weight / Weight
                : 1.0
            );
    }

    public double FlyStaminaCostPerTick()
    {
        return FlyStaminaMultiplier() *
               MovementStaminaMultiplierFor(PositionFlying.Instance) *
               Gameworld.GetStaticDouble("FlyStaminaCostPerTick") *
               (
                   EffectsOfType<Dragging>().Any()
                   ? 1.0 + ((IHaveWeight)EffectsOfType<Dragging>().First().Target).Weight / Weight
                   : 1.0
               );
    }

    public void CheckCanFly(IFlightEffect ignoredEffect = null)
    {
        if (PositionState != PositionFlying.Instance)
        {
            return;
        }

        if (!CanContinueFlying(ignoredEffect).Truth)
        {
            OutputHandler.Handle(new EmoteOutput(new Emote("@ can no longer fly!", this),
                flags: OutputFlags.SuppressObscured));
            SetPosition(PositionSprawled.Instance, PositionModifier.None, null, null);
            if (ShouldFall())
            {
                FallToGround();
            }
            return;
        }
    }

    public void DoFlyHeartbeat()
    {
        if (CombinedEffectsOfType<IImmwalkEffect>().Any())
        {
            return;
        }

        if (PositionState != PositionFlying.Instance)
        {
            return;
        }

        double staminaCost = FlyStaminaCostPerTick();

        if (CanSpendStamina(staminaCost))
        {
            SpendStamina(staminaCost);
            OutputHandler.Send("", false);
            return;
        }

        SpendStamina(staminaCost);
        OutputHandler.Handle(new EmoteOutput(new Emote("Exhausted, @ can fly no more.", this, this)));
        SetPosition(PositionSprawled.Instance, PositionModifier.None, null, null);
        if (ShouldFall())
        {
            FallToGround();
        }
    }

    (bool Truth, string Error) IFly.CanAscend()
    {
        (bool truth, string error) = CheckGeneralMovementRestrictions("ascend");
        if (!truth)
        {
            return (false, error);
        }

        ITerrain terrain = Location.Terrain(this);
        if (terrain.TerrainLayers.HighestLayer() == RoomLayer)
        {
            if (!Location.ExitsFor(this).Any(x => x.OutboundDirection == CardinalDirection.Up))
            {
                return (false, "There is nowhere higher to ascend; you're as high as you can go.");
            }

            return (true, string.Empty);
        }

        Dragging dragging = CombinedEffectsOfType<Dragging>().FirstOrDefault();
        if (dragging != null &&
            MaximumDragWeight * (dragging?.Draggers.First(x => x.Character == this).Aid?.EffortMultiplier ?? 1.0) -
            Body.ExternalItems.Sum(x => x.Weight) - ((IHaveWeight)dragging.Target).Weight < 0.0)
        {
            return (false, $"You aren't strong enough to lift {dragging.Target.HowSeen(this)} with you.");
        }

        if (!CanSpendStamina(FlyStaminaCost()))
        {
            return (false,
                Gameworld.GetStaticBool("ShowStaminaCostInExhaustedMessage")
                    ? $"You are too exhausted to ascend ({FlyStaminaCost().ToString("N2", this).ColourValue()} stamina required)."
                    : "You are too exhausted to ascend.");
        }

        return (true, string.Empty);
    }

    (bool Truth, string Error) IFly.CanDive()
    {
        (bool truth, string error) = CheckGeneralMovementRestrictions("dive");
        if (!truth)
        {
            return (false, error);
        }

        ITerrain terrain = Location.Terrain(this);
        if (terrain.TerrainLayers.LowestLayer() == RoomLayer)
        {
            if (!Location.ExitsFor(this).Any(x => x.OutboundDirection == CardinalDirection.Down))
            {
                return (false, "There is nowhere lower to dive; you've reached the bottom.");
            }

            return (true, string.Empty);
        }

        if (Location.IsSwimmingLayer(RoomLayer))
        {
            return (false,
                "You would descend into the water if you dive any lower; you must land if you want to do so.");
        }

        return (true, string.Empty);
    }

    void IFly.Ascend(IEmote actionEmote)
    {
        if (RidingMount is not null && RidingMount.IsPrimaryRider(this))
        {
            RidingMount.RiderAscend(this, actionEmote);
            return;
        }

        ConvertGrapplesToDrags();
        (bool can, string error) = ((IFly)this).CanAscend();
        if (!can)
        {
            OutputHandler.Send(error);
            return;
        }

        ITerrain terrain = Location.Terrain(this);
        if (terrain.TerrainLayers.HighestLayer() == RoomLayer)
        {
            Move(CardinalDirection.Up, actionEmote, true);
            return;
        }

        SpendStamina(FlyStaminaCost());
        List<RoomLayer> higherLayers = terrain.TerrainLayers.Where(x => x.IsHigherThan(RoomLayer)).ToList();
        RoomLayer desired = higherLayers.LowestLayer();
        Emote emote = new(Gameworld.GetStaticString("AscendFlyEmote"), this, this);
        bool breaching = RoomLayer.In(RoomLayer.InTrees, RoomLayer.HighInTrees) &&
                        desired.In(RoomLayer.InAir, RoomLayer.HighInAir);
        if (breaching)
        {
            emote = new Emote(Gameworld.GetStaticString("AscendFlyEmoteLeaveTrees"), this, this);
        }
        else if (RoomLayer.In(RoomLayer.GroundLevel, RoomLayer.OnRooftops) &&
                 desired.In(RoomLayer.InTrees, RoomLayer.HighInTrees))
        {
            emote = new Emote(Gameworld.GetStaticString("AscendFlyEmoteEnterTrees"), this, this);
        }

        Emote targetEmote =
            new(
                Gameworld.GetStaticString(breaching
                    ? "AscendFlyEmoteTargetLocationLeaveTrees"
                    : "AscendFlyEmoteTargetLocation"), this, this);
        OutputHandler.Handle(new EmoteOutput(emote, flags: OutputFlags.SuppressObscured));
        RoomLayer = desired;
        if (EffectsOfType<Dragging>().FirstOrDefault()?.Target is IPerceiver dragTarget)
        {
            dragTarget.RoomLayer = RoomLayer;
            (dragTarget as ICharacter)?.Body.Look(true);
        }


        foreach (ICharacter rider in Riders)
        {
            rider.RoomLayer = RoomLayer;
            rider.Body.Look(true);
        }

        OutputHandler.Handle(new EmoteOutput(targetEmote,
            flags: OutputFlags.SuppressObscured | OutputFlags.SuppressSource));
        if (!AffectedBy<Immwalk>())
        {
            AddEffect(new BlockLayerChange(this), FlyDelay);
        }

        Body.Look(true);
    }

    void IFly.Dive(IEmote actionEmote)
    {
        if (RidingMount is not null && RidingMount.IsPrimaryRider(this))
        {
            RidingMount.RiderDive(this, actionEmote);
            return;
        }

        ConvertGrapplesToDrags();
        (bool can, string error) = ((IFly)this).CanDive();
        if (!can)
        {
            OutputHandler.Send(error);
            return;
        }

        ITerrain terrain = Location.Terrain(this);
        if (terrain.TerrainLayers.LowestLayer() == RoomLayer)
        {
            Move(CardinalDirection.Down, actionEmote, true);
            return;
        }

        List<RoomLayer> lowerLayers = terrain.TerrainLayers.Where(x => x.IsLowerThan(RoomLayer)).ToList();
        RoomLayer desired = lowerLayers.HighestLayer();
        Emote emote = new(Gameworld.GetStaticString("DiveFlyEmote"), this, this);
        bool leavingTrees = RoomLayer.In(RoomLayer.InTrees, RoomLayer.HighInTrees) &&
                           desired.In(RoomLayer.GroundLevel, RoomLayer.OnRooftops);
        bool enteringTrees = RoomLayer.In(RoomLayer.InAir, RoomLayer.HighInAir) &&
                            desired.In(RoomLayer.InTrees, RoomLayer.HighInTrees);
        if (leavingTrees)
        {
            emote = new Emote(Gameworld.GetStaticString("DiveFlyEmoteLeaveTrees"), this, this);
        }
        else if (enteringTrees)
        {
            emote = new Emote(Gameworld.GetStaticString("DiveFlyEmoteEnterTrees"), this, this);
        }

        Emote targetEmote =
            new(
                Gameworld.GetStaticString(leavingTrees ? "DiveFlyEmoteTargetLocationLeaveTrees" :
                    enteringTrees ? "DiveFlyEmoteTargetLocationEnterTrees" : "DiveFlyEmoteTargetLocation"), this, this);
        OutputHandler.Handle(new EmoteOutput(emote, flags: OutputFlags.SuppressObscured));
        RoomLayer = desired;
        if (EffectsOfType<Dragging>().FirstOrDefault()?.Target is IPerceiver dragTarget)
        {
            dragTarget.RoomLayer = RoomLayer;
            (dragTarget as ICharacter)?.Body.Look(true);
        }

        OutputHandler.Handle(new EmoteOutput(targetEmote,
            flags: OutputFlags.SuppressObscured | OutputFlags.SuppressSource));
        if (!AffectedBy<Immwalk>())
        {
            AddEffect(new BlockLayerChange(this), FlyDelay);
        }

        Body.Look(true);
    }

    #endregion

    #region ISwim Members

    public TimeSpan DiveDelay => TimeSpan.FromSeconds(10);
    public double SwimSpeedMultiplier => 1.0; // TODO - based on skill

    public (bool Truth, TimeSpan Delay) DoSurfaceCheck()
    {
        double staminaCost = Gameworld.GetStaticDouble("SwimSurfaceStamina") * MovementStaminaMultiplierFor(PositionSwimming.Instance);
        ICheck check = Gameworld.GetCheck(CheckType.SwimmingCheck);
        ITerrain terrain = Location.Terrain(this);
        double inventoryBuoyancy = Body.AllItems.Sum(x => x.Buoyancy(terrain.WaterFluid.Density));
        Difficulty difficulty =
            Difficulty.ExtremelyEasy.StageDown((int)(inventoryBuoyancy /
                                                     Gameworld.GetStaticDouble("FloatBuoyancyPerDifficulty")));
        CheckOutcome outcome = check.Check(this, difficulty);
        switch (outcome.Outcome)
        {
            case Outcome.MajorFail:
                staminaCost *= 4;
                break;
            case Outcome.Fail:
                staminaCost *= 2.5;
                break;
            case Outcome.MinorFail:
                staminaCost *= 1.75;
                break;
            case Outcome.MinorPass:
                break;
            case Outcome.Pass:
                staminaCost *= 0.8;
                break;
            case Outcome.MajorPass:
                staminaCost *= 0.6;
                break;
        }

        if (outcome.IsAbjectFailure)
        {
            SpendStamina(staminaCost);
            OutputHandler.Handle(new EmoteOutput(
                new Emote("@ thrash|thrashes about, trying in vain to ascend towards the surface.", this, this)));
            return (false, TimeSpan.FromSeconds(5));
        }

        if (CanSpendStamina(staminaCost))
        {
            SpendStamina(staminaCost);
            return (true, TimeSpan.FromSeconds(5));
        }

        SpendStamina(staminaCost);
        OutputHandler.Handle(new EmoteOutput(
            new Emote("Exhausted, @ try|tries to swim towards the surface but can't make it.", this, this)));
        return (false, TimeSpan.FromSeconds(5));
    }

    private void DoShallowSurfaceSwimHeartbeat(ITerrain terrain)
    {
        if (PositionState != PositionSwimming.Instance ||
            CombinedEffectsOfType<IImmwalkEffect>().Any() || RidingMount is not null ||
            TerrainImmersionHelper.IsSupportedByVehicle(this, out _))
        {
            return;
        }

        if (!CharacterState.Able.HasFlag(State))
        {
            SetPosition(PositionSprawled.Instance, PositionModifier.None, null, null);
            return;
        }

        var inventoryBuoyancy = Body.AllItems.Sum(x => x.Buoyancy(terrain.WaterFluid.Density));
        var difficulty = Difficulty.ExtremelyEasy.StageDown((int)(inventoryBuoyancy /
            Gameworld.GetStaticDouble("FloatBuoyancyPerDifficulty")));
        var outcome = Gameworld.GetCheck(CheckType.SwimStayAfloatCheck).Check(this, difficulty);
        var staminaCost = Gameworld.GetStaticDouble("SwimStayAfloatStamina") * MovementStaminaMultiplierFor(PositionSwimming.Instance) * (outcome.Outcome switch
        {
            Outcome.MajorFail => 4.0,
            Outcome.Fail => 2.5,
            Outcome.MinorFail => 1.75,
            Outcome.Pass => 0.8,
            Outcome.MajorPass => 0.6,
            _ => 1.0
        });
        var canRemainAfloat = !outcome.IsAbjectFailure && CanSpendStamina(staminaCost);
        SpendStamina(staminaCost);
        if (canRemainAfloat) return;

        OutputHandler.Handle(new EmoteOutput(new Emote(
            "@ sink|sinks onto the bottom, unable to remain afloat.", this, this)));
        // GroundLevel is also the bed: loss of flotation changes placement/posture,
        // never the room layer, so contact and breathing now resolve at the bottom.
        SetPosition(PositionSprawled.Instance, PositionModifier.None, null, null);
    }

    public void DoSwimHeartbeat()
    {
        ITerrain terrain = Location.Terrain(this);
        if (TerrainImmersionHelper.ProfileFor(Location, RoomLayer) is { Medium: TerrainMedium.Liquid })
        {
            DoShallowSurfaceSwimHeartbeat(Location.Terrain(null));
            return;
        }

        if (!Location.IsSwimmingLayer(RoomLayer))
        {
            return;
        }

        if (!terrain.TerrainLayers.Any(x => x.IsLowerThan(RoomLayer)))
        {
            return;
        }

        if (CombinedEffectsOfType<IImmwalkEffect>().Any())
        {
            return;
        }

        if (!CharacterState.Able.HasFlag(State))
        {
            PositionState = PositionSprawled.Instance;
        }

        IPerceiver dragTarget = EffectsOfType<Dragging>().FirstOrDefault()?.Target as IPerceiver;
        if (PositionState != PositionSwimming.Instance)
        {
            if (terrain.TerrainLayers.Any(x => x.IsLowerThan(RoomLayer)))
            {
                string emoteInsert = RoomLayer == RoomLayer.GroundLevel ? "below the surface" : "deeper underwater";
                OutputHandler.Handle(
                    new EmoteOutput(new Emote($"@ sink|sinks {emoteInsert}, not even attempting to swim.", this,
                        this)));
                RoomLayer = terrain.TerrainLayers.Where(x => x.IsLowerThan(RoomLayer)).FirstMax(x => x.LayerHeight());
                if (dragTarget != null)
                {
                    dragTarget.RoomLayer = RoomLayer;
                    (dragTarget as ICharacter)?.Body.Look(true);
                }

                OutputHandler.Handle(new EmoteOutput(
                    new Emote($"@ sink|sinks {emoteInsert} from above, not even attempting to swim.", this, this),
                    flags: OutputFlags.SuppressSource));
                Body.Look(true);
            }

            return;
        }

        if (Location.IsUnderwaterLayer(RoomLayer))
        {
            return;
        }

        double staminaCost = Gameworld.GetStaticDouble("SwimStayAfloatStamina") * MovementStaminaMultiplierFor(PositionSwimming.Instance);
        ICheck check = Gameworld.GetCheck(CheckType.SwimStayAfloatCheck);
        double inventoryBuoyancy = Body.AllItems.Sum(x => x.Buoyancy(terrain.WaterFluid.Density));
        Difficulty difficulty =
            Difficulty.ExtremelyEasy.StageDown((int)(inventoryBuoyancy /
                                                     Gameworld.GetStaticDouble("FloatBuoyancyPerDifficulty")));
        // TODO - weather condition affecting this check
        CheckOutcome outcome = check.Check(this, difficulty);
        switch (outcome.Outcome)
        {
            case Outcome.MajorFail:
                staminaCost *= 4;
                break;
            case Outcome.Fail:
                staminaCost *= 2.5;
                break;
            case Outcome.MinorFail:
                staminaCost *= 1.75;
                break;
            case Outcome.MinorPass:
                break;
            case Outcome.Pass:
                staminaCost *= 0.8;
                break;
            case Outcome.MajorPass:
                staminaCost *= 0.6;
                break;
        }

        if (outcome.IsAbjectFailure)
        {
            SpendStamina(staminaCost);
            OutputHandler.Handle(new EmoteOutput(new Emote("@ sink|sinks below the surface, clearly unable to swim.",
                this, this)));
            RoomLayer = terrain.TerrainLayers.Where(x => x.IsLowerThan(RoomLayer)).HighestLayer();
            if (dragTarget != null)
            {
                dragTarget.RoomLayer = RoomLayer;
                (dragTarget as ICharacter)?.Body.Look(true);
            }

            OutputHandler.Handle(new EmoteOutput(
                new Emote("@ sink|sinks below the surface from above, clearly unable to swim.", this, this),
                flags: OutputFlags.SuppressSource));
            Body.Look(true);
            return;
        }

        if (difficulty > Difficulty.Normal)
        {
            OutputHandler.Send(
                "You are having a hard time keeping your head above the water due to the weight of your inventory.");
        }

        if (CanSpendStamina(staminaCost))
        {
            SpendStamina(staminaCost);
            OutputHandler.Send("", false);
            return;
        }

        SpendStamina(staminaCost);
        OutputHandler.Handle(new EmoteOutput(new Emote("Exhausted, @ sink|sinks below the surface.", this, this)));
        RoomLayer = terrain.TerrainLayers.Where(x => x.IsLowerThan(RoomLayer)).HighestLayer();
        if (dragTarget != null)
        {
            dragTarget.RoomLayer = RoomLayer;
            (dragTarget as ICharacter)?.Body.Look(true);
        }

        OutputHandler.Handle(new EmoteOutput(
            new Emote("Exhausted, @ sink|sinks below the surface from above.", this, this),
            flags: OutputFlags.SuppressSource));
        Body.Look(true);
    }

    public double SwimStaminaCost()
    {
        return Gameworld.GetStaticDouble("SwimStaminaCost") *
               MovementStaminaMultiplierFor(PositionSwimming.Instance) *
               (EffectsOfType<Dragging>().Any()
                   ? 1.0 + ((IHaveWeight)EffectsOfType<Dragging>().First().Target).Weight / Weight
                   : 1.0);
        ;
    }

    (bool Truth, string Error) ISwim.CanAscend()
    {
        if (!CharacterState.Able.HasFlag(State))
        {
            return (false, $"You cannot ascend because you are {State.Describe()}.");
        }

        if (IsEngagedInMelee)
        {
            return (false, "You must first escape melee combat before you can ascend.");
        }

        if (Movement != null)
        {
            return (false, "You must finish moving before you can ascend.");
        }

        ITerrain terrain = Location.Terrain(this);
        List<RoomLayer> higherLayers = terrain.TerrainLayers.Where(x => x.IsHigherThan(RoomLayer)).ToList();
        RoomLayer desired = higherLayers.LowestLayer();
        if (!Location.IsUnderwaterLayer(RoomLayer))
        {
            return (false, "You are already at the surface, there is nowhere further to rise.");
        }

        if (!higherLayers.Any())
        {
            if (!Location.ExitsFor(this).Any(x => x.OutboundDirection == CardinalDirection.Up))
            {
                return (false, "There is nowhere higher to ascend; you've reached the top.");
            }

            return (true, string.Empty);
        }

        Dragging dragging = CombinedEffectsOfType<Dragging>().FirstOrDefault();
        if (dragging != null &&
            (MaximumDragWeight * dragging?.Draggers.First(x => x.Character == this).Aid?.EffortMultiplier ?? 1.0) -
            Body.ExternalItems.Sum(x => x.Weight) - ((IHaveWeight)dragging.Target).Weight < 0.0)
        {
            return (false, $"You aren't strong enough to lift {dragging.Target.HowSeen(this)} with you.");
        }

        if (!CanSpendStamina(SwimStaminaCost()))
        {
            return (false,
                Gameworld.GetStaticBool("ShowStaminaCostInExhaustedMessage")
                    ? $"You are too exhausted to ascend ({SwimStaminaCost().ToString("N2", this).ColourValue()} stamina required)."
                    : "You are too exhausted to ascend.");
        }

        List<IEffect> blockers = CombinedEffectsOfType<IEffect>()
                       .Where(x => x.IsBlockingEffect("general") || x.IsBlockingEffect("move")).ToList();
        if (blockers.Any())
        {
            return (false,
                $"You must first stop {blockers.Select(x => x.IsBlockingEffect("general") ? x.BlockingDescription("general", this) : x.BlockingDescription("move", this)).ListToString()} before you can ascend.");
        }

        return (true, string.Empty);
    }

    (bool Truth, string Error) ISwim.CanDive()
    {
        if (!CharacterState.Able.HasFlag(State))
        {
            return (false, $"You cannot dive because you are {State.Describe()}.");
        }

        if (IsEngagedInMelee)
        {
            return (false, "You must first escape melee combat before you can dive.");
        }

        if (Movement != null)
        {
            return (false, "You must finish moving before you can dive.");
        }

        ITerrain terrain = Location.Terrain(this);
        if (RoomLayer == terrain.TerrainLayers.LowestLayer())
        {
            if (!Location.ExitsFor(this).Any(x => x.OutboundDirection == CardinalDirection.Down))
            {
                return (false, "There is nowhere lower to dive; you've reached the bottom.");
            }

            return (true, string.Empty);
        }

        if (!CanSpendStamina(SwimStaminaCost()))
        {
            return (false,
                Gameworld.GetStaticBool("ShowStaminaCostInExhaustedMessage")
                    ? $"You are too exhausted to dive ({SwimStaminaCost().ToString("N2", this).ColourValue()} stamina required)."
                    : "You are too exhausted to dive.");
        }

        List<IEffect> blockers = CombinedEffectsOfType<IEffect>()
                       .Where(x => x.IsBlockingEffect("general") || x.IsBlockingEffect("move")).ToList();
        if (blockers.Any())
        {
            return (false,
                $"You must first stop {blockers.Select(x => x.IsBlockingEffect("general") ? x.BlockingDescription("general", this) : x.BlockingDescription("move", this)).ListToString()} before you can dive.");
        }

        return (true, string.Empty);
    }

    void ISwim.Ascend(IEmote actionEmote)
    {
        if (RidingMount is not null && RidingMount.IsPrimaryRider(this))
        {
            RidingMount.RiderAscend(this, actionEmote);
            return;
        }

        ConvertGrapplesToDrags();
        (bool can, string error) = ((ISwim)this).CanAscend();
        if (!can)
        {
            OutputHandler.Send(error);
            return;
        }

        ITerrain terrain = Location.Terrain(this);
        if (terrain.TerrainLayers.HighestLayer() == RoomLayer)
        {
            Move(CardinalDirection.Up, actionEmote, true);
            return;
        }

        (bool truth, TimeSpan delay) = DoSurfaceCheck();
        if (!AffectedBy<Immwalk>())
        {
            AddEffect(new BlockLayerChange(this), delay);
        }

        if (!truth)
        {
            return;
        }

        List<RoomLayer> higherLayers = terrain.TerrainLayers.Where(x => x.IsHigherThan(RoomLayer)).ToList();
        RoomLayer desired = higherLayers.LowestLayer();
        Emote emote = new(Gameworld.GetStaticString("AscendEmote"), this, this);
        bool breaching = !Location.IsUnderwaterLayer(desired);
        if (breaching)
        {
            emote = new Emote(Gameworld.GetStaticString("AscendEmoteFromUnderwater"), this, this);
        }

        Emote targetEmote =
            new(
                Gameworld.GetStaticString(breaching
                    ? "AscendEmoteTargetLocationOutOfWater"
                    : "AscendEmoteTargetLocation"), this, this);
        OutputHandler.Handle(new EmoteOutput(emote, flags: OutputFlags.SuppressObscured));
        RoomLayer = desired;
        if (EffectsOfType<Dragging>().FirstOrDefault()?.Target is IPerceiver dragTarget)
        {
            dragTarget.RoomLayer = RoomLayer;
            (dragTarget as ICharacter)?.Body.Look(true);
        }

        OutputHandler.Handle(new EmoteOutput(targetEmote,
            flags: OutputFlags.SuppressObscured | OutputFlags.SuppressSource));
        Body.Look(true);
    }

    void ISwim.Dive(IEmote actionEmote)
    {
        if (RidingMount is not null && RidingMount.IsPrimaryRider(this))
        {
            RidingMount.RiderDive(this, actionEmote);
            return;
        }

        ConvertGrapplesToDrags();
        (bool truth, string error) = ((ISwim)this).CanDive();
        if (!truth)
        {
            OutputHandler.Send(error);
            return;
        }

        ITerrain terrain = Location.Terrain(this);
        if (terrain.TerrainLayers.LowestLayer() == RoomLayer)
        {
            Move(CardinalDirection.Down, actionEmote, true);
            return;
        }

        RoomLayer desired = terrain.TerrainLayers.Where(x => x.IsLowerThan(RoomLayer)).HighestLayer();

        bool alreadyUnderwater = Location.IsUnderwaterLayer(RoomLayer);
        Emote emote = alreadyUnderwater
            ? new Emote(Gameworld.GetStaticString("DiveEmoteAlreadyUnderwater"), this, this)
            : new Emote(Gameworld.GetStaticString("DiveEmote"), this, this);
        ;

        Emote targetEmote =
            new(
                Gameworld.GetStaticString(alreadyUnderwater
                    ? "DiveEmoteTargetLocationAlreadyUnderwater"
                    : "DiveEmoteTargetLocation"), this, this);
        OutputHandler.Handle(new EmoteOutput(emote, flags: OutputFlags.SuppressObscured));
        RoomLayer = desired;
        if (EffectsOfType<Dragging>().FirstOrDefault()?.Target is IPerceiver dragTarget)
        {
            dragTarget.RoomLayer = RoomLayer;
            (dragTarget as ICharacter)?.Body.Look(true);
        }

        OutputHandler.Handle(new EmoteOutput(targetEmote,
            flags: OutputFlags.SuppressObscured | OutputFlags.SuppressSource));
        if (!AffectedBy<Immwalk>())
        {
            AddEffect(new BlockLayerChange(this), DiveDelay);
        }

        Body.Look(true);
    }

    #endregion

    #region IClimb Members

    public TimeSpan ClimbDelay => TimeSpan.FromSeconds(10); // TODO

    public bool DoClimbMovementCheck(Difficulty difficulty)
    {
        if (AffectedBy<Immwalk>())
        {
            return true;
        }

        double staminaCost = Gameworld.GetStaticDouble("ClimbingTickStaminaUsage") * MovementStaminaMultiplierFor(PositionClimbing.Instance) * (EffectsOfType<Dragging>().Any()
            ? 1.0 + ((IHaveWeight)EffectsOfType<Dragging>().First().Target).Weight / Weight
            : 1.0);
        if (!CanSpendStamina(staminaCost))
        {
            if (Gameworld.GetStaticBool("ShowStaminaCostInExhaustedMessage"))
            {
                OutputHandler.Send(
                    $"You are too exhausted to continue climbing; instead you simply cling on ({staminaCost.ToString("N2", this).ColourValue()} stamina required).");
            }
            else
            {
                OutputHandler.Send("You are too exhausted to continue climbing; instead you simply cling on.");
            }

            return false;
        }

        SpendStamina(staminaCost);
        ICheck check = Gameworld.GetCheck(CheckType.ClimbCheck);
        IWeatherEvent weather = Location.CurrentWeather(this);
        Dictionary<Difficulty, CheckOutcome> allResults = check.CheckAgainstAllDifficulties(this, difficulty, null,
            externalBonus: (weather?.Precipitation.PrecipitationClimbingBonus() ?? 0.0) +
                           (weather?.Wind.WindClimbingBonus() ?? 0.0),
                    customParameters: [(CheckEvaluationContext.FlatBonusParameterName, ClimbingAidRules.Bonus(Body.HeldItems, Body.WornItems))]);
        CheckOutcome result = allResults[difficulty];

        if (result.Outcome.IsPass())
        {
            return true;
        }

        if (result == Outcome.MajorFail && difficulty > Difficulty.VeryEasy)
        {
            Difficulty compare = difficulty.StageDown(3);
            CheckOutcome compareOutcome = allResults[compare];
            if (compareOutcome == Outcome.MajorFail || difficulty == Difficulty.Impossible)
            {
                OutputHandler.Handle(new EmoteOutput(new Emote("@ lose|loses &0's grip and fall|falls!", this, this),
                    style: OutputStyle.NoNewLine, flags: OutputFlags.SuppressObscured));
                FallToGround();
                Body.Look(true);
                return false;
            }
        }

        OutputHandler.Handle(new EmoteOutput(
            new Emote("@ do|does not make any climbing progress, but manage|manages to keep hold.", this),
            flags: OutputFlags.SuppressObscured));
        return false;
    }

    public (bool Truth, string Error) CanClimbUp()
    {
		if (RoomPolicyRules.Restricts(Location, RoomRestrictions.Climbing) && !EffectsOfType<IImmwalkEffect>().Any())
			return (false, "There is no way to climb here.");
        (bool truth, string error) = CheckGeneralMovementRestrictions("climb");
        if (!truth)
        {
            return (false, error);
        }

        if (Location.IsUnderwaterLayer(RoomLayer))
        {
            return (false, "You cannot climb when you are underwater. That's called swimming.");
        }

        if (!this.HasClimbingAbility())
        {
            return (false, "Your kind are not built for climbing.");
        }

        ITerrain terrain = Location.Terrain(this);
        List<RoomLayer> higherLayers = terrain.TerrainLayers.Where(x => x.IsHigherThan(RoomLayer)).ToList();
        IRoomExit climbExit = Location.ExitsFor(this)
                                .FirstOrDefault(x => x.OutboundDirection == CardinalDirection.Up && x.IsClimbExit);
        if (!higherLayers.Any())
        {
            if (climbExit != null)
            {
                return (true, string.Empty);
            }

            return (false, "You are already as high as you can climb.");
        }

        if (climbExit == null &&
            !higherLayers.Any(x => x.In(RoomLayer.HighInTrees, RoomLayer.InTrees, RoomLayer.OnRooftops)))
        {
            return (false, "There is nowhere for you to climb here. You would need to fly to ascend any higher.");
        }

        Dragging dragging = CombinedEffectsOfType<Dragging>().FirstOrDefault();
        if (dragging != null &&
            (MaximumDragWeight * dragging?.Draggers.First(x => x.Character == this).Aid?.EffortMultiplier ?? 1.0) -
            Body.ExternalItems.Sum(x => x.Weight) - ((IHaveWeight)dragging.Target).Weight < 0.0)
        {
            return (false, $"You aren't strong enough to lift {dragging.Target.HowSeen(this)} with you.");
        }

        return (true, string.Empty);
    }

    public (bool Truth, string Error) CanClimbDown()
    {
		if (RoomPolicyRules.Restricts(Location, RoomRestrictions.Climbing) && !EffectsOfType<IImmwalkEffect>().Any())
			return (false, "There is no way to climb here.");
        (bool truth, string error) = CheckGeneralMovementRestrictions("climb");
        if (!truth)
        {
            return (false, error);
        }

        if (Location.IsUnderwaterLayer(RoomLayer))
        {
            return (false, "You cannot climb when you are underwater. That's called swimming.");
        }

        if (!this.HasClimbingAbility())
        {
            return (false, "Your kind are not built for climbing.");
        }

        ITerrain terrain = Location.Terrain(this);
        List<RoomLayer> lowerLayers = terrain.TerrainLayers
                                 .Where(x => x.IsLowerThan(RoomLayer) && !x.IsLowerThan(RoomLayer.GroundLevel))
                                 .ToList();
        IRoomExit climbExit = Location.ExitsFor(this)
                                .FirstOrDefault(x => x.OutboundDirection == CardinalDirection.Down && x.IsClimbExit);
        if (!lowerLayers.Any())
        {
            if (climbExit != null)
            {
                return (true, string.Empty);
            }

            return (false, "You are already as low as you can climb.");
        }

        if (climbExit == null && !lowerLayers.Any(x =>
                x.In(RoomLayer.HighInTrees, RoomLayer.InTrees, RoomLayer.OnRooftops, RoomLayer.GroundLevel)))
        {
            return (false, "There is nowhere for you to climb down to.");
        }

        Dragging dragging = CombinedEffectsOfType<Dragging>().FirstOrDefault();
        if (dragging != null &&
            (MaximumDragWeight * dragging?.Draggers.First(x => x.Character == this).Aid?.EffortMultiplier ?? 1.0) -
            Body.ExternalItems.Sum(x => x.Weight) - ((IHaveWeight)dragging.Target).Weight < 0.0)
        {
            return (false, $"You aren't strong enough to drag {dragging.Target.HowSeen(this)} with you.");
        }

        return (true, string.Empty);
    }

    public void ClimbUp(IEmote actionEmote = null)
    {
        if (RidingMount is not null && RidingMount.IsPrimaryRider(this))
        {
            RidingMount.RiderClimbUp(this, actionEmote);
            return;
        }

        ConvertGrapplesToDrags();
        (bool truth, string error) = CanClimbUp();
        if (!truth)
        {
            OutputHandler.Send(error);
            return;
        }

        ITerrain terrain = Location.Terrain(this);
        List<RoomLayer> higherLayers = terrain.TerrainLayers.Where(x => x.IsHigherThan(RoomLayer)).ToList();
        IRoomExit climbExit = Location.ExitsFor(this)
                                .FirstOrDefault(x => x.OutboundDirection == CardinalDirection.Up && x.IsClimbExit);
        if (!higherLayers.Any())
        {
            Move(CardinalDirection.Up, actionEmote, true);
            return;
        }

        bool result = DoClimbMovementCheck(climbExit != null ? climbExit.ClimbDifficulty : Difficulty.ExtremelyEasy);
        if (!AffectedBy<Immwalk>())
        {
            AddEffect(new BlockLayerChange(this), ClimbDelay);
        }

        if (!result)
        {
            return;
        }

        RoomLayer desiredLayer = higherLayers.LowestLayer();
        OutputHandler.Handle(new MixedEmoteOutput(new Emote(Gameworld.GetStaticString("ClimbUpEmote"), this, this),
            flags: OutputFlags.SuppressObscured).Append(actionEmote));
        RoomLayer = desiredLayer;
        if (EffectsOfType<Dragging>().FirstOrDefault()?.Target is IPerceiver dragTarget)
        {
            dragTarget.RoomLayer = RoomLayer;
            (dragTarget as ICharacter)?.Body.Look(true);
        }

        OutputHandler.Handle(
            new MixedEmoteOutput(new Emote(Gameworld.GetStaticString("ClimbUpEmoteTargetLocation"), this, this),
                flags: OutputFlags.SuppressSource | OutputFlags.SuppressObscured).Append(actionEmote));
        if (RoomLayer == RoomLayer.OnRooftops)
        {
            IPositionState highestUpright = MostUprightMobilePosition();
            if (highestUpright != null)
            {
                SetPosition(highestUpright, PositionModifier.None, null, null);
            }
            else
            {
                SetPosition(PositionClimbing.Instance, PositionModifier.None, null, null);
            }
        }
        else
        {
            SetPosition(PositionClimbing.Instance, PositionModifier.None, null, null);
        }

        Body.Look(true);
    }

    public void ClimbDown(IEmote actionEmote = null)
    {
        if (RidingMount is not null && RidingMount.IsPrimaryRider(this))
        {
            RidingMount.RiderClimbDown(this, actionEmote);
            return;
        }

        ConvertGrapplesToDrags();
        (bool truth, string error) = CanClimbDown();
        if (!truth)
        {
            OutputHandler.Send(error);
            return;
        }

        ITerrain terrain = Location.Terrain(this);
        List<RoomLayer> lowerLayers = terrain.TerrainLayers.Where(x => x.IsLowerThan(RoomLayer)).ToList();
        IRoomExit climbExit = Location.ExitsFor(this)
                                .FirstOrDefault(x => x.OutboundDirection == CardinalDirection.Down && x.IsClimbExit);
        if (!lowerLayers.Any())
        {
            Move(CardinalDirection.Down, actionEmote, true);
            return;
        }

        bool result = DoClimbMovementCheck(climbExit != null ? climbExit.ClimbDifficulty : Difficulty.Trivial);
        if (!AffectedBy<Immwalk>())
        {
            AddEffect(new BlockLayerChange(this), ClimbDelay);
        }

        if (!result)
        {
            return;
        }

        RoomLayer desiredLayer = lowerLayers.HighestLayer();
        OutputHandler.Handle(new MixedEmoteOutput(new Emote(Gameworld.GetStaticString("ClimbDownEmote"), this, this),
            flags: OutputFlags.SuppressObscured).Append(actionEmote));
        RoomLayer = desiredLayer;
        if (EffectsOfType<Dragging>().FirstOrDefault()?.Target is IPerceiver dragTarget)
        {
            dragTarget.RoomLayer = RoomLayer;
            (dragTarget as ICharacter)?.Body.Look(true);
        }

        OutputHandler.Handle(
            new MixedEmoteOutput(new Emote(Gameworld.GetStaticString("ClimbDownEmoteTargetLocation"), this, this),
                flags: OutputFlags.SuppressSource | OutputFlags.SuppressObscured).Append(actionEmote));
        if (Location.IsSwimmingLayer(RoomLayer) || TerrainImmersionHelper.RequiresSwimming(this, posture: PositionStanding.Instance))
        {
            SetPosition(PositionSwimming.Instance, PositionModifier.None, null, null);
        }
        else if (RoomLayer == RoomLayer.GroundLevel)
        {
            IPositionState highestUpright = MostUprightMobilePosition();
            if (highestUpright != null)
            {
                SetPosition(highestUpright, PositionModifier.None, null, null);
            }
            else
            {
                SetPosition(PositionClimbing.Instance, PositionModifier.None, null, null);
            }
        }
        else
        {
            SetPosition(PositionClimbing.Instance, PositionModifier.None, null, null);
        }

        Body.Look(true);
    }

    #endregion
}
