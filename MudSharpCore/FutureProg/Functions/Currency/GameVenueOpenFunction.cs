#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems.Cards;

namespace MudSharp.FutureProg.Functions.Currency;

internal sealed class GameVenueOpenFunction(IList<IFunction> parameters, IFuturemud world) : BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType { get => ProgVariableTypes.Boolean; protected set { } }

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error)
		{
			return StatementResult.Error;
		}

		using (new FMDB())
		{
			Result = new BooleanVariable(ParameterFunctions[0].Result?.GetObject is decimal id &&
			                             id is > 0 and <= long.MaxValue && id == decimal.Truncate(id) &&
			                             FMDB.Context.GamingVenues.AsNoTracking().SingleOrDefault(x => x.Id == (long)id) is { } venue &&
			                             GamingShift.Current(world, venue).Open);
		}

		return StatementResult.Normal;
	}

	public static void RegisterFunctionCompiler()
	{
		FutureProg.RegisterBuiltInFunctionCompiler(new("gamevenueopen",
			[ProgVariableTypes.Number],
			(args, world) => new GameVenueOpenFunction(args, world),
			["venueid"], ["The establishment number from game venue list."],
			"True during the enabled establishment's opening hours. This does not test a licence or a guest's eligibility.",
			"Economy", ProgVariableTypes.Boolean));
	}
}
