#nullable enable

using System.Globalization;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Framework.Units;

namespace MudSharp.Commands.Helpers;

internal static class ShopReplacementCommands
{
	private static IMerchandise? SaleLine(IShop shop, string selector) =>
		long.TryParse(selector, out var id)
			? shop.Merchandises.FirstOrDefault(x => x.Id == id)
			: shop.Merchandises.FirstOrDefault(x => x.Name.EqualTo(selector));

	private static bool TryPercent(ICharacter actor, string text, out decimal value)
	{
		value = 0;
		var culture = actor.Account.Culture;
		var symbol = culture.NumberFormat.PercentSymbol;
		if (text.EndsWith('%')) symbol = "%";
		if (!text.EndsWith(symbol, StringComparison.Ordinal) ||
		    !decimal.TryParse(text[..^symbol.Length], NumberStyles.AllowDecimalPoint, culture, out var percent))
		{
			return false;
		}

		value = percent / 100M;
		return true;
	}

	internal static bool TryParse(ICharacter actor, IEmploymentHost host, EmploymentManagerGoalDraft draft,
		StringStack input, out IEmploymentTaskCondition condition, out string message)
	{
		condition = null!;
		var kind = input.PopSpeech().ToLowerInvariant();
		var selector = input.PopSpeech();
		if (host is not IShop shop || kind is not ("input" or "margin") ||
		    SaleLine(shop, selector) is not { } target || !ShopCostLine.For(target).Matches(target))
		{
			message = $"Use {"goals condition margin <sale line> <markup%> [cost <amount>] [batch <units>] [yield <success%>]".ColourCommand()} or {"goals condition input <sale line> <supplier> <input line> <quantity|mass>".ColourCommand()}.";
			return false;
		}

		var hasMargin = draft.Conditions.OfType<ShopReplacementMargin>().Any(x => x.Line.Id == target.Id);
		if (kind == "margin")
		{
			if (hasMargin)
			{
				message = "This draft already has a markup for that sale line. Remove the old margin first.";
				return false;
			}

			return TryMargin(actor, shop, target, input, out condition, out message);
		}

		if (!hasMargin)
		{
			message = "Add the margin for that sale line before listing its inputs.";
			return false;
		}

		var source = input.PopSpeech();
		var inputSelector = input.PopSpeech();
		var supplier = long.TryParse(source, out var id)
			? actor.Gameworld.Shops.Get(id)
			: actor.Gameworld.Shops.FirstOrDefault(x => x.Name.EqualTo(source));
		if (supplier is null || supplier.Id == shop.Id || supplier.Currency.Id != shop.Currency.Id ||
		    SaleLine(supplier, inputSelector) is not { } line || !ShopCostLine.For(line).Matches(line))
		{
			message = "Specify another shop trading in the same currency and one of its sale lines. Use IDs or exact names.";
			return false;
		}

		if (draft.Conditions.OfType<ShopReplacementInput>()
		    .Any(x => x.TargetId == target.Id && x.SupplierId == supplier.Id && x.Line.Id == line.Id))
		{
			message = "That input is already listed. Enter the full amount for a batch in one entry.";
			return false;
		}

		decimal amount;
		if (line.MerchandiseType == MerchandiseType.Commodity)
		{
			if (!EmploymentManagerGoalAuthoringService.TryReadMass(actor, input, out var weight) ||
			    weight > (double)decimal.MaxValue || (amount = weight.ToAccountingDecimal()) <= 0)
			{
				message = $"Enter the mass required for one batch, for example {"205g".ColourCommand()}.";
				return false;
			}
		}
		else if (int.TryParse(input.PopSpeech(), NumberStyles.Integer, actor, out var count) && count > 0)
		{
			amount = count;
		}
		else
		{
			message = "Enter a positive whole number of items per batch.";
			return false;
		}

		if (!input.IsFinished)
		{
			message = "Enter just one quantity or mass for this input.";
			return false;
		}

		condition = new ShopReplacementInput(target.Id, supplier.Id, ShopCostLine.For(line), amount);
		message = string.Empty;
		return true;
	}

	private static bool TryMargin(ICharacter actor, IShop shop, IMerchandise target, StringStack input,
		out IEmploymentTaskCondition condition, out string message)
	{
		condition = null!;
		if (!TryPercent(actor, input.PopSpeech(), out var markup) || markup < 0M)
		{
			message = $"Specify a non-negative markup on cost, for example {"40%".ColourCommand()}.";
			return false;
		}

		var batch = 1;
		var yieldRate = 1M;
		var cost = 0M;
		var seen = new HashSet<string>();
		while (!input.IsFinished)
		{
			var option = input.PopSpeech().ToLowerInvariant();
			var value = input.PopSpeech();
			if (!seen.Add(option))
			{
				message = $"Specify {option.ColourCommand()} only once.";
				return false;
			}

			switch (option)
			{
				case "cost" when shop.Currency.TryGetExactPrice(value, out cost) && cost > 0M:
				case "batch" when int.TryParse(value, NumberStyles.Integer, actor, out batch) && batch > 0:
				case "yield" when TryPercent(actor, value, out yieldRate) && yieldRate is > 0M and <= 1M:
					break;
				default:
					message = "Use a positive cost per attempt, a positive whole output per batch and a yield over 0% up to 100%. Quote amounts containing spaces.";
					return false;
			}
		}

		condition = new ShopReplacementMargin(ShopCostLine.For(target), shop.Currency.Id, markup, cost, batch, yieldRate,
			target.MerchandiseType == MerchandiseType.Commodity ? target.CommodityPricingWeight : 0);
		message = string.Empty;
		return true;
	}

	internal static string Describe(ShopReplacementInput input, ICharacter actor)
	{
		var amount = input.Line.Material == 0 ? input.Amount.ToString("N0", actor) :
			actor.Gameworld.UnitManager.DescribeExact((double)input.Amount, UnitType.Mass, actor);
		return $"line #{input.TargetId.ToString("N0", actor)} needs {amount.ColourValue()} from shop #{input.SupplierId.ToString("N0", actor)}, line #{input.Line.Id.ToString("N0", actor)} per batch";
	}

	internal static void AppendReview(StringBuilder sb, ICharacter actor, IEmploymentHost host, ManagerGoalConfiguration config)
	{
		if (host is not IShop shop || config.Conditions is not { } rules) return;
		sb.AppendLine("Replacement costs per sale unit".ColourName());
		foreach (var target in rules.OfType<ShopReplacementMargin>())
		{
			var line = shop.Merchandises.FirstOrDefault(x => x.Id == target.Line.Id);
			if (line is null)
			{
				sb.AppendLine($"Sale line #{target.Line.Id.ToString("N0", actor)} is missing.".ColourError());
				continue;
			}

			var estimate = ShopReplacementPricing.Estimate(shop, line, target, rules, new ReplacementQuotePath());
			if (estimate.UnitCost is not { } cost || estimate.Minimum is not { } floor)
			{
				sb.AppendLine($"{line.Name.ColourName()} - {estimate.Failure?.ColourError()}");
				continue;
			}

			string Money(decimal value) => shop.Currency.Describe(value, CurrencyDescriptionPatternType.ShortDecimal).ColourValue();
			var sale = shop.GetPriceCalculation(null, line, 1);
			var price = sale.UnavailableReason is null ? Money(sale.TotalPretaxPrice) : "unavailable".ColourError();
			sb.AppendLine($"{line.Name.ColourName()} - expected cost {Money(cost)}, minimum before tax {Money(floor)}, current public price before tax {price}.");
		}

		sb.AppendLine("Each sale uses the highest applicable minimum after deals and haggling. Include labour and overheads in the batch cost if needed.");
	}
}
