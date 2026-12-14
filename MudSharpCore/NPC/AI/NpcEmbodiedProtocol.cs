#nullable enable
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MudSharp.NPC.AI;

/// <summary>A stateless Responses tool conversation. The engine owns the available functions and the turn ticket.</summary>
internal sealed class NpcEmbodiedProtocol(int earlierSubmissions = 0)
{
	internal const int RoundLimit = 6;
	internal const int ResultLimit = 2400;
	// This payload goes directly to the JSON API, never into HTML. Avoid encoding every
	// nested observation quote as six bytes against the conservative request ceiling.
	private static readonly JsonSerializerOptions WireOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
	private readonly JsonArray _history = [];
	private JsonObject? _lastObservation;
	private readonly HashSet<string> _loaded = [];
	private string? _lastGroup;
	private readonly HashSet<string> _consumed = [];
	private readonly Dictionary<string, JsonObject> _offered = [];
	private string _ticket = "";
	private string _level = "legacy";
	private bool _explicitPlans;
	private bool _introductions;
	private bool _timedPromises;
	private NpcExchangeMemory? _exchanges;
	private IReadOnlyList<string> _discussion = [];
	private IReadOnlyList<string> _otherBusiness = [];
	private IEnumerable<string> _beliefSources = [];
	public int Rounds { get; private set; }
	internal bool CompactFinalChoice { get; private set; }
	internal bool ReplyOnly => CompactFinalChoice && _offered.Keys.All(x => x is "speak" or "wait");
	public bool CanContinue => !CompactFinalChoice && earlierSubmissions + Rounds < RoundLimit;

	internal static string Group(string tool) => NpcCapabilityRegistry.Get(tool).Group;

	private JsonObject Schema(NpcCapability tool, string[] groups, bool personal, bool general, string level,
		IEnumerable<string>? targets = null, bool promise = false, bool reviewPromise = false,
		IReadOnlyCollection<string>? arguments = null)
	{
		var schema = new NpcToolSchema(level, personal, general, _reasoningEnabled, _appraisalHasVisitor,
			_appraisalRoutes, _moodsWithKeep, groups, targets) { Arguments = arguments };
		schema.Choice("ticket", [_ticket]);
		if (!_explicitPlans && tool.CarriesIntent && level is "legacy" or "reasoning")
		{
			schema.Field("goal");
			schema.Field("next_step");
		}
		tool.Parameters(schema);
		if (tool.Handler == NpcToolHandler.Belief) schema.Choice("basis", _beliefSources.Prepend("reflection"));
		if (_explicitPlans && tool.Handler == NpcToolHandler.Wait) schema.Fields.Remove("completed");
		var introduction = _introductions && promise && (tool.Handler == NpcToolHandler.Speak ||
			tool.Handler == NpcToolHandler.Native && tool.Effect == NpcToolEffect.World);
		if (introduction) schema.Field("introduced_as");
		if (promise && tool.Handler == NpcToolHandler.Speak)
		{
			schema.Choice("promise_action", reviewPromise ? ["release", "keep", "replace"] : ["none", "make"]);
			schema.Field("commitment");
			schema.Field("reconsider");
			schema.Field("minutes", "integer");
			if (_timedPromises) schema.Field("review_minutes", "integer");
			if (_discussion.Count != 0)
				schema.Choice("discussion", _discussion.SelectMany(id => new[]
				{
					(_otherBusiness.Contains(id) ? "share:" : "discuss:") + id, "deliver:" + id
				}).Prepend("none"));
		}
		var exchangeHelp = _exchanges?.AddFields(schema, tool) ?? "";
		var fields = schema.Fields;
		_offered.Add(tool.Name, fields);
		return new JsonObject
		{
			["type"] = "function", ["name"] = tool.Name, ["strict"] = true,
			["description"] = (level == "routine" ? tool.RoutineDescription ?? tool.Description : tool.Description) + exchangeHelp +
				(introduction ? " In introduced_as remember the name the speaker just gave for themselves, quoted verbatim, even if already familiar. Otherwise empty." : "") +
				(promise && tool.Handler == NpcToolHandler.Speak
					? (reviewPromise
						? " Review the promise to the current speaker. Choose release if fulfilled, cancelled or its end condition has happened, keep if still due, replace only for a new undertaking."
						: " Choose make only if promising this speaker something, otherwise none.") +
					  " For a new promise give commitment (<=140), reconsider condition (<=100) and minutes (1-120). Otherwise use empty strings and 0." +
					  (_timedPromises ? " For an optional one-time reminder choose review_minutes from 1 to less than minutes. Otherwise 0." : "") +
					  (_otherBusiness.Count > 0 ? " Choose share:id only to bring this speaker into the same work previously discussed with someone else. Choose none for separate business." : "") +
					  (_discussion.Count == 0 ? "" : " Use discuss:id for work with this person, deliver:id when this reply provides the promised result. Otherwise none. Delivery requests review, leaving completion to you.")
					: ""),
			["parameters"] = new JsonObject { ["type"] = "object", ["properties"] = fields.DeepClone(),
				["additionalProperties"] = false, ["required"] = new JsonArray(fields.Select(p => (JsonNode?)JsonValue.Create(p.Key)).ToArray()) }
		};
	}

	public BinaryData Prepare(string model, string effort, int maxOutput, string instructions, string observation,
		IReadOnlyCollection<string> available, bool personal, bool general, string level = "legacy",
		IReadOnlyCollection<string>? moods = null, bool routineEnabled = true, bool reasoningEnabled = true, bool appraisalHasVisitor = false,
		Func<string, IEnumerable<string>?>? targetChoices = null, bool routinePlanEdited = false,
		bool workingPlan = false, bool progressReport = false, bool situation = false, bool promise = false, bool reviewPromise = false,
		IReadOnlyList<string>? objectives = null, bool introductions = false, IReadOnlyList<string>? otherBusiness = null,
		IEnumerable<string>? beliefSources = null, NpcExchangeMemory? exchanges = null,
		int replyBudgetBytes = int.MaxValue, Func<string, IEnumerable<string>?>? argumentChoices = null, bool timedPromises = false)
	{
		if (!CanContinue) throw new InvalidOperationException("Tool round limit");
		if (level is not ("legacy" or "appraisal" or "routine" or "reasoning"))
			throw new ArgumentOutOfRangeException(nameof(level));
		_level = level;
		_explicitPlans = workingPlan && level == "reasoning";
		_timedPromises = timedPromises;
		_introductions = introductions && level is "routine" or "reasoning";
		_discussion = _explicitPlans && promise ? objectives ?? [] : [];
		_otherBusiness = otherBusiness ?? [];
		_exchanges = level == "reasoning" ? exchanges : null;
		_beliefSources = beliefSources ?? [];
		_reasoningEnabled = reasoningEnabled;
		_appraisalHasVisitor = appraisalHasVisitor;
		_moodsWithKeep = new[] { "keep" }.Concat(moods ?? []).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
		_appraisalRoutes.Clear();
		_appraisalRoutes.Add("drop");
		if (routineEnabled) _appraisalRoutes.AddRange(["routine", "review_routine"]);
		if (reasoningEnabled) _appraisalRoutes.AddRange(["reasoning", "review_reasoning"]);
		Rounds++;
		_ticket = Guid.NewGuid().ToString("N");
		_offered.Clear();
		var tools = new JsonArray();
		var enabled = available.Select(NpcCapabilityRegistry.Find)
			.OfType<NpcCapability>()
			.Where(x => x.Supports(level) && (x.Configurable || x.Handler == NpcToolHandler.Reappraise))
			.ToHashSet();
		if (situation && level is "routine" or "reasoning") enabled.Add(NpcCapabilityRegistry.Get("situation"));
		if (workingPlan && level == "reasoning")
		{
			enabled.Add(NpcCapabilityRegistry.Get("working_plan"));
			if (objectives is { Count: > 0 }) enabled.Add(NpcCapabilityRegistry.Get("objective"));
		}
		if (progressReport && level == "routine" && reasoningEnabled) enabled.Add(NpcCapabilityRegistry.Get("report_progress"));
		if (level == "appraisal") enabled.Add(NpcCapabilityRegistry.Get("appraise"));
		if (level == "routine" && reasoningEnabled)
		{
			enabled.Add(NpcCapabilityRegistry.Get("escalate"));
			enabled.Add(NpcCapabilityRegistry.Get("review_plan"));
		}
		if (level == "reasoning" || level == "routine" && !routinePlanEdited)
			enabled.Add(NpcCapabilityRegistry.Get("plan"));

		var deferred = new HashSet<string>(StringComparer.Ordinal);
		foreach (var tool in enabled.OrderBy(x => x.Name, StringComparer.Ordinal))
		{
			if (level != "routine" && !tool.Immediate && enabled.Count > 3 && !_loaded.Contains(tool.Group))
			{
				deferred.Add(tool.Group);
				continue;
			}
			IEnumerable<string>? choices = tool.Handler switch
			{
				NpcToolHandler.WorkingPlan => objectives is { Count: >= NpcPortfolio.Capacity }
					? objectives : (objectives ?? []).Prepend("new"),
				NpcToolHandler.Objective => objectives,
				_ => targetChoices?.Invoke(tool.Name)
			};
			if (tool.Handler == NpcToolHandler.Belief && choices?.Any() != true) continue;
			if (tool.Handler == NpcToolHandler.Relationship && (!_explicitPlans || choices?.Any() != true)) continue;
			string[]? arguments = null;
			if (tool.Native?.Arguments is not null && argumentChoices is not null)
			{
				arguments = argumentChoices(tool.Name)?.ToArray();
				if (arguments is not { Length: > 0 }) continue;
			}
			tools.Add(Schema(tool, [], personal, general, level, choices,
				promise && level is ("routine" or "reasoning"), reviewPromise, arguments));
		}
		if (!CanContinue && level is "reasoning" or "routine")
			instructions += "\nLast choice this turn. Choose an available response, action or pause. You will have no further call to use new information.";
		if (CanContinue && deferred.Count > 0)
			tools.Add(Schema(NpcCapabilityRegistry.Get("discover"), deferred.Order().ToArray(), personal, general, level));
		// Only the newest scene has valid handles. Retain the initial conversation (supplied
		// once), reasoning items and every call/result pair in their original order.
		if (_lastObservation is not null)
		{
			var previous = (string)_lastObservation["content"]!;
			if (previous.StartsWith('{') && JsonNode.Parse(previous) is JsonObject scene && scene.ContainsKey("scene"))
			{
				_lastObservation["content"] = scene["conversation"] is { } conversation
					? new JsonObject { ["conversation"] = conversation.DeepClone() }.ToJsonString(WireOptions)
					: "Earlier scene superseded.";
			}
		}
		_lastObservation = new JsonObject { ["role"] = "user", ["content"] = observation };
		_history.Add(_lastObservation);
		var body = new JsonObject
		{
			["model"] = model, ["store"] = false, ["instructions"] = instructions, ["input"] = _history.DeepClone(),
			["tools"] = tools, ["tool_choice"] = "required", ["parallel_tool_calls"] = false,
			["include"] = new JsonArray("reasoning.encrypted_content"), ["max_output_tokens"] = maxOutput
		};
		if (!effort.Equals("default", StringComparison.OrdinalIgnoreCase))
			body["reasoning"] = new JsonObject { ["effort"] = effort.ToLowerInvariant() };
		var request = BinaryData.FromString(body.ToJsonString(WireOptions));
		if (request.ToMemory().Length <= replyBudgetBytes || Rounds < 2 || !_offered.ContainsKey("wait")) return request;
		return FitFinalChoice(body, tools, instructions, replyBudgetBytes) ?? request;
	}

	// Retain all observations, earlier calls, reasoning items and results. Narrow
	// schemas only, never widen the current ticket or spend another call loading tools.
	private BinaryData? FitFinalChoice(JsonObject body, JsonArray tools, string instructions, int budget)
	{
		var actions = new List<(JsonNode Schema, NpcCapability Tool, int Bytes)>();
		for (var i = tools.Count - 1; i >= 0; i--)
		{
			var schema = tools[i]!;
			var name = (string)schema["name"]!;
			if (name is "speak" or "wait") continue;
			tools.RemoveAt(i);
			var tool = NpcCapabilityRegistry.Get(name);
			if (tool is { Native: not null, Effect: NpcToolEffect.World })
				actions.Add((schema, tool, JsonSerializer.SerializeToUtf8Bytes(schema, WireOptions).Length + 1));
		}
		if (actions.Count == 0 && _exchanges is null) return null;
		body["instructions"] = instructions + "\nLast choice within budget. Act, reply or wait using the tools shown. Loading tools alone did not perform an action.";
		var remaining = budget - JsonSerializer.SerializeToUtf8Bytes(body, WireOptions).Length;
		if (remaining < 0) return null;

		// Preserve the character's most recent focus first. Within that group
		// fit as many complete schemas as possible, including the comma per tool.
		foreach (var action in actions.OrderByDescending(x => x.Tool.Group == _lastGroup)
			         .ThenBy(x => x.Bytes).ThenBy(x => x.Tool.Name, StringComparer.Ordinal))
		{
			if (action.Bytes > remaining) continue;
			tools.Add(action.Schema);
			remaining -= action.Bytes;
		}

		var compact = BinaryData.FromString(body.ToJsonString(WireOptions));
		if (compact.ToMemory().Length > budget) return null;
		var kept = tools.Select(t => (string)t!["name"]!).ToHashSet(StringComparer.Ordinal);
		foreach (var key in _offered.Keys.Where(x => !kept.Contains(x)).ToArray()) _offered.Remove(key);
		CompactFinalChoice = true;
		return compact;
	}

	private bool _appraisalHasVisitor;
	private bool _reasoningEnabled;
	private string[] _moodsWithKeep = ["keep"];
	private readonly List<string> _appraisalRoutes = [];

	internal sealed record Call(string Id, string Name, JsonElement Args)
	{
		internal NpcCapability Capability => NpcCapabilityRegistry.Get(Name);
		internal NpcToolHandler Handler => Capability.Handler;

		internal string? ProgressReport
		{
			get
			{
				if (Handler != NpcToolHandler.Progress) return null;
				var reason = Args.GetProperty("reason").GetString()!.Trim();
				return reason.Length is 0 or > 200 ? null : $"{Args.GetProperty("status").GetString()}: {reason}";
			}
		}

		public string BriefReason
		{
			get
			{
				var reason = Args.GetProperty("reason").GetString()!;
				if (reason.Length <= 240) return reason;
				return reason[..(char.IsHighSurrogate(reason[239]) ? 239 : 240)];
			}
		}
	}

	private static bool ValidFields(JsonElement args, JsonObject fields)
	{
		if (args.ValueKind != JsonValueKind.Object || args.EnumerateObject().Count() != fields.Count) return false;
		foreach (var (key, schema) in fields)
		{
			if (!args.TryGetProperty(key, out var value)) return false;
			var valid = (string?)schema!["type"] switch
			{
				"string" => value.ValueKind == JsonValueKind.String && value.GetString() is { Length: <= 1200 } s &&
				            !s.Any(char.IsControl) && (schema["enum"] is not JsonArray choices || choices.Any(x => (string?)x == s)),
				"integer" => value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out _),
				"boolean" => value.ValueKind is JsonValueKind.True or JsonValueKind.False,
				"array" => value.ValueKind == JsonValueKind.Array && value.GetArrayLength() <= 6 &&
				           value.EnumerateArray().All(x => schema["items"]?["properties"] is JsonObject child
					           ? ValidFields(x, child)
					           : x.ValueKind == JsonValueKind.String && x.GetString()!.Length <= (key == "considerations" ? 1200 : 80)),
				_ => false
			};
			if (!valid) return false;
		}
		return true;
	}

	public Call? Consume(JsonElement response)
	{
		if (_ticket.Length == 0) return null;
		var ticket = _ticket;
		_ticket = ""; // A response, including a rejected one, can be consumed only once.
		if (!response.TryGetProperty("status", out var status) || status.GetString() != "completed" ||
		    !response.TryGetProperty("output", out var items) || items.ValueKind != JsonValueKind.Array) return null;
		JsonElement? item = null;
		foreach (var entry in items.EnumerateArray())
		{
			var type = entry.GetProperty("type").GetString();
			if (type == "reasoning") continue;
			if (type != "function_call" || item.HasValue) return null;
			item = entry;
		}
		if (item is not { } function) return null;
		var id = function.GetProperty("call_id").GetString();
		var name = function.GetProperty("name").GetString();
		if (string.IsNullOrEmpty(id) || id.Length > 160 || name is null || !_offered.TryGetValue(name, out var fields) ||
		    (function.TryGetProperty("status", out var fs) && fs.GetString() != "completed")) return null;
		var raw = function.GetProperty("arguments").GetString();
		if (raw is null || raw.Length > (NpcCapabilityRegistry.Get(name).Handler == NpcToolHandler.WorkingPlan ? 16384 : 4096)) return null;
		using var parsed = JsonDocument.Parse(raw);
		var args = parsed.RootElement;
		if (!ValidFields(args, fields)) return null;
		var capability = NpcCapabilityRegistry.Get(name);
		if (capability.Handler == NpcToolHandler.Appraise && args.GetProperty("delta").GetInt32() is < -1 or > 1) return null;
		if (args.GetProperty("ticket").GetString() != ticket || !_consumed.Add(id)) return null;
		if (capability.Handler == NpcToolHandler.Recall && (args.GetProperty("query").GetString()!.Trim().Length is 0 or > 120)) return null;
		if (capability.Handler == NpcToolHandler.Plan)
		{
			if (args.GetProperty("next_step").GetString()!.Length > 240 ||
			    args.TryGetProperty("goal", out var goal) && goal.GetString()!.Length > 240 ||
			    args.TryGetProperty("medium_goal", out var medium) && medium.GetString()!.Length > 240 ||
			    args.TryGetProperty("interpretation", out var interpretation) && interpretation.GetString()!.Length > 500) return null;
		}
		if (!_explicitPlans && (_level is "legacy" or "reasoning") && capability.CarriesIntent &&
		    (args.GetProperty("goal").GetString()!.Length > 240 ||
		                           args.GetProperty("next_step").GetString()!.Length > 240)) return null;
		foreach (var entry in items.EnumerateArray()) _history.Add(JsonNode.Parse(entry.GetRawText()));
		return new Call(id, name, args.Clone());
	}

	public void Complete(Call call, string outcome)
	{
		if (call.Handler == NpcToolHandler.Discover)
		{
			_lastGroup = call.Args.GetProperty("group").GetString()!;
			_loaded.Add(_lastGroup);
		}
		else if (call.Handler == NpcToolHandler.Native) _lastGroup = call.Capability.Group;
		_history.Add(new JsonObject { ["type"] = "function_call_output", ["call_id"] = call.Id,
			["output"] = outcome.Length <= ResultLimit ? outcome : outcome[..ResultLimit] });
	}
}
