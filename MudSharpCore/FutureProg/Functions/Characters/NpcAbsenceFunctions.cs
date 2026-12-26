#nullable enable

using MudSharp.FutureProg.Variables;
using MudSharp.NPC;

namespace MudSharp.FutureProg.Functions.Characters;

internal sealed class NpcAbsenceFunctions(IList<IFunction> parameters, IFuturemud world, bool query)
	: BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType { get => ProgVariableTypes.Boolean; protected set { } }

	public static void RegisterFunctionCompiler()
	{
		FutureProg.RegisterBuiltInFunctionCompiler(new("requestnpcabsence", [ProgVariableTypes.Character, ProgVariableTypes.Text],
			(args, game) => new NpcAbsenceFunctions(args, game, false),
			["npc", "condition"], ["A free NPC already at the departure room.", "Name of the Boolean character prog that keeps the NPC away."],
			"Queues an ordinary NPC departure. The rule is checked before leaving and while away. A false or invalid rule returns the same NPC to this room. True means queued, not yet absent.",
			"Characters", ProgVariableTypes.Boolean));
		FutureProg.RegisterBuiltInFunctionCompiler(new("isnpcaway", [ProgVariableTypes.Number],
			(args, game) => new NpcAbsenceFunctions(args, game, true),
			["identity"], ["The durable character identity number."],
			"Checks a scheduled NPC absence without loading an offline actor. Other absences return false.",
			"Characters", ProgVariableTypes.Boolean));
	}

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error) return StatementResult.Error;
		var target = ParameterFunctions[0].Result?.GetObject;
		var service = NpcAbsences.For(world);
		var result = query
			? target is decimal number && number is > 0 and <= long.MaxValue &&
			  number == decimal.Truncate(number) && service.IsAway((long)number)
			: target is INPC npc && ReferenceEquals(npc.Gameworld, world) &&
			  ParameterFunctions[1].Result?.GetObject is string name && !string.IsNullOrWhiteSpace(name) &&
			  service.RequestDeparture(npc, world.FutureProgs.GetByName(name));
		Result = new BooleanVariable(result);
		return StatementResult.Normal;
	}
}
