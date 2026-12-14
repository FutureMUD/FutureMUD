#nullable enable

using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using MudSharp.Database;

namespace MudSharp.NPC.AI;

public static partial class NpcAgentStore
{
	// Raw identity keys stay in the engine, separate from a belief's in-character attribution.
	// Older rows have a bare array of reference document fingerprints.
	private sealed record SourceRecord(DocumentFingerprint[] Documents, long? SourcePerson);

	internal static string SourceData(IReadOnlyDictionary<long, string>? sources, long? person)
	{
		var documents = sources?.Select(x => new DocumentFingerprint(x.Key, x.Value)).ToArray() ?? [];
		return person is > 0 ? JsonSerializer.Serialize(new SourceRecord(documents, person)) : JsonSerializer.Serialize(documents);
	}

	private static SourceRecord? ReadSourceData(string value)
	{
		if (string.IsNullOrWhiteSpace(value)) return new([], null);
		try
		{
			if (value.TrimStart().StartsWith('['))
				return JsonSerializer.Deserialize<DocumentFingerprint[]>(value) is { } legacy ? new(legacy, null) : null;
			return JsonSerializer.Deserialize<SourceRecord>(value) is { Documents: not null, SourcePerson: > 0 } record ? record : null;
		}
		catch (JsonException) { return null; }
	}

	internal static bool AboutPerson(long? subject, string key, string metadata, long person) =>
		person > 0 && (subject == person || key == NpcSocialMemory.Key(person) || ReadSourceData(metadata)?.SourcePerson == person);

	internal static IReadOnlyList<NpcAgentMemoryNote> AdministrativeNotes(long ai, long body, long? person)
	{
		if (ai < 1 || body < 1) return [];
		using (new FMDB())
		{
			return FMDB.Context.NpcAgentMemories.AsNoTracking().Where(x => x.ArtificialIntelligenceId == ai &&
					x.NpcCharacterId == body).OrderByDescending(x => x.UpdatedOn).ThenBy(x => x.Id)
				.AsEnumerable().Where(x => person.HasValue
					? AboutPerson(x.SubjectId, x.NoteKey, x.SourceMetadata, person.Value)
					: x.StoreKind == (int)NpcAgentMemoryStore.General)
				.Select(x => new NpcAgentMemoryNote(x.Id, (NpcAgentMemoryStore)x.StoreKind, x.SubjectId,
					x.Title, x.Text, x.SourceMetadata, x.UpdatedOn, x.NoteKey)).ToArray();
		}
	}

	// Called inside the same independent save as the associated intent. No game action is replayed.
	internal static int StageRemoval(long ai, long body, long? person, long? noteId)
	{
		if (ai < 1 || body < 1 || (person is > 0) == (noteId is > 0)) throw new ArgumentOutOfRangeException(nameof(body));
		using (new FMDB())
		{
			var rows = FMDB.Context.NpcAgentMemories.Where(x => x.ArtificialIntelligenceId == ai && x.NpcCharacterId == body)
				.AsEnumerable().Where(x => person.HasValue ? AboutPerson(x.SubjectId, x.NoteKey, x.SourceMetadata, person.Value)
					: x.Id == noteId).ToArray();
			FMDB.Context.NpcAgentMemories.RemoveRange(rows);
			return rows.Length;
		}
	}

	internal static int RemoveNotes(long ai, long body, long? person, long? noteId)
	{
		using (FMDB.BeginIndependentScope(requireWrites: true))
		using (new FMDB())
		{
			var count = StageRemoval(ai, body, person, noteId);
			FMDB.Context.SaveChanges();
			return count;
		}
	}
}
