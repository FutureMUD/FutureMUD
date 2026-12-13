using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using MudSharp.Economy.Currency;
using MudSharp.Character;
using MudSharp.Economy;

namespace FutureMUDLibraryUnitTests;

[TestClass]
public class IncomeTaxCalculationTests
{
	[TestMethod]
	public void CalculateWithholding_MultipleApplicablePoliciesWithholdsFromGrossOnce()
	{
		var earner = new Mock<ICharacter>().Object;
		var taxOne = Tax(0.10M, applies: true);
		var taxTwo = Tax(0.10M, applies: true);

		Assert.AreEqual(2.00M,
			IncomeTaxCalculation.CalculateWithholding([taxOne, taxTwo], earner, IncomeType.SalariesPaid, 10.00M));
	}

	[TestMethod]
	public void CalculateWithholding_NoMatchingPolicyOrNonpositiveIncomeWithholdsNothing()
	{
		var earner = new Mock<ICharacter>().Object;
		var tax = Tax(0.25M, applies: false);

		Assert.AreEqual(0.0M,
			IncomeTaxCalculation.CalculateWithholding([tax], earner, IncomeType.SalariesPaid, 10.00M));
		Assert.AreEqual(0.0M,
			IncomeTaxCalculation.CalculateWithholding([tax], earner, IncomeType.SalariesPaid, -10.00M));
	}

	[TestMethod]
	public void CalculateWithholding_CombinedRatesCannotWithholdMoreThanGross()
	{
		var earner = new Mock<ICharacter>().Object;

		Assert.AreEqual(0.01M, IncomeTaxCalculation.CalculateWithholding(
			[Tax(0.80M, true), Tax(0.80M, true)], earner, IncomeType.SalariesPaid, 0.01M));
	}

	[TestMethod]
	public void CashWithholding_PreservesTheWholeWageWhenNoSmallerCoinExists()
	{
		var coin = Mock.Of<ICoin>(x => x.UseForChange && x.Value == 1M);
		var currency = new Mock<ICurrency>();
		currency.SetupGet(x => x.Coins).Returns([coin]);
		var exact = false;
		currency.Setup(x => x.FindCoinsForAmount(0.9M, out exact)).Returns(new Dictionary<ICoin, int>());
		var tax = IncomeTaxCalculation.CalculateWithholding([Tax(0.10M, true)], null, IncomeType.SalariesPaid, 1M);
		Assert.AreEqual(0.1M, tax);
		Assert.AreEqual(0M, IncomeTaxCalculation.WithholdingForCash(currency.Object, 1M, tax));
	}

	private static IIncomeTax Tax(decimal rate, bool applies)
	{
		var tax = new Mock<IIncomeTax>();
		tax.SetupGet(x => x.Rate).Returns(rate);
		tax.Setup(x => x.Applies(It.IsAny<ICharacter>(), It.IsAny<IncomeType>())).Returns(applies);
		return tax.Object;
	}
}
