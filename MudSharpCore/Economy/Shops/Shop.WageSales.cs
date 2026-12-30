#nullable enable
using MudSharp.Economy.Currency;
using MudSharp.Economy.Lending;
using MudSharp.Economy.Shoppers;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.Framework.Save;

namespace MudSharp.Economy.Shops;

internal sealed record WageQuote(IMerchandise Line, GameItem Item, decimal Price, decimal Tax, bool? Taxable);

public abstract partial class Shop
{
	internal bool HasHouseholdUnit(long merchandiseId) =>
		Merchandises.FirstOrDefault(x => x.Id == merchandiseId) is { WillSell: true } merch &&
		AvailableVirtualStock(this, merch).OfType<GameItem>()
			.Any(item => VirtualUnits(merch, item) >= 1 && item.HouseholdStock());

	internal WageQuote? HouseholdQuote(PopulationShopperLine line, decimal limit, out string reason) =>
		InspectHouseholdQuote(line, limit, out reason, out _, out _);

	internal WageQuote? InspectHouseholdQuote(PopulationShopperLine line, decimal limit, out string reason,
		out long units, out decimal? quoted)
	{
		units = 0;
		quoted = null;
		reason = "The shop or line is unavailable.";
		var merch = Merchandises.FirstOrDefault(x => x.Id == line.MerchandiseId);
		if (!IsTrading || !IsReadyToDoBusiness || Id != line.ShopId || Currency != EconomicZone.Currency ||
		    merch is not { WillSell: true } || merch.Shop != this || line.Reserve < 0 ||
		    (line.Weight is { } weight ? merch.MerchandiseType != MerchandiseType.Commodity ||
			    !double.IsFinite(weight) || weight <= 0 || merch.CommodityPricingWeight != weight
			    : merch.MerchandiseType != MerchandiseType.Item)) return null;
		var stock = AvailableVirtualStock(this, merch);
		// A filled basket or a written page must not make the last ordinary
		// unit appear to be surplus stock.
		var ordinary = stock.OfType<GameItem>()
			.Where(x => VirtualUnits(merch, x) >= 1 && x.HouseholdStock())
			.ToList();
		units = ordinary.Sum(x => (long)VirtualUnits(merch, x));
		reason = units == 0 && stock.Sum(x => (long)VirtualUnits(merch, x)) > line.Reserve
			? "No ordinary stock is safe to consume." : "Stock protected.";
		if (!PopulationShoppingPolicy.CanTakeUnit(units, line.Reserve)) return null;
		var item = merch.FreshnessPolicy?.Sale is null ? ordinary.MinBy(x => x.Id)! : ordinary.First();
		var quote = line.Weight.HasValue
			? QuoteMerchandise(null!, merch, 1, null!, ShopDealApplicability.Sell, null, 1M)
			: VirtualSaleQuote(merch, item, 1);
		reason = "Price unavailable or above the approved limit.";
		if (quote is not { UnavailableReason: null, TotalPrice: > 0M } ||
		    quote.IncludedTax < 0 || quote.TotalPrice != quote.TotalPretaxPrice + quote.IncludedTax) return null;
		quoted = quote.TotalPrice;
		if (quoted > limit) return null;
		reason = "";
		return new WageQuote(merch, item, quote.TotalPrice, quote.IncludedTax, (quote as ShopPriceCalculation)?.SaleTerms.Taxable);
	}

	// This path has a real customer. Book the exchange against their character,
	// never as the creation of money by a population shopper.
	internal long SellToHousehold(PopulationShopperLine line, decimal limit, WageQuote quote, ICharacter owner,
		bool payIntoTill = false)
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

		if (!payIntoTill || !TryPayHouseholdReceiptIntoTill(price))
		{
			LoanService.Credit(this, price, "Wage shopper receipt");
		}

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

	// Mirror an ordinary cash sale at a registered counter. The existing float
	// rule can then move the proceeds, keeping its change reserve and approval.
	// Never also credit the same money to the abstract shop balance.
	private bool TryPayHouseholdReceiptIntoTill(decimal price)
	{
		var registers = ShopCashSources.Registers(this).OfType<GameItem>().OrderBy(x => x.Id).ToList();
		if (registers.Count == 0) return false;
		Dictionary<ICoin, int> coins;
		try
		{
			coins = Currency.FindCoinsForAmount(price, out var exact);
			if (!exact || coins.Count == 0 || coins.Any(x => x.Value <= 0 || x.Key.Value <= 0M) ||
			    coins.Sum(x => x.Key.Value * x.Value) != price) return false;
		}
		catch (ArithmeticException)
		{
			// The price cannot be represented as a physical pile of this currency.
			return false;
		}

		var weight = coins.Sum(x => x.Key.Weight * x.Value);
		if (!double.IsFinite(weight) || weight < 0) return false;
		foreach (var till in registers)
		{
			if (till.Deleted || till.Destroyed || till.IsTemporaryCopy || till.HasSupersedingInstance ||
			    till.IsInProtectedCustody ||
			    till.DirectLocation is null || till.ContainedIn != null || till.InInventoryOf != null ||
			    SpellOwnedItemValuePolicy.ContainsTemporaryValue(till) ||
			    till.GetItemType<IContainer>() is not GameItemComponent component ||
			    component is not IContainer { Contents: List<IGameItem> storage } box ||
			    !(box.RemainingContentsWeight >= weight)) continue;
			if (this is ITransientShop transient)
			{
				if (component is not ShopStallGameItemComponent stall || transient.CurrentStall != stall) continue;
			}
			else if (component.GetType() != typeof(CashRegisterGameItemComponent) &&
			         component.GetType() != typeof(LockingCashRegisterGameItemComponent) &&
			         component.GetType() != typeof(LockingContainerGameItemComponent) &&
			         component.GetType() != typeof(ContainerGameItemComponent)) continue;

			ForeignCustodyTransferContext.EnsureItem(till, destructive: true);
			var pile = storage.OfType<GameItem>()
				.Where(x => !x.Deleted && !x.Destroyed && !x.IsTemporaryCopy && !x.HasSupersedingInstance &&
				            !x.IsInProtectedCustody && x.ContainedIn == till && x.IsOwnedBy(this) &&
				            !x.AffectedBy<ItemOnDisplayInShop>())
				.Select(x => x.GetItemType<CurrencyGameItemComponent>())
				.FirstOrDefault(x => x != null && x.Currency == Currency && FitsHouseholdReceipt(x, coins));
			if (pile != null)
			{
				// The settlement helper returns coins into a prepared pile even
				// when this pile contributes no debit of its own.
				LoanService.ApplyCoinDebits(new() { [pile] = [] }, coins, pile);
			}
			else if (!TryCreateTillPile(till, component, storage, coins))
			{
				continue;
			}

			var before = ExpectedCashBalance;
			LoanService.OnRollback(() => ExpectedCashBalance = before);
			ExpectedCashBalance += price;
			return true;
		}

		return false;
	}

	internal static bool FitsHouseholdReceipt(ICurrencyPile pile, IReadOnlyDictionary<ICoin, int> coins) =>
		pile.Coins.All(x => x.Item2 <= int.MaxValue - coins.GetValueOrDefault(x.Item1));

	private bool TryCreateTillPile(GameItem till, GameItemComponent component, List<IGameItem> storage,
		Dictionary<ICoin, int> coins)
	{
		// Like AddCurrencyToShop, a shop deposit need not unlock the
		// register. Do enforce capacity and never merge into foreign cash.
		var draft = (GameItem)CurrencyGameItemComponentProto.CreateNewCurrencyPile(Currency, coins, temporary: true);
		if (component.Prototype switch
		    {
			    ShopStallGameItemComponentProto stall => draft.Size > stall.MaximumContentsSize,
			    CashRegisterGameItemComponentProto register => draft.Size > register.MaximumContentsSize,
			    LockingContainerGameItemComponentProto locking => draft.Size > locking.MaximumContentsSize,
			    ContainerGameItemComponentProto container => draft.Size > container.MaximumContentsSize,
			    _ => true
		    }) return false;

		LoanService.OnRollback(() =>
		{
			storage.Remove(draft);
			component.Changed = true;
			Gameworld.SaveManager.Abort(draft);
			foreach (var part in draft.Components) Gameworld.SaveManager.Abort(part);
		});
		draft.SetPreparedCurrencyCustody(null, till, null);
		storage.Add(draft);
		component.Changed = true;
		draft.SetOwner(this);
		draft.ActivateCurrencySplit();
		LoanService.AfterCommit(() =>
		{
			Gameworld.Add(draft);
			draft.FinishCurrencySplitLoading(() => !draft.Deleted && !draft.Destroyed);
		});
		return true;
	}
}
