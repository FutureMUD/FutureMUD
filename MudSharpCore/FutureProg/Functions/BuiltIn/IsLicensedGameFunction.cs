#nullable enable

using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.GameItems.Cards;

namespace MudSharp.FutureProg.Functions.BuiltIn;

internal sealed class IsLicensedGameFunction(IList<IFunction> parameters) : BuiltInFunction(parameters)
{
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

		Result = new BooleanVariable(ParameterFunctions[0].Result?.GetObject is IGameItem item &&
			CardSession.IsLicensed(item));
		return StatementResult.Normal;
	}

	public static void RegisterFunctionCompiler()
	{
		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"islicensedgame", [ProgVariableTypes.Item], (pars, _) => new IsLicensedGameFunction(pars),
			["item"], ["A playing surface, pack or set of dice."],
			"True only while the item is used in a funded round accepted under a gaming licence. " +
			"Free games, pending offers, completed games and unrelated items return false.",
			"Economy", ProgVariableTypes.Boolean));
	}
}
