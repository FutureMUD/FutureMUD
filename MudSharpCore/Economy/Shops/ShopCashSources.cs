#nullable enable

using MudSharp.Economy.Currency;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;

namespace MudSharp.Economy.Shops;

internal static class ShopCashSources
{
	internal static IEnumerable<IGameItem> Registers(IShop shop)
	{
		if (shop is IPermanentShop permanent) return permanent.TillItems;
		if (shop is not ITransientShop { IsTrading: true, CurrentStall: { IsTrading: true } stall } ||
		    stall.Shop != shop || stall.Parent is not { Deleted: false, Destroyed: false, IsInProtectedCustody: false,
			    InInventoryOf: null, ContainedIn: null, Location: not null } item ||
		    item is GameItem { IsTemporaryCopy: true } or GameItem { HasSupersedingInstance: true } ||
		    item.SpellCreationOrigin?.IsTemporary == true) return [];

		return [item];
	}

	// A stall displays wares and can hold containers owned by other people.
	// Only direct, shop-owned takings are cash. A permanent till retains its
	// established treatment of change inside nested cash boxes.
	internal static List<ICurrencyPile> Coins(IShop shop, IEnumerable<IGameItem> registers)
	{
		IEnumerable<ICurrencyPile> piles;
		if (shop is ITransientShop { CurrentStall: { } stall })
		{
			if (!registers.Any(x => ReferenceEquals(x, stall.Parent)) ||
			    !Registers(shop).Any(x => ReferenceEquals(x, stall.Parent))) return [];
			piles = stall.Contents
				.Where(x => x.ContainedIn == stall.Parent && x.InInventoryOf is null && !x.Deleted && !x.Destroyed &&
				            x is not (GameItem { IsTemporaryCopy: true } or GameItem { HasSupersedingInstance: true }) &&
				            !x.IsInProtectedCustody && x.IsOwnedBy(shop) && !x.AffectedBy<ItemOnDisplayInShop>())
				.Select(x => x.GetItemType<ICurrencyPile>())
				.OfType<ICurrencyPile>();
		}
		else if (shop is IPermanentShop)
		{
			piles = registers.RecursiveGetItems<ICurrencyPile>();
		}
		else return [];

		return piles
			.Where(x => x.Currency == shop.Currency && !SpellOwnedItemValuePolicy.ContainsTemporaryValue(x.Parent))
			.DistinctBy(x => x.Parent.Id)
			.ToList();
	}
}
