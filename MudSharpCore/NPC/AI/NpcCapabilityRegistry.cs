#nullable enable
using System.Collections.Frozen;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MudSharp.NPC.AI;

[Flags]
internal enum NpcToolLevels
{
	Appraisal = 1,
	Routine = 2,
	Reasoning = 4,
	Legacy = 8,
	Full = Reasoning | Legacy,
	Actors = Routine | Full
}

internal enum NpcToolEffect { Read, World, Memory, Control }
internal enum NpcFightAccess { None, Allowed, Review }
internal enum NpcToolHandler { Native, Speak, Wait, Appraise, Plan, Escalate, Reappraise, ReviewPlan, Discover, Recall, Impression, Relationship, Belief, WorkingPlan, Progress, Situation, Objective }

/// <summary>Static policy only. Neither the registry nor its delegates retain a character, target or turn.</summary>
internal sealed record NpcCapability(
	string Name, string Group, string Description, NpcToolLevels Levels, NpcToolEffect Effect,
	NpcToolHandler Handler, Action<NpcToolSchema> Parameters,
	NpcNativeAction? Native = null, bool Configurable = true, bool Immediate = false,
	string? RoutineDescription = null)
{
	internal bool Supports(string level) => (Levels & (level switch
	{
		"appraisal" => NpcToolLevels.Appraisal,
		"routine" => NpcToolLevels.Routine,
		"reasoning" => NpcToolLevels.Reasoning,
		"legacy" => NpcToolLevels.Legacy,
		_ => (NpcToolLevels)0
	})) != 0;

	internal bool CarriesIntent => Handler is NpcToolHandler.Native or NpcToolHandler.Speak or NpcToolHandler.Wait;
}

internal sealed record NpcNativeAction(
	Func<NpcEmbodiedTools, bool> Available,
	Func<NpcEmbodiedTools, NpcActionInput, NpcToolOutcome> Execute,
	Func<NpcEmbodiedTools, IEnumerable<string>>? Targets,
	string? Argument, NpcFightAccess Fight, bool StartsMovement, bool ReportsTerritory,
	Func<string, bool>? Reconciles, bool Directed, bool OncePerTurn = false,
	Func<NpcEmbodiedTools, IEnumerable<string>>? Arguments = null);

internal readonly record struct NpcActionInput(string Target, string Argument, string Reason)
{
	internal static NpcActionInput Read(NpcNativeAction action, JsonElement args) =>
		new(args.TryGetProperty("target", out var target) ? target.GetString()! : "",
			action.Argument is { } key ? args.GetProperty(key).GetString()! : "",
			args.TryGetProperty("reason", out var reason) ? reason.GetString()! : "");
}

/// <summary>One request's schema. Choices come from the current observation and are also checked on receipt.</summary>
internal sealed class NpcToolSchema(string level, bool personal, bool general, bool reasoningEnabled,
	bool hasVisitor, IEnumerable<string> routes, IEnumerable<string> moods, IEnumerable<string> groups,
	IEnumerable<string>? targets)
{
	internal JsonObject Fields { get; } = new();
	internal bool Routine => level == "routine";
	internal IReadOnlyCollection<string>? Arguments { get; init; }
	internal void Field(string key, string type = "string") => Fields.Add(key, new JsonObject { ["type"] = type });
	internal void Choice(string key, IEnumerable<string> values) => Fields.Add(key, new JsonObject
	{
		["type"] = "string", ["enum"] = new JsonArray(values.Distinct().Select(x => (JsonNode?)JsonValue.Create(x)).ToArray())
	});

	internal void Target()
	{
		if (targets is null) Field("target");
		else Choice("target", targets);
	}

	internal void Discovery() => Choice("group", groups);

	internal void Appraisal()
	{
		Choice("route", routes);
		Choice("mood", moods);
		Field("delta", "integer");
		if (hasVisitor) Choice("focus", ["visitor", "surroundings or self"]);
		Field("reason");
	}

	internal void Plan()
	{
		if (!Routine || !reasoningEnabled) Field("goal");
		Field("next_step");
		if (level != "reasoning") return;
		Field("instruction");
		Field("medium_goal");
		Field("interpretation");
	}

	internal void WorkingPlan()
	{
		Choice("operation", ["replace", "clear"]);
		Choice("id", targets ?? ["new"]);
		Choice("state", ["active", "suspended", "pending", "monitoring"]);
		Field("priority", "integer");
		var link = new NpcToolSchema("reasoning", false, false, false, false, [], [], [], null);
		link.Field("source");
		link.Choice("relation", ["motivation", "constraint", "dependency"]);
		Fields.Add("links", new JsonObject
		{
			["type"] = "array", ["items"] = new JsonObject
			{
				["type"] = "object", ["properties"] = link.Fields, ["additionalProperties"] = false,
				["required"] = new JsonArray("source", "relation")
			}
		});
		Field("duty");
		Field("objective");
		Fields.Add("considerations", new JsonObject
		{
			["type"] = "array", ["items"] = new JsonObject { ["type"] = "string" }
		});
		var step = new NpcToolSchema("reasoning", false, false, false, false, [], [], [], null);
		step.Field("task");
		step.Choice("state", ["pending", "current", "blocked", "done"]);
		step.Field("observation");
		step.Field("done_when");
		Fields.Add("steps", new JsonObject
		{
			["type"] = "array", ["items"] = new JsonObject
			{
				["type"] = "object", ["properties"] = step.Fields, ["additionalProperties"] = false,
				["required"] = new JsonArray("task", "state", "observation", "done_when")
			}
		});
		Field("delegation");
		Field("return_when");
		Field("review_minutes", "integer");
	}

	internal void Speech()
	{
		Field("text");
		if (Routine) return;
		Choice("kind", ["lore", "social", "clarification", "uncertain"]);
		Fields.Add("sources", new JsonObject { ["type"] = "array", ["items"] = new JsonObject { ["type"] = "string" } });
		var stores = new List<string> { "none" };
		if (personal) stores.Add("character");
		if (general) stores.Add("general");
		Choice("memory", stores);
		Field("sentence", "integer");
	}
}

internal static class NpcCapabilityRegistry
{
	private static readonly FrozenDictionary<string, NpcCapability> ByName =
		NpcEmbodiedTools.RegisterCapabilities().ToFrozenDictionary(x => x.Name, StringComparer.Ordinal);

	internal static IEnumerable<NpcCapability> All => ByName.Values;
	internal static readonly FrozenSet<string> BuilderNames = All.Where(x => x.Configurable)
		.Select(x => x.Name).ToFrozenSet(StringComparer.OrdinalIgnoreCase);
	internal static NpcCapability? Find(string name) => ByName.GetValueOrDefault(name);
	internal static NpcCapability Get(string name) => ByName[name];
}
