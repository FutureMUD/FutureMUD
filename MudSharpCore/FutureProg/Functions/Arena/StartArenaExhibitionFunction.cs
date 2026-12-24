#nullable enable

using MudSharp.Arenas;
using MudSharp.FutureProg.Variables;
using MudSharp.NPC;

namespace MudSharp.FutureProg.Functions.Arena;

internal sealed class StartArenaExhibitionFunction(IList<IFunction> parameters, IFuturemud gameworld)
	: BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType { get => ProgVariableTypes.Number; protected set { } }

	public static void RegisterFunctionCompiler()
	{
		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"startarenaexhibition",
			[ProgVariableTypes.Character, ProgVariableTypes.Number, ProgVariableTypes.Character, ProgVariableTypes.Number],
			(pars, world) => new StartArenaExhibitionFunction(pars, world),
			["challenger", "eventTypeId", "opponent", "classId"],
			["Player in an observation room.", "Unscheduled, fee-free, two-side event type ID.",
			 "Available NPC in this arena's stables.", "Combatant class ID permitted on both sides."],
			"Opens and fills a one-on-one BYO exhibition through normal signup. Returns the new event ID or zero " +
			"if the pair, event type or time slot is unavailable. Call only after the player requests a bout.",
			"Arena", ProgVariableTypes.Number));
	}

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error)
		{
			return StatementResult.Error;
		}

		Result = new NumberVariable(0);
		if (ParameterFunctions[0].Result?.GetObject is ICharacter challenger &&
		    ParameterFunctions[1].Result?.GetObject is decimal typeId &&
		    ParameterFunctions[2].Result?.GetObject is INPC opponent &&
		    ParameterFunctions[3].Result?.GetObject is decimal classId &&
		    gameworld.CombatArenas.SelectMany(x => x.EventTypes).FirstOrDefault(x => x.Id == typeId) is { } type &&
		    type.Arena.CombatantClasses.FirstOrDefault(x => x.Id == classId) is { } division)
		{
			Result = new NumberVariable(ArenaExhibition.TryStart(gameworld.CombatArenas, type, division,
				challenger, opponent, System.DateTime.UtcNow));
		}

		return StatementResult.Normal;
	}
}
