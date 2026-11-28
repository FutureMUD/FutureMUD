#nullable enable
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MudSharp.NPC.AI;

/// <summary>A stateless Responses tool conversation. The engine owns the available functions and the turn ticket.</summary>
internal sealed class NpcEmbodiedProtocol
{
	internal const int RoundLimit = 6;
	internal const int ResultLimit = 2400;
	private readonly JsonArray _history = [];
	private readonly HashSet<string> _loaded = [];
	private readonly HashSet<string> _consumed = [];
	private readonly Dictionary<string, JsonObject> _offered = [];
	private string _ticket = "";
	private string _level = "legacy";
	public int Rounds { get; private set; }
	public bool CanContinue => Rounds < RoundLimit;

	internal static string Group(string tool) => tool switch
	{
		"search_tracks" or "inspect" or "watch" or "stop_watching" => "senses",
		"hide" or "unhide" or "sneak" or "stop_sneaking" => "stealth",
		"move" or "position" => "movement",
		"open" or "get" or "put" or "give" or "drop" => "objects",
		"warn" or "engage" or "hunt" or "abandon_hunt" or "truce" or "stand_down" or "combat_status" or "list_strategies" or "set_strategy" or "switch_target" => "combat",
		"eat" or "drink" or "graze" or "forage" or "remember_source" => "sustenance",
		"emote" or "speak" => "communication",
		"curriculum" or "lesson" or "study" => "knowledge",
		"court_docket" or "court_summon" or "court_case" or "court_advance" or "court_rule" or "court_sentence" => "court",
		"advocate_case" or "advocate_argue" => "advocacy",
		"callback" => "integrations",
		"recall_memory" or "remember_impression" => "memory",
		_ => "agency"
	};

	private static string Description(string tool) => tool switch
	{
		"inspect" => "Examine an offered target or inventory through your senses.",
		"move" => "Start ordinary movement along a visible, permitted exit.",
		"position" => "Adopt an offered posture. Target the current room to settle in place, or a loose room item to position yourself beside it.",
		"watch" => "Keep watch through a visible adjacent exit. Remain here and notice activity you can perceive through it.",
		"stop_watching" => "Stop watching adjacent exits.",
		"hide" => "Start finding a hiding place. Check your hiding state later. Witnesses may still see you.",
		"unhide" => "Leave concealment and reveal yourself.",
		"sneak" => "Begin moving stealthily on subsequent moves. You stay where you are for now.",
		"stop_sneaking" => "Resume ordinary movement on subsequent moves.",
		"search_tracks" => "Spend one search interval reading nearby tracks with your available senses. On a later wake consult last_search for evidence before following a visible exit.",
		"warn" => "Give the selected visitor one visible warning to back away. Supply a short third-person gesture, e.g. 'bares its teeth'. They have time to comply.",
		"engage" => "Start normal combat with the warned visitor who still disregards the warning_boundary after time to comply. Choose their current character handle marked can_engage.",
		"hunt" => "Start a native animal pursuit of a currently perceived eligible non-player prey. The engine applies prey, combat, territory and movement rules. Choose a target marked can_hunt.",
		"abandon_hunt" => "Give up this controller-directed pursuit. In combat the native animal tactic will try to disengage under ordinary rules.",
		"truce" => "Seek to end this combat. Accept an opponent's truce, leave if unopposed, or offer a truce under the usual combat rules.",
		"combat_status" => "Review your current fight, range, stamina, strategy and local visible combatants.",
		"list_strategies" => "Review your current fighting strategy and the melee stances you can adopt now.",
		"set_strategy" => "Adopt an available melee stance for this fight. Your saved combat settings still apply.",
		"switch_target" => "Turn to a different visible opponent already fighting you. Use a current switch_targets handle.",
		"stand_down" => "Ease back and end this fight. You saw your opponent put the protected item down, it is still here, and you can now break off.",
		"open" => "Try to open the selected object under normal game rules.",
		"give" => "Hand one whole held item to the selected visible recipient. Use the target and destination handles from the same inventory_transfers entry.",
		"put" => "Place one whole held item in a reachable container. Use the target and destination handles from the same inventory_transfers entry.",
		"drop" => "Set one whole held item down here. Use its target handle from inventory_transfers.",
		"court_docket" => "Consult the docket of your authorised courtroom. Use current case handles from the court observation.",
		"advocate_case" => "Read one charge in your assigned hearing: the filing, counsel's actual public words so far, and the statutory penalty.",
		"advocate_argue" => "Present your own public, in-character argument on this charge in up to 600 characters. The court records your words and checks your advocacy skill once. Use a currently offered charge.",
		"court_summon" => "Call a docketed defendant to a new manual hearing. Custody, bail and courtroom rules apply.",
		"court_case" => "Read this charge's public evidence, identification and the two counsels' arguments. A charge is an allegation.",
		"court_advance" => "Conduct the next procedural step for this hearing. The hearing's waiting field explains a pending argument or an open floor. Closing remarks are optional.",
		"court_rule" => "At Verdict, announce and record your finding on one charge. The court hears the reasons you supply. Give one or two complete sentences weighing the evidence and advocacy in character.",
		"court_sentence" => "Sentence this previously decided guilty charge within its law's native punishment strategy. Severity varies within that law.",
		"get" => "Try to pick up the selected reachable item.",
		"remember_source" => "Remember this visibly available source of food or water at this place, even if you do not use it now.",
		"graze" => "Eat one bite of an offered local grazing yield directly.",
		"forage" => "Begin a native search for food in an offered local yield category. It takes time and may fail. Check last_forage and the actual food on a later wake.",
		"eat" => "Take one ordinary bite from the selected food or edible remains. Choose a target marked eat.",
		"drink" => "Take one ordinary drink from the selected open vessel. Choose a target marked drink.",
		"emote" => "Supply a brief third-person verb phrase describing a visible gesture, e.g. 'lifts its head'. The game prefixes your appearance; omit the subject.",
		"speak" => "Say one line aloud. When kind and sources are requested, use social and an empty sources array for personal recollections. Cite offered document passages for grounded lore.",
		"curriculum" => "Search your granted curriculum for passages matching a short query.",
		"lesson" => "Offer the subject to the pupil named on the selected lesson target. The pupil chooses whether to accept.",
		"study" => "Accept or decline the specific lesson currently offered to you by a visible teacher.",
		"callback" => "Apply the builder-bound item assessment to an offered item.",
		"wait" => "Finish this turn. Defer your next scheduled wake by the requested seconds; zero uses your usual schedule.",
		"discover" => "Load the currently applicable tools in one permitted group.",
		"remember_impression" => "Save or revise your personal impression of this recognised visitor, citing one offered memory reference. You may express a judgement in up to 100 characters.",
		"recall_memory" => "Search your own recollections about this person or topic once this turn. Use a short specific topic.",
		"reappraise" => "Ask appraisal to reconsider your mood in light of a concrete new observation. Explain what changed.",
		"appraise" => "Assess the event against your immediate intention. Choose a route and mood change. Use a review route when new evidence calls the plan into question; give the observation in reason.",
		"escalate" => "Send a short, specific reason this situation needs more thought.",
		"plan" => "Revise your intentions. next_step is the single immediate plan, goal the character's short-term plan, medium_goal the character's long-term plan. An empty field keeps its value; [clear] completes or drops that field only.",
		"review_plan" => "Ask reasoning to review the longer plan. State the concrete change or obstacle. You retain your current intentions until revised.",
		_ => throw new ArgumentOutOfRangeException(nameof(tool))
	};

	private static JsonObject Field(string type) => new() { ["type"] = type };
	private static JsonObject Choice(IEnumerable<string> values) => new()
	{
		["type"] = "string", ["enum"] = new JsonArray(values.Distinct().Select(x => (JsonNode?)JsonValue.Create(x)).ToArray())
	};

	private JsonObject Schema(string name, string[] groups, bool personal, bool general, string level, IEnumerable<string>? targets = null)
	{
		var fields = new JsonObject { ["ticket"] = Choice([_ticket]) };
		if (name == "appraise")
		{
			fields["route"] = Choice(_appraisalRoutes);
			fields["mood"] = Choice(_moodsWithKeep);
			fields["delta"] = Field("integer");
			if (_appraisalHasVisitor) fields["focus"] = Choice(["visitor", "surroundings or self"]);
			fields["reason"] = Field("string");
		}
		else if (name == "remember_impression")
		{
			fields["reference"] = Field("string");
			fields["impression"] = Field("string");
		}
		else if (name == "recall_memory") fields["query"] = Field("string");
		else if (name is "escalate" or "reappraise" or "review_plan") fields["reason"] = Field("string");
		else if (name == "plan")
		{
			if (level != "routine" || !_reasoningEnabled) fields["goal"] = Field("string");
			fields["next_step"] = Field("string");
			if (level == "reasoning")
			{
				fields["instruction"] = Field("string");
				fields["medium_goal"] = Field("string");
				fields["interpretation"] = Field("string");
			}
		}
		else if (name == "discover") fields["group"] = Choice(groups);
		else
		{
			if (level == "legacy" || level == "reasoning")
			{
				fields["goal"] = Field("string");
				fields["next_step"] = Field("string");
			}
			switch (name)
			{
				case "speak":
					fields["text"] = Field("string");
					if (level != "routine")
					{
						fields["kind"] = Choice(["lore","social","clarification","uncertain"]);
						fields["sources"] = new JsonObject { ["type"] = "array", ["items"] = Field("string") };
						var stores = new List<string> { "none" };
						if (personal) stores.Add("character");
						if (general) stores.Add("general");
						fields["memory"] = Choice(stores);
						fields["sentence"] = Field("integer");
					}
					break;
				case "emote": fields["text"] = Field("string"); break;
				case "warn":
				case "advocate_argue":
					fields["target"] = Field("string");
					fields["text"] = Field("string");
					break;
				case "put": case "give":
					fields["target"] = Field("string");
					fields["destination"] = Field("string");
					break;
				case "position":
					fields["posture"] = Choice(["stand", "sit", "lie", "lounge"]);
					fields["target"] = Field("string");
					break;
				case "hide": case "unhide": case "sneak": case "stop_sneaking": case "search_tracks": case "abandon_hunt":
				case "stop_watching": case "truce": case "stand_down": case "combat_status": case "list_strategies": break;
				case "court_docket": break;
				case "court_rule":
					fields["target"] = Field("string");
					fields["finding"] = Choice(["guilty", "acquit"]);
					fields["reason"] = Field("string");
					break;
				case "court_sentence":
					fields["target"] = Field("string");
					fields["severity"] = Choice(["lenient", "standard", "severe"]);
					break;
				case "set_strategy": fields["strategy"] = Choice(NpcEmbodiedTools.StanceKeys); break;
				case "wait":
					if (level != "routine")
					{
						fields["seconds"] = Field("integer");
						fields["completed"] = Field("boolean");
					}
					break;
				case "curriculum": fields["query"] = Field("string"); break;
				case "study":
					fields["target"] = Field("string");
					fields["decision"] = Choice(["accept", "decline"]);
					break;
				default: fields["target"] = Field("string"); break;
			}
		}
		if (targets is not null) fields["target"] = Choice(targets);
		_offered.Add(name, fields);
		return new JsonObject
		{
			["type"] = "function", ["name"] = name, ["description"] = level == "routine" && name == "wait"
				? "End this turn quietly and keep your usual schedule." : level == "routine" && name == "plan"
				? "Change next_step (immediate intention) or, when offered, goal (short-term intention). Empty keeps; [clear] completes only that horizon. You may act on this wake after revising." : Description(name), ["strict"] = true,
			["parameters"] = new JsonObject { ["type"] = "object", ["properties"] = fields.DeepClone(),
				["additionalProperties"] = false, ["required"] = new JsonArray(fields.Select(p => (JsonNode?)JsonValue.Create(p.Key)).ToArray()) }
		};
	}

	public BinaryData Prepare(string model, string effort, int maxOutput, string instructions, string observation,
		IReadOnlyCollection<string> available, bool personal, bool general, string level = "legacy",
		IReadOnlyCollection<string>? moods = null, bool routineEnabled = true, bool reasoningEnabled = true, bool appraisalHasVisitor = false,
		Func<string, IEnumerable<string>?>? targetChoices = null, bool routinePlanEdited = false)
	{
		if (!CanContinue) throw new InvalidOperationException("Tool round limit");
		if (level is not ("legacy" or "appraisal" or "routine" or "reasoning"))
			throw new ArgumentOutOfRangeException(nameof(level));
		_level = level;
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
		var groups = available.Select(Group).Where(x => x != "agency").Distinct().Order().ToArray();
		var tools = new JsonArray();
		var enabledTools = level == "appraisal" ? new[] { "appraise" } :
			level == "routine" ? available.Where(x => x == "reappraise" || NpcEmbodiedTools.IsRoutineTool(x))
				.Concat(reasoningEnabled ? new[] { "escalate", "review_plan" } : Array.Empty<string>())
				.Concat(routinePlanEdited ? Array.Empty<string>() : new[] { "plan" }).Distinct(StringComparer.Ordinal).ToArray() :
			available.Distinct(StringComparer.Ordinal).ToArray();
		if (level == "reasoning") enabledTools = enabledTools.Append("plan").Distinct(StringComparer.Ordinal).ToArray();
		foreach (var name in enabledTools.Order(StringComparer.Ordinal))
		{
			if (level == "routine" || name is "appraise" or "escalate" or "plan" ||
			    enabledTools.Length <= 3 || name is "wait" or "speak" || _loaded.Contains(Group(name)))
				tools.Add(Schema(name, groups, personal, general, level, targetChoices?.Invoke(name)));
		}
		var remaining = level is "appraisal" or "routine" ? Array.Empty<string>() :
			groups.Where(g => available.Any(n => Group(n) == g && !_offered.ContainsKey(n))).ToArray();
		if (remaining.Length > 0) tools.Add(Schema("discover", remaining, personal, general, level));
		_history.Add(new JsonObject { ["role"] = "user", ["content"] = observation });
		var body = new JsonObject
		{
			["model"] = model, ["store"] = false, ["instructions"] = instructions, ["input"] = _history.DeepClone(),
			["tools"] = tools, ["tool_choice"] = "required", ["parallel_tool_calls"] = false,
			["include"] = new JsonArray("reasoning.encrypted_content"), ["max_output_tokens"] = maxOutput
		};
		if (!effort.Equals("default", StringComparison.OrdinalIgnoreCase))
			body["reasoning"] = new JsonObject { ["effort"] = effort.ToLowerInvariant() };
		return BinaryData.FromString(body.ToJsonString());
	}

	private bool _appraisalHasVisitor;
	private bool _reasoningEnabled;
	private string[] _moodsWithKeep = ["keep"];
	private readonly List<string> _appraisalRoutes = [];

	internal sealed record Call(string Id, string Name, JsonElement Args)
	{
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
		if (raw is null || raw.Length > 4096) return null;
		using var parsed = JsonDocument.Parse(raw);
		var args = parsed.RootElement;
		if (args.ValueKind != JsonValueKind.Object || args.EnumerateObject().Count() != fields.Count) return null;
		foreach (var (key, schema) in fields)
		{
			if (!args.TryGetProperty(key, out var value)) return null;
			var valid = (string?)schema!["type"] switch
			{
				"string" => value.ValueKind == JsonValueKind.String && value.GetString() is { Length: <= 1200 } s &&
				            !s.Any(char.IsControl) && (schema["enum"] is not JsonArray choices || choices.Any(x => (string?)x == s)),
				"integer" => value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out _),
				"boolean" => value.ValueKind is JsonValueKind.True or JsonValueKind.False,
				"array" => value.ValueKind == JsonValueKind.Array && value.GetArrayLength() <= 6 &&
				           value.EnumerateArray().All(x => x.ValueKind == JsonValueKind.String && x.GetString()!.Length <= 80),
				_ => false
			};
			if (!valid) return null;
		}
		if (name == "appraise" && args.GetProperty("delta").GetInt32() is < -1 or > 1) return null;
		if (args.GetProperty("ticket").GetString() != ticket || !_consumed.Add(id)) return null;
		if (name == "recall_memory" && (args.GetProperty("query").GetString()!.Trim().Length is 0 or > 120)) return null;
		if (name == "plan")
		{
			if (args.GetProperty("next_step").GetString()!.Length > 240 ||
			    args.TryGetProperty("goal", out var goal) && goal.GetString()!.Length > 240 ||
			    args.TryGetProperty("medium_goal", out var medium) && medium.GetString()!.Length > 240 ||
			    args.TryGetProperty("interpretation", out var interpretation) && interpretation.GetString()!.Length > 500) return null;
		}
		if ((_level is "legacy" or "reasoning") && name is not ("discover" or "plan" or "recall_memory" or "remember_impression") &&
		    (args.GetProperty("goal").GetString()!.Length > 240 ||
		                           args.GetProperty("next_step").GetString()!.Length > 240)) return null;
		foreach (var entry in items.EnumerateArray()) _history.Add(JsonNode.Parse(entry.GetRawText()));
		return new Call(id, name, args.Clone());
	}

	public void Complete(Call call, string outcome)
	{
		if (call.Name == "discover") _loaded.Add(call.Args.GetProperty("group").GetString()!);
		_history.Add(new JsonObject { ["type"] = "function_call_output", ["call_id"] = call.Id,
			["output"] = outcome.Length <= ResultLimit ? outcome : outcome[..ResultLimit] });
	}
}
