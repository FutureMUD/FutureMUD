using Humanizer;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Body.Traits.Subtypes;
using MudSharp.Character;
using MudSharp.Character.Name;
using MudSharp.Combat;
using MudSharp.Communication.Language;
using MudSharp.Community;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Database;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.Framework.Scheduling;
using MudSharp.Form.Material;
using MudSharp.FutureProg.Statements;
using MudSharp.GameItems;
using MudSharp.GameItems.Prototypes;
using MudSharp.Menus;
using MudSharp.RPG.ScriptedEvents;
using MudSharp.NPC;
using MudSharp.Planes;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Knowledge;
using MudSharp.Work.Foraging;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MudSharp.Commands.Modules;

internal class GameModule : Module<ICharacter>
{
    private GameModule()
        : base("Game")
    {
        IsNecessary = true;
    }

    public static GameModule Instance { get; } = new();
    public override int CommandsDisplayOrder => 0;

    internal static readonly BuiltInCombatMoveType[] NaturalAttackTypesForDisplay =
    [
		BuiltInCombatMoveType.AmbushAttack,
		BuiltInCombatMoveType.BackstabAttackUnarmed,
        BuiltInCombatMoveType.NaturalWeaponAttack,
        BuiltInCombatMoveType.StaggeringBlowUnarmed,
        BuiltInCombatMoveType.DownedAttackUnarmed,
        BuiltInCombatMoveType.UnbalancingBlowUnarmed,
        BuiltInCombatMoveType.PushbackUnarmed,
        BuiltInCombatMoveType.ScreechAttack,
        BuiltInCombatMoveType.WardFreeUnarmedAttack,
        BuiltInCombatMoveType.ClinchUnarmedAttack,
        BuiltInCombatMoveType.UnarmedSmashItem,
        BuiltInCombatMoveType.EnvenomingAttack,
        BuiltInCombatMoveType.EnvenomingAttackClinch,
        BuiltInCombatMoveType.UnbalancingBlowClinch,
        BuiltInCombatMoveType.StaggeringBlowClinch,
        BuiltInCombatMoveType.SwoopAttackUnarmed,
        BuiltInCombatMoveType.RangedNaturalAttack,
        BuiltInCombatMoveType.BreathWeaponAttack,
        BuiltInCombatMoveType.SpitNaturalAttack,
        BuiltInCombatMoveType.ExplosiveNaturalAttack,
        BuiltInCombatMoveType.BuffetingNaturalAttack
    ];

    [PlayerCommand("SkillLevels", "skilllevels")]
    [HelpInfo("skilllevels", @"The #3skilllevels#0 command lists the named skill or attribute's descriptive level bands in order. Administrators can inspect any defined trait; other characters can inspect only their own traits.

The syntax is:

	#3skilllevels <skill|attribute>#0", AutoHelp.HelpArgOrNoArg)]
    protected static void SkillLevels(ICharacter actor, string command)
    {
        string traitName = command.RemoveFirstWord();
        List<ITraitDefinition> traits = actor.IsAdministrator()
            ? actor.Gameworld.Traits.ToList()
            : actor.Traits.Select(x => x.Definition).ToList();
        ITraitDefinition trait = traits.FirstOrDefault(x => x.Name.EqualTo(traitName)) ??
                    traits.FirstOrDefault(
                        x => x.Name.StartsWith(traitName, StringComparison.InvariantCultureIgnoreCase)) ??
                    traits.OfType<IAttributeDefinition>().FirstOrDefault(x => x.Alias.EqualTo(traitName));

        if (trait == null)
        {
            actor.OutputHandler.Send(actor.IsAdministrator()
                ? "There is no such skill or attribute"
                : "You do not have any such skill or attribute.");
            return;
        }

        StringBuilder sb = new();
        sb.Append("Levels for ");
        switch (trait.TraitType)
        {
            case TraitType.Attribute:
                sb.Append("attribute");
                break;
            case TraitType.Skill:
                sb.Append("skill");
                break;
        }

        sb.Append(" ");
        sb.Append(trait.Name.TitleCase().ColourValue());
        sb.AppendLine(":");
        foreach (string level in trait.Decorator.OrderedDescriptors)
        {
            sb.AppendLine($"\t{level.TitleCase()}");
        }

        actor.OutputHandler.Send(sb.ToString());
    }

	[PlayerCommand("Command", "command")]
	[HelpInfo("command", @"The #3command#0 command instructs an NPC or AI-controlled character that is configured to accept your orders. Eligibility is determined by that character's AI, and the target may be resolved even when ordinary sight or consciousness rules would prevent it.

	The syntax is:

	#3command <target> <command text>#0", AutoHelp.HelpArgOrNoArg)]
	protected static void Command(ICharacter actor, string command)
	{
        StringStack ss = new(command.RemoveFirstWord());
        ICharacter target = actor.TargetActor(ss.PopSpeech(),
            PerceiveIgnoreFlags.IgnoreConsciousness | PerceiveIgnoreFlags.IgnoreDark);
        if (target == null)
        {
            actor.Send("You don't see anyone like that to issue a command to.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.Send("What command do you want to issue?");
            return;
        }

		if (target is not IArtificialIntelligenceControlledCharacter controlled ||
		    !controlled.HandlesEvent(Events.EventType.CommandIssuedToCharacter))
		{
			if (actor.CanSee(target))
			{
                actor.Send($"You can't issue commands to {target.HowSeen(actor)}.");
            }
            else
            {
                actor.Send("You don't see anyone like that to issue a command to.");
            }

			return;
		}

		controlled.HandleEvent(Events.EventType.CommandIssuedToCharacter, target, actor, ss.RemainingArgument);
	}

    [PlayerCommand("Notify", "notify")]
    [HelpInfo("notify", @"The #3notify#0 command is used to let other people know that you are online and available for roleplay, and respond to such notifications.

You can either notify all players in a clan with #3notify <clan name>#0, or notify a specific character with #3notify <character name>#0. Anyone online will get a prompt to type #3notify#0 to respond to let you know they're online.

This command exists to let players coordinate between one another, but overuse of this command is discouraged.", AutoHelp.HelpArg)]
    protected static void Notify(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());

        if (string.IsNullOrEmpty(ss.PopSpeech()))
        {
            List<INotifyEffect> effects = actor.EffectsOfType<INotifyEffect>().ToList();
            if (!effects.Any())
            {
                actor.OutputHandler.Send("Nobody has notified you that they are online.");
                return;
            }

            INotifyEffect effect = effects.First();
            actor.OutputHandler.Send(
                $"You notify {effect.NotifyTarget.HowSeen(actor, true, flags: PerceiveIgnoreFlags.IgnoreCanSee)} that you are online and available to roleplay.");
            effect.NotifyTarget.OutputHandler.Send(
                $"[{actor.HowSeen(effect.NotifyTarget, true, flags: PerceiveIgnoreFlags.IgnoreCanSee)} is online.]".ColourIncludingReset(Telnet.Yellow));
            actor.RemoveEffect(effect);
            return;
        }

        IClanMembership clan =
            actor.ClanMemberships.FirstOrDefault(
                x => x.Clan.FullName.Equals(ss.Last, StringComparison.InvariantCultureIgnoreCase)) ??
            actor.ClanMemberships.FirstOrDefault(
                x => x.Clan.Alias.Equals(ss.Last, StringComparison.InvariantCultureIgnoreCase));
        if (clan == null)
        {
            IEnumerable<ICharacter> characters = actor.Gameworld.Characters.Except(actor).GetAllByName(ss.Last);
            foreach (ICharacter character in characters)
            {
                character.AddEffect(new Notify(character, actor, false), TimeSpan.FromSeconds(300));
                character.OutputHandler.Send(
                    new EmoteOutput(
                        new Emote(
                            string.Format(
                                "[{1} is online (notified you as {0}). Use notify to reply in kind.]".ColourIncludingReset(
                                    Telnet.Yellow),
                                ss.Last.TitleCase(),
                                actor.HowSeen(character, true, colour: true, flags: PerceiveIgnoreFlags.IgnoreCanSee)
                            ), character, actor)));
            }

            actor.OutputHandler.Send("If any such individuals are online, they have been notified.");
            return;
        }

        IEnumerable<ICharacter> clanCharacters =
            actor.Gameworld.Characters.Except(actor).Where(x => x.ClanMemberships.Any(y => y.Clan == clan.Clan));
        foreach (ICharacter character in clanCharacters)
        {
            character.AddEffect(new Notify(character, actor, true), TimeSpan.FromSeconds(300));
            character.OutputHandler.Send(
                new EmoteOutput(
                    new Emote(
                        string.Format("[{1} ({0}) is online. Use notify to reply in kind.]".Colour(Telnet.Yellow),
                            clan.Clan.FullName.TitleCase(),
                            actor.HowSeen(character, true, colour: false, flags: PerceiveIgnoreFlags.IgnoreCanSee)
                        ), character, actor)));
        }

        actor.OutputHandler.Send("All clan members currently online have been notified.");
    }

    [PlayerCommand("Helpless", "helpless")]
    [HelpInfo("helpless", @"The helpless command is used to make yourself completely and utterly helpless; you will not resist attempts to subdue, manipulate, interact with your inventory, perform medical procedures or even attack you.

The syntax for this command is #3helpless#0, which will toggle the effect.", AutoHelp.HelpArg)]
    protected static void Helpless(ICharacter actor, string input)
    {
        if (actor.EffectsOfType<VoluntarilyHelpless>().Any())
        {
            actor.RemoveAllEffects(x => x.IsEffectType<VoluntarilyHelpless>());
            actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ are|is no longer passively accepting &0's fate.",
                actor, actor)));
            return;
        }

        actor.AddEffect(new VoluntarilyHelpless(actor));
        actor.OutputHandler.Handle(new EmoteOutput(new Emote(
            "@ are|is now voluntarily helpless: #0 will now passively accept whatever is done to them.", actor,
            actor)));
        actor.Send($"Type {"helpless".Colour(Telnet.Yellow)} again to remove this effect.");
    }

    [PlayerCommand("Attacks", "attacks")]
    [HelpInfo("Attacks",
        @"This command is used to list the available attacks that you have, either from weapons or otherwise any other source.

The syntax is either #3attacks#0 to see all attacks (unarmed, weapons, implants or magic) or #3attacks <weapon>#0 to see just attacks with a particular weapon.

For a full list of difficulties, see #3SHOW DIFFICULTIES#0.
For a full list of combat flags, see #3SHOW COMBATFLAGS#0", AutoHelp.HelpArg)]
    protected static void Attacks(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        StringBuilder sb = new();

        void AddAttacksForWeapon(IMeleeWeapon targetWeapon)
        {
            if (sb.Length > 0)
            {
                sb.AppendLine();
                sb.AppendLine();
            }
            sb.AppendLine($"You are currently able to use the following attacks with {targetWeapon.Parent.HowSeen(actor)}:\n");
            sb.AppendLine(StringUtilities.GetTextTable(
                from attack in targetWeapon.WeaponType
                                           .UsableAttacks(actor, targetWeapon.Parent, null, AttackHandednessOptions.Any, true,
                                               BuiltInCombatMoveType.UseWeaponAttack,
                                               BuiltInCombatMoveType.UnbalancingBlow,
                                               BuiltInCombatMoveType.StaggeringBlow,
                                               BuiltInCombatMoveType.WardFreeAttack,
                                               BuiltInCombatMoveType.ClinchAttack,
                                               BuiltInCombatMoveType.MeleeWeaponSmashItem)
                                           .Distinct()
                select new List<string>
                {
                    attack.Name,
                    $"{attack.Orientation.Describe()} {attack.Alignment.Describe()}",
                    attack.MoveType.Describe(),
                    attack.Intentions.DescribeBrief(),
                    attack.StaminaCost.ToStringN2Colour(actor),
                    TimeSpan.FromSeconds(attack.BaseDelay).Humanize(1, actor.Account.Culture, TimeUnit.Millisecond),
                    attack.Profile.BaseAttackerDifficulty.DescribeBrief(true),
                    attack.Profile.BaseBlockDifficulty.DescribeBrief(true),
                    attack.Profile.BaseParryDifficulty.DescribeBrief(true),
                    attack.Profile.BaseDodgeDifficulty.DescribeBrief(true),
                    attack.SpecialListText
                },
                new List<string>
                {
                    "Name",
                    "Orientation",
                    "Type",
                    "Intentions",
                    "Stamina",
                    "Delay",
                    "Difficulty",
                    "Block",
                    "Parry",
                    "Dodge",
                    "Special"
                },
                actor,
                Telnet.Red
            ));
        }

        if (ss.IsFinished)
        {
            sb.AppendLine($"You are currently able to use the following unarmed attacks:\n");
            sb.AppendLine(StringUtilities.GetTextTable(
                from attack in actor.Race.UsableNaturalWeaponAttacks(actor, null, true,
                    NaturalAttackTypesForDisplay).Select(x => x.Attack).Distinct()
                select new List<string>
                {
                    attack.Name,
                    $"{attack.Orientation.Describe()} {attack.Alignment.Describe()}",
                    attack.MoveType.Describe(),
                    attack.Intentions.DescribeBrief(),
                    attack.StaminaCost.ToStringN2Colour(actor),
                    TimeSpan.FromSeconds(attack.BaseDelay).Humanize(1, actor.Account.Culture, TimeUnit.Millisecond),
                    attack.Profile.BaseAttackerDifficulty.DescribeBrief(true),
                    attack.Profile.BaseBlockDifficulty.DescribeBrief(true),
                    attack.Profile.BaseParryDifficulty.DescribeBrief(true),
                    attack.Profile.BaseDodgeDifficulty.DescribeBrief(true),
                    attack.SpecialListText

                },
                new List<string>
                {
                    "Name",
                    "Orientation",
                    "Type",
                    "Intentions",
                    "Stamina",
                    "Delay",
                    "Difficulty",
                    "Block",
                    "Parry",
                    "Dodge",
                    "Special"
                },
                actor,
                Telnet.Red
            ));

            foreach (IMeleeWeapon weapon in actor.Body.WieldedItems.SelectNotNull(x => x.GetItemType<IMeleeWeapon>()))
            {
                AddAttacksForWeapon(weapon);
            }

            foreach (IImplantMeleeWeapon weapon in actor.Body.Implants.OfType<IImplantMeleeWeapon>())
            {
                AddAttacksForWeapon(weapon);
            }

            actor.OutputHandler.Send(sb.ToString());
            return;
        }

        IGameItem target = actor.TargetHeldItem(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You aren't holding anything like that to see your attacks with.");
            return;
        }

        IMeleeWeapon targetAsWeapon = target.GetItemType<IMeleeWeapon>();
        if (targetAsWeapon == null)
        {
            actor.Send($"{target.HowSeen(actor, true)} is not a melee weapon.");
            return;
        }

        AddAttacksForWeapon(targetAsWeapon);
        actor.Send(sb.ToString());
    }

	[PlayerCommand("More", "more")]
	[HelpInfo("more", @"The #3more#0 command continues output that has been paused by the game's pager. It is most useful when a long list or report tells you that more text is available.

	The syntax is:

	#3more#0", AutoHelp.HelpArg)]
	protected static void More(ICharacter actor, string input)
    {
        actor.OutputHandler.More();
    }

    [PlayerCommand("Keyword", "keyword")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("keyword", @"The #3keyword#0 command shows what visible people and items match a targeting keyword. Prefixing a keyword with a number follows normal target-selection numbering. Use the #3in#0 form to test only a container's visible contents.

The syntax is:

	#3keyword <keyword>[.<keyword> ...]#0
	#3keyword in <container> <keyword>[.<keyword> ...]#0", AutoHelp.HelpArgOrNoArg)]
    protected static void Keyword(ICharacter actor, string input)
    {
        input = input.RemoveFirstWord().ToLowerInvariant();
        StringStack ss = new(input);

        string[] strings = input.Split(".".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
        List<string> keystrings;
        StringBuilder sb = new();
        int i = 1;

        if (ss.Peek().EqualTo("in"))
        {
            ss.PopSpeech();
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("Check for keywords in what container?");
                return;
            }

            IGameItem target = actor.TargetItem(ss.PopSpeech());
            if (target == null)
            {
                actor.OutputHandler.Send("You don't see anything like that to check keywords in.");
                return;
            }

            IContainer container = target.GetItemType<IContainer>();
            if (container == null)
            {
                actor.OutputHandler.Send($"{target.HowSeen(actor, true)} is not a container.");
                return;
            }

            if (!container.Transparent && target.GetItemType<IOpenable>()?.IsOpen == false)
            {
                actor.OutputHandler.Send($"{target.HowSeen(actor, true)} is not open, and you cannot see inside.");
                return;
            }

            input = ss.SafeRemainingArgument;
            strings = input.Split(".".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            if (strings.Length == 0)
            {
                actor.OutputHandler.Send("Which keywords did you want to test in that container?");
                return;
            }

            keystrings = int.TryParse(strings[0], out _) ? strings.Skip(1).ToList() : strings.ToList();
            sb.AppendLine($"The following targets match the supplied keyword in {target.HowSeen(actor)}:");
            List<IGameItem> matchingItems =
                container.Contents.Where(x => x.HasKeywords(keystrings, actor, true) || actor.HasDubFor(x, keystrings))
                         .ToList();
            foreach (IGameItem item in matchingItems)
            {
                sb.AppendLine($"\t{i++}: {item.HowSeen(actor)}");
            }

            actor.OutputHandler.Send(sb.ToString());
            return;
        }

        keystrings = strings.Length > 0 && int.TryParse(strings[0], out _)
            ? strings.Skip(1).ToList()
            : strings.ToList();

        sb.AppendLine($"The following targets match the supplied keyword {input.Colour(Telnet.Yellow)}:");

        List<ICharacter> matchingChars =
            actor.Location.LayerCharacters(actor.RoomLayer).Except(actor)
                 .Where(x => x.HasKeywords(keystrings, actor, true) || actor.HasDubFor(x, keystrings))
                 .ToList();
        List<IGameItem> matchingRoomObjects =
            actor.Location.LayerGameItems(actor.RoomLayer).Where(x =>
                     x.HasKeywords(keystrings, actor, true) || actor.HasDubFor(x, keystrings))
                 .ToList();
        List<IGameItem> matchingPersonalObjects =
            actor.Body.ExternalItems
                 .Where(x => x.HasKeywords(keystrings, actor, true) || actor.HasDubFor(x, keystrings)).ToList();

        sb.AppendLine("If the target can be either a person or item:".FluentTagMXP("U"));
        foreach (
            IPerceivable item in
            matchingChars.Cast<IPerceivable>().Concat(matchingPersonalObjects.Concat(matchingRoomObjects)))
        {
            sb.AppendLine($"\t{i++}: {item.HowSeen(actor)}");
        }

        sb.AppendLine();
        sb.AppendLine("If the target is only a person:".FluentTagMXP("U"));
        i = 1;
        foreach (ICharacter item in matchingChars)
        {
            sb.AppendLine($"\t{i++}: {item.HowSeen(actor)}");
        }

        sb.AppendLine();
        sb.AppendLine("If the target is only an item (in room or inventory):".FluentTagMXP("U"));
        i = 1;
        foreach (IGameItem item in matchingPersonalObjects.Concat(matchingRoomObjects))
        {
            sb.AppendLine($"\t{i++}: {item.HowSeen(actor)}");
        }

        sb.AppendLine();
        sb.AppendLine("If the target is only an inventory item:".FluentTagMXP("U"));
        i = 1;
        foreach (IGameItem item in matchingPersonalObjects)
        {
            sb.AppendLine($"\t{i++}: {item.HowSeen(actor)}");
        }

        sb.AppendLine();
        sb.AppendLine("If the target is only a room item:".FluentTagMXP("U"));
        i = 1;
        foreach (IGameItem item in matchingRoomObjects)
        {
            sb.AppendLine($"\t{i++}: {item.HowSeen(actor)}");
        }

        actor.OutputHandler.Send(sb.ToString());
    }

	[PlayerCommand("Statistics", "statistics", "stats")]
	[HelpInfo("statistics", @"The #3statistics#0 command displays public information about the game, including its engine version, uptime, player-account activity, world size and record online population. The alias #3stats#0 is equivalent.

	The syntax is:

	#3statistics#0", AutoHelp.HelpArg)]
	protected static void Statistics(ICharacter actor, string input)
    {
        StringBuilder sb = new();
        sb.AppendLine($"The following statistics are available regarding {actor.Gameworld.Name.Proper()}:");
        sb.AppendLine();
        Version version = Assembly.GetCallingAssembly().GetName().Version;
        string versionString =
            $"v{version.Major}.{version.Minor}.{version.Build}.{version.Revision.ToString("0000", actor)}"
                .ColourValue();
        sb.AppendLine(
            $"{actor.Gameworld.Name.Proper().Colour(Telnet.Cyan)} is running on {versionString} of the FutureMUD engine.");
        sb.AppendLine(
            string.Format(actor,
                "The record number of players online at one time was {0}, which was achieved on {1}.",
                actor.Gameworld.GameStatistics.RecordOnlinePlayers.ToString("N0", actor).Colour(Telnet.Green),
                actor.Gameworld.GameStatistics.RecordOnlinePlayersDateTime.GetLocalDateString(actor)
                     .Colour(Telnet.Green)
            ));
        sb.AppendLine(
            string.Format(actor, "The MUD was last booted on {0}, and took {1}, with a current uptime of {2}.",
                actor.Gameworld.GameStatistics.LastBootTime.GetLocalDateString(actor).Colour(Telnet.Green),
                actor.Gameworld.GameStatistics.LastStartupSpan.Describe().Colour(Telnet.Green),
                (DateTime.UtcNow - actor.Gameworld.GameStatistics.LastBootTime).Describe().Colour(Telnet.Green)
            ));
        using (new FMDB())
        {
            Models.WeeklyStatistic weeklyStats = actor.Gameworld.GameStatistics.GetOrCreateWeeklyStatistic();
            DateTime sinceTime = DateTime.UtcNow.AddDays(-60);
            sb.AppendLine(string.Format(actor,
                "There are {0} registered accounts, of which {1} have logged on in the last 60 days.",
                FMDB.Context.Accounts.Count().ToString("N0", actor).Colour(Telnet.Green),
                FMDB.Context.Accounts.Count(x => x.LastLoginTime != null && x.LastLoginTime >= sinceTime)
                    .ToString("N0", actor)
                    .Colour(Telnet.Green)
            ));

            sb.AppendLine(
                $"This week there has been {weeklyStats.NewAccounts.ToString("N0", actor).ColourValue()} new {"account".Pluralise(weeklyStats.NewAccounts != 1)} and {weeklyStats.ActiveAccounts.ToString("N0", actor).ColourValue()} unique {"login".Pluralise(weeklyStats.ActiveAccounts != 1)}.");

            DateTime now = DateTime.UtcNow;
            long totalTime =
                FMDB.Context.Characters.Where(x => x.Account != null).Sum(x => (long)x.TotalMinutesPlayed) +
                (long)actor.Gameworld.Characters.Sum(x => (now - x.LoginDateTime).TotalMinutes);
            sb.AppendLine(
                $"Players have spent a total of {TimeSpan.FromMinutes(totalTime).Describe().Colour(Telnet.Green)} playing {actor.Gameworld.Name.Proper()}.");
        }

        sb.AppendLine(string.Format(actor,
            "There are a total of {0} rooms, {1} items and {2} NPCs built.",
            actor.Gameworld.Rooms.Count().ToString("N0", actor).Colour(Telnet.Green),
            actor.Gameworld.ItemProtos.Select(x => x.Id).Distinct().Count().ToString("N0", actor).Colour(Telnet.Green),
            actor.Gameworld.NpcTemplates.Select(x => x.Id).Distinct().Count().ToString("N0", actor)
                 .Colour(Telnet.Green)));
        sb.AppendLineFormat("There are {0} items and {1} NPCs in the game world.",
            actor.Gameworld.Items.Count().ToString("N0", actor).Colour(Telnet.Green),
            actor.Gameworld.NPCs.Count().ToString("N0", actor).Colour(Telnet.Green)
        );
        sb.AppendLine(
            $"There are {actor.Gameworld.Crafts.Select(x => x.Id).Distinct().Count().ToString("N0", actor).Colour(Telnet.Green)} distinct crafts.");

        actor.OutputHandler.Send(sb.ToString());
        actor.AddEffect(new CommandDelay(actor, "Statistics"), TimeSpan.FromSeconds(10));
    }

	[PlayerCommand("Who", "who")]
	[HelpInfo("who", @"The #3who#0 command shows the current online population. Depending on the game's configuration, it can also identify active staff, meeting places, guests and groups to which your character belongs.

	The syntax is:

	#3who#0", AutoHelp.HelpArg)]
	protected static void Who(ICharacter actor, string input)
    {
        List<ICharacter> whocharacters =
            actor.Gameworld.Characters
                 .Where(x => !x.IsAdministrator() && !x.IsGuest)
                 .Concat(
                     actor.Gameworld.NPCs.Where(x => x.EffectsOfType<ICountForWho>().Any())
                 )
                 .ToList();
        int count = whocharacters.Count;
        int guestCount = actor.Gameworld.Characters.Count(x => x.IsGuest);

        string sphere = actor.Gameworld.FutureProgs.Get(actor.Gameworld.GetStaticLong("CharacterSphereProgId"))?.ExecuteString(actor) ?? string.Empty;
        StringBuilder extraText = new();
        foreach (IClanMembership clan in actor.ClanMemberships.Where(x => x.Clan.ShowClanMembersInWho))
        {
            if (!string.IsNullOrEmpty(sphere) && !clan.Clan.Sphere.EqualTo(sphere))
            {
                continue;
            }

            List<ICharacter> clanMembers = whocharacters.Where(x => x.ClanMemberships.Any(y => y.Clan == clan.Clan)).ToList();
            extraText.AppendFormat(actor, "\nThere are {0} {1} of {2} online.",
                clanMembers.Count.ToStringN0Colour(actor),
                clanMembers.Count == 1 ? "member" : "members",
                clan.Clan.FullName.Colour(Telnet.Green));
        }

        List<LandmarkEffect> meetingPlaces = actor.Gameworld.Rooms
                                 .SelectNotNull(x => x.EffectsOfType<LandmarkEffect>().FirstOrDefault())
                                 .Where(x =>
                                     x.IsMeetingPlace &&
                                     x.ApplicabilityProg?.ExecuteBool(false, x.Owner, actor) != false &&
                                     (string.IsNullOrEmpty(sphere) || x.Sphere.EqualTo(sphere))
                                  )
                                 .ToList()
                                 ;
        foreach (LandmarkEffect place in meetingPlaces)
        {
            IRoom cellPlace = (IRoom)place.Owner;
            int locationCount = whocharacters.Count(x => x.Location == cellPlace);
            if (locationCount == 0)
            {
                continue;
            }

            if (locationCount == 1)
            {
                extraText.AppendLine();
                extraText.Append(string.Format(actor, actor.Gameworld.GetStaticString("WhoTextMeetingPlaceOnePerson"), 1, cellPlace.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee)));
                continue;
            }

            extraText.AppendLine();
            extraText.Append(string.Format(actor, actor.Gameworld.GetStaticString("WhoTextMeetingPlaceMultiplePersons"), locationCount, cellPlace.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee)));
        }

        List<ICharacter> availableAdmins = actor.Gameworld.Characters.Where(x => x.AffectedBy<IAdminAvailableEffect>()).ToList();
        if (availableAdmins.Any())
        {
            extraText.Append(
                $"\n\nThe following members of staff are available:\n{availableAdmins.Select(x => "\t" + x.Account.Name.TitleCase().ColourName()).ListToString(separator: "\n", twoItemJoiner: "\n", conjunction: "")}");
        }

        actor.OutputHandler.Send(string.Format(actor,
            actor.Gameworld.GetStaticString(count == 0
                ? "WhoTextNoneOnline"
                : count == 1
                    ? "WhoTextOneOnline"
                    : "WhoText"),
            count.ToStringN0Colour(actor),
            actor.Gameworld.GameStatistics.RecordOnlinePlayers.ToStringN0Colour(actor),
            actor.Gameworld.GameStatistics.RecordOnlinePlayersDateTime.GetLocalDateString(actor).ColourValue(),
            extraText.Length > 0
                ? extraText.ToString()
                : "",
            guestCount > 0
                ? $"\nThere are {guestCount.ToStringN0Colour(actor)} guest{(guestCount == 1 ? "" : "s")} in the guest lounge."
                : ""
        ).SubstituteANSIColour().Wrap(actor.InnerLineFormatLength));
    }

    [PlayerCommand("Petition", "petition")]
    [HelpInfo("petition", @"Use #3petition#0 to ask staff for help. Keep your message under 350 characters.

	#3petition all <message>#0 - send a message to all staff
	#3petition guides <message>#0 - contact online guides and staff, if you're a new player, guide or staff member
	#3petition <account> <message>#0 - contact an available staff member using the account name shown by #3who#0

Only #3petition all#0 can notify staff on Discord. If no staff are online, it also leaves a message on the game's petitions board if one is configured.", AutoHelp.HelpArgOrNoArg)]
    protected static void Petition(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        string targetText = ss.PopSpeech();

        string petitionText = ss.SafeRemainingArgument.ProperSentences().Fullstop();
        if (petitionText.Length > 350)
        {
            actor.Send("You cannot petition that much text at once. Please keep it under 350 characters.");
            return;
        }

        if (targetText.Equals("all", StringComparison.InvariantCultureIgnoreCase))
        {
            List<ICharacter> staff = actor.Gameworld.Actors.Where(x => x.IsAdministrator() || x.AffectedBy<Switched>()).ToList();
            staff.Handle(
                $"{$"[Petition: {actor.PersonalName.GetName(NameStyle.FullName)} ({actor.Account.Name.TitleCase()})]".Colour(Telnet.Cyan)} {ss.SafeRemainingArgument.ProperSentences().Fullstop()}");
            actor.OutputHandler.Send(("You petition to all staff: " + petitionText).Wrap(actor.InnerLineFormatLength));
            if (!staff.Any())
            {
                actor.Gameworld.Boards.Get(actor.Gameworld.GetStaticLong("PetitionsBoardId"))?.MakeNewPost(
                    actor.Account,
                    $"Missed petition from {actor.Id} ({actor.PersonalName.GetName(NameStyle.FullWithNickname)})",
                    $"Petition text was:\n\n{petitionText.Wrap(80)}"
                );
            }

            actor.Gameworld.DiscordConnection.NotifyPetition(actor.Account.Name,
                $"{actor.Location.HowSeen(actor, false, Form.Shape.DescriptionType.Short, false, PerceiveIgnoreFlags.IgnoreCanSee)} (#{actor.Location.Id})",
                petitionText);
        }
        else if (targetText.Equals("guides", StringComparison.InvariantCultureIgnoreCase))
        {
            if (actor.PermissionLevel < PermissionLevel.Guide && !actor.AffectedBy<INewPlayerEffect>())
            {
                actor.OutputHandler.Send(
                    "You are not a new player, and so cannot petition guides. Consider petitioning the staff instead.");
                return;
            }

            actor.Gameworld.Actors.Where(x => x.PermissionLevel >= PermissionLevel.Guide || x.AffectedBy<Switched>()).Handle(
                $"{$"[Guide Petition: {actor.Account.Name.TitleCase()}]".Colour(Telnet.Cyan)} {ss.SafeRemainingArgument.ProperSentences().Fullstop()}");
            actor.OutputHandler.Send("You petition to all guides and staff: " + petitionText);
        }
        else
        {
            ICharacter target =
                actor.Gameworld.Characters.Where(x => x.AffectedBy<IAdminAvailableEffect>())
                     .FirstOrDefault(
                         x => x.Account.Name.Equals(targetText, StringComparison.InvariantCultureIgnoreCase));
            if (target == null)
            {
                actor.OutputHandler.Send(
                    "No member of staff by that name is available to take petitions. Consider using " +
                    "petition all".Colour(Telnet.Yellow) + ".");
                return;
            }

            target.Send("{0} {1}",
                $"[Direct Petition: {actor.PersonalName.GetName(NameStyle.FullName)}]".Colour(Telnet.Cyan),
                ss.SafeRemainingArgument.ProperSentences().Fullstop());
            actor.Send("You petition to {0}: {1}", target.Account.Name.TitleCase(), petitionText.Fullstop());
        }
    }

	[PlayerCommand("Stop", "stop")]
	[RequiredCharacterState(CharacterState.Conscious)]
	[HelpInfo("stop", @"The #3stop#0 command cancels an action that your character is currently performing, where that action allows cancellation. Use #3stop playing#0 specifically to stop playing an instrument. Use #3stop travel#0 to end an agreed walk with a guide or companion.

	The syntax is:

	#3stop#0
	#3stop playing#0
	#3stop travel#0", AutoHelp.HelpArg)]
	protected static void Stop(ICharacter actor, string input)
    {
        var ss = new StringStack(input.RemoveFirstWord());
        if (ss.SafeRemainingArgument.EqualTo("travel"))
        {
            if (!MudSharp.NPC.AI.NpcAgentRuntime.StopTravel(actor))
                actor.OutputHandler.Send("You have no shared walk to end.");
            return;
        }
        if (ss.SafeRemainingArgument.EqualTo("playing"))
        {
            var effect = actor.EffectsOfType<PlayingInstrument>().FirstOrDefault();
            if (effect is null)
            {
                actor.OutputHandler.Send("You are not currently playing an instrument.");
                return;
            }

            effect.Instrument.StopPlaying(actor);
            return;
        }

        actor.Stop(false);
    }

	[PlayerCommand("Manifest", "manifest")]
	[RequiredCharacterState(CharacterState.Conscious)]
	[HelpInfo("manifest", @"The #3manifest#0 command makes your character physically present when an applicable planar state, effect or merit permits it. It has no effect for characters without a suitable manifestation state.

	The syntax is:

	#3manifest#0", AutoHelp.HelpArg)]
	protected static void Manifest(ICharacter actor, string input)
    {
        ChangePlanarManifestation(actor, true);
    }

	[PlayerCommand("Dissipate", "dissipate")]
	[RequiredCharacterState(CharacterState.Conscious)]
	[HelpInfo("dissipate", @"The #3dissipate#0 command makes your character non-corporeal when an applicable planar state, effect or merit permits it. It is the counterpart to #3manifest#0.

	The syntax is:

	#3dissipate#0", AutoHelp.HelpArg)]
	protected static void Dissipate(ICharacter actor, string input)
    {
        ChangePlanarManifestation(actor, false);
    }

    private static void ChangePlanarManifestation(ICharacter actor, bool manifest)
    {
        if (manifest && !actor.SuspendsPhysicalContact())
        {
            actor.OutputHandler.Send("You are already manifested.");
            return;
        }

        var planarEffects = actor.CombinedEffectsOfType<PlanarStateEffect>().ToList();
        var activeManifestation = planarEffects
            .OrderByDescending(x => x.PlanarPriority)
            .FirstOrDefault(x =>
                x.PlanarPresenceDefinition.TransitionProfile.EqualTo("manifested") &&
                x.PlanarPresenceDefinition.PlayerCanDissipate);
        if (!manifest && activeManifestation is not null)
        {
            actor.RemoveEffect(activeManifestation, true);
            actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ grow|grows translucent and less anchored to the physical world.", actor)));
            return;
        }

        if (!manifest && actor.SuspendsPhysicalContact())
        {
            actor.OutputHandler.Send("You are already dissipated.");
            return;
        }

        var effect = planarEffects
            .OrderByDescending(x => x.PlanarPriority)
            .FirstOrDefault(x => manifest
                ? x.PlanarPresenceDefinition.PlayerCanManifest
                : x.PlanarPresenceDefinition.PlayerCanDissipate);
        var merit = actor.Merits
                         .OfType<IPlanarOverlayMerit>()
                         .Where(x => x.Applies(actor))
                         .OrderByDescending(x => x.PlanarPriority)
                         .FirstOrDefault(x => manifest
                             ? x.PlanarPresenceDefinition.PlayerCanManifest
                             : x.PlanarPresenceDefinition.PlayerCanDissipate);
        var definition = effect?.PlanarPresenceDefinition ?? merit?.PlanarPresenceDefinition;
        if (definition is null)
        {
            actor.OutputHandler.Send(manifest
                ? "You do not have any planar state that lets you manifest."
                : "You do not have any planar state that lets you dissipate.");
            return;
        }

        if (manifest)
        {
            var plane = actor.Gameworld.DefaultPlane;
            actor.AddEffect(new PlanarStateEffect(actor, PlanarPresenceDefinition.Manifested(plane), 10000, true));
            actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ become|becomes more solid and present.", actor)));
            return;
        }

        var targetPlane = actor.Gameworld.Planes.Get(definition.PresencePlaneIds.FirstOrDefault()) ??
                          actor.Gameworld.DefaultPlane;
        actor.AddEffect(new PlanarStateEffect(actor, PlanarPresenceDefinition.NonCorporeal(targetPlane), 10000, true));
        actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ grow|grows translucent and less anchored to the physical world.", actor)));
    }

    [PlayerCommand("Landmarks", "landmarks")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [HelpInfo("landmarks", @"The #3landmarks#0 command is used to view landmarks, which are locations that are commonly known to people in the game world.

You can use the #3landmarks#0 syntax to see all landmarks that you know, and #3landmarks <which>#0 to see detailed information about a landmark, including directions to get there from where you are.", AutoHelp.HelpArg)]
    protected static void Landmarks(ICharacter actor, string input)
    {
        string sphere = actor.Gameworld.FutureProgs.Get(actor.Gameworld.GetStaticLong("CharacterSphereProgId"))?.ExecuteString(actor) ?? string.Empty;
        List<LandmarkEffect> landmarks = actor.Gameworld.Rooms
                                 .SelectNotNull(x => x.EffectsOfType<LandmarkEffect>().FirstOrDefault())
                                 .Where(x =>
                                     x.ApplicabilityProg?.ExecuteBool(false, x.Owner, actor) != false &&
                                     (string.IsNullOrEmpty(sphere) || x.Sphere.EqualTo(sphere))
                                 )
                                 .ToList()
            ;

        StringBuilder sb = new();

        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            sb.AppendLine("You know about the following landmarks:");
            sb.AppendLine();
            sb.AppendLine(StringUtilities.GetTextTable(
                from item in landmarks
                let room = (IRoom)item.Owner
                let distance = actor.Location == room ? -1 : actor.DistanceBetween(room, 50)
                select new List<string>
                {
                    room.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee),
                    room.CurrentOverlay.Terrain.Name,
                    item.IsMeetingPlace.ToColouredString(),
                    room.SafeQuit.ToColouredString()
                },
                new List<string>
                {
                    "Landmark",
                    "Terrain",
                    "Meeting Place",
                    "Safe Quit"
                },
                actor,
                Telnet.Yellow
            ));
            actor.OutputHandler.Send(sb.ToString());
            actor.AddEffect(new CommandDelay(actor, ["Landmarks", "Navigate"]), TimeSpan.FromSeconds(5));
            return;
        }

        List<IRoom> rooms = landmarks.Select(x => (IRoom)x.Owner).ToList();
        string targetText = ss.SafeRemainingArgument;
        IRoom target = rooms.FirstOrDefault(x => x.Name.EqualTo(targetText)) ??
                     rooms.FirstOrDefault(x => x.Name.StartsWith(targetText, StringComparison.InvariantCultureIgnoreCase)) ??
                     rooms.FirstOrDefault(x => x.Name.Contains(targetText, StringComparison.InvariantCultureIgnoreCase));
        if (target is null)
        {
            actor.OutputHandler.Send($"You're not aware of any landmark with the keyword {ss.SafeRemainingArgument.ColourCommand()}.");
            return;
        }

        LandmarkEffect landmark = landmarks.First(x => x.Owner == target);
        sb.AppendLine("Known Landmark".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine();
        sb.AppendLine($"Location: {target.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee)}");
        sb.AppendLine();
        sb.AppendLine($"Description:");
        sb.AppendLine();
        sb.AppendLine(target.ProcessedFullDescription(actor, PerceiveIgnoreFlags.IgnoreCanSee, target.CurrentOverlay).Wrap(actor.InnerLineFormatLength, "\t"));
        sb.AppendLine();
        sb.AppendLine($"Terrain: {target.CurrentOverlay.Terrain.Name.ColourValue()}");
        sb.AppendLine($"Meeting Place: {landmark.IsMeetingPlace.ToColouredString()}");
        sb.AppendLine($"Safe Quit: {target.SafeQuit.ToColouredString()}");
        sb.AppendLine();

        List<IRoomExit> path = actor.ExitsBetween(target, 100).ToList();
        string pathDescription = "";
        if (path.Count == 0)
        {
            if (target == actor.Location)
            {
                pathDescription = "";
            }
            else
            {
                pathDescription = "no viable path".ColourError();
            }
        }
        else
        {
            if (path.Count > actor.Gameworld.GetStaticInt("MaximumLandmarkDirectionsDistance"))
            {
                pathDescription = $"very far away to {path.DescribeDirection()}";
            }
            else
            {
                pathDescription = path
                                  .Select(x =>
                                    {
                                        if (x.OutboundDirection != CardinalDirection.Unknown)
                                        {
                                            return x.OutboundDirection.DescribeBrief();
                                        }

                                        return x is NonCardinalRoomExit nc ? $"'{nc.Verb} {nc.PrimaryKeyword}'".ToLowerInvariant() : "??";
                                    })
                                      .ListToString(separator: " ", conjunction: "");
            }
        }

        sb.AppendLine($"Path: {pathDescription.ColourCommand()}".Wrap(actor.InnerLineFormatLength));
        int index = 1;
        foreach (var text in landmark.LandmarkDescriptionTexts.Where(x => actor.Gameworld.FutureProgs.Get(x.ProgId)?.ExecuteBool(actor) == true))
        {
            sb.AppendLine();
            sb.AppendLine($"About #{index++.ToStringN0(actor)}".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
            sb.AppendLine();
            sb.AppendLine(text.Text.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength));
        }
        actor.OutputHandler.Send(sb.ToString());
        actor.AddEffect(new CommandDelay(actor, ["Landmarks", "Navigate"]), TimeSpan.FromSeconds(5));

    }

    [PlayerCommand("TagSearch", "tagsearch")]
    [HelpInfo("tagsearch", @"The #3tagsearch#0 command allows you to search for items that have the tag you specify. This might be a tag for an item you need to complete a craft or a project for example.

The syntax is #3tagsearch <tag>#0.", AutoHelp.HelpArgOrNoArg)]
    protected static void TagSearch(ICharacter actor, string input)
    {
        string cmd = input.RemoveFirstWord();
        ITag tag = actor.Gameworld.Tags.GetByIdOrName(cmd);
        if (tag is null || tag.ShouldSeeProg?.ExecuteBool(actor) == false)
        {
            actor.OutputHandler.Send("You don't know of any tag like that.");
            return;
        }

        List<IGameItemProto> items = actor.Gameworld.ItemProtos.Where(x =>
            x.Status == Framework.Revision.RevisionStatus.Current &&
            x.Tags.Any(y => y.IsA(tag)) &&
            !x.IsHiddenFromPlayers
        ).ToList();
        if (items.Count == 0)
        {
            actor.OutputHandler.Send($"The tag {tag.FullName.ColourName()} does not have any items that you know of.");
            return;
        }

        StringBuilder sb = new();
        sb.AppendLine($"The tag {tag.FullName.ColourName()} has the following items that you know of:");
        sb.AppendLine(StringUtilities.GetTextTable(
            from item in items
            select new List<string>
            {
                item.Name,
                item.ShortDescription.Colour(item.CustomColour ?? Telnet.Green)
            },
            new List<string>
            {
                "Name",
                "Description"
            },
            actor,
            Telnet.Green
        ));
        actor.OutputHandler.Send(sb.ToString());
    }

    [PlayerCommand("Teach", "teach")]
    [CommandPermission(PermissionLevel.NPC)]
    [RequiredCharacterState(CharacterState.Conscious)]
    [NoHideCommand]
    [NoCombatCommand]
    [NoMovementCommand]
    [HelpInfo("teach",
        "This command allows you to teach a skill or a knowledge to a student. If you want to specify a knowledge that has the same name as a skill you know, you can begin the knowledge's name with a * to specify that you want the knowledge.\nWhen you teach someone, they gain a little bit of learning fatigue which gets longer and longer the more it is added to. In this way, spamming the skill is actually worse over the long term.\nSome skills and knowledges may take several successful lessons to branch, and some are easier to teach or learn than others. The teacher also gets an opportunity to improve their own skills through the experience.\nSyntax: teach <target> <skill/knowledge>.\nWarning: This command must be supported by adequate roleplay to justify the lesson.",
        AutoHelp.HelpArgOrNoArg)]
    protected static void Teach(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        ICharacter target = actor.TargetActor(ss.PopSpeech());
        if (target == null)
        {
            actor.Send("You do not see that person to teach.");
            return;
        }

        if (target == actor)
        {
            actor.Send("You cannot teach things to yourself.");
            return;
        }

        string skilltext = ss.SafeRemainingArgument;
        if (string.IsNullOrWhiteSpace(skilltext))
        {
            actor.Send("What do you want to teach to {0}?", target.HowSeen(actor));
            return;
        }

        ITrait skillValue =
            actor.TraitsOfType(TraitType.Skill)
                 .FirstOrDefault(
                     x => x.Definition.Name.StartsWith(skilltext, StringComparison.InvariantCultureIgnoreCase));
        ISkillDefinition skill = null;
        if (skillValue == null || skilltext[0] == '*')
        {
            if (skilltext[0] == '*')
            {
                skilltext = skilltext[1..].TrimStart();
                if (skilltext.Length < 1)
                {
                    actor.Send("Which knowledge do you want to teach?");
                    return;
                }
            }

            ICharacterKnowledge knowledge =
                actor.CharacterKnowledges.Where(x => actor.Knowledges.Contains(x.Knowledge)).FirstOrDefault(
                    x => x.Knowledge.Name.StartsWith(skilltext, StringComparison.InvariantCultureIgnoreCase));
            if (knowledge == null)
            {
                actor.Send("That is not a valid skill or knowledge that you know.");
                return;
            }

            if (!knowledge.Knowledge.Learnable.HasFlag(LearnableType.LearnableFromTeacher))
            {
                actor.Send("The knowledge of {0} is not something that can be taught.",
                    knowledge.Knowledge.Name.Colour(Telnet.Cyan));
                return;
            }

            target.AddEffect(new Accept(target, new KnowledgeLessonProposal(actor, target, knowledge.Knowledge)),
                TimeSpan.FromSeconds(90));
            actor.OutputHandler.Handle(new EmoteOutput(new Emote(
                $"@ offer|offers to teach {knowledge.Knowledge.Name.Colour(Telnet.Cyan)} to $1.", actor, actor,
                target), flags: OutputFlags.SuppressObscured));
            return;
        }

        skill = skillValue.Definition as ISkillDefinition;
        if (!skill.CanTeach(actor))
        {
            actor.Send("The {0} skill is not something that you can teach.", skill.Name.Colour(Telnet.Cyan));
            return;
        }

        target.AddEffect(new Accept(target, new SkillLessonProposal(actor, target, skill)), TimeSpan.FromSeconds(90));
        actor.OutputHandler.Handle(new EmoteOutput(new Emote(
                $"@ offer|offers to teach {skill.Name.Colour(Telnet.Cyan)} to $1.", actor, actor, target),
            flags: OutputFlags.SuppressObscured));
    }

	[PlayerCommand("Learn", "learn")]
	[CommandPermission(PermissionLevel.Player)]
	[HelpInfo("learn", @"The #3learn#0 command reports your current learning state: learning fatigue, skill and knowledge progress, cooldowns, branch modifiers, and any accents for which you are not gaining familiarity. Administrators may supply a visible character to inspect. It is an information command; lessons are initiated by other gameplay actions such as teaching.

	The syntax is:

	#3learn#0
	#3learn <visible character>#0 - administrators only", AutoHelp.HelpArg)]
	protected static void Learn(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        ICharacter subject = actor;
        if (!ss.IsFinished)
        {
            if (!actor.IsAdministrator())
            {
                actor.OutputHandler.Send("You can only inspect another character's learning state if you are an administrator.");
                return;
            }

            subject = actor.TargetActor(ss.SafeRemainingArgument);
            if (subject == null)
            {
                actor.OutputHandler.Send("You do not see anyone like that to inspect.");
                return;
            }
        }

        LearningFatigueEffect fatigue = subject.EffectsOfType<LearningFatigueEffect>().FirstOrDefault();
        IncreasedBranchChance branch = subject.EffectsOfType<IncreasedBranchChance>().FirstOrDefault();
        NoAccentGain accent = subject.EffectsOfType<NoAccentGain>().FirstOrDefault();
        List<INoTraitGainEffect> traits = subject.EffectsOfType<INoTraitGainEffect>().ToList();

        StringBuilder sb = new();
        string subjectName = subject == actor
            ? "You"
            : subject.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreSelf);
        if (subject != actor) sb.AppendLine($"Learning state for {subjectName}:");
        if (fatigue == null)
        {
            sb.AppendLine(
                $"{subjectName} {(subject == actor ? "are" : "is")} not suffering from any learning fatigue at the moment.".Colour(Telnet.BoldGreen));
        }
        else
        {
            var blockRemaining = fatigue.BlockUntil - RuntimeClock.UtcNow;
            var fatigueLevel = fatigue.FatigueDegrees.ToString("N0", actor);
            if (blockRemaining > TimeSpan.Zero)
            {
                sb.AppendLine(
                    $"{subjectName} {(subject == actor ? "are" : "is")} too fatigued to benefit from lessons for {blockRemaining.Describe(actor)} (fatigue level {fatigueLevel})."
                        .Colour(Telnet.BoldRed));
            }
            else
            {
                var difficultySteps = fatigue.FatigueDegrees == 1 ? "step" : "steps";
                sb.AppendLine(
                    $"{subjectName} {(subject == actor ? "are" : "is")} suffering from learning fatigue. Learning checks are {fatigueLevel} {difficultySteps} harder."
                        .Colour(Telnet.BoldYellow));
            }
        }

        if (traits.Any())
        {
            sb.AppendLine(
                $"{subjectName} {(subject == actor ? "have" : "has")} cooldowns for skill-ups on {traits.Select(x => x.Trait.Name.Colour(Telnet.Green)).ListToString()}.");
        }
        else
        {
            sb.AppendLine($"None of {(subject == actor ? "your" : $"{subjectName}'s")} skills are on cooldown for skill-ups.");
        }

        if (branch == null)
        {
            sb.AppendLine($"{subjectName} {(subject == actor ? "do" : "does")} not have any accumulated skill branch modifiers.");
            sb.AppendLine($"{subjectName} {(subject == actor ? "are" : "is")} not in the progress of learning any new knowledges.");
        }
        else
        {
            List<(ISkillDefinition Skill, int Attempts)> skills = branch.GetSkills().ToList();
            if (skills.Any())
            {
                sb.AppendLine($"{subjectName} {(subject == actor ? "have" : "has")} accumulated the following modifiers to BASE branch chances:");
                TraitExpression expr = IncreasedBranchChance.IncreasedCapExpression;
                foreach ((ISkillDefinition Skill, int Attempts) skill in skills)
                {
                    ILanguage language = subject.Gameworld.Languages.FirstOrDefault(x => x.LinkedTrait == skill.Skill);
                    string skillName = language == null
                        ? skill.Skill.Name
                        : language.UnknownLanguageSpokenDescription;
                    sb.AppendLine(
                        $"\t{expr.EvaluateWith(subject, values: [("base", 1.0), ("attempts", skill.Attempts)]).ToString("N2", actor)}x with {skillName.Colour(Telnet.Green)}");
                }
            }
            else
            {
                sb.AppendLine($"{subjectName} {(subject == actor ? "do" : "does")} not have any accumulated skill branch modifiers.");
            }

            List<(IKnowledge Knowledge, double Lessons)> knowledges = branch.GetKnowledges().ToList();
            if (knowledges.Any())
            {
                foreach ((IKnowledge Knowledge, double Lessons) knowledge in knowledges)
                {
                    if (subject != actor)
                    {
                        sb.AppendLine($"\t{knowledge.Knowledge.Name.ColourName()} lesson credit {knowledge.Lessons.ToString("0.##", actor)}/{knowledge.Knowledge.LearnerSessionsRequired.ToString("N0", actor)}.");
                        continue;
                    }

                    double ratio = knowledge.Lessons / knowledge.Knowledge.LearnerSessionsRequired;
                    if (ratio >= 0.75)
                    {
                        sb.AppendLine(
                            $"{subjectName} {(subject == actor ? "feel" : "feels")} on the cusp of understanding the {knowledge.Knowledge.Name.Colour(Telnet.Green)} knowledge.");
                    }
                    else if (ratio >= 0.5)
                    {
                        sb.AppendLine(
                            $"{subjectName} {(subject == actor ? "feel" : "feels")} most of the way to understanding the {knowledge.Knowledge.Name.Colour(Telnet.Green)} knowledge.");
                    }
                    else if (ratio >= 0.1)
                    {
                        sb.AppendLine(
                            $"{subjectName} {(subject == actor ? "feel" : "feels")} making headway to understanding the {knowledge.Knowledge.Name.Colour(Telnet.Green)} knowledge.");
                    }
                    else
                    {
                        sb.AppendLine(
                            $"{subjectName} {(subject == actor ? "feel" : "feels")} there is still a long way to understanding the {knowledge.Knowledge.Name.Colour(Telnet.Green)} knowledge.");
                    }
                }
            }
            else
            {
                sb.AppendLine($"{subjectName} {(subject == actor ? "are" : "is")} not in the progress of learning any new knowledges.");
            }
        }

        List<IAccent> realAccents = accent?.Accents.Where(x => subject.Languages.Contains(x.Language)).ToList() ??
                          new List<IAccent>();
        if (realAccents.Any())
        {
            sb.AppendLine($"{subjectName} {(subject == actor ? "are" : "is")} not gaining any familiarity with the following accents:");

            foreach (IAccent item in realAccents)
            {
                sb.AppendLine(
                    $"\t{item.Name.Colour(Telnet.Green)} in {item.Language.Name.Colour(Telnet.Cyan)}.");
            }
        }
        else
        {
            sb.AppendLine($"{subjectName} {(subject == actor ? "are" : "is")} gaining familiarity with all accents heard at the present time.");
        }

        actor.OutputHandler.Send(sb.ToString());
    }

	[PlayerCommand("Quit", "quit")]
	[RequiredCharacterState(CharacterState.Quittable)]
	[DelayBlock("general", "You must first stop {0} before you can quit.")]
	[NoCombatCommand]
	[NoMovementCommand]
	[HelpInfo("quit", @"The #3quit#0 command safely ends your current character session. You must type the full command word, be out of combat and movement, and normally be in a safe location. Effects or game rules may prevent quitting temporarily.

	The syntax is:

	#3quit#0", AutoHelp.HelpArg)]
	protected static void Quit(ICharacter actor, string input)
    {
        if (actor is NPC.NPC)
        {
            actor.OutputHandler.Send("NPCs cannot quit.");
            return;
        }

        if (!new StringStack(input).PopSpeech().Equals("quit", StringComparison.InvariantCultureIgnoreCase))
        {
            actor.Send("You must type out the entire word {0} to quit.", "quit".Colour(Telnet.Yellow));
            return;
        }


        var currentActorNoQuit = actor.CombinedEffectsOfType<INoQuitEffect>().FirstOrDefault(x => x.Applies());
        if (currentActorNoQuit is not null)
        {
            actor.OutputHandler?.Send(currentActorNoQuit.NoQuitReason);
            return;
        }

        var logoutActor = CharacterInstanceFocusService.GetLogoutIdentityActor(actor);
        if (!actor.IsAdministrator() && !logoutActor.Location.SafeQuit)
        {
            actor.OutputHandler?.Send(actor.Gameworld.GetStaticString("CantQuitNoSafeQuitEcho"));
            return;
        }

        if (!ReferenceEquals(actor, logoutActor) && logoutActor.CombinedEffectsOfType<INoQuitEffect>().Any(x => x.Applies()))
        {
            actor.OutputHandler?.Send(logoutActor.CombinedEffectsOfType<INoQuitEffect>().First(x => x.Applies())
                                           .NoQuitReason);
            return;
        }

        CharacterInstanceFocusService.QuitThroughPrimary(actor);
    }

    [PlayerCommand("Forage", "forage")]
    [DelayBlock("general", "You must first stop {0} before you can forage.")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [NoHideCommand]
    [NoCombatCommand]
    [NoMovementCommand]
    [HelpInfo("forage",
        @"The forage command is used to look for useful items or commodities in your location. You must always forage against a 'yield type', for example you might be foraging for 'food', or for 'wood'. As you forage items from these categories there is less of it to find in the current location, and it may or may not regenerate over time.

The syntax to use with this command is as follows:

	forage <yield> [into <container>]
	forage <yield> for <specific result> [into <container>]

You can also type 'forage' on its own to see what kinds of yields you can search for in the area.", AutoHelp.HelpArg)]
    protected static void Forage(ICharacter actor, string input)
    {
        IForagableProfile profile = actor.Location.ForagableProfile;
        if (profile == null)
        {
            actor.Send("This location has absolutely nothing that may be foraged.");
            return;
        }

        List<string> forageTypes =
            profile.Foragables.Where(ForageResults.HasOutput)
                    .SelectMany(x => x.ForagableTypes)
                    .Select(x => x.ToLowerInvariant())
                    .Where(x => !string.IsNullOrWhiteSpace(x) && profile.MaximumYieldPoints.ContainsKey(x))
                    .Distinct()
                    .OrderBy(x => x)
                    .ToList();
        StringStack ss = new(input.RemoveFirstWord());
        if (!forageTypes.Any())
        {
            actor.Send("There do not seem to be any useful outputs that can be foraged in this location.");
            return;
        }

        if (ss.IsFinished)
        {
            actor.Send("You must specify whether you want to forage for {0} in this location.",
                forageTypes.Select(x => x.Colour(Telnet.Green)).ListToString());
            return;
        }

        string type = ss.PopSpeech().ToLowerInvariant();
        if (!forageTypes.Contains(type, StringComparer.InvariantCultureIgnoreCase))
        {
            actor.Send("You cannot forage for {0} here. You can forage for {1}.", type.ColourCommand(),
                forageTypes.Select(x => x.Colour(Telnet.Green)).ListToString());
            return;
        }

        IGameItem targetContainer = null;
        IForagable specificForagable = null;
        if (!TryParseForageOptions(actor, ss, profile, type, out specificForagable, out targetContainer))
        {
            return;
        }

        BeginForage(actor, type, specificForagable, targetContainer);
    }

    // Both the player command and a scoped NPC action resolve the same delayed check and create the same items.
    internal static bool BeginForage(ICharacter actor, string type, IForagable specificForagable, IGameItem targetContainer,
        Func<bool> stillAllowed = null, Action<bool> completed = null, Action<SimpleCharacterAction> started = null)
    {
        // Scoped NPC searches may collect locally or leave finds at the original site.
        if (stillAllowed != null && targetContainer != null) return false;
        if (!actor.CanPerformManualAction(out var manualReason))
        {
            actor.Send(manualReason);
            return false;
        }
        if (stillAllowed?.Invoke() == false) return false;
        var origin = stillAllowed == null ? default : RouteSpatialService.Instance.GetEffectiveLocation(actor);
        int time = Dice.Roll(Foragable.BaseForageTimeExpression);
        var search = new SimpleCharacterAction(actor, _ =>
        {
            if (stillAllowed?.Invoke() == false) return;
            var found = ResolveForage();
            if (stillAllowed?.Invoke() != false) completed?.Invoke(found);
        }, "foraging for " + type, new[] { "general", "movement" }, "foraging about the area");
        actor.AddEffect(search, TimeSpan.FromSeconds(time));
        started?.Invoke(search);
        actor.OutputHandler.Handle(new EmoteOutput(new Emote($"@ begin|begins foraging for {type}.", actor)));
        return true;

        bool ResolveForage()
        {
            if (!actor.CanPerformManualAction(out var continuationReason))
            {
                actor.Send(continuationReason);
                return false;
            }

            var currentProfile = actor.Location.ForagableProfile;
            if (currentProfile == null || !currentProfile.MaximumYieldPoints.ContainsKey(type) ||
                specificForagable != null && (!currentProfile.Foragables.Contains(specificForagable) ||
                    !ForageResults.MatchesYield(specificForagable, type)))
            {
                actor.Send("You can no longer forage for that result here.");
                return false;
            }

            ICheck forageCheck = actor.Gameworld.GetCheck(specificForagable == null ? CheckType.ForageCheck : CheckType.ForageSpecificCheck);
            Dictionary<Difficulty, CheckOutcome> forageOutcome =
                forageCheck.CheckAgainstAllDifficulties(actor, Difficulty.Normal, null,
                    customParameters: ("yield", type));
            IForagable foragable = specificForagable;
            if (foragable != null)
            {
                if (!forageOutcome.TryGetValue(foragable.ForageDifficulty, out var specificOutcome) ||
                    !foragable.CanForage(actor, specificOutcome))
                {
                    foragable = null;
                }
            }
            else
            {
                foragable = currentProfile.GetForageResult(actor, forageOutcome, type);
            }

            if (foragable == null)
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote(
                            "@ finish|finishes foraging, but are|is not successful in finding what #0 were|was looking for.",
                            actor, actor)));
                return false;
            }

            var yieldConsumption = foragable.YieldConsumptionPercentage / 100.0;
            if (yieldConsumption > 0.0 && !actor.Location.CanConsumeYield(type, yieldConsumption))
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote(
                            "@ finish|finishes foraging, but are|is not successful in finding what #0 were|was looking for.",
                            actor, actor)));
                if (forageOutcome.TryGetValue(Difficulty.Normal, out var normal) && normal == Outcome.MajorPass)
                {
                    actor.Send(
                        "There isn't enough left here to find that result right now.".Colour
                            (Telnet.Yellow));
                }

                return false;
            }

            List<IGameItem> newItems = new();
            if (foragable.ItemProto != null)
            {
                var evaluatedQuantity =
                    Math.Floor(new TraitExpression(foragable.QuantityDiceExpression, actor.Gameworld).EvaluateWith(
                        actor,
                        values: ("outcome", forageOutcome[foragable.ForageDifficulty])));
                if (!double.IsFinite(evaluatedQuantity) || evaluatedQuantity < 1 || evaluatedQuantity > int.MaxValue)
                {
                    actor.OutputHandler.Handle(
                        new EmoteOutput(
                            new Emote(
                                "@ finish|finishes foraging, but are|is not successful in finding what #0 were|was looking for.",
                                actor, actor)));
                    return false;
                }

                var quantity = (int)evaluatedQuantity;
                if (stillAllowed?.Invoke() == false) return false;
                if (yieldConsumption > 0.0 && !actor.Location.TryConsumeYield(type, yieldConsumption))
                {
                    actor.OutputHandler.Handle(
                        new EmoteOutput(
                            new Emote(
                                "@ finish|finishes foraging, but are|is not successful in finding what #0 were|was looking for.",
                                actor, actor)));
                    return false;
                }
                if (foragable.ItemProto.IsItemType<StackableGameItemComponentProto>())
                {
                    IGameItem newItem = foragable.ItemProto.CreateNew(actor);
                    newItem.SetOwner(actor);
                    newItem.GetItemType<IStackable>().Quantity = quantity;
                    newItems.Add(newItem);
                    actor.Gameworld.Add(newItem);
                }
                else
                {
                    for (int i = 0; i < quantity; i++)
                    {
                        if (stillAllowed?.Invoke() == false) break;
                        IGameItem newItem = foragable.ItemProto.CreateNew(actor);
                        newItem.SetOwner(actor);
                        newItems.Add(newItem);
                        actor.Gameworld.Add(newItem);
                    }
                }
            }
            else if (foragable.CommodityMaterial != null)
            {
                var weight = new TraitExpression(foragable.CommodityWeightExpression, actor.Gameworld).EvaluateWith(
                    actor,
                    values: ("outcome", forageOutcome[foragable.ForageDifficulty]));
                if (!double.IsFinite(weight) || weight <= 0.0)
                {
                    actor.OutputHandler.Handle(
                        new EmoteOutput(
                            new Emote(
                                "@ finish|finishes foraging, but are|is not successful in finding what #0 were|was looking for.",
                                actor, actor)));
                    return false;
                }

                if (stillAllowed?.Invoke() == false) return false;
                if (yieldConsumption > 0.0 && !actor.Location.TryConsumeYield(type, yieldConsumption))
                {
                    actor.OutputHandler.Handle(
                        new EmoteOutput(
                            new Emote(
                                "@ finish|finishes foraging, but are|is not successful in finding what #0 were|was looking for.",
                                actor, actor)));
                    return false;
                }
                if (CommodityGameItemComponentProto.ItemPrototype == null)
                {
                    CommodityGameItemComponentProto.InitialiseItemType(actor.Gameworld);
                }

                IGameItem newItem = CommodityGameItemComponentProto.CreateNewCommodity(foragable.CommodityMaterial,
                    weight, foragable.CommodityTag);
                newItem.SetOwner(actor);
                newItems.Add(newItem);
                actor.Gameworld.Add(newItem);
            }
            else
            {
                actor.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote(
                            "@ finish|finishes foraging, but are|is not successful in finding what #0 were|was looking for.",
                            actor, actor)));
                return false;
            }

            if (foragable.OnForageProg != null)
            {
                foreach (IGameItem item in newItems)
                {
                    if (stillAllowed?.Invoke() == false) break;
                    var progQuantity = GetForageProgQuantity(item);
                    foragable.OnForageProg.Execute(actor, foragable.Id, item, progQuantity);
                }
            }

            if (stillAllowed?.Invoke() != false)
                actor.OutputHandler.Handle(new EmoteOutput(new Emote(
                    $"@ finish|finishes foraging, and find|finds {newItems.Select(x => x.HowSeen(actor)).ListToString()}.",
                actor, actor)));

            if (targetContainer != null &&
                (targetContainer.ContainedIn != null ||
                 (targetContainer.IsItemType<IOpenable>() && !targetContainer.GetItemType<IOpenable>().IsOpen) ||
                 !targetContainer.TrueLocations.Contains(actor.Location) ||
                 !actor.CanManipulateItem(targetContainer).Truth ||
                 newItems.Any(x => !x.IsItemType<IHoldable>() || x.GetItemType<IHoldable>()?.IsHoldable == false)
                ))
            {
                actor.Send("You can't put the finds into that container.");
                targetContainer = null;
            }

            if (targetContainer != null)
            {
                IContainer container = targetContainer.GetItemType<IContainer>();
                bool notInContainer = false, someInRoom = false;
                foreach (IGameItem item in newItems)
                {
                    if (container.CanPut(item))
                    {
                        container.Put(actor, item);
                    }
                    else if (actor.Body.CanGet(item, 0))
                    {
                        actor.Body.Get(item, 0, silent: true);
                        notInContainer = true;
                    }
                    else
                    {
                        item.RoomLayer = actor.RoomLayer;
                        item.InsertAtSource(actor);
                        someInRoom = true;
                    }
                }

                if (!notInContainer && !someInRoom)
                {
                    actor.Send("You put all of the items into {0}.", targetContainer.HowSeen(actor));
                }
                else if (!someInRoom)
                {
                    actor.Send("You put most of the items into {0}, but have to hold on to some.",
                        targetContainer.HowSeen(actor));
                }
                else if (!notInContainer)
                {
                    actor.Send("You put most of the items into {0}, but have to put some of them down.",
                        targetContainer.HowSeen(actor));
                }
                else
                {
                    actor.Send(
                        "You put most of the items into {0}, but have to hold on to some and put others down.",
                        targetContainer.HowSeen(actor));
                }

                foreach (IGameItem item in newItems)
                {
                    item.HandleEvent(Events.EventType.ItemFinishedLoading, item);
                    item.Login();
                }

                return true;
            }

            bool anyInLocation = false;
            foreach (IGameItem item in newItems)
            {
                // Item load and forage progs may have moved the actor or revoked its grant.
                // Finish placing unclaimed output at the site whose yield was consumed.
                if (stillAllowed?.Invoke() == false)
                {
                    if (item.Deleted || item.Destroyed) continue;
                    if (item.Location == null && item.ContainedIn == null && item.InInventoryOf == null)
                        item.InsertAtSpatialLocation(origin);
                }
                else if (actor.Body.CanGet(item, 0))
                {
                    actor.Body.Get(item, 0, silent: true);
                }
                else
                {
                    item.RoomLayer = actor.RoomLayer;
                    item.InsertAtSource(actor);
                    anyInLocation = true;
                }

                item.HandleEvent(Events.EventType.ItemFinishedLoading, item);
                item.Login();
            }

            if (anyInLocation && stillAllowed?.Invoke() != false)
            {
                actor.Send("You put some of the items onto the ground as you cannot hold them all.");
            }
            return true;
        }
    }

    private static double GetForageProgQuantity(IGameItem item)
    {
        if (item.GetItemType<ICommodity>() is { } commodity)
        {
            return commodity.Weight;
        }

        return item.IsItemType<IStackable>() ? item.GetItemType<IStackable>().Quantity : 1;
    }

    private static bool TryParseForageOptions(ICharacter actor, StringStack command, IForagableProfile profile,
        string forageType, out IForagable specificForagable, out IGameItem targetContainer)
    {
        specificForagable = null;
        targetContainer = null;
        if (command.IsFinished)
        {
            return true;
        }

        var specificWords = new List<string>();
        while (!command.IsFinished)
        {
            var token = command.PopSpeech();
            if (token.EqualTo("into"))
            {
                if (command.IsFinished)
                {
                    actor.Send("Into what container do you want to forage for items?");
                    return false;
                }

                targetContainer = ResolveForageContainer(actor, command.SafeRemainingArgument);
                if (targetContainer == null)
                {
                    return false;
                }

                break;
            }

            if (token.EqualTo("for") && !specificWords.Any())
            {
                if (command.IsFinished || command.PeekSpeech().EqualTo("into"))
                {
                    actor.Send("What specific result do you want to forage for?");
                    return false;
                }

                continue;
            }

            specificWords.Add(token);
        }

        if (!specificWords.Any())
        {
            return true;
        }

        specificForagable = ResolveSpecificForagable(actor, profile, forageType, string.Join(" ", specificWords));
        return specificForagable != null;
    }

    private static IGameItem ResolveForageContainer(ICharacter actor, string targetText)
    {
        IGameItem targetContainer = actor.TargetItem(targetText);
        if (targetContainer == null)
        {
            actor.Send("There is no such container into which you can forage.");
            return null;
        }

        if (!targetContainer.IsItemType<IContainer>())
        {
            actor.Send("{0} is not a container.", targetContainer.HowSeen(actor, true));
            return null;
        }

        (bool truth, string error) = actor.CanManipulateItem(targetContainer);
        if (!truth)
        {
            actor.OutputHandler.Send(error);
            return null;
        }

        return targetContainer;
    }

    private static IForagable ResolveSpecificForagable(ICharacter actor, IForagableProfile profile, string forageType,
        string targetText)
    {
        var candidates = profile.Foragables
                                .Where(x => ForageResults.MatchesYield(x, forageType))
                                .Where(x => x.ForageDifficulty != Difficulty.Impossible)
                                .ToList();
        // Configured results must be searched using the same appearance the
        // forager can see. Internal result and tag names can reveal identity.
        List<IForagable> matches;
        if (long.TryParse(targetText, out var id))
        {
            matches = candidates.Where(x => x.Id == id && CanShowForageId(x, actor)).ToList();
        }
        else
        {
            matches = candidates.Where(x => HasForageRecognition(x)
                ? VisibleForageTerms(x, actor).Any(term => MatchesVisibleForageTerm(term, targetText))
                :
                                  x.Name.EqualTo(targetText) ||
                                  x.Name.StartsWith(targetText, StringComparison.InvariantCultureIgnoreCase) ||
                                  (x.ItemProto?.Name.EqualTo(targetText) ?? false) ||
                                  (x.ItemProto?.Name.StartsWith(targetText, StringComparison.InvariantCultureIgnoreCase) ?? false) ||
                                  (x.ItemProto?.ShortDescription.EqualTo(targetText) ?? false) ||
                                  (x.ItemProto?.ShortDescription.StartsWith(targetText, StringComparison.InvariantCultureIgnoreCase) ?? false) ||
                                  (x.CommodityMaterial?.Name.EqualTo(targetText) ?? false) ||
                                  (x.CommodityMaterial?.Name.StartsWith(targetText, StringComparison.InvariantCultureIgnoreCase) ?? false) ||
                                  (x.CommodityTag?.Name.EqualTo(targetText) ?? false) ||
                                  (x.CommodityTag?.Name.StartsWith(targetText, StringComparison.InvariantCultureIgnoreCase) ?? false) ||
                                  (x.CommodityTag?.FullName.EqualTo(targetText) ?? false) ||
                                  (x.CommodityTag?.FullName.StartsWith(targetText, StringComparison.InvariantCultureIgnoreCase) ?? false))
                              .Distinct()
                              .ToList();
        }

        if (!matches.Any())
        {
            actor.Send("You cannot specifically forage for {0} here.", targetText.ColourCommand());
            return null;
        }

        if (matches.Count > 1)
        {
            actor.Send("That matched more than one foragable result: {0}.",
                matches.Select(x => CanShowForageId(x, actor)
                    ? $"{ForageResultLabel(x, actor).ColourName()} (#{x.Id.ToString("N0", actor)})"
                    : ForageResultLabel(x, actor).ColourName()).ListToString());
            return null;
        }

        return matches.Single();
    }

    private static bool HasForageRecognition(IForagable result) =>
        result.ItemProto?.Recognition != null || result.ItemProto?.Material?.Recognition != null ||
        result.CommodityMaterial?.Recognition != null;

    private static bool MatchesVisibleForageTerm(string term, string target)
    {
        if (string.IsNullOrWhiteSpace(term) || string.IsNullOrWhiteSpace(target))
        {
            return false;
        }

        // Match a word or a phrase at a word boundary, including when the article is omitted.
        return term.StartsWith(target, StringComparison.InvariantCultureIgnoreCase) ||
               term.Contains($" {target}", StringComparison.InvariantCultureIgnoreCase);
    }

    private static bool CanShowForageId(IForagable result, ICharacter actor) =>
        (result.ItemProto?.Recognition?.Recognises(actor) ?? true) &&
        (result.ItemProto?.Material?.Recognition?.Recognises(actor) ?? true) &&
        (result.CommodityMaterial?.Recognition?.Recognises(actor) ?? true);

    private static IEnumerable<string> VisibleForageTerms(IForagable result, ICharacter actor)
    {
        if (result.ItemProto is { } proto)
        {
            var text = proto.VisibleShort(actor);
            if (!string.IsNullOrWhiteSpace(text)) yield return text;
        }

        if (result.CommodityMaterial is { } material)
        {
            yield return material.VisibleName(actor);
            yield return material.VisibleDescription(actor);
        }
    }

    private static string ForageResultLabel(IForagable result, ICharacter actor) =>
        HasForageRecognition(result)
            ? VisibleForageTerms(result, actor).FirstOrDefault() ?? "an unknown result"
            : result.Name;

	[PlayerCommand("Implant", "implant")]
	[RequiredCharacterState(CharacterState.Conscious)]
	[HelpInfo("implant", @"The #3implant#0 command sends a command through an installed, powered and connected direct neural interface implant. #3implant status#0 asks each connected interface to report its status. Otherwise, supply the implant command alias, its command, and any command-specific arguments.

	The syntax is:

	#3implant status#0
	#3implant <alias> <command> [<arguments>]#0

	The commands available through an implant depend on the installed implant type.", AutoHelp.HelpArgOrNoArg)]
	protected static void Implant(ICharacter actor, string input)
    {
        if (!actor.Gameworld.GetStaticBool("ImplantCommandEnabled"))
        {
            actor.Send(actor.Gameworld.GetStaticString("FailedToFindCommand"));
            return;
        }

        List<IImplantNeuralLink> dni = actor.Body.Implants.OfType<IImplantNeuralLink>().ToList();
        if (!dni.Any())
        {
            actor.OutputHandler.Send(
                "You do not have any direct neural interface implants, so you cannot issue any commands to your implants.");
            return;
        }

        if (!dni.Any(x => x.DNIConnected))
        {
            actor.OutputHandler.Send("Your neural interfaces are unpowered and offline.");
            return;
        }

        StringStack ss = new(input.RemoveFirstWord());
        if (ss.Peek().EqualTo("status"))
        {
            foreach (IImplantNeuralLink implant in dni)
            {
                if (!implant.DNIConnected)
                {
                    continue;
                }

                implant.DoReportStatus();
            }

            return;
        }

        string alias = ss.PopSpeech();
        if (ss.IsFinished)
        {
            actor.OutputHandler.Send("Which command did you want to issue to that implant?");
            return;
        }

        string command = ss.PopSpeech();

        foreach (IImplantNeuralLink implant in dni)
        {
            if (!implant.DNIConnected)
            {
                continue;
            }

            implant.IssueCommand(alias, command, new StringStack(ss.RemainingArgument));
        }
    }

    [PlayerCommand("Clean", "clean")]
    [DelayBlock("general", "You must first stop {0} before you can clean anything.")]
    [RequiredCharacterState(CharacterState.Conscious)]
    [NoHideCommand]
    [NoCombatCommand]
    [NoMovementCommand]
    [HelpInfo("clean", @"The #3clean#0 command removes dirt and other mess from items. With no argument, or #3all#0, it cleans accessible items on you and nearby; #3mine#0 limits it to your possessions. Worn items must be on an accessible outer layer, and some messes require a suitable solvent.

The syntax is:

	#3clean [<item>|all|mine]#0

To rinse liquid off your body, use #3spill <vessel> self [<amount>]#0.", AutoHelp.HelpArg)]
    protected static void Clean(ICharacter actor, string input)
    {
        StringStack ss = new(input.RemoveFirstWord());
        if (ss.IsFinished)
        {
            CleanAll(actor, false);
            return;
        }

        if (ss.PopSpeech().EqualTo("all"))
        {
            CleanAll(actor, false);
            return;
        }

        if (ss.Last.EqualTo("mine"))
        {
            CleanAll(actor, true);
            return;
        }

        IPerceivable target = actor.Target(ss.Last);
        if (target == null)
        {
            actor.Send("You don't see anything like that here to clean.");
            return;
        }

        CleanTarget(actor, target);
    }

	private const string AcceptHelpText = @"The #3accept#0, #3decline#0 and #3abort#0 commands resolve pending proposals such as transactions, offers and other consent-based actions. With no argument, they act on the first pending proposal; #3?#0 lists pending proposals, and #3all#0 affects each one. You may add a comment when choosing a specific proposal.

	The syntax is:

	#3accept|decline|abort [<proposal>] [<comment>]#0
	#3accept|decline|abort all#0
	#3accept|decline|abort ?#0";

	[PlayerCommand("Accept", "accept", "decline", "abort")]
	[DisplayOptions(CommandDisplayOptions.DisplayCommandWords)]
	[RequiredCharacterState(CharacterState.Conscious)]
	[HelpInfo("accept", AcceptHelpText, AutoHelp.Never)]
	protected static void Accept(ICharacter actor, string input)
    {
        StringStack ss = new(input);
        string cmd = ss.PopSpeech();
        if ("accept".StartsWith(cmd, StringComparison.InvariantCultureIgnoreCase))
        {
            cmd = "accept";
        }
        else if ("decline".StartsWith(cmd, StringComparison.InvariantCultureIgnoreCase))
        {
            cmd = "decline";
        }
        else if ("abort".StartsWith(cmd, StringComparison.InvariantCultureIgnoreCase))
        {
            cmd = "abort";
        }
        else
        {
            throw new NotSupportedException("Invalid command word in Accept command");
        }

        // These commands use ? to inspect the pending offers before deciding.
        if (ss.SafeRemainingArgument.EqualTo("help"))
        {
            actor.OutputHandler.Send(AcceptHelpText.SubstituteANSIColour());
            return;
        }

        switch (ss.Peek())
        {
            case "":
                ProposalNoArgument(actor, cmd);
                break;
            case "?":
                ListEffects(actor);
                break;
            case "all":
                ProposalAll(actor, cmd);
                break;
            default:
                ProposalKeyword(actor, ss, cmd);
                break;
        }
    }

    private static void ListEffects(ICharacter actor)
    {
        List<IProposalEffect> effects = actor.EffectsOfType<IProposalEffect>().ToList();
        if (!effects.Any())
        {
            actor.OutputHandler.Send("You have no pending transactions.");
            return;
        }

        StringBuilder sb = new("You have the following pending transactions:\n\n");
        foreach (IProposalEffect effect in effects)
        {
            sb.AppendLine("\t" + effect.Proposal.Describe(actor));
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    private static void ProposalNoArgument(ICharacter actor, string action)
    {
        IProposalEffect effect = actor.EffectsOfType<IProposalEffect>().FirstOrDefault();
        if (effect == null)
        {
            actor.OutputHandler.Send("You have no pending transactions.");
            return;
        }

        switch (action)
        {
            case "accept":
                effect.Proposal.Accept(); // Accept action is responsible for any echoes
                break;
            case "decline":
                effect.Proposal.Reject(); // Reject action is responsible for any echoes
                break;
            case "abort":
                actor.Send("You abort {0}.", effect.Proposal.Describe(actor));
                break;
            default:
                throw new NotSupportedException("Invalid action type in ProposalNoArgument");
        }

        actor.RemoveEffect(effect);
    }

    private static void ProposalAll(ICharacter actor, string action)
    {
        List<IProposalEffect> effects = actor.EffectsOfType<IProposalEffect>().ToList();
        if (!effects.Any())
        {
            actor.OutputHandler.Send("You have no pending transactions.");
            return;
        }

        foreach (IProposalEffect effect in effects)
        {
            switch (action)
            {
                case "accept":
                    effect.Proposal.Accept();
                    break;
                case "decline":
                    effect.Proposal.Reject();
                    break;
                case "abort":
                    break;
                default:
                    throw new NotSupportedException("Not supported action type in ProposalAll");
            }

            actor.RemoveEffect(effect);
        }


        if (action == "abort")
        {
            actor.Send("You abort all of your pending transactions.");
        }
    }

    private static void ProposalKeyword(ICharacter actor, StringStack ss, string action)
    {
        IProposalEffect item = actor.EffectsOfType<IProposalEffect>().GetFromItemListByKeyword(ss.PopSpeech(), actor);
        if (item == null)
        {
            actor.OutputHandler.Send("You have no such pending transaction.");
            return;
        }

        string comment = ss.IsFinished ? "" : ss.SafeRemainingArgument;

        switch (action)
        {
            case "accept":
                item.Proposal.Accept(comment);
                break;
            case "decline":
                item.Proposal.Reject(comment);
                break;
            case "abort":
                actor.Send("You abort {0}.", item.Proposal.Describe(actor));
                break;
            default:
                throw new NotSupportedException("Unsupported action in ProposalKeyword");
        }

        actor.RemoveEffect(item);
    }

    public static int GetCommandGroupScore(string group)
    {
        switch (group?.ToLowerInvariant())
        {
            case "game":
                return 0;
            case "movement":
                return 1;
            case "position":
                return 2;
            case "perception":
                return 3;
            case "inventory":
                return 4;
            case "manipulation":
                return 5;
            case "communications":
                return 6;
            case "character information":
                return 7;
            case "world":
                return 8;
            case "combat":
                return 9;
            case "health":
                return 10;
            case "clan":
                return 11;
            case "craft":
                return 12;
            case "economy":
                return 13;
        }

        return 100;
    }

    public static IComparer<string> CommandGroupComparer =>
        C5.ComparerFactory<string>.CreateComparer(
            (group1, group2) =>
            {
                int result1 = GetCommandGroupScore(group1);
                int result2 = GetCommandGroupScore(group2);

                if (result1 == result2)
                {
                    return 0;
                }

                if (result1 < result2)
                {
                    return -1;
                }

                return 1;
            });

	[PlayerCommand("Commands", "commands")]
	[HelpInfo("commands", @"The #3commands#0 command lists the player commands currently available to your character. Games may show the list in functional groups or as a single alphabetical list.

	The syntax is:

	#3commands#0", AutoHelp.HelpArg)]
	protected static void _Commands(ICharacter actor, string input)
    {
        if (actor.Gameworld.GetStaticBool("SplitCommandsIntoGroups"))
        {
            StringBuilder sb = new();
            foreach (IGrouping<string, string> group in actor.CommandTree.Commands.ReportCommandsInGroups(
                         actor.PermissionLevel <= PermissionLevel.Guide
                             ? actor.PermissionLevel
                             : PermissionLevel.Guide, actor).OrderBy(x => x.Key, CommandGroupComparer))
            {
                sb.AppendLine(group.Key.GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldYellow));
                sb.AppendLine();
                sb.AppendLine(group.Select(x => x.ToLowerInvariant()).Distinct().OrderBy(x => x)
                                   .ArrangeStringsOntoLines(5, (uint)actor.LineFormatLength));
            }

            actor.OutputHandler.Send(sb.ToString(), nopage: true);
        }
        else
        {
            actor.OutputHandler.Send(
                actor.CommandTree.Commands.ReportCommands(actor.PermissionLevel <= PermissionLevel.Guide
                    ? actor.PermissionLevel
                    : PermissionLevel.Guide, actor).ArrangeStringsOntoLines(5, (uint)actor.LineFormatLength),
                nopage: true);
        }
    }

    #region Clean SubCommands

    private static Action<IPerceivable> CleanAction(IPerceivable gitem, ICharacter actor,
        Queue<ICleanableEffect> effectQueue, Queue<IPerceivable> itemQueue)
    {
        bool CanBeCleaned(ICleanableEffect effect, IPerceivable item)
        {
            return item.Effects.Contains(effect) &&
                   actor.ContextualItems.Contains(item) &&
                   actor.CanSee(item) &&
                   effect.LiquidRequired != null &&
                   (effect.CleaningToolTag == null ||
                    actor.Body.HeldOrWieldedItems.Any(x => x.IsA(effect.CleaningToolTag))) &&
                   actor.ContextualItems
                        .SelectNotNull(x => x.GetItemType<ILiquidContainer>()).Any(
                            x => x.LiquidMixture?.CountsAs(effect.LiquidRequired)
                                  .Truth == true && x.IsOpen);
        }

        return item =>
        {
            ICleanableEffect[] effect = { effectQueue.Dequeue() };
            while (effect[0] == null || !CanBeCleaned(effect[0], gitem)
                  )
            {
                if (!effectQueue.Any())
                {
                    //empty effectQueue means current item has no more cleanable effects
                    actor.OutputHandler.Handle(
                        new EmoteOutput(new Emote("@ have|has finished cleaning $1=0.", actor, actor, gitem)));
                    if (itemQueue.Any())
                    {
                        //if we have any cleanable items left, queue up the next one
                        IPerceivable newItem = itemQueue.Dequeue();
                        Queue<ICleanableEffect> newEffectQueue = GetCleanableEffectQueue(newItem, actor, false);
                        while (!newEffectQueue.Any())
                        {
                            newItem = itemQueue.Any() ? itemQueue.Dequeue() : null;
                            if (newItem == null)
                            {
                                actor.OutputHandler.Handle(
                                    new EmoteOutput(new Emote("@ have|has finished cleaning.", actor, gitem)));
                                return;
                            }

                            newEffectQueue = GetCleanableEffectQueue(newItem, actor, false);
                        }

                        actor.AddEffect(
                                new CharacterActionWithTarget(actor, newItem,
                                        CleanAction(newItem, actor, newEffectQueue, itemQueue),
                                        $"cleaning {newItem.Name}",
                                        "@ $0|stop|stops cleaning $1.",
                                        "@ cannot move because $0 $0|are|is cleaning $1.",
                                        new[] { "general", "movement" }, "cleaning an item"),
                                newEffectQueue.Peek().BaseCleanTime);
                        actor.OutputHandler.Handle(
                                new EmoteOutput(new Emote(newEffectQueue.Peek().EmoteBeginClean, actor, newItem)));
                    }

                    return;
                }

                effect[0] = effectQueue.Dequeue();
            }

            //Some cleaning effects require a specifically tagged tool
            IGameItem toolItem = effect[0].CleaningToolTag != null
                ? actor.Body.HeldItems.First(x => x.Tags.Any(y => y.IsA(effect[0].CleaningToolTag)))
                : null;

            EmoteOutput output = null;
            if (effect[0].LiquidRequired != null)
            {
                //Some cleaning requires a liquid
                List<ILiquidContainer> potentialLiquidItems =
                    actor.ContextualItems.SelectNotNull(y => y.GetItemType<ILiquidContainer>())
                         .Where(
                             x => x.LiquidMixture?.CountsAs(effect[0].LiquidRequired).Truth == true && x.IsOpen)
                         .ToList();
                Dictionary<ILiquidContainer, double> actualLiquidItems = new();
                Dictionary<LiquidMixture, double> actualLiquids = new();
                double targetAmount = effect[0].LiquidAmountConsumed;
                foreach (ILiquidContainer lcon in potentialLiquidItems)
                {
                    if (lcon.LiquidMixture.TotalVolume >= targetAmount)
                    {
                        actualLiquidItems[lcon] = targetAmount;
                        LiquidMixture newLiquid = lcon.RemoveLiquidAmount(targetAmount, actor, "clean");
                        actualLiquids[newLiquid] = targetAmount;
                        break;
                    }

                    actualLiquidItems[lcon] = lcon.LiquidMixture.TotalVolume;
                    actualLiquids[new LiquidMixture(lcon.LiquidMixture)] = lcon.LiquidMixture.TotalVolume;

                    targetAmount -= lcon.LiquidMixture.TotalVolume;
                    lcon.ReduceLiquidQuantity(lcon.LiquidMixture.TotalVolume, actor, "clean");
                }

                //Contaminate the cleaned item with the liquids used to clean it
                foreach (KeyValuePair<LiquidMixture, double> liquidUsed in actualLiquids)
                {
                    if (liquidUsed.Value <= 0.0)
                    {
                        continue;
                    }

                    if (gitem is ISurfaceContaminable surface)
                    {
                        surface.SurfaceLiquidState.AddLiquid(liquidUsed.Key);
                    }
                }

                List<IPerceivable> perceiverArgs = new()
                { actor, gitem, toolItem };
                perceiverArgs.AddRange(actualLiquidItems.Select(x => x.Key.Parent));
                int i = 3;
                if (effect[0].LiquidRequired != null)
                {
                    output =
                        new EmoteOutput(
                            new Emote(
                                string.Format(effect[0].EmoteFinishClean,
                                    $"{(toolItem != null ? " and" : "")} with {effect[0].LiquidRequired.Name.ToLowerInvariant().Colour(effect[0].LiquidRequired.DisplayColour)} from {actualLiquidItems.Select(x => $"${i++}").ListToString()}"),
                                actor,
                                perceiverArgs.ToArray()));
                }
                else
                {
                    output =
                        new EmoteOutput(
                            new Emote(
                                string.Format(effect[0].EmoteFinishClean,
                                    $"{(toolItem != null ? " and" : "")}"),
                                actor,
                                perceiverArgs.ToArray()));
                }

                foreach (KeyValuePair<LiquidMixture, double> liquid in actualLiquids)
                {
                    if (effect[0].CleanWithLiquid(liquid.Key, liquid.Value))
                    {
                        gitem.RemoveEffect(effect[0]);
                        break;
                    }
                }

                if (gitem.Effects.Contains(effect[0]) && CanBeCleaned(effect[0], gitem))
                {
                    effectQueue.Enqueue(effect[0]);
                }
            }
            else
            {
                gitem.RemoveEffect(effect[0]);
                output =
                    new EmoteOutput(new Emote(string.Format(effect[0].EmoteFinishClean, ""), actor, actor, gitem,
                        toolItem));
            }

            actor.OutputHandler.Handle(output);

            if (effectQueue.Any())
            {
                actor.AddEffect(
                        new CharacterActionWithTarget(actor, gitem,
                                CleanAction(gitem, actor, effectQueue, itemQueue),
                                $"cleaning {gitem.Name}",
                                "@ $0|stop|stops cleaning $1=0.",
                                "@ cannot move because $0 $0|are|is cleaning $1=0.",
                                new[] { "general", "movement" }, "cleaning an item"),
                        effectQueue.Peek().BaseCleanTime);
                return;
            }

            actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ have|has finished cleaning $1=0.", actor, actor, gitem)));

            if (itemQueue.Any())
            {
                IPerceivable newItem = itemQueue.Dequeue();
                Queue<ICleanableEffect> newEffectQueue = GetCleanableEffectQueue(newItem, actor, false);
                while (!newEffectQueue.Any())
                {
                    newItem = itemQueue.Any() ? itemQueue.Dequeue() : default;
                    if (newItem == null)
                    {
                        actor.OutputHandler.Handle(
                            new EmoteOutput(new Emote("@ have|has finished cleaning.", actor, gitem)));
                        return;
                    }

                    newEffectQueue = GetCleanableEffectQueue(newItem, actor, false);
                }

                actor.AddEffect(
                        new CharacterActionWithTarget(actor, newItem,
                                CleanAction(newItem, actor, newEffectQueue, itemQueue),
                                $"cleaning {newItem.Name}",
                                "@ $0|stop|stops cleaning $1.",
                                "@ cannot move because $0 $0|are|is cleaning $1.",
                                new[] { "general", "movement" }, "cleaning an item"),
                        newEffectQueue.Peek().BaseCleanTime);
                actor.OutputHandler.Handle(
                        new EmoteOutput(new Emote(newEffectQueue.Peek().EmoteBeginClean, actor, newItem)));
            }
            else
            {
                actor.OutputHandler.Handle(new EmoteOutput(new Emote("@ have|has finished cleaning.", actor)));
            }
        };
    }

    private static Queue<ICleanableEffect> GetCleanableEffectQueue(IPerceivable target, ICharacter actor,
        bool echoFailure)
    {
        List<ICleanableEffect> originalCleanableEffects =
                target.EffectsOfType<ICleanableEffect>().Where(x => x.Applies(actor)).ToList();
        List<ICleanableEffect> cleanableEffects = originalCleanableEffects.ToList();
        if (!cleanableEffects.Any())
        {
            if (echoFailure)
            {
				if (target == actor)
				{
					actor.Send(actor.Body.SurfaceLiquidState.IsWet
						? $"To rinse yourself, use {"spill <vessel> self [<amount>]".ColourCommand()} with a suitable liquid."
						: "You do not need to be cleaned.");
				}
				else
				{
					actor.Send($"{target.HowSeen(actor, true)} does not need to be cleaned.");
				}
            }

            return new Queue<ICleanableEffect>();
        }

        cleanableEffects =
            cleanableEffects.Where(
                x =>
                    x.CleaningToolTag == null ||
                    actor.Body.HeldItems.Any(y => y.Tags.Any(z => z.IsA(x.CleaningToolTag)))).ToList();

        if (!cleanableEffects.Any())
        {
            if (echoFailure)
            {
                actor.Send(
                    $"You are missing the correct materials to clean {target.HowSeen(actor)}. You would require items with the {originalCleanableEffects.SelectNotNull(x => x.CleaningToolTag).Distinct().Select(x => x.Name.Colour(Telnet.Green)).ListToString()} tag.");
            }

            return new Queue<ICleanableEffect>();
        }

        bool IsSuitable(ICleanableEffect effect, IGameItem item)
        {
            ILiquidContainer container = item.GetItemType<ILiquidContainer>();
            if (container == null)
            {
                return false;
            }

            if (container.LiquidMixture?.CountsAs(effect.LiquidRequired).Truth != true)
            {
                return false;
            }

            if (!container.IsOpen)
            {
                return false;
            }

            return true;
        }

        cleanableEffects =
            cleanableEffects.Where(
                                x => x.LiquidRequired != null)
                            .Where(
                                x =>
                                    actor.ContextualItems.Any(y => IsSuitable(x, y)))
                            .ToList();

        if (!cleanableEffects.Any())
        {
            if (echoFailure)
            {
                actor.Send(
                    $"You are missing the correct liquids to clean {target.HowSeen(actor)}. You would require the following liquids {originalCleanableEffects.SelectNotNull(x => x.LiquidRequired).Distinct().Select(x => x.Name.ToLowerInvariant().Colour(x.DisplayColour)).ListToString()}");
            }

            return new Queue<ICleanableEffect>();
        }

        return new Queue<ICleanableEffect>(cleanableEffects);
    }

    private static void CleanTarget(ICharacter actor, IPerceivable target)
    {
        Queue<ICleanableEffect> effectQueue = GetCleanableEffectQueue(target, actor, true);
        if (!effectQueue.Any())
        {
            return;
        }

        actor.AddEffect(
                new CharacterActionWithTarget(actor, target,
                        CleanAction(target, actor, effectQueue, new Queue<IPerceivable>()),
                        $"cleaning {target.Name}",
                        "@ $0|stop|stops cleaning $1=0.",
                        "@ cannot move because $0 $0|are|is cleaning $1=0.",
                        new[] { "general", "movement" }, "cleaning an item"),
                effectQueue.Peek().BaseCleanTime);
        actor.OutputHandler.Handle(new EmoteOutput(new Emote(effectQueue.Peek().EmoteBeginClean, actor, target)));
    }

    private static void CleanAll(ICharacter actor, bool onlyMine)
    {
        List<IGameItem> localItems = actor.Location.LayerGameItems(actor.RoomLayer)
                              .Where(x => x.Effects.Any(y => y is ICleanableEffect)).ToList();
        List<IGameItem> personalItems = actor.Body.ExternalItems.Where(x => x.Effects.Any(y => y is ICleanableEffect)).ToList();
        List<IGameItem> potentialItems = onlyMine ? personalItems : personalItems.Concat(localItems).ToList();
        if (!potentialItems.Any())
        {
            actor.Send(onlyMine
                ? "You don't have anything that needs cleaning."
                : "You neither have nor are in the vicinity of anything that needs cleaning.");
            return;
        }

        List<IGameItem> cleanableItems = potentialItems.Where(x => GetCleanableEffectQueue(x, actor, false).Any()).ToList();
        if (!cleanableItems.Any())
        {
            actor.Send(onlyMine
                ? "You are lacking the tools or solvents to clean any of the things on your person. Try cleaning individual items for a more specific reasoning."
                : "You are lacking the tools or solvents to clean any of the things which require cleaning on your person or in your vicinity. Try cleaning individual items for a more specific reasoning.");
            return;
        }

        if (cleanableItems.Count == 1)
        {
            CleanTarget(actor, cleanableItems.Single());
            return;
        }

        Queue<ICleanableEffect> effectQueue = GetCleanableEffectQueue(cleanableItems.First(), actor, false);
        Queue<IPerceivable> itemQueue = new(cleanableItems.Skip(1));
        actor.AddEffect(
                new CharacterActionWithTarget(actor, cleanableItems.First(),
                        CleanAction(cleanableItems.First(), actor, effectQueue, itemQueue),
                        $"cleaning {cleanableItems.First().Name}",
                        "@ $0|stop|stops cleaning $1.",
                        "@ cannot move because $0 $0|are|is cleaning $1.",
                        new[] { "general", "movement" }, "cleaning an item"),
                effectQueue.Peek().BaseCleanTime);
        actor.OutputHandler.Handle(
                new EmoteOutput(new Emote(effectQueue.Peek().EmoteBeginClean, actor, cleanableItems.First())));
    }

    #endregion Clean SubCommands

    [PlayerCommand("ScriptedEvents", "events")]
    [HelpInfo("events", @"The #3events#0 command lists and opens scripted events assigned to your character. Events can also be opened from the character selection menu at login.

The syntax is:

	#3events#0 - lists events that are ready to answer
	#3events <number>#0 - opens one ready event
	#3events id <id>#0 - opens a ready event by ID

Use #3back#0 to leave an event and return to your character. Your answers are saved as you go.", AutoHelp.HelpArg)]
    protected static void ScriptedEvents(ICharacter actor, string command)
    {
        if (actor.CharacterController is not IPlayerController controller)
        {
            actor.OutputHandler.Send("You need an active player connection to open a scripted event.");
            return;
        }

        long characterIdentity = CharacterInstanceIdentityComparer.IdentityId(actor);
        List<IScriptedEvent> events = ScriptedEventAvailability
            .DueForCharacter(actor.Gameworld, characterIdentity)
            .OrderBy(x => x.EarliestDate)
            .ThenBy(x => x.Id)
            .ToList();
        string argument = command.RemoveFirstWord().Trim();
        if (string.IsNullOrEmpty(argument))
        {
            if (events.Count == 0)
            {
                actor.OutputHandler.Send("You have no scripted events ready to answer.");
                return;
            }

            StringBuilder sb = new();
            sb.AppendLine("Scripted events ready to answer:");
            for (int i = 0; i < events.Count; i++)
            {
                sb.AppendLine($"{(i + 1).ToString("N0", actor)}. {events[i].Name.ColourName()} (#{events[i].Id.ToString("N0", actor)})");
            }

            sb.AppendLine("Use events <number> to open one.");
            actor.OutputHandler.Send(sb.ToString());
            return;
        }

        IScriptedEvent selected = null;
        if (argument.StartsWith("id ", StringComparison.OrdinalIgnoreCase) &&
            long.TryParse(argument[3..].Trim(), out long id))
        {
            selected = events.FirstOrDefault(x => x.Id == id);
        }
        else if (int.TryParse(argument, out int index) && index > 0 && index <= events.Count)
        {
            selected = events[index - 1];
        }

        if (selected is null)
        {
            actor.OutputHandler.Send("There is no ready scripted event with that number or ID. Use events to list your ready events.");
            return;
        }

        controller.SetContext(new ScriptedEventMenu(actor, selected, false,
            returnToWorld: true, characterAlreadyInitialized: true, deferredEventIds: []));
    }

}
