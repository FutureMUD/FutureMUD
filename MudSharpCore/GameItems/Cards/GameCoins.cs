#nullable enable

using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Cards;

/// <summary>
/// Write the coin component and its receipt together. No value is created in a hand or removed from one
/// until the authoritative transaction is known to have committed. Queued item saves see the final map.
/// </summary>
internal sealed class GameCoins(ICharacter owner, CurrencyGameItemComponent pile, Dictionary<ICoin, int> after)
{
	private readonly long _body = owner.Body.Id;
	private readonly Dictionary<ICoin, int> _before = Counts(pile);
	internal long ComponentId => pile.Id;

	private static Dictionary<ICoin, int> Counts(ICurrencyPile coins) =>
		coins.Coins.ToDictionary(t => t.Item1, t => t.Item2);

	private static bool Held(ICharacter actor, CurrencyGameItemComponent source) =>
		!source.Parent.Deleted && !source.Parent.Destroyed && source.Parent.InInventoryOf == actor.Body &&
		source.Parent.ContainedIn is null && actor.Body.HeldItems.Contains(source.Parent) &&
		!SpellOwnedItemValuePolicy.ContainsTemporaryValue(source.Parent) &&
		(source.Parent.Owner is null || source.Parent.IsOwnedBy(actor));

	private static IEnumerable<CurrencyGameItemComponent> Available(ICharacter actor, ICurrency currency) =>
		actor.Body.HeldItems.Select(item => item.GetItemType<CurrencyGameItemComponent>())
			.OfType<CurrencyGameItemComponent>()
			.Where(p => p.Currency == currency && Held(actor, p));

	internal static List<GameCoins>? Tender(ICharacter actor, ICurrency currency, decimal amount, decimal keep)
	{
		var available = Available(actor, currency).Where(x => x.TotalValue > 0).ToList();
		if (amount <= 0 || available.Sum(p => p.TotalValue) - amount < keep)
		{
			return null;
		}

		var choice = currency.FindCurrency(available, amount);
		var value = choice.Values.Sum(c => c.Sum(x => x.Key.Value * x.Value));
		if (choice.Count == 0 || value < amount)
		{
			return null;
		}

		var change = currency.FindCoinsForAmount(value - amount, out var exact);
		if (!exact || change.Sum(x => x.Key.Value * x.Value) != value - amount)
		{
			return null;
		}

		var transfers = new List<GameCoins>();
		foreach (var (source, selected) in choice)
		{
			var remaining = Counts(source);
			foreach (var (coin, count) in selected)
			{
				if (count <= 0 || remaining.GetValueOrDefault(coin) < count)
				{
					return null;
				}

				remaining[coin] -= count;
				if (remaining[coin] == 0)
				{
					remaining.Remove(coin);
				}
			}

			if (transfers.Count == 0)
			{
				foreach (var (coin, count) in change)
				{
					remaining[coin] = checked(remaining.GetValueOrDefault(coin) + count);
				}
			}

			transfers.Add(new GameCoins(actor, (CurrencyGameItemComponent)source, remaining));
		}

		return transfers;
	}

	// Never place the reward at the player's feet. An empty, durably held shell can safely survive
	// a crash before the claim is posted. An occupied hand without suitable coins cannot receive it.
	internal static GameCoins? Receive(ICharacter actor, ICurrency currency, decimal amount)
	{
		var coins = currency.FindCoinsForAmount(amount, out var exact);
		if (!exact || amount <= 0 || coins.Sum(x => x.Key.Value * x.Value) != amount)
		{
			return null;
		}

		// A direct credit to a held pile needs no new grip. The unowned preview may not stack
		// with an owned pile, but the incoming weight and manual-action checks still apply.
		var destination = Available(actor, currency).FirstOrDefault();
		var preview = CurrencyGameItemComponentProto.CreateNewCurrencyPile(currency, coins, temporary: true);
		if (!actor.Body.CanGet(preview, 0, destination is null ? ItemCanGetIgnore.None : ItemCanGetIgnore.IgnoreFreeHands))
		{
			return null;
		}

		if (destination is null)
		{
			if (!actor.Body.FunctioningFreeHands.Any())
			{
				return null;
			}

			var item = CurrencyGameItemComponentProto.CreateNewCurrencyPile(currency, Array.Empty<(ICoin, int)>());
			item.SetOwner(actor);
			actor.Gameworld.Add(item);
			destination = item.GetItemType<CurrencyGameItemComponent>();
			if (item.Deleted || destination is null || destination.Coins.Any() ||
			    actor.Body.GetWithoutMerge(item, silent: true, triggerEvents: false) != item || !Held(actor, destination))
			{
				if (!item.Deleted && destination?.Coins.Any() == false)
				{
					item.Delete();
				}

				return null;
			}
		}

		var next = Counts(destination);
		foreach (var (coin, count) in coins)
		{
			next[coin] = checked(next.GetValueOrDefault(coin) + count);
		}

		return new GameCoins(actor, destination, next);
	}

	internal bool Write(FuturemudDatabaseContext db)
	{
		if (!pile.IdHasBeenRegistered || pile.Parent.Id <= 0 || owner.Body.Id != _body ||
		    !Held(owner, pile) || !XNode.DeepEquals(pile.SerializeCoins(_before), pile.SerializeCoins(Counts(pile))) ||
		    !db.BodiesGameItems.Any(x => x.BodyId == _body && x.GameItemId == pile.Parent.Id))
		{
			return false;
		}

		var row = db.GameItemComponents.Find(pile.Id);
		if (row is null || row.GameItemId != pile.Parent.Id ||
		    !XNode.DeepEquals(XElement.Parse(row.Definition), pile.SerializeCoins(_before)))
		{
			return false;
		}

		row.Definition = pile.SerializeCoins(after).ToString();
		return true;
	}

	internal void Publish() => pile.ReplacePreparedCoins(after);

	internal void Finish()
	{
		if (pile.Parent.Deleted)
		{
			return;
		}

		if (!pile.Coins.Any())
		{
			pile.Parent.Delete();
		}
		else
		{
			pile.NotifyCurrencyTransferDebit();
		}
	}
}
