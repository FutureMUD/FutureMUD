#nullable enable
using System.Runtime.CompilerServices;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcAgentRuntime
{
	private sealed record TerritoryStimulus(IRoom Origin, RoomLayer Layer, long? Prototype, Watch? Watch, ICharacter? Visitor = null, bool Handoff = false)
	{
		public bool Valid(ICharacter npc, AIControlledAI ai)
		{
			if (!ai.ThinkingEnabled || !ReferenceEquals(npc.Location, Origin) || npc.RoomLayer != Layer) return false;
			if (Prototype.HasValue) return ai.Thinking.Route(Handoff ? "handoff" : "item") != "off" && ai.WatchedItemPrototypeIds.Contains(Prototype.Value);
			return Watch is not null && ai.Thinking.Route("watch") != "off" && WatchActive(ai, npc, Watch);
		}
	}

	private readonly ConditionalWeakTable<ICharacter, NpcAgentRoomConversation> _territory = new();
	private static bool TerritoryEnabled(AIControlledAI ai) => ai.ThinkingEnabled && ai.EmbodiedEnabled &&
		(ai.WatchedItemPrototypeIds.Count > 0 && (ai.Thinking.Route("item") != "off" || ai.Thinking.Route("handoff") != "off") ||
		 ai.EmbodiedTools.Contains("watch") && ai.Thinking.Route("watch") != "off");

	internal static void ObservedItem(AIControlledAI ai, ICharacter observer, ICharacter actor, IGameItem item, bool taken)
	{
		if (!actor.IsPlayerCharacter || actor == observer || !ReferenceEquals(Definition(observer), ai) ||
		    !ai.EmbodiedEnabled || !ai.ThinkingEnabled || ai.Thinking.Route("item") == "off" ||
		    !ai.WatchedItemPrototypeIds.Contains(item.Prototype.Id) || !Present(observer, actor, ai, observer.Combat) ||
		    !observer.CanSee(actor) || !observer.CanSee(item) || item.Deleted || item.Destroyed) return;

		var who = Short(actor.HowSeen(observer, colour: false).RawText(), 100);
		var what = Short(item.HowSeen(observer, colour: false).RawText(), 100);
		var runtime = For(observer.Gameworld);
		if (observer.Combat is not null)
		{
			if (ai.EmbodiedTools.Contains("stand_down")) runtime.ObservedCombatItem(ai, observer, actor, item, taken);
			if (!taken && observer.CombatTarget == actor)
				CombatReview(ai, observer, "returned", $"{who} put down {what} during the fight.");
			return;
		}
		if (!taken && !ai.WarnToLeaveRoom && runtime.CurrentWarning(observer, ai) is { } warning &&
		    ReferenceEquals(warning.Visitor, actor) && !HoldsProtectedItem(observer, actor, ai))
		{
			runtime._warnings.Remove(observer);
			runtime.RememberEncounter(observer, ai, actor, warning.Subject, WarningMemoryKey,
				"This visitor put down a protected item after your warning without fighting you.");
		}
		runtime.NoticeTerritory(observer, ai, "item", $"{who} {(taken ? "picked up" : "put down")} {what}.",
			new TerritoryStimulus(observer.Location, observer.RoomLayer, item.Prototype.Id, null, actor));
	}

	// The native watch calls back only after the emission passed the watcher's normal perception check.
	internal static void ObservedWatch(ICharacter watcher, Watch watch, ICharacter source)
	{
		if (!source.IsPlayerCharacter || !ReferenceEquals(source.Location, watch.RoomOwner) ||
		    source.RoomLayer != watcher.RoomLayer || Definition(watcher) is not { } ai ||
		    !ai.EmbodiedEnabled || !ai.ThinkingEnabled || ai.Thinking.Route("watch") == "off" ||
		    !Present(watcher, null, ai) || !WatchActive(ai, watcher, watch) || !watcher.CanSee(source) ||
		    !watch.Observes(RouteSpatialService.Instance.GetEffectiveLocation(source))) return;
		var who = Short(source.HowSeen(watcher, colour: false).RawText(), 100);
		For(watcher.Gameworld).NoticeTerritory(watcher, ai, "watch", $"Through the exit {watch.ExitDescription}, you noticed {who}.",
			new TerritoryStimulus(watcher.Location, watcher.RoomLayer, null, watch));
	}

	private static bool WatchActive(AIControlledAI ai, ICharacter npc, Watch watch) =>
		ai.EmbodiedTools.Contains("watch") && ai.AllowedRoomIds.Contains(watch.RoomOwner.Id) &&
		npc.EffectsOfType<WatchMaster>().Any(m => m.WatchEffects.Contains(watch)) && watch.CanObserveThroughExit();

	private void NoticeTerritory(ICharacter npc, AIControlledAI ai, string wake, string text, TerritoryStimulus stimulus)
	{
		if (!Policy.IsActive || Now < _backoffUntil || npc.Movement is not null) return;
		RecordTerritory(npc, ai, text);
		// Keep the latest state of the scene. An older pending response cannot act on a cache already returned.
		foreach (var flight in _running.Where(f => ReferenceEquals(f.Turn.Npc, npc) && f.Turn.Wake == wake && !f.Turn.Cancelled))
			Cancel(flight);
		var pending = _queue.FirstOrDefault(t => ReferenceEquals(t.Npc, npc) && t.Wake == wake && t.Submissions == 0);
		if (pending is not null)
		{
			pending.Text = text;
			pending.Territory = stimulus;
			Trace(pending, "Coalesced", text);
			return;
		}
		_queue.RemoveAll(t => ReferenceEquals(t.Npc, npc) && t.Wake == wake && t.Submissions > 0);
		if (_queue.Count >= 128) return;
		var turn = new Turn(ai, npc, null, false, text, Now + ai.DebounceWindow, Now + ai.DecisionDeadline, null, wake, ++_nextTurn)
			{ Territory = stimulus };
		_queue.Add(turn);
		Trace(turn, "Queued", $"{wake} → {turn.Level}. {text}");
	}

	private void RecordTerritory(ICharacter npc, AIControlledAI ai, string text)
	{
		if (!_territory.TryGetValue(npc, out var scene) || !scene.Matches(ai.Id, npc.Location.Id, (int)npc.RoomLayer))
		{
			scene = new NpcAgentRoomConversation(ai.Id, npc.Location.Id, (int)npc.RoomLayer);
			_territory.AddOrUpdate(npc, scene);
		}
		scene.Record(Now, 0, text);
	}

	private string[]? RecentTerritoryObservations(Turn t) =>
		TerritoryEnabled(t.AI) && _territory.TryGetValue(t.Npc, out var scene) &&
		scene.Matches(t.AI.Id, t.Npc.Location.Id, (int)t.Npc.RoomLayer) ? scene.Before(Now, t.AI.SessionTimeout, -1) : null;
}
