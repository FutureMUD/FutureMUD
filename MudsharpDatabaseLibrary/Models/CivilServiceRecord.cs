#nullable enable
namespace MudSharp.Models;

/// <summary>One versioned case, plot, or service policy within an economic jurisdiction.</summary>
public partial class CivilServiceRecord
{
	public long EconomicZoneId { get; set; }
	public string Kind { get; set; } = null!;
	public string RecordKey { get; set; } = null!;
	public string Definition { get; set; } = null!;
	public long Revision { get; set; }
}
