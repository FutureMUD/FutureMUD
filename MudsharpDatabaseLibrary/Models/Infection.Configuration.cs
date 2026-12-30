#nullable enable
namespace MudSharp.Models;

public partial class Infection
{
	public string? ExtraInformation { get; set; }
	public long? SeveredItemId { get; set; }
	public virtual GameItem? SeveredItem { get; set; }
}
