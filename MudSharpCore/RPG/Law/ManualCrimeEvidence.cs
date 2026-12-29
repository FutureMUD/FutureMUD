#nullable enable

using System.Text.Json;
using MudSharp.GameItems;

namespace MudSharp.RPG.Law;

/// <summary>The contemporaneous evidence survives even if a seized item later changes or is destroyed.</summary>
internal sealed record ManualCrimeEvidence(long? ItemId, long? PrototypeId, int? Revision, string? ItemName,
	string? Reason, string? GamingIncident = null)
{
	private const string Prefix = "manual-evidence=";

	internal static string? Capture(IGameItem? item, string? reason, string? gamingIncident = null)
	{
		if (item is null && string.IsNullOrWhiteSpace(reason))
		{
			return null;
		}

		var evidence = new ManualCrimeEvidence(item?.Id, item?.Prototype.Id, item?.Prototype.RevisionNumber,
			item?.Name, reason, gamingIncident);
		return Prefix + JsonSerializer.Serialize(evidence);
	}

	private static ManualCrimeEvidence? Read(string? text)
	{
		if (text is null || !text.StartsWith(Prefix, StringComparison.Ordinal))
		{
			return null;
		}

		try
		{
			return JsonSerializer.Deserialize<ManualCrimeEvidence>(text[Prefix.Length..]);
		}
		catch (JsonException)
		{
			return null;
		}

	}

	internal static string? Incident(string? text) => Read(text)?.GamingIncident;

	internal static string? Describe(string text, ICharacter viewer)
	{
		if (Read(text) is not { } evidence)
		{
			return null;
		}

		var lines = new List<string>();
		if (evidence.ItemId is { } id)
		{
			lines.Add($"Evidence at accusation: {evidence.ItemName.ColourName()} #{id.ToString("N0", viewer)}, prototype #{evidence.PrototypeId?.ToString("N0", viewer)}r{evidence.Revision?.ToString("N0", viewer)}");
		}

		if (!string.IsNullOrWhiteSpace(evidence.Reason))
		{
			lines.Add($"Accuser’s statement: {evidence.Reason}");
		}

		return string.Join("\n", lines);
	}
}
