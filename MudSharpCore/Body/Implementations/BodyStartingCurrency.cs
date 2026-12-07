#nullable enable
using MudSharp.Character;
using MudSharp.Economy.Currency;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.Body.Implementations;

public partial class Body
{
	internal sealed record StartingCurrencyPlacement(string Destination, Action Apply, Action Undo, Action Notify);

	internal StartingCurrencyPlacement? PrepareStartingCurrency(ICurrency currency, Dictionary<ICoin, int> coins)
	{
		var draft = (GameItem)CurrencyGameItemComponentProto.CreateNewCurrencyPile(currency, coins, temporary: true);
		draft.SetCurrencyPreviewOwner(Actor);
		var carriedWeight = CarriedItems.Sum(x => x.Weight);
		var limit = Race.GetMaximumLiftWeight(Actor);
		var accessibles = new List<IGameItem>();
		var seen = new HashSet<IGameItem>(ReferenceEqualityComparer.Instance);
		void Visit(IGameItem item)
		{
			if (!seen.Add(item) || !Actor.CanReachItem(item).Truth) return;
			accessibles.Add(item);
			if (item.GetItemType<IOpenable>()?.IsOpen == false || item.GetItemType<IContainer>() is not { } container) return;
			foreach (var child in container.Contents) Visit(child);
		}
		foreach (var item in HeldOrWieldedItems.Concat(WornItems)) Visit(item);

		bool FitsAncestors(IGameItem? parent, double extraWeight)
		{
			for (; parent is not null; parent = parent.ContainedIn)
			{
				if (parent.GetItemType<IContainer>() is not { } container || extraWeight > container.RemainingContentsWeight) return false;
			}
			return true;
		}

		var addedWeight = coins.Sum(x => x.Key.Weight * x.Value);
		foreach (var item in accessibles)
		{
			if (item.GetItemType<CurrencyGameItemComponent>() is not { } pile || pile.Currency != currency ||
			    carriedWeight + addedWeight > limit || !FitsAncestors(item.ContainedIn, addedWeight)) continue;
			var before = pile.Coins.ToDictionary(x => x.Item1, x => x.Item2);
			var after = new Dictionary<ICoin, int>(before);
			if (coins.Any(x => after.GetValueOrDefault(x.Key) > int.MaxValue - x.Value)) continue;
			foreach (var coin in coins) after[coin.Key] = after.GetValueOrDefault(coin.Key) + coin.Value;
			return new(item.ContainedIn is { } parent ? $"in {parent.HowSeen(Actor)}" : "in your existing coins",
				() => { pile.ReplacePreparedCoins(after); pile.MarkPreparedCoinsChanged(); },
				() => { pile.ReplacePreparedCoins(before); pile.MarkPreparedCoinsChanged(); },
				pile.NotifyCurrencyTransferDebit);
		}

		if (carriedWeight + draft.Weight > limit) return null;
		foreach (var item in accessibles)
		{
			if (item.GetItemType<IOpenable>()?.IsOpen == false || CurrencyContainer.Capture(item) is not { } target ||
			    item.GetItemType<IWearable>()?.CurrentProfile?.RequireContainerIsEmpty == true ||
			    !target.Container.CanPut(draft) || !FitsAncestors(item.ContainedIn, draft.Weight)) continue;
			return NewPile($"in {item.HowSeen(Actor)}", () =>
			{
				draft.SetPreparedCurrencyCustody(null, item, null);
				target.Storage.Add(draft);
				target.StorageOwner.Changed = true;
			}, () => { target.Storage.Remove(draft); target.StorageOwner.Changed = true; });
		}

		if (!CanGet(draft, 0, ItemCanGetIgnore.None, false) || PrepareGetPlacement(draft, false)?.Hand is not { } hand) return null;
		var description = $"{"<held in " + DescribeBodypartGroup([hand]) + ">",-35}";
		return NewPile("in your hand", () => PublishStoredItemReceipt(draft, hand, description),
			() => { _heldItems.RemoveAll(x => ReferenceEquals(x.Item1, draft)); InventoryChanged = true; });

		StartingCurrencyPlacement NewPile(string destination, Action place, Action undoPlacement) =>
			new(destination, () =>
			{
				place();
				draft.ActivateCurrencySplit();
			}, () =>
			{
				undoPlacement();
				Gameworld.SaveManager.Abort(draft);
				foreach (var component in draft.Components) Gameworld.SaveManager.Abort(component);
			}, () =>
			{
				Gameworld.Add(draft);
				draft.FinishCurrencySplitLoading(() => !draft.Deleted && !draft.Destroyed);
			});
	}
}
