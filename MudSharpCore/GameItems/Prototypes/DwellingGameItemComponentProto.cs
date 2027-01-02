using MudSharp.Accounts;
using MudSharp.Commands.Trees;
using MudSharp.Construction;
using MudSharp.Framework.Revision;
using MudSharp.GameItems.Components;

#nullable enable annotations

namespace MudSharp.GameItems.Prototypes;

public class DwellingGameItemComponentProto : GameItemComponentProto
{
    private long _templateEntryRoomId;
    private IRoom _templateEntryRoom;

    public IRoom TemplateEntryRoom
    {
        get
        {
            if (_templateEntryRoomId != 0)
            {
                _templateEntryRoom = Gameworld.Rooms.Get(_templateEntryRoomId);
                _templateEntryRoomId = 0;
            }

            return _templateEntryRoom;
        }
        protected set => _templateEntryRoom = value;
    }

    private long _doorProtoId;
    private IGameItemProto _doorProto;

    public IGameItemProto DoorProto
    {
        get
        {
            if (_doorProtoId != 0)
            {
                _doorProto = Gameworld.ItemProtos.Get(_doorProtoId);
                _doorProtoId = 0;
            }

            return _doorProto;
        }
        protected set => _doorProto = value;
    }

    public SizeCategory DoorSize { get; protected set; }
    public string EntranceKeyword { get; protected set; }
    public string EntranceDescription { get; protected set; }
    public override string TypeDescription => "Dwelling";
	public IReadOnlyList<long> TemplateRoomIds { get; private set; } = Array.Empty<long>();
	public bool SharedInterior { get; private set; }
	public bool UsesAuthoredRooms => SharedInterior || TemplateRoomIds.Count > 0;

    public override bool WarnBeforePurge => true;

    #region Constructors

    protected DwellingGameItemComponentProto(IFuturemud gameworld, IAccount originator) : base(gameworld, originator,
        "Dwelling")
    {
        DoorSize = SizeCategory.Large;
        EntranceKeyword = "building";
        EntranceDescription = "the building";
    }

    protected DwellingGameItemComponentProto(MudSharp.Models.GameItemComponentProto proto, IFuturemud gameworld) : base(
        proto, gameworld)
    {
    }

    protected override void LoadFromXml(XElement root)
    {
        _doorProtoId = long.Parse(root.Element("DoorProto")?.Value ?? "0");
        _templateEntryRoomId = long.Parse(root.Element("TemplateEntryCell")?.Value ?? "0");
        DoorSize = (SizeCategory)int.Parse(root.Element("DoorSize")?.Value ?? "0");
        EntranceKeyword = root.Element("EntranceKeyword")?.Value ?? "building";
        EntranceDescription = root.Element("EntranceDescription")?.Value ?? "the building";
		TemplateRoomIds = (root.Element("TemplateRooms")?.Elements("Room") ?? Enumerable.Empty<XElement>())
			.Select(x => (long)x).Distinct().ToArray();
		SharedInterior = (bool?)root.Element("SharedInterior") ?? false;
    }

    #endregion

    #region Saving

    protected override string SaveToXml()
    {
        return new XElement("Definition",
            new XElement("TemplateEntryCell", TemplateEntryRoom?.Id ?? 0L),
            new XElement("DoorProto", DoorProto?.Id ?? 0L),
            new XElement("DoorSize", (int)DoorSize),
            new XElement("EntranceKeyword", new XCData(EntranceKeyword)),
            new XElement("EntranceDescription", new XCData(EntranceDescription)),
			new XElement("TemplateRooms", TemplateRoomIds.Select(x => new XElement("Room", x))),
			new XElement("SharedInterior", SharedInterior)
        ).ToString();
    }

    #endregion

    #region Component Instance Initialising Functions

    public override IGameItemComponent CreateNew(IGameItem parent, ICharacter? loader = null, bool temporary = false)
    {
        return new DwellingGameItemComponent(this, parent, temporary);
    }

    public override IGameItemComponent LoadComponent(MudSharp.Models.GameItemComponent component, IGameItem parent)
    {
        return new DwellingGameItemComponent(component, this, parent);
    }

    #endregion

    #region Initialisation Tasks

    public static void RegisterComponentInitialiser(GameItemComponentManager manager)
    {
        manager.AddBuilderLoader("Dwelling".ToLowerInvariant(), true,
            (gameworld, account) => new DwellingGameItemComponentProto(gameworld, account));
        manager.AddDatabaseLoader("Dwelling",
            (proto, gameworld) => new DwellingGameItemComponentProto(proto, gameworld));
        manager.AddTypeHelpInfo(
            "Dwelling",
            $"Makes an item that when put in the room creates an enterable area.",
            BuildingHelpText
        );
    }

    public override IEditableRevisableItem CreateNewRevision(ICharacter initiator)
    {
        return CreateNewRevision(initiator, (proto, gameworld) => new DwellingGameItemComponentProto(proto, gameworld));
    }

    #endregion

    #region Building Commands

    #region Overrides of GameItemComponentProto

    private const string BuildingHelpText =
        "You can use the following options with this component:\n\tname <name> - sets the name of the component\n\tdesc <desc> - sets the description of the component\n\tentry <id> - the room that is in the template that will be used for the entry\n\tkeyword <keyword> - the keyword that will be used for the external entrance\n\tentrancedesc <phrase> - what travellers walk towards, e.g. the tent\n\tdoor <item>|none - sets the item template that loads up as a door by default\n\tsize <item size> - sets the size of the door that fits in the entrance.";

    public override string ShowBuildingHelp => BuildingHelpText;

    #endregion

    #region Overrides of EditableItem

    public override bool CanSubmit()
    {
        if (TemplateEntryRoom == null)
        {
            return false;
        }

        return base.CanSubmit();
    }

    public override string WhyCannotSubmit()
    {
        if (TemplateEntryRoom == null)
        {
            return "You must set a room as the entry room for the template before you can submit.";
        }

        return base.WhyCannotSubmit();
    }

    #endregion

    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "door":
                return BuildingCommandDoor(actor, command);
            case "entry":
                return BuildingCommandEntry(actor, command);
			case "entrancedesc":
				return BuildingCommandEntranceDescription(actor, command);
            case "size":
                return BuildingCommandSize(actor, command);
            case "keyword":
            case "key":
                return BuildingCommandKeyword(actor, command);
            default:
                return base.BuildingCommand(actor, command);
        }
    }

	private bool BuildingCommandEntranceDescription(ICharacter actor, StringStack command)
	{
		var phrase = command.SafeRemainingArgument.Trim();
		if (phrase.Length is 0 or > 255)
		{
			actor.Send($"Enter a destination phrase of up to 255 characters, such as {"the tent".ColourCommand()}.");
			return false;
		}

		EntranceDescription = phrase;
		Changed = true;
		actor.Send($"Travellers will now walk towards {EntranceDescription.ColourValue()}.");
		return true;
	}

    private bool BuildingCommandKeyword(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("Which keyword would you like the exit to the outside to use?");
            return false;
        }

        EntranceKeyword = command.PopSpeech().ToLowerInvariant();
        Changed = true;
        actor.Send($"This dwelling will now generate an external exit with the keyword '{EntranceKeyword}'.");
        return true;
    }

    private bool BuildingCommandSize(ICharacter actor, StringStack command)
    {
        if (DoorProto != null)
        {
            actor.Send("You cannot change the size of the doorframe while you have a door prototype set.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.Send(
                $"What size doors should be permitted to be installed in this door? See {"show itemsizes".Colour(Telnet.Yellow)} for a correct list.");
            return false;
        }

        if (!command.SafeRemainingArgument.TryParseEnum<SizeCategory>(out SizeCategory size))
        {
            actor.OutputHandler.Send(
                $"That is not a valid item size. See {"show itemsizes".Colour(Telnet.Yellow)} for a correct list.");
            return false;
        }

        DoorSize = size;
        Changed = true;
        actor.Send($"The entranceway for this dwelling will now accept doors of size {DoorSize.Describe()}.");
        return true;
    }

    private bool BuildingCommandDoor(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send(
                "You must specify a game item template which is a door, or use \"none\" to set it to not have a door.");
            return false;
        }

        if (command.Peek().EqualTo("none"))
        {
            DoorProto = null;
            Changed = true;
            actor.Send(
                $"This dwelling will now load up without a door. It still permits doors of size {DoorSize.Describe()} to be installed.");
            return true;
        }

        IGameItemProto proto = Gameworld.ItemProtos.GetByIdOrUniqueNameOrName(command.PopSpeech());
        if (proto == null)
        {
            actor.Send("There is no such game item template to use for the door.");
            return false;
        }

        if (proto.Status != RevisionStatus.Current)
        {
            actor.Send(
                $"The prototype {proto.Name.Colour(Telnet.Cyan)} ({proto.Id}r{proto.RevisionNumber}) is not approved for use.");
            return false;
        }

        if (!proto.IsItemType<DoorGameItemComponentProto>())
        {
            actor.Send(
                $"The prototype {proto.Name.Colour(Telnet.Cyan)} ({proto.Id}r{proto.RevisionNumber}) is not a door.");
            return false;
        }

        DoorProto = proto;
        DoorSize = DoorProto.Size;
        Changed = true;
        actor.Send(
            $"This dwelling will now use the prototype {proto.Name.Colour(Telnet.Cyan)} ({proto.Id}r{proto.RevisionNumber}) for its doors.");
        return true;
    }

    private bool BuildingCommandEntry(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.Send("You must specify a room to act as the entryway for the template area for your dwelling.");
            return false;
        }

        if (!long.TryParse(command.PopSpeech(), out long value))
        {
            actor.Send("You must specify a valid ID number for the room you want to set as the entryway.");
            return false;
        }

        IRoom room = Gameworld.Rooms.Get(value);
        if (room == null)
        {
            actor.Send("There is no such room to use as the entryway.");
            return false;
        }

        Changed = true;
        TemplateEntryRoom = room;
        actor.Send(
            $"You set the entryway room for this dwelling to room #{room.Id} ({room.CurrentOverlay.RoomName}).\nIt is connected to {GetTemplateRooms.Count() - 1:N0} rooms.");
        return true;
    }

    #endregion

    public IEnumerable<IRoom> GetTemplateRooms => TemplateRoomIds.Count > 0
		? TemplateRoomIds.Select(x => Gameworld.Rooms.Get(x)).Where(x => x != null).ToArray()
		: (TemplateEntryRoom?.RoomsInVicinity(10U,
                exit => true,
                room => !room.Temporary
            ) ?? Enumerable.Empty<IRoom>()).ToList();

    public override string ComponentDescriptionOLC(ICharacter actor)
    {
        return string.Format(actor,
            "{0} (#{1:N0}r{2:N0}, {3})\r\n\r\nThis dwelling uses room {4} as its entrance template. The template includes {5:N0} room(s). {6}. Its entrance uses the keyword {7} and the description {8}.",
            "Dwelling Game Item Component".Colour(Telnet.Cyan),
            Id,
            RevisionNumber,
            Name,
            TemplateEntryRoom != null
                ? $"#{TemplateEntryRoom.Id:N0} ({TemplateEntryRoom.CurrentOverlay.RoomName})".Colour(Telnet.Cyan)
                : "not yet set".Colour(Telnet.Red),
            GetTemplateRooms.Count(),
            DoorProto != null
                ? $"It uses item prototype {DoorProto.Id} ({DoorProto.Name}) for its external door"
                : $"It does not load with a door, but permits doors of size {DoorSize.Describe()} to be installed",
            (EntranceKeyword ?? "none").ColourCommand(),
			(EntranceDescription ?? "none").ColourValue()
        );
    }
}
