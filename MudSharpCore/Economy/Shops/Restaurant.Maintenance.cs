#nullable enable

using System.Data;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using Db = MudSharp.Models;

namespace MudSharp.Economy.Shops;

public sealed partial class Restaurant
{
	private const int BillsPerPass = 25;
	private const int LinesPerPass = 100;
	private const int DetailsPerPass = 500;

	// Table sessions and individual takeaway orders have independent ID sequences. Process all
	// roots with the same ID together, so a persisted cursor can never skip a tie.
	internal static MaintenanceResult PruneHistory(IFuturemud world, long cursor, DateTime cutoff, bool apply)
	{
		using var scope = FMDB.BeginIndependentScope(requireWrites: apply);
		using var handle = new FMDB();
		var db = FMDB.Context;
		var closed = db.RestaurantTableSessions.AsNoTracking()
			.Where(x => x.Id > cursor && x.Status == (int)RestaurantTableSessionStatus.Closed &&
			            x.ClosedAtUtc < cutoff && x.LastUpdatedAtUtc < cutoff);
		var takeaway = db.RestaurantOrders.AsNoTracking()
			.Where(x => x.Id > cursor && x.RestaurantTableSessionId == null &&
			            x.OrderType == (int)RestaurantOrderType.Takeaway && x.LastUpdatedAtUtc < cutoff &&
			            (x.Status == (int)RestaurantOrderStatus.Served || x.Status == (int)RestaurantOrderStatus.Cancelled ||
			             x.Status == (int)RestaurantOrderStatus.Refunded));
		var tablePage = closed.OrderBy(x => x.Id).Select(x => x.Id).Take(BillsPerPass + 1).ToArray();
		var takeawayPage = takeaway.OrderBy(x => x.Id).Select(x => x.Id).Take(BillsPerPass + 1).ToArray();
		var keys = tablePage.Concat(takeawayPage).Distinct().Order().Take(BillsPerPass).ToArray();
		if (keys.Length == 0) return new("No more old closed tables or terminal takeaway orders. End of scan.");

		using var transaction = apply ? db.Database.BeginTransaction(IsolationLevel.Serializable) : null;
		var tables = closed.Where(x => keys.Contains(x.Id) && x.Orders.Count <= LinesPerPass &&
				x.Participants.Count <= LinesPerPass)
			.Include(x => x.Participants).AsSplitQuery().ToArray();
		var tableIds = tables.Select(x => x.Id).ToArray();
		var soloIds = takeawayPage.Intersect(keys).ToArray();
		// Count before materialising receipts and produced-item details. Never split a group bill.
		var sizes = db.RestaurantOrders.Where(x =>
				x.RestaurantTableSessionId.HasValue && tableIds.Contains(x.RestaurantTableSessionId.Value) ||
				!x.RestaurantTableSessionId.HasValue && soloIds.Contains(x.Id))
			.Select(x => new { x.Id, Session = x.RestaurantTableSessionId, Details = x.Payments.Count + x.ProducedItems.Count })
			.ToArray().ToLookup(x => x.Session ?? x.Id);
		var selected = new HashSet<long>();
		var lines = new List<long>();
		var details = 0;
		var last = 0L;
		var held = tablePage.Intersect(keys).Except(tableIds).Count();
		foreach (var key in keys)
		{
			var group = sizes[key];
			var count = group.Count();
			var children = group.Sum(x => (long)x.Details);
			if (count > LinesPerPass || children > DetailsPerPass)
			{
				held++;
				last = key;
				continue;
			}
			if (lines.Count + count > LinesPerPass || details + children > DetailsPerPass) break;
			selected.Add(key);
			lines.AddRange(group.Select(x => x.Id));
			details += (int)children;
			last = key;
		}

		var next = tablePage.Any(id => id > last) || takeawayPage.Any(id => id > last) ? last : 0;
		var orders = db.RestaurantOrders.AsNoTracking().Where(x => lines.Contains(x.Id))
			.Include(x => x.Payments).Include(x => x.ProducedItems).AsSplitQuery().ToArray();
		var sessions = tables.Where(x => selected.Contains(x.Id)).ToArray();
		var bySession = orders.ToLookup(x => x.RestaurantTableSessionId);
		var shops = orders.Select(x => x.RestaurantShopId).Concat(sessions.Select(x => x.RestaurantShopId))
			.Distinct().Select(id => world.Shops.Get(id)).OfType<Restaurant>().ToDictionary(x => x.Id);
		var watched = sessions.Length == 0 ? [] : world.Characters
			.SelectMany(x => x.EffectsOfType<RestaurantTableParticipantEffect>())
			.Select(x => x.SessionId).ToHashSet();
		var blockedItems = OutstandingItems(db, world, orders);
		var expiredOrders = new List<Db.RestaurantOrder>();
		var expiredTables = new List<Db.RestaurantTableSession>();
		foreach (var table in sessions)
		{
			var bill = bySession[table.Id].ToArray();
			if (!shops.TryGetValue(table.RestaurantShopId, out var shop) || watched.Contains(table.Id) ||
			    shop._pendingJoinRequests.Values.Any(x => !x.Resolved && x.SessionId == table.Id) ||
			    shop._tableSessions.GetValueOrDefault(table.Id) is not RestaurantTableSession live ||
			    !SettledTable(table, live, cutoff) ||
			    !live.Orders.Select(x => x.Id).Order().SequenceEqual(bill.Select(x => x.Id).Order()) ||
			    bill.Any(x => x.RestaurantShopId != shop.Id || !Ready(x, RestaurantOrderType.DineIn)))
			{
				held++;
				continue;
			}
			expiredOrders.AddRange(bill);
			expiredTables.Add(table);
		}
		foreach (var order in bySession[null])
		{
			if (Ready(order, RestaurantOrderType.Takeaway)) expiredOrders.Add(order);
			else held++;
		}

		bool Ready(Db.RestaurantOrder row, RestaurantOrderType type) =>
			row.OrderType == (int)type && shops.TryGetValue(row.RestaurantShopId, out var owner) &&
			!owner._npcCraftJobs.Values.Any(x => x.OrderId == row.Id) &&
			owner._orders.GetValueOrDefault(row.Id) is RestaurantOrder live && live.Restaurant == owner &&
			!row.ProducedItems.Any(x => blockedItems.Contains(x.Id)) &&
			SettledOrder(row, cutoff) && MatchesCurrentOrder(row, live);

		if (apply && (expiredOrders.Count != 0 || expiredTables.Count != 0))
		{
			ServerMaintenanceJobs.PreserveAttribution(db, expiredOrders.SelectMany(AttributedCharacters)
				.Concat(expiredTables.SelectMany(x => x.Participants).Select(x => x.CharacterId)));
			var orderIds = expiredOrders.Select(x => x.Id).ToHashSet();
			var sessionIds = expiredTables.Select(x => x.Id).ToHashSet();
			// Delete the complete bill first. Deleting the session first would set the order FK to null.
			if (orderIds.Count > 0 && db.RestaurantOrders.Where(x => orderIds.Contains(x.Id)).ExecuteDelete() != orderIds.Count ||
			    sessionIds.Count > 0 && db.RestaurantTableSessions.Where(x => sessionIds.Contains(x.Id) && !x.Orders.Any())
				    .ExecuteDelete() != sessionIds.Count)
				throw new InvalidOperationException("A restaurant bill changed during maintenance.");
			transaction!.Commit();
			foreach (var order in expiredOrders) shops[order.RestaurantShopId]._orders.Remove(order.Id);
			foreach (var session in expiredTables) shops[session.RestaurantShopId]._tableSessions.Remove(session.Id);
		}

		var refunds = expiredOrders.Count(x => x.Status == (int)RestaurantOrderStatus.Served && x.AmountPaid > 0);
		var payments = expiredOrders.Sum(x => x.Payments.Count);
		return new($"Before {cutoff:u}, {expiredOrders.Count:N0} {"order".Pluralise(expiredOrders.Count != 1)}, " +
			$"{payments:N0} {"payment".Pluralise(payments != 1)} and {expiredTables.Count:N0} {"table".Pluralise(expiredTables.Count != 1)} " +
			$"{(apply ? "removed" : "eligible")}. {held:N0} {"bill".Pluralise(held != 1)} held. " +
			$"Refunds {(apply ? "ended" : "would end")} for {refunds:N0} paid {"order".Pluralise(refunds != 1)}." +
			(next > 0 ? " More bills remain." : " End of scan."), next);
	}

	private static IEnumerable<long> AttributedCharacters(Db.RestaurantOrder row)
	{
		yield return row.OrdererCharacterId;
		yield return row.RecipientCharacterId;
		yield return row.PreparedByEmployeeId ?? 0;
		yield return row.ServedByEmployeeId ?? 0;
		foreach (var receipt in row.Payments) yield return receipt.PayerCharacterId;
	}

	private static bool SettledTable(Db.RestaurantTableSession row, RestaurantTableSession live, DateTime cutoff) =>
		!live.Changed && !live.AbandonmentReported && !row.AbandonmentReported &&
		live.Restaurant.Id == row.RestaurantShopId && live.TableGameItemId == row.TableGameItemId &&
		live.Status == RestaurantTableSessionStatus.Closed && live.ClosedAtUtc < cutoff && live.LastUpdatedAtUtc < cutoff &&
		row.CreatedAtUtc != default && row.ClosedAtUtc >= row.CreatedAtUtc && row.LastUpdatedAtUtc >= row.ClosedAtUtc &&
		MatchesTime(row.ClosedAtUtc, live.ClosedAtUtc) && MatchesTime(row.LastUpdatedAtUtc, live.LastUpdatedAtUtc) &&
		row.Participants.All(x => x.JoinedAtUtc >= row.CreatedAtUtc && x.JoinedAtUtc < cutoff &&
			!(x.LeftAtUtc < x.JoinedAtUtc || x.LeftAtUtc >= cutoff)) &&
		!live.Participants.Any(x => x.Changed || x.JoinedAtUtc >= cutoff || x.LeftAtUtc >= cutoff) &&
		live.Participants.Select(x => (x.Id, x.CharacterId, x.Accepted)).Order()
			.SequenceEqual(row.Participants.Select(x => (x.Id, x.CharacterId, x.Accepted)).Order());

	internal static bool SettledOrder(Db.RestaurantOrder order, DateTime cutoff)
	{
		if (order.CreatedAtUtc == default || order.LastUpdatedAtUtc < order.CreatedAtUtc ||
		    order.LastUpdatedAtUtc >= cutoff || order.ServedAtUtc >= cutoff || order.ReadyAtUtc >= cutoff ||
		    order.Price < 0 || order.AmountPaid < 0 || order.Quantity <= 0 ||
		    order.Payments.Any(x => x.Amount <= 0 || x.PaidAtUtc < order.CreatedAtUtc || x.PaidAtUtc >= cutoff) ||
		    order.ProducedItems.Any(x => !x.Delivered || x.CreatedAtUtc < order.CreatedAtUtc ||
		        x.DeliveredAtUtc is null || x.DeliveredAtUtc < x.CreatedAtUtc ||
		        x.DeliveredAtUtc >= cutoff || !Enum.IsDefined((RestaurantOrderItemRole)x.Role))) return false;

		var gross = order.Payments.Where(x => !x.IsRefund).Sum(x => x.Amount);
		var refunds = order.Payments.Where(x => x.IsRefund).Sum(x => x.Amount);
		if (gross - refunds != order.AmountPaid || gross > order.Price) return false;
		return (RestaurantOrderStatus)order.Status switch
		{
			RestaurantOrderStatus.Served => order.RevenueRecognised && order.ServedAtUtc >= order.CreatedAtUtc &&
			                                gross == order.Price && (order.AmountPaid > 0 || order.Price == 0),
			RestaurantOrderStatus.Refunded => gross == order.Price && order.AmountPaid == 0 && refunds > 0,
			RestaurantOrderStatus.Cancelled => order.AmountPaid == 0 && !order.RevenueRecognised,
			_ => false
		};
	}

	// MySQL DATETIME(6) does not store the final 100ns tick.
	private static bool MatchesTime(DateTime? saved, DateTime? live) =>
		saved is { } a && live is { } b ? Math.Abs((a - b).Ticks) < 10 : saved == live;

	private static bool MatchesCurrentOrder(Db.RestaurantOrder row, RestaurantOrder live) =>
		!live.Changed && live.TableSession?.Id == row.RestaurantTableSessionId && live.MenuItem.Id == row.RestaurantMenuItemId &&
		live.OrdererCharacterId == row.OrdererCharacterId && live.RecipientCharacterId == row.RecipientCharacterId &&
		live.PreparedByEmployeeId == row.PreparedByEmployeeId && live.ServedByEmployeeId == row.ServedByEmployeeId &&
		live.Quantity == row.Quantity && live.PretaxPrice == row.PretaxPrice && live.Tax == row.Tax &&
		live.Price == row.Price && live.AmountPaid == row.AmountPaid && live.RevenueRecognised == row.RevenueRecognised &&
		live.OutstandingBalance == 0 && (int)live.Status == row.Status && (int)live.OrderType == row.OrderType &&
		MatchesTime(row.LastUpdatedAtUtc, live.LastUpdatedAtUtc) && MatchesTime(row.CreatedAtUtc, live.CreatedAtUtc) &&
		MatchesTime(row.ServedAtUtc, live.ServedAtUtc) && MatchesTime(row.ReadyAtUtc, live.ReadyAtUtc) &&
		!live.Payments.Any(x => x.Changed) && !live.ProducedItems.Any(x => x.Changed) &&
		live.Payments.Select(x => (x.Id, x.PayerCharacterId, x.IsRefund, x.Amount)).Order()
			.SequenceEqual(row.Payments.Select(x => (x.Id, x.PayerCharacterId, x.IsRefund, x.Amount)).Order()) &&
		live.ProducedItems.Select(x => (x.Id, x.GameItemId, (int)x.Role, x.Delivered)).Order()
			.SequenceEqual(row.ProducedItems.Select(x => (x.Id, x.GameItemId, x.Role, x.Delivered)).Order());

	private static HashSet<long> OutstandingItems(FuturemudDatabaseContext db, IFuturemud world, Db.RestaurantOrder[] orders)
	{
		var records = orders.SelectMany(order => order.ProducedItems.Select(item => (order.RestaurantShopId, Item: item)))
			.Where(x => x.Item.GameItemId.HasValue).ToArray();
		if (records.Length == 0) return [];
		var ids = records.Select(x => x.Item.GameItemId!.Value).Distinct().ToArray();
		var items = db.GameItems.Where(x => ids.Contains(x.Id))
			.Select(x => new { x.Id, x.ContainerId, x.NativeDeletionStage, Placed = x.ContainerId != null ||
				x.BodiesGameItems.Any() || x.RoomsGameItems.Any() }).ToDictionary(x => x.Id);
		var containers = items.Values.Where(x => x.ContainerId.HasValue).Select(x => x.ContainerId!.Value).Distinct().ToArray();
		var stores = db.RestaurantStorageContainers.Where(x => containers.Contains(x.GameItemId) &&
				(x.Roles & (int)RestaurantStorageRole.Servingware) != 0)
			.Select(x => new { x.RestaurantShopId, x.GameItemId }).AsEnumerable()
			.Select(x => (x.RestaurantShopId, x.GameItemId)).ToHashSet();
		var held = new HashSet<long>();
		foreach (var (shop, record) in records)
		{
			var id = record.GameItemId!.Value;
			var live = world.Items.Get(id);
			if (!items.TryGetValue(id, out var item))
			{
				if (live is not null) held.Add(record.Id);
				continue;
			}

			// Products and takeaway packaging pass to the customer at delivery. Reusable serviceware
			// still drives clearing and return until it is back inside this restaurant's own store.
			if (!item.Placed || item.NativeDeletionStage is not null ||
			    record.Role == (int)RestaurantOrderItemRole.ServingContainer &&
			    (item.ContainerId is not { } container || !stores.Contains((shop, container)) ||
			     live is not null && live.ContainedIn?.Id != container))
				held.Add(record.Id);
		}
		return held;
	}
}
