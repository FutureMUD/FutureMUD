using System;

namespace MudSharp.Models;

public class NpcAgentMemory
{
	public long Id { get; set; }
	public long ArtificialIntelligenceId { get; set; }
	public long NpcCharacterId { get; set; }
	public int StoreKind { get; set; }
	public string SubjectType { get; set; }
	public long? SubjectId { get; set; }
	public string NoteKey { get; set; }
	public string Title { get; set; }
	public string Text { get; set; }
	public string SourceMetadata { get; set; }
	public DateTime CreatedOn { get; set; }
	public DateTime UpdatedOn { get; set; }
}
