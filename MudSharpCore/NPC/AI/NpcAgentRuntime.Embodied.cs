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
	internal static bool WakeReview(AIControlledAI ai, INPC npc)
	{
		if (!ai.ReviewWakes || NpcEmbodiedIntentEffect.For(npc, ai.Id) is not { } intent) return false;
		var runtime = For(npc.Gameworld);
		if (!runtime.Policy.IsActive || ai.WakeBlock("review", runtime.Policy) is not null ||
		    intent.DueReviews(runtime.Now) is not { Length: > 0 } due) return false;
		Wake(ai, npc, "review", cue: "A time you set to reconsider your business has arrived.", reviews: due);
		return true;
	}

	// Heartbeats are not precise timers. If a periodic beat arrives just before the
	// reserved time, queue it for that exact time instead of losing an entire minute.
	internal static DateTime? WakeAdmission(string wake, DateTime observed, DateTime eligibleAfter)
	{
		if (wake is "court" or "review" || eligibleAfter <= observed) return observed;
		return wake == "periodic" && eligibleAfter - observed <= TimeSpan.FromSeconds(2) ? eligibleAfter : null;
	}

	internal static void Wake(AIControlledAI ai, ICharacter npc, string wake, ICharacter? entrant = null, string? cue = null, NpcReview[]? reviews = null)
	{
		if (!ai.EmbodiedEnabled || !ReferenceEquals(Definition(npc), ai) || npc.InstanceId <= 0) return;
		var r = For(npc.Gameworld);
		string? deferred = null;
		if (!Present(npc, null, ai) || npc.Movement is not null) deferred = "Body is ineligible or moving";
		else if (ai.ThinkingEnabled && ai.Thinking.Route(wake) == "off") deferred = "Thinking route is off";
		else if (!r.Policy.IsActive || r.Now < r._backoffUntil) deferred = "World service disabled or in provider backoff";
		else if (r._queue.Count >= 128) deferred = "Queue is full";
		else if (r._queue.Any(ConflictingTurn) || r.HasActiveTurn(ConflictingTurn))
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
		if (WakeAdmission(wake, r.Now, eligibleAfter) is not { } due)
		{
			r.Journal(npc, ai).Add(r.Now, 0, $"Deferred {wake}", $"Next eligible wake {eligibleAfter:HH:mm:ss} UTC");
			return;
		}
		// Charge admission before submitting. On quota denial or provider outage, the heartbeat remains quiet.
		var interval = ai.WakeInterval > TimeSpan.Zero ? ai.WakeInterval : TimeSpan.FromMinutes(1);
		try
		{
			if (entrant is not null) intent.ReserveEntryWake(due + interval);
			else if (wake != "review") intent.Change(intent.Agenda, intent.NextStep, due + interval);
		}
		catch (Exception)
		{
			r._last[Id(npc)] = "Could not save wake state";
			r.Journal(npc, ai).Add(r.Now, 0, $"Dropped {wake}", r._last[Id(npc)]);
			return;
		}
		var perceived = entrant is null ? cue ?? wake : $"{Short(entrant.HowSeen(npc, colour: false).RawText(), 120)} entered your location.";
		var turn = new Turn(ai, npc, null, false, perceived, due, due + ai.DecisionDeadline, null, wake, ++r._nextTurn)
			{ Entrant = entrant, Reviews = reviews ?? [] };
		r.EnqueueTurn(turn);
		r.Trace(turn, "Queued", $"{wake} -> {turn.LevelName}");
	}

	private static NpcEmbodiedIntentEffect ReadIntent(Turn turn) => turn.Preview
		? NpcEmbodiedIntentEffect.For(turn.Npc, turn.AI.Id) ?? new NpcEmbodiedIntentEffect(turn.Npc, turn.AI.Id)
		: Intent(turn.Npc, turn.AI);

	private BinaryData PrepareEmbodied(Turn t, string model, string effort, int outputLimit, bool personal, bool general,
		int requestBudgetBytes)
	{
		var ai = t.AI;
		t.ObservedRoom = t.Npc.Location;
		t.ObservedLayer = t.Npc.RoomLayer;
		if (t.Speaker is not null && t.Wake is ("direct" or "followup") && t.Level != "appraisal")
		{
			if (!t.Preview && _journeys.TryGetValue(t.Npc, out var trip)) trip.ObserveTogether(t.Speaker);
			t.TravelUpdate ??= CompanionUpdateFor(t.Npc, t.Speaker);
		}
		t.ObservedJourney = JourneyFor(t.Npc);
		t.JourneyRevision = t.ObservedJourney?.Revision ?? 0;
		var intent = ReadIntent(t);
		if (ai.UsesPlanning)
		{
			if (!t.Preview)
			{
				intent.ExpireSituations(Now);
				intent.ReconcileActivity();
			}
			t.PromiseSubject = RecognisedSpeaker(t);
			t.SituationCues = SituationCues(t, intent, Now, reconcile: !t.Preview);
		}
		t.ObservedPlan = PlanSnapshot.Capture(intent, ai, Now);
		if (t.Level != "legacy") PrepareRecall(t, intent);
		if (t.Level == "appraisal") return PrepareAppraisal(t, model, effort, outputLimit, intent);
		var routine = t.Level == "routine";
		var observed = NpcEmbodiedTools.Observe(ai, t.Npc, t.Speaker, _references, routine, t.SpentTools, t.Preview);
		t.Observed = observed;
		var memory = t.Level == "reasoning" ? RecallView(t, observed) : null;
		var social = SocialView(t, intent, observed);
		var beliefs = BeliefView(t, intent);
		var tools = TurnTools(t, observed);
		if (routine) return PrepareRoutine(t, model, effort, outputLimit, intent, observed, tools, social, beliefs, requestBudgetBytes);
		using var context = t.Protocol!.Rounds == 0 ? JsonDocument.Parse(MakeContext(t, personal, general)) : null;
		var observation = JsonSerializer.Serialize(new
		{
			wake = t.Speaker is null ? t.Text : "someone spoke", travel_update = t.TravelUpdate,
			intent = t.Level == "legacy" ? new { goal = intent.Agenda, next_step = intent.NextStep, last_outcome = intent.LastOutcome } : null,
			plans = t.Level == "reasoning" ? PlanView(t.Level, intent, ai, Now,
				routineEnabled: ai.Thinking.Level("routine", Policy, ai.Tier).Enabled, situations: t.SituationCues) : null,
			interaction = InteractionContext(t),
			recent_room_remarks = RecentRoomRemarks(t),
			recent_territory_observations = RecentTerritoryObservations(t),
			social, beliefs, exchanges = ExchangeView(t), belief_sources = t.BeliefSources, memory,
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
			targetChoices: name => name switch
			{
				"relationship" => t.RelationshipTargets.Keys,
				"belief" => t.BeliefTargets.Keys,
				_ => observed.TargetChoices(name)
			}, argumentChoices: observed.ArgumentChoices, workingPlan: ai.UsesPlanning && t.Level == "reasoning",
			situation: CanEditSituation(t), promise: t.PromiseSubject.HasValue, reviewPromise: t.ReviewPromise,
			timedPromises: t.AI.ReviewWakes && t.AI.LevelBlock(t.AI.Thinking.Route("review"), Policy) is null,
			objectives: intent.Portfolio.Plans.Select(p => p.Id).ToArray(),
			introductions: ai.UsesPlanning && ai.CharacterMemoryEnabled,
			replyBudgetBytes: requestBudgetBytes,
			exchanges: t.Exchanges, beliefSources: t.BeliefSources?.Keys, otherBusiness: ai.UsesSocialMemory && t.PromiseSubject is { } speaker
				? OtherBusiness(t.SocialNotes, speaker, intent.Portfolio) : null);
	}

	private static HashSet<string> TurnTools(Turn t, NpcEmbodiedTools observed)
	{
		var tools = observed.Offered.ToHashSet(StringComparer.Ordinal);
		// Turn-scoped tools have no physical target. A quiet end to the turn is always allowed.
		tools.Add("wait");
		if (t.Fight is null && t.AI.SpeakEnabled && t.AI.EmbodiedTools.Contains("speak") &&
		    (t.Level != "routine" || t.AI.Thinking.RoutineTools.Contains("speak"))) tools.Add("speak");
		if (t.BeliefTargets.Count > 0) tools.Add("belief");
		if (CanEditRelationship(t) && t.Submissions + 1 < NpcEmbodiedProtocol.RoundLimit) tools.Add("relationship");
		if (CanRememberImpression(t)) tools.Add("remember_impression");
		if (CanSearchMemory(t)) tools.Add("recall_memory");
		return tools;
	}

	private string? ChangedObservation(Turn t)
	{
		if (!ReferenceEquals(t.ObservedJourney, JourneyFor(t.Npc)) ||
		    t.JourneyRevision != (t.ObservedJourney?.Revision ?? 0))
			return "Travel arrangement changed during decision";
		if (t.ObservedInterlocutor is { } participant && !ReferenceEquals(VisibleConversation(t)?.Speaker, participant))
			return "Conversation changed during decision";
		if (!ReferenceEquals(t.ObservedRoom, t.Npc.Location) || t.ObservedLayer != t.Npc.RoomLayer || t.Npc.Movement is not null)
			return "Observation expired during movement";
		if (t.Contacts.Any(x => !x.Current(t.Npc)) || t.Exchanges is { } exchanges && !ExchangeFocus(t, exchanges.Subject))
			return "Social context changed during decision";
		return null;
	}

	private bool SituationChanged(Turn t, NpcEmbodiedIntentEffect intent) =>
		t.AI.UsesPlanning && (t.PromiseSubject != RecognisedSpeaker(t) ||
			!t.SituationCues.SequenceEqual(SituationCues(t, intent, Now, reconcile: false)));

	private void FinishEmbodied(Turn t, JsonElement response)
	{
		var protocol = t.Protocol!;
		if (ChangedObservation(t) is { } invalidation)
		{
			Outcome(t, invalidation);
			return;
		}
		var call = protocol.Consume(response);
		if (call is null) { Fail(t, "Invalid, duplicate or unavailable tool call"); return; }
		Trace(t, "Selected tool", $"{t.LevelName} -> {call.Name}");
		var args = call.Args;
		string Text(string key) => args.GetProperty(key).GetString()!;
		var ai = t.AI;
		var intent = Intent(t.Npc, ai);
		if (ai.UsesPlanning)
		{
			intent.ExpireSituations(Now);
			intent.ReconcileActivity();
		}
		if (SituationChanged(t, intent))
		{ Outcome(t, "Situation changed during decision"); return; }
		if (t.Level != "legacy" && PlanSnapshot.Capture(intent, ai, Now) != t.ObservedPlan)
		{ Fail(t, "Plan changed during decision"); return; }
		if (t.Level != "legacy" && (!ai.ThinkingEnabled || !ai.Thinking.Level(t.Level, Policy, ai.Tier).Enabled))
		{ Fail(t, "Thinking level disabled during decision"); return; }
		if (call.Handler == NpcToolHandler.Situation)
		{
			EditSituation(t, intent, call);
			return;
		}
		if (intent.PendingReviewLevel == t.Level && call.Capability.Effect != NpcToolEffect.Read &&
		    call.Handler is not (NpcToolHandler.Discover or NpcToolHandler.Plan or NpcToolHandler.WorkingPlan or NpcToolHandler.Objective or NpcToolHandler.Progress))
			intent.ResolvePlanReview();
		if (t.Level == "appraisal") { FinishAppraisal(t, call, intent); return; }
		if (t.Level == "routine") { FinishRoutine(t, call, intent); return; }
		var observed = t.Observed!;
		var endsTurn = false;
		string result;
		if (call.Handler is NpcToolHandler.WorkingPlan or NpcToolHandler.Objective)
		{
			var changed = ManageObjectives(t, intent, call, out result);
			if (changed && t.Speaker is null && t.Wake != "companion") return;
		}
		else if (call.Handler == NpcToolHandler.Plan && t.Level == "reasoning")
		{
			var before = intent.PlanRevision;
			if (!ApplyTierPlan(t, intent, call)) return;
			result = PlanReceipt(before, intent.PlanRevision);
			Outcome(t, result);
			if (t.Speaker is null && t.Wake != "companion")
			{
				if (before != intent.PlanRevision || t.PlanRetried) return;
				t.PlanRetried = true;
			}
		}
		else if (call.Handler == NpcToolHandler.Belief)
		{
			result = EditBelief(t, Text("target"), Text("topic"), Text("confidence"), Text("view"), Text("basis"));
			Outcome(t, result);
		}
		else if (call.Handler == NpcToolHandler.Relationship)
		{
			result = EditRelationship(t, Text("target"), Text("action"), Text("evidence"), Text("description"));
			Outcome(t, result);
		}
		else if (call.Handler == NpcToolHandler.Impression)
		{
			result = RememberImpression(t, Text("reference"), Text("impression"));
			Outcome(t, result);
		}
		else if (call.Handler == NpcToolHandler.Recall)
		{
			var query = Text("query").Trim();
			if (!CanSearchMemory(t) || query.Length is 0 or > 120) { Fail(t, "Memory search unavailable"); return; }
			t.SearchedMemory = true;
			result = JsonSerializer.Serialize(RecallView(t, observed, query));
		}
		else if (call.Handler == NpcToolHandler.Discover)
		{
			var group = Text("group");
			var fresh = NpcEmbodiedTools.Observe(ai, t.Npc, t.Speaker, _references, spentTools: t.SpentTools);
			if (!TurnTools(t, fresh).Select(NpcCapabilityRegistry.Get).Any(x => !x.Immediate && x.Group == group))
			{
				Fail(t, "Requested tool group is no longer available");
				return;
			}
			result = $"Loaded {group}. Use the current observation.";
			Trace(t, "Discovery", result);
		}
		else
		{
			if (intent.LastOutcome.StartsWith("Unconfirmed ", StringComparison.Ordinal) && call.Handler != NpcToolHandler.Wait &&
			    !CanReconcileAction(call.Name, intent.LastOutcome))
			{
				result = "Previous action is unconfirmed. Check the relevant world or fight state, or wait.";
				protocol.Complete(call, result);
				Outcome(t, result);
				if (protocol.CanContinue && Eligible(t) && _queue.Count < 128) EnqueueTurn(t);
				return;
			}
			var explicitPlans = t.Level == "reasoning" && ai.UsesPlanning;
			var goal = explicitPlans ? "" : Text("goal");
			var next = explicitPlans ? "" : Text("next_step");
			var wake = intent.EarliestWakeUtc;
			if (call.Handler == NpcToolHandler.Wait)
			{
				var seconds = args.GetProperty("seconds").GetInt32();
				if (seconds is < 0 or > 86400) { Fail(t, "Invalid deferral"); return; }
				if (seconds > 0)
				{
					var until = Now.AddSeconds(seconds);
					if (ai.ReviewWakes) intent.DeferReviews(until);
					if (until > wake) wake = until;
				}
			}
			// Protect the agenda on interruption. A saved exchange may separately advance just the immediate step.
			var mayPlan = !explicitPlans && (t.Speaker is null || intent.Agenda.Length == 0);
			var completed = mayPlan && call.Handler == NpcToolHandler.Wait && args.GetProperty("completed").GetBoolean();
			if (t.Level == "reasoning")
			{
				if (mayPlan && !ApplyTierPlan(t, intent, call, completed)) return;
				intent.Change(intent.Agenda, intent.NextStep, wake);
			}
			else intent.Change(completed ? "" : mayPlan && goal.Length > 0 ? goal : intent.Agenda,
					completed ? "" : mayPlan && next.Length > 0 ? next : intent.NextStep, wake);
			if (call.Handler == NpcToolHandler.Wait)
			{
				if (intent.LastOutcome.StartsWith("Unconfirmed ", StringComparison.Ordinal))
					intent.UpdateOutcome("Observed the current world after an unconfirmed action and waited.");
				RememberExchange(t, call, null);
				Outcome(t, "Waiting");
				return;
			}
			string receipt;
			NpcToolOutcome? directed = null;
			if (call.Handler == NpcToolHandler.Speak)
			{
				var speech = JsonSerializer.Serialize(new { action = "speak", kind = Text("kind"), text = Text("text"),
					sources = args.GetProperty("sources"), memory = Text("memory"), sentence = args.GetProperty("sentence") });
				var answer = NpcAgentProtocol.ReadAnswer(speech, true, ai.GroundedKnowledge, t.SourceHandles,
					ai.Gameworld.GetStaticInt("MaximumSayLength"), out var error);
				if (answer is null) { result = error; Outcome(t, result); }
				else
				{
					intent.UpdateOutcome("Unconfirmed speech. Inspect the current world before acting again.");
					result = Speak(t, answer, call) ? "Spoke" : "Native speech refused";
				}
				receipt = result;
			}
			else
			{
				var outcome = ExecuteObserved(t, observed, call, intent);
				if (t.Speaker is null) t.Recovery = outcome.Recovery;
				endsTurn = outcome.EndsTurn;
				if (outcome.Recipient is not null && call.Capability.Native is { Directed: true }) directed = outcome;
				result = JsonSerializer.Serialize(new { success = outcome.Succeeded, message = outcome.Message });
				receipt = ReceiptAfterTool(call.Name, outcome, intent.LastOutcome);
				t.SourceHandles.UnionWith(observed.OfferedSources);
			}
			intent.UpdateOutcome(receipt, t.Level == "reasoning" && t.Wake is ("periodic" or "hunt"), observed.StageCourtChanges);
			// Speak already recorded the result and any memory outcome.
			if (call.Handler != NpcToolHandler.Speak) Outcome(t, receipt);
			if (directed.HasValue) RememberExchange(t, call, null, directed);
		}
		protocol.Complete(call, result);
		if (endsTurn || call.Handler == NpcToolHandler.Speak && result == "Spoke" || t.Npc.Movement is not null ||
		    !protocol.CanContinue || t.Submissions >= NpcEmbodiedProtocol.RoundLimit || !Eligible(t) || _queue.Count >= 128) return;
		// A short native recovery should not burn the remaining calls on a
		// temporarily blocked scene. Reuse the interruptible queue and deadline.
		t.Due = Now;
		if (t.Recovery is { } recovery)
		{
			var remaining = t.Npc.ScheduledDuration(recovery);
			if (remaining > TimeSpan.Zero) t.Due += remaining;
			if (t.Due >= t.Deadline)
			{
				Trace(t, "Ended", "Recovery outlasts this turn");
				return;
			}
			Trace(t, "Deferred continuation", $"Observing after recovery, no earlier than {t.Due:HH:mm:ss} UTC");
		}
		EnqueueTurn(t);
	}

	// Keep the persisted receipt format compatible with existing bodies.
	internal static bool CanReconcileAction(string tool, string previous)
	{
		const string prefix = "Unconfirmed ";
		if (!previous.StartsWith(prefix, StringComparison.Ordinal) ||
		    NpcCapabilityRegistry.Find(tool)?.Native?.Reconciles is not { } reconciles) return false;
		var end = previous.IndexOf('.', prefix.Length);
		return end > prefix.Length && reconciles(previous[prefix.Length..end]);
	}

	internal static string ReceiptAfterTool(string tool, NpcToolOutcome outcome, string previous)
	{
		// A refused inspection leaves an earlier mutation unresolved. A native refusal of the
		// mutation itself is a definitive result and replaces its provisional receipt.
		if (!outcome.Succeeded && previous.StartsWith("Unconfirmed ", StringComparison.Ordinal) && CanReconcileAction(tool, previous))
			return previous;
		// Descriptions and retrieved passages belong in the current turn, never in the persisted public agenda.
		if (outcome.Succeeded && NpcCapabilityRegistry.Find(tool)?.Effect == NpcToolEffect.Read)
			return outcome.InspectionFact ?? $"{tool} completed";
		return outcome.Message.Length <= 200 ? outcome.Message : outcome.Message[..200];
	}
}
