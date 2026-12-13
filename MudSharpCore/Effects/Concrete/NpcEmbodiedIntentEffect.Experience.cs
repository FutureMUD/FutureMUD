#nullable enable
using System.Globalization;
using MudSharp.NPC.AI;

namespace MudSharp.Effects.Concrete;

/// <summary>Short receipts from native operations. No dialogue, target handles or executable instructions.</summary>
internal sealed record NpcExperience(DateTime At, string Tool, string Status, string Result)
{
	internal XElement Save() => new("Event", new XAttribute("at", At.ToString("O", CultureInfo.InvariantCulture)),
		new XAttribute("tool", Tool), new XAttribute("status", Status), Result);

	internal static NpcExperience? Load(XElement element)
	{
		var tool = (string?)element.Attribute("tool");
		var status = (string?)element.Attribute("status");
		if (tool is null || tool != "receive" && tool != "speak" && NpcCapabilityRegistry.Find(tool)?.Native is null ||
		    status is not ("succeeded" or "refused" or "started" or "completed" or "interrupted" or "spoken_only") ||
		    element.Value.Length > 200 || !DateTime.TryParseExact((string?)element.Attribute("at"), "O",
			    CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var at) || at.Kind != DateTimeKind.Utc)
			return null;
		return new(at, tool, status, element.Value);
	}
}

public sealed partial class NpcEmbodiedIntentEffect
{
	private const int ExperienceLimit = 6;
	private readonly Queue<NpcExperience> _experience = new();
	internal long ExperienceRevision { get; private set; }

	internal IEnumerable<NpcExperience> RecentExperience(DateTime now, TimeSpan freshness) =>
		_experience.Where(x => x.At <= now && now - x.At <= freshness);

	internal void RecordExperience(DateTime now, string tool, string status, string result)
	{
		var text = result.RawText().Replace('\r', ' ').Replace('\n', ' ').Trim();
		if (text.Length > 200) text = text[..(char.IsHighSurrogate(text[199]) ? 199 : 200)];
		_experience.Enqueue(new NpcExperience(now, tool, status, text));
		while (_experience.Count > ExperienceLimit) _experience.Dequeue();
		ExperienceRevision++;
		Changed = true;
	}

	private void LoadExperience(XElement? data)
	{
		if (data is null) return;
		foreach (var element in data.Elements("Event").TakeLast(ExperienceLimit))
			if (NpcExperience.Load(element) is { } item) _experience.Enqueue(item);
	}
}
