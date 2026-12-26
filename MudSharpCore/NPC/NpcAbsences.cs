#nullable enable

using System.Runtime.CompilerServices;
using MudSharp.Construction;
using MudSharp.Economy.Employment;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.NPC.AI;
using MudSharp.RPG.Law;
using MudSharp.RPG.Performances;

namespace MudSharp.NPC;

/// <summary>Finish departures outside the triggering event and service returns even when the NPC has no heartbeat.</summary>
internal sealed class NpcAbsences
{
	private sealed record Request(INPC Actor, IRoom Room, RoomLayer Layer, long RuleId);

	private static readonly ConditionalWeakTable<IFuturemud, NpcAbsences> Worlds = new();
	private readonly Dictionary<long, Request> _pending = [];
	private readonly Dictionary<long, INPC> _away = [];

	public static NpcAbsences For(IFuturemud world) => Worlds.GetOrCreateValue(world);

	public bool IsAway(long id) => _away.ContainsKey(id);

	public void Forget(ICharacter actor)
	{
		if (_pending.TryGetValue(actor.Id, out var request) && ReferenceEquals(request.Actor, actor))
			_pending.Remove(actor.Id);
		if (_away.TryGetValue(actor.Id, out var away) && ReferenceEquals(away, actor))
			_away.Remove(actor.Id);
	}

	public bool Restore(INPC actor)
	{
		if (!actor.IsPrimaryInstance || !actor.AffectedBy<ScheduledNpcAbsence>() || actor.State.IsDead())
			return false;

		actor.State |= CharacterState.Stasis;
		_away[actor.Id] = actor;
		return true;
	}

	internal static bool ValidRule(IFutureProg? rule) =>
		rule is { AcceptsAnyParameters: false } && rule.ReturnType == ProgVariableTypes.Boolean &&
		rule.MatchesParameters([ProgVariableTypes.Character]) && string.IsNullOrEmpty(rule.CompileError);

	public bool RequestDeparture(INPC actor, IFutureProg? rule)
	{
		if (!ValidRule(rule) || IsAway(actor.Id) || _pending.ContainsKey(actor.Id) || !CanLeave(actor))
			return false;

		_pending[actor.Id] = new Request(actor, actor.Location, actor.RoomLayer, rule!.Id);
		return true;
	}

	internal static bool CanLeave(INPC actor) =>
		actor.IsPrimaryInstance && actor.Id > 0 && actor.CharacterController is NPCController &&
		actor.BodyguardingCharacterID is null && actor.Following is null && actor.Party is null &&
		actor.RidingMount is null && !actor.Riders.Any() && actor.GroupAI is null &&
		PatrolController.IsAvailableForDispatch(actor) && !actor.Wounds.Any() &&
		!actor.AffectedBy<IPossessedBodyEffect>() && !actor.AffectedBy<IBeingGrappled>() &&
		!actor.AffectedBy<IGuardExitEffect>() && !actor.AffectedBy<IGuardItemEffect>() &&
		!actor.AffectedBy<IGuardCharacterEffect>() && !actor.AffectedBy<IDoorguardModeEffect>() &&
		!actor.AffectedBy<FollowingPath>() && !actor.AffectedBy<EmploymentStasisEffect>() &&
		!actor.AIs.OfType<EmploymentWorkerAI>().Any() && !actor.ActiveJobs.Any(x => !x.IsJobComplete) &&
		!EmploymentHostDiscovery.LoadedHosts(actor.Gameworld).Any(host => host.EmploymentContracts
			.Any(contract => contract.Status != EmploymentStatus.Ended && contract.Employee.Id == actor.Id)) &&
		!actor.Effects.Any(x => x.IsBlockingEffect("general") || x.IsBlockingEffect("movement")) &&
		!PerformanceService.For(actor.Gameworld).Committed(actor) &&
		actor.Location.Characters.ContainsPhysicalInstance(actor) &&
		!actor.Location.Characters.Any(x => ReferenceEquals(x.Following, actor) ||
			x is INPC npc && npc.BodyguardingCharacterID == actor.Id);

	public void Run(IFuturemud world)
	{
		if (_away.Count == 0 && _pending.Count == 0) return;
		// A login event may make a new request. Only process requests from before this tick.
		var pending = _pending.Values.ToArray();
		foreach (var actor in _away.Values.ToArray())
		{
			if (!_away.TryGetValue(actor.Id, out var current) || !ReferenceEquals(current, actor)) continue;
			if (actor.State.IsDead() || !actor.State.IsInStatis())
			{
				Forget(actor);
				continue;
			}

			var absence = actor.EffectsOfType<ScheduledNpcAbsence>().FirstOrDefault();
			if (absence is not null && RemainsAway(world, actor, absence.RuleId)) continue;
			if (!IsAway(actor.Id) || actor.State.IsDead() || !actor.State.IsInStatis() ||
			    actor.Location is not { } room) continue;

			actor.SilentAssumeControl(actor.CharacterController);
			world.Add(actor, true);
			_away.Remove(actor.Id);
			room.Login(actor);
		}

		foreach (var request in pending)
		{
			var actor = request.Actor;
			if (!_pending.TryGetValue(actor.Id, out var current) || !ReferenceEquals(current, request)) continue;
			_pending.Remove(actor.Id);
			if (!ReferenceEquals(actor.Location, request.Room) ||
			    actor.RoomLayer != request.Layer || !CanLeave(actor) || !RemainsAway(world, actor, request.RuleId) ||
			    !ReferenceEquals(actor.Location, request.Room) || actor.RoomLayer != request.Layer || !CanLeave(actor))
				continue;

			var absence = new ScheduledNpcAbsence(actor, request.RuleId);
			actor.AddEffect(absence);
			if (actor.Quit()) _away[actor.Id] = actor;
			else actor.RemoveEffect(absence);
		}
	}

	private static bool RemainsAway(IFuturemud world, INPC actor, long ruleId)
	{
		try
		{
			var rule = world.FutureProgs.Get(ruleId);
			return ValidRule(rule) && rule!.ExecuteBool(false, actor);
		}
		catch (Exception ex)
		{
			world.DebugMessage($"NPC absence rule #{ruleId} failed for #{actor.Id}: {ex.Message}");
			return false;
		}
	}
}
