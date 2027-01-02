using MoreLinq.Extensions;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Combat;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.Framework.Scheduling;
using MudSharp.GameItems;
using MudSharp.Health;
using MudSharp.PerceptionEngine.Lists;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Law;
using MudSharp.Vehicles;
using System.Threading;

#nullable enable annotations

namespace MudSharp.Movement;

public class Movement : IMovement
{
	private bool CheckDraggedItemPermissions(bool releaseDragsOnFailure = false)
	{
		foreach (var drag in DragEffects.ToArray())
		{
			if (drag.Target is not IGameItem item) continue;
			foreach (var actor in drag.CharacterDraggers)
			{
				if (Dragging.AllowsItemMovement(actor, item)) continue;
				actor.Send("You are not permitted to move that item.");
				if (releaseDragsOnFailure)
					foreach (var pendingDrag in DragEffects.ToArray()) pendingDrag.Owner.RemoveEffect(pendingDrag, true);
				return false;
			}
		}
		return true;
	}

    private readonly IVehicleHitchGraphService _vehicleHitchGraphService = new VehicleHitchGraphService();
    private readonly IVehicleOperationalReadinessService _vehicleOperationalReadinessService = new VehicleOperationalReadinessService();
    private readonly Dictionary<long, VehicleHitchGraphMovePlan> _vehicleDragMovePlans = new();
	private readonly bool _ignoreSafeMovement;
	private readonly HashSet<ICharacter> _barrierContacts = new(ReferenceEqualityComparer.Instance);
	private readonly HostileGuardChallenge? _guardChallenge;
	private Func<bool>? _continuedConsent;

	// An explicitly shared walk can be revoked during the native movement delay.
	// Keep this on the actual crossing so even detaching the agreement fails closed.
	internal void RequireContinuedConsent(Func<bool> consent) => _continuedConsent = consent;

	private bool StillConsenting()
	{
		if (_continuedConsent is null) return true;
		try { return _continuedConsent(); }
		catch (Exception) { return false; }
	}

    #region Implementation of IMovement

    /// <inheritdoc />
    public bool Cancelled { get; private set; }

    /// <inheritdoc />
    public bool CanBeVoluntarilyCancelled => Phase == MovementPhase.OriginalRoom;

    /// <inheritdoc />
    public double StaminaMultiplier { get; }

	private PartyTravel.Walk? _walk;
	internal Func<double>? WarningRoll { get; set; }

	internal bool WarnOfTrap(ICharacter actor, Guid trap) =>
		!Cancelled && !_completed && _walk?.Warn(actor, trap, WarningRoll) == true;

	internal double WalkingMultiplier(ICharacter actor) => _walk?.Multiplier(actor) ?? 1.0;

	private CanMoveResponse CanContinue(ICharacter actor, CanMoveFlags flags) =>
		PartyTravel.CanMove(actor, Exit, flags, WalkingMultiplier(actor));

    /// <inheritdoc />
    public MovementType MovementTypeForMover(ICharacter mover)
    {
        return mover.CurrentSpeed.Position switch
        {
            PositionStanding => MovementType.Upright,
            PositionClimbing => MovementType.Climbing,
            PositionSwimming => MovementType.Swimming,
            PositionProne => MovementType.Crawling,
            PositionProstrate => MovementType.Prostrate,
            PositionFlying => MovementType.Flying,
            PositionFloatingInZeroGravity => MovementType.Floating,
            _ => MovementType.Upright
        };
    }

    /// <inheritdoc />
    public IRoomExit Exit { get; }
	private ICharacter? _disorientedMover;
	private IRoomExit? _intendedExit;

	internal void SetPerceivedExit(ICharacter actor, IRoomExit intended)
	{
		_disorientedMover = actor;
		_intendedExit = intended;
	}

	public IRoomExit ExitFor(IPerceiver voyeur) => Phase == MovementPhase.OriginalRoom &&
		ReferenceEquals(voyeur, _disorientedMover) ? _intendedExit ?? Exit : Exit;

    public RoomLayer OriginLayer { get; }
    private readonly ICharacter _originalMover;
	private bool _completed;
	private Action? _confirmRescue;

    /// <inheritdoc />
    public MovementPhase Phase { get; private set; }

    private List<ICharacter> _characterMovers = new();
    /// <inheritdoc />
    public IEnumerable<ICharacter> CharacterMovers => _characterMovers.ToArray();

    public IParty Party { get; }
    public List<Dragging> DragEffects { get; } = new();
    public List<ICharacter> Draggers { get; } = new();
    public List<ICharacter> Helpers { get; } = new();
    public List<ICharacter> NonDraggers { get; } = new();
    public List<ICharacter> NonConsensualMovers { get; } = new();
    public List<ICharacter> Mounts { get; } = new();
    public List<IPerceivable> Targets { get; } = new();
    public DictionaryWithDefault<ICharacter, ISneakMoveEffect> SneakMoveEffects { get; } = new();

    #region IMovement Explicit Implementations
    IEnumerable<IDragging> IMovement.DragEffects => DragEffects;
    IEnumerable<ICharacter> IMovement.Draggers => Draggers;
    IEnumerable<ICharacter> IMovement.Helpers => Helpers;
    IEnumerable<ICharacter> IMovement.NonDraggers => NonDraggers;
    IEnumerable<ICharacter> IMovement.NonConsensualMovers => NonConsensualMovers;
    IEnumerable<ICharacter> IMovement.Mounts => Mounts;
    IEnumerable<IPerceivable> IMovement.Targets => Targets;
    IReadOnlyDictionary<ICharacter, ISneakMoveEffect> IMovement.SneakMoveEffects => SneakMoveEffects.AsReadOnly();
    #endregion

    public TimeSpan Duration { get; }

    public static bool EvaluateCharacterForAdditionToMovement(
        IParty party,
        ICharacter character,
        IRoomExit exit,
        List<ICharacter> considered,
        List<ICharacter> nonDraggers,
        List<ICharacter> mounts,
        List<ICharacter> draggers,
        List<ICharacter> helpers,
        List<ICharacter> nonConsensualMovers,
        List<IPerceivable> targets,
        List<Dragging> dragEffects,
        bool ignoreSafeMovement,
        bool ignoreNotLeadDragger,
        bool preflight = false, double walkingMultiplier = 1.0
        )
    {
        if (character is null)
        {
            return true;
        }

        IDragParticipant effect = character.EffectsOfType<IDragParticipant>().FirstOrDefault();
        // Early exit if this character is a drag target or drag helper. If the draggers end up as part of the movement, they will add their drag targets in.
        // We exit here so that we don't have opposing draggers being obliged to join a party move just because their drag target is a part of a party
        if (!ignoreNotLeadDragger)
        {
            if (effect is Dragging.DragTarget or Dragging.DragHelper)
            {
                return false;
            }
        }

        // Exclude if we've already considered
        if (considered.ContainsPhysicalInstance(character))
        {
            return true;
        }

        considered.Add(character);

        if (ignoreNotLeadDragger)
        {
            effect = character.EffectsOfType<Dragging>().FirstOrDefault() ?? effect;
        }

        if (effect is Dragging.DragTarget)
        {
            targets.Add(character);
            nonConsensualMovers.Add(character);
            return true;
        }

        // Exclude all the reasons why this character would not participate in a move
        if (character.Movement is not null)
        {
            return false;
        }

        if (character.Combat is not null && character.IsEngagedInMelee)
        {
            return false;
        }

		var moveFlags = ignoreSafeMovement ? CanMoveFlags.IgnoreSafeMovement : CanMoveFlags.None;
		if (character.RidingMount is null &&
		    !PartyTravel.CanMove(character, exit, moveFlags, walkingMultiplier).Result)
        {
            return false;
        }

        if (character.RidingMount is not null)
        {
            nonConsensualMovers.Add(character);
            if (!considered.ContainsPhysicalInstance(character.RidingMount) &&
                (!(preflight
				    ? character.RidingMount.IsPrimaryRider(character) && character.RidingMount.PermitControl(character)
				    : MountGearService.CanControlMount(character.RidingMount, character)) ||
                 !EvaluateCharacterForAdditionToMovement(party, character.RidingMount, exit, considered, nonDraggers, mounts, draggers, helpers, nonConsensualMovers, targets, dragEffects, ignoreSafeMovement, ignoreNotLeadDragger, preflight)))
            {
                return false;
            }
        }

        if (character.Riders.Any())
        {
            mounts.Add(character);
        }

        foreach (ICharacter rider in character.Riders)
        {
            EvaluateCharacterForAdditionToMovement(party, rider, exit, considered, nonDraggers, mounts, draggers, helpers, nonConsensualMovers, targets, dragEffects, ignoreSafeMovement, ignoreNotLeadDragger, preflight);
        }

        if (effect is null)
        {
            nonDraggers.Add(character);
            return true;
        }

        switch (effect)
        {
            case Dragging dragging:
                dragEffects.Add(dragging);
                draggers.Add(character);
                foreach (ICharacter helper in dragging.Helpers)
                {
                    EvaluateCharacterForAdditionToMovement(party, helper, exit, considered, nonDraggers, mounts, draggers, helpers, nonConsensualMovers, targets, dragEffects, ignoreSafeMovement, true, preflight);
                }

                EvaluateCharacterForAdditionToMovement(party, dragging.Target as ICharacter, exit, considered, nonDraggers, mounts, draggers, helpers, nonConsensualMovers, targets, dragEffects, ignoreSafeMovement, true, preflight);
                if (dragging.Target is IGameItem)
                {
                    targets.Add(dragging.Target);
                }
                break;
            case Dragging.DragHelper:
                helpers.Add(character);
                break;
        }

        return true;
    }

    public static bool CanStartMovement(ICharacter originalMover, IRoomExit exit, bool ignoreSafeMovement = false,
        bool requireSafe = false) =>
        TryPrepareMovement(originalMover, exit, null, ignoreSafeMovement, true, true, requireSafe, out _, PartyTravel.Preview(originalMover, exit));

    public static IMovement CreateMovement(ICharacter originalMover, IRoomExit exit, IEmote? emote = null,
        bool ignoreSafeMovement = false, bool silent = false) =>
        CreateCharacterMovement(originalMover, exit, emote, ignoreSafeMovement, silent, PartyTravel.Preview(originalMover, exit));

    internal static IMovement? CreateCharacterMovement(ICharacter actor, IRoomExit exit, IEmote? emote,
		bool ignoreSafeMovement, bool silent, PartyTravel.Walk? preview) =>
		TryPrepareMovement(actor, exit, emote, ignoreSafeMovement, silent, false, false, out var create,
			preview) ? create!() : null;

    private static bool TryPrepareMovement(ICharacter originalMover, IRoomExit exit, IEmote? emote,
        bool ignoreSafeMovement, bool silent, bool preflight, bool requireSafe, out Func<IMovement>? create,
		PartyTravel.Walk? walk)
    {
        create = null;
        // Preview may use matching exit authority, but must not bind or consume it.
        var guardChallenge = HostileGuardChallenge.Current?.PendingMovement(originalMover, exit);
        using var guardPreflight = guardChallenge is null ? HostileGuardChallenge.Suspend() : guardChallenge.Enter();
        // First get all of the party members who are present
        List<ICharacter> primaryMovers = new();
        if (originalMover.Party is not null &&
            CharacterInstanceIdentityComparer.SamePhysicalInstance(originalMover.Party.Leader, originalMover))
        {
            primaryMovers.AddRange(originalMover.Party.CharacterMembers.Where(x =>
				originalMover.Location?.RouteDefinition is null
					? originalMover.ColocatedWith(x)
					: PartyTravel.Together(originalMover, x)));
        }
        else
        {
            primaryMovers.Add(originalMover);
        }

        List<ICharacter> failedMovers = new();
        List<ICharacter> mounts = new();
        List<ICharacter> nonConsensualMovers = new();
        List<ICharacter> draggers = new();
        List<ICharacter> nondraggers = new();
        List<ICharacter> helpers = new();
        List<IPerceivable> targets = new();
        List<Dragging> effects = new();
        List<ICharacter> consideredMovers = new();

        foreach (ICharacter mover in primaryMovers)
        {
			if (!EvaluateCharacterForAdditionToMovement(originalMover.Party, mover, exit, consideredMovers,
			        nondraggers, mounts, draggers, helpers, nonConsensualMovers, targets, effects,
			        ignoreSafeMovement, false, preflight, walk?.Multiplier(mover) ?? 1.0))
            {
                failedMovers.Add(mover);
            }
        }

		// A prospective companion may have failed a non-stamina restriction. Never admit
		// a solo leader on the strength of the original candidate list.
		if (walk is not null && !walk.Retain(nondraggers))
		{
			walk = null;
			if (!failedMovers.ContainsPhysicalInstance(originalMover) &&
			    !originalMover.CanMove(exit, ignoreSafeMovement ? CanMoveFlags.IgnoreSafeMovement : CanMoveFlags.None).Result)
				failedMovers.Add(originalMover);
		}

        if (failedMovers.ContainsPhysicalInstance(originalMover))
        {
			var moveFlags = ignoreSafeMovement ? CanMoveFlags.IgnoreSafeMovement : CanMoveFlags.None;
			CanMoveResponse response = PartyTravel.CanMove(originalMover, exit, moveFlags, walk?.Multiplier(originalMover) ?? 1.0);
            string message = response.ErrorMessage;
            if (string.IsNullOrEmpty(message))
            {
                message = originalMover.WhyCannotMove();
            }

            if (string.IsNullOrEmpty(message))
            {
                message = "You cannot move.";
            }

            if (!silent) originalMover.OutputHandler.Send(message);
            return false;
        }

        // The Leave None Behind setting will fail to move if anybody at all can't move
        if (!ignoreSafeMovement && originalMover.Party?.LeaveNoneBehind == true && failedMovers.Count > 0)
        {
            // It's possible someone could have later been added back in as a non-consensual mover after failing initially
            foreach (ICharacter mover in failedMovers.ToList())
            {
                if (nonConsensualMovers.ContainsPhysicalInstance(mover))
                {
                    failedMovers.RemovePhysicalInstance(mover);
                    continue;
                }
            }

            if (failedMovers.Count > 0)
            {
                if (!silent) originalMover.OutputHandler.Send($"You decide not to move because {failedMovers.Select(x => x.HowSeen(originalMover)).ListToString()} cannot move with you.\n{"Note: To disable this setting, turn off your party's leave none behind setting.".ColourCommand()}");
                return false;
            }
        }

        List<ICharacter> voluntaryMovers = draggers
            .Concat(helpers)
            .Concat(nondraggers)
            .Concat(mounts)
            .DistinctPhysicalInstances()
            .ToList();
        if (guardChallenge is not null)
        {
            var cohort = voluntaryMovers.Concat(targets.OfType<ICharacter>()).DistinctPhysicalInstances().ToArray();
            if (preflight)
            {
                if (!guardChallenge.HasBlockingExitGuardsFor(cohort)) return false;
            }
            else
            {
                if (!guardChallenge.BindCohort(cohort) || !guardChallenge.IsValid) return false;
                foreach (var mover in cohort)
                {
                    var crossing = mover.CanCross(exit);
                    if (crossing.Success) continue;
                    if (!silent && crossing.FailureOutput is not null) originalMover.OutputHandler.Handle(crossing.FailureOutput);
                    return false;
                }
            }
        }
        if (requireSafe && (exit.IsFallExit || voluntaryMovers.Any(x =>
                exit.MovementTransition(x).TransitionType is RoomMovementTransition.FallExit or RoomMovementTransition.NoViableTransition)))
        {
            return false;
        }
        if (AutomaticCrimeExtensions.CheckLawfulMovement(voluntaryMovers, exit, originalMover, silent))
        {
            return false;
        }
		if (!preflight && guardChallenge is not null && !guardChallenge.Resolve()) return false;

        create = () => new Movement(originalMover, originalMover.Party, draggers, helpers, nondraggers, mounts, targets,
            effects, exit, ignoreSafeMovement, guardChallenge) { _walk = walk };
        return true;
    }

    public Movement(
            ICharacter originalMover,
            IParty party,
            IEnumerable<ICharacter> draggers,
            IEnumerable<ICharacter> helpers,
            IEnumerable<ICharacter> nonDraggers,
            IEnumerable<ICharacter> mounts,
            IEnumerable<IPerceivable> targets,
            IEnumerable<Dragging> dragEffects,
			IRoomExit exit,
			bool ignoreSafeMovement = false,
			HostileGuardChallenge? guardChallenge = null
        )
    {
        _originalMover = originalMover;
		_ignoreSafeMovement = ignoreSafeMovement;
		_guardChallenge = guardChallenge;
        Exit = exit;
        Phase = MovementPhase.OriginalRoom;
        Party = party;
        Draggers.AddRange(draggers);
        Helpers.AddRange(helpers);
        NonDraggers.AddRange(nonDraggers);
        Mounts.AddRange(mounts);
        Targets.AddRange(targets);
        DragEffects.AddRange(dragEffects);
        _characterMovers = [
            ..Draggers,
            ..Helpers,
            ..NonDraggers,
            ..Mounts,
            ..Targets.OfType<ICharacter>()
        ];
        OriginLayer = originalMover.RoomLayer;

        foreach (ICharacter mover in NonDraggers)
        {
            ISneakEffect sneak = mover.EffectsOfType<ISneakEffect>().FirstOrDefault();
            if (sneak is null)
            {
                continue;
            }

            CheckOutcome stealthOutcome = mover.Gameworld.GetCheck(CheckType.SneakCheck)
                                  .Check(mover, mover.Location.Terrain(mover).HideDifficulty);
            SneakMove effect = new(mover)
            {
                Subtle = sneak.Subtle,
                StealthOutcome = stealthOutcome
            };
            mover.AddEffect(effect);
            SneakMoveEffects[mover] = effect;
        }

        TimeSpan duration = TimeSpan.Zero;
        if (originalMover.AffectedBy<Immwalk>())
        {
            Duration = duration;
            return;
        }

        foreach (ICharacter ch in CharacterMovers)
        {
            if (ch.RidingMount is not null)
            {
                continue;
            }

            if (Targets.Any(x => CharacterInstanceIdentityComparer.SamePhysicalInstanceOrBody(ch, x)))
            {
                continue;
            }
            TimeSpan speed = TimeSpan.FromMilliseconds(ch.MoveSpeed(exit));
            if (speed > duration)
            {
                duration = speed;
            }
        }

        if (duration.TotalMilliseconds > originalMover.Gameworld.GetStaticDouble("MaximumMoveTimeMilliseconds"))
        {
            duration = TimeSpan.FromMilliseconds(originalMover.Gameworld.GetStaticDouble("MaximumMoveTimeMilliseconds"));
        }

        Duration = duration;
    }

    /// <inheritdoc />
    public bool Cancel()
    {
		_guardChallenge?.Dispose();
		_walk = null;
        Cancelled = true;
        foreach (ICharacter mover in CharacterMovers)
        {
            mover.StopMovement(this);
            mover.Movement = null;
        }

        if (ReferenceEquals(Party?.Movement, this)) Party.Movement = null;

        if (Phase == MovementPhase.OriginalRoom)
        {
            Exit.Origin.ResolveMovement(this);
        }
        else
        {
            Exit.Destination.ResolveMovement(this);
        }

        return true;
    }

    public void RemoveMover(ICharacter mover)
    {
        if (mover is null)
        {
            return;
        }

        Draggers.RemovePhysicalInstance(mover);
        NonDraggers.RemovePhysicalInstance(mover);
        Mounts.RemovePhysicalInstance(mover);
        Targets.Remove(mover);
        Helpers.RemovePhysicalInstance(mover);
        NonConsensualMovers.RemovePhysicalInstance(mover);
        _characterMovers.RemovePhysicalInstance(mover);

		if (_walk?.Retain(NonDraggers) == false) _walk = null;
        mover.StopMovement(this);
        mover.Movement = null;
    }

    /// <inheritdoc />
    public bool CancelForMoverOnly(IMove mover, bool echo = false)
    {
        if (Cancelled || _completed || mover is not ICharacter ch)
        {
            return false;
        }

        // This can happen when supporters are removed automatically but also later called into this function (such as in loops)
        if (!CharacterMovers.ContainsPhysicalInstance(ch))
        {
            return false;
        }

        if (Party?.Leader is not null && CharacterInstanceIdentityComparer.SamePhysicalInstance(ch, Party.Leader))
        {
            return Cancel();
        }

        RemoveMover(ch);
        if (ch.RidingMount is not null)
        {
            RemoveMover(ch.RidingMount);
            if (echo)
            {
                ch.RidingMount.OutputHandler.Send(new EmoteOutput(new Emote("You stop moving because your rider ($0) has stopped.", ch, ch)));
            }

            foreach (ICharacter rider in ch.RidingMount.Riders)
            {
                RemoveMover(rider);
                if (echo)
                {
                    rider.OutputHandler.Send(new EmoteOutput(new Emote("You stop moving because your mount ($0) has stopped.", ch.RidingMount, ch.RidingMount)));
                }
            }
        }

        foreach (ICharacter rider in ch.Riders)
        {
            RemoveMover(rider);
            if (echo)
            {
                rider.OutputHandler.Send(new EmoteOutput(new Emote("You stop moving because your mount ($0) has stopped.", ch, ch)));
            }
        }

        if (Draggers.ContainsPhysicalInstance(ch))
        {
            Dragging effect = DragEffects.First(x => CharacterInstanceIdentityComparer
                .SamePhysicalInstance(x.TheDrag.CharacterOwner, ch));
            DragEffects.Remove(effect);
            foreach (ICharacter helper in effect.Helpers)
            {
                RemoveMover(helper);
                if (echo)
                {
                    helper.OutputHandler.Send(new EmoteOutput(new Emote("You stop moving because your drag leader ($0) has stopped.", ch, ch)));
                }
            }

            RemoveMover(effect.Target as ICharacter);
            Targets.Remove(effect.Target);
            if (echo)
            {
                effect.Target.OutputHandler.Send(new EmoteOutput(new Emote("$0 &0|has|have stopped dragging you.", ch, new PerceivableGroup(effect.CharacterDraggers))));
            }
        }

        return true;
    }

    /// <inheritdoc />
    public void StopMovement()
    {
        if (Party is not null)
        {
            Party.Leader.OutputHandler.Handle(new EmoteOutput(new Emote("@ call|calls the group to a halt.", Party.Leader)));
        }
        else
        {
            if (CharacterMovers.Count() == 1)
            {
                CharacterMovers.First().OutputHandler.Handle(new EmoteOutput(new Emote("@ stop|stops moving.", CharacterMovers.First())));
            }
            else
            {
                PerceivableGroup pg = new(CharacterMovers);
                CharacterMovers.First().OutputHandler.Handle(new EmoteOutput(new Emote("$0 $0|stop|stops moving.", CharacterMovers.First(), pg)));
            }
        }

        TurnaroundTracks();
        foreach (ICharacter mover in CharacterMovers)
        {
			if (MovementEventUtilities.ShouldSuppressMovementEvents(mover))
			{
				continue;
			}

            mover.HandleEvent(EventType.CharacterStopMovement, mover, Exit.Origin, Exit);
            foreach (IHandleEvents witness in mover.Location.EventHandlersFor(mover).Except(mover))
            {
                witness.HandleEvent(EventType.CharacterStopMovementWitness, mover, Exit.Origin, Exit, witness);
            }

            foreach (IGameItem witness in mover.Body.ExternalItems)
            {
                witness.HandleEvent(EventType.CharacterStopMovementWitness, mover, Exit.Origin, Exit, witness);
            }
        }

        Cancel();
    }

    /// <inheritdoc />
    public bool IsMovementLeader(ICharacter character)
    {
        if (Party is not null)
        {
            return CharacterInstanceIdentityComparer.SamePhysicalInstance(Party.Leader, character);
        }

        if (Draggers.ContainsPhysicalInstance(character))
        {
            return true;
        }

        if (Draggers.Any())
        {
            return false;
        }

        return true;
    }

    /// <inheritdoc />
    public bool IsConsensualMover(ICharacter character)
    {
        return !NonConsensualMovers.Contains(character);
    }

	private (bool Riding, IMoveSpeed? Speed, bool Sneaking, bool Wading) DescriptionGroup(ICharacter character)
	{
		var mover = character.RidingMount ?? character;
		var speed = mover.CurrentSpeed ?? character.CurrentSpeed;
		var otherRoom = Phase == MovementPhase.OriginalRoom ? Exit.Destination : Exit.Origin;
		var otherLayer = Phase == MovementPhase.OriginalRoom
			? Exit.MovementTransition(mover).TargetLayer
			: OriginLayer;
		if (TerrainImmersionHelper.ProfileFor(mover.Location, mover.RoomLayer) is not null ||
		    TerrainImmersionHelper.ProfileFor(otherRoom, otherLayer) is not null)
		{
			speed = MudSharp.Character.Character.ImmersionMovementSpeed(mover, speed,
				speed?.Position ?? mover.PositionState, otherRoom, otherLayer);
		}

		return (character.RidingMount is not null, speed,
			mover.AffectedBy<ISneakMoveEffect>(x => !x.Subtle), TerrainImmersionHelper.IsWading(mover));
	}

    public string DescribeEnterMove(IPerceiver voyeur)
    {
        StringBuilder sb = new();
        string suffix = Phase == MovementPhase.OriginalRoom ? ExitFor(voyeur).OutboundMovementSuffix : Exit.InboundMovementSuffix;
        List<ICharacter> seenMovers = CharacterMovers
                         .Where(x => voyeur.CanSee(x))
                         .Where(x => !Mounts.Contains(x) || !NonDraggers.Contains(x))
                         .ToList();
        foreach (Dragging effect in DragEffects)
        {
            List<ICharacter> draggers = Draggers.Concat(Helpers).Where(x => effect.CharacterDraggers.ContainsPhysicalInstance(x) && voyeur.CanSee(x))
                                   .ToList();
            if (!draggers.Any())
            {
                continue;
            }

            sb.AppendLine($"{draggers.Select(x => x.RidingMount is not null ? $"{x.HowSeen(voyeur)} (riding {x.RidingMount.HowSeen(voyeur)})" : x.HowSeen(voyeur)).ListToString()} {(draggers.Count == 1 ? "drags" : "drag")} {effect.Target.HowSeen(voyeur)} {suffix}.".Proper());
            RemoveDraggingParticipantsFromSeenMovers(seenMovers, draggers, effect.Target);
        }

        if (seenMovers.Count > 0)
        {
            foreach (var group in seenMovers.GroupBy(DescriptionGroup))
            {
                // Show riders individually
                if (group.Key.Riding)
                {
                    foreach (IGrouping<ICharacter, ICharacter> item in group.GroupBy(x => x.RidingMount))
                    {
                        var speed = group.Key.Speed;
                        var verb = group.Key.Wading ? item.Key == voyeur ? "wade" : "wades" : speed is null ? item.Key == voyeur ? "move" : "moves" : item.Key == voyeur ? speed.FirstPersonVerb : speed.ThirdPersonVerb;
                        sb.AppendLine($"{item.Key.HowSeen(voyeur)}{(item.Key.AffectedBy<ISneakMoveEffect>(y => !y.Subtle) ? " sneakily" : "")} {verb} {suffix}, ridden by {group.OrderBy(y => y == voyeur).Select(x => x.HowSeen(voyeur)).ListToString()}".Proper());
                    }
                }
                else
                {
                    var verb = group.Key.Wading
                        ? group.Count() == 1 && !group.First().IsSelf(voyeur) ? "wades" : "wade"
                        : group.Key.Speed is null
                            ? group.Count() == 1 && !group.First().IsSelf(voyeur) ? "moves" : "move"
                            : group.Count() == 1 && !group.First().IsSelf(voyeur) ? group.Key.Speed.ThirdPersonVerb : group.Key.Speed.FirstPersonVerb;
                    sb.AppendLine($"{group.Select(x => x.HowSeen(voyeur)).ListToString()} {verb} {(group.Key.Sneaking ? "sneakily " : "")}{suffix}.".Proper());
                }
            }
        }

        return sb.ToString();
    }

    public string DescribeBeginMove(IPerceiver voyeur)
    {
        StringBuilder sb = new();
        string suffix = Phase == MovementPhase.OriginalRoom ? ExitFor(voyeur).OutboundMovementSuffix : Exit.InboundMovementSuffix;
        List<ICharacter> seenMovers = CharacterMovers
                         .Where(x => voyeur.CanSee(x))
                         .Where(x => !Mounts.Contains(x) || !NonDraggers.Contains(x))
                         .ToList();
        foreach (Dragging effect in DragEffects)
        {
            List<ICharacter> draggers = Draggers.Concat(Helpers).Where(x => effect.CharacterDraggers.ContainsPhysicalInstance(x) && voyeur.CanSee(x))
                                   .ToList();
            if (!draggers.Any())
            {
                continue;
            }

            sb.AppendLine($"{draggers.Select(x => x.RidingMount is not null ? $"{x.HowSeen(voyeur)} (riding {x.RidingMount.HowSeen(voyeur)})" : x.HowSeen(voyeur)).ListToString()} {(draggers.Count == 1 && !draggers.First().IsSelf(voyeur) ? "begins" : "begin")} dragging {effect.Target.HowSeen(voyeur)} {suffix}.".Proper());
            RemoveDraggingParticipantsFromSeenMovers(seenMovers, draggers, effect.Target);
        }

        if (seenMovers.Count > 0)
        {
            foreach (var group in seenMovers.GroupBy(DescriptionGroup))
            {
                // Show riders individually
                if (group.Key.Riding)
                {
                    foreach (IGrouping<ICharacter, ICharacter> item in group.GroupBy(x => x.RidingMount))
                    {
                        var speed = group.Key.Speed;
                        sb.AppendLine($"{item.Key.HowSeen(voyeur)} {(voyeur == item.Key ? "begin" : "begins")}{(item.Key.AffectedBy<ISneakMoveEffect>(y => !y.Subtle) ? " sneakily" : "")} {(group.Key.Wading ? "wading" : speed?.PresentParticiple ?? "moving")} {suffix}, ridden by {group.OrderBy(y => y == voyeur).Select(x => x.HowSeen(voyeur)).ListToString()}".Proper());
                    }
                }
                else
                {
                    sb.AppendLine($"{group.Select(x => x.HowSeen(voyeur)).ListToString()} {(group.Count() == 1 && !group.First().IsSelf(voyeur) ? "begins" : "begin")} {(group.Key.Sneaking ? "sneakily " : "")}{(group.Key.Wading ? "wading" : group.Key.Speed?.PresentParticiple ?? "moving")} {suffix}.".Proper());
                }
            }
        }

        return sb.ToString();
    }

    /// <inheritdoc />
    public string Describe(IPerceiver voyeur)
    {
        StringBuilder sb = new();
        string suffix = Phase == MovementPhase.OriginalRoom ? ExitFor(voyeur).OutboundMovementSuffix : Exit.InboundMovementSuffix;
        List<ICharacter> seenMovers = CharacterMovers
                         .Where(x => voyeur.CanSee(x))
                         .Where(x => !Mounts.Contains(x) || !NonDraggers.Contains(x))
                         .ToList();
        foreach (Dragging effect in DragEffects)
        {
            List<ICharacter> draggers = Draggers.Concat(Helpers).Where(x => effect.CharacterDraggers.ContainsPhysicalInstance(x) && voyeur.CanSee(x))
                                   .ToList();
            if (!draggers.Any())
            {
                continue;
            }

            sb.AppendLine($"{draggers.Select(x => x.RidingMount is not null ? $"{x.HowSeen(voyeur)} (riding {x.RidingMount.HowSeen(voyeur)})" : x.HowSeen(voyeur)).ListToString()} {(draggers.Count == 1 ? "is" : "are")} dragging {effect.Target.HowSeen(voyeur)} {suffix}.".Proper());
            RemoveDraggingParticipantsFromSeenMovers(seenMovers, draggers, effect.Target);
        }

        if (seenMovers.Count > 0)
        {
            foreach (var group in seenMovers.GroupBy(DescriptionGroup))
            {
                // Show riders individually
                if (group.Key.Riding)
                {
                    foreach (IGrouping<ICharacter, ICharacter> item in group.GroupBy(x => x.RidingMount))
                    {
                        var speed = group.Key.Speed;
                        sb.AppendLine($"{item.Key.HowSeen(voyeur)} {(item.Key == voyeur ? "are" : "is")} {(item.Key.AffectedBy<ISneakMoveEffect>(y => !y.Subtle) ? "sneakily " : "")}{(group.Key.Wading ? "wading" : speed?.PresentParticiple ?? "moving")} {suffix}, ridden by {group.OrderBy(y => y == voyeur).Select(x => x.HowSeen(voyeur)).ListToString()}".Proper());
                    }
                }
                else
                {
                    sb.AppendLine($"{group.Select(x => x.HowSeen(voyeur)).ListToString()} {(group.Count() == 1 && !group.First().IsSelf(voyeur) ? "is" : "are")} {(group.Key.Sneaking ? "sneakily " : "")}{(group.Key.Wading ? "wading" : group.Key.Speed?.PresentParticiple ?? "moving")} {suffix}.".Proper());
                }
            }
        }

        return sb.ToString().StripANSIColour().Colour(Telnet.Yellow);
    }

    private static void RemoveDraggingParticipantsFromSeenMovers(List<ICharacter> seenMovers, IEnumerable<ICharacter> draggers, IPerceivable target)
    {
        seenMovers.RemoveAll(x => draggers.ContainsPhysicalInstance(x) ||
                                  CharacterInstanceIdentityComparer.SamePhysicalInstanceOrBody(x, target));
    }

    /// <inheritdoc />
    public bool SeenBy(IPerceiver voyeur, PerceiveIgnoreFlags flags = PerceiveIgnoreFlags.None)
    {
        foreach (ICharacter mover in CharacterMovers)
        {
            if (voyeur == mover || voyeur is not ICharacter voyeurCh)
            {
                return true;
            }

            ISneakMoveEffect sneakMoveEffect = SneakMoveEffects[mover];
            if (sneakMoveEffect is null)
            {
                continue;
            }

            ISawSneakerEffect sawSneakEffect = voyeur.EffectsOfType<ISawSneakerEffect>().FirstOrDefault(x => x.Sneaker == mover);

            if (sawSneakEffect == null && !flags.HasFlag(PerceiveIgnoreFlags.IgnoreSpotting))
            {
                CheckOutcome voyeurCheck = mover.Gameworld.GetCheck(CheckType.SpotSneakCheck)
                                       .Check(voyeurCh,
                                           voyeur.Location.SpotDifficulty(voyeur).StageDown(sneakMoveEffect.Subtle ? 2 : 0),
                                           mover, externalBonus: PsionicSensePresenceEffect.SneakSpottingBonus(voyeurCh, mover));
                OpposedOutcome opposed = new(sneakMoveEffect.StealthOutcome, voyeurCheck);
                sawSneakEffect = new SawSneaker(voyeur, mover, opposed.Outcome != OpposedOutcomeDirection.Proponent);
                voyeur.AddEffect(sawSneakEffect);
                sneakMoveEffect.RegisterSawSneaker(sawSneakEffect);
            }
        }

        return CharacterMovers.Any(x => voyeur.CanSee(x, flags));
    }

    /// <inheritdoc />
    public void InitialAction()
    {
		if (_walk is not null) Party.Movement = this;
        Exit.Origin.RegisterMovement(this);
		if (Cancelled) return;
        foreach (ICharacter ch in CharacterMovers)
        {
            ch.StartMove(this);
        }

        foreach (ICharacter ch in Exit.Origin.LayerCharacters(OriginLayer).Where(x => SeenBy(x)))
        {
            ch.OutputHandler.Send(DescribeBeginMove(ch).Wrap(ch.InnerLineFormatLength));
        }

        foreach (Dragging effect in DragEffects)
        {
            IPerceivable target = effect.Target;
            ICharacter leader = Draggers.First(x => effect.CharacterDraggers.Contains(x));
            List<ICharacter> helpers = Helpers.Where(x => effect.CharacterDraggers.Contains(x)).ToList();
            foreach (ICharacter ch in helpers)
            {
                ch.OutputHandler.Send(
                    $"You{(helpers.Count > 1 ? " and your fellow helpers" : "")} begin to assist {leader.HowSeen(ch)} with dragging {target.HowSeen(ch)} {ExitFor(ch).OutboundMovementSuffix}.".Wrap(ch.InnerLineFormatLength));
            }

            leader.OutputHandler.Send(
                $"You{(helpers.Any() ? " and your helpers" : "")} begin to drag {target.HowSeen(leader)} {ExitFor(leader).OutboundMovementSuffix}.".Wrap(leader.InnerLineFormatLength));
        }

        foreach (ICharacter mover in CharacterMovers)
        {
            CreateDepartureTracks(mover, DragEffects.Any(x => x.Target == mover) ? TrackCircumstances.Dragged : TrackCircumstances.None);
        }

        if (TimeSpan.Zero.CompareTo(Duration) < 0)
        {
            Exit.Origin.Gameworld.Scheduler.AddSchedule(new Schedule(IntermediateStep, ScheduleType.Movement, Duration, "Movement Intermediate Step"));
        }
        else
        {
            IntermediateStep();
        }
    }

    public void IntermediateStep()
    {
        if (Cancelled)
        {
            return;
        }
		if (!StillConsenting()) { Cancel(); return; }
		if (_guardChallenge is not null &&
		    (!_guardChallenge.IsValid || !_guardChallenge.MatchesCohort(CharacterMovers)))
		{
			_originalMover.OutputHandler.Send("You can no longer complete that guard challenge.");
			Cancel();
			return;
		}
		using var guardAuthority = _guardChallenge is null ? HostileGuardChallenge.Suspend() : _guardChallenge.Enter();

		var moveFlags = _ignoreSafeMovement ? CanMoveFlags.IgnoreSafeMovement : CanMoveFlags.None;
		if (_walk is not null && (!CharacterInstanceIdentityComparer.SamePhysicalInstance(_originalMover, Party.Leader) ||
			!_walk.Retain(Party.CharacterMembers))) _walk = null;
		var hadWalk = _walk is not null;
        List<ICharacter> nonMovers = new();
		nonMovers.AddRange(Mounts.Where(mount => !mount.CanMove(Exit, moveFlags).Result));
		nonMovers.AddRange(Draggers.Where(dragger => dragger.RidingMount is null)
			.Where(dragger => !dragger.CanMove(Exit, moveFlags).Result));
		nonMovers.AddRange(Helpers.Where(dragger => dragger.RidingMount is null)
			.Where(dragger => !dragger.CanMove(Exit, moveFlags).Result));
		nonMovers.AddRange(NonDraggers.Where(ch => ch.RidingMount is null)
			.Where(ch => !CanContinue(ch, moveFlags).Result));
        if (nonMovers.Count > 0)
        {
            if (Party is not null && Party.LeaveNoneBehind)
            {
                TurnaroundTracks();
                int count = 0;
                EmoteOutput output =
                    new(
                        new Emote(
                            $"The party stops as {nonMovers.Select(x => "$" + count++).ListToString()} cannot move.", Party.Leader, nonMovers.ToArray<IPerceivable>()), flags: OutputFlags.InnerWrap);
                foreach (ICharacter person in CharacterMovers)
                {
                    person.OutputHandler.Handle(output, OutputRange.Personal);
					if (!MovementEventUtilities.ShouldSuppressMovementEvents(person))
					{
						person.HandleEvent(EventType.CharacterStopMovement, person, Exit.Origin, Exit);
						foreach (IHandleEvents witness in person.Location.EventHandlersFor(person).Except(person))
						{
							witness.HandleEvent(EventType.CharacterStopMovementWitness, person, Exit.Origin, Exit, witness);
						}

						foreach (IGameItem witness in person.Body.ExternalItems)
						{
							witness.HandleEvent(EventType.CharacterStopMovementWitness, person, Exit.Origin, Exit, witness);
						}
					}
                }

                Cancel();
                return;
            }

            foreach (ICharacter mover in nonMovers)
            {
                mover.OutputHandler.Send("You are unable to follow your group any longer and stop moving.");
                CancelForMoverOnly(mover);
            }

            if (!CharacterMovers.Any())
            {
                Cancel();
                return;
            }
        }

        // Next try the same process but with crossing the threshold
        List<ICharacter> stuck = CharacterMovers.Where(x => !ExitBarrierTraversal.CanCrossForMovement(x, Exit, this).Success).ToList();
        if (stuck.Any())
        {
            foreach (ICharacter ch in stuck)
            {
                (bool _, IEmoteOutput why) = ExitBarrierTraversal.CanCrossForMovement(ch, Exit, this);
                ch.OutputHandler.Handle(why);
                CancelForMoverOnly(ch);
            }

            if (Party is not null && Party.LeaveNoneBehind)
            {
                TurnaroundTracks();
                int count = 0;
                EmoteOutput output =
                    new(
                        new Emote(
                            $"The party stops as {nonMovers.Select(x => "$" + count++).ListToString()} cannot cross to the other location.", Party.Leader, nonMovers.ToArray<IPerceivable>()), flags: OutputFlags.InnerWrap);
                foreach (ICharacter person in CharacterMovers)
                {
                    person.OutputHandler.Handle(output, OutputRange.Personal);
					if (!MovementEventUtilities.ShouldSuppressMovementEvents(person))
					{
						person.HandleEvent(EventType.CharacterStopMovement, person, Exit.Origin, Exit);
						foreach (IHandleEvents witness in person.Location.EventHandlersFor(person).Except(person))
						{
							witness.HandleEvent(EventType.CharacterStopMovementWitness, person, Exit.Origin, Exit, witness);
						}

						foreach (IGameItem witness in person.Body.ExternalItems)
						{
							witness.HandleEvent(EventType.CharacterStopMovementWitness, person, Exit.Origin, Exit, witness);
						}
					}
                }

                Cancel();
                return;
            }

            if (!CharacterMovers.Any())
            {
                Cancel();
                return;
            }
        }

		if (!CheckDraggedItemPermissions()) { Cancel(); return; }
        List<ICharacter> movers = CharacterMovers.ToList();
        foreach (Dragging effect in DragEffects)
        {
            ICharacter dragLeader = Draggers.First(x => effect.CharacterDraggers.Contains(x));
            IPerceivable target = effect.Target;
            List<Dragger> draggers = effect.Draggers.Where(x => movers.Contains(x.Character)).ToList();
            var pullMultiplier = draggers
                                 .Select(x => x.Character.EffectsOfType<CharacterHitch>()
                                              .Where(y => y.Target == target)
                                              .Select(y => y.PullMultiplier)
                                              .DefaultIfEmpty(1.0)
                                              .Max())
                                 .DefaultIfEmpty(1.0)
                                 .Max();
            double dragCapacity = draggers.Sum(x =>
                (x.Character.MaximumDragWeight - x.Character.Body.ExternalItems.Sum(y => y.Weight)) *
                (x.Aid?.EffortMultiplier ?? 1.0));
            IHaveWeight weightThing = (IHaveWeight)target;
            var targetWeight = weightThing.Weight;
            VehicleHitchGraphMovePlan? draggedVehicleMovePlan = null;
            if (target is IGameItem targetItem &&
                targetItem.GetItemType<IVehicleExterior>()?.Vehicle is { } draggedVehicle)
            {
                if (!_vehicleHitchGraphService.CanDragVehicleTrain(_originalMover.Gameworld, draggedVehicle, Exit,
                        draggers.Select(x => x.Character), out var movePlan, out var graphReason))
                {
                    foreach (Dragger dragger in draggers)
                    {
                        TurnaroundTrack(dragger.Character);
                    }

                    dragLeader.OutputHandler.Handle(new EmoteOutput(new Emote(
                        $"@{(Helpers.Any() ? " and &0's helpers cannot" : " cannot")} drag $1 {Exit.OutboundMovementSuffix}: {graphReason}.",
                        dragLeader, dragLeader, target), flags: OutputFlags.InnerWrap));
                    CancelForMoverOnly(dragLeader);
                    continue;
                }

                draggedVehicleMovePlan = movePlan;
                _vehicleDragMovePlans[draggedVehicle.Id] = movePlan;
                targetWeight = movePlan.TotalWeight;
            }

            var effectiveWeight = targetWeight / pullMultiplier;
            if (dragCapacity >= effectiveWeight)
            {
                if (draggedVehicleMovePlan is not null)
                {
                    var catastrophe = _vehicleOperationalReadinessService.RollTowCatastrophe(draggedVehicleMovePlan, dragLeader);
                    if (catastrophe.Catastrophe)
                    {
                        foreach (Dragger dragger in draggers)
                        {
                            TurnaroundTrack(dragger.Character);
                        }

                        Exit.Origin.HandleRoomEcho(catastrophe.Reason, OriginLayer);
                        Cancel();
                        return;
                    }
                }

                continue;
            }

            foreach (Dragger dragger in draggers)
            {
                TurnaroundTrack(dragger.Character);
            }
            TurnaroundTrack(target as ICharacter);
            dragLeader.OutputHandler.Handle(new EmoteOutput(new Emote(
                $"@{(Helpers.Any() ? " and &0's helpers are" : " are|is")} unable to drag $1 {Exit.OutboundMovementSuffix} as #1 is too heavy.",
                dragLeader, dragLeader, target), flags: OutputFlags.InnerWrap));
            CancelForMoverOnly(dragLeader);
        }

		// No event or delayed check may redirect a challenge to a changed cohort or exit.
		if (_guardChallenge is not null &&
		    (!_guardChallenge.IsValid || !_guardChallenge.MatchesCohort(CharacterMovers) ||
		     CharacterMovers.Any(x => !ExitBarrierTraversal.CanCrossForMovement(x, Exit, this).Success) ||
		     Mounts.Any(x => !CanContinue(x, moveFlags).Result) ||
		     Draggers.Concat(Helpers).Concat(NonDraggers)
		         .Any(x => x.RidingMount is null && !CanContinue(x, moveFlags).Result)))
		{
			Cancel();
			return;
		}
		// Every admitted dragged train contacts at origin, before pullers or goods relocate.
		var vehicleContactStopped = false;
		foreach (var movePlan in System.Linq.Enumerable.DistinctBy(_vehicleDragMovePlans.Values, x => x.RootVehicle.Id).ToArray())
		{
			vehicleContactStopped |= VehicleExitBarrierTraversal.Contact(movePlan, Exit, CharacterMovers, this,
				out _, _barrierContacts);
		}
		if (vehicleContactStopped) { Cancel(); return; }

		// An admitted movement action can contact a damaging barrier once. Queries never do.
		var contactStopped = false;
		foreach (var mover in CharacterMovers.ToArray())
		{
			if (Exit?.Exit?.Effects.OfType<IExitBarrierTraversalEffect>().Any(x => x.IsActive) != true) continue;
			// A nested callback may re-enter this same movement while contact is pending.
			// Consumed contact must stop that nested action, never admit an unchecked crossing.
			if (_barrierContacts.Add(mover) && !ExitBarrierTraversal.Contact(mover, Exit, this)) continue;
			contactStopped = true;
			CancelForMoverOnly(mover);
		}
		if (contactStopped && Party?.LeaveNoneBehind == true) { Cancel(); return; }
		if (!CharacterMovers.Any()) { Cancel(); return; }

		if (_guardChallenge is not null && (!_guardChallenge.IsValid || !_guardChallenge.MatchesCohort(CharacterMovers)))
		{
			Cancel();
			return;
		}
		if (!CheckDraggedItemPermissions() || !StillConsenting()) { Cancel(); return; }
		if (Cancelled) return;
		// Recheck affordability if a companion left or was stopped before transfer.
		if (hadWalk && _walk is null && NonDraggers.ContainsPhysicalInstance(_originalMover) &&
		    !_originalMover.CanMove(Exit, moveFlags).Result)
		{
			Cancel();
			return;
		}
		_guardChallenge?.Dispose();
		if (DragEffects.Count > 0)
			_confirmRescue = Exit.Origin.Gameworld?.Influences?.PrepareRescue(this);
        foreach (ICharacter mover in CharacterMovers)
        {
            mover.ExecuteMove(this);
        }

		// ExecuteMove dispatches callbacks before dragged goods are transferred.
		if (!CheckDraggedItemPermissions(releaseDragsOnFailure: true)) { Cancel(); return; }
        foreach (IPerceivable target in Targets.ToArray())
        {
			if (!CheckDraggedItemPermissions(releaseDragsOnFailure: true)) { Cancel(); return; }
            if (target is IGameItem targetItem)
            {
                var draggedVehicle = targetItem.GetItemType<IVehicleExterior>()?.Vehicle;
                VehicleHitchGraphMovePlan? movePlan = null;
                if (draggedVehicle is not null &&
                    !_vehicleDragMovePlans.TryGetValue(draggedVehicle.Id, out movePlan))
                {
                    _vehicleHitchGraphService.CanDragVehicleTrain(_originalMover.Gameworld, draggedVehicle, Exit,
                        Draggers, out movePlan, out _);
                }

                Exit.Origin.Extract(targetItem);
                targetItem.RoomLayer = Draggers.First().RoomLayer;
                Exit.Destination.Insert(targetItem, true);
                targetItem.ForceMove();
                if (draggedVehicle is not null && movePlan is not null)
                {
                    _vehicleHitchGraphService.CompleteVehicleTrainMove(movePlan, Exit.Destination, targetItem.RoomLayer,
                        Exit, this, draggedVehicle);
                }
            }
        }

        Exit.Origin.ResolveMovement(this);
        Exit.Destination.RegisterMovement(this);
        Phase = MovementPhase.NewRoom;

        foreach (ICharacter mover in CharacterMovers)
        {
            CreateArrivalTracks(mover, DragEffects.Any(x => x.Target == mover) ? TrackCircumstances.Dragged : TrackCircumstances.None);
        }

        foreach (ICharacter ch in Exit.Destination.Characters
                                   .Where(x => !CharacterMovers.ContainsPhysicalInstance(x))
                                   .Where(x => SeenBy(x))
                                   .ToList())
        {
            ch.OutputHandler.Send(DescribeEnterMove(ch));
        }

        foreach (ICharacter ch in CharacterMovers)
        {
            ch?.Body.Look(true);
        }

        TimeSpan finalDelay = TimeSpan.FromTicks(Duration.Ticks / 5);
        if (TimeSpan.Zero.CompareTo(finalDelay) < 0)
        {
            Exit.Origin.Gameworld.Scheduler.AddSchedule(new Schedule(FinalStep, ScheduleType.Movement,
                finalDelay.TotalSeconds > 5 ? TimeSpan.FromSeconds(5) : finalDelay, "Movement FinalStep"));
        }
        else
        {
            FinalStep();
        }
    }

    public void FinalStep()
    {
        if (Cancelled || _completed)
        {
            return;
        }

		// Clearing Character.Movement calls back into CancelForMoverOnly. An arrival must
		// keep the movers available to room finish events and let slower followers cross.
		_completed = true;
		_walk = null;
        foreach (ICharacter mover in CharacterMovers)
        {
            if (mover.Movement == this) mover.Movement = null;
        }

        foreach (IPerceivable target in Targets)
        {
            if (target is IMove move && move.Movement == this)
            {
                move.Movement = null;
            }
        }

        if (ReferenceEquals(Party?.Movement, this)) Party.Movement = null;

        Exit.Destination.ResolveMovement(this);
		_confirmRescue?.Invoke();
		_confirmRescue = null;
        foreach (ICharacter mover in CharacterMovers)
        {
            ZeroGravityMovementHelper.StartDriftAfterMovement(mover, Exit);
        }

        if (_originalMover.QueuedMoveCommands.Count > 0)
        {
            _originalMover.Move(_originalMover.QueuedMoveCommands.Dequeue());
        }
    }


    #endregion

    #region Tracks
    protected void TurnaroundTrack(ICharacter mover)
    {
        ITrack track = DepartureTracks[mover];
        if (track is null)
        {
            return;
        }

        track.TurnedAround = true;
        track.Changed = true;
    }

    protected void TurnaroundTracks()
    {
        foreach (ICharacter mover in CharacterMovers)
        {
            TurnaroundTrack(mover);
        }
    }

    protected DictionaryWithDefault<ICharacter, ITrack> DepartureTracks { get; } = new();

    protected static TrackCircumstances ApplyTrackCircumstances(ICharacter actor, TrackCircumstances circumstance)
    {
        if (actor.Body.Wounds.Any(x => x.BleedStatus == BleedStatus.Bleeding))
        {
            circumstance |= TrackCircumstances.Bleeding;
        }

        if (actor.Combat is not null && actor.CombatStrategyMode == CombatStrategyMode.Flee)
        {
            circumstance |= TrackCircumstances.Fleeing;
        }

        return circumstance;
    }

    protected void CreateDepartureTracks(ICharacter actor, TrackCircumstances circumstance)
    {
        // Check for global tracking system disabled
        if (!actor.Gameworld.GetStaticBool("TrackingEnabled"))
        {
            return;
        }

        // Check to see if terrain type permits tracks
        IRoom location = actor.Location;
        if (!location.Terrain(actor).CanHaveTracks)
        {
            return;
        }

        // Admin avatars do not leave tracks
        if (actor.IsAdministrator())
        {
            return;
        }

        // Check to see if any visual or olfactory tracks are left
        circumstance = ApplyTrackCircumstances(actor, circumstance);
        if (GetTrackIntensities(actor, location, ref circumstance, out double visual, out double olfactory))
        {
            return;
        }

        // Tracks were left - create new tracks
        Track track = new(actor.Gameworld, actor, Exit, circumstance, true, visual, olfactory);
        actor.Gameworld.Add(track);
        DepartureTracks[actor] = track;
        location.AddTrack(track);
    }

    internal static bool GetTrackIntensities(ICharacter actor, IRoom location, ref TrackCircumstances circumstances, out double visual, out double olfactory)
    {
        visual = 1.0 * location.Terrain(actor).TrackIntensityMultiplierVisual * actor.Race.TrackIntensityVisual;
        olfactory = 1.0 * location.Terrain(actor).TrackIntensityMultiplierOlfactory * actor.Race.TrackIntensityOlfactory;

        // Don't leave tracks if swimming, flying, or riding a mount
        var suppressVisualTracks =
            location.IsSwimmingLayer(actor.RoomLayer) ||
            actor.RoomLayer.In(RoomLayer.InAir, RoomLayer.HighInAir) ||
            actor.RidingMount is not null;
        if (suppressVisualTracks)
        {
            visual = 0.0;
        }

        foreach (ITrackIntensityEffect effect in actor.CombinedEffectsOfType<ITrackIntensityEffect>().Where(x => x.Applies()))
        {
            visual = visual * Math.Max(0.0, effect.VisualTrackIntensityMultiplier) + effect.VisualTrackIntensityBonus;
            olfactory = olfactory * Math.Max(0.0, effect.OlfactoryTrackIntensityMultiplier) + effect.OlfactoryTrackIntensityBonus;
            circumstances |= effect.AdditionalTrackCircumstances;
        }

        if (suppressVisualTracks)
        {
            visual = 0.0;
        }

        visual = Math.Max(0.0, visual);
        olfactory = Math.Max(0.0, olfactory);

        // If visual and olfactory intensity is zero or less, no tracks are left
        if (visual <= 0.0 && olfactory <= 0.0)
        {
            return true;
        }

        return false;
    }

    protected void CreateArrivalTracks(ICharacter actor, TrackCircumstances circumstance)
    {
        if (!actor.Gameworld.GetStaticBool("TrackingEnabled"))
        {
            return;
        }
        IRoom location = actor.Location;
        if (!location.Terrain(actor).CanHaveTracks)
        {
            return;
        }

        if (actor.IsAdministrator())
        {
            return;
        }

        circumstance = ApplyTrackCircumstances(actor, circumstance);
        if (GetTrackIntensities(actor, location, ref circumstance, out double visual, out double olfactory))
        {
            return;
        }

        Track track = new(actor.Gameworld, actor, Exit.Opposite, circumstance, false, visual, olfactory);
        actor.Gameworld.Add(track);
        location.AddTrack(track);
    }
    #endregion
}
