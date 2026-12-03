using MudSharp.Economy.Property;
using MudSharp.Framework.Save;

namespace MudSharp.Economy;

public interface IHotelProfitTax : IHotelTax
{
	MudSharp.TimeAndDate.MudDateTime EffectiveFrom { get; }
	bool AppliesInPeriod(IFinancialPeriod period);
	bool AppliesToHotel(IProperty property);
	decimal TaxValueOnProfit(IProperty property, decimal earnedRoomRevenue, decimal eligiblePaidExpenses);
}
