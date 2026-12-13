using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.PerceptionEngine;

namespace MudSharp.FutureProg.Functions.Currency;

internal class GiveCurrencyFunction : BuiltInFunction
{
    public static bool GiveCurrency(ICurrency currency, decimal amount, object target, bool respectGetRules)
    {
        IFuturemud gameworld = currency.Gameworld;
        ICurrencyPile targetPile = null;
        if (target is IGameItem gameitem)
        {
            targetPile = gameitem.RecursiveGetItems<ICurrencyPile>(respectGetRules).FirstOrDefault(x => x.Currency == currency);
            if (targetPile == null)
            {
                IContainer container = gameitem.GetItemType<IContainer>();
                if (container == null) return false;
                IGameItem newItem = GameItems.Prototypes.CurrencyGameItemComponentProto.CreateNewCurrencyPile(
                    currency, Enumerable.Empty<Tuple<ICoin, int>>());
                gameworld.Add(newItem);

                container.Put(null, newItem, false);
                targetPile = newItem.GetItemType<ICurrencyPile>();
            }
        }

        if (target is IRoom location)
        {
            targetPile = location.GameItems.RecursiveGetItems<ICurrencyPile>(respectGetRules).FirstOrDefault(x => x.Currency == currency);
            if (targetPile == null)
            {
                IGameItem newItem = GameItems.Prototypes.CurrencyGameItemComponentProto.CreateNewCurrencyPile(
                    currency, Enumerable.Empty<Tuple<ICoin, int>>());
                gameworld.Add(newItem);
                location.Insert(newItem, true);
                targetPile = newItem.GetItemType<ICurrencyPile>();
            }
        }

        if (target is ICharacter character)
        {
            targetPile = character.Body.AllItems.RecursiveGetItems<ICurrencyPile>(respectGetRules).FirstOrDefault(x => x.Currency == currency);
            if (targetPile == null)
            {
                IGameItem newItem = GameItems.Prototypes.CurrencyGameItemComponentProto.CreateNewCurrencyPile(
                    currency, Enumerable.Empty<Tuple<ICoin, int>>());
                gameworld.Add(newItem);

                if (character.Body.CanGet(newItem, 0))
                {
                    character.Body.Get(newItem, silent: true);
                }
                else
                {
                    IContainer targetContainer =
                        character.Body.AllItems.RecursiveGetItems<IContainer>(respectGetRules)
                                 .FirstOrDefault(
                                     x =>
                                         !respectGetRules ||
                                         (x.Parent.IsItemType<IOpenable>() &&
                                          x.Parent.GetItemType<IOpenable>().IsOpen &&
                                          x.CanPut(newItem)));
                    if (targetContainer == null)
                    {
                        newItem.RoomLayer = character.RoomLayer;
                        newItem.InsertAtSource(character, true);
                    }
                    else
                    {
                        targetContainer.Put(null, newItem, false);
                    }
                }
                targetPile = newItem.GetItemType<ICurrencyPile>();
            }
        }

        if (targetPile == null)
        {
            return false;
        }

        bool exact;
        targetPile.AddCoins(currency.FindCoinsForAmount(amount, out exact).Select(x => Tuple.Create(x.Key, x.Value)));

        return true;
    }

    public override ProgVariableTypes ReturnType
    {
        get => ProgVariableTypes.Boolean;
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
            ErrorMessage = "Null currency in GiveCurrency function.";
            return StatementResult.Error;
        }

        bool respectGetRules = (bool?)ParameterFunctions[3].Result.GetObject ?? false;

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

        IProgVariable parameter1 = ParameterFunctions[2].Result;
        if (parameter1 == null)
        {
            ErrorMessage = "Null Character, Location or Item given to GiveCurrency function.";
            return StatementResult.Error;
        }

        ICurrencyPile targetPile = null;
        if (parameter1 is IGameItem gameitem)
        {
            targetPile = gameitem.RecursiveGetItems<ICurrencyPile>(respectGetRules).FirstOrDefault(x => x.Currency == currency);
            if (targetPile == null)
            {
                IContainer container = gameitem.GetItemType<IContainer>();
                if (container == null)
                {
                    Result = new BooleanVariable(false);
                    return StatementResult.Normal;
                }
                IGameItem newItem = GameItems.Prototypes.CurrencyGameItemComponentProto.CreateNewCurrencyPile(
                    currency, Enumerable.Empty<Tuple<ICoin, int>>());
                _gameworld.Add(newItem);
                container.Put(null, newItem, false);
                targetPile = newItem.GetItemType<ICurrencyPile>();
            }
        }

        if (parameter1 is IRoom location)
        {
            targetPile = location.GameItems.RecursiveGetItems<ICurrencyPile>(respectGetRules).FirstOrDefault(x => x.Currency == currency);
            if (targetPile == null)
            {
                IGameItem newItem = GameItems.Prototypes.CurrencyGameItemComponentProto.CreateNewCurrencyPile(
                    currency, Enumerable.Empty<Tuple<ICoin, int>>());
                _gameworld.Add(newItem);
                location.Insert(newItem, true);
                targetPile = newItem.GetItemType<ICurrencyPile>();
            }
        }

        if (parameter1 is ICharacter character)
        {
            targetPile = character.Body.AllItems.RecursiveGetItems<ICurrencyPile>(respectGetRules).FirstOrDefault(x => x.Currency == currency);
            if (targetPile == null)
            {
                IGameItem newItem = GameItems.Prototypes.CurrencyGameItemComponentProto.CreateNewCurrencyPile(
                    currency, Enumerable.Empty<Tuple<ICoin, int>>());
                _gameworld.Add(newItem);

                if (character.Body.CanGet(newItem, 0))
                {
                    character.Body.Get(newItem, silent: true);
                }
                else
                {
                    IContainer targetContainer =
                        character.Body.AllItems.RecursiveGetItems<IContainer>(respectGetRules)
                                 .FirstOrDefault(
                                     x =>
                                         !respectGetRules ||
                                         (x.Parent.IsItemType<IOpenable>() &&
                                          x.Parent.GetItemType<IOpenable>().IsOpen &&
                                          x.CanPut(newItem)));
                    if (targetContainer == null)
                    {
                        newItem.InsertAtSource(character, true);
                    }
                    else
                    {
                        targetContainer.Put(null, newItem, false);
                    }
                }
                targetPile = newItem.GetItemType<ICurrencyPile>();
            }
        }

        if (targetPile == null)
        {
            Result = new BooleanVariable(false);
            return StatementResult.Normal;
        }

        bool exact;
        var previousValue = targetPile.TotalValue;
        targetPile.AddCoins(currency.FindCoinsForAmount(amount, out exact).Select(x => Tuple.Create(x.Key, x.Value)));
        EconomicActivityAttribution.RecordCurrencyGiven(_gameworld, currency, previousValue,
            targetPile.TotalValue, parameter1 is IPerceivable recipient ? recipient.Id : null,
            parameter1 is IPerceivable ? ((IPerceivable)parameter1).FrameworkItemType : null,
            EconomicActivityAttribution.ProgId,
            EconomicActivityAttribution.ResolveEconomicZoneId(_gameworld, parameter1));

        Result = new BooleanVariable(true);
        return StatementResult.Normal;
    }

    private readonly IFuturemud _gameworld;

    public GiveCurrencyFunction(IList<IFunction> parameters, IFuturemud gameworld)
        : base(parameters)
    {
        _gameworld = gameworld;
    }

    public static void RegisterFunctionCompiler()
    {
        FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
            "givecurrency",
            new ProgVariableTypes[]
            {
                ProgVariableTypes.Currency, ProgVariableTypes.Number | ProgVariableTypes.Text,
                ProgVariableTypes.Location | ProgVariableTypes.Character | ProgVariableTypes.Item,
                ProgVariableTypes.Boolean
            },
            (IList<IFunction> pars, IFuturemud gameworld) => new GiveCurrencyFunction(pars, gameworld),
            new List<string> { "currency", "amount", "target", "respectGetRules" },
            new List<string> { "The currency definition to query, load, give, or count.", "The amount to use. Text amounts are parsed using the target system's normal builder/player parsing rules.", "The target character, item, location, or perceivable for the operation.", "Whether closed containers and other normal get-access restrictions should be respected." },
            "Adds currency to a character, item, or room, creating a currency pile if needed. The amount can be numeric base currency or text parsed by the currency. Errors on null currency, invalid amount text, or null target; returns true when currency was added.",
            "Currency",
            ProgVariableTypes.Boolean
        ));
    }
}
