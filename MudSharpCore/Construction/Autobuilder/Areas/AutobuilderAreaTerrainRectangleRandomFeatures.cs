using Microsoft.EntityFrameworkCore;
using MudSharp.Commands.Trees;
using MudSharp.Construction.Autobuilder.Areas.Features;
using MudSharp.Construction.Boundary;
using MudSharp.Database;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.Construction.Autobuilder.Areas;

internal sealed class UnsupportedAutobuilderFeatureException(string message) : NotSupportedException(message)
{
}

public class AutobuilderAreaTerrainRectangleRandomFeatures : AutobuilderAreaTerrainRectangle
{
    public new static void RegisterAutobuilderLoader()
    {
        AutobuilderFactory.RegisterLoader("room by terrain random features",
            (room, gameworld) => new AutobuilderAreaTerrainRectangleRandomFeatures(room, gameworld));
        AutobuilderFactory.RegisterBuilderLoader("random features",
            (gameworld, name) => new AutobuilderAreaTerrainRectangleRandomFeatures(name, gameworld));
    }

    public override IAutobuilderArea Clone(string newName)
    {
        using (new FMDB())
        {
            Models.AutobuilderAreaTemplate dbitem = new()
            {
                Name = newName,
                Definition = SaveToXml().ToString(),
                TemplateType = "room by terrain random features"
            };
            FMDB.Context.AutobuilderAreaTemplates.Add(dbitem);
            FMDB.Context.SaveChanges();
            return new AutobuilderAreaTerrainRectangleRandomFeatures(dbitem, Gameworld);
        }
    }

    protected AutobuilderAreaTerrainRectangleRandomFeatures(string name, IFuturemud gameworld, string type = null) :
        base(name, gameworld, type ?? "room by terrain random features")
    {
    }

    protected AutobuilderAreaTerrainRectangleRandomFeatures(Models.AutobuilderAreaTemplate area, IFuturemud gameworld) :
        base(area, gameworld)
    {
    }

    protected override void LoadFromXml(XElement element)
    {
        base.LoadFromXml(element);
        XElement groupElement = element.Element("Groups");
        if (groupElement == null)
        {
            throw new ApplicationException(
                $"AutobuilderAreaTerrainRectangleRandomFeatures ID {Id} had no Groups element.");
        }

        try
        {
            var savedNames = groupElement.Elements()
                .Select(x => x.Attribute("name")?.Value.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToHashSet(StringComparer.InvariantCultureIgnoreCase);
            foreach (XElement sub in groupElement.Elements())
            {
                TerrainFeatureGroup group = sub.Attribute("type")?.Value.ToLowerInvariant() switch
                {
                    "road" => new RoadFeatureGroup(sub, Gameworld),
                    "river" => throw new UnsupportedAutobuilderFeatureException(
                        $"Autobuilder area template '{Name}' (ID {Id}) uses an unsupported river feature group. " +
                        "Back up its saved XML, remove the river group or replace it with a supported group, then restart."),
                    "uniform" => new UniformFeatureGroup(sub, Gameworld),
                    _ => new SimpleFeatureGroup(sub, Gameworld)
                };
                var name = sub.Attribute("name")?.Value.Trim();
                if (string.IsNullOrWhiteSpace(name))
                {
                    var number = TerrainFeatureGroups.Count + 1;
                    do
                    {
                        name = $"Group {number++}";
                    } while (!savedNames.Add(name));
                }

                group.Name = name;
                TerrainFeatureGroups.Add(group);
            }
        }
        catch (ApplicationException e)
        {
            throw new ApplicationException(
                $"AutobuilderAreaTerrainRectangleRandomFeatures ID {Id} encountered an application exception:\n\n{e.Message}");
        }
    }

    protected override XElement SaveToXml()
    {
        XElement @base = base.SaveToXml();
        XElement groups = new("Groups");
        foreach (TerrainFeatureGroup item in TerrainFeatureGroups)
        {
            var group = item.SaveToXml();
            group.SetAttributeValue("name", item.Name);
            groups.Add(group);
        }

        @base.Add(groups);
        return @base;
    }

    public List<TerrainFeatureGroup> TerrainFeatureGroups { get; } = new();

    public override IEnumerable<IRoom> ExecuteTemplate(ICharacter builder, IEnumerable<object> arguments)
    {
        IRoomOverlayPackage package = builder.CurrentOverlayPackage;
        List<object> argList = arguments.ToList();
        int height = (int)argList.ElementAt(0);
        int width = (int)argList.ElementAt(1);
        IAutobuilderRoom roomTemplate = (IAutobuilderRoom)argList.ElementAt(2);
        ITerrain[] terrainArg = (ITerrain[])argList.ElementAt(3);

        ITerrain[,] terrains = new ITerrain[width, height];
        List<string>[,] features = new List<string>[width, height];
        Dictionary<IRoom, (int X, int Y)> lookup = new();
        int x = 0, y = 0;
        foreach (ITerrain terrain in terrainArg)
        {
            terrains[x, y] = terrain;
            features[x, y] = new List<string>();
            if (++x == width)
            {
                x = 0;
                y++;
            }
        }

        builder.OutputHandler.PrioritySend("Initialising the rooms and exits...");
        IRoom[,] rooms = new IRoom[width, height];
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (terrains[i, j] == null)
                {
                    continue;
                }

                IRoom room = roomTemplate.CreateRoom(builder, terrains[i, j], true);
                rooms[i, j] = room;
                lookup[room] = (i, j);

            }
        }

		AutobuilderRectangleTopology.ConnectRooms(builder, package, rooms, ConnectRoomsWithDiagonalExits);

        foreach (IRoom room in rooms)
        {
            if (room == null)
            {
                continue;
            }

            builder.Gameworld.ExitManager.UpdateRoomOverlayExits(room, room.CurrentOverlay);
        }

        builder.OutputHandler.PrioritySend("Applying terrain feature groups...");
        foreach (TerrainFeatureGroup group in TerrainFeatureGroups)
        {
            group.ApplyTerrainFeatures(rooms, features);
        }
#if DEBUG
        int count = 0;
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                count += features[i, j].Count;
            }
        }

        builder.OutputHandler.Send($"Applied {count.ToString("N0", builder).ColourValue()} features in total.");
#endif

		builder.OutputHandler.PrioritySend("Describing the rooms...");
		foreach (IRoom room in rooms)
		{
			if (room == null)
			{
				continue;
			}

			(x, y) = lookup[room];
			roomTemplate.RedescribeRoom(room, features[x, y].ToArray());
		}

        return rooms.OfType<IRoom>().ToList();
    }

    public override string Show(ICharacter builder)
    {
        StringBuilder sb = new();
        sb.AppendLine(
            $"{$"Autobuilder Area Template #{Id} ({Name})".Colour(Telnet.Cyan)}\n\n");
        sb.AppendLine(
            $"This autobuilder template will return a rectangular area of rooms with height, width, terrain and room template supplied by the builder. It {(ConnectRoomsWithDiagonalExits ? "does" : "does not")} link diagonally between rooms."
                .Wrap(builder.InnerLineFormatLength));
        sb.AppendLine();
        sb.AppendLine(
            $"Additionally, it will sprinkle the generated area with random \"features\" which can be picked up by the room templates to guide the variable description that they created, and can also apply framework tags automatically if there is one with a matching name."
                .Wrap(builder.InnerLineFormatLength));
        sb.AppendLine();
        sb.AppendLine($"Feature Groups:");
        sb.AppendLine();
        foreach (TerrainFeatureGroup group in TerrainFeatureGroups)
        {
            sb.AppendLine($"\t{group.StringForParentShow(builder)}");
        }

        return sb.ToString();
    }

    public override string SubtypeHelpText => @"
	group add <type> <name> - adds a new feature group
	group remove <name> - removes a feature group
	group <name> <...> - edits the properties of a group (see individual group type helps)";

    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "group":
                return BuildingCommandGroup(actor, command);
        }

        return base.BuildingCommand(actor, command.GetUndo());
    }

    private bool BuildingCommandGroup(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "add":
            case "new":
            case "create":
                return BuildingCommandGroupAdd(actor, command);
            case "delete":
            case "del":
            case "remove":
            case "rem":
                return BuildingCommandGroupRemove(actor, command);
        }

        TerrainFeatureGroup group = TerrainFeatureGroups.FirstOrDefault(x => x.Name?.EqualTo(command.Last) == true) ??
                    TerrainFeatureGroups.FirstOrDefault(x => x.Name?.StartsWith(command.Last, StringComparison.InvariantCultureIgnoreCase) == true);
        if (group == null)
        {
            actor.OutputHandler.Send(
                $"You must either use the keywords {"add".ColourCommand()} or {"remove".ColourCommand()}, or specify the name of a group you want to view or edit.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send(group.Show(actor));
            return true;
        }

		if (group.BuildingCommand(actor, this, command))
		{
			Changed = true;
			return true;
		}

		return false;
	}

    private bool BuildingCommandGroupRemove(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which terrain feature group do you want to remove?");
            return false;
        }

        string text = command.SafeRemainingArgument;
        TerrainFeatureGroup group = TerrainFeatureGroups.FirstOrDefault(x => x.Name?.EqualTo(text) == true) ??
                    TerrainFeatureGroups.FirstOrDefault(x => x.Name?.StartsWith(text, StringComparison.InvariantCultureIgnoreCase) == true);
        if (group == null)
        {
            actor.OutputHandler.Send($"There is no such terrain feature group.");
            return false;
        }

        actor.OutputHandler.Send(
            $"Are you sure you want to remove the terrain feature group called {group.Name.ColourName()}?\n{Accept.StandardAcceptPhrasing}");
        actor.AddEffect(new Accept(actor, new GenericProposal
        {
            AcceptAction = msg =>
            {
                actor.OutputHandler.Send($"You delete the {group.Name.ColourName()} terrain feature group.");
                TerrainFeatureGroups.Remove(group);
                Changed = true;
            },
            RejectAction = msg =>
            {
                actor.OutputHandler.Send(
                    $"You decide not to delete the {group.Name.ColourName()} terrain feature group.");
            },
            ExpireAction = () =>
            {
                actor.OutputHandler.Send(
                    $"You decide not to delete the {group.Name.ColourName()} terrain feature group.");
            },
            DescriptionString = $"Deleting the {group.Name.ColourName()} terrain feature group",
            Keywords = new List<string> { "group", "delete" }
        }));
        return true;
    }

    private bool BuildingCommandGroupAdd(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"What type of terrain feature group would you like to create? The valid types are {"simple".ColourName()}, {"uniform".ColourName()}, and {"road".ColourName()}.");
            return false;
        }

        string typeName = command.PopSpeech();
        switch (typeName.ToLowerInvariant())
        {
            case "simple":
            case "uniform":
            case "road":
                break;
            default:
                actor.OutputHandler.Send(
                    $"That is not a valid terrain feature group type. The valid types are {"simple".ColourName()}, {"uniform".ColourName()}, and {"road".ColourName()}.");
                return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What name do you want to give this terrain feature group?");
            return false;
        }

        string name = command.SafeRemainingArgument.TitleCase();
        if (TerrainFeatureGroups.Any(x => x.Name.EqualTo(name)))
        {
            actor.OutputHandler.Send(
                "There is already a terrain feature group with that name. Names must be unique.");
            return false;
        }

        switch (typeName.ToLowerInvariant())
        {
            case "simple":
                TerrainFeatureGroups.Add(new SimpleFeatureGroup() { Name = name });
                actor.OutputHandler.Send($"You add a new simple feature group called {name.ColourName()}.");
                break;
            case "uniform":
                TerrainFeatureGroups.Add(new UniformFeatureGroup() { Name = name });
                actor.OutputHandler.Send($"You add a new uniform feature group called {name.ColourName()}.");
                break;
            case "road":
                TerrainFeatureGroups.Add(new RoadFeatureGroup() { Name = name });
                actor.OutputHandler.Send($"You add a new road feature group called {name.ColourName()}.");
                break;
        }

        Changed = true;
        return true;
    }
}
