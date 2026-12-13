#nullable enable
using System.Globalization;
using MudSharp.Effects.Concrete;

namespace MudSharp.NPC.AI;

internal static class NpcSocialMemory
{
	// A directional belief belongs to its source's existing bounded character store.
	// Never project the internal key into a model request.
	internal static string Key(long other) => other == 0 ? "relationship.self" :
		"relationship.to." + other.ToString(CultureInfo.InvariantCulture);

	internal static bool IsRelationship(NpcAgentMemoryNote note) =>
		note.NoteKey.StartsWith("relationship.", StringComparison.Ordinal);

	internal static string OtherTarget(string handle) => "speaker_and_bystander:" + handle;

	internal static bool CanWrite(string action, bool exists) =>
		action == (exists ? "revise" : "remember");

	// Only compare inside one utterance after unwrapping to the listener's line width.
	internal static bool Supported(string heard, string evidence, string description) =>
		evidence.Length is > 0 and <= 120 && description.Length is > 0 and <= 100 && !string.IsNullOrWhiteSpace(description) &&
		evidence.Any(char.IsLetterOrDigit) && !description.Any(char.IsControl) &&
		NpcAgentProtocol.HeardSpeech(heard).Select(NpcAgentProtocol.UnwrapSpeech)
			.Any(x => x.Contains(evidence, StringComparison.OrdinalIgnoreCase));

	internal static Dictionary<string, object> Describe(string level, long subject, string appearance,
		string? handle, IEnumerable<NpcAgentMemoryNote> notes, IReadOnlyDictionary<string, long> others,
		NpcPortfolio portfolio, bool promise)
	{
		var personal = notes.Where(n => n.Store == NpcAgentMemoryStore.Character && n.SubjectId == subject).ToArray();
		var view = new Dictionary<string, object> { ["appearance"] = appearance };
		if (NpcAgentRuntime.Introduction(personal, subject) is { } name) view["introduced_as"] = name;
		if (promise) view["promise"] = true;
		var work = NpcAgentRuntime.KnownWork(personal, subject, portfolio);
		if (work.Length > 0)
		{
			if (level == "reasoning") view["discussed_objectives"] = work;
			else view["has_current_business"] = true;
		}
		if (personal.FirstOrDefault(n => n.NoteKey == Key(0)) is { } impression)
			view["how_you_see_them"] = impression.Text;
		if (level == "appraisal") return view;
		if (handle is not null) view["target"] = handle;
		var reports = new Dictionary<string, string>();
		foreach (var (target, id) in others)
		{
			if (id != 0 && id != subject && personal.FirstOrDefault(n => n.NoteKey == Key(id)) is { } claim)
				reports[target] = claim.Text;
		}
		if (reports.Count > 0) view["connections_they_told_you_about"] = reports;
		if (level == "reasoning")
		{
			var contacts = personal.Where(n => n.NoteKey.StartsWith("work.", StringComparison.Ordinal) &&
					n.Title is "Discussion" or "Delivery")
				.Take(2)
				.Select(n => new { kind = n.Title, about = n.Text, current_objective = work.FirstOrDefault(id => n.NoteKey == "work." + id) })
				.ToArray();
			if (contacts.Length > 0) view["recent_business"] = contacts;
		}
		return view;
	}
}

internal sealed partial class NpcAgentRuntime
{
	private sealed record SocialContact(ICharacter Person, long Subject)
	{
		internal bool Current(ICharacter observer) => Person.RoomLayer == observer.RoomLayer &&
			NpcAgentSpeech.RecognisedSubjectId(observer, Person) == Subject;
	}

	private SocialContact[] Contacts(Turn t)
	{
		var npc = t.Npc;
		var pending = _pendingQuestions.GetValueOrDefault(Id(npc));
		var waiting = _queue.Where(q => q.Npc == npc && q.AI == t.AI && q.Wake == "direct" && q.Deadline > Now)
			.Select(q => q.Speaker);
		ICharacter?[] priority = [t.Speaker, t.Addressee, t.MemoryVisitor, t.Entrant,
			pending?.Expires > Now && pending.DefinitionId == t.AI.Id ? pending.Speaker : null];
		var people = priority.Concat(waiting).Concat(npc.Location.LayerCharacters(npc.RoomLayer).Take(16));
		var contacts = new List<SocialContact>();
		foreach (var visitor in people.OfType<ICharacter>().Distinct<ICharacter>(ReferenceEqualityComparer.Instance))
		{
			if (visitor == npc || visitor.RoomLayer != npc.RoomLayer ||
			    NpcAgentSpeech.RecognisedSubjectId(npc, visitor) is not { } id || contacts.Any(x => x.Subject == id)) continue;
			contacts.Add(new(visitor, id));
			if (contacts.Count == 6) break;
		}
		return contacts.ToArray();
	}

	private object? SocialView(Turn t, NpcEmbodiedIntentEffect intent, NpcEmbodiedTools? observed = null)
	{
		t.RelationshipTargets.Clear();
		if (!t.AI.UsesSocialMemory || t.Level == "legacy") return null;
		var contacts = t.Contacts.Where(x => x.Current(t.Npc)).Take(t.Level == "reasoning" ? 6 : 4).ToArray();
		var handles = new Dictionary<string, long>();
		foreach (var contact in contacts)
		{
			if (observed?.CharacterHandle(contact.Person) is { } handle) handles[handle] = contact.Subject;
		}
		if (t.Level == "reasoning" && NpcAgentProtocol.HeardSpeech(t.Text).Any(x => x.Length > 0) &&
		    t.Subject is { } speaker && t.MemorySubject == speaker &&
		    contacts.Any(c => c.Subject == speaker && ReferenceEquals(c.Person, t.Speaker)) && !t.AddressedElsewhere)
		{
			t.RelationshipTargets.Add("speaker_and_you", 0);
			foreach (var (handle, subject) in handles.Where(x => x.Value != speaker))
				t.RelationshipTargets.Add(NpcSocialMemory.OtherTarget(handle), subject);
		}

		var pending = _pendingQuestions.GetValueOrDefault(Id(t.Npc));
		var roster = new List<Dictionary<string, object>>();
		foreach (var contact in contacts)
		{
			var person = contact.Person;
			var row = NpcSocialMemory.Describe(t.Level, contact.Subject, Short(person.HowSeen(t.Npc, colour: false).RawText(), 80),
				observed?.CharacterHandle(person), t.SocialNotes, handles, intent.Portfolio,
				t.SituationCues.Any(x => x.Entry.Kind == "promise" && x.Entry.Subject == contact.Subject));
			if (ReferenceEquals(t.Speaker, person)) row["speaking_to"] = t.AddressedElsewhere ? "someone else" :
				ReferenceEquals(t.Addressee, t.Npc) ? "you" : "room";
			if (ReferenceEquals(t.Addressee, person)) row["addressed"] = true;
			if (ReferenceEquals(t.Entrant, person)) row["just_arrived"] = true;
			if (pending?.Expires > Now && pending.DefinitionId == t.AI.Id && pending.Subject == contact.Subject &&
			    ReferenceEquals(pending.Speaker, person)) row["awaiting_their_reply"] = true;
			if (_queue.Any(x => x.Npc == t.Npc && x.AI == t.AI && x.Wake == "direct" && x.Deadline > Now &&
			    x.Subject == contact.Subject && ReferenceEquals(x.Speaker, person))) row["waiting_for_you"] = true;
			roster.Add(row);
		}
		return roster;
	}

	internal static string[] OtherBusiness(IEnumerable<NpcAgentMemoryNote> notes, long speaker, NpcPortfolio book)
	{
		var discussions = notes.Where(n => n.Store == NpcAgentMemoryStore.Character && n.Title is "Delivery" or "Discussion")
			.ToLookup(n => n.NoteKey);
		return book.Plans.Select(p => p.Id)
			.Where(id => discussions.Contains("work." + id) && discussions["work." + id].All(n => n.SubjectId != speaker))
			.ToArray();
	}

	private static bool CanEditRelationship(Turn t) => t.AI.UsesSocialMemory && t.Level == "reasoning" &&
		!t.RelationshipEdited && t.RelationshipTargets.Count > 0 && t.Protocol!.Rounds < NpcEmbodiedProtocol.RoundLimit;

	private string EditRelationship(Turn t, string target, string action, string evidence, string description)
	{
		if (!CanEditRelationship(t) || RecognisedSpeaker(t) is not { } speaker || speaker != t.Subject ||
		    !t.RelationshipTargets.TryGetValue(target, out var other) || other == speaker ||
		    other != 0 && !t.Contacts.Any(c => c.Subject == other && c.Current(t.Npc) &&
			    t.Observed?.CharacterHandle(c.Person) is { } handle && NpcSocialMemory.OtherTarget(handle) == target)) return "Relationship unavailable.";
		t.RelationshipEdited = true;
		var key = NpcSocialMemory.Key(other);
		var ai = t.AI;
		var body = Id(t.Npc);
		bool saved;
		if (action == "forget" && evidence.Length == 0 && description.Length == 0)
			saved = NpcAgentStore.ForgetRelationship(ai.Id, body, speaker, key);
		else if (action is "remember" or "revise" && !NpcSocialMemory.CanWrite(action,
			         t.SocialNotes.Any(x => x.SubjectId == speaker && x.NoteKey == key)))
			return "No change. Remember creates a new connection and revise replaces an existing one.";
		else if (action is "remember" or "revise" && NpcSocialMemory.Supported(t.Text, evidence.Trim(), description.Trim()))
			saved = NpcAgentStore.WriteMemory(ai.Id, body, NpcAgentMemoryStore.Character, speaker, key,
				other == 0 ? "Personal impression" : "Reported tie", description.Trim(), null, ai.EffectiveMemoryLimits(Policy), Now);
		else return "No change. A brief description and an exact quote from this speaker are required to remember a tie.";
		if (!saved) return "No change. Nothing to forget or the memory exceeded your limits.";
		// Refresh both the roster and ordinary recall after a possible eviction.
		t.RecallCandidates = null;
		t.ImpressionEvidence.Clear();
		return action == "forget" ? "Forgot the connection." : "Remembered as a subjective connection. No reply sent yet.";
	}
}
