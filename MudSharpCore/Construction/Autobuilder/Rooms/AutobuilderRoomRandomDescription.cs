using System.Text.RegularExpressions;
using ExpressionEngine;
using MudSharp.Commands.Trees;
using MudSharp.Database;
using MudSharp.Framework.Revision;
using MudSharp.Models;
using MudSharp.Work.Foraging;

#nullable enable
#nullable disable warnings

namespace MudSharp.Construction.Autobuilder.Rooms;

public class AutobuilderRoomRandomDescription : AutobuilderRoomBase
{
    public static void RegisterAutobuilderLoader()
    {
        AutobuilderFactory.RegisterLoader("room random description",
            (room, gameworld) => new AutobuilderRoomRandomDescription(room, gameworld));
        AutobuilderFactory.RegisterBuilderLoader("random",
            (gameworld, name) => new AutobuilderRoomRandomDescription(gameworld, name));
    }

    protected AutobuilderRoomRandomDescription(AutobuilderRoomRandomDescription rhs, string name) : base(rhs.Gameworld,
        name)
    {
        DefaultInfo = rhs.DefaultInfo;
        NumberOfRandomElements = new Expression(rhs.NumberOfRandomElements.OriginalExpression);
        AddToAllRoomDescriptions = rhs.AddToAllRoomDescriptions;
        ShowCommandByline = rhs.ShowCommandByline;
        ApplyAutobuilderTagsAsFrameworkTags = rhs.ApplyAutobuilderTagsAsFrameworkTags;
        FrameworkTagBindings = new(rhs.FrameworkTagBindings, StringComparer.OrdinalIgnoreCase);
        foreach (KeyValuePair<ITerrain, (AutobuilderRoomInfo, Expression)> info in rhs.TerrainInfos)
        {
            TerrainInfos.Add(info.Key, (info.Value.Item1, new Expression(info.Value.Item2.OriginalExpression)));
        }

		foreach (IAutobuilderRandomDescriptionElement element in rhs.RandomDescriptionElements)
		{
			RandomDescriptionElements.Add(element.Clone());
		}

        using (new FMDB())
        {
            AutobuilderRoomTemplate dbitem = new()
            {
                Name = _name,
                TemplateType = "room random description",
                Definition = SaveToXml().ToString()
            };
            FMDB.Context.AutobuilderRoomTemplates.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    public AutobuilderRoomRandomDescription(IFuturemud gameworld, string name) : base(gameworld, name)
    {
        ShowCommandByline = "A Random Room Template";
        DefaultInfo = new AutobuilderRoomInfo
        {
            DefaultTerrain = gameworld.Terrains.First(x => x.DefaultTerrain),
            RoomName = "An Undescribed Location",
            RoomDescription = "This location does not have any description",
            AmbientLightFactor = 1.0,
            OutdoorsType = gameworld.Terrains.First(x => x.DefaultTerrain).DefaultRoomOutdoorsType
        };
        NumberOfRandomElements = new Expression("2+1d2");
        AddToAllRoomDescriptions = string.Empty;
        ApplyAutobuilderTagsAsFrameworkTags = true;

        using (new FMDB())
        {
            AutobuilderRoomTemplate dbitem = new()
            {
                Name = name,
                TemplateType = "room random description",
                Definition = SaveToXml().ToString()
            };
            FMDB.Context.AutobuilderRoomTemplates.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    public AutobuilderRoomRandomDescription(AutobuilderRoomTemplate room, IFuturemud gameworld) : base(room, gameworld)
    {
    }

    public AutobuilderRoomInfo DefaultInfo { get; set; }
    public Expression NumberOfRandomElements { get; set; }
    public Dictionary<ITerrain, (AutobuilderRoomInfo, Expression)> TerrainInfos { get; } = new();
    public List<IAutobuilderRandomDescriptionElement> RandomDescriptionElements { get; } = new();
    public string AddToAllRoomDescriptions { get; protected set; }

	protected override void LoadFromXml(XElement root)
	{
		ShowCommandByline = root.Element("ShowCommandByline")?.Value ?? "A terrain-specific room without a byline.";
		AddToAllRoomDescriptions = root.Element("AddToAllRoomDescriptions")?.Value ?? string.Empty;
		XElement? defaultElement = root.Element("Default");

		foreach (XElement element in root.Element("Terrains").Elements("Terrain") ?? Enumerable.Empty<XElement>())
		{
			ITerrain terrain = Gameworld.Terrains.GetByIdOrName(element.Element("DefaultTerrain").Value);
            if (terrain == null)
            {
                continue;
            }

            AutobuilderRoomInfo roomInfo = new(element, Gameworld);
			TerrainInfos[terrain] =
				(roomInfo, new Expression(element.Element("NumberOfRandomElements")?.Value ?? "1"));
		}

		AutobuilderRoomInfo defaultInfo = new(defaultElement?.Element("Terrain") ?? root, Gameworld);
		DefaultInfo = defaultInfo;
		NumberOfRandomElements = new Expression(defaultElement?.Element("NumberOfRandomElements")?.Value ?? "1");

        foreach (XElement element in root.Element("Descriptions")?.Elements() ?? Enumerable.Empty<XElement>())
        {
            RandomDescriptionElements.Add(AutobuilderRoomDescriptionElementFactory.LoadElement(element, Gameworld));
        }

        base.LoadFromXml(root);
    }

    protected override XElement SaveToXml()
    {
		XElement result = new("Template",
			new XElement("ApplyAutobuilderTagsAsFrameworkTags", ApplyAutobuilderTagsAsFrameworkTags),
            SaveFrameworkTagBindings(),
			new XElement("ShowCommandByline", new XCData(ShowCommandByline)),
			new XElement("AddToAllRoomDescriptions", new XCData(AddToAllRoomDescriptions)),
			new XElement("Default", DefaultInfo.SaveToXml(),
				new XElement("NumberOfRandomElements", new XCData(NumberOfRandomElements.OriginalExpression))),
			new XElement("Descriptions",
				from item in RandomDescriptionElements select item.SaveToXml()
            )
        );
        XElement terrainElement = new("Terrains");
        foreach (KeyValuePair<ITerrain, (AutobuilderRoomInfo, Expression)> terrain in TerrainInfos)
        {
            XElement subElement = terrain.Value.Item1.SaveToXml();
            subElement.Add(new XElement("NumberOfRandomElements", new XCData(terrain.Value.Item2.OriginalExpression)));
            terrainElement.Add(subElement);
        }

        result.Add(terrainElement);
        return result;
    }

    #region Overrides of AutobuilderRoomBase

    public override IAutobuilderRoom Clone(string newName)
    {
        return new AutobuilderRoomRandomDescription(this, newName);
    }

    #endregion

    public override IRoom CreateRoom(ICharacter builder, ITerrain specifiedTerrain, bool deferDescription,
        params string[] tags)
    {
        return CreateRoomCore(builder, specifiedTerrain, deferDescription, [], tags);
    }

    public override IRoom CreateRoom(ICharacter builder, ITerrain specifiedTerrain, bool deferDescription,
        IReadOnlyCollection<ITag> frameworkTags, params string[] tags)
    {
        return CreateRoomCore(builder, specifiedTerrain, deferDescription, frameworkTags, tags);
    }

    private IRoom CreateRoomCore(ICharacter builder, ITerrain specifiedTerrain, bool deferDescription,
        IReadOnlyCollection<ITag> frameworkTags, string[] tags)
    {
        IRoom room = new Room(builder.CurrentOverlayPackage, builder.Location.OwningZone);
        IEditableRoomOverlay overlay = room.GetOrCreateOverlay(builder.CurrentOverlayPackage);
		(AutobuilderRoomInfo info, Expression expression) = specifiedTerrain != null && TerrainInfos.ContainsKey(specifiedTerrain)
			? TerrainInfos[specifiedTerrain]
			: (DefaultInfo, NumberOfRandomElements);

		overlay.Terrain = specifiedTerrain ?? info.DefaultTerrain;
		overlay.OutdoorsType = info.OutdoorsType;
		overlay.AmbientLightFactor = info.AmbientLightFactor;

		room.ForagableProfile = info.ForagableProfile;
		ApplyTagsToRoom(room, frameworkTags, tags);

        if (!deferDescription)
        {
            List<(string Name, string Text)> texts =
                GetRandomDescriptionTexts(specifiedTerrain ?? info.DefaultTerrain, tags, expression);

			overlay.RoomName = FormatRoomName(texts.Where(x => !string.IsNullOrEmpty(x.Name)).GetRandomElement().Name,
				info.RoomName, (specifiedTerrain ?? info.DefaultTerrain).Name);
            StringBuilder sb = new();
            if (!string.IsNullOrEmpty(info.RoomDescription))
            {
                sb.Append(info.RoomDescription);
            }

            foreach ((string Name, string Text) element in texts)
            {
				sb.Append(FormatSentence(element.Text));
            }

            if (!string.IsNullOrWhiteSpace(AddToAllRoomDescriptions))
            {
				sb.Append(FormatSentence(AddToAllRoomDescriptions));
            }

            overlay.RoomDescription = sb.ToString();
        }

        return room;
    }

	internal static string FormatRoomName(string? format, string defaultName, string terrain)
	{
		format ??= defaultName;
		// Only {0} and {1} outside a directive are template placeholders. In particular,
		// a numeric result group is still a literal and cannot become a format index.
		var name = RoomProgMarkup.Contains(format)
			? RoomProgMarkup.TransformOrdinary(format, part =>
				Regex.Replace(part, @"\{[01]\}", match => match.Value[1] == '0' ? defaultName : terrain))
			: string.Format(format, defaultName, terrain);
		return RoomProgMarkup.TitleCase(name);
	}

	private static string FormatSentence(string text) => RoomProgMarkup.Contains(text)
		? text.LeadingSpaceIfNotEmpty()
		: text.LeadingSpaceIfNotEmpty().Fullstop();

    public override void RedescribeRoom(IRoom room, params string[] tags)
    {
        IEditableRoomOverlay overlay = (IEditableRoomOverlay)room.CurrentOverlay;
        ITerrain terrain = overlay.Terrain;
        (AutobuilderRoomInfo info, Expression expression) = terrain != null && TerrainInfos.ContainsKey(terrain)
            ? TerrainInfos[terrain]
            : (DefaultInfo, NumberOfRandomElements);
        List<(string Name, string Text)> texts = GetRandomDescriptionTexts(terrain, tags, expression);

		overlay.RoomName = FormatRoomName(texts.Where(x => !string.IsNullOrEmpty(x.Name)).GetRandomElement().Name,
			info.RoomName, terrain?.Name ?? "Unknown");
        StringBuilder sb = new();
        if (!string.IsNullOrEmpty(info.RoomDescription))
        {
            sb.Append(info.RoomDescription);
        }

		foreach ((string Name, string Text) element in texts)
		{
			sb.Append(FormatSentence(element.Text));
		}

		if (!string.IsNullOrWhiteSpace(AddToAllRoomDescriptions))
		{
			sb.Append(FormatSentence(AddToAllRoomDescriptions));
		}

		overlay.RoomDescription = sb.ToString();
		ApplyTagsToRoom(room, tags);
	}

	private List<(string Name, string Text)> GetRandomDescriptionTexts(ITerrain terrain, IEnumerable<string> tags,
		Expression expression)
	{
		List<(string Name, string Text)> texts = new();
		int random = Convert.ToInt32(expression.Evaluate());
		List<IAutobuilderRandomDescriptionElement> validElements = RandomDescriptionElements
			.Where(x => x.Applies(terrain, tags))
			.ToList();
		List<IAutobuilderRandomDescriptionElement> mandatoryElements = validElements
			.Where(x => x.MandatoryIfValid)
			.OrderBy(x => x.MandatoryPosition)
			.ToList();

		foreach (IAutobuilderRandomDescriptionElement mandatory in mandatoryElements)
		{
			validElements.Remove(mandatory);
			texts.Add(mandatory.TextForTags(terrain, tags));
			random--;
		}

		while (random > 0)
		{
			if (!validElements.Any())
			{
				break;
			}

			IAutobuilderRandomDescriptionElement element = validElements.GetWeightedRandom(x => x.Weight);
			validElements.Remove(element);
			texts.Add(element.TextForTags(terrain, tags));
			random--;
		}

		return texts;
	}

    protected override string SubtypeHelpText => @"
Commands pertaining to the Default Room (used if no override is specified):

	#3roomname <name>#0 - the name of the default rooms
	#3description <text>#0 - the description of the default rooms
	#3light <%>#0 - the light multiplier of default rooms
	#3defaultterrain <terrain>#0 - the fallback terrain used if none is specified
	#3fp <which>#0 - the foragable profile of default rooms
	#3fp none#0 - removes the foragable profile from default rooms
	#3expression <expression>#0 - an expression for the number of random sentences generated for the default room
	#3outdoors|cave|indoors|shelter#0 - sets the behaviour type of the default room

Commands pertaining to specific terrain overrides of the default info:

	#3terrain <which>#0 - views detailed info about the terrain override
	#3terrain <which> remove#0 - removes a terrain override
	#3terrain <which> roomname <name>#0 - the name of the room
	#3terrain <which> description#0 - drops into an editor to describe the room
	#3terrain <which> light <%>#0 - the light multiplier of room
	#3terrain <which> fp <which>#0 - the foragable profile of room
	#3terrain <which> fp none#0 - removes the foragable profile from room
	#3terrain <which> expression <expression>#0 - an expression for the number of random sentences generated for the room
	#3terrain <which> outdoors|cave|indoors|shelter#0 - sets the behaviour type of the room

Commands pertaining to random description elements that get added to the base descriptions:

	#3element add <type>#0 - adds a new element
	#3element <#>#0 - views detailed information about an element
	#3element <#> ...#0 - edits the properties of an element. See individual type helps
	#3element <#> remove#0 - removes a description element";

    public override string Show(ICharacter builder)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Autobuilder Room Template #{Id} ({Name})".Colour(Telnet.Cyan));
        sb.AppendLine($"");
        sb.AppendLine(
            "This template combines randomly selected sentences as appropriate for the terrain and applied tags, to generate a random paragraph of text and a random room name.");
        sb.AppendLine();
        sb.AppendLine($"Default Room Properties:");
        sb.AppendLine();
        sb.AppendLine($"Terrain: {DefaultInfo.DefaultTerrain.Name.ColourValue()}");
        sb.AppendLine($"Name: {DefaultInfo.RoomName.ColourCommand()}");
        sb.AppendLine($"Text: {DefaultInfo.RoomDescription.ColourCommand()}");
        sb.AppendLine($"Light Multiplier: {DefaultInfo.AmbientLightFactor.ToString("P3", builder).ColourValue()}");
        sb.AppendLine($"Behaviour: {DefaultInfo.OutdoorsType.Describe().ColourValue()}");
        sb.AppendLine(
            $"Foragable Profile: {DefaultInfo.ForagableProfile?.Name.ColourValue() ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine($"No. Sentences Expression: {NumberOfRandomElements.OriginalExpression.ColourCommand()}");
        sb.AppendLine();
        sb.AppendLine("Has specific overrides of default for the following terrain types:");
        sb.AppendLine(TerrainInfos.Select(x => x.Key.Name.ColourValue()).ListToString());
        sb.AppendLine();
        sb.AppendLine($"Description Elements:");
        sb.AppendLine();
        int i = 1;
        foreach (IAutobuilderRandomDescriptionElement item in RandomDescriptionElements)
        {
            if (item is AutobuilderRandomDescriptionGroup rg)
            {
                sb.AppendLine(
                    $"\t{i++.ToString("N0", builder)}) Group of {rg.SubElements.Count().ToString("N0", builder).ColourValue()} elements with tags {rg.Tags.Select(x => x.ColourCommand()).ListToString()}");
                continue;
            }

            if (item is AutobuilderRoadRandomDescriptionElement)
            {
                sb.AppendLine(
                    $"\t{i++.ToString("N0", builder)}) Road Element with tags {item.Tags.Select(x => x.ColourCommand()).ListToString()}");
                continue;
            }

            sb.AppendLine(
                $"\t{i++.ToString("N0", builder)}) Simple Element with tags {item.Tags.Select(x => x.ColourCommand()).ListToString()}");
        }

        return sb.ToString();
    }

    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "roomname":
            case "cellname":
                return BuildingCommandRoomName(actor, command);
            case "desc":
            case "description":
                return BuildingCommandDescription(actor, command);
            case "light":
                return BuildingCommandLight(actor, command);
            case "defaultterrain":
                return BuildingCommandDefaultTerrain(actor, command);
            case "foragable":
            case "fp":
            case "forageable":
            case "foragableprofile":
            case "forageableprofile":
                return BuildingCommandForagable(actor, command);
            case "expression":
            case "count":
            case "quantity":
            case "number":
            case "elements":
            case "descriptions":
                return BuildingCommandExpression(actor, command);
            case "outdoor":
            case "outdoors":
            case "outside":
                return BuildingCommandOutdoorType(actor, RoomOutdoorsType.Outdoors);
            case "cave":
            case "nolight":
                return BuildingCommandOutdoorType(actor, RoomOutdoorsType.IndoorsNoLight);
            case "windows":
                return BuildingCommandOutdoorType(actor, RoomOutdoorsType.IndoorsWithWindows);
            case "indoors":
            case "indoor":
            case "inside":
                return BuildingCommandOutdoorType(actor, RoomOutdoorsType.Indoors);
            case "shelter":
            case "climate":
            case "sheltered":
            case "exposed":
                return BuildingCommandOutdoorType(actor, RoomOutdoorsType.IndoorsClimateExposed);
            case "terrain":
                return BuildingCommandTerrain(actor, command);

            case "item":
            case "element":
            case "elem":
                return BuildingCommandElement(actor, command);

            default:
                return base.BuildingCommand(actor, command.GetUndo());
        }
    }

    private bool BuildingCommandExpression(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("You must enter an expression for the number of description elements.");
            return false;
        }

        Expression expression = new(command.SafeRemainingArgument);
        if (expression.HasErrors())
        {
            actor.OutputHandler.Send(expression.Error);
            return false;
        }

        NumberOfRandomElements = expression;
        Changed = true;
        actor.OutputHandler.Send(
            $"The default rooms will now use the expression {expression.OriginalExpression.ColourCommand()} for the number of sentences.");
        return true;
    }

    private bool BuildingCommandElement(ICharacter actor, StringStack command)
    {
        string text = command.PopSpeech();
        if (text.EqualTo("add"))
        {
            if (command.IsFinished)
            {
                actor.OutputHandler.Send(
                    $"What type of description element do you want to add? The valid options are {"simple".ColourCommand()} and {"road".ColourCommand()}");
                return false;
            }

            switch (command.PopSpeech().ToLowerInvariant())
            {
                case "group":
                    RandomDescriptionElements.Add(new AutobuilderRandomDescriptionGroup(Gameworld));
                    actor.OutputHandler.Send(
                        $"You add a new simple description element at position {RandomDescriptionElements.Count.ToString("N0", actor).ColourValue()}.");
                    Changed = true;
                    return true;
                case "simple":
                    RandomDescriptionElements.Add(new AutobuilderRandomDescriptionElement(Gameworld));
                    actor.OutputHandler.Send(
                        $"You add a new simple description element at position {RandomDescriptionElements.Count.ToString("N0", actor).ColourValue()}.");
                    Changed = true;
                    return true;
                case "road":
                    RandomDescriptionElements.Add(new AutobuilderRoadRandomDescriptionElement(Gameworld));
                    actor.OutputHandler.Send(
                        $"You add a new road description element at position {RandomDescriptionElements.Count.ToString("N0", actor).ColourValue()}.");
                    Changed = true;
                    return true;
                default:
                    actor.OutputHandler.Send(
                        $"That is not a valid type of description element. The valid options are {"simple".ColourCommand()}, {"group".ColourCommand()} and {"road".ColourCommand()}");
                    return false;
            }
        }

        if (!int.TryParse(text, out int value) || value < 1 || value > RandomDescriptionElements.Count)
        {
            actor.OutputHandler.Send(
                $"That is not a valid index for a description element. You must enter a number between {1.ToString("N0", actor).ColourValue()} and {RandomDescriptionElements.Count.ToString("N0", actor).ColourValue()}.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send(RandomDescriptionElements[value - 1].Show(actor));
            return false;
        }

        if (command.PeekSpeech().EqualTo("remove"))
        {
            RandomDescriptionElements.RemoveAt(value - 1);
            Changed = true;
            actor.OutputHandler.Send($"You remove the {value.ToOrdinal()} description element.");
            return true;
        }

        if (RandomDescriptionElements[value - 1].BuildingCommand(actor, command))
        {
            Changed = true;
            return true;
        }

        return false;
    }

    private bool BuildingCommandForagable(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "You must either specify a foragable profile to apply, or use the keyword 'none' to clear an existing one.");
            return false;
        }

        if (command.PeekSpeech().EqualToAny("none", "clear", "remove"))
        {
            DefaultInfo = DefaultInfo with { ForagableProfile = null };
            Changed = true;
            actor.OutputHandler.Send($"The default rooms generated will no longer have a foragable profile override.");
            return true;
        }

        IForagableProfile fp = Gameworld.ForagableProfiles.GetByIdOrName(command.SafeRemainingArgument);
        if (fp == null)
        {
            actor.OutputHandler.Send("There is no such foragable profile.");
            return false;
        }

        if (fp.Status != RevisionStatus.Current)
        {
            actor.OutputHandler.Send(
                $"The {fp.Name.ColourName()} foragable profile is {fp.Status.DescribeColour()}, and cannot be used.");
            return false;
        }

        DefaultInfo = DefaultInfo with { ForagableProfile = fp };
        Changed = true;
        actor.OutputHandler.Send(
            $"The default rooms generated with this template will use the {fp.Name.ColourName()} foragable profile.");
        return true;
    }

    private bool BuildingCommandTerrain(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which terrain type do you want to edit the template values for?");
            return false;
        }

        ITerrain terrain = Gameworld.Terrains.GetByIdOrName(command.PopSpeech());
        if (terrain == null)
        {
            actor.OutputHandler.Send("There is no such terrain type.");
            return false;
        }

        if (command.IsFinished)
        {
            if (TerrainInfos.ContainsKey(terrain))
            {
                (AutobuilderRoomInfo, Expression) info = TerrainInfos[terrain];
                StringBuilder sb = new();
                sb.AppendLine($"Info for the {terrain.Name.ColourValue()} terrain:");
                sb.AppendLine($"No. of Random Elements: {info.Item2.OriginalExpression.ColourCommand()}");
                sb.AppendLine($"Room Name: {info.Item1.RoomName.Colour(Telnet.Cyan)}");
                sb.AppendLine($"Behaviour: {info.Item1.OutdoorsType.Describe().ColourValue()}");
                sb.AppendLine($"Light Multiplier: {info.Item1.AmbientLightFactor.ToString("P3", actor).ColourValue()}");
                sb.AppendLine(
                    $"Foragable Profile: {info.Item1.ForagableProfile?.Name.ColourValue() ?? "None".Colour(Telnet.Red)}");
                sb.AppendLine("Description:");
                sb.AppendLine();
                sb.AppendLine(info.Item1.RoomDescription.Wrap(actor.InnerLineFormatLength, "\t"));
                actor.OutputHandler.Send(sb.ToString());
                return true;
            }
        }

        switch (command.PopForSwitch())
        {
            case "roomname":
            case "cellname":
            case "name":
                return BuildingCommandTerrainRoomName(actor, terrain, command);
            case "desc":
            case "description":
                return BuildingCommandTerrainDescription(actor, terrain, command);
            case "light":
                return BuildingCommandTerrainLight(actor, terrain, command);
            case "outdoor":
            case "outdoors":
            case "outside":
                return BuildingCommandTerrainOutdoorType(actor, terrain, RoomOutdoorsType.Outdoors);
            case "cave":
            case "nolight":
                return BuildingCommandTerrainOutdoorType(actor, terrain, RoomOutdoorsType.IndoorsNoLight);
            case "windows":
                return BuildingCommandTerrainOutdoorType(actor, terrain, RoomOutdoorsType.IndoorsWithWindows);
            case "indoors":
            case "indoor":
            case "inside":
                return BuildingCommandTerrainOutdoorType(actor, terrain, RoomOutdoorsType.Indoors);
            case "shelter":
            case "climate":
            case "sheltered":
            case "exposed":
                return BuildingCommandTerrainOutdoorType(actor, terrain, RoomOutdoorsType.IndoorsClimateExposed);
            case "remove":
            case "rem":
            case "delete":
            case "del":
            case "none":
                return BuildingCommandTerrainDelete(actor, terrain);
            case "foragable":
            case "fp":
            case "forageable":
            case "foragableprofile":
            case "forageableprofile":
                return BuildingCommandTerrainForagable(actor, terrain, command);
            case "expression":
            case "count":
            case "quantity":
            case "number":
            case "elements":
            case "descriptions":
                return BuildingCommandTerrainExpression(actor, terrain, command);
        }

        actor.OutputHandler.Send(@"You must enter one of the following sub-commands after the terrain type:

	name <name> - sets the name of the rooms
	description - sets the room description
	light <percentage> - sets the light multiplier
	outdoors|cave|windows|indoors|shelter - changes the outdoors behaviour of the room
	foragable <which> - sets the foragable profile for the terrain
	foragable none - removes a foragable profile for the terrain
	expression <number expression> - an expression for the number of random sentences generated
	remove - removes a template type for a terrain");
        return false;
    }

    private bool BuildingCommandTerrainExpression(ICharacter actor, ITerrain terrain, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("You must enter an expression for the number of description elements.");
            return false;
        }

        Expression expression = new(command.SafeRemainingArgument);
        if (expression.HasErrors())
        {
            actor.OutputHandler.Send(expression.Error);
            return false;
        }

        TerrainInfos[terrain] = (TerrainInfos[terrain].Item1, expression);
        Changed = true;
        actor.OutputHandler.Send(
            $"The {terrain.Name.ColourValue()} terrain will now use the expression {expression.OriginalExpression.ColourCommand()} for the number of sentences.");
        return true;
    }

    private bool BuildingCommandTerrainForagable(ICharacter actor, ITerrain terrain, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "You must either specify a foragable profile to apply, or use the keyword 'none' to clear an existing one.");
            return false;
        }

        if (command.PeekSpeech().EqualToAny("none", "clear", "remove"))
        {
            if (!TerrainInfos.ContainsKey(terrain))
            {
                actor.OutputHandler.Send(
                    "There is no information set up for the terrain type so there is nothing to remove.");
                return false;
            }

            TerrainInfos[terrain] = (TerrainInfos[terrain].Item1 with { ForagableProfile = null },
                TerrainInfos[terrain].Item2);
            Changed = true;
            actor.OutputHandler.Send(
                $"The rooms generated with the {terrain.Name.ColourValue()} terrain type will no longer have a foragable profile override.");
            return true;
        }

        IForagableProfile fp = Gameworld.ForagableProfiles.GetByIdOrName(command.SafeRemainingArgument);
        if (fp == null)
        {
            actor.OutputHandler.Send("There is no such foragable profile.");
            return false;
        }

        if (fp.Status != RevisionStatus.Current)
        {
            actor.OutputHandler.Send(
                $"The {fp.Name.ColourName()} foragable profile is {fp.Status.DescribeColour()}, and cannot be used.");
            return false;
        }

        if (TerrainInfos.ContainsKey(terrain))
        {
            TerrainInfos[terrain] = (TerrainInfos[terrain].Item1 with { ForagableProfile = fp },
                TerrainInfos[terrain].Item2);
        }
        else
        {
            TerrainInfos[terrain] = (new AutobuilderRoomInfo
            {
                DefaultTerrain = terrain,
                RoomName = "An Undescribed Room",
                RoomDescription = "An undescribed room.",
                OutdoorsType = RoomOutdoorsType.Outdoors,
                AmbientLightFactor = 1.0,
                ForagableProfile = fp
            }, new Expression("2+1d2"));
        }

        Changed = true;
        actor.OutputHandler.Send(
            $"The {terrain.Name.ColourValue()} terrain rooms generated with this template will use the {fp.Name.ColourName()} foragable profile.");
        return true;
    }

    private bool BuildingCommandTerrainDelete(ICharacter actor, ITerrain terrain)
    {
        TerrainInfos.Remove(terrain);
        Changed = true;
        actor.OutputHandler.Send(
            $"You remove any room template information for the {terrain.Name.ColourValue()} terrain.");
        return true;
    }

    private bool BuildingCommandOutdoorType(ICharacter actor, RoomOutdoorsType outdoors)
    {
        DefaultInfo = DefaultInfo with { OutdoorsType = outdoors };
        Changed = true;
        actor.OutputHandler.Send(
            $"The default rooms generated with this template will now have a type of {outdoors.DescribeEnum(true).ColourValue()}.");
        return true;
    }

    private bool BuildingCommandDefaultTerrain(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "What terrain should be used as the default fallback terrain if one is not specified?");
            return false;
        }

        ITerrain terrain = Gameworld.Terrains.GetByIdOrName(command.SafeRemainingArgument);
        if (terrain == null)
        {
            actor.OutputHandler.Send("That is not a valid terrain.");
            return false;
        }

        DefaultInfo = DefaultInfo with { DefaultTerrain = terrain, OutdoorsType = terrain.DefaultRoomOutdoorsType };
        Changed = true;
        actor.OutputHandler.Send(
            $"When no terrain is specified, this room template will now use the {terrain.Name.ColourValue()} terrain as a fallback.");
        return true;
    }

    private bool BuildingCommandLight(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "What default light multiplier should be applied to rooms generated with this template?");
            return false;
        }

        if (!command.SafeRemainingArgument.TryParsePercentage(out double percentage))
        {
            actor.OutputHandler.Send("That is not a valid percentage for the light multiplier.");
            return false;
        }

        DefaultInfo = DefaultInfo with { AmbientLightFactor = percentage };
        Changed = true;
        actor.OutputHandler.Send(
            $"The default light multiplier for rooms will now be {percentage.ToString("P2", actor).ColourValue()}.");
        return true;
    }

    private bool BuildingCommandDescription(ICharacter actor, StringStack command)
    {
        if (!string.IsNullOrEmpty(DefaultInfo.RoomDescription))
        {
            actor.OutputHandler.Send("Replacing:\n" +
                                     DefaultInfo.RoomDescription.Wrap(actor.InnerLineFormatLength, "\t"));
        }

        actor.OutputHandler.Send(
            "Enter the description in the editor below. Use $terrain to substitute the terrain name.");
		actor.EditorMode(PostDefaultDescription, CancelDefaultDescription, 1.0, suppliedArguments: [actor]);
        return true;
    }

    private void CancelDefaultDescription(IOutputHandler arg1, object[] arg2)
    {
        arg1.Send("You decide not to change the default room description.");
    }

    private void PostDefaultDescription(string arg1, IOutputHandler arg2, object[] arg3)
    {
		if (!TryTemplateDescription((ICharacter)arg3[0], arg1, arg2, out var description)) return;
		DefaultInfo = DefaultInfo with { RoomDescription = description };
        Changed = true;
        arg2.Send("You change the default room description.");
    }

    private bool BuildingCommandRoomName(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "What name do you want to give to the default (fallback) rooms created with this room template? You can use $terrain to substitute the terrain name.");
            return false;
        }

		if (!TryTemplateName(actor, command.SafeRemainingArgument, out var name)) return false;
		DefaultInfo = DefaultInfo with { RoomName = name };
        Changed = true;
        actor.OutputHandler.Send(
            $"The default rooms will now use the room name {DefaultInfo.RoomName.Colour(Telnet.Cyan)}.");
        return true;
    }

    private bool BuildingCommandTerrainOutdoorType(ICharacter actor, ITerrain terrain, RoomOutdoorsType outdoors)
    {
        if (TerrainInfos.ContainsKey(terrain))
        {
            TerrainInfos[terrain] = (TerrainInfos[terrain].Item1 with { OutdoorsType = outdoors },
                TerrainInfos[terrain].Item2);
        }
        else
        {
            TerrainInfos[terrain] = (new AutobuilderRoomInfo
            {
                DefaultTerrain = terrain,
                RoomName = "An Undescribed Room",
                RoomDescription = "An undescribed room.",
                OutdoorsType = outdoors,
                AmbientLightFactor = 1.0
            }, new Expression("2+1d2"));
        }

        Changed = true;
        actor.OutputHandler.Send(
            $"The {terrain.Name.ColourValue()} terrain rooms generated with this template will now have a type of {outdoors.DescribeEnum(true).ColourValue()}.");
        return true;
    }

    private bool BuildingCommandTerrainLight(ICharacter actor, ITerrain terrain, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"What light multiplier should be applied to {terrain.Name.ColourValue()} terrain rooms generated with this template?");
            return false;
        }

        if (!command.SafeRemainingArgument.TryParsePercentage(out double percentage))
        {
            actor.OutputHandler.Send("That is not a valid percentage for the light multiplier.");
            return false;
        }

        if (TerrainInfos.ContainsKey(terrain))
        {
            TerrainInfos[terrain] = (TerrainInfos[terrain].Item1 with { AmbientLightFactor = percentage },
                TerrainInfos[terrain].Item2);
        }
        else
        {
            TerrainInfos[terrain] = (new AutobuilderRoomInfo
            {
                DefaultTerrain = terrain,
                RoomName = "An Undescribed Room",
                RoomDescription = "An undescribed room.",
                OutdoorsType = terrain.DefaultRoomOutdoorsType,
                AmbientLightFactor = percentage
            }, new Expression("2+1d2"));
        }

        Changed = true;
        actor.OutputHandler.Send(
            $"The light multiplier for {terrain.Name.ColourValue()} terrain rooms will now be {percentage.ToString("P2", actor).ColourValue()}.");
        return true;
    }

    private bool BuildingCommandTerrainDescription(ICharacter actor, ITerrain terrain, StringStack command)
    {
        if (TerrainInfos.ContainsKey(terrain))
        {
            actor.OutputHandler.Send("Replacing:\n" +
                                     TerrainInfos[terrain].Item1.RoomDescription
                                                          .Wrap(actor.InnerLineFormatLength, "\t"));
        }

        actor.OutputHandler.Send(
            "Enter the description in the editor below. Use $terrain to substitute the terrain name.");
		actor.EditorMode(PostDefaultTerrainDescription, CancelDefaultTerrainDescription, 1.0, suppliedArguments: [terrain, actor]);
        return true;
    }

    private void CancelDefaultTerrainDescription(IOutputHandler arg1, object[] arg2)
    {
        ITerrain terrain = (ITerrain)arg2[0];
        arg1.Send($"You decide not to change the room description for the {terrain.Name.ColourValue()} terrain.");
    }

    private void PostDefaultTerrainDescription(string arg1, IOutputHandler arg2, object[] arg3)
    {
		if (!TryTemplateDescription((ICharacter)arg3[1], arg1, arg2, out var description)) return;
        ITerrain terrain = (ITerrain)arg3[0];
        if (TerrainInfos.ContainsKey(terrain))
        {
            TerrainInfos[terrain] = (
				TerrainInfos[terrain].Item1 with { RoomDescription = description },
                TerrainInfos[terrain].Item2);
        }
        else
        {
            TerrainInfos[terrain] = (new AutobuilderRoomInfo
            {
                DefaultTerrain = terrain,
                RoomName = "An Undescribed Room",
				RoomDescription = description,
                OutdoorsType = terrain.DefaultRoomOutdoorsType,
                AmbientLightFactor = 1.0
            }, new Expression("2+1d2"));
        }

        Changed = true;
        arg2.Send($"You change the room description for the {terrain.Name.ColourValue()}.");
    }

    private bool BuildingCommandTerrainRoomName(ICharacter actor, ITerrain terrain, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"What name do you want to give to rooms created with the {terrain.Name.ColourValue()} terrain for this room template?");
            return false;
        }

		if (!TryTemplateName(actor, command.SafeRemainingArgument, out var name)) return false;
        if (TerrainInfos.ContainsKey(terrain))
        {
            TerrainInfos[terrain] = (
				TerrainInfos[terrain].Item1 with { RoomName = name },
                TerrainInfos[terrain].Item2);
        }
        else
        {
            TerrainInfos[terrain] = (new AutobuilderRoomInfo
            {
                DefaultTerrain = terrain,
				RoomName = name,
                RoomDescription = "An undescribed room.",
                OutdoorsType = terrain.DefaultRoomOutdoorsType,
                AmbientLightFactor = 1.0
            }, new Expression("2+1d2"));
        }

        Changed = true;
        actor.OutputHandler.Send(
            $"The rooms of the {terrain.Name.ColourValue()} type will now use the room name {TerrainInfos[terrain].Item1.RoomName.Colour(Telnet.Cyan)}.");
        return true;
    }
}
