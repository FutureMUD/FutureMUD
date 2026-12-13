#nullable enable
using MudSharp.Construction;
using MudSharp.Events;
using MudSharp.FutureProg.Functions.DateTime;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using System.Security.Cryptography;
using MudSharp.Models;
using MudSharp.RPG.AIStorytellers;
using MudSharp.TimeAndDate;

namespace MudSharp.NPC.AI;

public sealed partial class AIControlledAI : ArtificialIntelligenceBase, IAIControlledNpcDefinition, IEventObserverAI
{
	private const string DefinitionVersion = "2";
	private const int MaxPromptTokens = 128_000;
	internal static IReadOnlySet<string> EmbodiedToolNames => NpcCapabilityRegistry.BuilderNames;
	private readonly List<NpcResourceLandmark> _knownResources = [];
	public int ResourceMemoryLimit { get; private set; }
	public IReadOnlyCollection<NpcResourceLandmark> KnownResources => _knownResources;
	private readonly HashSet<long> _allowedRoomIds = [];
	private readonly HashSet<long> _watchedItemPrototypeIds = [];
	private bool _isActive;
	private string _tier = "standard";
	private int? _inputTokenOverride;
	private int? _outputTokenOverride;
	private int? _hourlyRequestOverride;
	private int? _dailyTokenOverride;
	private readonly HashSet<string> _embodiedTools = new(StringComparer.OrdinalIgnoreCase);
	private readonly HashSet<long> _embodiedLessons = [];
	private long? _embodiedCallbackId;
	private string _embodiedCallbackFingerprint = string.Empty;
	private readonly AIControlledThinking _thinking;

	public string RoleInstructions { get; private set; } = string.Empty;
	public string VoiceInstructions { get; private set; } = string.Empty;
	public bool AttendDirectSpeech { get; private set; }
	public bool AttendFollowupSpeech { get; private set; }
	public bool AttendAmbientSpeech { get; private set; }
	public bool AttendPeerSpeech { get; private set; }
	public bool UseAttentionClassifier { get; private set; }
	public string AttentionCue { get; private set; } = string.Empty;
	public int AttentionRequestsPerHour { get; private set; } = 4;
	public IReadOnlyCollection<long> AllowedRoomIds => _allowedRoomIds;
	public bool SpeakEnabled { get; private set; }
	public bool WaitEnabled { get; private set; }
	public bool GroundedKnowledge { get; private set; } = true;
	public bool CharacterMemoryEnabled { get; private set; }
	public bool ExchangeMemoryEnabled { get; private set; }
	public int CharacterMemoryPeopleLimit { get; private set; } = 24;
	public int CharacterMemoryNotesPerPersonLimit { get; private set; } = 2;
	public int CharacterMemoryBytesPerNoteLimit { get; private set; } = 240;
	public bool GeneralMemoryEnabled { get; private set; }
	public int GeneralMemoryNotesLimit { get; private set; } = 8;
	public int GeneralMemoryTotalBytesLimit { get; private set; } = 1_600;
	public int InputTokenLimit => Math.Min(_inputTokenOverride ?? TierBudget.MaxInputTokens, TierBudget.MaxInputTokens);
	public int OutputTokenLimit => Math.Min(_outputTokenOverride ?? TierBudget.MaxOutputTokens, TierBudget.MaxOutputTokens);
	public int HourlyRequestLimit => Math.Min(_hourlyRequestOverride ?? TierBudget.HourlyRequests, TierBudget.HourlyRequests);
	public int DailyTokenLimit => (int)Math.Min(int.MaxValue, Math.Min((long)(_dailyTokenOverride ?? int.MaxValue), TierBudget.DailyTokens));
	public string Tier => _tier;
	public TimeSpan DebounceWindow { get; private set; } = TimeSpan.FromSeconds(2);
	public TimeSpan DecisionDeadline { get; private set; } = TimeSpan.FromSeconds(20);
	public TimeSpan SessionTimeout { get; private set; } = TimeSpan.FromMinutes(3);
	public string FallbackText { get; private set; } = string.Empty;
	public bool IsActive => _isActive;
	public bool EmbodiedEnabled { get; private set; }
	public bool UseActiveNeeds { get; private set; }
	public bool DreamingEnabled { get; private set; }
	public string AgendaBounds { get; private set; } = string.Empty;
	public TimeSpan WakeInterval { get; private set; }
	public IReadOnlyCollection<string> EmbodiedTools => _embodiedTools;
	public IReadOnlyCollection<long> EmbodiedLessons => _embodiedLessons;
	public IFutureProg? EmbodiedCallback => GetEmbodiedCallbackIfCurrent();
	public bool EmbodiedCallbackBindingValid => !_embodiedCallbackId.HasValue || EmbodiedCallback is not null;
	public bool EmbodiedWakeOnPcEntry { get; private set; }
	public bool EmbodiedWakeOnDisengage { get; private set; }
	public IReadOnlyCollection<long> WatchedItemPrototypeIds => _watchedItemPrototypeIds;
	public bool WarnToLeaveRoom { get; private set; }
	internal bool UsesExchangeMemory => EmbodiedEnabled && ThinkingEnabled && CharacterMemoryEnabled && ExchangeMemoryEnabled;
	internal bool UsesBeliefs => EmbodiedEnabled && ThinkingEnabled && (GeneralMemoryEnabled || CharacterMemoryEnabled) &&
		EmbodiedTools.Contains("belief");
	internal bool UsesSocialMemory => UsesPlanning && CharacterMemoryEnabled && EmbodiedTools.Contains("relationship");
	public bool ThinkingEnabled => _thinking.Enabled;
	public AIControlledThinking Thinking => _thinking;

	private NpcAgentBudgetTier TierBudget
	{
		get
		{
			var policy = NpcAgentRuntime.WorldPolicy(Gameworld);
			return _tier == "featured" ? policy.Featured : policy.Standard;
		}
	}

	private AIControlledAI(ArtificialIntelligence ai, IFuturemud gameworld) : base(ai, gameworld)
	{
		_thinking = new AIControlledThinking();
		LoadDefinition(ai.Definition);
		_isActive = NpcAgentStore.IsEnabled(ai.Id);
	}

	private AIControlledAI()
	{
		_thinking = new AIControlledThinking();
	}

	private AIControlledAI(IFuturemud gameworld, string name) : base(gameworld, name, "AIControlled")
	{
		_thinking = new AIControlledThinking();
		DatabaseInitialise();
		_isActive = false;
	}

	public static void RegisterLoader()
	{
		RegisterAIType("AIControlled", (ai, gameworld) => new AIControlledAI(ai, gameworld));
		RegisterAIBuilderInformation("aicontrolled", (gameworld, name) => new AIControlledAI(gameworld, name),
			new AIControlledAI().HelpText);
	}

	public static string? AttachmentError(IEnumerable<IArtificialIntelligence> existing, IArtificialIntelligence candidate)
	{
		var hasControlled = existing.Any(x => x is IAIControlledNpcDefinition);
		if (candidate is IAIControlledNpcDefinition && hasControlled)
		{
			return "An NPC can have only one AI-controlled conversational definition.";
		}
		return null;
	}

	public override bool CountsAsAggressive => false;

	public override bool IsReadyToBeUsed
	{
		get
		{
			var speechConfigured = AttendDirectSpeech || AttendFollowupSpeech || AttendAmbientSpeech;
			var policy = NpcAgentRuntime.WorldPolicy(Gameworld);
			var selectedModel = _tier == "featured"
				? (string.IsNullOrWhiteSpace(policy.FeaturedModel) ? policy.Model : policy.FeaturedModel)
				: (string.IsNullOrWhiteSpace(policy.StandardModel) ? policy.Model : policy.StandardModel);
			var hasGroundedDocuments = !GroundedKnowledge || NpcAgentStore.GrantedDocumentIds(Id)
				.Select(documentId => Gameworld.AIStorytellerReferenceDocuments.Get(documentId))
				.Any(document => document is not null && !string.IsNullOrWhiteSpace(document.DocumentContents));
			var routedLevels = _thinking.Enabled
				? AIControlledThinking.EventNames
					.Select(_thinking.Route).Where(x => x != "off").Distinct(StringComparer.OrdinalIgnoreCase).ToArray()
				: [];
			var appraisalRoute = routedLevels.Contains("appraisal", StringComparer.OrdinalIgnoreCase) &&
				_thinking.Level("appraisal", policy, _tier).Enabled;
			var profileExists = !_thinking.Enabled || policy.ThinkingProfiles.ContainsKey(_thinking.ProfileName);
			var appraisal = appraisalRoute ? _thinking.Level("appraisal", policy, _tier) : null;
			var classifierNeeded = UseAttentionClassifier && !_thinking.Enabled;
			var hasAdmittedThinkingRoute = !_thinking.Enabled || routedLevels.Any(level =>
			{
				var selected = _thinking.Level(level, policy, _tier);
				return selected.Enabled && !string.IsNullOrWhiteSpace(selected.Model) &&
				       NpcAgentProtocol.SupportsEffort(selected.Model, selected.Effort);
			});
			var speechReady = !string.IsNullOrWhiteSpace(RoleInstructions) &&
			                  !string.IsNullOrWhiteSpace(VoiceInstructions) &&
			                  (SpeakEnabled || WaitEnabled) &&
			                  (!AttendFollowupSpeech || AttendDirectSpeech) &&
			                  (!AttendAmbientSpeech || !UseAttentionClassifier || !string.IsNullOrWhiteSpace(AttentionCue)) &&
			                  (!classifierNeeded || !string.IsNullOrWhiteSpace(policy.AttentionModel)) &&
			                  hasGroundedDocuments;
			var legacyReady = !EmbodiedEnabled && speechReady;
			var courtWake = _embodiedTools.Contains("advocate_case") && _embodiedTools.Contains("advocate_argue") &&
			                (!ThinkingEnabled || Thinking.Route("court") == "reasoning");
			var embodiedReady = EmbodiedEnabled && _embodiedTools.Count > 0 &&
			                    (speechConfigured || EmbodiedWakeOnPcEntry || WakeInterval > TimeSpan.Zero || courtWake ||
			                     ThinkingEnabled && _watchedItemPrototypeIds.Count > 0 && (Thinking.Route("item") != "off" || Thinking.Route("handoff") != "off")) &&
			                    (!speechConfigured || speechReady);
			return profileExists && (!appraisalRoute || appraisal is { Enabled: true } &&
				!string.IsNullOrWhiteSpace(appraisal.Model) && NpcAgentProtocol.SupportsEffort(appraisal.Model, appraisal.Effort)) &&
			       (!string.IsNullOrWhiteSpace(selectedModel) || _thinking.Enabled) &&
			       AllowedRoomIds.Count > 0 && AllowedRoomIds.All(id => Gameworld.Rooms.Get(id) is not null) &&
			       DebounceWindow < DecisionDeadline && DecisionDeadline <= SessionTimeout &&
			       (legacyReady || embodiedReady) && hasAdmittedThinkingRoute;
		}
	}

	protected override string SaveToXml()
	{
		return new XElement("AIControlled",
			new XAttribute("version", DefinitionVersion),
			new XElement("RoleInstructions", new XCData(RoleInstructions)),
			new XElement("VoiceInstructions", new XCData(VoiceInstructions)),
			new XElement("AttendDirectSpeech", AttendDirectSpeech),
			new XElement("AttendFollowupSpeech", AttendFollowupSpeech),
			new XElement("AttendAmbientSpeech", AttendAmbientSpeech),
			new XElement("AttendPeerSpeech", AttendPeerSpeech),
			new XElement("UseAttentionClassifier", UseAttentionClassifier),
			new XElement("AttentionCue", new XCData(AttentionCue)),
			new XElement("AttentionRequestsPerHour", AttentionRequestsPerHour),
			new XElement("Tier", _tier),
			new XElement("InputTokenOverride", _inputTokenOverride),
			new XElement("OutputTokenOverride", _outputTokenOverride),
			new XElement("HourlyRequestOverride", _hourlyRequestOverride),
			new XElement("DailyTokenOverride", _dailyTokenOverride),
			new XElement("ResourceMemoryLimit", ResourceMemoryLimit),
			new XElement("KnownResources", _knownResources.Select(x => new XElement("Site",
				new XAttribute("room", x.RoomId), new XAttribute("purpose", x.Purpose), x.Landmark))),
			SavePatrol(),
			SavePlanning(),
			new XElement("AllowedRooms", _allowedRoomIds.Order().Select(x => new XElement("Room", x))),
			new XElement("SpeakEnabled", SpeakEnabled),
			new XElement("WaitEnabled", WaitEnabled),
			new XElement("GroundedKnowledge", GroundedKnowledge),
			new XElement("CharacterMemoryEnabled", CharacterMemoryEnabled),
			new XElement("ExchangeMemoryEnabled", ExchangeMemoryEnabled),
			new XElement("CharacterMemoryPeopleLimit", CharacterMemoryPeopleLimit),
			new XElement("CharacterMemoryNotesPerPersonLimit", CharacterMemoryNotesPerPersonLimit),
			new XElement("CharacterMemoryBytesPerNoteLimit", CharacterMemoryBytesPerNoteLimit),
			new XElement("GeneralMemoryEnabled", GeneralMemoryEnabled),
			new XElement("GeneralMemoryNotesLimit", GeneralMemoryNotesLimit),
			new XElement("GeneralMemoryTotalBytesLimit", GeneralMemoryTotalBytesLimit),
			new XElement("InputTokenLimit", InputTokenLimit),
			new XElement("OutputTokenLimit", OutputTokenLimit),
			new XElement("HourlyRequestLimit", HourlyRequestLimit),
			new XElement("DailyTokenLimit", DailyTokenLimit),
			new XElement("DebounceMilliseconds", DebounceWindow.TotalMilliseconds),
			new XElement("DecisionDeadlineMilliseconds", DecisionDeadline.TotalMilliseconds),
			new XElement("SessionTimeoutMilliseconds", SessionTimeout.TotalMilliseconds),
			new XElement("FallbackText", new XCData(FallbackText)),
			new XElement("EmbodiedEnabled", EmbodiedEnabled),
			new XElement("AgendaBounds", new XCData(AgendaBounds)),
			new XElement("WakeIntervalMilliseconds", WakeInterval.TotalMilliseconds),
			new XElement("EmbodiedTools", _embodiedTools.Order(StringComparer.OrdinalIgnoreCase).Select(x => new XElement("Tool", x))),
			new XElement("EmbodiedLessons", _embodiedLessons.Order().Select(x => new XElement("Lesson", x))),
			new XElement("EmbodiedCallback", _embodiedCallbackId),
			new XElement("EmbodiedCallbackFingerprint", _embodiedCallbackFingerprint),
			new XElement("EmbodiedWakeOnPcEntry", EmbodiedWakeOnPcEntry),
			new XElement("EmbodiedWakeOnDisengage", EmbodiedWakeOnDisengage),
			new XElement("WatchedItems", _watchedItemPrototypeIds.Order().Select(id => new XElement("Prototype", id))),
			new XElement("WarnToLeaveRoom", WarnToLeaveRoom),
			new XElement("UseActiveNeeds", UseActiveNeeds),
			new XElement("Dreaming", DreamingEnabled),
			SaveInstructions(), _thinking.Save()).ToString();
	}

	private void LoadDefinition(string definition)
	{
		XElement? root;
		try
		{
			root = XElement.Parse(definition);
		}
		catch
		{
			return;
		}

		var config = root.Name == "AIControlled" ? root : root.Element("AIControlled") ?? root;
		_thinking.Load(config.Element("Thinking"));
		LoadInstructions(config.Element("Instructions"));
		RoleInstructions = config.Element("RoleInstructions")?.Value ?? string.Empty;
		VoiceInstructions = config.Element("VoiceInstructions")?.Value ?? string.Empty;
		AttendDirectSpeech = ReadBool(config, "AttendDirectSpeech");
		AttendFollowupSpeech = ReadBool(config, "AttendFollowupSpeech");
		AttendAmbientSpeech = ReadBool(config, "AttendAmbientSpeech");
		AttendPeerSpeech = ReadBool(config, "AttendPeerSpeech");
		UseAttentionClassifier = ReadBool(config, "UseAttentionClassifier");
		AttentionCue = config.Element("AttentionCue")?.Value ?? string.Empty;
		AttentionRequestsPerHour = ReadInt(config, "AttentionRequestsPerHour", 4, 1, 100);
		_tier = config.Element("Tier")?.Value.EqualTo("featured") == true ? "featured" : "standard";
		_inputTokenOverride = ReadNullableInt(config, "InputTokenOverride", 128, MaxPromptTokens);
		_outputTokenOverride = ReadNullableInt(config, "OutputTokenOverride", 32, MaxPromptTokens);
		_hourlyRequestOverride = ReadNullableInt(config, "HourlyRequestOverride", 1, 10_000);
		_dailyTokenOverride = ReadNullableInt(config, "DailyTokenOverride", 128, int.MaxValue);
		_allowedRoomIds.Clear();
		foreach (var element in config.Element("AllowedRooms")?.Elements("Room") ?? [])
		{
			if (long.TryParse(element.Value, out var id) && id > 0) _allowedRoomIds.Add(id);
		}
		_knownResources.Clear();
		ResourceMemoryLimit = ReadInt(config, "ResourceMemoryLimit", 0, 0, 16);
		foreach (var site in config.Element("KnownResources")?.Elements("Site") ?? [])
		{
			if (_knownResources.Count == 8) break;
			var purpose = (string?)site.Attribute("purpose");
			if (purpose is ("food" or "water") && long.TryParse((string?)site.Attribute("room"), out var roomId) &&
			    _allowedRoomIds.Contains(roomId) && ValidLandmark(site.Value) &&
			    !_knownResources.Any(x => x.RoomId == roomId && x.Purpose == purpose))
				_knownResources.Add(new(roomId, purpose, site.Value));
		}
		SpeakEnabled = ReadBool(config, "SpeakEnabled");
		WaitEnabled = ReadBool(config, "WaitEnabled");
		GroundedKnowledge = !bool.TryParse(config.Element("GroundedKnowledge")?.Value, out var grounded) || grounded;
		CharacterMemoryEnabled = ReadBool(config, "CharacterMemoryEnabled");
		ExchangeMemoryEnabled = ReadBool(config, "ExchangeMemoryEnabled");
		var memoryPolicy = NpcAgentRuntime.WorldPolicy(Gameworld);
		CharacterMemoryPeopleLimit = ReadInt(config, "CharacterMemoryPeopleLimit", 24, 1, memoryPolicy.MaxCharacterPeople);
		CharacterMemoryNotesPerPersonLimit = ReadInt(config, "CharacterMemoryNotesPerPersonLimit", 2, 1, memoryPolicy.MaxNotesPerPerson);
		CharacterMemoryBytesPerNoteLimit = ReadInt(config, "CharacterMemoryBytesPerNoteLimit", 240, 1, memoryPolicy.MaxBytesPerNote);
		GeneralMemoryEnabled = ReadBool(config, "GeneralMemoryEnabled");
		GeneralMemoryNotesLimit = ReadInt(config, "GeneralMemoryNotesLimit", 8, 1, memoryPolicy.MaxGeneralNotes);
		GeneralMemoryTotalBytesLimit = ReadInt(config, "GeneralMemoryTotalBytesLimit", 1_600, 1, memoryPolicy.MaxGeneralBytes);
		DebounceWindow = ReadDuration(config, "DebounceMilliseconds", TimeSpan.FromSeconds(2), 0, 30);
		DecisionDeadline = ReadDuration(config, "DecisionDeadlineMilliseconds", TimeSpan.FromSeconds(20), 1, 300);
		SessionTimeout = ReadDuration(config, "SessionTimeoutMilliseconds", TimeSpan.FromMinutes(3), 1, 1440);
		FallbackText = config.Element("FallbackText")?.Value ?? string.Empty;
		LoadPatrol(config.Element("Patrol"));
		LoadPlanning(config.Element("Planning"));
		EmbodiedEnabled = ReadBool(config, "EmbodiedEnabled");
		AgendaBounds = config.Element("AgendaBounds")?.Value ?? string.Empty;
		WakeInterval = ReadDuration(config, "WakeIntervalMilliseconds", TimeSpan.Zero, 0, 1440);
		_embodiedTools.Clear();
		foreach (var element in config.Element("EmbodiedTools")?.Elements("Tool") ?? [])
		{
			if (EmbodiedToolNames.Contains(element.Value)) _embodiedTools.Add(element.Value.ToLowerInvariant());
		}
		_embodiedLessons.Clear();
		foreach (var element in config.Element("EmbodiedLessons")?.Elements("Lesson") ?? [])
		{
			if (long.TryParse(element.Value, out var lessonId) && Gameworld.Knowledges.Get(lessonId) is not null)
				_embodiedLessons.Add(lessonId);
		}
		_embodiedCallbackId = long.TryParse(config.Element("EmbodiedCallback")?.Value, out var callbackId) ? callbackId : null;
		_embodiedCallbackFingerprint = config.Element("EmbodiedCallbackFingerprint")?.Value ?? string.Empty;
		EmbodiedWakeOnPcEntry = ReadBool(config, "EmbodiedWakeOnPcEntry");
		EmbodiedWakeOnDisengage = ReadBool(config, "EmbodiedWakeOnDisengage");
		WarnToLeaveRoom = ReadBool(config, "WarnToLeaveRoom");
		_watchedItemPrototypeIds.Clear();
		foreach (var element in (config.Element("WatchedItems")?.Elements("Prototype") ?? []).Take(16))
		{
			if (long.TryParse(element.Value, out var id) && id > 0) _watchedItemPrototypeIds.Add(id);
		}
		UseActiveNeeds = ReadBool(config, "UseActiveNeeds");
		DreamingEnabled = ReadBool(config, "Dreaming");
	}

	private static bool ReadBool(XElement root, string name) => bool.TryParse(root.Element(name)?.Value, out var value) && value;
	private static int ReadInt(XElement root, string name, int fallback, int minimum, int maximum) =>
		int.TryParse(root.Element(name)?.Value, out var value) ? Math.Clamp(value, minimum, maximum) : fallback;
	private static int? ReadNullableInt(XElement root, string name, int minimum, int maximum) =>
		int.TryParse(root.Element(name)?.Value, out var value) ? Math.Clamp(value, minimum, maximum) : null;
	private static TimeSpan ReadDuration(XElement root, string name, TimeSpan fallback, double minimumSeconds, double maximumSeconds) =>
	double.TryParse(root.Element(name)?.Value, out var milliseconds) && double.IsFinite(milliseconds)
		? TimeSpan.FromMilliseconds(Math.Clamp(milliseconds, minimumSeconds * 1000.0, maximumSeconds * 1000.0))
		: fallback;

	public override bool HandleEvent(EventType type, params dynamic[] arguments)
	{
		if (type == EventType.MinuteTick && DreamingEnabled && EmbodiedEnabled && IsActive &&
		    arguments.Length > 0 && arguments[0] is INPC sleeper && NpcAgentRuntime.SleepTick(this, sleeper)) return false;
		if (type == EventType.CharacterEnterRoom && ResourceMemoryLimit > 0 && EmbodiedEnabled && IsActive &&
		    arguments.Length >= 3 && arguments[0] is INPC traveller && arguments[2] is MudSharp.Construction.Boundary.IRoomExit crossed)
			NpcAgentRuntime.RememberCrossing(this, traveller, crossed);
		if (ThinkingEnabled && EmbodiedEnabled && IsActive && (_watchedItemPrototypeIds.Count > 0 || UsesPlanning) &&
		    type is EventType.CharacterGiveItemGiver or EventType.CharacterGiveItemReceiver &&
		    arguments.Length == 3 && arguments[0] is ICharacter giver && arguments[1] is ICharacter receiver &&
		    arguments[2] is MudSharp.GameItems.IGameItem given)
		{
			var receiving = type == EventType.CharacterGiveItemReceiver;
			NpcAgentRuntime.ObserveHandoff(this, receiving ? receiver : giver, receiving ? giver : receiver, given, receiving);
		}
		if (ThinkingEnabled && EmbodiedEnabled && IsActive && type == EventType.CharacterLeaveRoomWitness &&
		    CharacterMemoryEnabled && arguments.Length >= 4 && arguments[0] is ICharacter departing &&
		    arguments[1] is IRoom origin && arguments[3] is INPC guardian)
			NpcAgentRuntime.WarnedVisitorLeft(this, guardian, departing, origin);
		if (ThinkingEnabled && EmbodiedEnabled && IsActive && type == EventType.TargettedInCombat &&
		    (CharacterMemoryEnabled || EmbodiedTools.Contains("stand_down")) && arguments.Length == 2 &&
		    arguments[0] is ICharacter aggressor && aggressor.IsPlayerCharacter && arguments[1] is INPC defender)
			NpcAgentRuntime.For(Gameworld).MetInCombat(this, defender, aggressor, NpcAgentSpeech.RecognisedSubjectId(defender, aggressor));
		if (ThinkingEnabled && EmbodiedEnabled && IsActive && Thinking.Route("combat") != "off" &&
		    arguments.Length > 0 && arguments[0] is INPC fighter && fighter.Combat is not null)
		{
			if (type == EventType.JoinCombat)
				NpcAgentRuntime.CombatReview(this, fighter, "joined", "You have entered combat.");
			else if (type == EventType.TruceOffered && arguments.Length == 2 && arguments[1] is ICharacter opponent &&
			         opponent.IsPlayerCharacter && opponent.Combat == fighter.Combat && fighter.CanSee(opponent))
				NpcAgentRuntime.CombatReview(this, fighter, "truce", EmbodiedTools.Contains("truce")
					? "An opponent has offered a truce." : "Your opponent made a visible gesture during the fight.");
			else if (type == EventType.MinuteTick && WakeInterval > TimeSpan.Zero)
				NpcAgentRuntime.CombatReview(this, fighter, "periodic", "The fight is still in progress.");
		}
		if (EmbodiedEnabled && IsActive && NpcAgentRuntime.WorldPolicy(Gameworld).IsActive &&
		    type == EventType.MinuteTick && WakeInterval > TimeSpan.Zero &&
		    arguments.Length > 0 && arguments[0] is ICharacter periodicNpc && periodicNpc is INPC)
		{
			NpcAgentRuntime.Wake(this, periodicNpc, "periodic");
		}
		else if (EmbodiedEnabled && IsActive && NpcAgentRuntime.WorldPolicy(Gameworld).IsActive &&
		         EmbodiedWakeOnPcEntry && type == EventType.CharacterEnterRoomWitness &&
		         arguments.Length > 3 && arguments[0] is ICharacter mover && mover.IsPlayerCharacter &&
		         arguments[1] is IRoom destination && arguments[3] is ICharacter observer && observer is INPC &&
		         ReferenceEquals(observer.Location, destination) && mover.RoomLayer == observer.RoomLayer &&
		         observer.CanSee(mover) && AllowedRoomIds.Contains(destination.Id))
		{
			NpcAgentRuntime.Wake(this, observer, "pc-entry", mover);
		}

		if (type is EventType.CharacterGotItemWitness or EventType.CharacterDroppedItemWitness &&
		    EmbodiedEnabled && ThinkingEnabled && IsActive && _watchedItemPrototypeIds.Count > 0 &&
		    arguments.Length == 3 && arguments[0] is ICharacter handler && arguments[1] is IGameItem item &&
		    arguments[2] is INPC witness && item.Prototype is { } prototype && _watchedItemPrototypeIds.Contains(prototype.Id))
			NpcAgentRuntime.ObservedItem(this, witness, handler, item, type == EventType.CharacterGotItemWitness);

		var index = type switch
		{
			EventType.EngageInCombat or EventType.LeaveCombat or EventType.CharacterDies or EventType.CharacterIncapacitated => 0,
			EventType.EngagedInCombat => 1,
			_ => -1
		};
		if (index >= 0 && index < arguments.Length && arguments[index] is ICharacter actor)
			NpcAgentRuntime.Invalidate(actor, preserveOutgoingWarning: type == EventType.EngageInCombat);
		return false;
	}

	public override bool HandlesEvent(params EventType[] types) => types.Any(x => x is
		EventType.EngageInCombat or EventType.EngagedInCombat or EventType.CharacterDies or EventType.CharacterIncapacitated) ||
		(ThinkingEnabled && EmbodiedEnabled && CharacterMemoryEnabled && types.Contains(EventType.CharacterLeaveRoomWitness)) ||
		(UsesPlanning && types.Contains(EventType.CharacterGiveItemReceiver)) ||
		(ThinkingEnabled && EmbodiedEnabled && _watchedItemPrototypeIds.Count > 0 &&
		 (CharacterMemoryEnabled && _embodiedTools.Contains("give") && types.Any(x => x is EventType.CharacterGiveItemGiver or EventType.CharacterGiveItemReceiver) ||
		  Thinking.Route("handoff") != "off" && types.Contains(EventType.CharacterGiveItemReceiver))) ||
		(ThinkingEnabled && EmbodiedEnabled && (CharacterMemoryEnabled || EmbodiedTools.Contains("stand_down")) &&
		 types.Contains(EventType.TargettedInCombat)) ||
		(EmbodiedEnabled && ThinkingEnabled && Thinking.Route("combat") != "off" &&
		 types.Any(x => x is EventType.JoinCombat or EventType.LeaveCombat or EventType.TruceOffered)) ||
		(EmbodiedEnabled && ResourceMemoryLimit > 0 && types.Contains(EventType.CharacterEnterRoom)) ||
		(EmbodiedEnabled && (WakeInterval > TimeSpan.Zero || DreamingEnabled) && types.Contains(EventType.MinuteTick)) ||
		(EmbodiedEnabled && ThinkingEnabled && _watchedItemPrototypeIds.Count > 0 &&
		 types.Any(x => x is EventType.CharacterGotItemWitness or EventType.CharacterDroppedItemWitness)) ||
		(EmbodiedEnabled && EmbodiedWakeOnPcEntry && types.Contains(EventType.CharacterEnterRoomWitness));

	protected override string TypeHelpText => @"	#3role <text>#0 - sets the NPC's remit and factual rules; without text, opens an editor
	#3prompt [show|reset] [section] [text]#0 - list, read, edit or restore model instructions; omit text to open the editor
	#3prompt personality [text]#0 - set temperament, values and biases separately from role and voice
	#3tools add belief#0 - let Reasoning form, revise and forget personal, local and general beliefs in enabled memory stores
	#3voice <text>#0 - sets the NPC's speaking style; without text, opens an editor
	#3attention direct|followup|ambient speech|classifier <on|off>#0 - selects speech wake rules
	#3attention cue <text>#0 - describes interesting ambient speech to the optional classifier
	#3attention peers <on|off>#0 - participates in bounded conversations with other opted-in embodied NPCs
	#3attention hourly <count>#0 - limits classifier calls per hour
	#3resource memory <0-16>#0 - maximum discovered sites per body, 0 disables learning and recall
	#3dreaming on|off#0 - follow an attached Animal AI's rest schedule and review personal experiences once per sleep
	#3resource add <food|water> <room|here> <landmark and directions>#0 - teach a familiar site (up to eight)
	#3resource remove <food|water> <room|here>#0 - forget a site
	#3area add|remove <room|here>#0 - limits responses to named rooms
	#3capability speak|wait <on|off>#0 - enables an offered response action
	#3knowledge grounded|personal#0 - selects evidence-grounded or personal dialogue
	#3memory character|general <on|off>#0 - independently enables durable memory stores
	#3memory exchanges <on|off>#0 - remember attempts with speech, gifts or lesson offers and how one person responded (one character note per person, tiered embodied NPCs)
	#3tools add relationship#0 - lets planning NPCs recognise groups and remember ties with character memory
	#3memory character limits <people> <notes per person> <bytes per note>#0 - bounds character memory
	#3memory general limits <notes> <total bytes>#0 - bounds general memory
	#3tier standard|featured#0 - selects a world-defined decision budget tier
	#3limit input|output|hourly|daily <value>#0 - lowers a per-character tier ceiling
	#3debounce <duration>#0 - coalesces adjacent speech
	#3deadline <duration>#0 - sets maximum response time
	#3session <duration>#0 - sets conversation idle expiry
	#3fallback <text|none>#0 - sets a local unavailable reply
	#3active on|off#0 - enables or pauses this definition
	#3embodied on|off#0 - enables bounded embodied actions; this alone does not require speech or grounded references
	#3planning on|off#0 - enable optional working plans, delegation and activity feedback for tiered NPCs
	#3duty set <key> <1-9> <responsibility>#0 - set a standing duty (9 is most important)
	#3duty list#0 - show up to six standing responsibilities, highest priority first
	#3duty remove <key>#0 - withdraw a responsibility and flag linked work for review
	#3agenda <text>#0 - sets optional agenda text for instruction templates
	#3wake interval <duration|off>#0 - schedules an optional periodic wake
	#3wake pc-entry on|off#0 - wakes when a PC enters an allowed room
	#3wake disengage on|off#0 - allows one extra combat review per fight after a successful withdrawal from melee. Requires withdraw and the combat route. Moving through an exit also needs move on that tier.
	#3combat boundary item|room#0 - after a warning, challenge continued possession of a watched item or continued presence in this room
	#3wake item add|remove <prototype id>#0 - watch up to 16 item prototypes for pickups, drops and direct handoffs with players
	#3needs on|off#0 - give attached NPCs active native needs; existing metabolism continues when disabled
	#3patrol assignment <minutes> <objective>#0 - issue a bounded reconnaissance assignment
	#3patrol roster add|remove <NPC id>#0 - choose the ordinary NPCs eligible to muster
	#3patrol route add <name> <room IDs>#0 - author a circuit from and back to the shared muster point
	#3patrol route remove <name>#0 - remove a circuit
	#3tools list|show|add|remove <tool>#0 - list capabilities by group or change the allowed tools
	#3thinking route companion <level|off>#0 - opt into agreed travel. Grant move and end_travel plus offer_to_guide to lead, or join_as_follower and follow to go with a player.
	#3thinking on|off#0 - enables the opt-in appraisal, routine and reasoning hierarchy
	#3thinking profile <name|none>#0 - selects a world thinking profile
	#3thinking route <ambient|direct|followup|periodic|pc-entry|item|handoff|watch|combat|hunt|court|companion> <appraisal|routine|reasoning|off>#0 - routes a wake
	#3thinking mood add <key> <description>#0 - defines a mood; remove <key>; baseline <key>
	#3thinking routine tools <tool[,tool...]|none>#0 - restricts routine actions to already allowed tools
	#3thinking override <level> off|clear#0 - defer a level locally or remove its overrides
	#3thinking override <level> on|inherit <model|default> <effort|default> <input> <output> <hourly>#0 - apply tighter local settings

Configure a world profile with #3ai agent thinking profile create <name>#0, then enable its levels using #3ai agent thinking profile level <name> <level> on <model|default> <effort|default> <input> <output> <hourly>#0. Zero limits inherit the standard or featured tier. Each AI must select the profile, define a mood baseline and at least one wake route, then opt in with #3thinking on#0.

Example: #3thinking profile academy#0, #3thinking mood add calm patient and attentive#0, #3thinking mood baseline calm#0, #3thinking route direct reasoning#0, #3thinking route periodic routine#0, #3thinking routine tools inspect,emote,speak#0.
	#3lessons list|add|remove <knowledge>#0 - selects knowledge records available as lessons
	#3callback <safe FutureProg|none>#0 - binds an approved pure item-assessment program";

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		var setting = command.PopForSwitch();
		switch (setting)
		{
			case "prompt": return BuildingCommandInstructions(actor, command);
			case "role": return SetPrompt(actor, command, true);
			case "voice": return SetPrompt(actor, command, false);
			case "attention": return SetAttention(actor, command);
			case "resource": return SetResource(actor, command);
			case "area": return SetArea(actor, command);
			case "capability": return SetCapability(actor, command);
			case "knowledge": return SetKnowledge(actor, command);
			case "memory": return SetMemory(actor, command);
			case "tier": return SetTier(actor, command);
			case "limit": return SetLimit(actor, command);
			case "debounce": return SetDuration(actor, command, "debounce");
			case "deadline": return SetDuration(actor, command, "deadline");
			case "session": return SetDuration(actor, command, "session");
			case "fallback": return SetFallback(actor, command);
			case "patrol": return SetPatrol(actor, command);
			case "embodied": return SetEmbodied(actor, command);
			case "needs":
				if (!TryReadToggle(actor, command, out var needs)) return false;
				UseActiveNeeds = needs;
				if (needs)
					foreach (var npc in Gameworld.NPCs.OfType<NPC>().Where(x => x.AIs.Contains(this)))
						npc.RefreshActiveNeeds();
				return ChangedSetting(actor, "Give attached NPCs active needs", needs.ToColouredString());
			case "dreaming":
				if (!TryReadToggle(actor, command, out var dreaming)) return false;
				DreamingEnabled = dreaming;
				RefreshEmbodiedWakeSubscriptions();
				return ChangedSetting(actor, "Scheduled sleep and dreaming", dreaming.ToColouredString());
			case "planning":
				if (!TryReadToggle(actor, command, out var planning)) return Error(actor, "Use planning on|off.");
				PlanningEnabled = planning;
				return ChangedSetting(actor, "Tiered working plans", planning.ToColouredString());
			case "duty": return SetDuty(actor, command);
			case "agenda": return SetAgenda(actor, command);
			case "wake": return SetEmbodiedWake(actor, command);
			case "combat":
				if (command.PopForSwitch() != "boundary") return Error(actor, "Use combat boundary item|room.");
				var boundary = command.PopForSwitch();
				if (boundary is not ("item" or "room") || !command.IsFinished) return Error(actor, "Choose item or room.");
				WarnToLeaveRoom = boundary == "room";
				return ChangedSetting(actor, "Combat warning boundary", boundary.ColourValue());
			case "tools": return SetEmbodiedTool(actor, command);
			case "lessons": return SetEmbodiedLesson(actor, command);
			case "callback": return SetEmbodiedCallback(actor, command);
			case "thinking": return SetThinking(actor, command);
			case "active": return SetActive(actor, command);
			default: return base.BuildingCommand(actor, command.GetUndo());
		}
	}

	private bool SetThinking(ICharacter actor, StringStack command)
	{
		var operation = command.PopForSwitch();
		if (operation is "on" or "off")
		{
			if (!command.IsFinished) return Error(actor, "Use thinking on|off.");
			if (operation == "on" && (_thinking.ProfileName.Length == 0 ||
			    !NpcAgentRuntime.WorldPolicy(Gameworld).ThinkingProfiles.ContainsKey(_thinking.ProfileName) || !_thinking.Moods.ContainsKey(_thinking.Baseline)))
				return Error(actor, "Select an existing world profile and a valid mood baseline before enabling tiered thinking.");
			_thinking.Enabled = operation == "on";
		}
		else if (operation == "profile")
		{
			var name = command.SafeRemainingArgument;
			if (name.EqualTo("none")) name = "";
			else if (NpcThinkingProfileStore.Get(name) is null) return Error(actor, "There is no world thinking profile by that name.");
			_thinking.ProfileName = name;
		}
		else if (operation == "route")
		{
			var eventName = command.PopSpeech().ToLowerInvariant();
			var level = command.PopSpeech().ToLowerInvariant();
			if (!AIControlledThinking.ValidEvent(eventName) || !AIControlledThinking.ValidRoute(level) || !command.IsFinished)
				return Error(actor, "Use thinking route ambient|direct|followup|periodic|pc-entry|item|handoff|watch|combat|hunt|court|companion appraisal|routine|reasoning|off.");
			_thinking.SetRoute(eventName, level);
		}
		else if (operation == "mood")
		{
			var action = command.PopForSwitch();
			if (action == "add")
			{
				var key = command.PopSpeech().ToLowerInvariant();
				var description = command.SafeRemainingArgument;
				if (!AIControlledThinking.ValidMood(key) ||
				    (!_thinking.Moods.ContainsKey(key) && _thinking.Moods.Count >= AIControlledThinking.MaximumMoods) ||
				    description.Length is < 1 or > 240)
					return Error(actor, "Use thinking mood add <key> <short description>.");
				_thinking.SetMood(key, description);
				if (_thinking.Baseline.Length == 0) _thinking.Baseline = key;
			}
			else if (action == "remove")
			{
				var key = command.SafeRemainingArgument.ToLowerInvariant();
				if (!_thinking.Moods.ContainsKey(key)) return Error(actor, "That mood is not defined.");
				if (key == _thinking.Baseline) return Error(actor, "Choose another baseline before removing this mood.");
				_thinking.RemoveMood(key);
			}
			else if (action == "baseline")
			{
				var key = command.SafeRemainingArgument.ToLowerInvariant();
				if (!_thinking.Moods.ContainsKey(key)) return Error(actor, "Choose a mood already defined on this AI.");
				_thinking.Baseline = key;
			}
			else return Error(actor, "Use thinking mood add|remove|baseline ...");
		}
		else if (operation == "routine")
		{
			if (command.PopForSwitch() != "tools") return Error(actor, "Use thinking routine tools <tool...>.");
			var rawTools = command.SafeRemainingArgument;
			if (string.IsNullOrWhiteSpace(rawTools)) return Error(actor, "Choose routine tools or use none to clear the list.");
			var tools = rawTools.EqualTo("none") ? [] : rawTools.Split([',', ' '], StringSplitOptions.RemoveEmptyEntries)
				.Select(x => x.ToLowerInvariant()).ToArray();
			if (tools.Any(x => !NpcEmbodiedTools.IsRoutineTool(x) || !_embodiedTools.Contains(x)))
				return Error(actor, $"Choose already granted routine tools from {EmbodiedToolNames.Where(NpcEmbodiedTools.IsRoutineTool).Order().ListToString()}.");
			_thinking.SetRoutineTools(tools);
		}
		else if (operation == "override")
		{
			var level = command.PopForSwitch();
			if (!AIControlledThinking.ValidLevel(level)) return Error(actor, "Choose appraisal, routine or reasoning.");
			var mode = command.PopForSwitch();
			if (mode == "clear" && command.IsFinished) _thinking.ClearOverride(level);
			else if (mode == "off" && command.IsFinished)
				_thinking.SetOverride(level, new NpcThinkingLevelProfile { EnabledOverride = false });
			else
			{
				if (mode is not ("on" or "inherit")) return Error(actor, "Use thinking override <level> on|off|inherit|clear [model effort input output hourly].");
				var model = command.PopSpeech();
				var effort = command.PopSpeech();
				if (!int.TryParse(command.PopSpeech(), out var input) ||
					!int.TryParse(command.PopSpeech(), out var output) ||
					!int.TryParse(command.SafeRemainingArgument, out var hourly) ||
					input < 0 || output < 0 || hourly < 0 || input > MaxPromptTokens || output > MaxPromptTokens || hourly > 10_000)
					return Error(actor, "Use thinking override <level> on|inherit <model|default> <effort|default> <input ceiling or 0> <output ceiling or 0> <hourly ceiling or 0>.");
				if (model.EqualTo("default")) model = "";
				if (effort.EqualTo("default")) effort = "";
				_thinking.SetOverride(level, new NpcThinkingLevelProfile
					{ EnabledOverride = mode == "inherit" ? null : true, Model = model, Effort = effort, Input = input, Output = output, Hourly = hourly });
			}
		}
		else return Error(actor, "Use thinking on|off, profile, route, mood, routine tools or override.");

		Changed = true;
		NpcAgentRuntime.Invalidate(this);
		actor.OutputHandler.Send($"Tiered thinking {operation} updated.");
		return true;
	}

	private bool SetPrompt(ICharacter actor, StringStack command, bool role)
	{
		if (command.IsFinished)
		{
			actor.OutputHandler.Send($"Enter the {(role ? "role" : "voice")} instructions in the editor below.");
			actor.EditorMode((text, handler, _) =>
			{
				if (role) RoleInstructions = text; else VoiceInstructions = text;
				Changed = true; NpcAgentRuntime.Invalidate(this);
				handler.Send($"The AI's {(role ? "role" : "voice")} instructions have been updated.");
			}, (handler, _) => handler.Send("You leave the instructions unchanged."), 1.0,
				role ? RoleInstructions : VoiceInstructions);
			return true;
		}

		if (role) RoleInstructions = command.SafeRemainingArgument; else VoiceInstructions = command.SafeRemainingArgument;
		Changed = true;
		NpcAgentRuntime.Invalidate(this);
		actor.OutputHandler.Send($"The AI's {(role ? "role" : "voice")} instructions have been updated.");
		return true;
	}

	private bool SetAttention(ICharacter actor, StringStack command)
	{
		var option = command.PopForSwitch();
		if (option is "direct" or "followup" or "classifier" or "peers")
		{
			if (!TryReadToggle(actor, command, out var enabled)) return false;
			switch (option)
			{
				case "direct": AttendDirectSpeech = enabled; break;
				case "followup": AttendFollowupSpeech = enabled; break;
				case "peers": AttendPeerSpeech = enabled; break;
				case "classifier": UseAttentionClassifier = enabled; break;
			}
			return ChangedSetting(actor, $"Attention {option}", enabled.ToColouredString());
		}

		if (option == "ambient" && command.PopForSwitch() == "speech")
		{
			if (!TryReadToggle(actor, command, out var enabled)) return false;
			AttendAmbientSpeech = enabled;
			return ChangedSetting(actor, "Ambient speech attention", enabled.ToColouredString());
		}

		if (option == "cue")
		{
			if (command.IsFinished) return AskFor(actor, "What kinds of ambient speech should interest this NPC?");
			AttentionCue = command.SafeRemainingArgument;
			return ChangedSetting(actor, "Attention cue", AttentionCue.ColourCommand());
		}

		if (option == "hourly")
		{
			if (!int.TryParse(command.SafeRemainingArgument, out var count) || count is < 1 or > 100)
				return Error(actor, "Classifier requests per hour must be between 1 and 100.");
			AttentionRequestsPerHour = count;
			return ChangedSetting(actor, "Classifier hourly limit", count.ToString("N0", actor).ColourValue());
		}

		return Error(actor, "Use attention direct|followup|ambient speech|classifier|cue|hourly.");
	}

	private static bool ValidLandmark(string text) => !string.IsNullOrWhiteSpace(text) && text.Length <= 160 && !text.Any(char.IsControl);

	private bool SetResource(ICharacter actor, StringStack command)
	{
		var action = command.PopForSwitch();
		if (action == "memory")
		{
			if (!int.TryParse(command.SafeRemainingArgument, out var limit) || limit is < 0 or > 16)
				return Error(actor, "Choose a maximum of 0 to 16 learned sites per body. Zero disables learning and recall.");
			ResourceMemoryLimit = limit;
			return ChangedSetting(actor, "Personally learned resource sites per body", limit.ToString("N0", actor).ColourValue());
		}
		var purpose = command.PopForSwitch();
		var location = command.PopSpeech();
		if (action is not ("add" or "remove") || purpose is not ("food" or "water") || location.Length == 0)
			return Error(actor, "Use resource add <food|water> <allowed room|here> <landmark and directions> or resource remove <food|water> <room|here>.");
		var room = location.EqualTo("here") ? actor.Location : Gameworld.Rooms.GetByIdOrName(location);
		if (room is null || !_allowedRoomIds.Contains(room.Id)) return Error(actor, "Choose one of the definition's allowed rooms.");
		var site = _knownResources.Find(x => x.RoomId == room.Id && x.Purpose == purpose);
		if (action == "remove")
		{
			if (!command.IsFinished || site is null) return Error(actor, "Specify an existing resource of that kind and room.");
			_knownResources.Remove(site);
			return ChangedSetting(actor, "Forgot resource", site.Landmark.ColourValue());
		}
		var description = command.SafeRemainingArgument;
		if (!ValidLandmark(description)) return Error(actor, "Supply a short landmark and directions (1-160 characters).");
		if (site is null && _knownResources.Count >= 8) return Error(actor, "Remove a resource before adding another.");
		if (site is not null) _knownResources.Remove(site);
		_knownResources.Add(new(room.Id, purpose, description));
		return ChangedSetting(actor, $"Known {purpose} site in {room.Name}", description.ColourValue());
	}

	private bool SetArea(ICharacter actor, StringStack command)
	{
		var action = command.PopForSwitch();
		if (action == "clear")
		{
			_allowedRoomIds.Clear();
			_knownResources.Clear();
			return ChangedSetting(actor, "Allowed rooms", "none".ColourValue());
		}
		if (action is not ("add" or "remove")) return Error(actor, "Use area add|remove <room|here>.");
		if (command.IsFinished) return AskFor(actor, "Which room should be added or removed?");
		var roomText = command.SafeRemainingArgument;
		var room = roomText.EqualTo("here") ? actor.Location : Gameworld.Rooms.GetByIdOrName(roomText);
		if (room is null) return Error(actor, "There is no room by that ID or name.");
		bool changed = action == "add" ? _allowedRoomIds.Add(room.Id) : _allowedRoomIds.Remove(room.Id);
		if (!changed) return Error(actor, action == "add" ? "That room is already allowed." : "That room is not allowed.");
		if (action == "remove") _knownResources.RemoveAll(x => x.RoomId == room.Id);
		Changed = true; NpcAgentRuntime.Invalidate(this);
		actor.OutputHandler.Send($"{room.Name.ColourName()} is now {(action == "add" ? "an allowed" : "not an allowed")} room.");
		return true;
	}

	private bool SetCapability(ICharacter actor, StringStack command)
	{
		var capability = command.PopForSwitch();
		if (capability is not ("speak" or "wait") || !TryReadToggle(actor, command, out var enabled))
			return Error(actor, "Use capability speak|wait on|off.");
		if (capability == "speak") SpeakEnabled = enabled; else WaitEnabled = enabled;
		return ChangedSetting(actor, $"{capability} capability", enabled.ToColouredString());
	}

	private bool SetKnowledge(ICharacter actor, StringStack command)
	{
		switch (command.PopForSwitch())
		{
			case "grounded": GroundedKnowledge = true; break;
			case "personal": GroundedKnowledge = false; break;
			default: return Error(actor, "Use knowledge grounded|personal.");
		}
		return ChangedSetting(actor, "Knowledge policy", (GroundedKnowledge ? "Grounded" : "Personal").ColourValue());
	}

	private bool SetMemory(ICharacter actor, StringStack command)
	{
		var store = command.PopForSwitch();
		if (store == "exchanges")
		{
			if (!TryReadToggle(actor, command, out var remember)) return false;
			ExchangeMemoryEnabled = remember;
			return ChangedSetting(actor, "Exchange memory", remember.ToColouredString() +
				(remember && !UsesExchangeMemory ? " (requires embodied, thinking and character memory)" : ""));
		}
		if (store is not ("character" or "general")) return Error(actor, "Use memory character|general|exchanges.");
		if (command.PeekSpeech().EqualTo("limits"))
		{
			command.PopSpeech();
			return SetMemoryLimits(actor, command, store == "character");
		}
		if (!TryReadToggle(actor, command, out var enabled)) return false;
		if (store == "character") CharacterMemoryEnabled = enabled; else GeneralMemoryEnabled = enabled;
		return ChangedSetting(actor, $"{store} memory", enabled.ToColouredString());
	}

	private bool SetMemoryLimits(ICharacter actor, StringStack command, bool character)
	{
		var worldLimits = NpcAgentRuntime.WorldPolicy(Gameworld);
		if (character)
		{
			if (!int.TryParse(command.PopSpeech(), out var people) || !int.TryParse(command.PopSpeech(), out var notes) ||
			    !int.TryParse(command.SafeRemainingArgument, out var bytes) || people < 1 || people > worldLimits.MaxCharacterPeople ||
			    notes < 1 || notes > worldLimits.MaxNotesPerPerson || bytes < 1 || bytes > worldLimits.MaxBytesPerNote)
				return Error(actor, "Character memory limits must be within the world maxima.");
			CharacterMemoryPeopleLimit = people; CharacterMemoryNotesPerPersonLimit = notes; CharacterMemoryBytesPerNoteLimit = bytes;
		}
		else
		{
			if (!int.TryParse(command.PopSpeech(), out var notes) || !int.TryParse(command.SafeRemainingArgument, out var bytes) ||
			    notes < 1 || notes > worldLimits.MaxGeneralNotes || bytes < 1 || bytes > worldLimits.MaxGeneralBytes)
				return Error(actor, "General memory limits must be within the world maxima.");
			GeneralMemoryNotesLimit = notes; GeneralMemoryTotalBytesLimit = bytes;
		}
		NpcAgentStore.TrimDefinition(Id, EffectiveMemoryLimits(worldLimits), character
			? NpcAgentMemoryStore.Character
			: NpcAgentMemoryStore.General);
		return ChangedSetting(actor, $"{(character ? "Character" : "General")} memory limits", "updated");
	}

	public NpcAgentMemoryLimits EffectiveMemoryLimits(NpcAgentWorldPolicy policy) => new(
		Math.Min(CharacterMemoryPeopleLimit, policy.MaxCharacterPeople),
		Math.Min(CharacterMemoryNotesPerPersonLimit, policy.MaxNotesPerPerson),
		Math.Min(CharacterMemoryBytesPerNoteLimit, policy.MaxBytesPerNote),
		Math.Min(GeneralMemoryNotesLimit, policy.MaxGeneralNotes),
		Math.Min(GeneralMemoryTotalBytesLimit, policy.MaxGeneralBytes));

	private bool SetTier(ICharacter actor, StringStack command)
	{
		var tier = command.SafeRemainingArgument.ToLowerInvariant();
		var policy = NpcAgentRuntime.WorldPolicy(Gameworld);
		var values = tier switch { "standard" => policy.Standard, "featured" => policy.Featured, _ => null };
		if (values is null) return Error(actor, "Use tier standard|featured.");
		_tier = tier;
		return ChangedSetting(actor, "Budget tier", tier.ColourValue());
	}

	private bool SetLimit(ICharacter actor, StringStack command)
	{
		var kind = command.PopForSwitch();
		if ((kind is "input" or "output" or "hourly" or "daily") && command.SafeRemainingArgument.EqualTo("inherit"))
		{
			switch (kind)
			{
				case "input": _inputTokenOverride = null; break;
				case "output": _outputTokenOverride = null; break;
				case "hourly": _hourlyRequestOverride = null; break;
				case "daily": _dailyTokenOverride = null; break;
			}
			return ChangedSetting(actor, $"{kind} limit", "inherited from its tier".ColourValue());
		}
		if (!int.TryParse(command.SafeRemainingArgument, out var value) || value <= 0)
			return Error(actor, "The limit must be a positive integer.");
		var policy = NpcAgentRuntime.WorldPolicy(Gameworld);
		var max = kind switch
		{
			"input" => _tier == "featured" ? policy.Featured.MaxInputTokens : policy.Standard.MaxInputTokens,
			"output" => _tier == "featured" ? policy.Featured.MaxOutputTokens : policy.Standard.MaxOutputTokens,
			"hourly" => _tier == "featured" ? policy.Featured.HourlyRequests : policy.Standard.HourlyRequests,
			"daily" => (int)Math.Min(int.MaxValue, _tier == "featured" ? policy.Featured.DailyTokens : policy.Standard.DailyTokens),
			_ => 0
		};
		if (max == 0) return Error(actor, "Use limit input|output|hourly|daily <positive integer>.");
		if (value > max) return Error(actor, $"That limit exceeds the {_tier} tier maximum of {max.ToString("N0", actor)}.");
		switch (kind)
		{
			case "input": _inputTokenOverride = value; break;
			case "output": _outputTokenOverride = value; break;
			case "hourly": _hourlyRequestOverride = value; break;
			case "daily": _dailyTokenOverride = value; break;
		}
		return ChangedSetting(actor, $"{kind} limit", value.ToString("N0", actor).ColourValue());
	}

	private bool SetDuration(ICharacter actor, StringStack command, string kind)
	{
		if (!MudTimeSpan.TryParse(command.SafeRemainingArgument, actor, out var parsed) || (TimeSpan)parsed <= TimeSpan.Zero)
			return Error(actor, "Enter a valid positive duration.");
		var duration = (TimeSpan)parsed;
		var debounce = kind == "debounce" ? duration : DebounceWindow;
		var deadline = kind == "deadline" ? duration : DecisionDeadline;
		var session = kind == "session" ? duration : SessionTimeout;
		if (debounce >= deadline || deadline > session)
			return Error(actor, "Timing must satisfy debounce < deadline <= session.");
		switch (kind)
		{
			case "debounce": if (duration > TimeSpan.FromSeconds(30)) return Error(actor, "Debounce cannot exceed 30 seconds."); DebounceWindow = duration; break;
			case "deadline": if (duration > TimeSpan.FromMinutes(5)) return Error(actor, "Deadline cannot exceed five minutes."); DecisionDeadline = duration; break;
			case "session": if (duration > TimeSpan.FromDays(1)) return Error(actor, "Session timeout cannot exceed one day."); SessionTimeout = duration; break;
		}
		return ChangedSetting(actor, $"{kind} duration", duration.Describe(actor).ColourValue());
	}

	private bool SetFallback(ICharacter actor, StringStack command)
	{
		FallbackText = command.SafeRemainingArgument.EqualTo("none") ? string.Empty : command.SafeRemainingArgument;
		return ChangedSetting(actor, "Fallback reply", (string.IsNullOrEmpty(FallbackText) ? "none" : FallbackText).ColourCommand());
	}

	private bool SetEmbodied(ICharacter actor, StringStack command)
	{
		if (!TryReadToggle(actor, command, out var enabled)) return false;
		if (enabled && _embodiedTools.Count == 0)
			return Error(actor, "Set at least one embodied tool before enabling embodied behavior.");
		EmbodiedEnabled = enabled;
		RefreshEmbodiedWakeSubscriptions();
		return ChangedSetting(actor, "Embodied behavior", enabled.ToColouredString());
	}

	private bool SetAgenda(ICharacter actor, StringStack command)
	{
		if (command.IsFinished)
		{
			actor.OutputHandler.Send("Enter the objective and strict boundaries for this NPC's embodied behavior.");
			actor.EditorMode((text, handler, _) =>
			{
				if (text.Length > 8_000)
				{
					handler.Send("The embodied agenda may contain at most 8,000 characters; no change was saved.");
					return;
				}
				AgendaBounds = text;
				Changed = true;
				NpcAgentRuntime.Invalidate(this);
				handler.Send("The embodied agenda and behavioral boundaries have been updated.");
			}, (handler, _) => handler.Send("You leave the agenda unchanged."), 1.0, AgendaBounds);
			return true;
		}
		var textValue = command.SafeRemainingArgument;
		if (textValue.Length > 8_000) return Error(actor, "The embodied agenda may contain at most 8,000 characters.");
		AgendaBounds = textValue.EqualTo("none") ? string.Empty : textValue;
		return ChangedSetting(actor, "Embodied agenda", string.IsNullOrWhiteSpace(AgendaBounds) ? "none".ColourValue() : "updated".ColourValue());
	}

	private bool SetEmbodiedWake(ICharacter actor, StringStack command)
	{
		var mode = command.PopForSwitch();
		if (mode == "item")
		{
			var action = command.PopForSwitch();
			if (action is not ("add" or "remove") || !long.TryParse(command.SafeRemainingArgument, out var id) || id <= 0)
				return Error(actor, "Use wake item add|remove <prototype id>.");
			if (action == "add" && (Gameworld.ItemProtos.Get(id) is null || _watchedItemPrototypeIds.Count >= 16))
				return Error(actor, "Choose an existing item prototype. You can watch up to 16 prototypes.");
			if (!(action == "add" ? _watchedItemPrototypeIds.Add(id) : _watchedItemPrototypeIds.Remove(id)))
				return Error(actor, "The watched item list already has that setting.");
			RefreshEmbodiedWakeSubscriptions();
			return ChangedSetting(actor, $"Witnessed handling of prototype #{id.ToString("N0", actor)}", (action == "add").ToColouredString());
		}
		if (mode == "disengage")
		{
			if (!TryReadToggle(actor, command, out var enabled)) return false;
			EmbodiedWakeOnDisengage = enabled;
			return ChangedSetting(actor, "Review after breaking away from melee", enabled.ToColouredString());
		}
		if (mode == "pcentry")
		{
			if (!TryReadToggle(actor, command, out var enabled)) return false;
			EmbodiedWakeOnPcEntry = enabled;
			RefreshEmbodiedWakeSubscriptions();
			return ChangedSetting(actor, "Wake on PC room entry", enabled.ToColouredString());
		}
		if (mode != "interval") return Error(actor, "Use wake interval <duration|off>, wake item add|remove <prototype id>, wake pc-entry on|off or wake disengage on|off.");
		if (command.SafeRemainingArgument.EqualTo("off"))
		{
			WakeInterval = TimeSpan.Zero;
			RefreshEmbodiedWakeSubscriptions();
			return ChangedSetting(actor, "Periodic wake interval", "off".ColourValue());
		}
		if (!MudTimeSpan.TryParse(command.SafeRemainingArgument, actor, out var parsed))
			return Error(actor, "Enter a valid wake interval or off.");
		var interval = (TimeSpan)parsed;
		if (interval < TimeSpan.FromMinutes(1) || interval > TimeSpan.FromDays(1))
			return Error(actor, "Periodic wake intervals must be between one minute and one day; use off to disable them.");
		WakeInterval = interval;
		RefreshEmbodiedWakeSubscriptions();
		return ChangedSetting(actor, "Periodic wake interval", interval.Describe(actor).ColourValue());
	}

	private bool SetEmbodiedTool(ICharacter actor, StringStack command)
	{
		var action = command.PopForSwitch();
		if (action == "list")
		{
			var sb = new StringBuilder();
			sb.AppendLine($"Allowed embodied tools: {_embodiedTools.Order(StringComparer.OrdinalIgnoreCase).ListToString()}");
			sb.AppendLine("Available tools by group (an asterisk marks tools Routine can use if granted):");
			foreach (var group in NpcCapabilityRegistry.All.Where(x => x.Configurable).GroupBy(x => x.Group).OrderBy(x => x.Key))
			{
				var names = group.OrderBy(x => x.Name).Select(x => x.Supports("routine") ? $"{x.Name}*" : x.Name);
				sb.AppendLine($"  {group.Key.ColourName()}: {names.ListToCommaSeparatedValues().ColourCommand()}");
			}
			actor.OutputHandler.Send(sb.ToString());
			return true;
		}
		if (action == "show")
		{
			var name = command.SafeRemainingArgument.ToLowerInvariant();
			if (NpcCapabilityRegistry.Find(name) is not { Configurable: true } capability)
				return Error(actor, "Choose a tool from " + "ai set tools list".ColourCommand() + ".");
			var granted = _embodiedTools.Contains(name);
			var routine = capability.Supports("routine");
			var sb = new StringBuilder();
			sb.AppendLine($"{name.ColourCommand()} ({capability.Group.ColourName()})");
			sb.AppendLine(capability.Description.Wrap(actor.InnerLineFormatLength));
			sb.AppendLine($"Granted: {granted.ToColouredString()}");
			sb.AppendLine($"Routine grant: {(routine ? (granted && Thinking.RoutineTools.Contains(name)).ToColouredString() : "unavailable".ColourName())}");
			if (capability.Native?.Fight == NpcFightAccess.Review)
				sb.AppendLine("Requires an enabled combat wake route.");
			if (name is "join_as_follower" or "offer_to_guide" or "follow" or "end_travel")
			{
				sb.AppendLine($"Companion wake: {Thinking.Route("companion").ColourValue()}");
				sb.AppendLine($"Enable {"ai set thinking route companion reasoning".ColourCommand()} or choose another active level.");
				sb.AppendLine("Grant move and end_travel, plus offer_to_guide to lead or join_as_follower and follow to walk behind. Routine needs the same grants to use them.".Wrap(actor.InnerLineFormatLength));
				sb.AppendLine($"Players choose {"accept travel".ColourCommand()}, {"decline travel".ColourCommand()} or {"stop travel".ColourCommand()}.");
			}
			if (name == "withdraw")
			{
				sb.AppendLine($"Review on breaking away: {EmbodiedWakeOnDisengage.ToColouredString()}");
				sb.AppendLine($"Use {"ai set wake disengage on".ColourCommand()} for one extra decision per fight.");
			}
			actor.OutputHandler.Send(sb.ToString());
			return true;
		}
		if (action is not ("add" or "remove")) return Error(actor, "Use tools list or tools show|add|remove <tool>.");
		var tool = command.SafeRemainingArgument.ToLowerInvariant();
		if (!EmbodiedToolNames.Contains(tool))
			return Error(actor, $"Valid tools are: {EmbodiedToolNames.Order(StringComparer.OrdinalIgnoreCase).ListToString()}.");
		var changed = action == "add" ? _embodiedTools.Add(tool) : _embodiedTools.Remove(tool);
		if (!changed) return Error(actor, action == "add" ? "That tool is already allowed." : "That tool is not allowed.");
		return ChangedSetting(actor, $"Embodied tool {tool}", action == "add" ? "allowed".ColourValue() : "removed".ColourValue());
	}

	private bool SetEmbodiedLesson(ICharacter actor, StringStack command)
	{
		var action = command.PopForSwitch();
		if (action == "list")
		{
			var lessons = _embodiedLessons.Select(id => Gameworld.Knowledges.Get(id)).Where(x => x is not null)
				.Select(x => $"{x.Name} (#{x.Id.ToString("N0", actor)})");
			actor.OutputHandler.Send($"Embodied lessons: {lessons.ListToString()}");
			return true;
		}
		if (action is not ("add" or "remove")) return Error(actor, "Use lessons list|add|remove <knowledge>.");
		if (command.IsFinished) return AskFor(actor, "Which knowledge should be added or removed as a lesson?");
		var lesson = Gameworld.Knowledges.GetByIdOrName(command.SafeRemainingArgument);
		if (lesson is null) return Error(actor, "There is no knowledge record by that ID or name.");
		var changed = action == "add" ? _embodiedLessons.Add(lesson.Id) : _embodiedLessons.Remove(lesson.Id);
		if (!changed) return Error(actor, action == "add" ? "That knowledge is already an embodied lesson." : "That knowledge is not an embodied lesson.");
		return ChangedSetting(actor, $"Embodied lesson {lesson.Name.ColourName()}", action == "add" ? "added".ColourValue() : "removed".ColourValue());
	}

	private bool SetEmbodiedCallback(ICharacter actor, StringStack command)
	{
		var value = command.SafeRemainingArgument;
		if (value.EqualTo("none"))
		{
			_embodiedCallbackId = null;
			_embodiedCallbackFingerprint = string.Empty;
			return ChangedSetting(actor, "Embodied callback", "none".ColourValue());
		}
		var prog = long.TryParse(value, out var id) ? Gameworld.FutureProgs.Get(id) : Gameworld.FutureProgs.GetByName(value);
		if (prog is null) return Error(actor, "There is no FutureProg by that ID or name.");
		if (!NpcEmbodiedTools.IsSafeCallback(prog))
			return Error(actor, "That FutureProg is not in the allowed pure item-assessment subset. It must not perform mutations or privileged operations.");
		_embodiedCallbackId = prog.Id;
		_embodiedCallbackFingerprint = CallbackFingerprint(prog);
		return ChangedSetting(actor, "Embodied callback", prog.Name.ColourName());
	}

	private IFutureProg? GetEmbodiedCallbackIfCurrent()
	{
		if (!_embodiedCallbackId.HasValue) return null;
		var prog = Gameworld.FutureProgs.Get(_embodiedCallbackId.Value);
		return prog is not null && NpcEmbodiedTools.IsSafeCallback(prog) &&
		       string.Equals(_embodiedCallbackFingerprint, CallbackFingerprint(prog), StringComparison.Ordinal)
			? prog
			: null;
	}

	private static string CallbackFingerprint(IFutureProg prog) =>
		Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{prog.Id}:{prog.FunctionText}")));

	private bool SetActive(ICharacter actor, StringStack command)
	{
		if (!TryReadToggle(actor, command, out var enabled)) return false;
		if (enabled && !IsReadyToBeUsed) return Error(actor, "This AI is not ready. Use ai show to inspect its missing configuration.");
		NpcAgentStore.SetEnabled(Id, enabled);
		_isActive = enabled;
		NpcAgentRuntime.Invalidate(this);
		actor.OutputHandler.Send($"This AI-controlled NPC definition is now {(enabled ? "active" : "inactive")}.");
		return true;
	}

	private bool ChangedSetting(ICharacter actor, string name, string value)
	{
		Changed = true; NpcAgentRuntime.Invalidate(this);
		actor.OutputHandler.Send($"{name} is now {value}.");
		return true;
	}

	private void RefreshEmbodiedWakeSubscriptions()
	{
		foreach (var npc in Gameworld.NPCs.OfType<INPC>().Where(x => x.AIs.Any(ai => ai.Id == Id)))
		{
			npc.ReleaseEventSubscriptions();
			npc.SetupEventSubscriptions();
		}
	}

	private static bool TryReadToggle(ICharacter actor, StringStack command, out bool enabled)
	{
		enabled = false;
		if (command.SafeRemainingArgument.EqualTo("on")) { enabled = true; return true; }
		if (command.SafeRemainingArgument.EqualTo("off")) return true;
		actor.OutputHandler.Send("Enter on or off.");
		return false;
	}

	private static bool AskFor(ICharacter actor, string text) { actor.OutputHandler.Send(text); return false; }
	private static bool Error(ICharacter actor, string text) { actor.OutputHandler.Send(text.ColourError()); return false; }

	public override string Show(ICharacter actor)
	{
		var sb = new StringBuilder();
		sb.AppendLine($"Artificial Intelligence #{Id.ToString("N0", actor)} - {Name}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine($"Type: {AIType.ColourValue()}");
		sb.AppendLine();
		sb.AppendLine($"Ready: {IsReadyToBeUsed.ToColouredString()}");
		sb.AppendLine($"Active: {IsActive.ToColouredString()}");
		var customSections = _instructionOverrides.Keys.Select(x => x.ToString()).ListToString();
		sb.AppendLine($"Custom Instructions: {(customSections.Length == 0 ? "none" : customSections).ColourValue()} (see ai set prompt)");
		sb.AppendLine("Role:");
		sb.AppendLine();
		sb.AppendLine(string.IsNullOrWhiteSpace(RoleInstructions) ? "Not set".ColourError() : RoleInstructions.Wrap(actor.InnerLineFormatLength).ColourCommand());
		sb.AppendLine();
		if (GetInstructions(NpcInstructionSection.Personality) is { Length: > 0 } personality)
		{
			sb.AppendLine("Personality:");
			sb.AppendLine();
			sb.AppendLine(personality.Wrap(actor.InnerLineFormatLength).ColourCommand());
			sb.AppendLine();
		}
		sb.AppendLine("Voice:");
		sb.AppendLine();
		sb.AppendLine(string.IsNullOrWhiteSpace(VoiceInstructions) ? "Not set".ColourError() : VoiceInstructions.Wrap(actor.InnerLineFormatLength).ColourCommand());
		sb.AppendLine();
		sb.AppendLine($"Attend Direct Speech: {AttendDirectSpeech.ToColouredString()}");
		sb.AppendLine($"Attend Follow-Up Speech: {AttendFollowupSpeech.ToColouredString()}");
		sb.AppendLine($"Attend Ambient Speech: {AttendAmbientSpeech.ToColouredString()}");
		sb.AppendLine($"Converse with Peer NPCs: {AttendPeerSpeech.ToColouredString()}");
		sb.AppendLine($"Use Attention Classifier: {UseAttentionClassifier.ToColouredString()}");
		if (UseAttentionClassifier)
			sb.AppendLine($"Hourly Attention Limit: {AttentionRequestsPerHour.ToStringN0Colour(actor)}");
		if (UseAttentionClassifier || ThinkingEnabled)
		{
			sb.AppendLine("Attention Cue:");
			sb.AppendLine();
			sb.AppendLine(AttentionCue.Wrap(actor.InnerLineFormatLength).ColourCommand());
			sb.AppendLine();
		}
		sb.AppendLine($"Speaking Enabled: {SpeakEnabled.ToColouredString()}");
		sb.AppendLine($"Waiting Enabled: {WaitEnabled.ToColouredString()}");
		sb.AppendLine($"Use Grounded Knowledge: {GroundedKnowledge.ToColouredString()}");
		sb.AppendLine();
		sb.AppendLine("Embodied Behaviour".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine();
		sb.AppendLine($"Enabled: {EmbodiedEnabled.ToColouredString()}");
		sb.AppendLine($"Learned Resource Limit: {ResourceMemoryLimit.ToString("N0", actor).ColourValue()} sites per body");
		foreach (var site in _knownResources)
			sb.AppendLine($"Known {site.Purpose} site [#{site.RoomId.ToString("N0", actor)}]: {site.Landmark.ColourValue()}");
		sb.AppendLine($"Periodic Wake: {(WakeInterval > TimeSpan.Zero ? WakeInterval.Describe(actor).ColourValue() : "off".ColourValue())}");
		sb.AppendLine($"Wake on PC Entry: {EmbodiedWakeOnPcEntry.ToColouredString()}");
		sb.AppendLine($"Review After Breaking Away from Melee: {EmbodiedWakeOnDisengage.ToColouredString()}");
		sb.AppendLine($"Watched Item Prototypes: {(_watchedItemPrototypeIds.Count == 0 ? "none" : _watchedItemPrototypeIds.Order().Select(id => $"#{id.ToString("N0", actor)}").ListToString()).ColourValue()}");
		sb.AppendLine($"Give NPCs Active Needs: {UseActiveNeeds.ToColouredString()}");
		sb.AppendLine($"Scheduled Sleep and Dreaming: {DreamingEnabled.ToColouredString()}");
		sb.AppendLine($"Allowed Tools: {_embodiedTools.Order(StringComparer.OrdinalIgnoreCase).ListToString()}");
		ShowPatrol(sb);
		ShowPlanning(sb, actor);
		if (_embodiedTools.Contains("warn")) sb.AppendLine($"Combat Warning Boundary: {(WarnToLeaveRoom ? "leave this room" : "put down protected items").ColourValue()} (10 seconds)");
		sb.AppendLine();
		sb.AppendLine("Tiered Thinking".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine($"Enabled: {_thinking.Enabled.ToColouredString()}");
		sb.AppendLine($"World Profile: {(_thinking.ProfileName.Length == 0 ? "none" : _thinking.ProfileName).ColourName()}");
		sb.AppendLine($"Mood Baseline: {(_thinking.Baseline.Length == 0 ? "none" : _thinking.Baseline).ColourValue()}");
		sb.AppendLine($"Mood Vocabulary: {string.Join(", ", _thinking.Moods.Keys.Order(StringComparer.OrdinalIgnoreCase))}");
		sb.AppendLine($"Routine Tools: {_thinking.RoutineTools.Order(StringComparer.OrdinalIgnoreCase).ListToString()}");
		sb.AppendLine("Wake Routing:");
		foreach (var eventName in AIControlledThinking.EventNames)
		{
			var route = _thinking.Route(eventName);
			var disabled = eventName switch
			{
				"ambient" when !AttendAmbientSpeech => "ambient speech attention is off",
				"direct" when !AttendDirectSpeech => "direct speech attention is off",
				"followup" when !AttendFollowupSpeech => "follow-up speech attention is off",
				"periodic" when WakeInterval <= TimeSpan.Zero => "periodic wake is off",
				"pc-entry" when !EmbodiedWakeOnPcEntry => "PC entry wake is off",
				"item" or "handoff" when _watchedItemPrototypeIds.Count == 0 => "no watched item prototypes",
				"watch" when !_embodiedTools.Contains("watch") => "watch tool is off",
				_ => ""
			};
			var detail = route != "off" && disabled.Length > 0 ? $" ({disabled})".ColourError() : "";
			sb.AppendLine($"	{eventName}: {route.ColourValue()}{detail}");
		}
		if (!string.IsNullOrWhiteSpace(_thinking.ProfileName))
		{
			var policy = NpcAgentRuntime.WorldPolicy(Gameworld);
			foreach (var level in new[] { "appraisal", "routine", "reasoning" })
			{
				var selected = _thinking.Level(level, policy, _tier);
				sb.AppendLine($"	{level}: {(selected.Enabled ? "on" : "off")}, {selected.Model.ColourName()} / {selected.Effort.ColourValue()}, {selected.Input:N0} input, {selected.Output:N0} output, {selected.Hourly:N0}/hour");
			}
		}
		sb.AppendLine();
		sb.AppendLine($"Lessons: {_embodiedLessons.Select(id => Gameworld.Knowledges.Get(id)?.Name).Where(x => x is not null).ListToString()}");
		sb.AppendLine($"Callback: {(EmbodiedCallback?.Name ?? (_embodiedCallbackId.HasValue && !EmbodiedCallbackBindingValid ? "Changed; rebind required" : "none")).ColourValue()}");
		sb.AppendLine("Optional Agenda:");
		sb.AppendLine();
		sb.AppendLine(string.IsNullOrWhiteSpace(AgendaBounds) ? "None".ColourValue() : AgendaBounds.Wrap(actor.InnerLineFormatLength).ColourCommand());
		sb.AppendLine();
		sb.AppendLine("Memory".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine();
		sb.AppendLine($"Character Memory: {CharacterMemoryEnabled.ToColouredString()}");
		sb.AppendLine($"Exchange Memory: {ExchangeMemoryEnabled.ToColouredString()}" +
			(ExchangeMemoryEnabled && !UsesExchangeMemory ? " (requires embodied, thinking and character memory)".ColourError() : ""));
		sb.AppendLine($"Character Memory Limit: {CharacterMemoryPeopleLimit.ToStringN0Colour(actor)} {"person".Pluralise(CharacterMemoryPeopleLimit != 1)}");
		sb.AppendLine($"Character Memory Notes Limit: {CharacterMemoryNotesPerPersonLimit.ToStringN0Colour(actor)} {"note".Pluralise(CharacterMemoryNotesPerPersonLimit != 1)} each");
		sb.AppendLine($"Character Memory Bytes Limit: {CharacterMemoryBytesPerNoteLimit.ToStringN0Colour(actor)} bytes each");
		sb.AppendLine($"General Memory: {GeneralMemoryEnabled.ToColouredString()}");
		sb.AppendLine($"General Memory Notes Limit: {GeneralMemoryNotesLimit.ToStringN0Colour(actor)} {"note".Pluralise(GeneralMemoryNotesLimit != 1)}");
		sb.AppendLine($"General Memory Bytes Limit: {GeneralMemoryTotalBytesLimit.ToStringN0Colour(actor)} bytes total");
		sb.AppendLine();
		sb.AppendLine("Token Budget:".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine();
		sb.AppendLine($"Tier: {_tier.ColourValue()}");
		sb.AppendLine($"Input Tokens: {InputTokenLimit.ToStringN0Colour(actor)}");
		sb.AppendLine($"Output Tokens: {OutputTokenLimit.ToStringN0Colour(actor)}");
		sb.AppendLine($"Hourly Request Limit: {HourlyRequestLimit.ToStringN0Colour(actor)}");
		sb.AppendLine($"Daily Token Limit: {DailyTokenLimit.ToStringN0Colour(actor)}");
		sb.AppendLine();
		sb.AppendLine("Sessions:".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine();
		sb.AppendLine($"Debounce Window: {DebounceWindow.Describe(actor).ColourValue()}");
		sb.AppendLine($"Decision Deadline: {DecisionDeadline.Describe(actor).ColourValue()}");
		sb.AppendLine($"Session Timeout: {SessionTimeout.Describe(actor).ColourValue()}");
		sb.AppendLine();
		sb.AppendLine("Allowed Rooms:".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine();
		foreach (var roomId in _allowedRoomIds.Order())
		{
			var room = Gameworld.Rooms.Get(roomId);
			if (room is null)
			{
				continue;
			}
			sb.AppendLine($"\t{room.GetFriendlyReference(actor).ColourName()}");
		}
		return sb.ToString();
	}
}
