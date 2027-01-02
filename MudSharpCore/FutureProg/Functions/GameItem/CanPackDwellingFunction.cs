#nullable enable

using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;

namespace MudSharp.FutureProg.Functions.GameItem;

internal sealed class CanPackDwellingFunction(IList<IFunction> parameters) : BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType
	{
		get => ProgVariableTypes.Boolean;
		protected set { }
	}

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error) return StatementResult.Error;
		var item = ParameterFunctions[0].Result?.GetObject as IGameItem;
		Result = new BooleanVariable(item?.GetItemType<DwellingGameItemComponent>()?.CanPack() == true);
		return StatementResult.Normal;
	}

	public static void RegisterFunctionCompiler() => FutureProg.RegisterBuiltInFunctionCompiler(new(
		"canpackdwelling", [ProgVariableTypes.Item], (parameters, _) => new CanPackDwellingFunction(parameters),
		["dwelling"], ["The deployed item whose private rooms you want to check."],
		"Returns true for a connected private dwelling with no occupants, loose items, installed doors or travellers crossing its entrance. Check the actor's access and site separately. Recheck immediately before packing.",
		"Items", ProgVariableTypes.Boolean));
}
