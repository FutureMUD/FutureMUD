#nullable enable

using System.Globalization;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Shops;

namespace MudSharp.Economy.Employment;

/// <summary>Only a configured physical register or a trading stall is a source. A null account means the shop's working funds.</summary>
internal sealed record ShopFloatSweep(long CurrencyId, decimal Keep, decimal Trigger, decimal? Limit, long? AccountId)
	: IEmploymentTaskCondition
{
	public EmploymentTaskConditionType ConditionType => EmploymentTaskConditionType.ShopFloatSweep;
	public EmploymentAuthoritySet RequiredAuthority => new(EmploymentAuthority.WithdrawBusinessCash |
		EmploymentAuthority.ApprovePurchases |
		(AccountId.HasValue ? EmploymentAuthority.DepositBusinessCash : EmploymentAuthority.None));

	internal string Key => FormattableString.Invariant($"sweep:1:{CurrencyId}:{Keep:G29}:{Trigger:G29}:{Limit:G29}:{AccountId ?? 0}");
	internal string Destination => AccountId.HasValue ? $"linked bank account #{AccountId}" : "working funds";

	internal static ShopFloatSweep FromKey(string? key)
	{
		decimal maximum = 0M;
		if (key?.Split(':') is ["sweep", "1", var currency, var keep, var trigger, var limit, var account] &&
		    long.TryParse(currency, NumberStyles.None, CultureInfo.InvariantCulture, out var currencyId) &&
		    decimal.TryParse(keep, NumberStyles.Float, CultureInfo.InvariantCulture, out var retained) &&
		    decimal.TryParse(trigger, NumberStyles.Float, CultureInfo.InvariantCulture, out var threshold) &&
		    (limit.Length == 0 || decimal.TryParse(limit, NumberStyles.Float, CultureInfo.InvariantCulture, out maximum)) &&
		    long.TryParse(account, NumberStyles.None, CultureInfo.InvariantCulture, out var id))
		{
			return new ShopFloatSweep(currencyId, retained, threshold, limit.Length == 0 ? null : maximum, id == 0 ? null : id);
		}

		return new ShopFloatSweep(0, -1M, 0M, null, null);
	}

	internal static bool IsStanding(IManagerGoal goal) =>
		goal.GoalType == ManagerGoalType.SweepExcessFloat &&
		goal.Status is not (ManagerGoalStatus.Completed or ManagerGoalStatus.Cancelled);

	internal static bool IsConfigurationBlocker(string reason) => reason.StartsWith("Cannot sweep", StringComparison.Ordinal);

	internal bool TryInspect(IEmploymentHost host, out decimal balance, out decimal transfer, out string reason)
	{
		balance = transfer = 0M;
		if (host is not IShop shop || CurrencyId <= 0 || CurrencyId != shop.Currency.Id ||
		    Keep < 0M || Trigger < Keep || Limit is <= 0M || AccountId is <= 0)
		{
			reason = "Cannot sweep this shop. Review the currency, change reserve, trigger and transfer limit.";
			return false;
		}

		if (AccountId.HasValue && (shop.BankAccount is not { AccountStatus: BankAccountStatus.Active } account ||
		    account.Id != AccountId || account.Currency.Id != CurrencyId || account.Bank is null))
		{
			reason = "Cannot sweep to the approved bank account. Check the link, account status and currency.";
			return false;
		}

		var tills = ShopCashSources.Registers(shop).ToList();
		if (tills.Count == 0)
		{
			reason = shop is ITransientShop
				? "Waiting for the linked stall to open for trading."
				: "Cannot sweep this shop without a registered till.";
			return false;
		}

		balance = ShopCashSources.Coins(shop, tills).Sum(x => x.TotalValue);
		transfer = balance > Trigger ? Math.Min(balance - Keep, Limit ?? decimal.MaxValue) : 0M;
		reason = transfer > 0M ? string.Empty :
			$"Till cash is at or below {shop.Currency.Describe(Trigger, CurrencyDescriptionPatternType.ShortDecimal)}.";
		return true;
	}

	public bool IsSatisfied(IEmploymentTaskContext context, DateTimeOffset now, out string reason) =>
		TryInspect(context.Employer, out _, out var excess, out reason) && excess > 0M;

	internal static bool TryBuildActionPlan(IManagerGoal goal, IEmploymentTaskContext context,
		out EmploymentActionPlan? plan, out string reason)
	{
		plan = null;
		reason = "Cannot sweep without one valid till rule.";
		if (goal.Configuration.Conditions?.ToArray() is not [ShopFloatSweep rule] ||
		    context.Employer is not IShop shop ||
		    !rule.TryInspect(shop, out _, out var amount, out reason) || amount <= 0M)
		{
			return false;
		}

		var maximum = new MoneyAmount(shop.Currency, amount);
		plan = new EmploymentActionPlan([
			new CataloguedActionShellStep("authorise", $"Transfer excess till cash to {rule.Destination}", maximum),
			new ShopFloatAdjustmentActionStep(maximum, rule)
		]);
		return true;
	}

	internal bool TryRecheck(EmploymentTaskContext context, MoneyAmount approved, out decimal amount, out string reason)
	{
		amount = 0M;
		if (context.CurrentTask?.SourceGoalId is not { } id || approved.Currency.Id != CurrencyId || approved.Amount <= 0 ||
		    context.Employer.ManagerGoalBoard.Goals.FirstOrDefault(x => x.Id == id) is not { } goal ||
		    goal.GoalType != ManagerGoalType.SweepExcessFloat ||
		    goal.Configuration.Conditions?.ToArray() is not [ShopFloatSweep rule] || rule != this)
		{
			reason = "This cash transfer no longer matches the approved standing rule.";
			return false;
		}

		if (goal.Status is not (ManagerGoalStatus.Active or ManagerGoalStatus.Satisfied))
		{
			reason = "The standing rule is no longer active. No cash was moved.";
			return true;
		}

		if (!TryInspect(context.Employer, out _, out var excess, out reason)) return false;
		amount = Math.Min(excess, approved.Amount);
		return true;
	}
}
