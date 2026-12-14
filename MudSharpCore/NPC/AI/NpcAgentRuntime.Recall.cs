#nullable enable
using System.Text.Json;
using MudSharp.Effects.Concrete;

namespace MudSharp.NPC.AI;

internal sealed record NpcRecallMatch(NpcAgentMemoryNote Note, string Basis, string Reason, int Score)
{
	// A remembered description may fit several people in the room. Link the
	// evidence to the perceived participant without exposing an identity number.
	internal bool AppliesTo(long? subject) => Note.Store == NpcAgentMemoryStore.General ||
		subject.HasValue && Note.SubjectId == subject;

	public object Evidence(string? handle, bool entrant, bool speaker) => new
	{
		reference = handle,
		scope = Note.Store == NpcAgentMemoryStore.General ? "general" :
			entrant ? "You recognise the person who just arrived. This memory is about that same visitor." :
			speaker ? "You recognise the speaker. This memory is about that same person." : "this person",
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
		!NpcBelief.IsBelief(note) && !NpcSocialMemory.IsRelationship(note) && !NpcExchangeMemory.IsExchange(note) &&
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
			var recognisedCue = n.Store == NpcAgentMemoryStore.Character && (transfer || encounter || n.Title is "Impression" or "Introduction" or "Discussion" or "Delivery");
			if (direct == 0 && (querying || (agenda == 0 && visible == 0 && !recognisedCue))) continue;
			var basis = transfer ? "witnessed exchange" :
				encounter ? "witnessed encounter" : n.Title switch
				{
					"Introduction" => "name this person gave you",
					"Discussion" => "work discussed with this person",
					"Delivery" => "you reported delivering this to this person",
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
		var includePeers = ai.UsesPlanning || ai.UsesBeliefs || ai.UsesExchangeMemory;
		if (visitor is null && ai.CharacterMemoryEnabled && includePeers)
			visitor = VisibleConversation(t)?.Speaker;
		if (visitor is null && ai.CharacterMemoryEnabled)
		{
			var visitors = t.Npc.Location.LayerCharacters(t.Npc.RoomLayer)
				.Where(x => x != t.Npc && (includePeers || x.IsPlayerCharacter) && t.Npc.CanSee(x)).Take(2).ToArray();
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
			if (ai.UsesSocialMemory)
			{
				t.Contacts = Contacts(t);
				var subjects = t.Contacts.Select(x => x.Subject).ToArray();
				t.SocialNotes = NpcAgentStore.ReadContacts(ai.Id, Id(t.Npc), subjects, docs);
				notes.AddRange(t.SocialNotes.Where(n => n.SubjectId == t.MemorySubject && !NpcSocialMemory.IsRelationship(n)));
			}
			else if (ai.CharacterMemoryEnabled && t.MemorySubject.HasValue)
				notes.AddRange(NpcAgentStore.ReadMemory(ai.Id, Id(t.Npc), NpcAgentMemoryStore.Character, t.MemorySubject, docs));
			if (ai.GeneralMemoryEnabled)
				notes.AddRange(NpcAgentStore.ReadMemory(ai.Id, Id(t.Npc), NpcAgentMemoryStore.General, null, docs));
		}
		t.RecallCandidates = notes;
		RankPlanRecall(t, intent);
	}

	private void RankPlanRecall(Turn t, NpcEmbodiedIntentEffect intent)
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
		if (t.AI.UsesPlanning && intent.Work is { } work)
		{
			if (t.Level == "reasoning") context += $" {work.Objective} {work.Current?.Task}";
			if (t.Level == "routine" && work.ReviewReason(t.AI, Now) is null &&
			    t.AI.Thinking.Level("reasoning", Policy, t.AI.Tier).Enabled)
				context += $" {work.Current?.Task}";
		}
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
			work_with_this_person = search is null && t.Level == "reasoning" && t.AI.UsesPlanning &&
				t.AI.CharacterMemoryEnabled && t.MemorySubject.HasValue
				? KnownWork(t.RecallCandidates!, t.MemorySubject.Value, ReadIntent(t).Portfolio) : null,
			introduced_as = search is null && t.AI.UsesPlanning && t.AI.CharacterMemoryEnabled &&
				t.MemorySubject.HasValue && t.Level != "appraisal" ? Introduction(t.RecallCandidates!, t.MemorySubject.Value) : null,
			evidence
		};

		if (search is null && t.AI.UsesPlanning && t.AI.CharacterMemoryEnabled && t.MemorySubject is { } subject &&
		    t.Level != "appraisal" && Introduction(t.RecallCandidates!, subject) is not null)
		{
			hasPersonal = true;
			matched = matched.Where(m => m.Note.NoteKey != "personal.introduction").ToArray();
		}

		foreach (var match in matched.Where(x => x.AppliesTo(t.MemorySubject)).Take(limit))
		{
			var personal = hasPersonal || match.Note.Store == NpcAgentMemoryStore.Character;
			var mayCite = t.Level == "reasoning" && t.AI.EmbodiedTools.Contains("remember_impression") &&
				match.Note.Store == NpcAgentMemoryStore.Character &&
				match.Note.Title is "Given" or "Received" or "Returned" or "Recovered" or "Encounter" or "Speaker";
			string? handle = null;
			if (mayCite)
				handle = t.ImpressionEvidence.FirstOrDefault(x => x.Value.Id == match.Note.Id).Key ?? $"m{t.ImpressionEvidence.Count + 1}";
			evidence.Add(match.Evidence(handle,
				person is not null && ReferenceEquals(person, t.Entrant),
				person is not null && ReferenceEquals(person, t.Speaker)));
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

	internal static string[] KnownWork(IEnumerable<NpcAgentMemoryNote> notes, long subject, NpcPortfolio book) =>
		book.Plans.Where(p => notes.Any(n => n.Store == NpcAgentMemoryStore.Character &&
			n.SubjectId == subject && n.NoteKey == "work." + p.Id)).Select(p => p.Id).ToArray();

	internal static string? Introduction(IEnumerable<NpcAgentMemoryNote> notes, long subject) =>
		notes.FirstOrDefault(n => n.Store == NpcAgentMemoryStore.Character && n.SubjectId == subject &&
			n.NoteKey == "personal.introduction" && n.Title == "Introduction")?.Text;

	internal static bool HeardName(string speech, string name)
	{
		if (name.Length is 0 or > 60 || !name.Any(char.IsLetter) || name.Any(char.IsControl)) return false;
		for (var at = speech.IndexOf(name, StringComparison.OrdinalIgnoreCase); at >= 0;
		     at = speech.IndexOf(name, at + 1, StringComparison.OrdinalIgnoreCase))
		{
			var end = at + name.Length;
			if ((at == 0 || !char.IsLetterOrDigit(speech[at - 1])) &&
			    (end == speech.Length || !char.IsLetterOrDigit(speech[end]))) return true;
		}
		return false;
	}

	// A successful utterance is evidence of a conversation, never proof of a physical outcome.
	private void RecordContact(Turn t, NpcEmbodiedIntentEffect intent, NpcEmbodiedProtocol.Call call, long subject)
	{
		var ai = t.AI;
		void Note(string key, string title, string text)
		{
			if (!ai.CharacterMemoryEnabled || t.MemorySubject != subject) return;
			var saved = NpcAgentStore.WriteMemory(ai.Id, Id(t.Npc), NpcAgentMemoryStore.Character, subject,
				key, title, text, null, ai.EffectiveMemoryLimits(Policy), Now);
			Trace(t, "Contact", saved ? $"{title} remembered." : $"{title} outside memory limits.");
		}

		if (call.Args.TryGetProperty("introduced_as", out var value) && value.GetString()!.Trim() is { Length: > 0 } name)
		{
			if (NpcAgentProtocol.MemorySentences(t.Text, true).Any(sentence => HeardName(sentence, name)))
				Note("personal.introduction", "Introduction", name);
			else Trace(t, "Contact", "Name missing from this utterance or too long.");
		}

		if (t.Level != "reasoning" || !call.Args.TryGetProperty("discussion", out var field) ||
		    field.GetString()!.Split(':') is not [var action, var id] || action is not ("discuss" or "share" or "deliver") ||
		    intent.Portfolio.Find(id) is not { } plan) return;
		if (action == "deliver" && !plan.Delivered) intent.SavePortfolio(intent.Portfolio.Delivered(id, Now));
		if (ai.EffectiveMemoryLimits(Policy).MaxNotesPerPerson > 1 ||
		    !call.Args.TryGetProperty("introduced_as", out var introduced) || string.IsNullOrWhiteSpace(introduced.GetString()))
			Note("work." + id, action == "deliver" ? "Delivery" : "Discussion", Short(plan.Objective, 100));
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
