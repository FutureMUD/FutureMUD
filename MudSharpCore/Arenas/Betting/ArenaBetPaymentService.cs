#nullable enable
using MudSharp.Arenas;
using MudSharp.Economy.Currency;
using MudSharp.Construction;
using MudSharp.Economy.Payment;
using MudSharp.GameItems;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.Arenas;

/// <summary>
/// Default implementation that moves physical currency between bettors and arenas.
/// </summary>
public class ArenaBetPaymentService : IArenaBetPaymentService
{
    public (bool Success, string Error) CollectStake(ICharacter bettor, IArenaEvent arenaEvent, decimal amount)
    {
        if (bettor is null)
        {
            return (false, "You must be present to place that bet.");
        }

        if (amount <= 0)
        {
            return (true, string.Empty);
        }

        ICurrency currency = arenaEvent.Arena.Currency;
		// Paying with a larger coin and getting change does not guarantee that a refund can be made.
		currency.FindCoinsForAmount(amount, out var refundable);
		if (!refundable)
		{
			return (false, "Choose a stake that can be returned exactly in the arena's coins.");
		}

        OtherCashPayment payment = new(currency, bettor);
        decimal available = payment.AccessibleMoneyForPayment();
        if (available < amount)
        {
            string requiredText = currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue();
			if (available == 0m)
			{
				return (false, $"You need {requiredText} for that stake and have no cash on hand.");
			}

            string availableText = currency.Describe(available, CurrencyDescriptionPatternType.ShortDecimal).ColourValue();
            return (false, $"You need {requiredText} available to stake but only have {availableText} on hand.");
        }

        if (!payment.TryTakePayment(amount)) return (false, "The available coins cannot settle the wager exactly.");
        return (true, string.Empty);
    }

	internal static decimal PayableWinnings(ICurrency currency, decimal amount, decimal stake)
	{
		// Use the very same change algorithm as delivery. Some currencies have gaps between denominations.
		var coins = currency.FindCoinsForAmount(amount, out var exact);
		if (exact)
		{
			return amount;
		}

		return Math.Max(stake, coins.Sum(x => x.Key.Value * x.Value));
	}

    public bool TryDisburse(ICharacter bettor, IArenaEvent arenaEvent, decimal amount)
    {
        if (arenaEvent is null)
        {
            return false;
        }

        return TryDisburse(bettor, arenaEvent.Arena, amount);
    }

    public bool TryDisburse(ICharacter bettor, ICombatArena arena, decimal amount)
    {
        if (bettor is null || arena is null || amount <= 0)
        {
            return false;
        }

        ICurrency currency = arena.Currency;
        Dictionary<ICoin, int> coins = currency.FindCoinsForAmount(amount, out bool exact);
        if (!exact || !coins.Any())
        {
            return false;
        }

        IGameItem pile = CurrencyGameItemComponentProto.CreateNewCurrencyPile(currency,
            coins.Select(x => Tuple.Create(x.Key, x.Value)));
        pile.SetOwner(bettor);
        if (bettor.Body.CanGet(pile, 0))
        {
            bettor.Body.Get(pile, silent: true);
        }
        else
        {
            pile.RoomLayer = bettor.RoomLayer;
            pile.InsertAtSource(bettor, true);
            bettor.OutputHandler.Send("You couldn't hold your payout, so it has been placed at your feet.".Colour(Telnet.Yellow));
        }

        return true;
    }
}
