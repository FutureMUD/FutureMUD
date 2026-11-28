#nullable enable
using System.Text.Json;
using MudSharp.Effects.Concrete;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcAgentRuntime
{
	internal static NpcEmbodiedIntentEffect Intent(ICharacter npc, AIControlledAI ai)
	{
		var effect = NpcEmbodiedIntentEffect.For(npc, ai.Id);
		if (effect is null)
		{
			effect = new NpcEmbodiedIntentEffect(npc, ai.Id);
			npc.AddEffect(effect);
		}
		effect.BindCharacterPlans(ai.ThinkingEnabled);
		return effect;
	}

	internal static void RememberCrossing(AIControlledAI ai, ICharacter npc, MudSharp.Construction.Boundary.IRoomExit exit)
	{
		if (npc.InstanceId <= 0 || !ReferenceEquals(Definition(npc), ai) || !WorldPolicy(npc.Gameworld).IsActive ||
		    !Present(npc, null, ai) || !ReferenceEquals(npc.Location, exit.Destination) ||
		    !ai.AllowedRoomIds.Contains(exit.Origin.Id) || !CommandExecutionAuthority.IsCurrent(npc, false)) return;
		var intent = Intent(npc, ai);
		if (intent.Resources.Cross(exit.Origin.Id, exit.Destination.Id, exit.DescribeFor(npc, false), exit.Exit.Id, npc.Movement))
			intent.RefreshSavedEffect();
	}

	internal static void HuntEnded(ICharacter hunter, long controllerId, string cue)
	{
		if (controllerId > 0 && Definition(hunter) is { ThinkingEnabled: true } ai && ai.Id == controllerId &&
		    ai.EmbodiedTools.Contains("hunt") && ai.Thinking.Route("hunt") != "off")
			Wake(ai, hunter, "hunt", cue: cue);
	}

	internal static void RememberStopped(ICharacter npc, long aiId, MudSharp.Construction.Boundary.IRoomExit exit)
	{
		if (Definition(npc) is not { ResourceMemoryLimit: > 0, IsActive: true, EmbodiedEnabled: true } ai ||
		    ai.Id != aiId || npc.Location != exit.Origin || !ai.AllowedRoomIds.Contains(exit.Origin.Id) ||
		    !ai.AllowedRoomIds.Contains(exit.Destination.Id) || !WorldPolicy(npc.Gameworld).IsActive ||
		    NpcEmbodiedIntentEffect.For(npc, aiId) is not { } intent) return;
		intent.Resources.Stopped(exit.Origin.Id, exit.Destination.Id, exit.Exit.Id, exit.DescribeFor(npc, false));
		intent.RefreshSavedEffect();
	}

	/// <summary>Events are admitted by the definition. Multiple signals for one body coalesce before any API call.</summary>
	internal static void Wake(AIControlledAI ai, ICharacter npc, string wake, ICharacter? entrant = null, string? cue = null)
	{
		if (!ai.EmbodiedEnabled || !ReferenceEquals(Definition(npc), ai) || npc.InstanceId <= 0) return;
		var r = For(npc.Gameworld);
		string? deferred = null;
		if (!Present(npc, null, ai) || npc.Movement is not null) deferred = "Body is ineligible or moving";
		else if (ai.ThinkingEnabled && ai.Thinking.Route(wake) == "off") deferred = "Thinking route is off";
		else if (!r.Policy.IsActive || r.Now < r._backoffUntil) deferred = "World service disabled or in provider backoff";
		else if (r._queue.Count >= 128) deferred = "Queue is full";
		else if (r._queue.Any(ConflictingTurn) || r._running.Any(f => ConflictingTurn(f.Turn)))
			deferred = "Body already has a turn pending";
		bool ConflictingTurn(Turn t) => ReferenceEquals(t.Npc, npc) &&
			(wake == "court" ? t.Wake == wake && t.Text == cue : entrant is null || t.Wake == wake);
		if (deferred is not null)
		{
			r.Journal(npc, ai).Add(r.Now, 0, $"Deferred {wake}", deferred);
			return;
		}
		var intent = Intent(npc, ai);
		var eligibleAfter = entrant is null ? intent.EarliestWakeUtc : intent.EarliestEntryWakeUtc;
		// Seating and receiving the floor are distinct court transitions. An ordinary idle
		// wake just before either should not keep counsel from hearing it.
		if (wake != "court" && r.Now < eligibleAfter)
		{
			r.Journal(npc, ai).Add(r.Now, 0, $"Deferred {wake}", $"Next eligible wake {eligibleAfter:HH:mm:ss} UTC");
			return;
		}
		// Charge admission before submitting. On quota denial or provider outage, the heartbeat remains quiet.
		var interval = ai.WakeInterval > TimeSpan.Zero ? ai.WakeInterval : TimeSpan.FromMinutes(1);
		try
		{
			if (entrant is null) intent.Change(intent.Agenda, intent.NextStep, r.Now + interval);
			else intent.ReserveEntryWake(r.Now + interval);
		}
		catch (Exception)
		{
			r._last[Id(npc)] = "Could not save wake state";
			r.Journal(npc, ai).Add(r.Now, 0, $"Dropped {wake}", r._last[Id(npc)]);
			return;
		}
		var perceived = entrant is null ? cue ?? wake : $"{Short(entrant.HowSeen(npc, colour: false).RawText(), 120)} entered your location.";
		var turn = new Turn(ai, npc, null, false, perceived, r.Now, r.Now + ai.DecisionDeadline, null, wake, ++r._nextTurn)
			{ Entrant = entrant };
		r._queue.Add(turn);
		r.Trace(turn, "Queued", $"{wake} → {turn.Level}");
	}

	private BinaryData PrepareEmbodied(Turn t, string model, string effort, int outputLimit, bool personal, bool general)
	{
		var ai = t.AI;
		t.ObservedRoom = t.Npc.Location;
		t.ObservedLayer = t.Npc.RoomLayer;
		var intent = Intent(t.Npc, ai);
		t.ObservedPlan = PlanSnapshot.Capture(intent);
		if (t.Level != "legacy") PrepareRecall(t, intent);
		if (t.Level == "appraisal") return PrepareAppraisal(t, model, effort, outputLimit, intent);
		var routine = t.Level == "routine";
		var observed = NpcEmbodiedTools.Observe(ai, t.Npc, t.Speaker, _references, routine);
		t.Observed = observed;
		var tools = observed.Available.ToHashSet(StringComparer.Ordinal);
		if (t.Fight is null && ai.SpeakEnabled && ai.EmbodiedTools.Contains("speak") && (!routine || ai.Thinking.RoutineTools.Contains("speak"))) tools.Add("speak");
		tools.Add("wait"); // Declining to act is always possible.
		if (routine) return PrepareRoutine(t, model, effort, outputLimit, intent, observed, tools);
		if (t.Level == "reasoning") tools.Add("plan");
		var memory = t.Level == "reasoning" ? RecallView(t, observed) : null;
		if (CanRememberImpression(t)) tools.Add("remember_impression");
		if (CanSearchMemory(t)) tools.Add("recall_memory");
		using var context = t.Protocol!.Rounds == 0 ? JsonDocument.Parse(MakeContext(t, personal, general)) : null;
		var observation = JsonSerializer.Serialize(new
		{
			wake = t.Speaker is null ? t.Text : "someone spoke",
			intent = t.Level == "legacy" ? new { goal = intent.Agenda, next_step = intent.NextStep, last_outcome = intent.LastOutcome } : null,
			plans = t.Level == "reasoning" ? PlanView(t.Level, intent) : null,
			interaction = InteractionContext(t),
			recent_room_remarks = RecentRoomRemarks(t),
			recent_territory_observations = RecentTerritoryObservations(t),
			memory,
			thinking = t.Level == "reasoning" ? new { mood = CurrentMood(t, intent), instruction = intent.Instruction,
				last_outcome = intent.LastOutcome, plan_outcome = intent.PlanOutcome, trigger = t.Wake, handoff = t.Handoff } : null,
			scene = observed.View,
			groups = tools.Select(NpcEmbodiedProtocol.Group).Distinct().Order(),
			conversation = context?.RootElement
		});
		var instructions = ai.RenderInstructions(NpcInstructionSection.Embodied, ai.Gameworld.GetStaticInt("MaximumSayLength"),
			personal || general, t.Level == "reasoning", stockCounsel: observed.HasStockCounsel, hearing: observed.HasHearing,
			advocacy: observed.HasAdvocacy);
		return t.Protocol!.Prepare(model, effort, outputLimit, instructions, observation, tools, personal, general, t.Level,
			targetChoices: observed.TargetChoices);
	}

	private void FinishEmbodied(Turn t, JsonElement response)
	{
		var protocol = t.Protocol!;
		if (t.ObservedInterlocutor is { } participant && !ReferenceEquals(VisibleConversation(t)?.Speaker, participant))
		{
			Outcome(t, "Conversation changed during decision");
			return;
		}
		if (!ReferenceEquals(t.ObservedRoom, t.Npc.Location) || t.ObservedLayer != t.Npc.RoomLayer || t.Npc.Movement is not null)
		{
			Outcome(t, "Observation expired during movement");
			return;
		}
		var call = protocol.Consume(response);
		if (call is null) { Fail(t, "Invalid, duplicate or unavailable tool call"); return; }
		Trace(t, "Selected tool", $"{t.Level} → {call.Name}");
		var args = call.Args;
		string Text(string key) => args.GetProperty(key).GetString()!;
		var ai = t.AI;
		var intent = Intent(t.Npc, ai);
		if (t.Level != "legacy" && PlanSnapshot.Capture(intent) != t.ObservedPlan)
		{ Fail(t, "Plan changed during decision"); return; }
		if (t.Level != "legacy" && (!ai.ThinkingEnabled || !ai.Thinking.Level(t.Level, Policy, ai.Tier).Enabled))
		{ Fail(t, "Thinking level disabled during decision"); return; }
		if (intent.PendingReviewLevel == t.Level && call.Name is not ("inspect" or "discover" or "recall_memory" or "plan"))
			intent.ResolvePlanReview();
		if (t.Level == "appraisal") { FinishAppraisal(t, call, intent); return; }
		if (t.Level == "routine") { FinishRoutine(t, call, intent); return; }
		var observed = t.Observed!;
		string result;
		if (call.Name == "plan" && t.Level == "reasoning")
		{
			if (!ApplyTierPlan(t, intent, call)) return;
			result = "Plan saved. Routine can see your immediate and short-term plans.";
			Outcome(t, $"Plan revision {intent.PlanRevision}. {result}");
			if (t.Speaker is null) return;
		}
		else if (call.Name == "remember_impression")
		{
			result = RememberImpression(t, Text("reference"), Text("impression"));
			Outcome(t, result);
		}
		else if (call.Name == "recall_memory")
		{
			var query = Text("query").Trim();
			if (!CanSearchMemory(t) || query.Length is 0 or > 120) { Fail(t, "Memory search unavailable"); return; }
			t.SearchedMemory = true;
			result = JsonSerializer.Serialize(RecallView(t, observed, query));
		}
		else if (call.Name == "discover")
		{
			var group = Text("group");
			var fresh = NpcEmbodiedTools.Observe(ai, t.Npc, t.Speaker, _references);
			if (!(group == "memory" && (CanSearchMemory(t) || CanRememberImpression(t))) && !fresh.Available.Any(x => NpcEmbodiedProtocol.Group(x) == group))
			{
				Fail(t, "Requested tool group is no longer available");
				return;
			}
			result = $"Loaded {group}. Use the current observation.";
			Trace(t, "Discovery", result);
		}
		else
		{
			if (intent.LastOutcome.StartsWith("Unconfirmed ", StringComparison.Ordinal) && call.Name != "wait" &&
			    !CanReconcileAction(call.Name, intent.LastOutcome))
			{
				result = "Previous action is unconfirmed. Check the relevant world or fight state, or wait.";
				protocol.Complete(call, result);
				Outcome(t, result);
				if (protocol.CanContinue && Eligible(t) && _queue.Count < 128) _queue.Add(t);
				return;
			}
			var goal = Text("goal");
			var next = Text("next_step");
			var wake = intent.EarliestWakeUtc;
			if (call.Name == "wait")
			{
				var seconds = args.GetProperty("seconds").GetInt32();
				if (seconds is < 0 or > 86400) { Fail(t, "Invalid deferral"); return; }
				if (seconds > 0 && Now.AddSeconds(seconds) > wake) wake = Now.AddSeconds(seconds);
			}
			// A social interruption cannot erase an established agenda. Its outcome and conversation are independent.
			var mayPlan = t.Speaker is null || intent.Agenda.Length == 0;
			var completed = mayPlan && call.Name == "wait" && args.GetProperty("completed").GetBoolean();
			if (t.Level == "reasoning")
			{
				if (mayPlan && !ApplyTierPlan(t, intent, call, completed)) return;
				intent.Change(intent.Agenda, intent.NextStep, wake);
			}
			else intent.Change(completed ? "" : mayPlan && goal.Length > 0 ? goal : intent.Agenda,
					completed ? "" : mayPlan && next.Length > 0 ? next : intent.NextStep, wake);
			if (call.Name == "wait")
			{
				if (intent.LastOutcome.StartsWith("Unconfirmed ", StringComparison.Ordinal))
					intent.UpdateOutcome("Observed the current world after an unconfirmed action and waited.");
				Outcome(t, "Waiting");
				return;
			}
			string receipt;
			if (call.Name == "speak")
			{
				var speech = JsonSerializer.Serialize(new { action = "speak", kind = Text("kind"), text = Text("text"),
					sources = args.GetProperty("sources"), memory = Text("memory"), sentence = args.GetProperty("sentence") });
				var answer = NpcAgentProtocol.ReadAnswer(speech, true, ai.GroundedKnowledge, t.SourceHandles,
					ai.Gameworld.GetStaticInt("MaximumSayLength"), out var error);
				if (answer is null) result = error;
				else
				{
					intent.UpdateOutcome("Unconfirmed speech. Inspect the current world before acting again.");
					result = Speak(t, answer) ? "Spoke" : "Native speech refused";
				}
				receipt = result;
			}
			else
			{
				var outcome = ExecuteObserved(t, observed, call, intent);
				result = JsonSerializer.Serialize(new { success = outcome.Succeeded, message = outcome.Message });
				receipt = ReceiptAfterTool(call.Name, outcome, intent.LastOutcome);
				t.SourceHandles.UnionWith(observed.OfferedSources);
			}
			intent.UpdateOutcome(receipt, t.Level == "reasoning" && t.Wake is ("periodic" or "hunt"), observed.StageCourtChanges);
			Outcome(t, receipt);
		}
		protocol.Complete(call, result);
		if (call.Name == "speak" && result == "Spoke" || t.Npc.Movement is not null ||
		    !protocol.CanContinue || !Eligible(t) || _queue.Count >= 128) return;
		t.Due = Now;
		_queue.Add(t);
	}

	// A fresh fight observation can establish the current stance or opponent after a lost receipt.
	internal static bool CanReconcileAction(string tool, string previous) =>
		tool == "inspect" || (tool is "court_docket" or "court_case" && previous.StartsWith("Unconfirmed court_", StringComparison.Ordinal)) ||
		(tool == "advocate_case" && previous.StartsWith("Unconfirmed advocate_argue.", StringComparison.Ordinal)) ||
		(tool is "combat_status" or "list_strategies" && previous.StartsWith("Unconfirmed set_strategy.", StringComparison.Ordinal)) ||
		(tool == "combat_status" && previous.StartsWith("Unconfirmed switch_target.", StringComparison.Ordinal));

	internal static string ReceiptAfterTool(string tool, NpcToolOutcome outcome, string previous)
	{
		// A refused inspection leaves an earlier mutation unresolved. A native refusal of the
		// mutation itself is a definitive result and replaces its provisional receipt.
		if (!outcome.Succeeded && previous.StartsWith("Unconfirmed ", StringComparison.Ordinal) && CanReconcileAction(tool, previous))
			return previous;
		// Descriptions and retrieved passages belong in the current turn, never in the persisted public agenda.
		if (outcome.Succeeded && tool is ("advocate_case" or "court_case" or "court_docket" or "inspect" or "curriculum" or "combat_status" or "list_strategies")) return $"{tool} completed";
		return outcome.Message.Length <= 200 ? outcome.Message : outcome.Message[..200];
	}
}
