#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Xml.Linq;
using MudSharp.Database;

namespace MudSharp.NPC.AI;

/// <summary>One model's authority and hard budget ceiling for a level of NPC thinking.</summary>
public sealed class NpcThinkingLevelProfile
{
	public bool Enabled { get; set; }
	public bool? EnabledOverride { get; set; }
	public string Model { get; set; } = "";
	public string Effort { get; set; } = "default";
	public int Input { get; set; }
	public int Output { get; set; }
	public int Hourly { get; set; }
}

/// <summary>Named, world-wide defaults. A definition can tighten its ceilings or select a smaller model.</summary>
public sealed class NpcThinkingProfile
{
	public string Name { get; set; } = "";
	public Dictionary<string, NpcThinkingLevelProfile> Levels { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

/// <summary>Per-definition routing, mood vocabulary, capability subset and optional level overrides.</summary>
public sealed class AIControlledThinking
{
	internal const int MaximumMoods = 12;
	private readonly Dictionary<string, string> _routes = new(StringComparer.OrdinalIgnoreCase);
	private readonly Dictionary<string, string> _moods = new(StringComparer.OrdinalIgnoreCase);
	private readonly HashSet<string> _routineTools = new(StringComparer.OrdinalIgnoreCase);
	private readonly Dictionary<string, NpcThinkingLevelProfile> _overrides = new(StringComparer.OrdinalIgnoreCase);

	internal AIControlledThinking() { }

	public bool Enabled { get; internal set; }
	public string ProfileName { get; internal set; } = "";
	public string Baseline { get; internal set; } = "";
	public IReadOnlyDictionary<string, string> Moods => _moods;
	public IReadOnlyCollection<string> RoutineTools => _routineTools;

	public string Route(string eventName) => _routes.TryGetValue(eventName, out var level) ? level.ToLowerInvariant() : "off";

	public NpcThinkingLevelProfile Level(string level, NpcAgentWorldPolicy policy, string tier)
	{
		var profile = string.IsNullOrWhiteSpace(ProfileName) ? null : policy.ThinkingProfiles.GetValueOrDefault(ProfileName);
		var worldLevel = profile?.Levels.GetValueOrDefault(level) ?? new NpcThinkingLevelProfile();
		var local = _overrides.GetValueOrDefault(level);
		var tierProfile = tier.Equals("featured", StringComparison.OrdinalIgnoreCase) ? policy.Featured : policy.Standard;
		var defaultModel = tier.Equals("featured", StringComparison.OrdinalIgnoreCase)
			? string.IsNullOrWhiteSpace(policy.FeaturedModel) ? policy.Model : policy.FeaturedModel
			: string.IsNullOrWhiteSpace(policy.StandardModel) ? policy.Model : policy.StandardModel;
		var defaultEffort = tier.Equals("featured", StringComparison.OrdinalIgnoreCase)
			? string.IsNullOrWhiteSpace(policy.FeaturedReasoningEffort) ? policy.ReasoningEffort : policy.FeaturedReasoningEffort
			: string.IsNullOrWhiteSpace(policy.StandardReasoningEffort) ? policy.ReasoningEffort : policy.StandardReasoningEffort;
		return new NpcThinkingLevelProfile
		{
			Enabled = worldLevel.Enabled && local?.EnabledOverride != false,
			Model = string.IsNullOrWhiteSpace(local?.Model) ? string.IsNullOrWhiteSpace(worldLevel.Model) ? defaultModel : worldLevel.Model : local.Model,
			Effort = string.IsNullOrWhiteSpace(local?.Effort) ? string.IsNullOrWhiteSpace(worldLevel.Effort) ? defaultEffort : worldLevel.Effort : local.Effort,
			Input = Ceiling(local?.Input, worldLevel.Input, tierProfile.MaxInputTokens),
			Output = Ceiling(local?.Output, worldLevel.Output, tierProfile.MaxOutputTokens),
			Hourly = Ceiling(local?.Hourly, worldLevel.Hourly, tierProfile.HourlyRequests)
		};
	}

	internal void SetRoute(string eventName, string level) => _routes[eventName] = level;
	internal void SetMood(string key, string description) => _moods[key] = description;
	internal void RemoveMood(string key) => _moods.Remove(key);
	internal void SetRoutineTools(IEnumerable<string> tools)
	{
		_routineTools.Clear();
		_routineTools.UnionWith(tools);
	}

	internal void SetOverride(string level, NpcThinkingLevelProfile value) => _overrides[level] = value;
internal void ClearOverride(string level) => _overrides.Remove(level);

	internal XElement Save() => new("Thinking",
		new XAttribute("enabled", Enabled),
		new XAttribute("profile", ProfileName),
		new XAttribute("baseline", Baseline),
		new XElement("Routes", _routes.Select(x => new XElement("Route", new XAttribute("event", x.Key), new XAttribute("level", x.Value)))),
		new XElement("Moods", _moods.Select(x => new XElement("Mood", new XAttribute("key", x.Key), new XCData(x.Value)))),
		new XElement("RoutineTools", _routineTools.Order(StringComparer.OrdinalIgnoreCase).Select(x => new XElement("Tool", x))),
		new XElement("Overrides", _overrides.Select(x => WriteLevel(x.Key, x.Value))));

	internal void Load(XElement? source)
	{
		if (source is null) return;
		Enabled = bool.TryParse((string?)source.Attribute("enabled"), out var enabled) && enabled;
		ProfileName = (string?)source.Attribute("profile") ?? "";
		Baseline = (string?)source.Attribute("baseline") ?? "";
		_routes.Clear();
		_moods.Clear();
		_routineTools.Clear();
		_overrides.Clear();
		foreach (var entry in source.Element("Routes")?.Elements("Route") ?? [])
		{
			var eventName = (string?)entry.Attribute("event") ?? "";
			var level = (string?)entry.Attribute("level") ?? "";
			if (ValidEvent(eventName) && ValidRoute(level)) _routes[eventName] = level;
		}
		foreach (var entry in source.Element("Moods")?.Elements("Mood") ?? [])
		{
			var key = (string?)entry.Attribute("key") ?? "";
			if (ValidMood(key) && _moods.Count < MaximumMoods && entry.Value.Length <= 240) _moods[key] = entry.Value;
		}
		foreach (var entry in source.Element("RoutineTools")?.Elements("Tool") ?? [])
			if (NpcEmbodiedTools.IsRoutineTool(entry.Value.ToLowerInvariant())) _routineTools.Add(entry.Value.ToLowerInvariant());
		foreach (var entry in source.Element("Overrides")?.Elements("Level") ?? [])
		{
			var key = (string?)entry.Attribute("name") ?? "";
			var profile = ReadLevel(entry);
			if (ValidLevel(key) && profile is not null) _overrides[key] = profile;
		}
		if (_moods.Count == 0) Baseline = "";
		else if (!_moods.ContainsKey(Baseline)) Baseline = _moods.Keys.First();
	}

	internal static readonly IReadOnlyList<string> EventNames = ["ambient", "direct", "followup", "periodic", "pc-entry", "item", "handoff", "watch", "combat", "hunt", "court", "companion", "review", "gesture", "pc-exit"];
	internal static bool ValidEvent(string value) => EventNames.Contains(value);
	internal static bool ValidRoute(string value) => value is "off" or "appraisal" or "routine" or "reasoning";
	internal static bool ValidLevel(string value) => value is "appraisal" or "routine" or "reasoning";
	internal static bool ValidMood(string value) => value.Length is > 0 and <= 32 &&
		!value.Equals("off", StringComparison.OrdinalIgnoreCase) &&
		!value.Equals("none", StringComparison.OrdinalIgnoreCase) &&
		!value.Equals("inherit", StringComparison.OrdinalIgnoreCase) &&
		!value.Equals("keep", StringComparison.OrdinalIgnoreCase) &&
		value.All(x => char.IsAsciiLetterOrDigit(x) || x is '-' or '_');
	internal static int Ceiling(int? local, int profile, int world) => Math.Clamp(
		local.GetValueOrDefault() > 0 ? Math.Min(local!.Value, profile > 0 ? profile : world) : profile > 0 ? profile : world,
		1, Math.Max(1, world));

	private static XElement WriteLevel(string name, NpcThinkingLevelProfile value) => new("Level",
		new XAttribute("name", name), new XAttribute("enabled", value.EnabledOverride.HasValue ? value.EnabledOverride.Value.ToString() : "inherit"), new XAttribute("model", value.Model),
		new XAttribute("effort", value.Effort), new XAttribute("input", value.Input), new XAttribute("output", value.Output),
		new XAttribute("hourly", value.Hourly));

	private static NpcThinkingLevelProfile? ReadLevel(XElement element)
	{
		var enabledText = (string?)element.Attribute("enabled") ?? "inherit";
		bool? enabled = bool.TryParse(enabledText, out var enabledValue) ? enabledValue :
			enabledText.Equals("inherit", StringComparison.OrdinalIgnoreCase) ? null : false;
		return new NpcThinkingLevelProfile
		{
			EnabledOverride = enabled,
			Model = (string?)element.Attribute("model") ?? "",
			Effort = (string?)element.Attribute("effort") ?? "",
			Input = ParsePositiveOrZero((string?)element.Attribute("input")),
			Output = ParsePositiveOrZero((string?)element.Attribute("output")),
			Hourly = ParsePositiveOrZero((string?)element.Attribute("hourly"))
		};
	}

	private static int ParsePositiveOrZero(string? value) =>
		int.TryParse(value, out var result) && result >= 0 ? result : 0;
}

/// <summary>Persists reusable named profiles in an existing static-configuration row.</summary>
public static class NpcThinkingProfileStore
{
	private const string SettingName = "AIControlledThinkingProfiles";
	private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

	public static IReadOnlyList<NpcThinkingProfile> All()
	{
		return Snapshot().Values.OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase).ToArray();
	}

	public static IReadOnlyDictionary<string, NpcThinkingProfile> Snapshot()
	{
		using (new FMDB())
		{
			var json = FMDB.Context.StaticConfigurations.Find(SettingName)?.Definition;
			if (string.IsNullOrWhiteSpace(json)) return new Dictionary<string, NpcThinkingProfile>(StringComparer.OrdinalIgnoreCase);
			try
			{
				var profiles = JsonSerializer.Deserialize<List<NpcThinkingProfile>>(json, Options);
				return Index(profiles ?? []);
			}
			catch (JsonException) { return new Dictionary<string, NpcThinkingProfile>(StringComparer.OrdinalIgnoreCase); }
		}
	}

	public static NpcThinkingProfile? Get(string name) => Snapshot().GetValueOrDefault(name);

	public static bool Save(NpcThinkingProfile profile)
	{
		if (!Valid(profile)) return false;
		using (new FMDB())
		{
			var row = FMDB.Context.StaticConfigurations.Find(SettingName);
			if (row is null)
			{
				row = new MudSharp.Models.StaticConfiguration { SettingName = SettingName, Definition = "[]" };
				FMDB.Context.StaticConfigurations.Add(row);
			}
			List<NpcThinkingProfile> profiles;
			try
			{
				if (string.IsNullOrWhiteSpace(row.Definition)) profiles = [];
				else profiles = JsonSerializer.Deserialize<List<NpcThinkingProfile>>(row.Definition, Options) ?? [];
			}
			catch (JsonException) { return false; }
			if (profiles is null) return false;
			profiles = profiles.Where(x => !x.Name.Equals(profile.Name, StringComparison.OrdinalIgnoreCase)).ToList();
			profiles.Add(profile);
			row.Definition = JsonSerializer.Serialize(profiles);
			FMDB.Context.SaveChanges();
			return true;
		}
	}

	public static bool Delete(string name)
	{
		using (new FMDB())
		{
			var row = FMDB.Context.StaticConfigurations.Find(SettingName);
			if (row is null) return false;
			List<NpcThinkingProfile> profiles;
			try { profiles = string.IsNullOrWhiteSpace(row.Definition) ? [] : JsonSerializer.Deserialize<List<NpcThinkingProfile>>(row.Definition, Options) ?? []; }
			catch (JsonException) { return false; }
			if (profiles.RemoveAll(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) == 0) return false;
			row.Definition = JsonSerializer.Serialize(profiles);
			FMDB.Context.SaveChanges();
			return true;
		}
	}

	private static Dictionary<string, NpcThinkingProfile> Index(IEnumerable<NpcThinkingProfile> profiles)
	{
		var result = new Dictionary<string, NpcThinkingProfile>(StringComparer.OrdinalIgnoreCase);
		foreach (var profile in profiles)
		{
			profile.Levels = new Dictionary<string, NpcThinkingLevelProfile>(profile.Levels ?? new(), StringComparer.OrdinalIgnoreCase);
			if (!string.IsNullOrWhiteSpace(profile.Name)) result[profile.Name] = profile;
		}
		return result;
	}

	private static bool Valid(NpcThinkingProfile profile) =>
		!string.IsNullOrWhiteSpace(profile.Name) && profile.Name.Length <= 80 && profile.Levels is not null &&
		profile.Levels.All(x => AIControlledThinking.ValidLevel(x.Key) && x.Value is not null &&
			x.Value.Input >= 0 && x.Value.Output >= 0 && x.Value.Hourly >= 0 &&
			(x.Value.Model?.Length ?? 0) <= 100 && (x.Value.Effort?.Length ?? 0) <= 16);
}
