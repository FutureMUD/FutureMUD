using Humanizer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using MudSharp.Celestial;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Database;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Save;
using MudSharp.Models;
using MudSharp.RPG.Law.PatrolStrategies;
using MudSharp.ThirdPartyCode;
using MudSharp.TimeAndDate;

namespace MudSharp.RPG.Law;

public class PatrolRoute : SaveableItem, IPatrolRoute, IEditableItem
{
    public PatrolRoute(ILegalAuthority authority, string name)
    {
        Gameworld = authority.Gameworld;
        LegalAuthority = authority;
        _name = name;
        LingerTimeMajorNode =
            TimeSpan.FromSeconds(Gameworld.GetStaticDouble("DefaultPatrolLingerTimeMajorNodeSeconds"));
        LingerTimeMinorNode =
            TimeSpan.FromSeconds(Gameworld.GetStaticDouble("DefaultPatrolLingerTimeMinorNodeSeconds"));
        _timeOfDays.AddRange(Enum.GetValues(typeof(TimeOfDay)).OfType<TimeOfDay>());
        PatrolStrategy = new ArmedPatrolStrategy(Gameworld);
        using (new FMDB())
        {
            Models.PatrolRoute dbitem = new()
            {
                Name = name,
                LingerTimeMajorNode = LingerTimeMajorNode.TotalSeconds,
                LingerTimeMinorNode = LingerTimeMinorNode.TotalSeconds,
                LegalAuthorityId = authority.Id,
                PatrolStrategy = PatrolStrategy.Name,
                StrategyData = (PatrolStrategy as IConfigurablePatrolStrategy)?.SaveStrategyData(),
                Priority = Priority
            };
            FMDB.Context.PatrolRoutes.Add(dbitem);
            foreach (TimeOfDay tod in _timeOfDays)
            {
                dbitem.TimesOfDay.Add(new Models.PatrolRouteTimeOfDay { PatrolRoute = dbitem, TimeOfDay = (int)tod });
            }

            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    public PatrolRoute(Models.PatrolRoute route, ILegalAuthority authority)
    {
        Gameworld = authority.Gameworld;
        LegalAuthority = authority;
        _id = route.Id;
        _name = route.Name;
        Priority = route.Priority;
        LingerTimeMajorNode = TimeSpan.FromSeconds(route.LingerTimeMajorNode);
        LingerTimeMinorNode = TimeSpan.FromSeconds(route.LingerTimeMinorNode);
        _timeOfDays.AddRange(route.TimesOfDay.Select(x => (TimeOfDay)x.TimeOfDay));
        PatrolStrategy = PatrolStrategyFactory.GetStrategy(route.PatrolStrategy, route.StrategyData, Gameworld);
        StartPatrolProg = Gameworld.FutureProgs.Get(route.StartPatrolProgId ?? 0);
        _patrolNodes.AddRange(route.PatrolRouteNodes.OrderBy(x => x.Order)
                                   .SelectNotNull(x => Gameworld.Rooms.Get(x.RoomId)));
        foreach (IRoom node in _patrolNodes)
        {
            node.RoomProposedForDeletion -= Node_RoomProposedForDeletion;
            node.RoomProposedForDeletion += Node_RoomProposedForDeletion;
        }
        IsReady = route.IsReady;
        foreach (PatrolRouteNumbers number in route.PatrolRouteNumbers)
        {
            PatrollerNumbers[
                    LegalAuthority.EnforcementAuthorities.FirstOrDefault(x => x.Id == number.EnforcementAuthorityId)] =
                number.NumberRequired;
        }
    }

    private void Node_RoomProposedForDeletion(IRoom room, ProposalRejectionResponse response)
    {
        response.RejectWithReason($"That room is a patrol node for patrol route #{Id:N0} ({Name.ColourName()})");
    }

    public override string FrameworkItemType => "PatrolRoute";

    public override void Save()
    {
		// Load the persisted keys before replacing the collections, including
		// when the only change is taking a running circuit off duty.
		var dbitem = FMDB.Context.PatrolRoutes
			.Include(x => x.PatrolRouteNodes)
			.Include(x => x.TimesOfDay)
			.Include(x => x.PatrolRouteNumbers)
			.AsSplitQuery()
			.Single(x => x.Id == Id);
        dbitem.Name = Name;
        dbitem.PatrolStrategy = PatrolStrategy.Name;
        dbitem.StrategyData = (PatrolStrategy as IConfigurablePatrolStrategy)?.SaveStrategyData();
        dbitem.LingerTimeMajorNode = LingerTimeMajorNode.TotalSeconds;
        dbitem.LingerTimeMinorNode = LingerTimeMinorNode.TotalSeconds;
        dbitem.Priority = Priority;
        dbitem.StartPatrolProgId = StartPatrolProg?.Id;
        dbitem.IsReady = IsReady;
        FMDB.Context.PatrolRoutesNodes.RemoveRange(dbitem.PatrolRouteNodes);
        int order = 0;
        foreach (IRoom node in _patrolNodes)
        {
            dbitem.PatrolRouteNodes.Add(new Models.PatrolRouteNode
            { PatrolRoute = dbitem, RoomId = node.Id, Order = order++ });
        }

        FMDB.Context.PatrolRoutesTimesOfDay.RemoveRange(dbitem.TimesOfDay);
        foreach (TimeOfDay tod in _timeOfDays)
        {
            dbitem.TimesOfDay.Add(new Models.PatrolRouteTimeOfDay { PatrolRoute = dbitem, TimeOfDay = (int)tod });
        }

        FMDB.Context.PatrolRoutesNumbers.RemoveRange(dbitem.PatrolRouteNumbers);
        foreach (KeyValuePair<IEnforcementAuthority, int> number in PatrollerNumbers)
        {
            dbitem.PatrolRouteNumbers.Add(new Models.PatrolRouteNumbers
            { PatrolRoute = dbitem, EnforcementAuthorityId = number.Key.Id, NumberRequired = number.Value });
        }

        Changed = false;
    }

    public void Delete()
    {
        foreach (IRoom node in _patrolNodes)
        {
            node.RoomProposedForDeletion -= Node_RoomProposedForDeletion;
        }
        Gameworld.SaveManager.Abort(this);
        using (new FMDB())
        {
            Gameworld.SaveManager.Flush();
            Models.PatrolRoute dbitem = FMDB.Context.PatrolRoutes.Find(Id);
            if (dbitem != null)
            {
                FMDB.Context.PatrolRoutes.Remove(dbitem);
                FMDB.Context.SaveChanges();
            }
        }
    }

    public ILegalAuthority LegalAuthority { get; protected set; }

    private readonly List<IRoom> _patrolNodes = new();
    public IEnumerable<IRoom> PatrolNodes => _patrolNodes;

    public Counter<IEnforcementAuthority> PatrollerNumbers { get; } = new();

    private readonly List<TimeOfDay> _timeOfDays = new();
    public IEnumerable<TimeOfDay> TimeOfDays => _timeOfDays;
    public TimeSpan LingerTimeMajorNode { get; protected set; }
    public TimeSpan LingerTimeMinorNode { get; protected set; }
    public IPatrolStrategy PatrolStrategy { get; protected set; }
    public IFutureProg StartPatrolProg { get; protected set; }
    public bool IsReady { get; protected set; }
	public void SetReady(bool ready)
	{
		if (IsReady == ready)
		{
			return;
		}

		IsReady = ready;
		Changed = true;
	}


    public bool ShouldBeginPatrol()
    {
        return string.IsNullOrEmpty(WhyCannotBeginPatrol());
    }

    public string WhyCannotBeginPatrol()
    {
        if (!IsReady)
        {
            return "the route is not marked ready";
        }

        if (!PatrolNodes.Any())
        {
            return "the route has no patrol nodes";
        }

        if (PatrolStrategy is ICrimeTargetedPatrolStrategy)
        {
            return "crime-targeted routes wait for a matching reported crime";
        }

        if (PatrolStrategy is CorpseRecoveryPatrolStrategy)
        {
            return "corpse recovery routes wait for a pending corpse recovery report";
        }

        if (PatrolStrategy is IConfigurablePatrolStrategy configurable)
        {
            var strategyReason = configurable.WhyCannotBegin(this);
            if (!string.IsNullOrEmpty(strategyReason))
            {
                return strategyReason;
            }
        }

        if (StartPatrolProg?.Execute<bool?>() == false)
        {
            return "the start patrol prog returned false";
        }

        if (!PatrollerNumbers.Any())
        {
            return "the route does not require any enforcers";
        }

        if (!LegalAuthority.EnforcementZones.Any())
        {
            return "the legal authority has no enforcement zones";
        }

        var currentTimeOfDay = LegalAuthority.EnforcementZones.First().CurrentTimeOfDay;
        if (!TimeOfDays.Contains(currentTimeOfDay))
        {
            return $"the current time of day ({currentTimeOfDay.Describe()}) is not one of the route's allowed times";
        }

        return string.Empty;
    }

    public int Priority { get; protected set; }

    public string HelpInfo => @"You can use the following options with this command:

	#3name <name>#0 - renames the patrol route
	#3time <list of time of days>#0 - sets the valid times of day
	#3linger <major> <minor>#0 - sets the linger time on major and minor patrol nodes
	#3strategy <which>#0 - sets the strategy for the patrol
	#3config <...>#0 - edits strategy-specific configuration, if any
	#3priority <number>#0 - sets the priority of resourcing this patrol
	#3numbers <enforcement> <number>#0 - sets the numbers of a particular enforcer type required
	#3prog <prog>#0 - sets the prog that controls whether the patrol can start
	#3prog clear#0 - clears the start prog
	#3node#0 - adds the current location as a node to the end of the list
	#3node delete <##>#0 - deletes a node
	#3node swap <##1> <##2>#0 - swaps the position of two nodes
	#3node insert <##>#0 - inserts the current location as a node at position #
	#3ready#0 - toggles whether this patrol is ready to be used";

    public bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "name":
                return BuildingCommandName(actor, command);
            case "time":
            case "times":
                return BuildingCommandTime(actor, command);
            case "linger":
                return BuildingCommandLinger(actor, command);
            case "strategy":
                return BuildingCommandStrategy(actor, command);
            case "config":
            case "strategyconfig":
            case "execution":
                return BuildingCommandStrategyConfig(actor, command);
            case "priority":
                return BuildingCommandPriority(actor, command);
            case "node":
                return BuildingCommandNode(actor, command);
            case "numbers":
                return BuildingCommandNumbers(actor, command);
            case "prog":
                return BuildingCommandProg(actor, command);
            case "ready":
                return BuildingCommandReady(actor, command);
            case "":
                actor.OutputHandler.Send(Show(actor));
                return true;
            default:
                actor.OutputHandler.Send(HelpInfo.SubstituteANSIColour());
                return false;
        }
    }

    private bool BuildingCommandStrategyConfig(ICharacter actor, StringStack command)
    {
        if (PatrolStrategy is not IConfigurablePatrolStrategy configurable)
        {
            actor.OutputHandler.Send($"The {PatrolStrategy.Name.ColourName()} patrol strategy does not have any strategy-specific configuration.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send(configurable.HelpText.SubstituteANSIColour());
            return false;
        }

        if (configurable.BuildingCommand(actor, this, command))
        {
            Changed = true;
            return true;
        }

        return false;
    }

    private bool BuildingCommandReady(ICharacter actor, StringStack command)
    {
		SetReady(!IsReady);
        actor.OutputHandler.Send($"This patrol route is {(IsReady ? "now" : "no longer")} ready for use.");
        return true;
    }

    private bool BuildingCommandNumbers(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which enforcement authority do you want to toggle the numbers for?");
            return false;
        }

        IEnforcementAuthority enforcement = long.TryParse(command.PopSpeech(), out long value)
            ? LegalAuthority.EnforcementAuthorities.FirstOrDefault(x => x.Id == value)
            : LegalAuthority.EnforcementAuthorities.FirstOrDefault(x => x.Name.EqualTo(command.Last)) ??
              LegalAuthority.EnforcementAuthorities.FirstOrDefault(x =>
                  x.Name.StartsWith(command.Last, StringComparison.InvariantCultureIgnoreCase));
        if (enforcement == null)
        {
            actor.OutputHandler.Send(
                $"The {LegalAuthority.Name.ColourName()} legal authority has no such enforcement authority.");
            return false;
        }

        if (command.IsFinished || !int.TryParse(command.SafeRemainingArgument, out int ivalue))
        {
            actor.OutputHandler.Send(
                $"How many patrol members of authority {enforcement.Name.ColourName()} should this patrol require before beginning?");
            return false;
        }

        if (ivalue <= 0)
        {
            PatrollerNumbers.Remove(enforcement);
            actor.OutputHandler.Send(
                $"The {Name.ColourName()} patrol will no longer require any members of authority {enforcement.Name.ColourName()} to begin.");
            Changed = true;
            return true;
        }

        PatrollerNumbers[enforcement] = ivalue;
        actor.OutputHandler.Send(
            $"The {Name.ColourName()} patrol will now require {ivalue.ToString("N0", actor).ColourValue()} members of authority {enforcement.Name.ColourName()} to begin.");
        Changed = true;
        return true;
    }

    private bool BuildingCommandNode(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            if (PatrolNodes.Contains(actor.Location))
            {
                actor.OutputHandler.Send(
                    "Your current location is already a patrol nodes. Patrol nodes can only appear once.");
                return false;
            }

            _patrolNodes.Add(actor.Location);
            actor.Location.RoomProposedForDeletion -= Node_RoomProposedForDeletion;
            actor.Location.RoomProposedForDeletion += Node_RoomProposedForDeletion;
            actor.OutputHandler.Send(
                $"You add your current location ({actor.Location.HowSeen(actor)}) as a major node for the {Name.ColourName()} patrol.");
            if (_patrolNodes.Count >= 2)
            {
                IRoom last = _patrolNodes[^2];
                IEnumerable<IRoomExit> path = last.PathBetween(actor.Location, 50, PathSearch.PathIncludeUnlockableDoors(actor));
                if (!path.Any())
                {
                    actor.OutputHandler.Send(
                        $"Warning: Cannot find a path between the new node and the former node.".Colour(Telnet.Red));
                }
                else
                {
                    actor.OutputHandler.Send(
                        $"Path between the last node and this node is: {path.DescribeDirectionKeywords(Telnet.Yellow)}.");
                }
            }

            Changed = true;
            return true;
        }

        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "remove":
            case "rem":
            case "delete":
            case "del":
                return BuildingCommandNodeDelete(actor, command);
            case "swap":
                return BuildingCommandNodeSwap(actor, command);
            case "insert":
                return BuildingCommandNodeInsert(actor, command);
        }

        actor.OutputHandler.Send(
            $"If you specify an argument to the 'node' subcommand, it must be remove, swap or insert.");
        return false;
    }

    private bool BuildingCommandNodeInsert(ICharacter actor, StringStack command)
    {
        if (PatrolNodes.Contains(actor.Location))
        {
            actor.OutputHandler.Send(
                "Your current location is already a patrol nodes. Patrol nodes can only appear once.");
            return false;
        }

        if (!_patrolNodes.Any())
        {
            actor.OutputHandler.Send("There are no existing patrol nodes, just use the simple addition method.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What position in the list of nodes do you want to insert this location as?");
            return false;
        }

        if (!int.TryParse(command.SafeRemainingArgument, out int value) || value < 1 || value > _patrolNodes.Count)
        {
            actor.OutputHandler.Send(
                $"You must enter a valid position to insert this location as a node in, between {1.ToString("N0", actor)} and {_patrolNodes.Count.ToString("N0", actor)}.");
            return false;
        }

        _patrolNodes.Insert(value - 1, actor.Location);
        actor.Location.RoomProposedForDeletion -= Node_RoomProposedForDeletion;
        actor.Location.RoomProposedForDeletion += Node_RoomProposedForDeletion;
        Changed = true;
        actor.OutputHandler.Send(
            $"You insert your current location ({actor.Location.HowSeen(actor)}) as a major patrol node at position #{value.ToString("N0", actor).ColourValue()}.");
        return true;
    }

    private bool BuildingCommandNodeSwap(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which two patrol node positions do you want to swap?");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int first) ||
            command.IsFinished ||
            !int.TryParse(command.SafeRemainingArgument, out int second) ||
            first < 1 ||
            second < 1 ||
            first > _patrolNodes.Count ||
            second > _patrolNodes.Count)
        {
            actor.OutputHandler.Send(
                $"You must enter two valid patrol node positions between {1.ToString("N0", actor).ColourValue()} and {_patrolNodes.Count.ToString("N0", actor).ColourValue()}.");
            return false;
        }

        if (first == second)
        {
            actor.OutputHandler.Send("Those are the same patrol node position.");
            return false;
        }

        (_patrolNodes[first - 1], _patrolNodes[second - 1]) = (_patrolNodes[second - 1], _patrolNodes[first - 1]);
        Changed = true;
        actor.OutputHandler.Send(
            $"You swap patrol nodes {first.ToString("N0", actor).ColourValue()} and {second.ToString("N0", actor).ColourValue()} for the {Name.ColourName()} patrol route.");
        return true;
    }

    private bool BuildingCommandNodeDelete(ICharacter actor, StringStack command)
    {
        if (command.IsFinished && _patrolNodes.Contains(actor.Location))
        {
            _patrolNodes.Remove(actor.Location);
            actor.Location.RoomProposedForDeletion -= Node_RoomProposedForDeletion;
            Changed = true;
            actor.OutputHandler.Send(
                $"You remove your current location ({actor.Location.HowSeen(actor)}) from the list of patrol nodes.");
            return true;
        }

        if (command.IsFinished || !long.TryParse(command.SafeRemainingArgument, out long value))
        {
            actor.OutputHandler.Send("Which location do you want to remove as a patrol node?");
            return false;
        }

        IRoom location = Gameworld.Rooms.Get(value);
        if (location == null || !_patrolNodes.Contains(location))
        {
            actor.OutputHandler.Send("There is no such location on this patrol route.");
            return false;
        }

        _patrolNodes.Remove(location);
        location.RoomProposedForDeletion -= Node_RoomProposedForDeletion;
        Changed = true;
        actor.OutputHandler.Send(
            $"You remove the location {location.HowSeen(actor)} from the list of patrol nodes.");
        return true;
    }

    private bool BuildingCommandPriority(ICharacter actor, StringStack command)
    {
        if (command.IsFinished || !int.TryParse(command.SafeRemainingArgument, out int value))
        {
            actor.OutputHandler.Send(
                "What integer priority should this patrol route have in determining the allocation of resources? Higher is more important.");
            return false;
        }

        Priority = value;
        Changed = true;
        actor.OutputHandler.Send(
            $"The {Name.ColourName()} patrol now has a priority of {Priority.ToString("N0", actor).ColourValue()}.");
        return true;
    }

    private bool BuildingCommandStrategy(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"Which strategy do you want to use for this patrol?\nValid options are {PatrolStrategyFactory.Strategies.Select(x => x.ColourValue()).Humanize()}.");
            return false;
        }

        try
        {
            IPatrolStrategy strategy = PatrolStrategyFactory.GetStrategy(command.SafeRemainingArgument, actor.Gameworld);
            PatrolStrategy = strategy;
            Changed = true;
            actor.OutputHandler.Send($"This patrol will now use the {strategy.Name.ColourName()} patrol strategy.");
            return true;
        }
        catch
        {
            actor.OutputHandler.Send(
                $"There is no such patrol strategy.\nValid options are {PatrolStrategyFactory.Strategies.Select(x => x.ColourValue()).Humanize()}.");
            return false;
        }
    }

    private bool BuildingCommandLinger(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Do you want to set the linger time for major or minor nodes?");
            return false;
        }

        string type = command.PopSpeech().ToLowerInvariant();
        if (!type.In("major", "minor"))
        {
            actor.OutputHandler.Send("You must choose either major or minor nodes.");
            return false;
        }

        bool major = type.EqualTo("major");
        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"How long should this patrol linger on {(major ? "major" : "minor")} nodes?");
            return false;
        }

        if (!MudTimeSpan.TryParse(command.SafeRemainingArgument, out MudTimeSpan tspan))
        {
            actor.OutputHandler.Send("That is not a valid length of time.");
            return false;
        }

        if (major)
        {
            LingerTimeMajorNode = tspan;
            actor.OutputHandler.Send(
                $"The {Name.ColourName()} patrol will now linger for {tspan.Describe().ColourValue()} on major nodes.");
        }
        else
        {
            LingerTimeMinorNode = tspan;
            actor.OutputHandler.Send(
                $"The {Name.ColourName()} patrol will now linger for {tspan.Describe().ColourValue()} on minor nodes.");
        }

        Changed = true;
        return true;
    }

    private bool BuildingCommandTime(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"Which times of day did you want to set for this patrol to be active?\nValid options are: {Enum.GetValues(typeof(TimeOfDay)).OfType<TimeOfDay>().Select(x => x.DescribeColour()).ListToString()}.");
            return false;
        }

        List<TimeOfDay> values = new();
        while (!command.IsFinished)
        {
            string text = command.PopSpeech();
            if (!text.TryParseEnum<TimeOfDay>(out TimeOfDay value))
            {
                actor.OutputHandler.Send(
                    $"'{text}' is not a valid Time of Day. Valid options are: {Enum.GetValues(typeof(TimeOfDay)).OfType<TimeOfDay>().Select(x => x.DescribeColour()).ListToString()}.");
                return false;
            }

            if (!values.Contains(value))
            {
                values.Add(value);
            }
        }

        _timeOfDays.Clear();
        _timeOfDays.AddRange(values);
        Changed = true;
        actor.OutputHandler.Send(
            $"The {_name.ColourName()} patrol will now be active in the following times: {_timeOfDays.Select(x => x.DescribeColour()).ListToString()}.");
        return true;
    }

    private bool BuildingCommandName(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What do you want to rename this patrol route?");
            return false;
        }

        string name = command.SafeRemainingArgument.TitleCase();
        if (LegalAuthority.PatrolRoutes.Any(x => x.Name.EqualTo(name)))
        {
            actor.OutputHandler.Send(
                "That legal authority already has a patrol route with that name. Names must be unique per legal authority.");
            return false;
        }

        actor.OutputHandler.Send($"You rename the patrol route {_name.ColourName()} to {name.ColourName()}.");
        _name = name;
        Changed = true;
        return true;
    }

    private bool BuildingCommandProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "You must either specify a prog to control whether or not to run the patrol or use 'none' to clear the existing prog.");
            return false;
        }

        if (command.PeekSpeech().EqualTo("clear"))
        {
            StartPatrolProg = null;
            Changed = true;
            actor.OutputHandler.Send("This patrol route no longer uses a prog to determine whether it can begin.");
            return true;
        }

        IFutureProg prog = long.TryParse(command.SafeRemainingArgument, out long value)
            ? Gameworld.FutureProgs.Get(value)
            : Gameworld.FutureProgs.GetByName(command.SafeRemainingArgument);
        if (prog == null)
        {
            actor.OutputHandler.Send("There is no such prog.");
            return false;
        }

        if (!prog.ReturnType.CompatibleWith(ProgVariableTypes.Boolean))
        {
            actor.OutputHandler.Send(
                $"You must specify a prog that returns a boolean value, whereas {prog.MXPClickableFunctionName()} returns {prog.ReturnType.Describe().ColourValue()}.");
            return false;
        }

        if (!prog.MatchesParameters(new List<ProgVariableTypes> { }))
        {
            actor.OutputHandler.Send(
                $"You must specify a prog that does not accept any parameters, whereas {prog.MXPClickableFunctionName()} does not meet that criteria.");
            return false;
        }

        StartPatrolProg = prog;
        Changed = true;
        actor.OutputHandler.Send(
            $"This patrol route will now use the {prog.MXPClickableFunctionName()} prog to control whether it can start.");
        return true;
    }

    #region BuildingCommands

    #endregion

    public string Show(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Patrol Route #{Id.ToString("N0", actor)} - {Name.ColourName()}");
        sb.AppendLine($"Ready: {IsReady.ToColouredString()}");
        sb.AppendLine($"Priority: {Priority.ToString("N0", actor).ColourValue()}");
        sb.AppendLine($"Strategy: {PatrolStrategy.Name.ColourValue()}");
        if (PatrolStrategy is IConfigurablePatrolStrategy configurable)
        {
            sb.Append(configurable.ShowConfiguration(actor, this));
        }
        sb.AppendLine($"Linger (Major): {LingerTimeMajorNode.Describe(actor).ColourValue()}");
        sb.AppendLine($"Linger (Minor): {LingerTimeMinorNode.Describe(actor).ColourValue()}");
        sb.AppendLine($"Active Times: {TimeOfDays.Select(x => x.DescribeColour()).ListToString()}");
        sb.AppendLine(
            $"Patroller Numbers: {PatrollerNumbers.Select(x => $"{x.Value.ToString("N0", actor)} {(x.Value == 1 ? x.Key.Name : x.Key.Name.Pluralise())}".ColourValue()).ListToString()}");
        sb.AppendLine("Nodes:");
        foreach (IRoom node in PatrolNodes)
        {
            sb.AppendLine($"\t{node.Id.ToString("N0", actor)}) {node.HowSeen(actor)}");
        }

        if (_patrolNodes.Any())
        {
            sb.AppendLine();
            List<string> directions = new();
            for (int i = 0; i < _patrolNodes.Count; i++)
            {
                IRoom thisNode = _patrolNodes[i];
                IRoom nextNode = null;
                if (i + 1 < _patrolNodes.Count)
                {
                    nextNode = _patrolNodes[i + 1];
                }
                else
                {
                    nextNode = _patrolNodes[0];
                }

                if (thisNode == nextNode)
                {
                    continue;
                }

                IEnumerable<IRoomExit> path = thisNode.PathBetween(nextNode, 50, PathSearch.PathIncludeUnlockableDoors(actor));
                if (!path.Any())
                {
                    directions.Add($"[Broken Path between {thisNode.HowSeen(actor)} and {nextNode.HowSeen(actor)}]"
                        .Colour(Telnet.Red));
                    continue;
                }

                foreach (IRoomExit exit in path)
                {
                    directions.Add((exit is NonCardinalRoomExit ncce
                        ? $"{ncce.Verb} {ncce.PrimaryKeyword}".ToLowerInvariant()
                        : exit.OutboundDirection.DescribeBrief()).Colour(Telnet.Green));
                }
            }

            sb.AppendLine($"Path Summary: {directions.ListToString(conjunction: "", twoItemJoiner: "")}");
        }

        return sb.ToString();
    }
}
