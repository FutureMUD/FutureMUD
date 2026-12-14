#nullable enable
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.RPG.Knowledge;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	// An observation may contribute targets, a scene field, or both. Capture is ordered and
	// completes before the registry evaluates availability. Never cache a scene on the definition.
	private sealed record SceneModule(string Key, Func<NpcEmbodiedTools, bool> Relevant,
		Func<NpcEmbodiedTools, object?> Describe, Action<NpcEmbodiedTools>? Capture = null);

	// These providers can also be used without constructing an actionable scene. In particular
	// appraisal cannot mint target handles, inspect court files or advance a patrol.
	private sealed record PersonalModule(string Key, Func<AIControlledAI, ICharacter, bool, object?> Describe);

	private static readonly PersonalModule[] PersonalModules =
	[
		new("needs", (_, actor, _) => PerceivedNeeds(actor)),
		new("breathing", (_, actor, _) => PerceivedBreathing(actor)),
		new("known_resources", (ai, actor, _) => KnownResourceView(ai, actor)),
		new("learned_resources", (ai, actor, _) => LearnedResourceView(ai, actor)),
		new("stealth_and_tracking", (ai, actor, routine) => StealthView(ai, actor, routine))
	];

	private static readonly SceneModule[] SceneModules =
	[
		new("targets", _ => true, v => v._viewTargets, v => v.ObserveTargets()),
		new("immediate_supplies", v => v.Grants("eat") || v.Grants("graze") || v.Grants("drink"),
			v => v.ImmediateSupplies()),
		new("companion", v => v._journey is not null, v => v.JourneyView()),
		new("can_stop_activity", v => v._ai.UsesPlanning && v.Grants("stop_activity"),
			v => v.CanStopActivity(), v => v._observedActivity = v.ActivityOwner?.StoppableActivity),
		new("exploration", v => v.Grants("move") && v._ai.ResourceMemoryLimit > 0,
			v => NpcEmbodiedIntentEffect.For(v._npc, v._ai.Id)?.Resources.ExplorationView(v._npc.Location.Id, v._ai.AllowedRoomIds)),
		new("movement_blocked_by_activity", v => v.Grants("move"), v => v.MovementBlockedByActivity()),
		new("last_forage", v => v.Grants("forage") || v.Grants("graze"),
			v => v.Grants("forage") ? v._npc.EffectsOfType<ForageFinding>().FirstOrDefault(x => x.Mind == v._ai)?.Result : null,
			v => v.ObserveLocalYields()),
		new("hunting", v => v.Grants("hunt"), v => v.HuntView()),
		new("combat", v => v.CombatEnabled && v.HasGroup("combat"), v => v.CombatView(), v => v.ObserveCombat()),
		new("position_and_watch", v => v.Grants("position") || v.Grants("watch") || v.Grants("stop_watching"),
			v => v.TerritoryView(), v => v.ObservePostures()),
		new("travel", v => v.TravelGranted, v => v.TravelView(), v => v.ObserveTravel()),
		new("care", v => v.HasGroup("care"), v => v.CareView(), v => v.ObserveCare()),
		new("handling", v => v.HandlingGranted, v => v.HandlingView(), v => v.ObserveHandling()),
		new("fill_options", v => v.Grants("fill"), v => v.FillView(), v => v.ObserveFill()),
		new("inventory_transfers", v => v.Grants("put") || v.Grants("give") || v.Grants("drop"),
			v => v._transfers.Count == 0 ? null : v._transfers, v => v.ObserveTransfers()),
		new("cannot_give_to_speaker", v => v.Grants("give") && v._speaker is not null,
			v => v._blockedGifts.Count > 0 ? v._blockedGifts : null),
		new("known_study_subjects_sample", v => v.Grants("study") || v.Grants("lesson"),
			v => v.Grants("study") ? v._npc.Knowledges.Where(k => k.Learnable.HasFlag(LearnableType.LearnableFromTeacher))
				.Take(8).Select(k => Bound(k.Name)).ToArray() : null, v => v.ObserveLessons()),
		new("court", v => v.HasGroup("court") || v.HasGroup("advocacy"),
			v => v._atBench || v.HasAdvocacy ? v._courtView : null,
			v => { v.ObserveCourt(); v.ObserveAdvocacy(); }),
		new("patrol", v => v.PatrolGranted, v => v.PatrolView(), v => v.ObservePatrol()),
		new("item_assessment", v => v.Grants("callback"), v =>
			v._ai.EmbodiedCallback is { } callback && v.AvailableNow(NpcCapabilityRegistry.Get("callback"))
				? new { name = Bound(callback.FunctionName), predicate = callback.FunctionText.Trim() } : null)
	];

	private static Dictionary<string, object?> PersonalView(AIControlledAI ai, ICharacter npc, bool routine)
	{
		var view = new Dictionary<string, object?>(StringComparer.Ordinal);
		foreach (var module in PersonalModules)
			if (module.Describe(ai, npc, routine) is { } value) view.Add(module.Key, value);
		return view;
	}

	internal static Dictionary<string, object?> AppraisalView(AIControlledAI ai, ICharacter npc,
		NpcResourceRecollections memory, bool periodic)
	{
		var view = PersonalView(ai, npc, false);
		if (periodic && AppraisalExploration(ai, npc, memory) is { } exploration)
			view.Add("exploration", exploration);
		return view;
	}

	private object ObserveScene()
	{
		if (!CanControlHere()) return new { available = Array.Empty<string>(), targets = Array.Empty<object>() };
		var view = PersonalView(_ai, _npc, _routine);
		view.Add("room", Bound(_npc.Location.HowSeen(_npc)));
		if (HasFieldcraft(_ai, _routine))
			_fieldSite = RouteSpatialService.Instance.GetEffectiveLocation(_npc);

		var modules = SceneModules.Where(module => module.Relevant(this)).ToArray();
		foreach (var module in modules) module.Capture?.Invoke(this);
		Offered = Available;
		foreach (var module in modules)
			if (module.Describe(this) is { } value) view.Add(module.Key, value);
		view.Add("available", Offered);
		return view;
	}

	private void ObserveCombat()
	{
		if (_fight is not null && Grants("withdraw")) ObserveWithdrawal();
		if (Grants("stand_down") && _opponent is ICharacter opponent)
			_returned = NpcAgentRuntime.For(_npc.Gameworld).ReturnedToGuard(_ai, _npc, opponent);
		if (Grants("warn") || Grants("engage"))
			_warning = NpcAgentRuntime.For(_npc.Gameworld).CurrentWarning(_npc, _ai);
		if (_fight is not null && Grants("switch_target") && CanManageFight())
			_switchTargets.UnionWith(_targets.Values.Where(CanSwitchTo).Select(entry => entry.Handle));
	}
}
