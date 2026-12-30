#nullable enable

using MudSharp.Economy.Civil;
using MudSharp.FutureProg.Variables;

namespace MudSharp.FutureProg.Functions.Crime;

/// <summary>Runs a staff member's local roll call without granting elevated forced commands.</summary>
internal sealed class MunicipalWatchFunction(IList<IFunction> parameters) : BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType { get => ProgVariableTypes.Boolean; protected set { } }

	public static void RegisterFunctionCompiler()
	{
		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"municipalwatch", [ProgVariableTypes.Character, ProgVariableTypes.Text],
			(pars, _) => new MunicipalWatchFunction(pars),
			["staff", "action"], ["The staff member at the municipal receiving office.", "on, off or status."],
			"Calls or stands down the municipal watch, or reports its current status. Requires an able administrator at intake.",
			"Crime", ProgVariableTypes.Boolean));
	}

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error) return StatementResult.Error;
		Result = new BooleanVariable(ParameterFunctions[0].Result?.GetObject is ICharacter actor &&
		                             ParameterFunctions[1].Result?.GetObject is string action &&
		                             MunicipalService.LocalWatchRoll(actor, action));
		return StatementResult.Normal;
	}
}
