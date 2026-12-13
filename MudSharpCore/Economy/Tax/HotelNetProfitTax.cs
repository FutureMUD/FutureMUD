using MudSharp.Database;
using MudSharp.Economy.Property;
using MudSharp.Models;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Tax;

/// <summary>Assesses an economic-zone rate against earned hotel room revenue after eligible paid expenses.</summary>
public sealed class HotelNetProfitTax : HotelTaxBase, IHotelProfitTax
{
	public static void RegisterFactory() => TaxFactory.RegisterHotelProfitTax("hotelnetprofit",
		(row, zone) => new HotelNetProfitTax(row, zone),
		(name, zone) => new HotelNetProfitTax(name, zone));

	private HotelNetProfitTax(EconomicZoneTax row, IEconomicZone zone) : base(row, zone)
	{
		var definition = XElement.Parse(row.Definition);
		Rate = (decimal?)definition.Element("Rate") ?? 0.0M;
		EffectiveFrom = MudDateTime.TryParse(definition.Element("EffectiveFrom")?.Value ?? string.Empty,
			zone.Gameworld, out var effectiveFrom)
			? effectiveFrom
			: zone.CurrentFinancialPeriod.FinancialPeriodEndMUD;
	}

	private HotelNetProfitTax(string name, IEconomicZone zone) : base(name, zone,
		InitialDefinition(zone), "hotelnetprofit")
	{
		Rate = 0.1M;
		EffectiveFrom = zone.CurrentFinancialPeriod.FinancialPeriodEndMUD;
	}

	private static string InitialDefinition(IEconomicZone zone) => new XElement("Tax",
		new XElement("Rate", 0.1M),
		new XElement("EffectiveFrom", zone.CurrentFinancialPeriod.FinancialPeriodEndMUD.GetDateTimeString()))
		.ToString(SaveOptions.DisableFormatting);

	public decimal Rate { get; private set; }
	public MudDateTime EffectiveFrom { get; }
	public bool AppliesInPeriod(IFinancialPeriod period) => period.FinancialPeriodStartMUD >= EffectiveFrom;
	public bool AppliesToHotel(IProperty property) => true;
	public override decimal TaxValue(IProperty property, ICharacter patron, decimal rentalCharge) => 0.0M;
	public decimal TaxValueOnProfit(IProperty property, decimal earnedRoomRevenue, decimal eligiblePaidExpenses) =>
		HotelProfitTaxCalculation.Calculate(earnedRoomRevenue, eligiblePaidExpenses, Rate);

	public override string Show(ICharacter actor) =>
		$"{Name.ColourName()} assesses {Rate.ToString("P2", actor)} of hotel net operating profit in {EconomicZone.Name.ColourName()}, starting with the financial period beginning {EffectiveFrom.GetDateTimeString().ColourValue()}.";

	protected override string HelpText => $@"{base.HelpText}
	#3rate <%>#0 - sets the rate on earned room revenue less paid eligible operating expenses

This optional policy starts at the beginning of the next financial period after creation. Only paid expenses recorded by ROOMRENT EXPENSE are eligible. Room security deposits and room-rental taxes are excluded from earned room revenue.";

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		if (command.PeekSpeech().EqualTo("prog"))
		{
			actor.OutputHandler.Send("Hotel net profit taxes currently apply to all licensed hotels in the zone; a hotel or patron filter is not supported.");
			return false;
		}

		if (!command.PeekSpeech().EqualTo("rate")) return base.BuildingCommand(actor, command);
		command.PopSpeech();
		if (!command.SafeRemainingArgument.TryParsePercentageDecimal(actor.Account.Culture, out var rate) || rate < 0.0M ||
		    rate + EconomicZone.HotelProfitTaxes.OfType<HotelNetProfitTax>().Where(x => x != this).Sum(x => x.Rate) > 1.0M)
		{
			actor.OutputHandler.Send("Combined hotel net profit tax rates in this zone must be between 0% and 100%.");
			return false;
		}

		Rate = rate;
		Changed = true;
		actor.OutputHandler.Send(Show(actor));
		return true;
	}

	public override void Save()
	{
		var row = FMDB.Context.EconomicZoneTaxes.Find(Id)!;
		row.Name = Name;
		row.MerchantDescription = MerchantDescription;
		row.MerchandiseFilterProgId = null;
		row.Definition = new XElement("Tax", new XElement("Rate", Rate),
			new XElement("EffectiveFrom", EffectiveFrom.GetDateTimeString())).ToString();
		Changed = false;
	}
}

internal static class HotelProfitTaxCalculation
{
	public static decimal Calculate(decimal earnedRoomRevenue, decimal eligiblePaidExpenses, decimal rate)
	{
		return Math.Max(0.0M, earnedRoomRevenue - Math.Max(0.0M, eligiblePaidExpenses)) * Math.Clamp(rate, 0.0M, 1.0M);
	}
}
