using MudSharp.Accounts;
using MudSharp.Commands.Helpers;
using MudSharp.Commands.Trees;
using MudSharp.Effects.Concrete;
using MudSharp.Magic;
using MudSharp.Magic.Gathering;
using MudSharp.Magic.Vancian;
using MudSharp.RPG.Influences;
using Org.BouncyCastle.Asn1.Sec;

namespace MudSharp.Commands.Modules;

public partial class MagicModule : Module<ICharacter>
{
	[PlayerCommand("PsychometricHistory", "psychometrichistory")]
	[CommandPermission(PermissionLevel.Admin)]
	[HelpInfo("psychometrichistory", @"Inspect recorder counters or add a bounded authored clue to a room or item. Gameplay cannot read automatic or authored clues while EnablePsychometricImpressions is false.

	#3psychometrichistory#0 - recorder diagnostics
	#3psychometrichistory <here|item> <clue>#0 - author a clue, at most 256 characters", AutoHelp.HelpArg)]
	protected static void PsychometricHistory(ICharacter actor, string input)
	{
		var ss = new StringStack(input.RemoveFirstWord());
		if (ss.IsFinished)
		{
			actor.Send($"Impressions enabled: {PsychometricRecorder.Enabled(actor.Gameworld).ToColouredString()}; active payloads: {PsychometricRecorder.ActivePayloads.ToString("N0", actor)}; recorded: {PsychometricRecorder.Recorded.ToString("N0", actor)}; coalesced: {PsychometricRecorder.Coalesced.ToString("N0", actor)}; evictions: {PsychometricRecorder.Evictions.ToString("N0", actor)}; recording milliseconds: {(1000.0 * PsychometricRecorder.RecordingTicks / System.Diagnostics.Stopwatch.Frequency).ToString("N2", actor)}.");
			return;
		}
		if (!PsychometricRecorder.Enabled(actor.Gameworld)) { actor.Send("EnablePsychometricImpressions is false; automatic recording and all gameplay reading, including authored clues, are disabled."); return; }
		var keyword = ss.PopSpeech();
		IPerceivable target = keyword.EqualTo("here") ? actor.Location : actor.TargetItem(keyword);
		var clue = ss.SafeRemainingArgument;
		if (target is null || string.IsNullOrWhiteSpace(clue) || clue.Length > 256) { actor.Send("Specify here or an item and a clue of 1 to 256 characters."); return; }
		PsychometricRecorder.AuthorClue(target, actor, clue);
		actor.Send("The authored clue has been recorded.");
	}
	[PlayerCommand("PsiCircle", "psicircle")]
	[HelpInfo("psicircle", @"Answer a psychic circle invitation or communicate with a circle you have joined. Joining grants no powers and exposes no private thoughts.

	#3psicircle accept|decline#0 - answer an invitation
	#3psicircle say <message>#0 - speak to the circle
	#3psicircle leave#0 - leave the circle", AutoHelp.HelpArgOrNoArg)]
	protected static void PsiCircle(ICharacter actor, string input) => MudSharp.Magic.Powers.PsychicCirclePower.ParticipantCommand(actor, new StringStack(input.RemoveFirstWord()));
    private MagicModule()
        : base("Magic")
    {
        IsNecessary = true;
    }

    public static MagicModule Instance { get; } = new();

    private const string MagicHelp = @"The #3magic#0 command is the administrative entry point for authoring and inspecting the magic system. Each subcommand opens a dedicated builder workflow; use its own #3help#0 form for detailed syntax once you have selected the subsystem.

The syntax is:

	#3magic school#0 - edit magic schools
	#3magic capability#0 - edit who can use magic
	#3magic casting enrol|grant|resolve#0 - explicit configured acquisition and paid-operation reconciliation
	#3magic resource#0 - edit magic resources
	#3magic regenerator#0 - edit resource regeneration rules
	#3magic environment#0 - configure and inspect room environmental resources
	#3magic power#0 - edit hard-coded powers for a school
	#3magic spell#0 - edit spell templates
	#3magic substance#0 - edit potions, oils, and other magical preparations
	#3magic portals#0 - inspect active transient portals
	#3magic portalnetwork#0 - edit durable portal and rune topology
	#3magic anchors [<tag>]#0 - inspect active magic-tag anchors";

    public static void EnsureMagicSchoolVerbRegistered(string verb)
    {
        var commandText = verb?.CollapseString().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(commandText))
        {
            return;
        }

        Command<ICharacter> command = new(MagicGeneric, CharacterState.Conscious,
            PermissionLevel.Any, commandText,
            CommandDisplayOptions.None,
            condition: MagicFilterFunction);
        PlayerCommandTree.Instance.Commands.Add(commandText, command);
        NPCCommandTree.Instance.Commands.Add(commandText, command);
        GuideCommandTree.Instance.Commands.Add(commandText, command);
        AdminCommandTree.JuniorAdminCommandTree.Commands.Add(commandText, command);
        AdminCommandTree.StandardAdminCommandTree.Commands.Add(commandText, command);
        AdminCommandTree.SeniorAdminCommandTree.Commands.Add(commandText, command);
        AdminCommandTree.HighAdminCommandTree.Commands.Add(commandText, command);
        FounderCommandTree.Instance.Commands.Add(commandText, command);
    }

    public static bool MagicFilterFunction(object actorObject, string commandWord)
    {
        ICharacter actor = (ICharacter)actorObject;
		return HasMagicAccess(actor, commandWord) ||
		       actor.Gameworld is IInfluenceMinistryRegistry && actor.Gameworld.Influences is InfluenceService service &&
		       actor.Gameworld.MagicSchools.Any(s => s.SchoolVerb.EqualTo(commandWord) &&
		           service.SchoolRites(actor, s.Id).Any(x => InfluenceService.IsMinistry(x.Rite)));
	}

	private static bool HasMagicAccess(ICharacter actor, string commandWord)
	{
        if (actor.Capabilities.Any(x => x.School.SchoolVerb.EqualTo(commandWord)))
        {
            return true;
        }

		if (actor.Gameworld.MagicCasting is not { } casting) return false;
		var admittedSpellIds = actor.Gameworld.MagicCapabilities.OfType<IMagicCastingCapability>()
			.Where(x => x.School.SchoolVerb.EqualTo(commandWord) && x.CastingPolicy is not null)
			.SelectMany(x => x.CastingPolicy!.Admissions.Select(a => a.SpellId))
			.Distinct()
			.ToArray();
		return casting.HasAnyAcquisition(actor, admittedSpellIds);
    }

    internal static bool IsImplicitCastCommand(string verb, string argument) => verb.EqualTo("cast") &&
        !string.IsNullOrEmpty(argument) && !argument.EqualToAny("cast", "practice", "formula", "quiet", "area",
            "gather", "vancian", "powers", "spells", "spell", "spellhelp", "help", "?");

    public static void MagicGeneric(ICharacter actor, string command)
    {
        StringStack ss = new(command);
        string invoked = ss.PopSpeech().ToLowerInvariant();
        var invocationArguments = ss.RemainingArgument;
        string cmdText = ss.PopSpeech();
        IMagicSchool school = actor.Capabilities.Select(x => x.School).Distinct().FirstOrDefault(x =>
            x.SchoolVerb.StartsWith(invoked, StringComparison.InvariantCultureIgnoreCase));
		school ??= actor.Gameworld.MagicSchools.FirstOrDefault(x => x.SchoolVerb.EqualTo(invoked) && MagicFilterFunction(actor, invoked));
        if (school == null)
        {
            actor.OutputHandler.Send("Something went wrong with this command.");
            return;
        }

		// An office can grant a narrow ministry before the first lesson in this school.
		// Do not let that authority open the spell, power or concentration commands.
		var ministryOnly = actor.Gameworld is IInfluenceMinistryRegistry && !HasMagicAccess(actor, school.SchoolVerb);
		if ((ministryOnly || cmdText.EqualToAny("rite", "?", "help")) && actor.Gameworld.Influences is InfluenceService influence &&
		    influence.SchoolRites(actor, school.Id).ToArray() is { Length: > 0 } rites)
		{
			if (cmdText.EqualTo("rite") || ministryOnly)
			{
				if (ss.IsFinished || !cmdText.EqualTo("rite"))
				{
					actor.OutputHandler.Send(string.Join("\n", rites.Select(x =>
						$"{($"{school.SchoolVerb} rite {x.Key}").ColourCommand()}  {InfluenceService.DescribeRite(x.Rite, actor)}")));
					return;
				}

				var key = ss.PopSpeech();
				var matches = rites.Where(x => x.Key.EqualTo(key)).ToArray();
				if (matches.Length != 1)
				{
					actor.OutputHandler.Send("Choose a known rite. For an ambiguous name, use " +
					                         "rite <scale> <rite> <target>".ColourCommand() + ".");
					return;
				}

				// Reuse the native command's state, combat, delay and target checks.
				var match = matches[0];
				actor.CommandTree.Commands.Execute(actor, $"rite \"{match.ScaleName}\" {match.Key} {ss.RemainingArgument}",
					actor.State, actor.PermissionLevel, actor.OutputHandler);
				return;
			}

			if (ss.IsFinished)
				actor.OutputHandler.Send($"{($"{invoked} rite [<rite> <target>]").ColourCommand()} lists or performs a known rite.");
		}
		if (ministryOnly) return;

        if (IsImplicitCastCommand(school.SchoolVerb, cmdText))
        {
            ss = new StringStack(invocationArguments);
            cmdText = "cast";
        }

        if (string.IsNullOrEmpty(cmdText))
        {
            MagicStatus(actor, school);
            return;
        }

		if (cmdText.EqualTo("gather")) { GatheringPlayer(actor, school, ss); return; }
		if (cmdText.EqualTo("vancian")) { VancianPlayer(actor, school, ss); return; }
		if (CastingPlayer(actor, school, cmdText, ss)) return;

        if (cmdText.EqualToAny("?", "help") && ss.IsFinished)
        {
			actor.OutputHandler.Send(SchoolVerbHelpText(school.SchoolVerb, actor, school).SubstituteANSIColour());
            return;
        }

        List<IMagicSchool> schools = actor.Capabilities.Select(x => x.School).Distinct().Where(x =>
                               x.SchoolVerb.StartsWith(invoked, StringComparison.InvariantCultureIgnoreCase))
                           .ToList();

		List<IMagicPower> powers = actor.Powers
			.Where(x => schools.Contains(x.School) && x.IsVisibleTo(actor))
			.Distinct()
			.OrderBy(x => x.Name)
			.ToList();
		// Acquisition-only characters can have a school command without a capability.
		// Keep that fallback out of the power search above.
		if (schools.Count == 0) schools.Add(school);
		if (cmdText.EqualTo("powers"))
        {
			if (powers.Count == 0)
			{
				actor.OutputHandler.Send($"You do not know any {schools.Select(x => x.SchoolAdjective).Distinct().ListToString()} powers.");
				return;
			}

            StringBuilder sb = new();
            sb.AppendLine(
                $"You have the following {schools.Select(x => x.SchoolAdjective).Distinct().ListToString()} powers:");
            sb.Append(StringUtilities.GetTextTable(
                from item in powers
                select new[] { item.Name, item.Blurb },
                new[] { "Name", "Blurb" },
                actor.LineFormatLength,
                colour: schools.First().PowerListColour, truncatableColumnIndex: 1,
                unicodeTable: actor.Account.UseUnicode
            ));
            actor.OutputHandler.Send(sb.ToString());
            return;
        }

        if (cmdText.EqualTo("spells"))
        {
			var spells = actor.Gameworld.MagicSpells
				.Where(x => schools.Contains(x.School) && x.ReadyForGame && x.Trigger is ICastMagicTrigger && x.CharacterKnowsSpell(actor))
				.ToList();
			if (spells.Count == 0)
			{
				actor.OutputHandler.Send($"You do not know any {schools.Select(x => x.SchoolAdjective).Distinct().ListToString()} spells.");
				return;
			}

            StringBuilder sb = new();
            sb.AppendLine(
                $"You have the following {schools.Select(x => x.SchoolAdjective).Distinct().ListToString()} spells:");
            sb.Append(StringUtilities.GetTextTable(
                from item in spells
                select new[] { item.Name, item.Blurb },
                new[] { "Name", "Blurb" },
                actor.LineFormatLength,
                colour: schools.First().PowerListColour, truncatableColumnIndex: 1,
                unicodeTable: actor.Account.UseUnicode
            ));
            actor.OutputHandler.Send(sb.ToString());
            return;
        }

        if (cmdText.EqualTo("cast"))
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("Which spell do you want to cast?");
                return;
            }

            IMagicSpell spell = actor.Gameworld.MagicSpells.Where(x =>
                                 schools.Contains(x.School) && x.ReadyForGame &&
                                 x.CharacterKnowsSpell(actor))
                             .GetByNameOrAbbreviation(ss.PopSpeech());
            if (spell == null)
            {
                actor.OutputHandler.Send("You do not know any such spell.");
                return;
            }

            if (spell.Trigger is not ICastMagicTrigger ct)
            {
                actor.OutputHandler.Send(
                    $"The spell {spell.Name.Colour(spell.School.PowerListColour)} is not of the sort that can be cast with the cast command.");
                return;
            }

			if (spell is MudSharp.Magic.MagicSpell runtime && !runtime.HasLegacyRoute(actor))
			{
				actor.OutputHandler.Send($"Use {school.SchoolVerb} vancian <capability> cast <repertoire> <allowance> \"{spell.Name}\" <ordinal|next|atwill> [targets] to spend a Vancian casting.");
				return;
			}
            ct.DoTriggerCast(actor, ss);
            return;
        }

        if (cmdText.EqualToAny("spellhelp", "spell"))
        {
            if (ss.IsFinished)
            {
                actor.OutputHandler.Send("Which spell do you want to get help on?");
                return;
            }

            IMagicSpell spell = actor.Gameworld.MagicSpells.Where(x =>
                                 schools.Contains(x.School) && x.ReadyForGame &&
                                 x.CharacterKnowsSpell(actor))
                             .GetByNameOrAbbreviation(ss.PopSpeech());
            if (spell == null)
            {
                actor.OutputHandler.Send("You do not know any such spell.");
                return;
            }

            actor.OutputHandler.Send(spell.ShowPlayerHelp(actor));
            return;
        }

        IMagicPower power;
        if (cmdText.EqualTo("help"))
        {
			string powerText = ss.SafeRemainingArgument;
            power = powers.FirstOrDefault(x => x.Name.EqualTo(powerText)) ??
					powers.FirstOrDefault(x => x.Verbs.Any(y => y.EqualTo(powerText))) ??
                    powers.FirstOrDefault(
                        x => x.Name.StartsWith(powerText, StringComparison.InvariantCultureIgnoreCase));
            if (power == null)
            {
                actor.OutputHandler.Send(
                    $"You have no such power. See {$"{invoked} powers".ColourCommand()} for a list of your powers.");
                return;
            }

            actor.OutputHandler.Send(power.ShowHelp(actor));
            return;
        }

        power = powers.FirstOrDefault(x => x.Verbs.Any(y => y.EqualTo(cmdText))) ??
                powers.FirstOrDefault(
                    x => x.Verbs.Any(y => y.StartsWith(cmdText, StringComparison.InvariantCultureIgnoreCase)));
        if (power == null)
        {
            actor.OutputHandler.Send(
                $"You have no such power. See {$"{invoked} powers".ColourCommand()} for a list of your powers.");
            return;
        }

        if (actor.AffectedBy<CommandDelayMagicPower>(power))
        {
            actor.OutputHandler.Send("You can't do that again yet.");
            return;
        }

        string verb = power.Verbs.FirstOrDefault(x => x.EqualTo(cmdText)) ??
                   power.Verbs.First(x => x.StartsWith(cmdText, StringComparison.InvariantCultureIgnoreCase));
		if (MudSharp.Construction.RoomPolicyRules.PowerDenial(power, actor, []) is { } roomDenial)
		{
			actor.OutputHandler.Send(roomDenial);
			return;
		}
        power.UseCommand(actor, verb, ss);
    }

	public static string SchoolVerbHelpText(string invoked, ICharacter actor = null, IMagicSchool school = null)
	{
		var castVerb = invoked.EqualTo("cast") ? invoked : invoked + " cast";
		var capabilities = actor?.Capabilities.Where(x => x.School == school).ToList();
		var help = new StringBuilder("You can use the following options with this magic command:\n");
		help.AppendLine($"\n\t#3{invoked}#0 - see your current status, resources and sustained powers");
		help.AppendLine($"\t#3{invoked} powers#0 - lists your powers");
		help.AppendLine($"\t#3{invoked} help <power>#0 - shows help for a power");
		help.AppendLine($"\t#3{invoked} <power command> [arguments]#0 - invokes a power");
		help.AppendLine($"\t#3{invoked} spells#0 - lists spells for this school");
		if (actor is null || actor.Gameworld.MagicSpells.Any(x => x.School == school && x.ReadyForGame &&
			x.Trigger is ICastMagicTrigger && x.CharacterKnowsSpell(actor)))
		{
			help.AppendLine($"\t#3{invoked} spell <spell>#0 - shows help for a spell");
			help.AppendLine($"\t#3{invoked} spellhelp <spell>#0 - shows help for a spell");
			if (capabilities is null || capabilities.Any(x => x is not IVancianMagicCapability and not IMagicCastingCapability { HasCastingPolicy: true }))
				help.AppendLine($"\t#3{castVerb} <spell> <power> [arguments]#0 - casts a spell");
		}

		if (capabilities is null || capabilities.Count == 0 || capabilities.OfType<IMagicCastingCapability>().Any(x => x.HasCastingPolicy))
			help.AppendLine($"\t#3{castVerb} <spell> grade <1..7> [overreach] on <target> [via <capability>]#0 - configured paid casting");
		if (capabilities is null || capabilities.OfType<IMagicGatheringCapability>().Any(x => x.GatheringMethods.Count > 0))
		{
			help.AppendLine($"\t#3{invoked} gather <capability> methods#0 - lists gathering methods");
			help.AppendLine($"\t#3{invoked} gather <capability> preview <method> <amount>#0 - shows the cost of gathering");
			help.AppendLine($"\t#3{invoked} gather <capability> <method> <amount>#0 - begins gathering");
			help.AppendLine($"\t#3{invoked} gather cancel#0 - cancels gathering before you commit");
		}

		if (capabilities is null || capabilities.OfType<IVancianMagicCapability>().Any())
			help.AppendLine($"\t#3{invoked} vancian <capability> help#0 - shows repertoire and casting options");
		return help.ToString().TrimEnd();
	}

    private static void MagicStatus(ICharacter actor, IMagicSchool school)
    {
        StringBuilder sb = new();
        List<IMagicCapability> capabilities = actor.Capabilities.Where(x => x.School == school).ToList();
		if (capabilities.Count == 0)
		{
			actor.OutputHandler.Send($"Use {$"{school.SchoolVerb} spells".ColourCommand()} to see which spells you have learned.");
			return;
		}
        sb.AppendLine($"You are {capabilities.Select(x => x.Name.A_An(false, Telnet.Magenta)).ListToString()}");


        double concentration = capabilities.Max(x => x.ConcentrationAbility(actor));
        sb.AppendLine(
            $"You are sustaining {actor.CombinedEffectsOfType<IConcentrationConsumingEffect>().Sum(x => x.ConcentrationPointsConsumed).ToString("N2", actor).ColourValue()} / {concentration.ToString("N2", actor).ColourValue()} concentration points worth of powers.");
        foreach (IMagicResource resource in actor.MagicResources)
        {
			if (resource.IsServiceReserve) continue;
            sb.AppendLine(
                $"You currently have {actor.MagicResourceAmounts[resource].ToString("N2", actor).ColourValue()}/{resource.ResourceCap(actor).ToString("N2", actor).ColourValue()} {resource.Name}.");
        }

        foreach (IMagicEffect effect in actor.CombinedEffectsOfType<IMagicEffect>().Where(x => x.School == school))
        {
			if (effect is MindConnectedToEffect incoming)
			{
				sb.AppendLine($"You sense an incoming {effect.PowerOrigin.Name.Colour(Telnet.Magenta)} connection from {incoming.OriginatorEffect.MindPower.GetAppropriateHowSeen(incoming.OriginatorCharacter, actor)}.");
				continue;
			}
            sb.AppendLine($"You are currently sustaining the {effect.PowerOrigin.Name.Colour(Telnet.Magenta)} power.");
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    [PlayerCommand("Magic", "magic")]
    [CommandPermission(PermissionLevel.Admin)]
    [HelpInfo("magic", MagicHelp, AutoHelp.HelpArg)]
    protected static void Magic(ICharacter actor, string command)
    {
        StringStack ss = new(command.RemoveFirstWord());
        switch (ss.PopSpeech().ToLowerInvariant())
        {
			case "gathering":
				GatheringAdmin(actor, ss);
				return;
            case "vancian": VancianAdmin(actor, ss); return;
			case "casting": CastingAdmin(actor, ss); return;
            case "school":
                MagicSchool(actor, ss);
                return;
            case "capability":
                MagicCapability(actor, ss);
                return;
            case "regenerator":
                MagicRegenerator(actor, ss);
                return;
            case "environment":
                MagicEnvironment(actor, ss);
                return;
            case "power":
                MagicPower(actor, ss);
                return;
            case "portals":
                MagicPortals(actor, ss);
                return;
            case "portalnetwork":
            case "portalnet":
            case "runes":
                MagicPortalNetwork(actor, ss);
                return;
            case "anchors":
                MagicAnchors(actor, ss);
                return;
            case "resource":
                MagicResource(actor, ss);
                return;
            case "substance":
                BuilderModule.GenericBuildingCommand(actor, ss, EditableItemHelper.MagicalSubstanceHelper);
                return;
            case "spell":
                MagicSpell(actor, ss);
                return;
            default:
                actor.OutputHandler.Send(MagicHelp.SubstituteANSIColour());
                return;
        }
    }

    public static void MagicSchool(ICharacter actor, StringStack command)
    {
        BuilderModule.GenericBuildingCommand(actor, command, EditableItemHelper.MagicSchoolHelper);
    }

    public static void MagicCapability(ICharacter actor, StringStack command)
    {
        BuilderModule.GenericBuildingCommand(actor, command, EditableItemHelper.MagicCapabilityHelper);
    }

    public static void MagicRegenerator(ICharacter actor, StringStack command)
    {
        BuilderModule.GenericBuildingCommand(actor, command, EditableItemHelper.MagicRegeneratorHelper);
    }

    public static void MagicPower(ICharacter actor, StringStack command)
    {
        BuilderModule.GenericBuildingCommand(actor, command, EditableItemHelper.MagicPowerHelper);
    }

    public static void MagicResource(ICharacter actor, StringStack command)
    {
        BuilderModule.GenericBuildingCommand(actor, command, EditableItemHelper.MagicResourceHelper);
    }

    public static void MagicPortals(ICharacter actor, StringStack command)
    {
        var portals = actor.Gameworld.ExitManager.TransientExits
                           .OfType<IMagicPortalExit>()
                           .OrderBy(x => x.Source.Id)
                           .ThenBy(x => x.Destination.Id)
                           .ToList();
        if (!portals.Any())
        {
            actor.OutputHandler.Send("There are no active transient magical portals.");
            return;
        }

        actor.OutputHandler.Send(StringUtilities.GetTextTable(
            from portal in portals
            let duration = portal.SourceEffect?.Owner.ScheduledDuration(portal.SourceEffect) ?? TimeSpan.Zero
            select new List<string>
            {
                portal.Exit.Id.ToString("N0", actor),
                $"#{portal.Source.Id.ToString("N0", actor)} {portal.Source.Name}",
                $"#{portal.Destination.Id.ToString("N0", actor)} {portal.Destination.Name}",
                $"{portal.Verb} {portal.OutboundKeyword}",
                portal.Caster?.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee) ?? "None",
                portal is IMagicPortalTopologyExit topology ? topology.Network.Name : portal.Spell?.Name ?? "Unknown",
                duration > TimeSpan.Zero ? duration.Describe(actor) : "persistent"
            },
            new List<string>
            {
                "Id",
                "Source",
                "Destination",
                "Command",
                "Caster",
                "Spell/Network",
                "Duration"
            },
            actor,
            Telnet.Magenta));
    }

    public static void MagicPortalNetwork(ICharacter actor, StringStack command)
    {
        BuilderModule.GenericBuildingCommand(actor, command, EditableItemHelper.MagicPortalNetworkHelper);
    }

    public static void MagicAnchors(ICharacter actor, StringStack command)
    {
        var filter = command.SafeRemainingArgument;
        var anchors = actor.Gameworld.Rooms
                           .SelectMany(x => x.EffectsOfType<IMagicTagEffect>(tag =>
                               string.IsNullOrWhiteSpace(filter) || tag.Tag.EqualTo(filter)).Select(tag => (Owner: (IPerceivable)x, Tag: tag)))
                           .Concat(actor.Gameworld.Items
                                        .SelectMany(x => x.EffectsOfType<IMagicTagEffect>(tag =>
                                            string.IsNullOrWhiteSpace(filter) || tag.Tag.EqualTo(filter)).Select(tag => (Owner: (IPerceivable)x, Tag: tag))))
                           .OrderBy(x => x.Owner.FrameworkItemType)
                           .ThenBy(x => x.Owner.Id)
                           .ToList();
        if (!anchors.Any())
        {
            actor.OutputHandler.Send(string.IsNullOrWhiteSpace(filter)
                ? "There are no active magic-tag anchors on rooms or items."
                : $"There are no active magic-tag anchors matching {filter.ColourCommand()}.");
            return;
        }

        actor.OutputHandler.Send(StringUtilities.GetTextTable(
            from anchor in anchors
            let duration = anchor.Owner.ScheduledDuration(anchor.Tag)
            select new List<string>
            {
                anchor.Owner.FrameworkItemType,
                $"#{anchor.Owner.Id.ToString("N0", actor)} {anchor.Owner.Name}",
                anchor.Tag.Tag,
                anchor.Tag.Value,
                anchor.Tag.Caster?.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee) ?? "None",
                anchor.Tag.Spell.Name,
                duration > TimeSpan.Zero ? duration.Describe(actor) : "persistent"
            },
            new List<string>
            {
                "Type",
                "Owner",
                "Tag",
                "Value",
                "Caster",
                "Spell",
                "Duration"
            },
            actor,
            Telnet.Magenta));
    }

    #region Magic Spells

    public static void MagicSpell(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "triggers":
                BuildingCommandSpellTriggers(actor, command);
                return;
            case "triggerhelp":
                BuildingCommandSpellTriggerHelp(actor, command);
                return;
            case "effects":
                BuildingCommandSpellEffects(actor, command);
                return;
            case "effecthelp":
                BuildingCommandSpellEffectHelp(actor, command);
                return;
        }
        BuilderModule.GenericBuildingCommand(actor, command.GetUndo(), EditableItemHelper.MagicSpellHelper);
    }

    private static void BuildingCommandSpellEffectHelp(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which magic spell effect do you want to view help for?");
            return;
        }

        string type = command.SafeRemainingArgument.ToLowerInvariant();
        if (!SpellEffectFactory.MagicEffectTypes.Any(x => x.EqualTo(type)))
        {
            actor.OutputHandler.Send($"There is no magic spell effect type called {type.ColourCommand()}.");
            return;
        }

        StringBuilder sb = new();
        sb.AppendLine($"Help for {type.ToUpperInvariant()}".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine();
        (string blurb, string help, bool instant, bool target, string[] triggers) = SpellEffectFactory.BuilderInfoForType(type);
        sb.AppendLine($"Blurb: {blurb.ColourCommand()}");
        sb.AppendLine($"Instant: {instant.ToColouredString()}");
        sb.AppendLine($"Requires Target: {target.ToColouredString()}");
        sb.AppendLine($"Compatible Triggers: {triggers.ListToColouredString()}");
        sb.AppendLine();
        sb.AppendLine("Builder Help:");
        sb.AppendLine();
        sb.AppendLine(help.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength));
        actor.OutputHandler.Send(sb.ToString());
    }

    private static void BuildingCommandSpellEffects(ICharacter actor, StringStack command)
    {
        actor.OutputHandler.Send(StringUtilities.GetTextTable(
            from item in SpellEffectFactory.MagicEffectTypes
            let info = SpellEffectFactory.BuilderInfoForType(item)
            select new List<string>
            {
                item,
                info.Blurb
            },
            new List<string>
            {
                "Name",
                "Blurb"
            },
            actor,
            Telnet.Magenta));
    }

    private static void BuildingCommandSpellTriggerHelp(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which magic spell trigger do you want to view help for?");
            return;
        }

        string type = command.SafeRemainingArgument.ToLowerInvariant();
        if (!SpellTriggerFactory.MagicTriggerTypes.Any(x => x.EqualTo(type)))
        {
            actor.OutputHandler.Send($"There is no magic spell trigger type called {type.ColourCommand()}.");
            return;
        }

        StringBuilder sb = new();
        sb.AppendLine($"Help for {type.ToUpperInvariant()}".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine();
        (string blurb, string types, string help) = SpellTriggerFactory.BuilderInfoForType(type);
        sb.AppendLine($"Blurb: {blurb.ColourCommand()}");
        sb.AppendLine($"Types: {types.ColourName()}");
        sb.AppendLine();
        sb.AppendLine("Builder Help:");
        sb.AppendLine();
        sb.AppendLine(help.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength));
        actor.OutputHandler.Send(sb.ToString());
    }

    private static void BuildingCommandSpellTriggers(ICharacter actor, StringStack command)
    {
        actor.OutputHandler.Send(StringUtilities.GetTextTable(
            from item in SpellTriggerFactory.MagicTriggerTypes
            let info = SpellTriggerFactory.BuilderInfoForType(item)
            select new List<string>
            {
                item,
                info.Blurb,
                info.TargetTypes
            },
            new List<string>
            {
                "Name",
                "Blurb",
                "Type"
            },
            actor,
            Telnet.Magenta));
    }

    #endregion
}
