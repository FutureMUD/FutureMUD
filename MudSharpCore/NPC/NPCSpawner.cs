using Microsoft.EntityFrameworkCore;
using MudSharp.Body.Position.PositionStates;
using MudSharp.CharacterCreation;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Events;
using MudSharp.Framework.Save;
using MudSharp.Models;
using MudSharp.NPC.AI;
using MudSharp.NPC.Templates;

namespace MudSharp.NPC;
#nullable enable
public partial class NPCSpawner : SaveableItem, INPCSpawner
{
    public NPCSpawner(IFuturemud game, string name)
    {
        Gameworld = game;
        _name = name;
        _minimumCount = 0;
        _targetCount = 1;
        IsActiveProg = Gameworld.FutureProgs.GetByName("AlwaysFalse");
        using (new FMDB())
        {
            Models.NPCSpawner dbitem = new()
            {
                Name = name,
                MinimumCount = _minimumCount,
                TargetCount = _targetCount,
                SpawnStrategy = (int)SpawnStrategy
            };
            FMDB.Context.NpcSpawners.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    public NPCSpawner(NPCSpawner other, string newName)
    {
        Gameworld = other.Gameworld;
        _name = newName;
        _targetTemplateId = other._targetTemplateId;
        _targetCount = other._targetCount;
        _minimumCount = other._minimumCount;
        _monitoredZones.AddRange(other._monitoredZones);
        _spawnLocations.AddRange(other._spawnLocations);
        _targetTemplates.AddRange(other._targetTemplates);
        _group = other._group.CloneSettings();
        OnSpawnProg = other.OnSpawnProg;
        CountAsNPCProg = other.CountAsNPCProg;
        IsActiveProg = other.IsActiveProg;
        SpawnStrategy = other.SpawnStrategy;
        using (new FMDB())
        {
            Models.NPCSpawner dbitem = new()
            {
                Name = _name,
                MinimumCount = _minimumCount,
                TargetCount = _targetCount,
                SpawnStrategy = (int)SpawnStrategy,
                OnSpawnProgId = OnSpawnProg?.Id,
                IsActiveProgId = IsActiveProg?.Id,
                CountsAsProgId = CountAsNPCProg?.Id,
                TargetTemplateId = _targetTemplateId,
                Definition = SaveDefinition()
            };
            FMDB.Context.NpcSpawners.Add(dbitem);
            foreach (long room in _spawnLocations)
            {
                dbitem.Rooms.Add(new NPCSpawnerRoom { RoomId = room, NPCSpawner = dbitem });
            }

            foreach (long zone in _monitoredZones)
            {
                dbitem.Zones.Add(new NPCSpawnerZone() { ZoneId = zone, NPCSpawner = dbitem });
            }

            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    public NPCSpawner(Models.NPCSpawner dbitem, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _id = dbitem.Id;
        _name = dbitem.Name;
        _minimumCount = dbitem.MinimumCount;
        _targetCount = dbitem.TargetCount;
        _targetTemplateId = dbitem.TargetTemplateId;
        CountAsNPCProg = Gameworld.FutureProgs.Get(dbitem.CountsAsProgId ?? 0L);
        IsActiveProg = Gameworld.FutureProgs.Get(dbitem.IsActiveProgId ?? 0L);
        OnSpawnProg = Gameworld.FutureProgs.Get(dbitem.OnSpawnProgId ?? 0L);
        SpawnStrategy = (SpawnStrategy)dbitem.SpawnStrategy;
        _monitoredZones.AddRange(dbitem.Zones.Select(x => x.ZoneId));
        _spawnLocations.AddRange(dbitem.Rooms.Select(x => x.RoomId));
        switch (SpawnStrategy)
        {
            case SpawnStrategy.Group:
                _group = GroupSpawnerSettings.Load(XElement.Parse(dbitem.Definition));
                break;
            case SpawnStrategy.Multi:
                _targetTemplates.AddRange(
                    XElement.Parse(dbitem.Definition)!.Element("Templates")!.Elements("Template").Select(x => (long.Parse(x.Attribute("id")!.Value), double.Parse(x.Attribute("weight")!.Value)))
                );
                break;
        }
    }

    #region Overrides of FrameworkItem

    /// <inheritdoc />
    public override string FrameworkItemType => "NPCSpawner";

    #endregion

    #region Overrides of SaveableItem

    /// <inheritdoc />
    public override void Save()
    {
        WriteConfiguration(_requiresGroupReload ? null : SaveDefinition());
        Changed = false;
    }

    // Save options and authored locations with the cursor, including edits made just before a heartbeat.
    private void WriteConfiguration(string? definition)
    {
        var dbitem = FMDB.Context.NpcSpawners.Include(x => x.Rooms).Include(x => x.Zones)
            .AsSplitQuery().Single(x => x.Id == Id);
        dbitem.Name = Name;
        dbitem.CountsAsProgId = CountAsNPCProg?.Id;
        dbitem.OnSpawnProgId = OnSpawnProg?.Id;
        dbitem.IsActiveProgId = IsActiveProg?.Id;
        dbitem.SpawnStrategy = (int)SpawnStrategy;
        dbitem.TargetTemplateId = _targetTemplateId;
        dbitem.TargetCount = _targetCount;
        dbitem.MinimumCount = _minimumCount;
        if (definition is not null) dbitem.Definition = definition;
        var rooms = dbitem.Rooms.Select(x => x.RoomId).ToHashSet();
        FMDB.Context.NpcSpawnerRooms.RemoveRange(dbitem.Rooms.Where(x => !_spawnLocations.Contains(x.RoomId)).ToList());
        foreach (var room in _spawnLocations.Where(x => !rooms.Contains(x)))
            dbitem.Rooms.Add(new NPCSpawnerRoom { RoomId = room, NPCSpawnerId = Id });
        var zones = dbitem.Zones.Select(x => x.ZoneId).ToHashSet();
        FMDB.Context.NpcSpawnerZones.RemoveRange(dbitem.Zones.Where(x => !_monitoredZones.Contains(x.ZoneId)).ToList());
        foreach (var zone in _monitoredZones.Where(x => !zones.Contains(x)))
            dbitem.Zones.Add(new NPCSpawnerZone { ZoneId = zone, NPCSpawnerId = Id });
    }

    public string SaveDefinition()
    {
        switch (SpawnStrategy)
        {
            case SpawnStrategy.Group:
                return _group.ToXml().ToString();
            case SpawnStrategy.Multi:
                return new XElement("Definition",
                    new XElement("Templates",
                        from template in _targetTemplates
                        select new XElement("Template", new XAttribute("id", template.TemplateId), new XAttribute("weight", template.Weighting))
                    )
                ).ToString();
        }
        return new XElement("Definition").ToString();
    }

    #endregion

    #region Implementation of IEditableItem

    public readonly string HelpText = @$"You can use the following options when editing:

	#3name <name>#0 - sets a new name
	#3npc <template>#0 - sets an NPC Template that this spawner uses
	#3target <count>#0 - the number of NPCs this spawner tries to keep active
	#3minimum <count>#0 - the minimum count before this spawner kicks in
	#3strategy {Enum.GetValues<SpawnStrategy>().Select(x => x.DescribeEnum()).ListToCommaSeparatedValues("|")}#0 - sets a strategy
	#3active <prog>#0 - sets a prog that controls whether this is active
	#3active none#0 - clears having a prog control activity
	#3load <prog>#0 - sets a prog that executes when an NPC is loaded
	#3load none#0 - clears having an on-load prog
	#3counts <prog>#0 - sets a prog that determines which NPCs count for this spawner
	#3counts none#0 - clears having a prog determine NPC counting
	#3zone <id>#0 - toggles a zone being monitored by this spawner
	#3cell <id>#0 - toggles a room being a spawn location for this spawner

Note that the #6Multi#0 strategy has additional building commands:

	#3npc <template> remove#0 - removes an NPC from the multi criteria
	#3npc <template> <weighting>#0 - adds an NPC to the multi criteria with a specified relative weighting for load chance
{GroupHelp}";

    /// <inheritdoc />
    public bool BuildingCommand(ICharacter actor, StringStack command)
    {
        if (_requiresGroupReload) return GroupError(actor, "Restart to reconcile the persisted group arrival before editing this spawner.");
        var verb = command.PopForSwitch();
        if (SpawnStrategy == SpawnStrategy.Group && TryGroupCommand(actor, verb, command) is bool handled)
            return handled;
        switch (verb)
        {
            case "name":
                return BuildingCommandName(actor, command);
            case "activeprog":
            case "active":
            case "isactive":
                return BuildingCommandProg(actor, command);
            case "onspawn":
            case "spawn":
            case "load":
            case "onload":
            case "onloadprog":
            case "loadprog":
            case "spawnprog":
                return BuildingCommandSpawnProg(actor, command);
            case "npc":
            case "template":
            case "which":
                if (SpawnStrategy == SpawnStrategy.Multi)
                {
                    return BuildingCommandTemplateMulti(actor, command);
                }
                return BuildingCommandTemplate(actor, command);
            case "minimum":
            case "min":
                return BuildingCommandMinimum(actor, command);
            case "target":
            case "tar":
                return BuildingCommandTarget(actor, command);
            case "countas":
            case "countsas":
            case "countasprog":
            case "countsasprog":
            case "countprog":
            case "count":
            case "counts":
                return BuildingCommandCountAsProg(actor, command);
            case "strategy":
                return BuildingCommandStrategy(actor, command);
            case "zone":
                return BuildingCommandZone(actor, command);
            case "location":
            case "room":
            case "loc":
            case "cell":
                return BuildingCommandRoom(actor, command);
            default:
                actor.OutputHandler.Send(HelpText.SubstituteANSIColour());
                return false;
        }
    }

    private bool BuildingCommandZone(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which zone do you want to toggle this spawner watching?");
            return false;
        }

        IZone? zone = Gameworld.Zones.GetByIdOrName(command.SafeRemainingArgument);
        if (zone is null)
        {
            actor.OutputHandler.Send("There is no such zone.");
            return false;
        }

        if (_monitoredZones.Contains(zone.Id))
        {
            _monitoredZones.Remove(zone.Id);
            actor.OutputHandler.Send(
                $"The {zone.Name.ColourValue()} zone will no longer be monitored by this NPC Spawner.");
        }
        else
        {
            _monitoredZones.Add(zone.Id);
            actor.OutputHandler.Send($"The {zone.Name.ColourValue()} zone will now be monitored by this NPC Spawner.");
        }

        Changed = true;
        return true;
    }

    private bool BuildingCommandRoom(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which location do you want to toggle as a spawn location for this NPC Spawner?");
            return false;
        }

        IRoom? room = command.SafeRemainingArgument.EqualTo("here")
            ? actor.Location
            : RoomBuilderModule.LookupRoom(Gameworld, command.SafeRemainingArgument);
        if (room is null)
        {
            actor.OutputHandler.Send("There is no such location.");
            return false;
        }

        if (_spawnLocations.Contains(room.Id))
        {
            _spawnLocations.Remove(room.Id);
            actor.OutputHandler.Send(
                $"This NPC Spawner will no longer use {room.GetFriendlyReference(actor).ColourValue()} as a spawn location.");
        }
        else
        {
            _spawnLocations.Add(room.Id);
            actor.OutputHandler.Send(
                $"This NPC Spawner will now use {room.GetFriendlyReference(actor).ColourValue()} as a spawn location.");
        }

        Changed = true;
        return true;
    }

    private bool BuildingCommandCountAsProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"You must either specify a prog that determines whether an NPC matches this spawner, or use {"none".ColourCommand()} to clear an existing one.");
            return false;
        }

        if (command.PeekSpeech().EqualToAny("none", "delete", "remove"))
        {
            CountAsNPCProg = null;
            Changed = true;
            actor.OutputHandler.Send(
                "This NPC Spawner will no use a prog to determine whether an NPC matches (all NPCs of the appropriate template will match instead).");
            return true;
        }

        IFutureProg? prog = new ProgLookupFromBuilderInput(Gameworld, actor, command.SafeRemainingArgument,
            ProgVariableTypes.Boolean, new[]
            {
                ProgVariableTypes.Character
            }).LookupProg();
        if (prog is null)
        {
            return false;
        }

        CountAsNPCProg = prog;
        Changed = true;
        actor.OutputHandler.Send(
            $"This NPC Spawner will use the {prog.MXPClickableFunctionName()} prog to determine whether an NPC matches this spawner.");
        return true;
    }

    private bool BuildingCommandSpawnProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"You must either specify a prog to be run when an NPC is spawned, or use {"none".ColourCommand()} to clear an existing one.");
            return false;
        }

        if (command.PeekSpeech().EqualToAny("none", "delete", "remove"))
        {
            OnSpawnProg = null;
            Changed = true;
            actor.OutputHandler.Send("This NPC Spawner will no longer execute any prog when an NPC is spawned.");
            return true;
        }

        IFutureProg? prog = new ProgLookupFromBuilderInput(Gameworld, actor, command.SafeRemainingArgument,
            ProgVariableTypes.Void, new[]
            {
                ProgVariableTypes.Character
            }).LookupProg();
        if (prog is null)
        {
            return false;
        }

        OnSpawnProg = prog;
        Changed = true;
        actor.OutputHandler.Send(
            $"This NPC Spawner will now run the {prog.MXPClickableFunctionName()} prog on any NPC that it spawns.");
        return true;
    }

    private bool BuildingCommandTarget(ICharacter actor, StringStack command)
    {
        if (command.IsFinished || !int.TryParse(command.SafeRemainingArgument, out int amount) || amount < 1)
        {
            actor.OutputHandler.Send("You must specify a target number of NPCs to maintain that is 1 or more.");
            return false;
        }

        _targetCount = amount;
        if (_minimumCount > amount)
        {
            _minimumCount = amount;
        }

        Changed = true;
        actor.OutputHandler.Send(
            $"This NPC Spawner will now try to maintain the number of NPCs at {_targetCount.ToString("N0", actor).ColourValue()}.");
        return true;
    }

    private bool BuildingCommandMinimum(ICharacter actor, StringStack command)
    {
        if (command.IsFinished || !int.TryParse(command.SafeRemainingArgument, out int amount) || amount < 0)
        {
            actor.OutputHandler.Send(
                "You must specify a minimum number of NPCs that triggers this spawner to spawn, and it must be 0 or greater.");
            return false;
        }

        _minimumCount = amount;
        if (_targetCount < _minimumCount)
        {
            _targetCount = _minimumCount;
        }

        Changed = true;
        actor.OutputHandler.Send(
            $"This NPC Spawner will now kick in when the NPC count falls to {_minimumCount.ToString("N0", actor).ColourValue()}.");
        return true;
    }

    private bool BuildingCommandTemplateMulti(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"You must either specify an NPC Template.");
            return false;
        }

        INPCTemplate? template = Gameworld.NpcTemplates.GetByIdOrName(command.PopSpeech());
        if (template is null)
        {
            actor.OutputHandler.Send("There is no NPC Template like that.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"You must either specify a weighting for that template, or use the {"remove".ColourCommand()} keyword to remove it.");
            return false;
        }

        if (command.SafeRemainingArgument.EqualTo("remove"))
        {
            if (_targetTemplates.RemoveAll(x => x.TemplateId == template.Id) == 0)
            {
                actor.OutputHandler.Send("That template is not currently being used by this NPC Spawner.");
                return false;
            }

            Changed = true;
            actor.OutputHandler.Send($"You remove the {template.EditHeader().ColourName()} NPC Template from this spawner.");
            return true;
        }

        if (!double.TryParse(command.SafeRemainingArgument, out double weighting) || !double.IsFinite(weighting) || weighting <= 0.0)
        {
            actor.OutputHandler.Send($"You must specify a weighting that is a number greater than zero.");
            return false;
        }

        if (_targetTemplates.Any(x => x.TemplateId == template.Id))
        {
            _targetTemplates[_targetTemplates.FindIndex(x => x.TemplateId == template.Id)] = (template.Id, weighting);
            actor.OutputHandler.Send($"You change the weighting of {template.EditHeader().ColourName()} Template to {weighting.ToString("N2", actor).ColourValue()} ({(weighting / _targetTemplates.Sum(x => x.Weighting)).ToString("P1", actor).ColourValue()} chance to spawn).");
            Changed = true;
            return true;
        }

        _targetTemplates.Add((template.Id, weighting));
        Changed = true;
        actor.OutputHandler.Send($"You add {template.EditHeader().ColourName()} Template at weighting {weighting.ToString("N2", actor).ColourValue()} ({(weighting / _targetTemplates.Sum(x => x.Weighting)).ToString("P1", actor).ColourValue()} chance to spawn).");
        return true;
    }

    private bool BuildingCommandTemplate(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"Which NPC Template should this NPC Spawner use?");
            return false;
        }

        INPCTemplate? template = Gameworld.NpcTemplates.GetByIdOrName(command.SafeRemainingArgument);
        if (template is null)
        {
            actor.OutputHandler.Send("There is no NPC Template like that.");
            return false;
        }

        _targetTemplateId = template.Id;
        Changed = true;
        actor.OutputHandler.Send(
            $"This NPC Spawner will now spawn NPCs with the template {template.EditHeader().ColourName()}.");
        return true;
    }

    private bool BuildingCommandProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"You must either specify a prog that determines whether this spawner is active.");
            return false;
        }

        IFutureProg? prog = new ProgLookupFromBuilderInput(Gameworld, actor, command.SafeRemainingArgument,
            ProgVariableTypes.Boolean, new ProgVariableTypes[]
            {
            }).LookupProg();
        if (prog is null)
        {
            return false;
        }

        IsActiveProg = prog;
        Changed = true;
        actor.OutputHandler.Send(
            $"This NPC Spawner will use the {prog.MXPClickableFunctionName()} prog to determine whether it is active.");
        return true;
    }

    private bool BuildingCommandName(ICharacter actor, StringStack command)
    {
        string name = command.SafeRemainingArgument.TitleCase();
        if (Gameworld.NPCSpawners.Any(x => x.Name.EqualTo(name)))
        {
            actor.OutputHandler.Send(
                $"There is already an NPC Spawner called {name.ColourName()}. Names must be unique.");
            return false;
        }

        actor.OutputHandler.Send($"You rename NPC Spawner {Name.ColourName()} to {name.ColourName()}.");
        _name = name;
        Changed = true;
        return true;
    }

    private bool BuildingCommandStrategy(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"Which spawn strategy would you like to use? The valid options are {Enum.GetValues<SpawnStrategy>().Select(x => x.DescribeEnum().ColourName()).ListToString()}.");
            return false;
        }

        if (!command.SafeRemainingArgument.TryParseEnum(out SpawnStrategy strategy))
        {
            actor.OutputHandler.Send(
                $"That is not a valid spawn strategy. The valid options are {Enum.GetValues<SpawnStrategy>().Select(x => x.DescribeEnum().ColourName()).ListToString()}.");
            return false;
        }

        if (SpawnStrategy != strategy) _group = new();
        SpawnStrategy = strategy;
        Changed = true;
        actor.OutputHandler.Send(
            $"This NPC Spawner will now use the {SpawnStrategy.DescribeEnum().ColourName()} spawn strategy.");
        return true;
    }

    /// <inheritdoc />
    public string Show(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"NPC Spawner #{Id.ToString("N0", actor)} - {Name}".ColourName());
        sb.AppendLine($"Strategy: {SpawnStrategy.DescribeEnum().ColourName()}");
        if (SpawnStrategy == SpawnStrategy.Group)
            return sb.Append(GroupReport(actor, false)).ToString();
        switch (SpawnStrategy)
        {
            case SpawnStrategy.Multi:
                List<(INPCTemplate Template, double Weighting)> templates = _targetTemplates.Select(x => (Template: Gameworld.NpcTemplates.Get(x.TemplateId), x.Weighting)).Where(x => x.Template is not null).ToList();
                double totalWeight = templates.Sum(x => x.Weighting);
                sb.AppendLine($"NPC Templates:");
                foreach ((INPCTemplate? template, double weighting) in templates)
                {
                    sb.AppendLine($"\t{template.EditHeader()} x{weighting.ToString("N3", actor)} ({(weighting / totalWeight).ToString("P1", actor).ColourValue()})");
                }
                break;
            default:
                sb.AppendLine($"NPC Template: {TargetTemplate?.EditHeader() ?? "None".ColourError()}");
                break;
        }

        sb.AppendLine($"Is Active Prog: {IsActiveProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
        sb.AppendLine($"On Spawn Prog: {OnSpawnProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
        sb.AppendLine($"Counts As Prog: {CountAsNPCProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
        sb.AppendLine($"Minimum Count For Spawn: {_minimumCount.ToString("N0", actor).ColourValue()}");
        sb.AppendLine($"Target Count After Spawn: {_targetCount.ToString("N0", actor).ColourValue()}");
        sb.AppendLine($"Current Count: {CountCurrentNPCs().ToString("N0", actor).ColourValue()}");
        sb.AppendLine();
        sb.AppendLine($"Monitored Zones:");
        foreach (IZone zone in MonitoredZones)
        {
            sb.AppendLine($"\t{zone.Name.ColourValue()} [{zone.Id.ToString("N0", actor)}]");
        }

        sb.AppendLine();
        sb.AppendLine($"Spawn Locations:");
        foreach (IRoom room in SpawnLocations)
        {
            sb.AppendLine($"\t{room.GetFriendlyReference(actor).ColourValue()}");
        }

        return sb.ToString();
    }

    #endregion

    public IFutureProg? IsActiveProg { get; private set; }
    private long? _targetTemplateId;
    public INPCTemplate? TargetTemplate => Gameworld.NpcTemplates.Get(_targetTemplateId ?? 0);

    private readonly List<(long TemplateId, double Weighting)> _targetTemplates = new();

    private int _minimumCount;
    private int _targetCount;
    private readonly List<long> _monitoredZones = new();
    public IEnumerable<IZone> MonitoredZones => _monitoredZones.SelectNotNull(x => Gameworld.Zones.Get(x));

    private readonly List<long> _spawnLocations = new();
    public IEnumerable<IRoom> SpawnLocations => _spawnLocations.SelectNotNull(x => Gameworld.Rooms.Get(x));
    public SpawnStrategy SpawnStrategy { get; private set; }
    public IFutureProg? OnSpawnProg { get; private set; }
    public IFutureProg? CountAsNPCProg { get; private set; }

    #region Implementation of INPCSpawner

    /// <inheritdoc />
    public bool IsActive => IsActiveProg?.Execute<bool?>() ?? false;

    private void DoSpawnNPC(INPCTemplate npcTemplate, ICharacterTemplate chTemplate, IRoom location)
    {
        chTemplate = ((SimpleCharacterTemplate)chTemplate) with { SelectedStartingLocation = location };
        NPC newCharacter = new(Gameworld, chTemplate, npcTemplate);
		newCharacter.MoveTo(
			CharacterInstanceService.CreateDefaultSpawnLocation(location, RoomLayer.GroundLevel),
			noSave: true);
        FinishSpawn(newCharacter, npcTemplate, location);
    }

    private void FinishSpawn(NPC newCharacter, INPCTemplate npcTemplate, IRoom location)
    {
        Gameworld.Add(newCharacter, true);
        npcTemplate.ApplyTemplateLoadAdditions(newCharacter);
        OnSpawnProg?.Execute(newCharacter);
        npcTemplate.OnLoadProg?.Execute(newCharacter);

        if (newCharacter.Location.IsSwimmingLayer(newCharacter.RoomLayer) && newCharacter.Race.CanSwim)
        {
            newCharacter.PositionState = PositionSwimming.Instance;
        }
        else if (newCharacter.RoomLayer.IsHigherThan(RoomLayer.GroundLevel) && newCharacter.CanFly().Truth)
        {
            newCharacter.PositionState = PositionFlying.Instance;
        }

        location.Login(newCharacter);
        newCharacter.HandleEvent(EventType.NPCOnGameLoadFinished, newCharacter);
    }

    private bool TrySpawn(INPCTemplate npcTemplate, ICharacterTemplate chTemplate)
    {
        switch (SpawnStrategy)
        {
            case SpawnStrategy.Simple:
            case SpawnStrategy.Multi:
                if (!_spawnLocations.Any())
                {
                    return false;
                }

                DoSpawnNPC(npcTemplate, chTemplate, SpawnLocations.GetRandomElement());
                return true;
            case SpawnStrategy.OpenTerritory:
                TerritorialWanderer? territorialAI = npcTemplate.ArtificialIntelligences
                                               .OfType<TerritorialWanderer>()
                                               .FirstOrDefault();
                if (territorialAI is null)
                {
                    return false;
                }

                List<IRoom> potentialRooms = territorialAI.PotentialFreeTerritory(chTemplate, MonitoredZones).ToList();
                if (!potentialRooms.Any())
                {
                    return false;
                }

                DoSpawnNPC(npcTemplate, chTemplate, potentialRooms.GetRandomElement());
                break;
        }

        return false;
    }

    public int CountCurrentNPCs()
    {
        switch (SpawnStrategy)
        {
            case SpawnStrategy.Group:
                return LivingRoster().OfType<INPC>().Count(npc => _group.Rows.Any(row => row.TemplateId == npc.Template.Id));
            case SpawnStrategy.Multi:
                return _targetTemplates.SelectNotNull(x => Gameworld.NpcTemplates.Get(x.TemplateId)).Sum(x => CountCurrentNPCs(x));
        }

        if (TargetTemplate is null)
        {
            return 0;
        }

        return CountCurrentNPCs(TargetTemplate);
    }

    public int CountCurrentNPCs(INPCTemplate npcTemplate)
    {
        if (SpawnStrategy == SpawnStrategy.Group)
            return LivingRoster().OfType<INPC>().Count(npc => npc.Template.Id == npcTemplate.Id);
        var zones = MonitoredZones.ToHashSet();
        return zones.SelectMany(x => x.Characters)
               .OfType<INPC>()
               .Concat(MudSharp.Economy.Employment.EmploymentHiringPass.DormantWorkers(Gameworld)
                   .Where(x => x.Location is not null && zones.Contains(x.Location.Zone)))
               .Where(x => x.Template.Id == npcTemplate.Id)
               .Count(x => CountAsNPCProg?.Execute<bool?>(x) ?? true);
    }

    private void CheckSpawnMulti()
    {
        if (!IsActive)
        {
            return;
        }

        if (!_monitoredZones.Any())
        {
            return;
        }

        List<(INPCTemplate Template, double Weighting)> npcs = _targetTemplates.Select(x => (Template: Gameworld.NpcTemplates.Get(x.TemplateId), x.Weighting)).ToList();
        if (!npcs.Any())
        {
            return;
        }

        int count = CountCurrentNPCs();
        if (count >= _minimumCount)
        {
            return;
        }


        int numberToSpawn = _targetCount - count;
        while (numberToSpawn > 0)
        {
            INPCTemplate npcTemplate = npcs.GetWeightedRandom();
            ICharacterTemplate chTemplate = npcTemplate.GetCharacterTemplate();
            if (TrySpawn(npcTemplate, chTemplate))
            {
                numberToSpawn--;
                continue;
            }

            break;
        }
    }

    /// <inheritdoc />
    public void CheckSpawn()
    {
        if (SpawnStrategy == SpawnStrategy.Group)
        {
            CheckGroupSpawn();
            return;
        }
        if (SpawnStrategy == SpawnStrategy.Multi)
        {
            CheckSpawnMulti();
            return;
        }

        INPCTemplate? npcTemplate = TargetTemplate;
        if (npcTemplate is null)
        {
            return;
        }

        if (!IsActive)
        {
            return;
        }

        if (!_monitoredZones.Any())
        {
            return;
        }

        int count = CountCurrentNPCs(npcTemplate);
        if (count >= _minimumCount)
        {
            return;
        }

        ICharacterTemplate chTemplate = npcTemplate.GetCharacterTemplate();
        int numberToSpawn = _targetCount - count;
        while (numberToSpawn > 0)
        {
            if (TrySpawn(npcTemplate, chTemplate))
            {
                numberToSpawn--;
                continue;
            }

            break;
        }
    }

    #endregion
}
