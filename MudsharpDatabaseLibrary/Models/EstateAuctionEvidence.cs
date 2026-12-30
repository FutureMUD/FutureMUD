#nullable enable

namespace MudSharp.Models;

/// <summary>One relisting decision per auction house, estate and asset, independent of the number of sales.</summary>
public class EstateAuctionEvidence
{
	public long AuctionHouseId { get; set; }
	public long EstateId { get; set; }
	public long AssetId { get; set; }
	public string AssetType { get; set; } = string.Empty;
	public bool HadUnsold { get; set; }
	public virtual Estate Estate { get; set; } = null!;
}
