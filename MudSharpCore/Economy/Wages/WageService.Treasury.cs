#nullable enable
using MudSharp.Community;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Lending;
using MudSharp.GameItems;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Intervals;

namespace MudSharp.Economy.Wages;

internal static partial class WageService
{
	internal sealed record Treasury(List<ICurrencyPile> Piles, decimal Float, IBankAccount? Bank,
		decimal Deposit, decimal Drawable)
	{
		public decimal Coin => Piles.Sum(x => x.TotalValue);
		public decimal Total => Coin + Float + Deposit;
		public decimal Accessible => Coin + Float + Drawable;
	}

	internal static Treasury Funds(IClan clan, ICurrency currency)
	{
		var piles = clan.TreasuryRooms.SelectMany(x => x.GameItems).RecursiveGetItems<ICurrencyPile>()
			.Where(x => x.Currency == currency && x.TotalValue > 0 && !x.Parent.Deleted &&
			            !SpellOwnedItemValuePolicy.ContainsTemporaryValue(x.Parent))
			.DistinctBy(x => x.Parent.Id).ToList();
		var bank = clan.ClanBankAccount;
		var deposit = bank?.Currency == currency && bank.IsAccountOwner(clan) ? Math.Max(0M, bank.CurrentBalance) : 0M;
		var available = deposit > 0 && bank?.AccountStatus == BankAccountStatus.Active
			? Math.Clamp(bank.MaximumTransactionWithdrawal(), 0M, deposit) : 0M;
		// No authority to spend a transaction fee out of a protected reserve.
		if (available > 0 && bank!.BankAccountType.QuoteTransactionWithdrawalFees(bank, available) != 0M)
			available = 0M;
		return new Treasury(piles, VirtualCashLedger.Balance(clan, currency), bank, deposit, available);
	}

	internal static bool MissingCashbox(IClan clan, WageDesk desk) =>
		desk.CashboxId != 0 && !clan.TreasuryRooms.SelectMany(x => x.GameItems).Any(x =>
			x.Id == desk.CashboxId && !x.Deleted && !x.Destroyed && x.GetItemType<IContainer>() != null);

	internal sealed record ProtectedFunds(decimal Total, decimal Float);

	// Budget rollover normally occurs lazily on review or drawdown. Project the
	// new allowance without mutating the budget during a payroll preview.
	internal static ProtectedFunds Commitments(IClan clan, ICurrency currency, decimal availableFloat)
	{
		var now = clan.Calendar.CurrentDateTime;
		decimal shared = 0M, separate = 0M, cashOnly = 0M;
		foreach (var budget in clan.Budgets.Where(x => x.IsActive && x.Currency == currency))
		{
			var remaining = Math.Max(0M, budget.CurrentPeriodEnd <= now ? budget.AmountPerPeriod : budget.RemainingBudget);
			if (budget.BankAccount is null) cashOnly += remaining;
			else if (budget.BankAccount == clan.ClanBankAccount) shared += remaining;
			else separate += remaining;
		}

		return ProtectBudgets(availableFloat, shared, cashOnly, separate);
	}

	internal static ProtectedFunds ProtectBudgets(decimal availableFloat, decimal shared, decimal cashOnly, decimal separate)
	{
		// Even a budget backed by another bank spends the clan's virtual cash
		// first. Protect that shared amount only once, never its unrelated bank.
		var cash = Math.Max(0M, availableFloat);
		var other = Math.Min(separate, Math.Max(0M, cash - cashOnly));
		return new ProtectedFunds(shared + cashOnly + other, Math.Min(cash, cashOnly + other));
	}

	internal static string? DeskFailure(IClan clan, IEconomicZone zone, WageDesk desk)
	{
		if (MissingCashbox(clan, desk)) return "The approved treasury chest is missing. Reconcile this desk.";
		if (clan.Paymaster != null || clan.OnPayProg != null || clan.PaymasterItemProto?.Id != desk.FixtureId ||
		    desk.FixtureId <= 0 || clan.Calendar != zone.FinancialPeriodReferenceCalendar ||
		    !clan.AdministrationRooms.Any(x => x.Id == desk.RoomId && x.GameItems.Any(item =>
			    !item.Deleted && !item.Destroyed && item.Prototype.Id == desk.FixtureId)))
			return "The authorised pay desk or fixture is unavailable.";
		if (desk.Hold < 0 || desk.IncomeCap < 0 || desk.IncomeCap > 0 && string.IsNullOrWhiteSpace(desk.Income))
			return "Invalid treasury protection or income limit.";
		var bank = clan.ClanBankAccount;
		if ((bank?.Id ?? 0L) != desk.BankId || bank != null &&
		    (bank.Currency != zone.Currency || !bank.IsAccountOwner(clan) || bank.AccountStatus != BankAccountStatus.Active))
			return "The linked payroll account changed or cannot be used.";
		if (clan.PayInterval is not { Type: IntervalType.Monthly, IntervalAmount: 1 })
			return "Automatic collection requires a monthly payroll.";
		if (clan.MaximumPeriodsOfUncollectedBackPay != null)
			return "Automatic collection requires a roll without automatic debt forfeiture.";
		return null;
	}

	private static void Withdraw(IClan clan, ICurrency currency, Treasury funds, decimal reserve, decimal amount, MudDateTime now)
	{
		if (amount <= 0M) return;
		var physical = Math.Min(funds.Coin, amount);
		if (physical > 0M)
		{
			var selection = currency.FindCurrency(funds.Piles, physical);
			var taken = selection.Sum(x => x.Value.Sum(c => c.Key.Value * c.Value));
			if (taken < physical) throw new InvalidOperationException("Treasury cash changed during settlement.");
			var change = currency.FindCoinsForAmount(taken - physical, out var exact);
			if (taken != physical && !exact) throw new InvalidOperationException("The pay office cannot make change.");
			LoanService.ApplyCoinDebits(selection, change, selection.Keys.First());
		}
		var rest = amount - physical;
		if (rest == 0M) return;
		var draw = rest - (funds.Float - reserve);
		if (draw > 0 && (funds.Bank is null || draw > funds.Drawable ||
		                 funds.Bank.BankAccountType.QuoteTransactionWithdrawalFees(funds.Bank, draw) != 0))
			throw new InvalidOperationException("Treasury protection prevents this withdrawal.");
		if (!VirtualCashLedger.DebitWithReserve(clan, currency, rest, reserve, null, null, "PayrollCash", "Household payroll",
			    funds.Bank, now, out var reason))
			throw new InvalidOperationException(reason);
	}

	private static bool StillAppointed(WageGroup group, IClanMembership member, WageAward award)
	{
		var source = group.Sources.SingleOrDefault(x => x.ClanId == member.Clan.Id && x.CharacterId == member.MemberId &&
		                                              x.OfficeId == award.OfficeId && !x.Retired);
		if (source == null || member.IsArchivedMembership) return false;
		var grade = source.OfficeId == 0 ? member.Paygrade :
			member.Appointments.FirstOrDefault(x => x.Id == source.OfficeId)?.Paygrade;
		return grade?.Id == source.GradeId && grade.PayAmount == source.Monthly && grade.PayCurrency.Id == group.CurrencyId;
	}

	internal static bool HasLease(IFuturemud world, long zoneId, long owner) =>
		world.Properties.Any(x => x.EconomicZone.Id == zoneId && x.Lease?.Leaseholder is ICharacter tenant &&
		                           CharacterInstanceIdentityComparer.IdentityId(tenant) == owner);
}
