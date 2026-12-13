using MudSharp.FutureProg.Compiler;
using MudSharp.FutureProg.Functions;
using MudSharp.FutureProg.Variables;
using System.Text.RegularExpressions;

namespace MudSharp.FutureProg.Statements;

internal class ForLoop : Statement
{
    private static readonly Regex ForLoopCompileRegex = new(@"^\s*for\s*\((.+) : (\d+)\)\s*$",
        RegexOptions.Multiline | RegexOptions.IgnoreCase);

    private static readonly Regex ForLoopEndCompileRegex = new(@"^\s*end for\s*$",
        RegexOptions.Multiline | RegexOptions.IgnoreCase);

	protected IEnumerable<IStatement> ContainedBlock;
	protected string LoopVarName;

	protected IFunction RepetitionsFunction;

	internal const int DefaultMaximumIterations = 10000;

	internal IFunction RepetitionsExpression => RepetitionsFunction;
	internal string LoopVariableName => LoopVarName;
	internal int? MaximumIterations { get; }
	internal IReadOnlyList<IStatement> BodyStatements =>
		ContainedBlock as IReadOnlyList<IStatement> ?? ContainedBlock.ToList();

	public override bool IsReturnOrContainsReturnOnAllBranches()
	{
		return ContainedBlock.LastOrDefault()?.IsReturnOrContainsReturnOnAllBranches() ?? false;
	}

	public ForLoop(IFunction repetitions, string loopvarname, IEnumerable<IStatement> containedBlock,
		int? maximumIterations = null)
	{
		RepetitionsFunction = repetitions;
		LoopVarName = loopvarname;
		ContainedBlock = containedBlock;
		MaximumIterations = maximumIterations;
	}

	internal static bool TryGetIterationCount(decimal repetitions, int? maximumIterations, out int iterations,
		out string errorMessage)
	{
		if (maximumIterations is not null && repetitions > maximumIterations.Value)
		{
			iterations = 0;
			errorMessage =
				$"For loop of greater than {maximumIterations.Value:N0} iterations detected, aborting...";
			return false;
		}

		try
		{
			iterations = Convert.ToInt32(repetitions);
		}
		catch (OverflowException)
		{
			iterations = 0;
			errorMessage = "For loop iteration count was outside the supported range, aborting...";
			return false;
		}

		errorMessage = string.Empty;
		return true;
	}

    private static ICompileInfo ForLoopCompile(IEnumerable<string> lines,
        IDictionary<string, ProgVariableTypes> variableSpace, int lineNumber, IFuturemud gameworld)
    {
        Match match = ForLoopCompileRegex.Match(lines.First());
        string varName = match.Groups[1].Value.ToLowerInvariant();
        ICompileInfo functionInfo = FunctionHelper.CompileFunction(match.Groups[2].Value, variableSpace, lineNumber, gameworld);
        if (functionInfo.IsError)
        {
            return CompileInfo.GetFactory()
                              .CreateError($"For Loop's repetitions argument had an error:\n\n{functionInfo.ErrorMessage}", lineNumber);
        }

        IFunction function = (IFunction)functionInfo.CompiledStatement;
        if (!function.ReturnType.CompatibleWith(ProgVariableTypes.Number))
        {
            return CompileInfo.GetFactory()
                              .CreateError($"For Loop's repetitions argument did not return a number.", lineNumber);
        }

        lines = lines.Skip(1);
        List<IStatement> containedStatements = new();
        IDictionary<string, ProgVariableTypes> localVariables =
            new Dictionary<string, ProgVariableTypes>(variableSpace);

        if (!localVariables.ContainsKey(varName))
        {
            localVariables[varName] = ProgVariableTypes.Number;
        }

        if (localVariables.ContainsKey(varName) &&
            !localVariables[varName].CompatibleWith(ProgVariableTypes.Number))
        {
            return CompileInfo.GetFactory()
                              .CreateError("For Loop's variable was already declared as a non-number.", lineNumber);
        }

        int currentLine = lineNumber;
        while (lines.Any())
        {
            string line = lines.First();
            if (ForLoopEndCompileRegex.IsMatch(line))
            {
				var maximumIterations = FutureProg.CurrentCompilationContext == FutureProgCompilationContext.StandardFutureProg
					? (int?)null
					: DefaultMaximumIterations;
				return CompileInfo.GetFactory()
				                  .CreateNew(new ForLoop(function, varName, containedStatements, maximumIterations), variableSpace,
					                  lines.Skip(1),
					                  lineNumber, currentLine + 1);
            }

            ICompileInfo statementInfo = FutureProg.CompileNextStatement(lines, localVariables, currentLine + 1, gameworld);
            if (statementInfo.IsError)
            {
                return CompileInfo.GetFactory()
                                  .CreateError(statementInfo.ErrorMessage, statementInfo.ErrorLineNumber);
            }

            if (!statementInfo.IsComment)
            {
                containedStatements.Add(statementInfo.CompiledStatement);
            }

            lines = statementInfo.RemainingLines;
            currentLine = statementInfo.EndingLineNumber;
            localVariables = statementInfo.VariableSpace;
        }

        return CompileInfo.GetFactory()
                          .CreateError("For loop did not have a matching end for statement.", lineNumber);
    }

    private static string ColouriseStatement(string line)
    {
        Match match = ForLoopCompileRegex.Match(line);
        return
            $"{"for".Colour(Telnet.Blue, Telnet.Black)} ({match.Groups[1].Value} : {FunctionHelper.ColouriseFunction(match.Groups[2].Value)})";
    }

    private static string ColouriseStatementDarkMode(string line)
    {
        Match match = ForLoopCompileRegex.Match(line);
        return
            $"{"for".Colour(Telnet.KeywordPink)} ({match.Groups[1].Value.Colour(Telnet.VariableCyan)} : {FunctionHelper.ColouriseFunction(match.Groups[2].Value, true)})";
    }

    public static void RegisterCompiler()
    {
        FutureProg.RegisterStatementCompiler(
            new Tuple
            <Regex,
                Func
                <IEnumerable<string>, IDictionary<string, ProgVariableTypes>, int, IFuturemud, ICompileInfo>>(
                ForLoopCompileRegex, ForLoopCompile),
			FutureProgCompilationContext.StandardFutureProg,
			FutureProgCompilationContext.ComputerFunction,
			FutureProgCompilationContext.ComputerProgram
        );

        FutureProg.RegisterStatementColouriser(
            new Tuple<Regex, Func<string, string>>(ForLoopCompileRegex, ColouriseStatement)
        );

        FutureProg.RegisterStatementColouriser(
            new Tuple<Regex, Func<string, string>>(ForLoopCompileRegex, ColouriseStatementDarkMode), true
        );

        FutureProg.RegisterStatementHelp("for",
            @"The FOR statement is used to create a loop that loops a certain number of times, and stores a variable that records the number of the iteration.

A FOR loop is ended by a corresponding #Hend for#0 statement. All the lines in between the FOR statement and the END statement are the code that is run each iteration.

You can also exit the loop early with a #Hbreak#0 statement, or you can skip to the next iteration of the loop with a #Hcontinue#0 statement.

Within each iteration, a variable with the specified name holds the current iteration number. The iteration starts at 1, and goes through to the target number (inclusive).

The syntax for this statement is:

	#Ofor#0 (iterationvariablename : #2numberfunction#0)
		#2// Loop payload
	#Oend for#0

For example:

	#Ovar#0 sum #Las#0 number
	#Msum#0 = #20#0
	#Ofor#0 (i : #210#0)
		#Msum#0 = #M@sum#0 + #M@i#0
	#Oend for#0
	#Oconsole#0 (#N""The sum of all the numbers from 1 to 10 is ""#0 + #M@sum#0)

The scope of the variable declared as the iteration variable is limited to being used inside the code block of the loop.",
            "break, continue, end");
    }

	public override StatementResult Execute(IVariableSpace variables)
	{
		StatementResult repetitionsResult = RepetitionsFunction.Execute(variables);
		if (repetitionsResult != StatementResult.Normal)
		{
			return repetitionsResult;
		}

		if (!TryGetIterationCount((decimal?)RepetitionsFunction.Result?.GetObject ?? 0.0M, MaximumIterations,
			out var repetitions, out var errorMessage))
		{
			ErrorMessage = errorMessage;
			return StatementResult.Error;
		}

		if (repetitions <= 0)
		{
			return StatementResult.Normal;
		}

		LocalVariableSpace localVariables = new(variables);
		// Zero-based counting terminates even when repetitions is Int32.MaxValue.
		for (int i = 0; i < repetitions; i++)
		{
			WorldProgCallback.Checkpoint();
			localVariables.ClearLocalVariables();
			localVariables.SetVariable(LoopVarName, new NumberVariable(i + 1));

			foreach (IStatement statement in ContainedBlock)
			{
				WorldProgCallback.Checkpoint();
				StatementResult result = statement.Execute(localVariables);
				if (result == StatementResult.Break)
				{
					return StatementResult.Normal;
				}

				if (result == StatementResult.Continue)
				{
					break;
				}

				switch (result)
				{
					case StatementResult.Return:
						return StatementResult.Return;
					case StatementResult.Error:
						ErrorMessage = statement.ErrorMessage;
						return StatementResult.Error;
				}
			}
		}

		return StatementResult.Normal;
	}
}
