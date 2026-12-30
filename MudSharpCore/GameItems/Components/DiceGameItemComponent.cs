using MudSharp.GameItems.Prototypes;
using MudSharp.GameItems.Cards;
using MudSharp.RPG.Checks;

namespace MudSharp.GameItems.Components;

public partial class DiceGameItemComponent : CardComponent, IDice
{
    protected DiceGameItemComponentProto _prototype;
    public override IGameItemComponentProto Prototype => _prototype;
    public int DicePerItem => _prototype.DicePerItem;

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _prototype = (DiceGameItemComponentProto)newProto;
    }

    public override bool DescriptionDecorator(DescriptionType type)
    {
        return type == DescriptionType.Full || type == DescriptionType.Evaluate;
    }

    public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
        bool colour, PerceiveIgnoreFlags flags)
    {
        if (_prototype.FaceProbabilities.Count == 0 && DescriptionDecorator(type))
        {
            return $"{description}\nThis die has no faces configured.";
        }

        switch (type)
        {
            case DescriptionType.Full:
                if (InPlay)
                {
                    description += "\nThese dice are in play. Use game status to see the table.";
                }

                var faces = _prototype.Faces.Select(x => x.ColourValue()).ListToString();
                return DicePerItem == 1
                    ? $"{description}\nThis die has the following faces: {faces}."
                    : $"{description}\nThis set contains {DicePerItem.ToString("N0", voyeur).ColourValue()} dice, each with the following faces: {faces}.";
            case DescriptionType.Evaluate:
                if (voyeur is ICharacter ch)
                {
                    ICheck cheatCheck = Gameworld.GetCheck(CheckType.EvaluateDiceFairnessCheck);
                    CheckOutcome result = cheatCheck.Check(ch, Difficulty.Normal);
                    if (result.Outcome == Outcome.MajorPass)
                    {
                        return string.IsNullOrEmpty(description) ? DescribeFairness() : $"{description}\n{DescribeFairness()}";
                    }
                }

                return description;
        }

        return base.Decorate(voyeur, name, description, type, colour, flags);
    }

    private string DescribeFairness()
    {
        var weights = _prototype.FaceProbabilities;
        // Weights are relative. Compare each result with a fair die carrying the same labels,
        // including repeated symbols such as the two blanks on a Fudge die.
        var mean = weights.Values.Average();
        var results = _prototype.Faces.Select((face, index) => (face, weight: weights[index]))
            .GroupBy(x => x.face)
            .Select(group => (label: group.Key, weight: group.Average(x => x.weight)))
            .ToList();
        var tolerance = mean * 1e-12;
        var towards = results.Where(x => x.weight > mean + tolerance).Select(x => x.label.ColourValue()).ToList();
        var against = results.Where(x => x.weight < mean - tolerance).Select(x => x.label.ColourValue()).ToList();
        if (towards.Count == 0 && against.Count == 0)
        {
            return DicePerItem == 1 ? "This is a fair die." : "These are fair dice.";
        }

        var directions = new List<string>();
        if (towards.Count > 0)
        {
            directions.Add($"towards {towards.ListToString()}");
        }

        if (against.Count > 0)
        {
            directions.Add($"against {against.ListToString()}");
        }

        return $"{(DicePerItem == 1 ? "It is" : "They are")} biased {directions.ListToString()}.";
    }

    #region Constructors

    public DiceGameItemComponent(DiceGameItemComponentProto proto, IGameItem parent, bool temporary = false) : base(
        parent, proto, temporary)
    {
        _prototype = proto;
    }

    public DiceGameItemComponent(MudSharp.Models.GameItemComponent component, DiceGameItemComponentProto proto,
        IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
        SavedDefinition = component.Definition;
        LoadFromXml(XElement.Parse(component.Definition));
        _noSave = false;
    }

    public DiceGameItemComponent(DiceGameItemComponent rhs, IGameItem newParent, bool temporary = false) : base(rhs,
        newParent, temporary)
    {
        _prototype = rhs._prototype;
    }

    protected void LoadFromXml(XElement root)
    {
        Table = root.Element("Table") is { } table ? CardTable.Load(table) : null;
		_returnTo = (long?)root.Attribute("returnTo") ?? 0;
		if (_returnTo < 0 || _returnTo > 0 && Table is not null)
		{
			throw new InvalidOperationException("Inconsistent dice loan.");
		}
    }

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new DiceGameItemComponent(this, newParent, temporary);
    }

    #endregion

    #region Saving

    protected override string SaveToXml()
    {
        return SavedDefinition;
    }

    #endregion

    #region IDice Implementation

    public string Roll()
    {
        if (_prototype.FaceProbabilities.Count == 0)
        {
            return "no result";
        }

        return _prototype.Faces.ElementAt(_prototype.FaceProbabilities.GetWeightedRandom(x => x.Value).Key);
    }

    public string Roll(ICharacter cheater, string desiredFace)
    {
        if (_prototype.FaceProbabilities.Count == 0)
        {
            return "no result";
        }

        ICheck cheatCheck = Gameworld.GetCheck(CheckType.CheatAtDiceCheck);
        CheckOutcome result = cheatCheck.Check(cheater, Difficulty.Normal);
        return RollWeighted(desiredFace, result.Outcome.SuccessDegrees());
    }

    internal static double FavourMultiplier(int degrees) => degrees switch
    {
        1 => 1.2,
        2 => 1.5,
        3 => 2.75,
        _ => 1.0
    };

    private string RollWeighted(string desiredFace, int degrees)
    {
        var multiplier = FavourMultiplier(degrees);
        return _prototype.Faces.ElementAt(_prototype.FaceProbabilities.GetWeightedRandom(x =>
            _prototype.Faces.ElementAt(x.Key).EqualTo(desiredFace) ? multiplier * x.Value : x.Value).Key);
    }

    #endregion
}
