#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MudSharp.Character;
using MudSharp.Economy.Lending;
using MudSharp.Framework;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	private static bool ParseBudgetReference(Municipality office, string reference, out string source,
		out string target, out decimal amount)
	{
		source = target = "";
		amount = 0;
		var parts = reference.Split(':');
		if (parts.Length != 3 || parts[0] == parts[1] || parts[0] == "errand" || parts[1] == "errand" ||
		    !office.Finance.OrderCaps.ContainsKey(parts[0]) || !office.Finance.OrderCaps.ContainsKey(parts[1]) ||
		    !decimal.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out amount) || amount <= 0)
			return false;
		source = parts[0];
		target = parts[1];
		return reference == FormattableString.Invariant($"{source}:{target}:{amount:0}");
	}

	private static bool ExecuteBudgetWarrant(ICharacter actor, Municipality office, string reference, out string message)
	{
		message = "";
		var world = actor.Gameworld;
		var custodian = office.Finance.WarrantAppointmentId > 0 && Officer(actor, office.Finance.WarrantAppointmentId);
		if (!custodian && !office.Finance.BudgetExecutorAppointmentIds.Any(id => id > 0 && Officer(actor, id)))
		{
			message = "Only the treasury custodian, council chair or deputy may execute a budget warrant.";
			return false;
		}
		if (!ParseBudgetReference(office, reference, out var source, out var target, out var amount))
		{
			message = "Use the exact source line, target line and base-unit amount from the motion.";
			return false;
		}
		if (!CouncilMandate(world, office, "budget", reference, out var motionId))
		{
			message = "No unused council mandate authorises that exact budget transfer.";
			return false;
		}
		var period = FinancePeriod(office, Date(world, office)).GetDateTimeString();
		string failure = "";
		bool Execute()
		{
			var book = FinanceBook(world, office);
			if (book is null || !book.Commissioned || book.PeriodStart != period)
			{
				failure = "The civic budget is awaiting its monthly review.";
				return false;
			}
			if (book.Warrants.ContainsKey(motionId))
			{
				failure = "This warrant has already been executed.";
				return false;
			}
			var spent = book.Reservations.Values.Where(x => x.Category == source && x.Period == period &&
			                                                  x.State != "Cancelled").Sum(x => x.Amount);
			if (amount > OrderCap(office, book, source) - spent)
			{
				failure = "The source line has insufficient uncommitted allocation.";
				return false;
			}
			var adjustments = new Dictionary<string, decimal>(book.BudgetAdjustments, StringComparer.Ordinal);
			adjustments[source] = adjustments.GetValueOrDefault(source) - amount;
			adjustments[target] = adjustments.GetValueOrDefault(target) + amount;
			var receipts = new Dictionary<long, MunicipalWarrantReceipt>(book.Warrants)
			{
				[motionId] = new(motionId, "budget", reference, 0, 0, amount, period)
			};
			SaveFinance(world, office, book with { BudgetAdjustments = adjustments, Warrants = receipts });
			return true;
		}

		bool result;
		try
		{
			result = LoanService.GuardingSettlement ? Execute() : LoanService.GuardedTransaction(world, Execute, _ =>
				FreshFinance(world, office)
					?.Warrants.ContainsKey(motionId) == true);
		}
		catch (Exception ex) when (LoanService.IsDatabaseFailure(ex))
		{
			message = "The budget warrant could not be settled. Check the accounts before retrying.";
			return false;
		}
		if (!result)
		{
			// A prior committed receipt may precede a failed motion-status update.
			if (FinanceBook(world, office)?.Warrants.ContainsKey(motionId) == true)
				MarkCouncilMandateUsed(world, office, motionId);
			message = failure;
			return false;
		}
		MarkCouncilMandateUsed(world, office, motionId);
		message = "The approved budget transfer has been entered.";
		return true;
	}
}
