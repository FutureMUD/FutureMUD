using System.Collections;
using MudSharp.Economy;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

#nullable enable

namespace MudSharp.FutureProg.Functions.GameItem;

internal sealed class SuitableFoodFunction(IList<IFunction> parameters) : BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType
	{
		get => ProgVariableTypes.Item | ProgVariableTypes.Collection;
		protected set { }
	}

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error) return StatementResult.Error;
		var allowStale = ParameterFunctions[1].Result?.GetObject is true;
		var items = ParameterFunctions[0].Result?.GetObject as IEnumerable;
		var stock = items?.OfType<IGameItem>()
			.Where(x => !x.Deleted && !x.Destroyed && x.IsItemType<IEdible>())
			.Rotate(new FreshnessRequirement(allowStale))
			.ToList() ?? [];
		Result = new CollectionVariable(stock, ProgVariableTypes.Item);
		return StatementResult.Normal;
	}

	public static void RegisterFunctionCompiler() => FutureProg.RegisterBuiltInFunctionCompiler(new(
		"suitablefood", [ProgVariableTypes.Item | ProgVariableTypes.Collection, ProgVariableTypes.Boolean],
		(parameters, _) => new SuitableFoodFunction(parameters), ["items", "allowstale"],
		["The candidate food items.", "True to accept stale but unspoiled food."],
		"Returns intact, uneaten perishable food with the shortest remaining life first. Does not move goods or grant access.",
		"Items", ProgVariableTypes.Item | ProgVariableTypes.Collection));
}
