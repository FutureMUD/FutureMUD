#nullable enable

using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;

namespace MudSharp.Commands.Helpers;

internal static class ShopFloatCommands
{
	private const string Syntax = "shop float preview|sweep|auto <keep> [above <trigger>] [to funds|bank] [max <amount>]";

	private static string Money(IShop shop, decimal amount) =>
		shop.Currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue();

	internal static string Describe(IPermanentShop shop, ShopFloatSweep rule)
	{
		var limit = rule.Limit is { } maximum ? $", up to {Money(shop, maximum)} per transfer" : "";
		return $"above {Money(shop, rule.Trigger)}, keep {Money(shop, rule.Keep)} and move the excess to {rule.Destination.ColourName()}{limit}";
	}

	internal static bool TryParse(IPermanentShop shop, StringStack input, out ShopFloatSweep sweep, out string reason)
	{
		sweep = null!;
		reason = $"Use {Syntax.ColourCommand()}. Quote amounts containing spaces.";
		if (!shop.Currency.TryGetExactPrice(input.PopSpeech(), out var keep)) return false;
		var trigger = keep;
		decimal? limit = null;
		long? account = null;
		var seen = new HashSet<string>();
		while (!input.IsFinished)
		{
			var key = input.PopSpeech().ToLowerInvariant();
			var value = input.PopSpeech();
			if (!seen.Add(key)) return false;
			switch (key)
			{
				case "above" when shop.Currency.TryGetExactPrice(value, out trigger) && trigger >= keep:
					break;
				case "max" when shop.Currency.TryGetExactPrice(value, out var maximum) && maximum > 0:
					limit = maximum;
					break;
				case "to" when value.EqualTo("funds"):
					break;
				case "to" when value.EqualTo("bank"):
					if (shop.BankAccount is null)
					{
						reason = "This shop has no linked bank account.";
						return false;
					}
					account = shop.BankAccount.Id;
					break;
				default:
					return false;
			}
		}

		sweep = new ShopFloatSweep(shop.Currency.Id, keep, trigger, limit, account);
		reason = string.Empty;
		return true;
	}

	internal static string Execute(ICharacter actor, IShop host, StringStack input)
	{
		if (host is not IPermanentShop shop) return "Only permanent shops with registered tills can transfer excess cash.";
		var verb = input.PopSpeech().ToLowerInvariant();
		if (verb == "off" && input.IsFinished)
		{
			if (!shop.HasAuthority(actor, EmploymentAuthority.ModifyManagerGoals))
				return "You do not have permission to cancel this shop's manager goals.";
			var goal = shop.ManagerGoalBoard.Goals.FirstOrDefault(ShopFloatSweep.IsStanding);
			if (goal is null) return "There is no standing till sweep.";
			shop.ManagerGoalBoard.CancelGoal(goal, actor, "Standing till sweep cancelled at the shop.");
			return "The standing till sweep is cancelled. Any outstanding sweep will leave the cash in the tills.";
		}

		if (!actor.IsAdministrator() && !shop.IsProprietor(actor) &&
		    !shop.HasAuthority(actor, EmploymentAuthority.WithdrawBusinessCash | EmploymentAuthority.ApprovePurchases))
		{
			return "You do not have permission to approve transfers from the tills.";
		}

		if (verb is "" or "show")
		{
			var balance = EmploymentFinanceService.TillCoins(shop, shop.TillItems).Sum(x => x.TotalValue);
			var goal = shop.ManagerGoalBoard.Goals.FirstOrDefault(ShopFloatSweep.IsStanding);
			var current = goal?.Configuration.Conditions?.SingleOrDefault() is ShopFloatSweep rule
				? $"Goal #{goal.Id.ToString("N0", actor)} ({goal.Status.DescribeEnum()}) - {Describe(shop, rule)}."
				: "No standing till sweep.";
			return $"Registered till cash is {Money(shop, balance)}. {current}\n{Syntax.ColourCommand()}\n{"shop float off".ColourCommand()} cancels a standing sweep.";
		}

		if (verb is not ("preview" or "sweep" or "auto")) return $"Use {Syntax.ColourCommand()}.";
		if (!TryParse(shop, input, out var sweep, out var reason)) return reason;
		if (!EmploymentFinanceService.MaySweep(shop, actor, sweep))
			return "Depositing the takings also requires permission to deposit business cash.";

		if (verb == "auto")
		{
			try
			{
				var goal = shop.ManagerGoalBoard.CreateGoal(new ManagerGoalDefinition(
					ManagerGoalType.SweepExcessFloat, sweep.RequiredAuthority,
					new ManagerGoalConfiguration("Sweep excess till cash", Conditions: [sweep]), 1, TimeSpan.FromHours(1)), actor);
				return $"Created hourly manager goal #{goal.Id.ToString("N0", actor)} - {Describe(shop, sweep)}. A cash handler carries out each approved transfer.";
			}
			catch (InvalidOperationException ex)
			{
				return ex.Message;
			}
		}

		var preview = verb == "preview";
		if (!EmploymentFinanceService.TryManualSweep(shop, actor, sweep, preview, out var before, out var amount, out reason))
			return reason;
		if (amount == 0) return $"{reason} No cash was moved.";
		return $"{(preview ? "Would transfer" : "Transferred")} {Money(shop, amount)} to {sweep.Destination.ColourName()}, leaving {Money(shop, before - amount)} in the tills.";
	}
}
