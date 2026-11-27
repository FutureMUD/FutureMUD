#nullable enable
using System.Text.Json;
using MudSharp.Effects.Concrete;

namespace MudSharp.NPC.AI;

internal sealed record NpcRecallMatch(NpcAgentMemoryNote Note, string Basis, string Reason, int Score)
{
	public object Evidence(string? handle) => new
	{
		reference = handle,
		scope = Note.Store == NpcAgentMemoryStore.Character ? "this person" : "general",
		basis = Basis,
		when_utc = DateTime.SpecifyKind(Note.UpdatedOn, DateTimeKind.Utc).ToString("yyyy-MM-dd HH:mm"),
		recollection = Note.Text.Length <= 200 ? Note.Text : Note.Text[..200]
	};
}

internal static class NpcMemorySelection
{
	private static string[] RecallTerms(string text) => NpcAgentStore.MeaningfulTerms(text)
		.Where(x => x is not ("the" or "you" or "she" or "they" or "him" or "her" or "and" or "for" or "are" or "was" or "can" or "may" or "his" or "its"))
		.ToArray();

	internal static bool MayReview(NpcAgentMemoryNote note, bool warnings, bool handoffs) =>
		(!note.NoteKey.StartsWith("handoff.", StringComparison.Ordinal) || handoffs) &&
		(note.NoteKey is not (NpcAgentRuntime.WarningMemoryKey or NpcAgentRuntime.FightMemoryKey) || warnings);

	internal static IReadOnlyList<NpcRecallMatch> Rank(IEnumerable<NpcAgentMemoryNote> notes, string query,
		string plan, bool warnings, bool handoffs, bool querying = false, string visibleItems = "")
	{
		var terms = RecallTerms(query);
		var goals = RecallTerms(plan);
		var objects = RecallTerms(visibleItems);
		var matches = new List<NpcRecallMatch>();
		foreach (var n in notes)
		{
			var transfer = n.NoteKey.StartsWith("handoff.", StringComparison.Ordinal);
			var encounter = n.NoteKey is NpcAgentRuntime.WarningMemoryKey or NpcAgentRuntime.FightMemoryKey;
			if (!MayReview(n, warnings, handoffs)) continue;
			var direct = NpcAgentStore.RelevanceScore(n.Title, n.Text, terms);
			var agenda = NpcAgentStore.RelevanceScore(n.Title, n.Text, goals);
			var visible = NpcAgentStore.RelevanceScore(n.Title, n.Text, objects);
			var recognisedCue = n.Store == NpcAgentMemoryStore.Character && (transfer || encounter || n.Title == "Impression");
			if (direct == 0 && (querying || (agenda == 0 && visible == 0 && !recognisedCue))) continue;
			var basis = transfer ? "witnessed exchange" :
				encounter ? "witnessed encounter" : n.Title switch
				{
					"Speaker" => "what this person said", "Public" => "what you said",
					"Impression" => "your impression", _ => "personal recollection"
				};
			var reason = direct > 0 ? "topic match" : agenda > 0 ? "current plan" : visible > 0 ? "visible item" : "recognised person";
			matches.Add(new(n, basis, reason, direct * 8 + agenda * 2 + visible + (recognisedCue ? 1 : 0)));
		}
		return matches.OrderByDescending(x => x.Score).ThenByDescending(x => x.Note.UpdatedOn)
			.ThenBy(x => x.Note.Id).DistinctBy(x => x.Note.Id).ToArray();
	}
}

internal sealed partial class NpcAgentRuntime
{
	private void PrepareRecall(Turn t, NpcEmbodiedIntentEffect intent)
	{
		if (t.RecallCandidates is not null)
		{
			RankPlanRecall(t, intent);
			return;
		}
		var ai = t.AI;
		var visitor = t.Entrant ?? t.Speaker ?? t.Territory?.Visitor ?? t.WarningReview?.Visitor ?? t.Npc.CombatTarget as ICharacter;
		if (visitor is null && ai.CharacterMemoryEnabled)
		{
			var visitors = t.Npc.Location.LayerCharacters(t.Npc.RoomLayer)
				.Where(x => x.IsPlayerCharacter && t.Npc.CanSee(x)).Take(2).ToArray();
			if (visitors.Length == 1) visitor = visitors[0];
		}
		if (visitor is not null && t.Npc.RoomLayer == visitor.RoomLayer &&
			NpcAgentSpeech.RecognisedSubjectId(t.Npc, visitor) is { } subject)
		{
			t.MemoryVisitor = visitor;
			t.MemorySubject = subject;
		}
		var notes = new List<NpcAgentMemoryNote>();
		if (ai.CharacterMemoryEnabled || ai.GeneralMemoryEnabled)
		{
			var docs = _references.Fingerprints(ai);
			if (ai.CharacterMemoryEnabled && t.MemorySubject.HasValue)
				notes.AddRange(NpcAgentStore.ReadMemory(ai.Id, Id(t.Npc), NpcAgentMemoryStore.Character, t.MemorySubject, docs));
			if (ai.GeneralMemoryEnabled)
				notes.AddRange(NpcAgentStore.ReadMemory(ai.Id, Id(t.Npc), NpcAgentMemoryStore.General, null, docs));
		}
		t.RecallCandidates = notes;
		RankPlanRecall(t, intent);
	}

	private static void RankPlanRecall(Turn t, NpcEmbodiedIntentEffect intent)
	{
		var notes = t.RecallCandidates!;
		var visible = notes.Count == 0 ? "" : string.Join(" ", AppraisalItems(t.Npc)
			.Select(item => Short(item.HowSeen(t.Npc, colour: false).RawText(), 100)));
		var context = t.Level switch
		{
			"reasoning" => $"{intent.NextStep} {intent.Agenda} {intent.MediumGoal}",
			"routine" => $"{intent.NextStep} {intent.Agenda}",
			_ => intent.NextStep
		};
		t.Recall = NpcMemorySelection.Rank(notes, t.Text, context,
			RemembersEncounters(t.AI), RemembersHandoffs(t.AI), visibleItems: visible);
	}

	private object RecallView(Turn t, NpcEmbodiedTools? observed = null, string? search = null)
	{
		var matched = search is null ? t.Recall : NpcMemorySelection.Rank(t.RecallCandidates!, search, "",
			RemembersEncounters(t.AI), RemembersHandoffs(t.AI), querying: true);
		var limit = t.Level switch { "appraisal" => 1, "routine" => 2, _ => 4 };
		var evidence = new List<object>();
		var reasons = new List<string>();
		var person = t.MemoryVisitor;
		var hasPersonal = false;
		object View(bool personal) => new
		{
			person = personal && person is not null ? Short(person.HowSeen(t.Npc, colour: false).RawText(), 100) : null,
			target = personal && person is not null ? observed?.CharacterHandle(person) : null,
			evidence
		};

		foreach (var match in matched.Take(limit))
		{
			var personal = hasPersonal || match.Note.Store == NpcAgentMemoryStore.Character;
			var mayCite = t.Level == "reasoning" && t.AI.EmbodiedTools.Contains("remember_impression") &&
				match.Note.Store == NpcAgentMemoryStore.Character &&
				match.Note.Title is "Given" or "Received" or "Returned" or "Encounter" or "Speaker";
			string? handle = null;
			if (mayCite)
				handle = t.ImpressionEvidence.FirstOrDefault(x => x.Value.Id == match.Note.Id).Key ?? $"m{t.ImpressionEvidence.Count + 1}";
			evidence.Add(match.Evidence(handle));
			if (search is not null && JsonSerializer.Serialize(View(personal)).Length > NpcEmbodiedProtocol.ResultLimit)
			{
				evidence.RemoveAt(evidence.Count - 1);
				break;
			}
			if (handle is not null) t.ImpressionEvidence[handle] = match.Note;
			hasPersonal = personal;
			reasons.Add(match.Reason);
		}
		var view = View(hasPersonal);
		var count = t.RecallCandidates?.Count ?? 0;
		var diagnostic = $"{t.Wake} / {t.Level}{(search is null ? "" : $" search for {JsonSerializer.Serialize(search)}")}, {count} eligible, " +
			$"{matched.Count} relevant, {evidence.Count} shown ({string.Join(", ", reasons)}). {JsonSerializer.Serialize(view)}";
		if (search is null) t.PendingRecallDiagnostic = diagnostic;
		else t.PendingSearchDiagnostic = diagnostic;
		return view;
	}

	private static bool CanRememberImpression(Turn t) => t.Level == "reasoning" && !t.WroteImpression &&
		t.AI.CharacterMemoryEnabled && t.MemorySubject.HasValue && t.AI.EmbodiedTools.Contains("remember_impression") &&
		t.ImpressionEvidence.Count > 0;

	private string RememberImpression(Turn t, string reference, string impression)
	{
		if (!CanRememberImpression(t) || !t.ImpressionEvidence.TryGetValue(reference, out var basis) ||
			impression.Trim().Length is 0 or > 100) return "Choose one offered personal evidence reference and a brief impression.";
		t.WroteImpression = true;
		return NpcAgentStore.RememberImpression(t.AI.Id, Id(t.Npc), t.MemorySubject, basis, impression,
			_references.Fingerprints(t.AI), t.AI.EffectiveMemoryLimits(Policy), Now);
	}

	private static bool CanSearchMemory(Turn t) => t.Level == "reasoning" && !t.SearchedMemory &&
		t.AI.EmbodiedTools.Contains("recall_memory") && (t.AI.GeneralMemoryEnabled ||
			t.AI.CharacterMemoryEnabled && t.MemorySubject.HasValue);
}
