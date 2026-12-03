#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using MudSharp.Character;
using MudSharp.Economy.Currency;

namespace MudSharp.Economy;

public static class IncomeTaxCalculation
{
	public static decimal CalculateWithholding(IEnumerable<IIncomeTax> taxes, ICharacter? earner, IncomeType type,
		decimal grossIncome)
	{
		if (grossIncome <= 0.0M)
		{
			return 0.0M;
		}

		var applicableRate = taxes
			.Where(x => x.Applies(earner!, type))
			.Sum(x => Math.Clamp(x.Rate, 0.0M, 1.0M));
		return grossIncome * Math.Min(1.0M, applicableRate);
	}

	/// <summary>Keep a cash wage payable in the mint's change denominations. Bank pay uses the full assessment.</summary>
	public static decimal WithholdingForCash(ICurrency currency, decimal gross, decimal assessed)
	{
		if (assessed <= 0M || assessed >= gross) return Math.Clamp(assessed, 0M, gross);
		var net = gross - assessed;
		var coins = currency.FindCoinsForAmount(net, out var exact);
		if (exact) return assessed;

		var smallest = currency.Coins.Where(x => x.UseForChange && x.Value > 0M)
			.Select(x => x.Value).DefaultIfEmpty(0M).Min();
		if (smallest == 0M) return 0M;
		var roundedNet = coins.Sum(x => x.Key.Value * x.Value) + smallest;
		if (roundedNet >= gross) return 0M;
		currency.FindCoinsForAmount(roundedNet, out exact);
		return exact ? gross - roundedNet : 0M;
	}
}
