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
			var timeFormat = view == "trace" ? "HH:mm:ss.fff" : "HH:mm:ss";
			foreach (var e in entries)
			{
				var turn = e.Turn == 0 ? "" : $" T{e.Turn}";
				sb.AppendLine($"{e.Utc.ToString(timeFormat, voyeur)} UTC{turn}  {e.Label.ColourName()}  {e.Text}");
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
		if (ai.PlanningEnabled || intent?.Portfolio.Plans.Length > 0 || intent?.Activity is not null)
		{
			Line("Working plans", ai.UsesPlanning ? "Enabled" : "Suspended");
			foreach (var duty in ai.Duties)
				Line($"Duty {duty.Key} ({duty.Priority.ToString("N0", voyeur)})", duty.Description);
			foreach (var work in intent?.Portfolio.Plans ?? [])
			{
				Line($"Objective {work.Id}", $"{work.State}, priority {work.Priority.ToString("N0", voyeur)}");
				foreach (var link in work.Links)
					Line($"  {link.Relation}", link.Source + (link.Change.Length > 0 ? $" ({link.Change})" : ""));
				Line("Selected duty", work.Duty);
				Line("Objective", work.Objective);
				foreach (var note in work.Considerations) Line("Consideration", note);
				foreach (var step in work.Steps)
				{
					Line($"Step ({step.State})", step.Task);
					if (step.DoneWhen.Length > 0) Line("  Done when", step.DoneWhen);
					if (step.Observation.Length > 0) Line("  Previous observation", step.Observation);
				}
				Line("Routine brief", work.Delegation);
				Line("Return when", work.ReturnWhen);
				if (work.ReviewUtc is { } due)
					Line(due <= intent!.LastReviewUtc ? "Review time already processed (UTC)" : "Review time (UTC)",
						due.ToString("g", voyeur));
				Line("Progress report", work.Report);
				Line("Reported delivery", work.Delivered.ToColouredString());
				if (work.ReviewReason(ai, runtime.Now) is { } reason && reason != work.Report) Line("Review needed", reason);
			}
			if (intent is not null)
			{
				foreach (var change in intent.Portfolio.Changes)
					Line($"{change.At.ToString("T", voyeur)} UTC {change.Kind} {change.Source}", change.Event);
				foreach (var item in intent.Situations(runtime.Now))
					Line($"{(item.Kind == "promise" ? "Promise" : $"{item.Kind} {item.Topic}")} {item.Id} (#{item.Subject.ToString("N0", voyeur)}, {item.Confidence})",
						$"{item.Summary} Reconsider: {item.Reconsider} Expires {item.Expires.ToString("g", voyeur)} UTC");
				foreach (var item in intent.ObjectiveEvidence)
					Line($"Last action during {item.Objective} ({item.Tool}, {item.Status})", item.Result);
				foreach (var item in intent.RecentExperience(runtime.Now, ai.SessionTimeout))
					Line($"{item.At.ToString("T", voyeur)} UTC {item.Tool} ({item.Status})", item.Result);
			}
			if (intent?.Activity is { } activity)
			{
				Line("Native activity", $"{activity.Tool} ({activity.State}), started {activity.StartedUtc.ToString("g", voyeur)} UTC");
				Line("Activity outcome", activity.Outcome);
			}
		}
		if (ai.ThinkingEnabled)
		{
			Line("Long-term plan", npc.LongTermPlan);
			Line("Short-term plan", npc.ShortTermPlan);
		}
		if (intent is null) return sb.AppendLine("This body has no saved embodied intent yet.").ToString();
		if (!ai.ThinkingEnabled) Line("Goal", intent.Agenda);
		Line("Immediate plan", intent.NextStep);
		if (JourneyFor(npc) is { } trip)
			Line("Shared travel", $"{trip.Tool} ({trip.Status}) with {trip.Partner.HowSeen(voyeur)}");
		Line("Last plan writer", intent.LastPlanWriter);
		if (ai.ThinkingEnabled && intent.ReconsiderPlan(true, runtime.Now, ai.SessionTimeout) is { } immediate)
			Line("Reconsider immediate", immediate);
		if (ai.ThinkingEnabled && intent.ReconsiderPlan(false, runtime.Now, ai.SessionTimeout) is { } upcoming)
			Line("Reconsider short-term", upcoming);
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
		sb.Append(runtime.WakeSummary(voyeur, ai, intent));
		return sb.ToString();
	}

	// This is an opportunity on a heartbeat, not a timer or a promise of a provider call.
	private string WakeSummary(ICharacter voyeur, AIControlledAI ai, NpcEmbodiedIntentEffect intent)
	{
		var now = Now;
		var sb = new StringBuilder();
		string Utc(DateTime at) => $"{at.ToString("g", voyeur)} UTC";
		if (ai.WakeInterval <= TimeSpan.Zero) sb.AppendLine("Periodic wake: Off");
		else if (ai.WakeBlock("periodic", Policy) is { } periodic)
			sb.AppendLine($"Periodic wake: {periodic.ColourError()}");
		else
			sb.AppendLine($"Periodic wake: Every {ai.WakeInterval.Describe(voyeur).ColourValue()}, " +
			              PeriodicOpportunity(now, intent.EarliestWakeUtc, Utc).ColourValue());
		if (!ai.ReviewWakes)
			return sb.AppendLine("Scheduled reviews: Off. A reminder needs another event to be seen.").ToString();
		if (ai.WakeBlock("review", Policy) is { } block)
			return sb.AppendLine($"Scheduled reviews: {block.ColourError()}").ToString();

		sb.AppendLine($"Scheduled reviews: {ai.Thinking.Route("review").ColourName()} (one opportunity per reminder)");
		if (intent.LastReviewUtc != DateTime.MinValue)
			sb.AppendLine($"Reminders processed through: {Utc(intent.LastReviewUtc).ColourValue()}");
		var pending = intent.Reviews(now).OrderBy(x => x.Due).ToArray();
		if (pending.Length == 0) sb.AppendLine("Pending reminders: None");
		foreach (var review in pending)
		{
			var next = review.Due > intent.ReviewQuietUntil ? review.Due : intent.ReviewQuietUntil;
			var timing = next >= review.Expires ? "Waiting past expiry".ColourError() :
				next <= now ? "Due on next eligible minute tick".ColourValue() :
				$"Eligible from {Utc(next)}".ColourValue();
			sb.AppendLine($"  {review.Kind} {review.Id}: {timing}, expires {Utc(review.Expires).ColourValue()}");
		}
		return sb.ToString();
	}

	internal static string PeriodicOpportunity(DateTime now, DateTime after, Func<DateTime, string> format) =>
		after <= now ? "next eligible minute tick" : $"eligible from {format(after)}";

}
