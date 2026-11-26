using Microsoft.Extensions.Options;
using MudSharp.Character.Name;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Database;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework.Save;
using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.TimeAndDate;
using OpenAI;
using OpenAI.Chat;
using OpenAI.Responses;
using System.ClientModel.Primitives;
using System.Collections;
using System.Numerics;
using System.Text.Json;
using System.Threading;

#pragma warning disable OPENAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
#nullable enable

namespace MudSharp.RPG.AIStorytellers;

public partial class AIStoryteller : SaveableItem, IAIStoryteller
{
    public override string FrameworkItemType => "AIStoryteller";
	private const int MaxToolCallDepth = 16;
	private const int MaxMalformedToolCallRetries = 3;
	private const int MaxMissingToolCallRetries = 2;
	private const int MaxQueuedStorytellerWorkItems = 25;
	private const int MaxStorytellerOutputTokens = 4096;


    private const int MaxSituationTitlesInPrompt = 25;
    private const int MaxPromptCharacters = 24_000;
    private const int MaxDebugMessageCharacters = 32_000;
    private const int DefaultSpeechContextEventCount = 0;
    private static readonly TimeSpan DefaultSpeechContextMaximumSeparation = TimeSpan.FromMinutes(10);
    private const int MaximumSpeechContextEventCount = 50;
    private const string AttentionContractInstruction =
        """Return only JSON matching the supplied schema. Decision must be "interested" or "ignore". Include Reason as a short explanation or null. Do not include any additional text.""";
    private const string MissingToolCallFeedbackMessage =
        "You must respond with at least one tool call. If no world change is needed, call Noop.";
    internal enum StorytellerToolProfile
    {
        Full,
        EventFocused
    }

    public AIStoryteller(Models.AIStoryteller storyteller, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        Id = storyteller.Id;
        _name = storyteller.Name ?? "Unnamed Storyteller";
        Description = storyteller.Description ?? string.Empty;
        Model = storyteller.Model ?? "gpt-5";
        TimeModel = storyteller.TimeModel ?? storyteller.Model ?? "gpt-5";
        AttentionClassifierModel = storyteller.AttentionClassifierModel ?? storyteller.Model ?? "gpt-5";
        SystemPrompt = storyteller.SystemPrompt ?? string.Empty;
        TimeSystemPrompt = storyteller.TimeSystemPrompt ?? storyteller.SystemPrompt ?? string.Empty;
        AttentionAgentPrompt = storyteller.AttentionAgentPrompt ?? string.Empty;
        ReasoningEffort = ParseReasoningEffort(storyteller.ReasoningEffort);
        TimeReasoningEffort = ParseReasoningEffort(storyteller.TimeReasoningEffort, ReasoningEffort);
        AttentionClassifierReasoningEffort = ParseReasoningEffort(storyteller.AttentionClassifierReasoningEffort,
            ResponseReasoningEffortLevel.Low);
        SurveillanceStrategy = new AIStorytellerSurveillanceStrategy(gameworld,
            storyteller.SurveillanceStrategyDefinition ?? string.Empty);
        SubscribeToRoomEvents = storyteller.SubscribeToRoomEvents;
        SubscribeToSpeechEvents = storyteller.SubscribeToSpeechEvents;
        SubscribeToCrimeEvents = storyteller.SubscribeToCrimeEvents;
        SubscribeToStateEvents = storyteller.SubscribeToStateEvents;
        SubscribeTo10mHeartbeat = storyteller.SubscribeTo10mHeartbeat;
        SubscribeTo30mHeartbeat = storyteller.SubscribeTo30mHeartbeat;
        SubscribeTo5mHeartbeat = storyteller.SubscribeTo5mHeartbeat;
        SubscribeToHourHeartbeat = storyteller.SubscribeToHourHeartbeat;
        HeartbeatStatus5mProg = gameworld.FutureProgs.Get(storyteller.HeartbeatStatus5mProgId ?? 0L);
        HeartbeatStatus10mProg = gameworld.FutureProgs.Get(storyteller.HeartbeatStatus10mProgId ?? 0L);
        HeartbeatStatus30mProg = gameworld.FutureProgs.Get(storyteller.HeartbeatStatus30mProgId ?? 0L);
        HeartbeatStatus1hProg = gameworld.FutureProgs.Get(storyteller.HeartbeatStatus1hProgId ?? 0L);
        IsPaused = storyteller.IsPaused;
        XElement root = SafeLoadCustomToolRoot(storyteller.CustomToolCallsDefinition);
        LoadExecutionOptions(root.Element("ExecutionOptions"));
        SpeechContextEventCount = ParseSpeechContextEventCount(root.Element("SpeechContextEventCount")?.Value);
        SpeechContextMaximumSeparation =
            ParseSpeechContextMaximumSeparation(root.Element("SpeechContextMaximumSeparationMilliseconds")?.Value);
        foreach (XElement element in root.Elements("ToolCall"))
        {
            AIStorytellerCustomToolCall toolCall;
            try
            {
                toolCall = new AIStorytellerCustomToolCall(element, Gameworld);
            }
            catch
            {
                continue;
            }

            if (bool.TryParse(element.Element("IncludeWithEcho")?.Value, out bool includeWithEcho) && includeWithEcho)
            {
                CustomToolCallsEchoOnly.Add(toolCall);
                continue;
            }
            CustomToolCalls.Add(toolCall);
        }

        if (long.TryParse(root.Element("CustomPlayerInformationProgId")?.Value, out long customPlayerProgId))
        {
            CustomPlayerInformationProg = gameworld.FutureProgs.Get(customPlayerProgId);
        }
    }

    public AIStoryteller(IFuturemud gameworld, string name)
    {
        Gameworld = gameworld;
        _name = name;
        Description = "An AI Storyteller";
        Model = "gpt-6.1-terra";
        TimeModel = Model;
        AttentionClassifierModel = "gpt-6-luna";
        SystemPrompt = "You are an AI storyteller for an RPI MUD world.";
        TimeSystemPrompt = SystemPrompt;
        AttentionAgentPrompt = "Classify whether the world event matters for your narrative remit. Use the supplied JSON schema.";
        ReasoningEffort = ResponseReasoningEffortLevel.Low;
        TimeReasoningEffort = ResponseReasoningEffortLevel.Medium;
        AttentionClassifierReasoningEffort = ResponseReasoningEffortLevel.None;
        AttentionOutputTokens = 256;
        BatchWindowSeconds = 5;
        SurveillanceStrategy = new AIStorytellerSurveillanceStrategy(gameworld, string.Empty);
        SubscribeToRoomEvents = true;
        SubscribeToSpeechEvents = false;
        SubscribeToCrimeEvents = false;
        SubscribeToStateEvents = false;
        SpeechContextEventCount = DefaultSpeechContextEventCount;
        SpeechContextMaximumSeparation = DefaultSpeechContextMaximumSeparation;
        IsPaused = true;

        using (new FMDB())
        {
            Models.AIStoryteller dbitem = new()
            {
                Name = name,
                Description = Description,
                Model = Model,
                TimeModel = TimeModel,
                AttentionClassifierModel = AttentionClassifierModel,
                SystemPrompt = SystemPrompt,
                TimeSystemPrompt = TimeSystemPrompt,
                AttentionAgentPrompt = AttentionAgentPrompt,
                SurveillanceStrategyDefinition = SurveillanceStrategy.SaveDefinition(),
                ReasoningEffort = SerializeReasoningEffort(ReasoningEffort),
                TimeReasoningEffort = SerializeReasoningEffort(TimeReasoningEffort),
                AttentionClassifierReasoningEffort = SerializeReasoningEffort(AttentionClassifierReasoningEffort),
                CustomToolCallsDefinition = BuildCustomToolRoot().ToString(),
                SubscribeToRoomEvents = SubscribeToRoomEvents,
                SubscribeToSpeechEvents = SubscribeToSpeechEvents,
                SubscribeToCrimeEvents = SubscribeToCrimeEvents,
                SubscribeToStateEvents = SubscribeToStateEvents,
                SubscribeTo5mHeartbeat = false,
                SubscribeTo10mHeartbeat = false,
                SubscribeTo30mHeartbeat = false,
                SubscribeToHourHeartbeat = false,
                IsPaused = true
            };
            FMDB.Context.AIStorytellers.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    public string Description { get; private set; }
    public string Model { get; private set; }
    public string TimeModel { get; private set; }
    public string AttentionClassifierModel { get; private set; }
    public string SystemPrompt { get; private set; }
    public string TimeSystemPrompt { get; private set; }
    public string AttentionAgentPrompt { get; private set; }
    public bool SubscribeToRoomEvents { get; private set; }
    public bool SubscribeToSpeechEvents { get; private set; }
    public bool SubscribeToCrimeEvents { get; private set; }
    public bool SubscribeToStateEvents { get; private set; }
    public int SpeechContextEventCount { get; private set; }
    public TimeSpan SpeechContextMaximumSeparation { get; private set; }
    public bool SubscribeTo5mHeartbeat { get; private set; }
    public bool SubscribeTo10mHeartbeat { get; private set; }
    public bool SubscribeTo30mHeartbeat { get; private set; }
    public bool SubscribeToHourHeartbeat { get; private set; }
    public IFutureProg? HeartbeatStatus5mProg { get; private set; }
    public IFutureProg? HeartbeatStatus10mProg { get; private set; }
    public IFutureProg? HeartbeatStatus30mProg { get; private set; }
    public IFutureProg? HeartbeatStatus1hProg { get; private set; }
    public List<AIStorytellerCustomToolCall> CustomToolCalls { get; } = [];
    public List<AIStorytellerCustomToolCall> CustomToolCallsEchoOnly { get; } = [];
    public bool IsPaused { get; private set; }

    public ResponseReasoningEffortLevel ReasoningEffort { get; private set; }
    public ResponseReasoningEffortLevel TimeReasoningEffort { get; private set; }
    public ResponseReasoningEffortLevel AttentionClassifierReasoningEffort { get; private set; }
    public IAIStorytellerSurveillanceStrategy SurveillanceStrategy { get; private set; }
    public IFutureProg? CustomPlayerInformationProg { get; private set; }

	private readonly List<IRoom> _subscribedRooms = [];
	private readonly List<IAIStorytellerCharacterMemory> _characterMemories = [];
	public IEnumerable<IAIStorytellerCharacterMemory> CharacterMemories => _characterMemories;

	private readonly object _attentionBypassLock = new();
	private readonly HashSet<long> _bypassAttentionCharacterIds = [];
	private readonly HashSet<long> _bypassAttentionRoomIds = [];

    private readonly List<IAIStorytellerSituation> _situations = [];
    public IEnumerable<IAIStorytellerSituation> Situations => _situations;

    public void RegisterLoadedSituation(IAIStorytellerSituation situation)
    {
        _situations.Add(situation);
    }

    public void RegisterLoadedMemory(IAIStorytellerCharacterMemory memory)
    {
        _characterMemories.Add(memory);
    }

	internal int PendingStorytellerWorkCount => _pendingRuns.Count + (_activeRun is null ? 0 : 1);

	private void DebugAIMessaging(string stage, string payload, bool sensitivePayload = true)
	{
		if (string.IsNullOrWhiteSpace(payload))
		{
			payload = "(empty)";
		}
		else if (sensitivePayload)
		{
			payload = ExternalIntegrationAlertHelper.SummariseSensitivePayload(payload);
		}
		else if (payload.Length > MaxDebugMessageCharacters)
		{
			payload = $"{payload[..MaxDebugMessageCharacters]}\n[Debug payload truncated.]";
		}

        Gameworld.DebugMessage($"[AI Storyteller #{Id:N0} - {Name}] {stage}\n{payload}");
    }

    private static string DescribeTokenUsage(ResponseResult response)
    {
        ResponseTokenUsage usage = response.Usage;
        if (usage is null)
        {
            return "Token usage not returned by provider.";
        }

        int cachedInputTokens = usage.InputTokenDetails?.CachedTokenCount ?? 0;
        int reasoningTokens = usage.OutputTokenDetails?.ReasoningTokenCount ?? 0;
        double cacheRatio = usage.InputTokenCount > 0
            ? cachedInputTokens * 100.0 / usage.InputTokenCount
            : 0.0;
        return
            $"""
Input Tokens: {usage.InputTokenCount:N0}
Cached Input Tokens: {cachedInputTokens:N0} ({cacheRatio:N1}%)
Output Tokens: {usage.OutputTokenCount:N0}
Reasoning Tokens: {reasoningTokens:N0}
Total Tokens: {usage.TotalTokenCount:N0}
""";
    }

    private void DebugResponseUsage(string stage, ResponseResult response)
    {
        DebugAIMessaging(stage, DescribeTokenUsage(response), false);
    }

    public void SubscribeEvents()
    {
        UnsubscribeEvents();
        if (SubscribeToHourHeartbeat)
        {
            Gameworld.HeartbeatManager.FuzzyHourHeartbeat += HeartbeatManager_FuzzyHourHeartbeat;
        }

        if (SubscribeTo5mHeartbeat)
        {
            Gameworld.HeartbeatManager.FuzzyFiveMinuteHeartbeat += HeartbeatManager_FiveMinuteHeartbeat;
        }

        if (SubscribeTo10mHeartbeat)
        {
            Gameworld.HeartbeatManager.FuzzyTenMinuteHeartbeat += HeartbeatManager_TenMinuteHeartbeat;
        }

        if (SubscribeTo30mHeartbeat)
        {
            Gameworld.HeartbeatManager.FuzzyThirtyMinuteHeartbeat += HeartbeatManager_ThirtyMinuteHeartbeat;
        }

        List<IRoom> rooms = SurveillanceStrategy.GetRooms(Gameworld).ToList();
        _subscribedRooms.Clear();
        _subscribedRooms.AddRange(rooms);
        if (SubscribeToRoomEvents)
        {
            foreach (IRoom room in rooms)
            {
                room.OnRoomEmoteEcho += Room_OnRoomEcho;
            }
        }
    }

    private static XElement SafeLoadCustomToolRoot(string? xml)
    {
        if (string.IsNullOrWhiteSpace(xml))
        {
            return new XElement("ToolCalls");
        }

        try
        {
            XElement root = XElement.Parse(xml);
            if (root.Name == "ToolCalls")
            {
                return root;
            }

            return root.Element("ToolCalls") ?? new XElement("ToolCalls");
        }
        catch
        {
            return new XElement("ToolCalls");
        }
    }

    private static int ParseSpeechContextEventCount(string? persistedValue)
    {
        if (!int.TryParse(persistedValue, out int parsedValue))
        {
            return DefaultSpeechContextEventCount;
        }

        return parsedValue switch
        {
            < 0 => DefaultSpeechContextEventCount,
            > MaximumSpeechContextEventCount => MaximumSpeechContextEventCount,
            _ => parsedValue
        };
    }

    private static TimeSpan ParseSpeechContextMaximumSeparation(string? persistedValue)
    {
        if (string.IsNullOrWhiteSpace(persistedValue))
        {
            return DefaultSpeechContextMaximumSeparation;
        }

        if (double.TryParse(persistedValue, out double milliseconds) && milliseconds > 0.0)
        {
            return TimeSpan.FromMilliseconds(milliseconds);
        }

        if (TimeSpan.TryParse(persistedValue, out TimeSpan parsedTimeSpan) && parsedTimeSpan > TimeSpan.Zero)
        {
            return parsedTimeSpan;
        }

        if (MudTimeSpan.TryParse(persistedValue, out MudTimeSpan mudTimeSpan))
        {
            TimeSpan parsed = mudTimeSpan.AsTimeSpan();
            if (parsed > TimeSpan.Zero)
            {
                return parsed;
            }
        }

        return DefaultSpeechContextMaximumSeparation;
    }

    private static ResponseReasoningEffortLevel ParseReasoningEffort(string? persistedValue)
    {
        return ParseReasoningEffort(persistedValue, ResponseReasoningEffortLevel.Medium);
    }

    private static ResponseReasoningEffortLevel ParseReasoningEffort(string? persistedValue,
        ResponseReasoningEffortLevel defaultValue)
    {
        if (string.IsNullOrWhiteSpace(persistedValue))
        {
            return defaultValue;
        }

        if (int.TryParse(persistedValue, out int numericValue))
        {
            return numericValue switch
            {
                0 => ResponseReasoningEffortLevel.Minimal,
                1 => ResponseReasoningEffortLevel.Low,
                2 => ResponseReasoningEffortLevel.Medium,
                3 => ResponseReasoningEffortLevel.High,
                _ => defaultValue
            };
        }

        return persistedValue.Trim().ToLowerInvariant() switch
        {
            "none" => ResponseReasoningEffortLevel.None,
            "xhigh" => ResponseReasoningEffortLevel.ExtraHigh,
            "max" => ResponseReasoningEffortLevel.Max,
            "minimal" => ResponseReasoningEffortLevel.Minimal,
            "low" => ResponseReasoningEffortLevel.Low,
            "medium" => ResponseReasoningEffortLevel.Medium,
            "high" => ResponseReasoningEffortLevel.High,
            _ => defaultValue
        };
    }

    internal static bool TryParseReasoningEffort(string text, out ResponseReasoningEffortLevel effortLevel)
    {
        effortLevel = ResponseReasoningEffortLevel.Medium;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        if (int.TryParse(text, out int numericValue))
        {
            if (numericValue is < 0 or > 3)
            {
                return false;
            }

            effortLevel = ParseReasoningEffort(numericValue.ToString());
            return true;
        }

        switch (text.Trim().ToLowerInvariant())
        {
            case "none":
                effortLevel = ResponseReasoningEffortLevel.None;
                return true;
            case "xhigh":
                effortLevel = ResponseReasoningEffortLevel.ExtraHigh;
                return true;
            case "max":
                effortLevel = ResponseReasoningEffortLevel.Max;
                return true;
            case "minimal":
                effortLevel = ResponseReasoningEffortLevel.Minimal;
                return true;
            case "low":
                effortLevel = ResponseReasoningEffortLevel.Low;
                return true;
            case "medium":
                effortLevel = ResponseReasoningEffortLevel.Medium;
                return true;
            case "high":
                effortLevel = ResponseReasoningEffortLevel.High;
                return true;
            default:
                return false;
        }
    }

    private static string SerializeReasoningEffort(ResponseReasoningEffortLevel level)
    {
        if (level == ResponseReasoningEffortLevel.Minimal)
        {
            return "0";
        }

        if (level == ResponseReasoningEffortLevel.Low)
        {
            return "1";
        }

        if (level == ResponseReasoningEffortLevel.Medium)
        {
            return "2";
        }

        if (level == ResponseReasoningEffortLevel.High)
        {
            return "3";
        }

        return level.ToString();
    }

    private XElement BuildCustomToolRoot()
    {
        return new XElement("ToolCalls",
            SaveExecutionOptions(),
            new XElement("SpeechContextEventCount", SpeechContextEventCount),
            new XElement("SpeechContextMaximumSeparationMilliseconds",
                (long)SpeechContextMaximumSeparation.TotalMilliseconds),
            from item in CustomToolCalls
            select item.SaveToXml(false),
            from item in CustomToolCallsEchoOnly
            select item.SaveToXml(true),
            CustomPlayerInformationProg is null
                ? null
                : new XElement("CustomPlayerInformationProgId", CustomPlayerInformationProg.Id)
        );
    }

    private void PassHeartbeatEventToAIStoryteller(string heartbeatType)
    {
        if (IsPaused)
        {
            return;
        }

        string apiKey = Futuremud.Games.First().GetStaticConfiguration("GPT_Secret_Key");
        if (string.IsNullOrEmpty(apiKey))
        {
            return;
        }

        StringBuilder sb = new();
        sb.AppendLine("A configured heartbeat event has triggered.");
        switch (heartbeatType)
        {
            case "5m":
                sb.AppendLine("Heartbeat type: five minute.");
                string? text = HeartbeatStatus5mProg?.ExecuteString(this);
                if (!string.IsNullOrWhiteSpace(text))
                {
                    sb.AppendLine(text);
                }

                break;
            case "10m":
                sb.AppendLine("Heartbeat type: ten minute.");
                text = HeartbeatStatus10mProg?.ExecuteString(this);
                if (!string.IsNullOrWhiteSpace(text))
                {
                    sb.AppendLine(text);
                }

                break;
            case "30m":
                sb.AppendLine("Heartbeat type: thirty minute.");
                text = HeartbeatStatus30mProg?.ExecuteString(this);
                if (!string.IsNullOrWhiteSpace(text))
                {
                    sb.AppendLine(text);
                }

                break;
            case "1h":
                sb.AppendLine("Heartbeat type: one hour.");
                text = HeartbeatStatus1hProg?.ExecuteString(this);
                if (!string.IsNullOrWhiteSpace(text))
                {
                    sb.AppendLine(text);
                }

                break;
        }

        AppendOpenSituationTitles(sb);
        ExecuteStorytellerPrompt(apiKey, $"Heartbeat {heartbeatType}", sb.ToString(), includeEchoTools: false,
            systemPrompt: TimeSystemPrompt, model: TimeModel, reasoningEffort: TimeReasoningEffort, timeRole: true);
    }

    internal void PassHeartbeatEventToAIStorytellerForTesting(string heartbeatType)
    {
        PassHeartbeatEventToAIStoryteller(heartbeatType);
    }

    internal static bool SituationMatchesTriggerScope(IAIStorytellerSituation situation, long? triggerRoomId,
        IReadOnlyCollection<long> triggerCharacterIds)
    {
        if (situation.ScopeCharacterId is null && situation.ScopeRoomId is null)
        {
            return true;
        }

        if (situation.ScopeCharacterId is not null)
        {
            return triggerCharacterIds.Contains(situation.ScopeCharacterId.Value);
        }

        if (situation.ScopeRoomId is not null)
        {
            return triggerRoomId == situation.ScopeRoomId.Value;
        }

        return true;
    }

    private void AppendOpenSituationTitles(StringBuilder sb, IRoom? triggerRoom = null,
        IEnumerable<ICharacter?>? triggerCharacters = null)
    {
        List<long> triggerCharacterIds = triggerCharacters?
            .Where(x => x is not null)
            .Select(x => CharacterInstanceIdentityComparer.IdentityId(x))
            .Distinct()
            .ToList() ?? [];
        bool hasTriggerScope = triggerRoom is not null || triggerCharacterIds.Any();
        List<IAIStorytellerSituation> openSituations = _situations
            .Where(x => !x.IsResolved)
            .Where(x => !hasTriggerScope || SituationMatchesTriggerScope(x, triggerRoom?.Id, triggerCharacterIds))
            .Take(MaxSituationTitlesInPrompt)
            .ToList();

        if (!openSituations.Any())
        {
            sb.AppendLine("There are currently no unresolved situations.");
            return;
        }

        sb.AppendLine("Current unresolved situations:");
        foreach (IAIStorytellerSituation item in openSituations)
        {
            sb.AppendLine($"- #{item.Id:N0}: {item.Name}");
        }
    }

    private static string TrimPromptText(string text)
    {
        if (text.Length <= MaxPromptCharacters)
        {
            return text;
        }

        return $"{text[..MaxPromptCharacters]}\n\n[Prompt truncated due to context budget.]";
    }

    private bool IsReferenceDocumentVisibleToStoryteller(IAIStorytellerReferenceDocument document)
    {
        return document.IsVisibleTo(this);
    }

    internal void RoomOnRoomEchoForTesting(IRoom location, PerceptionEngine.IEmoteOutput emote)
    {
        Room_OnRoomEcho(location, null, emote);
    }

    private void Room_OnRoomEcho(IRoom location, RoomLayer? layer, PerceptionEngine.IEmoteOutput emote)
    {
        if (IsPaused)
        {
            return;
        }

        string apiKey = Futuremud.Games.First().GetStaticConfiguration("GPT_Secret_Key");
        if (string.IsNullOrEmpty(apiKey))
        {
            return;
        }

        string echo = emote.ParseFor(null);
        StringBuilder sb = new();
        AppendOpenSituationTitles(sb, location, [emote?.DefaultSource as ICharacter]);
        sb.AppendLine("Your attention classifier flagged a world event as relevant.");

        if (emote?.DefaultSource is ICharacter ch)
        {
            sb.AppendLine($"Source Character: {ch.PersonalName.GetName(NameStyle.FullName)}");
            sb.AppendLine(
                $"Source Description: {ch.HowSeen(ch, flags: PerceiveIgnoreFlags.TrueDescription)}");
        }

        sb.AppendLine("Event Text:");
        sb.AppendLine(echo.StripANSIColour().StripMXP());
        bool bypassAttention = TryGetAttentionBypassReason(location, [emote?.DefaultSource as ICharacter],
            out string bypassReason);
        ExecuteAttentionFilteredStorytellerPrompt(apiKey, "Room Echo", sb.ToString(), includeEchoTools: true,
            systemPrompt: SystemPrompt,
            model: Model,
            reasoningEffort: ReasoningEffort,
            toolProfile: StorytellerToolProfile.EventFocused,
            attentionPromptOverride: echo,
            bypassAttention: bypassAttention,
            bypassReason: bypassReason, roomId: location.Id, sharedContext: BatchRoomContext(location));
    }
    private void HeartbeatManager_FiveMinuteHeartbeat()
    {
        PassHeartbeatEventToAIStoryteller("5m");
    }

    private void HeartbeatManager_TenMinuteHeartbeat()
    {
        PassHeartbeatEventToAIStoryteller("10m");
    }

    private void HeartbeatManager_ThirtyMinuteHeartbeat()
    {
        PassHeartbeatEventToAIStoryteller("30m");
    }

    private void HeartbeatManager_FuzzyHourHeartbeat()
    {
        PassHeartbeatEventToAIStoryteller("1h");
    }

    public void UnsubscribeEvents()
    {
        Gameworld.HeartbeatManager.FuzzyFiveMinuteHeartbeat -= HeartbeatManager_FiveMinuteHeartbeat;
        Gameworld.HeartbeatManager.FuzzyTenMinuteHeartbeat -= HeartbeatManager_TenMinuteHeartbeat;
        Gameworld.HeartbeatManager.FuzzyThirtyMinuteHeartbeat -= HeartbeatManager_ThirtyMinuteHeartbeat;
        Gameworld.HeartbeatManager.FuzzyHourHeartbeat -= HeartbeatManager_FuzzyHourHeartbeat;
        foreach (IRoom room in _subscribedRooms)
        {
            room.OnRoomEmoteEcho -= Room_OnRoomEcho;
        }
    }

    public void Delete()
    {
        _deleted = true;
        CancelPendingWork();
        Changed = false;
        UnsubscribeEvents();
        Gameworld.SaveManager.Abort(this);
        if (_id != 0)
        {
            using (new FMDB())
            {
                Gameworld.SaveManager.Flush();
                Models.AIStoryteller? dbitem = FMDB.Context.AIStorytellers.Find(Id);
                if (dbitem != null)
                {
                    FMDB.Context.AIStorytellers.Remove(dbitem);
                    FMDB.Context.SaveChanges();
                }
            }
        }

        Gameworld.Destroy(this);
    }

    public void Pause() { IsPaused = true; CancelPendingWork(); Changed = true; }
    public void Unpause() { IsPaused = false; Changed = true; }

    public override void Save()
    {
        Changed = false;
        Models.AIStoryteller? dbitem = FMDB.Context.AIStorytellers.Find(Id);
        if (dbitem is null)
        {
            return;
        }

        dbitem.Name = Name;
        dbitem.Description = Description;
        dbitem.Model = Model;
        dbitem.TimeModel = TimeModel;
        dbitem.AttentionClassifierModel = AttentionClassifierModel;
        dbitem.AttentionAgentPrompt = AttentionAgentPrompt;
        dbitem.SystemPrompt = SystemPrompt;
        dbitem.TimeSystemPrompt = TimeSystemPrompt;
        dbitem.SurveillanceStrategyDefinition = SurveillanceStrategy.SaveDefinition();
        dbitem.ReasoningEffort = SerializeReasoningEffort(ReasoningEffort);
        dbitem.TimeReasoningEffort = SerializeReasoningEffort(TimeReasoningEffort);
        dbitem.AttentionClassifierReasoningEffort = SerializeReasoningEffort(AttentionClassifierReasoningEffort);
        dbitem.HeartbeatStatus10mProgId = HeartbeatStatus10mProg?.Id;
        dbitem.HeartbeatStatus1hProgId = HeartbeatStatus1hProg?.Id;
        dbitem.HeartbeatStatus30mProgId = HeartbeatStatus30mProg?.Id;
        dbitem.HeartbeatStatus5mProgId = HeartbeatStatus5mProg?.Id;
        dbitem.SubscribeToHourHeartbeat = SubscribeToHourHeartbeat;
        dbitem.SubscribeTo30mHeartbeat = SubscribeTo30mHeartbeat;
        dbitem.SubscribeTo5mHeartbeat = SubscribeTo5mHeartbeat;
        dbitem.SubscribeTo10mHeartbeat = SubscribeTo10mHeartbeat;
        dbitem.SubscribeToRoomEvents = SubscribeToRoomEvents;
        dbitem.SubscribeToSpeechEvents = SubscribeToSpeechEvents;
        dbitem.SubscribeToCrimeEvents = SubscribeToCrimeEvents;
        dbitem.SubscribeToStateEvents = SubscribeToStateEvents;
        dbitem.IsPaused = IsPaused;
        dbitem.CustomToolCallsDefinition = BuildCustomToolRoot().ToString();
    }
}

public static class ReasoningExtensions
{
    public static string Describe(this ResponseReasoningEffortLevel level)
    {
        if (level == ResponseReasoningEffortLevel.Minimal)
        {
            return "Minimal";
        }
        if (level == ResponseReasoningEffortLevel.Low)
        {
            return "Low";
        }
        if (level == ResponseReasoningEffortLevel.Medium)
        {
            return "Medium";
        }
        if (level == ResponseReasoningEffortLevel.High)
        {
            return "High";
        }
        return level.ToString();
    }
}

