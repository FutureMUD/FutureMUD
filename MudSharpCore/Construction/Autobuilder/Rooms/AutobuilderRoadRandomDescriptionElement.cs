using System.Text.RegularExpressions;

namespace MudSharp.Construction.Autobuilder.Rooms;

public class AutobuilderRoadRandomDescriptionElement : AutobuilderRandomDescriptionElement
{
    public static Regex ReplacementRegex = new("\\$(?<dash>dash)?(?<the>the)?directions");

    public Regex TagRegex { get; private set; }

    public AutobuilderRoadRandomDescriptionElement(IFuturemud gameworld) : base(gameworld)
    {
        RefreshTagRegex();
    }

    public AutobuilderRoadRandomDescriptionElement(XElement root, IFuturemud gameworld) : base(root, gameworld)
    {
        RefreshTagRegex();
    }

	public override IAutobuilderRandomDescriptionElement Clone()
	{
		return new AutobuilderRoadRandomDescriptionElement(SaveToXml(), Gameworld);
	}

    private void RefreshTagRegex()
    {
        string selector = Tags.FirstOrDefault();
        TagRegex = selector == null
            ? new Regex("(?!)")
            : new Regex($@"\A{Regex.Escape(selector)}=(?<directions>.+)\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    #region Overrides of AutobuilderRandomDescriptionElement

    protected override bool BuildingCommandTag(ICharacter actor, StringStack command)
    {
        bool @base = base.BuildingCommandTag(actor, command);
        RefreshTagRegex();

        return @base;
    }

    protected override bool BuildingCommandName(ICharacter actor, StringStack command)
    {
        bool @base = base.BuildingCommandName(actor, command);
        if (!@base)
        {
            actor.OutputHandler.Send(@"You can also use the following road-tag related options:

    $directions - a list of directions, e.g. ""North, West and South""
    $thedirections - a list of directions with articles, e.g. ""the North, the West and the South""
    $dashdirections - a list of directions separated by dashes, e.g. ""North-South""");
        }

        return @base;
    }

    protected override bool BuildingCommandText(ICharacter actor, StringStack command)
    {
        bool @base = base.BuildingCommandText(actor, command);
        if (!@base)
        {
            actor.OutputHandler.Send(@"You can also use the following road-tag related options:

    $directions - a list of directions, e.g. ""North, West and South""
    $thedirections - a list of directions with articles, e.g. ""the North, the West and the South""
    $dashdirections - a list of directions separated by dashes, e.g. ""North-South""");
        }

        return @base;
    }

    public override string Show(ICharacter actor)
    {
        if (!Tags.Any())
        {
            return
                $"{base.Show(actor)}\n\n{"Note: This element type must always have at least one tag".Colour(Telnet.Red)}";
        }

        return
            $"{base.Show(actor)}\n\n{$"Note: Tries to match tags in the form {Tags.First()}=directions, e.g. {Tags.First()}=s,sw".ColourCommand()}";
    }

    #endregion

    public override XElement SaveToXml()
    {
        return new XElement("Description",
            new XAttribute("type", "road"),
            new XAttribute("mandatory", MandatoryIfValid),
            new XAttribute("fixedposition", MandatoryPosition),
            new XElement("Text", new XCData(Text)),
            new XElement("RoomNameText", new XCData(RoomNameText)),
            new XElement("Weight", Weight),
            new XElement("Tags", Tags.ListToCommaSeparatedValues()),
            new XElement("Terrains",
                from terrain in Terrains
                select new XElement("Terrain", terrain.Id)
            )
        );
    }

    public override bool Applies(ITerrain terrain, IEnumerable<string> tags)
    {
        return (!Terrains.Any() ||
                Terrains.Contains(terrain)) && tags.Any(x => TagRegex.IsMatch(x)) &&
               Tags.Skip(1).All(required => tags.Contains(required, StringComparer.OrdinalIgnoreCase));
    }

    public override (string RoomName, string DescriptionText) TextForTags(ITerrain terrain, IEnumerable<string> tags)
    {
        string matchingTag = tags.FirstOrDefault(x => TagRegex.IsMatch(x));
        if (matchingTag == null)
        {
            return (RoomNameText, Text);
        }

        List<CardinalDirection> directions = TagRegex.Match(matchingTag).Groups["directions"].Value.Split(',')
                                 .Select(x => Constants.CardinalDirectionStringToDirection[x]).ToList();

        string Evaluator(Match match)
        {
            if (match.Groups["dash"].Length > 0)
            {
                return directions.Select(x => x.Describe()).ListToCommaSeparatedValues("-");
            }

            if (match.Groups["the"].Length > 0)
            {
                return directions.Select(x => x.Describe()).ListToString("the ");
            }

            return directions.Select(x => x.Describe()).ListToString();
        }

		string SubstituteDirections(string text) => ReplacementRegex.Replace(text, Evaluator);
		return (RoomProgMarkup.TransformOrdinary(RoomNameText, SubstituteDirections),
			RoomProgMarkup.TransformOrdinary(Text, SubstituteDirections));
    }
}
