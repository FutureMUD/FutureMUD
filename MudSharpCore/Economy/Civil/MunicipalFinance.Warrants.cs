#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MudSharp.Character;
using MudSharp.Economy.Lending;
using MudSharp.Framework;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	// A saved resolution and a newly calculated period are different objects.
	// Compare the resolution to the inclusive start of the current pay period.
	private static bool CurrentFinanceMandate(IFuturemud world, CouncilMotion motion, MudDateTime start, MudDateTime now)
	{
		return motion.Status == CouncilMotionStatus.Passed && !motion.Executed &&
		       !string.IsNullOrEmpty(motion.ResolvedAt) &&
		       MudDateTime.TryParseStored(motion.ResolvedAt, world, out var resolved, out _) &&
		       resolved.Date is not null && resolved.Calendar?.Id == now.Calendar?.Id &&
		       resolved.Clock?.Id == now.Clock?.Id && resolved >= start && resolved <= now;
	}

	private static void ExecuteStaffFinanceWarrants(IFuturemud world, Municipality office)
	{
		var custodian = AtPost(world, office, office.Finance.CustodianDutyKey);
		if (custodian is null || !Officer(custodian, office.Finance.WarrantAppointmentId)) return;
		var now = Date(world, office);
		var start = FinancePeriod(office, now);
		var mandates = CouncilMotions(world, office)
			.Where(x => x.Kind is "budget" or "reserve" or "levy")
			.Where(x => CurrentFinanceMandate(world, x, start, now))
			.OrderBy(x => x.Id)
			.ToArray();
		foreach (var motion in mandates)
		{
			var settled = motion.Kind == "budget"
				? ExecuteBudgetWarrant(custodian, office, motion.Reference, out _)
				: ExecuteFinanceWarrant(custodian, office, motion.Kind, motion.Reference, out _);
			if (settled)
			{
				Notice(world, office, $"Council {motion.Kind} warrant {motion.Reference} has been entered.");
			}
		}
	}

	private static bool ParseWarrant(string kind, string reference, out long source, out long target, out decimal amount)
	{
		source = target = 0;
		amount = 0;
		var parts = reference.Split(':');
		if (kind == "reserve" && parts.Length == 3)
		{
			if (!long.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out source) || source <= 0)
				return false;
		}
		else if (kind != "levy" || parts.Length != 2) return false;

		var offset = kind == "reserve" ? 1 : 0;
		if (!long.TryParse(parts[offset], NumberStyles.None, CultureInfo.InvariantCulture, out target) || target <= 0 ||
		    !decimal.TryParse(parts[offset + 1], NumberStyles.None, CultureInfo.InvariantCulture, out amount) || amount <= 0)
			return false;
		var canonical = kind == "reserve"
			? FormattableString.Invariant($"{source}:{target}:{amount:0}")
			: FormattableString.Invariant($"{target}:{amount:0}");
		return reference == canonical;
	}

	private static bool ExecuteFinanceWarrant(ICharacter actor, Municipality office, string kind, string reference,
		out string message)
	{
		message = "";
		var world = actor.Gameworld;
		if (office.Finance.WarrantAppointmentId <= 0 || !Officer(actor, office.Finance.WarrantAppointmentId))
		{
			message = "Only the appointed treasury custodian may execute a finance warrant.";
			return false;
		}
		if (!ParseWarrant(kind, reference, out var source, out var target, out var amount) ||
		    FinanceAccount(office, target) == 0 || kind == "reserve" &&
		    (FinanceAccount(office, source) == 0 || source == target))
		{
			message = "Use the exact institutional account reference and base-unit amount from the motion.";
			return false;
		}
		if (!CouncilMandate(world, office, kind, reference, out var motionId))
		{
			message = "No unused council mandate authorises that exact warrant.";
			return false;
		}

		var book = FinanceBook(world, office);
		if (book is null || !book.Commissioned)
		{
			message = "The municipal treasury is not commissioned.";
			return false;
		}
		if (book.Warrants.ContainsKey(motionId))
		{
			MarkCouncilMandateUsed(world, office, motionId);
			message = "This warrant has already been executed.";
			return false;
		}
		var period = FinancePeriod(office, Date(world, office)).GetDateTimeString();
		if (book.PeriodStart != period)
		{
			message = "The monthly review must finish first.";
			return false;
		}

		string failure = "";
		bool Execute()
		{
			var accounts = FinanceAccounts(world, office);
			var clans = new[] { office.LordshipClanId, office.CivicClanId, office.CourtClanId };
			var targetIndex = Array.IndexOf(clans, target);
			if (kind == "reserve")
			{
				var sourceIndex = Array.IndexOf(clans, source);
				var sourceId = accounts[sourceIndex].Id;
				var protectedAmount = Math.Max(FinanceHeld(office, book, sourceId), ProtectedBalance(office, sourceId));
				if (amount > office.Finance.ReserveTransferCap - book.PeriodReserveTransfers ||
				    amount > accounts[sourceIndex].CurrentBalance - protectedAmount)
				{
					failure = "The transfer exceeds the uncommitted balance or the period's warrant limit.";
					return false;
				}
				TransferFinance(world, accounts[sourceIndex], accounts[targetIndex], amount,
					"Council reserve warrant " + reference);
				book = book with { PeriodReserveTransfers = book.PeriodReserveTransfers + amount };
			}
			else
			{
				SyncTaxReceipts(world, office);
				book = FinanceBook(world, office)!;
				var ceiling = decimal.Floor(office.Finance.VirtualTaxableTurnover * office.Finance.VirtualTaxRate);
				var needs = FinanceNeeds(office, book, accounts, period);
				var zone = world.EconomicZones.Get(office.ZoneId) ??
				           throw new InvalidOperationException("The municipal economic zone is missing.");
				var real = decimal.Floor(Math.Min(amount, Math.Min(Math.Max(0M, book.UnallocatedRealTax),
					Math.Max(0M, zone.TotalRevenueHeld))));
				var virtualTax = amount - real;
				if (amount > office.Finance.LevyCap - book.PeriodLevy || amount > needs[targetIndex] ||
				    virtualTax > VirtualTaxFor(ceiling, book.PeriodMeasuredTax, book.PeriodVirtualTax, virtualTax))
				{
					failure = "A levy requires a real shortfall and sufficient remaining tax headroom within the warrant limit.";
					return false;
				}
				var allocation = new decimal[accounts.Length];
				allocation[targetIndex] = amount;
				MoveTaxToTreasuries(world, office, zone, accounts, allocation, virtualTax, "MunicipalLevy");
				book = book with
				{
					PeriodLevy = book.PeriodLevy + amount,
					PeriodRealTax = book.PeriodRealTax + real,
					PeriodVirtualTax = book.PeriodVirtualTax + virtualTax,
					UnallocatedRealTax = Math.Max(0M, book.UnallocatedRealTax - real)
				};
			}

			var receipts = new Dictionary<long, MunicipalWarrantReceipt>(book.Warrants)
			{
				[motionId] = new(motionId, kind, reference, source, target, amount, period)
			};
			SaveFinance(world, office, book with { Warrants = receipts });
			return true;
		}

		bool result;
		try
		{
			result = LoanService.GuardedTransaction(world, Execute, _ =>
				FreshFinance(world, office)
					?.Warrants.ContainsKey(motionId) == true);
		}
		catch (Exception ex) when (LoanService.IsDatabaseFailure(ex))
		{
			message = "The warrant could not be settled. Check the account before retrying.";
			return false;
		}
		if (!result) { message = failure; return false; }
		MarkCouncilMandateUsed(world, office, motionId);
		message = "The council warrant has been entered and settled.";
		return true;
	}
}
