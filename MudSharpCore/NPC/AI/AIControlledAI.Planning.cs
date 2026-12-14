#nullable enable
using System.Globalization;

namespace MudSharp.NPC.AI;

internal sealed record NpcDuty(string Key, int Priority, string Description, Guid Revision)
{
	internal bool Valid => Key.Length is > 0 and <= 24 &&
		Key.All(x => char.IsAsciiLetterOrDigit(x) || x is '-' or '_') && Priority is >= 1 and <= 9 &&
		Description.Length is > 0 and <= 240 && !Description.Any(char.IsControl) && Revision != Guid.Empty;
}

public sealed partial class AIControlledAI
{
	private const int DutyLimit = 6;
	private readonly Dictionary<string, NpcDuty> _duties = new(StringComparer.Ordinal);
	public bool PlanningEnabled { get; private set; }
	internal bool UsesPlanning => PlanningEnabled && ThinkingEnabled && EmbodiedEnabled;
	internal IEnumerable<NpcDuty> Duties => _duties.Values.OrderByDescending(x => x.Priority).ThenBy(x => x.Key, StringComparer.Ordinal);
	internal NpcDuty? Duty(string key) => _duties.GetValueOrDefault(key);

	private XElement SavePlanning() => new("Planning", new XAttribute("enabled", PlanningEnabled),
		Duties.Select(d => new XElement("Duty", new XAttribute("key", d.Key), new XAttribute("priority", d.Priority),
			new XAttribute("revision", d.Revision), d.Description)));

	private void LoadPlanning(XElement? data)
	{
		_duties.Clear();
		PlanningEnabled = bool.TryParse((string?)data?.Attribute("enabled"), out var enabled) && enabled;
		foreach (var item in data?.Elements("Duty").Take(DutyLimit) ?? [])
		{
			if (!int.TryParse((string?)item.Attribute("priority"), out var priority) ||
			    !Guid.TryParse((string?)item.Attribute("revision"), out var revision)) continue;
			var duty = new NpcDuty((string?)item.Attribute("key") ?? "", priority, item.Value.Trim(), revision);
			if (duty.Valid) _duties.TryAdd(duty.Key, duty);
		}
	}

	private bool SetDuty(ICharacter actor, StringStack command)
	{
		var action = command.PopForSwitch();
		if (action == "list" && command.IsFinished)
		{
			var sb = new StringBuilder();
			ShowPlanning(sb, actor);
			actor.OutputHandler.Send(sb.ToString());
			return true;
		}
		var key = command.PopSpeech().ToLowerInvariant();
		if (action == "remove" && command.IsFinished)
		{
			if (!_duties.Remove(key)) return Error(actor, "No such standing responsibility.");
			return ChangedSetting(actor, $"Duty {key}", "removed".ColourValue());
		}
		if (action != "set" || !int.TryParse(command.PopSpeech(), NumberStyles.None,
			    CultureInfo.InvariantCulture, out var priority))
			return Error(actor, "Use duty list, duty set <key> <priority 1-9> <responsibility>, or duty remove <key>.");
		var duty = new NpcDuty(key, priority, command.SafeRemainingArgument.Trim(), Guid.NewGuid());
		if (!duty.Valid) return Error(actor, "Use a 1-24 character key (letters, digits, - or _), priority 1-9 and 1-240 characters on one line.");
		if (_duties.Count >= DutyLimit && !_duties.ContainsKey(key))
			return Error(actor, "A definition supports up to six standing responsibilities.");
		_duties[key] = duty;
		return ChangedSetting(actor, $"Standing responsibility {key}", duty.Description.ColourValue());
	}

	private void ShowPlanning(StringBuilder sb, ICharacter actor)
	{
		sb.AppendLine($"Working plans: {PlanningEnabled.ToColouredString()}");
		if (PlanningEnabled && !UsesPlanning) sb.AppendLine("Requires embodied behaviour and tiered thinking.".ColourError());
		foreach (var d in Duties)
			sb.AppendLine($"  {d.Key.ColourName()} ({d.Priority.ToString("N0", actor).ColourValue()}) {d.Description.ColourValue()}");
	}
}
