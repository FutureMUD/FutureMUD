#nullable enable
using System;
using System.Linq;
using MudSharp.Framework;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	// The world thread makes bank operations synchronously. Permits are scoped
	// to one exact debit and cannot be reused by a nested transaction.
	private sealed class DebitPermit(IFuturemud world, long accountId, decimal amount)
	{
		public IFuturemud World { get; } = world;
		public long AccountId { get; } = accountId;
		public decimal Amount { get; } = amount;
		public bool Used { get; set; }
	}

	[ThreadStatic] private static DebitPermit? _debitPermit;

	internal static bool IsManagedAccount(IFuturemud world, long accountId) =>
		accountId > 0 && Offices(world).Any(x => (x.Finance.Enabled || FinanceBook(world, x)?.Commissioned == true) &&
			(x.Finance.LordshipAccountId == accountId || x.Finance.CivicAccountId == accountId ||
			 x.Finance.CourtAccountId == accountId));

	internal static bool CanDebitManagedAccount(IFuturemud world, long accountId, decimal amount)
	{
		if (!IsManagedAccount(world, accountId)) return true;
		return _debitPermit is { Used: false } permit && ReferenceEquals(permit.World, world) &&
		       permit.AccountId == accountId && permit.Amount == amount && amount > 0;
	}

	internal static void DemandManagedDebit(IFuturemud world, long accountId, decimal amount)
	{
		if (!IsManagedAccount(world, accountId)) return;
		if (!CanDebitManagedAccount(world, accountId, amount))
			throw new InvalidOperationException("This public treasury requires a municipal warrant.");
		_debitPermit!.Used = true;
	}

	internal static T WithAccountDebit<T>(IFuturemud world, long accountId, decimal amount, Func<T> action)
	{
		if (amount <= 0 || _debitPermit != null || !IsManagedAccount(world, accountId))
			throw new InvalidOperationException("Invalid municipal debit permit.");
		var permit = new DebitPermit(world, accountId, amount);
		_debitPermit = permit;
		try
		{
			var result = action();
			if (!permit.Used) throw new InvalidOperationException("The municipal debit was not recorded.");
			return result;
		}
		finally { _debitPermit = null; }
	}
}
