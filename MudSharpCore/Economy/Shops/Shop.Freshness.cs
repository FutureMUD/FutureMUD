using MudSharp.Database;
using MudSharp.Economy.Commerce;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.TimeAndDate;

#nullable enable

namespace MudSharp.Economy.Shops;

public abstract partial class Shop
{
	internal static string StockLabel(IMerchandise line, IGameItem? item, IPerceiver voyeur)
	{
		if (line.FreshnessPolicy?.Sale is null) return "";
		item ??= line.Shop.ForPurchase(line).FirstOrDefault();
		return item?.AssessFreshness(DateTime.UtcNow) is { } lot
			? $" ({lot.State.DescribeEnum().ColourName()})"
			: "";
	}

	protected int ReorderCount(IMerchandise line)
	{
		if (PerishableStock.ForUse(line) is not { } rule) return _stockedMerchandiseCounts[line];
		// Existing workers, merchant commissions and workshop goals keep their exclusive authority.
		if (PerishableStock.Incoming(this, line).Any() ||
		    Employment.ManagerGoalBoard.Goals.Any(g => g.Status is ManagerGoalStatus.Active or ManagerGoalStatus.Blocked or ManagerGoalStatus.Satisfied &&
			    g.Configuration.Conditions?.Any(c => c is ShopStockPurchaseCondition purchase && purchase.MerchandiseId == line.Id ||
			                                         ShopCraftRetry.Needs(c, line)) == true))
			return line.MinimumStockLevels;
		// Never order endless lots which already fail the shelf-life test at creation.
		var profile = line.Item?.Components.OfType<PreparedFoodGameItemComponentProto>().FirstOrDefault()?.Profile;
		if (profile is null || !rule.Accepts(FreshnessAssessment.FromAge(TimeSpan.FromSeconds(1),
			    profile.StaleAfter, profile.SpoilAfter, 1))) return line.MinimumStockLevels;
		return (int)Math.Min(int.MaxValue, PerishableStock.UnitsOnHand(this, line));
	}

	internal void ShowFreshness(ICharacter actor, bool review)
	{
		if (review) ReviewPerishables();
		var rows = new List<string[]>();
		var now = DateTime.UtcNow;
		foreach (var line in Merchandises.OrderBy(x => x.Id))
		{
			var goods = StockedItems(line).Select(item => (Item: item, State: item.AssessFreshness(now)?.State)).ToList();
			if (line.FreshnessPolicy is null && goods.All(x => x.State is null)) continue;
			string Count(FoodFreshness? state) => goods.Where(x => state is null || x.State == state)
				.Sum(x => (long)x.Item.Quantity).ToString("N0", actor);
			var usable = goods.Where(x => CanReleaseStock(x.Item) && PerishableStock.Usable(line, x.Item))
				.Sum(x => (long)x.Item.Quantity);
			var saleable = line.WillSell ? this.ForPurchase(line).Where(CanReleaseStock).Sum(x => (long)x.Quantity) : 0;
			rows.Add([line.Id.ToString("N0", actor), line.Name, Count(null), Count(FoodFreshness.Fresh),
				Count(FoodFreshness.Stale), Count(FoodFreshness.Spoiled), usable.ToString("N0", actor),
				saleable.ToString("N0", actor)]);
		}
		actor.OutputHandler.Send(rows.Count == 0 ? "There is no perishable merchandise here." :
			StringUtilities.GetTextTable(rows, ["Id", "Line", "Physical", "Fresh", "Stale", "Spoiled", "Usable", "Saleable"],
				actor.LineFormatLength, truncatableColumnIndex: 1, colour: Telnet.Green, unicodeTable: actor.Account.UseUnicode));
		foreach (var record in TransactionRecords.Where(x => x.StockItemId.HasValue)
			.OrderByDescending(x => x.Id).Take(5))
		{
			actor.OutputHandler.Send($"{record.TransactionType.DescribeEnum().ColourName()} " +
				$"#{record.Id.ToString("N0", actor)} · {record.Merchandise?.Name ?? "former merchandise"} " +
				$"×{record.StockQuantity?.ToString("N0", actor)} · item #{record.StockItemId?.ToString("N0", actor)}");
		}
	}

	internal static void ReviewPerishables(IFuturemud gameworld)
	{
		foreach (var shop in gameworld.Shops.OfType<Shop>().ToArray())
			shop.ReviewPerishables();
	}

	private void ReviewPerishables()
	{
		if (LoanService.GuardingSettlement || this is ITransientShop { CurrentStall: null }) return;
		foreach (var line in Merchandises.Where(x => x.FreshnessPolicy is not null).ToArray())
		{
			var policy = line.FreshnessPolicy;
			if (policy is null || line.MerchandiseType != MerchandiseType.Item) continue;
			if (policy.Stale != DeterioratedStockAction.Retain || policy.Spoiled != DeterioratedStockAction.Retain)
			{
				foreach (var item in StockedItems(line).OfType<GameItem>().ToArray())
				{
					var action = Disposition(line, item);
					if (action == DeterioratedStockAction.Retain) continue;
					try { WithdrawDeteriorated(line, item, action); }
					catch (Exception error) when (error is InvalidOperationException || LoanService.IsDatabaseFailure(error))
					{
						Gameworld.DebugMessage($"Unable to withdraw shop #{Id} item #{item.Id} for {action.DescribeEnum()}. {error.Message}");
					}
				}
			}

			if (line.AutoReordering && line.WillSell && IsTrading && IsReadyToDoBusiness &&
			    ReorderCount(line) < line.MinimumStockLevels)
				DoAutoRestockForMerchandise(line);
		}
	}

	internal static DeterioratedStockAction ActionFor(MerchandiseFreshnessPolicy policy, FoodFreshness? state) =>
		state switch
		{
			FoodFreshness.Stale => policy.Stale,
			FoodFreshness.Spoiled => policy.Spoiled,
			_ => DeterioratedStockAction.Retain
		};

	private DeterioratedStockAction Disposition(IMerchandise line, GameItem item)
	{
		if (line.FreshnessPolicy is not { } policy || item.GetItemType<IPreparedFood>() is null ||
		    !item.IsOwnedBy(this) || !item.HouseholdStock() || !CanReleaseStock(item) ||
		    LoanService.IsRetainedPawn(item) || CommercialBoard.InCustody(item) ||
		    item.EffectsOfType<ItemOnDisplayInShop>().ToArray() is not [var display] ||
		    display.Shop != this || display.Merchandise != line) return DeterioratedStockAction.Retain;
		return ActionFor(policy, item.AssessFreshness(DateTime.UtcNow)?.State);
	}

	private void WithdrawDeteriorated(IMerchandise line, GameItem item, DeterioratedStockAction action)
	{
		// The item and the non-cash receipt must either both change or both survive. Use the same
		// reversible plain-stock deletion as funded household shopping, without creating a sale.
		LoanService.GuardedTransaction(Gameworld, () =>
		{
			if (Disposition(line, item) != action || !StockedItems(line).Contains(item)) return 0L;
			var quantity = item.Quantity;
			var discard = action == DeterioratedStockAction.Discard;
			if (discard)
				item.StageHouseholdConsumption();
			else
			{
				var display = item.EffectsOfType<ItemOnDisplayInShop>().Single();
				LoanService.OnRollback(() => item.AddEffect(display));
				item.RemoveEffect(display, true);
			}

			var record = new TransactionRecord(discard ? ShopTransactionType.Spoilage : ShopTransactionType.Salvage,
				Currency, this, EconomicZone.ZoneForTimePurposes.DateTime(), null,
				line.EffectiveAutoReorderPrice * quantity, 0m, line) { StockItemId = item.Id, StockQuantity = quantity };
			LoanService.OnRollback(() => { _transactionRecords.Remove(record); Gameworld.SaveManager.Abort(record); });
			AddTransaction(record);
			Gameworld.SaveManager.Flush();
			LoanService.AfterCommit(() => RecalculateStockedItems(line, quantity));
			return record.Id;
		}, id =>
		{
			using (new FMDB())
				return id > 0 && FMDB.Context.ShopTransactionRecords.Any(x => x.Id == id && x.ShopId == Id);
		});
	}
}
