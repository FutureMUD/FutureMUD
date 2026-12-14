#nullable enable
using System.Globalization;
using MudSharp.NPC.AI;

namespace MudSharp.Effects.Concrete;

/// <summary>Short receipts from native operations. No dialogue, target handles or executable instructions.</summary>
internal sealed record NpcExperience(DateTime At, string Tool, string Status, string Result)
{
	internal string? Objective { get; init; }
	internal long? Participant { get; init; }
	internal XElement Save() => new("Event",
		Objective is null ? null : new XAttribute("objective", Objective),
		Participant.HasValue ? new XAttribute("participant", Participant.Value) : null, new XAttribute("at", At.ToString("O", CultureInfo.InvariantCulture)),
		new XAttribute("tool", Tool), new XAttribute("status", Status), Result);

	internal static NpcExperience? Load(XElement element)
	{
		var tool = (string?)element.Attribute("tool");
		var status = (string?)element.Attribute("status");
		if (tool is null || tool != "receive" && tool != "speak" && NpcCapabilityRegistry.Find(tool)?.Native is null ||
		    status is not ("succeeded" or "refused" or "started" or "completed" or "interrupted" or "spoken_only" or "unconfirmed") ||
		    element.Value.Length > 200 || !DateTime.TryParseExact((string?)element.Attribute("at"), "O",
			    CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var at) || at.Kind != DateTimeKind.Utc)
			return null;
		var id = (string?)element.Attribute("objective");
		return new(at, tool, status, element.Value)
		{
			Objective = id is not null && NpcPortfolio.ValidId(id, 'o') ? id : null,
			Participant = long.TryParse((string?)element.Attribute("participant"), out var person) && person > 0 ? person : null
		};
	}
}

public sealed partial class NpcEmbodiedIntentEffect
{
	private const int ExperienceLimit = 6;
	private readonly Queue<NpcExperience> _experience = new();
	private readonly Dictionary<string, NpcExperience> _objectiveEvidence = [];

	internal IEnumerable<NpcExperience> ObjectiveEvidence => _objectiveEvidence.Values
		.Where(x => x.Objective is not null && Portfolio.Find(x.Objective) is not null).OrderBy(x => x.At);
	internal long ExperienceRevision { get; private set; }

	internal IEnumerable<NpcExperience> RecentExperience(DateTime now, TimeSpan freshness) =>
		_experience.Where(x => x.At <= now && now - x.At <= freshness);

	internal void RecordExperience(DateTime now, string tool, string status, string result,
		string? objective = null, long? participant = null)
	{
		var text = result.RawText().Replace('\r', ' ').Replace('\n', ' ').Trim();
		if (text.Length > 200) text = text[..(char.IsHighSurrogate(text[199]) ? 199 : 200)];
		var item = new NpcExperience(now, tool, status, text)
		{
			Objective = objective is not null && NpcPortfolio.ValidId(objective, 'o') ? objective : null,
			Participant = participant is > 0 ? participant : null
		};
		if (item.Objective is { } id && Portfolio.Find(id) is not null && status != "spoken_only")
		{
			foreach (var old in _objectiveEvidence.Keys.Where(k => Portfolio.Find(k) is null).ToArray())
				_objectiveEvidence.Remove(old);
			_objectiveEvidence[id] = item;
		}
		_experience.Enqueue(item);
		while (_experience.Count > ExperienceLimit) _experience.Dequeue();
		ExperienceRevision++;
		Changed = true;
	}

	private void LoadObjectiveEvidence(XElement? data)
	{
		if (data is null) return;
		foreach (var e in data.Elements("Event").Take(NpcPortfolio.Capacity))
		{
			if (NpcExperience.Load(e) is not { Objective: { } id } item || Portfolio.Find(id) is null) continue;
			_objectiveEvidence[id] = item.Status == "started"
				? item with { Status = "unconfirmed", Result = "Started before reload. Check the current result." }
				: item;
		}
	}

	private void LoadExperience(XElement? data)
	{
		if (data is null) return;
		foreach (var element in data.Elements("Event").TakeLast(ExperienceLimit))
			if (NpcExperience.Load(element) is { } item) _experience.Enqueue(item);
	}
}
