using MudSharp.Construction;

namespace MudSharp.Effects.Concrete;

public class LandmarkEffect : Effect
{
    public LandmarkEffect(IRoom owner, bool isMeetingPlace, string sphere, IFutureProg applicabilityProg = null) : base(owner, applicabilityProg)
    {
        Sphere = sphere;
        IsMeetingPlace = isMeetingPlace;
    }

    private LandmarkEffect(XElement effect, IPerceivable owner) : base(effect, owner)
    {
        XElement root = effect.Element("Effect");
        Sphere = root.Element("Sphere").Value;
        IsMeetingPlace = bool.Parse(root.Element("IsMeetingPlace").Value);
        foreach (XElement item in root.Element("ExtraTexts")?.Elements("ExtraText") ?? Enumerable.Empty<XElement>())
        {
            LandmarkDescriptionTexts.Add((long.Parse(item.Attribute("prog").Value), item.Value));
        }
    }

    public override string Describe(IPerceiver voyeur)
    {
        return $"This location is considered a {(IsMeetingPlace ? "meeting place " : "")}landmark{(string.IsNullOrEmpty(Sphere) ? "" : $" for the {Sphere.TitleCase().ColourName()} sphere")}.";
    }

    protected override string SpecificEffectType { get; } = "Landmark";

    public override bool SavingEffect { get; } = true;

    public static void InitialiseEffectType()
    {
        RegisterFactory("Landmark", (effect, owner) => new LandmarkEffect(effect, owner));
    }

    protected override XElement SaveDefinition()
    {
        return new XElement("Effect",
            new XElement("Sphere", new XCData(Sphere)),
            new XElement("IsMeetingPlace", IsMeetingPlace),
            new XElement("ExtraTexts",
                from item in LandmarkDescriptionTexts
                select new XElement("ExtraText",
                    new XAttribute("prog", item.ProgId),
                    new XCData(item.Text)
                )
            )
        );
    }

    public string Sphere { get; set; }

    public bool IsMeetingPlace { get; set; }

#nullable enable
	internal bool IsPublicOnDiscord() => IsVisibleTo(null);

	internal bool IsVisibleTo(ICharacter? reader)
	{
		// A saved filter can disappear or be repaired while this effect is still loaded.
		var id = ApplicabilityProgId;
		var filter = id == 0 ? ApplicabilityProg : Gameworld.FutureProgs.Get(id);
		if (filter is null) return id == 0;
		if (filter.MatchesParameters([ProgVariableTypes.Location, ProgVariableTypes.Character]))
			return AllowsReader(filter, Owner, reader);
		return filter.MatchesParameters([ProgVariableTypes.Location]) && AllowsReader(filter, Owner);
	}

	internal bool AllowsExtraText(long progId, ICharacter? reader)
	{
		var filter = Gameworld.FutureProgs.Get(progId);
		return filter?.MatchesParameters([ProgVariableTypes.Character]) == true && AllowsReader(filter, reader);
	}

	private bool AllowsReader(IFutureProg filter, params object?[] arguments)
	{
		if (filter.ReturnType != ProgVariableTypes.Boolean || !string.IsNullOrEmpty(filter.CompileError) ||
		    filter is FutureProg.FutureProg { HasCurrentCompilation: false }) return false;
		try
		{
			return WorldProgCallback.TryExecuteDisplay(Gameworld, filter, out var result, arguments) && result is true;
		}
		catch (Exception error)
		{
			RoomProgExecution.Report((IRoom)Owner, "landmark filter", filter.FunctionName, error.GetType().Name);
			return false;
		}
	}
#nullable restore

    public List<(long ProgId, string Text)> LandmarkDescriptionTexts { get; } = new();
}
