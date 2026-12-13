#nullable enable

using MudSharp.Community.Boards;
using MudSharp.FutureProg.Variables;

namespace MudSharp.FutureProg.Functions.BuiltIn;

internal sealed class BoardLookupFunction(IList<IFunction> parameters, IFuturemud gameworld) : BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType { get => ProgVariableTypes.Board; protected set { } }

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error)
		{
			return StatementResult.Error;
		}

		var board = ParameterFunctions[0].Result?.GetObject switch
		{
			string nameOrId => Board.Find(gameworld, nameOrId),
			decimal id when id is > 0 and <= long.MaxValue && id == decimal.Truncate(id) =>
				gameworld.Boards.Get((long)id) as Board,
			_ => null
		};
		Result = board is not null ? board : new NullVariable(ReturnType);
		return StatementResult.Normal;
	}

	public static void RegisterFunctionCompiler()
	{
		foreach (var name in new[] { "board", "toboard" })
		{
			FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
				name, [ProgVariableTypes.Number],
				(pars, gameworld) => new BoardLookupFunction(pars, gameworld),
				["id"], ["The existing board's ID."],
				"Finds an existing board by ID, or returns null.", "Boards", ProgVariableTypes.Board,
				allowedContexts: [FutureProgCompilationContext.StandardFutureProg]));
			FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
				name, [ProgVariableTypes.Text],
				(pars, gameworld) => new BoardLookupFunction(pars, gameworld),
				["name"], ["The full board name or its ID as text."],
				"Finds an existing board by exact name or ID. Returns null if the lookup has no unique match.",
				"Boards", ProgVariableTypes.Board, allowedContexts: [FutureProgCompilationContext.StandardFutureProg]));
		}
	}
}
