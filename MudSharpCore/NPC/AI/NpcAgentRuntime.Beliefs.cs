#nullable enable
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using MudSharp.Effects.Concrete;

namespace MudSharp.NPC.AI;

// Each belief occupies one ordinary character or general memory slot. Only the scoped
// projection below may surface it. The internal key and subject never go on the wire.
internal sealed record NpcBelief(NpcAgentMemoryNote Note, string Scope, string Confidence, string View, string Quote, string Source)
{
	internal static bool IsBelief(NpcAgentMemoryNote note) => note.NoteKey.StartsWith("belief.", StringComparison.Ordinal);

	internal static string Key(string scope, long room, string topic)
	{
		var prefix = scope == "here" ? "here." + room.ToString(CultureInfo.InvariantCulture) : scope;
		var digest = SHA256.HashData(Encoding.UTF8.GetBytes(topic.Trim().ToLowerInvariant()));
		return $"belief.{prefix}.{Convert.ToHexString(digest.AsSpan(0, 16))}";
	}

	internal static bool Valid(string topic, string confidence, string view, string quote) =>
		topic.Length is > 0 and <= 48 && view.Length is > 0 and <= 240 && quote.Length <= 100 &&
		confidence is "tentative" or "likely" or "strong" &&
		!string.IsNullOrWhiteSpace(topic) && !string.IsNullOrWhiteSpace(view) &&
		!topic.Any(char.IsControl) && !view.Any(char.IsControl) && !quote.Any(char.IsControl);

	internal static string? PersonTarget(long? recognised, string? handle, bool speech, long? speaker) =>
		recognised.HasValue && handle is not null && (!speech || recognised == speaker)
			? $"new_person:{handle}" : null;

	internal static IReadOnlyDictionary<string, string> Sources(string speech) =>
		NpcAgentProtocol.HeardSpeech(speech)
			.Select(NpcAgentProtocol.UnwrapSpeech)
			// A gap in language comprehension ("...") can fall in the middle of a sentence.
			.SelectMany(x => Regex.Split(x, @"(?<=[.!?])(?<!\.\.)\s+"))
			.Where(sentence => sentence.Any(char.IsLetterOrDigit))
			.Take(5)
			.Select((sentence, index) => (Handle: $"s{index + 1}", Text: sentence.Length <= 100
				? sentence : sentence[..(char.IsHighSurrogate(sentence[99]) ? 99 : 100)]))
			.ToDictionary(x => x.Handle, x => x.Text);

	internal static NpcBelief? Read(NpcAgentMemoryNote note, long room, long? person)
	{
		if (!IsBelief(note) || note.Text.Split('\n') is not [var confidence, var source, var quote, var view] ||
		    source.Length > 60 || !Valid(note.Title, confidence, view, quote)) return null;
		var scope = note.NoteKey.Split('.')[1];
		if (scope is not ("person" or "here" or "topic") || note.NoteKey != Key(scope, room, note.Title)) return null;
		if (scope == "person"
			? note.Store != NpcAgentMemoryStore.Character || person is null || person != note.SubjectId
			: note.Store != NpcAgentMemoryStore.General || note.SubjectId is not null) return null;
		return new(note, scope, confidence, view, quote, source);
	}

	internal static NpcBelief[] Select(IEnumerable<NpcAgentMemoryNote> notes, long room, long? person,
		string cue, string level)
	{
		var terms = NpcAgentStore.MeaningfulTerms(cue);
		var limit = level switch { "reasoning" => 4, "routine" => 2, _ => 1 };
		return notes.Where(IsBelief).Select(n => Read(n, room, person)).OfType<NpcBelief>()
			.Where(b => level != "appraisal" || b.Confidence == "strong")
			.Select(b => (Belief: b, Match: NpcAgentStore.RelevanceScore(b.Note.Title, b.View, terms)))
			.Where(x => x.Match > 0 || x.Belief.Scope != "topic" || level == "reasoning")
			.OrderByDescending(x => x.Match)
			.ThenByDescending(x => x.Belief.Scope != "topic")
			.ThenByDescending(x => x.Belief.Note.UpdatedOn)
			.ThenBy(x => x.Belief.Note.Id)
			.Take(limit).Select(x => x.Belief).ToArray();
	}

	internal object Describe(string level, string handle, string? person)
	{
		var about = Scope == "person" ? person : Scope;
		if (level == "appraisal") return new { about, belief = View };
		if (level == "routine") return new { about, topic = Note.Title, belief = View, confidence = Confidence };
		return new { handle, about, topic = Note.Title, belief = View, confidence = Confidence,
			basis = Quote.Length == 0 ? "your own judgement" : "words you heard", speaker = Source, quote = Quote };
	}
}

internal sealed partial class NpcAgentRuntime
{
	private static object[]? BeliefView(Turn t, NpcEmbodiedIntentEffect intent)
	{
		t.BeliefTargets.Clear();
		t.BeliefSources = null;
		if (!t.AI.UsesBeliefs || t.Level == "legacy") return null;
		var person = t.MemoryVisitor is { } visitor && t.AI.CharacterMemoryEnabled &&
			visitor.RoomLayer == t.Npc.RoomLayer && NpcAgentSpeech.RecognisedSubjectId(t.Npc, visitor) == t.MemorySubject
			? Short(visitor.HowSeen(t.Npc, colour: false).RawText(), 80) : null;
		var speech = t.Speaker is null ? t.Text : string.Join(" ", NpcAgentProtocol.HeardSpeech(t.Text));
		var cue = $"{speech} {intent.NextStep}";
		if (t.Level != "appraisal") cue += " " + intent.Agenda;
		if (t.Level == "reasoning") cue += $" {intent.MediumGoal} {intent.Work?.Objective}";
		var beliefs = NpcBelief.Select(t.RecallCandidates!, t.Npc.Location.Id, person is null ? null : t.MemorySubject, cue, t.Level);
		var editable = t.Level == "reasoning" && !t.BeliefEdited && t.Submissions + 1 < NpcEmbodiedProtocol.RoundLimit;
		if (editable && t.AI.GeneralMemoryEnabled)
		{
			t.BeliefTargets.Add("new_topic", null);
			t.BeliefTargets.Add("new_here", null);
		}
		if (editable && person is not null &&
		    NpcBelief.PersonTarget(t.MemorySubject, t.Observed?.CharacterHandle(t.MemoryVisitor!), t.Speaker is not null, t.Subject)
			    is { } target)
			t.BeliefTargets.Add(target, null);
		if (editable && t.Speaker is not null) t.BeliefSources = NpcBelief.Sources(t.Text);
		var result = new List<object>();
		foreach (var belief in beliefs)
		{
			var handle = $"b{result.Count + 1}";
			if (editable)
			{
				t.BeliefTargets.Add("revise:" + handle, belief);
				t.BeliefTargets.Add("forget:" + handle, belief);
			}
			result.Add(belief.Describe(t.Level, handle, person));
		}
		if (result.Count > 0)
			t.BeliefDiagnostic = System.Text.Json.JsonSerializer.Serialize(result);
		else t.BeliefDiagnostic = "";
		return result.ToArray();
	}

	private string EditBelief(Turn t, string target, string topic, string confidence, string view, string basis)
	{
		if (t.Level != "reasoning" || !t.AI.UsesBeliefs || t.BeliefEdited ||
		    !t.BeliefTargets.TryGetValue(target, out var prior)) return "Belief unavailable.";
		t.BeliefEdited = true;
		var scope = prior?.Scope ?? target["new_".Length..].Split(':')[0];
		var personal = scope == "person";
		var subject = personal ? t.MemorySubject : null;
		if (personal ? !t.AI.CharacterMemoryEnabled || subject is null || t.MemoryVisitor is not { } visitor ||
		    visitor.RoomLayer != t.Npc.RoomLayer || NpcAgentSpeech.RecognisedSubjectId(t.Npc, visitor) != subject
		    : !t.AI.GeneralMemoryEnabled) return "That memory is unavailable.";
		if (personal && prior is null && target != NpcBelief.PersonTarget(subject,
			    t.Observed?.CharacterHandle(t.MemoryVisitor!), t.Speaker is not null, t.Subject))
			return "That person is no longer in focus.";
		var ai = t.AI;
		var body = Id(t.Npc);
		if (prior is not null && target.StartsWith("forget:", StringComparison.Ordinal))
		{
			if (!NpcAgentStore.ForgetBelief(ai.Id, body, prior.Note)) return "The belief changed. No change made.";
		}
		else
		{
			topic = prior?.Note.Title ?? topic.Trim();
			view = view.Trim();
			var quote = basis == "reflection" ? "" : t.BeliefSources?.GetValueOrDefault(basis);
			if (quote is null || !NpcBelief.Valid(topic, confidence, view, quote))
				return "No change. Choose a current source, topic up to 48 characters and view up to 240.";
			var source = quote.Length == 0 ? "" : personal ? "this person" :
				t.Subject is { } speaker && t.AI.CharacterMemoryEnabled
					? Introduction(t.RecallCandidates!, speaker) ?? "someone"
					: "someone";
			var key = prior?.Note.NoteKey ?? NpcBelief.Key(scope, t.Npc.Location.Id, topic);
			var store = personal ? NpcAgentMemoryStore.Character : NpcAgentMemoryStore.General;
			if (!NpcAgentStore.WriteMemory(ai.Id, body, store, subject, key, topic, $"{confidence}\n{source}\n{quote}\n{view}",
				    _references.Fingerprints(ai), ai.EffectiveMemoryLimits(Policy), Now, prior?.Note,
				    sourcePerson: !personal && quote.Length > 0 && ai.CharacterMemoryEnabled ? t.Subject : null))
				return "No change. That topic already exists, changed, or exceeds memory limits.";
		}
		t.RecallCandidates = null;
		t.ImpressionEvidence.Clear();
		return "Private belief updated. No world action or reply yet.";
	}
}
