#nullable enable

using MudSharp.Body.CommunicationStrategies;
using MudSharp.RPG.Influences;

namespace MudSharp.Magic.Powers;

/// <summary>Each action keeps the words and elapsed offsets it started with.</summary>
internal sealed record MinistryEchoes(string? Start, string? End, string? Cancel,
	IReadOnlyList<KeyValuePair<int, string>> Steps)
{
	internal static bool Emit(ICharacter actor, IPerceivable target, string? text) =>
		text is not null && HumanoidCommunicationStrategy.NarrateAction(actor, target, text);
}

public sealed partial class MinistryPower
{
	private string? _startEcho;
	private string? _endEcho;
	private string? _cancelEcho;
	private readonly SortedDictionary<int, string> _steps = new();

	internal MinistryEchoes SnapshotEchoes(int durationSeconds) =>
		new(_startEcho, _endEcho, _cancelEcho, _steps.TakeWhile(x => x.Key < durationSeconds).ToArray());

	private void LoadEchoes(XElement xml)
	{
		static string? Read(XElement? element)
		{
			if (element is null) return null;
			if (Emote.CheckActionTemplate(element.Value, 2) is { } error) throw new FormatException(error);
			return element.Value;
		}

		_startEcho = Read(xml.Element("StartEcho"));
		_endEcho = Read(xml.Element("EndEcho"));
		_cancelEcho = Read(xml.Element("CancelEcho"));
		foreach (var step in xml.Elements("StepEcho"))
		{
			var seconds = (int?)step.Attribute("seconds") ?? 0;
			if (seconds <= 0 || !_steps.TryAdd(seconds, Read(step)!))
				throw new FormatException("Each ministry step needs its own positive elapsed second.");
		}
	}

	private void SaveEchoes(XElement xml)
	{
		xml.SetElementValue("StartEcho", _startEcho);
		foreach (var (seconds, text) in _steps)
			xml.Add(new XElement("StepEcho", new XAttribute("seconds", seconds), text));
		xml.SetElementValue("EndEcho", _endEcho);
		xml.SetElementValue("CancelEcho", _cancelEcho);
	}

	private void ShowEchoes(ICharacter actor, StringBuilder sb)
	{
		void Echo(string label, string? text)
		{
			var value = text?.ColourCommand() ?? "Default".ColourValue();
			sb.AppendLine($"{label}: {value}".Wrap(actor.InnerLineFormatLength, "  "));
		}

		sb.AppendLine();
		sb.AppendLine("Ritual echoes ($0 is the officiant, $1 the target):");
		Echo("Start", _startEcho);
		var duration = BoundRite?.DurationSeconds ?? 0;
		foreach (var (seconds, text) in _steps)
		{
			var inactive = seconds >= duration ? " (outside the rite)".ColourError() : string.Empty;
			Echo($"After {TimeSpan.FromSeconds(seconds).Describe(actor)}{inactive}", text);
		}
		Echo("End", _endEcho);
		Echo("Cancel", _cancelEcho);
	}

	private bool BuildingCommandEcho(ICharacter actor, string setting, StringStack command)
	{
		var seconds = 0;
		if (setting == "stepecho" && (!int.TryParse(command.PopSpeech(), out seconds) || seconds <= 0))
		{
			actor.OutputHandler.Send("Specify the elapsed time in whole seconds after the start of the rite.");
			return false;
		}

		// Preserve quotation marks, including a prayer consisting entirely of speech.
		var text = command.RemainingArgument.Trim();
		var clear = text.EqualTo("none");
		if (seconds > 0 && !clear && (BoundRite is not { } rite || !InfluenceService.IsMinistry(rite) ||
		                              seconds >= rite.DurationSeconds))
		{
			actor.OutputHandler.Send("Choose a time before the end of a timed ministry.");
			return false;
		}

		if (!clear && Emote.CheckActionTemplate(text, 2) is { } error)
		{
			actor.OutputHandler.Send(error);
			return false;
		}

		switch (setting)
		{
			case "startecho": _startEcho = clear ? null : text; break;
			case "endecho": _endEcho = clear ? null : text; break;
			case "cancelecho": _cancelEcho = clear ? null : text; break;
			case "stepecho":
				if (!clear) _steps[seconds] = text;
				else if (!_steps.Remove(seconds))
				{
					actor.OutputHandler.Send("There is no step at that time.");
					return false;
				}
				break;
		}

		Changed = true;
		actor.OutputHandler.Send(clear
			? "You clear that ritual echo."
			: $"You set the ritual echo.\n\n{text.ColourCommand().Wrap(actor.InnerLineFormatLength, "\t")}");
		return true;
	}
}
