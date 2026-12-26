#nullable enable

using MudSharp.Character;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

namespace MudSharp.FutureProg.Functions.GameItem;

internal sealed class SoundSignalFunction(IList<IFunction> parameters) : BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType
	{
		get => ProgVariableTypes.Boolean;
		protected set { }
	}

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error) return StatementResult.Error;

		Result = new BooleanVariable(
			ParameterFunctions[0].Result?.GetObject is ICharacter { Movement: null, Combat: null } actor &&
			ParameterFunctions[1].Result?.GetObject is IGameItem { Deleted: false } item &&
			ParameterFunctions[2].Result?.GetObject is string pattern &&
			!string.IsNullOrWhiteSpace(pattern) &&
			item.GetItemType<ISignalInstrument>() is { } instrument &&
			actor.CanManipulateItem(item).Truth &&
			instrument.Signal(actor, pattern));
		return StatementResult.Normal;
	}

	public static void RegisterFunctionCompiler()
	{
		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"soundsignal", [ProgVariableTypes.Character, ProgVariableTypes.Item, ProgVariableTypes.Text],
			(pars, _) => new SoundSignalFunction(pars),
			["performer", "instrument", "pattern"],
			["The stationary character sounding the signal.", "A reachable signal instrument.", "The signal pattern name."],
			"Attempts one signal with the instrument's ordinary permissions, stamina, cooldown and hearing rules. Returns true only on success.",
			"Items", ProgVariableTypes.Boolean));
	}
}
