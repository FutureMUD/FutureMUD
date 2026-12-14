#nullable enable
using System.Runtime.CompilerServices;

namespace MudSharp.NPC.AI;

/// <summary>Part of a peer participant's short-term perception. The text is already in that body's language and perspective.</summary>
internal sealed class NpcAgentRoomConversation(long definition, long room, int layer)
{
	private readonly Queue<(DateTime Time, long Turn, string Line, long? FromRoom, long? FromPerson)> _lines = [];
	public long Definition { get; } = definition;
	public bool Matches(long ai, long roomId, int roomLayer) => ai == Definition && roomId == room && roomLayer == layer;

	public void Record(DateTime now, long turn, string line, long? fromRoom = null, long? fromPerson = null)
	{
		while (_lines.Count >= 5) _lines.Dequeue();
		var plain = line.RawText().ReplaceLineEndings(" ").Trim();
		if (plain.Length > 256) plain = plain[..(char.IsHighSurrogate(plain[255]) ? 255 : 256)];
		_lines.Enqueue((now, turn, plain, fromRoom, fromPerson));
	}

	internal bool ObservedFrom(long roomId, long personId) =>
		_lines.Any(x => x.FromRoom == roomId || x.FromPerson == personId);

	internal (DateTime Time, long Turn, string Line)[] Snapshot(DateTime now, TimeSpan lifetime, long currentTurn) =>
		_lines.Where(x => now - x.Time < lifetime && x.Turn != currentTurn).TakeLast(4)
			.Select(x => (x.Time, x.Turn, x.Line)).ToArray();

	public string[] Before(DateTime now, TimeSpan lifetime, long currentTurn)
	{
		return Snapshot(now, lifetime, currentTurn).Select(x => x.Line).ToArray();
	}
}

internal sealed partial class NpcAgentRuntime
{
	private readonly ConditionalWeakTable<ICharacter, NpcAgentRoomConversation> _roomConversations = new();

	private void RecordRoomRemark(ICharacter npc, AIControlledAI ai, long turn, string text)
	{
		if (!ai.EmbodiedEnabled || !ai.AttendPeerSpeech || npc.Location is not { } room) return;
		if (!_roomConversations.TryGetValue(npc, out var scene) || !scene.Matches(ai.Id, room.Id, (int)npc.RoomLayer))
		{
			_roomConversations.Remove(npc);
			scene = new(ai.Id, room.Id, (int)npc.RoomLayer);
			_roomConversations.Add(npc, scene);
		}
		scene.Record(Now, turn, text);
	}

	private string[]? RecentRoomRemarks(Turn t) =>
		t.AI.AttendPeerSpeech && t.Npc.Location is { } room && _roomConversations.TryGetValue(t.Npc, out var scene) &&
		scene.Matches(t.AI.Id, room.Id, (int)t.Npc.RoomLayer)
			? scene.Before(Now, t.AI.SessionTimeout, t.Number) : null;
}
