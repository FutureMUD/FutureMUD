#nullable enable
using System;
using System.Collections.Generic;
using MudSharp.FutureProg;

namespace MudSharp.NPC.AI;

public enum NpcInstructionSection
{
	Appraisal, Routine, Embodied, Reasoning, Behaviour, Grounding, Memory, Dream, StockCounsel, CourtRecord, Advocacy,
	DutyCue, DelegatedWork, WorkingPlan, Social, Personality, Beliefs, Exchanges
}

public sealed record NpcResourceLandmark(long RoomId, string Purpose, string Landmark);

/// <summary>Shared configuration for an AI-controlled character. Conversation state belongs to each live character.</summary>
public interface IAIControlledNpcDefinition : IEventObserverAI
{
	bool IsActive { get; }
	string RoleInstructions { get; }
	string VoiceInstructions { get; }
	string GetInstructions(NpcInstructionSection section);
	bool AttendDirectSpeech { get; }
	bool AttendFollowupSpeech { get; }
	bool AttendAmbientSpeech { get; }
	bool AttendPeerSpeech { get; }
	bool UseAttentionClassifier { get; }
	string AttentionCue { get; }
	int AttentionRequestsPerHour { get; }
	IReadOnlyCollection<long> AllowedRoomIds { get; }
	IReadOnlyCollection<NpcResourceLandmark> KnownResources { get; }
	int ResourceMemoryLimit { get; }
	bool SpeakEnabled { get; }
	bool WaitEnabled { get; }
	bool GroundedKnowledge { get; }
	bool CharacterMemoryEnabled { get; }
	bool ExchangeMemoryEnabled { get; }
	int CharacterMemoryPeopleLimit { get; }
	int CharacterMemoryNotesPerPersonLimit { get; }
	int CharacterMemoryBytesPerNoteLimit { get; }
	bool GeneralMemoryEnabled { get; }
	int GeneralMemoryNotesLimit { get; }
	int GeneralMemoryTotalBytesLimit { get; }
	int InputTokenLimit { get; }
	int OutputTokenLimit { get; }
	int HourlyRequestLimit { get; }
	int DailyTokenLimit { get; }
	string Tier { get; }
	TimeSpan DebounceWindow { get; }
	TimeSpan DecisionDeadline { get; }
	TimeSpan SessionTimeout { get; }
	string FallbackText { get; }
	bool EmbodiedEnabled { get; }
	bool UseActiveNeeds { get; }
	bool DreamingEnabled { get; }
	bool PlanningEnabled { get; }
	string AgendaBounds { get; }
	TimeSpan WakeInterval { get; }
	IReadOnlyCollection<string> EmbodiedTools { get; }
	IReadOnlyCollection<long> EmbodiedLessons { get; }
	IFutureProg? EmbodiedCallback { get; }
	bool EmbodiedCallbackBindingValid { get; }
	bool EmbodiedWakeOnPcEntry { get; }
	bool EmbodiedWakeOnDisengage { get; }
	IReadOnlyCollection<long> WatchedItemPrototypeIds { get; }
}
