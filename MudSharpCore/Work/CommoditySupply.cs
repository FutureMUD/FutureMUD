#nullable enable

namespace MudSharp.Work;

/// <summary>Ordinary produce can carry a yield tag. Reserved stock needs an explicit request.</summary>
internal static class CommoditySupply
{
	internal static bool AcceptsTag(IFuturemud world, ITag? required, ITag? supplied)
	{
		if (required is not null) return supplied?.IsA(required) == true;
		if (supplied is null) return true;

		var reserved = world.GetStaticLong("ReservedPlantingStockTag");
		if (reserved <= 0) return true;
		return supplied.Id != reserved && (world.Tags.Get(reserved) is not { } tag || !supplied.IsA(tag));
	}
}
