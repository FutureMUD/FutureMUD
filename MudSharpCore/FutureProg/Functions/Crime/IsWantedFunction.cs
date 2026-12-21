using MudSharp.FutureProg.Variables;
using MudSharp.RPG.Law;

namespace MudSharp.FutureProg.Functions.Crime;

internal class IsWantedFunction : BuiltInFunction
{
    public IFuturemud Gameworld { get; set; }

    #region Static Initialisation

    public static void RegisterFunctionCompiler()
    {
        FutureProg.RegisterBuiltInFunctionCompiler(
            new FunctionCompilerInformation(
                "IsWanted".ToLowerInvariant(),
                new[]
                {
                    ProgVariableTypes.Character, ProgVariableTypes.LegalAuthority
                }, // the parameters the function takes
                (pars, gameworld) => new IsWantedFunction(pars, gameworld),
                new List<string> { "character", "legalauthority" }, // parameter names
                new List<string>
                {
                    "The character whose wanted status you want to know",
                    "The legal authority you're checking against, or null if checking against all"
                }, // parameter help text
                "This function determines if the supplied character is wanted for arrest in the specified legal authority", // help text for the function,
                "Crime", // the category to which this function belongs,
                ProgVariableTypes.Boolean // the return type of the function
            )
        );
    }

    #endregion

    #region Constructors

    protected IsWantedFunction(IList<IFunction> parameterFunctions, IFuturemud gameworld) : base(parameterFunctions)
    {
        Gameworld = gameworld;
    }

    #endregion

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

        if (ParameterFunctions[0].Result?.GetObject is not ICharacter character)
        {
            Result = new BooleanVariable(false);
            return StatementResult.Normal;
        }

        List<ILegalAuthority> authorities = ParameterFunctions[1].Result?.GetObject is not ILegalAuthority authority
            ? Gameworld.LegalAuthorities.ToList()
            : new List<ILegalAuthority> { authority };
        foreach (ILegalAuthority item in authorities)
        {
            List<ICrime> crimes = item.KnownCrimesForIndividual(character).ToList();
            if (crimes.Any(x => !x.BailPosted && x.Law.EffectiveEnforcementStrategy() >= EnforcementStrategy.ArrestAndDetain))
            {
                Result = new BooleanVariable(true);
                return StatementResult.Normal;
            }
        }

        Result = new BooleanVariable(false);
        return StatementResult.Normal;
    }
}