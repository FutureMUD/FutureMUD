#nullable enable

namespace MudSharp.Models;

public partial class Terrain
{
	public string? LayerNames { get; set; }
	public string? GroundHazard { get; set; }
}

public partial class Liquid
{
	public string? EntryWarning { get; set; }
}
