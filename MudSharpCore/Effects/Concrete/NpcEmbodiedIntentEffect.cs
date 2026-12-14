#nullable enable
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using MudSharp.Database;
using MudSharp.Movement;
using MudSharp.NPC.AI;

namespace MudSharp.Effects.Concrete;

/// <summary>Durable, per-physical-character agenda state for one AI Controlled definition.</summary>
public sealed partial class NpcEmbodiedIntentEffect : Effect
{
	private const int MoodMaximumIntensity = 3;
	private static readonly TimeSpan MoodDecayInterval = TimeSpan.FromHours(1);
	private static readonly TimeSpan MoodRepeatWindow = TimeSpan.FromSeconds(30);

	public long AiId { get; }
	internal string LastDream { get; private set; } = "";
	internal NpcResourceRecollections Resources { get; } = new();
	internal NpcPortfolio Portfolio { get; private set; } = NpcPortfolio.Empty;
	internal NpcWorkingPlan? Work => Portfolio.Active;
	internal NpcPatrolProgress? Patrol { get; private set; }
	internal IParty? PatrolParty { get; set; }
	internal ICharacter? PatrolVolunteer { get; set; }
	private string _agenda = string.Empty;
	private string _mediumGoal = string.Empty;
	private bool _characterPlanFieldsBound;
	private bool _characterPlanFieldsInitialised;
	private bool _shortPlanDirty;
	private string _mirroredObjective = "";
	internal bool MirrorsWork => Work is { } plan && plan.Id == _mirroredObjective && Agenda == plan.Objective;
	private bool _longPlanDirty;
	public string Agenda => _characterPlanFieldsBound && Owner is ICharacter character
		? character.ShortTermPlan ?? string.Empty
		: _agenda;
	public string NextStep { get; private set; } = string.Empty;
	public string Instruction { get; private set; } = string.Empty;
	public string MediumGoal => _characterPlanFieldsBound && Owner is ICharacter character
		? character.LongTermPlan ?? string.Empty
		: _mediumGoal;
	public string Interpretation { get; private set; } = string.Empty;
	public string MoodKey { get; private set; } = string.Empty;
	public string MoodCause { get; private set; } = "";
	public string MoodCue { get; private set; } = "";
	public long MoodSubject { get; private set; }
	private long _moodCauseAudience;
	private string _lastPeriodicStimulus = "";
	public int MoodIntensity { get; private set; }
	public DateTime MoodUpdatedUtc { get; private set; } = DateTime.MinValue;
	public DateTime? MoodExpiresUtc => MoodIntensity <= 0 || MoodUpdatedUtc == DateTime.MinValue
		? null
		: MoodUpdatedUtc.AddTicks(MoodIntensity * MoodDecayInterval.Ticks);
	public long PlanRevision { get; private set; }
	public string LastPlanWriter { get; private set; } = string.Empty;
	public string PendingReviewLevel { get; private set; } = string.Empty;
	public string PendingReviewReason { get; private set; } = string.Empty;
	public long PendingReviewRevision { get; private set; }
	public DateTime EarliestWakeUtc { get; private set; } = DateTime.MinValue;
	public DateTime EarliestEntryWakeUtc { get; private set; } = DateTime.MinValue;
	public string LastOutcome { get; private set; } = "No action recorded.";
	public string PlanOutcome { get; private set; } = string.Empty;
	public long Version { get; private set; }
	private bool _persistencePending;
	private Action? _pendingCourtChanges;
	internal const string WithdrawalQueued = "You queued one withdrawal. You may be opposed. Check your position and fight again.";
	internal const string MovementStarted = "Movement started. Observe again after movement.";
	private IMovement? _expectedMovement;
	private long? _movementPlanRevision;
	private string _lastMoodAppraisalKey = string.Empty;
	private DateTime _lastMoodAppraisalUtc = DateTime.MinValue;
	private readonly Dictionary<string, (DateTime HourUtc, int Count)> _levelUsage = new(StringComparer.Ordinal);

	public NpcEmbodiedIntentEffect(ICharacter owner, long aiId) : base(owner)
	{
		if (aiId <= 0) throw new ArgumentOutOfRangeException(nameof(aiId));
		AiId = aiId;
	}

	private NpcEmbodiedIntentEffect(XElement root, IPerceivable owner) : base(root, owner)
	{
		var data = root.Element("Effect");
		AiId = ReadLong(data, "Ai");
		Resources.Load(data?.Element("Resources"));
		Activity = NpcActivity.Load(data?.Element("Activity"));
		LoadExperience(data?.Element("Experience"));
		LastReviewUtc = ReadUtc(data?.Element("LastReviewUtc")?.Value);
		ReviewQuietUntil = ReadUtc(data?.Element("ReviewQuietUntil")?.Value);
		LoadSituations(data?.Element("Situations"));
		Portfolio = NpcPortfolio.Load(data?.Element("Portfolio"), data?.Element("WorkingPlan"));
		LoadObjectiveEvidence(data?.Element("ObjectiveEvidence"));
		_mirroredObjective = ReadBoundedString(data, "MirroredObjective", 13);
		Patrol = NpcPatrolProgress.Load(data?.Element("Patrol"));
		LastDream = ReadBoundedString(data, "LastDream", 200);
		_agenda = ReadBoundedString(data, "Agenda", 8_000);
		NextStep = ReadBoundedString(data, "NextStep", 4_000);
		_immediateContext = PlanContext.Read(data?.Element("ImmediateContext"), NextStep);
		_shortContext = PlanContext.Read(data?.Element("ShortContext"), _agenda);
		Instruction = ReadBoundedString(data, "Instruction", 1_200);
		_mediumGoal = ReadBoundedString(data, "MediumGoal", Math.Max(240, owner.Gameworld.GetStaticInt("MaximumLongTermPlanLength")));
		Interpretation = ReadBoundedString(data, "Interpretation", 500);
		MoodCause = ReadBoundedString(data, "MoodCause", 240);
		MoodCue = ReadBoundedString(data, "MoodCue", 160);
		MoodSubject = ReadLong(data, "MoodSubject");
		_moodCauseAudience = data?.Element("MoodCauseAudience") is null ? MoodSubject : ReadLong(data, "MoodCauseAudience");
		_lastPeriodicStimulus = ReadBoundedString(data, "PeriodicStimulus", 64);
		_lastMoodAppraisalKey = ReadBoundedString(data, "MoodStimulus", 64);
		_lastMoodAppraisalUtc = ReadUtc(data?.Element("MoodUpdatedUtc")?.Value);
		MoodKey = ReadBoundedString(data, "MoodKey", 80);
		MoodIntensity = (int)Math.Clamp(ReadLong(data, "MoodIntensity"), 0L, MoodMaximumIntensity);
		MoodUpdatedUtc = ReadUtc(data?.Element("MoodUpdatedUtc")?.Value);
		EarliestEntryWakeUtc = ReadUtc(data?.Element("EarliestEntryWakeUtc")?.Value);
		PlanRevision = ReadLong(data, "PlanRevision");
		LastPlanWriter = ReadBoundedString(data, "LastPlanWriter", 40);
		PendingReviewLevel = ReadBoundedString(data, "PendingReviewLevel", 20);
		PendingReviewReason = ReadBoundedString(data, "PendingReviewReason", 240);
		PendingReviewRevision = ReadLong(data, "PendingReviewRevision");
		_characterPlanFieldsBound = bool.TryParse(data?.Element("CharacterPlanFieldsBound")?.Value, out var plansBound) && plansBound;
		_characterPlanFieldsInitialised = bool.TryParse(data?.Element("CharacterPlanFieldsInitialised")?.Value, out var plansInitialised) && plansInitialised;
		if (_characterPlanFieldsBound && Owner is ICharacterInstance { IsPrimaryInstance: false } secondary)
		{
			if (string.IsNullOrWhiteSpace(secondary.ShortTermPlan)) secondary.ShortTermPlan = _agenda;
			if (string.IsNullOrWhiteSpace(secondary.LongTermPlan)) secondary.LongTermPlan = _mediumGoal;
		}
		if (data?.Element("LevelUsage") is { } usage)
		{
			foreach (var level in usage.Elements("Level"))
			{
				var name = level.Attribute("name")?.Value;
				var hour = ReadUtc(level.Attribute("hour")?.Value);
				var count = int.TryParse(level.Attribute("count")?.Value, NumberStyles.Integer,
					CultureInfo.InvariantCulture, out var parsedCount) ? parsedCount : 0;
				if (IsThinkingLevel(name) && hour != DateTime.MinValue && count > 0)
					_levelUsage[name!] = (hour, count);
			}
		}
		LastOutcome = ReadBoundedString(data, "LastOutcome", 1_000);
		PlanOutcome = ReadBoundedString(data, "PlanOutcome", 1_000);
		const string travelBeforeReload = "Travel had started before reload. Check your surroundings to confirm where you are.";
		if (LastOutcome == WithdrawalQueued)
			LastOutcome = "A withdrawal was queued before reload. Check your position and fight again.";
		if (LastOutcome == MovementStarted) LastOutcome = travelBeforeReload;
		if (PlanOutcome == MovementStarted) PlanOutcome = travelBeforeReload;
		if (LastOutcome is TravelOffered or TravelAccepted) LastOutcome = TravelEnded;
		if (PlanOutcome is TravelOffered or TravelAccepted) PlanOutcome = TravelEnded;
		Version = ReadLong(data, "Version");
		EarliestWakeUtc = DateTime.TryParse(data?.Element("EarliestWakeUtc")?.Value, CultureInfo.InvariantCulture,
			DateTimeStyles.RoundtripKind, out var wake)
			? DateTime.SpecifyKind(wake, DateTimeKind.Utc)
			: DateTime.MinValue;
	}

	public static void InitialiseEffectType() =>
		RegisterFactory("NpcEmbodiedIntent", (xml, owner) => new NpcEmbodiedIntentEffect(xml, owner));

	protected override string SpecificEffectType => "NpcEmbodiedIntent";
	public override bool SavingEffect => true;

	/// <summary>Returns saved intent only. This method never creates or dirties an effect.</summary>
	public static NpcEmbodiedIntentEffect? For(ICharacter npc, long aiId) =>
		npc.EffectsOfType<NpcEmbodiedIntentEffect>().FirstOrDefault(x => x.AiId == aiId);

	/// <summary>Records the bounded agenda and earliest permitted follow-up wake synchronously.</summary>
	public void Change(string goal, string nextStep, DateTime nextWake)
	{
		var previousAgenda = Agenda;
		var previousNextStep = NextStep;
		goal = Bound(goal, 8_000, nameof(goal));
		nextStep = Bound(nextStep, 4_000, nameof(nextStep));
		if (_characterPlanFieldsBound && goal != previousAgenda)
			goal = Bound(goal, CharacterPlanLimit(true), nameof(goal));
		var wakeUtc = AsUtc(nextWake);
		var planChanged = previousAgenda != goal || previousNextStep != nextStep;
		var changed = planChanged || EarliestWakeUtc != wakeUtc;
		if (!changed && !_persistencePending) return;
		if (changed)
		{
			if (planChanged)
			{
				PlanRevision++;
				PlanOutcome = string.Empty;
				ClearPendingReview();
			}
			if (previousAgenda != goal)
			{
				_shortContext = ContextFor(goal, DateTime.UtcNow);
				_mirroredObjective = "";
			}
			if (previousNextStep != nextStep) _immediateContext = ContextFor(nextStep, DateTime.UtcNow);
			if (_characterPlanFieldsBound && previousAgenda != goal)
			{
				SetCharacterPlan(true, goal);
				_shortPlanDirty = true;
			}
			else if (!_characterPlanFieldsBound) _agenda = goal;
			NextStep = nextStep;
			EarliestWakeUtc = wakeUtc;
			Version++;
		}
		_persistencePending = true;
		Changed = true;
		PersistNow();
	}

	/// <summary>Uses the character's existing plans as the authoritative short and long horizons.</summary>
	public void BindCharacterPlans(bool enabled)
	{
		if (_characterPlanFieldsBound == enabled)
		{
			if (_persistencePending) PersistNow();
			return;
		}
		if (!enabled)
		{
			_agenda = Agenda;
			_mediumGoal = MediumGoal;
			_characterPlanFieldsBound = false;
			Version++;
			_persistencePending = true;
			Changed = true;
			PersistNow();
			return;
		}

		if (Owner is not ICharacter character) return;
		if (!_characterPlanFieldsBound)
		{
			if (!_characterPlanFieldsInitialised && string.IsNullOrWhiteSpace(character.ShortTermPlan) && !string.IsNullOrWhiteSpace(_agenda))
			{
				SetCharacterPlan(true, _agenda);
				_shortPlanDirty = true;
			}
			if (!_characterPlanFieldsInitialised && string.IsNullOrWhiteSpace(character.LongTermPlan) && !string.IsNullOrWhiteSpace(_mediumGoal))
			{
				SetCharacterPlan(false, _mediumGoal);
				_longPlanDirty = true;
			}
			_characterPlanFieldsBound = true;
			_characterPlanFieldsInitialised = true;
			Version++;
			_persistencePending = true;
			Changed = true;
			PersistNow();
			return;
		}

	}

	/// <summary>Debounce witnessed arrivals independently of the NPC's scheduled activities.</summary>
	public void ReserveEntryWake(DateTime nextWake)
	{
		EarliestEntryWakeUtc = AsUtc(nextWake);
		Version++;
		_persistencePending = true;
		Changed = true;
		PersistNow();
	}

	/// <summary>Replaces the durable reasoning plan. Empty fields leave their values unchanged, [clear] clears a field and [confirm] renews the immediate or short context.</summary>
	public void RevisePlan(string goal, string nextStep, string instruction, string mediumGoal, string interpretation,
		string writer = "reasoning", DateTime? reviewedUtc = null)
	{
		if (writer is not ("routine" or "reasoning"))
			throw new ArgumentException("Plan writer must be routine or reasoning.", nameof(writer));
		var confirmStep = IsConfirmation(nextStep) && NextStep.Length > 0;
		var confirmShort = IsConfirmation(goal) && Agenda.Length > 0 && !MirrorsWork;
		goal = PlanValue(goal, Agenda, 8_000, nameof(goal));
		nextStep = PlanValue(nextStep, NextStep, 4_000, nameof(nextStep));
		instruction = PlanValue(instruction, Instruction, 1_200, nameof(instruction));
		mediumGoal = PlanValue(mediumGoal, MediumGoal, 240, nameof(mediumGoal));
		if (_characterPlanFieldsBound)
		{
			if (goal != Agenda) goal = Bound(goal, CharacterPlanLimit(true), nameof(goal));
			if (mediumGoal != MediumGoal) mediumGoal = Bound(mediumGoal, CharacterPlanLimit(false), nameof(mediumGoal));
		}
		interpretation = PlanValue(interpretation, Interpretation, 500, nameof(interpretation));
		var planChanged = confirmStep || confirmShort || Agenda != goal || NextStep != nextStep || Instruction != instruction ||
		                  MediumGoal != mediumGoal || Interpretation != interpretation;
		if (!planChanged && !_persistencePending) return;
		if (planChanged)
		{
			var now = reviewedUtc ?? DateTime.UtcNow;
			if (confirmStep || NextStep != nextStep) _immediateContext = ContextFor(nextStep, now);
			if (confirmShort || Agenda != goal) _shortContext = ContextFor(goal, now);
			PlanRevision++;
			PlanOutcome = string.Empty;
		}
		if (_characterPlanFieldsBound)
		{
			if (Agenda != goal)
			{
				_mirroredObjective = "";
				SetCharacterPlan(true, goal);
				_shortPlanDirty = true;
			}
			if (MediumGoal != mediumGoal)
			{
				SetCharacterPlan(false, mediumGoal);
				_longPlanDirty = true;
			}
		}
		else
		{
			_agenda = goal;
			_mediumGoal = mediumGoal;
		}
		NextStep = nextStep;
		Instruction = instruction;
		LastPlanWriter = writer;
		Interpretation = interpretation;
		Version++;
		ClearPendingReview();
		_persistencePending = true;
		Changed = true;
		PersistNow();
	}

	/// <summary>Stores one coalesced request for the named planning tier to reconsider this plan revision.</summary>
	public bool RequestPlanReview(string level, string reason)
	{
		if (level is not ("routine" or "reasoning")) return false;
		reason = Bound(reason.Trim(), 240, nameof(reason));
		if (reason.Length == 0) return false;
		if (PendingReviewLevel == level && PendingReviewRevision == PlanRevision && PendingReviewReason == reason)
			return false;
		PendingReviewLevel = level;
		PendingReviewReason = reason;
		PendingReviewRevision = PlanRevision;
		Version++;
		_persistencePending = true;
		Changed = true;
		PersistNow();
		return true;
	}

	/// <summary>Clears the pending request after the receiving tier has considered it.</summary>
	public bool ResolvePlanReview()
	{
		if (PendingReviewLevel.Length == 0 && PendingReviewReason.Length == 0) return false;
		ClearPendingReview();
		Version++;
		_persistencePending = true;
		Changed = true;
		PersistNow();
		return true;
	}

	private void ClearPendingReview()
	{
		PendingReviewLevel = string.Empty;
		PendingReviewReason = string.Empty;
		PendingReviewRevision = 0;
	}

	private int CharacterPlanLimit(bool shortTerm) =>
		Math.Max(0, ((ICharacter)Owner).Gameworld.GetStaticInt(shortTerm ? "MaximumShortTermPlanLength" : "MaximumLongTermPlanLength"));

	private void SetCharacterPlan(bool shortTerm, string value)
	{
		if (Owner is not ICharacter character) return;
		if (shortTerm)
		{
			if (character.ShortTermPlan != value) character.ShortTermPlan = value;
		}
		else if (character.LongTermPlan != value) character.LongTermPlan = value;
	}

	/// <summary>Returns the current mood after one intensity level per elapsed hour has decayed.</summary>
	public (string Key, int Intensity) Mood(string baseline, DateTime now, IReadOnlyDictionary<string, string>? vocabulary = null)
	{
		baseline = Bound(baseline, 80, nameof(baseline));
		var elapsed = MoodUpdatedUtc == DateTime.MinValue ? TimeSpan.Zero : AsUtc(now) - MoodUpdatedUtc;
		var decay = elapsed <= TimeSpan.Zero ? 0 : (int)(elapsed.Ticks / MoodDecayInterval.Ticks);
		var intensity = Math.Max(0, MoodIntensity - decay);
		return intensity == 0 || vocabulary is not null && !vocabulary.ContainsKey(MoodKey)
			? (baseline, 0) : (MoodKey, intensity);
	}

	public string? VisibleMoodCause(int intensity, long? recognisedSubject, bool personalMemory = true)
	{
		if (intensity == 0 || MoodCause.Length == 0) return null;
		if (_moodCauseAudience == 0 || personalMemory && _moodCauseAudience > 0 && recognisedSubject == _moodCauseAudience)
			return MoodCause;
		return MoodSubject == 0 ? "Your surroundings or condition during an earlier encounter." : "A feeling left over from another encounter.";
	}

	// The feeling still decays on its original clock after staff forget its cause.
	internal bool RedactMoodEvidence(bool characterStore)
	{
		if (characterStore && _moodCauseAudience == 0 || MoodCause.Length == 0 && MoodCue.Length == 0 && _moodCauseAudience == 0) return false;
		_moodCauseAudience = MoodSubject = 0;
		MoodCause = "";
		MoodCue = "";
		Version++;
		Changed = true;
		return true;
	}

	internal void ForgetMoodEvidence(bool characterStore)
	{
		if (!RedactMoodEvidence(characterStore)) return;
		_persistencePending = true;
		PersistNow();
	}

	internal static int AppraisedIntensity(string key, int intensity, string proposed, int delta, string baseline)
	{
		if (proposed == baseline) return 0;
		if (proposed != key && proposed != baseline) return 1;
		return Math.Clamp(intensity + delta, 0, MoodMaximumIntensity);
	}

	/// <summary>Records a bounded appraisal. Repeated identical mood proposals are debounced.</summary>
	public bool Appraise(string mood, int delta, string baseline, DateTime now, string stimulus, IReadOnlyDictionary<string, string> vocabulary,
		string cause, string cue, long subject, bool periodic, long? audience = null)
	{
		baseline = Bound(baseline, 80, nameof(baseline));
		mood = Bound(mood, 80, nameof(mood));
		if (delta is < -1 or > 1) return false;
		var utcNow = AsUtc(now);
		var current = Mood(baseline, utcNow, vocabulary);
		if (mood.Equals("keep", StringComparison.OrdinalIgnoreCase)) mood = current.Key;
		if (mood.Length == 0) mood = baseline;
		if (_lastMoodAppraisalKey == stimulus && utcNow - _lastMoodAppraisalUtc < MoodRepeatWindow) return false;
		if (periodic && _lastPeriodicStimulus == stimulus) return false;
		var nextIntensity = AppraisedIntensity(current.Key, current.Intensity, mood, delta, baseline);
		if (nextIntensity == 0) mood = baseline;
		if (current.Key == mood && current.Intensity == nextIntensity && !_persistencePending) return false;
		MoodKey = nextIntensity == 0 ? baseline : mood;
		MoodIntensity = nextIntensity;
		MoodCause = nextIntensity == 0 ? "" : Bound(cause, 240, nameof(cause));
		MoodCue = nextIntensity == 0 ? "" : Bound(cue, 160, nameof(cue));
		MoodSubject = nextIntensity == 0 ? 0 : subject;
		_moodCauseAudience = nextIntensity == 0 ? 0 : audience ?? subject;
		if (periodic) _lastPeriodicStimulus = stimulus;
		MoodUpdatedUtc = utcNow;
		_lastMoodAppraisalKey = stimulus;
		_lastMoodAppraisalUtc = utcNow;
		Version++;
		_persistencePending = true;
		Changed = true;
		PersistNow();
		return true;
	}

	/// <summary>Charges one per-body per-level request in a fixed UTC hour and saves before provider submission.</summary>
	internal bool TryChargeLevel(string level, DateTime now, int hourlyCap, DateTime? reviewThrough, Action commit)
	{
		if (!IsThinkingLevel(level) || hourlyCap < 1) return false;
		var hour = UtcHour(now);
		var hadUsage = _levelUsage.TryGetValue(level, out var usage);
		var count = hadUsage && usage.HourUtc == hour ? usage.Count : 0;
		if (count >= hourlyCap) return false;

		var previous = (LastReviewUtc, Version, Pending: _persistencePending);
		var committing = false;
		try
		{
			_levelUsage[level] = (hour, count + 1);
			if (reviewThrough is { } at && at <= now && at > LastReviewUtc) LastReviewUtc = at;
			Version++;
			_persistencePending = true;
			Changed = true;
			PersistInScope(OwnerForSave(), () =>
			{
				committing = true;
				commit();
			});
			return true;
		}
		catch
		{
			LastReviewUtc = previous.LastReviewUtc;
			// Before COMMIT the entire transaction will roll back. Autosave must
			// not resurrect a rejected charge. Retain it if the commit is uncertain.
			if (!committing)
			{
				if (hadUsage) _levelUsage[level] = usage;
				else _levelUsage.Remove(level);
				Version = previous.Version;
				_persistencePending = previous.Pending;
			}
			throw;
		}
	}

	/// <summary>Synchronously records an action boundary or the resulting outcome.</summary>
	public void UpdateOutcome(string outcome, bool planRelated = false, Action? stageChanges = null)
	{
		outcome = Bound(outcome, 1_000, nameof(outcome));
		if (_pendingCourtChanges is not null) PersistNow();
		var previous = LastOutcome;
		var previousPlanOutcome = PlanOutcome;
		var changed = LastOutcome != outcome || planRelated && PlanOutcome != outcome;
		if (!changed && !_persistencePending && stageChanges is null) return;
		if (LastOutcome != outcome)
		{
			LastOutcome = outcome;
		}
		if (planRelated) PlanOutcome = outcome;
		if (changed) Version++;
		_persistencePending = true;
		Changed = true;
		_pendingCourtChanges = stageChanges;
		try { PersistNow(); }
		catch when (stageChanges is not null)
		{
			// Autosave may still run before the next independent commit succeeds.
			LastOutcome = previous;
			PlanOutcome = previousPlanOutcome;
			throw;
		}
	}

	// Native room movement resolves later, when the actor crosses or stops at the exit.
	internal void WatchMovement(IMovement movement, bool planRelated)
	{
		StopWatchingMovement();
		if (Owner is not ICharacter npc) return;
		_expectedMovement = movement;
		_movementPlanRevision = planRelated ? PlanRevision : null;
		npc.OnMoved += MovementCrossed;
		npc.OnStopMove += MovementStopped;
	}

	private void MovementCrossed(object? sender, MoveEventArgs args) => FinishMovement(args, true);
	private void MovementStopped(object? sender, MoveEventArgs args) => FinishMovement(args, false);

	private void FinishMovement(MoveEventArgs args, bool crossed)
	{
		if (!ReferenceEquals(args.Movement, _expectedMovement) || Owner is not ICharacter npc) return;
		var updatePlan = _movementPlanRevision == PlanRevision && PlanOutcome == MovementStarted;
		StopWatchingMovement();
		var tracked = Activity is { State: "running" } running && NpcCapabilityRegistry.Find(running.Tool)?.Native?.StartsMovement == true;
		if (LastOutcome != MovementStarted && !updatePlan && !tracked && Patrol is not { Crossing: true }) return;
		var exit = args.Movement.ExitFor(npc);
		// A party can be allowed to start, then stop at the door. Confirm only this
		// body's reserved leg, including when a later conversation has the spotlight.
		if (exit is not null && Patrol is { Running: true, Crossing: true } pending &&
		    pending.Waypoints[pending.Step] == exit.Origin.Id &&
		    pending.Waypoints[pending.Step + 1] == exit.Destination.Id)
			Patrol = pending.Reconcile(crossed ? exit.Destination.Id : exit.Origin.Id, false,
				crossed && pending.Discretionary && npc.Location == exit.Destination
					? npc.Location.HowSeen(npc, colour: false) : null);
		if (!crossed && exit is not null && npc is MudSharp.NPC.INPC)
			MudSharp.NPC.AI.NpcAgentRuntime.RememberStopped(npc, AiId, exit);
		if (crossed && _immediateContext is not null)
			_immediateContext = _immediateContext with { Crossed = true };
		var direction = exit?.OutboundDirectionDescription ?? "the exit";
		var result = crossed ? $"You crossed toward {direction}." : $"You stopped before crossing toward {direction}.";
		if (!crossed && exit?.Origin == npc.Location && exit?.Exit.Door is { IsOpen: false } door && npc.CanSee(door.Parent))
			result += " The door is closed.";
		if (tracked)
		{
			Activity = Activity! with { State = crossed ? "completed" : "interrupted", Outcome = result };
			RecordExperience(DateTime.UtcNow, Activity.Tool, Activity.State, result, Activity.Objective);
		}
		if (LastOutcome == MovementStarted) LastOutcome = result;
		if (updatePlan) PlanOutcome = result;
		Version++;
		RefreshSavedEffect();
	}

	public override void RemovalEffect()
	{
		StopWatchingMovement();
		NpcAgentRuntime.ReleasePatrol(this);
	}

	private void StopWatchingMovement()
	{
		if (_expectedMovement is null || Owner is not ICharacter npc) return;
		npc.OnMoved -= MovementCrossed;
		npc.OnStopMove -= MovementStopped;
		_expectedMovement = null;
		_movementPlanRevision = null;
	}

	public override string Describe(IPerceiver voyeur) =>
		$"AI Controlled NPC #{AiId.ToStringN0Colour(voyeur)} | Intent revision {Version.ToStringN0Colour(voyeur)}";

	protected override XElement SaveDefinition() => new("Effect",
		new XElement("Ai", AiId),
		Resources.Save(),
		Patrol?.Save(),
		Portfolio.Save(),
		new XElement("MirroredObjective", MirrorsWork ? _mirroredObjective : ""),
		Activity?.Save(),
		_experience.Count == 0 ? null : new XElement("Experience", _experience.Select(x => x.Save())),
		_objectiveEvidence.Count == 0 ? null : new XElement("ObjectiveEvidence", ObjectiveEvidence.Select(x => x.Save())),
		_situations.Count == 0 ? null : new XElement("Situations", _situations.Select(x => x.Save())),
		new XElement("LastDream", LastDream),
		new XElement("Agenda", new XCData(Agenda)),
		new XElement("NextStep", new XCData(NextStep)),
		_immediateContext?.Save("ImmediateContext", NextStep),
		_shortContext?.Save("ShortContext", Agenda),
		new XElement("Instruction", new XCData(Instruction)),
		new XElement("MediumGoal", new XCData(MediumGoal)),
		new XElement("Interpretation", new XCData(Interpretation)),
		new XElement("MoodKey", MoodKey),
		new XElement("MoodIntensity", MoodIntensity),
		new XElement("MoodCause", MoodCause),
		new XElement("MoodCue", MoodCue),
		new XElement("MoodSubject", MoodSubject),
		new XElement("MoodCauseAudience", _moodCauseAudience),
		new XElement("MoodStimulus", _lastMoodAppraisalKey),
		new XElement("PeriodicStimulus", _lastPeriodicStimulus),
		new XElement("MoodUpdatedUtc", AsUtc(MoodUpdatedUtc).ToString("O", CultureInfo.InvariantCulture)),
		new XElement("PlanRevision", PlanRevision),
		new XElement("CharacterPlanFieldsBound", _characterPlanFieldsBound),
		new XElement("CharacterPlanFieldsInitialised", _characterPlanFieldsInitialised),
		new XElement("LastPlanWriter", LastPlanWriter),
		new XElement("PendingReviewLevel", PendingReviewLevel),
		new XElement("PendingReviewReason", new XCData(PendingReviewReason)),
		new XElement("PendingReviewRevision", PendingReviewRevision),
		new XElement("LevelUsage", _levelUsage.OrderBy(x => x.Key, StringComparer.Ordinal)
			.Select(x => new XElement("Level", new XAttribute("name", x.Key),
				new XAttribute("hour", AsUtc(x.Value.HourUtc).ToString("O", CultureInfo.InvariantCulture)),
				new XAttribute("count", x.Value.Count)))),
		LastReviewUtc == DateTime.MinValue ? null : new XElement("LastReviewUtc", LastReviewUtc),
		ReviewQuietUntil == DateTime.MinValue ? null : new XElement("ReviewQuietUntil", ReviewQuietUntil),
		new XElement("EarliestWakeUtc", AsUtc(EarliestWakeUtc).ToString("O", CultureInfo.InvariantCulture)),
		new XElement("EarliestEntryWakeUtc", AsUtc(EarliestEntryWakeUtc).ToString("O", CultureInfo.InvariantCulture)),
		new XElement("LastOutcome", new XCData(LastOutcome)),
		new XElement("PlanOutcome", new XCData(PlanOutcome)),
		new XElement("Version", Version));

	// Normal autosave writes the canonical body from InstanceEffectData. Keep it in step
	// with the live effect without forcing a database transaction on every crossing.
	internal void RefreshSavedEffect()
	{
		Changed = true;
		if (Owner is MudSharp.Character.Character body)
			body.SetInstanceEffectData(body.CaptureNpcAgentEffects());
	}

	// A progress report is durable even if the escalation runs out of time or the server stops.
	// Only a reasoning edit can replace the work or advance its current step.
	internal NpcSituation? FulfillablePromise(NpcWorkingPlan plan, DateTime now)
	{
		if (!plan.Delivered || Portfolio.Find(plan.Id) != plan) return null;
		var matches = Situations(now).Where(x => x.Kind == "promise" &&
			plan.Links.Any(l => l.Source == x.Id && l.Relation == "motivation" && l.Change.Length == 0)).ToArray();
		if (matches.Length != 1 || Portfolio.Plans.Any(p => p.Id != plan.Id &&
		    p.Links.Any(l => l.Source == matches[0].Id))) return null;
		return matches[0];
	}

	// Reflect the active objective only in an unused or previously mirrored character field.
	// An independent personal plan or an external edit retains ownership of that field.
	internal void ReconcileShortPlan(NpcWorkingPlan? plan)
	{
		if (!_characterPlanFieldsBound || Agenda.Length != 0 && !MirrorsWork)
		{
			_mirroredObjective = "";
			return;
		}

		var value = plan is not null && plan.Objective.Length <= CharacterPlanLimit(true) ? plan.Objective : "";
		_mirroredObjective = value.Length == 0 ? "" : plan!.Id;
		if (value == Agenda) return;
		_shortContext = null;
		SetCharacterPlan(true, value);
		_shortPlanDirty = true;
	}

	internal void SavePortfolio(NpcPortfolio next, bool report = false, NpcSituation? release = null)
	{
		var previous = (Agenda, _mirroredObjective, _shortPlanDirty, ExperienceRevision, _immediateContext, _shortContext);
		var releaseIndex = release is null ? -1 : _situations.IndexOf(release);
		if (release is not null && releaseIndex < 0) throw new InvalidOperationException("Unknown commitment.");
		var old = (Portfolio, PlanRevision, LastPlanWriter, NextStep, PlanOutcome, Version, PendingReviewLevel, PendingReviewReason, PendingReviewRevision);
		var plan = next.Active;
		if (!report && plan != Work)
		{
			if (plan?.Id != Work?.Id || plan?.Objective != Work?.Objective) ReconcileShortPlan(plan);
			if (Work?.Id != plan?.Id || Work?.Current?.Task != plan?.Current?.Task)
			{
				PlanOutcome = "";
				if (plan?.Current is { } step) NextStep = step.Task;
				else if (NextStep == Work?.Current?.Task) NextStep = "";
				if (NextStep != old.NextStep || plan?.Current is not null)
					_immediateContext = ContextFor(NextStep, next.Changes[^1].At);
			}
			ClearPendingReview();
		}
		Portfolio = next;
		if (release is not null) Retire(release, "released", next.Changes[^1].At);
		PlanRevision++;
		LastPlanWriter = report ? "routine report" : "reasoning";
		Version++;
		// The report itself requests review while this planning feature is active.
		Changed = _persistencePending = true;
		try { PersistNow(); }
		catch
		{
			(Portfolio, PlanRevision, LastPlanWriter, NextStep, PlanOutcome, Version, PendingReviewLevel, PendingReviewReason, PendingReviewRevision) = old;
			if (release is not null) _situations.Insert(releaseIndex, release);
			if (Agenda != previous.Agenda) SetCharacterPlan(true, previous.Agenda);
			(_, _mirroredObjective, _shortPlanDirty, ExperienceRevision, _immediateContext, _shortContext) = previous;
			throw;
		}
	}

	internal void SavePatrol(NpcPatrolProgress progress)
	{
		var previous = Patrol;
		Patrol = progress;
		Changed = _persistencePending = true;
		try { PersistNow(); }
		catch { Patrol = previous; throw; }
	}

	internal void SaveDream(string status, Action? stageNotes = null)
	{
		var previous = LastDream;
		LastDream = status;
		Changed = _persistencePending = true;
		try { PersistNow(stageNotes, saveSleepState: true); }
		catch { LastDream = previous; throw; }
	}

	private ICharacter OwnerForSave()
	{
		if (Owner is not ICharacter npc || npc.InstanceId <= 0)
			throw new InvalidOperationException("AI NPC intent requires a persisted physical character instance.");
		if (!npc.EffectsOfType<NpcEmbodiedIntentEffect>().Contains(this))
			throw new InvalidOperationException("AI NPC intent must be attached to its physical character before it can be persisted.");
		return npc;
	}

	private void PersistNow(Action? stageNotes = null, bool saveSleepState = false)
	{
		var npc = OwnerForSave();
		using (FMDB.BeginIndependentScope(requireWrites: true))
		using (new FMDB())
		{
			PersistInScope(npc, null, stageNotes, saveSleepState);
		}
	}

	private void PersistInScope(ICharacter npc, Action? commit, Action? stageNotes = null, bool saveSleepState = false)
	{
		_pendingCourtChanges?.Invoke();
		stageNotes?.Invoke();
		var effectData = npc is MudSharp.Character.Character body
			? body.CaptureNpcAgentEffects()
			: npc.SaveEffects().ToString();
		if (npc.IsPrimaryInstance && !_shortPlanDirty && !_longPlanDirty && !saveSleepState &&
		    stageNotes is null && _pendingCourtChanges is null)
		{
			NpcAgentStore.WritePrimaryEffects(npc.Id, npc.InstanceId, effectData);
		}
		else
		{
			StageCharacterChanges(npc, effectData, saveSleepState);
		}

		// Admission may also be writing the request ledger. Only acknowledge either
		// change to the live character after the entire transaction has committed.
		FMDB.Context.SaveChanges();
		commit?.Invoke();
		if (npc is MudSharp.Character.Character instanceOwner) instanceOwner.SetInstanceEffectData(effectData);
		_pendingCourtChanges = null;
		npc.EffectsChanged = false;
		_persistencePending = false;
		_shortPlanDirty = false;
		_longPlanDirty = false;
	}

	private void StageCharacterChanges(ICharacter npc, string effectData, bool saveSleepState)
	{
		// A dream receipt can precede the next normal character autosave. Commit its
		// native sleep state and posture with the receipt so a crash reloads the same sleep.
		var instance = FMDB.Context.CharacterInstances.Find(npc.InstanceId);
		if (npc.IsPrimaryInstance)
		{
			var character = FMDB.Context.Characters.Find(npc.Id)
				?? throw new InvalidOperationException($"Cannot persist AI NPC intent: character #{npc.Id} no longer exists.");
			if (_shortPlanDirty) character.ShortTermPlan = npc.ShortTermPlan;
			if (_longPlanDirty) character.LongTermPlan = npc.LongTermPlan;
			character.EffectData = effectData;
			if (saveSleepState)
			{
				character.State = (int)npc.State;
				character.PositionId = checked((int)npc.PositionState.Id);
			}
		}
		if (instance is not null)
		{
			instance.EffectData = effectData;
			if (saveSleepState)
			{
				instance.State = (int)npc.State;
				instance.PositionId = checked((int)npc.PositionState.Id);
			}
		}
		else if (!npc.IsPrimaryInstance)
			throw new InvalidOperationException($"Cannot persist AI NPC intent: physical instance #{npc.InstanceId} no longer exists.");
	}

	private static string Bound(string value, int maximumLength, string parameterName)
	{
		value ??= string.Empty;
		if (value.Length > maximumLength)
			throw new ArgumentException($"Value may not exceed {maximumLength} characters.", parameterName);
		return value;
	}

	private static string ReadBoundedString(XElement? root, string element, int maximumLength)
	{
		var value = root?.Element(element)?.Value ?? string.Empty;
		return value.Length <= maximumLength ? value : value[..maximumLength];
	}

	private static bool IsConfirmation(string? value) =>
		string.Equals(value, "[confirm]", StringComparison.OrdinalIgnoreCase);

	private static string PlanValue(string supplied, string existing, int maximumLength, string parameterName)
	{
		supplied ??= string.Empty;
		if (supplied.Equals("[clear]", StringComparison.OrdinalIgnoreCase)) return string.Empty;
		if (supplied.Length == 0 || IsConfirmation(supplied)) return existing;
		return Bound(supplied, maximumLength, parameterName);
	}

	private static bool IsThinkingLevel(string? level) =>
		level is "appraisal" or "routine" or "reasoning";

	private static DateTime UtcHour(DateTime value)
	{
		var utc = AsUtc(value);
		return new DateTime(utc.Ticks / TimeSpan.TicksPerHour * TimeSpan.TicksPerHour, DateTimeKind.Utc);
	}

	private static DateTime ReadUtc(string? value) =>
		DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsed)
			? AsUtc(parsed) : DateTime.MinValue;

	private static long ReadLong(XElement? root, string element) =>
		long.TryParse(root?.Element(element)?.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : 0;

	private static DateTime AsUtc(DateTime value) => value.Kind switch
	{
		DateTimeKind.Utc => value,
		DateTimeKind.Local => value.ToUniversalTime(),
		_ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
	};
}
