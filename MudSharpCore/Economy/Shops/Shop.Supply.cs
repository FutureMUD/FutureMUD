using MudSharp.Economy.Lending;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.TimeAndDate;

#nullable enable

namespace MudSharp.Economy.Shops;

public abstract partial class Shop
{
	private static bool ReservedStock(IGameItem item) =>
		item.IsInProtectedCustody || Commerce.CommercialBoard.Encumbered(item);

	private IEnumerable<IGameItem> SelectCommodityStock(IMerchandise line, IEnumerable<IGameItem>? requested)
	{
		// Explicit selections must fail if reserved. Only implicit selections may skip to another pile.
		var selection = requested?.Distinct().ToList();
		var candidates = selection is { Count: > 0 }
			? selection
			: this.ForPurchase(line).Where(x => !ReservedStock(x));
		return candidates.Where(x => x.GetItemType<ICommodity>() is { } commodity && line.IsMerchandiseForCommodity(commodity));
	}

	internal (bool Truth, string Reason) CheckConsignment(ICharacter seller, IGameItem item, IMerchandise line,
		bool disclosed, out (decimal Price, decimal Tax, decimal Pretax) quote, out bool informed) =>
		CheckSale(seller, line, null, item, out quote, out informed, disclosed, consignment: true);

	internal void RecordConsignment(ICharacter seller, IGameItem item, IMerchandise line,
		(decimal Price, decimal Tax, decimal Pretax) quote, bool informed)
	{
		RecordSupply(seller, item, quote.Pretax, line, quote.Tax);
		if (Gameworld.GetStaticBool("AppraisalEnabled") && item.EffectsOfType<FalseQuality>().FirstOrDefault() is { } claim)
		{
			LoanService.AfterCommit(() => claim.RecordPurchase(seller, this, informed));
		}
	}

	internal void RecordSupply(ICharacter seller, IGameItem item, decimal payment, IMerchandise? line,
		decimal tax = 0M)
	{
		var record = new TransactionRecord(ShopTransactionType.Purchase, Currency, this,
			EconomicZone.ZoneForTimePurposes.DateTime(), seller, -payment, tax, line);
		LoanService.OnRollback(() => _transactionRecords.Remove(record));
		AddTransaction(record);
		if (line is null) return;

		var effect = new ItemOnDisplayInShop(item, this, line);
		LoanService.OnRollback(() =>
		{
			item.RemoveEffect(effect);
			_stockedMerchandise.Remove(line, item.Id);
			_stockedMerchandiseCounts.Add(line, -item.Quantity);
		});
		item.AddEffect(effect);
		_stockedMerchandise.Add(line, item.Id);
		_stockedMerchandiseCounts.Add(line, item.Quantity);
	}
}
