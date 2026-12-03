#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace MudSharp.Economy;

public enum EconomicSearchLedger { Journal, Bank, Shop, Virtual }
public enum EconomicSearchGroup { Ledger, Activity, Day, Month, Counterparty }

public sealed record EconomicSearchSubject(string Type, long Id);

/// <summary>The last row displayed, in descending UTC time, ledger and ledger-local ID order.</summary>
public sealed record EconomicSearchCursor(DateTime TimeUtc, EconomicSearchLedger Ledger, long Id)
{
	public override string ToString() => FormattableString.Invariant($"{TimeUtc.Ticks}:{Ledger}:{Id}");

	public static bool TryParse(string text, out EconomicSearchCursor? cursor)
	{
		cursor = null;
		var parts = text.Split(':');
		if (parts.Length != 3 ||
		    !long.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var ticks) ||
		    ticks < DateTime.MinValue.Ticks || ticks > DateTime.MaxValue.Ticks ||
		    !Enum.TryParse<EconomicSearchLedger>(parts[1], true, out var ledger) || !Enum.IsDefined(ledger) ||
		    !long.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out var id) || id <= 0)
		{
			return false;
		}

		cursor = new EconomicSearchCursor(new DateTime(ticks, DateTimeKind.Utc), ledger, id);
		return true;
	}
}

public static class EconomicSearchActivity
{
	public static bool IsValid(EconomicSearchLedger ledger, string name) =>
		!string.IsNullOrWhiteSpace(name) && name.Length <= 100 &&
		(ledger == EconomicSearchLedger.Virtual || Code(ledger, name).HasValue);

	public static int? Code(EconomicSearchLedger ledger, string name)
	{
		var normalized = string.Concat(name.Where(c => !char.IsWhiteSpace(c) && c != '-' && c != '_'));
		int? Find<T>() where T : struct, Enum
		{
			return Enum.GetNames<T>().Any(x => x.Equals(normalized, StringComparison.OrdinalIgnoreCase))
				? Convert.ToInt32(Enum.Parse<T>(normalized, true), CultureInfo.InvariantCulture) : null;
		}

		return ledger switch
		{
			EconomicSearchLedger.Journal => Find<EconomicActivityType>(),
			EconomicSearchLedger.Bank => Find<BankTransactionType>(),
			EconomicSearchLedger.Shop => Find<ShopTransactionType>(),
			_ => null
		};
	}
}

public sealed record EconomicSearchRequest(EconomicSearchSubject Subject, DateTime FromUtc, DateTime ToUtc,
	EconomicSearchSubject? With = null, EconomicSearchLedger? Ledger = null, long? CurrencyId = null,
	decimal? Minimum = null, decimal? Maximum = null, EconomicSearchGroup? Group = null, EconomicSearchCursor? Before = null,
	string? Activity = null);

public sealed record EconomicSearchReceipt(EconomicSearchLedger Ledger, long Id, DateTime TimeUtc, long? CurrencyId,
	string Activity, decimal Amount, decimal Tax, string Parties, string Description);

public sealed record EconomicSearchTotal(EconomicSearchLedger Ledger, long? CurrencyId, string Activity,
	DateTime? BucketUtc, long Count, decimal Amount, decimal Tax);

public sealed record EconomicSearchReport(IReadOnlyList<EconomicSearchReceipt> Receipts, IReadOnlyList<EconomicSearchTotal> Totals,
	EconomicSearchCursor? Next, bool Truncated);

public sealed record EconomicSearchArchiveRow(EconomicSearchLedger Ledger, DateTime BucketUtc, bool Monthly,
	long? CurrencyId, long Count, decimal Inflow, decimal Outflow, decimal Tax);
public sealed record EconomicSearchArchiveReport(IReadOnlyList<EconomicSearchArchiveRow> Rows, bool Truncated);
