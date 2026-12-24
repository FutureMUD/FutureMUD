using MudSharp.Economy.Currency;
using MudSharp.Database;
using MudSharp.Framework.Save;
using MudSharp.Models;

namespace MudSharp.Economy.Tax;

public abstract class SalesTaxBase : SaveableItem, ISalesTax
{
    protected IEconomicZone EconomicZone { get; set; }

    public decimal MinimumTax { get; private set; }
    public decimal TaxIncrement { get; private set; }
    public decimal MinimumPrice { get; private set; }
    public decimal Rate { get; protected set; }
    public List<ITag> ExemptTags { get; } = new();

    protected SalesTaxBase(Models.EconomicZoneTax tax, IEconomicZone zone)
    {
        Gameworld = zone.Gameworld;
        EconomicZone = zone;
        ApplicabilityProg = Gameworld.FutureProgs.Get(tax.MerchandiseFilterProgId ?? 0);
        _id = tax.Id;
        _name = tax.Name;
        MerchantDescription = tax.MerchantDescription;
        var definition = XElement.Parse(tax.Definition);
        Rate = (decimal)definition.Element("Rate");
        MinimumTax = (decimal?)definition.Element("MinimumTax") ?? 0M;
        TaxIncrement = (decimal?)definition.Element("TaxIncrement") ?? 0M;
        MinimumPrice = (decimal?)definition.Element("MinimumPrice") ?? 0M;
        foreach (var element in definition.Element("ExemptTags").Elements())
        {
            ExemptTags.Add(Gameworld.Tags.Get((long)element));
        }
    }

    protected SalesTaxBase(string name, IEconomicZone zone, string defaultDefinition, string type)
    {
        Gameworld = zone.Gameworld;
        EconomicZone = zone;
        _name = name;
        MerchantDescription = "An undescribed tax";
        using (new FMDB())
        {
            EconomicZoneTax dbitem = new()
            {
                Name = name,
                MerchantDescription = MerchantDescription,
                EconomicZoneId = zone.Id,
                TaxType = type,
                Definition = defaultDefinition
            };
            FMDB.Context.EconomicZoneTaxes.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    public override void Save()
    {
        var dbitem = FMDB.Context.EconomicZoneTaxes.Find(Id);
        dbitem.Name = Name;
        dbitem.MerchantDescription = MerchantDescription;
        dbitem.MerchandiseFilterProgId = ApplicabilityProg?.Id;
        dbitem.Definition = new XElement("Tax", new XElement("Rate", Rate),
            new XElement("MinimumTax", MinimumTax), new XElement("TaxIncrement", TaxIncrement),
            new XElement("MinimumPrice", MinimumPrice),
            new XElement("ExemptTags", ExemptTags.Select(tag => new XElement("Tag", tag.Id)))).ToString();
        Changed = false;
    }

    #region Overrides of FrameworkItem

    public sealed override string FrameworkItemType => "Tax";

    #endregion

    #region Implementation of IEditableItem

    protected virtual string HelpText =>
        @"You can use the following options with this building command:

	#3show#0 - displays the current tax and its limits
	#3name <name>#0 - sets the name of the tax
	#3description <description>#0 - sets the description of the tax
	#3minimum <amount|off>#0 - minimum positive tax per sale line
	#3increment <amount|off>#0 - round this line's tax to the nearest multiple
	#3threshold <amount|off>#0 - exempt lines priced below this pretax amount
	#3prog <which>#0 - sets the prog that controls whether this tax applies";

    public virtual bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "show":
                actor.OutputHandler.Send(Show(actor));
                return true;
            case "name":
                return BuildingCommandName(actor, command);
            case "description":
            case "desc":
                return BuildingCommandDescription(actor, command);
            case "minimum":
            case "increment":
            case "threshold":
                return BuildingCommandLimit(actor, command.Last.ToLowerInvariant(), command.SafeRemainingArgument);
            case "prog":
                return BuildingCommandProg(actor, command);
        }

        actor.OutputHandler.Send(HelpText.SubstituteANSIColour());
        return false;
    }

    private string DescribeLimit(decimal value) => value == 0M
        ? "Off".ColourCommand()
        : EconomicZone.Currency.Describe(value, CurrencyDescriptionPatternType.ShortDecimal).ColourValue();

    protected string DescribeLimits() =>
        $"Minimum tax: {DescribeLimit(MinimumTax)}\nTax increment: {DescribeLimit(TaxIncrement)}\nPretax threshold: {DescribeLimit(MinimumPrice)}";

    private bool BuildingCommandLimit(ICharacter actor, string setting, string input)
    {
        var amount = 0M;
        if (!input.EqualTo("off"))
        {
            var currency = EconomicZone.Currency;
            amount = currency.GetBaseCurrency(input, out var success);
            var coin = ShopSaleTerms.ChangeIncrement(currency);
            if (!success || amount <= 0M || coin > 0M && amount % coin != 0M)
            {
                actor.OutputHandler.Send($"Enter a positive amount in whole change coins of {currency.Name.ColourName()} or {"off".ColourCommand()}.");
                return false;
            }
        }

        switch (setting)
        {
            case "minimum": MinimumTax = amount; break;
            case "increment": TaxIncrement = amount; break;
            case "threshold": MinimumPrice = amount; break;
        }

        Changed = true;
        actor.OutputHandler.Send($"Updated {Name.ColourName()}.\n{DescribeLimits()}");
        return true;
    }

    private bool BuildingCommandDescription(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What description do you want to give to this tax?");
            return false;
        }

        MerchantDescription = command.SafeRemainingArgument;
        actor.OutputHandler.Send(
            $"You changed the description of the {_name.ColourName()} sales tax to {MerchantDescription.ColourCommand()}.");
        Changed = true;
        return true;
    }

    private bool BuildingCommandName(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What new name do you want to give to this tax?");
            return false;
        }

        string name = command.SafeRemainingArgument;
        if (EconomicZone.SalesTaxes.Any(x => x.Name.EqualTo(name)))
        {
            actor.OutputHandler.Send(
                $"The {EconomicZone.Name.ColourName()} economic zone already has a sales tax with that name. Names must be unique.");
            return false;
        }

        actor.OutputHandler.Send($"You rename the sales tax from {_name.ColourName()} to {name.ColourName()}.");
        _name = name;
        Changed = true;
        return true;
    }

    private bool BuildingCommandProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What prog do you want to set as the filter prog for this sales tax?");
            return false;
        }

        IFutureProg prog = long.TryParse(command.SafeRemainingArgument, out long value)
            ? Gameworld.FutureProgs.Get(value)
            : Gameworld.FutureProgs.GetByName(command.SafeRemainingArgument);
        if (prog == null)
        {
            actor.OutputHandler.Send("There is no such prog.");
            return false;
        }

        if (!prog.ReturnType.CompatibleWith(ProgVariableTypes.Boolean))
        {
            actor.OutputHandler.Send(
                $"You must supply a prog that returns boolean whereas {prog.MXPClickableFunctionName()} returns {prog.ReturnType.Describe().ColourValue()}.");
            return false;
        }

        if (!prog.MatchesParameters(new List<ProgVariableTypes> { ProgVariableTypes.Merchandise }) &&
            !prog.MatchesParameters(new List<ProgVariableTypes>
                { ProgVariableTypes.Merchandise, ProgVariableTypes.Character }))
        {
            actor.OutputHandler.Send(
                $"You must supply a prog that accepts either a single merchandise parameter or a merchandise and a character parameter, while {prog.MXPClickableFunctionName()} does not.");
            return false;
        }

        ApplicabilityProg = prog;
        Changed = true;
        actor.OutputHandler.Send(
            $"The {Name.ColourName()} sales tax will now use the {prog.MXPClickableFunctionNameWithId()} prog to deteremine its applicability at point of sale.");
        return true;
    }

    public abstract string Show(ICharacter actor);

    #endregion

    #region Implementation of ISalesTax

    public string MerchantDescription { get; private set; }
    public IFutureProg ApplicabilityProg { get; private set; }
    public abstract bool Applies(IMerchandise merchandise, ICharacter purchaser);
    public abstract decimal TaxValue(IMerchandise merchandise, ICharacter purchaser);
    public abstract decimal TaxValue(IMerchandise merchandise, ICharacter purchaser, decimal saleValue);

    public void Delete()
    {
        Gameworld.SaveManager.Abort(this);
        if (_id != 0)
        {
            using (new FMDB())
            {
                Gameworld.SaveManager.Flush();
                EconomicZoneTax dbitem = FMDB.Context.EconomicZoneTaxes.Find(Id);
                if (dbitem != null)
                {
                    FMDB.Context.EconomicZoneTaxes.Remove(dbitem);
                    FMDB.Context.SaveChanges();
                }
            }
        }
    }

    #endregion
}
