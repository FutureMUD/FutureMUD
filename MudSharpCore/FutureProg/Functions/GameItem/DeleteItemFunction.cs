using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.Economy;
using MudSharp.Economy.Currency;

namespace MudSharp.FutureProg.Functions.GameItem;

internal class DeleteItemFunction : BuiltInFunction
{
    private DeleteItemFunction(IList<IFunction> parameters)
        : base(parameters)
    {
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

        if (ParameterFunctions[0].Result is not IGameItem itemFunction || itemFunction.IsInProtectedCustody)
        {
            Result = new BooleanVariable(false);
            return StatementResult.Normal;
        }

        using (EconomicActivityAttribution.ForDeletion(itemFunction.Gameworld,
            EconomicActivityType.ProgItemDelete, EconomicActivityAttribution.ProgId, "FutureProg",
            itemFunction))
        {
            itemFunction.Delete();
        }
        Result = new BooleanVariable(true);
        return StatementResult.Normal;
    }

    public static void RegisterFunctionCompiler()
    {
        FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
            "deleteitem",
            new[] { ProgVariableTypes.Item },
            (pars, gameworld) => new DeleteItemFunction(pars),
            new List<string> { "item" },
            new List<string> { "The item that you want to delete" },
            "Permanently deletes the specified item. Warning: this is unrecoverable. Returns true if the delete is successful.",
            "Items",
            ProgVariableTypes.Boolean
        ));
    }
}