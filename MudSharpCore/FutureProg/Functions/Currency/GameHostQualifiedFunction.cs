#nullable enable

using MudSharp.FutureProg.Variables;
using MudSharp.GameItems.Cards;

namespace MudSharp.FutureProg.Functions.Currency;

internal sealed class GameHostQualifiedFunction(IList<IFunction> parameters) : BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType { get => ProgVariableTypes.Boolean; protected set { } }

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error)
		{
			return StatementResult.Error;
		}

		Result = new BooleanVariable(ParameterFunctions[0].Result?.GetObject is ICharacter actor &&
		                             ParameterFunctions[1].Result?.GetObject is decimal id &&
		                             id is > 0 and <= long.MaxValue && id == decimal.Truncate(id) &&
		                             GamingWork.Qualified(actor, (long)id));
		return StatementResult.Normal;
	}

	public static void RegisterFunctionCompiler()
	{
		FutureProg.RegisterBuiltInFunctionCompiler(new("gamehostqualified",
			[ProgVariableTypes.Character, ProgVariableTypes.Number],
			(args, _) => new GameHostQualifiedFunction(args),
			["character", "venueid"],
			["The candidate for hosting work.", "The establishment number from game venue list."],
			"True once this character has closed a witnessed introductory lesson at this venue. This does not give them a Job.",
			"Economy", ProgVariableTypes.Boolean));
	}
}
