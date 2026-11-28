#nullable enable
using System.Text.Json;
using System.Security.Cryptography;
using MudSharp.Character.Name;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcAgentRuntime
{
	private static readonly string[] ThinkingLevels = ["appraisal", "routine", "reasoning"];
	private static string Short(string text, int limit) => text.Length <= limit ? text : text[..limit];

	private (string Key, int Intensity) Mood(Turn t, NpcEmbodiedIntentEffect intent)
	{
		var settings = t.AI.Thinking;
		return intent.Mood(settings.Baseline, Now, settings.Moods);
	}

	private object CurrentMood(Turn t, NpcEmbodiedIntentEffect intent)
	{
		var mood = Mood(t, intent);
		var cause = intent.VisibleMoodCause(mood.Intensity, t.MemorySubject, t.AI.CharacterMemoryEnabled);
		return new { key = mood.Key, intensity = mood.Intensity, description = t.AI.Thinking.Moods.GetValueOrDefault(mood.Key),
			cause, focus = mood.Intensity == 0 || intent.MoodSubject == 0 ? null :
				t.AI.CharacterMemoryEnabled && intent.MoodSubject == t.MemorySubject ? "this person" : "another encounter" };
	}

	private (ICharacter Speaker, Conversation? Session, PendingQuestionState? PendingQuestion)? VisibleConversation(Turn t)
	{
		var npcId = Id(t.Npc);
		PendingQuestionState? pending = null;
		long speakerId;
		if (t.Speaker is not null)
			speakerId = Id(t.Speaker);
		else if (_pendingQuestions.TryGetValue(npcId, out var candidate) && candidate.DefinitionId == t.AI.Id &&
		         candidate.Expires > Now)
		{
			pending = candidate;
			speakerId = Id(candidate.Speaker);
		}
		else
			speakerId = _lastSpeaker.GetValueOrDefault(npcId);

		if (speakerId == 0 || !ReferenceEquals(Definition(t.Npc), t.AI)) return null;
		var session = _sessions.GetValueOrDefault((npcId, speakerId));
		if (pending is null && t.Speaker is null && (session is null || session.Expires <= Now)) return null;
		var speaker = t.Speaker ?? pending?.Speaker ?? session?.Speaker;
		if (speaker is null) return null;
		if (!Present(t.Npc, speaker, t.AI) || t.Npc.Movement is not null || !t.Npc.CanSee(speaker)) return null;
		var currentSubject = NpcAgentSpeech.RecognisedSubjectId(t.Npc, speaker);
		if ((pending is not null && currentSubject != pending.Subject) ||
		    (session?.Speaker is not null && currentSubject != session.Subject)) return null;
		return (speaker, session, pending);
	}

	private NpcAgentPendingReply? PendingReply(Turn t, PendingQuestionState? pending)
	{
		if (t.Speaker is not null) return t.InterruptedQuestion;
		return pending?.Question.ForScheduledWake(Now, pending.Expires, true);
	}

	private object? InteractionContext(Turn t)
	{
		if (VisibleConversation(t) is not { } visible) return null;
		var session = visible.Session;
		var recent = session is null || session.Expires <= Now
			? null
			: NpcAgentInteractionSummary.MostRecentExchange(session.Exchanges, session.LastExchangeAtUtc, Now, t.AI.SessionTimeout);
		var pending = PendingReply(t, visible.PendingQuestion);
		if (recent is null && pending is null) return null;
		if (t.Speaker is null) t.ObservedInterlocutor = visible.Speaker;
		return new
		{
			interlocutor = Short(visible.Speaker.HowSeen(t.Npc, colour: false).RawText(), 120),
			recent_exchange = recent,
			prior_question = t.Speaker is not null && pending is not null ? Short(pending.Question, 160) : null,
			awaiting_reply = t.Speaker is null && pending is not null ? pending : null
		};
	}

	private object? AppraisalInteractionHint(Turn t)
	{
		if (VisibleConversation(t) is not { } visible) return null;
		var pending = PendingReply(t, visible.PendingQuestion);
		if (pending is null) return null;
		if (t.Speaker is null) t.ObservedInterlocutor = visible.Speaker;
		return new
		{
			interlocutor = Short(visible.Speaker.HowSeen(t.Npc, colour: false).RawText(), 100),
			question = Short(pending.Question, 120)
		};
	}

	private BinaryData PrepareAppraisal(Turn t, string model, string effort, int limit, NpcEmbodiedIntentEffect intent)
	{
		var config = t.AI.Thinking;
		var items = AppraisalItems(t.Npc).ToArray();
		var people = t.Npc.Location.LayerCharacters(t.Npc.RoomLayer).Where(x => x != t.Npc && t.Npc.CanSee(x)).Take(4).ToArray();
		var needs = NpcEmbodiedTools.PerceivedNeeds(t.Npc);
		var exploration = t.Wake == "periodic" ? NpcEmbodiedTools.AppraisalExploration(t.AI, t.Npc, intent.Resources) : null;
		var territory = RecentTerritoryObservations(t);
		// Exclude the mood itself, clocks and per-request handles. A quiet heartbeat isn't new evidence.
		var stimulus = JsonSerializer.Serialize(new { t.Wake, t.Text, room = t.Npc.Location.Id, layer = t.Npc.RoomLayer,
			t.MemorySubject, needs, territory, exploration, people = people.Select(Id).Order(), items = items.Select(x => x.Id).Order(),
			memory = t.Recall.Take(1).Select(x => new { x.Note.Id, x.Note.UpdatedOn }) });
		t.AppraisalStimulus = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(stimulus)));
		var cue = t.Wake == "periodic" ? t.Recall.FirstOrDefault()?.Note.Text ??
			territory?.LastOrDefault() ?? string.Join(", ", people.Select(x => x.HowSeen(t.Npc, colour: false).RawText())
				.Concat(items.Select(x => x.HowSeen(t.Npc, colour: false).RawText()))) : t.Text;
		t.PerceivedCue = Short(string.IsNullOrWhiteSpace(cue) ? t.Wake : cue, 160);
		var data = JsonSerializer.Serialize(new
		{
			your_name = Short(t.Npc.CurrentName.GetName(NameStyle.FullWithNickname), 120),
			plans = PlanView("appraisal", intent),
			last_plan_outcome = Short(intent.PlanOutcome, 160),
			exploration,
			wake = t.Wake, perceived = Short(t.Text, 800), directed = t.Wake == "direct",
			mood = CurrentMood(t, intent), vocabulary = config.Moods, interpretation = Short(intent.Interpretation, 160),
			needs, known_resources = NpcEmbodiedTools.KnownResourceView(t.AI, t.Npc),
			learned_resources = NpcEmbodiedTools.LearnedResourceView(t.AI, t.Npc), routine_observation = t.Handoff,
			stealth_and_tracking = NpcEmbodiedTools.StealthView(t.AI, t.Npc),
			recent_territory_observations = territory,
			memory = RecallView(t),
			nearby = people.Select(x => Short(NpcEmbodiedTools.Appearance(t.Npc, x), 180)).ToArray(),
			visible_items_sample = items.Select(x => Short(x.HowSeen(t.Npc, colour: false).RawText(), 100)).ToArray(),
			interaction = AppraisalInteractionHint(t)
		});
		var instructions = t.AI.RenderInstructions(NpcInstructionSection.Appraisal, t.AI.Gameworld.GetStaticInt("MaximumSayLength"));
		return t.Protocol!.Prepare(model, effort, limit, instructions, data, ["appraise"], false, false, "appraisal",
			config.Moods.Keys.ToArray(), config.Level("routine", Policy, t.AI.Tier).Enabled, config.Level("reasoning", Policy, t.AI.Tier).Enabled,
			appraisalHasVisitor: MoodEncounter(t) != 0);
	}

	// Appraisal can notice an object. Only routine or reasoning may inspect it or obtain an action handle.
	internal static IEnumerable<IGameItem> AppraisalItems(ICharacter npc) =>
		npc.Location.LayerGameItems(npc.RoomLayer).Concat(npc.Body.ItemsInHands)
			.Where(item => npc.CanSee(item)).Distinct().Take(4);

	private BinaryData PrepareRoutine(Turn t, string model, string effort, int limit, NpcEmbodiedIntentEffect intent,
		NpcEmbodiedTools observed, HashSet<string> tools)
	{
		if (t.RoutineInspected) tools.Remove("inspect");
		tools.ExceptWith(t.ReadCombatTools);
		if (!t.Appraised && t.Submissions + 1 < NpcEmbodiedProtocol.RoundLimit &&
			t.AI.Thinking.Level("appraisal", Policy, t.AI.Tier).Enabled) tools.Add("reappraise");
		var session = t.Speaker is null ? null : _sessions.GetValueOrDefault((Id(t.Npc), Id(t.Speaker)));
		var data = JsonSerializer.Serialize(new
		{
			wake = t.Wake, perceived = Short(t.Text, 1200), mood = CurrentMood(t, intent),
			instruction = intent.Instruction, plans = PlanView("routine", intent), last_outcome = intent.LastOutcome,
			plan_outcome = intent.PlanOutcome, interaction = InteractionContext(t), recent_room_remarks = RecentRoomRemarks(t),
			recent_territory_observations = RecentTerritoryObservations(t),
			memory = RecallView(t, observed),
			history = session?.Exchanges.TakeLast(2).Select(x => new { heard = Short(x.Question, 180), said = Short(x.Answer, 180) }),
			handoff = t.Handoff, scene = observed.View
		});
		var instructions = t.AI.RenderInstructions(NpcInstructionSection.Routine, t.AI.Gameworld.GetStaticInt("MaximumSayLength"));
		return t.Protocol!.Prepare(model, effort, limit, instructions, data, tools, false, false, "routine",
			reasoningEnabled: t.AI.Thinking.Level("reasoning", Policy, t.AI.Tier).Enabled, targetChoices: observed.TargetChoices,
			routinePlanEdited: t.RoutinePlanEdited);
	}

	private static long MoodEncounter(Turn t) => t.MemorySubject ??
		(t.Speaker is not null || t.Entrant is not null || t.Territory?.Visitor is not null || t.WarningReview?.Visitor is not null ||
			t.Npc.CombatTarget is ICharacter ? -1 : 0);

	private void FinishAppraisal(Turn t, NpcEmbodiedProtocol.Call call, NpcEmbodiedIntentEffect intent)
	{
		if (call.Name != "appraise") { Fail(t, "Invalid appraisal"); return; }
		var args = call.Args;
		var config = t.AI.Thinking;
		var key = args.GetProperty("mood").GetString()!;
		var delta = args.GetProperty("delta").GetInt32();
		var route = args.GetProperty("route").GetString()!;
		var review = route is "review_routine" or "review_reasoning";
		if (review) route = route["review_".Length..];
		if ((key != "keep" && !config.Moods.ContainsKey(key)) || delta is < -1 or > 1 ||
		    route is not ("drop" or "routine" or "reasoning")) { Fail(t, "Invalid appraisal fields"); return; }
		t.Appraised = true;
		var encounter = MoodEncounter(t);
		var subject = args.TryGetProperty("focus", out var focus) && focus.GetString() == "surroundings or self" ? 0 : encounter;
		intent.Appraise(key, delta, config.Baseline, Now, t.AppraisalStimulus, config.Moods,
			call.BriefReason, t.PerceivedCue, subject, t.Wake == "periodic", encounter);
		var mood = Mood(t, intent);
		Trace(t, "Appraised", $"{route}, mood {mood.Key} ({mood.Intensity}/3). {call.BriefReason}");
		if (route == "drop")
		{
			Counts(t.AI.Id).Ignored++;
			Outcome(t, "Appraised and dropped");
			return;
		}
		Counts(t.AI.Id).Interested++;
		if (review) intent.RequestPlanReview(route, call.BriefReason);
		Escalate(t, route, call.BriefReason);
	}

	internal static bool MayEscalate(string from, string to) =>
		from == "appraisal" && to is ("routine" or "reasoning") || from == "routine" && to is ("reasoning" or "appraisal");

	private void Escalate(Turn t, string level, string reason)
	{
		if (!MayEscalate(t.Level, level) || !t.AI.Thinking.Level(level, Policy, t.AI.Tier).Enabled ||
		    t.Submissions >= NpcEmbodiedProtocol.RoundLimit || !Eligible(t) || _queue.Count >= 128)
		{
			Outcome(t, $"Deferred at {t.Level}; {level} unavailable");
			return;
		}
		t.Handoff = Short(reason, 160);
		Trace(t, "Escalated", $"{t.Level} → {level}. {t.Handoff}");
		t.RouteTrace += $" → {level} ({t.Handoff})";
		t.Level = level;
		t.Protocol = new NpcEmbodiedProtocol();
		t.Observed = null;
		t.Due = Now;
		_queue.Add(t);
	}

	private void FinishRoutine(Turn t, NpcEmbodiedProtocol.Call call, NpcEmbodiedIntentEffect intent)
	{
		var ai = t.AI;
		if (call.Name == "review_plan")
		{
			if (!ai.Thinking.Level("reasoning", Policy, ai.Tier).Enabled) { Fail(t, "Reasoning review unavailable"); return; }
			intent.RequestPlanReview("reasoning", call.BriefReason);
			Escalate(t, "reasoning", call.BriefReason);
			return;
		}
		if (call.Name == "plan")
		{
			if (!ApplyTierPlan(t, intent, call)) return;
			Outcome(t, $"Routine reviewed plan (revision {intent.PlanRevision})");
			// Allow one edit and one practical response during the same wake and budget.
			if (t.RoutinePlanEdited || t.Submissions >= NpcEmbodiedProtocol.RoundLimit || !Eligible(t) || _queue.Count >= 128) return;
			t.RoutinePlanEdited = true;
			t.Protocol!.Complete(call, "Your intentions are current. Choose what to do or wait.");
			t.Due = Now;
			_queue.Add(t);
			return;
		}
		if (call.Name == "reappraise" && !t.Appraised) { Escalate(t, "appraisal", call.BriefReason); return; }
		if (call.Name == "escalate") { Escalate(t, "reasoning", call.BriefReason); return; }
		if (call.Name == "wait") { Outcome(t, "Routine waited"); return; }
		if (!NpcEmbodiedTools.IsRoutineTool(call.Name) || !ai.Thinking.RoutineTools.Contains(call.Name) ||
		    !ai.EmbodiedTools.Contains(call.Name)) { Fail(t, "Routine action unavailable"); return; }
		if (intent.LastOutcome.StartsWith("Unconfirmed ", StringComparison.Ordinal) && !CanReconcileAction(call.Name, intent.LastOutcome))
		{
			Escalate(t, "reasoning", "Previous action is unconfirmed. Check the relevant world or fight state.");
			return;
		}
		NpcToolOutcome outcome;
		if (call.Name == "speak")
		{
			var text = call.Args.GetProperty("text").GetString()!.Trim();
			if (!ai.SpeakEnabled || text.Length == 0 || text.Length > ai.Gameworld.GetStaticInt("MaximumSayLength") || text.Any(char.IsControl))
			{ Fail(t, "Routine speech refused"); return; }
			intent.UpdateOutcome("Unconfirmed speech. Inspect the current world before acting again.");
			outcome = Speak(t, new NpcAgentAnswer("speak", "social", text, [], "none", 0))
				? NpcToolOutcome.Success("Spoke") : NpcToolOutcome.Refused("Native speech refused");
		}
		else outcome = ExecuteObserved(t, t.Observed!, call, intent);
		var receipt = ReceiptAfterTool(call.Name, outcome, intent.LastOutcome);
		intent.UpdateOutcome(receipt, t.Wake is "periodic" or "hunt");
		Outcome(t, $"Routine {call.Name}: {receipt}");
		if (!outcome.Succeeded && ai.Thinking.Level("reasoning", Policy, ai.Tier).Enabled &&
		    intent.LastOutcome.StartsWith("Unconfirmed ", StringComparison.Ordinal))
			Escalate(t, "reasoning", $"Routine {call.Name} remains unconfirmed: {Short(outcome.Message, 100)}");
		else if (call.Name is ("inspect" or "combat_status" or "list_strategies") && t.Submissions < NpcEmbodiedProtocol.RoundLimit && Eligible(t) && _queue.Count < 128)
		{
			if (call.Name == "inspect") t.RoutineInspected = true;
			else t.ReadCombatTools.Add(call.Name);
			// Perceived text belongs to this turn. Only the short receipt survives an interruption or reload.
			t.Protocol!.Complete(call, Short(outcome.Message, 800));
			t.Due = Now;
			_queue.Add(t);
		}
	}

	private static NpcToolOutcome ExecuteObserved(Turn t, NpcEmbodiedTools observed, NpcEmbodiedProtocol.Call call, NpcEmbodiedIntentEffect intent)
	{
		if (call.Name is "advocate_argue" or "court_summon" or "court_advance" or "court_rule" or "court_sentence" or "give" or "put" or "drop" or "get" or "move" or "open" or "emote" or "lesson" or "study" or "eat" or "drink" or "graze" or "forage" or "position" or "watch" or "hide" or "unhide" or "sneak" or "stop_sneaking" or "search_tracks" or "stop_watching" or "warn" or "engage" or "hunt" or "abandon_hunt" or "truce" or "stand_down" or "set_strategy" or "switch_target")
			intent.UpdateOutcome($"Unconfirmed {call.Name}. Inspect the current world before acting again.");
		var args = call.Args;
		var target = args.TryGetProperty("target", out var handle) ? handle.GetString()! : "";
		var argument = call.Name switch
		{
			"emote" or "warn" or "advocate_argue" => args.GetProperty("text").GetString()!,
			"put" or "give" => args.GetProperty("destination").GetString()!,
			"position" => args.GetProperty("posture").GetString()!,
			"court_rule" => args.GetProperty("finding").GetString()!,
			"court_sentence" => args.GetProperty("severity").GetString()!,
			"set_strategy" => args.GetProperty("strategy").GetString()!,
			"curriculum" => args.GetProperty("query").GetString()!,
			"study" => args.GetProperty("decision").GetString()!,
			_ => ""
		};
		var outcome = observed.Execute(call.Name, target, argument, call.Name == "court_rule" ? args.GetProperty("reason").GetString()! : "");
		if (call.Name == "move" && outcome.Succeeded && t.Npc.Movement is { } movement)
			intent.WatchMovement(movement, t.Level is ("routine" or "reasoning") && t.Wake is ("periodic" or "hunt"));
		if (outcome.Succeeded && call.Name is ("warn" or "emote" or "position" or "watch" or "stop_watching") && TerritoryEnabled(t.AI))
			For(t.Npc.Gameworld).RecordTerritory(t.Npc, t.AI, call.Name == "emote" ? $"Your previous display: {argument}" : outcome.Message);
		if (outcome.Succeeded && observed.SuccessfulLessonOffer is { } offer &&
		    t.AI.AttendPeerSpeech && Definition(offer.Student) is { AttendPeerSpeech: true } pupil &&
		    pupil.EmbodiedTools.Contains("study") && offer.Student.CanSee(offer.Teacher))
		{
			var conversation = t.PeerConversation ??= new NpcPeerConversation();
			ObserveSpeech(offer.Student, offer.Teacher, offer.Student,
				$"{offer.Teacher.HowSeen(offer.Student, colour: false)} offers you a lesson in {offer.Knowledge.Name}.",
				Guid.NewGuid(), conversation);
		}
		return outcome;
	}
}
