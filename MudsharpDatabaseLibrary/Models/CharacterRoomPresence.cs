using System;

#nullable enable
namespace MudSharp.Models;

public class CharacterRoomPresence
{
	public long Id { get; set; }
	public long CharacterId { get; set; }
	public long CharacterInstanceId { get; set; }
	public long RoomId { get; set; }
	public DateTime EnteredUtc { get; set; }
	public DateTime? ExitedUtc { get; set; }
	public bool ExitCertain { get; set; }
}

public class CharacterRoomPresenceCoverage
{
	public int Id { get; set; }
	public DateTime TrackingFromUtc { get; set; }
}
