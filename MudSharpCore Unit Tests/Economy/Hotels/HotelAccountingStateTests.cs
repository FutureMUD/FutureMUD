using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Economy.Hotels;
using MudSharp.Economy.Tax;

namespace MudSharp_Unit_Tests.Economy.Hotels;

[TestClass]
public class HotelAccountingStateTests
{
	[TestMethod]
	public void PeriodClose_UsesOnlyNewlyEarnedRentAfterActivationAndSurvivesReload()
	{
		var state = new HotelAccountingState();
		Assert.AreEqual(25M, state.Accrue("room", 100M, 2, 4, exemptTicks: 1));
		Assert.AreEqual(0M, state.Accrue("room", 100M, 2, 4, exemptTicks: 1));
		Assert.AreEqual((25M, 15M), state.Assess(42, 10M));
		var restored = HotelAccountingState.FromXml(state.ToXml());
		Assert.AreEqual(50M, restored.Accrue("room", 100M, 8, 4, exemptTicks: 1));
		Assert.AreEqual((0M, 0M), restored.Assess(42, 10M));
		Assert.AreEqual((50M, 50M), restored.Assess(43, 0M));
		Assert.AreEqual(0M, restored.Accrue("room", 100M, 8, 4, exemptTicks: 2));
	}

	[TestMethod]
	public void TaxCalculation_OnlyAssessesPositiveOperatingProfit()
	{
		Assert.AreEqual(15M, HotelProfitTaxCalculation.Calculate(100M, 50M, 0.30M));
		Assert.AreEqual(0M, HotelProfitTaxCalculation.Calculate(100M, 110M, 0.30M));
	}

	[TestMethod]
	public void XmlLoad_PreservesValidPeriodAndRentalWatermarksAlongsideInvalidRentalEntry()
	{
		const string xml = "<HotelAccounting><LastAssessedPeriodId>73</LastAssessedPeriodId><EarnedRoomRevenue>12.50</EarnedRoomRevenue><RecognisedRentals><Rental Key='good' Amount='20.00'/><Rental Key='bad' Amount='broken'/></RecognisedRentals></HotelAccounting>";
		var state = HotelAccountingState.FromXml(xml);
		Assert.AreEqual(5.00M, state.Accrue("good", 100.00M, 1, 4));
		Assert.IsTrue(state.ToXml().Contains("LastAssessedPeriodId>73</LastAssessedPeriodId>"));
		Assert.AreEqual(17.50M, state.Assess(74, 0.00M).EarnedRevenue);
	}
}
