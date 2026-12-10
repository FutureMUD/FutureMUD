using MudSharp.Database;
using MudSharp.Framework.Save;
using MudSharp.Models;

namespace MudSharp.Construction.Autobuilder.Areas;

public abstract class AutobuilderAreaBase : SaveableItem, IAutobuilderArea, IHaveFuturemud
{
    public sealed override string FrameworkItemType => "AutobuilderArea";

    protected readonly List<IAutobuilderParameter> _parameters = new();

    public IEnumerable<IAutobuilderParameter> Parameters => _parameters;

    protected AutobuilderAreaBase(string name, IFuturemud gameworld, string type)
    {
        Gameworld = gameworld;
        _name = name;
        ShowCommandByLine = "An undescribed autobuilder area template";
        using (new FMDB())
        {
            AutobuilderAreaTemplate dbitem = new()
            {
                Name = name,
                TemplateType = type,
                Definition = SaveToXml().ToString()
            };
            FMDB.Context.AutobuilderAreaTemplates.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }

        SetupParameters();
    }

    protected AutobuilderAreaBase(Models.AutobuilderAreaTemplate area, IFuturemud gameworld)
    {
        _id = area.Id;
        _name = area.Name;
        Gameworld = gameworld;
        LoadFromXml(XElement.Parse(area.Definition));
        SetupParameters();
    }

    protected abstract void LoadFromXml(XElement element);

    protected abstract XElement SaveToXml();

    public sealed override void Save()
    {
        AutobuilderAreaTemplate dbitem = FMDB.Context.AutobuilderAreaTemplates.Find(Id);
        dbitem.Name = Name;
        dbitem.Definition = SaveToXml().ToString();
        Changed = false;
    }

    protected abstract void SetupParameters();

    public (bool Success, string ErrorMessage, IEnumerable<object> Arguments) TryArguments(ICharacter builder,
        StringStack ss)
    {
        List<object> args = new();
        foreach (IAutobuilderParameter item in Parameters)
        {
            string arg = ss.PopSpeech();
            if (string.IsNullOrEmpty(arg))
            {
                if (!item.IsOptional)
                {
                    return (false, item.MissingErrorMessage, new object[] { });
                }

                args.Add(null);
                continue;
            }

            if (!item.IsValidArgument(arg, args.ToArray()))
            {
                return (false, item.WhyIsNotValidArgument(arg, args.ToArray()), new object[] { });
            }

            args.Add(item.GetArgument(arg));
        }

        return (true, string.Empty, args);
    }

    public abstract IEnumerable<IRoom> ExecuteTemplate(ICharacter builder, IEnumerable<object> arguments);

    public abstract string Show(ICharacter builder);

    public string ShowCommandByLine { get; protected set; }

    public abstract string SubtypeHelpText { get; }

    internal override bool TryNormaliseNameForBulkRename(string proposedName, out string normalisedName,
        out string error)
    {
        if (!base.TryNormaliseNameForBulkRename(proposedName, out normalisedName, out error))
        {
            return false;
        }

        if (AutobuilderFactory.IsUnavailableAreaNameReserved(Gameworld, normalisedName))
        {
            error = "That name is reserved by an unavailable saved area template. Names must be unique.";
            return false;
        }

        return true;
    }

    public virtual bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "name":
                return BuildingCommandName(actor, command);
            case "byline":
            case "summary":
                return BuildingCommandSummary(actor, command);
            default:
                actor.OutputHandler.Send($@"You can use the following options with this autobuilder area template:

	#3name <name>#0 - renames the template
	#3summary <text>#0 - edits the summary byline for LIST and SHOW{SubtypeHelpText}".SubstituteANSIColour());
                return false;
        }
    }

    protected bool BuildingCommandName(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What new name do you want to give to this autobuilder area template?");
            return false;
        }

        string name = command.SafeRemainingArgument.TitleCase();
        if (AutobuilderFactory.IsAreaNameInUse(Gameworld, name))
        {
            actor.OutputHandler.Send(
                "There is already an autobuilder area template with that name. Names must be unique.");
            return false;
        }

        actor.OutputHandler.Send(
            $"You rename the autobuilder area template formerly known as {_name.ColourName()} to {name.ColourName()}.");
        _name = name;
        Changed = true;
        return true;
    }

    protected bool BuildingCommandSummary(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "What text do you want to set for the summary for this autobuilder area template in the LIST and SHOW commands?");
            return false;
        }

        ShowCommandByLine = command.SafeRemainingArgument;
        Changed = true;
        actor.OutputHandler.Send(
            $"This autobuilder area template will now have the following summary text in the LIST and SHOW commands:\n{ShowCommandByLine.ColourCommand()}");
        return true;
    }

    public abstract IAutobuilderArea Clone(string newName);
}
