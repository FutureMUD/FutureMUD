using MudSharp.Database;
using MudSharp.Models;

namespace MudSharp.Economy.Tax;

/// <summary>A zone policy that withholds a percentage from salary payments when they are paid.</summary>
public sealed class SalaryWithholdingTax : ProfitTaxBase, IIncomeTax
{
	public static void RegisterFactory() => TaxFactory.RegisterIncomeTax("salarywithholding",
		(row, zone) => new SalaryWithholdingTax(row, zone),
		(name, zone) => new SalaryWithholdingTax(name, zone));

	private SalaryWithholdingTax(EconomicZoneTax row, IEconomicZone zone) : base(row, zone)
	{
		Rate = (decimal?)XElement.Parse(row.Definition).Element("Rate") ?? 0.0M;
	}

	private SalaryWithholdingTax(string name, IEconomicZone zone) : base(name, zone,
		"<Tax><Rate>0</Rate></Tax>", "salarywithholding")
	{
	}

	public decimal Rate { get; private set; }
	protected override string SubtypeHelp => "RATE <percentage> sets the percentage withheld from paid salaries.";
	public bool Applies(ICharacter actor, IncomeType type) => type == IncomeType.SalariesPaid;
	public override decimal TaxValue(IShop shop, decimal grossProfit, decimal netProfit) => 0.0M;
	public override string Show(ICharacter actor) =>
		$"{Name.ColourName()} withholds {Rate.ToString("P2", actor)} from salary payments in {EconomicZone.Name.ColourName()}.";

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		if (command.PeekSpeech().EqualTo("prog"))
		{
			actor.OutputHandler.Send("Salary withholding currently applies to all salary income in the zone; a recipient filter is not supported.");
			return false;
		}

		if (!command.PeekSpeech().EqualTo("rate")) return base.BuildingCommand(actor, command);
		command.PopSpeech();
		if (!command.SafeRemainingArgument.TryParsePercentageDecimal(actor.Account.Culture, out var rate) || rate < 0.0M ||
		    rate + EconomicZone.IncomeTaxes.OfType<SalaryWithholdingTax>().Where(x => x != this).Sum(x => x.Rate) > 1.0M)
		{
			actor.OutputHandler.Send("Combined salary withholding in this zone must be between 0% and 100%.");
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
		row.Definition = new XElement("Tax", new XElement("Rate", Rate)).ToString();
		Changed = false;
	}
}
