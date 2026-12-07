#nullable enable

using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Combat;
using MudSharp.Events;
using MudSharp.Movement;
using MudSharp.Form.Shape;

namespace MudSharp.Effects.Concrete;

/// <summary>Reports a flee only once its actual exit traversal completes, with departure-time perception.</summary>
public sealed class PendingCombatEscape : Effect, IEffectRemovalNotification
{
	private readonly ICharacter _actor;
	private readonly IRoom _origin;
	private readonly IRoomExit _exit;
	private readonly ICharacter[] _visible;
	private readonly ICombat? _combat;
	private IMovement? _movement;
	private bool _released;
	internal bool Completed { get; private set; }
	internal bool TraversalInProgress => !_released && _movement is not null &&
		ReferenceEquals(_actor.Movement, _movement);

	public PendingCombatEscape(ICharacter actor, IRoomExit exit) : base(actor)
	{
		_actor = actor;
		_origin = actor.Location;
		_exit = exit;
		_combat = actor.Combat;
		_visible = _origin.Characters.Where(x => !ReferenceEquals(x, actor) && x.RoomLayer == actor.RoomLayer && actor.CanSee(x)).ToArray();
		actor.OnLocationChanged += ChangedLocation;
		actor.OnStartMove += Started;
		actor.OnStopMove += Stopped;
		actor.OnQuit += Invalid;
		actor.OnDeath += Invalid;
		actor.OnDeleted += Invalid;
	}

	private void Invalid(IPerceivable actor) => _actor.RemoveEffect(this, true);
	internal void Cancel()
	{
		if (!_released) Invalid(_actor);
	}

	private bool IsSelectedExit(IRoomExit? exit) => exit is not null && ReferenceEquals(exit.Exit, _exit.Exit) &&
		ReferenceEquals(exit.Origin, _origin) && ReferenceEquals(exit.Destination, _exit.Destination);

	private void Started(object? sender, MoveEventArgs args)
	{
		if (_released || !IsSelectedExit(args.Movement.Exit)) return;
		_movement ??= args.Movement;
	}

	private void Stopped(object? sender, MoveEventArgs args)
	{
		if (_released || !ReferenceEquals(args.Movement, _movement)) return;
		Invalid(_actor);
		// Movement already reports its reason. Avoid repeating the same obstruction on the next flee tick.
		if (_combat is not null && ReferenceEquals(_actor.Combat, _combat) &&
		    _actor.CombatStrategyMode == CombatStrategyMode.Flee && _actor.State.IsAble())
			RecentFleeBlocker.Record(_actor);
	}
	private void ChangedLocation(ILocateable actor, IRoomExit? crossed)
	{
		if (_released) return;
		Completed = _movement is not null && IsSelectedExit(crossed) &&
			ReferenceEquals(_actor.Location, _exit.Destination) && !ReferenceEquals(_actor.Location, _origin);
		Invalid(_actor);
		if (!Completed || _actor.State.IsDead()) return;
		var left = _visible.Where(x => ReferenceEquals(x.Location, _origin) && !x.State.IsDead()).ToArray();
		_actor.HandleEvent(EventType.CharacterEscapedCombat, _actor, _origin, left);
	}

	public override void RemovalEffect()
	{
		OnRemovedFromOwner();
		base.RemovalEffect();
	}

	public void OnRemovedFromOwner()
	{
		if (_released) return;
		_released = true;
		_actor.OnLocationChanged -= ChangedLocation;
		_actor.OnStartMove -= Started;
		_actor.OnStopMove -= Stopped;
		_actor.OnQuit -= Invalid;
		_actor.OnDeath -= Invalid;
		_actor.OnDeleted -= Invalid;
	}
	protected override string SpecificEffectType => "PendingCombatEscape";
	public override string Describe(IPerceiver voyeur) => "Awaiting completion of a combat escape.";
}
