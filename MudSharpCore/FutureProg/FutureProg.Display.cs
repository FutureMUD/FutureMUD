#nullable enable

using MudSharp.FutureProg.Functions.BuiltIn;
using MudSharp.FutureProg.Functions.Characters;
using MudSharp.FutureProg.Functions.Climate;
using MudSharp.FutureProg.Functions.Register;
using MudSharp.FutureProg.Functions.Textual;
using MudSharp.FutureProg.Statements;

namespace MudSharp.FutureProg;

public partial class FutureProg
{
	// Record the actual statements and native calls chosen by the compiler. Do not infer
	// safety from a prog's name, Public flag, comments, or a scan of its source text.
	[ThreadStatic] private static FutureProg? _compiling;
	[ThreadStatic] private static bool _displaying;
	private string? _displayRestriction;
	private List<DisplayCall>? _displayCalls;
	private ProgVariableTypes _compiledReturnType;
	private bool _currentSource;

	private readonly record struct DisplayCall(string Name, IFutureProg Target, ProgVariableTypes ReturnType,
		ProgVariableTypes[] Arguments);

	internal static void RecordDisplayCall(string name, IFutureProg target, ProgVariableTypes[] arguments)
	{
		if (_compiling is { } caller)
			(caller._displayCalls ??= []).Add(new(name, target, target.ReturnType, arguments));
	}

	internal static void RecordIndexerWrite()
	{
		if (_compiling is { } caller)
			caller._displayRestriction ??= "index assignments are not permitted in display progs";
	}

	internal bool HasCurrentCompilation
	{
		get
		{
			if (!_currentSource || _compiledReturnType != ReturnType ||
			    _executionParameters.Length != NamedParameters.Count) return false;
			for (var i = 0; i < _executionParameters.Length; i++)
			{
				var parameter = _executionParameters[i];
				if (parameter.Type != NamedParameters[i].Item1 ||
				    !parameter.Name.Equals(NamedParameters[i].Item2, StringComparison.OrdinalIgnoreCase)) return false;
			}

			return true;
		}
	}

	internal string? DisplayError => CheckDisplayCalls(null);

	// Compiled invocations hold the actual helper object. A helper can be deleted,
	// renamed or recompiled independently after the containing prog was saved.
	private string? CheckDisplayCalls(HashSet<FutureProg>? visited)
	{
		if (!HasCurrentCompilation) return "not compiled for the current source";
		if (_displayRestriction is not null || _displayCalls is null) return _displayRestriction;

		visited ??= new(ReferenceEqualityComparer.Instance);
		if (!visited.Add(this)) return null;
		if (visited.Count > 64) return "too many helpers for display";
		foreach (var call in _displayCalls)
		{
			if (call.Target is not FutureProg helper ||
			    !ReferenceEquals(Gameworld.FutureProgs.Get(helper.Id), helper) ||
			    !call.Name.Equals(helper.FunctionName, StringComparison.OrdinalIgnoreCase) ||
			    call.ReturnType != helper.ReturnType || !helper.MatchesParameters(call.Arguments) ||
			    helper.CheckDisplayCalls(visited) is not null)
				return "a referenced helper is unavailable or unsafe for display";
		}

		return null;
	}

	// A display call can reach other user-defined progs, including through native lookups.
	// Apply the same restrictions on entry to each, with no use or publication of static results.
	internal readonly struct DisplayScope : IDisposable
	{
		private readonly bool _previous;
		public DisplayScope()
		{
			_previous = _displaying;
			_displaying = true;
		}

		public void Dispose() => _displaying = _previous;
	}

	private void CheckDisplayStatement(IStatement? statement)
	{
		if (statement is null or Return or DeclareVariable or DeclareAndAssignVariable or SetVariable
		    or IfBlock or Switch or Break or Continue or ForLoop or ForEachLoop or WhileLoop
		    or TimesEqualsVariable or DivideEqualsVariable or ModulusEqualsVariable or PowerEqualsVariable
		    or PlusEqualsVariable { ChangesCollection: false } or MinusEqualsVariable { ChangesCollection: false })
			return;

		_displayRestriction ??= $"{statement.GetType().Name} is not permitted in display progs";
	}

	private void CheckDisplayFunction(string name, IFunction? function)
	{
		// Opt in query and formatting operations. A new world-changing built-in must
		// never become available to rendering just because it returns Boolean or Text.
		if (function is null or NullFunction or IsNullFunction or IfNullFunction or LogicalNotFunction
		    or HowSeenFunction or GetRegisterFunction or IsAdminFunction or IsTaggedFunction or IsAnimalFunction
		    or GetTraitFunction or GetTraitCapFunction or GetCharacteristicFunction or GetLightFunction
		    or ToKnowledgeFunction or ToTraitFunction or ToLanguageFunction or ToScriptFunction or ToMeritFunction
		    or ToLocationFunction or LocationByUniqueNameFunction or ToAreaFunction or ToZoneFunction
		    or ToShardFunction or ToTerrain or ToClanFunction or ToCultureFunction or ToRaceFunction
		    or ToTextFunction or ToNumberFunction or ToGenderFunction or FrameworkItemLookupFunction
		    or ContainsFunction or IndexOfFunction or GetIndexFunction or CollectionUtilityFunction
		    or TextUtilityFunction or SplitText or ConcatStringCollectionFunction or Substring or ToRoman
		    or MaxFunction or MinFunction or TimeOfDayFunction or CanSeeFunction or CharacterStatusQueryFunction
		    or Functions.Mathematical.Ceiling or Functions.Mathematical.Floor or Functions.Mathematical.Round
		    or Functions.DateTime.BetweenFunction or Functions.DateTime.NowFunction or Functions.DateTime.MudNowFunction
		    or Functions.DateTime.TodayFunction or Functions.DateTime.DateTimeComponentFunction
		    or Functions.DateTime.DateToTextFunction or Functions.DateTime.MudDateToTextFunction
		    or Functions.Celestials.MoonPhaseFunction or Functions.Celestials.CelestialElevationFunction
		    or Functions.Celestials.CelestialPositionFunction or Functions.Celestials.AstronomicalEventFunction)
			return;

		_displayRestriction ??= $"{name} is not permitted in display progs";
	}
}
