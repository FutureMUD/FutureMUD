#nullable enable

namespace MudSharp.NPC.Templates;

/// <summary>Maximum authority for the ordinary dead NPC maintenance task.</summary>
public enum NpcCleanupPolicy
{
	Keep,
	Archive,
	Delete
}
