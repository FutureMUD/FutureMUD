#nullable enable
using System.Runtime.CompilerServices;
using MudSharp.Effects.Concrete;

namespace MudSharp.NPC.AI;

/// <summary>Short-lived diagnostic history for one loaded NPC body and controller.</summary>
internal sealed class NpcAgentJournal(long definition)
{
	internal sealed record Entry(DateTime Utc, long Turn, string Label, string Text);
	private readonly Queue<Entry> _events = [];
	private readonly Queue<Entry> _messages = [];
	private readonly Queue<Entry> _recall = [];
	public IEnumerable<Entry> Recall => _recall;
	public void RecordRecall(DateTime now, long turn, string detail)
	{
		if (_recall.Count >= 8) _recall.Dequeue();
		_recall.Enqueue(new(now, turn, "Recall", detail));
	}

	public long Definition { get; } = definition;
	public IEnumerable<Entry> Events => _events;
	public IEnumerable<Entry> Messages => _messages;

	public void Add(DateTime now, long turn, string label, string detail, bool message = false)
	{
		var rows = message ? _messages : _events;
		var limit = message ? 16 : 48;
		if (rows.Count >= limit) rows.Dequeue();
		var text = detail.RawText();
		if (text.Any(char.IsControl)) text = new string(text.Select(c => char.IsControl(c) ? ' ' : c).ToArray());
		text = text.Trim();
		if (text.Length > 768)
		{
			var length = char.IsHighSurrogate(text[766]) ? 766 : 767;
			text = text[..length] + "…";
		}
		rows.Enqueue(new Entry(now, turn, label, text));
	}
}

internal sealed partial class NpcAgentRuntime
{
	private readonly ConditionalWeakTable<ICharacter, NpcAgentJournal> _journals = new();
	private long _nextTurn;

	private NpcAgentJournal Journal(ICharacter npc, AIControlledAI ai)
	{
		if (_journals.TryGetValue(npc, out var current))
		{
			if (current.Definition == ai.Id) return current;
			_journals.Remove(npc);
		}
		var journal = new NpcAgentJournal(ai.Id);
		_journals.Add(npc, journal);
		return journal;
	}

	private void Trace(Turn turn, string label, string detail) =>
		Journal(turn.Npc, turn.AI).Add(Now, turn.Number, label, detail);

	private void Outcome(Turn turn, string result)
	{
		_last[Id(turn.Npc)] = result;
		Trace(turn, "Result", result);
	}

	public static string Inspect(ICharacter voyeur, ICharacter npc, string view)
	{
		if (Definition(npc) is not { } ai) return "This character requires exactly one AI Controlled definition.".ColourError();
		var runtime = For(npc.Gameworld);
		var sb = new StringBuilder();
		sb.AppendLine($"AI NPC {view.Proper()}: {npc.HowSeen(voyeur)}".GetLineWithTitle(voyeur, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine($"Definition: {ai.Name.ColourName()} (#{ai.Id.ToStringN0Colour(voyeur)})   Body: #{Id(npc).ToStringN0Colour(voyeur)}");
		sb.AppendLine();
		if (view is "messages" or "trace" or "recall")
		{
			var entries = Enumerable.Empty<NpcAgentJournal.Entry>();
			if (runtime._journals.TryGetValue(npc, out var journal) && journal.Definition == ai.Id)
				entries = view switch { "trace" => journal.Events, "recall" => journal.Recall, _ => journal.Messages };
			if (!entries.Any()) sb.AppendLine("No entries recorded for this loaded NPC.");
			foreach (var e in entries)
			{
				var turn = e.Turn == 0 ? "" : $" T{e.Turn}";
				sb.AppendLine($"{e.Utc.ToString("HH:mm:ss", voyeur)} UTC{turn}  {e.Label.ColourName()}  {e.Text}");
			}
			return sb.ToString();
		}

		var intent = NpcEmbodiedIntentEffect.For(npc, ai.Id);
		void Line(string name, string? value) => sb.AppendLine($"{name}: {(string.IsNullOrWhiteSpace(value) ? "None" : value).ColourValue()}");
		if (view == "mood")
		{
			if (!ai.EmbodiedEnabled || !ai.ThinkingEnabled) return sb.AppendLine("Tiered thinking is disabled.").ToString();
			var settings = ai.Thinking;
			var (mood, intensity) = intent?.Mood(settings.Baseline, runtime.Now, settings.Moods) ?? (settings.Baseline, 0);
			Line("Mood", $"{mood} ({intensity.ToString("N0", voyeur)}/3)");
			Line("Description", settings.Moods.GetValueOrDefault(mood));
			Line("Baseline", settings.Baseline);
			if (intensity > 0 && intent is not null)
			{
				Line("Appraised cause", intent.MoodCause);
				Line("Perceived cue", intent.MoodCue);
				Line("Encounter focus", intent.MoodSubject switch { 0 => "Surroundings", -1 => "Unrecognised visitor", _ => $"Recognised subject #{intent.MoodSubject.ToString("N0", voyeur)}" });
				Line("Returns to baseline (UTC)", intent.MoodExpiresUtc?.ToString("g", voyeur));
			}
			Line("Appraisal cue", ai.AttentionCue);
			Line("Standing interpretation", intent?.Interpretation);
			return sb.ToString();
		}

		if (!ai.EmbodiedEnabled) return sb.AppendLine("Embodied behaviour is disabled.").ToString();
		Line("Optional agenda", ai.AgendaBounds);
		if (ai.ThinkingEnabled)
		{
			Line("Long-term plan", npc.LongTermPlan);
			Line("Short-term plan", npc.ShortTermPlan);
		}
		if (intent is null) return sb.AppendLine("This body has no saved embodied intent yet.").ToString();
		if (!ai.ThinkingEnabled) Line("Goal", intent.Agenda);
		Line("Immediate plan", intent.NextStep);
		Line("Last plan writer", intent.LastPlanWriter);
		if (intent.PendingReviewLevel.Length > 0)
			Line("Pending plan review", $"{intent.PendingReviewLevel}: {intent.PendingReviewReason}");
		Line("Standing instruction", intent.Instruction);
		Line("Plan revision", intent.PlanRevision.ToString("N0", voyeur));
		Line("Last plan outcome", intent.PlanOutcome);
		Line("Last tool outcome", intent.LastOutcome);
		if (intent.LastDream.Length > 0) Line("Last sleep review", intent.LastDream);
		if (ai.ResourceMemoryLimit > 0)
		{
			var places = intent.Resources.Recall(ai.AllowedRoomIds, ai.ResourceMemoryLimit, runtime.Now);
			foreach (var place in places)
				Line("Learned " + place.Kind, $"{place.RememberedSource} at {place.Place} (#{place.Room.ToString("N0", voyeur)}), " +
					$"{place.Uses.ToString("N0", voyeur)} successful uses, last seen {place.Seen.ToString("g", voyeur)} UTC" +
					(place.Lasting ? ", lasting recollection" : "") + (place.Missing ? ", absent on recent check" : ""));
		}
		Line("Periodic wake interval", ai.WakeInterval > TimeSpan.Zero ? ai.WakeInterval.Describe(voyeur) : "Off");
		if (intent.EarliestWakeUtc > DateTime.MinValue) Line("Earliest eligible wake (UTC)", intent.EarliestWakeUtc.ToString("g", voyeur));
		return sb.ToString();
	}
}
