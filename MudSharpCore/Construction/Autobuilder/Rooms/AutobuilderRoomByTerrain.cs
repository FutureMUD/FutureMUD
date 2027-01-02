#nullable enable

using ExpressionEngine;
using MoreLinq.Extensions;
using MudSharp.Database;
using MudSharp.Framework.Revision;
using MudSharp.Models;
using MudSharp.Work.Foraging;
using Newtonsoft.Json.Serialization;
using System.Text.RegularExpressions;

namespace MudSharp.Construction.Autobuilder.Rooms;

public class AutobuilderRoomByTerrain : AutobuilderRoomBase, IAutobuilderRoomPresentation
{
    public static void RegisterAutobuilderLoader()
    {
        AutobuilderFactory.RegisterLoader("room by terrain",
            (room, gameworld) => new AutobuilderRoomByTerrain(room, gameworld));
        AutobuilderFactory.RegisterBuilderLoader("terrain",
            (gameworld, name) => new AutobuilderRoomByTerrain(gameworld, name));
    }

    public AutobuilderRoomInfo DefaultInfo { get; set; } = null!; // Populated by LoadFromXml during base construction.
    public Dictionary<ITerrain, AutobuilderRoomInfo> TerrainInfos { get; } = new();

    public AutobuilderRoomByTerrain(AutobuilderRoomByTerrain rhs, string newName) : base(rhs.Gameworld, newName)
    {
        DefaultInfo = rhs.DefaultInfo;
        ShowCommandByline = rhs.ShowCommandByline;
        ApplyAutobuilderTagsAsFrameworkTags = rhs.ApplyAutobuilderTagsAsFrameworkTags;
        FrameworkTagBindings = new(rhs.FrameworkTagBindings, StringComparer.OrdinalIgnoreCase);
        foreach (KeyValuePair<ITerrain, AutobuilderRoomInfo> info in rhs.TerrainInfos)
        {
            TerrainInfos.Add(info.Key, info.Value);
        }

        using (new FMDB())
        {
            AutobuilderRoomTemplate dbitem = new()
            {
                Name = _name,
                TemplateType = "room by terrain",
                Definition = SaveToXml().ToString()
            };
            FMDB.Context.AutobuilderRoomTemplates.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    protected AutobuilderRoomByTerrain(IFuturemud gameworld, string name) : base(gameworld, name)
    {
        ShowCommandByline = "A Terrain-Specific Room Template";
        DefaultInfo = new AutobuilderRoomInfo
        {
            DefaultTerrain = gameworld.Terrains.First(x => x.DefaultTerrain),
            RoomName = "An Undescribed Location",
            RoomDescription = "This location does not have any description",
            AmbientLightFactor = 1.0,
            OutdoorsType = gameworld.Terrains.First(x => x.DefaultTerrain).DefaultRoomOutdoorsType
        };
        ApplyAutobuilderTagsAsFrameworkTags = true;

        using (new FMDB())
        {
            AutobuilderRoomTemplate dbitem = new()
            {
                Name = name,
                TemplateType = "room by terrain",
                Definition = SaveToXml().ToString()
            };
            FMDB.Context.AutobuilderRoomTemplates.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    public AutobuilderRoomByTerrain(AutobuilderRoomTemplate room, IFuturemud gameworld) : base(room, gameworld)
    {
    }

    public override IAutobuilderRoom Clone(string newName)
    {
        return new AutobuilderRoomByTerrain(this, newName);
    }

    #region Overrides of AutobuilderRoomBase

    protected override void LoadFromXml(XElement root)
    {
        base.LoadFromXml(root);
        ShowCommandByline = root.Element("ShowCommandByline")?.Value ?? "A terrain-specific room without a byline.";

        DefaultInfo = new AutobuilderRoomInfo(root.Element("Default")!.Element("Terrain"), Gameworld);

        foreach (XElement element in root.Element("Terrains")!.Elements("Terrain"))
        {
            AutobuilderRoomInfo roomInfo = new(element, Gameworld);
            TerrainInfos[roomInfo.DefaultTerrain] = roomInfo;
        }
    }

    protected override XElement SaveToXml()
    {
        return new XElement("Template",
            new XElement("ApplyAutobuilderTagsAsFrameworkTags", ApplyAutobuilderTagsAsFrameworkTags),
            SaveFrameworkTagBindings(),
            new XElement("ShowCommandByline", new XCData(ShowCommandByline)),
            new XElement("Default", DefaultInfo.SaveToXml()),
            new XElement("Terrains",
                from terrain in TerrainInfos
                select terrain.Value.SaveToXml()
            )
        );
    }

    private readonly Regex _terrainInfoRegex = new("\\$terrain", RegexOptions.IgnoreCase);

	public string PresentationDefinition => SaveToXml().ToString(SaveOptions.DisableFormatting);

	public AutobuilderRoomPresentationSnapshot CaptureDefaultPresentation()
	{
		var info = DefaultInfo;
		var presentation = ResolvePresentation();
		var definition = PresentationDefinition;
		return new(presentation, definition, () => ReferenceEquals(DefaultInfo, info) && PresentationDefinition == definition);
	}

	public AutobuilderRoomPresentation ResolvePresentation(ITerrain? specifiedTerrain = null)
	{
		var info = specifiedTerrain is not null && TerrainInfos.TryGetValue(specifiedTerrain, out var selected)
			? selected : DefaultInfo;
		string SubstituteTerrain(string text) => _terrainInfoRegex.Replace(text, _ => info.DefaultTerrain.Name);
		return new(RoomProgMarkup.TransformOrdinary(info.RoomName, SubstituteTerrain),
			RoomProgMarkup.TransformOrdinary(info.RoomDescription, SubstituteTerrain),
			specifiedTerrain ?? info.DefaultTerrain, info.OutdoorsType, info.AmbientLightFactor, info.ForagableProfile);
	}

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
        var presentation = ResolvePresentation(specifiedTerrain);
        overlay.RoomName = presentation.RoomName;
        overlay.RoomDescription = presentation.RoomDescription;
        overlay.AmbientLightFactor = presentation.AmbientLightFactor;
        overlay.OutdoorsType = presentation.OutdoorsType;
        overlay.Terrain = presentation.Terrain;
        room.ForagableProfile = presentation.ForagableProfile;
        ApplyTagsToRoom(room, frameworkTags, tags);
        return room;
    }

    protected override string SubtypeHelpText => @" #3roomname <name>#0 - the default name of the generated room
	#3description#0 - edits the default description of the generated room
	#3light <percentage>#0 - sets a default light multiplier for the generated room
	#3defaultterrain <terrain>#0 - sets the default terrain used if none is supplied
	#3outdoors|cave|indoors|shelter#0 - sets the default outdoor behaviour type
	#3fp <which>#0 - sets the foragable profile for the default room
	#3fp none#0 - removes the foragable profile from the default room
	#3terrain <terrain>#0 - shows any custom information set up for a particular terrain
	#3terrain <terrain> name <name>#0 - sets a name for a terrain type
	#3terrain <terrain> description#0 - sets the description for a terrain type
	#3terrain <terrain> light <percentage>#0 - sets the light multiplier for a terrain type
	#3terrain <terrain> outdoors|cave|indoors|shelter#0 - sets the terrain type's outdoor behaviour type
	#3terrain <terrain> fp <which>#0 - sets the foragable profile for the terrain
	#3terrain <terrain> fp none#0 - removes a foragable profile for the terrain
	#3terrain <terrain> remove#0 - removes the terrain-specific overrides";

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
            default:
                return base.BuildingCommand(actor, command.GetUndo());
        }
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

        IForagableProfile? fp = Gameworld.ForagableProfiles.GetByIdOrName(command.SafeRemainingArgument);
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

        ITerrain? terrain = Gameworld.Terrains.GetByIdOrName(command.PopSpeech());
        if (terrain == null)
        {
            actor.OutputHandler.Send("There is no such terrain type.");
            return false;
        }

        if (command.IsFinished)
        {
            if (TerrainInfos.ContainsKey(terrain))
            {
                AutobuilderRoomInfo info = TerrainInfos[terrain];
                StringBuilder sb = new();
                sb.AppendLine($"Info for the {terrain.Name.ColourValue()} terrain:");
                sb.AppendLine($"Room Name: {info.RoomName.Colour(Telnet.Cyan)}");
                sb.AppendLine($"Behaviour: {info.OutdoorsType.Describe().ColourValue()}");
                sb.AppendLine($"Light Multiplier: {info.AmbientLightFactor.ToString("P3", actor).ColourValue()}");
                sb.AppendLine(
                    $"Foragable Profile: {info.ForagableProfile?.Name.ColourValue() ?? "None".Colour(Telnet.Red)}");
                sb.AppendLine("Description:");
                sb.AppendLine();
                sb.AppendLine(info.RoomDescription.Wrap(actor.InnerLineFormatLength, "\t"));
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
        }

        actor.OutputHandler.Send(@"You must enter one of the following sub-commands after the terrain type:

	name <name> - sets the name of the rooms
	description - sets the room description
	light <percentage> - sets the light multiplier
	outdoors|cave|windows|indoors|shelter - changes the outdoors behaviour of the room
	foragable <which> - sets the foragable profile for the terrain
	foragable none - removes a foragable profile for the terrain
	remove - removes a template type for a terrain");
        return false;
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

            TerrainInfos[terrain] = TerrainInfos[terrain] with { ForagableProfile = null };
            Changed = true;
            actor.OutputHandler.Send(
                $"The rooms generated with the {terrain.Name.ColourValue()} terrain type will no longer have a foragable profile override.");
            return true;
        }

        IForagableProfile? fp = Gameworld.ForagableProfiles.GetByIdOrName(command.SafeRemainingArgument);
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
            TerrainInfos[terrain] = TerrainInfos[terrain] with { ForagableProfile = fp };
        }
        else
        {
            TerrainInfos[terrain] = new AutobuilderRoomInfo
            {
                DefaultTerrain = terrain,
                RoomName = "An Undescribed Room",
                RoomDescription = "An undescribed room.",
                OutdoorsType = RoomOutdoorsType.Outdoors,
                AmbientLightFactor = 1.0,
                ForagableProfile = fp
            };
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

        ITerrain? terrain = Gameworld.Terrains.GetByIdOrName(command.SafeRemainingArgument);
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
            TerrainInfos[terrain] = TerrainInfos[terrain] with { OutdoorsType = outdoors };
        }
        else
        {
            TerrainInfos[terrain] = new AutobuilderRoomInfo
            {
                DefaultTerrain = terrain,
                RoomName = "An Undescribed Room",
                RoomDescription = "An undescribed room.",
                OutdoorsType = outdoors,
                AmbientLightFactor = 1.0
            };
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
            TerrainInfos[terrain] = TerrainInfos[terrain] with { AmbientLightFactor = percentage };
        }
        else
        {
            TerrainInfos[terrain] = new AutobuilderRoomInfo
            {
                DefaultTerrain = terrain,
                RoomName = "An Undescribed Room",
                RoomDescription = "An undescribed room.",
                OutdoorsType = terrain.DefaultRoomOutdoorsType,
                AmbientLightFactor = percentage
            };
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
                                     TerrainInfos[terrain].RoomDescription.Wrap(actor.InnerLineFormatLength, "\t"));
        }

		actor.OutputHandler.Send(
			"Enter the description in the editor below. Use $terrain to substitute the terrain name.");
		actor.EditorMode(PostDefaultTerrainDescription, CancelDefaultTerrainDescription, 1.0,
			suppliedArguments: [terrain, actor]);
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
            TerrainInfos[terrain] = TerrainInfos[terrain] with
            {
				RoomDescription = description
            };
        }
        else
        {
            TerrainInfos[terrain] = new AutobuilderRoomInfo
            {
                DefaultTerrain = terrain,
                RoomName = "An Undescribed Room",
				RoomDescription = description,
                OutdoorsType = terrain.DefaultRoomOutdoorsType,
                AmbientLightFactor = 1.0
            };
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
			TerrainInfos[terrain] = TerrainInfos[terrain] with { RoomName = name };
        }
        else
        {
            TerrainInfos[terrain] = new AutobuilderRoomInfo
            {
                DefaultTerrain = terrain,
				RoomName = name,
                RoomDescription = "An undescribed room.",
                OutdoorsType = terrain.DefaultRoomOutdoorsType,
                AmbientLightFactor = 1.0
            };
        }

        Changed = true;
        actor.OutputHandler.Send(
            $"The rooms of the {terrain.Name.ColourValue()} type will now use the room name {TerrainInfos[terrain].RoomName.Colour(Telnet.Cyan)}.");
        return true;
    }

    public override string Show(ICharacter builder)
    {
        return
            $"{$"Autobuilder Room Template #{Id.ToString("N0", builder)} ({Name})".Colour(Telnet.Cyan)}\n\nThis template will create the same room for each terrain. This particular template has specific room information set up for the terrain types {TerrainInfos.Select(x => x.Key.Name.Colour(Telnet.Green)).ListToString()}.";
    }

    #endregion
}
