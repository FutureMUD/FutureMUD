#nullable enable

namespace MudSharp.Models;

/// <summary>Builder permission to offer a particular unlicensed game. An unbound draft grants nothing.</summary>
public class GamingOperation
{
	public string? Handling { get; set; }
	public long Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public int Version { get; set; } = 1;
	public bool Enabled { get; set; }
	public long? RoomId { get; set; }
	public long? SurfaceId { get; set; }
	public long? RulesId { get; set; }
	public int Revision { get; set; }
	public long? CalendarId { get; set; }
	public int Opens { get; set; }
	public int Closes { get; set; }
	public long? CurrencyId { get; set; }
	public decimal MaximumUnit { get; set; }
	public long? KeeperId { get; set; }
	public long? KeeperProgId { get; set; }
	public long? AdmissionProgId { get; set; }
	public long? PropertyId { get; set; }
	public long? LawId { get; set; }
	public bool AllowNpcs { get; set; }
	public bool Professional { get; set; }
	public long? SecuritySiteId { get; set; }
	public decimal HouseFee { get; set; }
}
