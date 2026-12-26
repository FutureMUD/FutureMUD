using JetBrains.Annotations;
using MudSharp.Body;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Database;
using MudSharp.Effects;
using MudSharp.Events;
using MudSharp.Events.Hooks;
using MudSharp.Framework.Save;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.Health;
using MudSharp.Models;
using MudSharp.NPC;
using MudSharp.NPC.AI;
using MudSharp.Character;
using System.IO;
using GameItem = MudSharp.Models.GameItem;

namespace MudSharp.Framework;

public abstract class PerceivedItem : LateKeywordedInitialisingItem, IPerceivable
{
	internal virtual Action CaptureCustodySaveRollback()
	{
		var effects = _effectsChanged; var hooks = _hooksChanged; var position = _positionChanged; var noSave = _noSave;
		return () =>
		{
			_noSave = noSave;
			_effectsChanged |= effects; _hooksChanged |= hooks; _positionChanged |= position;
			Changed = true;
			if (!Gameworld.SaveManager.IsQueued(this)) Gameworld.SaveManager.Add(this);
		};
	}

	internal Action CaptureCustodyPositionRollback()
	{
		var state = _positionState; var modifier = _positionModifier; var emote = _positionEmote;
		var layer = _roomLayer; var route = _routePositionMetres;
		return () => { _positionState = state; _positionModifier = modifier; _positionEmote = emote; _roomLayer = layer; _routePositionMetres = route; PositionChanged = true; };
	}

    //private bool _effectsChanged;

    protected PerceivedItem()
    {
		_hookedFunctions = _installedHooks.ToLookup(x => x.Type, x => new HookFunction(x, x.Function));
        EffectHandler = new EffectHandler(this);
    }

    protected PerceivedItem(long id)
        : this()
    {
        _id = id;
        IdInitialised = true;
    }

    public bool IsSingleEntity => true;

    protected string _shortDescription;
    protected string _fullDescription;
    protected IEntityDescriptionPattern _shortDescriptionPattern;
    protected IEntityDescriptionPattern _fullDescriptionPattern;

    public virtual IEffectHandler EffectHandler { get; protected init; }

    public virtual bool IsSelf(IPerceivable other)
    {
        return other == this;
    }

	protected void SetPreparedSpatialState(SpatialLocation? location)
	{
		Location = location?.Room;
		if (location is { } point) _roomLayer = point.Layer;
		_routePositionMetres = location?.RoutePositionMetres;
	}

    public virtual IRoom Location { get; protected set; }
	private double? _routePositionMetres;

	public virtual double? RoutePositionMetres => _routePositionMetres;
	public virtual SpatialLocation SpatialLocation => new(Location, RoomLayer, RoutePositionMetres);

    protected RoomLayer _roomLayer = RoomLayer.GroundLevel;
    public virtual RoomLayer RoomLayer
    {
        get => _roomLayer;
        set
        {
			if (_roomLayer == value)
			{
				return;
			}
			if (MudSharp.Character.ProjectionSpatialPolicy.Error(this, new SpatialLocation(Location, value, RoutePositionMetres), false) is { } projectionError)
				throw new InvalidOperationException(projectionError);

			using var proximityChange = Gameworld?.ProximityEventService?.BeginChange(ProximityChangeCause.Layer, this);
			using var exposureChange = Gameworld is null ? null : MudSharp.Form.Material.EnvironmentalExposureService.For(Gameworld).Change(this);
            _roomLayer = value;
            Changed = true;
			RouteSpatialService.Instance.TrackPerceivable(this);
			proximityChange?.Complete();
        }
    }


	internal void RestoreInterruptedNativePosition(IRoom source, RoomLayer layer, double? routePosition)
	{
		if (!ReferenceEquals(Location, source)) return;
		_roomLayer = layer;
		_routePositionMetres = routePosition;
		Changed = true;
		RouteSpatialService.Instance.TrackPerceivable(this);
	}

    public bool ColocatedWith(IPerceivable otherThing)
    {
		if (otherThing == null || !SharesRoomLayerWith(otherThing))
		{
			return false;
		}

		return Location?.RouteDefinition is null || GetProximity(otherThing) <= Proximity.Immediate;
    }

	public bool SharesRoomLayerWith(ILocateable otherThing)
	{
		return otherThing is not null &&
		       ReferenceEquals(Location, otherThing.Location) &&
		       RoomLayer == otherThing.RoomLayer;
	}

    public virtual event LocatableEvent OnLocationChanged;
	public virtual event SpatialLocationEvent OnSpatialPositionChanged;
    #pragma warning disable CS0067 // Base perceivables expose the event for specialised implementations.
    public virtual event LocatableEvent OnLocationChangedIntentionally;
    #pragma warning restore CS0067
    public virtual bool Sentient => false;
	private SpatialLocation? _nextSpatialMove;

    public virtual void MoveTo(IRoom location, RoomLayer layer, IRoomExit exit = null, bool noSave = false)
    {
		var requestedPoint = _nextSpatialMove;
		if (MudSharp.Character.ProjectionSpatialPolicy.Error(this, new SpatialLocation(location, layer, requestedPoint?.RoutePositionMetres), exit is not null) is { } projectionError)
			throw new InvalidOperationException(projectionError);
		_nextSpatialMove = null;
		using var exposureChange = Gameworld is null ? null : MudSharp.Form.Material.EnvironmentalExposureService.For(Gameworld).Change(this);
		using var proximityChange = Gameworld?.ProximityEventService?.BeginChange(ProximityChangeCause.Movement, this);
		var previousLocation = SpatialLocation;
		var routePosition = default(double?);
		if (location?.RouteDefinition is { } routeDefinition)
		{
			if (requestedPoint is { } requested && ReferenceEquals(requested.Room, location) && requested.Layer == layer)
			{
				routePosition = requested.RoutePositionMetres;
			}
			else if (ReferenceEquals(previousLocation.Room, location) && previousLocation.RoutePositionMetres.HasValue)
			{
				routePosition = previousLocation.RoutePositionMetres;
			}
			else if (exit is not null &&
			         RouteSpatialService.Instance.TryGetExitAnchor(exit, location, out var anchor))
			{
				routePosition = anchor!.ArrivalPositionMetres;
			}
			else
			{
				routePosition = routeDefinition.DefaultPositionMetres;
			}
		}

        Location = location;
		_roomLayer = layer;
		_routePositionMetres = routePosition;
		RouteSpatialService.Instance.TrackPerceivable(this);
		proximityChange?.Complete();
		if (ReferenceEquals(previousLocation.Room, location) &&
			previousLocation.Layer == layer &&
			previousLocation.RoutePositionMetres != routePosition)
		{
			OnSpatialPositionChanged?.Invoke(this, previousLocation, SpatialLocation);
		}

        OnLocationChanged?.Invoke(this, exit);
    }

	public virtual void MoveTo(SpatialLocation location, IRoomExit exit = null, bool noSave = false)
	{
		if (!RouteSpatialService.Instance.TryValidateLocation(location, out var error))
			throw new ArgumentException(error, nameof(location));
		var previous = _nextSpatialMove;
		_nextSpatialMove = location;
		try { MoveTo(location.Room, location.Layer, exit, noSave); }
		finally { _nextSpatialMove = previous; }
	}

	public virtual void SetRoutePosition(double? metres)
	{
		if (!TrySetRoutePosition(metres, out var error))
		{
			throw new ArgumentException(error, nameof(metres));
		}
	}

	public virtual bool TrySetRoutePosition(double? metres, out string error, bool noSave = false)
	{
		if (Location is null)
		{
			error = "A route coordinate cannot be assigned before the perceivable has a room.";
			return false;
		}

		var candidate = new SpatialLocation(Location, RoomLayer, metres);
		if (MudSharp.Character.ProjectionSpatialPolicy.Error(this, candidate, false) is { } projectionError)
		{ error = projectionError; return false; }
		if (!RouteSpatialService.Instance.TryValidateLocation(candidate, out error))
		{
			return false;
		}

		if (_routePositionMetres == metres)
		{
			return true;
		}

		using var proximityChange = Gameworld?.ProximityEventService?.BeginChange(ProximityChangeCause.RoutePosition, this);
		using var exposureChange = Gameworld is null ? null : MudSharp.Form.Material.EnvironmentalExposureService.For(Gameworld).Change(this);
		var previousLocation = SpatialLocation;
		_routePositionMetres = metres;
		if (!noSave)
		{
			Changed = true;
		}

		RouteSpatialService.Instance.TrackPerceivable(this);
		proximityChange?.Complete();
		OnSpatialPositionChanged?.Invoke(this, previousLocation, SpatialLocation);
		return true;
	}

	protected void LoadRoutePosition(decimal? metres)
	{
		if (!TrySetRoutePosition(metres.HasValue ? (double)metres.Value : null, out var error, true))
		{
			throw new InvalidDataException(error);
		}
	}

	protected void ClearRoutePositionForDetachment(bool noSave = false)
	{
		if (_routePositionMetres is null)
		{
			RouteSpatialService.Instance.UntrackPerceivable(this);
			return;
		}

		_routePositionMetres = null;
		if (!noSave)
		{
			Changed = true;
		}

		RouteSpatialService.Instance.UntrackPerceivable(this);
	}

    public virtual bool IdentityIsObscured => false;

    public virtual bool IdentityIsObscuredTo(ICharacter observer)
    {
        return false;
    }

    public virtual string HowSeen(IPerceiver voyeur, bool proper = false, DescriptionType type = DescriptionType.Short,
        bool colour = true, PerceiveIgnoreFlags flags = PerceiveIgnoreFlags.None)
    {
        bool cansee = voyeur?.CanSee(this, flags) ?? true;

        switch (type)
        {
            case DescriptionType.Short:
                string output = cansee ? (_shortDescriptionPattern?.Pattern ?? _shortDescription).FluentProper(proper) :
                    proper ? "Something" : "something";
                output ??= proper ? "Something" : "something";
                return colour ? output.ColourObject() : output;
            case DescriptionType.Possessive:
                return HowSeen(voyeur, proper, DescriptionType.Short, colour) + "'s";
            case DescriptionType.Long:
                return HowSeen(voyeur, proper, DescriptionType.Short, colour) + " is " +
                       DescribePosition(voyeur).Fullstop();
            case DescriptionType.Full:
                return cansee
                    ? (_fullDescriptionPattern?.Pattern ?? _fullDescription).FluentProper(proper) ?? "You cannot discern anything more about this."
                    : "You cannot discern anything more about this.";
            default:
                throw new ArgumentException("Not a valid description type");
        }
    }

    public virtual Gendering ApparentGender(IPerceiver voyeur)
    {
        return Neuter.Instance;
    }

    public virtual IOutputHandler OutputHandler { get; protected set; }

    public virtual double IlluminationProvided => 0;

    public virtual SizeCategory Size => SizeCategory.Normal;

    public abstract void Register(IOutputHandler handler);

    public virtual Proximity GetProximity(IPerceivable target)
    {
        if (target == null)
        {
            return Proximity.Unapproximable;
        }

        if (IsSelf(target))
        {
            return Proximity.Intimate;
        }

        if (target is IGameItem gi)
        {
            IBody giinv = gi.InInventoryOf;
            if (giinv == this)
            {
                return Proximity.Intimate;
            }

            if (giinv != null)
            {
                return GetProximity(giinv.Actor);
            }

            IGameItem giic = gi.ContainedIn;
            if (giic == this)
            {
                return Proximity.Intimate;
            }

            if (giic != null)
            {
                return GetProximity(giic);
            }
        }

        if (target.PositionTarget == this || PositionTarget == target)
        {
            return Proximity.Immediate;
        }

		return RouteSpatialService.Instance.GetProximity(this, target);
    }

    public virtual IEnumerable<IWound> ExplosionEmantingFromPerceivable(IExplosiveDamage damage)
    {
        if (Location == null)
        {
            return Enumerable.Empty<IWound>();
        }

        List<IWound> wounds = new();
        IEnumerable<IGrouping<Proximity, IPerceivable>> things = LocalThingsAndProximities().GroupBy(x => x.Proximity, x => x.Thing);
        foreach (IGrouping<Proximity, IPerceivable> proximity in things)
        {
            if (proximity.Key > damage.MaximumProximity)
            {
                continue;
            }

            foreach (IPerceivable thing in proximity)
            {
                if (!(thing is IHaveWounds ihw))
                {
                    continue;
                }

                wounds.AddRange(ihw.PassiveSufferDamage(damage, proximity.Key,
                    (Body.Facing)RandomUtilities.Random(0, 3))); // TODO - non random facing?
            }
        }

        return wounds;
    }

    #region ISaveable Members

    public override void Save()
    {
        Changed = false;
    }

    #endregion

    public XElement SaveEffects()
    {
        Dictionary<IEffect, TimeSpan> scheduledEffects = new();
        if (_cachedEffects.Any())
        {
            scheduledEffects = _cachedEffects.ToDictionary(x => x.Effect, x => x.Time);
        }
        else
        {
            scheduledEffects = Effects.Where(x => Gameworld.EffectScheduler.IsScheduled(x))
                                      .ToDictionary(x => x, x => Gameworld.EffectScheduler.RemainingDuration(x));
        }

        return new XElement("Effects",
            from effect in Effects.Where(x => x.SavingEffect).ToList()
            select effect.SaveToXml(scheduledEffects)
        );
    }

    #region IEquatable<IPerceivable> Members

    public bool Equals(IPerceivable other)
    {
        if (other == null)
        {
            return false;
        }

        return other.Id == Id && FrameworkItemType.Equals(other.FrameworkItemType);
    }

    #endregion

#nullable enable annotations
    protected void LoadHooks(IEnumerable<HooksPerceivable> hooks, string perceiverType, IHook? deferredDefaultHook = null)
#nullable restore annotations
    {
        foreach (HooksPerceivable hook in hooks)
        {
            IHook ihook = Gameworld.Hooks.Get(hook.HookId);
            if (ihook != null)
            {
                InstallHook(ihook);
            }
        }

        List<IDefaultHook> defaultHooks = Gameworld.DefaultHooks
            .Where(x => (deferredDefaultHook is null || x.Hook != deferredDefaultHook) && x.Applies(this, perceiverType)).ToList();
        foreach (IDefaultHook hook in defaultHooks)
        {
            InstallHook(hook.Hook);
            HooksChanged = true;
        }
    }

    private readonly List<(IEffect Effect, TimeSpan Time)> _cachedEffects = new();

    protected void ScheduleCachedEffects(bool login = true)
    {
        var cached = _cachedEffects.ToArray();
        _cachedEffects.Clear();
        foreach ((IEffect effect, TimeSpan timespan) in cached)
        {
            if (!Effects.Contains(effect)) continue;
            EffectHandler.Reschedule(effect, timespan);
            if (login) effect.Login();
        }
    }

    protected void CacheScheduledEffects()
    {
        _cachedEffects.RemoveAll(x => !Effects.Contains(x.Effect));
        foreach (IEffect effect in Effects.Distinct().ToList())
        {
            if (!Gameworld.EffectScheduler.IsScheduled(effect))
            {
                continue;
            }

            TimeSpan duration = EffectHandler.ScheduledDuration(effect);
            int existing = _cachedEffects.FindIndex(x => x.Effect == effect);
            if (existing >= 0)
            {
                _cachedEffects[existing] = (effect, duration);
            }
            else
            {
                _cachedEffects.Add((effect, duration));
            }

            Gameworld.EffectScheduler.Unschedule(effect);
        }
    }

    protected void LoadEffects(XElement effects)
    {
		var capacityActor = (this as ICharacter ?? (this as MudSharp.Body.IBody)?.Actor) as MudSharp.Character.Character;
		using var capacityRestoration = capacityActor?.DeferCastingCapacityReconciliation(false);
        bool removedAnyEffects = false;
        foreach (XElement effect in effects.Elements("Effect"))
        {
            IEffect newEffect = Effect.LoadEffect(effect, this);
            if (newEffect.LoadErrors)
            {
                removedAnyEffects = true;
                continue;
            }

            double remaining = double.Parse(effect.Element("Remaining").Value);
            if (remaining > 0 || (bool?)effect.Attribute("scheduled") == true)
            {
                _cachedEffects.Add((newEffect, TimeSpan.FromMilliseconds(remaining)));
            }

            AddEffect(newEffect);
        }

        if (removedAnyEffects)
        {
            EffectsChanged = true;
        }
		capacityRestoration?.Dispose();
		capacityActor?.ReconcileCastingResourceCapacities();
    }

    private bool _effectsChanged;

    public bool EffectsChanged
    {
        get => _effectsChanged;
        set
        {
            _effectsChanged = value;
            if (value)
            {
                Changed = true;
            }
        }
    }

    #region IPositionable

    private IPositionState _positionState;

    public virtual IPositionState PositionState
    {
        get => _positionState;
        set
        {
            if (value == _positionState) return;
            using var exposureChange = MudSharp.Form.Material.EnvironmentalExposureService.Changing(this);
            PositionChanged = true;
            _positionState = value;
        }
    }

    private IPerceivable _positionTarget;

    public virtual IPerceivable PositionTarget
    {
        get => _positionTarget;
        set => SetTarget(value);
    }

    private PositionModifier _positionModifier = PositionModifier.None;

    public virtual PositionModifier PositionModifier
    {
        get => _positionModifier;
        set
        {
            if (value == _positionModifier) return;
            using var exposureChange = MudSharp.Form.Material.EnvironmentalExposureService.Changing(this);
            PositionChanged = true;
            _positionModifier = value;
        }
    }

    private IEmote _positionEmote;

    public virtual IEmote PositionEmote
    {
        get => _positionEmote;
        protected set
        {
            if (value != _positionEmote)
            {
                PositionChanged = true;
            }

            _positionEmote = value;
        }
    }

    protected readonly List<IPerceivable> _targetedBy = new();
    public virtual IEnumerable<IPerceivable> TargetedBy => _targetedBy;

    public virtual void SetTargetedBy(IPerceivable targeter)
    {
        if (!_targetedBy.Contains(targeter))
        {
            _targetedBy.Add(targeter);
        }
    }

    public virtual void RemoveTargetedBy(IPerceivable targeter)
    {
        _targetedBy.Remove(targeter);
    }

    public string DescribePosition(IPerceiver voyeur, bool useHere = true)
    {
        return PositionState?.Describe(voyeur, PositionTarget, PositionModifier, PositionEmote, useHere) ?? (useHere ? "here" : "");
    }

    public event PerceivableEvent OnPositionChanged;

    protected void PositionHasChanged()
    {
        OnPositionChanged?.Invoke(this);
    }

    public virtual IEnumerable<(IPerceivable Thing, Proximity Proximity)> LocalThingsAndProximities()
    {
        return Enumerable.Empty<(IPerceivable, Proximity)>();
    }

    public bool InVicinity(IPerceivable target)
    {
        if (IsSelf(target))
        {
            return false;
        }

        List<IPerceivable> outwardsList = new();
        List<IPerceivable> inwardsList = new();
        return InternalInVicinity(this, target, outwardsList, inwardsList) ||
               InternalInVicinity(target, this, inwardsList, outwardsList);
    }

    protected virtual bool InternalInVicinity(IPerceivable origin, IPerceivable target,
        List<IPerceivable> currentPath, List<IPerceivable> previous)
    {
        if (currentPath.Contains(origin))
        {
            return false;
        }

        if (origin.IsSelf(target) || previous.Any(x => x.IsSelf(origin)))
        {
            return true;
        }

        currentPath.Add(origin);
        ITable table = (origin as IGameItem)?.GetItemType<ITable>();
        if (table != null)
        {
            return table.Chairs.Any(x => InternalInVicinity(x.Parent, target, currentPath, previous)) ||
                   (origin.PositionTarget != null &&
                    InternalInVicinity(origin.PositionTarget, target, currentPath, previous));
        }

        IChair chair = (origin as IGameItem)?.GetItemType<IChair>();
        if (chair != null)
        {
            return (chair.Table != null && InternalInVicinity(chair.Table.Parent, target, currentPath, previous)) ||
                   (origin.PositionTarget != null &&
                    InternalInVicinity(origin.PositionTarget, target, currentPath, previous));
        }

        return origin.PositionTarget != null &&
               InternalInVicinity(origin.PositionTarget, target, currentPath, previous);
    }

    public void SetPosition(IPositionState state, PositionModifier modifier, IPerceivable target, IEmote emote)
    {
        if (!CanContinueOrderedPosition()) return;
        SetState(state);
        if (!CanContinueOrderedPosition()) return;
        SetModifier(modifier);
        if (!CanContinueOrderedPosition()) return;
        SetTarget(target);
        if (!CanContinueOrderedPosition()) return;
        SetEmote(emote);
        if (!CanContinueOrderedPosition()) return;
        PositionHasChanged();
    }

    protected bool CanContinueOrderedPosition() => this is not ICharacter actor || CommandExecutionScope.TryContinue(actor);

    public virtual void SetEmote(IEmote emote)
    {
        if (PositionEmote != null)
        {
            foreach (IPerceivable target in PositionEmote.Targets)
            {
                target.InvalidPositionTargets -= Emote_InvalidPositionTargets;
            }
        }

        if (emote != null)
        {
            foreach (IPerceivable target in emote.Targets)
            {
                target.InvalidPositionTargets += Emote_InvalidPositionTargets;
            }
        }

        PositionEmote = emote;
        PositionChanged = true;
    }

    private void Emote_InvalidPositionTargets(object sender, EventArgs e)
    {
        SetEmote(null);
    }

    public void SetState(IPositionState state)
    {
        if (!CanContinueOrderedPosition()) return;
        if (this is ICharacter actor) CommandExecutionScope.MarkCommitted(actor);
        PositionState = state;
        PositionChanged = true;
    }

    private void Target_InvalidPositionTargets(object sender, EventArgs e)
    {
        ((IPerceivable)sender).InvalidPositionTargets -= Target_InvalidPositionTargets;
        PositionModifier = PositionModifier.None;
        PositionTarget = null;
    }


    public virtual void SetTarget(IPerceivable target)
    {
		if (ReferenceEquals(PositionTarget, target))
		{
			return;
		}

		using var exposureChange = IsLoadingPosition ? null : MudSharp.Form.Material.EnvironmentalExposureService.Changing(this);
		using var proximityChange = IsLoadingPosition
			? null
			: Gameworld?.ProximityEventService?.BeginChange(ProximityChangeCause.Positioning);
		if (PositionTarget is not null)
		{
			proximityChange?.TrackPair(this, PositionTarget);
			proximityChange?.TrackPair(PositionTarget, this);
		}
		if (target is not null)
		{
			proximityChange?.TrackPair(this, target);
			proximityChange?.TrackPair(target, this);
		}

        if (PositionTarget != null)
        {
            PositionTarget.InvalidPositionTargets -= Target_InvalidPositionTargets;
            PositionTarget.RemoveTargetedBy(this);
        }

        _positionTarget = target;
        if (target != null)
        {
            _positionTarget.SetTargetedBy(this);
            _positionTarget.InvalidPositionTargets += Target_InvalidPositionTargets;
        }

        PositionChanged = true;
		proximityChange?.Complete();
    }

    /// <summary>
    /// This function is called to release events on the targeted, for example when something goes into stasis and logs out
    /// </summary>
    protected void SoftReleasePositionTarget()
    {
        if (PositionTarget != null)
        {
            PositionTarget.InvalidPositionTargets -= Target_InvalidPositionTargets;
            PositionTarget.RemoveTargetedBy(this);
        }
    }

    public void SetModifier(PositionModifier modifier)
    {
        if (!CanContinueOrderedPosition()) return;
        if (this is ICharacter actor) CommandExecutionScope.MarkCommitted(actor);
        PositionModifier = modifier;
        PositionChanged = true;
    }

    public virtual IEnumerable<IPositionState> ValidPositions { get; private set; }

    public virtual bool CanBePositionedAgainst(IPositionState state, PositionModifier modifier)
    {
        return true;
    }

    public event EventHandler InvalidPositionTargets;

    protected void InvalidatePositionTargets()
    {
        InvalidPositionTargets?.Invoke(this, new EventArgs());
    }

    protected virtual void ReleaseEvents()
    {
        OnQuit = null;
        OnDeleted = null;
        OnPositionChanged = null;
		OnSpatialPositionChanged = null;
    }

    public event PerceivableEvent OnQuit;

	/// <summary>Reports actual subscriptions without resolving or loading referenced entities.</summary>
	public virtual void AppendEventSubscriptionReport(StringBuilder sb)
	{
		sb.AppendLine($"Quit subscriptions: {OnQuit?.GetInvocationList().Length ?? 0}");
		sb.AppendLine($"Deleted subscriptions: {OnDeleted?.GetInvocationList().Length ?? 0}");
	}

    protected void PerceivableQuit()
    {
        OnQuit?.Invoke(this);
        ReleaseEvents();
    }

    public event PerceivableEvent OnDeleted;
	protected bool HasDeletionObservers => OnDeleted is not null;

    protected void PerceivableDeleted()
    {
        NotifyDeletionObservers();
        ReleaseEvents();
    }

	protected void NotifyDeletionObservers() => OnDeleted?.Invoke(this);

    private bool _positionChanged;

	/// <summary>
	/// Prevents persisted position restoration from being observed as a live proximity transition. At this point in
	/// startup a character's body, traits and effects can still be incomplete, so handlers must only see the fully
	/// restored spatial state.
	/// </summary>
	protected bool IsLoadingPosition { get; private set; }

    public bool PositionChanged
    {
        get => _positionChanged;
        protected set
        {
            if (value && !_positionChanged && !Changed && !_noSave)
            {
                Changed = true;
            }

            _positionChanged = value;
        }
    }

    protected void SavePosition(MudSharp.Models.Character character)
    {
        character.PositionId = (int)PositionState.Id;
        character.PositionModifier = (int)PositionModifier;
        character.PositionEmote = PositionEmote?.SaveToXml().ToString() ?? "";
        character.PositionTargetId = PositionTarget?.Id;
        character.PositionTargetType = PositionTarget?.GetPersistedReferenceType();
        _positionChanged = false;
    }

    protected void SavePosition(GameItem item)
    {
        item.PositionId = (int)PositionState.Id;
        item.PositionModifier = (int)PositionModifier;
        item.PositionEmote = PositionEmote?.SaveToXml().ToString() ?? "";
        item.PositionTargetId = PositionTarget?.Id;
        item.PositionTargetType = PositionTarget?.GetPersistedReferenceType();
        _positionChanged = false;
    }

    protected virtual IPositionState DefaultPosition => PositionUndefined.Instance;

    public void LoadPosition(int positionState, int modifier, string stremote, long? targetid, string targettype)
    {
        bool removeNoSave = false;
        if (!_noSave)
        {
            _noSave = true;
            removeNoSave = true;
        }

		_noSave = true;
		IsLoadingPosition = true;
		try
		{
			PositionState = Body.Position.PositionState.GetState(positionState);
			PositionModifier = (PositionModifier)modifier;
			if (targetid.HasValue)
			{
				IPerceivable target = Gameworld.GetPerceivable(targettype, targetid.Value);
				if (target?.CanBePositionedAgainst(PositionState, PositionModifier) == false)
				{
					SetTarget(null);
					SetModifier(PositionModifier.None);
				}
				else
				{
					SetTarget(target);
				}
			}

			if (!string.IsNullOrEmpty(stremote))
			{
				Emote emote = Emote.LoadEmote(XElement.Parse(stremote), Gameworld, this as IPerceiver);
				if (emote.Valid)
				{
					SetEmote(emote);
				}
			}
		}
		finally
		{
			IsLoadingPosition = false;
			if (removeNoSave)
			{
				_noSave = false;
			}
		}
    }

    #endregion

    #region IHandleEvents Members

    private bool _hooksChanged;

    public bool HooksChanged
    {
        get => _hooksChanged;
        set
        {
            _hooksChanged = value;
            if (value)
            {
                Changed = true;
            }
        }
    }

	protected readonly record struct HookFunction(IHook Hook, Func<EventType, object[], bool> Function);

    protected readonly List<IHook> _installedHooks = new();
	protected ILookup<EventType, HookFunction> _hookedFunctions;
	[ThreadStatic] private static Dictionary<IPerceivable, HashSet<IHook>> _activeHookDispatches;
	private IProximityEventRegistration _proximityHookRegistration;

    public IEnumerable<IHook> Hooks => _installedHooks;

    public virtual bool HandleEvent(EventType type, params dynamic[] arguments)
    {
        bool truth = false;
        foreach (IHandleEventsEffect effect in EffectsOfType<IHandleEventsEffect>().ToList())
        {
            truth |= effect.HandleEvent(type, arguments);
        }

        // Hooks cannot have exclusive "right to fire". Even if one hook handles the event, we want others to keep handling it.
        return truth || _hookedFunctions[type].Any(x => ExecuteHook(this, x, type, arguments));
    }

	internal static bool ExecuteHook(IPerceivable target, IHook hook, EventType type, object[] arguments)
	{
		return ExecuteHook(target, new HookFunction(hook, hook.Function), type, arguments);
	}

	private static bool ExecuteHook(IPerceivable target, HookFunction hook, EventType type, object[] arguments)
	{
		_activeHookDispatches ??= new Dictionary<IPerceivable, HashSet<IHook>>(ReferenceEqualityComparer.Instance);
		if (!_activeHookDispatches.TryGetValue(target, out var activeHooks))
		{
			activeHooks = new HashSet<IHook>(ReferenceEqualityComparer.Instance);
			_activeHookDispatches[target] = activeHooks;
		}

		if (!activeHooks.Add(hook.Hook))
		{
			return false;
		}

		try
		{
			return hook.Function(type, arguments);
		}
		finally
		{
			activeHooks.Remove(hook.Hook);
			if (activeHooks.Count == 0)
			{
				_activeHookDispatches.Remove(target);
			}
		}
	}

    public virtual bool HandlesEvent(params EventType[] types)
    {
        return types.Any(x => _installedHooks.Any(y => y.Type == x));
    }

    private static readonly EventType[] SubscribingEvents =
    {
        EventType.FiveSecondTick,
        EventType.TenSecondTick,
        EventType.MinuteTick,
        EventType.HourTick
    };

    protected void FiveSecondHeartbeat()
    {
        HandleEvent(EventType.FiveSecondTick, this);
    }

    protected void TenSecondHeartbeat()
    {
        HandleEvent(EventType.TenSecondTick, this);
    }

    protected void MinuteHeartbeat()
    {
        HandleEvent(EventType.MinuteTick, this);
    }

    protected void HourHeartbeat()
    {
        HandleEvent(EventType.HourTick, this);
    }

    public bool InstallHook(IHook hook)
    {
        if (_installedHooks.Contains(hook))
        {
            return false;
        }

        _installedHooks.Add(hook);
		_hookedFunctions = _installedHooks.ToLookup(x => x.Type, x => new HookFunction(x, x.Function));
		if (!_hookSubscriptionsSuspended) SubscribeToHook(hook.Type);
		return true;
	}

	private bool _hookSubscriptionsSuspended;

	internal void SuspendHookSubscriptions()
	{
		if (_hookSubscriptionsSuspended) return;
		_hookSubscriptionsSuspended = true;
		var heartbeat = Gameworld.HeartbeatManager;
		heartbeat.FuzzyFiveSecondHeartbeat -= FiveSecondHeartbeat;
		heartbeat.FuzzyTenSecondHeartbeat -= TenSecondHeartbeat;
		heartbeat.FuzzyMinuteHeartbeat -= MinuteHeartbeat;
		heartbeat.FuzzyHourHeartbeat -= HourHeartbeat;
		_proximityHookRegistration?.Dispose();
		_proximityHookRegistration = null;
	}

	internal void ResumeHookSubscriptions()
	{
		if (!_hookSubscriptionsSuspended) return;
		_hookSubscriptionsSuspended = false;
		foreach (var type in _installedHooks.Select(x => x.Type).Distinct())
		{
			SubscribeToHook(type);
		}
	}

	private void SubscribeToHook(EventType type)
	{
		if (type == EventType.PerceivableProximityChanged)
		{
			_proximityHookRegistration ??= Gameworld?.ProximityEventService?.Register(this);
		}

		switch (type)
		{
			case EventType.FiveSecondTick:
				Gameworld.HeartbeatManager.FuzzyFiveSecondHeartbeat -= FiveSecondHeartbeat;
				Gameworld.HeartbeatManager.FuzzyFiveSecondHeartbeat += FiveSecondHeartbeat;
				break;
			case EventType.TenSecondTick:
				Gameworld.HeartbeatManager.FuzzyTenSecondHeartbeat -= TenSecondHeartbeat;
				Gameworld.HeartbeatManager.FuzzyTenSecondHeartbeat += TenSecondHeartbeat;
				break;
			case EventType.MinuteTick:
				Gameworld.HeartbeatManager.FuzzyMinuteHeartbeat -= MinuteHeartbeat;
				Gameworld.HeartbeatManager.FuzzyMinuteHeartbeat += MinuteHeartbeat;
				break;
			case EventType.HourTick:
				Gameworld.HeartbeatManager.FuzzyHourHeartbeat -= HourHeartbeat;
				Gameworld.HeartbeatManager.FuzzyHourHeartbeat += HourHeartbeat;
				break;
		}
	}

    public bool RemoveHook(IHook hook)
    {
        if (!_installedHooks.Contains(hook))
        {
            return false;
        }

        _installedHooks.Remove(hook);
		_hookedFunctions = _installedHooks.ToLookup(x => x.Type, x => new HookFunction(x, x.Function));
		if (hook.Type == EventType.PerceivableProximityChanged &&
			!_installedHooks.Any(x => x.Type == EventType.PerceivableProximityChanged))
		{
			_proximityHookRegistration?.Dispose();
			_proximityHookRegistration = null;
		}
        foreach (EventType type in SubscribingEvents)
        {
            if (type != hook.Type)
            {
                continue;
            }

            if (_installedHooks.Any(x => x.Type == type) ||
                ((this as INPC)?.AIs.Any(x => x.HandlesEvent(type)) ?? false))
            {
                continue;
            }

            switch (type)
            {
                case EventType.FiveSecondTick:
                    Gameworld.HeartbeatManager.FuzzyFiveSecondHeartbeat -= FiveSecondHeartbeat;
                    break;
                case EventType.TenSecondTick:
                    Gameworld.HeartbeatManager.FuzzyTenSecondHeartbeat -= TenSecondHeartbeat;
                    break;
                case EventType.MinuteTick:
                    Gameworld.HeartbeatManager.FuzzyMinuteHeartbeat -= MinuteHeartbeat;
                    break;
                case EventType.HourTick:
                    Gameworld.HeartbeatManager.FuzzyHourHeartbeat -= HourHeartbeat;
                    break;
            }
        }

        return true;
    }

    #endregion

    #region IHaveEffects Members

    public virtual IEnumerable<IEffect> Effects => EffectHandler.Effects;

    public virtual IEnumerable<T> EffectsOfType<T>(Predicate<T> predicate = null) where T : class, IEffect
    {
        return EffectHandler.EffectsOfType<T>(predicate);
    }

    public virtual bool AffectedBy<T>() where T : class, IEffect
    {
        return EffectHandler.AffectedBy<T>();
    }

    public virtual bool AffectedBy<T>(object target) where T : class, IEffect
    {
        return EffectHandler.AffectedBy<T>(target);
    }

    public virtual bool AffectedBy<T>(Predicate<T> predicate) where T : class, IEffect
    {
        return EffectHandler.AffectedBy<T>(predicate);
    }

    public virtual bool AffectedBy<T>(object target, object thirdparty) where T : class, IEffect
    {
        return EffectHandler.AffectedBy<T>(target, thirdparty);
    }

    public void AddEffect(IEffect effect)
    {
        EffectHandler.AddEffect(effect);
    }

    public void AddEffect(IEffect effect, TimeSpan duration)
    {
        if (duration.Ticks < 0)
        {
            EffectHandler.AddEffect(effect);
            return;
        }

        EffectHandler.AddEffect(effect, duration);
    }

    public void RemoveEffect(IEffect effect, bool fireRemovalEffect = false)
    {
        if (effect == null)
        {
            return;
        }

        EffectHandler.RemoveEffect(effect, fireRemovalEffect);
    }

    public virtual void RemoveAllEffects()
    {
        EffectHandler.RemoveAllEffects();
    }

    public virtual void RemoveAllEffects(Predicate<IEffect> predicate, bool fireRemovalAction = false)
    {
        EffectHandler.RemoveAllEffects(predicate, fireRemovalAction);
    }

    public TimeSpan ScheduledDuration(IEffect effect)
    {
        return EffectHandler.ScheduledDuration(effect);
    }

    public virtual bool RemoveAllEffects<T>([CanBeNull] Predicate<T> predicate = null, bool fireRemovalAction = false)
        where T : IEffect
    {
        return EffectHandler.RemoveAllEffects(predicate, fireRemovalAction);
    }

    public void Reschedule(IEffect effect, TimeSpan newDuration)
    {
        EffectHandler.Reschedule(effect, newDuration);
    }

    public void RescheduleIfLonger(IEffect effect, TimeSpan newDuration)
    {
        EffectHandler.RescheduleIfLonger(effect, newDuration);
    }

    public void AddDuration(IEffect effect, TimeSpan addedDuration)
    {
        EffectHandler.AddDuration(effect, addedDuration);
    }

    public void RemoveDuration(IEffect effect, TimeSpan removedDuration, bool fireRemovalActionIfRemoved = false)
    {
        EffectHandler.RemoveDuration(effect, removedDuration, fireRemovalActionIfRemoved);
    }

    public PerceptionTypes GetPerception(PerceptionTypes type)
    {
        return EffectHandler.GetPerception(type);
    }

    public bool HiddenFromPerception(PerceptionTypes type, PerceiveIgnoreFlags flags = PerceiveIgnoreFlags.None)
    {
        return EffectHandler.HiddenFromPerception(type, flags);
    }

    public bool HiddenFromPerception(IPerceiver voyeur, PerceptionTypes type,
        PerceiveIgnoreFlags flags = PerceiveIgnoreFlags.None)
    {
        return EffectHandler.HiddenFromPerception(voyeur, type, flags);
    }

    #endregion

    #region IFutureProgVariable Implementation

    private static IReadOnlyDictionary<string, ProgVariableTypes> DotReferenceHandler()
    {
        return new Dictionary<string, ProgVariableTypes>(StringComparer.InvariantCultureIgnoreCase)
        {
            { "id", ProgVariableTypes.Number },
            { "name", ProgVariableTypes.Text },
            { "type", ProgVariableTypes.Text },
            { "effects", ProgVariableTypes.Effect | ProgVariableTypes.Collection }
        };
    }

    private static IReadOnlyDictionary<string, string> DotReferenceHelp()
    {
        return new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
        {
            { "id", "" },
            { "name", "" },
            { "type", "Returns the name of the framework item type, for example, character or gameitem or clan" },
            { "effects", "" }
        };
    }

    public static void RegisterFutureProgCompiler()
    {
        ProgVariable.RegisterDotReferenceCompileInfo(ProgVariableTypes.Perceivable, DotReferenceHandler(),
            DotReferenceHelp());
        ProgVariable.RegisterDotReferenceCompileInfo(ProgVariableTypes.Perceiver, DotReferenceHandler(),
            DotReferenceHelp());
        ProgVariable.RegisterDotReferenceCompileInfo(ProgVariableTypes.MagicResourceHaver,
            DotReferenceHandler(), DotReferenceHelp());
    }

    public virtual IProgVariable GetProperty(string property)
    {
        if (this is MudSharp.Celestial.ICelestialObject celestial)
        {
            switch (property.ToLowerInvariant())
            {
                case "currentcelestialday":
                    return new NumberVariable((decimal)celestial.CurrentCelestialDay);
                case "celestialdaysperyear":
                    return new NumberVariable((decimal)celestial.CelestialDaysPerYear);
                case "determinestimeofday":
                    return new BooleanVariable(celestial.CelestialAngleIsUsedToDetermineTimeOfDay);
            }
        }

        switch (property.ToLowerInvariant())
        {
            case "id":
                return new NumberVariable(Id);
            case "name":
                return new TextVariable(Name);
            case "type":
                return new TextVariable(FrameworkItemType);
            case "effects":
                return new CollectionVariable(EffectHandler.Effects.Where(x => x.Applies()).ToList(),
                    ProgVariableTypes.Effect);
            default:
                throw new NotSupportedException(
                    $"Unsupported property type {property} in {FrameworkItemType}.GetProperty");
        }
    }

    public abstract ProgVariableTypes Type { get; }

    public object GetObject => this;

    #endregion
}
