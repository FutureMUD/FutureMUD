#nullable enable

using MudSharp.Construction;
using MudSharp.FutureProg.Variables;
using MudSharp.RPG.Performances;

namespace MudSharp.FutureProg.Functions.Characters;

internal sealed class PerformanceAttendanceFunctions(IList<IFunction> parameters, IFuturemud world, bool phase)
	: BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType
	{
		get => phase ? ProgVariableTypes.Text : ProgVariableTypes.Boolean;
		protected set { }
	}

	public static void RegisterFunctionCompiler()
	{
		FutureProg.RegisterBuiltInFunctionCompiler(new("performancephase", [ProgVariableTypes.Number, ProgVariableTypes.Location],
			(args, game) => new PerformanceAttendanceFunctions(args, game, true),
			["production", "place"], ["Production ID.", "One of its bound rooms."],
			"Returns booked for today, otherday for another date, conditional, gathering, performing, completed, cancelled or empty for an unknown, draft or unbound production. Does not enrol an audience.",
			"Performances", ProgVariableTypes.Text));
		FutureProg.RegisterBuiltInFunctionCompiler(new("performancecommitted", [ProgVariableTypes.Character],
			(args, game) => new PerformanceAttendanceFunctions(args, game, false),
			["actor"], ["The physical character instance."],
			"True during active registration, casting, understudy duty, a performance claim or pending return. Spectators remain free.",
			"Performances", ProgVariableTypes.Boolean));
	}

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error) return StatementResult.Error;
		var arg = ParameterFunctions[0].Result?.GetObject;
		var service = PerformanceService.For(world);
		if (phase)
		{
			Result = new TextVariable(arg is decimal id && id is > 0 and <= long.MaxValue &&
				id == decimal.Truncate(id) && ParameterFunctions[1].Result?.GetObject is IRoom place
					? service.Phase((long)id, place)
					: "");
		}
		else
		{
			Result = new BooleanVariable(arg is ICharacter actor && service.Committed(actor));
		}

		return StatementResult.Normal;
	}
}
