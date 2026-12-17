#nullable enable
using MudSharp.CharacterCreation;
using MudSharp.FutureProg.Variables;

namespace MudSharp.FutureProg.Functions;

internal sealed class ChargenAnswerFunction : BuiltInFunction
{
	private readonly string _operation;
	public override ProgVariableTypes ReturnType { get; protected set; }

	private ChargenAnswerFunction(IList<IFunction> parameters, string operation, ProgVariableTypes result)
		: base(parameters)
	{
		_operation = operation;
		ReturnType = result;
	}

	public static void RegisterFunctionCompiler()
	{
		foreach (var type in new[] { ProgVariableTypes.Chargen, ProgVariableTypes.Character })
		{
			void Register(string name, ProgVariableTypes result, string description, bool answer = false)
			{
				FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(name,
					answer ? [type, ProgVariableTypes.Text, ProgVariableTypes.Text] : [type, ProgVariableTypes.Text],
					(pars, _) => new ChargenAnswerFunction(pars, name, result),
					answer ? ["target", "question", "answer"] : ["target", "question"],
					answer ? ["Application or character", "Question name or ID", "Answer name or ID"]
						: ["Application or character", "Question name or ID"],
					description, "Chargen", result));
			}
			Register("hasansweredchargenquestion", ProgVariableTypes.Boolean, "Whether the target answered the question.");
			Register("haschargenanswer", ProgVariableTypes.Boolean, "Whether the target selected an answer.", true);
			Register("chargenanswer", ProgVariableTypes.Text, "First selected answer name or empty text.");
			Register("chargenanswers", ProgVariableTypes.Text | ProgVariableTypes.Collection, "All answer names in selection order.");
			Register("chargenanswerrank", ProgVariableTypes.Number, "One-based rank of the answer or zero if unranked.", true);
			Register("chargennumericanswer", ProgVariableTypes.Number, "Numeric response or zero. Check HasAnsweredChargenQuestion for presence.");
			Register("chargentextanswer", ProgVariableTypes.Text, "Written response or empty text.");
		}
	}

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error) return StatementResult.Error;
		var target = ParameterFunctions[0].Result?.GetObject;
		var answers = target switch
		{
			ICharacterTemplate application => application.QuestionResponses.OfType<ChargenQuestionResponse>(),
			ICharacter character => QuestionnaireHistory.Read(character),
			_ => []
		};
		var question = ParameterFunctions[1].Result?.GetObject?.ToString() ?? "";
		var choice = ParameterFunctions.Count > 2 ? ParameterFunctions[2].Result?.GetObject?.ToString() ?? "" : "";
		Result = Lookup(_operation, answers, question, choice);
		return StatementResult.Normal;
	}

	internal static IProgVariable Lookup(string operation, IEnumerable<ChargenQuestionResponse> answers,
		string question, string answer)
	{
		var response = answers.FirstOrDefault(x => x.QuestionName.EqualTo(question) || x.QuestionId.ToString() == question);
		var index = response?.Choices.FindIndex(x => x.Name.EqualTo(answer) || x.Id.ToString() == answer) ?? -1;
		return operation switch
		{
			"hasansweredchargenquestion" => new BooleanVariable(response != null),
			"haschargenanswer" => new BooleanVariable(index >= 0),
			"chargenanswer" => new TextVariable(response?.AnswerNames.FirstOrDefault() ?? ""),
			"chargenanswers" => new CollectionVariable((response?.AnswerNames ?? []).Select(x => (IProgVariable)new TextVariable(x)).ToList(), ProgVariableTypes.Text),
			"chargenanswerrank" => new NumberVariable(response?.Type == ChargenQuestionType.Ranked ? index + 1 : 0),
			"chargennumericanswer" => new NumberVariable(response?.Number ?? 0m),
			_ => new TextVariable(response?.Text ?? "")
		};
	}
}
