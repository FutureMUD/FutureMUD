#nullable enable
using System.Text.RegularExpressions;
using MudSharp.Combat;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Effects;
using MudSharp.RPG.Law;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	private readonly ICombat? _fight;
	private readonly IPerceiver? _opponent;
	private NpcAgentRuntime.Warning? _warning;
	private MudSharp.GameItems.IGameItem? _returned;
	private bool CombatEnabled => _ai.ThinkingEnabled && _ai.Thinking.Route("combat") != "off" &&
		_ai.EmbodiedTools.Any(RequiresCombatRoute);

	internal static bool RequiresCombatRoute(string tool) => tool is "warn" or "engage" || IsFightReviewTool(tool);

	private readonly CombatStrategyMode _observedStrategy;
	private readonly HashSet<string> _switchTargets = [];
	private static readonly Dictionary<string, CombatStrategyMode> Stances = new(StringComparer.Ordinal)
	{
		["standard"] = CombatStrategyMode.StandardMelee, ["defend"] = CombatStrategyMode.FullDefense,
		["ward"] = CombatStrategyMode.Ward, ["clinch"] = CombatStrategyMode.Clinch
	};
	internal static IEnumerable<string> StanceKeys => Stances.Keys;

	internal static bool IsFightReviewTool(string tool) =>
		NpcCapabilityRegistry.Find(tool)?.Native?.Fight == NpcFightAccess.Review;

	private bool CanManageFight() => CombatEnabled && _fight is not null && ReferenceEquals(_fight, _npc.Combat) &&
		_fight.Combatants.Contains(_npc) && _npc.Movement is null && _npc.CombatSettings is not null;

	private string FightStatus()
	{
		var visible = _targets.Values.Where(e => e.Entity is ICharacter fighter && e.Kind == "character" &&
			ReferenceEquals(fighter.Combat, _fight) && StillPerceivable(e)).Select(e =>
			$"{Bound(e.Name)}{(ReferenceEquals(e.Entity, _npc.CombatTarget) ? " (your target)" : "")}" +
			(ReferenceEquals(((ICharacter)e.Entity).CombatTarget, _npc) ? " (targeting you)" : ""));
		var stamina = _npc.Body.MaximumStamina > 0
			? $"{Math.Clamp(_npc.Body.CurrentStamina / _npc.Body.MaximumStamina, 0.0, 1.0):P0}" : "unknown";
		return $"You are {(_npc.MeleeRange ? "in melee" : "at range")}. Stamina {stamina}. " +
			$"Current strategy: {_npc.CombatStrategyMode.DescribeEnum()}. Visible combatants: {string.Join(", ", visible.DefaultIfEmpty("none"))}.";
	}

	private bool CanChangeStance() => _npc.MeleeRange && _npc.CombatStrategyMode != CombatStrategyMode.Flee &&
		ReferenceEquals(_npc.CombatTarget, _opponent) && _npc.CombatStrategyMode == _observedStrategy;

	private IEnumerable<string> AvailableStances() => !CanChangeStance() ? [] :
		StanceKeys.Where(key => CombatModule.CanSelectMeleeStance(_npc, Stances[key]));

	private string StrategyList() =>
		$"Current strategy: {_npc.CombatStrategyMode.DescribeEnum()}. Stances available now: " +
		string.Join(", ", AvailableStances().DefaultIfEmpty("none")) + ".";

	private NpcToolOutcome SetStrategy(string key)
	{
		if (!AvailableStances().Contains(key)) return NpcToolOutcome.Refused("That stance is unavailable or your strategy changed.");
		return CombatModule.TrySelectMeleeStance(_npc, Stances[key])
			? NpcToolOutcome.Success($"You adopted {_npc.CombatStrategyMode.DescribeEnum()} for this fight.")
			: NpcToolOutcome.Refused("Your stance did not change as requested.");
	}

	private bool CanSwitchTo(Target entry) => _fight is not null && entry.Kind == "character" && entry.Entity is ICharacter other &&
		ReferenceEquals(_npc.CombatTarget, _opponent) && !ReferenceEquals(other, _opponent) &&
		ReferenceEquals(other.Combat, _fight) && ReferenceEquals(other.CombatTarget, _npc) &&
		other.State.IsAble() && !other.IsHelpless && !other.State.HasFlag(CharacterState.Stasis) && other.Movement is null &&
		!_npc.IsAlly(other) && StillPerceivable(entry) && _npc.GetProximity(other) != Proximity.Unapproximable &&
		!_npc.CombinedEffectsOfType<IEffect>().Any(x => x.IsBlockingEffect("general") || x.IsBlockingEffect("aim")) &&
		_npc.CanEngage(other);

	private NpcToolOutcome SwitchTarget(string handle)
	{
		if (!_switchTargets.Contains(handle) || !_targets.TryGetValue(handle, out var entry) || !CanSwitchTo(entry))
			return NpcToolOutcome.Refused("That opponent is no longer available.");
		var other = (ICharacter)entry.Entity;
		bool StillAuthorised() => NpcAgentRuntime.HasCombatAuthority(_npc, _ai) && Grants("switch_target") &&
			CanManageFight() && ReferenceEquals(other.Combat, _fight) && StillPerceivable(entry) && !_npc.IsAlly(other) &&
			ReferenceEquals(other.CombatTarget, _npc) && CommandExecutionAuthority.IsCurrent(other, false) &&
			(ReferenceEquals(_npc.CombatTarget, other) && CommandExecutionScope.HasCommitted || CanSwitchTo(entry));
		using var execution = CommandExecutionScope.EnterIndependentPhysicalOperation(_npc, StillAuthorised);
		if (!CommandExecutionScope.TryContinue(_npc)) return NpcToolOutcome.Refused("The fight or your authority changed.");
		if (!_fight!.Friendly && !_npc.IsLawfulEnforcementActionAgainst(other, CrimeTypes.Assault) &&
			CrimeExtensions.HandleCrimesAndLawfulActing(_npc, CrimeTypes.Assault, other))
			return NpcToolOutcome.Refused("Your lawful-action setting prevented switching targets.");
		return _npc.Engage(other) && ReferenceEquals(_npc.CombatTarget, other) && ReferenceEquals(_npc.Combat, _fight)
			? NpcToolOutcome.Success($"You are now fighting {Bound(other.HowSeen(_npc))}.")
			: NpcToolOutcome.Refused("Native combat did not confirm the target switch.");
	}

	private bool NearbyVisitor(Target entry) => entry.Kind == "character" && entry.Entity is ICharacter visitor &&
		visitor != _npc && visitor.IsPlayerCharacter && visitor.State.IsAble() && !visitor.IsHelpless &&
		!visitor.State.HasFlag(CharacterState.Stasis) && visitor.Movement is null && visitor.Combat is null &&
		_npc.Movement is null && _npc.Combat is null && StillPerceivable(entry) && visitor.CanSee(_npc) &&
		_npc.GetProximity(visitor) != Proximity.Unapproximable;

	private bool CanWarn(Target entry) => CombatEnabled && (_ai.WarnToLeaveRoom || _ai.WatchedItemPrototypeIds.Count > 0) && NearbyVisitor(entry) &&
		NpcAgentRuntime.For(_npc.Gameworld).CurrentWarning(_npc, _ai) is null;

	private bool CanAttack(Target entry)
	{
		if (!CombatEnabled || !_ai.EmbodiedTools.Contains("warn") || _warning is null ||
		    !ReferenceEquals(entry.Entity, _warning.Visitor) || !NearbyVisitor(entry)) return false;
		var runtime = NpcAgentRuntime.For(_npc.Gameworld);
		return ReferenceEquals(runtime.CurrentWarning(_npc, _ai), _warning) && runtime.GracePassed(_warning) &&
			NpcAgentRuntime.WarningUnheeded(_npc, _warning) &&
			!_npc.CombinedEffectsOfType<IEffect>().Any(x => x.IsBlockingEffect("general") || x.IsBlockingEffect("aim")) &&
			_npc.CanEngage(_warning.Visitor);
	}

	private bool ShowWarningContext => Grants("warn") || Grants("engage");
	private object CombatView() => new
	{
		in_combat = _fight is not null,
		in_melee = _fight is not null && _npc.MeleeRange,
		withdraw_targets = _fight is not null && Grants("withdraw") ? WithdrawTargets().ToArray() : null,
		action_pending = _fight is not null && Grants("withdraw") && _npc.AffectedBy<ISelectedCombatAction>(),
		current_strategy = _fight is not null && (Grants("combat_status") || Grants("list_strategies") || Grants("set_strategy"))
			? _npc.CombatStrategyMode.DescribeEnum() : null,
		available_stances = _fight is not null && Grants("set_strategy") ? AvailableStances().ToArray() : null,
		switch_targets = _fight is not null && Grants("switch_target") ? _switchTargets.ToArray() : null,
		warning_boundary = !ShowWarningContext ? null : _ai.WarnToLeaveRoom ? "leave this room" : "put down protected items or leave",
		opponent = _opponent is ICharacter opponent && _npc.CanSee(opponent) ? Bound(opponent.HowSeen(_npc)) : null,
		truce_offered = Grants("truce") && _opponent is ICharacter foe && _npc.CanSee(foe) && foe.EffectsOfType<ICombatTruceEffect>().Any(),
		returned_item = _returned is null ? null : Bound(_returned.HowSeen(_npc)),
		visitors = !ShowWarningContext && !Grants("stand_down") ? null :
			_targets.Values
				.Where(entry => entry.Kind == "character" && entry.Entity is ICharacter { IsPlayerCharacter: true })
				.Select(entry => new
				{
					target = entry.Handle,
					warned = ReferenceEquals(entry.Entity, _warning?.Visitor),
					holding_protected_item = NpcAgentRuntime.HoldsProtectedItem(_npc, (ICharacter)entry.Entity, _ai),
					can_engage = Grants("engage") && CanAttack(entry)
				})
				.ToArray()
	};

	private NpcToolOutcome Warn(Target entry, string text)
	{
		if (!CanWarn(entry) || !Regex.IsMatch(text, @"\A[\p{L}\p{N} ,.'!?\-]{1,160}\z") || string.IsNullOrWhiteSpace(text))
			return NpcToolOutcome.Refused("A warning needs a visible visitor and a short, plain gesture.");
		var visitor = (ICharacter)entry.Entity;
		var demand = _ai.WarnToLeaveRoom ? "leave this place" : "back away";
		var output = new EmoteOutput(new Emote("@ " + text.Trim().TrimEnd('.', '!', '?') + $", warning $0 to {demand}.", _npc, visitor),
			flags: OutputFlags.SuppressObscured);
		if (!output.ShouldSee(visitor)) return NpcToolOutcome.Refused("The visitor cannot perceive your warning.");
		_npc.OutputHandler.Handle(output);
		NpcAgentRuntime.For(_npc.Gameworld).Warned(_npc, visitor, _ai);
		return NpcToolOutcome.Success($"You warned {Bound(visitor.HowSeen(_npc))} to {demand}.");
	}

	private NpcToolOutcome Engage(Target entry)
	{
		if (!CanAttack(entry)) return NpcToolOutcome.Refused("The warned visitor is no longer eligible for engagement.");
		var visitor = (ICharacter)entry.Entity;
		// Engagement fires synchronous events before it joins either body. Those events may change the room,
		// possessions or AI authority. Once committed, allow the normal transition through one joined body.
		bool StillAuthorised() => NpcAgentRuntime.HasCombatAuthority(_npc, _ai) && CombatEnabled &&
			_ai.EmbodiedTools.Contains("warn") && _ai.EmbodiedTools.Contains("engage") &&
			(!_routine || _ai.Thinking.RoutineTools.Contains("engage")) &&
			ReferenceEquals(_npc.Location, _warning!.Room) && _npc.RoomLayer == _warning.Layer &&
			CommandExecutionAuthority.IsCurrent(visitor, false) && StillPerceivable(entry) &&
			visitor.State.IsAble() && !visitor.IsHelpless && visitor.Movement is null && _npc.Movement is null &&
			_npc.GetProximity(visitor) != Proximity.Unapproximable &&
			(CommandExecutionScope.HasCommitted
				? visitor.Combat is null || ReferenceEquals(visitor.Combat, _npc.Combat)
				: _npc.Combat is null && visitor.Combat is null && ReferenceEquals(NpcAgentRuntime.For(_npc.Gameworld).CurrentWarning(_npc, _ai), _warning) &&
				  NpcAgentRuntime.WarningUnheeded(_npc, _warning));
		using var execution = CommandExecutionScope.EnterIndependentPhysicalOperation(_npc, StillAuthorised);
		if (!CommandExecutionScope.TryContinue(_npc)) return NpcToolOutcome.Refused("The combat participants or your authority changed.");
		if (!_npc.IsLawfulEnforcementActionAgainst(visitor, CrimeTypes.Assault) &&
		    CrimeExtensions.HandleCrimesAndLawfulActing(_npc, CrimeTypes.Assault, visitor))
			return NpcToolOutcome.Refused("Your lawful-action setting prevented the attack.");
		if (!_npc.Engage(visitor) || _npc.Combat is null || !ReferenceEquals(_npc.Combat, visitor.Combat))
			return NpcToolOutcome.Refused("Native combat did not establish the engagement.");
		NpcAgentRuntime.For(_npc.Gameworld).MetInCombat(_ai, _npc, visitor, _warning!.Subject);
		return NpcToolOutcome.Success("Engaged the warned visitor in combat.");
	}

	private bool CanStandDown() => CombatEnabled && _returned is not null && _opponent is ICharacter opponent &&
		ReferenceEquals(_returned, NpcAgentRuntime.For(_npc.Gameworld).ReturnedToGuard(_ai, _npc, opponent)) &&
		_fight is SimpleMeleeCombat melee && melee.CanStandDownAgainst(_npc, opponent);

	private NpcToolOutcome StandDown()
	{
		if (!CanStandDown()) return NpcToolOutcome.Refused("The concession or the opposition has changed.");
		return ((SimpleMeleeCombat)_fight!).StandDownAgainst(_npc, (ICharacter)_opponent!)
			? NpcToolOutcome.Success("The item is back. You stood down and left the fight.")
			: NpcToolOutcome.Refused("You remain opposed.");
	}

	private bool CanSeekTruce() => CombatEnabled && _fight is not null && ReferenceEquals(_npc.Combat, _fight) &&
		ReferenceEquals(_npc.CombatTarget, _opponent) && !_npc.EffectsOfType<ICombatTruceEffect>().Any() && _npc.CanTruce();

	private NpcToolOutcome SeekTruce()
	{
		if (!CanSeekTruce()) return NpcToolOutcome.Refused("The fight or your ability to seek a truce has changed.");
		_fight!.TruceRequested(_npc);
		if (_npc.Combat is null) return NpcToolOutcome.Success("You left combat.");
		if (_npc.EffectsOfType<ICombatTruceEffect>().Any()) return NpcToolOutcome.Success("You offered a truce; combat continues until the opposition agrees.");
		if (_npc.CombatTarget != _opponent) return NpcToolOutcome.Success("The opposition has changed after your truce request.");
		return NpcToolOutcome.Refused("Combat continues. No standing truce was observed.");
	}
}
