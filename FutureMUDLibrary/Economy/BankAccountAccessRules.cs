#nullable enable

using System;
using MudSharp.Character;
using MudSharp.Economy.Currency;

namespace MudSharp.Economy;

public static class BankAccountAccessRules
{
	/// <summary>Checks an external payment settled from the bank's reserves in the billed currency.</summary>
	public static (bool Truth, string Error) CanPayFromReserves(this IBankAccount account, ICurrency currency, decimal amount)
	{
		return account.Currency == currency
			? account.CanWithdraw(amount, false)
			: (false, "The paying account must use the currency of the charge.");
	}

	public static bool CanPerform(IBankAccount account, ICharacter actor, string operation) =>
		account.IsAuthorisedAccountUser(actor) ||
		operation.Equals("deposit", StringComparison.OrdinalIgnoreCase) && account.IsAuthorisedAccountDepositor(actor);
}
