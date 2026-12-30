using System.Globalization;
using MudSharp.Economy.Employment;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.GameItems;

#nullable enable

namespace MudSharp.Economy.Shops;

/// <summary>
/// Physical materials in a permanent shop's stockroom. A supplier order and a counter
/// purchase both add real stock. Loose workshop materials can satisfy the same need.
/// </summary>
internal static class ShopIngredientStock
{
	internal const string InputPrefix = "inputs:";

	internal static string InputKey(IPermanentShop shop, IMerchandise line) =>
		FormattableString.Invariant($"inputs:v1:{line.Id}:{line.Item.Id}:{shop.StockroomRoom.Id}");

	internal static bool TryResolve(IEmploymentHost host, string key, out IMerchandise line)
	{
		line = null!;
		if (host is not IPermanentShop shop ||
		    key.Split(':') is not ["inputs", "v1", var merchandise, var prototype, var room] ||
		    !long.TryParse(merchandise, NumberStyles.None, CultureInfo.InvariantCulture, out var id) || id <= 0 ||
		    !long.TryParse(prototype, NumberStyles.None, CultureInfo.InvariantCulture, out var proto) || proto <= 0 ||
		    !long.TryParse(room, NumberStyles.None, CultureInfo.InvariantCulture, out var store) || store <= 0 ||
		    shop.StockroomRoom?.Id != store ||
		    shop.Merchandises.FirstOrDefault(x => x.Id == id) is not
			    { WillSell: false, MerchandiseType: MerchandiseType.Item } profile || profile.Item?.Id != proto)
		{
			return false;
		}

		line = profile;
		return true;
	}

	internal static IEnumerable<IGameItem> InStore(IPermanentShop shop, IMerchandise line)
	{
		return shop.StockroomRoom.GameItems
			.Where(x => x.Quantity > 0 && !x.Deleted && !x.Destroyed &&
			            line.IsMerchandiseFor(x, true) && CanSupply(shop, x, line))
			.DistinctBy(x => x.Id)
			.Rotate(PerishableStock.ForUse(line));
	}

	internal static bool CanSupply(IPermanentShop shop, IGameItem item, IMerchandise? line = null)
	{
		if (line is not null && !PerishableStock.Usable(line, item) ||
		    EmploymentEquipmentRegister.ContainsRegistered(item) || item.HasOwner && !item.IsOwnedBy(shop) || SpellOwnedItemValuePolicy.ContainsTemporaryValue(item))
		{
			return false;
		}

		return item.EffectsOfType<ItemOnDisplayInShop>().All(x =>
			x.Shop == shop && x.Merchandise is { WillSell: false, MerchandiseType: MerchandiseType.Item } profile &&
			(line is null || profile.Id == line.Id) && PerishableStock.Usable(profile, item));
	}

	/// <summary>
	/// Filter before grouping stacks. The same prototype can also be a customer's property
	/// or retail stock. Only an authorised crafter may use the shop's internal inventory.
	/// </summary>
	internal static IEnumerable<IGameItem> CraftCandidates(ICharacter actor)
	{
		var filter = actor.EffectsOfType<IActiveCraftEffect>()
			.FirstOrDefault(x => x.ItemInputFilter is not null)?.ItemInputFilter;
		// Before the native run starts, use only a current assignment for this worker.
		var employer = filter is not null ? null : actor.EffectsOfType<EmploymentWorkerTaskContextEffect>()
			.Where(x => x.Context.CurrentTask is
			            { Status: EmploymentTaskStatus.Assigned or EmploymentTaskStatus.InProgress } task &&
			            task.AssignedEmployee?.Id == actor.Id && x.Matches(x.Context.Employer, task) &&
			            task.ActionPlan.Steps.ElementAtOrDefault(x.Context.CurrentStepIndex) is CraftTriggerActionStep)
			.Select(x => x.Context.Employer)
			.OfType<IPermanentShop>()
			.FirstOrDefault();
		foreach (var item in actor.DeepContextualItems.Except(actor.Body.WornItems))
		{
			if (!EmploymentEquipmentRegister.ContainsRegistered(item) && (filter?.Invoke(item) ?? CanCraftWith(actor, employer, item)))
			{
				yield return item;
			}
		}
	}

	internal static bool CanCraftWith(ICharacter actor, IPermanentShop? employer, IGameItem item)
	{
		HashSet<IGameItem>? containers = null;
		for (var current = item; current is not null; current = current.ContainedIn)
		{
			if (current.ContainedIn is not null)
			{
				containers ??= new HashSet<IGameItem>(ReferenceEqualityComparer.Instance);
				if (!containers.Add(current)) return false;
			}

			if (current.Deleted || current.Destroyed ||
			    employer is not null && current.HasOwner && !current.IsOwnedBy(employer))
			{
				return false;
			}

			foreach (var stock in current.EffectsOfType<ItemOnDisplayInShop>())
			{
				if (current != item || stock.Shop is not IPermanentShop shop ||
				    stock.Merchandise is not { WillSell: false, MerchandiseType: MerchandiseType.Item } ||
				    !PerishableStock.Usable(stock.Merchandise, item) || employer is not null && employer != shop ||
				    shop.StockroomRoom is not { } store || actor.Location != store || item.Location != store ||
				    !item.IsOwnedBy(shop) || !shop.HasAuthority(actor, EmploymentAuthority.ManageCraftRules))
				{
					return false;
				}
			}
		}

		return true;
	}

	// The native reservation has already split the exact quantity. Retire just that piece
	// from shop custody before it leaves the room, never the rest of the source stack.
	internal static void WithdrawForCraft(IGameItem item)
	{
		var stock = item.EffectsOfType<ItemOnDisplayInShop>().FirstOrDefault();
		if (stock?.Merchandise is { WillSell: false, MerchandiseType: MerchandiseType.Item })
		{
			stock.Shop.DisposeFromStock(null, item);
		}
	}

	/// <summary>Only active native orders reserve space. Uncertain paid work stays visible until reconciled.</summary>
	internal static IEnumerable<(int Quantity, int Target, bool Paid)> Orders(IPermanentShop shop, IMerchandise line)
	{
		foreach (var task in shop.TaskBoard.ActiveTasks)
		{
			if (task.SourceGoalId is not { } id ||
			    task.Status is not (EmploymentTaskStatus.Pending or EmploymentTaskStatus.Assigned or
				    EmploymentTaskStatus.InProgress or EmploymentTaskStatus.Blocked) ||
			    task.ActionPlan.Steps is not [_, _, PurchaseActionStep { Quantity: > 0 } purchase,
				    ShopStockTransferActionStep transfer] ||
			    transfer.TargetShop.Id != shop.Id || transfer.TargetMerchandise.Id != line.Id)
			{
				continue;
			}

			var goal = shop.ManagerGoalBoard.Goals.FirstOrDefault(x => x.Id == id);
			var order = goal?.Configuration.Conditions?.OfType<ShopStockPurchaseCondition>()
				.FirstOrDefault(x => x.MerchandiseId == line.Id && x.IngredientRoomId is not null);
			if (order is not null)
			{
				yield return (purchase.Quantity.Value, order.Target,
					task.StepStates[2] == EmploymentActionStepStatus.Completed);
			}
		}
	}
}
