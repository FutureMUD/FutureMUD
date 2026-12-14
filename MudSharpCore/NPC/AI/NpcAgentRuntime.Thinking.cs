#nullable enable
using System.Text.Json;
using System.Security.Cryptography;
using MudSharp.Character.Name;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.RPG.Knowledge;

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
		var action = t.AI.UsesPlanning && session?.LastAction is { } last && session.Expires > Now ? last : null;
		var recent = action is not null || session is null || session.Expires <= Now
			? null
			: NpcAgentInteractionSummary.MostRecentExchange(session.Exchanges, session.LastExchangeAtUtc, Now, t.AI.SessionTimeout);
		var pending = PendingReply(t, visible.PendingQuestion);
		if (recent is null && pending is null && action is null) return null;
		if (t.Speaker is null) t.ObservedInterlocutor = visible.Speaker;
		return new
		{
			interlocutor = Short(visible.Speaker.HowSeen(t.Npc, colour: false).RawText(), 120),
			recent_exchange = recent,
			recent_action = action is null ? null : new { heard = action.Heard, outcome = action.Outcome,
				seconds_ago = (int)(Now - action.At).TotalSeconds },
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
		var view = NpcEmbodiedTools.AppraisalView(t.AI, t.Npc, intent.Resources, t.Wake == "periodic");
		var needs = view.GetValueOrDefault("needs");
		var exploration = view.GetValueOrDefault("exploration");
		var territory = RecentTerritoryObservations(t);
		var patrol = PatrolCue(t, intent);
		// Exclude the mood itself, clocks and per-request handles. A quiet heartbeat isn't new evidence.
		var stimulus = JsonSerializer.Serialize(new { t.Wake, t.Text, room = t.Npc.Location.Id, layer = t.Npc.RoomLayer,
			t.MemorySubject, needs, territory, exploration, patrol, people = people.Select(Id).Order(), items = items.Select(x => x.Id).Order(),
			memory = t.Recall.Take(1).Select(x => new { x.Note.Id, x.Note.UpdatedOn }) });
		t.AppraisalStimulus = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(stimulus)));
		var cue = t.Wake == "periodic" ? t.Recall.FirstOrDefault()?.Note.Text ??
			territory?.LastOrDefault() ?? string.Join(", ", people.Select(x => x.HowSeen(t.Npc, colour: false).RawText())
				.Concat(items.Select(x => x.HowSeen(t.Npc, colour: false).RawText()))) : t.Text;
		t.PerceivedCue = Short(string.IsNullOrWhiteSpace(cue) ? t.Wake : cue, 160);
		view.Add("your_name", Short(t.Npc.CurrentName.GetName(NameStyle.FullWithNickname), 120));
		var routineEnabled = config.Level("routine", Policy, t.AI.Tier).Enabled;
		var reasoningEnabled = config.Level("reasoning", Policy, t.AI.Tier).Enabled;
		view.Add("plans", PlanView("appraisal", intent, t.AI, Now, routineEnabled, reasoningEnabled, t.SituationCues));
		view.Add("last_plan_outcome", Short(intent.PlanOutcome, 160));
		if (t.ObservedJourney is { } trip) view.Add("companion", new { role = trip.Leading ? "guide" : "follower", state = trip.Status });
		if (patrol is not null) view.Add("patrol", patrol);
		view.Add("wake", t.Wake);
		view.Add("perceived", Short(t.Text, 800));
		view.Add("directed", t.Wake == "direct");
		view.Add("mood", CurrentMood(t, intent));
		view.Add("vocabulary", config.Moods);
		view.Add("interpretation", Short(intent.Interpretation, 160));
		view.Add("routine_observation", t.Handoff);
		view.Add("recent_territory_observations", territory);
		if (SocialView(t, intent) is { } social) view.Add("social", social);
		if (BeliefView(t, intent) is { Length: > 0 } beliefs) view.Add("beliefs", beliefs);
		if (ExchangeView(t) is { } exchanges) view.Add("exchanges", exchanges);
		view.Add("memory", RecallView(t));
		view.Add("nearby", people.Select(x => Short(NpcEmbodiedTools.Appearance(t.Npc, x), 180)).ToArray());
		view.Add("visible_items_sample", items.Select(x => Short(x.HowSeen(t.Npc, colour: false).RawText(), 100)).ToArray());
		view.Add("interaction", AppraisalInteractionHint(t));
		var data = JsonSerializer.Serialize(view);
		var instructions = t.AI.RenderInstructions(NpcInstructionSection.Appraisal, t.AI.Gameworld.GetStaticInt("MaximumSayLength"));
		return t.Protocol!.Prepare(model, effort, limit, instructions, data, ["appraise"], false, false, "appraisal",
			config.Moods.Keys.ToArray(), routineEnabled, reasoningEnabled,
			appraisalHasVisitor: MoodEncounter(t) != 0);
	}

	// Appraisal can notice an object. Only routine or reasoning may inspect it or obtain an action handle.
	internal static IEnumerable<IGameItem> AppraisalItems(ICharacter npc) =>
		npc.Location.LayerGameItems(npc.RoomLayer).Concat(npc.Body.ItemsInHands)
			.Where(item => npc.CanSee(item)).Distinct().Take(4);

	private BinaryData PrepareRoutine(Turn t, string model, string effort, int limit, NpcEmbodiedIntentEffect intent,
		NpcEmbodiedTools observed, HashSet<string> tools, object? social, object[]? beliefs, int requestBudgetBytes)
	{
		var reasoningEnabled = t.AI.Thinking.Level("reasoning", Policy, t.AI.Tier).Enabled;
		tools.ExceptWith(t.SpentTools);
		if (!t.Appraised && t.Submissions + 1 < NpcEmbodiedProtocol.RoundLimit &&
			t.AI.Thinking.Level("appraisal", Policy, t.AI.Tier).Enabled) tools.Add("reappraise");
		var session = t.Speaker is null ? null : _sessions.GetValueOrDefault((Id(t.Npc), Id(t.Speaker)));
		var data = JsonSerializer.Serialize(new
		{
			wake = t.Wake, perceived = Short(t.Text, 1200), travel_update = t.TravelUpdate, mood = CurrentMood(t, intent),
			instruction = intent.Instruction, plans = PlanView("routine", intent, t.AI, Now,
				reasoningEnabled: reasoningEnabled, situations: t.SituationCues), last_outcome = intent.LastOutcome,
			plan_outcome = intent.PlanOutcome, interaction = InteractionContext(t), recent_room_remarks = RecentRoomRemarks(t),
			recent_territory_observations = RecentTerritoryObservations(t),
			social, beliefs, exchanges = ExchangeView(t), memory = RecallView(t, observed),
			history = session?.Exchanges.TakeLast(2).Select(x => new { heard = Short(x.Question, 180), said = Short(x.Answer, 180) }),
			handoff = t.Handoff, scene = observed.View
		});
		var instructions = t.AI.RenderInstructions(NpcInstructionSection.Routine, t.AI.Gameworld.GetStaticInt("MaximumSayLength"));
		return t.Protocol!.Prepare(model, effort, limit, instructions, data, tools, false, false, "routine",
			reasoningEnabled: reasoningEnabled, targetChoices: observed.TargetChoices, argumentChoices: observed.ArgumentChoices,
			situation: CanEditSituation(t), promise: t.PromiseSubject.HasValue, reviewPromise: t.ReviewPromise,
			timedPromises: t.AI.ReviewWakes && t.AI.LevelBlock(t.AI.Thinking.Route("review"), Policy) is null,
			introductions: t.AI.UsesPlanning && t.AI.CharacterMemoryEnabled,
			replyBudgetBytes: requestBudgetBytes, routinePlanEdited: t.RoutinePlanEdited,
			progressReport: t.AI.UsesPlanning &&
				intent.Work is { Delegated: true } work && work.ReviewReason(t.AI, Now) is null);
	}

	private static long MoodEncounter(Turn t) => t.MemorySubject ??
		(t.Speaker is not null || t.Entrant is not null || t.Territory?.Visitor is not null || t.WarningReview?.Visitor is not null ||
			t.Npc.CombatTarget is ICharacter ? -1 : 0);

	private void FinishAppraisal(Turn t, NpcEmbodiedProtocol.Call call, NpcEmbodiedIntentEffect intent)
	{
		if (call.Handler != NpcToolHandler.Appraise) { Fail(t, "Invalid appraisal"); return; }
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
		t.Protocol = new NpcEmbodiedProtocol(t.Submissions);
		t.Observed = null;
		t.Due = Now;
		EnqueueTurn(t);
	}

	private void FinishRoutine(Turn t, NpcEmbodiedProtocol.Call call, NpcEmbodiedIntentEffect intent)
	{
		var ai = t.AI;
		if (call.Handler == NpcToolHandler.Progress)
		{
			ReportWork(t, intent, call);
			return;
		}
		if (call.Handler == NpcToolHandler.ReviewPlan)
		{
			if (!ai.Thinking.Level("reasoning", Policy, ai.Tier).Enabled) { Fail(t, "Reasoning review unavailable"); return; }
			intent.RequestPlanReview("reasoning", call.BriefReason);
			Escalate(t, "reasoning", call.BriefReason);
			return;
		}
		if (call.Handler == NpcToolHandler.Plan)
		{
			var before = intent.PlanRevision;
			if (!ApplyTierPlan(t, intent, call)) return;
			var result = PlanReceipt(before, intent.PlanRevision);
			Outcome(t, result);
			// Allow one edit and one practical response during the same wake and budget.
			if (t.RoutinePlanEdited || t.Submissions >= NpcEmbodiedProtocol.RoundLimit || !Eligible(t) || _queue.Count >= 128) return;
			t.RoutinePlanEdited = before != intent.PlanRevision || t.PlanRetried;
			t.PlanRetried = true;
			t.Protocol!.Complete(call, result);
			t.Due = Now;
			EnqueueTurn(t);
			return;
		}
		if (call.Handler == NpcToolHandler.Reappraise && !t.Appraised) { Escalate(t, "appraisal", call.BriefReason); return; }
		if (call.Handler == NpcToolHandler.Escalate) { Escalate(t, "reasoning", call.BriefReason); return; }
		if (call.Handler == NpcToolHandler.Wait) { Outcome(t, "Routine waited"); return; }
		if (!NpcEmbodiedTools.IsRoutineTool(call.Name) || !ai.Thinking.RoutineTools.Contains(call.Name) ||
		    !ai.EmbodiedTools.Contains(call.Name)) { Fail(t, "Routine action unavailable"); return; }
		if (intent.LastOutcome.StartsWith("Unconfirmed ", StringComparison.Ordinal) && !CanReconcileAction(call.Name, intent.LastOutcome))
		{
			Escalate(t, "reasoning", "Previous action is unconfirmed. Check the relevant world or fight state.");
			return;
		}
		NpcToolOutcome outcome;
		if (call.Handler == NpcToolHandler.Speak)
		{
			var text = call.Args.GetProperty("text").GetString()!.Trim();
			if (!ai.SpeakEnabled || text.Length == 0 || text.Length > ai.Gameworld.GetStaticInt("MaximumSayLength") || text.Any(char.IsControl))
			{ Fail(t, "Routine speech refused"); return; }
			intent.UpdateOutcome("Unconfirmed speech. Inspect the current world before acting again.");
			outcome = Speak(t, new NpcAgentAnswer("speak", "social", text, [], "none", 0), call)
				? NpcToolOutcome.Success("Spoke") : NpcToolOutcome.Refused("Native speech refused");
		}
		else outcome = ExecuteObserved(t, t.Observed!, call, intent);
		var receipt = ReceiptAfterTool(call.Name, outcome, intent.LastOutcome);
		intent.UpdateOutcome(receipt, t.Wake is "periodic" or "hunt");
		if (call.Handler != NpcToolHandler.Speak) Outcome(t, $"Routine {call.Name}: {receipt}");
		if (!outcome.Succeeded && ai.Thinking.Level("reasoning", Policy, ai.Tier).Enabled &&
		    intent.LastOutcome.StartsWith("Unconfirmed ", StringComparison.Ordinal))
			Escalate(t, "reasoning", $"Routine {call.Name} remains unconfirmed: {Short(outcome.Message, 100)}");
		else if (call.Capability.Effect == NpcToolEffect.Read && t.Submissions < NpcEmbodiedProtocol.RoundLimit && Eligible(t) && _queue.Count < 128)
		{
			t.SpentTools.Add(call.Name);
			// Perceived text belongs to this turn. Only the short receipt survives an interruption or reload.
			t.Protocol!.Complete(call, Short(outcome.Message, 800));
			t.Due = Now;
			EnqueueTurn(t);
		}
	}

	internal static void ObserveLessonResponse(ICharacter teacher, ICharacter pupil, IKnowledge subject, long aiId,
		string response, string? objective = null, bool refused = false)
	{
		if (Definition(teacher) is not { UsesPlanning: true, IsActive: true } ai || ai.Id != aiId ||
		    !ai.EmbodiedLessons.Contains(subject.Id) || !ai.EmbodiedTools.Contains("lesson") ||
		    NpcEmbodiedIntentEffect.For(teacher, aiId) is not { } intent) return;
		var student = teacher.Location is not null && teacher.Location == pupil.Location &&
		              teacher.RoomLayer == pupil.RoomLayer && teacher.CanSee(pupil)
			? Short(pupil.HowSeen(teacher, colour: false).RawText(), 80) : "the student";
		intent.RecordExperience(For(teacher.Gameworld).Now, "lesson", refused ? "refused" : "completed",
			$"{Short(subject.Name, 50)} for {Short(student, 52)}. Offer {response.TrimEnd('.')}.", objective,
			NpcAgentSpeech.RecognisedSubjectId(teacher, pupil));
		intent.RefreshSavedEffect();
	}

	private NpcToolOutcome ExecuteObserved(Turn t, NpcEmbodiedTools observed, NpcEmbodiedProtocol.Call call, NpcEmbodiedIntentEffect intent)
	{
		var capability = call.Capability;
		if (capability.Native is not { } native)
			return NpcToolOutcome.Refused("That tool has no native action.");
		var input = NpcActionInput.Read(native, call.Args);
		if (capability.Effect == NpcToolEffect.World)
			intent.UpdateOutcome($"Unconfirmed {call.Name}. Inspect the current world before acting again.");
		var objective = intent.Work?.Id;
		var participant = t.AI.UsesPlanning && capability.Effect == NpcToolEffect.World
			? observed.RecognisedParticipant(input) : null;
		var outcome = observed.Execute(call.Name, input);
		if (outcome.Succeeded && t.AI.UsesPlanning && t.PromiseSubject is { } speaker && RecognisedSpeaker(t) == speaker &&
		    call.Args.TryGetProperty("introduced_as", out _))
			RecordContact(t, intent, call, speaker);
		if (native.StartsMovement && outcome.Succeeded && t.Npc.Movement is { } movement)
		{
			if (t.AI.UsesPlanning) intent.BeginActivity(call.Name, DateTime.UtcNow);
			intent.WatchMovement(movement, t.Level is ("routine" or "reasoning") && t.Wake is ("periodic" or "hunt"));
		}
		if (t.AI.UsesPlanning && t.AI.ResourceMemoryLimit > 0 && outcome.Succeeded &&
		    capability.Effect == NpcToolEffect.Read && outcome.InspectionFact is { } fact)
		{
			// A look is evidence of what was in reach at that moment. It does
			// not complete an objective or replace its last action receipt.
			intent.RecordExperience(Now, call.Name, "completed", fact);
		}
		if (t.AI.UsesPlanning && capability.Effect == NpcToolEffect.World)
		{
			var receipt = ReceiptAfterTool(call.Name, outcome, intent.LastOutcome);
			var status = !outcome.Succeeded ? "refused" :
				outcome.IsPending || intent.Activity is { State: "running" } activity && activity.Tool == call.Name ? "started" : "succeeded";
			intent.RecordExperience(Now, call.Name, status, receipt, objective, participant);
			if (outcome.Obstacle is { } barrier)
				intent.ObserveBarrier(call.Name, barrier, Now);
			if (t.Speaker is not null && _sessions.TryGetValue((Id(t.Npc), Id(t.Speaker)), out var session))
			{
				session.LastAction = new(Now, Short(t.Text, 240), receipt);
				session.Speaker = t.Speaker;
				session.Subject = t.Subject;
				_lastSpeaker[Id(t.Npc)] = Id(t.Speaker);
			}
		}
		if (outcome.Succeeded && native.ReportsTerritory && TerritoryEnabled(t.AI))
			For(t.Npc.Gameworld).RecordTerritory(t.Npc, t.AI, call.Name == "emote" ? $"Your previous display: {input.Argument}" : outcome.Message);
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
