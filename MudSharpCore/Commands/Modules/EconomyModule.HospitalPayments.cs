#nullable enable

using MudSharp.Economy;
using MudSharp.Economy.Banking;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Hospitals;
using MudSharp.Economy.Lending;
using MudSharp.GameItems;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	internal sealed record HospitalBankQuote(long AccountId, decimal Fee);

	private sealed record HospitalCharge(decimal AmountPaid, decimal DebtCharged, Action Settle)
	{
		public static HospitalCharge Free { get; } = new(0M, 0M, () => { });
	}

	private static bool TryQuoteHospitalCard(ICharacter actor, IHospital hospital, HospitalPaymentSelection payment,
		decimal amount, out string error)
	{
		var card = payment.PaymentItem;
		if (card is null || card.Parent.Deleted || card.Parent.Destroyed ||
		    !actor.Body.ExternalItems.RecursiveGetItems<IBankPaymentItem>(true).Any(x => ReferenceEquals(x, card)))
		{
			error = "You must be carrying the selected bank payment item and able to reach it.";
			return false;
		}

		if (card.BankAccount is not { } account || !account.IsAuthorisedPaymentItem(card) ||
		    payment.BankQuote is { } quote && quote.AccountId != account.Id)
		{
			error = "That payment item is no longer authorised for the original account.";
			return false;
		}

		if (account.Currency != hospital.Currency)
		{
			error = "That payment item is for the wrong currency.";
			return false;
		}

		var recipient = hospital.BankAccount;
		if (recipient is not null && (recipient.AccountStatus != BankAccountStatus.Active ||
		    recipient.Currency != hospital.Currency || recipient.Id == account.Id))
		{
			error = "The hospital's bank account cannot receive that payment.";
			return false;
		}

		var withdrawal = account.CanWithdraw(amount, recipient?.Bank.Id == account.Bank.Id);
		if (!withdrawal.Truth)
		{
			error = withdrawal.Error;
			return false;
		}

		var fee = account.BankAccountType.QuoteTransactionWithdrawalFees(account, amount);
		if (payment.BankQuote is { } original && original.Fee != fee)
		{
			error = "The bank fee has changed. Make a fresh request to review the new fee.";
			return false;
		}

		payment.BankQuote = new HospitalBankQuote(account.Id, fee);
		error = string.Empty;
		return true;
	}

	private static string HospitalBankFee(IHospital hospital, HospitalPaymentSelection payment) =>
		payment.BankQuote is { Fee: > 0M } quote
			? $" Additional bank fees are {hospital.Currency.Describe(quote.Fee, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}."
			: string.Empty;

	private static bool TryPrepareHospitalCharge(ICharacter actor, IHospital hospital, IHospitalService service,
		HospitalPaymentSelection payment, ICharacter patient, out HospitalCharge charge, out string error)
	{
		charge = HospitalCharge.Free;
		error = string.Empty;
		if (payment.Method is HospitalPaymentMethod.DonorPayout or HospitalPaymentMethod.Waived)
		{
			return true;
		}

		var usage = HospitalServiceBilling.IsUsageBilledServiceType(service.ServiceType);
		var amount = service.Price;
		if (!usage && amount <= 0M)
		{
			return true;
		}

		var reference = $"Hospital service {service.Name}";
		if (payment.Method != HospitalPaymentMethod.Debt)
		{
			return TryPrepareHospitalTender(actor, hospital, amount, payment, reference, out charge, out error);
		}

		if (!service.AllowDebt)
		{
			error = $"{service.Name.ColourName()} cannot be charged to medical debt.";
			return false;
		}

		var account = hospital.DebtAccountFor(patient, false);
		if (usage)
		{
			if (account?.IsSuspended == true)
			{
				error = $"The hospital debt account for {account.PatientName.ColourName()} is suspended.";
				return false;
			}

			// Each component validates and charges the patient's account when work begins.
			return true;
		}

		if (account is null && amount > hospital.DefaultMaximumDebt)
		{
			error = "That would exceed the hospital's debt limit for a new patient.";
			return false;
		}

		if (account is not null && !account.CanCharge(amount, out error))
		{
			return false;
		}

		charge = new HospitalCharge(0M, amount,
			() => (account ?? hospital.DebtAccountFor(patient, true)!).Charge(amount, reference));
		return true;
	}

	private static bool TryPrepareHospitalTender(ICharacter actor, IHospital hospital, decimal amount,
		HospitalPaymentSelection payment, string reference, out HospitalCharge charge, out string error)
	{
		charge = HospitalCharge.Free;
		if (payment.Method == HospitalPaymentMethod.Cash)
		{
			return TryPrepareHospitalCash(actor, hospital, amount, reference, out charge, out error);
		}

		if (payment.Method != HospitalPaymentMethod.BankPaymentItem)
		{
			error = "You must pay hospital account balances with cash or a bank payment item.";
			return false;
		}

		if (!TryQuoteHospitalCard(actor, hospital, payment, amount, out error))
		{
			return false;
		}

		var card = payment.PaymentItem!;
		var account = card.BankAccount;
		charge = new HospitalCharge(amount, 0M, () =>
		{
			account.WithdrawFromTransaction(amount, reference);
			LoanService.AdjustReserves(account.Bank, hospital.Currency, -amount);
			VirtualCashLedger.CreditBankOrVirtual(hospital, hospital.Currency, amount, actor, actor, "BankPaymentItem",
				reference, hospital.BankAccount, hospital.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime);
			if (card.CurrentUsesRemaining > 0)
			{
				card.CurrentUsesRemaining--;
			}
		});
		return true;
	}

	private static bool TryPrepareHospitalCash(ICharacter actor, IHospital hospital, decimal amount, string reference,
		out HospitalCharge charge, out string error)
	{
		charge = HospitalCharge.Free;
		var currency = hospital.Currency;
		var available = actor.Body.ExternalItems.RecursiveGetItems<ICurrencyPile>(true)
		                     .Where(x => x.Currency == currency && !SpellOwnedItemValuePolicy.ContainsTemporaryValue(x.Parent))
		                     .ToList();
		var selection = currency.FindCurrency(available, amount);
		var tender = selection.Sum(x => x.Value.Sum(y => y.Value * y.Key.Value));
		if (tender < amount)
		{
			error = $"You do not have {currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} in accessible cash.";
			return false;
		}

		Dictionary<ICoin, int> change = [];
		if (tender > amount)
		{
			change = currency.FindCoinsForAmount(tender - amount, out var exact);
			if (!exact)
			{
				error = "The hospital cannot make exact change. Offer different coins or use a bank payment item.";
				return false;
			}
		}

		error = string.Empty;
		charge = new HospitalCharge(amount, 0M, () =>
		{
			LoanService.ApplyCashTender(actor, currency, available, selection, change);
			VirtualCashLedger.Credit(hospital, currency, amount, actor, actor, "Cash", reference,
				hospital.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime);
		});
		return true;
	}
}
