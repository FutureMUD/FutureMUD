#nullable enable

namespace MudSharp.Models;

public class TableGameLicence
{
	public string? Handling { get; set; }
	public long Id { get; set; }
	public long RoomId { get; set; }
	public long SurfaceId { get; set; }
	public long RulesId { get; set; }
	public int Revision { get; set; }
	public long CurrencyId { get; set; }
	public decimal MaximumUnit { get; set; }
	public bool InvitationOnly { get; set; }
	public long? EligibilityProgId { get; set; }
	public string Keeper { get; set; } = string.Empty;
}
