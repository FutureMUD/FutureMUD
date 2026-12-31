#nullable enable
using MudSharp.Economy;
using MudSharp.Economy.Appraisal;
using MudSharp.FutureProg.Variables;
using MudSharp.RPG.Checks;
using MudSharp.TimeAndDate;

namespace MudSharp.FutureProg.Functions.Economy;

internal sealed class SetMarketKnowledge(IList<IFunction> parameters) : BuiltInFunction(parameters)
{
	public static void RegisterFunctionCompiler()
	{
		foreach (var dated in new[] { false, true })
		foreach (var grade in new[] { ProgVariableTypes.Text, ProgVariableTypes.Number })
		{
			List<(string Name, ProgVariableTypes Type, string Description)> args =
			[
				("target", ProgVariableTypes.Character, "The character whose assessment will be replaced."),
				("market", ProgVariableTypes.Market, "A market enabled for scouting, e.g. tomarket(\"Hillford\").")
			];
			if (dated)
			{
				args.Add(("timestamp", ProgVariableTypes.MudDateTime, "The original in-game survey time on this market's calendar and clock."));
			}

			args.Add(("difficulty", grade, grade == ProgVariableTypes.Number
				? "Whole stage at the time of the survey, 0 (Automatic) to 10 (Impossible)."
				: "Difficulty at the time of the survey, e.g. Very Easy. Impossible resets knowledge."));
			FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
				"setmarketknowledge", args.Select(x => x.Type).ToArray(), (values, _) => new SetMarketKnowledge(values),
				args.Select(x => x.Name).ToList(), args.Select(x => x.Description).ToList(),
				"Replaces one character's survey, even if worse. Omit the timestamp to use the market's current game time. " +
				"Returns false without making changes for invalid inputs. Does not grant skill or a new roll.",
				"Markets", ProgVariableTypes.Boolean));
		}
	}

	public override ProgVariableTypes ReturnType
	{
		get => ProgVariableTypes.Boolean;
		protected set { }
	}

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error)
		{
			return StatementResult.Error;
		}

		Result = new BooleanVariable(false);
		MudDateTime? timestamp = null;
		if (ParameterFunctions.Count == 4)
		{
			if (ParameterFunctions[2].Result?.GetObject is not MudDateTime date)
			{
				return StatementResult.Normal;
			}

			timestamp = date;
		}

		Difficulty stage;
		switch (ParameterFunctions[^1].Result?.GetObject)
		{
			case decimal number when number is >= 0 and <= 10 && decimal.Truncate(number) == number:
				stage = (Difficulty)(int)number;
				break;
			case string text when MarketKnowledge.TryDifficulty(text, out stage):
				break;
			default:
				return StatementResult.Normal;
		}

		Result = new BooleanVariable(MarketKnowledge.TrySet(
			ParameterFunctions[0].Result?.GetObject as ICharacter,
			ParameterFunctions[1].Result?.GetObject as IMarket,
			timestamp, stage, out _, out _));
		return StatementResult.Normal;
	}
}
