using C5;
using MudSharp.Accounts;
using MudSharp.Body.Position;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Movement;

namespace MudSharp.Commands.Modules;

internal partial class MovementModule : Module<ICharacter>
{
    private MovementModule()
        : base("Movement")
    {
        IsNecessary = true;
    }

    public static MovementModule Instance { get; } = new();

    public override int CommandsDisplayOrder => 1;

    [PlayerCommand("Move", "n", "e", "s", "w", "u", "d", "ne", "nw", "se", "sw",
        "north", "east", "south", "west",
        "up", "down", "northeast", "northwest", "southeast", "southwest", "enter", "leave")]
    [DelayBlock("movement", "You cannot move until you stop {0}.")]
    [RequiredCharacterState(CharacterState.Able)]
    [DisplayOptions(CommandDisplayOptions.DisplayCommandWords)]
    [HelpInfo("move", @"Movement commands take you through an available exit in the named direction. The short compass forms such as #3n#0 and #3sw#0 are aliases for their full names. #3enter#0 and #3leave#0 use the corresponding available exit where one is present.

You can attach a parenthetical emote to describe how you depart. While you are already moving, further movement commands may be queued; in melee combat you must first get out of melee range.

The syntax is:

	#3north#0, #3south#0, #3east#0, #3west#0, #3up#0 or #3down#0
	#3northeast#0, #3northwest#0, #3southeast#0 or #3southwest#0
	#3enter#0 or #3leave#0
	#3<direction> (<emote>)#0

Append #3!#0 to override safe movement. On worlds enabling hostile guard challenges, #3north !!#0 challenges exit guards while retaining safe movement, and #3north ! !!#0 explicitly requests both. Put #3!!#0 after the target and before any emote. Challenges cannot be queued or used while controlling a vehicle.", AutoHelp.HelpArg)]
    protected static void Move(ICharacter actor, string input)
    {
		if (actor.Movement is not null && input.Contains("!!", StringComparison.Ordinal))
		{
			actor.Send("Guard challenges cannot be queued. Finish moving before challenging an exit guard.");
			return;
		}
        if (actor.Combat != null && actor.MeleeRange)
        {
            actor.Send("You must escape melee combat before you can move anywhere!");
            return;
        }

        StringStack ss = new(input);
        string direction = ss.PopSpeech();
        PlayerEmote emote = new(ss.PopParentheses(), actor.Body);

        if (!emote.Valid)
        {
            actor.OutputHandler.Send(emote.ErrorMessage);
            return;
        }

        if (actor.Movement != null)
        {
            if (Constants.CardinalDirectionStringToDirection.ContainsKey(direction) && !actor.QueuedMoveCommands.Any())
            {
                CardinalDirection targetDirection = Constants.CardinalDirectionStringToDirection[direction];
                if ((actor.Movement.ExitFor(actor) ?? actor.Movement.Exit) is { } currentExit &&
					targetDirection.IsOpposingDirection(currentExit.OutboundDirection) &&
                    actor.Movement.CanBeVoluntarilyCancelled && actor.Movement.IsMovementLeader(actor))
                {
                    actor.Movement.Cancel();
                    actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ turn|turns around.", actor)));
                    return;
                }
            }

            if (actor.Combat != null)
            {
                actor.Send("You cannot stack movement commands in combat. Wait until you stop moving first.");
                return;
            }

            actor.QueuedMoveCommands.Enqueue(input);
            actor.OutputHandler.Send("");
            return;
        }

        actor.Move(input);
    }

    [PlayerCommand("Follow", "follow", "fol")]
    [RequiredCharacterState(CharacterState.Awake)]
    [CommandPermission(PermissionLevel.NPC)]
    [HelpInfo("follow", @"The follow command is used to begin following someone, without their consent. Essentially, you will move in the same direction as the target when they start to move, but you don't otherwise count as in their party. It's as if you were very rapidly entering the same movement commands as they were when you see them move.

The syntax is as follows:

	#3follow <target>#0 - begins following a target
	#3follow self#0 - stops following a target

#1Note: You may follow targets into situations that are dangerous or illegal with this command.#0", AutoHelp.HelpArg)]
    protected static void Follow(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        string starget = ss.SafeRemainingArgument;

        ICharacter target = actor.TargetActor(starget);
		if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return;
        if (target is null)
        {
            actor.OutputHandler.Send("You don't see anyone like that.");
            return;
        }

        if (CharacterInstanceIdentityComparer.SamePhysicalInstance(target, actor))
        {
            if (actor.Following == null)
            {
                actor.Send("You are not following anyone.");
                return;
            }

            actor.Send("You stop following {0}.", actor.Following.HowSeen(actor));
			if (!MudSharp.NPC.AI.CommandExecutionScope.TryContinue(actor)) return;
            actor.Follow(null);
            return;
        }

        actor.Follow(target);
        actor.Send("You will now try to follow {0}.", actor.Following.HowSeen(actor));

    }

    public const string PartyHelp =
        @"The party command is used to create and manage parties, which are groups of people who will follow each other when moving around. All parties have a leader, and whenever the leader moves the rest of the party will move with them. Parties will move at the speed of their slowest member so that everyone arrives at the same time.

The syntax for this command is as follows:

	#3party#0 - show information on your current party
	#3party invite <target>#0 - invite the target to join your party with you as a leader
	#3party join <target>#0 - petition the target to let you join their party
	#3party merge <target>#0 - propose to the target that your two parties should merge into one with you as the leader
	#3party leave#0 - leaves your current party
	#3party eject <target>#0 - as the leader, eject someone from your party
	#3party disband#0 - as the leader, disband your party
	#3party promote <target>#0 - as the leader, promote someone else to leader (you will no longer be the leader)
	#3party speed <speed>#0 - as the leader, sets a speed that everyone in the party should follow";

    [PlayerCommand("Party", "party")]
    [RequiredCharacterState(CharacterState.Awake)]
    [HelpInfo("party", PartyHelp, AutoHelp.HelpArg)]
    protected static void Party(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        string cmd = ss.PopSpeech().ToLowerInvariant();
        if (cmd.Length == 0)
        {
            if (actor.Party == null)
            {
                actor.OutputHandler.Send("You are not in a party.");
                return;
            }

            StringBuilder sb = new("Your party consists of the following:\n\n");
            sb.AppendLine(actor.Party.DisplayMembers(actor));

            if (actor.Party.Party != null)
            {
                sb.AppendLine("Your party is following " + actor.Party.Party.Leader.HowSeen(actor) + "'s party.");
            }

            actor.OutputHandler.Send(sb.ToString());
            return;
        }

        switch (cmd)
        {
            case "speed":
            case "merge":
            case "eject":
            case "promote":
            case "disband":
                if (actor.Party == null)
                {
                    actor.OutputHandler.Send("You are not in a party.");
                    return;
                }

                if (!CharacterInstanceIdentityComparer.SamePhysicalInstance(actor.Party.Leader, actor))
                {
                    actor.OutputHandler.Send("You are not the leader of your party.");
                    return;
                }

                break;
        }

        ICharacter target = null;
        switch (cmd)
        {
            case "speed":
                cmd = ss.PopSpeech().ToLowerInvariant();
                if (cmd.Length == 0)
                {
                    actor.OutputHandler.Send("Which speed would you like to set for the party?");
                    return;
                }

                IMoveSpeed speed = actor.Speeds.GetByIdOrName(cmd);
                if (speed is null)
                {
                    actor.OutputHandler.Send($"The text {cmd.ColourCommand()} is not a valid speed for you.");
                    return;
                }

                actor.OutputHandler.Send($"You order your party to begin moving at {speed.PresentParticiple.ToLowerInvariant().ColourValue()} speed.");
                actor.CurrentSpeeds[speed.Position] = speed;
                foreach (ICharacter ch in actor.Party.CharacterMembers)
                {
                    if (CharacterInstanceIdentityComparer.SamePhysicalInstance(ch, actor))
                    {
                        continue;
                    }

                    ch.OutputHandler.Send(new EmoteOutput(new Emote($"@ orders your party to begin moving at {speed.PresentParticiple.ToLowerInvariant().ColourCommand()} speed.", actor, actor)));
                    if (ch.Speeds.Contains(speed))
                    {
                        ch.CurrentSpeeds[speed.Position] = speed;
                        ch.OutputHandler.Send($"When you move while you are {speed.Position.DescribeLocationMovementParticiple.ColourValue()}, you will now {speed.FirstPersonVerb.ToLowerInvariant().ColourCommand()}");
                    }
                    else
                    {
                        IMoveSpeed chspeed = ch.Speeds
                                        .Where(x => x.Position == speed.Position)
                                        .FirstOrDefault(x => x.Multiplier == speed.Multiplier) ??
                                      ch.Speeds
                                        .Where(x => x.Position == speed.Position)
                                        .Where(x => x.Multiplier >= speed.Multiplier)
                                        .FirstMin(x => x.Multiplier)
                            ;
                        if (chspeed is null)
                        {
                            ch.OutputHandler.Send("You were unable to comply with a valid matching speed.");
                            actor.OutputHandler.Send($"{ch.HowSeen(actor, true)} was unable to comply with a matching speed.");
                            continue;
                        }

                        ch.CurrentSpeeds[chspeed.Position] = chspeed;
                        ch.OutputHandler.Send($"When you move while you are {chspeed.Position.DescribeLocationMovementParticiple.ColourValue()}, you will now {chspeed.FirstPersonVerb.ToLowerInvariant().ColourCommand()}");
                    }
                }

                break;
            case "join":
                cmd = ss.PopSpeech().ToLowerInvariant();
                if (cmd.Length == 0)
                {
                    actor.OutputHandler.Send("Who do you wish to petition to join their party?");
                    return;
                }

                target = actor.TargetActor(cmd);
                if (target == null)
                {
                    actor.OutputHandler.Send(
                        "You do not see anyone like that to petition about joining their party.");
                    return;
                }

                if (target.Party != null && target.Party == actor.Party)
                {
                    actor.OutputHandler.Send("You are already in the same party as " +
                                             target.HowSeen(actor.Body) + ".");
                    return;
                }

                target.AddEffect(new Accept(target, new PartyJoinProposal(actor, target)),
                    TimeSpan.FromSeconds(60));
                actor.Body.OutputHandler.Send("You request to join " + target.HowSeen(actor.Body) + "'s party.");
                target.OutputHandler.Send(actor.Body.HowSeen(target, true) +
                                          " has asked to join your party. Use " + "ACCEPT".Colour(Telnet.Cyan) +
                                          " or " + "DECLINE".Colour(Telnet.Cyan) + " to respond to " +
                                          actor.Body.ApparentGender(target).Possessive() + " request.");
                break;
            case "invite":
                cmd = ss.PopSpeech().ToLowerInvariant();
                if (cmd.Length == 0)
                {
                    actor.OutputHandler.Send("Who do you wish to invite to join your party?");
                    return;
                }

                target = actor.TargetActor(cmd);
                if (target == null)
                {
                    actor.OutputHandler.Send("You do not see anyone like that to invite to join your party.");
                    return;
                }

                if (target.Party != null && target.Party == actor.Party)
                {
                    actor.OutputHandler.Send("You are already in the same party as " +
                                             target.HowSeen(actor.Body) + ".");
                    return;
                }

                target.AddEffect(new Accept(target, new PartyInviteProposal(actor, target)),
                    TimeSpan.FromSeconds(60));
                actor.OutputHandler.Send("You request that " + target.HowSeen(actor.Body) + " joins your party.");
                target.OutputHandler.Send(actor.Body.HowSeen(target, true) + " has asked you to join " +
                                          actor.Body.ApparentGender(target).Possessive() + " party. Use " +
                                          "ACCEPT".Colour(Telnet.Cyan) + " or " + "DECLINE".Colour(Telnet.Cyan) +
                                          " to respond to " + actor.Body.ApparentGender(target).Possessive() +
                                          " request.");
                break;
            case "promote":
                cmd = ss.PopSpeech().ToLowerInvariant();
                if (cmd.Length == 0)
                {
                    actor.OutputHandler.Send("Who do you wish to promote to the new party leader?");
                    return;
                }

                target = actor.TargetActor(cmd);
                if (target == null)
                {
                    actor.OutputHandler.Send("You do not see anyone like that to promote to party leader.");
                    return;
                }

                if (actor.Party == null || target.Party != actor.Party)
                {
                    actor.OutputHandler.Send("You are not in the same party as " + target.HowSeen(actor.Body) +
                                             ".");
                    return;
                }

                if (!CharacterInstanceIdentityComparer.SamePhysicalInstance(actor.Party.Leader, actor))
                {
                    actor.OutputHandler.Send("You are not the leader of your party.");
                    return;
                }

                actor.Party.SetLeader(target);
                foreach (IMove ch in actor.Party.Members)
                {
                    if (SameMove(ch, actor))
                    {
                        continue;
                    }

                    ch.OutputHandler.Send(actor.HowSeen(ch, true) + " has promoted " + target.HowSeen(ch) +
                                          " to the leader of your party.");
                }

                actor.OutputHandler.Send("You promote " + target.HowSeen(actor) +
                                         " to the leader of your party.");

                break;
            case "leave":
                if (actor.Party == null)
                {
                    actor.OutputHandler.Send("You are not in a party.");
                    return;
                }

                foreach (IMove ch in actor.Party.Members)
                {
                    if (ch == actor)
                    {
                        continue;
                    }

                    ch.OutputHandler.Send(actor.HowSeen(ch, true) + " has left the party.");
                }

                actor.OutputHandler.Send("You leave the party.");
                actor.LeaveParty();
                break;
            case "disband":
                if (actor.Party == null)
                {
                    actor.OutputHandler.Send("You are not in a party.");
                    return;
                }

                if (!CharacterInstanceIdentityComparer.SamePhysicalInstance(actor.Party.Leader, actor))
                {
                    actor.OutputHandler.Send("You are not the leader of your party.");
                    return;
                }

                foreach (IMove ch in actor.Party.Members)
                {
                    if (SameMove(ch, actor))
                    {
                        continue;
                    }

                    ch.OutputHandler.Send(actor.HowSeen(ch, true) + " has disbanded the party.");
                }

                actor.OutputHandler.Send("You disband your party.");
                actor.Party.Disband();
                break;
            case "merge":
                if (actor.Party == null)
                {
                    actor.OutputHandler.Send("You are not in a party.");
                    return;
                }

                if (!CharacterInstanceIdentityComparer.SamePhysicalInstance(actor.Party.Leader, actor))
                {
                    actor.OutputHandler.Send("You are not the leader of your party.");
                    return;
                }

                cmd = ss.PopSpeech().ToLowerInvariant();
                if (cmd.Length == 0)
                {
                    actor.OutputHandler.Send("With whose party do you wish to merge?");
                    return;
                }

                target = actor.TargetActor(cmd);
                if (target == null)
                {
                    actor.OutputHandler.Send("You do not see anyone like that with whom to merge parties.");
                    return;
                }

                if (target.Party == null)
                {
                    actor.OutputHandler.Send(target.HowSeen(actor, true) +
                                             " is not in a party, and so you cannot merge with them.");
                    return;
                }

                if (target.Party == actor.Party)
                {
                    actor.OutputHandler.Send("You are already in the same party as " + target.HowSeen(actor) +
                                             ".");
                    return;
                }

                target.AddEffect(new Accept(target, new PartyMergeProposal(actor, target)),
                    TimeSpan.FromSeconds(120));
                actor.OutputHandler.Send("You request that your party be merged with that of " +
                                         target.HowSeen(actor) + ".");
                target.OutputHandler.Send(actor.HowSeen(target, true) + " has asked merge " +
                                          actor.ApparentGender(target).Possessive() + " party with yours. Use " +
                                          "ACCEPT".Colour(Telnet.Cyan) + " or " + "DECLINE".Colour(Telnet.Cyan) +
                                          " to respond to " + actor.Body.ApparentGender(target).Possessive() +
                                          " request.");
                break;
            //case "follow":
            //case "stop":
            case "eject":
                if (actor.Party == null)
                {
                    actor.OutputHandler.Send("You are not in a party.");
                    return;
                }

                if (!CharacterInstanceIdentityComparer.SamePhysicalInstance(actor.Party.Leader, actor))
                {
                    actor.OutputHandler.Send("You are not the leader of your party.");
                    return;
                }

                cmd = ss.PopSpeech().ToLowerInvariant();
                if (cmd.Length == 0)
                {
                    actor.OutputHandler.Send("Who do you wish to eject from your party?");
                    return;
                }

                target = actor.TargetActor(cmd);
                if (target == null)
                {
                    actor.OutputHandler.Send("You do not see anyone like that to eject from your party.");
                    return;
                }

                if (target.Party != actor.Party)
                {
                    actor.OutputHandler.Send(target.HowSeen(actor.Body, true) + " is not in your party.");
                    return;
                }

                actor.OutputHandler.Send("You eject " + target.HowSeen(actor) + " from your party.");
                foreach (IMove ch in actor.Party.Members.Where(x => !SameMove(x, actor) && !SameMove(x, target)))
                {
                    ch.OutputHandler.Send(actor.HowSeen(ch, true) + " ejects " + target.HowSeen(ch) +
                                          " from your party.");
                }

                target.OutputHandler.Send(actor.HowSeen(target, true) + " ejects you from " +
                                          actor.ApparentGender(target).Possessive() + " party.");
                target.LeaveParty();

                break;
            default:
                actor.OutputHandler.Send(PartyHelp.SubstituteANSIColour());
                return;
        }
    }

    private static bool SameMove(IMove first, IMove second)
    {
        if (first is null || second is null)
        {
            return false;
        }

        if (ReferenceEquals(first, second))
        {
            return true;
        }

        return first is ICharacter firstCharacter &&
               second is ICharacter secondCharacter &&
               CharacterInstanceIdentityComparer.SamePhysicalInstance(firstCharacter, secondCharacter);
    }

    [PlayerCommand("Speed", "speed")]
    [HelpInfo("speed", @"The #3speed#0 command shows or changes the pace you use when moving. Available speeds depend on your current body position, and the chosen speed is remembered separately for each position.

Using the command by itself lists the speeds you can currently adopt. Choose one by name to use it for the position it belongs to.

The syntax is:

	#3speed#0
	#3speed <speed>#0", AutoHelp.HelpArg)]
    protected static void Speed(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        string cmd = ss.PopSpeech().ToLowerInvariant();

        if (cmd.Length == 0)
        {
            StringBuilder sb = new();
            sb.AppendLine(
                $"You can adopt the following speeds for each position, sorted in ascending order of quickness:");
            foreach (IPositionState position in actor.Speeds.Select(x => x.Position).Distinct())
            {
                sb.AppendLine($"\tWhen {position.DescribeLocationMovementParticiple.TitleCase().ColourValue()}");
                foreach (IMoveSpeed item in actor.Speeds.Where(x => x.Position == position)
                                          .OrderByDescending(x => x.Multiplier))
                {
                    sb.AppendLine($"\t\t{item.Name.TitleCase().ColourCommand()}");
                }
            }

            actor.OutputHandler.Send(sb.ToString());
            return;
        }

        IMoveSpeed speed = actor.Speeds.FirstOrDefault(x => x.Name.EqualTo(cmd)) ??
                    actor.Speeds.FirstOrDefault(
                        x => x.Name.StartsWith(cmd, StringComparison.InvariantCultureIgnoreCase));
        if (speed == null)
        {
            actor.OutputHandler.Send("That is not a valid speed for you.");
            return;
        }

        SetPace(actor, speed);
        actor.OutputHandler.Send($"When you move while you are {speed.Position.DescribeLocationMovementParticiple.ColourValue()}, you will now {speed.FirstPersonVerb.ToLowerInvariant().ColourCommand()}");
    }

	internal static void SetPace(ICharacter actor, IMoveSpeed speed)
	{
		actor.CurrentSpeeds[speed.Position] = speed;
		actor.RemoveAllEffects(x => x.IsEffectType<PreFleeSpeed>(), false);
	}
}
