using MudSharp.Construction;
using MudSharp.Framework.Revision;
using MudSharp.FutureProg.Variables;

namespace MudSharp.FutureProg.Functions.Location;

internal class NameRoom : BuiltInFunction
{
    public IFuturemud Gameworld { get; set; }

    #region Static Initialisation

    public static void RegisterFunctionCompiler()
    {
        FutureProg.RegisterBuiltInFunctionCompiler(
            new FunctionCompilerInformation(
                "NameCell".ToLowerInvariant(),
                new[]
                {
                    ProgVariableTypes.Location, ProgVariableTypes.OverlayPackage,
                    ProgVariableTypes.Text
                },
                (pars, gameworld) => new NameRoom(pars, gameworld),
                new List<string>
                {
                    "room",
                    "package",
                    "name",
                },
                new List<string>
                {
                    "The room you want to name",
                    "The package that the name change belongs to",
                    "The name that you are setting for that room",
                },
				"Sets a room name. Returns false for inline prog blocks. Author those with ROOM SET NAME.",
                "Rooms",
                ProgVariableTypes.Boolean
            )
        );

        FutureProg.RegisterBuiltInFunctionCompiler(
            new FunctionCompilerInformation(
                "NameRoom".ToLowerInvariant(),
                new[]
                {
                    ProgVariableTypes.Location, ProgVariableTypes.OverlayPackage,
                    ProgVariableTypes.Text
                },
                (pars, gameworld) => new NameRoom(pars, gameworld),
                new List<string>
                {
                    "room",
                    "package",
                    "name",
                },
                new List<string>
                {
                    "The room you want to name",
                    "The package that the name change belongs to",
                    "The name that you are setting for that room",
                },
				"Sets a room name. Returns false for inline prog blocks. Author those with ROOM SET NAME. Alias for NameCell.",
                "Rooms",
                ProgVariableTypes.Boolean
            )
        );
    }

    #endregion

    #region Constructors

    protected NameRoom(IList<IFunction> parameterFunctions, IFuturemud gameworld) : base(parameterFunctions)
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

        IRoom room = (IRoom)ParameterFunctions[0].Result?.GetObject;
        if (room == null)
        {
            Result = new BooleanVariable(false);
            return StatementResult.Normal;
        }

        IRoomOverlayPackage package = (IRoomOverlayPackage)ParameterFunctions[1].Result?.GetObject;
        if (package == null)
        {
            Result = new BooleanVariable(false);
            return StatementResult.Normal;
        }

        string text = ParameterFunctions[2].Result?.GetObject?.ToString();
		// Dynamic arguments can contain player input and have no author to authorise a new call.
		if (string.IsNullOrWhiteSpace(text) || RoomProgMarkup.Contains(text))
        {
            Result = new BooleanVariable(false);
            return StatementResult.Normal;
        }

        if (package.Status != RevisionStatus.UnderDesign && package.Status != RevisionStatus.PendingRevision)
        {
            Result = new BooleanVariable(false);
            return StatementResult.Normal;
        }

        IEditableRoomOverlay overlay = room.GetOrCreateOverlay(package);
        overlay.RoomName = text;
        Result = new BooleanVariable(true);
        return StatementResult.Normal;
    }
}
