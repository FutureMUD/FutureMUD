#nullable enable

using MudSharp.Community;
using MudSharp.FutureProg.Variables;

namespace MudSharp.FutureProg.Functions.Clan;

internal sealed class HoldsClanRankFunction(IList<IFunction> parameters) : BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType
	{
		get => ProgVariableTypes.Boolean;
		protected set { }
	}

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error) return StatementResult.Error;

		Result = new BooleanVariable(ParameterFunctions[0].Result?.GetObject is ICharacter actor &&
			ParameterFunctions[1].Result?.GetObject is IRank rank &&
			actor.ClanMemberships.Any(x => !x.IsArchivedMembership && x.Rank == rank));
		return StatementResult.Normal;
	}

	public static void RegisterFunctionCompiler()
	{
		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"holdsclanrank", [ProgVariableTypes.Character, ProgVariableTypes.ClanRank],
			(pars, _) => new HoldsClanRankFunction(pars),
			["character", "rank"], ["The character whose membership to check.", "The exact clan rank required."],
			"True for an active membership at this exact rank. Archived memberships and other ranks do not qualify.",
			"Clans", ProgVariableTypes.Boolean));
	}
}
