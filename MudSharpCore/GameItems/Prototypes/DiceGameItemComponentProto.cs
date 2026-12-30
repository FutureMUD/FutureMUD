using MudSharp.Accounts;
using MudSharp.Framework.Revision;
using MudSharp.GameItems.Components;
using System.Text.RegularExpressions;

#nullable enable annotations

namespace MudSharp.GameItems.Prototypes;

public class DiceGameItemComponentProto : GameItemComponentProto, IDicePrototype
{
    public override string TypeDescription => "Dice";

    private readonly List<string> _faces = new();
    public IEnumerable<string> Faces => _faces;

    private readonly Dictionary<int, double> _faceProbabilities = new();
    public IReadOnlyDictionary<int, double> FaceProbabilities => _faceProbabilities;
    public int DicePerItem { get; private set; } = 1;
    public bool IsFair => _faces.Count > 0 && _faceProbabilities.Values.All(x => x == _faceProbabilities[0]);
    private const int MaximumDicePerItem = 100;

    #region Constructors

    protected DiceGameItemComponentProto(IFuturemud gameworld, IAccount originator) : base(gameworld, originator,
        "Dice")
    {
        _faces.AddRange(new[] { "1", "2", "3", "4", "5", "6" });
        _faceProbabilities.Add(0, 1.0);
        _faceProbabilities.Add(1, 1.0);
        _faceProbabilities.Add(2, 1.0);
        _faceProbabilities.Add(3, 1.0);
        _faceProbabilities.Add(4, 1.0);
        _faceProbabilities.Add(5, 1.0);
    }

    protected DiceGameItemComponentProto(MudSharp.Models.GameItemComponentProto proto, IFuturemud gameworld) : base(
        proto, gameworld)
    {
    }

    protected override void LoadFromXml(XElement root)
    {
        var count = (int?)root.Attribute("DicePerItem") ?? 1;
        DicePerItem = count is >= 1 and <= MaximumDicePerItem ? count : 1;
        _faces.AddRange(root.Element("Faces").Elements().Select(x => x.Value));

        // The old stock d20 had a missing CDATA terminator and a spurious twenty-first weight.
        if (_faces.Count == 19 && _faces[12].StartsWith("13]></Face>", StringComparison.Ordinal) &&
            _faces[12].EndsWith("<Face><![CDATA[14", StringComparison.Ordinal))
        {
            _faces[12] = "13";
            _faces.Insert(13, "14");
        }

        // Early versions left holes in the indexes when a builder removed a face.
        // Compact the remaining weights in face order, preserving zero-weight faces.
        var weights = root.Element("Weights").Elements()
            .OrderBy(x => (int)x.Element("Face"))
            .Select(x => (double)x.Element("Probability"))
            .Take(_faces.Count)
            .ToArray();
        for (var i = 0; i < _faces.Count; i++)
        {
            _faceProbabilities[i] = i < weights.Length && double.IsFinite(weights[i]) && weights[i] >= 0
                ? weights[i] : 1.0;
        }

        var total = _faceProbabilities.Values.Sum();
        if (total <= 0.0 || !double.IsFinite(total))
        {
            for (var i = 0; i < _faces.Count; i++)
            {
                _faceProbabilities[i] = 1.0;
            }
        }
    }

    #endregion

    #region Saving

    protected override string SaveToXml()
    {
        return new XElement("Definition",
            DicePerItem == 1 ? null : new XAttribute("DicePerItem", DicePerItem),
            new XElement("Faces", from face in Faces select new XElement("Face", new XCData(face))),
            new XElement("Weights",
                from face in FaceProbabilities
                select new XElement("Weight", new XElement("Face", face.Key), new XElement("Probability", face.Value)))
        ).ToString();
    }

    #endregion

    #region Component Instance Initialising Functions

    public override IGameItemComponent CreateNew(IGameItem parent, ICharacter? loader = null, bool temporary = false)
    {
        return new DiceGameItemComponent(this, parent, temporary);
    }

    public override IGameItemComponent LoadComponent(MudSharp.Models.GameItemComponent component, IGameItem parent)
    {
        return new DiceGameItemComponent(component, this, parent);
    }

    #endregion

    #region Initialisation Tasks

    public static void RegisterComponentInitialiser(GameItemComponentManager manager)
    {
        manager.AddBuilderLoader("Dice".ToLowerInvariant(), true,
            (gameworld, account) => new DiceGameItemComponentProto(gameworld, account));
        manager.AddDatabaseLoader("Dice", (proto, gameworld) => new DiceGameItemComponentProto(proto, gameworld));

        manager.AddTypeHelpInfo(
            "Dice",
            $"Makes the item into a {"[dice]".Colour(Telnet.Yellow)} that can be rolled.",
            BuildingHelpText
        );
    }

    public override IEditableRevisableItem CreateNewRevision(ICharacter initiator)
    {
        return CreateNewRevision(initiator, (proto, gameworld) => new DiceGameItemComponentProto(proto, gameworld));
    }

    #endregion

    #region Building Commands

    private const string BuildingHelpText =
        "You can use the following options with this component:\n\tname <name> - sets the name of the component\n\tdesc <desc> - sets the description of the component\n\ttemplate d<x> - sets the faces of each die to a dX\n\tcount <number> - sets how many dice roll per item (default 1)\n\tface add <new> - adds a new face\n\tface <#/name> weight <%> - sets the relative weight of this face\n\tface <#/name> text <value> - changes the face label\n\tface remove <#/name> - removes a face\n\tface swap <#/name> <#/name> - swaps the position of two faces in the list.";

    public override string ShowBuildingHelp => BuildingHelpText;

    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "count":
                if (!int.TryParse(command.SafeRemainingArgument, out var count) ||
                    count is < 1 or > MaximumDicePerItem)
                {
                    actor.OutputHandler.Send($"Choose a number of dice from {1.ToString("N0", actor).ColourValue()} to {MaximumDicePerItem.ToString("N0", actor).ColourValue()} per item.");
                    return false;
                }

                DicePerItem = count;
                Changed = true;
                actor.OutputHandler.Send($"Each item now rolls {count.ToString("N0", actor).ColourValue()} {(count == 1 ? "die" : "dice")}.");
                return true;
            case "face":
                return BuildingCommandFace(actor, command);
            case "template":
                return BuildingCommandTemplate(actor, command);
            default:
                return base.BuildingCommand(actor, command);
        }
    }

    private static readonly Regex NumericalDiceRegex = new(@"^[dD](?<sides>\d+)$");

    private bool BuildingCommandTemplate(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"Which template do you want for this die? Use numbered dice in the form of {"dX".ColourCommand()}.");
            return false;
        }

        string template = command.PopSpeech();
        if (int.TryParse(NumericalDiceRegex.Match(template).Groups["sides"].Value, out var sides))
        {
            if (sides < 4)
            {
                actor.OutputHandler.Send("The minimum number of sides for a numbered die is 4.");
                return false;
            }

            if (sides > 100)
            {
                actor.OutputHandler.Send("The maximum number of sides for a numbered die is 100.");
                return false;
            }

            _faces.Clear();
            _faceProbabilities.Clear();
            for (int i = 1; i <= sides; i++)
            {
                _faces.Add(i.ToString("F0"));
                _faceProbabilities[i - 1] = 1.0;
            }

            Changed = true;
            actor.OutputHandler.Send($"You reset the faces to a {$"d{sides}".ColourValue()} template.");
            return true;
        }

        actor.OutputHandler.Send("At this stage only dX style templates are supported.");
        return false;
    }

    private bool BuildingCommandFace(ICharacter actor, StringStack command)
    {
        var faceText = command.PopSpeech();
        switch (faceText.ToLowerInvariant())
        {
            case "add":
                return BuildingCommandFaceAdd(actor, command);
            case "delete":
            case "remove":
            case "del":
            case "rem":
                return BuildingCommandFaceRemove(actor, command);
            case "swap":
            case "switch":
                return BuildingCommandSwap(actor, command);
        }

        int faceIndex;
        // Also accept the weight-first order advertised by the original builder help.
        var weightFirst = faceText.EqualTo("weight") && !_faces.Any(x => x.EqualTo(faceText));
        if (weightFirst)
        {
            faceText = command.PopSpeech();
        }

        if (string.IsNullOrWhiteSpace(faceText))
        {
            actor.OutputHandler.Send("Which face do you want to edit?");
            return false;
        }

        if (int.TryParse(faceText, out int value))
        {
            if (string.IsNullOrEmpty(Faces.ElementAtOrDefault(value - 1)))
            {
                actor.OutputHandler.Send("There is no face at that position.");
                return false;
            }

            faceIndex = value - 1;
        }
        else
        {
            string face = Faces.FirstOrDefault(x => x.EqualTo(faceText)) ?? Faces.FirstOrDefault(x =>
                x.StartsWith(faceText, StringComparison.InvariantCultureIgnoreCase));
            if (string.IsNullOrEmpty(face))
            {
                actor.OutputHandler.Send(
                    "You can either use the add, remove or swap commands, or specify a face by its value or position to edit further.");
                return false;
            }

            faceIndex = _faces.IndexOf(face);
        }

        switch (weightFirst ? "weight" : command.PopSpeech().ToLowerInvariant())
        {
            case "weight":
            case "probability":
            case "chance":
            case "prob":
                return BuildingCommandWeight(actor, command, faceIndex);
            case "text":
            case "face":
            case "value":
            case "set":
                return BuildingCommandText(actor, command, faceIndex);
            default:
                actor.OutputHandler.Send("You can either choose to change the value or the weight of that face.");
                return false;
        }
    }

    private bool BuildingCommandText(ICharacter actor, StringStack command, int faceIndex)
    {
        string face = _faces.ElementAt(faceIndex);
        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"What do you want to change the face value of {face.ColourValue()} to?");
            return false;
        }

        string faceValue = command.PopSpeech();
        actor.OutputHandler.Send($"You change the face value of {face.ColourValue()} to {faceValue.ColourValue()}.");
        _faces[faceIndex] = faceValue;
        Changed = true;
        return true;
    }

    private bool BuildingCommandWeight(ICharacter actor, StringStack command, int faceIndex)
    {
        string face = _faces.ElementAt(faceIndex);
        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"What probability of rolling {face.ColourValue()} do you want to set?");
            return false;
        }

        if (!NumberUtilities.TryParsePercentage(command.PopSpeech(), out double value) ||
            !double.IsFinite(value) || value < 0.0)
        {
            actor.OutputHandler.Send("Use a non-negative, finite percentage for the face weight.");
            return false;
        }

        var total = _faceProbabilities.Where(x => x.Key != faceIndex).Sum(x => x.Value) + value;
        if (!double.IsFinite(total) || total <= 0.0)
        {
            actor.OutputHandler.Send("The die must have a finite total weight and at least one possible result.");
            return false;
        }

        _faceProbabilities[faceIndex] = value;
        actor.OutputHandler.Send(
            $"The relative weight of {face.ColourValue()} is now {value.ToString("P0", actor).ColourValue()}.");
        Changed = true;
        return true;
    }

    private bool BuildingCommandSwap(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What is the first face that you want to swap?");
            return false;
        }

        int index1;
        string face1;
        if (int.TryParse(command.PopSpeech(), out int value))
        {
            face1 = _faces.ElementAtOrDefault(value - 1);
            if (string.IsNullOrEmpty(face1))
            {
                actor.OutputHandler.Send("There is no face at the first position you specified.");
                return false;
            }

            index1 = value - 1;
        }
        else
        {
            face1 = _faces.FirstOrDefault(x => x.EqualTo(command.Last)) ?? _faces.FirstOrDefault(x =>
                x.StartsWith(command.Last, StringComparison.InvariantCultureIgnoreCase));
            if (string.IsNullOrEmpty(face1))
            {
                actor.OutputHandler.Send("There is no face with the first value you specified.");
                return false;
            }

            index1 = _faces.IndexOf(face1);
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What is the second face that you want to swap positions with the first?");
            return false;
        }

        int index2;
        string face2;
        if (int.TryParse(command.PopSpeech(), out value))
        {
            face2 = _faces.ElementAtOrDefault(value - 1);
            if (string.IsNullOrEmpty(face2))
            {
                actor.OutputHandler.Send("There is no face at the first position you specified.");
                return false;
            }

            index2 = value - 1;
        }
        else
        {
            face2 = _faces.FirstOrDefault(x => x.EqualTo(command.Last)) ?? _faces.FirstOrDefault(x =>
                x.StartsWith(command.Last, StringComparison.InvariantCultureIgnoreCase));
            if (string.IsNullOrEmpty(face2))
            {
                actor.OutputHandler.Send("There is no face with the first value you specified.");
                return false;
            }

            index2 = _faces.IndexOf(face2);
        }

        if (index1 == index2)
        {
            actor.OutputHandler.Send("You cannot swap a face with itself.");
            return false;
        }

        double prob1 = _faceProbabilities[index1];
        double prob2 = _faceProbabilities[index2];
        _faces.SwapByIndex(index1, index2);
        _faceProbabilities[index1] = prob2;
        _faceProbabilities[index2] = prob1;
        Changed = true;
        actor.OutputHandler.Send($"You swap the order of faces {face1.ColourValue()} and {face2.ColourValue()}.");
        return true;
    }

    private bool BuildingCommandFaceRemove(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which face do you want to remove?");
            return false;
        }

        int index;
        string face;
        if (int.TryParse(command.PopSpeech(), out int value))
        {
            face = _faces.ElementAtOrDefault(value - 1);
            if (string.IsNullOrEmpty(face))
            {
                actor.OutputHandler.Send("There is no face at that position to remove.");
                return false;
            }

            index = value - 1;
        }
        else
        {
            face = _faces.FirstOrDefault(x => x.EqualTo(command.Last)) ?? _faces.FirstOrDefault(x =>
                x.StartsWith(command.Last, StringComparison.InvariantCultureIgnoreCase));
            if (string.IsNullOrEmpty(face))
            {
                actor.OutputHandler.Send("There is no face with the value you specified to remove.");
                return false;
            }

            index = _faces.IndexOf(face);
        }

        if (!_faceProbabilities.Any(x => x.Key != index && x.Value > 0.0))
        {
            actor.OutputHandler.Send("The die must retain at least one possible result.");
            return false;
        }

        _faces.RemoveAt(index);
        for (var i = index; i < _faces.Count; i++)
        {
            _faceProbabilities[i] = _faceProbabilities[i + 1];
        }

        _faceProbabilities.Remove(_faces.Count);
        Changed = true;
        actor.OutputHandler.Send($"You remove the {face.ColourValue()} face from this die.");
        return true;
    }

    private bool BuildingCommandFaceAdd(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What value do you want to give to this new face?");
            return false;
        }

        _faces.Add(command.PopSpeech());
        _faceProbabilities[_faces.Count - 1] = 1.0;
        actor.OutputHandler.Send($"You add a new face to this die with the value of {command.Last.ColourValue()}.");
        Changed = true;
        return true;
    }

    #endregion

    public override string ComponentDescriptionOLC(ICharacter actor)
    {
        List<string> faceWeights = new();
        for (int i = 0; i < _faces.Count; i++)
        {
            faceWeights.Add(FaceProbabilities[i].ToString("P0", actor).ColourValue());
        }

        return string.Format(actor, "{0} (#{1:N0}r{2:N0}, {3})\r\n\r\nDice per item: {6}\r\nFaces: {4}. {5}",
            "Dice Game Item Component".Colour(Telnet.Cyan),
            Id,
            RevisionNumber,
            Name,
            Faces.Select(x => x.ColourValue()).ListToString(),
            IsFair
                ? "All faces have equal weight."
                : $"The face weights are {faceWeights.ListToString()}.",
            DicePerItem.ToString("N0", actor).ColourValue()
        );
    }
}
