using System.Globalization;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Shops;
using MudSharp.Framework;
using MudSharp.Framework.Units;
using MudSharp.GameItems.Interfaces;

#nullable enable

namespace MudSharp.Economy.Employment;

/// <summary>Base mass units, independent of the builder's display units or the supplier's pricing unit.</summary>
public sealed record ShopPurchaseWeight(long MaterialId, long? TagId, double Target, double Batch)
{
	internal bool IsValid => MaterialId > 0 && TagId is null or > 0 &&
	                         double.IsFinite(Target) && Target > 0 && double.IsFinite(Batch) && Batch > 0;

	internal string Descriptor => TagId is { } tag
		? FormattableString.Invariant($"{MaterialId}|{tag}")
		: MaterialId.ToString(CultureInfo.InvariantCulture);

	internal bool Matches(IMerchandise line) =>
		IsValid && line.MerchandiseType == MerchandiseType.Commodity &&
		line.CommodityMaterial?.Id == MaterialId && line.CommodityTag?.Id == TagId;
}

/// <summary>One capped order for counted or weighed goods. Only permanent shops have a private input store.</summary>
public sealed record ShopStockPurchaseCondition(long MerchandiseId, long PrototypeId, long SupplierId, long CurrencyId,
	int Target, decimal Maximum, long? IngredientRoomId = null, ShopPurchaseWeight? Weight = null,
	double? ReorderAt = null, int? CountBatch = null) : IEmploymentTaskCondition
{
	public EmploymentTaskConditionType ConditionType => EmploymentTaskConditionType.ShopStockPurchase;
	public EmploymentAuthoritySet RequiredAuthority => new(EmploymentAuthority.ManageStockRules |
		EmploymentAuthority.ApprovePurchases | EmploymentAuthority.ManageDeliveryRoutes);

	// Keep legacy conditions byte-for-byte unless a buyer opts into bulk purchasing.
	internal string Key => ReorderAt.HasValue || CountBatch.HasValue
		? FormattableString.Invariant($"lot:v1:{ReorderAt ?? -1:R}:{CountBatch ?? 0}:{OriginalKey}")
		: OriginalKey;

	internal bool ValidLot => (CountBatch == null || Weight == null && CountBatch > 0 && CountBatch <= Target) &&
		(ReorderAt is null || ReorderAt >= 0 && ReorderAt < (Weight?.Target ?? Target) &&
		 (Weight != null || ReorderAt == Math.Truncate(ReorderAt.Value)) &&
		 ReorderAt + (Weight?.Batch ?? CountBatch ?? 0) <= (Weight?.Target ?? Target));

	internal double OrderSize(double current)
	{
		if (!ValidLot || !double.IsFinite(current) || current < 0 || current > ReorderAt) return 0;
		var target = Weight?.Target ?? Target;
		return Math.Clamp(target - current, 0.0, Weight?.Batch ?? CountBatch ?? Target);
	}

	private string OriginalKey => Weight is { } weight
		? FormattableString.Invariant($"buyweight:v1:{MerchandiseId}:{PrototypeId}:{SupplierId}:{CurrencyId}:{IngredientRoomId ?? 0}:{weight.MaterialId}:{weight.TagId ?? 0}:{weight.Target:R}:{weight.Batch:R}")
		: IngredientRoomId is { } room
		? FormattableString.Invariant($"buyinputs:v1:{MerchandiseId}:{PrototypeId}:{SupplierId}:{CurrencyId}:{room}")
		: FormattableString.Invariant($"buystock:v1:{MerchandiseId}:{PrototypeId}:{SupplierId}:{CurrencyId}");

	internal static ShopStockPurchaseCondition FromRecord(string? key, int target, decimal maximum)
	{
		static bool ReadId(string value, out long id) =>
			long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out id) && id > 0;

		var parts = key?.Split(':') ?? [];
		if (parts is ["lot", "v1", var trigger, var count, "buystock" or "buyinputs" or "buyweight", ..] &&
		    double.TryParse(trigger, NumberStyles.Float, CultureInfo.InvariantCulture, out var reorder) &&
		    (reorder == -1 || reorder >= 0) && int.TryParse(count, NumberStyles.None, CultureInfo.InvariantCulture, out var lot) &&
		    lot >= 0 && (reorder >= 0 || lot > 0))
		{
			var rule = FromRecord(string.Join(":", parts[4..]), target, maximum) with
			{
				ReorderAt = reorder < 0 ? null : reorder, CountBatch = lot == 0 ? null : lot
			};
			return rule.ValidLot ? rule : new ShopStockPurchaseCondition(0, 0, 0, 0, 0, 0M);
		}

		long roomId = 0;
		if ((parts is ["buystock", "v1", _, _, _, _] ||
		     parts is ["buyinputs", "v1", _, _, _, _, var room] && ReadId(room, out roomId)) &&
		    ReadId(parts[2], out var lineId) && ReadId(parts[3], out var protoId) &&
		    ReadId(parts[4], out var supplierId) && ReadId(parts[5], out var currencyId))
		{
			return new ShopStockPurchaseCondition(lineId, protoId, supplierId, currencyId, target, maximum,
				roomId > 0 ? roomId : null);
		}

		if (target == 0 && parts is ["buyweight", "v1", _, _, _, _, var location, var material, var tag, var mass, var batch] &&
		    ReadId(parts[2], out var line) && ReadId(parts[3], out var proto) &&
		    ReadId(parts[4], out var supplier) && ReadId(parts[5], out var currency) &&
		    long.TryParse(location, NumberStyles.None, CultureInfo.InvariantCulture, out var store) && store >= 0 &&
		    ReadId(material, out var materialId) &&
		    long.TryParse(tag, NumberStyles.None, CultureInfo.InvariantCulture, out var tagId) && tagId >= 0 &&
		    double.TryParse(mass, NumberStyles.Float, CultureInfo.InvariantCulture, out var weight) &&
		    double.TryParse(batch, NumberStyles.Float, CultureInfo.InvariantCulture, out var limit) &&
		    new ShopPurchaseWeight(materialId, tagId == 0 ? null : tagId, weight, limit) is { IsValid: true } order)
		{
			return new ShopStockPurchaseCondition(line, proto, supplier, currency, 0, maximum,
				store == 0 ? null : store, order);
		}

		// Keep an unreadable condition visible and blocked. Never broaden it to any supplier.
		return new ShopStockPurchaseCondition(0, 0, 0, 0, 0, 0M);
	}

	public bool IsSatisfied(IEmploymentTaskContext context, DateTimeOffset now, out string reason) =>
		TryGetShortfall(context.Employer, out _, out _, out reason);

	internal bool MatchesLine(IMerchandise line) =>
		line.Id == MerchandiseId && line.Item?.Id == PrototypeId &&
		(Weight?.Matches(line) ?? line.MerchandiseType == MerchandiseType.Item);

	internal bool MatchesOrder(PurchaseActionStep step, double missing) => Weight is { } weight
		? step.TargetKind == EmploymentPurchaseTargetKind.Commodity &&
		  step.CommodityDescriptor == weight.Descriptor && step.CommodityWeight is > 0 &&
		  step.CommodityWeight <= missing
		: step.TargetKind == EmploymentPurchaseTargetKind.Item && step.Quantity is > 0 && step.Quantity <= missing;

	internal bool TryGetShortfall(IEmploymentHost employer, out IMerchandise merchandise, out double quantity,
		out string reason)
	{
		quantity = 0;
		merchandise = null!;
		reason = InvalidConfiguration;
		if (!ValidLot || employer is not IShop shop || shop.Currency.Id != CurrencyId || SupplierId <= 0 ||
		    SupplierId == shop.Id || Maximum <= 0M || PrototypeId <= 0 ||
		    (Weight is null ? Target <= 0 : Target != 0) ||
		    shop.Merchandises.FirstOrDefault(MatchesLine) is not { } line ||
		    line.WillSell == IngredientRoomId.HasValue)
		{
			return false;
		}

		merchandise = line;
		double current;
		if (IngredientRoomId is { } roomId)
		{
			if (roomId <= 0 || shop is not IPermanentShop workshop || workshop.StockroomRoom?.Id != roomId)
			{
				return false;
			}

			var items = ShopIngredientStock.InStore(workshop, line);
			current = Weight is null
				? items.Sum(x => (long)x.Quantity)
				: items.Sum(x => x.GetItemType<ICommodity>()?.Weight ?? 0.0);
		}
		else if (Weight is not null)
		{
			if (PerishableStock.ForUse(line) is not null)
				current = PerishableStock.UsableWeight(shop, line);
			else
			{
				var stock = shop.StocktakeMerchandiseWeight(line);
				current = stock.OnFloorWeight + stock.InStockroomWeight;
			}
		}
		else
		{
			current = PerishableStock.UnitsOnHand(shop, line);
		}

		if (!double.IsFinite(current) || current < 0.0)
		{
			return false;
		}

		var target = Weight?.Target ?? Target;
		quantity = OrderSize(current);
		if (quantity <= 0)
		{
			var label = IngredientRoomId.HasValue ? "Stockroom quantity" : "Stock";
			reason = $"{label} for {line.Name} is {DescribeAmount(shop, current)}. The target is {DescribeAmount(shop, target)}." +
			         (ReorderAt is { } point ? $" Reorder at {DescribeAmount(shop, point)}." : "");
			return false;
		}

		reason = string.Empty;
		return true;
	}

	private string DescribeAmount(IShop shop, double amount)
	{
		if (Weight is null)
		{
			return amount.ToString("G", CultureInfo.InvariantCulture);
		}

		// This diagnostic is saved on the goal without a viewing character.
		var units = (shop as IHaveFuturemud)?.Gameworld?.UnitManager;
		return units?.Units.FirstOrDefault(x => x.Type == UnitType.Mass)?.System is { } system
			? units.DescribeExact(amount, UnitType.Mass, system, CultureInfo.InvariantCulture)
			: FormattableString.Invariant($"{amount} base weight units");
	}

	internal const string InvalidConfiguration =
		"Check the stockroom, merchandise sale setting, prototype or material, target, supplier, currency and order cap for this goal.";

	internal static bool TryBuildActionPlan(IManagerGoal goal, IEmploymentTaskContext context,
		out EmploymentActionPlan? plan, out string reason)
	{
		plan = null;
		reason = InvalidConfiguration;
		if (context is not EmploymentTaskContext concrete || context.Employer is not IShop shop ||
		    goal.Configuration.Conditions?.OfType<ShopStockPurchaseCondition>().ToArray() is not [var rule] ||
		    !rule.TryGetShortfall(shop, out var line, out var quantity, out reason))
		{
			return false;
		}

		// Legacy public handovers take one item. Commissioned lots support a set of separate items.
		var publicFirst = shop is IPermanentShop && !line.WillBuy && goal.Policy.RiskLimits.PublicSupplyFee is > 0M &&
		                  shop.Gameworld.GetStaticInt("PublicSupplyFirstMinutes") > 0 &&
		                  shop.Gameworld.GetStaticInt("PublicSupplyClaimMinutes") > 0;
		if (publicFirst && rule.Weight is null &&
		    (rule.CountBatch == null || !Commerce.CommercialBoard.Enabled(shop.Gameworld))) quantity = 1;

		var destination = rule.IngredientRoomId.HasValue
			? (shop as IPermanentShop)?.StockroomRoom
			: ShopStockDestination.Counter(shop);
		if (destination is null)
		{
			reason = "Set up the shopfront or stall before ordering stock.";
			return false;
		}

		var transfer = new ShopStockTransferActionStep(shop, shop, line, destination);
		if (!transfer.CheckDestination(out _, out reason))
		{
			return false;
		}

		if (PerishableStock.Incoming(shop, line).Any() ||
		    shop.TaskBoard.ActiveTasks.Any(task => task.SourceGoalId is not null &&
			    task.Status is EmploymentTaskStatus.Pending or EmploymentTaskStatus.Assigned or
				    EmploymentTaskStatus.InProgress or EmploymentTaskStatus.Blocked &&
			    task.ActionPlan.Steps is [_, _, PurchaseActionStep, ShopStockTransferActionStep previous] &&
			    previous.TargetShop.Id == shop.Id && previous.TargetMerchandise.Id == line.Id))
		{
			reason = $"An existing order for {line.Name} must finish before another can be placed.";
			return false;
		}

		var supplier = rule.SupplierId.ToString(CultureInfo.InvariantCulture);
		PurchaseActionStep Order(MoneyAmount limit) => rule.Weight is { } weight
			? new PurchaseActionStep(quantity, weight.Descriptor, supplier, shop.Currency, limit)
			: new PurchaseActionStep((int)quantity, EmploymentItemSelector.ForPrototype(rule.PrototypeId),
				supplier, shop.Currency, limit);

		var order = Order(new MoneyAmount(shop.Currency, rule.Maximum));
		if (!EmploymentFinanceService.TryPreviewPurchaseTarget(concrete, order, out var quote, out reason, line))
		{
			return false;
		}

		if (quote.Price <= 0M || !quote.Locations.Any())
		{
			reason = "The supplier needs a trading location and a positive price for this order.";
			return false;
		}

		// A public carrier margin must fit the configured ceiling and be authorised up front.
		var ceiling = quote.Price;
		if (publicFirst && goal.Policy.RiskLimits.PublicSupplyFee is { } fee)
		{
			var budget = goal.Policy.BudgetLimits.FirstOrDefault(x => x.Currency.Id == shop.Currency.Id);
			var limit = Math.Min(rule.Maximum, budget?.Amount ?? rule.Maximum);
			var proposed = quote.Price + Math.Min(limit - quote.Price, fee);
			if (proposed > quote.Price && EmploymentFinanceService.CanFundSupply(shop, Guid.Empty, proposed))
				ceiling = proposed;
		}

		var cost = new MoneyAmount(shop.Currency, ceiling);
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
			Order(cost),
			transfer
		]);
		var amount = rule.DescribeAmount(shop, quantity);
		reason = $"Prepared a purchase of {amount}{(rule.Weight is null ? " units" : "")} of {line.Name} from {quote.Shop.Name}.";
		return true;
	}
}
