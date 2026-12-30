#nullable enable

using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.GameItems.Cards;

namespace MudSharp.FutureProg.Functions.BuiltIn;

internal sealed class GamingKeeperFunction(IList<IFunction> parameters) : BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType { get => ProgVariableTypes.Boolean; protected set { } }

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error) return StatementResult.Error;
		Result = new BooleanVariable(ParameterFunctions[0].Result?.GetObject is ICharacter actor &&
			ParameterFunctions[2].Result?.GetObject is decimal law && law is > 0 and <= long.MaxValue &&
			law == decimal.Truncate(law) && GamingLaw.Supported(actor,
				ParameterFunctions[1].Result?.GetObject as IGameItem, (long)law));
		return StatementResult.Normal;
	}

	public static void RegisterFunctionCompiler()
	{
		FutureProg.RegisterBuiltInFunctionCompiler(new("gamingkeeper",
			[ProgVariableTypes.Character, ProgVariableTypes.Item, ProgVariableTypes.Number],
			(args, _) => new GamingKeeperFunction(args), ["keeper", "item", "lawid"],
			["The alleged keeper.", "Surface, pack or dice, or null in a keeper inquiry.", "The local gambling law."],
			"Checks who keeps this unlicensed funded table. Also supports lawful-action checks, verified historical statements and explicit officer allegations during law evaluation.",
			"Law", ProgVariableTypes.Boolean));
	}
}
