#nullable enable
using System.Text.Json;
using System.Text.Json.Nodes;
using MudSharp.RPG.AIStorytellers;

namespace MudSharp.NPC.AI;

internal sealed record NpcAgentAnswer(string Action, string Kind, string Text, string[] Sources,
	string Memory, int Sentence);

internal static class NpcAgentProtocol
{
	internal static bool SupportsEffort(string model, string effort) =>
		effort.Equals("default", StringComparison.OrdinalIgnoreCase) ||
		(!int.TryParse(effort, out _) && AIStoryteller.TryParseReasoningEffort(effort, out var level) &&
		 AIStoryteller.IsSupportedEffort(model, level));

	private const string AttentionSchema = """{"type":"object","properties":{"decision":{"type":"string","enum":["interested","ignore"]}},"required":["decision"],"additionalProperties":false}""";
	private const string DecisionSchema = """{"type":"object","properties":{"action":{"type":"string","enum":["speak","wait"]},"kind":{"type":"string","enum":["lore","social","clarification","uncertain"]},"text":{"type":"string"},"sources":{"type":"array","items":{"type":"string"}}},"required":["action","kind","text","sources"],"additionalProperties":false}""";

	internal static BinaryData Request(string model, string effort, int maximumOutput, string instructions,
		string context, bool attention, bool characterMemory, bool generalMemory,
		IReadOnlyList<string>? offeredSources = null, bool speak = true, bool wait = true)
	{
		var schema = JsonNode.Parse(attention ? AttentionSchema : DecisionSchema)!.AsObject();
		if (!attention)
		{
			var properties = schema["properties"]!.AsObject();
			properties["sources"]!["description"] = "Use an empty array for personal recollections. Document citations use passage handles offered this turn.";
			var actions = new JsonArray();
			if (speak) actions.Add("speak");
			if (wait) actions.Add("wait");
			properties["action"]!["enum"] = actions;
			if (offeredSources is { Count: > 0 })
			{
				var handles = new JsonArray();
				foreach (var handle in offeredSources) handles.Add(handle);
				properties["sources"]!["items"]!["enum"] = handles;
			}
		}
		if (!attention && (characterMemory || generalMemory))
		{
			var stores = new JsonArray("none");
			if (characterMemory) stores.Add("character");
			if (generalMemory) stores.Add("general");
			var props = schema["properties"]!.AsObject();
			props["memory"] = new JsonObject { ["type"] = "string", ["enum"] = stores };
			props["sentence"] = new JsonObject { ["type"] = "integer", ["description"] = "Zero-based index of the sentence to retain. Use zero when memory is none." };
			schema["required"]!.AsArray().Add("memory");
			schema["required"]!.AsArray().Add("sentence");
		}

		return StructuredRequest(model, effort, maximumOutput, instructions, context, attention ? "npc_attention" : "npc_decision", schema);
	}

	internal static BinaryData StructuredRequest(string model, string effort, int maximumOutput, string instructions,
		string context, string name, JsonObject schema)
	{
		var request = new JsonObject
		{
			["model"] = model, ["store"] = false, ["instructions"] = instructions, ["input"] = context,
			["max_output_tokens"] = maximumOutput,
			["text"] = new JsonObject { ["format"] = new JsonObject
			{
				["type"] = "json_schema", ["name"] = name,
				["strict"] = true, ["schema"] = schema
			} }
		};
		if (!string.IsNullOrWhiteSpace(effort) && !effort.Equals("default", StringComparison.OrdinalIgnoreCase))
			request["reasoning"] = new JsonObject { ["effort"] = effort.ToLowerInvariant() };
		return BinaryData.FromString(request.ToJsonString());
	}

	internal static string? Output(JsonElement response)
	{
		if (!response.TryGetProperty("status", out var status) || status.GetString() != "completed" ||
		    !response.TryGetProperty("output", out var output)) return null;
		string? result = null;
		foreach (var item in output.EnumerateArray())
		{
			var type = item.GetProperty("type").GetString();
			if (type == "reasoning") continue;
			if (type != "message") return null;
			foreach (var content in item.GetProperty("content").EnumerateArray())
			{
				if (content.GetProperty("type").GetString() != "output_text" || result is not null) return null;
				result = content.GetProperty("text").GetString();
			}
		}
		return result;
	}

	internal static bool IsInterested(string json)
	{
		using var doc = JsonDocument.Parse(json);
		var value = doc.RootElement;
		return value.ValueKind == JsonValueKind.Object && value.EnumerateObject().Count() == 1 &&
		       value.TryGetProperty("decision", out var choice) && choice.ValueKind == JsonValueKind.String &&
		       choice.GetString() == "interested";
	}

	/// <summary>Only quoted speech is eligible for character memory. Native narration includes accents and descriptions.</summary>
	internal static IEnumerable<string> HeardSpeech(string source) => source.Split('"')
		.Where((_, index) => index % 2 == 1);

	internal static string UnwrapSpeech(string text) =>
		string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

	internal static string[] MemorySentences(string source, bool personal)
	{
		IEnumerable<string> utterances = personal ? HeardSpeech(source) : [source];
		return utterances.SelectMany(x => System.Text.RegularExpressions.Regex.Split(x, @"(?<=[.!?])\s+"))
			.Select(UnwrapSpeech)
			.Where(x => x.Length > 0)
			.ToArray();
	}

	internal static NpcAgentAnswer? ReadAnswer(string json, bool hasMemory, bool grounded,
		IReadOnlyCollection<string> offered, int maxSayLength, out string rejection)
	{
		using var doc = JsonDocument.Parse(json);
		var value = doc.RootElement;
		rejection = "Invalid decision fields";
		if (value.ValueKind != JsonValueKind.Object || value.EnumerateObject().Count() != (hasMemory ? 6 : 4)) return null;
		string Field(string key) => value.GetProperty(key).GetString() ?? "";
		var action = Field("action");
		var kind = Field("kind");
		var speech = Field("text").Trim();
		var sources = value.GetProperty("sources").EnumerateArray().Select(x => x.GetString() ?? "").ToArray();
		if (action is not ("wait" or "speak") || kind is not ("social" or "uncertain" or "clarification" or "lore")) return null;
		if (sources.Any(x => !offered.Contains(x)) || (grounded && kind == "lore" && sources.Length == 0))
		{
			rejection = "Invalid or missing passage handle";
			return null;
		}
		if (action == "speak" && (speech.Length == 0 || speech.Length > maxSayLength || speech.Any(char.IsControl)))
		{
			rejection = $"Invalid speech format or length ({speech.Length}/{maxSayLength})";
			return null;
		}
		return new NpcAgentAnswer(action, kind, speech, sources, hasMemory ? Field("memory") : "none",
			hasMemory ? value.GetProperty("sentence").GetInt32() : 0);
	}
}
