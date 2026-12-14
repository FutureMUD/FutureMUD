#nullable enable
using System.Runtime.CompilerServices;
using MudSharp.Combat;
using MudSharp.Construction;
using MudSharp.GameItems;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcAgentRuntime
{
	internal sealed record Warning(AIControlledAI Definition, ICharacter Visitor, object Visit, IRoom Room, RoomLayer Layer,
		DateTime MayEngage, DateTime Expires, long? Subject);
	private readonly ConditionalWeakTable<ICharacter, Warning> _warnings = new();
	private readonly ConditionalWeakTable<ICharacter, object> _visits = new();
	private sealed class CombatReviews(ICombat combat)
	{
		internal readonly ICombat Combat = combat;
		internal readonly Dictionary<string, DateTime> Next = [];
		internal ICharacter? Opponent;
		internal IRoom? Origin;
		internal RoomLayer Layer;
		internal readonly HashSet<IGameItem> ProtectedItems = new(ReferenceEqualityComparer.Instance);
		internal IGameItem? Returned;
	}
	private readonly ConditionalWeakTable<ICharacter, CombatReviews> _combatReviews = new();
	// Bound this self-originated wake to the actual fight, even if its
	// participants change targets or their ordinary review cache is cleared.
	private readonly ConditionalWeakTable<ICombat, HashSet<long>> _disengagementReviews = new();

	internal Warning? CurrentWarning(ICharacter npc, AIControlledAI ai)
	{
		if (!_warnings.TryGetValue(npc, out var w) || !ReferenceEquals(w.Definition, ai) || Now >= w.Expires ||
		    npc.Location != w.Room || npc.RoomLayer != w.Layer || w.Visitor.Location != w.Room || w.Visitor.RoomLayer != w.Layer ||
		    !_visits.TryGetValue(w.Visitor, out var visit) || !ReferenceEquals(visit, w.Visit)) return null;
		return w;
	}

	internal bool GracePassed(Warning warning) => Now >= warning.MayEngage;

	internal static bool HasCombatAuthority(ICharacter npc, AIControlledAI ai) =>
		ai.EmbodiedEnabled && ReferenceEquals(Definition(npc), ai) && Present(npc, null, ai, npc.Combat) && For(npc.Gameworld).Policy.IsActive;

	internal void Warned(ICharacter npc, ICharacter visitor, AIControlledAI ai)
	{
		var warning = new Warning(ai, visitor, _visits.GetValue(visitor, _ => new object()), npc.Location,
			npc.RoomLayer, Now.AddSeconds(10), Now + ai.SessionTimeout,
			RemembersEncounters(ai) ? NpcAgentSpeech.RecognisedSubjectId(npc, visitor) : null);
		_warnings.AddOrUpdate(npc, warning);
		// One follow-up only. Yielding, departing or losing sight cancels it without a provider call.
		if (_queue.Count >= 128 || !ai.EmbodiedTools.Contains("engage")) return;
		var text = ai.WarnToLeaveRoom ? "The visitor you warned to leave is still here." : "The visitor you warned is still holding a protected item.";
		var turn = new Turn(ai, npc, null, false, text,
			warning.MayEngage, warning.MayEngage + ai.DecisionDeadline, null, "combat", ++_nextTurn) { WarningReview = warning };
		EnqueueTurn(turn);
		Trace(turn, "Queued", "Review the visitor's response after ten seconds.");
	}

	internal static bool HoldsProtectedItem(ICharacter npc, ICharacter visitor, AIControlledAI ai) =>
		visitor.Body.ItemsInHands.Any(item => !item.Deleted && !item.Destroyed && ai.WatchedItemPrototypeIds.Contains(item.Prototype.Id) && npc.CanSee(item));

	internal static bool WarningUnheeded(ICharacter npc, Warning warning) =>
		warning.Definition.WarnToLeaveRoom || HoldsProtectedItem(npc, warning.Visitor, warning.Definition);

	internal void MetInCombat(AIControlledAI ai, ICharacter npc, ICharacter opponent, long? recognised)
	{
		if (npc.Combat is not { } fight || !ReferenceEquals(opponent.Combat, fight) || !opponent.IsPlayerCharacter ||
		    !ReferenceEquals(Definition(npc), ai) || !Present(npc, opponent, ai, fight) || !npc.CanSee(opponent) ||
		    !Policy.IsActive) return;
		var state = FightState(npc, fight);
		if (ReferenceEquals(state.Opponent, opponent)) return;
		RememberEncounter(npc, ai, opponent, recognised, FightMemoryKey, "You have fought this visitor.");
		// Another attacker joining the melee cannot replace the cache owner's evidence for its current target.
		if (npc.CombatTarget is not null && !ReferenceEquals(npc.CombatTarget, opponent)) return;
		state.Opponent = opponent;
		state.Origin = npc.Location;
		state.Layer = npc.RoomLayer;
		state.Returned = null;
		state.ProtectedItems.Clear();
		if (ai.EmbodiedTools.Contains("stand_down"))
			state.ProtectedItems.UnionWith(opponent.Body.ItemsInHands.Where(x =>
				ai.WatchedItemPrototypeIds.Contains(x.Prototype.Id) && npc.CanSee(x)).Take(16));
	}

	private CombatReviews FightState(ICharacter npc, ICombat fight)
	{
		if (!_combatReviews.TryGetValue(npc, out var state) || !ReferenceEquals(state.Combat, fight))
			_combatReviews.AddOrUpdate(npc, state = new CombatReviews(fight));
		return state;
	}

	private void ObservedCombatItem(AIControlledAI ai, ICharacter npc, ICharacter opponent, IGameItem item, bool taken)
	{
		if (!_combatReviews.TryGetValue(npc, out var state) || state.Combat != npc.Combat ||
		    state.Opponent != opponent || npc.CombatTarget != opponent || state.Origin != npc.Location ||
		    state.Layer != npc.RoomLayer || !Policy.IsActive) return;
		if (taken)
		{
			state.Returned = null;
			if (state.ProtectedItems.Count < 16) state.ProtectedItems.Add(item);
		}
		else if (state.ProtectedItems.Contains(item)) state.Returned = item;
	}

	internal IGameItem? ReturnedToGuard(AIControlledAI ai, ICharacter npc, ICharacter opponent)
	{
		if (!_combatReviews.TryGetValue(npc, out var state) || state.Returned is not { } item ||
		    npc.Combat != state.Combat || opponent.Combat != state.Combat || npc.CombatTarget != opponent ||
		    state.Opponent != opponent || state.Origin != npc.Location || state.Layer != npc.RoomLayer ||
		    opponent.Location != npc.Location || opponent.RoomLayer != npc.RoomLayer || !npc.CanSee(opponent) ||
		    item.Location != npc.Location || item.RoomLayer != npc.RoomLayer || item.Deleted || item.Destroyed ||
		    !npc.CanSee(item) || !ai.WatchedItemPrototypeIds.Contains(item.Prototype.Id) ||
		    HoldsProtectedItem(npc, opponent, ai)) return null;
		return item;
	}

	private bool ValidWarningReview(Turn t) => t.WarningReview is not { } w ||
		ReferenceEquals(w, CurrentWarning(t.Npc, t.AI)) && (Now < w.MayEngage ||
			t.Npc.CanSee(w.Visitor) && WarningUnheeded(t.Npc, w));

	// A range or opponent change can be undone between ticks or during a provider call.
	// Live characters increment this native version even when the original state is restored.
	internal static long CombatVersion(ICharacter actor) => (actor as PerceiverItem)?.CombatMutationVersion ?? 0;

	private static bool MayReviewDisengagement(AIControlledAI ai, ICharacter npc) =>
		ai.EmbodiedWakeOnDisengage && ai.EmbodiedEnabled && ai.ThinkingEnabled && ai.Thinking.Route("combat") != "off" &&
		ai.EmbodiedTools.Contains("withdraw") && npc.Combat is { Friendly: false } && !npc.MeleeRange && npc.Movement is null;

	internal static bool ReviewDisengagement(AIControlledAI ai, ICharacter npc, ICombat fight) =>
		ReferenceEquals(npc.Combat, fight) && MayReviewDisengagement(ai, npc) &&
		CombatReview(ai, npc, "disengaged", "You broke away from melee. The fight continues at range.");

	internal static bool CombatReview(AIControlledAI ai, ICharacter npc, string cause, string message)
	{
		if (npc.Combat is not { } fight || !ai.EmbodiedTools.Any(NpcEmbodiedTools.IsFightReviewTool) || !ai.ThinkingEnabled ||
		    ai.Thinking.Route("combat") == "off" || !ReferenceEquals(Definition(npc), ai) || !Present(npc, null, ai, fight)) return false;
		var r = For(npc.Gameworld);
		if (!r.Policy.IsActive || r.Now < r._backoffUntil || r._queue.Count >= 128) return false;
		var reviews = r.FightState(npc, fight);
		if (reviews.Next.GetValueOrDefault(cause) > r.Now) return false;
		var disengaged = cause == "disengaged";
		if (disengaged && (!MayReviewDisengagement(ai, npc) || !r._disengagementReviews.GetOrCreateValue(fight).Add(Id(npc))))
			return false;
		reviews.Next[cause] = r.Now + (cause == "periodic" ? ai.WakeInterval : TimeSpan.FromSeconds(10));
		// A changed encounter supersedes an earlier impression. A heartbeat never interrupts a pending decision.
		bool SameFight(Turn t) => ReferenceEquals(t.Npc, npc) && ReferenceEquals(t.Fight, fight);
		if (cause == "periodic" && (r._queue.Any(SameFight) || r._running.Any(f => SameFight(f.Turn)))) return false;
		r.Discard(SameFight, "New combat observation");
		var turn = new Turn(ai, npc, null, false, message, r.Now + ai.DebounceWindow, r.Now + ai.DecisionDeadline,
			null, "combat", ++r._nextTurn)
		{
			Fight = fight,
			DisengagementVersion = disengaged ? CombatVersion(npc) : null
		};
		r.EnqueueTurn(turn);
		r.Trace(turn, "Queued", message);
		return true;
	}
}
