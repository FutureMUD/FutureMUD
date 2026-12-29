#nullable enable
using MudSharp.Economy.Lending;
using MudSharp.Economy.Shoppers;
using MudSharp.Events;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.Framework.Save;

namespace MudSharp.Economy.Shops;

internal sealed record WageQuote(IMerchandise Line, GameItem Item, decimal Price, decimal Tax, bool? Taxable);

public abstract partial class Shop
{
	internal WageQuote? HouseholdQuote(PopulationShopperLine line, decimal limit, out string reason)
	{
		reason = "The shop or line is unavailable.";
		var merch = Merchandises.FirstOrDefault(x => x.Id == line.MerchandiseId);
		if (!IsTrading || !IsReadyToDoBusiness || Id != line.ShopId || Currency != EconomicZone.Currency ||
		    merch is not { WillSell: true } || merch.Shop != this || line.Reserve < 0 ||
		    (line.Weight is { } weight ? merch.MerchandiseType != MerchandiseType.Commodity ||
			    !double.IsFinite(weight) || weight <= 0 || merch.CommodityPricingWeight != weight
			    : merch.MerchandiseType != MerchandiseType.Item)) return null;
		var stock = AvailableVirtualStock(this, merch);
		reason = "Stock protected.";
		if (!PopulationShoppingPolicy.CanTakeUnit(stock.Sum(x => (long)VirtualUnits(merch, x)), line.Reserve))
			return null;
		reason = "No ordinary stock is safe to consume.";
		var item = stock.OfType<GameItem>().Where(x => VirtualUnits(merch, x) >= 1 && x.HouseholdStock())
			.MinBy(x => x.Id);
		if (item is null) return null;
		var quote = line.Weight.HasValue
			? QuoteMerchandise(null!, merch, 1, null!, ShopDealApplicability.Sell, null, 1M)
			: VirtualSaleQuote(merch, item, 1);
		reason = "Price unavailable or above the approved limit.";
		if (quote is not { UnavailableReason: null, TotalPrice: > 0M } || quote.TotalPrice > limit ||
		    quote.IncludedTax < 0 || quote.TotalPrice != quote.TotalPretaxPrice + quote.IncludedTax) return null;
		reason = "";
		return new WageQuote(merch, item, quote.TotalPrice, quote.IncludedTax, (quote as ShopPriceCalculation)?.SaleTerms.Taxable);
	}

	// This path has a real customer. Book the exchange against their character,
	// never as the creation of money by a population shopper.
	internal long SellToHousehold(PopulationShopperLine line, decimal limit, WageQuote quote, ICharacter owner)
	{
		if (!LoanService.GuardingSettlement ||
		    HouseholdQuote(line, limit, out _) != quote) throw new InvalidOperationException("The wage quote changed.");
		var (merch, item, price, tax, taxable) = quote;
		var purchases = new List<(IGameItem Item, IGameItem Container)>();
		var removed = 1;
		if (line.Weight is { } weight && item.GetItemType<ICommodity>() is { } pile && pile.Weight > weight)
		{
			var before = pile.Weight;
			LoanService.OnRollback(() => pile.Weight = before);
			pile.Weight -= weight;
			removed = 0;
			purchases.Add((item, item.ContainedIn));
		}
		else if (line.Weight is null && item.GetItemType<IStackable>() is StackableGameItemComponent { Quantity: > 1 } stack)
		{
			var before = stack.Quantity;
			LoanService.OnRollback(() => { stack.SetTransferredQuantity(before); stack.MarkQuantityChanged(); });
			stack.SetTransferredQuantity(before - 1);
			stack.MarkQuantityChanged();
			LoanService.AfterCommit(stack.NotifyQuantityChanged);
		}
		else
		{
			purchases.Add((item, item.ContainedIn));
			item.StageHouseholdConsumption();
		}

		LoanService.Credit(this, price, "Wage shopper receipt");
		var sale = new TransactionRecord(ShopTransactionType.Sale, Currency, this,
			CurrentLocations.First().DateTime(), owner, price - tax, tax, merch, taxable);
		LoanService.OnRollback(() => { _transactionRecords.Remove(sale); Gameworld.SaveManager.Abort(sale); });
		AddTransaction(sale);
		EconomicZone.ReportSalesTaxCollected(this, tax);
		Gameworld.SaveManager.Flush();
		LoanService.AfterCommit(() =>
		{
			RecalculateStockedItems(merch, removed);
			RestockAfterSale(merch, purchases);
			foreach (var employee in EmployeesOnDuty)
				if (employee.HandleEvent(EventType.ItemRequiresRestocking, employee, this, merch, 1)) break;
		});
		return sale.Id;
	}
}
