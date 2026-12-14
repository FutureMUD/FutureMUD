using System.Globalization;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Shops;
using MudSharp.Framework;

#nullable enable

namespace MudSharp.Economy.Employment;

/// <summary>
/// One permanent shop buys finished goods or replenishes a stockroom input. The cap is for the whole
/// shortfall. Both the destination line and the supplier are pinned by ID across restarts.
/// </summary>
public sealed record ShopStockPurchaseCondition(long MerchandiseId, long PrototypeId, long SupplierId, long CurrencyId,
	int Target, decimal Maximum, long? IngredientRoomId = null) : IEmploymentTaskCondition
{
	public EmploymentTaskConditionType ConditionType => EmploymentTaskConditionType.ShopStockPurchase;
	public EmploymentAuthoritySet RequiredAuthority => new(EmploymentAuthority.ManageStockRules |
		EmploymentAuthority.ApprovePurchases | EmploymentAuthority.ManageDeliveryRoutes);

	internal string Key => IngredientRoomId is { } room
		? FormattableString.Invariant($"buyinputs:v1:{MerchandiseId}:{PrototypeId}:{SupplierId}:{CurrencyId}:{room}")
		: FormattableString.Invariant($"buystock:v1:{MerchandiseId}:{PrototypeId}:{SupplierId}:{CurrencyId}");

	internal static ShopStockPurchaseCondition FromRecord(string? key, int target, decimal maximum)
	{
		static bool ReadId(string value, out long id) =>
			long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out id) && id > 0;

		var parts = key?.Split(':') ?? [];
		long roomId = 0;
		if ((parts is ["buystock", "v1", _, _, _, _] ||
		     parts is ["buyinputs", "v1", _, _, _, _, var room] && ReadId(room, out roomId)) &&
		    ReadId(parts[2], out var lineId) && ReadId(parts[3], out var protoId) &&
		    ReadId(parts[4], out var supplierId) && ReadId(parts[5], out var currencyId))
		{
			return new ShopStockPurchaseCondition(lineId, protoId, supplierId, currencyId, target, maximum,
				roomId > 0 ? roomId : null);
		}

		// Keep an unreadable condition visible and blocked. Never broaden it to any supplier.
		return new ShopStockPurchaseCondition(0, 0, 0, 0, 0, 0M);
	}

	public bool IsSatisfied(IEmploymentTaskContext context, DateTimeOffset now, out string reason) =>
		TryGetShortfall(context.Employer, out _, out _, out reason);

	internal bool TryGetShortfall(IEmploymentHost employer, out IMerchandise merchandise, out int quantity,
		out string reason)
	{
		quantity = 0;
		merchandise = null!;
		if (employer is not IPermanentShop shop || shop.Currency.Id != CurrencyId || SupplierId <= 0 ||
		    SupplierId == shop.Id || Maximum <= 0M || Target <= 0 || PrototypeId <= 0 ||
		    shop.Merchandises.FirstOrDefault(x => x.Id == MerchandiseId) is not
			    { MerchandiseType: MerchandiseType.Item } line || line.Item?.Id != PrototypeId ||
		    !shop.ShopfrontRooms.Any())
		{
			reason = InvalidConfiguration;
			return false;
		}

		merchandise = line;
		if (IngredientRoomId is { } roomId)
		{
			if (roomId <= 0 || shop.StockroomRoom?.Id != roomId || line.WillSell)
			{
				reason = InvalidConfiguration;
				return false;
			}

			var units = ShopIngredientStock.InStore(shop, line).Sum(x => (long)x.Quantity);
			quantity = (int)Math.Max(0L, Target - units);
			reason = quantity == 0
				? FormattableString.Invariant($"Stockroom quantity for {line.Name} is {units}. The target is {Target}.")
				: string.Empty;
			return quantity > 0;
		}

		if (!line.WillSell)
		{
			reason = InvalidConfiguration;
			return false;
		}

		var stock = shop.StocktakeMerchandise(line);
		var current = (long)stock.OnFloorCount + stock.InStockroomCount;
		quantity = (int)Math.Max(0L, Target - current);
		reason = quantity == 0
			? FormattableString.Invariant($"Stock for {line.Name} is {current}. The target is {Target}.")
			: string.Empty;
		return quantity > 0;
	}

	internal const string InvalidConfiguration =
		"Check the shopfront, stockroom, merchandise sale setting, prototype, quantity, supplier, currency and order cap for this stock goal.";

	internal static bool TryBuildActionPlan(IManagerGoal goal, IEmploymentTaskContext context,
		out EmploymentActionPlan? plan, out string reason)
	{
		plan = null;
		reason = InvalidConfiguration;
		if (context is not EmploymentTaskContext concrete || context.Employer is not IPermanentShop shop ||
		    goal.Configuration.Conditions?.OfType<ShopStockPurchaseCondition>().ToArray() is not [var rule] ||
		    !rule.TryGetShortfall(shop, out var line, out var quantity, out reason))
		{
			return false;
		}

		if (rule.IngredientRoomId.HasValue && ShopIngredientStock.Orders(shop, line).Any())
		{
			reason = $"An existing order for {line.Name} must finish before another can be placed.";
			return false;
		}

		var supplier = rule.SupplierId.ToString(CultureInfo.InvariantCulture);
		var selector = EmploymentItemSelector.ForPrototype(rule.PrototypeId);
		var maximum = new MoneyAmount(shop.Currency, rule.Maximum);
		var order = new PurchaseActionStep(quantity, selector, supplier, shop.Currency, maximum);
		if (!EmploymentFinanceService.TryPreviewPurchaseTarget(concrete, order, out var quote, out reason, line))
		{
			return false;
		}

		if (quote.Price <= 0M || !quote.Locations.Any())
		{
			reason = "The supplier needs a trading location and a positive price for this order.";
			return false;
		}

		// Reserve only the quote. A more expensive checkout needs a new approval even if under the original cap.
		var cost = new MoneyAmount(shop.Currency, quote.Price);
		// A dry ledger should defer this line until the next evaluation, leaving the
		// worker available for other work. The reserve step checks again when assigned.
		if (!EmploymentFinanceService.CanReserveFunds(concrete, cost, out reason))
		{
			return false;
		}

		var description = $"Restock {line.Name} from {quote.Shop.Name}";
		plan = new EmploymentActionPlan([
			new CataloguedActionShellStep("authorise", description, cost),
			new CataloguedActionShellStep("reserve", description, cost),
			new PurchaseActionStep(quantity, selector, supplier, shop.Currency, cost),
			new ShopStockTransferActionStep(shop, shop, line, rule.IngredientRoomId.HasValue
				? shop.StockroomRoom
				: shop.ShopfrontRooms.First())
		]);
		reason = $"Prepared a purchase of {quantity.ToString("N0", CultureInfo.InvariantCulture)} units of {line.Name} from {quote.Shop.Name}.";
		return true;
	}
}
