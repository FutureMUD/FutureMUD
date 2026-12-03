using MudSharp.Economy.Currency;
using MudSharp.Economy;
using MudSharp.GameItems;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.FutureProg.Functions.Currency;

internal class LoadCurrencyFunction : BuiltInFunction
{
    private readonly IFuturemud _gameworld;

    public LoadCurrencyFunction(IList<IFunction> parameters, IFuturemud gameworld)
        : base(parameters)
    {
        _gameworld = gameworld;
    }

    public override ProgVariableTypes ReturnType
    {
        get => ProgVariableTypes.Item;
        protected set { }
    }

    public override StatementResult Execute(IVariableSpace variables)
    {
        if (base.Execute(variables) == StatementResult.Error)
        {
            return StatementResult.Error;
        }

        ICurrency currency = (ICurrency)ParameterFunctions[0].Result;
        if (currency == null)
        {
            ErrorMessage = "Null currency in LoadCurrency function.";
            return StatementResult.Error;
        }

        bool success = true;
        decimal amount = ParameterFunctions[1].ReturnType.CompatibleWith(ProgVariableTypes.Number)
            ? (decimal)ParameterFunctions[1].Result.GetObject
            : currency.GetBaseCurrency((string)ParameterFunctions[1].Result.GetObject, out success);

        if (!success)
        {
            ErrorMessage = "Incorrect currency amount for currency " + currency.Name + ": " +
                           (string)ParameterFunctions[1].Result.GetObject;
            return StatementResult.Error;
        }

        IGameItem newItem = CurrencyGameItemComponentProto.CreateNewCurrencyPile(currency,
            currency.FindCoinsForAmount(amount, out success).Select(x => Tuple.Create(x.Key, x.Value)));
        _gameworld.Add(newItem);
        _gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
            EconomicActivityType.ProgCurrencyLoad, EconomicVolumeClassification.Source,
            currency.Id, newItem.GetItemType<ICurrencyPile>().TotalValue,
            ReferenceId: EconomicActivityAttribution.ProgId, ReferenceType: "FutureProg"));
        Result = newItem;
        return StatementResult.Normal;
    }

    public static void RegisterFunctionCompiler()
    {
        FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
            "loadcurrency",
            new[] { ProgVariableTypes.Currency, ProgVariableTypes.Number },
            (pars, gameworld) => new LoadCurrencyFunction(pars, gameworld),
            new List<string> { "currency", "amount" },
            new List<string> { "The currency definition to query, load, give, or count.", "The amount to use. Text amounts are parsed using the target system's normal builder/player parsing rules." },
            "Creates a new currency-pile item worth the supplied numeric or text amount. Errors if the currency is null or the text amount cannot be parsed.",
            "Currency",
            ProgVariableTypes.Item
        ));

        FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
            "loadcurrency",
            new[] { ProgVariableTypes.Currency, ProgVariableTypes.Text },
            (pars, gameworld) => new LoadCurrencyFunction(pars, gameworld),
            new List<string> { "currency", "amount" },
            new List<string> { "The currency definition to query, load, give, or count.", "The amount to use. Text amounts are parsed using the target system's normal builder/player parsing rules." },
            "Creates a new currency-pile item worth the supplied numeric or text amount. Errors if the currency is null or the text amount cannot be parsed.",
            "Currency",
            ProgVariableTypes.Item
        ));
    }
}