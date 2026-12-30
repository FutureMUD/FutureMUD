#nullable enable
using MudSharp.Effects.Concrete;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.RPG.Checks;

namespace MudSharp.FutureProg.Functions.GameItem;

internal sealed class CommercialQuality(IList<IFunction> parameters, string operation) : BuiltInFunction(parameters)
{
	public static void RegisterFunctionCompiler()
	{
		void Register(string name, string description, params (string Name, ProgVariableTypes Type, string Help)[] args)
		{
			FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(name,
				args.Select(x => x.Type).ToArray(), (pars, _) => new CommercialQuality(pars, name),
				args.Select(x => x.Name).ToList(), args.Select(x => x.Help).ToList(), description, "Items",
				name == "apparentquality" ? ProgVariableTypes.Number : ProgVariableTypes.Boolean));
		}

		var item = ("item", ProgVariableTypes.Item, "The item to examine or dress.");
		var actor = ("observer", ProgVariableTypes.Character, "The observer. Does not perform a check.");
		var creator = ("creator", ProgVariableTypes.Character, "The character applying the finish.");
		var grade = ("quality", ProgVariableTypes.Number, "Apparent item quality (0 to 11).");
		var difficulty = ("difficulty", ProgVariableTypes.Number, "Detection difficulty (0 to 10).");
		const string apply = "Apply a new appearance without changing functional quality. Returns false for invalid skins, stock or a second finish.";
		Register("apparentquality", "The quality known to an observer or -1 for invalid inputs.", item, actor);
		Register("recognisesfalsequality", "Whether this observer sees through the current finish.", item, actor);
		Register("setfalsequality", apply, item, creator, grade, difficulty);
		Register("setfalsequality", apply, item, creator, grade, difficulty,
			("outward", ProgVariableTypes.Number, "Outward skin id or zero."),
			("revealed", ProgVariableTypes.Number, "Revealed skin id or zero."));
		Register("clearfalsequality", "Remove a finish outside shop custody without erasing outstanding purchase evidence.", item);
	}

	public override ProgVariableTypes ReturnType
	{
		get => operation == "apparentquality" ? ProgVariableTypes.Number : ProgVariableTypes.Boolean;
		protected set { }
	}

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error) return StatementResult.Error;
		var item = ParameterFunctions[0].Result?.GetObject as IGameItem;
		var actor = ParameterFunctions.Count > 1 ? ParameterFunctions[1].Result?.GetObject as ICharacter : null;
		var claim = item?.EffectsOfType<FalseQuality>().FirstOrDefault();
		if (operation == "apparentquality")
			Result = new NumberVariable(item is null || actor is null ? -1m : (decimal)item.ApparentQuality(actor));
		else if (operation == "recognisesfalsequality")
			Result = new BooleanVariable(actor is not null && claim?.RecognisedBy(actor) == true);
		else if (operation == "clearfalsequality")
		{
			var allowed = item is not null && claim is not null && FalseQuality.CanChangeFinish(item) &&
			              claim.Sale is not { Reported: false, Disclosed: false };
			if (allowed) item!.RemoveEffect(claim!);
			Result = new BooleanVariable(allowed);
		}
		else
		{
			long Number(int index) => ParameterFunctions.Count <= index ? 0 :
				ParameterFunctions[index].Result?.GetObject is decimal n && n is >= 0 and <= long.MaxValue &&
				n == decimal.Truncate(n) ? (long)n : -1;
			var grade = Number(2);
			var difficulty = Number(3);
			var front = Number(4);
			var back = Number(5);
			Result = new BooleanVariable(item is not null && actor is not null && grade is >= 0 and <= 11 &&
				difficulty is >= 0 and <= 10 && front >= 0 && back >= 0 &&
				FalseQuality.Apply(item, actor, (ItemQuality)grade, (Difficulty)difficulty, front, back));
		}

		return StatementResult.Normal;
	}
}
