#nullable enable

using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.GameItems;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp.Economy.Shops;

public abstract partial class Shop
{
    private readonly List<IShopDeal> _deals = new();
    public IEnumerable<IShopDeal> Deals => _deals;

    public void AddDeal(IShopDeal deal)
    {
        _deals.Add(deal);
        Changed = true;
    }

    public void RemoveDeal(IShopDeal deal)
    {
        _deals.Remove(deal);
        deal.Delete();
        Changed = true;
    }

    public IShopPriceCalculation GetPriceCalculation(ICharacter actor, IMerchandise merchandise, int quantity,
        ShopDealApplicability applicability = ShopDealApplicability.Sell)
	{
		return GetPriceCalculation(actor, merchandise, quantity, actor, applicability);
	}

	private (decimal BaseUnitPrice, decimal AdjustedUnitPrice, decimal Adjustment,
		List<IShopDeal> SelectedDeals, ReplacementPrice Protection, decimal Discounted) CalculateUnitPrice(
			ICharacter actor, IMerchandise merchandise, int quantity, ICharacter negotiatingCustomer,
			ShopDealApplicability applicability, MudDateTime now, ReplacementQuotePath? path = null, decimal workmanship = 1m, decimal stalePrice = 1m, bool previewOnly = false)
	{
        decimal baseUnitPrice = applicability switch
        {
            ShopDealApplicability.Buy => merchandise.EffectivePrice * merchandise.BaseBuyModifier * workmanship,
            _ => merchandise.EffectivePrice
        };

        List<IShopDeal> applicableDeals = Deals
            .Where(x => x.Applies(merchandise, actor, quantity, applicability, now))
            .ToList();
        List<IShopDeal> cumulativeDeals = applicableDeals
            .Where(x => x.IsCumulative)
            .ToList();
        List<IShopDeal> selectedDeals = new(cumulativeDeals);
        List<IShopDeal> nonCumulativeDeals = applicableDeals
            .Where(x => !x.IsCumulative)
            .ToList();
        if (nonCumulativeDeals.Any())
        {
            selectedDeals.Add(applicability == ShopDealApplicability.Buy
                ? nonCumulativeDeals.MaxBy(x => x.PriceAdjustmentPercentage)!
                : nonCumulativeDeals.MinBy(x => x.PriceAdjustmentPercentage)!);
        }

        decimal totalAdjustment = selectedDeals.Sum(x => x.PriceAdjustmentPercentage);
        decimal adjustedUnitPrice = Math.Max(0.0M, baseUnitPrice * (1.0M + totalAdjustment));
		adjustedUnitPrice = workmanship <= 0m ? 0m :
			ApplyHagglePrice(negotiatingCustomer ?? actor, merchandise, applicability, adjustedUnitPrice,
				workmanship > 1m && applicability == ShopDealApplicability.Buy, previewOnly);
		var discounted = Math.Min(adjustedUnitPrice, Math.Max(1m, adjustedUnitPrice * stalePrice));
		ReplacementPrice protection = default;
		if (applicability == ShopDealApplicability.Sell && (HadPriceGoalsAtStartup || !HasUnloadedEmployment))
		{
			protection = ShopReplacementPricing.Quote(this, merchandise, Employment.ManagerGoalBoard.Goals, path);
			if (protection.Minimum is { } minimum)
			{
				adjustedUnitPrice = Math.Max(adjustedUnitPrice, minimum);
				discounted = Math.Max(discounted, minimum);
			}
		}

		// Show actual deals and negotiated terms separately from currency rounding.
		// A very small catalogue price can make the percentage unrepresentable even
		// though the monetary quote is valid. The minimum is displayed separately.
		var adjustment = baseUnitPrice <= 0M || baseUnitPrice < 1M && adjustedUnitPrice >= decimal.MaxValue * baseUnitPrice
			? 0M : adjustedUnitPrice / baseUnitPrice - 1M;
		// Quote one whole commodity pricing unit consistently for LIST and settlement.
		// Rounding down can make a fractional buyback pay more than the sale price.
		// Preserve subunit rates for bulk orders and prorate the actual weight afterwards.
		if (applicability == ShopDealApplicability.Sell &&
		    merchandise.MerchandiseType == MerchandiseType.Commodity && adjustedUnitPrice >= 1M)
		{
			adjustedUnitPrice = decimal.Ceiling(adjustedUnitPrice);
		}

		return (baseUnitPrice, adjustedUnitPrice, adjustment, selectedDeals, protection, discounted);
	}

	public IShopPriceCalculation GetPriceCalculation(ICharacter actor, IMerchandise merchandise, int quantity,
		ICharacter negotiatingCustomer, ShopDealApplicability applicability = ShopDealApplicability.Sell) =>
		applicability == ShopDealApplicability.Sell && merchandise.FreshnessPolicy is { Sale.AllowStale: true, StalePrice: < 1m }
			? QuoteStock(actor, merchandise, quantity, negotiatingCustomer, this.ForPurchase(merchandise))
			: QuoteMerchandise(actor, merchandise, quantity, negotiatingCustomer, applicability, null);

	internal ShopPriceCalculation QuoteStock(ICharacter? actor, IMerchandise merchandise, int quantity,
		ICharacter? negotiatingCustomer, IEnumerable<IGameItem> stock) =>
		QuoteMerchandise(actor!, merchandise, quantity, negotiatingCustomer!, ShopDealApplicability.Sell, null,
			staleUnits: PerishableStock.DiscountedUnits(merchandise, stock, quantity));

	/// <summary>Quote an advertised lot using the same tax, deal, freshness and replacement rules as checkout.</summary>
	/// <remarks>The buyer quote assumes ordinary workmanship and is conditional on inspection.</remarks>
	internal IShopPriceCalculation PreviewMarketLot(ICharacter actor, IMerchandise line, double amount,
		ShopDealApplicability direction, IReadOnlyList<IGameItem>? stock = null)
	{
		if (!double.IsFinite(amount) || amount <= 0 || amount > int.MaxValue)
			throw new ArgumentOutOfRangeException(nameof(amount));
		var weighed = line.MerchandiseType == MerchandiseType.Commodity;
		var units = weighed ? amount / PricingWeightFor(line) : amount;
		if (!double.IsFinite(units) || units <= 0 || units > int.MaxValue || !weighed && units != Math.Truncate(units))
			throw new ArgumentOutOfRangeException(nameof(amount));
		var quantity = Math.Max(1, (int)Math.Ceiling(units));
		var stale = direction == ShopDealApplicability.Sell && !weighed && stock is not null
			? PerishableStock.DiscountedUnits(line, stock, quantity, preview: true) : 0;
		return QuoteMerchandise(actor, line, quantity, actor, direction, null,
			weighed ? units.ToAccountingDecimal() : null, staleUnits: stale, previewOnly: true);
	}

	internal IShopPriceCalculation GetSupplierQuote(IMerchandise merchandise, int quantity, ReplacementQuotePath path,
		decimal? weightUnits) =>
		QuoteMerchandise(null!, merchandise, quantity, null!, ShopDealApplicability.Sell, path, weightUnits);

	private ShopPriceCalculation QuoteMerchandise(ICharacter actor, IMerchandise merchandise, int quantity,
		ICharacter negotiatingCustomer, ShopDealApplicability applicability, ReplacementQuotePath? path, decimal? weightUnits = null, decimal workmanship = 1m, int staleUnits = 0, bool previewOnly = false)
	{
		var now = EconomicZone.ZoneForTimePurposes.DateTime();
		var (baseUnitPrice, adjustedUnitPrice, adjustment, selectedDeals, protection, discounted) =
			CalculateUnitPrice(actor, merchandise, quantity, negotiatingCustomer, applicability, now, path, workmanship,
				staleUnits > 0 ? merchandise.FreshnessPolicy!.StalePrice : 1m, previewOnly);
		var weighed = weightUnits.HasValue || merchandise.MerchandiseType == MerchandiseType.Commodity;
		var sale = applicability == ShopDealApplicability.Sell;
		var terms = sale
			? new ShopSaleTerms(adjustedUnitPrice, Currency, EconomicZone.SalesTaxes, merchandise, actor, staleUnits, discounted)
			: default;
		var (totalPretax, includedTax) = sale
			? terms.Settle(weightUnits ?? quantity, weighed)
			: (weightUnits.HasValue ? adjustedUnitPrice * weightUnits.Value : decimal.Truncate(adjustedUnitPrice * quantity), 0M);
        decimal totalPrice = totalPretax + includedTax;
		if (staleUnits > 0)
		{
			adjustedUnitPrice = ((quantity - staleUnits) * adjustedUnitPrice + staleUnits * discounted) / quantity;
			if (baseUnitPrice >= 1m || baseUnitPrice > 0m && adjustedUnitPrice < decimal.MaxValue * baseUnitPrice)
				adjustment = adjustedUnitPrice / baseUnitPrice - 1m;
		}

        return new ShopPriceCalculation
        {
            Shop = this,
            Merchandise = merchandise,
            Applicability = applicability,
            Quantity = quantity,
            BaseUnitPrice = baseUnitPrice,
            MinimumUnitPrice = protection.Minimum,
            UnavailableReason = protection.Failure,
            AdjustedUnitPrice = adjustedUnitPrice,
            SaleTerms = terms,
            UnitTax = terms.Settle(1M, weighed).Tax,
            TotalPretaxPrice = totalPretax,
            IncludedTax = includedTax,
            TotalPrice = totalPrice,
            TotalPriceAdjustmentPercentage = adjustment,
            VolumeDealsExist = !weightUnits.HasValue && Deals.Any(x => VolumeDealWouldApplyAtThreshold(x, merchandise, actor, applicability, now)),
            AppliedDeals = selectedDeals
        };
    }

    private bool VolumeDealWouldApplyAtThreshold(IShopDeal deal, IMerchandise merchandise, ICharacter actor,
        ShopDealApplicability applicability, MudDateTime now)
    {
        if (deal.DealType != ShopDealType.Volume)
        {
            return false;
        }

        return deal.Applies(merchandise, actor, Math.Max(2, deal.MinimumQuantity), applicability, now);
    }

    private string DescribeDealSummary(IMerchandise merchandise, ICharacter purchaser, IPerceiver voyeur,
        IShopPriceCalculation calculation)
    {
        List<string> summary = new();
        if (calculation.MinimumUnitPrice is { } floor && calculation.AdjustedUnitPrice == floor)
        {
            summary.Add("Minimum price".ColourValue());
        }
        else if (calculation.AppliedDeals.Any() || calculation.TotalPriceAdjustmentPercentage != 0M)
        {
            summary.Add(ShopDeal.DescribePercentage(calculation.TotalPriceAdjustmentPercentage, voyeur));
        }

        MudDateTime now = EconomicZone.ZoneForTimePurposes.DateTime();
        List<int> volumeDeals = Deals
            .Where(x => VolumeDealWouldApplyAtThreshold(x, merchandise, purchaser, ShopDealApplicability.Sell, now))
            .Select(x => x.MinimumQuantity)
            .Distinct()
            .OrderBy(x => x)
            .ToList();
        if (volumeDeals.Any())
        {
            summary.Add($"Vol {volumeDeals.Select(x => x.ToString("N0", voyeur)).ListToString()}+"
                .ColourCommand());
        }

        return summary.Any() ? summary.ListToString() : "None".ColourError();
    }

    private string ShowDealsInternal(ICharacter actor, ICharacter purchaser, IMerchandise? merchandise)
    {
        List<IShopDeal> deals = merchandise is null
            ? Deals.Where(x => !x.IsExpired).OrderBy(x => x.Name).ToList()
            : Deals.Where(x => !x.IsExpired && x.AppliesToMerchandise(merchandise)).OrderBy(x => x.Name).ToList();
        if (!deals.Any())
        {
            return merchandise is null
                ? $"{Name.TitleCase().ColourName()} currently has no active deals."
                : $"{Name.TitleCase().ColourName()} currently has no active deals for {merchandise.ListDescription.ColourObject()}.";
        }

        StringBuilder sb = new();
        sb.AppendLine(Name.TitleCase().ColourName());
        sb.AppendLine(merchandise is null
            ? "Active shop deals:"
            : $"Active deals for {merchandise.ListDescription.ColourObject()}:");
        sb.AppendLine();
        MudDateTime now = EconomicZone.ZoneForTimePurposes.DateTime();
        sb.AppendLine(StringUtilities.GetTextTable(
            from deal in deals
            let targetMerchandise = merchandise ?? ResolveRepresentativeMerchandise(deal)
            let eligible = targetMerchandise is not null &&
                           deal.Applies(targetMerchandise, purchaser, Math.Max(1, deal.MinimumQuantity), deal.Applicability == ShopDealApplicability.Both ? ShopDealApplicability.Sell : deal.Applicability, now)
            select new[]
            {
                deal.Id.ToString("N0", actor),
                deal.Name,
                deal is ShopDeal shopDeal ? shopDeal.DescribeType(actor) : deal.DealType.DescribeEnum().ColourName(),
                deal is ShopDeal targetDeal ? targetDeal.DescribeTarget(actor) : deal.TargetType.DescribeEnum().ColourName(),
                ShopDeal.DescribePercentage(deal.PriceAdjustmentPercentage, actor),
                deal.Applicability.DescribeEnum().ColourName(),
                deal.IsCumulative.ToColouredString(),
                deal.Expiry.Date is null
                    ? "Never".ColourValue()
                    : deal.Expiry.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short).ColourValue(),
                eligible.ToColouredString()
            },
            new[]
            {
                "Id",
                "Name",
                "Type",
                "Target",
                "Adjustment",
                "Applies",
                "Stacks",
                "Expiry",
                "Eligible?"
            },
            actor.LineFormatLength,
            truncatableColumnIndex: 1,
            colour: Telnet.Yellow,
            unicodeTable: actor.Account.UseUnicode
        ));
        if (actor != purchaser)
        {
            sb.AppendLine();
            sb.AppendLine(
                $"Note: Showing eligibility and pricing for an individual other than yourself. Only valid when using their account."
                    .ColourError());
        }

        return sb.ToString();
    }

    private IMerchandise? ResolveRepresentativeMerchandise(IShopDeal deal)
    {
        return deal.TargetType switch
        {
            ShopDealTargetType.Merchandise => deal.TargetMerchandise,
            ShopDealTargetType.ItemTag => Merchandises.FirstOrDefault(x => deal.AppliesToMerchandise(x)),
            _ => Merchandises.FirstOrDefault()
        };
    }

}
