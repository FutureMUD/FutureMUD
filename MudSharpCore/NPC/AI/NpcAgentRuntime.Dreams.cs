#nullable enable
using System.Text.Json;
using System.Text.Json.Nodes;
using MudSharp.Accounts;
using MudSharp.Effects.Concrete;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcAgentRuntime
{
	private static AnimalAI? SleepHelper(INPC npc)
	{
		var helpers = npc.AIs.OfType<AnimalAI>().Take(2).ToArray();
		return helpers.Length == 1 && npc.GroupAI is null ? helpers[0] : null;
	}

	// The marker owns waking even if the builder detaches the helper or turns the feature off.
	internal static bool ReleaseScheduledSleep(INPC npc, long aiId)
	{
		if (npc.State != CharacterState.Sleeping || npc.IsPlayerCharacter || npc.PermissionLevel != PermissionLevel.NPC ||
		    npc.AffectedBy<INoWakeEffect>() || npc.AffectedBy<IPauseAIEffect>() || npc.AffectedBy<IPossessedBodyEffect>() ||
		    npc.AffectedBy<ILiveBodyPossessionEffect>() || npc.AffectedBy<PerformanceClaimEffect>() ||
		    !CommandExecutionAuthority.IsCurrent(npc, false)) return false;
		if (Definition(npc) is { DreamingEnabled: true, EmbodiedEnabled: true, IsActive: true } ai && ai.Id == aiId &&
		    ai.AllowedRoomIds.Contains(npc.Location.Id) && WorldPolicy(npc.Gameworld).IsActive &&
		    SleepHelper(npc)?.ScheduledSleepApplies(npc) == true) return false;
		npc.Awaken();
		// Awaken also clears any remaining native sleep effects after the state transition.
		NpcEmbodiedIntentEffect.For(npc, aiId)?.RefreshSavedEffect();
		return true;
	}

	internal static bool SleepTick(AIControlledAI ai, INPC npc)
	{
		if (!ai.DreamingEnabled || !ai.EmbodiedEnabled || !ReferenceEquals(Definition(npc), ai) ||
		    SleepHelper(npc) is not { } animal || !Present(npc, null, ai, sleeping: npc.State.IsAsleep()) ||
		    npc.InstanceId <= 0 || !WorldPolicy(npc.Gameworld).IsActive || !CommandExecutionAuthority.IsCurrent(npc, false) ||
		    npc.AffectedBy<AnimalHuntEffect>()) return false;
		var runtime = For(npc.Gameworld);
		var episode = npc.EffectsOfType<NpcAnimalSleepEffect>().FirstOrDefault(x => x.AiId == ai.Id);
		if (!npc.State.IsAsleep())
		{
			if (episode is not null) npc.RemoveEffect(episode);
			// A conventional AnimalAI owns its own bedtime. In embodied control only its
			// sleep utility is called, with the normal needs, refuge and posture checks.
			if (!animal.Hunting.EmbodiedControl || !animal.TryScheduledSleep(npc)) return false;
			if (!npc.State.IsAsleep()) return true;
		}
		if (!animal.ScheduledSleepApplies(npc))
		{
			if (episode is not null) ReleaseScheduledSleep(npc, ai.Id);
			return npc.State.IsAsleep();
		}
		if (episode is not null) return true;
		var intent = Intent(npc, ai);
		var sleep = new NpcAnimalSleepEffect(npc, ai.Id);
		npc.AddEffect(sleep, TimeSpan.FromMinutes(1));
		// Reserve before submission. A timeout, shutdown or empty review consumes this
		// sleep's opportunity. Waking removes this exact instance, invalidating late replies.
		try
		{
			var level = "legacy";
			if (ai.ThinkingEnabled) level = ai.Thinking.Level("reasoning", runtime.Policy, ai.Tier).Enabled ? "reasoning" : "routine";
			var memories = runtime.DreamCandidates(ai, npc, intent, level);
			if (memories.Count == 0 || runtime._queue.Count >= 128 || runtime._queue.Count(x => ReferenceEquals(x.Npc, npc)) >= 8 ||
			    level == "routine" && !ai.Thinking.Level(level, runtime.Policy, ai.Tier).Enabled)
			{
				intent.SaveDream(memories.Count == 0 ? "No eligible experiences this sleep." : "Review unavailable this sleep.");
				return true;
			}
			intent.SaveDream($"Reserved one review of {memories.Count} experiences.");
			var turn = new Turn(ai, npc, null, false, "", runtime.Now, runtime.Now + ai.DecisionDeadline,
				null, "dream", ++runtime._nextTurn) { Level = level, Protocol = null, Sleep = sleep, DreamMemories = memories };
			runtime.EnqueueTurn(turn);
			runtime.Trace(turn, "Dream queued", $"{memories.Count} experiences");
		}
		catch (Exception ex)
		{
			runtime.Journal(npc, ai).Add(runtime.Now, 0, "Dream unavailable", ex.GetType().Name);
		}
		return true;
	}

	private static bool ValidDream(Turn t) => t.Sleep is null || t.Npc is INPC npc && t.AI.DreamingEnabled &&
		npc.EffectsOfType<NpcAnimalSleepEffect>().Contains(t.Sleep) && SleepHelper(npc)?.ScheduledSleepApplies(npc) == true &&
		CommandExecutionAuthority.IsCurrent(npc, false);

	private List<NpcDreamMemory> DreamCandidates(AIControlledAI ai, ICharacter npc, NpcEmbodiedIntentEffect intent, string level)
	{
		var candidates = intent.Resources.DreamMemories(ai.AllowedRoomIds, ai.ResourceMemoryLimit, Now, ai.EmbodiedTools.Contains("move")).ToList();
		// Routine-only animals can consolidate spatial experience. Private encounter
		// and general notes retain their normal deep-memory access boundary.
		if (level == "routine" || !ai.CharacterMemoryEnabled && !ai.GeneralMemoryEnabled) return candidates;
		var notes = NpcAgentStore.DreamNotes(ai.Id, Id(npc), ai.CharacterMemoryEnabled, ai.GeneralMemoryEnabled, _references.Fingerprints(ai));
		var subjects = new Dictionary<long, int>();
		foreach (var note in notes.Where(x => NpcMemorySelection.MayReview(x, RemembersEncounters(ai), RemembersHandoffs(ai))))
		{
			var scope = "general experience";
			if (note.SubjectId is { } subject)
			{
				if (!subjects.ContainsKey(subject)) subjects[subject] = subjects.Count + 1;
				scope = $"encounter with individual {subjects[subject]}";
			}
			candidates.Add(new($"n{candidates.Count + 1}", $"{scope} ({note.Title[..Math.Min(40, note.Title.Length)]}): {note.Text[..Math.Min(200, note.Text.Length)]}", true, note));
		}
		return candidates;
	}

	private static BinaryData PrepareDream(Turn t, string model, string effort, int output)
	{
		var context = JsonSerializer.Serialize(new
		{
			free_lasting_journey_slots = NpcEmbodiedIntentEffect.For(t.Npc, t.AI.Id)!.Resources.FreeJourneySlots,
			experiences = t.DreamMemories.Select(x => new { id = x.Handle, experience = x.Experience, lasting = x.Lasting })
		});
		const string schemaText = """{"type":"object","properties":{"retain":{"type":"array","items":{"type":"string"}},"forget":{"type":"array","items":{"type":"string"}}},"required":["retain","forget"],"additionalProperties":false}""";
		var schema = JsonNode.Parse(schemaText)!.AsObject();
		foreach (var key in new[] { "retain", "forget" })
			schema["properties"]![key]!["items"]!["enum"] = JsonSerializer.SerializeToNode(t.DreamMemories.Select(x => x.Handle));
		return NpcAgentProtocol.StructuredRequest(model, effort, output, t.AI.RenderInstructions(NpcInstructionSection.Dream, 0),
			context, "npc_dream", schema);
	}

	internal static Dictionary<string, bool>? DreamDecision(string? body, IReadOnlyList<NpcDreamMemory> offered)
	{
		if (body is null) return null;
		try
		{
			using var json = JsonDocument.Parse(body);
			var root = json.RootElement;
			if (root.ValueKind != JsonValueKind.Object || root.EnumerateObject().Count() != 2) return null;
			var decisions = new Dictionary<string, bool>(StringComparer.Ordinal);
			foreach (var key in new[] { "retain", "forget" })
			{
				if (!root.TryGetProperty(key, out var values) || values.ValueKind != JsonValueKind.Array) return null;
				foreach (var item in values.EnumerateArray())
					if (item.ValueKind != JsonValueKind.String || item.GetString() is not { } id ||
					    !offered.Any(x => x.Handle == id) || !decisions.TryAdd(id, key == "retain")) return null;
			}
			return decisions;
		}
		catch (JsonException) { return null; }
	}

	private void FinishDream(Turn t, JsonElement response)
	{
		var intent = Intent(t.Npc, t.AI);
		var choices = DreamDecision(NpcAgentProtocol.Output(response), t.DreamMemories);
		if (choices is null) { Fail(t, "Invalid dream review"); return; }
		var current = DreamCandidates(t.AI, t.Npc, intent, t.Level);
		var chosen = t.DreamMemories.Where(x => choices.ContainsKey(x.Handle)).ToArray();
		if (chosen.Any(x => !current.Any(y => Equals(y.Evidence, x.Evidence) && y.Lasting == x.Lasting)))
		{
			Fail(t, "Dream evidence changed");
			return;
		}
		if (!intent.Resources.FitsJourneyMemory(chosen.Select(x => (x, choices[x.Handle]))))
		{
			Fail(t, "Selected lasting journeys exceed this body's capacity");
			return;
		}
		var forgotten = chosen.Where(x => !choices[x.Handle]).Select(x => x.Evidence).OfType<NpcAgentMemoryNote>().ToArray();
		var kept = choices.Count(x => x.Value);
		var status = $"Retained {kept}, forgot {choices.Count - kept}, left {t.DreamMemories.Count - choices.Count} unchanged.";
		try
		{
			intent.Resources.CommitDream(chosen.Select(x => (x, choices[x.Handle])), () =>
				intent.SaveDream(status, () => NpcAgentStore.StageDreamDeletions(t.AI.Id, Id(t.Npc), forgotten)));
		}
		catch
		{
			intent.RefreshSavedEffect();
			throw;
		}
		Trace(t, "Dream consolidated", status);
	}
}
