using MudSharp.Economy.Employment;
using MudSharp.Economy.Shops;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

#nullable enable

namespace MudSharp.Economy;

internal interface IFreshnessCheckout
{
	FreshnessRequirement? RequiredFreshness { get; }
}

internal static class PerishableStock
{
	internal const string Help = """
		shop merch set freshness sell|buy fresh|usable|off [fresh hours] [usable hours]
		shop merch set freshness staleprice <percentage of normal price>
		shop merch set freshness stale|spoiled retain|salvage|discard
		shop merch set freshness off
		""";

	internal static bool TryRequirement(ICharacter actor, StringStack command, out FreshnessRequirement? requirement)
	{
		requirement = null;
		var mode = command.PopSpeech().ToLowerInvariant();
		if (mode == "off") return command.IsFinished;
		if (mode is not ("fresh" or "usable")) return false;
		bool Hours(out TimeSpan duration)
		{
			duration = default;
			if (command.IsFinished) return true;
			if (!double.TryParse(command.PopSpeech().TrimEnd('h', 'H'), actor, out var hours) ||
			    !double.IsFinite(hours) || hours is < 0 or > 876000) return false;
			duration = TimeSpan.FromHours(hours);
			return true;
		}

		if (!Hours(out var fresh) || !Hours(out var usable) || !command.IsFinished) return false;
		requirement = new(mode == "usable", fresh, usable);
		return true;
	}

	internal static bool TryConfigure(ICharacter actor, StringStack command, MerchandiseFreshnessPolicy? current,
		out MerchandiseFreshnessPolicy? result)
	{
		result = null;
		var part = command.PopSpeech().ToLowerInvariant();
		if (part == "off") return command.IsFinished;
		var policy = current ?? new MerchandiseFreshnessPolicy();
		switch (part)
		{
			case "sell":
			case "buy":
				if (!TryRequirement(actor, command, out var rule)) return false;
				policy = part == "sell" ? policy with { Sale = rule } : policy with { Receipt = rule };
				break;
			case "staleprice":
				if (!command.SafeRemainingArgument.TryParsePercentageDecimal(actor.Account.Culture, out var multiplier) ||
				    multiplier is <= 0m or > 1m) return false;
				policy = policy with { StalePrice = multiplier };
				break;
			case "stale":
			case "spoiled":
				if (!Enum.TryParse<DeterioratedStockAction>(command.SafeRemainingArgument, true, out var action) ||
				    !Enum.IsDefined(action)) return false;
				policy = part == "stale" ? policy with { Stale = action } : policy with { Spoiled = action };
				break;
			default:
				return false;
		}
		if (policy != new MerchandiseFreshnessPolicy()) result = policy;
		return true;
	}

	internal static string Describe(FreshnessRequirement? rule, IPerceiver voyeur)
	{
		if (rule is null) return "unrestricted";
		var text = rule.AllowStale ? "whole, fresh or stale" : "whole and fresh";
		if (rule.MinimumFresh > TimeSpan.Zero) text += $", fresh for at least {rule.MinimumFresh.Describe(voyeur)}";
		if (rule.MinimumUsable > TimeSpan.Zero) text += $", usable for at least {rule.MinimumUsable.Describe(voyeur)}";
		return text;
	}

	internal static string Describe(MerchandiseFreshnessPolicy? policy, IPerceiver voyeur) =>
		policy is null ? "No freshness policy." :
			$"Sell {Describe(policy.Sale, voyeur).ColourValue()}. Buy {Describe(policy.Receipt, voyeur).ColourValue()}. " +
			$"Stale price {policy.StalePrice.ToString("P2", voyeur).ColourValue()}. " +
			$"Stale stock {policy.Stale.DescribeEnum().ColourName()}. Spoiled stock {policy.Spoiled.DescribeEnum().ColourName()}.";

	// A minimum life promised at receipt is not a reason to reorder an otherwise usable lot the next minute.
	internal static FreshnessRequirement? ForUse(IMerchandise line) =>
		line.FreshnessPolicy?.Sale ?? (line.FreshnessPolicy?.Receipt is { } rule ? new(rule.AllowStale) : null);

	internal static bool Usable(IMerchandise line, IGameItem item) =>
		ForUse(line)?.Accepts(item, DateTime.UtcNow) ?? true;

	internal static bool Saleable(IMerchandise line, IGameItem item) =>
		line.FreshnessPolicy?.Sale?.Accepts(item, DateTime.UtcNow) ?? true;

	internal static IEnumerable<IGameItem> Rotate(this IEnumerable<IGameItem> stock, FreshnessRequirement? rule,
		bool preview = false)
	{
		if (rule is null) return stock;
		var now = DateTime.UtcNow;
		return stock.Where(x => x.IsWholeForTrade())
			.Select(x => (Item: x, Assessment: preview ? x.PreviewFreshness(now) : x.AssessFreshness(now)))
			.Where(x => rule.Accepts(x.Assessment))
			.OrderBy(x => (rule.AllowStale ? x.Assessment?.UsableLife : x.Assessment?.FreshLife) ?? TimeSpan.MaxValue)
			.ThenBy(x => x.Assessment?.UsableLife ?? TimeSpan.MaxValue)
			.ThenBy(x => x.Item.Id)
			.Select(x => x.Item);
	}

	internal static IEnumerable<IGameItem> ForPurchase(this IShop shop, IMerchandise line,
		FreshnessRequirement? buyer = null, bool preview = false)
	{
		var rule = FreshnessRequirement.Combine(line.FreshnessPolicy?.Sale, buyer);
		var items = shop.StockedItems(line);
		return rule is null ? items : items.Where(x => Shop.CanReleaseStock(x)).Rotate(rule, preview);
	}

	internal static long UnitsOnHand(IShop shop, IMerchandise line)
	{
		if (ForUse(line) is null)
		{
			var stock = shop.StocktakeMerchandise(line);
			return (long)stock.OnFloorCount + stock.InStockroomCount;
		}
		return shop.StockedItems(line).Where(x => Shop.CanReleaseStock(x) && Usable(line, x))
			.Sum(x => (long)x.Quantity);
	}

	internal static double UsableWeight(IShop shop, IMerchandise line) =>
		shop.StockedItems(line).Where(x => Shop.CanReleaseStock(x) && Usable(line, x))
			.Sum(x => x.GetItemType<ICommodity>()?.Weight ?? 0);

	internal static IEnumerable<IEmploymentActiveTask> Incoming(IShop shop, IMerchandise line)
	{
		if (ForUse(line) is null || shop is Shop { HasUnloadedEmployment: true, HadUnfinishedTasksAtStartup: false })
			return [];
		return shop.TaskBoard.ActiveTasks.Where(task =>
			task.Status is EmploymentTaskStatus.Pending or EmploymentTaskStatus.Assigned or
				EmploymentTaskStatus.InProgress or EmploymentTaskStatus.Blocked &&
			task.ActionPlan.Steps.LastOrDefault() is ShopStockTransferActionStep transfer &&
			transfer.TargetShop.Id == shop.Id && transfer.TargetMerchandise.Id == line.Id);
	}

	internal static long IncomingPurchases(IShop shop, IMerchandise line) =>
		Incoming(shop, line).SelectMany(x => x.ActionPlan.Steps.OfType<PurchaseActionStep>())
			.Sum(x => (long)(x.Quantity ?? 0));

	internal static int DiscountedUnits(IMerchandise line, IEnumerable<IGameItem> stock, int quantity, bool preview = false)
	{
		if (line.FreshnessPolicy is not { Sale.AllowStale: true, StalePrice: < 1m } ||
		    quantity <= 0 || line.MerchandiseType != MerchandiseType.Item) return 0;
		var now = DateTime.UtcNow;
		var remaining = quantity;
		var stale = 0;
		foreach (var item in stock)
		{
			var units = Math.Min(remaining, item.Quantity);
			var assessment = preview ? item.PreviewFreshness(now) : item.AssessFreshness(now);
			if (assessment?.State == FoodFreshness.Stale) stale += units;
			remaining -= units;
			if (remaining <= 0) break;
		}
		return stale;
	}
}
