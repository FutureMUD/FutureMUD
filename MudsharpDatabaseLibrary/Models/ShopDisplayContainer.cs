#nullable enable

using System.Collections.Generic;

namespace MudSharp.Models;

public partial class Shop
{
	public virtual ICollection<ShopDisplayContainer> DisplayContainers { get; set; } = new HashSet<ShopDisplayContainer>();
}

public class ShopDisplayContainer
{
	public long ShopId { get; set; }
	public long GameItemId { get; set; }
	public virtual Shop Shop { get; set; } = null!;
	public virtual GameItem GameItem { get; set; } = null!;
}
