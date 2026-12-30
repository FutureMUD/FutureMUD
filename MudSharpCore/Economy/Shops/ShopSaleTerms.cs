#nullable enable

using MudSharp.Economy.Currency;

namespace MudSharp.Economy;

/// <summary>Capture the authorised rates before stock callbacks can change the order.</summary>
internal readonly struct ShopSaleTerms
{
	private readonly record struct LineTax(decimal Rate, decimal DiscountedRate, decimal Threshold, decimal Minimum, decimal Increment)
	{
		public decimal Assess(decimal units, decimal discounted, decimal pretax)
		{
			if (pretax < Threshold) return 0M;
			var tax = Rate * (units - discounted) + DiscountedRate * discounted;
			if (tax <= 0M) return tax;
			if (Increment <= 0M) return Math.Max(Minimum, tax);
			return Math.Max(decimal.Ceiling(Minimum / Increment) * Increment, Round(tax, Increment));
		}
	}

	internal bool Taxable { get; }
	private readonly decimal _unitPrice;
	private readonly decimal _unitTax;
	private readonly decimal _discountedPrice;
	private readonly decimal _discountedTax;
	private readonly int _discountedUnits;
	private readonly decimal _coin;
	private readonly List<LineTax>? _lineTaxes;

	internal static decimal ChangeIncrement(ICurrency currency) => currency.Coins
		.Where(x => x.UseForChange && x.Value > 0M)
		.Select(x => x.Value)
		.DefaultIfEmpty()
		.Min();

	public ShopSaleTerms(decimal unitPrice, ICurrency currency, IEnumerable<ISalesTax> taxes,
		IMerchandise merchandise, ICharacter? actor, int discountedUnits = 0, decimal discountedPrice = 0m)
	{
		_unitPrice = unitPrice;
		_discountedUnits = discountedUnits;
		_discountedPrice = discountedPrice;
		var combined = 0M;
		var discountedCombined = 0M;
		foreach (var tax in taxes)
		{
			if (!tax.Applies(merchandise, actor)) continue;
			Taxable = true;
			var rate = tax.TaxValue(merchandise, actor, unitPrice);
			var discountedRate = discountedUnits > 0 ? tax.TaxValue(merchandise, actor, discountedPrice) : 0M;
			if (rate == 0M && discountedRate == 0M) continue;
			if (tax.MinimumTax > 0M || tax.TaxIncrement > 0M || tax.MinimumPrice > 0M)
			{
				(_lineTaxes ??= []).Add(new LineTax(rate, discountedRate, tax.MinimumPrice, tax.MinimumTax, tax.TaxIncrement));
			}
			else
			{
				combined += rate;
				discountedCombined += discountedRate;
			}
		}

		// Untaxed goods retain their exact negotiated rate and normal cash checks.
		_coin = combined != 0M || discountedCombined != 0M || _lineTaxes != null ? ChangeIncrement(currency) : 0M;
		_unitTax = Round(combined, _coin > 0M ? _coin : 1M);
		_discountedTax = Round(discountedCombined, _coin > 0M ? _coin : 1M);
	}

	private static decimal Round(decimal amount, decimal increment) =>
		decimal.Round(amount / increment, MidpointRounding.AwayFromZero) * increment;

	public (decimal Pretax, decimal Tax) Settle(decimal units, bool weighed, int? discountedReleased = null)
	{
		// Never truncate a recurring weighted average or let a stale lot subsidise a protected fresh lot.
		var discounted = Math.Min(units, Math.Min(_discountedUnits, discountedReleased ?? _discountedUnits));
		var pretax = _unitPrice * (units - discounted) + _discountedPrice * discounted;
		if (!weighed) pretax = decimal.Truncate(pretax);
		// Never give away a positive slice or undercut a protected price.
		if (_coin > 0M) pretax = decimal.Ceiling(pretax / _coin) * _coin;
		var tax = _unitTax * (units - discounted) + _discountedTax * discounted;
		if (_lineTaxes != null)
		{
			foreach (var rule in _lineTaxes) tax += rule.Assess(units, discounted, pretax);
		}

		return (pretax, _coin > 0M ? Round(tax, _coin) : tax);
	}
}
