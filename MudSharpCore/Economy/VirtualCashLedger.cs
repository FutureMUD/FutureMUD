using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MudSharp.Character.Name;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Analytics;
using MudSharp.TimeAndDate;

#nullable enable

namespace MudSharp.Economy;

public static class VirtualCashLedger
{
	public const int DefaultLedgerEntryCount = 50;
	public const int MaximumLedgerEntryCount = 100;
	private static readonly object InMemoryLock = new();
	private static readonly Dictionary<(string OwnerType, long OwnerId, long CurrencyId), decimal> InMemoryBalances = new();
	private static readonly List<MudSharp.Models.VirtualCashLedgerEntry> InMemoryLedger = new();
	private static long _lastInMemoryId;

	private static bool UseInMemoryLedger => string.IsNullOrWhiteSpace(FMDB.ConnectionString);

	public static void ClearInMemoryForTests()
	{
		lock (InMemoryLock)
		{
			InMemoryBalances.Clear();
			InMemoryLedger.Clear();
			_lastInMemoryId = 0;
		}
	}

	// Callers hold InMemoryLock. Match the relational transaction when no database is configured.
	private static void AppendInMemory(MudSharp.Models.VirtualCashLedgerEntry entry, bool updateBalance = false)
	{
		var key = (entry.OwnerType, entry.OwnerId, entry.CurrencyId);
		if (Lending.LoanService.GuardingSettlement)
		{
			var existed = InMemoryBalances.TryGetValue(key, out var previous);
			Lending.LoanService.OnRollback(() =>
			{
				lock (InMemoryLock)
				{
					InMemoryLedger.Remove(entry);
					if (!updateBalance)
					{
						return;
					}

					if (existed) InMemoryBalances[key] = previous;
					else InMemoryBalances.Remove(key);
				}
			});
		}

		if (updateBalance) InMemoryBalances[key] = entry.BalanceAfter;
		InMemoryLedger.Add(entry);
	}

	internal static void ApplyStatementRetention(IReadOnlyCollection<long> entryIds)
	{
		if (entryIds.Count == 0)
		{
			return;
		}

		var ids = entryIds.ToHashSet();
		lock (InMemoryLock)
		{
			InMemoryLedger.RemoveAll(x => ids.Contains(x.Id));
		}
	}

	private static string OwnerName(IFrameworkItem? owner)
	{
		return owner switch
		{
			null => string.Empty,
			ICharacter character => character.PersonalName.GetName(NameStyle.FullName),
			_ => owner.Name
		};
	}

	private static long FrameworkItemId(IFrameworkItem? item)
	{
		return CharacterInstanceIdentityComparer.FrameworkItemId(item);
	}

	private static MudSharp.Models.VirtualCashBalance BalanceRecord(string ownerType, long ownerId, ICurrency currency)
	{
		var record = FMDB.Context.VirtualCashBalances.FirstOrDefault(x =>
			x.OwnerType == ownerType &&
			x.OwnerId == ownerId &&
			x.CurrencyId == currency.Id);
		if (record is not null)
		{
			return record;
		}

		record = new MudSharp.Models.VirtualCashBalance
		{
			OwnerType = ownerType,
			OwnerId = ownerId,
			CurrencyId = currency.Id,
			Balance = 0.0M
		};
		FMDB.Context.VirtualCashBalances.Add(record);
		return record;
	}

	public static decimal Balance(IFrameworkItem owner, ICurrency currency)
	{
		var ownerId = FrameworkItemId(owner);
		if (UseInMemoryLedger)
		{
			lock (InMemoryLock)
			{
				return InMemoryBalances.TryGetValue((owner.FrameworkItemType, ownerId, currency.Id), out var value)
					? value
					: 0.0M;
			}
		}

		using (new FMDB())
		{
			return FMDB.Context.VirtualCashBalances
			           .AsNoTracking()
			           .Where(x => x.OwnerType == owner.FrameworkItemType &&
			                       x.OwnerId == ownerId &&
			                       x.CurrencyId == currency.Id)
			           .Select(x => x.Balance)
			           .FirstOrDefault();
		}
	}

	// A title transfer retires its per-owner revenue record; no currency balance may be stranded.
	internal static bool HasOutstandingBalance(IFrameworkItem owner)
	{
		var ownerId = FrameworkItemId(owner);
		if (UseInMemoryLedger)
		{
			lock (InMemoryLock)
			{
				return InMemoryBalances.Any(x => x.Key.OwnerType == owner.FrameworkItemType &&
					x.Key.OwnerId == ownerId && x.Value != 0M);
			}
		}

		using (new FMDB())
		{
			return FMDB.Context.VirtualCashBalances.AsNoTracking().Any(x =>
				x.OwnerType == owner.FrameworkItemType && x.OwnerId == ownerId && x.Balance != 0M);
		}
	}

	internal static Dictionary<long, decimal> HotelOperatingExpenses(long[] hotels, long currencyId,
		DateTime start, DateTime end)
	{
		if (hotels.Length == 0) return [];
		Dictionary<long, decimal> Totals(IQueryable<MudSharp.Models.VirtualCashLedgerEntry> rows) => rows
			.Where(x => x.OwnerType == "Property" && hotels.Contains(x.OwnerId) && x.CurrencyId == currencyId &&
			            x.DestinationKind == "HotelOperatingExpense" && x.RealDateTime >= start && x.RealDateTime < end)
			.GroupBy(x => x.OwnerId)
			.Select(g => new { Owner = g.Key, Paid = -g.Sum(x => x.Amount) })
			.ToDictionary(x => x.Owner, x => x.Paid);
		if (UseInMemoryLedger)
		{
			lock (InMemoryLock) return Totals(InMemoryLedger.AsQueryable());
		}
		using (new FMDB()) return Totals(FMDB.Context.VirtualCashLedgerEntries.AsNoTracking());
	}

	internal static decimal SalaryWithheld(IEconomicZone zone, DateTime start, DateTime end)
	{
		decimal Total(IQueryable<MudSharp.Models.VirtualCashLedgerEntry> rows) => rows
			.Where(x => x.OwnerType == zone.FrameworkItemType && x.OwnerId == zone.Id && x.CurrencyId == zone.Currency.Id &&
			            x.SourceKind == "SalaryWithholding" && x.RealDateTime >= start && x.RealDateTime < end)
			.Sum(x => x.Amount);
		if (UseInMemoryLedger)
		{
			lock (InMemoryLock) return Total(InMemoryLedger.AsQueryable());
		}
		using (new FMDB()) return Total(FMDB.Context.VirtualCashLedgerEntries.AsNoTracking());
	}

	public static decimal AvailableFunds(IFrameworkItem owner, ICurrency currency, IBankAccount? bankAccount)
	{
		var balance = Balance(owner, currency);
		if (bankAccount?.Currency != currency)
		{
			return balance;
		}

		return balance + bankAccount.MaximumTransactionWithdrawal();
	}

	public static int ClampLedgerEntryCount(int count)
	{
		return Math.Clamp(count, 1, MaximumLedgerEntryCount);
	}

	public static IReadOnlyList<MudSharp.Models.VirtualCashLedgerEntry> LedgerEntries(IFrameworkItem owner, int count = DefaultLedgerEntryCount)
	{
		count = ClampLedgerEntryCount(count);
		var ownerId = FrameworkItemId(owner);
		if (UseInMemoryLedger)
		{
			lock (InMemoryLock)
			{
				return InMemoryLedger
					.Where(x => x.OwnerType == owner.FrameworkItemType && x.OwnerId == ownerId)
					.OrderByDescending(x => x.RealDateTime)
					.ThenByDescending(x => x.Id)
					.Take(count)
					.ToList();
			}
		}

		using (new FMDB())
		{
			return FMDB.Context.VirtualCashLedgerEntries
			           .AsNoTracking()
			           .Where(x => x.OwnerType == owner.FrameworkItemType && x.OwnerId == ownerId)
			           .OrderByDescending(x => x.RealDateTime)
			           .ThenByDescending(x => x.Id)
			           .Take(count)
			           .ToList();
		}
	}

	public static string StatementSummary(IFrameworkItem owner, ICharacter actor, int maximumPeriods = 24)
	{
		if (UseInMemoryLedger)
		{
			return string.Empty;
		}

		maximumPeriods = Math.Clamp(maximumPeriods, 1, 60);
		var ownerId = FrameworkItemId(owner);
		List<MudSharp.Models.EconomicStatementRetentionSummary> periods;
		using (new FMDB())
		{
			periods = FMDB.Context.Set<MudSharp.Models.EconomicStatementRetentionSummary>()
				.AsNoTracking()
				.Where(x => x.SourceType == (int)EconomicStatementSource.VirtualCash &&
				            x.OwnerType == owner.FrameworkItemType && x.OwnerId == ownerId &&
				            x.CategoryKey == "__total")
				.OrderByDescending(x => x.PeriodStartUtc)
				.ThenByDescending(x => x.Id)
				.Take(maximumPeriods)
				.ToList();
		}

		if (periods.Count == 0)
		{
			return string.Empty;
		}

		var output = new StringBuilder();
		output.AppendLine("Retained virtual-cash statements");
		output.Append(StringUtilities.GetTextTable(
			periods.Select(x =>
			{
				var currency = actor.Gameworld.Currencies.Get(x.CurrencyId);
				return new List<string>
				{
					StatementPeriod(x),
					currency?.Name ?? $"Unknown currency #{x.CurrencyId:N0}",
					currency?.Describe(x.OpeningBalance, CurrencyDescriptionPatternType.ShortDecimal) ?? x.OpeningBalance.ToString("N2", actor),
					currency?.Describe(x.Credits, CurrencyDescriptionPatternType.ShortDecimal) ?? x.Credits.ToString("N2", actor),
					currency?.Describe(x.Debits, CurrencyDescriptionPatternType.ShortDecimal) ?? x.Debits.ToString("N2", actor),
					currency?.Describe(x.ClosingBalance, CurrencyDescriptionPatternType.ShortDecimal) ?? x.ClosingBalance.ToString("N2", actor)
				};
			}),
			new List<string> { "Period", "Currency", "Opening", "Credits", "Debits", "Closing" },
			actor.LineFormatLength,
			colour: Telnet.Green,
			unicodeTable: actor.Account.UseUnicode));

		List<MudSharp.Models.EconomicStatementRetentionSummary> categories;
		var categoryBreakdownWasCapped = false;
		using (new FMDB())
		{
			var periodKeys = periods.Select(x => new { x.PeriodType, x.PeriodStartUtc, x.CurrencyId }).ToList();
			var query = FMDB.Context.Set<MudSharp.Models.EconomicStatementRetentionSummary>()
				.AsNoTracking()
				.Where(x => x.SourceType == (int)EconomicStatementSource.VirtualCash &&
				            x.OwnerType == owner.FrameworkItemType && x.OwnerId == ownerId &&
				            x.CategoryKey != "__total");
			var periodFilter = System.Linq.Expressions.Expression.Lambda<Func<MudSharp.Models.EconomicStatementRetentionSummary, bool>>(
				System.Linq.Expressions.Expression.Constant(false),
				System.Linq.Expressions.Expression.Parameter(typeof(MudSharp.Models.EconomicStatementRetentionSummary), "x"));
			var parameter = periodFilter.Parameters[0];
			var body = periodFilter.Body;
			foreach (var period in periodKeys)
			{
				var match = System.Linq.Expressions.Expression.AndAlso(
					System.Linq.Expressions.Expression.Equal(
						System.Linq.Expressions.Expression.Property(parameter, nameof(MudSharp.Models.EconomicStatementRetentionSummary.PeriodType)),
						System.Linq.Expressions.Expression.Constant(period.PeriodType)),
					System.Linq.Expressions.Expression.AndAlso(
						System.Linq.Expressions.Expression.Equal(
							System.Linq.Expressions.Expression.Property(parameter, nameof(MudSharp.Models.EconomicStatementRetentionSummary.PeriodStartUtc)),
							System.Linq.Expressions.Expression.Constant(period.PeriodStartUtc)),
						System.Linq.Expressions.Expression.Equal(
							System.Linq.Expressions.Expression.Property(parameter, nameof(MudSharp.Models.EconomicStatementRetentionSummary.CurrencyId)),
							System.Linq.Expressions.Expression.Constant(period.CurrencyId))));
				body = System.Linq.Expressions.Expression.OrElse(body, match);
			}

			var categoryLimit = maximumPeriods * 32;
			categories = query.Where(System.Linq.Expressions.Expression.Lambda<Func<MudSharp.Models.EconomicStatementRetentionSummary, bool>>(body, parameter))
				.OrderByDescending(x => x.PeriodStartUtc)
				.ThenBy(x => x.CategoryKey)
				.Take(categoryLimit + 1)
				.ToList();
			if (categories.Count > categoryLimit)
			{
				categoryBreakdownWasCapped = true;
				categories = categories.Take(categoryLimit).ToList();
			}
		}

		if (categories.Count > 0)
		{
			output.AppendLine();
			output.AppendLine("Credits, debits and tax by route");
			if (categoryBreakdownWasCapped)
			{
				output.AppendLine("The route breakdown reached its limit; the period totals above remain complete.");
			}
			output.Append(StringUtilities.GetTextTable(
				categories.Select(x =>
				{
					var currency = actor.Gameworld.Currencies.Get(x.CurrencyId);
					return new List<string>
					{
						StatementPeriod(x),
						currency?.Name ?? $"Unknown currency #{x.CurrencyId:N0}",
						x.CategoryKey,
						currency?.Describe(x.Credits, CurrencyDescriptionPatternType.ShortDecimal) ?? x.Credits.ToString("N2", actor),
						currency?.Describe(x.Debits, CurrencyDescriptionPatternType.ShortDecimal) ?? x.Debits.ToString("N2", actor),
						currency?.Describe(x.Tax, CurrencyDescriptionPatternType.ShortDecimal) ?? x.Tax.ToString("N2", actor)
					};
				}),
				new List<string> { "Period", "Currency", "Route", "Credits", "Debits", "Tax" },
				actor.LineFormatLength,
				colour: Telnet.Green,
				unicodeTable: actor.Account.UseUnicode));
		}

		return output.ToString();
	}

	private static string StatementPeriod(MudSharp.Models.EconomicStatementRetentionSummary period)
	{
		return (EconomicStatementPeriodType)period.PeriodType switch
		{
			EconomicStatementPeriodType.UndatedLegacy => "Undated legacy carry-forward",
			EconomicStatementPeriodType.Monthly => period.PeriodStartUtc.ToString("yyyy-MM", CultureInfo.InvariantCulture),
			_ => period.PeriodStartUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
		};
	}

	public static void Record(
		IFrameworkItem owner,
		ICurrency currency,
		decimal amount,
		decimal balanceAfter,
		ICharacter? actor,
		IFrameworkItem? counterparty,
		string sourceKind,
		string destinationKind,
		string reason,
		MudDateTime? mudDateTime = null,
		IBankAccount? linkedBankAccount = null,
		IFrameworkItem? reference = null,
		string? referenceText = null)
	{
		var ownerId = FrameworkItemId(owner);
		var actorId = CharacterInstanceIdentityComparer.IdentityId(actor);
		var counterpartyId = FrameworkItemId(counterparty);
		var referenceId = FrameworkItemId(reference);
		if (UseInMemoryLedger)
		{
			lock (InMemoryLock)
			{
				AppendInMemory(new MudSharp.Models.VirtualCashLedgerEntry
				{
					Id = ++_lastInMemoryId,
					OwnerType = owner.FrameworkItemType,
					OwnerId = ownerId,
					CurrencyId = currency.Id,
					RealDateTime = DateTime.UtcNow,
					MudDateTime = mudDateTime?.GetDateTimeString() ?? string.Empty,
					ActorId = actorId == 0 ? null : actorId,
					ActorName = actor is null ? null : actor.PersonalName.GetName(NameStyle.FullName),
					CounterpartyId = counterparty is null ? null : counterpartyId,
					CounterpartyType = counterparty?.FrameworkItemType,
					CounterpartyName = OwnerName(counterparty),
					Amount = amount,
					BalanceAfter = balanceAfter,
					SourceKind = sourceKind,
					DestinationKind = destinationKind,
					LinkedBankAccountId = linkedBankAccount?.Id,
					ReferenceType = reference?.FrameworkItemType,
					ReferenceId = reference is null ? null : referenceId,
					Reference = referenceText,
					Reason = reason
				});
			}
			return;
		}

		using (new FMDB())
		{
			FMDB.Context.VirtualCashLedgerEntries.Add(new MudSharp.Models.VirtualCashLedgerEntry
			{
				OwnerType = owner.FrameworkItemType,
				OwnerId = ownerId,
				CurrencyId = currency.Id,
				RealDateTime = DateTime.UtcNow,
				MudDateTime = mudDateTime?.GetDateTimeString() ?? string.Empty,
				ActorId = actorId == 0 ? null : actorId,
				ActorName = actor is null ? null : actor.PersonalName.GetName(NameStyle.FullName),
				CounterpartyId = counterparty is null ? null : counterpartyId,
				CounterpartyType = counterparty?.FrameworkItemType,
				CounterpartyName = OwnerName(counterparty),
				Amount = amount,
				BalanceAfter = balanceAfter,
				SourceKind = sourceKind,
				DestinationKind = destinationKind,
				LinkedBankAccountId = linkedBankAccount?.Id,
				ReferenceType = reference?.FrameworkItemType,
				ReferenceId = reference is null ? null : referenceId,
				Reference = referenceText,
				Reason = reason
			});
			FMDB.Context.SaveChanges();
		}
	}

	// Read credits after a durable watermark, including the in-memory test ledger.
	internal static (long LastId, decimal Amount) ReadCreditsSince(IFrameworkItem owner, ICurrency currency,
		long after, IReadOnlyCollection<string> kinds)
	{
		var ownerId = FrameworkItemId(owner);
		if (UseInMemoryLedger)
		{
			lock (InMemoryLock)
			{
				var rows = InMemoryLedger.Where(x => x.OwnerType == owner.FrameworkItemType &&
					x.OwnerId == ownerId && x.CurrencyId == currency.Id && x.Id > after).ToArray();
				return (rows.Select(x => x.Id).DefaultIfEmpty(after).Max(),
					rows.Where(x => kinds.Contains(x.SourceKind)).Sum(x => x.Amount));
			}
		}

		using (new FMDB())
		{
			var rows = FMDB.Context.VirtualCashLedgerEntries.AsNoTracking()
				.Where(x => x.OwnerType == owner.FrameworkItemType && x.OwnerId == ownerId &&
				            x.CurrencyId == currency.Id && x.Id > after);
			return (rows.Select(x => (long?)x.Id).Max() ?? after,
				rows.Where(x => kinds.Contains(x.SourceKind)).Select(x => (decimal?)x.Amount).Sum() ?? 0M);
		}
	}

	/// <summary>Enlist an immutable payee in the caller's serializable settlement. The caller owns both
	/// the unique receipt and the commit, even when control of the business has changed since funding.</summary>
	internal static void StageReceipt(FuturemudDatabaseContext db, string ownerType, long ownerId,
		long currencyId, decimal amount, string source, string reason, string reference, string gameTime, DateTime now)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
		var balance = db.VirtualCashBalances.SingleOrDefault(x =>
			x.OwnerType == ownerType && x.OwnerId == ownerId && x.CurrencyId == currencyId);
		if (balance is null)
		{
			balance = new MudSharp.Models.VirtualCashBalance
			{
				OwnerType = ownerType, OwnerId = ownerId, CurrencyId = currencyId
			};
			db.VirtualCashBalances.Add(balance);
		}

		balance.Balance += amount;
		db.VirtualCashLedgerEntries.Add(new MudSharp.Models.VirtualCashLedgerEntry
		{
			OwnerType = ownerType, OwnerId = ownerId, CurrencyId = currencyId, Amount = amount,
			RealDateTime = now, MudDateTime = gameTime, BalanceAfter = balance.Balance,
			SourceKind = source, DestinationKind = "VirtualCash", Reference = reference, Reason = reason
		});
	}

	public static decimal Credit(
		IFrameworkItem owner,
		ICurrency currency,
		decimal amount,
		ICharacter? actor,
		IFrameworkItem? counterparty,
		string sourceKind,
		string reason,
		MudDateTime? mudDateTime = null,
		IFrameworkItem? reference = null,
		string? referenceText = null)
	{
		var balance = CreditCore(owner, currency, amount, actor, counterparty, sourceKind, reason,
			mudDateTime, reference, referenceText);
		if (amount > 0 && owner is IEconomicZone zone && zone.Gameworld is { } world)
			MunicipalService.ObserveTaxCredit(world, zone, currency.Id, sourceKind);
		return balance;
	}

	private static decimal CreditCore(
		IFrameworkItem owner,
		ICurrency currency,
		decimal amount,
		ICharacter? actor,
		IFrameworkItem? counterparty,
		string sourceKind,
		string reason,
		MudDateTime? mudDateTime,
		IFrameworkItem? reference,
		string? referenceText)
	{
		if (amount <= 0.0M)
		{
			return Balance(owner, currency);
		}

		var ownerId = FrameworkItemId(owner);
		var actorId = CharacterInstanceIdentityComparer.IdentityId(actor);
		var counterpartyId = FrameworkItemId(counterparty);
		var referenceId = FrameworkItemId(reference);
		if (UseInMemoryLedger)
		{
			lock (InMemoryLock)
			{
				var key = (owner.FrameworkItemType, ownerId, currency.Id);
				var balanceAfter = InMemoryBalances.GetValueOrDefault(key) + amount;
				AppendInMemory(new MudSharp.Models.VirtualCashLedgerEntry
				{
					Id = ++_lastInMemoryId,
					OwnerType = owner.FrameworkItemType,
					OwnerId = ownerId,
					CurrencyId = currency.Id,
					RealDateTime = DateTime.UtcNow,
					MudDateTime = mudDateTime?.GetDateTimeString() ?? string.Empty,
					ActorId = actorId == 0 ? null : actorId,
					ActorName = actor is null ? null : actor.PersonalName.GetName(NameStyle.FullName),
					CounterpartyId = counterparty is null ? null : counterpartyId,
					CounterpartyType = counterparty?.FrameworkItemType,
					CounterpartyName = OwnerName(counterparty),
					Amount = amount,
					BalanceAfter = balanceAfter,
					SourceKind = sourceKind,
					DestinationKind = "VirtualCash",
					ReferenceType = reference?.FrameworkItemType,
					ReferenceId = reference is null ? null : referenceId,
					Reference = referenceText,
					Reason = reason
				}, updateBalance: true);
				return balanceAfter;
			}
		}

		using (new FMDB())
		{
			var record = BalanceRecord(owner.FrameworkItemType, ownerId, currency);
			record.Balance += amount;
			FMDB.Context.VirtualCashLedgerEntries.Add(new MudSharp.Models.VirtualCashLedgerEntry
			{
				OwnerType = owner.FrameworkItemType,
				OwnerId = ownerId,
				CurrencyId = currency.Id,
				RealDateTime = DateTime.UtcNow,
				MudDateTime = mudDateTime?.GetDateTimeString() ?? string.Empty,
				ActorId = actorId == 0 ? null : actorId,
				ActorName = actor is null ? null : actor.PersonalName.GetName(NameStyle.FullName),
				CounterpartyId = counterparty is null ? null : counterpartyId,
				CounterpartyType = counterparty?.FrameworkItemType,
				CounterpartyName = OwnerName(counterparty),
				Amount = amount,
				BalanceAfter = record.Balance,
				SourceKind = sourceKind,
				DestinationKind = "VirtualCash",
				ReferenceType = reference?.FrameworkItemType,
				ReferenceId = reference is null ? null : referenceId,
				Reference = referenceText,
				Reason = reason
			});
			FMDB.Context.SaveChanges();
			return record.Balance;
		}
	}

	public static bool CanDebit(IFrameworkItem owner, ICurrency currency, decimal amount, IBankAccount? bankAccount, out string error)
	{
		error = string.Empty;
		if (amount <= 0.0M)
		{
			return true;
		}

		var balance = Balance(owner, currency);
		if (balance >= amount)
		{
			return true;
		}

		var remainder = amount - balance;
		if (bankAccount?.Currency != currency)
		{
			error = $"Only {currency.Describe(balance, CurrencyDescriptionPatternType.ShortDecimal)} is available in virtual cash and there is no valid bank account for the balance.";
			return false;
		}

		var (truth, bankError) = bankAccount.CanWithdraw(remainder, false);
		if (truth)
		{
			return true;
		}

		error = bankError;
		return false;
	}

	public static bool Debit(
		IFrameworkItem owner,
		ICurrency currency,
		decimal amount,
		ICharacter? actor,
		IFrameworkItem? counterparty,
		string destinationKind,
		string reason,
		IBankAccount? bankAccount,
		MudDateTime? mudDateTime,
		out string error,
		IFrameworkItem? reference = null,
		string? referenceText = null) =>
		DebitWithReserve(owner, currency, amount, 0M, actor, counterparty, destinationKind, reason,
			bankAccount, mudDateTime, out error, reference, referenceText);

	// Some clan budgets can draw the shared float but cannot draw from the payroll
	// bank. Leave that cash in place even when a wage can use the bank instead.
	internal static bool DebitWithReserve(
		IFrameworkItem owner,
		ICurrency currency,
		decimal amount,
		decimal reservedFloat,
		ICharacter? actor,
		IFrameworkItem? counterparty,
		string destinationKind,
		string reason,
		IBankAccount? bankAccount,
		MudDateTime? mudDateTime,
		out string error,
		IFrameworkItem? reference = null,
		string? referenceText = null)
	{
		if (reservedFloat < 0M || reservedFloat > 0M && Balance(owner, currency) < reservedFloat)
		{
			error = "The protected treasury balance is unavailable.";
			return false;
		}
		if (!CanDebit(owner, currency, amount + reservedFloat, bankAccount, out error))
		{
			return false;
		}

		if (amount <= 0.0M)
		{
			return true;
		}

		var bankAmount = 0.0M;
		string? bankTransactionDescription = null;
		decimal balanceAfter;
		var ownerId = FrameworkItemId(owner);
		var actorId = CharacterInstanceIdentityComparer.IdentityId(actor);
		var counterpartyId = FrameworkItemId(counterparty);
		var referenceId = FrameworkItemId(reference);
		if (UseInMemoryLedger)
		{
			lock (InMemoryLock)
			{
				var key = (owner.FrameworkItemType, ownerId, currency.Id);
				var balance = InMemoryBalances.GetValueOrDefault(key);
				var virtualAmount = Math.Min(balance - reservedFloat, amount);
				bankAmount = amount - virtualAmount;
				if (bankAmount > 0.0M && bankAccount is Banking.BankAccount)
				{
					bankTransactionDescription = Banking.BankAccount.DescribeWithdrawalFromTransaction(bankAccount.Currency, bankAmount, reason);
				}

				balanceAfter = balance - virtualAmount;
				AppendInMemory(new MudSharp.Models.VirtualCashLedgerEntry
				{
					Id = ++_lastInMemoryId,
					OwnerType = owner.FrameworkItemType,
					OwnerId = ownerId,
					CurrencyId = currency.Id,
					RealDateTime = DateTime.UtcNow,
					MudDateTime = mudDateTime?.GetDateTimeString() ?? string.Empty,
					ActorId = actorId == 0 ? null : actorId,
					ActorName = actor is null ? null : actor.PersonalName.GetName(NameStyle.FullName),
					CounterpartyId = counterparty is null ? null : counterpartyId,
					CounterpartyType = counterparty?.FrameworkItemType,
					CounterpartyName = OwnerName(counterparty),
					Amount = -amount,
					BalanceAfter = balanceAfter,
					SourceKind = bankAmount > 0.0M && virtualAmount > 0.0M
						? "VirtualCash+Bank"
						: bankAmount > 0.0M ? "Bank" : "VirtualCash",
					DestinationKind = destinationKind,
					LinkedBankAccountId = bankAmount > 0.0M ? bankAccount?.Id : null,
					ReferenceType = reference?.FrameworkItemType,
					ReferenceId = reference is null ? null : referenceId,
					Reference = referenceText,
					Reason = reason
				}, updateBalance: true);
			}
		}
		else
		{
		using (new FMDB())
		{
			var record = BalanceRecord(owner.FrameworkItemType, ownerId, currency);
			var virtualAmount = Math.Min(record.Balance - reservedFloat, amount);
			bankAmount = amount - virtualAmount;
			if (bankAmount > 0.0M && bankAccount is Banking.BankAccount)
			{
				bankTransactionDescription = Banking.BankAccount.DescribeWithdrawalFromTransaction(bankAccount.Currency, bankAmount, reason);
			}

			record.Balance -= virtualAmount;
			balanceAfter = record.Balance;
			FMDB.Context.VirtualCashLedgerEntries.Add(new MudSharp.Models.VirtualCashLedgerEntry
			{
				OwnerType = owner.FrameworkItemType,
				OwnerId = ownerId,
				CurrencyId = currency.Id,
				RealDateTime = DateTime.UtcNow,
				MudDateTime = mudDateTime?.GetDateTimeString() ?? string.Empty,
				ActorId = actorId == 0 ? null : actorId,
				ActorName = actor is null ? null : actor.PersonalName.GetName(NameStyle.FullName),
				CounterpartyId = counterparty is null ? null : counterpartyId,
				CounterpartyType = counterparty?.FrameworkItemType,
				CounterpartyName = OwnerName(counterparty),
				Amount = -amount,
				BalanceAfter = balanceAfter,
				SourceKind = bankAmount > 0.0M && virtualAmount > 0.0M
					? "VirtualCash+Bank"
					: bankAmount > 0.0M ? "Bank" : "VirtualCash",
				DestinationKind = destinationKind,
				LinkedBankAccountId = bankAmount > 0.0M ? bankAccount?.Id : null,
				ReferenceType = reference?.FrameworkItemType,
				ReferenceId = reference is null ? null : referenceId,
				Reference = referenceText,
				Reason = reason
			});
			FMDB.Context.SaveChanges();
		}
		}

		if (bankAmount <= 0.0M || bankAccount is null)
		{
			return true;
		}

		if (bankAccount is Banking.BankAccount account)
		{
			account.WithdrawFromTransactionWithDescription(bankAmount, bankTransactionDescription!);
		}
		else
		{
			bankAccount.WithdrawFromTransaction(bankAmount, reason);
		}
		Lending.LoanService.AdjustReserves(bankAccount.Bank, currency, -bankAmount);
		return true;
	}

	public static void CreditBankOrVirtual(
		IFrameworkItem owner,
		ICurrency currency,
		decimal amount,
		ICharacter? actor,
		IFrameworkItem? counterparty,
		string sourceKind,
		string reason,
		IBankAccount? bankAccount,
		MudDateTime? mudDateTime,
		IFrameworkItem? reference = null,
		string? referenceText = null)
	{
		if (amount <= 0.0M)
		{
			return;
		}

		if (bankAccount?.Currency == currency)
		{
			bankAccount.DepositFromTransaction(amount, reason);
			Lending.LoanService.AdjustReserves(bankAccount.Bank, currency, amount);
			Record(owner, currency, amount, Balance(owner, currency), actor, counterparty, sourceKind, "Bank", reason,
				mudDateTime, bankAccount, reference, referenceText);
			return;
		}

		Credit(owner, currency, amount, actor, counterparty, sourceKind, reason, mudDateTime, reference, referenceText);
	}
}
