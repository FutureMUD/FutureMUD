#nullable enable
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Effects.Concrete;
using MudSharp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace MudSharp.NPC.AI;

public enum NpcAgentMemoryStore
{
	Character = 0,
	General = 1
}

public sealed class NpcAgentBudgetTier
{
	public int MaxInputTokens { get; set; }
	public int MaxOutputTokens { get; set; }
	public int HourlyRequests { get; set; }
	public long DailyTokens { get; set; }
}

public sealed class NpcAgentWorldPolicy
{
	public bool IsActive { get; set; }
	public string Model { get; set; } = string.Empty;
	public string ReasoningEffort { get; set; } = "low";
	public string StandardModel { get; set; } = string.Empty;
	public string FeaturedModel { get; set; } = string.Empty;
	public string StandardReasoningEffort { get; set; } = "low";
	public string FeaturedReasoningEffort { get; set; } = "low";
	public long WorldDailyTokenLimit { get; set; }
	public int MaxConcurrentRequests { get; set; }
	public string AttentionModel { get; set; } = string.Empty;
	public string AttentionReasoningEffort { get; set; } = "none";
	public int AttentionMaxInputTokens { get; set; }
	public int AttentionMaxOutputTokens { get; set; }
	public NpcAgentBudgetTier Standard { get; set; } = new() { MaxInputTokens = 2400, MaxOutputTokens = 240, HourlyRequests = 20, DailyTokens = 32000 };
	public NpcAgentBudgetTier Featured { get; set; } = new() { MaxInputTokens = 4000, MaxOutputTokens = 500, HourlyRequests = 30, DailyTokens = 80000 };
	/// <summary>Cached named thinking profiles loaded with the per-world policy.</summary>
	public IReadOnlyDictionary<string, NpcThinkingProfile> ThinkingProfiles { get; internal set; } =
		new Dictionary<string, NpcThinkingProfile>(StringComparer.OrdinalIgnoreCase);
	public int MaxCharacterPeople { get; set; } = 100;
	public int MaxNotesPerPerson { get; set; } = 4;
	public int MaxBytesPerNote { get; set; } = 512;
	public int MaxGeneralNotes { get; set; } = 32;
	public int MaxGeneralBytes { get; set; } = 8192;
}

public sealed record NpcAgentMemoryLimits(
	int MaxPeople,
	int MaxNotesPerPerson,
	int MaxBytesPerCharacterNote,
	int MaxGeneralNotes,
	int MaxGeneralBytes);

public sealed record NpcAgentMemoryNote(
	long Id,
	NpcAgentMemoryStore Store,
	long? SubjectId,
	string Title,
	string Text,
	string SourceMetadata,
	DateTime UpdatedOn,
	string NoteKey = "");

public sealed record NpcAgentMemoryStatus(
	long CharacterNotes,
	long CharacterPeople,
	long CharacterBytes,
	long GeneralNotes,
	long GeneralBytes);

/// <summary>Durable, bounded data shared by AI-controlled NPC definitions and their live instances.</summary>
public static partial class NpcAgentStore
{
	public const int MaxCharacterPeople = 100;
	public const int MaxNotesPerPerson = 4;
	public const int MaxBytesPerNote = 512;
	public const int MaxGeneralNotes = 32;
	public const int MaxGeneralBytes = 8192;
	private const int WorldPolicyRowId = 1;

	private sealed record DocumentFingerprint(long DocumentId, string Fingerprint);

	public static NpcAgentWorldPolicy GetPolicy()
	{
		NpcAgentWorldPolicy result;
		using (new FMDB())
		{
			var policy = FMDB.Context.NpcAgentWorldPolicies.AsNoTracking()
				.SingleOrDefault(x => x.Id == WorldPolicyRowId);
			result = policy is null ? new NpcAgentWorldPolicy() : FromRecord(policy);
		}
		result.ThinkingProfiles = NpcThinkingProfileStore.Snapshot();
		return result;
	}

	public static void SavePolicy(NpcAgentWorldPolicy policy)
	{
		ArgumentNullException.ThrowIfNull(policy);
		ValidatePolicy(policy);
		using (new FMDB())
		{
			var context = FMDB.Context;
			var row = context.NpcAgentWorldPolicies.Find(WorldPolicyRowId);
			if (row is null)
			{
				row = new MudSharp.Models.NpcAgentWorldPolicy { Id = WorldPolicyRowId };
				context.NpcAgentWorldPolicies.Add(row);
			}

			CopyToRecord(policy, row);
			context.SaveChanges();
		}
	}

	public static bool IsEnabled(long aiId)
	{
		if (aiId <= 0) return false;
		using (new FMDB())
		{
			return FMDB.Context.NpcAgentActivations.AsNoTracking()
				.Any(x => x.ArtificialIntelligenceId == aiId && x.IsEnabled);
		}
	}

	public static void SetEnabled(long aiId, bool enabled)
	{
		if (aiId <= 0) throw new ArgumentOutOfRangeException(nameof(aiId));
		using (new FMDB())
		{
			var context = FMDB.Context;
			var row = context.NpcAgentActivations.Find(aiId);
			if (row is null)
			{
				row = new MudSharp.Models.NpcAgentActivation
				{
					ArtificialIntelligenceId = aiId,
					IsEnabled = enabled
				};
				context.NpcAgentActivations.Add(row);
			}
			else
			{
				row.IsEnabled = enabled;
			}
			context.SaveChanges();
		}
	}

	public static bool IsDocumentGranted(long documentId, long aiId)
	{
		if (documentId <= 0 || aiId <= 0) return false;
		using (new FMDB())
		{
			return FMDB.Context.NpcAgentDocumentGrants.AsNoTracking()
				.Any(x => x.DocumentId == documentId && x.ArtificialIntelligenceId == aiId);
		}
	}

	public static IReadOnlyCollection<long> GrantedDocumentIds(long aiId)
	{
		if (aiId <= 0) return Array.Empty<long>();
		using (new FMDB())
		{
			return FMDB.Context.NpcAgentDocumentGrants.AsNoTracking()
				.Where(x => x.ArtificialIntelligenceId == aiId)
				.Select(x => x.DocumentId)
				.ToArray();
		}
	}

	public static void SetDocumentGrant(long documentId, long aiId, bool allowed)
	{
		if (documentId <= 0) throw new ArgumentOutOfRangeException(nameof(documentId));
		if (aiId <= 0) throw new ArgumentOutOfRangeException(nameof(aiId));
		using (new FMDB())
		{
			var context = FMDB.Context;
			var row = context.NpcAgentDocumentGrants.Find(documentId, aiId);
			if (allowed && row is null)
			{
				context.NpcAgentDocumentGrants.Add(new MudSharp.Models.NpcAgentDocumentGrant
				{
					DocumentId = documentId,
					ArtificialIntelligenceId = aiId
				});
			}
			else if (!allowed && row is not null)
			{
				context.NpcAgentDocumentGrants.Remove(row);
			}
			else
			{
				return;
			}

			context.SaveChanges();
		}
	}

	public static NpcAgentMemoryStatus GetMemoryStatus(long aiId, long npcCharacterId)
	{
		if (aiId <= 0 || npcCharacterId <= 0) return new(0, 0, 0, 0, 0);
		using (new FMDB())
		{
			var notes = FMDB.Context.NpcAgentMemories.AsNoTracking()
				.Where(x => x.ArtificialIntelligenceId == aiId && x.NpcCharacterId == npcCharacterId)
				.ToArray();
			var characterNotes = notes.Where(x => x.StoreKind == (int)NpcAgentMemoryStore.Character).ToArray();
			var generalNotes = notes.Where(x => x.StoreKind == (int)NpcAgentMemoryStore.General).ToArray();
			return new(
				characterNotes.LongLength,
				characterNotes.Select(x => new { x.SubjectType, x.SubjectId }).Distinct().LongCount(),
				characterNotes.Sum(x => (long)Utf8Bytes(x.Title, x.Text)),
				generalNotes.LongLength,
				generalNotes.Sum(x => (long)Utf8Bytes(x.Title, x.Text)));
		}
	}

	public static int ClearMemory(long aiId, long npcCharacterId, bool character, bool general)
	{
		if (aiId <= 0 || npcCharacterId <= 0 || (!character && !general)) return 0;
		using (new FMDB())
		{
			var context = FMDB.Context;
			var query = context.NpcAgentMemories.Where(x =>
				x.ArtificialIntelligenceId == aiId && x.NpcCharacterId == npcCharacterId &&
				((character && x.StoreKind == (int)NpcAgentMemoryStore.Character) ||
				 (general && x.StoreKind == (int)NpcAgentMemoryStore.General)));
			var rows = query.ToArray();
			context.NpcAgentMemories.RemoveRange(rows);
			context.SaveChanges();
			return rows.Length;
		}
	}

	/// <summary>Trims stored memory for every instance using this definition, including offline instances.</summary>
	public static int TrimDefinition(long aiId, NpcAgentMemoryLimits limits, NpcAgentMemoryStore store)
	{
		if (aiId <= 0 || !ValidLimits(limits) ||
		    store is not (NpcAgentMemoryStore.Character or NpcAgentMemoryStore.General)) return 0;

		using (new FMDB())
		{
			var context = FMDB.Context;
			var removed = 0;
			long lastOwnerId = 0;
			while (true)
			{
				var ownerIds = context.NpcAgentMemories.AsNoTracking()
					.Where(x => x.ArtificialIntelligenceId == aiId && x.NpcCharacterId > lastOwnerId && x.StoreKind == (int)store)
					.Select(x => x.NpcCharacterId)
					.Distinct()
					.OrderBy(x => x)
					.Take(100)
					.ToArray();
				if (ownerIds.Length == 0) break;
				lastOwnerId = ownerIds[^1];

				var rows = context.NpcAgentMemories
					.Where(x => x.ArtificialIntelligenceId == aiId && ownerIds.Contains(x.NpcCharacterId) &&
					            x.StoreKind == (int)store)
					.ToList();
				var dirty = false;
				foreach (var ownerRows in rows.GroupBy(x => x.NpcCharacterId))
				{
					var ownerRemoved = TrimRows(context, ownerRows.ToList(), limits, store);
					removed += ownerRemoved;
					dirty |= ownerRemoved > 0;
				}
				if (dirty) context.SaveChanges();
			}
			return removed;
		}
	}

	public static IReadOnlyList<NpcAgentMemoryNote> RecallMemory(long aiId, long npcCharacterId,
		NpcAgentMemoryStore store, long? subjectId, int maximumNotes,
		IReadOnlyDictionary<long, string>? currentDocumentFingerprints = null, string? query = null)
	{
		if (maximumNotes <= 0) return [];
		var candidates = ReadMemory(aiId, npcCharacterId, store, subjectId, currentDocumentFingerprints);
		var terms = MeaningfulTerms(query);
		return candidates.Where(n => !NpcSocialMemory.IsRelationship(n) && !NpcBelief.IsBelief(n) && !NpcExchangeMemory.IsExchange(n)).Select(n => (Note: n, Score: RelevanceScore(n.Title, n.Text, terms)))
			.OrderByDescending(x => x.Score).ThenByDescending(x => x.Note.UpdatedOn).ThenBy(x => x.Note.Id)
			.Take(maximumNotes).Select(x => x.Note).ToArray();
	}

	internal static IReadOnlyList<NpcAgentMemoryNote> ReadMemory(long aiId, long body, NpcAgentMemoryStore store,
		long? subject, IReadOnlyDictionary<long, string>? documents)
	{
		if (aiId <= 0 || body <= 0 || (store == NpcAgentMemoryStore.Character && subject is null)) return [];
		using (new FMDB())
		{
			return FMDB.Context.NpcAgentMemories.AsNoTracking()
				.Where(x => x.ArtificialIntelligenceId == aiId && x.NpcCharacterId == body &&
					x.StoreKind == (int)store && (store == NpcAgentMemoryStore.General || x.SubjectId == subject))
				.OrderByDescending(x => x.UpdatedOn).ThenBy(x => x.Id).Take(256)
				.AsEnumerable().Where(x => DependenciesAreCurrent(x.SourceMetadata, documents))
				.Select(x => new NpcAgentMemoryNote(x.Id, store, x.SubjectId, x.Title, x.Text,
					x.SourceMetadata, x.UpdatedOn, x.NoteKey)).ToArray();
		}
	}

	internal static IReadOnlyList<NpcAgentMemoryNote> ReadContacts(long ai, long body, long[] subjects,
		IReadOnlyDictionary<long, string> documents)
	{
		if (ai <= 0 || body <= 0 || subjects.Length == 0) return [];
		using (new FMDB())
		{
			return FMDB.Context.NpcAgentMemories.AsNoTracking()
				.Where(x => x.ArtificialIntelligenceId == ai && x.NpcCharacterId == body &&
					x.StoreKind == (int)NpcAgentMemoryStore.Character && x.SubjectId.HasValue &&
					subjects.Contains(x.SubjectId.Value))
				.OrderByDescending(x => x.UpdatedOn).ThenBy(x => x.Id)
				.Take(subjects.Length * MaxNotesPerPerson)
				.AsEnumerable().Where(x => DependenciesAreCurrent(x.SourceMetadata, documents))
				.Select(x => new NpcAgentMemoryNote(x.Id, NpcAgentMemoryStore.Character, x.SubjectId,
					x.Title, x.Text, x.SourceMetadata, x.UpdatedOn, x.NoteKey)).ToArray();
		}
	}

	internal static bool MatchesBelief(MudSharp.Models.NpcAgentMemory? row, NpcAgentMemoryNote? expected) =>
		(expected is null || NpcBelief.IsBelief(expected)) && MatchesMemory(row, expected);

	internal static bool MatchesMemory(MudSharp.Models.NpcAgentMemory? row, NpcAgentMemoryNote? expected) =>
		expected is null ? row is null : row is not null &&
		row.Id == expected.Id && row.NoteKey == expected.NoteKey && row.SubjectId == expected.SubjectId &&
		row.StoreKind == (int)expected.Store && row.UpdatedOn == expected.UpdatedOn &&
		row.Title == expected.Title && row.Text == expected.Text && row.SourceMetadata == expected.SourceMetadata;

	// A revoked source hides the entire old note on read. Allow a fresh creation in
	// that slot, but never merge hidden text or overwrite a newer visible revision.
	internal static bool MayWriteScopedMemory(MudSharp.Models.NpcAgentMemory? row, NpcAgentMemoryNote? expected,
		IReadOnlyDictionary<long, string>? documents) =>
		expected is null
			? row is null || !DependenciesAreCurrent(row.SourceMetadata, documents)
			: MatchesMemory(row, expected) && DependenciesAreCurrent(expected.SourceMetadata, documents);

	internal static bool ForgetBelief(long ai, long body, NpcAgentMemoryNote expected)
	{
		using (new FMDB())
		{
			var context = FMDB.Context;
			var note = context.NpcAgentMemories.Find(expected.Id);
			if (note is null || note.ArtificialIntelligenceId != ai || note.NpcCharacterId != body ||
			    !MatchesBelief(note, expected)) return false;
			context.NpcAgentMemories.Remove(note);
			context.SaveChanges();
			return true;
		}
	}

	internal static bool ForgetRelationship(long ai, long body, long subject, string key)
	{
		using (new FMDB())
		{
			var context = FMDB.Context;
			var note = context.NpcAgentMemories.FirstOrDefault(x => x.ArtificialIntelligenceId == ai &&
				x.NpcCharacterId == body && x.StoreKind == (int)NpcAgentMemoryStore.Character &&
				x.SubjectId == subject && x.NoteKey == key);
			if (note is null) return false;
			context.NpcAgentMemories.Remove(note);
			context.SaveChanges();
			return true;
		}
	}

	internal static IReadOnlyList<NpcAgentMemoryNote> DreamNotes(long ai, long body, bool character, bool general,
		IReadOnlyDictionary<long, string> documents)
	{
		if (!character && !general) return [];
		using (new FMDB())
		{
			return FMDB.Context.NpcAgentMemories.AsNoTracking()
				.Where(x => x.ArtificialIntelligenceId == ai && x.NpcCharacterId == body && x.NoteKey != NpcExchangeMemory.Key &&
					(character && x.StoreKind == (int)NpcAgentMemoryStore.Character ||
					 general && x.StoreKind == (int)NpcAgentMemoryStore.General))
				.OrderByDescending(x => x.UpdatedOn).ThenBy(x => x.Id).Take(32).AsEnumerable()
				.Where(x => DependenciesAreCurrent(x.SourceMetadata, documents)).Take(8)
				.Select(x => new NpcAgentMemoryNote(x.Id, (NpcAgentMemoryStore)x.StoreKind, x.SubjectId, x.Title, x.Text,
					x.SourceMetadata, x.UpdatedOn, x.NoteKey)).ToArray();
		}
	}

	// The enclosing intent save commits these deletions and the body memories together.
	internal static void StageDreamDeletions(long ai, long body, IEnumerable<NpcAgentMemoryNote> forgotten)
	{
		foreach (var note in forgotten)
		{
			var row = FMDB.Context.NpcAgentMemories.Find(note.Id);
			if (row?.ArtificialIntelligenceId == ai && row.NpcCharacterId == body && row.StoreKind == (int)note.Store &&
			    row.SubjectId == note.SubjectId && row.UpdatedOn == note.UpdatedOn && row.Title == note.Title &&
			    row.Text == note.Text && row.NoteKey == note.NoteKey && row.SourceMetadata == note.SourceMetadata)
				FMDB.Context.NpcAgentMemories.Remove(row);
			else throw new InvalidOperationException("Dream evidence changed before commit.");
		}
	}

	internal static string? PreviousHandoff(long aiId, long npcCharacterId, long subjectId, string key)
	{
		using (new FMDB())
		{
			return FMDB.Context.NpcAgentMemories.AsNoTracking()
				.Where(x => x.ArtificialIntelligenceId == aiId && x.NpcCharacterId == npcCharacterId &&
				            x.StoreKind == (int)NpcAgentMemoryStore.Character && x.SubjectId == subjectId && x.NoteKey == key)
				.Select(x => x.Title).FirstOrDefault();
		}
	}

	internal static string RememberImpression(long aiId, long body, long? subject, NpcAgentMemoryNote basis,
		string impression, IReadOnlyDictionary<long, string> documents, NpcAgentMemoryLimits limits, DateTime now)
	{
		if (!subject.HasValue || basis.SubjectId != subject || basis.Store != NpcAgentMemoryStore.Character ||
			basis.Title is not ("Given" or "Received" or "Returned" or "Recovered" or "Encounter" or "Speaker") ||
			impression.Trim().Length is 0 or > 100) return "No suitable personal evidence.";
		if (!ReadMemory(aiId, body, NpcAgentMemoryStore.Character, subject, documents).Contains(basis))
			return "That recollection has changed.";
		var text = $"{impression.Trim()} (Based on: {basis.Text})";
		return WriteMemory(aiId, body, NpcAgentMemoryStore.Character, subject, "personal.impression",
			"Impression", text, documents, limits, now)
			? "Saved your personal impression of this visitor." : "Impression exceeds the configured memory budget.";
	}

	// Keep one introduction while there is also room for conversational evidence.
	// A one-note store still replaces its sole note. Whole-person eviction is unchanged.
	internal static MudSharp.Models.NpcAgentMemory CharacterNoteToReplace(IEnumerable<MudSharp.Models.NpcAgentMemory> notes) =>
		notes.OrderBy(x => x.NoteKey == "personal.introduction")
			.ThenBy(x => x.NoteKey.StartsWith("relationship.", StringComparison.Ordinal))
			.ThenBy(x => x.UpdatedOn).ThenBy(x => x.Id).First();

	internal static bool RecordHandoff(long ai, long body, long person, long item, string label,
		bool incoming, NpcAgentMemoryLimits limits, DateTime now, out string comparison)
	{
		comparison = "";
		if (item <= 0 || person <= 0) return false;
		var key = FormattableString.Invariant($"handoff.{item}");
		if (incoming)
		{
			using (new FMDB())
			{
				// Compare only witnessed exchanges still in this body's bounded memory.
				// Do not look through the visitor's possessions, infer a debt or name a third party.
				var known = FMDB.Context.NpcAgentMemories.AsNoTracking()
					.Where(x => x.ArtificialIntelligenceId == ai && x.NpcCharacterId == body &&
					            x.StoreKind == (int)NpcAgentMemoryStore.Character && x.Title == "Given" &&
					            x.NoteKey.StartsWith("handoff.") && (x.SubjectId == person || x.NoteKey == key))
					.Select(x => new { x.SubjectId, x.NoteKey }).ToArray();
				var returned = known.Any(x => x.SubjectId == person && x.NoteKey == key);
				if (returned)
					comparison = "This is the same object you handed this visitor.";
				else if (known.Any(x => x.NoteKey == key))
					comparison = "This is the same object you handed someone else.";
				else if (known.Length > 0)
					comparison = "This is a different object from what you remember handing this visitor.";
				var note = NpcAgentRuntime.HandoffNote(true, label, returned ? "Given" : null);
				var detail = returned || comparison.Length == 0 ? note.Text : $"{note.Text} {comparison}";
				return SaveMemory(ai, body, NpcAgentMemoryStore.Character, person, key, note.Title,
					Utf8Bytes(note.Title, detail) <= limits.MaxBytesPerCharacterNote ? detail : note.Text,
					null, limits, now, null, null, true);
			}
		}
		var given = NpcAgentRuntime.HandoffNote(false, label, null);
		return WriteMemory(ai, body, NpcAgentMemoryStore.Character, person, key, given.Title, given.Text, null, limits, now);
	}

	public static bool WriteMemory(long aiId, long npcCharacterId, NpcAgentMemoryStore store,
		long? subjectId, string noteKey, string title, string text,
		IReadOnlyDictionary<long, string>? sourceFingerprints, NpcAgentMemoryLimits limits,
		DateTime utcNow, NpcAgentMemoryNote? expected = null, long? sourcePerson = null) =>
		SaveMemory(aiId, npcCharacterId, store, subjectId, noteKey, title, text, sourceFingerprints, limits,
			utcNow, expected, sourcePerson, false);

	private static bool SaveMemory(long aiId, long npcCharacterId, NpcAgentMemoryStore store,
		long? subjectId, string noteKey, string title, string text,
		IReadOnlyDictionary<long, string>? sourceFingerprints, NpcAgentMemoryLimits limits,
		DateTime utcNow, NpcAgentMemoryNote? expected, long? sourcePerson, bool receivedItem)
	{
		if (aiId <= 0 || npcCharacterId <= 0 || store is not (NpcAgentMemoryStore.Character or NpcAgentMemoryStore.General) ||
		    string.IsNullOrWhiteSpace(noteKey) ||
		    noteKey.Length > 96 || string.IsNullOrWhiteSpace(title) || title.Length > 512 ||
		    string.IsNullOrWhiteSpace(text) || text.Length > 4096 ||
		    (store == NpcAgentMemoryStore.Character && (subjectId is null or <= 0)) ||
		    (store == NpcAgentMemoryStore.General && subjectId is not null) || !ValidLimits(limits)) return false;

		var bytes = Utf8Bytes(title, text);
		if (store == NpcAgentMemoryStore.Character && bytes > limits.MaxBytesPerCharacterNote) return false;
		if (store == NpcAgentMemoryStore.General && bytes > limits.MaxGeneralBytes) return false;
		var metadata = SourceData(sourceFingerprints, sourcePerson);
		if (metadata.Length > 4096) return false;

		using (new FMDB())
		{
			var context = FMDB.Context;
			var rows = context.NpcAgentMemories
				.Where(x => x.ArtificialIntelligenceId == aiId && x.NpcCharacterId == npcCharacterId &&
				            x.StoreKind == (int)store)
				.ToList();
			var target = rows.FirstOrDefault(x => x.NoteKey == noteKey && x.SubjectId == subjectId &&
			                                     x.SubjectType == SubjectType(store));
			if (noteKey == NpcExchangeMemory.Key && store != NpcAgentMemoryStore.Character) return false;
			if ((noteKey == NpcExchangeMemory.Key || noteKey.StartsWith("belief.", StringComparison.Ordinal)) &&
			    !MayWriteScopedMemory(target, expected, sourceFingerprints)) return false;
			if (store == NpcAgentMemoryStore.Character)
			{
				var persons = rows.Select(x => x.SubjectId).Distinct().Count();
				var isNewPerson = !rows.Any(x => x.SubjectId == subjectId);
				if (target is null && isNewPerson && persons >= limits.MaxPeople)
				{
					var evictedSubject = rows.GroupBy(x => x.SubjectId)
						.OrderBy(g => g.Max(x => x.UpdatedOn)).ThenBy(g => g.Min(x => x.Id))
						.First().Key;
					context.NpcAgentMemories.RemoveRange(rows.Where(x => x.SubjectId == evictedSubject));
					rows.RemoveAll(x => x.SubjectId == evictedSubject);
				}

				var subjectNotes = rows.Where(x => x.SubjectId == subjectId).ToArray();
				if (target is null && subjectNotes.Length >= limits.MaxNotesPerPerson)
				{
					var oldest = CharacterNoteToReplace(subjectNotes);
					context.NpcAgentMemories.Remove(oldest);
					rows.Remove(oldest);
				}
			}
			else
			{
				var totalBytes = rows.Sum(x => (long)Utf8Bytes(x.Title, x.Text));
				while ((target is null && rows.Count >= limits.MaxGeneralNotes) ||
				       totalBytes - (target is null ? 0 : Utf8Bytes(target.Title, target.Text)) + bytes > limits.MaxGeneralBytes)
				{
					if (rows.Count == 0) return false;
					var oldest = rows.Where(x => !ReferenceEquals(x, target))
						.OrderBy(x => x.UpdatedOn).ThenBy(x => x.Id).First();
					context.NpcAgentMemories.Remove(oldest);
					rows.Remove(oldest);
					totalBytes -= Utf8Bytes(oldest.Title, oldest.Text);
				}
			}

			// Preserve the distinction between the original recipient and the person
			// who handed the same object back. Never infer responsibility or motives.
			if (receivedItem)
			{
				foreach (var other in rows.Where(x => x.SubjectId != subjectId && x.NoteKey == noteKey && x.Title == "Given"))
				{
					var amended = $"{other.Text} The same item later came back through someone else.";
					if (Utf8Bytes("Recovered", amended) > limits.MaxBytesPerCharacterNote)
						amended = "What you gave this visitor came back through someone else.";
					if (Utf8Bytes("Recovered", amended) > limits.MaxBytesPerCharacterNote) continue;
					other.Title = "Recovered";
					other.Text = amended;
					other.UpdatedOn = DateTime.SpecifyKind(utcNow, DateTimeKind.Utc);
				}
			}

			if (target is null)
			{
				target = new MudSharp.Models.NpcAgentMemory
				{
					ArtificialIntelligenceId = aiId,
					NpcCharacterId = npcCharacterId,
					StoreKind = (int)store,
					SubjectType = SubjectType(store),
					SubjectId = subjectId,
					NoteKey = noteKey,
					CreatedOn = DateTime.SpecifyKind(utcNow, DateTimeKind.Utc)
				};
				context.NpcAgentMemories.Add(target);
			}
			target.Title = title.Trim();
			target.Text = text.Trim();
			target.SourceMetadata = metadata;
			target.UpdatedOn = DateTime.SpecifyKind(utcNow, DateTimeKind.Utc);
			context.SaveChanges();
			return true;
		}
	}

	internal sealed record BudgetSnapshot(long Tokens, int Submitted, int InFlight, int Uncertain, int ThisHour);

	internal static BudgetSnapshot Budget(long? definition = null, long? body = null, TimeProvider? clock = null)
	{
		var now = (clock ?? TimeProvider.System).GetUtcNow().UtcDateTime;
		var day = now.Date;
		var hour = day.AddHours(now.Hour);
		using (new FMDB())
		{
			var query = FMDB.Context.NpcAgentRequestReservations.AsNoTracking()
				.Where(x => x.DayWindowUtc == day);
			if (definition is { } aiId) query = query.Where(x => x.ArtificialIntelligenceId == aiId);
			if (body is { } npcId) query = query.Where(x => x.NpcCharacterId == npcId);
			return query.GroupBy(x => x.DayWindowUtc).Select(g => new BudgetSnapshot(
				g.Sum(x => (x.ActualInputTokens ?? x.ReservedInputTokens) + (x.ActualOutputTokens ?? x.ReservedOutputTokens)),
				g.Count(x => x.WasSubmitted), g.Count(x => x.IsInFlight),
				g.Count(x => x.WasSubmitted && x.IsSettled && (x.ActualInputTokens == null || x.ActualOutputTokens == null)),
				g.Count(x => x.HourWindowUtc == hour && (x.WasSubmitted || !x.IsSettled))))
				.SingleOrDefault() ?? new BudgetSnapshot(0, 0, 0, 0, 0);
		}
	}

	// Only for a primary body's effect-only checkpoint in an independent write scope.
	// On MySQL the joined update is one atomic statement, including legacy characters
	// without an instance row. It also participates in the admission transaction.
	internal static void WritePrimaryEffects(long characterId, long instanceId, string data)
	{
		var context = FMDB.Context;
		var rows = context.Database.ExecuteSql($"""
			UPDATE Characters AS c
			LEFT JOIN CharacterInstances AS i ON i.Id = {instanceId} AND i.CharacterId = c.Id
			SET c.EffectData = {data}, i.EffectData = {data}
			WHERE c.Id = {characterId}
			""");
		// A connection configured to count changed rows reports zero on an identical retry.
		if (rows == 0 && !context.Characters.Any(x => x.Id == characterId))
			throw new InvalidOperationException($"Cannot persist AI NPC intent: character #{characterId} no longer exists.");
	}

	internal sealed record LevelCharge(string Level, int HourlyLimit, (DateTime HourUtc, int Count) LegacyUsage,
		DateTime? FirstReview = null, DateTime? ReviewThrough = null)
	{
		internal bool Permits(DailyUsage usage, DateTime hour)
		{
			var charged = Level switch
			{
				"appraisal" => usage.Appraisal,
				"routine" => usage.Routine,
				"reasoning" => usage.Reasoning,
				_ => int.MaxValue
			};
			var legacy = LegacyUsage.HourUtc == hour ? LegacyUsage.Count : 0;
			return legacy >= 0 && (long)charged + legacy < HourlyLimit;
		}
	}

	internal sealed record DailyUsage(long WorldTokens, long BodyTokens, int Requests, int Attention,
		int Appraisal = 0, int Routine = 0, int Reasoning = 0);

	// A single pass over today's ledger. Count the indexed in-flight rows separately
	// because a request sent just before midnight still occupies a slot.
	internal static DailyUsage UsageForAdmission(IQueryable<NpcAgentRequestReservation> reservations,
		long aiId, long npcCharacterId, DateTime day, DateTime hour)
	{
		return reservations.Where(x => x.DayWindowUtc == day)
			.Select(x => new
			{
				x.DayWindowUtc,
				Tokens = (x.ActualInputTokens ?? x.ReservedInputTokens) + (x.ActualOutputTokens ?? x.ReservedOutputTokens),
				Body = x.ArtificialIntelligenceId == aiId && x.NpcCharacterId == npcCharacterId,
				ThisHour = x.HourWindowUtc == hour && (x.WasSubmitted || !x.IsSettled),
				x.IsAttentionRequest,
				x.ThinkingLevel
			})
			.GroupBy(x => x.DayWindowUtc)
			.Select(g => new DailyUsage(
				g.Sum(x => x.Tokens),
				g.Sum(x => x.Body ? x.Tokens : 0),
				g.Count(x => x.Body && x.ThisHour),
				g.Count(x => x.Body && x.ThisHour && x.IsAttentionRequest),
				g.Count(x => x.Body && x.ThisHour && x.ThinkingLevel == "appraisal"),
				g.Count(x => x.Body && x.ThisHour && x.ThinkingLevel == "routine"),
				g.Count(x => x.Body && x.ThisHour && x.ThinkingLevel == "reasoning")))
			.SingleOrDefault() ?? new DailyUsage(0, 0, 0, 0);
	}

	internal sealed record RequestAllowance(long Definition, long Body, bool Attention, long Input, long Output,
		long Hourly, long AttentionHourly, long Daily)
	{
		internal bool Valid => Definition > 0 && Body > 0 && Input >= 0 && Output >= 0 &&
		                       Hourly > 0 && AttentionHourly >= 0 && Daily > 0;

		internal string Refusal(DailyUsage usage, long worldDaily)
		{
			if (Input > worldDaily - usage.WorldTokens || Output > worldDaily - usage.WorldTokens - Input)
				return "World daily token allowance cannot cover this request";
			if (Input > Daily - usage.BodyTokens || Output > Daily - usage.BodyTokens - Input)
				return "NPC daily token allowance cannot cover this request";
			if (usage.Requests >= Hourly) return "NPC hourly request limit reached";
			return Attention && usage.Attention >= AttentionHourly ? "NPC hourly attention limit reached" : string.Empty;
		}
	}

	// Settled rows are immutable until the following day's prune. Inserts take
	// the policy lock before allocating an ID. Only summarise a contiguous range
	// ending before the oldest unsettled row, including when replies arrive out
	// of order. Recheck the remaining rows and all limits on every admission.
	internal sealed class AdmissionLedger
	{
		private const int RefreshInterval = 512;
		private const int MaximumBodies = 1024;
		private sealed record BodyUsage(long Definition, long Body, long LastId, long Tokens, int Requests, int Attention,
			int Appraisal, int Routine, int Reasoning);
		private sealed record Summary(DateTime Hour, long Through, long WorldTokens,
			Dictionary<(long Definition, long Body), BodyUsage> Bodies);

		private Summary? _summary;
		private int _remaining;

		private static Summary ReadSettled(IQueryable<NpcAgentRequestReservation> reservations, DateTime hour)
		{
			var day = hour.Date;
			var today = reservations.Where(x => x.DayWindowUtc == day);
			var firstOpen = today.Where(x => !x.IsSettled).Min(x => (long?)x.Id) ?? long.MaxValue;
			var totals = today.Where(x => x.Id < firstOpen)
				.GroupBy(x => new { x.ArtificialIntelligenceId, x.NpcCharacterId })
				.Select(g => new BodyUsage(g.Key.ArtificialIntelligenceId, g.Key.NpcCharacterId, g.Max(x => x.Id),
					g.Sum(x => (x.ActualInputTokens ?? x.ReservedInputTokens) + (x.ActualOutputTokens ?? x.ReservedOutputTokens)),
					g.Count(x => x.HourWindowUtc == hour && x.WasSubmitted),
					g.Count(x => x.HourWindowUtc == hour && x.WasSubmitted && x.IsAttentionRequest),
					g.Count(x => x.HourWindowUtc == hour && x.WasSubmitted && x.ThinkingLevel == "appraisal"),
					g.Count(x => x.HourWindowUtc == hour && x.WasSubmitted && x.ThinkingLevel == "routine"),
					g.Count(x => x.HourWindowUtc == hour && x.WasSubmitted && x.ThinkingLevel == "reasoning")))
				.Take(MaximumBodies + 1)
				.ToArray();

			// An unusually large cast falls back to the live aggregate. Never keep
			// a partial summary or a boundary beyond the highest actual ID read.
			if (totals.Length is 0 or > MaximumBodies) return new Summary(hour, 0, 0, []);
			return new Summary(hour, totals.Max(x => x.LastId), totals.Sum(x => x.Tokens),
				totals.ToDictionary(x => (x.Definition, x.Body)));
		}

		internal DailyUsage Read(IQueryable<NpcAgentRequestReservation> reservations, long definition, long body,
			DateTime hour)
		{
			if (_summary?.Hour != hour || _remaining == 0)
			{
				_summary = ReadSettled(reservations, hour);
				_remaining = RefreshInterval;
			}

			_remaining--;
			var through = _summary.Through;
			var recent = UsageForAdmission(reservations.Where(x => x.Id > through), definition, body, hour.Date, hour);
			var previous = _summary.Bodies.GetValueOrDefault((definition, body));
			return new DailyUsage(checked(_summary.WorldTokens + recent.WorldTokens),
				checked((previous?.Tokens ?? 0) + recent.BodyTokens),
				checked((previous?.Requests ?? 0) + recent.Requests),
				checked((previous?.Attention ?? 0) + recent.Attention),
				checked((previous?.Appraisal ?? 0) + recent.Appraisal),
				checked((previous?.Routine ?? 0) + recent.Routine),
				checked((previous?.Reasoning ?? 0) + recent.Reasoning));
		}
	}

	// Only immutable scalar data crosses the accounting boundary. A nonzero ID
	// on a failed commit is a possible charge to release, never permission to send.
	internal sealed record ReservationRequest(RequestAllowance Allowance, LevelCharge? Charge, DateTime Deadline);
	internal sealed record Admission(long Id, string? Refusal = null, DateTime? PreviousReview = null, bool Faulted = false)
	{
		internal bool Approved => Id > 0 && Refusal is null && !Faulted;
	}

	/// <summary>One per world. Used serially by the accounting worker.</summary>
	internal sealed class Admissions
	{
		private readonly AdmissionLedger _ledger = new();
		private DateTime _prunedDay;

		internal Admission Reserve(ReservationRequest work, TimeProvider clock, CancellationToken cancellation)
		{
			var reservation = new NpcAgentRequestReservation();
			try
			{
				return TryReserve(work, clock, cancellation, reservation);
			}
			catch (Exception ex)
			{
				return new(reservation.Id, $"Reservation failed ({ex.GetType().Name})", Faulted: true);
			}
		}

		private Admission TryReserve(ReservationRequest work, TimeProvider clock, CancellationToken cancellation,
			NpcAgentRequestReservation reservation)
		{
			var (request, charge, deadline) = work;
			bool Expired() => cancellation.IsCancellationRequested || clock.GetUtcNow().UtcDateTime >= deadline;
			const string expired = "Cancelled or expired before provider submission";
			if (!request.Valid) return new(0, "Invalid request allowance");
			if (Expired()) return new(0, expired);

			using (FMDB.BeginIndependentScope(requireWrites: true, timeoutSeconds: AccountingTimeoutSeconds))
			using (new FMDB())
			{
				var context = FMDB.Context;
				using var transaction = context.Database.BeginTransaction();
				var policy = context.NpcAgentWorldPolicies
					.FromSqlRaw("SELECT * FROM NpcAgentWorldPolicies WHERE Id = 1 FOR UPDATE")
					.AsNoTracking()
					.SingleOrDefault();
				if (Expired()) return new(0, expired);
				if (policy is null || !policy.IsActive || policy.MaxConcurrentRequests <= 0 ||
				    policy.WorldDailyTokenLimit <= 0)
					return new(0, "World service or world allowance disabled");

				var now = clock.GetUtcNow().UtcDateTime;
				var day = now.Date;
				var hour = day.AddHours(now.Hour);
				var reservations = context.NpcAgentRequestReservations;
				if (reservations.Count(x => x.IsInFlight) >= policy.MaxConcurrentRequests)
					return new(0, "World concurrency limit reached");

				if (charge?.FirstReview is { } first)
				{
					// The last character autosave may predate a committed review.
					// Check the first due instant, including coalesced and overnight
					// reviews. Ticks preserve the exact instants used by effect XML.
					var oldestHour = hour.AddHours(-1);
					var through = reservations
						.Where(x => x.HourWindowUtc >= oldestHour && x.ArtificialIntelligenceId == request.Definition &&
						            x.NpcCharacterId == request.Body && x.WasSubmitted && x.ReviewThroughUtcTicks >= first.Ticks)
						.Max(x => x.ReviewThroughUtcTicks);
					if (through.HasValue)
						return new(0, "Scheduled review already submitted", new DateTime(through.Value, DateTimeKind.Utc));
					if (charge.ReviewThrough is not { } last || last < first || last > now ||
					    now - first >= NpcEmbodiedIntentEffect.ReviewGrace)
						return new(0, "Scheduled review is no longer due");
				}

				var usage = _ledger.Read(reservations, request.Definition, request.Body, hour);
				var reason = request.Refusal(usage, policy.WorldDailyTokenLimit);
				if (reason.Length > 0) return new(0, reason);
				if (charge is not null && !charge.Permits(usage, hour))
					return new(0, $"{charge.Level} hourly limit reached");

				if (_prunedDay != day)
				{
					// Preserve still-actionable receipts across midnight. At most
					// one extra day of the few review rows survives this prune.
					var cutoff = (now - NpcEmbodiedIntentEffect.ReviewGrace).Ticks;
					reservations.Where(x => x.DayWindowUtc < day && !x.IsInFlight &&
					                        (x.ReviewThroughUtcTicks == null || x.ReviewThroughUtcTicks <= cutoff))
						.ExecuteDelete();
				}

				reservation.ArtificialIntelligenceId = request.Definition;
				reservation.NpcCharacterId = request.Body;
				reservation.IsAttentionRequest = request.Attention;
				reservation.ThinkingLevel = charge?.Level;
				reservation.ReviewThroughUtcTicks = charge?.ReviewThrough?.Ticks;
				reservation.HourWindowUtc = hour;
				reservation.DayWindowUtc = day;
				reservation.ReservedInputTokens = request.Input;
				reservation.ReservedOutputTokens = request.Output;
				reservation.IsInFlight = true;
				reservation.WasSubmitted = true;
				reservations.Add(reservation);
				if (Expired()) return new(0, expired);
				context.SaveChanges();
				if (Expired()) return new(0, expired);
				transaction.Commit();
				_prunedDay = day;
				return new(reservation.Id);
			}
		}
	}

	private const uint AccountingTimeoutSeconds = 5;

	public static bool SettleReservation(long reservationId, long? actualInputTokens,
		long? actualOutputTokens, bool requestMayHaveBeenSubmitted)
	{
		if (reservationId <= 0 || actualInputTokens < 0 || actualOutputTokens < 0) return false;
		using (FMDB.BeginIndependentScope(requireWrites: true, timeoutSeconds: AccountingTimeoutSeconds))
		using (new FMDB())
		{
			// The guard is part of the write. A retry after a lost acknowledgement
			// cannot replace an earlier settlement, including an uncertain charge.
			var input = requestMayHaveBeenSubmitted ? actualInputTokens : 0L;
			var output = requestMayHaveBeenSubmitted ? actualOutputTokens : 0L;
			return FMDB.Context.NpcAgentRequestReservations
				.Where(x => x.Id == reservationId && !x.IsSettled)
				.ExecuteUpdate(setters => setters
					.SetProperty(x => x.IsInFlight, false)
					.SetProperty(x => x.IsSettled, true)
					.SetProperty(x => x.WasSubmitted, requestMayHaveBeenSubmitted)
					.SetProperty(x => x.ActualInputTokens, input)
					.SetProperty(x => x.ActualOutputTokens, output)) == 1;
		}
	}

	/// <summary>Call during startup. Uncertain submitted work retains its token reservation but frees concurrency.</summary>
	public static int RecoverAbandonedReservations()
	{
		using (FMDB.BeginIndependentScope(requireWrites: true, timeoutSeconds: AccountingTimeoutSeconds))
		using (new FMDB())
		{
			var context = FMDB.Context;
			var rows = context.NpcAgentRequestReservations.Where(x => x.IsInFlight).ToArray();
			foreach (var row in rows)
			{
				row.IsInFlight = false;
				row.IsSettled = true;
				// Older versions could persist an unsubmitted reservation separately.
				row.ActualInputTokens = row.WasSubmitted ? null : 0;
				row.ActualOutputTokens = row.WasSubmitted ? null : 0;
			}
			context.SaveChanges();
			return rows.Length;
		}
	}

	private static NpcAgentWorldPolicy FromRecord(MudSharp.Models.NpcAgentWorldPolicy row)
	{
		return new NpcAgentWorldPolicy
		{
			IsActive = row.IsActive,
			Model = row.Model,
			ReasoningEffort = row.ReasoningEffort,
			StandardModel = row.StandardModel,
			FeaturedModel = row.FeaturedModel,
			StandardReasoningEffort = row.StandardReasoningEffort,
			FeaturedReasoningEffort = row.FeaturedReasoningEffort,
			WorldDailyTokenLimit = row.WorldDailyTokenLimit,
			MaxConcurrentRequests = row.MaxConcurrentRequests,
			MaxCharacterPeople = row.MaxCharacterPeople,
			MaxNotesPerPerson = row.MaxNotesPerPerson,
			MaxBytesPerNote = row.MaxBytesPerNote,
			MaxGeneralNotes = row.MaxGeneralNotes,
			MaxGeneralBytes = row.MaxGeneralBytes,
			AttentionModel = row.AttentionModel,
			AttentionReasoningEffort = row.AttentionReasoningEffort,
			AttentionMaxInputTokens = row.AttentionMaxInputTokens,
			AttentionMaxOutputTokens = row.AttentionMaxOutputTokens,
			Standard = new NpcAgentBudgetTier
			{
				MaxInputTokens = row.StandardMaxInputTokens,
				MaxOutputTokens = row.StandardMaxOutputTokens,
				HourlyRequests = row.StandardHourlyRequests,
				DailyTokens = row.StandardDailyTokens
			},
			Featured = new NpcAgentBudgetTier
			{
				MaxInputTokens = row.FeaturedMaxInputTokens,
				MaxOutputTokens = row.FeaturedMaxOutputTokens,
				HourlyRequests = row.FeaturedHourlyRequests,
				DailyTokens = row.FeaturedDailyTokens
			},
		};
	}

	private static void CopyToRecord(NpcAgentWorldPolicy policy, MudSharp.Models.NpcAgentWorldPolicy row)
	{
		row.IsActive = policy.IsActive;
		row.Model = policy.Model;
		row.ReasoningEffort = policy.ReasoningEffort;
		row.StandardModel = policy.StandardModel;
		row.FeaturedModel = policy.FeaturedModel;
		row.StandardReasoningEffort = policy.StandardReasoningEffort;
		row.FeaturedReasoningEffort = policy.FeaturedReasoningEffort;
		row.WorldDailyTokenLimit = policy.WorldDailyTokenLimit;
		row.MaxConcurrentRequests = policy.MaxConcurrentRequests;
		row.MaxCharacterPeople = policy.MaxCharacterPeople;
		row.MaxNotesPerPerson = policy.MaxNotesPerPerson;
		row.MaxBytesPerNote = policy.MaxBytesPerNote;
		row.MaxGeneralNotes = policy.MaxGeneralNotes;
		row.MaxGeneralBytes = policy.MaxGeneralBytes;
		row.AttentionModel = policy.AttentionModel;
		row.AttentionReasoningEffort = policy.AttentionReasoningEffort;
		row.AttentionMaxInputTokens = policy.AttentionMaxInputTokens;
		row.AttentionMaxOutputTokens = policy.AttentionMaxOutputTokens;
		row.StandardMaxInputTokens = policy.Standard.MaxInputTokens;
		row.StandardMaxOutputTokens = policy.Standard.MaxOutputTokens;
		row.StandardHourlyRequests = policy.Standard.HourlyRequests;
		row.StandardDailyTokens = policy.Standard.DailyTokens;
		row.FeaturedMaxInputTokens = policy.Featured.MaxInputTokens;
		row.FeaturedMaxOutputTokens = policy.Featured.MaxOutputTokens;
		row.FeaturedHourlyRequests = policy.Featured.HourlyRequests;
		row.FeaturedDailyTokens = policy.Featured.DailyTokens;
	}

	private static void ValidatePolicy(NpcAgentWorldPolicy policy)
	{
		if ((policy.IsActive && string.IsNullOrWhiteSpace(policy.StandardModel) && string.IsNullOrWhiteSpace(policy.FeaturedModel)) || string.IsNullOrWhiteSpace(policy.ReasoningEffort) ||
		    (policy.AttentionMaxInputTokens > 0 && string.IsNullOrWhiteSpace(policy.AttentionModel)) ||
		    policy.Model.Length > 100 || policy.StandardModel.Length > 100 || policy.FeaturedModel.Length > 100 || policy.AttentionModel.Length > 100 ||
		    policy.ReasoningEffort.Length > 16 || policy.AttentionReasoningEffort.Length > 16 ||
		    policy.WorldDailyTokenLimit < 0 || policy.MaxConcurrentRequests < 0 ||
		    policy.AttentionMaxInputTokens < 0 || policy.AttentionMaxOutputTokens < 0 ||
		    policy.MaxCharacterPeople is < 1 or > MaxCharacterPeople ||
		    policy.MaxNotesPerPerson is < 1 or > MaxNotesPerPerson ||
		    policy.MaxBytesPerNote is < 1 or > MaxBytesPerNote ||
		    policy.MaxGeneralNotes is < 1 or > MaxGeneralNotes ||
		    policy.MaxGeneralBytes is < 1 or > MaxGeneralBytes)
		{
			throw new ArgumentException("NPC agent policy contains invalid limits or model settings.", nameof(policy));
		}
		if (policy.IsActive && (policy.WorldDailyTokenLimit <= 0 || policy.MaxConcurrentRequests <= 0))
		{
			throw new ArgumentException("An active NPC agent policy requires world token and concurrency limits.", nameof(policy));
		}
		ValidateTier(policy.Standard, nameof(policy.Standard));
		ValidateTier(policy.Featured, nameof(policy.Featured));
	}

	private static void ValidateTier(NpcAgentBudgetTier tier, string parameterName)
	{
		if (tier is null || tier.MaxInputTokens < 0 || tier.MaxOutputTokens < 0 ||
		    tier.HourlyRequests < 0 || tier.DailyTokens < 0)
		{
			throw new ArgumentException("NPC agent budget tier contains invalid limits.", parameterName);
		}
	}

	private static bool ValidLimits(NpcAgentMemoryLimits limits)
	{
		return limits.MaxPeople is >= 1 and <= MaxCharacterPeople &&
		       limits.MaxNotesPerPerson is >= 1 and <= MaxNotesPerPerson &&
		       limits.MaxBytesPerCharacterNote is >= 1 and <= MaxBytesPerNote &&
		       limits.MaxGeneralNotes is >= 1 and <= MaxGeneralNotes &&
		       limits.MaxGeneralBytes is >= 1 and <= MaxGeneralBytes;
	}

	private static int TrimRows(MudSharp.Database.FuturemudDatabaseContext context,
		List<MudSharp.Models.NpcAgentMemory> rows, NpcAgentMemoryLimits limits, NpcAgentMemoryStore store)
	{
		var toRemove = new List<MudSharp.Models.NpcAgentMemory>();
		if (store == NpcAgentMemoryStore.General)
		{
			var remainingBytes = rows.Sum(x => (long)Utf8Bytes(x.Title, x.Text));
			foreach (var oldest in rows.OrderBy(x => x.UpdatedOn).ThenBy(x => x.Id))
			{
				if (rows.Count - toRemove.Count <= limits.MaxGeneralNotes && remainingBytes <= limits.MaxGeneralBytes) break;
				toRemove.Add(oldest);
				remainingBytes -= Utf8Bytes(oldest.Title, oldest.Text);
			}
		}
		else
		{
			var retainedPeople = rows.GroupBy(x => x.SubjectId)
				.OrderByDescending(group => group.Max(x => x.UpdatedOn))
				.ThenBy(group => group.Min(x => x.Id))
				.Take(limits.MaxPeople)
				.Select(group => group.Key)
				.ToHashSet();
			foreach (var personGroup in rows.GroupBy(x => x.SubjectId))
			{
				var personRows = personGroup.OrderByDescending(x => x.UpdatedOn).ThenBy(x => x.Id).ToArray();
				var keep = retainedPeople.Contains(personGroup.Key)
					? personRows.Take(limits.MaxNotesPerPerson)
						.Where(x => Utf8Bytes(x.Title, x.Text) <= limits.MaxBytesPerCharacterNote)
						.ToHashSet()
					: new HashSet<MudSharp.Models.NpcAgentMemory>();
				toRemove.AddRange(personRows.Where(x => !keep.Contains(x)));
			}
		}

		if (toRemove.Count > 0) context.NpcAgentMemories.RemoveRange(toRemove);
		return toRemove.Count;
	}

	internal static string[] MeaningfulTerms(string? query)
	{
		if (string.IsNullOrWhiteSpace(query)) return Array.Empty<string>();
		var stopWords = new HashSet<string>(StringComparer.Ordinal)
		{
			"about", "after", "again", "against", "also", "been", "before", "being", "could", "from",
			"have", "into", "just", "more", "most", "other", "over", "such", "than", "that", "their",
			"there", "these", "they", "this", "those", "through", "under", "very", "were", "what", "when",
			"where", "which", "while", "will", "with", "would", "your"
		};
		return query.ToLowerInvariant()
			.Split(new[] { ' ', '\t', '\r', '\n', ',', '.', ';', ':', '!', '?', '"', '\'', '(', ')', '[', ']' },
				StringSplitOptions.RemoveEmptyEntries)
			.Where(x => x.Length >= 3 && !stopWords.Contains(x))
			.Distinct(StringComparer.Ordinal)
			.Take(12)
			.ToArray();
	}

	internal static int RelevanceScore(string title, string text, IReadOnlyCollection<string> terms)
	{
		var normalizedTitle = title.ToLowerInvariant();
		var normalizedText = text.ToLowerInvariant();
		var score = 0;
		foreach (var term in terms)
		{
			if (normalizedTitle.Contains(term, StringComparison.Ordinal)) score += 3;
			if (normalizedText.Contains(term, StringComparison.Ordinal)) score++;
		}
		return score;
	}

	private static string SubjectType(NpcAgentMemoryStore store) =>
		store == NpcAgentMemoryStore.Character ? "Character" : "None";

	internal static int Utf8Bytes(string title, string text) =>
		Encoding.UTF8.GetByteCount(title) + Encoding.UTF8.GetByteCount(text);

	private static bool DependenciesAreCurrent(string metadata,
		IReadOnlyDictionary<long, string>? currentDocumentFingerprints)
	{
		if (string.IsNullOrWhiteSpace(metadata) || metadata == "[]") return true;
		var dependencies = ReadSourceData(metadata)?.Documents;
		return dependencies is not null && dependencies.All(x => x is not null && currentDocumentFingerprints is not null &&
			currentDocumentFingerprints.TryGetValue(x.DocumentId, out var fingerprint) &&
			string.Equals(fingerprint, x.Fingerprint, StringComparison.Ordinal));
	}
}
