#nullable enable

using System.Globalization;
using MudSharp.Economy.Shops;
using MudSharp.Framework;

namespace MudSharp.Economy.Employment;

/// <summary>Identity of an approved merchandise profile. The same name on another line is not a substitute.</summary>
internal sealed record ShopCostLine(long Id, long Prototype, long Skin, long Material, long Tag)
{
	internal static ShopCostLine For(IMerchandise line) =>
		new(line.Id, line.Item?.Id ?? 0, line.Skin?.Id ?? 0, line.CommodityMaterial?.Id ?? 0, line.CommodityTag?.Id ?? 0);

	internal bool Matches(IMerchandise? line) =>
		line is { WillSell: true } && Id > 0 && Prototype > 0 && this == For(line) &&
		(Material > 0 ? line.MerchandiseType == MerchandiseType.Commodity &&
			double.IsFinite(line.CommodityPricingWeight) && line.CommodityPricingWeight > 0
			: line.MerchandiseType == MerchandiseType.Item && Tag == 0);

	internal string Key => FormattableString.Invariant($"{Id}/{Prototype}/{Skin}/{Material}/{Tag}");

	internal static ShopCostLine? Parse(string text)
	{
		var parts = text.Split('/');
		if (parts.Length != 5 || parts.Any(x => !long.TryParse(x, NumberStyles.None, CultureInfo.InvariantCulture, out _)))
		{
			return null;
		}

		var ids = parts.Select(x => long.Parse(x, CultureInfo.InvariantCulture)).ToArray();
		return new ShopCostLine(ids[0], ids[1], ids[2], ids[3], ids[4]);
	}
}

/// <summary>Cost per attempted batch. Batch is measured in output pricing units, yield in successful batches per attempt.</summary>
internal sealed record ShopReplacementMargin(ShopCostLine Line, long CurrencyId, decimal Markup, decimal Cost,
	int Batch, decimal Yield, double PricingWeight) : IEmploymentTaskCondition
{
	public EmploymentTaskConditionType ConditionType => EmploymentTaskConditionType.ShopReplacementMargin;
	public EmploymentAuthoritySet RequiredAuthority => new(EmploymentAuthority.AdjustPrices);
	internal string Key => FormattableString.Invariant($"margin:1:{Line.Key}:{CurrencyId}:{Markup:G29}:{Yield:G29}:{PricingWeight:R}");

	internal static ShopReplacementMargin FromRecord(string? key, int? batch, decimal? cost)
	{
		if (key?.Split(':') is ["margin", "1", var profile, var currency, var markup, var yieldRate, var weight] &&
		    ShopCostLine.Parse(profile) is { } line &&
		    long.TryParse(currency, NumberStyles.None, CultureInfo.InvariantCulture, out var id) &&
		    decimal.TryParse(markup, NumberStyles.Float, CultureInfo.InvariantCulture, out var markupValue) &&
		    decimal.TryParse(yieldRate, NumberStyles.Float, CultureInfo.InvariantCulture, out var yieldValue) &&
		    double.TryParse(weight, NumberStyles.Float, CultureInfo.InvariantCulture, out var pricingWeight))
		{
			return new ShopReplacementMargin(line, id, markupValue, cost ?? -1, batch ?? 0, yieldValue, pricingWeight);
		}

		// Leave a visibly invalid policy in place instead of silently losing a price protection.
		return new ShopReplacementMargin(new ShopCostLine(0, 0, 0, 0, 0), 0, 0, 0, 0, 0, 0);
	}

	public bool IsSatisfied(IEmploymentTaskContext context, DateTimeOffset now, out string reason)
	{
		reason = "Replacement costs are evaluated together when quoting a sale.";
		return false;
	}
}

/// <summary>Amount per attempt in whole items or base mass units, independent of the supplier's pricing weight.</summary>
internal sealed record ShopReplacementInput(long TargetId, long SupplierId, ShopCostLine Line, decimal Amount)
	: IEmploymentTaskCondition
{
	public EmploymentTaskConditionType ConditionType => EmploymentTaskConditionType.ShopReplacementInput;
	public EmploymentAuthoritySet RequiredAuthority => new(EmploymentAuthority.AdjustPrices);
	internal string Key => FormattableString.Invariant($"input:1:{TargetId}:{SupplierId}:{Line.Key}");

	internal static ShopReplacementInput FromRecord(string? key, decimal? amount)
	{
		if (key?.Split(':') is ["input", "1", var target, var supplier, var profile] &&
		    ShopCostLine.Parse(profile) is { } line &&
		    long.TryParse(target, NumberStyles.None, CultureInfo.InvariantCulture, out var targetId) &&
		    long.TryParse(supplier, NumberStyles.None, CultureInfo.InvariantCulture, out var supplierId))
		{
			return new ShopReplacementInput(targetId, supplierId, line, amount ?? 0);
		}

		return new ShopReplacementInput(0, 0, new ShopCostLine(0, 0, 0, 0, 0), 0);
	}

	public bool IsSatisfied(IEmploymentTaskContext context, DateTimeOffset now, out string reason)
	{
		reason = "A replacement input must belong to a merchandise markup.";
		return false;
	}
}

internal readonly record struct ReplacementPrice(decimal? Minimum, string? Failure = null, decimal? UnitCost = null)
{
	internal static ReplacementPrice Unavailable(string reason) => new(null, reason);
}

/// <summary>Scoped to a single sale quote. Even an acyclic chain cannot make a quote expand without bound.</summary>
internal sealed class ReplacementQuotePath
{
	private readonly HashSet<(long Shop, long Line)> _visiting = [];
	private int _remaining = 256;

	internal bool Enter(long shop, long line) =>
		_visiting.Count < 24 && _remaining-- > 0 && _visiting.Add((shop, line));

	internal bool Contains(long shop, long line) => _visiting.Contains((shop, line));

	internal void Leave(long shop, long line) => _visiting.Remove((shop, line));
}

internal static class ShopReplacementPricing
{
	internal const string Unavailable = "the shop cannot currently verify the replacement cost of this merchandise";
	private const string Invalid = "Review the merchandise, costs, markup, yield and output of this profitability goal.";

	internal static bool Applies(IManagerGoal goal) =>
		goal.GoalType == ManagerGoalType.EnsureProfitability &&
		goal.Status is ManagerGoalStatus.Active or ManagerGoalStatus.Satisfied;

	internal static bool Validate(IEmploymentHost host, ManagerGoalConfiguration config, out string reason)
	{
		var rules = config.Conditions ?? [];
		var targets = rules.OfType<ShopReplacementMargin>().ToList();
		var inputs = rules.OfType<ShopReplacementInput>().ToList();
		if (host is not IShop shop || config.ActionPlan is not null || config.ConditionExpression is not null ||
		    targets.Count == 0 || targets.Count + inputs.Count != rules.Count ||
		    targets.DistinctBy(x => x.Line.Id).Count() != targets.Count ||
		    inputs.Any(x => targets.All(t => t.Line.Id != x.TargetId)) ||
		    inputs.DistinctBy(x => (x.TargetId, x.SupplierId, x.Line.Id)).Count() != inputs.Count)
		{
			reason = "Set one margin per sale line and attach each supplier input once. This goal uses no steps or expressions.";
			return false;
		}

		foreach (var target in targets)
		{
			var line = shop.Merchandises.FirstOrDefault(x => x.Id == target.Line.Id);
			if (line is null)
			{
				reason = $"Sale line #{target.Line.Id} is missing.";
				return false;
			}

			var price = Estimate(shop, line, target, rules, new ReplacementQuotePath());
			if (price.Failure is not null)
			{
				reason = $"Line #{line.Id} - {price.Failure}";
				return false;
			}
		}

		reason = $"Protecting {targets.Count} sale line(s) at checkout.";
		return true;
	}

	internal static ReplacementPrice Quote(IShop shop, IMerchandise line, IEnumerable<IManagerGoal> goals,
		ReplacementQuotePath? path)
	{
		ReplacementPrice highest = default;
		foreach (var goal in goals)
		{
			if (!Applies(goal)) continue;
			var rules = goal.Configuration.Conditions;
			if (rules is not { Count: > 0 } || rules.Any(r => r is ShopReplacementMargin { Line.Id: <= 0 }
			    or ShopReplacementInput { TargetId: <= 0 }))
			{
				return ReplacementPrice.Unavailable(Invalid);
			}

			foreach (var rule in rules.OfType<ShopReplacementMargin>().Where(x => x.Line.Id == line.Id))
			{
				var price = Estimate(shop, line, rule, rules, path ??= new ReplacementQuotePath());
				if (price.Failure is not null) return price;
				if (highest.Minimum is null || price.Minimum > highest.Minimum) highest = price;
			}
		}

		return highest;
	}

	internal static ReplacementPrice Estimate(IShop shop, IMerchandise line, ShopReplacementMargin rule,
		IReadOnlyCollection<IEmploymentTaskCondition> rules, ReplacementQuotePath path)
	{
		if (rule.CurrencyId <= 0 || shop.Currency.Id != rule.CurrencyId || !rule.Line.Matches(line) ||
		    rule.PricingWeight != (rule.Line.Material > 0 ? line.CommodityPricingWeight : 0) ||
		    rule.Markup < 0M || rule.Cost < 0M || rule.Batch < 1 || rule.Yield is <= 0M or > 1M || rule.Key.Length > 200)
		{
			return ReplacementPrice.Unavailable(Invalid);
		}

		if (!path.Enter(shop.Id, line.Id))
		{
			return ReplacementPrice.Unavailable("The supplier chain is circular or too large.");
		}

		try
		{
			var batchCost = rule.Cost;
			foreach (var input in rules.OfType<ShopReplacementInput>().Where(x => x.TargetId == line.Id))
			{
				var supplier = shop.Gameworld.Shops.Get(input.SupplierId);
				var source = supplier?.Merchandises.FirstOrDefault(x => x.Id == input.Line.Id);
				if (supplier is null || supplier.Id == shop.Id || supplier.Currency.Id != rule.CurrencyId ||
				    source is null || !input.Line.Matches(source) || input.Amount <= 0M || input.Key.Length > 200 ||
				    input.Line.Material == 0 && input.Amount != Math.Truncate(input.Amount))
				{
					return ReplacementPrice.Unavailable($"Review supplier #{input.SupplierId}, line #{input.Line.Id} and its quantity.");
				}

				var units = input.Line.Material == 0 ? input.Amount :
					((double)input.Amount / source.CommodityPricingWeight).ToAccountingDecimal();
				if (units is <= 0 or > int.MaxValue)
				{
					return ReplacementPrice.Unavailable("The requested input quantity cannot be priced.");
				}

				if (path.Contains(supplier.Id, source.Id))
				{
					return ReplacementPrice.Unavailable("The supplier chain is circular.");
				}

				var count = (int)decimal.Ceiling(units);
				var quote = supplier is Shop store
					? store.GetSupplierQuote(source, count, path)
					: supplier.GetPriceCalculation(null, source, count);
				if (quote?.UnavailableReason is { } failure) return ReplacementPrice.Unavailable(failure);
				if (quote is null || quote.TotalPrice < 0M) return ReplacementPrice.Unavailable(Invalid);

				// A counted order uses checkout rounding. Weighed orders prorate tax as well as the net price.
				batchCost += input.Line.Material == 0 ? quote.TotalPrice :
					(quote.AdjustedUnitPrice + quote.UnitTax) * units;
			}

			if (batchCost <= 0M)
			{
				return ReplacementPrice.Unavailable("Supply a positive batch cost or priced inputs.");
			}

			var cost = batchCost / (rule.Batch * rule.Yield);
			var minimum = cost * (1M + rule.Markup);
			if (minimum <= 0M || minimum > decimal.MaxValue / int.MaxValue)
			{
				return ReplacementPrice.Unavailable("The replacement cost is outside the supported price range.");
			}

			if (rule.Line.Material == 0) minimum = decimal.Ceiling(minimum);
			return new ReplacementPrice(minimum, UnitCost: cost);
		}
		catch (OverflowException)
		{
			return ReplacementPrice.Unavailable("The replacement cost is outside the supported price range.");
		}
		finally
		{
			path.Leave(shop.Id, line.Id);
		}
	}
}
