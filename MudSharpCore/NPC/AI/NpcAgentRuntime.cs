#nullable enable
using System.Runtime.CompilerServices;
using System.Threading;
using MudSharp.Accounts;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.NPC;
using MudSharp.RPG.AIStorytellers;

namespace MudSharp.NPC.AI;

/// <summary>One bounded scheduler per game. Only immutable request and accounting data leave the game thread.</summary>
internal sealed partial class NpcAgentRuntime
{
	private static readonly ConditionalWeakTable<IFuturemud, NpcAgentRuntime> Worlds = new();
	private readonly List<Turn> _queue = [];
	private readonly List<Flight> _running = [];
	private readonly Dictionary<(long Actor, long Speaker), Conversation> _sessions = [];
	private readonly Dictionary<long, long> _lastSpeaker = [];
	private readonly Dictionary<long, PendingQuestionState> _pendingQuestions = [];
	private readonly Dictionary<long, Counters> _usage = [];
	private readonly Dictionary<long, string> _last = [];
	private readonly Dictionary<long, string> _thinkingStatus = [];
	private readonly NpcAgentReferences _references = new();
	private NpcAgentWorldPolicy? _policy;
	private DateTime _nextTick;
	private DateTime _backoffUntil;
	internal IStorytellerRequestAdapter Transport { get; set; } = new NpcRequestAdapter();
	internal TimeProvider Clock { get; set; } = TimeProvider.System;
	private DateTime Now => Clock.GetUtcNow().UtcDateTime;
	private NpcAgentWorldPolicy Policy => _policy ??= NpcAgentStore.GetPolicy();
	internal static NpcAgentRuntime For(IFuturemud world) => Worlds.GetValue(world, _ => new NpcAgentRuntime());
	internal static NpcAgentWorldPolicy WorldPolicy(IFuturemud world) => For(world).Policy;

	private sealed class Counters
	{
		public long Decisions, Attention, Interested, Ignored, Replies, Dropped, Failures, Input, Output, AttentionInput, AttentionOutput;
		public readonly Dictionary<string, LevelUsage> Levels = [];
		public LevelUsage ForLevel(string level) => Levels.TryGetValue(level, out var usage) ? usage : Levels[level] = new LevelUsage();
	}

	private sealed class LevelUsage
	{
		public long Calls, Input, Output;
		public TimeSpan Elapsed;
	}

	private sealed record InteractionAction(DateTime At, string Heard, string Outcome);

	private sealed class Conversation(long definitionId, DateTime expiry)
	{
		public readonly long DefinitionId = definitionId;
		public DateTime Expires = expiry;
		public DateTime LastExchangeAtUtc;
		public InteractionAction? LastAction;
		public ICharacter? Speaker;
		public long? Subject;
		public bool UsedFallback;
		public readonly Queue<(string Question, string Answer)> Exchanges = [];
		public readonly Queue<Guid> Utterances = [];
	}

	private sealed record PendingQuestionState(long DefinitionId, ICharacter Speaker, long? Subject,
		NpcAgentPendingQuestion Question, DateTime Expires);

	private sealed class Turn(AIControlledAI ai, ICharacter npc, ICharacter? speaker, bool attention,
		string text, DateTime due, DateTime expires, long? subject, string wake, long number)
	{
		public readonly AIControlledAI AI = ai;
		public bool Preview;
		public bool ForcedPreviewLevel;
		public NpcReview[] Reviews = [];
		public long[] IncludedNotices = [];
		public readonly NpcActionPermit Permit = new(npc, ai, false, speaker);
		public readonly long Number = number;
		public readonly ICharacter Npc = npc;
		public readonly ICharacter? Speaker = speaker;
		public NpcEmbodiedProtocol? Protocol = ai.EmbodiedEnabled ? new() : null;
		public readonly string Wake = wake;
		public string Level = ai.EmbodiedEnabled && ai.ThinkingEnabled ? ai.Thinking.Route(wake) : "legacy";
		public string Handoff = "";
		public NpcAnimalSleepEffect? Sleep;
		public IReadOnlyList<NpcDreamMemory> DreamMemories = [];
		public NpcAgentPendingReply? InterruptedQuestion;
		public ICharacter? ObservedInterlocutor;
		public ICharacter? Entrant;
		public ICharacter? MemoryVisitor;
		public ICharacter? Addressee;
		public bool AddressedElsewhere;
		public bool RelationshipEdited;
		public DateTime? HeardAt;
		public NpcExchangeMemory? Exchanges;
		public string ExchangeDiagnostic = "";
		public bool BeliefEdited;
		public IReadOnlyDictionary<string, string>? BeliefSources;
		public string BeliefDiagnostic = "";
		public Dictionary<string, NpcBelief?> BeliefTargets = [];
		public SocialContact[] Contacts = [];
		public IReadOnlyList<NpcAgentMemoryNote> SocialNotes = [];
		public Dictionary<string, long> RelationshipTargets = [];
		public long? MemorySubject;
		public IReadOnlyList<NpcAgentMemoryNote>? RecallCandidates;
		public IReadOnlyList<NpcRecallMatch> Recall = [];
		public string? PendingRecallDiagnostic;
		public string? PendingSearchDiagnostic;
		public string AppraisalStimulus = "";
		public string PerceivedCue = "";
		public bool Appraised;
		public bool SearchedMemory;
		public bool WroteImpression;
		public readonly Dictionary<string, NpcAgentMemoryNote> ImpressionEvidence = [];
		public NpcPeerConversation? PeerConversation;
		public AIControlledAI? PeerSource;
		public string LevelName => Level == "legacy" && Attention ? "attention" : AIControlledAI.LevelName(Level);
		public string RouteTrace = wake;
		public PlanSnapshot ObservedPlan;
		public CompanionNotice? Companion;
		public string? TravelUpdate;
		public NpcCompanionJourney? ObservedJourney;
		public long JourneyRevision;
		public bool RoutinePlanEdited;
		public bool PlanRetried;
		public bool ReportRetried;
		public bool SituationEdited;
		public long? PromiseSubject;
		public bool ReviewPromise => PromiseSubject is { } id &&
			SituationCues.Any(x => x.Entry.Kind == "promise" && x.Entry.Subject == id);
		public IReadOnlyList<SituationCue> SituationCues = [];
		public int Submissions;
		public NpcEmbodiedTools? Observed;
		public MudSharp.Construction.IRoom? ObservedRoom;
		public MudSharp.Construction.RoomLayer ObservedLayer;
		public TerritoryStimulus? Territory;
		public MudSharp.Combat.ICombat? Fight;
		public long? DisengagementVersion;
		public Warning? WarningReview;
		public readonly HashSet<string> SourceHandles = [];
		public readonly HashSet<string> SpentTools = [];
		public readonly long? Subject = subject;
		public readonly DateTime Deadline = expires;
		public bool Attention = attention;
		public string Text = text;
		public DateTime Due = due;
		public IEffect? Recovery;
		public List<NpcAgentPassage> Passages = [];
		public Dictionary<long, string> Dependencies = [];
		public bool CharacterNotesOffered;
		public bool Cancelled;
	}

	private sealed class Flight(Turn turn, long reservation, CancellationTokenSource cancel, Task<BinaryData> response)
	{
		public Turn Turn { get; } = turn;
		public long Reservation { get; } = reservation;
		public CancellationTokenSource Cancel { get; } = cancel;
		public Task<BinaryData> Response { get; } = response;
		public DateTime RetireAfter { get; set; } = DateTime.MaxValue;
#if DEBUG
		public string DebugCredential { get; init; } = "";
#endif
		public bool WasAttention { get; } = turn.Level == "appraisal" || turn.Level == "legacy" && turn.Attention;
		public string Level { get; } = turn.Level;
		public long Started { get; } = System.Diagnostics.Stopwatch.GetTimestamp();
	}
	private Counters Counts(long id) => _usage.TryGetValue(id, out var c) ? c : _usage[id] = new();
	private static long Id(ICharacter actor) => CharacterInstanceIdentityComparer.PhysicalInstanceKey(actor);

	internal static AIControlledAI? Definition(ICharacter observer)
	{
		if (observer is not IArtificialIntelligenceControlledCharacter controlled) return null;
		AIControlledAI? choice = null;
		foreach (var ai in controlled.AIs.OfType<AIControlledAI>())
		{
			if (choice is not null) return null;
			choice = ai;
		}
		return choice;
	}

	private static bool Present(ICharacter npc, ICharacter? speaker, AIControlledAI ai, MudSharp.Combat.ICombat? fight = null, bool sleeping = false) =>
		npc.Location is not null && (speaker is null || ReferenceEquals(npc.Location, speaker.Location) &&
		npc.RoomLayer == speaker.RoomLayer && !ReferenceEquals(npc, speaker) && !speaker.State.IsDead()) &&
		(sleeping ? npc.State == CharacterState.Sleeping : npc.State.IsAble()) &&
		ai.IsActive && ai.AllowedRoomIds.Contains(npc.Location.Id) && !PrivateScene(npc) &&
		(speaker is null || !speaker.AffectedBy<NpcScenePrivacy>()) &&
		!npc.AffectedBy<IPauseAIEffect>() && !npc.AffectedBy<NpcAgentPause>() && !npc.AffectedBy<IPossessedBodyEffect>() &&
		!npc.AffectedBy<ILiveBodyPossessionEffect>() && !npc.EffectsOfType<PerformanceClaimEffect>().Any() &&
		ReferenceEquals(npc.Combat, fight) && !npc.IsPlayerCharacter &&
		(!ai.EmbodiedEnabled || npc is INPC body && npc.PermissionLevel == PermissionLevel.NPC &&
		 !npc.State.HasFlag(CharacterState.Stasis) && ai.ControllerConflict(body.AIs, body.GroupAI is not null) is null);

	internal static bool MayUseEmbodiedTool(ICharacter npc, AIControlledAI ai, string tool, bool routine) =>
		ReferenceEquals(Definition(npc), ai) && ai.EmbodiedEnabled && Present(npc, null, ai) &&
		HasToolGrant(npc, ai, tool, routine);

	internal static bool HasToolGrant(ICharacter npc, AIControlledAI ai, string tool, bool routine) =>
		ai.EmbodiedTools.Contains(tool) && WorldPolicy(npc.Gameworld).IsActive &&
		(!routine || ai.ThinkingEnabled && ai.Thinking.RoutineTools.Contains(tool) &&
			ai.Thinking.Level("routine", WorldPolicy(npc.Gameworld), ai.Tier).Enabled);

	// Hunting is the only embodied tool whose native execution intentionally continues through
	// the NPC's own resulting combat. Keep that exception narrow and tied to this live prey fight.
	internal static bool MayContinueEmbodiedHunt(ICharacter npc, AIControlledAI ai, ICharacter prey)
	{
		var fight = npc.Combat;
		if (fight is not null && (!ReferenceEquals(prey.Combat, fight) || !fight.Combatants.Contains(npc) ||
		                          !fight.Combatants.Contains(prey))) return false;
		return ReferenceEquals(Definition(npc), ai) && ai.EmbodiedEnabled && Present(npc, null, ai, fight) &&
		       ai.EmbodiedTools.Contains("hunt") && WorldPolicy(npc.Gameworld).IsActive;
	}

	private bool IsFollowup(ICharacter npc, ICharacter speaker) =>
		_lastSpeaker.GetValueOrDefault(Id(npc)) == Id(speaker) &&
		_sessions.TryGetValue((Id(npc), Id(speaker)), out var s) && s.Expires > Now;

	internal static bool CanReceivePeerLesson(ICharacter pupil, ICharacter teacher) =>
		Definition(pupil) is { EmbodiedEnabled: true, AttendPeerSpeech: true, AttendDirectSpeech: true } ai &&
		ai.EmbodiedTools.Contains("study") && (!ai.ThinkingEnabled || ai.Thinking.Route("direct") != "off") &&
		Present(pupil, teacher, ai) && pupil.CanSee(teacher);

	public static bool ListenEligible(ICharacter observer, ICharacter speaker, IPerceivable? target, NpcPeerConversation? conversation = null)
	{
		if (ReferenceEquals(speaker, observer) || Definition(observer) is not { } ai) return false;
		if (conversation is null && target is not null && !ReferenceEquals(target, observer)) return false;
		if (conversation is not null && (!conversation.HasCapacity || !ai.EmbodiedEnabled || !ai.AttendPeerSpeech ||
		    Definition(speaker) is not { IsActive: true, EmbodiedEnabled: true, AttendPeerSpeech: true })) return false;
		var runtime = For(observer.Gameworld);
		var wake = runtime.SpeechWake(ai, observer, speaker, target);
		var tiered = ai.EmbodiedEnabled && ai.ThinkingEnabled;
		var refusal = wake switch
		{
			_ when !ai.IsActive => "Definition is inactive",
			_ when !ai.AllowedRoomIds.Contains(observer.Location?.Id ?? 0) => "Room is outside the definition's allowed area",
			_ when PrivateScene(observer) => "External decisions suspended in this scene",
			_ when !Present(observer, speaker, ai) => "Body or speaker is ineligible (state, layer, combat or another controller)",
			_ when !runtime.Policy.IsActive => "World NPC service is disabled",
			"ambient" when !ai.AttendAmbientSpeech => "Ambient speech attention is off",
			"direct" when !ai.AttendDirectSpeech => "Direct speech attention is off",
			_ when tiered && ai.Thinking.Route(wake) == "off" => "Thinking route is off",
			"ambient" when !tiered && !ai.UseAttentionClassifier => "Ambient classifier is off",
			_ => null
		};
		if (refusal is null) return true;
		runtime.Journal(observer, ai).Add(runtime.Now, 0, $"Filtered {wake}", refusal);
		return false;
	}

	private string SpeechWake(AIControlledAI ai, ICharacter npc, ICharacter speaker, IPerceivable? target)
	{
		if (target is not null) return ReferenceEquals(target, npc) ? "direct" : "ambient";
		return ai.AttendFollowupSpeech && (IsFollowup(npc, speaker) ||
		       _journeys.TryGetValue(npc, out var trip) && trip.WithPartner(speaker) && ai.Thinking.Route("followup") != "off")
			? "followup" : "ambient";
	}

	public static void ObserveSpeech(ICharacter observer, ICharacter speaker, IPerceivable? target, string perceived, Guid utteranceId,
		NpcPeerConversation? conversation = null)
	{
		if (string.IsNullOrWhiteSpace(perceived) || !ListenEligible(observer, speaker, target, conversation)) return;
		var runtime = For(observer.Gameworld);
		var ai = Definition(observer)!;
		runtime.Enqueue(ai, observer, speaker, runtime.SpeechWake(ai, observer, speaker, target), perceived, utteranceId,
			conversation, target as ICharacter, target is not null && !ReferenceEquals(target, observer), conversation is not null || target is null);
	}

	private void Enqueue(AIControlledAI ai, ICharacter npc, ICharacter speaker, string wake, string text, Guid utterance,
		NpcPeerConversation? conversation, ICharacter? addressee, bool addressedElsewhere, bool roomRemark)
	{
		var attention = wake == "ambient";
		var key = (Actor: Id(npc), Speaker: Id(speaker));
		var pending = _queue.FirstOrDefault(x => ReferenceEquals(x.Npc, npc) && ReferenceEquals(x.Speaker, speaker) &&
		                                        ReferenceEquals(x.PeerConversation, conversation) &&
		                                        (!(ai.UsesSocialMemory || ai.UsesExchangeMemory) || ReferenceEquals(x.Addressee, addressee) &&
		                                         x.AddressedElsewhere == addressedElsewhere) &&
		                                        (!ai.ThinkingEnabled || x.Wake == wake) && x.Submissions == 0 && !(x.Protocol?.Rounds > 0));
		if (pending is null && (_queue.Count >= 128 || _queue.Count(t => ReferenceEquals(t.Npc, npc)) >= 8))
		{
			var atNpcLimit = _queue.Count(t => ReferenceEquals(t.Npc, npc)) >= 8;
			var expendable = _queue.LastOrDefault(t => t.Attention && (!atNpcLimit || ReferenceEquals(t.Npc, npc)));
			if (attention || expendable is null)
			{
				Counts(ai.Id).Dropped++;
				Journal(npc, ai).Add(Now, 0, $"Dropped {wake}", "Queue is full");
				return;
			}
			Trace(expendable, "Dropped", "Queue capacity reserved for addressed speech");
			_queue.Remove(expendable);
		}
		if (_sessions.TryGetValue(key, out var oldSession) && oldSession.Expires <= Now)
		{
			_sessions.Remove(key);
			if (_lastSpeaker.GetValueOrDefault(key.Actor) == key.Speaker) _lastSpeaker.Remove(key.Actor);
		}
		if (!_sessions.TryGetValue(key, out var session))
		{
			if (_sessions.Count >= SessionLimit)
			{
				var stale = _sessions.MinBy(x => x.Value.Expires).Key;
				_sessions.Remove(stale);
				if (_lastSpeaker.GetValueOrDefault(stale.Actor) == stale.Speaker) _lastSpeaker.Remove(stale.Actor);
			}
			_sessions[key] = session = new(ai.Id, Now + ai.SessionTimeout);
		}
		if (session.Utterances.Contains(utterance))
		{
			Journal(npc, ai).Add(Now, 0, $"Filtered {wake}", "Duplicate utterance");
			return;
		}
		if (ai.EmbodiedEnabled && !attention)
			Discard(t => ReferenceEquals(t.Npc, npc) && t.Speaker is null, "Interrupted by a speaker");
		session.Utterances.Enqueue(utterance);
		while (session.Utterances.Count > 16) session.Utterances.Dequeue();
		session.Expires = Now + ai.SessionTimeout;
		text = text.RawText();
		if (text.Length > 1500) text = text[..1500];
		if (pending is not null && pending.Text.Length + text.Length > 2500)
		{
			Trace(pending, "Dropped", "Speech batch is full");
			return;
		}
		NpcAgentPendingReply? interruptedQuestion = null;
		var subject = NpcAgentSpeech.RecognisedSubjectId(npc, speaker);
		if (!addressedElsewhere && _pendingQuestions.TryGetValue(key.Actor, out var pendingQuestion) && pendingQuestion.DefinitionId == ai.Id &&
		    ReferenceEquals(pendingQuestion.Speaker, speaker) && pendingQuestion.Subject == subject)
		{
			interruptedQuestion = pendingQuestion.Question.ForInterruption(Now, pendingQuestion.Expires, true);
			_pendingQuestions.Remove(Id(npc));
		}
		if (pending is not null)
		{
			pending.InterruptedQuestion ??= interruptedQuestion;
			pending.Text += "\n" + text;
			if (roomRemark) RecordRoomRemark(npc, ai, pending.Number, text);
			Journal(npc, ai).Add(Now, pending.Number, $"Heard ({wake})", text, true);
			Trace(pending, "Batched", "Added speech to pending turn");
			pending.Attention &= attention;
			return;
		}
		// A later direct remark enters the queue behind the current answer. The
		// completed exchange will be part of its context when that remark runs.
		var turn = new Turn(ai, npc, speaker, attention, text, Now + ai.DebounceWindow, Now + ai.DecisionDeadline,
			subject, wake, ++_nextTurn);
		if (conversation is not null && !conversation.TryAdmit()) return;
		turn.HeardAt = Now;
		turn.Addressee = addressee;
		turn.AddressedElsewhere = addressedElsewhere;
		turn.PeerConversation = conversation;
		turn.PeerSource = conversation is null ? null : Definition(speaker);
		turn.InterruptedQuestion = interruptedQuestion;
		EnqueueTurn(turn);
		if (roomRemark) RecordRoomRemark(npc, ai, turn.Number, text);
		Journal(npc, ai).Add(Now, turn.Number, $"Heard ({wake})", text, true);
		Trace(turn, "Queued", $"{wake} -> {turn.LevelName}");
	}

	private void Cancel(Flight flight)
	{
		flight.Turn.Cancelled = true;
		flight.RetireAfter = Now.AddSeconds(1);
		_ = flight.Cancel.CancelAsync().ContinueWith(t => _ = t.Exception,
			CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted, TaskScheduler.Default);
	}

	public static void Invalidate(ICharacter actor, bool preserveOutgoingWarning = false, bool moved = false, bool combatChange = false, bool leftCombat = false)
	{
		NpcActionPermit.Revoke(actor, leftCombat);
		if (actor.Gameworld is null || !Worlds.TryGetValue(actor.Gameworld, out var r)) return;
		if (moved && actor.IsPlayerCharacter && actor.AffectedBy<NpcScenePrivacy>()) SuspendScene(actor);
		if (!moved)
		{
			if (!combatChange && r._patrols.Count > 0)
			{
				if (r._patrols.TryGetValue(actor, out var intent)) ReleasePatrol(intent);
				else if (actor.Party is { Leader: { } leader } party && r._patrols.TryGetValue(leader, out var owner) &&
				         owner.Patrol?.Roster.Contains(actor.Id) == true)
					ReleasePatrol(owner, party);
			}
			JourneyFor(actor)?.Close("Travel interrupted.", notify: false);
			r._companionNotices.Remove(actor);
		}
		r._roomConversations.Remove(actor);
		r._territory.Remove(actor);
		if (!preserveOutgoingWarning) r._warnings.Remove(actor);
		r._visits.Remove(actor);
		r._combatReviews.Remove(actor);
		if (r.Occupied == 0 && r._queue.Count == 0 && r._sessions.Count == 0 && r._pendingQuestions.Count == 0) return;
		r.Discard(t => ReferenceEquals(t.Npc, actor) || ReferenceEquals(t.Speaker, actor) || ReferenceEquals(t.ObservedInterlocutor, actor));
		var id = Id(actor);
		foreach (var key in r._sessions.Keys.Where(k => k.Actor == id || k.Speaker == id).ToArray()) r._sessions.Remove(key);
		foreach (var key in r._pendingQuestions.Where(x => x.Key == id || Id(x.Value.Speaker) == id).Select(x => x.Key).ToArray())
			r._pendingQuestions.Remove(key);
		r._lastSpeaker.Remove(id);
		r._last.Remove(id);
	}

	public static void Invalidate(AIControlledAI ai)
	{
		NpcActionPermit.Revoke(ai);
		if (!Worlds.TryGetValue(ai.Gameworld, out var r)) return;
		foreach (var pair in r._roomConversations.Where(x => x.Value.Definition == ai.Id).ToArray())
			r._roomConversations.Remove(pair.Key);
		foreach (var pair in r._territory.Where(x => x.Value.Definition == ai.Id).ToArray())
			r._territory.Remove(pair.Key);
		r.ReleaseJourneys(ai);
		r.ReleasePatrols(ai);
		r.Discard(t => t.AI.Id == ai.Id);
		foreach (var pair in r._warnings.Where(x => ReferenceEquals(x.Value.Definition, ai)).ToArray())
			r._warnings.Remove(pair.Key);
		foreach (var pair in r._sessions.Where(x => x.Value.DefinitionId == ai.Id).ToArray())
		{
			r._sessions.Remove(pair.Key);
			r._lastSpeaker.Remove(pair.Key.Actor);
		}
		foreach (var key in r._pendingQuestions.Where(x => x.Value.DefinitionId == ai.Id).Select(x => x.Key).ToArray())
			r._pendingQuestions.Remove(key);
		r._references.Clear();
	}

	public static void Invalidate(IFuturemud world)
	{
		NpcActionPermit.Revoke(world);
		if (!Worlds.TryGetValue(world, out var r)) return;
		r.ReleaseJourneys();
		r.ReleasePatrols();
		r.Discard(_ => true);
		r._sessions.Clear();
		r._roomConversations.Clear();
		r._territory.Clear();
		r._warnings.Clear();
		r._visits.Clear();
		r._combatReviews.Clear();
		r._pendingQuestions.Clear();
		r._lastSpeaker.Clear();
		r._references.Clear();
#if DEBUG
		r._debug = null;
#endif
		r._policy = null;
	}

	private void Discard(Predicate<Turn> predicate, string reason = "Actor or configuration changed")
	{
		_queue.RemoveAll(t =>
		{
			if (!predicate(t)) return false;
			Trace(t, "Cancelled", reason);
			return true;
		});
		foreach (var pending in _admitting.Where(x => !x.Turn.Cancelled && predicate(x.Turn)))
		{
			Trace(pending.Turn, "Cancelled", reason);
			pending.Invalidate();
		}
		foreach (var flight in _running.Where(x => !x.Turn.Cancelled && predicate(x.Turn)))
		{
			Trace(flight.Turn, "Cancelled", reason);
			Cancel(flight);
		}
	}

	private bool Eligible(Turn t) => !t.Cancelled && t.Permit.Current && (t.Territory is null || t.Territory.Valid(t.Npc, t.AI)) && Now < t.Deadline && Policy.IsActive &&
		ReferenceEquals(Definition(t.Npc), t.AI) && Present(t.Npc, t.Speaker, t.AI, t.Fight, t.Sleep is not null) && ValidDream(t) && ValidWarningReview(t) &&
		(t.Companion is not { } notice || t.Submissions != 0 || notice.Journey.Revision == notice.Revision) &&
		(t.DisengagementVersion is not { } version ||
			version == CombatVersion(t.Npc) && MayReviewDisengagement(t.AI, t.Npc)) &&
		(t.MemoryVisitor is null || t.MemoryVisitor.RoomLayer == t.Npc.RoomLayer &&
			NpcAgentSpeech.RecognisedSubjectId(t.Npc, t.MemoryVisitor) == t.MemorySubject) &&
		(t.Entrant is null || t.Entrant.Location == t.Npc.Location && t.Entrant.RoomLayer == t.Npc.RoomLayer && t.Npc.CanSee(t.Entrant)) &&
		(t.PeerSource is null || (t.Speaker is not null && ReferenceEquals(Definition(t.Speaker), t.PeerSource) &&
			t.PeerSource.IsActive && t.PeerSource.AttendPeerSpeech && t.PeerSource.EmbodiedEnabled &&
			t.AI.AttendPeerSpeech && t.AI.EmbodiedEnabled)) &&
		(t.Speaker is null ? t.AI.EmbodiedEnabled : NpcAgentSpeech.RecognisedSubjectId(t.Npc, t.Speaker) == t.Subject);

	// A world has a single game-loop owner. Reclaim its abandoned slots before
	// players can ask for usage or start new work, even with the service disabled.
	internal static void Start(IFuturemud world)
	{
		var runtime = For(world);
		try { runtime._accounting.Recover(); }
		catch (Exception ex)
		{
			runtime._tickFailures++;
			world.DebugMessage($"AI NPC reservation recovery deferred ({ex.GetType().Name}). Admission will retry before sending.");
		}
	}

	public static void Process(IFuturemud world)
	{
		if (!Worlds.TryGetValue(world, out var r) || r.Now < r._nextTick) return;
		var now = r.Now;
		if (r._nextTick != default) Sample(r._tickDelay, (now - r._nextTick).TotalMilliseconds);
		r._nextTick = now.AddMilliseconds(200);
		var started = System.Diagnostics.Stopwatch.GetTimestamp();
		try { r.Tick(); }
		catch (Exception ex) { r.ProcessingFailure(world, ex); }
		finally { Sample(r._tickDurations, System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds); }
	}

	private void ProcessingFailure(IFuturemud world, Exception ex)
	{
		_tickFailures++;
		_backoffUntil = Now.AddSeconds(5);
		if (_tickFailures == 1 || _tickFailures % 100 == 0)
			world.DebugMessage($"AI NPC processing deferred ({ex.GetType().Name}). See ai agent health.");
	}

	// A delay's estimated expiry can fall just before the game removes it.
	// Wait for the specific effect, never for an unrelated later action.
	internal static bool RecoveryComplete(ICharacter actor, IEffect? recovery) =>
		recovery is null || !actor.Effects.Any(x => ReferenceEquals(x, recovery));

	private void Tick()
	{
#if DEBUG
		if (_debug?.Expires <= Now) _debug = null;
#endif
		CheckJourneys();
		if (Occupied == 0 && _queue.Count == 0 && _sessions.Count == 0 && _pendingQuestions.Count == 0 &&
		    _unsettled.Count == 0 && _retired.Count == 0) return;
		ProcessCalls();
	}

	private void Fail(Turn t, string reason)
	{
		Counts(t.AI.Id).Failures++;
		Outcome(t, reason);
		if (t.Protocol is not null || t.Speaker is null || t.Attention || !Eligible(t) || !t.AI.SpeakEnabled || string.IsNullOrWhiteSpace(t.AI.FallbackText)) return;
		if (_sessions.TryGetValue((Id(t.Npc), Id(t.Speaker)), out var s) && !s.UsedFallback)
		{
			s.UsedFallback = NpcAgentSpeech.TrySpeak(t.Npc, t.Speaker, t.AI.FallbackText);
			if (s.UsedFallback) Journal(t.Npc, t.AI).Add(Now, t.Number, "Said (fallback)", t.AI.FallbackText, true);
		}
	}

	public static string Status(ICharacter voyeur, ICharacter npc)
	{
		if (Definition(npc) is not { } ai) return "This character requires exactly one AI Controlled definition.".ColourError();
		var r = For(npc.Gameworld);
		var sb = new StringBuilder();
		sb.AppendLine($"AI NPC Runtime Status: {npc.HowSeen(voyeur)}".GetLineWithTitle(voyeur, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine();
		sb.AppendLine($"Definition: {ai.Name.ColourName()} (#{ai.Id.ToString("N0", voyeur).ColourValue()})");
		sb.AppendLine($"Definition valid: {ai.IsReadyToBeUsed.ToColouredString()}");
		if (npc is INPC body && ai.ControllerConflict(body.AIs, body.GroupAI is not null) is { } conflict)
			sb.AppendLine(conflict.ColourError());
		sb.AppendLine($"Definition Active: {ai.IsActive.ToColouredString()}");
		sb.AppendLine($"World Service Active: {r.Policy.IsActive.ToColouredString()}");
		sb.AppendLine($"Provider Key Configured: {(!string.IsNullOrWhiteSpace(npc.Gameworld.GetStaticConfiguration("GPT_Secret_Key"))).ToColouredString()}");
		sb.AppendLine($"Paused on this body: {npc.AffectedBy<NpcAgentPause>().ToColouredString()}");
		sb.AppendLine($"Area Eligible: {ai.AllowedRoomIds.Contains(npc.Location?.Id ?? 0).ToColouredString()}");
		if (PrivateScene(npc)) sb.AppendLine("External decisions are suspended in this scene.".ColourError());
		try
		{
			var bodyBudget = NpcAgentStore.Budget(ai.Id, Id(npc));
			var remaining = Math.Max(0, ai.DailyTokenLimit - bodyBudget.Tokens);
			var hourly = Math.Max(0, ai.HourlyRequestLimit - bodyBudget.ThisHour);
			var world = Math.Max(0, r.Policy.WorldDailyTokenLimit - NpcAgentStore.Budget().Tokens);
			sb.AppendLine($"Calls left this hour: {hourly.ToStringN0Colour(voyeur)}    Daily tokens left: {remaining.ToStringN0Colour(voyeur)} body / {world.ToStringN0Colour(voyeur)} world");
			if (remaining == 0 || hourly == 0 || world == 0)
				sb.AppendLine("An allowance is exhausted. Check ai agent health and the UTC reset window.".ColourError());
		}
		catch (Exception) { sb.AppendLine("Budget information unavailable.".ColourError()); }
		sb.AppendLine();
		sb.AppendLine("Runtime Work".GetLineWithTitleInner(voyeur, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine();
		sb.AppendLine($"Queued Turns: {r._queue.Count(x => x.Npc == npc).ToStringN0Colour(voyeur)}");
		sb.AppendLine($"Awaiting Reservation: {r._admitting.Count(x => x.Turn.Npc == npc).ToStringN0Colour(voyeur)}");
		sb.AppendLine($"Running Turns: {r._running.Count(x => x.Turn.Npc == npc).ToStringN0Colour(voyeur)}");
		if (voyeur.Account.Authority.Level >= PermissionLevel.SeniorAdmin)
			sb.AppendLine($"Last decision: {r._last.GetValueOrDefault(Id(npc), "No result recorded").ColourValue()}");
		if (voyeur.Account.Authority.Level >= PermissionLevel.SeniorAdmin && ai.EmbodiedEnabled && NpcEmbodiedIntentEffect.For(npc, ai.Id) is { } intent)
		{
			sb.AppendLine();
			sb.AppendLine("Current Agenda".GetLineWithTitleInner(voyeur, Telnet.Cyan, Telnet.BoldWhite));
			sb.AppendLine($"{(ai.ThinkingEnabled ? "Short-Term Plan" : "Goal")}: {intent.Agenda.Wrap(voyeur.InnerLineFormatLength).ColourValue()}");
			sb.AppendLine($"Immediate Plan: {intent.NextStep.Wrap(voyeur.InnerLineFormatLength).ColourValue()}");
			sb.AppendLine($"Latest action outcome: {intent.LastOutcome.Wrap(voyeur.InnerLineFormatLength).ColourValue()}");
			if (ai.ThinkingEnabled)
			{
				var mood = intent.Mood(ai.Thinking.Baseline, r.Now, ai.Thinking.Moods);
				sb.AppendLine($"Thinking Route: {r._thinkingStatus.GetValueOrDefault(Id(npc), "No turn this boot").ColourValue()}");
				sb.AppendLine($"Mood: {mood.Key.ColourName()} (intensity {mood.Intensity.ToStringN0Colour(voyeur)})");
				if (mood.Intensity > 0 && intent.MoodExpiresUtc is { } expires)
					sb.AppendLine($"Mood returns to baseline (UTC): {expires.ToString("g", voyeur).ColourValue()}");
				sb.AppendLine($"Standing Instruction: {intent.Instruction.ColourValue()}");
				sb.AppendLine($"Long-Term Plan: {intent.MediumGoal.ColourValue()}");
				sb.AppendLine($"Last Plan Outcome: {intent.PlanOutcome.ColourValue()}");
				sb.AppendLine($"Plan Revision: {intent.PlanRevision.ToStringN0Colour(voyeur)}");
			}
			if (intent.Patrol is { } saved && saved.Assignment == ai.PatrolAssignment)
			{
				var state = saved.Reconcile(npc.Location?.Id, npc.Movement is not null);
				sb.AppendLine("Patrol".GetLineWithTitleInner(voyeur, Telnet.Cyan, Telnet.BoldWhite));
				sb.AppendLine($"Status: {(state.Running ? state.Deadline <= r.Now ? "expired" : "underway" : state.Result).ColourValue()}");
				if (state.Discretionary)
				{
					sb.AppendLine($"Purpose: {state.Purpose.ColourValue()}");
					sb.AppendLine($"Return when: {state.ReturnWhen.ColourValue()}");
				}
				sb.AppendLine($"Recruits: {state.Roster.Select(x => x.ToStringN0Colour(voyeur)).ListToString()}");
				sb.AppendLine($"Confirmed crossings: {state.Legs.ToStringN0Colour(voyeur)}    Pending: {state.Crossing.ToColouredString()}");
				sb.AppendLine($"Deadline: {state.Deadline.ToString("g", voyeur).ColourValue()} UTC");
			}
			else if (intent.Patrol is not null && ai.PatrolConfigured)
				sb.AppendLine("The order has changed since the last outing. Earlier intentions may need review.".ColourError());
			sb.Append(r.WakeSummary(voyeur, ai, intent));
		}
		return sb.ToString();
	}

	public static string Usage(ICharacter voyeur, AIControlledAI ai)
	{
		var c = For(ai.Gameworld).Counts(ai.Id);
		var sb = new StringBuilder();
		sb.AppendLine($"AI NPC Usage: {ai.Name} (#{ai.Id.ToString("N0", voyeur)})".GetLineWithTitle(voyeur, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine("Counters are since this server boot.");
		sb.AppendLine();
		sb.AppendLine("Activity".GetLineWithTitleInner(voyeur, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine();
		sb.AppendLine($"Decisions: {c.Decisions.ToStringN0Colour(voyeur)}");
		sb.AppendLine($"Attention Checks: {c.Attention.ToStringN0Colour(voyeur)}");
		sb.AppendLine($"Interested / Ignored: {c.Interested.ToStringN0Colour(voyeur)} / {c.Ignored.ToStringN0Colour(voyeur)}");
		sb.AppendLine($"Replies: {c.Replies.ToStringN0Colour(voyeur)}");
		sb.AppendLine($"Dropped Turns: {c.Dropped.ToStringN0Colour(voyeur)}");
		sb.AppendLine($"Failures: {c.Failures.ToStringN0Colour(voyeur)}");
		sb.AppendLine();
		sb.AppendLine("Token Usage".GetLineWithTitleInner(voyeur, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine();
		sb.AppendLine($"Decision Input / Output: {c.Input.ToStringN0Colour(voyeur)} / {c.Output.ToStringN0Colour(voyeur)}");
		sb.AppendLine($"Attention Input / Output: {c.AttentionInput.ToStringN0Colour(voyeur)} / {c.AttentionOutput.ToStringN0Colour(voyeur)}");
		if (ai.ThinkingEnabled)
		{
			sb.AppendLine("Thinking Levels".GetLineWithTitleInner(voyeur, Telnet.Cyan, Telnet.BoldWhite));
			foreach (var name in ThinkingLevels)
			{
				var level = c.ForLevel(name);
				sb.AppendLine($"{name.ColourName()}: {level.Calls.ToStringN0Colour(voyeur)} calls, " +
				              $"{level.Input.ToStringN0Colour(voyeur)} input / {level.Output.ToStringN0Colour(voyeur)} output tokens, " +
				              $"{level.Elapsed.Describe(voyeur)} total response time");
			}
		}
		return sb.ToString();
	}

	public static string Preview(ICharacter voyeur, AIControlledAI ai, string question)
	{
		var hits = For(ai.Gameworld)._references.Search(ai, question, "");
		var sb = new StringBuilder();
		sb.AppendLine($"AI NPC Knowledge Preview: {ai.Name}".GetLineWithTitle(voyeur, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine();
		sb.AppendLine("Question:");
		sb.AppendLine(question.Wrap(voyeur.InnerLineFormatLength).ColourCommand());
		sb.AppendLine();
		sb.AppendLine("Matching Granted References".GetLineWithTitleInner(voyeur, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine();
		if (hits.Count == 0)
		{
			sb.AppendLine("No granted reference documents matched this question.".ColourError());
		}
		else
		{
			foreach (var hit in hits)
			{
				sb.AppendLine($"{hit.Title.ColourName()} ({hit.Handle.ColourValue()})");
			}
		}
		sb.AppendLine();
		sb.AppendLine("Response Configuration".GetLineWithTitleInner(voyeur, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine();
		sb.AppendLine($"Knowledge Mode: {(ai.GroundedKnowledge ? "grounded" : "personal").ColourValue()}");
		sb.AppendLine($"Speaking / Waiting: {ai.SpeakEnabled.ToColouredString()} / {ai.WaitEnabled.ToColouredString()}");
		sb.AppendLine($"Tier: {ai.Tier.ColourValue()}");
		sb.AppendLine($"Input / Output Tokens: {ai.InputTokenLimit.ToStringN0Colour(voyeur)} / {ai.OutputTokenLimit.ToStringN0Colour(voyeur)}");
		return sb.ToString();
	}
}
