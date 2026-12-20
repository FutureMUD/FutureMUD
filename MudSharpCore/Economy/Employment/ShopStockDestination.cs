using MudSharp.Construction;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

#nullable enable

namespace MudSharp.Economy.Employment;

/// <summary>Choose a destination when an order is issued. A paid delivery must still find the same stall there.</summary>
internal static class ShopStockDestination
{
	internal static IRoom? Counter(IShop shop) => shop switch
	{
		IPermanentShop premises => premises.ShopfrontRooms.FirstOrDefault(),
		ITransientShop { CurrentStall: { } stall } when stall.Shop?.Id == shop.Id => stall.Parent.Location,
		_ => null
	};

	internal static bool Contains(IShop shop, IRoom room) => shop is IPermanentShop premises
		? premises.AllShopRooms.Any(x => x.Id == room.Id)
		: Counter(shop)?.Id == room.Id;

	internal static bool TryStall(IShop shop, IRoom destination, long? stallId, out IShopStall? stall,
		out string reason)
	{
		stall = null;
		reason = string.Empty;
		if (shop is IPermanentShop && stallId is null)
		{
			return true;
		}

		if (shop is not ITransientShop { CurrentStall: { } current } || current.Shop?.Id != shop.Id ||
		    current.Parent.Id != stallId || current.Parent.Location?.Id != destination.Id ||
		    current.Parent.Deleted || current.Parent.Destroyed || current is not IOpenable { IsOpen: true })
		{
			reason = "The original stall must be linked to the receiving shop, open and set up at the delivery location.";
			return false;
		}

		stall = current;
		return true;
	}
}
