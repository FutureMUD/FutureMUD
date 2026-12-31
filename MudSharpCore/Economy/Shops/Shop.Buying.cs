using System.Text;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Framework;
using MudSharp.GameItems;

#nullable enable

namespace MudSharp.Economy.Shops;

public abstract partial class Shop
{
	/// <summary>Null means there is no purchase limit. The player hands over a whole stack.</summary>
	internal static long? RemainingPurchaseCapacity(IShop buyer, IMerchandise line)
	{
		long? limit = line.MaximumStockLevelsToBuy > 0 ? line.MaximumStockLevelsToBuy : null;
		long incoming = 0;
		// A new task must go through the live employment state. Do not create an empty board for a price enquiry.
		var mayHaveOrders = buyer is not Shop { HasUnloadedEmployment: true, HadUnfinishedTasksAtStartup: false };
		IEnumerable<IGameItem> goods = buyer.StockedItems(line);
		if (buyer is IPermanentShop { StockroomRoom: not null } shop &&
		    line is { MerchandiseType: MerchandiseType.Item, WillSell: false })
		{
			// A supplier and a walk-in seller must not fill the same space twice.
			// An unpaid order must still match its shortfall when the worker arrives.
			if (mayHaveOrders)
			{
				foreach (var order in ShopIngredientStock.Orders(shop, line))
				{
					incoming += order.Quantity;
					if (!order.Paid)
					{
						limit = Math.Min(limit ?? long.MaxValue, order.Target);
					}
				}
			}

			goods = goods.Concat(ShopIngredientStock.InStore(shop, line));
		}
		else if (mayHaveOrders && limit.HasValue && buyer is IPermanentShop workshop &&
		         line is { MerchandiseType: MerchandiseType.Item, WillSell: true })
		{
			incoming = EmploymentCraftService.IncomingRetailUnits(workshop, line) + PerishableStock.IncomingPurchases(workshop, line);
			if (PublicSupply.IsClaimedFor(workshop, line)) incoming++;
		}

		return limit is { } maximum
			? Math.Max(0L, maximum - incoming - goods.Where(x => PerishableStock.Usable(line, x)).DistinctBy(x => x.Id).Sum(x => (long)x.Quantity))
			: null;
	}

	public void ShowBuyingList(ICharacter actor, string keyword)
	{
		if (!IsTrading || this is ITransientShop { CurrentStall.IsTrading: false })
		{
			actor.OutputHandler.Send("This shop is not currently trading.");
			return;
		}

		var offers = new List<string[]>();
		var requirements = new List<string>();
		var qualitySensitive = false;
		foreach (var line in Merchandises.Where(x => x.WillBuy).OrderBy(x => x.Name))
		{
			if (!string.IsNullOrWhiteSpace(keyword) &&
			    !line.Name.Contains(keyword, StringComparison.InvariantCultureIgnoreCase) &&
			    !line.ListDescription.Contains(keyword, StringComparison.InvariantCultureIgnoreCase))
			{
				continue;
			}

			if (CanShopProg?.ExecuteBool(actor, line.Item.Id, line.Item.Tags.Select(x => x.Name)) == false)
			{
				continue;
			}

			var price = line.MerchandiseType == MerchandiseType.Commodity
				? PriceAndTaxForMerchandiseWeight(actor, line, PricingWeightFor(line), ShopDealApplicability.Buy).TotalPrice
				: GetPriceCalculation(actor, line, 1, ShopDealApplicability.Buy).TotalPrice;
			var remaining = RemainingPurchaseCapacity(this, line);
			if (Gameworld.GetStaticBool("AppraisalEnabled") && Appraisal.AppraisalRules.For(Gameworld).Purchasing(Id, line.Id) is not null)
				qualitySensitive = true;
			if (line.FreshnessPolicy?.Receipt is { } rule)
				requirements.Add($"{line.Name.ColourName()} requires {PerishableStock.Describe(rule, actor)}.");
			offers.Add([
				line.Name,
				line.ListDescription.ColourObject(),
				price > 0M ? DescribeMerchandisePrice(line, price, actor) : "No offer".ColourError(),
				line.MinimumConditionToBuy.ToString("P0", actor),
				remaining switch
				{
					null => "Unlimited",
					0 => "Full".ColourError(),
					_ => remaining.Value.ToString("N0", actor)
				}
			]);
		}

		if (offers.Count == 0)
		{
			actor.OutputHandler.Send("This shop has no matching purchase offers.");
			return;
		}

		var result = new StringBuilder();
		result.AppendLine($"What {Name.TitleCase().ColourName()} buys");
		result.AppendLine(StringUtilities.GetTextTable(offers, ["Profile", "Item", "Unit offer", "Min condition", "Wanted"],
			actor.LineFormatLength, truncatableColumnIndex: 1, colour: Telnet.Yellow, unicodeTable: actor.Account.UseUnicode));
		foreach (var requirement in requirements) result.AppendLine(requirement);
		result.AppendLine($"Hold the goods and use {"sell <item> [<profile>]".ColourCommand()}. The shop buys whole stacks.");
		if (qualitySensitive)
			result.AppendLine("Some offers depend on workmanship. Use " + "sell <item> disclosed [<profile>]".ColourCommand() + " to declare an imitation.");
		result.Append("The offer for one unit can change with quantity and current deals. Payment depends on available funds.");
		actor.OutputHandler.Send(result.ToString(), false);
	}
}
