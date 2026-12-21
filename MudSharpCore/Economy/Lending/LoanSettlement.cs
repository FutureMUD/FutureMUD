#nullable enable
using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.Server;

namespace MudSharp.Economy.Lending;

internal static partial class LoanService
{
	// Settlements and the save queue both run synchronously on the game thread.
	private sealed class Settlement
	{
		internal Stack<Action> Undo { get; } = new();
		internal List<Action> Publications { get; } = new();
		internal List<Action> Committed { get; } = new();
		internal (long ContractId, string OperationKey)? Receipt { get; set; }
		internal string? ProceedsReceipt { get; set; }
	}

	[ThreadStatic] private static Settlement? _settlement;
	internal static bool GuardingSettlement => _settlement != null;
	internal static void OnRollback(Action action) => _settlement?.Undo.Push(action);
	// Publish durable entities before banking notifications, item cleanup or other observers can run game code.
	internal static void PublishOnCommit(Action action)
	{
		if (_settlement == null) action();
		else _settlement.Publications.Add(action);
	}

	internal static void AfterCommit(Action action)
	{
		if (_settlement == null) action();
		else _settlement.Committed.Add(action);
	}

	private static string GuardedSettlement(IFuturemud world, Func<string> action)
	{
		try { return GuardedTransaction(world, action); }
		catch (Exception failure) when (IsDatabaseFailure(failure))
		{
			return "The settlement could not be completed. Your payment was not taken. You can try again.";
		}
	}

	internal static T GuardedTransaction<T>(IFuturemud world, Func<T> action, Func<T, bool>? readReceipt = null)
	{
		if (GuardingSettlement)
			throw new InvalidOperationException("Finish the current settlement before starting a new one.");

		using var caller = new FMDB();
		var relational = FMDB.Context.Database.IsRelational();
		if (relational && FMDB.Context.Database.CurrentTransaction != null)
			throw new InvalidOperationException("Finish the current transaction before attempting this settlement.");

		world.SaveManager.Flush();
		var settlement = new Settlement();
		var commitSent = false;
		T result = default!;
		_settlement = settlement;
		try
		{
			using var independent = relational ? FMDB.BeginIndependentScope(requireWrites: true) : null;
			using var database = new FMDB();
			var db = FMDB.Context;
			using var transaction = relational ? db.Database.BeginTransaction(IsolationLevel.Serializable) : null;
			try
			{
				result = action();
				world.SaveManager.Flush();
				db.SaveChanges();
				commitSent = transaction != null;
				transaction?.Commit();
			}
			catch
			{
				// Native saves can call SaveChanges several times. Never reuse their tracked loan,
				// title or account rows after the database has discarded the transaction.
				db.ChangeTracker.Clear();
				throw;
			}
		}
		catch (Exception failure)
		{
			_settlement = null;
			var committed = commitSent && (readReceipt is null
				? SettlementCommitted(settlement)
				: VerifyCommit(() => readReceipt(result), () => System.Threading.Thread.Sleep(TimeSpan.FromSeconds(2))));
			if (!committed)
			{
				foreach (var undo in settlement.Undo) undo();
				ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(failure, "Economic settlement rolled back", false));
				throw;
			}
		}
		finally { _settlement = null; }

		// Observers and removal of empty piles can run game code. The financial transaction
		// is already durable, even if a notification or cosmetic cleanup fails.
		foreach (var publish in settlement.Publications.Concat(settlement.Committed))
		{
			try { publish(); }
			catch (Exception error)
			{
				ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(error, "Committed settlement notification", false));
			}
		}
		return result;
	}

	internal static bool IsDatabaseFailure(Exception failure)
	{
		for (Exception? cause = failure; cause != null; cause = cause.InnerException)
			if (cause is DbException or DbUpdateException or TimeoutException or System.IO.IOException or System.Net.Sockets.SocketException) return true;
		return false;
	}

	private static bool SettlementCommitted(Settlement settlement)
	{
		if (settlement.Receipt is { } receipt) return ReceiptCommitted(receipt);
		if (settlement.ProceedsReceipt is not { } reason) return false;
		return VerifyCommit(() =>
		{
			using var scope = FMDB.BeginIndependentScope(requireWrites: true);
			using var handle = new FMDB();
			var db = FMDB.Context;
			using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
			return db.Database.SqlQuery<long>($"SELECT Id FROM VirtualCashLedgerEntries WHERE Reason = {reason} FOR UPDATE").ToList().Count != 0;
		}, () => System.Threading.Thread.Sleep(TimeSpan.FromSeconds(2)));
	}

	private static bool ReceiptCommitted((long ContractId, string OperationKey) receipt)
	{
		// A lost COMMIT reply can mean either outcome. A locking read on the unique
		// posting waits for the writer to finish even if its original connection was lost.
		// While the authoritative database is unreachable the game thread must not
		// run a save or let either party spend an indeterminate balance.
		return VerifyCommit(() =>
		{
			using var independent = FMDB.BeginIndependentScope(requireWrites: true);
			using var handle = new FMDB();
			var db = FMDB.Context;
			using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
			return db.Database.SqlQuery<long>($"""
				SELECT Id FROM LendingPostings
				WHERE ContractId = {receipt.ContractId} AND OperationKey = {receipt.OperationKey}
				FOR UPDATE
				""").ToList().Count != 0;
		}, () => System.Threading.Thread.Sleep(TimeSpan.FromSeconds(2)));
	}

	internal static bool VerifyCommit(Func<bool> readReceipt, Action waitForDatabase)
	{
		var logged = false;
		while (true)
		{
			try { return readReceipt(); }
			catch (Exception error) when (IsDatabaseFailure(error))
			{
				if (!logged)
					ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(error, "Waiting to verify database commit", false));
				logged = true;
				waitForDatabase();
			}
		}
	}

	internal static void AdjustReserves(IBank bank, ICurrency currency, decimal amount)
	{
		var previous = bank.CurrencyReserves[currency];
		if (GuardingSettlement) OnRollback(() => bank.CurrencyReserves[currency] = previous);
		bank.CurrencyReserves[currency] = previous + amount;
		bank.Changed = true;
	}

	private static void TakeSettlementCoins(ICurrency currency, List<ICurrencyPile> piles, decimal amount)
	{
		var selection = currency.FindCurrency(piles, amount);
		var value = selection.Sum(x => x.Value.Sum(c => c.Key.Value * c.Value));
		var change = currency.FindCoinsForAmount(value - amount, out var exact);
		if (value < amount || value > amount && !exact || selection.Keys.Any(x => SpellOwnedItemValuePolicy.ContainsTemporaryValue(x.Parent)))
			throw new InvalidOperationException("The shop cannot tender the advance and its change.");
		var first = selection.Keys.First();
		foreach (var (source, debit) in selection)
		{
			var pile = (CurrencyGameItemComponent)source;
			var before = pile.Coins.ToDictionary(x => x.Item1, x => x.Item2);
			var after = new Dictionary<ICoin, int>(before);
			foreach (var (coin, count) in debit) { after[coin] -= count; if (after[coin] == 0) after.Remove(coin); }
			if (source == first) foreach (var (coin, count) in change) after[coin] = after.GetValueOrDefault(coin) + count;
			OnRollback(() => pile.ReplacePreparedCoins(before));
			pile.ReplacePreparedCoins(after);
			pile.MarkPreparedCoinsChanged();
			AfterCommit(() => { if (!pile.Coins.Any()) pile.Parent.Delete(); else pile.NotifyCurrencyTransferDebit(); });
		}
	}

	private static void PrepareItemCollection(ICharacter actor, GameItem item)
	{
		var point = RouteSpatialService.Instance.GetEffectiveLocation(actor);
		var room = (Room)point.Room;
		OnRollback(() => room.SetPreparedCurrencyRoomMembership(item, false));
		item.SetLendingPosition(point);
		room.SetPreparedCurrencyRoomMembership(item, true);
		room.ContentsChanged = true;
		AfterCommit(() =>
		{
			if (actor.Location == room && actor.Body.CanGet(item, 0)) actor.Body.GetWithoutMerge(item);
			else actor.OutputHandler.Send("Your pledged item is beside you at the counter.");
		});
	}

	private static void TakeSettlementCash(ICharacter actor, ICurrency currency, decimal amount)
	{
		var available = actor.Body.ExternalItems.RecursiveGetItems<ICurrencyPile>(true).ToList();
		var selection = currency.FindCurrency(available, amount);
		var tender = selection.Sum(x => x.Value.Sum(coin => coin.Key.Value * coin.Value));
		var change = currency.FindCoinsForAmount(tender - amount, out var exact);
		if (selection.Count == 0 || tender < amount || tender > amount && !exact)
			throw new InvalidOperationException("The borrower can no longer tender the quoted payment.");

		ApplyCashTender(actor, currency, available, selection, change);
	}

	internal static void ApplyCashTender(ICharacter actor, ICurrency currency, List<ICurrencyPile> available,
		Dictionary<ICurrencyPile, Dictionary<ICoin, int>> selection, Dictionary<ICoin, int> change)
	{
		// A borrowed purse may fund a payment, but the change belongs to the payer.
		var returnPile = change.Count == 0 ? null : selection.Keys.Concat(available).FirstOrDefault(x =>
			x.Currency == currency && x.Parent.IsOwnedBy(actor) && !SpellOwnedItemValuePolicy.ContainsTemporaryValue(x.Parent));
		if (returnPile != null) selection.TryAdd(returnPile, new Dictionary<ICoin, int>());
		ApplyCoinDebits(selection, change, returnPile);
		if (change.Count > 0 && returnPile == null) PrepareBorrowerChange(actor, currency, change);
	}

	// A register transfer keeps change in one of the debited piles. A personal
	// payment may instead need to return change to a different purse.
	internal static void ApplyCoinDebits(Dictionary<ICurrencyPile, Dictionary<ICoin, int>> selection,
		Dictionary<ICoin, int> change, ICurrencyPile? returnPile)
	{
		foreach (var (source, debit) in selection)
		{
			var pile = (CurrencyGameItemComponent)source;
			ForeignCustodyTransferContext.EnsureItem(pile.Parent, destructive: true);
			var before = pile.Coins.ToDictionary(x => x.Item1, x => x.Item2);
			var after = new Dictionary<ICoin, int>(before);
			foreach (var (coin, count) in debit)
			{
				after[coin] -= count;
				if (after[coin] == 0) after.Remove(coin);
			}
			if (source == returnPile)
				foreach (var (coin, count) in change)
					after[coin] = checked(after.GetValueOrDefault(coin) + count);

			OnRollback(() => pile.ReplacePreparedCoins(before));
			pile.ReplacePreparedCoins(after);
			pile.MarkPreparedCoinsChanged();
			AfterCommit(() =>
			{
				if (!pile.Coins.Any() && pile.Parent is GameItem item)
					item.DeleteCommittedEmptyCurrency(() => !pile.Coins.Any(), () => { });
				else pile.NotifyCurrencyTransferDebit();
			});
		}
	}

	private static void PrepareBorrowerChange(ICharacter actor, ICurrency currency, Dictionary<ICoin, int> change) =>
		PrepareCashPayment(actor, currency, change, "Your change is on the ground at the counter.");

	internal static IGameItem PrepareCashPayment(ICharacter actor, ICurrency currency, Dictionary<ICoin, int> change,
		string groundMessage)
	{
		// Give a new pile a durable place in the world before handing it over. A crash
		// between commit and pickup then leaves the owned pile at the point of payment.
		var point = RouteSpatialService.Instance.GetEffectiveLocation(actor);
		var room = (Room)point.Room;
		var pile = (GameItem)CurrencyGameItemComponentProto.CreateNewCurrencyPile(currency, change, temporary: true);
		pile.SetCurrencyPreviewOwner(actor);
		pile.SetPreparedCurrencyCustody(null, null, point);
		OnRollback(() =>
		{
			room.SetPreparedCurrencyRoomMembership(pile, false);
			actor.Gameworld.SaveManager.Abort(pile);
			foreach (var component in pile.Components) actor.Gameworld.SaveManager.Abort(component);
		});
		pile.ActivateCurrencySplit();
		room.SetPreparedCurrencyRoomMembership(pile, true);
		room.ContentsChanged = true;
		AfterCommit(() =>
		{
			actor.Gameworld.Add(pile);
			RouteSpatialService.Instance.TrackPerceivable(pile);
			pile.FinishCurrencySplitLoading(() => !pile.Deleted && !pile.Destroyed);
			if (pile.Deleted || pile.Destroyed || pile.DirectLocation != room) return;
			if (actor.Location == room && actor.Body.CanGet(pile, 0) && actor.Body.GetWithoutMerge(pile) != null) return;
			room.FinishPreparedCurrencyInsertion(pile, point);
			actor.OutputHandler.Send(groundMessage);
		});
		return pile;
	}
}
