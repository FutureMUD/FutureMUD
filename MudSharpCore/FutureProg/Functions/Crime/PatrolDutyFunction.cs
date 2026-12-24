#nullable enable

using MudSharp.Effects.Concrete;
using MudSharp.FutureProg.Variables;
using MudSharp.RPG.Law;

namespace MudSharp.FutureProg.Functions.Crime;

internal sealed class PatrolDutyFunction(IList<IFunction> parameters, string operation) : BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType { get => ProgVariableTypes.Boolean; protected set { } }

	public static void RegisterFunctionCompiler()
	{
		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"isenforcermode", [ProgVariableTypes.Character, ProgVariableTypes.LegalAuthority],
			(pars, _) => new PatrolDutyFunction(pars, "isenforcermode"),
			["character", "authority"], ["Character to inspect.", "The specific legal authority."],
			"Checks whether the character is on enforcement duty for this authority. Use IsEnforcer to check eligibility.",
			"Crime", ProgVariableTypes.Boolean));

		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"patrolready", [ProgVariableTypes.LegalAuthority, ProgVariableTypes.Number],
			(pars, _) => new PatrolDutyFunction(pars, "patrolready"),
			["authority", "routeId"], ["The owning legal authority.", "The patrol route ID."],
			"Reads the route's ready flag. The shift, staffing and other launch conditions still apply.",
			"Crime", ProgVariableTypes.Boolean));

		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"setpatrolready", [ProgVariableTypes.LegalAuthority, ProgVariableTypes.Number, ProgVariableTypes.Boolean],
			(pars, _) => new PatrolDutyFunction(pars, "setpatrolready"),
			["authority", "routeId", "ready"],
			["The owning legal authority.", "The patrol route ID.", "Whether the route should be available."],
			"Sets the route's persistent ready flag. Returns false for an unknown route or wrong authority. " +
			"Withdrawing a circuit allows the current arrest to finish before recall.",
			"Crime", ProgVariableTypes.Boolean));
	}

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error)
		{
			return StatementResult.Error;
		}

		var first = ParameterFunctions[0].Result?.GetObject;
		var second = ParameterFunctions[1].Result?.GetObject;
		if (operation == "isenforcermode")
		{
			Result = new BooleanVariable(first is ICharacter ch && second is ILegalAuthority authority &&
			                             ch.AffectedBy<EnforcerEffect>(authority));
			return StatementResult.Normal;
		}

		var route = first is ILegalAuthority owner && second is decimal id
			? owner.PatrolRoutes.FirstOrDefault(x => x.Id == id)
			: null;
		if (operation == "setpatrolready" && route is not null &&
		    ParameterFunctions[2].Result?.GetObject is bool ready)
		{
			route.SetReady(ready);
			Result = new BooleanVariable(true);
		}
		else
		{
			Result = new BooleanVariable(operation == "patrolready" && route?.IsReady == true);
		}

		return StatementResult.Normal;
	}
}
