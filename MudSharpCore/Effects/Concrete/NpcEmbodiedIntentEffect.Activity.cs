#nullable enable
using System.Globalization;
using MudSharp.NPC.AI;

namespace MudSharp.Effects.Concrete;

/// <summary>Evidence about the most recent controller-owned native activity. No executable state survives a reload.</summary>
internal sealed record NpcActivity(string Tool, string State, string Outcome, DateTime StartedUtc)
{
	internal string? Objective { get; init; }
	internal XElement Save() => new("Activity", Objective is null ? null : new XAttribute("objective", Objective), new XAttribute("tool", Tool), new XAttribute("state", State),
		new XAttribute("started", StartedUtc.ToString("O", CultureInfo.InvariantCulture)), Outcome);

	internal static NpcActivity? Load(XElement? data)
	{
		if (data is null || (string?)data.Attribute("tool") is not { } tool ||
		    NpcCapabilityRegistry.Find(tool)?.Native is null || data.Value.Length > 1000 ||
		    !DateTime.TryParseExact((string?)data.Attribute("started"), "O", CultureInfo.InvariantCulture,
			    DateTimeStyles.RoundtripKind, out var time) || time.Kind != DateTimeKind.Utc) return null;
		NpcActivity? result = (string?)data.Attribute("state") switch
		{
			"running" => new(tool, "unconfirmed", "Started before reload. Observe the world before deciding whether to try again.", time),
			"completed" or "interrupted" or "unconfirmed" => new(tool, data.Attribute("state")!.Value, data.Value, time),
			_ => null
		};
		return result is not null && (string?)data.Attribute("objective") is { } id && NpcPortfolio.ValidId(id, 'o')
			? result with { Objective = id } : result;
	}
}

public sealed partial class NpcEmbodiedIntentEffect
{
	internal NpcActivity? Activity { get; private set; }
	private CharacterAction? _activeAction;

	// A delayed answer can arrive after the NPC has spoken. Keep the observation
	// with the saved effect, without replacing an outstanding mutation receipt.
	internal void DeferredOutcome(string outcome)
	{
		if (LastOutcome.StartsWith("Unconfirmed ", StringComparison.Ordinal) || LastOutcome == outcome) return;
		LastOutcome = Bound(outcome, 1000, nameof(outcome));
		Version++;
		RefreshSavedEffect();
	}

	internal void BeginActivity(string tool, DateTime now, CharacterAction? action = null)
	{
		_activeAction = action;
		Activity = new NpcActivity(tool, "running", "", now) { Objective = Work?.Id };
		// The normal synchronous tool receipt persists this together with the start outcome.
		Changed = true;
	}

	internal void EndActivity(CharacterAction action, string outcome, bool interrupted = false)
	{
		if (!ReferenceEquals(action, _activeAction) || Activity is not { State: "running" } activity) return;
		_activeAction = null;
		Activity = activity with { State = interrupted ? "interrupted" : "completed", Outcome = outcome };
		RecordExperience(DateTime.UtcNow, activity.Tool, Activity.State, outcome, activity.Objective);
		Version++;
		RefreshSavedEffect();
	}

	internal void ReconcileActivity()
	{
		if (_activeAction is { } action && Owner is ICharacter npc && !npc.Effects.Contains(action))
			EndActivity(action, "The activity ended without a confirmed result.", true);
	}

	internal CharacterAction? StoppableActivity => _activeAction is { CanBeStoppedByPlayer: true } action &&
		Owner is ICharacter npc && ReferenceEquals(action.Owner, npc) && npc.Effects.Contains(action) ? action : null;
}
