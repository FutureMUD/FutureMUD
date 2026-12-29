#nullable enable

using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Components;

namespace MudSharp.GameItems;

internal static class PlayingCardCustody
{
	internal const string Reserved = "the goods include cards, dice or furniture currently in play";

	internal static bool InUse(IGameItem item) => item.GetItemType<IPlayingCard>()?.IsFan == true ||
		item.GetItemType<IPlayingCardPack>()?.InPlay == true ||
		item.GetItemType<DiceGameItemComponent>()?.InPlay == true || CardSession.IsSurface(item);

	internal static bool ContainsReservation(IGameItem item) => InUse(item) ||
		item.DeepItems?.Any(child => child != item && InUse(child)) == true;

	// DeepCopy exposes each parent as it goes. Refuse the whole operation before it creates the first shell.
	internal static bool PreventsCopy(IGameItem root)
	{
		static bool Protected(IGameItem item) => item.IsItemType<IPlayingCard>() || InUse(item);
		return Protected(root) || root.DeepItems?.Any(child => child != root && Protected(child)) == true;
	}
}
