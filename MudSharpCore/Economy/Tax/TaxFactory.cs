using JetBrains.Annotations;
using MudSharp.Models;
using System.Reflection;

namespace MudSharp.Economy.Tax;

public static class TaxFactory
{
    private static Dictionary<string, Func<EconomicZoneTax, IEconomicZone, ISalesTax>> _salesTaxTypes =
        new(StringComparer.InvariantCultureIgnoreCase);

    private static Dictionary<string, Func<EconomicZoneTax, IEconomicZone, IProfitTax>> _profitTaxTypes =
        new(StringComparer.InvariantCultureIgnoreCase);

    private static Dictionary<string, Func<EconomicZoneTax, IEconomicZone, IIncomeTax>> _incomeTaxTypes =
        new(StringComparer.InvariantCultureIgnoreCase);

    private static Dictionary<string, Func<string, IEconomicZone, IIncomeTax>> _incomeTaxBuilderInitialisers = new();

    private static Dictionary<string, Func<EconomicZoneTax, IEconomicZone, IHotelTax>> _hotelTaxTypes =
        new(StringComparer.InvariantCultureIgnoreCase);

    private static Dictionary<string, Func<EconomicZoneTax, IEconomicZone, IHotelProfitTax>> _hotelProfitTaxTypes =
        new(StringComparer.InvariantCultureIgnoreCase);

    private static Dictionary<string, Func<string, IEconomicZone, IHotelProfitTax>> _hotelProfitTaxBuilderInitialisers = new();

    private static Dictionary<string, Func<string, IEconomicZone, ISalesTax>> _salesTaxBuilderInitialisers = new();
    private static Dictionary<string, Func<string, IEconomicZone, IProfitTax>> _profitTaxBuilderInitialisers = new();
    private static Dictionary<string, Func<string, IEconomicZone, IHotelTax>> _hotelTaxBuilderInitialisers = new();


    public static void RegisterSalesTax(string typeName,
        Func<EconomicZoneTax, IEconomicZone, ISalesTax> constructor,
        Func<string, IEconomicZone, ISalesTax> builderConstructor)
    {
        _salesTaxTypes[typeName] = constructor;
        _salesTaxBuilderInitialisers[typeName] = builderConstructor;
    }

    public static void RegisterProfitTax(string typeName,
        Func<EconomicZoneTax, IEconomicZone, IProfitTax> constructor,
        Func<string, IEconomicZone, IProfitTax> builderConstructor)
    {
        _profitTaxTypes[typeName] = constructor;
        _profitTaxBuilderInitialisers[typeName] = builderConstructor;
    }

    public static void RegisterHotelTax(string typeName,
        Func<EconomicZoneTax, IEconomicZone, IHotelTax> constructor,
        Func<string, IEconomicZone, IHotelTax> builderConstructor)
    {
        _hotelTaxTypes[typeName] = constructor;
        _hotelTaxBuilderInitialisers[typeName] = builderConstructor;
    }

    public static void RegisterIncomeTax(string typeName,
        Func<EconomicZoneTax, IEconomicZone, IIncomeTax> constructor,
        Func<string, IEconomicZone, IIncomeTax> builderConstructor)
    {
        _incomeTaxTypes[typeName] = constructor;
        _incomeTaxBuilderInitialisers[typeName] = builderConstructor;
    }

    public static void RegisterHotelProfitTax(string typeName,
		Func<EconomicZoneTax, IEconomicZone, IHotelProfitTax> constructor,
		Func<string, IEconomicZone, IHotelProfitTax> builderConstructor)
	{
		_hotelProfitTaxTypes[typeName] = constructor;
		_hotelProfitTaxBuilderInitialisers[typeName] = builderConstructor;
	}

    private static bool _initialised = false;

    private static void RegisterAllTaxes()
    {
        foreach (var type in Futuremud.GetAllTypes().Where(x => !x.IsAbstract &&
                     (typeof(ISalesTax).IsAssignableFrom(x) || typeof(IProfitTax).IsAssignableFrom(x) ||
                      typeof(IHotelTax).IsAssignableFrom(x) || typeof(IIncomeTax).IsAssignableFrom(x) ||
                      typeof(IHotelProfitTax).IsAssignableFrom(x))))
        {
            type.GetMethod("RegisterFactory", BindingFlags.Public | BindingFlags.Static)?.Invoke(null, null);
        }

        _initialised = true;
    }

    [CanBeNull]
    public static ISalesTax LoadSalesTax(EconomicZoneTax tax, IEconomicZone zone)
    {
        if (!_initialised)
        {
            RegisterAllTaxes();
        }

        if (_salesTaxTypes.ContainsKey(tax.TaxType))
        {
            return _salesTaxTypes[tax.TaxType](tax, zone);
        }

        return null;
    }

    [CanBeNull]
    public static IProfitTax LoadProfitTax(EconomicZoneTax tax, IEconomicZone zone)
    {
        if (!_initialised)
        {
            RegisterAllTaxes();
        }

        if (_profitTaxTypes.ContainsKey(tax.TaxType))
        {
            return _profitTaxTypes[tax.TaxType](tax, zone);
        }

        return null;
    }

    [CanBeNull]
    public static IHotelTax LoadHotelTax(EconomicZoneTax tax, IEconomicZone zone)
    {
        if (!_initialised)
        {
            RegisterAllTaxes();
        }

        if (_hotelTaxTypes.ContainsKey(tax.TaxType))
        {
            return _hotelTaxTypes[tax.TaxType](tax, zone);
        }

        return null;
    }

    [CanBeNull]
    public static IIncomeTax LoadIncomeTax(EconomicZoneTax tax, IEconomicZone zone)
    {
        if (!_initialised) RegisterAllTaxes();
        return _incomeTaxTypes.TryGetValue(tax.TaxType, out var factory) ? factory(tax, zone) : null;
    }

    public static IIncomeTax CreateIncomeTax(string type, string name, IEconomicZone zone)
    {
        if (!_initialised) RegisterAllTaxes();
        return _incomeTaxBuilderInitialisers.TryGetValue(type, out var factory) ? factory(name, zone) : null;
    }

    public static bool IsIncomeTax(EconomicZoneTax tax)
    {
        if (!_initialised) RegisterAllTaxes();
        return _incomeTaxTypes.ContainsKey(tax.TaxType);
    }

    public static IEnumerable<string> IncomeTaxes
    {
        get
        {
            if (!_initialised) RegisterAllTaxes();
            return _incomeTaxTypes.Keys.ToList();
        }
    }

	[CanBeNull]
	public static IHotelProfitTax LoadHotelProfitTax(EconomicZoneTax tax, IEconomicZone zone)
	{
		if (!_initialised) RegisterAllTaxes();
		return _hotelProfitTaxTypes.TryGetValue(tax.TaxType, out var factory) ? factory(tax, zone) : null;
	}

	public static IHotelProfitTax CreateHotelProfitTax(string type, string name, IEconomicZone zone)
	{
		if (!_initialised) RegisterAllTaxes();
		return _hotelProfitTaxBuilderInitialisers.TryGetValue(type, out var factory) ? factory(name, zone) : null;
	}

	public static bool IsHotelProfitTax(EconomicZoneTax tax)
	{
		if (!_initialised) RegisterAllTaxes();
		return _hotelProfitTaxTypes.ContainsKey(tax.TaxType);
	}

	public static IEnumerable<string> HotelProfitTaxes
	{
		get
		{
			if (!_initialised) RegisterAllTaxes();
			return _hotelProfitTaxTypes.Keys.ToList();
		}
	}

    [CanBeNull]
    public static ISalesTax CreateSalesTax(string type, string name, IEconomicZone zone)
    {
        if (!_initialised)
        {
            RegisterAllTaxes();
        }

        if (_salesTaxBuilderInitialisers.ContainsKey(type))
        {
            return _salesTaxBuilderInitialisers[type](name, zone);
        }

        return null;
    }

    [CanBeNull]
    public static IProfitTax CreateProfitTax(string type, string name, IEconomicZone zone)
    {
        if (!_initialised)
        {
            RegisterAllTaxes();
        }

        if (_profitTaxBuilderInitialisers.ContainsKey(type))
        {
            return _profitTaxBuilderInitialisers[type](name, zone);
        }

        return null;
    }

    [CanBeNull]
    public static IHotelTax CreateHotelTax(string type, string name, IEconomicZone zone)
    {
        if (!_initialised)
        {
            RegisterAllTaxes();
        }

        if (_hotelTaxBuilderInitialisers.ContainsKey(type))
        {
            return _hotelTaxBuilderInitialisers[type](name, zone);
        }

        return null;
    }

    public static bool IsSalesTax(EconomicZoneTax tax)
    {
        if (!_initialised)
        {
            RegisterAllTaxes();
        }

        return _salesTaxTypes.ContainsKey(tax.TaxType);
    }

    public static bool IsHotelTax(EconomicZoneTax tax)
    {
        if (!_initialised)
        {
            RegisterAllTaxes();
        }

        return _hotelTaxTypes.ContainsKey(tax.TaxType);
    }

    public static IEnumerable<string> SalesTaxes
    {
        get
        {
            if (!_initialised)
            {
                RegisterAllTaxes();
            }

            return _salesTaxTypes.Keys.ToList();
        }
    }

    public static IEnumerable<string> ProfitTaxes
    {
        get
        {
            if (!_initialised)
            {
                RegisterAllTaxes();
            }

            return _profitTaxTypes.Keys.ToList();
        }
    }

    public static IEnumerable<string> HotelTaxes
    {
        get
        {
            if (!_initialised)
            {
                RegisterAllTaxes();
            }

            return _hotelTaxTypes.Keys.ToList();
        }
    }
}
